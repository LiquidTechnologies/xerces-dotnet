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
// (org/apache/xerces/dom/DeepNodeListTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom
{
    [TestFixture]
    public class DeepNodeListTest
    {
        [Test]
        public void TestNonNameAttributeDoesNotInvalidateCache()
        {
            DocumentImpl document = new DocumentImpl();
            ElementImpl root = (ElementImpl) document.CreateElement("root");
            document.AppendChild(root);
            ElementImpl child = (ElementImpl) document.CreateElement("child");
            root.AppendChild(child);

            DeepNodeListImpl nodes = new DeepNodeListImpl(root, "*");
            ClassicAssert.AreSame(child, nodes.Item(0));
            int changes = nodes.changes;

            root.SetAttribute("class", "value");
            ClassicAssert.AreSame(child, nodes.Item(0));
            ClassicAssert.AreEqual(changes, nodes.changes);
        }

        [Test]

        public void TestNameAttributeInvalidatesCache()
        {
            DocumentImpl document = new DocumentImpl();
            ElementImpl root = (ElementImpl) document.CreateElement("root");
            document.AppendChild(root);
            ElementImpl child = (ElementImpl) document.CreateElement("child");
            root.AppendChild(child);

            DeepNodeListImpl nodes = new DeepNodeListImpl(root, "*");
            ClassicAssert.AreSame(child, nodes.Item(0));
            int changes = nodes.changes;

            root.SetAttribute("name", "value");
            nodes.Item(0);
            ClassicAssert.IsFalse(changes == nodes.changes);
        }

        // PORT: testGetElementsByNameUpdatesAfterNameChange is not ported: it tests the HTML DOM
        // (org.apache.html.dom), which is out of scope (PortPlan decision 3).
    }
}
