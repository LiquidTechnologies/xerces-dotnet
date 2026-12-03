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
// (dom/ids/Test.java, commit d1046958).

using System;
using LiquidTechnologies.Samples.Dom;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests.Dom.Ids
{
    /// <summary>
    /// A simple program to test Document.getElementById() and the management
    /// of ID attributes. Originally based on dom.Counter.
    /// This test takes as input input.xml file
    /// </summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class Test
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

        //
        // Constants
        //
        
        // feature ids
        protected internal static readonly string NAMESPACES_FEATURE_ID = "http://xml.org/sax/features/namespaces";

        protected internal static readonly string VALIDATION_FEATURE_ID = "http://xml.org/sax/features/validation";

        protected internal static readonly string SCHEMA_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/schema";

        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        protected internal static readonly string DEFERRED_DOM_FEATURE_ID = "http://apache.org/xml/features/dom/defer-node-expansion";

        // default settings
        protected internal const string DEFAULT_PARSER_NAME = "dom.wrappers.Xerces";

        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        protected internal static readonly bool DEFAULT_VALIDATION = false;

        protected internal static readonly bool DEFAULT_SCHEMA_VALIDATION = false;

        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        // Xerces specific feature
        protected internal static readonly bool DEFAULT_DEFERRED_DOM = true;

        //
        // Public methods
        //
        [Test]
        public void TestGetElementById()
        {

            ParserWrapper parser = (ParserWrapper)
                JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_NAME));

            parser.SetFeature(NAMESPACES_FEATURE_ID, DEFAULT_NAMESPACES);
            parser.SetFeature(VALIDATION_FEATURE_ID, DEFAULT_VALIDATION);
            parser.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, DEFAULT_SCHEMA_VALIDATION);
            parser.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, DEFAULT_SCHEMA_FULL_CHECKING);

            if (parser is LiquidTechnologies.Samples.Dom.Wrappers.Xerces) {
                parser.SetFeature(DEFERRED_DOM_FEATURE_ID, DEFAULT_DEFERRED_DOM);
            }

            Document doc = null;
            try {
                doc = parser.Parse("tests/dom/ids/input.xml");
            }
            catch (Exception e) {
                e.PrintStackTrace();
                Assert.Fail(e.Message);
            }

            Element el = doc.GetElementById("one.worker");
            ClassicAssert.IsNotNull(el, "el != null");
            Element el2 = doc.GetElementById("one.worker there");
            ClassicAssert.IsNull(el2, "el2 == null");

            if (el != null) {
                ClassicAssert.AreEqual("one.worker", el.GetAttribute("id"), "el.getAttribute(\"id\")");
                el.SetAttribute("id", "my.worker");
                el2 = doc.GetElementById("my.worker");
                ClassicAssert.AreSame(el2, el, "el2 == el");

                el2 = doc.GetElementById("one.worker");
                ClassicAssert.IsNull(el2, "el2 == null");
                el.RemoveAttribute("id");
                el2 = doc.GetElementById("my.worker");
                ClassicAssert.IsNull(el2, "el2 == null");
            }

            // find default id attribute and check its value
            NodeList elementList = doc.GetElementsByTagName("person");
            Element testEmployee = (Element)elementList.Item(1);
            Attr id = testEmployee.GetAttributeNode("id2");
            ClassicAssert.AreEqual("id02", id.NodeValue, "value == 'id02'");

            Element elem = doc.GetElementById("id02");
            ClassicAssert.AreEqual("person", elem.NodeName, "return by id 'id02'");

            // remove default attribute and check on retrieval what its value
            Attr removedAttr = testEmployee.RemoveAttributeNode(id);
            string value = testEmployee.GetAttribute("id2");
            ClassicAssert.AreEqual("default.id", value, "value='default.id'");

            elem = doc.GetElementById("default.id");
            ClassicAssert.IsNotNull(elem, "elem by id 'default.id'");

            elem = doc.GetElementById("id02");
            ClassicAssert.IsNull(elem, "elem by id '02'");

            Element person = (Element)doc.GetElementsByTagNameNS(null, "person").Item(0);
            person.RemoveAttribute("id");
            person.RemoveAttribute("id2");
            person.SetAttributeNS(null, "idAttr", "eb0009");
            person.SetIdAttribute("idAttr", true);

            elem = doc.GetElementById("eb0009");
            ClassicAssert.IsNotNull(elem, "elem by id 'eb0009'");

            doc.DocumentElement.RemoveChild(person);
            elem = doc.GetElementById("eb0009");
            ClassicAssert.IsNull(elem, "element with id 'eb0009 removed'");

            doc.DocumentElement.AppendChild(person);
            elem = doc.GetElementById("eb0009");
            ClassicAssert.IsNotNull(elem, "elem by id 'eb0009'");
            Attr attr = (Attr)person.GetAttributeNode("idAttr");
            ClassicAssert.IsTrue(attr.IsId, "attribute is id");

            person.SetIdAttribute("idAttr", false);
            elem = doc.GetElementById("eb0009");
            ClassicAssert.IsNull(elem, "element with id 'eb0009 removed'");

            ClassicAssert.IsFalse(attr.IsId, "attribute is not id");
        }

        [Test]

        public void TestCloneNodePreservesIdAttribute()
        {

            Document doc = CreateDocument();

            Element element = doc.GetElementById("one.worker");
            ClassicAssert.IsNotNull(element, "element != null");
            Attr attr = element.GetAttributeNode("id");
            ClassicAssert.IsTrue(attr.IsId, "attribute is id");

            Document clone = (Document) doc.CloneNode(true);
            Element clonedElement = clone.GetElementById("one.worker");
            ClassicAssert.IsNotNull(clonedElement, "cloned element != null");
            Attr clonedAttr = clonedElement.GetAttributeNode("id");
            ClassicAssert.IsTrue(clonedAttr.IsId, "cloned attribute is id");

            clonedElement.RemoveAttribute("id");
            ClassicAssert.IsNull(clone.GetElementById("one.worker"), "removed cloned element id");
        }

        private Document CreateDocument()
        {

            ParserWrapper parser = (ParserWrapper)
                JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_NAME));

            parser.SetFeature(NAMESPACES_FEATURE_ID, DEFAULT_NAMESPACES);
            parser.SetFeature(VALIDATION_FEATURE_ID, DEFAULT_VALIDATION);
            parser.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, DEFAULT_SCHEMA_VALIDATION);
            parser.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, DEFAULT_SCHEMA_FULL_CHECKING);

            if (parser is LiquidTechnologies.Samples.Dom.Wrappers.Xerces) {
                parser.SetFeature(DEFERRED_DOM_FEATURE_ID, DEFAULT_DEFERRED_DOM);
            }

            return parser.Parse("tests/dom/ids/input.xml");
        }
    }
}
