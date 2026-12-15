/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of the XmlReader facade over Xerces (LiquidTechnologies.Xerces.SystemXml).
// System.Xml's own XmlReader is the oracle for the node stream.

using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.SystemXml;
using LiquidTechnologies.Xerces.Xs;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class XercesXmlReaderTest
    {
        private const string SCHEMA =
            "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='urn:t' xmlns='urn:t' elementFormDefault='qualified'>"
            + "<xs:element name='root'><xs:complexType><xs:sequence>"
            + "<xs:element name='n' type='xs:int' maxOccurs='unbounded'/>"
            + "</xs:sequence><xs:attribute name='a' type='xs:boolean' default='true'/></xs:complexType></xs:element>"
            + "</xs:schema>";

        // no whitespace outside the document element (Xerces does not report it), and the XML
        // declaration in double quotes (the reader rebuilds it)
        private static readonly string[] DOCUMENTS =
        {
            "<r/>",
            "<?xml version=\"1.0\" encoding=\"utf-8\"?><r a='1' b=\"2\">text</r>",
            "<!--c--><?pi d?><r>\n  <c>x &amp; &#65;</c>\n  <e/>\n</r><!--after-->",
            "<p:r xmlns:p='urn:p' xmlns='urn:d' p:a='1'><c xmlns=''><d/></c><p:e/></p:r>",
            "<r><![CDATA[<cdata>]]>tail<x xml:space='preserve'>  </x></r>",
            "<!DOCTYPE r [<!ENTITY e 'ent'><!ATTLIST r d CDATA 'def'>]><r>a&e;b</r>",
            "<!DOCTYPE r [<!ELEMENT r (#PCDATA)>]><r/>",
        };

        private static XercesXmlReader Xerces(string xml, XercesXmlReaderSettings settings = null)
        {
            return XercesXmlReader.Create(new StringReader(xml), settings);
        }

        private static string Dump(XmlReader reader, bool lineInfo = false)
        {
            var dump = new StringBuilder();
            var info = reader as IXmlLineInfo;
            while (reader.Read())
            {
                dump.Append(reader.Depth).Append(' ').Append(reader.NodeType).Append(' ').Append(reader.Name)
                    .Append(" [").Append(reader.LocalName).Append('|').Append(reader.NamespaceURI).Append('|').Append(reader.Prefix).Append(']');
                if (reader.NodeType != XmlNodeType.DocumentType)
                {
                    dump.Append(" '").Append(reader.Value).Append('\'');
                }
                if (reader.IsEmptyElement)
                {
                    dump.Append(" empty");
                }
                if (lineInfo)
                {
                    dump.Append(" @").Append(info.LineNumber).Append(':').Append(info.LinePosition);
                }
                if (reader.NodeType == XmlNodeType.Element)
                {
                    dump.Append(" lang=").Append(reader.XmlLang).Append(" space=").Append(reader.XmlSpace);
                    dump.Append(" ns(p)=").Append(reader.LookupNamespace("p")).Append(" ns()=").Append(reader.LookupNamespace(""));
                }
                while (reader.MoveToNextAttribute())
                {
                    dump.Append("\n  ").Append(reader.Depth).Append(' ').Append(reader.Name).Append(" [").Append(reader.LocalName).Append('|')
                        .Append(reader.NamespaceURI).Append('|').Append(reader.Prefix).Append("]='").Append(reader.Value).Append('\'');
                    if (reader.IsDefault)
                    {
                        dump.Append(" default");
                    }
                    while (reader.ReadAttributeValue())
                    {
                        dump.Append(" value:").Append(reader.NodeType).Append(reader.Depth).Append('=').Append(reader.Value);
                    }
                }
                reader.MoveToElement();
                dump.Append('\n');
            }
            return dump.ToString();
        }

        private static string DumpSystemXml(string xml)
        {
            using (XmlReader reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse }))
            {
                return Dump(reader);
            }
        }

        [TestCaseSource(nameof(DOCUMENTS))]
        public void NodeStreamMatchesSystemXml(string xml)
        {
            using (XercesXmlReader reader = Xerces(xml))
            {
                Assert.That(Dump(reader), Is.EqualTo(DumpSystemXml(xml)));
                Assert.That(reader.EOF, Is.True);
                Assert.That(reader.ReadState, Is.EqualTo(ReadState.EndOfFile));
            }
        }

        [Test]
        public void WhitespaceOutsideDocumentElementIsNotReported()
        {
            using (XercesXmlReader reader = Xerces("<?xml version='1.0'?>\n<!--c-->\n<r/>\n"))
            {
                var nodes = new List<XmlNodeType>();
                while (reader.Read())
                {
                    nodes.Add(reader.NodeType);
                }
                Assert.That(nodes, Is.EqualTo(new[] { XmlNodeType.XmlDeclaration, XmlNodeType.Comment, XmlNodeType.Element }));
            }
        }

        [Test]
        public void DocumentTypeHasIdentifiers()
        {
            var resolver = new MapResolver("http://example.test/r.dtd", "<!ELEMENT r EMPTY>");
            using (XercesXmlReader reader = Xerces("<!DOCTYPE r PUBLIC '-//T//EN' 'http://example.test/r.dtd'><r/>",
                new XercesXmlReaderSettings { XmlResolver = resolver }))
            {
                reader.Read();
                Assert.That(reader.NodeType, Is.EqualTo(XmlNodeType.DocumentType));
                Assert.That(reader.Name, Is.EqualTo("r"));
                Assert.That(reader.GetAttribute("PUBLIC"), Is.EqualTo("-//T//EN"));
                Assert.That(reader.GetAttribute("SYSTEM"), Is.EqualTo("http://example.test/r.dtd"));
            }
        }

        [Test]
        public void IgnoreSettingsSkipNodes()
        {
            var settings = new XercesXmlReaderSettings { IgnoreComments = true, IgnoreProcessingInstructions = true, IgnoreWhitespace = true };
            using (XercesXmlReader reader = Xerces("<r>\n <!--c--> <?pi?>\n <e/>a<!--c-->b</r>", settings))
            {
                var nodes = new List<string>();
                while (reader.Read())
                {
                    nodes.Add(reader.NodeType + ":" + reader.Name + reader.Value);
                }
                Assert.That(nodes, Is.EqualTo(new[] { "Element:r", "Element:e", "Text:ab", "EndElement:r" }));
            }
        }

        [Test]
        public void ReportsLineInfo()
        {
            const string xml = "<r>\n  <c a='1'>text</c>\n  <!--x-->\n</r>";
            using (XercesXmlReader reader = Xerces(xml))
            using (XmlReader expected = XmlReader.Create(new StringReader(xml)))
            {
                Assert.That(Dump(reader, true), Is.EqualTo(Dump(expected, true)));
            }
        }

        [Test]
        public void LoadsIntoXmlDocument()
        {
            const string xml = "<p:r xmlns:p='urn:p'><!--c--><e a='1'>t<![CDATA[x]]></e></p:r>";
            var document = new XmlDocument();
            using (XercesXmlReader reader = Xerces(xml))
            {
                document.Load(reader);
            }
            var expected = new XmlDocument();
            expected.LoadXml(xml);
            Assert.That(document.OuterXml, Is.EqualTo(expected.OuterXml));
        }

        [Test]
        public void MalformedDocumentThrowsXmlException()
        {
            using (XercesXmlReader reader = Xerces("<r>\n<c></r>"))
            {
                XmlException e = Assert.Throws<XmlException>(() =>
                {
                    while (reader.Read())
                    {
                    }
                });
                Assert.That(e.LineNumber, Is.EqualTo(2));
                Assert.That(reader.ReadState, Is.EqualTo(ReadState.Error));
            }
        }

        [Test]
        public void DtdProhibitRejectsDoctype()
        {
            using (XercesXmlReader reader = Xerces("<!DOCTYPE r><r/>", new XercesXmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit }))
            {
                Assert.Throws<XmlException>(() => reader.Read());
            }
        }

        private static XercesXmlReaderSettings SchemaSettings()
        {
            return new XercesXmlReaderSettings
            {
                Schema = new XMLSchemaFactory().NewSchema(new StreamSource(new StringReader(SCHEMA))),
            };
        }

        [Test]
        public void SchemaValidationErrorThrowsWithoutHandler()
        {
            using (XercesXmlReader reader = Xerces("<root xmlns='urn:t'><n>1</n><n>x</n></root>", SchemaSettings()))
            {
                XmlSchemaValidationException e = Assert.Throws<XmlSchemaValidationException>(() =>
                {
                    while (reader.Read())
                    {
                    }
                });
                Assert.That(e.Message, Does.Contain("cvc-datatype-valid"));
            }
        }

        [Test]
        public void SchemaValidationErrorsGoToHandler()
        {
            XercesXmlReaderSettings settings = SchemaSettings();
            var errors = new List<XercesValidationEventArgs>();
            settings.ValidationEventHandler += (sender, e) => errors.Add(e);
            using (XercesXmlReader reader = Xerces("<root xmlns='urn:t'><n>x</n><bad/></root>", settings))
            {
                while (reader.Read())
                {
                }
            }
            Assert.That(errors, Has.Count.GreaterThanOrEqualTo(2));
            Assert.That(errors[0].Severity, Is.EqualTo(XmlSeverityType.Error));
            Assert.That(errors[0].Key, Does.StartWith("cvc-datatype-valid"));
            Assert.That(errors[0].Exception.LineNumber, Is.EqualTo(1));
        }

        [Test]
        public void ExposesPsviAndDefaultAttributes()
        {
            using (XercesXmlReader reader = Xerces("<root xmlns='urn:t'><n> 7 </n></root>", SchemaSettings()))
            {
                reader.MoveToContent();
                Assert.That(reader.LocalName, Is.EqualTo("root"));
                Assert.That(reader.GetAttribute("a"), Is.EqualTo("true"));
                Assert.That(reader.MoveToAttribute("a"), Is.True);
                Assert.That(reader.IsDefault, Is.True);
                Assert.That(reader.AttributePsvi.TypeDefinition.Name, Is.EqualTo("boolean"));
                reader.MoveToElement();

                reader.Read();
                Assert.That(reader.LocalName, Is.EqualTo("n"));
                Assert.That(reader.ElementPsvi.TypeDefinition.Name, Is.EqualTo("int"));
                reader.Read();
                // Xerces' schema/normalized-value feature (on by default) reports the normalized text
                Assert.That(reader.Value, Is.EqualTo("7"));
                reader.Read();
                Assert.That(reader.NodeType, Is.EqualTo(XmlNodeType.EndElement));
                Assert.That(reader.ElementPsvi.Validity, Is.EqualTo(ItemPSVIConstants.VALIDITY_VALID));
                Assert.That(reader.ElementPsvi.SchemaNormalizedValue, Is.EqualTo("7"));
            }
        }

        [Test]
        public void SchemaLocationHintsAreFollowed()
        {
            var resolver = new MapResolver("http://example.test/t.xsd", SCHEMA);
            var settings = new XercesXmlReaderSettings { SchemaValidation = true, XmlResolver = resolver };
            const string xml = "<root xmlns='urn:t' xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' "
                + "xsi:schemaLocation='urn:t http://example.test/t.xsd'><n>x</n></root>";
            using (XercesXmlReader reader = Xerces(xml, settings))
            {
                Assert.Throws<XmlSchemaValidationException>(() =>
                {
                    while (reader.Read())
                    {
                    }
                });
            }
        }

        [Test]
        public void DtdValidation()
        {
            const string xml = "<!DOCTYPE r [<!ELEMENT r (c)><!ELEMENT c EMPTY>]><r><d/></r>";
            using (XercesXmlReader reader = Xerces(xml, new XercesXmlReaderSettings { DtdValidation = true }))
            {
                Assert.Throws<XmlSchemaValidationException>(() =>
                {
                    while (reader.Read())
                    {
                    }
                });
            }
        }

        [Test]
        public void XIncludeIsProcessed()
        {
            var resolver = new MapResolver("http://example.test/inc.xml", "<inc>included</inc>");
            const string xml = "<r xmlns:xi='http://www.w3.org/2001/XInclude'><xi:include href='http://example.test/inc.xml'/></r>";
            using (XercesXmlReader reader = Xerces(xml, new XercesXmlReaderSettings { XIncludeAware = true, XmlResolver = resolver }))
            {
                reader.ReadToFollowing("inc");
                Assert.That(reader.ReadElementContentAsString(), Is.EqualTo("included"));
            }
        }

        // ---- XSD 1.1 ----

        private const string ASSERT_SCHEMA =
            "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='urn:a' xmlns='urn:a' elementFormDefault='qualified'>"
            + "<xs:element name='range'><xs:complexType>"
            + "<xs:attribute name='min' type='xs:int'/><xs:attribute name='max' type='xs:int'/>"
            + "<xs:assert test='@min le @max'/>"
            + "</xs:complexType></xs:element>"
            + "</xs:schema>";

        private const string ASSERT_HINT = " xmlns:xsi='http://www.w3.org/2001/XMLSchema-instance' xsi:schemaLocation='urn:a http://example.test/a.xsd'";

        /// <summary>Reads the document to the end and returns the keys of the validation errors.</summary>
        private static List<string> ErrorKeys(string xml, XercesXmlReaderSettings settings)
        {
            var keys = new List<string>();
            settings.ValidationEventHandler += (sender, e) => keys.Add(e.Key);
            using (XercesXmlReader reader = Xerces(xml, settings))
            {
                while (reader.Read())
                {
                }
            }
            return keys;
        }

        private static XercesXmlReaderSettings HintSettings()
        {
            return new XercesXmlReaderSettings { SchemaValidation = true, XmlResolver = new MapResolver("http://example.test/a.xsd", ASSERT_SCHEMA) };
        }

        [Test]
        public void Xsd11SchemaChecksAssertions()
        {
            var settings = new XercesXmlReaderSettings
            {
                Schema = new XMLSchema11Factory().NewSchema(new StreamSource(new StringReader(ASSERT_SCHEMA))),
            };
            Assert.That(ErrorKeys("<range xmlns='urn:a' min='1' max='5'/>", settings.Clone()), Is.Empty);
            Assert.That(ErrorKeys("<range xmlns='urn:a' min='5' max='1'/>", settings.Clone()), Is.EqualTo(new[] { "cvc-assertion" }));
        }

        [Test]
        public void SchemaVersionXsd11ChecksAssertions()
        {
            XercesXmlReaderSettings settings = HintSettings();
            settings.SchemaVersion = XercesSchemaVersion.Xsd11;
            Assert.That(ErrorKeys("<range xmlns='urn:a' min='1' max='5'" + ASSERT_HINT + "/>", settings.Clone()), Is.Empty);
            Assert.That(ErrorKeys("<range xmlns='urn:a' min='5' max='1'" + ASSERT_HINT + "/>", settings.Clone()), Is.EqualTo(new[] { "cvc-assertion" }));
        }

        [Test]
        public void SchemaVersionPropertySelectsXsd11()
        {
            XercesXmlReaderSettings settings = HintSettings();
            settings.Properties["http://apache.org/xml/properties/validation/schema/version"] = "http://www.w3.org/XML/XMLSchema/v1.1";
            Assert.That(ErrorKeys("<range xmlns='urn:a' min='5' max='1'" + ASSERT_HINT + "/>", settings), Is.EqualTo(new[] { "cvc-assertion" }));
        }

        [Test]
        public void Xsd10IsTheDefault()
        {
            // XSD 1.0 has no xs:assert: the schema document is in error and no assertion is checked
            List<string> keys = ErrorKeys("<range xmlns='urn:a' min='5' max='1'" + ASSERT_HINT + "/>", HintSettings());
            Assert.That(keys, Has.Some.StartsWith("s4s-elt-invalid-content"));
            Assert.That(keys, Has.None.EqualTo("cvc-assertion"));
        }

        private sealed class MapResolver : XmlResolver
        {
            private readonly string fUri;
            private readonly string fContent;

            internal MapResolver(string uri, string content)
            {
                fUri = uri;
                fContent = content;
            }

            public override object GetEntity(System.Uri absoluteUri, string role, System.Type ofObjectToReturn)
            {
                if (absoluteUri.AbsoluteUri != fUri)
                {
                    throw new FileNotFoundException(absoluteUri.AbsoluteUri);
                }
                return new MemoryStream(Encoding.UTF8.GetBytes(fContent));
            }
        }
    }
}
