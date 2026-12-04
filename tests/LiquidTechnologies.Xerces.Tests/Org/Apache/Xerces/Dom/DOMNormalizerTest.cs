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
// (org/apache/xerces/dom/DOMNormalizerTest.java, commit d1046958).

using System;
using System.Text;
using System.Collections.Generic;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Jaxp;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom
{
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class DOMNormalizerTest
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

        private readonly List<string> errors = new List<string>();

        [Test]
        public void TestValidatesNestedEntityElementsAgainstDtd()
        {
            Document document = Parse("<!DOCTYPE root [<!ELEMENT root (item)>"
                    + "<!ELEMENT item (#PCDATA)><!ENTITY inner '<item>value</item>'>"
                    + "<!ENTITY outer '&inner;'>]><root>&outer;</root>");
            Node outer = document.DocumentElement.FirstChild;
            Node inner = outer.FirstChild;
            Node item = inner.FirstChild;

            Normalize(document, true);

            ClassicAssert.IsTrue(errors.JavaIsEmpty(), "[" + string.Join(", ", errors) + "]" /* PORT: Java List.toString */);
            ClassicAssert.AreEqual(NodeConstants.ENTITY_REFERENCE_NODE, outer.NodeType);
            ClassicAssert.AreEqual(NodeConstants.ENTITY_REFERENCE_NODE, inner.NodeType);
            ClassicAssert.AreSame(outer, document.DocumentElement.FirstChild);
            ClassicAssert.AreSame(inner, outer.FirstChild);
            ClassicAssert.AreSame(item, inner.FirstChild);
            ClassicAssert.AreEqual("value", item.TextContent);
        }

        [Test]
        public void TestSchemaValidationKeepsReplacementContentReadOnly()
        {
            string schema = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
                    + "<xs:element name='root'><xs:complexType><xs:sequence>"
                    + "<xs:element name='item' minOccurs='2' maxOccurs='2'><xs:complexType><xs:simpleContent>"
                    + "<xs:extension base='xs:QName'><xs:attribute name='status' default='new'/>"
                    + "</xs:extension></xs:simpleContent></xs:complexType></xs:element>"
                    + "</xs:sequence></xs:complexType></xs:element></xs:schema>";
            Document document = Parse("<!DOCTYPE root [<!ENTITY content "
                    + "'<item xmlns:t=\"urn:test\"><![CDATA[t:value]]></item>'>]>"
                    + "<root>&content;<item>plain</item></root>");
            Node reference = document.DocumentElement.FirstChild;
            Element retainedItem = (Element) reference.FirstChild;
            Node cdata = retainedItem.FirstChild;
            Element sibling = (Element) reference.NextSibling;

            string schemaFile = Path.Combine(Path.GetTempPath(), "dom-normalizer" + Guid.NewGuid().ToString("N") + ".xsd");
            try {
                File.WriteAllBytes(schemaFile, Encoding.UTF8.GetBytes(schema));
                DOMConfiguration config = document.DomConfig;
                config.SetParameter("schema-type", XMLConstants.W3C_XML_SCHEMA_NS_URI);
                config.SetParameter("schema-location", new Uri(schemaFile).AbsoluteUri);
                config.SetParameter("cdata-sections", false);
                Normalize(document, true);
            }
            finally {
                File.Delete(schemaFile);
            }

            ClassicAssert.IsTrue(errors.JavaIsEmpty(), "[" + string.Join(", ", errors) + "]" /* PORT: Java List.toString */);
            ClassicAssert.IsFalse(retainedItem.HasAttribute("status"));
            ClassicAssert.AreSame(cdata, retainedItem.FirstChild);
            ClassicAssert.AreEqual(NodeConstants.CDATA_SECTION_NODE, cdata.NodeType);
            ClassicAssert.AreEqual("new", sibling.GetAttribute("status"));
        }

        [Test]
        public void TestChecksEntityTextForWellFormednessWithoutValidation()
        {
            Document document = Parse("<!DOCTYPE root [<!ENTITY content 'initial'>]>"
                    + "<root>&content;</root>");
            EntityReferenceImpl reference = (EntityReferenceImpl) document.DocumentElement.FirstChild;
            reference.SetReadOnly(false, true);
            Node text = reference.FirstChild;
            text.NodeValue = "invalid\u0000text";
            reference.SetReadOnly(true, true);

            Normalize(document, false);

            ClassicAssert.IsTrue(errors.Contains("wf-invalid-character"), "[" + string.Join(", ", errors) + "]" /* PORT: Java List.toString */);
            ClassicAssert.AreSame(text, reference.FirstChild);
        }

        private Document Parse(string xml)
        {
            DocumentBuilderFactoryImpl factory = new DocumentBuilderFactoryImpl();
            factory.IsNamespaceAware = true;
            factory.IsExpandEntityReferences = false;
            return factory.NewDocumentBuilder().Parse(new InputSource(new StringReader(xml)));
        }

        private void Normalize(Document document, bool validate)
        {
            DOMConfiguration configuration = document.DomConfig;
            configuration.SetParameter("entities", true);
            configuration.SetParameter("well-formed", true);
            configuration.SetParameter("validate", validate);
            configuration.SetParameter("error-handler", new RecordingErrorHandler(this));
            document.NormalizeDocument();
        }

        /// <summary>PORT: Java anonymous DOMErrorHandler recording each error's type.</summary>
        private sealed class RecordingErrorHandler : DOMErrorHandler
        {
            private readonly DOMNormalizerTest outer;

            internal RecordingErrorHandler(DOMNormalizerTest outer)
            {
                this.outer = outer;
            }

            public bool HandleError(DOMError error)
            {
                outer.errors.Add(error.Type);
                return true;
            }
        }
    }
}
