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
// (org/apache/xerces/dom/ReadOnlyDOMTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom
{
    [TestFixture]
    public class ReadOnlyDOMTest
    {
        [Test]
        public void TestDeepReadOnlyLocksAttributeText()
        {
            DocumentImpl document = new DocumentImpl();
            ElementImpl element = (ElementImpl) document.CreateElement("root");
            document.AppendChild(element);
            element.SetAttribute("value", "before");
            Attr attribute = element.GetAttributeNode("value");

            document.SetReadOnly(true, true);

            Node text = attribute.FirstChild;
            try {
                text.NodeValue = "after";
                Assert.Fail("Expected the attribute text to be read-only");
            } catch (DOMException expected) {
                ClassicAssert.AreEqual(DOMException.NO_MODIFICATION_ALLOWED_ERR, expected.code);
            }
            ClassicAssert.AreEqual("before", attribute.Value);

            document.SetReadOnly(false, true);
            text.NodeValue = "after";
            ClassicAssert.AreEqual("after", attribute.Value);
        }

        [Test]

        public void TestReadOnlyLocksInitiallyEmptyAttributeMap()
        {
            DocumentImpl document = new DocumentImpl();
            ElementImpl element = (ElementImpl) document.CreateElement("root");
            document.AppendChild(element);
            Attr attribute = document.CreateAttribute("added");

            document.SetReadOnly(true, true);

            try {
                element.Attributes.SetNamedItem(attribute);
                Assert.Fail("Expected the attribute map to be read-only");
            } catch (DOMException expected) {
                ClassicAssert.AreEqual(DOMException.NO_MODIFICATION_ALLOWED_ERR, expected.code);
            }
            ClassicAssert.IsFalse(element.HasAttribute("added"));

            document.SetReadOnly(false, true);
            element.Attributes.SetNamedItem(attribute);
            ClassicAssert.AreSame(attribute, element.GetAttributeNode("added"));
        }

        [Test]

        public void TestShallowReadOnlyLeavesAttributeTextWritable()
        {
            DocumentImpl document = new DocumentImpl();
            AttrImpl attribute = (AttrImpl) document.CreateAttribute("value");
            attribute.Value = "before";
            attribute.SetReadOnly(true, false);

            attribute.FirstChild.NodeValue = "after";
            ClassicAssert.AreEqual("after", attribute.Value);
        }
    }
}
