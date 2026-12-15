/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of XmlDocument <-> Xerces DOM copying (LiquidTechnologies.Xerces.SystemXml).

using System.IO;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.SystemXml;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class XmlDocumentConverterTest
    {
        private const string DOCUMENT =
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
            + "<!DOCTYPE p:r [<!ENTITY e \"entity <b>bold</b>\">]>"
            + "<!--before--><p:r a=\"1\" p:b=\"2\" xmlns=\"urn:d\" xmlns:p=\"urn:p\">"
            + " text &e;<![CDATA[<cdata>]]><?pi data?><c><!--inner--></c>"
            + "</p:r>";

        private static Document ParseWithXerces(string xml)
        {
            var parser = new DOMParser();
            parser.Parse(new InputSource(new StringReader(xml)));
            return parser.Document;
        }

        private static XmlDocument LoadXmlDocument(string xml)
        {
            var document = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            document.LoadXml(xml); // keeps entity references, as XmlDocument.Load(path) does
            return document;
        }

        [Test]
        public void XercesToXmlDocument()
        {
            XmlDocument document = XmlDocumentConverter.ToXmlDocument(ParseWithXerces(DOCUMENT));
            Assert.That(document.FirstChild, Is.InstanceOf<XmlDeclaration>());
            Assert.That(((XmlDeclaration)document.FirstChild).Encoding, Is.EqualTo("UTF-8"));
            Assert.That(((XmlDeclaration)document.FirstChild).Standalone, Is.EqualTo("yes"));
            Assert.That(document.DocumentType.Name, Is.EqualTo("p:r"));

            XmlElement root = document.DocumentElement;
            Assert.That(root.LocalName, Is.EqualTo("r"));
            Assert.That(root.NamespaceURI, Is.EqualTo("urn:p"));
            Assert.That(root.GetAttribute("b", "urn:p"), Is.EqualTo("2"));
            Assert.That(root.GetAttribute("a"), Is.EqualTo("1"));
            Assert.That(root.InnerText, Is.EqualTo(" text entity bold<cdata>"));
            Assert.That(root["c", "urn:d"], Is.Not.Null);
            Assert.That(root.SelectSingleNode("processing-instruction('pi')").Value, Is.EqualTo("data"));
            Assert.That(document.ChildNodes[2].NodeType, Is.EqualTo(XmlNodeType.Comment));
        }

        [Test]
        public void XmlDocumentToXerces()
        {
            Document document = XmlDocumentConverter.ToXercesDocument(LoadXmlDocument(DOCUMENT));
            Assert.That(document.XmlEncoding, Is.EqualTo("UTF-8"));
            Assert.That(document.XmlStandalone, Is.True);
            Assert.That(document.Doctype.Name, Is.EqualTo("p:r"));
            Assert.That(document.Doctype.Entities.GetNamedItem("e"), Is.Not.Null);

            Element root = document.DocumentElement;
            Assert.That(root.LocalName, Is.EqualTo("r"));
            Assert.That(root.NamespaceURI, Is.EqualTo("urn:p"));
            Assert.That(root.GetAttributeNS("urn:p", "b"), Is.EqualTo("2"));
            Assert.That(root.LookupNamespaceURI(null), Is.EqualTo("urn:d"));
            Assert.That(root.TextContent, Is.EqualTo(" text entity bold<cdata>"));

            Node reference = root.FirstChild.NextSibling;
            Assert.That(reference.NodeType, Is.EqualTo(NodeConstants.ENTITY_REFERENCE_NODE));
            Assert.That(reference.TextContent, Is.EqualTo("entity bold"));
            Element c = (Element)root.GetElementsByTagNameNS("urn:d", "c").Item(0);
            Assert.That(c, Is.Not.Null);
            Assert.That(c.FirstChild.NodeType, Is.EqualTo(NodeConstants.COMMENT_NODE));
        }

        // DOCUMENT's attributes are in name order: a Xerces element keeps its attributes sorted by name
        [Test]
        public void RoundTripKeepsMarkup()
        {
            XmlDocument original = LoadXmlDocument(DOCUMENT);
            XmlDocument copy = XmlDocumentConverter.ToXmlDocument(XmlDocumentConverter.ToXercesDocument(original));
            Assert.That(copy.OuterXml, Is.EqualTo(original.OuterXml));
        }

        [Test]
        public void CopiesSingleNodes()
        {
            XmlDocument target = new XmlDocument();
            Document source = ParseWithXerces("<r xmlns:q='urn:q'><q:e q:a='1'>x</q:e></r>");
            XmlNode element = XmlDocumentConverter.ToXmlNode(source.DocumentElement.FirstChild, target);
            Assert.That(element.OuterXml, Is.EqualTo("<q:e q:a=\"1\" xmlns:q=\"urn:q\">x</q:e>"));

            XmlDocument xml = LoadXmlDocument("<r><e>y</e></r>");
            Node node = XmlDocumentConverter.ToXercesNode(xml.DocumentElement.FirstChild, source);
            Assert.That(node.NodeName, Is.EqualTo("e"));
            Assert.That(node.OwnerDocument, Is.SameAs(source));
            Assert.That(node.ParentNode, Is.Null);
        }

        [Test]
        public void XercesValidatesConvertedXmlDocument()
        {
            Validator validator = new XMLSchemaFactory().NewSchema(new StreamSource(new StringReader(
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='root' type='xs:int'/></xs:schema>")))
                .NewValidator();
            validator.Validate(new DOMSource(XmlDocumentConverter.ToXercesDocument(LoadXmlDocument("<root>5</root>"))));
            Assert.Throws<SAXParseException>(() =>
                validator.Validate(new DOMSource(XmlDocumentConverter.ToXercesDocument(LoadXmlDocument("<root>five</root>")))));
        }
    }
}
