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
// (org/apache/xerces/util/DOMUtilTest.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Util
{
    /// <summary>Tests <see cref="DOMUtil.CopyInto(Node,">Node)</see>.</summary>
    [TestFixture]
    public class DOMUtilTest
    {
        [Test]
        public void TestCopyFirstChildWithoutChildren()
        {
            Document document = Parse("<a><b/><c><d/></c></a>");
            Node source = document.DocumentElement.FirstChild;
            Element dest = document.CreateElement("dest");

            DOMUtil.CopyInto(source, dest);

            ClassicAssert.AreEqual(1, dest.ChildNodes.Length);
            ClassicAssert.AreEqual("b", dest.FirstChild.NodeName);
        }

        [Test]

        public void TestCopyLeadingTextDoesNotCopySiblings()
        {
            Document document = Parse("<a>\t<b><c/></b></a>");
            Node source = document.DocumentElement.FirstChild;
            Element dest = document.CreateElement("dest");

            DOMUtil.CopyInto(source, dest);

            ClassicAssert.AreEqual(1, dest.ChildNodes.Length);
            ClassicAssert.AreEqual(NodeConstants.TEXT_NODE, dest.FirstChild.NodeType);
            ClassicAssert.AreEqual("\t", dest.FirstChild.NodeValue);
        }

        private Document Parse(string xml)
        {
            DocumentBuilderFactory factory = new DocumentBuilderFactoryImpl();
            factory.IsNamespaceAware = true;
            factory.IsValidating = false;
            DocumentBuilder builder = factory.NewDocumentBuilder();
            return builder.Parse(new InputSource(new StringReader(xml)));
        }
    }
}
