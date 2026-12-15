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

//
//  Various DOM tests.
//     Contents include
//       1.  Basic functionality for DOMString
//       2.  Regression tests for bugs fixed.
//     All individual are wrapped in a memory leak checker.
//
//     DOM Level 3:
//     1. textContent 
//     2. userData
//     3. isEqualNode
//
//     This is NOT a complete test of DOM functionality.
//
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (dom/mem/Test.java, commit 12a1d295).

using System;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.Tests.Dom.Mem
{
    [TestFixture]
    public class Test
    {
        /// <summary>version 3.0 01/25/99</summary>
        /// <returns>boolean</returns>
        /// <param name="node">java.lang.Object</param>
        /// <param name="mNameIndex">int</param>
        /// <param name="signatureIndex">int</param>
        /// <param name="parameters">java.lang.Object[]</param>
        /// <param name="code">short</param>
        public static bool DOMExceptionsTest(object node, string methodName, Type[] methodSignature, object[] parameters, short code)
        {
            bool asExpected = false;
            try {
                // PORT: the Java method name maps to the .NET name (JavaReflection)
                MethodInfo method = JavaReflection.GetMethod(node.GetType(), methodName, methodSignature);
                method.Invoke(node, parameters);
            } catch(TargetInvocationException exc) {
                Exception realE = exc.InnerException;
                if(realE is DOMException) {
                asExpected = (((DOMException)realE).code== code);
                }
            } catch (Exception) {
            }
            return asExpected;
        }

        [Test]

        public void TestDOMOperations()
        {

            //
            //  Test Doc01      Create a new empty document
            //
            {
                Document    doc;
                doc = new DocumentImpl();
            }


            //
            //  Test Doc02      Create one of each kind of node using the
            //                  document createXXX methods.
            //                  Watch for memory leaks.
            //
            {
                //  Do all operations in a preconditioning step, to force the
                //  creation of implementation objects that are set up on first use.
                //  Don't watch for leaks in this block (no  / )
                Document doc = new DocumentImpl();
                Element     el = doc.CreateElement("Doc02Element");
                DocumentFragment frag = doc.CreateDocumentFragment();
                Text  text = doc.CreateTextNode("Doc02TextNode");
                Comment comment = doc.CreateComment("Doc02Comment");
                CDATASection  cdataSec = doc.CreateCDATASection("Doc02CDataSection");
                DocumentType  docType = doc.Implementation.CreateDocumentType("Doc02DocumentType", null, null);
                Notation notation = ((DocumentImpl) doc).CreateNotation("Doc02Notation");
                ProcessingInstruction pi = doc.CreateProcessingInstruction("Doc02PITarget",
                                            "Doc02PIData");
                NodeList    nodeList = doc.GetElementsByTagName("*");
            }



            {
                Document doc = new DocumentImpl();
                Element     el = doc.CreateElement("Doc02Element");
            }



            {
                Document    doc = new DocumentImpl();
                DocumentFragment frag = doc.CreateDocumentFragment();
            };




            {
                Document doc = new DocumentImpl();
                Element     el = doc.CreateElement("Doc02Element");
            }



            {
                Document doc = new DocumentImpl();
                Text  text = doc.CreateTextNode("Doc02TextNode");
            }



            {
                Document doc = new DocumentImpl();
                Comment comment = doc.CreateComment("Doc02Comment");
            }



            {
                Document doc = new DocumentImpl();
                CDATASection  cdataSec = doc.CreateCDATASection("Doc02CDataSection");
            }




            {
                Document doc = new DocumentImpl();
                DocumentType  docType = doc.Implementation.CreateDocumentType("Doc02DocumentType", null, null);
            }




            {
                Document doc = new DocumentImpl();
                Notation notation = ((DocumentImpl)doc).CreateNotation("Doc02Notation");
            }




            {
                Document doc = new DocumentImpl();
                ProcessingInstruction pi = doc.CreateProcessingInstruction("Doc02PITarget",
                                            "Doc02PIData");
            }



            {
                Document doc = new DocumentImpl();
                Attr  attribute = doc.CreateAttribute("Doc02Attribute");
            }




            {
                Document doc = new DocumentImpl();
                EntityReference  er = doc.CreateEntityReference("Doc02EntityReference");
            }



            {
                Document doc = new DocumentImpl();
                NodeList    nodeList = doc.GetElementsByTagName("*");
            }



            //
            //  Doc03 - Create a small document tree
            //

            {
                Document    doc = new DocumentImpl();
                Element     rootEl = doc.CreateElement("Doc03RootElement");
                doc.AppendChild(rootEl);

                Text        textNode = doc.CreateTextNode("Doc03 text stuff");
                ClassicAssert.IsNull(rootEl.FirstChild);
                ClassicAssert.IsNull(rootEl.LastChild);
                rootEl.AppendChild(textNode);
                ClassicAssert.AreSame(rootEl.FirstChild, textNode);
                ClassicAssert.AreSame(rootEl.LastChild, textNode);

                ClassicAssert.IsNull(textNode.NextSibling);
                ClassicAssert.IsNull(textNode.PreviousSibling);
                Text        textNode2 = doc.CreateTextNode("Doc03 text stuff");
                rootEl.AppendChild(textNode2);
                ClassicAssert.AreSame(textNode.NextSibling, textNode2);
                ClassicAssert.IsNull(textNode2.NextSibling);
                ClassicAssert.IsNull(textNode.PreviousSibling);
                ClassicAssert.AreSame(textNode2.PreviousSibling, textNode);

                ClassicAssert.AreSame(rootEl.FirstChild, textNode);
                ClassicAssert.AreSame(rootEl.LastChild, textNode2);

                NodeList    nodeList = doc.GetElementsByTagName("*");
            };



            //
            //  Attr01
            //
            {
                Document    doc = new DocumentImpl();
                Element     rootEl  = doc.CreateElement("RootElement");
                doc.AppendChild(rootEl);
                {
                    Attr        attr01  = doc.CreateAttribute("Attr01");
                    rootEl.SetAttributeNode(attr01);
                }


                {
                    Attr attr02 = doc.CreateAttribute("Attr01");
                    rootEl.SetAttributeNode(attr02);
                }

            };

            //
            //  Attr02
            //

            {
                Document    doc = new DocumentImpl();
                Element     rootEl  = doc.CreateElement("RootElement");
                doc.AppendChild(rootEl);
                Attr        attr01  = doc.CreateAttribute("Attr02");
                rootEl.SetAttributeNode(attr01);
                Attr        attr02 = doc.CreateAttribute("Attr02");
                rootEl.SetAttributeNode(attr02);
            }



            //
            //  Attr03
            //

            {
                Document    doc = new DocumentImpl();
                Element     rootEl  = doc.CreateElement("RootElement");
                doc.AppendChild(rootEl);
                Attr        attr01  = doc.CreateAttribute("Attr03");
                rootEl.SetAttributeNode(attr01);

                attr01.Value = "Attr03Value1";
                attr01.Value = "Attr03Value2";
            }




            //
            //  Text01
            //

            {
                Document    doc = new DocumentImpl();
                Element     rootEl  = doc.CreateElement("RootElement");
                doc.AppendChild(rootEl);


                Text        txt1 = doc.CreateTextNode("Hello Goodbye");
                rootEl.AppendChild(txt1);

                txt1.SplitText(6);
                rootEl.Normalize();

            }



            //
            //  Notation01
            //

            {
            /*
                DOMImplementation impl = DOMImplementationImpl.getDOMImplementation();
                DocumentType    dt  =
              impl.createDocumentType("DocType_for_Notation01", null, null, null);
                doc.appendChild(dt);


                NamedNodeMap notationMap = dt.getNotations();
                Notation    nt1 = ((DocumentImpl) doc).createNotation("Notation01");
                ((NotationImpl) nt1).setPublicId("Notation01PublicId");
                notationMap.setNamedItem (nt1);
                Notation    nt2 = (Notation)notationMap.getNamedItem("Notation01");
                Assertion.assert(nt1==nt2);
                nt2 = new NotationImpl((DocumentImpl)doc, null);
                nt1 = null;
                nt2 = (Notation)notationMap.getNamedItem("Notation01");

            */
            }



            //
            //  NamedNodeMap01 - comparison operators.
            //

            {
                Document        doc = new DocumentImpl();
                NamedNodeMap nnm = doc.Attributes;    // Should be null, because node type
                                              //   is not Element.
                ClassicAssert.IsNull(nnm);

                Element el = doc.CreateElement("NamedNodeMap01");
                NamedNodeMap nnm2 = el.Attributes;    // Should be an empty, but non-null map.
                ClassicAssert.IsNotNull(nnm2);
                ClassicAssert.AreNotSame(nnm, nnm2);
            }



            //
            //  importNode quick test
            //

            {
                Document    doc1 = new DocumentImpl();
                Document    doc2 = new DocumentImpl();

                Element     el1  = doc1.CreateElement("abc");
                doc1.AppendChild(el1);
                ClassicAssert.IsNotNull(el1.ParentNode);
                el1.SetAttribute("foo", "foovalue");
                Node        el2  = doc2.ImportNode(el1, true);
                ClassicAssert.IsNull(el2.ParentNode);
                string       tagName = el2.NodeName;
                ClassicAssert.AreEqual("abc", tagName);
                ClassicAssert.AreSame(el2.OwnerDocument, doc2);
                ClassicAssert.AreEqual("foovalue", ((Element) el2).GetAttribute("foo"));
                ClassicAssert.AreNotSame(doc1, doc2);
            }


            //
            //  getLength() tests.  Both Node CharacterData and NodeList implement
            //                  getLength().  Early versions of the DOM had a clash
            //                  between the two, originating in the implementation class
            //                  hirearchy, which has NodeList as a (distant) base class
            //                  of CharacterData.  This is a regression test to verify
            //                  that the problem stays fixed.
            //

            {
                Document     doc = new DocumentImpl();
                Text          tx = doc.CreateTextNode("Hello");
                Element       el = doc.CreateElement("abc");
                el.AppendChild(tx);

                int     textLength = tx.Length;
                ClassicAssert.AreEqual(5, textLength);

                NodeList      nl = tx.ChildNodes;
                int      nodeListLen = nl.Length;
                ClassicAssert.AreEqual(0, nodeListLen);

                nl = el.ChildNodes;
                nodeListLen = nl.Length;
                ClassicAssert.AreEqual(1, nodeListLen);
            }


            //
            //  NodeList - comparison operators, basic operation.
            //

            {
                NodeList    nl2 = null;

                Document        doc = new DocumentImpl();
                NodeList nl = doc.ChildNodes;    // Should be non-null, but empty

                ClassicAssert.IsNotNull(nl);
                int len = nl.Length;
                ClassicAssert.AreEqual(0, len);

                Element el = doc.CreateElement("NodeList01");
                doc.AppendChild(el);
                len = nl.Length;
                ClassicAssert.AreEqual(1, len);
                ClassicAssert.AreNotSame(nl, nl2);
            }




            //
            //  Name validity checking.
            //

            {
                 Document        doc = new DocumentImpl();
                 ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElement", new Type[]{typeof(string)}, new object[]{"!@@ bad element name"}, DOMException.INVALID_CHARACTER_ERR));
            }



            //
            //  Assignment ops return value
            //

            {
                Document        doc = new DocumentImpl();
                Element el = doc.CreateElement("NodeList01");
                doc.AppendChild(el);

                Element n1, n2, n3;

                n1 = n2 = n3 = el;
                ClassicAssert.IsNotNull(n1);
                n1 = n2 = n3 = null;
                ClassicAssert.IsNull(n1);
            }



            //
            //  Cloning of a node with attributes. Regression test for a ref counting
            //  bug in attributes of cloned nodes that occured when the "owned" flag
            //  was not set in the clone.
            //

            {
                Document    doc = new DocumentImpl();
                Element     root = doc.CreateElement("CTestRoot");
                root.SetAttribute("CTestAttr", "CTestAttrValue");

                string s = root.GetAttribute("CTestAttr");
                ClassicAssert.AreEqual("CTestAttrValue", s);

                Element     cloned = (Element)root.CloneNode(true);
                Attr a = cloned.GetAttributeNode("CTestAttr");
                ClassicAssert.IsNotNull(a);
                s = a.Value;
                ClassicAssert.AreEqual("CTestAttrValue", s);
                a = null;

                a = cloned.GetAttributeNode("CTestAttr");
                ClassicAssert.IsNotNull(a);
                s = a.Value;
                ClassicAssert.AreEqual("CTestAttrValue", s);

            }


            //
            //  Cloning of default attributes.
            //

            {
                Document    doc = new DocumentImpl();
                Element     root = doc.CreateElement("CTestRoot");
                root.SetAttribute("attr", "attrValue");
                Attr attr = root.GetAttributeNode("attr");
                // turn this into a default attribute
                ((LiquidTechnologies.Xerces.Dom.AttrImpl)attr).Specified = false;
                // add another attribute (this one is specified)
                root.SetAttribute("attr2", "attr2Value");

                Element     cloned = (Element)root.CloneNode(true);
                Attr a = cloned.GetAttributeNode("attr");
                ClassicAssert.IsFalse(a.Specified);
                a = cloned.GetAttributeNode("attr2");
                ClassicAssert.IsTrue(a.Specified);

                // now if we clone the default attribute by itself the clone should be
                // specified
                a = (Attr)attr.CloneNode(true);
                ClassicAssert.IsTrue(a.Specified);
            }


            //
            //  DOM Level 2 tests.  These should be split out as a separate test.
            //


            //
            // hasFeature.  The set of supported options tested here is for Xerces 1.1
            //

            {
                DOMImplementation  impl = DOMImplementationImpl.GetDOMImplementation();
                ClassicAssert.IsTrue(impl.HasFeature("XML", "2.0"));
                ClassicAssert.IsTrue(impl.HasFeature("XML", null));
                //  We also support 1.0
                ClassicAssert.IsTrue(impl.HasFeature("XML", "1.0"));
                //assertFalse(impl.hasFeature("XML", "3.0"));
                ClassicAssert.IsTrue(impl.HasFeature("Traversal", null));


                ClassicAssert.IsFalse(impl.HasFeature("HTML", null));
                ClassicAssert.IsFalse(impl.HasFeature("Views", null));
                ClassicAssert.IsFalse(impl.HasFeature("StyleSheets", null));
                ClassicAssert.IsFalse(impl.HasFeature("CSS", null));
                ClassicAssert.IsFalse(impl.HasFeature("CSS2", null));
                ClassicAssert.IsTrue(impl.HasFeature("Events", null));
                ClassicAssert.IsFalse(impl.HasFeature("UIEvents", null));
                ClassicAssert.IsFalse(impl.HasFeature("MouseEvents", null));
                ClassicAssert.IsTrue(impl.HasFeature("MutationEvents", null));
                ClassicAssert.IsFalse(impl.HasFeature("HTMLEvents", null));
                ClassicAssert.IsTrue(impl.HasFeature("Range", null));
            }



            //
            // CreateDocumentType
            //

            {
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();

                string qName = "foo:docName";
                string pubId = "pubId";
                string sysId = "http://sysId";

                DocumentType dt = impl.CreateDocumentType(qName, pubId, sysId);

                ClassicAssert.IsNotNull(dt);
                ClassicAssert.AreEqual(NodeConstants.DOCUMENT_TYPE_NODE, dt.NodeType);
                ClassicAssert.AreEqual(qName, dt.NodeName);
                ClassicAssert.IsNull(dt.NamespaceURI);
                ClassicAssert.IsNull(dt.Prefix);
                ClassicAssert.IsNull(dt.LocalName);
                ClassicAssert.AreEqual(pubId, dt.PublicId);
                ClassicAssert.AreEqual(sysId, dt.SystemId);
                ClassicAssert.IsNull(dt.InternalSubset);
                ClassicAssert.IsNull(dt.OwnerDocument);

                NamedNodeMap nnm = dt.Entities;
                ClassicAssert.AreEqual(0, nnm.Length);
                nnm = dt.Notations;
                ClassicAssert.AreEqual(0, nnm.Length);

                //
                // Qualified name without prefix should also work.
                //
                qName = "docName";
                dt = impl.CreateDocumentType(qName, pubId, sysId);

                ClassicAssert.IsNotNull(dt);
                ClassicAssert.AreEqual(NodeConstants.DOCUMENT_TYPE_NODE, dt.NodeType);
                ClassicAssert.AreEqual(qName, dt.NodeName);
                ClassicAssert.IsNull(dt.NamespaceURI);
                ClassicAssert.IsNull(dt.Prefix);
                ClassicAssert.IsNull(dt.LocalName);
                ClassicAssert.AreEqual(pubId, dt.PublicId);
                ClassicAssert.AreEqual(sysId, dt.SystemId);
                ClassicAssert.IsNull(dt.InternalSubset);
                ClassicAssert.IsNull(dt.OwnerDocument);

                // Creating a DocumentType with invalid or malformed qName should fail.
                ClassicAssert.IsTrue(DOMExceptionsTest(impl, "createDocumentType", new Type[]{typeof(string), typeof(string), typeof(string)}, new object[]{"<docName", pubId, sysId}, DOMException.INVALID_CHARACTER_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(impl, "createDocumentType", new Type[]{typeof(string), typeof(string), typeof(string)}, new object[]{":docName", pubId, sysId}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(impl, "createDocumentType", new Type[]{typeof(string), typeof(string), typeof(string)}, new object[]{"docName:", pubId, sysId}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(impl, "createDocumentType", new Type[]{typeof(string), typeof(string), typeof(string)}, new object[]{"<doc::Name", pubId, sysId}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(impl, "createDocumentType", new Type[]{typeof(string), typeof(string), typeof(string)}, new object[]{"<doc:N:ame", pubId, sysId}, DOMException.NAMESPACE_ERR));
            }

            //
            //  DOMImplementation.CreateDocument
            //

            {
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();

                string qName = "foo:docName";
                string pubId = "pubId";
                string sysId = "http://sysId";

                DocumentType dt = impl.CreateDocumentType(qName, pubId, sysId);

                string docNSURI = "http://document.namespace";
                Document doc = impl.CreateDocument(docNSURI, qName, dt);

                ClassicAssert.AreSame(dt.OwnerDocument, doc);
                ClassicAssert.IsNull(doc.OwnerDocument);

                ClassicAssert.AreEqual(NodeConstants.DOCUMENT_NODE, doc.NodeType);
                ClassicAssert.AreSame(doc.Doctype, dt);
                ClassicAssert.AreEqual("#document", doc.NodeName);
                ClassicAssert.IsNull(doc.NodeValue);

                Element el = doc.DocumentElement;

                ClassicAssert.AreEqual("docName", el.LocalName);
                ClassicAssert.AreEqual(docNSURI, el.NamespaceURI);
                ClassicAssert.AreEqual(qName, el.NodeName);
                ClassicAssert.AreSame(el.OwnerDocument, doc);
                ClassicAssert.AreSame(el.ParentNode, doc);
                ClassicAssert.AreEqual("foo", el.Prefix);
                ClassicAssert.AreEqual(qName, el.TagName);
                ClassicAssert.IsFalse(el.HasChildNodes());

                //
                // Creating a second document with the same docType object should fail.
                //
                ClassicAssert.IsTrue(DOMExceptionsTest(impl, "createDocument", new Type[]{typeof(string), typeof(string), typeof(DocumentType)}, new object[]{docNSURI, qName, dt}, DOMException.WRONG_DOCUMENT_ERR));

                // Namespace tests of createDocument are covered by createElementNS below
            }


            //
            //  CreateElementNS methods
            //

            {

                // Set up an initial (root element only) document.
                //
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();

                string qName = "foo:docName";
                string pubId = "pubId";
                string sysId = "http://sysId";
                DocumentType dt = impl.CreateDocumentType(qName, pubId, sysId);

                string docNSURI = "http://document.namespace";
            Document doc = impl.CreateDocument(docNSURI, qName, dt);
                Element rootEl = doc.DocumentElement;

                //
                // CreateElementNS
                //
                Element ela = doc.CreateElementNS("http://nsa", "a:ela");  // prefix and URI
                Element elb = doc.CreateElementNS("http://nsb", "elb");    //  URI, no prefix.
                Element elc = doc.CreateElementNS(null, "elc");              // No URI, no prefix.

                rootEl.AppendChild(ela);
                rootEl.AppendChild(elb);
                rootEl.AppendChild(elc);

                ClassicAssert.AreEqual("a:ela", ela.NodeName);
                ClassicAssert.AreEqual("http://nsa", ela.NamespaceURI);
                ClassicAssert.AreEqual("a", ela.Prefix);
                ClassicAssert.AreEqual("ela", ela.LocalName);
                ClassicAssert.AreEqual("a:ela", ela.TagName);

                ClassicAssert.AreEqual("elb", elb.NodeName);
                ClassicAssert.AreEqual("http://nsb", elb.NamespaceURI);
                ClassicAssert.IsNull(elb.Prefix);
                ClassicAssert.AreEqual("elb", elb.LocalName);
                ClassicAssert.AreEqual("elb", elb.TagName);

                ClassicAssert.AreEqual("elc", elc.NodeName);
                ClassicAssert.IsNull(elc.NamespaceURI);
                ClassicAssert.IsNull(elc.Prefix);
                ClassicAssert.AreEqual("elc", elc.LocalName);
                ClassicAssert.AreEqual("elc", elc.TagName);

                // Badly formed qualified name
            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "<a"}, DOMException.INVALID_CHARACTER_ERR));
            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", ":a"}, DOMException.NAMESPACE_ERR));
            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "a:"}, DOMException.NAMESPACE_ERR));
            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "a::a"}, DOMException.NAMESPACE_ERR));
            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "a:a:a"}, DOMException.NAMESPACE_ERR));

                // xml:a must have namespaceURI == "http://www.w3.org/XML/1998/namespace"
            string xmlURI = "http://www.w3.org/XML/1998/namespace";
            ClassicAssert.AreEqual(xmlURI, doc.CreateElementNS(xmlURI, "xml:a").NamespaceURI);

                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "xml:a"}, DOMException.NAMESPACE_ERR));

                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"", "xml:a"}, DOMException.NAMESPACE_ERR));

            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{null, "xml:a"}, DOMException.NAMESPACE_ERR));

                //xmlns prefix must be bound to the xmlns namespace
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "xmlns"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{xmlURI, "xmlns"}, DOMException.NAMESPACE_ERR));


            ClassicAssert.IsNull(doc.CreateElementNS(null, "noNamespace").NamespaceURI);

            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{null, "xmlns:a"}, DOMException.NAMESPACE_ERR));

                //In fact, any prefix != null should have a namespaceURI != null
                ClassicAssert.AreEqual("http://nsa", doc.CreateElementNS("http://nsa", "foo:a").NamespaceURI);
            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createElementNS", new Type[]{typeof(string), typeof(string)}, new object[]{null, "foo:a"}, DOMException.NAMESPACE_ERR));

                //Change prefix
                Element elem = doc.CreateElementNS("http://nsa", "foo:a");
                elem.Prefix = "bar";
                ClassicAssert.AreEqual("bar:a", elem.NodeName);
                ClassicAssert.AreEqual("http://nsa", elem.NamespaceURI);
                ClassicAssert.AreEqual("bar", elem.Prefix);
                ClassicAssert.AreEqual("a", elem.LocalName);
                ClassicAssert.AreEqual("bar:a", elem.TagName);
                //The spec does not prevent us from setting prefix to a node without prefix
                elem = doc.CreateElementNS("http://nsa", "a");
                ClassicAssert.AreEqual(null, elem.Prefix);
                elem.Prefix = "bar";
                ClassicAssert.AreEqual("bar:a", elem.NodeName);
                ClassicAssert.AreEqual("http://nsa", elem.NamespaceURI);
                ClassicAssert.AreEqual("bar", elem.Prefix);
                ClassicAssert.AreEqual("a", elem.LocalName);
                ClassicAssert.AreEqual("bar:a", elem.TagName);
                //Special case for xml:a where namespaceURI must be xmlURI
                elem = doc.CreateElementNS(xmlURI, "foo:a");
                elem.Prefix = "xml";
                elem = doc.CreateElementNS("http://nsa", "foo:a");
                ClassicAssert.IsTrue(DOMExceptionsTest(elem, "setPrefix", new Type[]{typeof(string)}, new object[]{"xml"}, DOMException.NAMESPACE_ERR));
                //However, there is no restriction on prefix xmlns
                elem.Prefix = "xmlns";
                //Also an element can not have a prefix with namespaceURI == null
                elem = doc.CreateElementNS(null, "a");
                ClassicAssert.IsTrue(DOMExceptionsTest(elem, "setPrefix", new Type[]{typeof(string)}, new object[]{"foo"}, DOMException.NAMESPACE_ERR));

                //Only prefix of Element and Attribute can be changed
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "setPrefix", new Type[]{typeof(string)}, new object[]{"foo"}, DOMException.NAMESPACE_ERR));

                //Prefix of readonly Element can not be changed.
                //However, there is no way to create such Element for testing yet.
            }




            //
            //  CreateAttributeNS methods
            //

            {

                // Set up an initial (root element only) document.
                //
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();

                string qName = "foo:docName";
                string pubId = "pubId";
                string sysId = "http://sysId";
                DocumentType dt = impl.CreateDocumentType(qName, pubId, sysId);

                string docNSURI = "http://document.namespace";
                Document doc = impl.CreateDocument(docNSURI, qName, dt);
                Element rootEl = doc.DocumentElement;

                //
                // CreateAttributeNS
                //
                Attr attra = doc.CreateAttributeNS("http://nsa", "a:attra");       // prefix and URI
                Attr attrb = doc.CreateAttributeNS("http://nsb", "attrb");         //  URI, no prefix.
                Attr attrc = doc.CreateAttributeNS(null, "attrc");    // No URI, no prefix.

                ClassicAssert.AreEqual("a:attra", attra.NodeName);
                ClassicAssert.AreEqual("http://nsa", attra.NamespaceURI);
                ClassicAssert.AreEqual("a", attra.Prefix);
                ClassicAssert.AreEqual("attra", attra.LocalName);
                ClassicAssert.AreEqual("a:attra", attra.Name);
                ClassicAssert.IsNull(attra.OwnerElement);

                ClassicAssert.AreEqual("attrb", attrb.NodeName);
                ClassicAssert.AreEqual("http://nsb", attrb.NamespaceURI);
                ClassicAssert.AreEqual(null, attrb.Prefix);
                ClassicAssert.AreEqual("attrb", attrb.LocalName);
                ClassicAssert.AreEqual("attrb", attrb.Name);
                ClassicAssert.IsNull(attrb.OwnerElement);

                ClassicAssert.AreEqual("attrc", attrc.NodeName);
                ClassicAssert.IsNull(attrc.NamespaceURI);
                ClassicAssert.IsNull(attrc.Prefix);
                ClassicAssert.AreEqual("attrc", attrc.LocalName);
                ClassicAssert.AreEqual("attrc", attrc.Name);
                ClassicAssert.IsNull(attrc.OwnerElement);


                // Badly formed qualified name
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "<a"}, DOMException.INVALID_CHARACTER_ERR));
            ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", ":a"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "a:"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "a::a"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "a:a:a"}, DOMException.NAMESPACE_ERR));

                // xml:a must have namespaceURI == "http://www.w3.org/XML/1998/namespace"
                string xmlURI = "http://www.w3.org/XML/1998/namespace";

                ClassicAssert.AreEqual(xmlURI, doc.CreateAttributeNS(xmlURI, "xml:a").NamespaceURI);
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "xml:a"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"", "xml:a"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{null,  "xml:a"}, DOMException.NAMESPACE_ERR));

                //xmlns must have namespaceURI == "http://www.w3.org/2000/xmlns/"
                string xmlnsURI = "http://www.w3.org/2000/xmlns/";
                ClassicAssert.AreEqual(xmlnsURI, doc.CreateAttributeNS(xmlnsURI, "xmlns").NamespaceURI);
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "xmlns"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{xmlURI, "xmlns"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"", "xmlns"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{null,  "xmlns"}, DOMException.NAMESPACE_ERR));

                //xmlns:a must have namespaceURI == "http://www.w3.org/2000/xmlns/"
                ClassicAssert.AreEqual(xmlnsURI, doc.CreateAttributeNS(xmlnsURI, "xmlns:a").NamespaceURI);
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"http://nsa", "xmlns:a"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{xmlURI, "xmlns:a"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{"", "xmlns:a"}, DOMException.NAMESPACE_ERR));
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{null,  "xmlns:a"}, DOMException.NAMESPACE_ERR));

                //In fact, any prefix != null should have a namespaceURI != null
                ClassicAssert.AreEqual("http://nsa", doc.CreateAttributeNS("http://nsa", "foo:a").NamespaceURI);
                ClassicAssert.IsTrue(DOMExceptionsTest(doc, "createAttributeNS", new Type[]{typeof(string), typeof(string)}, new object[]{null,  "foo:a"}, DOMException.NAMESPACE_ERR));

                //Change prefix
                Attr attr = doc.CreateAttributeNS("http://nsa", "foo:a");
                attr.Prefix = "bar";
                ClassicAssert.AreEqual("bar:a", attr.NodeName);
                ClassicAssert.AreEqual("http://nsa", attr.NamespaceURI);
                ClassicAssert.AreEqual("bar", attr.Prefix);
                ClassicAssert.AreEqual("a", attr.LocalName);
                ClassicAssert.AreEqual("bar:a", attr.Name);
                //The spec does not prevent us from setting prefix to a node without prefix
                attr = doc.CreateAttributeNS("http://nsa", "a");
                ClassicAssert.IsNull(attr.Prefix);
                attr.Prefix = "bar";
                ClassicAssert.AreEqual("bar:a", attr.NodeName);
                ClassicAssert.AreEqual("http://nsa", attr.NamespaceURI);
                ClassicAssert.AreEqual("bar", attr.Prefix);
                ClassicAssert.AreEqual("a", attr.LocalName);
                ClassicAssert.AreEqual("bar:a", attr.Name);
                //Special case for xml:a where namespaceURI must be xmlURI
                attr = doc.CreateAttributeNS(xmlURI, "foo:a");
                attr.Prefix = "xml";
                attr = doc.CreateAttributeNS("http://nsa", "foo:a");
                ClassicAssert.IsTrue(DOMExceptionsTest(attr, "setPrefix", new Type[]{typeof(string)}, new object[]{"xml"}, DOMException.NAMESPACE_ERR));
                //Special case for xmlns:a where namespaceURI must be xmlURI
                attr = doc.CreateAttributeNS("http://nsa", "foo:a");
                ClassicAssert.IsTrue(DOMExceptionsTest(attr, "setPrefix", new Type[]{typeof(string)}, new object[]{"xmlns"}, DOMException.NAMESPACE_ERR));
                //Special case for xmlns where no prefix can be set
                attr = doc.CreateAttributeNS(xmlnsURI, "xmlns");
                ClassicAssert.IsTrue(DOMExceptionsTest(attr, "setPrefix", new Type[]{typeof(string)}, new object[]{"xml"}, DOMException.NAMESPACE_ERR));
                //Also an attribute can not have a prefix with namespaceURI == null
                attr = doc.CreateAttributeNS(null, "a");
                ClassicAssert.IsTrue(DOMExceptionsTest(attr, "setPrefix", new Type[]{typeof(string)}, new object[]{"foo"}, DOMException.NAMESPACE_ERR));

                //Only prefix of Element and Attribute can be changed
                ClassicAssert.IsTrue(DOMExceptionsTest(attr, "setPrefix", new Type[]{typeof(string)}, new object[]{"foo"}, DOMException.NAMESPACE_ERR));

                //Prefix of readonly Attribute can not be changed.
                //However, there is no way to create such DOM_Attribute for testing yet.
            }


            //
            //  getElementsByTagName*
            //

            {

                // Set up an initial (root element only) document.
                //
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();

                string qName = "foo:docName";
                string pubId = "pubId";
                string sysId = "http://sysId";
                DocumentType dt = impl.CreateDocumentType(qName, pubId, sysId);

                string docNSURI = "http://document.namespace";
                Document doc = impl.CreateDocument(docNSURI, qName, dt);
                Element rootEl = doc.DocumentElement;

                //
                // Populate the document
                //
                Element ela = doc.CreateElementNS("http://nsa", "a:ela");
                rootEl.AppendChild(ela);
                Element elb = doc.CreateElementNS("http://nsb", "elb");
                rootEl.AppendChild(elb);
                Element elc = doc.CreateElementNS(null,           "elc");
                rootEl.AppendChild(elc);
                Element eld = doc.CreateElementNS("http://nsa", "d:ela");
                rootEl.AppendChild(eld);
                Element ele = doc.CreateElementNS("http://nse", "elb");
                rootEl.AppendChild(ele);


                //
                // Access with DOM Level 1 getElementsByTagName
                //

                NodeList nl = doc.GetElementsByTagName("a:ela");
                ClassicAssert.AreEqual(1, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), ela);

                nl = doc.GetElementsByTagName("elb");
                ClassicAssert.AreEqual(2, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), elb);
                ClassicAssert.AreSame(nl.Item(1), ele);

                nl = doc.GetElementsByTagName("d:ela");
                ClassicAssert.AreEqual(1, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), eld);

                //
                //  Access with DOM Level 2 getElementsByTagNameNS
                //

                nl = doc.GetElementsByTagNameNS(null, "elc");
                ClassicAssert.AreEqual(1, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), elc);

                nl = doc.GetElementsByTagNameNS("http://nsa", "ela");
                ClassicAssert.AreEqual(2, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), ela);
                ClassicAssert.AreSame(nl.Item(1), eld);

                nl = doc.GetElementsByTagNameNS(null, "elb");
                ClassicAssert.AreEqual(0, nl.Length);

                nl = doc.GetElementsByTagNameNS("http://nsb", "elb");
                ClassicAssert.AreEqual(1, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), elb);

                nl = doc.GetElementsByTagNameNS("*", "elb");
                ClassicAssert.AreEqual(2, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), elb);
                ClassicAssert.AreSame(nl.Item(1), ele);

                nl = doc.GetElementsByTagNameNS("http://nsa", "*");
                ClassicAssert.AreEqual(2, nl.Length);
                ClassicAssert.AreSame(nl.Item(0), ela);
                ClassicAssert.AreSame(nl.Item(1), eld);

                nl = doc.GetElementsByTagNameNS("*", "*");
                ClassicAssert.AreEqual(6, nl.Length);

                ClassicAssert.IsNull(nl.Item(6));
                // Assertion.assert(nl.item(-1) == 0);

                nl = rootEl.GetElementsByTagNameNS("*", "*");
                ClassicAssert.AreEqual(5, nl.Length);


                nl = doc.GetElementsByTagNameNS("http://nsa", "d:ela");
                ClassicAssert.AreEqual(0, nl.Length);


                //
                // Node lists are Live
                //

                nl = doc.GetElementsByTagNameNS("*", "*");
                NodeList nla = ela.GetElementsByTagNameNS("*", "*");

                ClassicAssert.AreEqual(6, nl.Length);
                ClassicAssert.AreEqual(0, nla.Length);

                rootEl.RemoveChild(elc);
                ClassicAssert.AreEqual(5, nl.Length);
                ClassicAssert.AreEqual(0, nla.Length);

                ela.AppendChild(elc);
                ClassicAssert.AreEqual(6, nl.Length);
                ClassicAssert.AreEqual(1, nla.Length);
            }


            //
            // Attributes and NamedNodeMaps.
            //
            {

                // Set up an initial (root element only) document.
                //
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();

                string qName = "foo:docName";
                string pubId = "pubId";
                string sysId = "http://sysId";
                DocumentType dt = impl.CreateDocumentType(qName, pubId, sysId);

                string docNSURI = "http://document.namespace";
                Document doc = impl.CreateDocument(docNSURI, qName, dt);
                Element rootEl = doc.DocumentElement;

                //
                // Create a set of attributes and hang them on the root element.
                //
                Attr attra = doc.CreateAttributeNS("http://nsa", "a:attra");
                rootEl.SetAttributeNodeNS(attra);
                Attr attrb = doc.CreateAttributeNS("http://nsb", "attrb");
                rootEl.SetAttributeNodeNS(attrb);
                Attr attrc = doc.CreateAttributeNS(null,           "attrc");
                rootEl.SetAttributeNodeNS(attrc);
                Attr attrd = doc.CreateAttributeNS("http://nsa", "d:attra");
                rootEl.SetAttributeNodeNS(attrd);
                Attr attre = doc.CreateAttributeNS("http://nse", "attrb");
                rootEl.SetAttributeNodeNS(attre);

                //
                // Check that the attribute nodes were created with the correct properties.
                //
                ClassicAssert.AreEqual("a:attra", attra.NodeName);
                ClassicAssert.AreEqual("http://nsa", attra.NamespaceURI);
                ClassicAssert.AreEqual("attra", attra.LocalName);
                ClassicAssert.AreEqual("a:attra", attra.Name);
                ClassicAssert.AreEqual(NodeConstants.ATTRIBUTE_NODE, attra.NodeType);
                ClassicAssert.AreEqual("", attra.NodeValue);
                ClassicAssert.AreEqual("a", attra.Prefix);
                ClassicAssert.IsTrue(attra.Specified);
                ClassicAssert.AreEqual("", attra.Value);
                ClassicAssert.IsNull(attra.OwnerElement);

                // Test methods of NamedNodeMap
                NamedNodeMap nnm = rootEl.Attributes;
                ClassicAssert.AreEqual(4, nnm.Length);
                ClassicAssert.AreSame(nnm.GetNamedItemNS("http://nsa", "attra"), attrd);
                ClassicAssert.AreSame(nnm.GetNamedItemNS("http://nsb", "attrb"), attrb);
                ClassicAssert.AreSame(nnm.GetNamedItemNS("http://nse", "attrb"), attre);
                ClassicAssert.AreSame(nnm.GetNamedItemNS(null, "attrc"), attrc);
                ClassicAssert.IsNull(nnm.GetNamedItemNS(null, "attra"));
                ClassicAssert.IsNull(nnm.GetNamedItemNS("http://nsa", "attrb"));
            }



            //
            // Text Content and User Data
            //

            {
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();
                DocumentType dt = impl.CreateDocumentType("foo", "PubId", "SysId");

                Document doc = impl.CreateDocument(null, "foo", dt);
                ClassicAssert.IsNull(((NodeImpl) doc).TextContent);
                ClassicAssert.IsNull(((NodeImpl) dt).TextContent);
                // no-ops:
                ((NodeImpl) doc).TextContent = "foo";
                ((NodeImpl) dt).TextContent = "foo";

                NodeImpl el = (NodeImpl) doc.DocumentElement;
                ClassicAssert.AreEqual("", ((NodeImpl) el).TextContent);
                el.TextContent = "yo!";
                Node t = el.FirstChild;
                ClassicAssert.IsTrue(t != null && t.NodeType == NodeConstants.TEXT_NODE && t.NodeValue.Equals("yo!", StringComparison.Ordinal));
                ClassicAssert.AreEqual("yo!", el.TextContent);

                Comment c = doc.CreateComment("dummy");
                el.AppendChild(c);

                NodeImpl el2 = (NodeImpl) doc.CreateElement("bar");
                el2.TextContent = "bye now";
                el.AppendChild(el2);
                ClassicAssert.AreEqual("yo!bye now", el.TextContent);

                // check that empty element does not produce null value
                NodeImpl el3 = (NodeImpl) doc.CreateElement("test");
                el.AppendChild(el3);
                NodeImpl empty = (NodeImpl) doc.CreateElement("empty");
                el3.AppendChild(empty);
                ClassicAssert.IsNotNull(el3.TextContent);

                empty.TextContent = "hello";
                ClassicAssert.AreEqual(1, empty.ChildNodes.Length);
                // check that setting to empty string or null, does not produce
                // any text node
                empty.TextContent = null;
                ClassicAssert.AreEqual(0, empty.ChildNodes.Length);
                empty.TextContent = "";
                ClassicAssert.AreEqual(0, empty.ChildNodes.Length);




                // PORT: MyHandler, a local class in Java, is a nested class below

                el.SetUserData("mykey", c, null);
                el.SetUserData("mykey2", el2, null);
                ClassicAssert.AreSame(el.GetUserData("mykey"), c);
                ClassicAssert.AreSame(el.GetUserData("mykey2"), el2);
                el.SetUserData("mykey", null, null);
                ClassicAssert.IsNull(el.GetUserData("mykey"));
                el.SetUserData("mykey2", null, null);
                ClassicAssert.IsNull(el.GetUserData("mykey2"));

                MyHandler h = new MyHandler("mykey", c, el);
                el.SetUserData("mykey", c, h);
                MyHandler h2 = new MyHandler("mykey2", el2, el);
                el.SetUserData("mykey2", el2, h2);
                Node cl = el.CloneNode(false);
                ClassicAssert.IsTrue(h.fCalled);
                ClassicAssert.IsTrue(h2.fCalled);


                el.TextContent = "zapped!";
                Node t2 = el.FirstChild;
                ClassicAssert.IsTrue(t2.NodeValue.Equals("zapped!", StringComparison.Ordinal));
                ClassicAssert.IsNull(t2.NextSibling);
            }


            //
            // isEqualNode
            // Note: we rely on setTextContent to work properly, in case of errors
            // make sure it is the case first.

            {
                DOMImplementation impl = DOMImplementationImpl.GetDOMImplementation();

                Document doc = impl.CreateDocument(null, "root", null);
                NodeImpl root = (NodeImpl) doc.DocumentElement;

                NodeImpl n1 = (NodeImpl) doc.CreateElement("el");
                n1.TextContent = "yo!";

                NodeImpl n2 = (NodeImpl) doc.CreateElement("el");
                n2.TextContent = "yo!";

                ClassicAssert.IsTrue(n1.IsEqualNode(n2));

                n2.TextContent = "yoyo!";
                ClassicAssert.IsFalse(n1.IsEqualNode(n2));

                n1.TextContent = "yoyo!";
                ((Element) n1).SetAttribute("a1", "v1");
                ((Element) n1).SetAttributeNS("uri", "a2", "v2");
                ((Element) n2).SetAttribute("a1", "v1");
                ((Element) n2).SetAttributeNS("uri", "a2", "v2");
                ClassicAssert.IsTrue(n1.IsEqualNode(n2));

                Element elem = doc.CreateElementNS(null, "e2");
                root.AppendChild(elem);
                Attr attr = doc.CreateAttributeNS("http://attr", "attr1");
                elem.SetAttributeNode(attr);

                // check that setAttribute sets both name and value
                elem.SetAttributeNS("http://attr","p:attr1","v2");
                Attr attr2 = elem.GetAttributeNodeNS("http://attr", "attr1");
                ClassicAssert.AreEqual(attr2.NodeName, "p:attr1");
                ClassicAssert.AreEqual(attr2.NodeValue, "v2");

                // check that prefix is not null
                elem.SetAttributeNS("http://attr","attr1","v2");
                attr2 = elem.GetAttributeNodeNS("http://attr", "attr1");
                ClassicAssert.AreEqual(attr2.NodeName, "attr1");

                ((Element) n2).SetAttribute("a1", "v2");
                ClassicAssert.IsFalse(n1.IsEqualNode(n2));

                root.AppendChild(n1);
                root.AppendChild(n2);

                NodeImpl clone = (NodeImpl) root.CloneNode(true);
                ClassicAssert.IsTrue(clone.IsEqualNode(root));

            }
        }

        // PORT: a local class of TestDOMOperations in Java
        private sealed class MyHandler : UserDataHandler {
            internal bool fCalled;
            Node fNode;
            string fKey;
            object fData;

            internal MyHandler(string key, object data, Node node) {
                fCalled = false;
                fKey = key;
                fData = data;
                fNode = node;
            }
            public void Handle(short operation, string key,
                               object data, Node src, Node dst) {
                ClassicAssert.AreEqual(UserDataHandlerConstants.NODE_CLONED, operation);
                ClassicAssert.AreSame(key, fKey);
                ClassicAssert.AreSame(data, fData);
                ClassicAssert.AreSame(src, fNode);
                ClassicAssert.AreEqual(dst.NodeType, fNode.NodeType);
                fCalled = true;
            }
        }
    }
}
