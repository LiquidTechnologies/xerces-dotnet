/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of the System.Xml-backed StAX reader (LiquidTechnologies.Xerces.SystemXml).

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.SystemXml.Stax;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class StaxReaderTest
    {
        private const string DOCUMENT =
            "<?xml version='1.0' encoding='UTF-8' standalone='yes'?>"
            + "<!DOCTYPE r [<!ENTITY e 'entity'>]>"
            + "<p:r xmlns:p='urn:p' xmlns='urn:d' a='1' p:b='2'>"
            + "text &e;<![CDATA[<cdata>]]><!--comment--><?pi data?><empty/><c>child</c>"
            + "</p:r>";

        private static XMLStreamReader Reader(string xml)
        {
            return XMLInputFactory.NewInstance().CreateXMLStreamReader(new StringReader(xml));
        }

        [Test]
        public void NewInstanceDefaultsToSystemXmlFactories()
        {
            Assert.That(XMLInputFactory.NewInstance(), Is.InstanceOf<XmlReaderInputFactory>());
            Assert.That(XMLOutputFactory.NewInstance(), Is.InstanceOf<XmlWriterOutputFactory>());
        }

        [Test]
        public void ReportsStaxEvents()
        {
            XMLStreamReader reader = Reader(DOCUMENT);
            Assert.That(reader.EventType, Is.EqualTo(XMLStreamConstants.START_DOCUMENT));
            Assert.That(reader.Version, Is.EqualTo("1.0"));
            Assert.That(reader.CharacterEncodingScheme, Is.EqualTo("UTF-8"));
            Assert.That(reader.StandaloneSet(), Is.True);
            Assert.That(reader.IsStandalone, Is.True);

            var events = new List<int>();
            while (reader.HasNext())
            {
                events.Add(reader.Next());
            }
            Assert.That(events, Is.EqualTo(new[]
            {
                XMLStreamConstants.DTD,
                XMLStreamConstants.START_ELEMENT,
                XMLStreamConstants.CHARACTERS, // the text and the replaced entity, merged by XmlReader
                XMLStreamConstants.CDATA,
                XMLStreamConstants.COMMENT,
                XMLStreamConstants.PROCESSING_INSTRUCTION,
                XMLStreamConstants.START_ELEMENT,
                XMLStreamConstants.END_ELEMENT,
                XMLStreamConstants.START_ELEMENT,
                XMLStreamConstants.CHARACTERS,
                XMLStreamConstants.END_ELEMENT,
                XMLStreamConstants.END_ELEMENT,
                XMLStreamConstants.END_DOCUMENT,
            }));
        }

        [Test]
        public void PrologWhitespaceIsSpace()
        {
            XMLStreamReader reader = Reader("<?xml version='1.0'?>\n<!DOCTYPE r>\n<r/>\n");
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.SPACE));
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.DTD));
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.SPACE));
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.START_ELEMENT));
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.END_ELEMENT));
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.SPACE));
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.END_DOCUMENT));
        }

        [Test]
        public void NextTagRejectsDtd()
        {
            XMLStreamReader reader = Reader(DOCUMENT);
            Assert.Throws<XMLStreamException>(() => reader.NextTag());
        }

        [Test]
        public void SeparatesNamespacesFromAttributes()
        {
            XMLStreamReader reader = Reader(DOCUMENT);
            reader.Next(); // DTD
            Assert.That(reader.NextTag(), Is.EqualTo(XMLStreamConstants.START_ELEMENT));
            Assert.That(reader.LocalName, Is.EqualTo("r"));
            Assert.That(reader.Prefix, Is.EqualTo("p"));
            Assert.That(reader.NamespaceURI, Is.EqualTo("urn:p"));

            Assert.That(reader.NamespaceCount, Is.EqualTo(2));
            var namespaces = new Dictionary<string, string>();
            for (int i = 0; i < reader.NamespaceCount; i++)
            {
                namespaces[reader.GetNamespacePrefix(i) ?? ""] = reader.GetNamespaceURI(i);
            }
            Assert.That(namespaces["p"], Is.EqualTo("urn:p"));
            Assert.That(namespaces[""], Is.EqualTo("urn:d"));

            Assert.That(reader.AttributeCount, Is.EqualTo(2));
            Assert.That(reader.GetAttributeValue("", "a"), Is.EqualTo("1"));
            Assert.That(reader.GetAttributeValue("urn:p", "b"), Is.EqualTo("2"));
            Assert.That(reader.NamespaceContext.GetNamespaceURI("p"), Is.EqualTo("urn:p"));
            Assert.That(reader.GetNamespaceURI(""), Is.EqualTo("urn:d"));
        }

        [Test]
        public void ReadsTextAndMarkup()
        {
            XMLStreamReader reader = Reader(DOCUMENT);
            reader.Next();
            Assert.That(reader.EventType, Is.EqualTo(XMLStreamConstants.DTD));
            Assert.That(reader.Text, Does.Contain("<!DOCTYPE r"));
            Assert.That(reader.Text, Does.Contain("<!ENTITY e 'entity'>"));

            reader.NextTag();
            reader.Next();
            Assert.That(reader.Text, Is.EqualTo("text entity"));
            reader.Next();
            Assert.That(reader.Text, Is.EqualTo("<cdata>"));
            reader.Next();
            Assert.That(reader.Text, Is.EqualTo("comment"));
            reader.Next();
            Assert.That(reader.PITarget, Is.EqualTo("pi"));
            Assert.That(reader.PIData, Is.EqualTo("data"));
            reader.Next();
            Assert.That(reader.LocalName, Is.EqualTo("empty"));
            Assert.That(reader.NamespaceURI, Is.EqualTo("urn:d"));
            reader.Next();
            Assert.That(reader.IsEndElement, Is.True);
            Assert.That(reader.LocalName, Is.EqualTo("empty"));
            reader.NextTag();
            Assert.That(reader.GetElementText(), Is.EqualTo("child"));
            Assert.That(reader.IsEndElement, Is.True);
        }

        [Test]
        public void CoalescingMergesText()
        {
            XMLInputFactory factory = XMLInputFactory.NewInstance();
            factory.SetProperty(XMLInputFactory.IS_COALESCING, true);
            XMLStreamReader reader = factory.CreateXMLStreamReader(new StringReader("<r>a<![CDATA[b]]>c</r>"));
            reader.NextTag();
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.CHARACTERS));
            Assert.That(reader.Text, Is.EqualTo("abc"));
            Assert.That(reader.Next(), Is.EqualTo(XMLStreamConstants.END_ELEMENT));
        }

        [Test]
        public void ReportsLocations()
        {
            XMLStreamReader reader = Reader("<r>\n  <c/>\n</r>");
            reader.NextTag();
            Assert.That(reader.Location.LineNumber, Is.EqualTo(1));
            reader.NextTag();
            Assert.That(reader.LocalName, Is.EqualTo("c"));
            Assert.That(reader.Location.LineNumber, Is.EqualTo(2));
        }

        [Test]
        public void MalformedDocumentThrowsXmlStreamException()
        {
            XMLStreamReader reader = Reader("<r><c></r>");
            Assert.Throws<XMLStreamException>(() =>
            {
                while (reader.HasNext())
                {
                    reader.Next();
                }
            });
        }

        [Test]
        public void RejectsUnsupportedPropertyValues()
        {
            XMLInputFactory factory = XMLInputFactory.NewInstance();
            Assert.Throws<ArgumentException>(() => factory.SetProperty(XMLInputFactory.IS_VALIDATING, true));
            Assert.Throws<ArgumentException>(() => factory.SetProperty(XMLInputFactory.IS_NAMESPACE_AWARE, false));
            Assert.Throws<ArgumentException>(() => factory.SetProperty("urn:unknown", true));
            Assert.That(factory.IsPropertySupported(XMLInputFactory.IS_COALESCING), Is.True);
            Assert.That(factory.GetProperty(XMLInputFactory.SUPPORT_DTD), Is.EqualTo(true));
        }

        [Test]
        public void ReadsSubtreeOfPositionedXmlReader()
        {
            using (XmlReader xml = XmlReader.Create(new StringReader("<a><b x='1'><c/></b><d/></a>")))
            {
                xml.ReadToDescendant("b");
                var reader = new XmlReaderStreamReader(xml);
                Assert.That(reader.EventType, Is.EqualTo(XMLStreamConstants.START_DOCUMENT));
                var names = new List<string>();
                while (reader.HasNext())
                {
                    int type = reader.Next();
                    if (type == XMLStreamConstants.START_ELEMENT)
                    {
                        names.Add(reader.LocalName);
                    }
                    else if (type == XMLStreamConstants.END_DOCUMENT)
                    {
                        names.Add("#end");
                    }
                }
                Assert.That(names, Is.EqualTo(new[] { "b", "c", "#end" }));
            }
        }

        [Test]
        public void EventReaderPeeksAndReadsElementText()
        {
            XMLEventReader reader = XMLInputFactory.NewInstance().CreateXMLEventReader(new StringReader("<r><c>text</c></r>"));
            Assert.That(reader.NextEvent().IsStartDocument, Is.True);
            Assert.That(reader.Peek().IsStartElement, Is.True);
            XMLEvent r = reader.NextTag();
            Assert.That(r.AsStartElement().Name.LocalPart, Is.EqualTo("r"));
            XMLEvent c = reader.NextTag();
            Assert.That(c.AsStartElement().Name.LocalPart, Is.EqualTo("c"));
            Assert.That(reader.Peek().IsCharacters, Is.True);
            Assert.That(reader.GetElementText(), Is.EqualTo("text"));
            Assert.That(reader.NextEvent().IsEndElement, Is.True);
            Assert.That(reader.NextEvent().IsEndDocument, Is.True);
            Assert.That(reader.HasNext(), Is.False);
        }

        [Test]
        public void FiltersEvents()
        {
            XMLInputFactory factory = XMLInputFactory.NewInstance();
            XMLStreamReader stream = factory.CreateFilteredReader(
                factory.CreateXMLStreamReader(new StringReader("<r><a/>x<b/></r>")), new StartElements());
            var names = new List<string>();
            while (true)
            {
                if (stream.IsStartElement)
                {
                    names.Add(stream.LocalName);
                }
                if (!stream.HasNext())
                {
                    break;
                }
                stream.Next();
            }
            Assert.That(names, Is.EqualTo(new[] { "r", "a", "b" }));

            XMLEventReader events = factory.CreateFilteredReader(
                factory.CreateXMLEventReader(new StringReader("<r><a/>x<b/></r>")), new StartElements());
            names.Clear();
            while (events.HasNext())
            {
                names.Add(events.NextEvent().AsStartElement().Name.LocalPart);
            }
            Assert.That(names, Is.EqualTo(new[] { "r", "a", "b" }));
        }

        [Test]
        public void ValidatesXmlReaderSource()
        {
            Validator validator = new XMLSchemaFactory().NewSchema(new StreamSource(new StringReader(
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='root' type='xs:int'/></xs:schema>")))
                .NewValidator();
            using (XmlReader valid = XmlReader.Create(new StringReader("<root>12</root>")))
            {
                validator.Validate(new XmlReaderSource(valid));
            }
            using (XmlReader invalid = XmlReader.Create(new StringReader("<root>twelve</root>")))
            {
                Assert.Throws<SAXParseException>(() => validator.Validate(new XmlReaderSource(invalid)));
            }
        }

        [Test]
        public void StaxSourceFromEventReaderValidates()
        {
            Validator validator = new XMLSchemaFactory().NewSchema(new StreamSource(new StringReader(
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='root' type='xs:int'/></xs:schema>")))
                .NewValidator();
            XMLEventReader reader = XMLInputFactory.NewInstance().CreateXMLEventReader(new StringReader("<root>x</root>"));
            Assert.Throws<SAXParseException>(() => validator.Validate(new StAXSource(reader)));
        }

        private sealed class StartElements : StreamFilter, EventFilter
        {
            public bool Accept(XMLStreamReader reader)
            {
                return reader.IsStartElement;
            }

            public bool Accept(XMLEvent @event)
            {
                return @event.IsStartElement;
            }
        }
    }
}
