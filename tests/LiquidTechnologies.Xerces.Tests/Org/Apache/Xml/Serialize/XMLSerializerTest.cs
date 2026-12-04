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
// (org/apache/xml/serialize/XMLSerializerTest.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Jaxp;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xml.Serialize
{
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class XMLSerializerTest
    {
        private string savedConfiguration;

        [SetUp]
        public void UseConfiguration()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11); // PORT: the parsers name XIncludeAwareParserConfiguration (Phase 8)
        }

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [Test]
        public void TestEmptyAttributeQNameUsesNonemptyPrefixForElementNamespace()
        {
            Element root = SerializeAttribute(true);
            ClassicAssert.AreEqual("urn:test", root.NamespaceURI);
            ClassicAssert.AreEqual("v", root.GetAttributeNS("urn:test", "id"));
            ClassicAssert.AreEqual("p", root.GetAttributeNodeNS("urn:test", "id").Prefix);
            ClassicAssert.AreEqual("plain", root.GetAttributeNS(null, "unqualified"));
        }

        [Test]

        public void TestEmptyAttributeQNameGetsPrefixWithOnlyDefaultNamespace()
        {
            Element root = SerializeAttribute(false);
            ClassicAssert.AreEqual("urn:test", root.NamespaceURI);
            ClassicAssert.AreEqual("v", root.GetAttributeNS("urn:test", "id"));
            ClassicAssert.IsNotNull(root.GetAttributeNodeNS("urn:test", "id").Prefix);
        }

        private Element SerializeAttribute(bool declarePrefix)
        {
            StringWriter writer = new StringWriter();
            XMLSerializer serializer = new XMLSerializer(writer, new OutputFormat("xml", "UTF-8", false));
            serializer.StartDocument();
            serializer.StartPrefixMapping("", "urn:test");
            if (declarePrefix) {
                serializer.StartPrefixMapping("p", "urn:test");
            }
            AttributesImpl attributes = new AttributesImpl();
            attributes.AddAttribute("urn:test", "id", "", "CDATA", "v");
            attributes.AddAttribute("", "unqualified", "", "CDATA", "plain");
            serializer.StartElement("urn:test", "root", "root", attributes);
            serializer.EndElement("urn:test", "root", "root");
            serializer.EndDocument();

            DocumentBuilderFactory factory = new DocumentBuilderFactoryImpl();
            factory.IsNamespaceAware = true;
            return factory.NewDocumentBuilder().Parse(new InputSource(new StringReader(writer.ToString())))
                    .DocumentElement;
        }
    }
}
