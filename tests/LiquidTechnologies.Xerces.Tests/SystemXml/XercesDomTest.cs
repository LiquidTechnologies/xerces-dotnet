/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of XercesDom, XercesDomExtensions, XercesSax and the security settings
// (LiquidTechnologies.Xerces.SystemXml). The oracles are the JAXP routes the helpers replace, and
// System.Xml for the serialized text.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.SystemXml;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class XercesDomTest
    {
        private const string DTD_DOC =
            "<!DOCTYPE note [<!ELEMENT note (to,body)><!ELEMENT to (#PCDATA)><!ELEMENT body (#PCDATA)>]>\n"
            + "<note><body>hi</body><to>x</to></note>";

        private const string BOMB =
            "<!DOCTYPE r [<!ENTITY a 'aaaaaaaaaa'><!ENTITY b '&a;&a;&a;&a;&a;&a;&a;&a;&a;&a;'>"
            + "<!ENTITY c '&b;&b;&b;&b;&b;&b;&b;&b;&b;&b;'>]><r>&c;&c;&c;&c;&c;&c;&c;&c;&c;&c;</r>";

        private string fDir;
        private TextWriter fError;
        private StringWriter fConsole;

        [SetUp]
        public void SetUp()
        {
            fDir = Path.Combine(Path.GetTempPath(), "XercesDomTest-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(fDir);
            // the helpers must not print Xerces' "[Fatal Error]" lines as JAXP's default handler does
            fError = Console.Error;
            fConsole = new StringWriter();
            Console.SetError(fConsole);
        }

        [TearDown]
        public void TearDown()
        {
            Console.SetError(fError);
            Directory.Delete(fDir, true);
            string console = fConsole.ToString();
            fConsole.Dispose();
            Assert.That(console, Is.Empty, "console output");
        }

        private static Stream Utf8(string s) => new MemoryStream(Encoding.UTF8.GetBytes(s));

        // ---- loading ----

        [Test]
        public void LoadFromEveryInputKind()
        {
            const string xml = "<r xmlns='urn:r'><c a='1'>text</c></r>";
            string file = Path.Combine(fDir, "r.xml");
            File.WriteAllText(file, xml);
            var documents = new Dictionary<string, Document>
            {
                ["Stream"] = XercesDom.Load(Utf8(xml)),
                ["TextReader"] = XercesDom.Load(new StringReader(xml)),
                ["string"] = XercesDom.LoadXml(xml),
                ["path"] = XercesDom.Load(file),
                ["FileInfo"] = XercesDom.Load(new FileInfo(file)),
                ["Uri"] = XercesDom.Load(new Uri(file)),
            };
            foreach (KeyValuePair<string, Document> document in documents)
            {
                Element root = document.Value.DocumentElement;
                Assert.That(root.NamespaceURI, Is.EqualTo("urn:r"), document.Key);
                Assert.That(root.TextContent, Is.EqualTo("text"), document.Key);
                Assert.That(((Element)root.FirstChild).GetAttribute("a"), Is.EqualTo("1"), document.Key);
            }
        }

        [Test]
        public void LoadMatchesDocumentBuilder()
        {
            DocumentBuilderFactory factory = DocumentBuilderFactory.NewInstance();
            factory.IsNamespaceAware = true;
            Document expected = factory.NewDocumentBuilder().Parse(new InputSource(new StringReader(DTD_DOC)));
            Document actual = XercesDom.LoadXml(DTD_DOC);
            Assert.That(actual.ToXmlString(), Is.EqualTo(expected.ToXmlString()));
        }

        [Test]
        public void NotWellFormedThrowsXmlException()
        {
            var e = Assert.Throws<XmlException>(() => XercesDom.LoadXml("<a>\n<b></a>"));
            Assert.That(e.LineNumber, Is.EqualTo(2));
            Assert.That(e.InnerException, Is.Not.Null);
        }

        [Test]
        public void DtdValidationErrorsGoToTheHandler()
        {
            var settings = new XercesXmlReaderSettings { DtdValidation = true };
            var errors = new List<XercesValidationEventArgs>();
            settings.ValidationEventHandler += (s, e) => errors.Add(e);
            Document document = XercesDom.LoadXml(DTD_DOC, settings);
            Assert.That(document.DocumentElement.NodeName, Is.EqualTo("note"));
            Assert.That(errors.Count, Is.EqualTo(1));
            Assert.That(errors[0].Key, Is.EqualTo("MSG_CONTENT_INVALID"));
            Assert.That(errors[0].Exception.LineNumber, Is.EqualTo(2));
        }

        [Test]
        public void ValidationErrorWithoutHandlerThrows()
        {
            var settings = new XercesXmlReaderSettings { DtdValidation = true };
            Assert.Throws<XmlSchemaValidationException>(() => XercesDom.LoadXml(DTD_DOC, settings));
        }

        [Test]
        public void SchemaSetValidatesWhileLoading()
        {
            var schemas = new XercesSchemaSet();
            schemas.Add(new StringReader(XercesSchemaSetTest.ORDER_XSD));
            var settings = new XercesXmlReaderSettings { SchemaSet = schemas };
            var keys = new List<string>();
            settings.ValidationEventHandler += (s, e) => keys.Add(e.Key);
            XercesDom.LoadXml(XercesSchemaSetTest.BAD, settings);
            Assert.That(keys, Is.EqualTo(new[]
            {
                "cvc-minInclusive-valid", "cvc-attribute.3", "cvc-datatype-valid.1.2.1", "cvc-attribute.3", "cvc-complex-type.4",
            }));
            keys.Clear();
            XercesDom.LoadXml(XercesSchemaSetTest.GOOD, settings);
            Assert.That(keys, Is.Empty);
        }

        [Test]
        public void XIncludeUsesTheBaseUri()
        {
            File.WriteAllText(Path.Combine(fDir, "part.xml"), "<part>included</part>");
            string main = "<doc xmlns:xi='http://www.w3.org/2001/XInclude'><xi:include href='part.xml'/></doc>";
            string baseUri = new Uri(Path.Combine(fDir, "main.xml")).AbsoluteUri;
            Document document = XercesDom.Load(new StringReader(main), new XercesXmlReaderSettings { XIncludeAware = true }, baseUri);
            Assert.That(document.DocumentElement.FirstChild.NodeName, Is.EqualTo("part"));
            Assert.That(document.DocumentElement.TextContent, Is.EqualTo("included"));
        }

        [Test]
        public void XmlResolverSuppliesTheDtd()
        {
            var resolver = new XercesSchemaSetTest.MapResolver
            {
                ["http://example.com/note.dtd"] = "<!ELEMENT note (#PCDATA)><!ENTITY who 'world'>",
            };
            string xml = "<!DOCTYPE note SYSTEM 'http://example.com/note.dtd'><note>hello &who;</note>";
            Document document = XercesDom.LoadXml(xml, new XercesXmlReaderSettings { XmlResolver = resolver });
            Assert.That(document.DocumentElement.TextContent, Is.EqualTo("hello world"));
        }

        [Test]
        public void EntityExpansionLimit()
        {
            Assert.That(XercesDom.LoadXml(BOMB).DocumentElement.TextContent.Length, Is.EqualTo(10000));
            var e = Assert.Throws<XmlException>(() => XercesDom.LoadXml(BOMB, new XercesXmlReaderSettings { EntityExpansionLimit = 50 }));
            StringAssert.Contains("\"50\"", e.Message);
            // the default limit (100,000) lets this small document through
            Assert.That(XercesDom.LoadXml(BOMB, new XercesXmlReaderSettings { SecureProcessing = true }), Is.Not.Null);
        }

        [Test]
        public void ProhibitedDtd()
        {
            var settings = new XercesXmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit };
            Assert.Throws<XmlException>(() => XercesDom.LoadXml(BOMB, settings));
            Assert.Throws<XmlException>(() => XercesSax.Parse(new StringReader(BOMB), new DefaultHandler(), settings));
            Assert.Throws<XmlException>(() =>
            {
                using (XercesXmlReader reader = XercesXmlReader.Create(new StringReader(BOMB), settings))
                {
                    while (reader.Read())
                    {
                    }
                }
            });
        }

        [Test]
        public void ReaderUsesTheSecuritySettings()
        {
            Assert.Throws<XmlException>(() =>
            {
                using (XercesXmlReader reader = XercesXmlReader.Create(new StringReader(BOMB), new XercesXmlReaderSettings { EntityExpansionLimit = 50 }))
                {
                    while (reader.Read())
                    {
                    }
                }
            });
        }

        [Test]
        public void XercesClosesTheInputWhenDone()
        {
            // as in Xerces-J: the entity manager closes the document's stream at the end of the document
            var stream = new TrackingStream(Encoding.UTF8.GetBytes("<r/>"));
            XercesDom.Load(stream);
            Assert.That(stream.Disposed, Is.True);
        }

        private sealed class TrackingStream : MemoryStream
        {
            internal bool Disposed;
            internal TrackingStream(byte[] bytes) : base(bytes) { }
            protected override void Dispose(bool disposing)
            {
                Disposed = true;
                base.Dispose(disposing);
            }
        }

        // ---- saving ----

        [Test]
        public void ToXmlStringHasNoDeclaration()
        {
            Document document = XercesDom.LoadXml("<r xmlns='urn:r'><c a='1'/></r>");
            Assert.That(document.ToXmlString(), Is.EqualTo("<r xmlns=\"urn:r\"><c a=\"1\"/></r>"));
            Assert.That(document.DocumentElement.FirstChild.ToXmlString(), Is.EqualTo("<c xmlns=\"urn:r\" a=\"1\"/>"));
        }

        [Test]
        public void SaveToStreamIsUtf8WithADeclaration()
        {
            Document document = XercesDom.LoadXml("<r>é</r>");
            var output = new MemoryStream();
            XercesDom.Save(document, output);
            byte[] bytes = output.ToArray();
            Assert.That(bytes[0], Is.EqualTo((byte)'<'), "no byte order mark");
            string text = Encoding.UTF8.GetString(bytes);
            StringAssert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"", text);
            StringAssert.Contains("<r>é</r>", text);
        }

        [Test]
        public void SaveWithAnotherEncoding()
        {
            Document document = XercesDom.LoadXml("<r>é</r>");
            var output = new MemoryStream();
            XercesDom.Save(document, output, new XercesWriterSettings { Encoding = Encoding.GetEncoding("ISO-8859-1") });
            byte[] bytes = output.ToArray();
            StringAssert.Contains("encoding=\"ISO-8859-1\"", Encoding.ASCII.GetString(bytes));
            Assert.That(Array.IndexOf(bytes, (byte)0xE9), Is.GreaterThan(0));
        }

        [Test]
        public void IndentedOutputReadsBackTheSame()
        {
            Document document = XercesDom.LoadXml("<r><a><b>x</b></a><c/></r>");
            string indented = document.ToXmlString(new XercesWriterSettings { Indent = true, OmitXmlDeclaration = true });
            StringAssert.Contains("\n", indented);
            var expected = new XmlDocument { PreserveWhitespace = false };
            expected.LoadXml("<r><a><b>x</b></a><c/></r>");
            var actual = new XmlDocument { PreserveWhitespace = false };
            actual.LoadXml(indented);
            Assert.That(actual.OuterXml, Is.EqualTo(expected.OuterXml));
        }

        [Test]
        public void SaveToFile()
        {
            string file = Path.Combine(fDir, "out.xml");
            XercesDom.Save(XercesDom.LoadXml("<r a='1'/>"), new FileInfo(file));
            Assert.That(XercesDom.Load(file).DocumentElement.GetAttribute("a"), Is.EqualTo("1"));
        }

        [Test]
        public void XmlDocumentRoundTrip()
        {
            Document document = XercesDom.LoadXml("<r xmlns='urn:r'><c a='1'>t</c></r>");
            XmlDocument xmlDocument = document.ToXmlDocument();
            Assert.That(xmlDocument.OuterXml, Is.EqualTo("<r xmlns=\"urn:r\"><c a=\"1\">t</c></r>"));
            Assert.That(xmlDocument.ToXercesDocument().ToXmlString(), Is.EqualTo(document.ToXmlString()));
        }

        // ---- SAX ----

        private sealed class Recorder : DefaultHandler, LexicalHandler
        {
            internal readonly List<string> Events = new List<string>();
            public override void StartElement(string uri, string localName, string qName, Attributes attributes) => Events.Add("<" + localName);
            public override void EndElement(string uri, string localName, string qName) => Events.Add(">" + localName);
            public override void Characters(char[] ch, int start, int length) => Events.Add("'" + new string(ch, start, length));
            public void Comment(char[] ch, int start, int length) => Events.Add("!" + new string(ch, start, length));
            public void StartDTD(string name, string publicId, string systemId) => Events.Add("DTD " + name);
            public void EndDTD() { }
            public void StartEntity(string name) { }
            public void EndEntity(string name) { }
            public void StartCDATA() { }
            public void EndCDATA() { }
        }

        [Test]
        public void SaxEventsMatchTheJaxpParser()
        {
            const string xml = "<!DOCTYPE r><r><!--c--><a>t</a></r>";
            var expected = new Recorder();
            SAXParserFactory factory = SAXParserFactory.NewInstance();
            factory.IsNamespaceAware = true;
            LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.SAXParser parser = factory.NewSAXParser();
            parser.SetProperty("http://xml.org/sax/properties/lexical-handler", expected);
            parser.Parse(new InputSource(new StringReader(xml)), expected);

            var actual = new Recorder();
            XercesSax.Parse(new StringReader(xml), actual);
            Assert.That(actual.Events, Is.EqualTo(expected.Events));
            Assert.That(actual.Events, Does.Contain("!c"));
        }

        [Test]
        public void SaxErrors()
        {
            var settings = new XercesXmlReaderSettings { DtdValidation = true };
            var keys = new List<string>();
            settings.ValidationEventHandler += (s, e) => keys.Add(e.Key);
            XercesSax.Parse(Utf8(DTD_DOC), new DefaultHandler(), settings);
            Assert.That(keys, Is.EqualTo(new[] { "MSG_CONTENT_INVALID" }));
            var e2 = Assert.Throws<XmlException>(() => XercesSax.Parse(new StringReader("<a>\n<b></a>"), new DefaultHandler()));
            Assert.That(e2.LineNumber, Is.EqualTo(2));
        }

        [Test]
        public void SaxParseExceptionToXmlException()
        {
            var e = new SAXParseException("bad", null, "file:///x.xml", 3, 7);
            XmlException x = e.ToXmlException();
            Assert.That(x.LineNumber, Is.EqualTo(3));
            Assert.That(x.LinePosition, Is.EqualTo(7));
            Assert.That(x.InnerException, Is.SameAs(e));
        }
    }
}
