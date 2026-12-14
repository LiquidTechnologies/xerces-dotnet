/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of the XmlResolver <-> Xerces resolver adapters (LiquidTechnologies.Xerces.SystemXml).

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.SystemXml;
using LiquidTechnologies.Xerces.SystemXml.Stax;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class ResolverAdapterTest
    {
        private const string ENTITY_RESOLVER = "http://apache.org/xml/properties/internal/entity-resolver";

        private const string INCLUDING_SCHEMA =
            "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
            + "<xs:include schemaLocation='http://example.test/inc.xsd'/>"
            + "<xs:element name='root' type='T'/></xs:schema>";

        private const string INCLUDED_SCHEMA =
            "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:simpleType name='T'>"
            + "<xs:restriction base='xs:int'/></xs:simpleType></xs:schema>";

        /// <summary>A System.Xml resolver serving fixed documents.</summary>
        private sealed class MapResolver : XmlResolver
        {
            private readonly Dictionary<string, string> fDocuments = new Dictionary<string, string>();

            internal readonly List<string> Requests = new List<string>();

            internal MapResolver Add(string uri, string content)
            {
                fDocuments[uri] = content;
                return this;
            }

            public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
            {
                Requests.Add(absoluteUri.AbsoluteUri);
                if (!fDocuments.TryGetValue(absoluteUri.AbsoluteUri, out string content))
                {
                    throw new FileNotFoundException(absoluteUri.AbsoluteUri);
                }
                return new MemoryStream(Encoding.UTF8.GetBytes(content));
            }
        }

        /// <summary>A Xerces resolver serving fixed documents as character streams.</summary>
        private sealed class MapEntityResolver : XMLEntityResolver
        {
            private readonly Dictionary<string, string> fDocuments = new Dictionary<string, string>();

            internal MapEntityResolver Add(string uri, string content)
            {
                fDocuments[uri] = content;
                return this;
            }

            public XMLInputSource ResolveEntity(XMLResourceIdentifier resourceIdentifier)
            {
                return fDocuments.TryGetValue(resourceIdentifier.ExpandedSystemId, out string content)
                    ? new XMLInputSource(resourceIdentifier.PublicId, resourceIdentifier.ExpandedSystemId, null, new StringReader(content), null)
                    : null;
            }
        }

        private sealed class MapResourceResolver : LSResourceResolver
        {
            public LSInput ResolveResource(string type, string namespaceURI, string publicId, string systemId, string baseURI)
            {
                return systemId == "http://example.test/e.ent" ? new DOMInputImpl(publicId, systemId, baseURI, "resource", null) : null;
            }
        }

        [Test]
        public void XercesParserResolvesWithXmlResolver()
        {
            var resolver = new MapResolver().Add("http://example.test/e.xml", "<x>hi</x>");
            var parser = new DOMParser();
            parser.SetProperty(ENTITY_RESOLVER, new XmlResolverEntityResolver(resolver));
            parser.Parse(new InputSource(new StringReader(
                "<!DOCTYPE r [<!ENTITY e SYSTEM 'http://example.test/e.xml'>]><r>&e;</r>")));
            Assert.That(parser.Document.DocumentElement.TextContent, Is.EqualTo("hi"));
            Assert.That(resolver.Requests, Is.EqualTo(new[] { "http://example.test/e.xml" }));
        }

        [Test]
        public void PreloadedResolverTextEntries()
        {
            // XmlPreloadedResolver gives string entries as UTF-16 streams without a byte order mark; the
            // adapter asks it for text instead
            var resolver = new System.Xml.Resolvers.XmlPreloadedResolver();
            resolver.Add(new System.Uri("http://example.test/e.dtd"), "<!ELEMENT r (#PCDATA)><!ENTITY e 'café'>");
            resolver.Add(new System.Uri("http://example.test/b.ent"), System.Text.Encoding.UTF8.GetBytes("bytes é"));
            var parser = new DOMParser();
            parser.SetProperty(ENTITY_RESOLVER, new XmlResolverEntityResolver(resolver));
            parser.Parse(new InputSource(new StringReader(
                "<!DOCTYPE r SYSTEM 'http://example.test/e.dtd' [<!ENTITY b SYSTEM 'http://example.test/b.ent'>]><r>&e; &b;</r>")));
            Assert.That(parser.Document.DocumentElement.TextContent, Is.EqualTo("café bytes é"));
        }

        [Test]
        public void RelativeSystemIdResolvesAgainstBase()
        {
            var resolver = new MapResolver().Add("http://example.test/dir/e.xml", "<x>rel</x>");
            var parser = new DOMParser();
            parser.SetProperty(ENTITY_RESOLVER, new XmlResolverEntityResolver(resolver));
            var input = new InputSource(new StringReader("<!DOCTYPE r [<!ENTITY e SYSTEM 'e.xml'>]><r>&e;</r>"));
            input.SystemId = "http://example.test/dir/doc.xml";
            parser.Parse(input);
            Assert.That(parser.Document.DocumentElement.TextContent, Is.EqualTo("rel"));
        }

        [Test]
        public void SchemaFactoryResolvesIncludesWithXmlResolver()
        {
            var resolver = new MapResolver().Add("http://example.test/inc.xsd", INCLUDED_SCHEMA);
            var factory = new XMLSchemaFactory();
            factory.ResourceResolver = new XmlResolverEntityResolver(resolver);
            Validator validator = factory.NewSchema(new StreamSource(new StringReader(INCLUDING_SCHEMA))).NewValidator();
            validator.Validate(new StreamSource(new StringReader("<root>1</root>")));
            Assert.Throws<SAXParseException>(() => validator.Validate(new StreamSource(new StringReader("<root>x</root>"))));
        }

        [Test]
        public void SchemaLoadsFromXmlReader()
        {
            const string schema = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:simpleType name='T'>"
                + "<xs:restriction base='xs:int'/></xs:simpleType><xs:element name='root' type='T'/></xs:schema>";
            using (XmlReader xsd = XmlReader.Create(new StringReader(schema)))
            {
                Validator validator = new XMLSchemaFactory().NewSchema(new XmlReaderSource(xsd)).NewValidator();
                validator.Validate(new StreamSource(new StringReader("<root>1</root>")));
                Assert.Throws<SAXParseException>(() => validator.Validate(new StreamSource(new StringReader("<root>x</root>"))));
            }
        }

        [Test]
        public void XmlReaderResolvesWithXercesEntityResolver()
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Parse,
                XmlResolver = new EntityResolverXmlResolver(new MapEntityResolver().Add("http://example.test/e.ent", "entity text")),
            };
            using (XmlReader reader = XmlReader.Create(new StringReader(
                "<!DOCTYPE r [<!ENTITY e SYSTEM 'http://example.test/e.ent'>]><r>&e;</r>"), settings))
            {
                reader.ReadToFollowing("r");
                Assert.That(reader.ReadElementContentAsString(), Is.EqualTo("entity text"));
            }
        }

        [Test]
        public void XmlReaderResolvesWithResourceResolver()
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Parse,
                XmlResolver = new EntityResolverXmlResolver(new MapResourceResolver()),
            };
            using (XmlReader reader = XmlReader.Create(new StringReader(
                "<!DOCTYPE r [<!ENTITY e SYSTEM 'http://example.test/e.ent'>]><r>&e;</r>"), settings))
            {
                reader.ReadToFollowing("r");
                Assert.That(reader.ReadElementContentAsString(), Is.EqualTo("resource"));
            }
        }
    }
}
