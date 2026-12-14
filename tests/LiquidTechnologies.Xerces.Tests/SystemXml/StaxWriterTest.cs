/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of the System.Xml-backed StAX writer (LiquidTechnologies.Xerces.SystemXml).

using System.IO;
using System.Text;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.SystemXml.Stax;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class StaxWriterTest
    {
        private static string Write(System.Action<XMLStreamWriter> write, bool repairing = false)
        {
            XMLOutputFactory factory = XMLOutputFactory.NewInstance();
            factory.SetProperty(XMLOutputFactory.IS_REPAIRING_NAMESPACES, repairing);
            var output = new StringWriter();
            XMLStreamWriter writer = factory.CreateXMLStreamWriter(output);
            write(writer);
            writer.Close();
            return output.ToString();
        }

        [Test]
        public void WritesDocument()
        {
            string xml = Write(w =>
            {
                w.WriteStartDocument("UTF-8", "1.0");
                w.WriteStartElement("r");
                w.WriteAttribute("a", "1 < 2");
                w.WriteCharacters("x & y");
                w.WriteEmptyElement("e");
                w.WriteAttribute("b", "2");
                w.WriteStartElement("c");
                w.WriteEndElement();
                w.WriteCData("<d>");
                w.WriteComment("note");
                w.WriteProcessingInstruction("pi", "data");
                w.WriteEndDocument();
            });
            Assert.That(xml, Is.EqualTo(
                "<?xml version=\"1.0\" encoding=\"UTF-8\"?><r a=\"1 &lt; 2\">x &amp; y<e b=\"2\" /><c></c>"
                + "<![CDATA[<d>]]><!--note--><?pi data?></r>"));
        }

        [Test]
        public void WritesDeclaredNamespaces()
        {
            string xml = Write(w =>
            {
                w.SetPrefix("p", "urn:p");
                w.SetDefaultNamespace("urn:d");
                w.WriteStartElement("urn:p", "r");
                w.WriteNamespace("p", "urn:p");
                w.WriteDefaultNamespace("urn:d");
                w.WriteAttribute("urn:p", "a", "1");
                w.WriteStartElement("urn:d", "c");
                w.WriteEndElement();
                w.WriteEndElement();
            });
            Assert.That(xml, Is.EqualTo("<p:r xmlns:p=\"urn:p\" xmlns=\"urn:d\" p:a=\"1\"><c></c></p:r>"));
        }

        [Test]
        public void DefaultNamespaceDeclaredAfterUnqualifiedStartElement()
        {
            string xml = Write(w =>
            {
                w.WriteStartElement("r");
                w.WriteDefaultNamespace("urn:d");
                w.WriteEndElement();
            });
            Assert.That(xml, Is.EqualTo("<r xmlns=\"urn:d\"></r>"));
        }

        [Test]
        public void UnboundNamespaceThrowsWithoutRepairing()
        {
            XMLStreamWriter writer = XMLOutputFactory.NewInstance().CreateXMLStreamWriter(new StringWriter());
            Assert.Throws<XMLStreamException>(() => writer.WriteStartElement("urn:unbound", "r"));
        }

        [Test]
        public void RepairingDeclaresNamespaces()
        {
            string xml = Write(w =>
            {
                w.WriteStartElement("p", "r", "urn:p");
                w.WriteAttribute("urn:a", "x", "1");
                w.WriteStartElement("urn:p", "c");
                w.WriteEndElement();
                w.WriteEndElement();
            }, true);
            Assert.That(xml, Is.EqualTo("<p:r xmlns:p=\"urn:p\" xmlns:ns1=\"urn:a\" ns1:x=\"1\"><p:c></p:c></p:r>"));
        }

        [Test]
        public void WritesToStreamInGivenEncoding()
        {
            var stream = new MemoryStream();
            XMLStreamWriter writer = XMLOutputFactory.NewInstance().CreateXMLStreamWriter(stream, "UTF-8");
            writer.WriteStartElement("r");
            writer.WriteCharacters("é");
            writer.WriteEndDocument();
            writer.Close();
            byte[] bytes = stream.ToArray();
            Assert.That(bytes[0], Is.EqualTo((byte)'<'), "no byte order mark");
            Assert.That(Encoding.UTF8.GetString(bytes), Is.EqualTo("<r>é</r>"));
        }

        [Test]
        public void CopiesEventsFromReaderToWriter()
        {
            const string xml = "<p:r xmlns:p=\"urn:p\" a=\"1\"><!--c--><e />text<?pi d?></p:r>";
            var output = new StringWriter();
            XMLEventWriter writer = XMLOutputFactory.NewInstance().CreateXMLEventWriter(output);
            writer.Add(XMLInputFactory.NewInstance().CreateXMLEventReader(new StringReader(xml)));
            writer.Close();
            Assert.That(output.ToString(), Is.EqualTo("<?xml version=\"1.0\"?><p:r xmlns:p=\"urn:p\" a=\"1\"><!--c--><e></e>text<?pi d?></p:r>"));
        }

        [Test]
        public void WritesToCallersXmlWriter()
        {
            var output = new StringBuilder();
            using (XmlWriter xml = XmlWriter.Create(output, new XmlWriterSettings { OmitXmlDeclaration = true }))
            {
                XMLStreamWriter writer = new XmlWriterOutputFactory().CreateXMLStreamWriter(xml);
                writer.WriteStartElement("r");
                writer.WriteCharacters("x");
                writer.WriteEndElement();
                writer.Close();
            }
            Assert.That(output.ToString(), Is.EqualTo("<r>x</r>"));
        }
    }
}
