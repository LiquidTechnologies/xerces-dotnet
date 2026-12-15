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
// (dom/traversal/ComplexTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Tests.Dom.Traversal
{
    [TestFixture]
    public class ComplexTest : AbstractTestCase
    {
        private const string DOC1 = "<?xml version='1.0' encoding='UTF-8'?>" +
    		"<!DOCTYPE root [" +
    		"<!ENTITY a '<r/>0<s/>'>" +
    		"<!ENTITY b '1&a;<t/>&a;2'>" +
    		"<!ENTITY c '&b;'>" +
    		"]><root>&c;3<i/>&c;</root>";

        private const string DOC2 = "<?xml version='1.0' encoding='UTF-8'?>" +
            "<!DOCTYPE root [" +
            "<!ENTITY a '<child/>'>" +
            "<!ENTITY b '<!-- comment -->&a;<![CDATA[text]]>'>" +
            "<!ENTITY c '&b;'>" +
            "]><root>&c;</root>";

        [Test]
        public void TestGetFirstChild1()
        {
            ElementTraversal et = Parse(DOC1);
            Element e = et.FirstElementChild;
            ClassicAssert.AreEqual("r", e.NodeName);
            et = ToElementTraversal(e);
            e = et.FirstElementChild;
            ClassicAssert.IsNull(e);
        }

        [Test]
        public void TestGetFirstChild2()
        {
            ElementTraversal et = Parse(DOC2);
            Element e = et.FirstElementChild;
            ClassicAssert.AreEqual("child", e.NodeName);
            et = ToElementTraversal(e);
            e = et.FirstElementChild;
            ClassicAssert.IsNull(e);
        }

        [Test]
        public void TestGetLastChild1()
        {
            ElementTraversal et = Parse(DOC1);
            Element e = et.LastElementChild;
            ClassicAssert.AreEqual("s", e.NodeName);
            et = ToElementTraversal(e);
            e = et.LastElementChild;
            ClassicAssert.IsNull(e);
        }

        [Test]
        public void TestGetLastChild2()
        {
            ElementTraversal et = Parse(DOC2);
            Element e = et.LastElementChild;
            ClassicAssert.AreEqual("child", e.NodeName);
            et = ToElementTraversal(e);
            e = et.LastElementChild;
            ClassicAssert.IsNull(e);
        }

        [Test]
        public void TestGetNextElementSibling1()
        {
            ElementTraversal et = Parse(DOC1);
            Element e = et.FirstElementChild;
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("s", e.NodeName);
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("t", e.NodeName);
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("r", e.NodeName);
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("s", e.NodeName);
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("i", e.NodeName);
        }

        [Test]
        public void TestGetNextElementSibling2()
        {
            ElementTraversal et = Parse(DOC2);
            Element e = et.FirstElementChild;
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.IsNull(e);
        }

        [Test]
        public void TestGetPreviousElementSibling1()
        {
            ElementTraversal et = Parse(DOC1);
            Element e = et.LastElementChild;
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("r", e.NodeName);
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("t", e.NodeName);
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("s", e.NodeName);
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("r", e.NodeName);
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("i", e.NodeName);
        }

        [Test]
        public void TestGetPreviousElementSibling2()
        {
            ElementTraversal et = Parse(DOC2);
            Element e = et.LastElementChild;
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.IsNull(e);
        }

        [Test]
        public void TestChildElementCount1()
        {
            ElementTraversal et = Parse(DOC1);
            ClassicAssert.AreEqual(11, et.ChildElementCount);
        }

        [Test]
        public void TestChildElementCount2()
        {
            ElementTraversal et = Parse(DOC2);
            ClassicAssert.AreEqual(1, et.ChildElementCount);
        }
    }
}
