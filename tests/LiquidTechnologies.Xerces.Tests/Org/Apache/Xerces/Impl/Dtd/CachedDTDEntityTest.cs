/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *      http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/impl/dtd/CachedDTDEntityTest.java, commit d1046958).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Dtd
{
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class CachedDTDEntityTest
    {
        private const string DTD = "<!ELEMENT root (#PCDATA)><!ENTITY sample \"123\">";
        private const string XML =
            "<?xml version=\"1.0\"?><!DOCTYPE root SYSTEM \"root.dtd\"><root>&sample;</root>";

        private string savedConfiguration;

        [SetUp]
        public void SetUp()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Dtd);
        }

        [TearDown]
        public void TearDown()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [Test]
        public void TestInternalEntityResolvedWithCachedDTD()
        {
            AssertEntityValues(XML, "123", XML, "123");
        }

        [Test]
        public void TestDocumentInternalSubsetTakesPrecedence()
        {
            string xmlWithInternalSubset =
                "<!DOCTYPE root SYSTEM \"root.dtd\" [<!ENTITY sample \"local\">]><root>&sample;</root>";
            AssertEntityValues(XML, "123", xmlWithInternalSubset, "local");
            AssertEntityValues(xmlWithInternalSubset, "local", XML, "123");
        }

        [Test]
        public void TestCachedDTDRespectsDisabledExternalGeneralEntities()
        {
            const string dtd = "<!ELEMENT root (#PCDATA)><!ENTITY sample SYSTEM 'sample.txt'>";
            int[] requests = new int[2];
            EntityResolver resolver = new Resolver((publicId, systemId) =>
            {
                if (systemId.EndsWith("/root.dtd", StringComparison.Ordinal))
                {
                    requests[0]++;
                    return Source(dtd, systemId);
                }
                if (systemId.EndsWith("/sample.txt", StringComparison.Ordinal))
                {
                    requests[1]++;
                    return Source("external text", systemId);
                }
                throw new SAXException("Unexpected system ID: " + systemId);
            });

            XMLGrammarPoolImpl grammarPool = new XMLGrammarPoolImpl();
            SAXParser first = ValidatingParser(grammarPool, resolver);
            ClassicAssert.AreEqual("external text", ParseText(first));
            ClassicAssert.AreEqual(1, requests[0]);
            ClassicAssert.AreEqual(1, requests[1]);

            SAXParser second = ValidatingParser(grammarPool, resolver);
            second.SetFeature("http://xml.org/sax/features/external-general-entities", false);
            ClassicAssert.AreEqual("", ParseText(second));
            ClassicAssert.AreEqual(1, requests[0], "The second parse should reuse the DTD");
            ClassicAssert.AreEqual(1, requests[1], "The second parse should skip the external entity");

            second.SetFeature("http://xml.org/sax/features/external-general-entities", true);
            ClassicAssert.AreEqual("external text", ParseText(second));
            ClassicAssert.AreEqual(1, requests[0], "Re-enabling external entities should still reuse the DTD");
            ClassicAssert.AreEqual(2, requests[1]);
        }

        [Test]
        public void TestCachedDTDRestoresParameterEntityReferenceCount()
        {
            const string dtd = "<!ELEMENT root (#PCDATA)><!ENTITY % value 'text'>"
                    + "<!ENTITY % stored '%value;'><!ENTITY sample '%stored;'>";
            int[] dtdRequests = new int[1];
            EntityResolver resolver = new Resolver((publicId, systemId) =>
            {
                if (!systemId.EndsWith("/root.dtd", StringComparison.Ordinal))
                {
                    throw new SAXException("Unexpected system ID: " + systemId);
                }
                dtdRequests[0]++;
                return Source(dtd, systemId);
            });

            XMLGrammarPoolImpl grammarPool = new XMLGrammarPoolImpl();
            SAXParser first = ValidatingParser(grammarPool, resolver);
            ClassicAssert.AreEqual("text", ParseText(first));
            ClassicAssert.AreEqual(1, EntityManager(first).GetParamEntityRefCount("%stored"));

            SAXParser second = ValidatingParser(grammarPool, resolver);
            ClassicAssert.AreEqual("text", ParseText(second));
            ClassicAssert.AreEqual(1, dtdRequests[0], "The second parse should reuse the DTD");
            ClassicAssert.AreEqual(1, EntityManager(second).GetParamEntityRefCount("%stored"));
        }

        private static SAXParser ValidatingParser(XMLGrammarPoolImpl grammarPool, EntityResolver resolver)
        {
            SAXParser parser = new SAXParser(new SymbolTable(), grammarPool);
            parser.SetFeature("http://xml.org/sax/features/validation", true);
            parser.EntityResolver = resolver;
            return parser;
        }

        private static InputSource Source(string text, string systemId)
        {
            InputSource input = new InputSource(new StringReader(text));
            input.SystemId = systemId;
            return input;
        }

        private static string ParseText(SAXParser parser)
        {
            StringBuilder text = new StringBuilder();
            parser.ContentHandler = new TextCollector(text);
            parser.Parse(Source(XML, "file:/cached-dtd/input.xml"));
            return text.ToString();
        }

        private static XMLEntityManager EntityManager(SAXParser parser)
        {
            return (XMLEntityManager) parser.GetProperty("http://apache.org/xml/properties/internal/entity-manager");
        }

        private void AssertEntityValues(string firstXml, string firstValue,
                string secondXml, string secondValue)
        {
            SAXParser parser = new SAXParser();
            parser.SetFeature("http://xml.org/sax/features/validation", true);
            parser.SetProperty("http://apache.org/xml/properties/internal/grammar-pool",
                    new XMLGrammarPoolImpl());
            parser.EntityResolver = new Resolver((publicId, systemId) =>
            {
                if (systemId != null && systemId.EndsWith("root.dtd", StringComparison.Ordinal))
                {
                    InputSource @is = new InputSource(new StringReader(DTD));
                    @is.SystemId = systemId;
                    return @is;
                }
                return null;
            });
            StringBuilder text = new StringBuilder();
            parser.ContentHandler = new TextCollector(text);

            parser.Parse(new InputSource(new StringReader(firstXml)));
            ClassicAssert.AreEqual(firstValue, text.ToString());

            text.Length = 0;
            parser.Parse(new InputSource(new StringReader(secondXml)));
            ClassicAssert.AreEqual(secondValue, text.ToString());
        }

        /// <summary>PORT: Java's anonymous EntityResolver classes.</summary>
        private sealed class Resolver : EntityResolver
        {
            private readonly Func<string, string, InputSource> resolve;

            internal Resolver(Func<string, string, InputSource> resolve)
            {
                this.resolve = resolve;
            }

            public InputSource ResolveEntity(string publicId, string systemId)
            {
                return resolve(publicId, systemId);
            }
        }

        /// <summary>PORT: Java's anonymous DefaultHandler subclasses collecting characters().</summary>
        private sealed class TextCollector : DefaultHandler
        {
            private readonly StringBuilder text;

            internal TextCollector(StringBuilder text)
            {
                this.text = text;
            }

            public override void Characters(char[] ch, int start, int length)
            {
                text.Append(ch, start, length);
            }
        }
    }
}
