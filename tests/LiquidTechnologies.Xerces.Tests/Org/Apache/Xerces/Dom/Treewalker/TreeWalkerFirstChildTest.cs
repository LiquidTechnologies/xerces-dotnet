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
// (org/apache/xerces/dom/treewalker/TreeWalkerFirstChildTest.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.W3c.Dom.Traversal;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom.Treewalker
{
    /// <summary>
    /// The class tests TreeWalkerImpl.firstChild() and TreeWalkerImpl.nextSibling();
    /// The class generates simple XML document and traverses it.
    /// </summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class TreeWalkerFirstChildTest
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
        public void TestTreeWalkerFirstChild()
        {
            Document doc = GetNodeSet1();
            TreeWalker treewalker = ((DocumentTraversal) doc).CreateTreeWalker(
                doc, NodeFilterConstants.SHOW_ALL, null, true);

            // Starting at document, first child should be RootElement
            Node first = treewalker.FirstChild();
            ClassicAssert.IsNotNull(first, "Should have first child");
            ClassicAssert.AreEqual("RootElement", first.NodeName);

            // First child of RootElement should be Element1
            Node child = treewalker.FirstChild();
            ClassicAssert.IsNotNull(child, "RootElement should have children");
            ClassicAssert.AreEqual("Element1", child.NodeName);

            // Next sibling should be Element2
            Node next = treewalker.NextSibling();
            ClassicAssert.IsNotNull(next, "Should have next sibling");
            ClassicAssert.AreEqual("Element2", next.NodeName);

            // Next sibling should be Element3
            next = treewalker.NextSibling();
            ClassicAssert.IsNotNull(next, "Should have next sibling");
            ClassicAssert.AreEqual("Element3", next.NodeName);

            // First child of Element3 should be text node
            child = treewalker.FirstChild();
            ClassicAssert.IsNotNull(child, "Element3 should have text child");
            ClassicAssert.AreEqual(NodeConstants.TEXT_NODE, child.NodeType);
            ClassicAssert.AreEqual("Text in Element3", child.NodeValue);

            // Should be no next sibling for this text node
            ClassicAssert.IsNull(treewalker.NextSibling(), "Text node should have no next sibling");
        }

        /// <summary>Method getNodeSet1</summary>
        /// <returns></returns>
        /// <exception cref="ParserConfigurationException"></exception>
        private static Document GetNodeSet1()
        {

            DocumentBuilderFactory dfactory =
            DocumentBuilderFactory.NewInstance();

            dfactory.IsValidating = false;
            dfactory.IsNamespaceAware = true;

            DocumentBuilder db = dfactory.NewDocumentBuilder();
            Document doc = db.NewDocument();
            Element root = doc.CreateElement("RootElement");
            Element e1 = doc.CreateElement("Element1");
            Element e2 = doc.CreateElement("Element2");
            Element e3 = doc.CreateElement("Element3");
            Text e3t = doc.CreateTextNode("Text in Element3");

            e3.AppendChild(e3t);
            root.AppendChild(e1);
            root.AppendChild(e2);
            root.AppendChild(e3);
            doc.AppendChild(root);

            #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
            string s1 ="<RootElement><Element1/><Element2/><Element3>Text in Element3</Element3></RootElement>";
            #pragma warning restore CS0219

            return doc;
        }

        /// <summary>
        /// recursively traverses the tree
        ///
        /// for simplicity, I don't handle comments, Attributes, PIs etc.
        /// Only Text, Document and Element
        /// </summary>
        /// <param name="treewalker"></param>
        /// <param name="printwriter"></param>
        private static void Process2(TreeWalker treewalker, TextWriter printwriter)
        {

            Node currentNode = treewalker.CurrentNode;

            switch (currentNode.NodeType) {

            case NodeConstants.TEXT_NODE :
            case NodeConstants.CDATA_SECTION_NODE :
                printwriter.Write(currentNode.NodeValue);
                break;

            case NodeConstants.ENTITY_REFERENCE_NODE :
            case NodeConstants.DOCUMENT_NODE :
            case NodeConstants.ELEMENT_NODE :
            default :
                if (currentNode.NodeType == NodeConstants.ELEMENT_NODE) {
                    printwriter.Write('<');
                    printwriter.Write(currentNode.NodeName);
                    printwriter.Write(">");
                }

                Node node1 = treewalker.FirstChild();

                if (node1 == null) {
                    Console.Out.WriteLine(GetNodeTypeString(currentNode.NodeType)
                                       + "_NODE parent: "
                                       + currentNode.NodeName
                                       + " has no children ");
                }
                else {
                    Console.Out.WriteLine(GetNodeTypeString(currentNode.NodeType)
                                       + "_NODE parent: "
                                       + currentNode.NodeName
                                       + " has children ");

                    while (node1 != null) {
                        {
                            string qStr = "";

                            for (Node q = node1; q != null; q = q.ParentNode) {
                                qStr = q.NodeName + "/" + qStr;
                            }

                            Console.Out.WriteLine(GetNodeTypeString(currentNode.NodeType)
                                               + "_NODE process child " + qStr);
                        }


                        // recursion !!!
                        Process2(treewalker, printwriter);

                        node1 = treewalker.NextSibling();
                        if (node1 != null) {
                            Console.Out.WriteLine("treewalker.nextSibling() = "
                                               + node1.NodeName);
                        }
                    } // while(node1 != null)
                }

                Console.Out.WriteLine("setCurrentNode() back to "
                                   + currentNode.NodeName);
                treewalker.CurrentNode = currentNode;

                if (currentNode.NodeType == NodeConstants.ELEMENT_NODE) {
                    printwriter.Write("</");
                    printwriter.Write(currentNode.NodeName);
                    printwriter.Write(">");
                }

                break;
            }
        }

        /// <summary>Field nodeTypeString</summary>
        private static string[] nodeTypeString = new string[]{ "", "ELEMENT",
        "ATTRIBUTE",
        "TEXT_NODE",
        "CDATA_SECTION",
        "ENTITY_REFERENCE",
        "ENTITY",
        "PROCESSING_INSTRUCTION",
        "COMMENT",
        "DOCUMENT",
        "DOCUMENT_TYPE",
        "DOCUMENT_FRAGMENT",
        "NOTATION"};

        /// <summary>
        /// Transforms <c>org.w3c.dom.Node.XXX_NODE</c> NodeType values into
        ///  XXX Strings.
        /// </summary>
        /// <param name="nodeType">
        /// as taken from the <see cref="LiquidTechnologies.Apis.Org.W3c.Dom.Node.NodeType"/>
        /// function
        /// </param>
        /// <returns>the String value.</returns>
        /// <seealso cref="LiquidTechnologies.Apis.Org.W3c.Dom.Node.NodeType"/>
        /// <param name="nodeType"></param>
        /// <returns></returns>
        public static string GetNodeTypeString(short nodeType)
        {

            if ((nodeType > 0) && (nodeType < 13)) {
                return nodeTypeString[nodeType];
            }
            else {
                return "";
            }
        }
    }
}
