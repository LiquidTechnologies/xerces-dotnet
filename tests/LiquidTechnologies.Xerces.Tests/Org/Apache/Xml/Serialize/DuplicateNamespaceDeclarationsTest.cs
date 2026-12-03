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
// (org/apache/xml/serialize/DuplicateNamespaceDeclarationsTest.java, commit d1046958).

using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xml.Serialize
{
    /// <summary>
    /// Regression test for XERCESJ-793. When the serializer is used in content
    /// handler mode, multiple prefixes bound to the same namespace URI must all be
    /// serialized. Otherwise the output is not namespace well-formed.
    /// </summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class DuplicateNamespaceDeclarationsTest
    {
        private string savedConfiguration;

        [SetUp]
        public void UseConfiguration()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11);
        }

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        private static readonly string XMLNS_URI = "http://www.w3.org/2000/xmlns/";

        private static readonly string URL_URI = "http://url";

        [Test]

        public void TestNamespaceDeclarationsInAttributes()
        {
            StringWriter writer = new StringWriter();
            XMLSerializer serializer = new XMLSerializer(writer, null);
            serializer.SetNamespaces(true);
            serializer.StartDocument();

            AttributesImpl attrs = new AttributesImpl();
            attrs.AddAttribute(XMLNS_URI, "ns1", "xmlns:ns1", "CDATA", URL_URI);
            attrs.AddAttribute(XMLNS_URI, "ns2", "xmlns:ns2", "CDATA", URL_URI);
            attrs.AddAttribute(XMLNS_URI, "ns3", "xmlns:ns3", "CDATA", "http://otherurl");
            attrs.AddAttribute(URL_URI, "attr1", "ns1:attr1", "CDATA", "value1");
            attrs.AddAttribute(URL_URI, "attr2", "ns2:attr2", "CDATA", "value2");

            serializer.StartElement(null, "root", "root", attrs);
            serializer.EndElement(null, "root", "root");
            serializer.EndDocument();

            CheckResult(writer.ToString());
        }

        [Test]

        public void TestNamespaceDeclarationsFromPrefixMapping()
        {
            StringWriter writer = new StringWriter();
            XMLSerializer serializer = new XMLSerializer(writer, null);
            serializer.SetNamespaces(true);
            serializer.StartDocument();

            serializer.StartPrefixMapping("ns1", URL_URI);
            serializer.StartPrefixMapping("ns2", URL_URI);

            AttributesImpl attrs = new AttributesImpl();
            attrs.AddAttribute(URL_URI, "attr1", "ns1:attr1", "CDATA", "value1");
            attrs.AddAttribute(URL_URI, "attr2", "ns2:attr2", "CDATA", "value2");

            serializer.StartElement(null, "root", "root", attrs);
            serializer.EndElement(null, "root", "root");
            serializer.EndDocument();

            CheckResult(writer.ToString());
        }

        private void CheckResult(string xml)
        {
            DOMParser parser = new DOMParser();
            parser.SetFeature("http://xml.org/sax/features/namespaces", true);
            parser.Parse(new InputSource(new StringReader(xml)));
            Document document = parser.Document;

            Element root = document.DocumentElement;
            Attr attr1 = root.GetAttributeNodeNS(URL_URI, "attr1");
            Attr attr2 = root.GetAttributeNodeNS(URL_URI, "attr2");
            ClassicAssert.IsNotNull(attr1, "Missing ns1:attr1 in " + xml);
            ClassicAssert.IsNotNull(attr2, "Missing ns2:attr2 in " + xml);
            ClassicAssert.AreEqual("ns1", attr1.Prefix);
            ClassicAssert.AreEqual("ns2", attr2.Prefix);
        }
    }
}
