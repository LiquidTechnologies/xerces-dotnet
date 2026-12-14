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
// (dom/traversal/BasicTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Tests.Dom.Traversal
{
    [TestFixture]
    public class BasicTest : AbstractTestCase
    {
        private ElementTraversal doc1;

        private ElementTraversal doc2;

        public override void SetUp()
        {
            base.SetUp();
            doc1 = Parse("<root>1<a/>2<b/>3<c/>4<d/><!-- foo -->5<e/>6<?target data?></root>");
            doc2 = Parse("<root>1<a>2<b/>7<e/>9</a>3<c>5<d/>0<!-- bar -->8<f/>6</c>4</root>");
        }

        [Test]
        public void TestGetFirstChild1()
        {
            Element e = doc1.FirstElementChild;
            ClassicAssert.AreEqual("a", e.NodeName);
        }

        [Test]
        public void TestGetFirstChild2()
        {
            Element e = doc2.FirstElementChild;
            ClassicAssert.AreEqual("a", e.NodeName);
            ElementTraversal et = ToElementTraversal(e);
            e = et.FirstElementChild;
            ClassicAssert.AreEqual("b", e.NodeName);
        }

        [Test]
        public void TestGetLastChild1()
        {
            Element e = doc1.LastElementChild;
            ClassicAssert.AreEqual("e", e.NodeName);
        }

        [Test]
        public void TestGetLastChild2()
        {
            Element e = doc2.LastElementChild;
            ClassicAssert.AreEqual("c", e.NodeName);
            ElementTraversal et = ToElementTraversal(e);
            e = et.LastElementChild;
            ClassicAssert.AreEqual("f", e.NodeName);
        }

        [Test]
        public void TestGetNextElementSibling1()
        {
            Element e = doc1.FirstElementChild;
            ElementTraversal et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("b", e.NodeName);
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("c", e.NodeName);
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("d", e.NodeName);
        }

        [Test]
        public void TestGetNextElementSibling2()
        {
            Element e = doc2.FirstElementChild;
            ElementTraversal et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("c", e.NodeName);
            et = ToElementTraversal(e);
            e = et.FirstElementChild;
            ClassicAssert.AreEqual("d", e.NodeName);
            et = ToElementTraversal(e);
            e = et.NextElementSibling;
            ClassicAssert.AreEqual("f", e.NodeName);
        }

        [Test]
        public void TestGetPreviousElementSibling1()
        {
            Element e = doc1.LastElementChild;
            ElementTraversal et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("d", e.NodeName);
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("c", e.NodeName);
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("b", e.NodeName);
        }

        [Test]
        public void TestGetPreviousElementSibling2()
        {
            Element e = doc2.LastElementChild;
            ElementTraversal et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("a", e.NodeName);
            et = ToElementTraversal(e);
            e = et.LastElementChild;
            ClassicAssert.AreEqual("e", e.NodeName);
            et = ToElementTraversal(e);
            e = et.PreviousElementSibling;
            ClassicAssert.AreEqual("b", e.NodeName);
        }

        [Test]
        public void TestChildElementCount1()
        {
            ClassicAssert.AreEqual(5, doc1.ChildElementCount);
        }

        [Test]
        public void TestChildElementCount2()
        {
            ClassicAssert.AreEqual(2, doc2.ChildElementCount);
            ElementTraversal et2 = ToElementTraversal(doc2.FirstElementChild);
            ClassicAssert.AreEqual(2, et2.ChildElementCount);
            et2 = ToElementTraversal(doc2.LastElementChild);
            ClassicAssert.AreEqual(2, et2.ChildElementCount);
        }
    }
}
