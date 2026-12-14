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
// (dom/DTest.java, commit 12a1d295).

using System;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests.Dom
{
    /// <summary>
    /// This class tests methods for XML DOM implementation.
    /// DOMException errors are tested by calls to expectException from: Main, buildDocument...
    /// </summary>
    [TestFixture]
    public class DTest
    {
        private static Document CreateDocument()
        {
            return new LiquidTechnologies.Xerces.Dom.DocumentImpl();
        }

        private static DocumentType CreateDocumentType(Document doc, string name)
        {
            return ((LiquidTechnologies.Xerces.Dom.DocumentImpl) doc).CreateDocumentType(name, null, null);
        }

        private static Entity CreateEntity(Document doc, string name)
        {
            return new LiquidTechnologies.Xerces.Dom.EntityImpl((LiquidTechnologies.Xerces.Dom.DocumentImpl) doc, name);
        }

        private static Notation CreateNotation(Document doc, string name)
        {
            return new LiquidTechnologies.Xerces.Dom.NotationImpl((LiquidTechnologies.Xerces.Dom.DocumentImpl) doc, name);
        }

        /// <summary>This method builds test documents for the XML DOM implementation.</summary>
        /// <param name="doc">org.w3c.dom.Document</param>
        /// <param name="name">document's name</param>
        private static void BuildDocument(LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Document doc, string name)
        {
            Element docFirstElement = doc.CreateElement(name + "FirstElement");
            doc.AppendChild(docFirstElement);
            docFirstElement.SetAttribute(name + "FirstElement", name + "firstElement");

            ProcessingInstruction docProcessingInstruction = doc.CreateProcessingInstruction(name +
                            "TargetProcessorChannel", "This is " + doc + "'s processing instruction");
            docFirstElement.AppendChild(docProcessingInstruction);

            Element docBody = doc.CreateElement(name + "TestBody");
            docFirstElement.AppendChild(docBody);

            Element docBodyLevel21 = doc.CreateElement(name + "BodyLevel21");
            Element docBodyLevel22 = doc.CreateElement(name + "BodyLevel22");
            Element docBodyLevel23 = doc.CreateElement(name + "BodyLevel23");
            Element docBodyLevel24 = doc.CreateElement(name + "BodyLevel24");
            docBody.AppendChild(docBodyLevel21);
            docBody.AppendChild(docBodyLevel22);
            docBody.AppendChild(docBodyLevel23);
            docBody.AppendChild(docBodyLevel24);

            Element docBodyLevel31 = doc.CreateElement(name + "BodyLevel31");
            Element docBodyLevel32 = doc.CreateElement(name + "BodyLevel32");
            Element docBodyLevel33 = doc.CreateElement(name + "BodyLevel33");
            Element docBodyLevel34 = doc.CreateElement(name + "BodyLevel34");
            docBodyLevel21.AppendChild(docBodyLevel31);
            docBodyLevel21.AppendChild(docBodyLevel32);
            docBodyLevel22.AppendChild(docBodyLevel33);
            docBodyLevel22.AppendChild(docBodyLevel34);

            Text docTextNode11 = doc.CreateTextNode(name + "BodyLevel31'sChildTextNode11");
            Text docTextNode12 = doc.CreateTextNode(name + "BodyLevel31'sChildTextNode12");
            Text docTextNode13 = doc.CreateTextNode(name + "BodyLevel31'sChildTextNode13");
            Text docTextNode2 = doc.CreateTextNode(name + "TextNode2");
            Text docTextNode3 = doc.CreateTextNode(name + "TextNode3");
            Text docTextNode4 = doc.CreateTextNode(name + "TextNode4");
            docBodyLevel31.AppendChild(docTextNode11);
            docBodyLevel31.AppendChild(docTextNode12);
            docBodyLevel31.AppendChild(docTextNode13);
            docBodyLevel32.AppendChild(docTextNode2);
            docBodyLevel33.AppendChild(docTextNode3);
            docBodyLevel34.AppendChild(docTextNode4);

            CDATASection docCDATASection = doc.CreateCDATASection("<![CDATA[<greeting>Hello, world!</greeting>]]>");
            docBodyLevel23.AppendChild(docCDATASection);

            Comment docComment = doc.CreateComment("This should be a comment of some kind ");
            docBodyLevel23.AppendChild(docComment);

            EntityReference docReferenceEntity = doc.CreateEntityReference("ourEntityNode");
            docBodyLevel24.AppendChild(docReferenceEntity);

            Notation docNotation = CreateNotation(doc, "ourNotationNode");
            DocumentType docType = (DocumentType) doc.FirstChild;
            docType.Notations.SetNamedItem(docNotation);

            DocumentFragment docDocFragment = doc.CreateDocumentFragment();

            //***********Following are for errorTests
            Text docNode3 = doc.CreateTextNode(name + "docTextNode3");
            Text docNode4 = doc.CreateTextNode(name + "docTextNode4");

            Entity docEntity = (Entity) doc.Doctype.Entities.GetNamedItem("ourEntityNode"); // Get the Entity node
            DocumentType docDocType = (DocumentType) doc.FirstChild;   // Get the DocumentType node
            EntityReference entityReferenceText = (EntityReference) doc.LastChild.LastChild.LastChild.FirstChild;
            Text entityReferenceText2 = doc.CreateTextNode("entityReferenceText information");
            //************************************************* ERROR TESTS

            ExpectException(doc, "appendChild", new Type[]{typeof(Node)}, new object[]{docBody}, DOMException.HIERARCHY_REQUEST_ERR);
            ExpectException(docNode3, "appendChild", new Type[]{typeof(Node)}, new object[]{docNode4}, DOMException.HIERARCHY_REQUEST_ERR);
            ExpectException(doc, "insertBefore", new Type[]{typeof(Node), typeof(Node)}, new object[]{docEntity, docFirstElement}, DOMException.HIERARCHY_REQUEST_ERR);
            ExpectException(doc, "replaceChild", new Type[]{typeof(Node), typeof(Node)}, new object[]{docCDATASection, docFirstElement}, DOMException.HIERARCHY_REQUEST_ERR);
            docFirstElement.NodeValue = "This shouldn't do anything!";
            ClassicAssert.IsNull(docFirstElement.NodeValue);
            docReferenceEntity.NodeValue = "This shouldn't do anything!";
            ClassicAssert.IsNull(docReferenceEntity.NodeValue);
            docEntity.NodeValue = "This shouldn't do anything!";
            ClassicAssert.IsNull(docEntity.NodeValue);
            doc.NodeValue = "This shouldn't do anything!";
            ClassicAssert.IsNull(doc.NodeValue);
            docType.NodeValue = "This shouldn't do anything!";
            ClassicAssert.IsNull(docType.NodeValue);
            docDocFragment.NodeValue = "This shouldn't do anything!";
            ClassicAssert.IsNull(docDocFragment.NodeValue);
            docNotation.NodeValue = "This shouldn't do anything!";
            ClassicAssert.IsNull(docNotation.NodeValue);

            ExpectException(docReferenceEntity, "appendChild", new Type[]{typeof(Node)}, new object[]{entityReferenceText2}, DOMException.NO_MODIFICATION_ALLOWED_ERR);
            ExpectException(docBodyLevel32, "insertBefore", new Type[]{typeof(Node), typeof(Node)}, new object[]{docTextNode11, docBody}, DOMException.NOT_FOUND_ERR);
            ExpectException(docBodyLevel32, "removeChild", new Type[]{typeof(Node)}, new object[]{docFirstElement}, DOMException.NOT_FOUND_ERR);
            ExpectException(docBodyLevel32, "replaceChild", new Type[]{typeof(Node), typeof(Node)}, new object[]{docTextNode11, docFirstElement}, DOMException.NOT_FOUND_ERR);

             //!! Throws a NOT_FOUND_ERR    ********
             // docBodyLevel32.getAttributes().removeNamedItem(testAttribute.getName());    16  // To test removeNamedItem
        }

        // FIXME no need for this complicated reflection based approach.
        // The common try-fail-catch pattern is cleaner and more obvious.
        private static void ExpectException(object node, string methodName, Type[] methodSignature, object[] parameters, short code)
        {
            // PORT: the Java method name maps to the .NET (Pascal case) name; a missing method is
            // null rather than NoSuchMethodException.
            MethodInfo method = JavaReflection.GetMethod(node.GetType(), methodName, methodSignature);
            if (method == null) {
                Assert.Fail("No method " + methodName);
            }
            try {
                method.Invoke(node, parameters);
                Assert.Fail("Expected exception " + code + " not thrown");
            } catch (TargetInvocationException exc) {
                Exception realE = exc.InnerException;
                if (realE is DOMException) {
                    ClassicAssert.AreEqual(code, ((DOMException) realE).code);
                }
                else {
                  Assert.Fail("Wrong Exception (" + realE.GetType().Name + ")");
                }
            } catch (MemberAccessException ex) {
                Assert.Fail(ex.Message);
            }
        }

        private Document document;

        [SetUp]

        public void SetUp()
        {

            document = CreateDocument();
            DocumentType docDocType = CreateDocumentType(document, "testDocument1");
            document.AppendChild(docDocType);

            Entity docEntity = CreateEntity(document, "ourEntityNode");
            Text entityChildText = document.CreateTextNode("entityChildText information"); // Build a branch for entityReference tests
                ((LiquidTechnologies.Xerces.Dom.NodeImpl) docEntity).SetReadOnly(false, true);
            docEntity.AppendChild(entityChildText);
            // & for READONLY_ERR tests
            ((LiquidTechnologies.Xerces.Dom.NodeImpl) docEntity).SetReadOnly(true, true);
            docDocType.Entities.SetNamedItem(docEntity);

            BuildDocument(document, "d");
        }

        // FIXME turn these into unit tests
        //!! Throws WRONG_DOCUMENT_ERR **********
        
        //  z.appendChild(d.createComment("Test doc d comment"));// Tries to append z document with document d comment
        //  d.getDocumentElement().appendChild(z.createElement("newZdocElement"));// Tries to append d document with document z Element
        //  d.getLastChild().getLastChild().insertBefore(z.createElement("newZdocElement"),d.getLastChild().getLastChild().getFirstChild());// Tries to insert into d document with document z Element
        //  d.replaceChild(z.createElement("newZdocElement"),d.getLastChild().getLastChild().getFirstChild());  // Tries to replace in d document with document z Element
        
        /*  Attribute newAttribute = d.createAttribute("newAttribute");
        d.getDocumentElement().setAttributeNode(newAttribute);
        d.getDocumentElement().getAttributes().setNamedItem(z.createAttribute("newzAttribute"));
        */
        
        //!! Throws INVALID_CHARACTER_ERR **********
        // ******This just gets us through each method. JKess has a comprehensive test of Invalid Names******
        //  d.createAttribute("Invalid Name"); // Name with blank space
        //  d.createElement("5InvalidName"); // Name starts with numeric
        //  d.createProcessingInstruction("This is the target processor channel","InvalidName>");// Name ends with >
        //  d.getDocumentElement().setAttribute("Invalid%Name",""); // Name contains %
        
        
        //!!    ******** NO_DATA_ALLOWED_ERR ********No cases to test as of 9/15
        
        
        //!!    ******** NO_MODIFICATION_ALLOWED_ERR ******** When read only exists
        /*
        
        
        
        //**** FOR Element when read only exists********
        .removeAttribute("aString");           //***** Not until read only exists.
        .removeAttributeNode(Attribute);       //***** Not until read only exists.
        .setAttribute("aString", "anotherString"); //***** Not until read only exists.
        
        
        //**** FOR Node when read only exists********
        .appendChild(aNode);            //***** Not until read only exists.
        .insertBefore(aNode, AnotherNode);  //***** Not until read only exists.
        .removeChild(aNode);            //***** Not until read only exists.
        .replaceChild(aNode);           //***** Not until read only exists.
        
        .splitText(2); //***** Not until read only exists.
        
        .setNamedItem(Node); //***** Not until read only exists.
        */
        
        
        //!!******** NOT_SUPPORTED_ERR  ********For HTML when implemented
        /*
        .createCDATASection("String stuff");
        .createEntityReference("String stuff");
        .createProcessingInstruction("String stuff", "Some more String stuff");
        */
        /// <summary>This method tests Attr methods for the XML DOM implementation.</summary>
        [Test]
        public void TestAttr()
        {
            Attr testAttribute = document.CreateAttribute("testAttribute");
            testAttribute.Value = "testAttribute's value";
            Node node = document.DocumentElement; // node gets first element
            ((Element) node).SetAttributeNode(testAttribute);
            Attr attributeNode = ((Element) node).GetAttributeNode("testAttribute");

            ClassicAssert.AreEqual("testAttribute", attributeNode.Name);
            ClassicAssert.AreEqual("testAttribute's value", attributeNode.NodeValue);
            ClassicAssert.IsTrue(attributeNode.Specified);

            attributeNode.NodeValue = "Reset Value";
            ClassicAssert.AreEqual("Reset Value", attributeNode.NodeValue);
            ((LiquidTechnologies.Xerces.Dom.AttrImpl) attributeNode).Specified = false; //***** How do we change this for external use??
            ClassicAssert.IsFalse(attributeNode.Specified);

            attributeNode.Value = null;
            ClassicAssert.AreEqual(0, attributeNode.Value.Length);

            attributeNode.Value = "Another value ";
            ClassicAssert.AreEqual("Another value ", attributeNode.Value);

            Attr cloneNode = (Attr) attributeNode.CloneNode(true);
            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(attributeNode.Name, cloneNode.Name, "'cloneNode' did not clone the Attribute node name correctly");
            ClassicAssert.AreEqual(attributeNode.Value, cloneNode.Value, "'cloneNode' did not clone the Attribute node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            //************************************************* ERROR TESTS
            ExpectException(document.DocumentElement,
                                          "appendChild",
                                          new Type[]{typeof(Node)},
                                          new object[]{attributeNode},
                                          DOMException.HIERARCHY_REQUEST_ERR);

            Attr attribute2 = document.CreateAttribute("testAttribute2");
            ExpectException(document.DocumentElement,
                                          "removeAttributeNode",
                                          new Type[]{typeof(Attr)},
                                          new object[]{attribute2},
                                          DOMException.NOT_FOUND_ERR);

            Element element = (Element) document.LastChild.LastChild;
            // Tests setNamedItem
            ExpectException(element,
                                      "setAttributeNode",
                                      new Type[]{typeof(Attr)},
                                      new object[]{testAttribute},
                                      DOMException.INUSE_ATTRIBUTE_ERR);
        }

        /// <summary>This method tests CDATASection methods for the XML DOM implementation.</summary>
        [Test]
        public void TestCDATASection()
        {
            Node node = document.DocumentElement.GetElementsByTagName("dBodyLevel23").Item(0).FirstChild; // node gets CDATASection node
            Node cloneNode = node.CloneNode(true);
            ClassicAssert.AreEqual(node.NodeName, cloneNode.NodeName, "'cloneNode' did not clone the CDATA node name correctly");
            ClassicAssert.AreEqual(node.NodeValue, cloneNode.NodeValue, "'cloneNode' did not clone the CDATA node value correctly");
            // Deep clone test comparison is in testNode & testDocument
        }

        /// <summary>This method tests CharacterData methods for the XML DOM implementation.</summary>
        [Test]
        public void TestCharacterData()
        {
            CharacterData charData = (CharacterData) document.DocumentElement.GetElementsByTagName("dBodyLevel31").Item(0).FirstChild; // charData gets textNode11
            string compareData = "dBodyLevel31'sChildTextNode11";
            ClassicAssert.AreEqual(compareData, charData.Data);

            string resetData = charData.Data;

            string newData = " This is new data for this node";
            compareData = charData.Data + newData;
            charData.AppendData(newData);
            ClassicAssert.AreEqual(compareData, charData.Data);

            compareData = "dBodyLevel";
            charData.DeleteData(10, 100);
            ClassicAssert.AreEqual(compareData, charData.Data, "CharacterData's 'deleteData' failed to work properly!");

            int length = 10;
            ClassicAssert.AreEqual(length, charData.Length, "CharacterData's 'getLength' failed to work properly!");

            compareData = "dBody' This is data inserted into this node'Level";
            charData.InsertData(5, "' This is data inserted into this node'");
            ClassicAssert.AreEqual(compareData, charData.Data, "CharacterData's 'insertData' failed to work properly!");

            compareData = "dBody' This is ' replacement data'ted into this node'Level";
            charData.ReplaceData(15, 10, "' replacement data'");
            ClassicAssert.AreEqual(compareData, charData.Data, "CharacterData's 'replaceData' failed to work properly!");

            compareData = "New data A123456789B123456789C123456789D123456789E123456789";
            charData.Data = "New data A123456789B123456789C123456789D123456789E123456789";
            ClassicAssert.AreEqual(compareData, charData.Data, "CharacterData's 'setData' failed to work properly!");

            compareData = "123456789D123456789E123456789";
            ClassicAssert.AreEqual(compareData, charData.SubstringData(30, 30), "CharacterData's 'substringData' failed to work properly!");

            compareData = "New data A123456789B12345";
            ClassicAssert.AreEqual(compareData, charData.SubstringData(0, 25), "CharacterData's 'substringData' failed to work properly!");

            //************************************************* ERROR TESTS

            //!! Throws INDEX_SIZE_ERR ********************
            ExpectException(charData, "deleteData", new Type[]{typeof(int), typeof(int)},
                    new object[]{JavaInteger.ValueOf(-1),JavaInteger.ValueOf(5) }, DOMException.INDEX_SIZE_ERR);
            ExpectException(charData, "deleteData", new Type[]{typeof(int), typeof(int)},
                    new object[]{JavaInteger.ValueOf(2),JavaInteger.ValueOf(-1) }, DOMException.INDEX_SIZE_ERR);
            ExpectException(charData, "deleteData", new Type[]{typeof(int), typeof(int)},
                    new object[]{JavaInteger.ValueOf(100),JavaInteger.ValueOf(5) }, DOMException.INDEX_SIZE_ERR);

            ExpectException(charData, "insertData", new Type[]{typeof(int), typeof(string)},
                    new object[]{JavaInteger.ValueOf(-1),"Stuff inserted" }, DOMException.INDEX_SIZE_ERR);
            ExpectException(charData, "insertData", new Type[]{typeof(int), typeof(string)},
                    new object[]{JavaInteger.ValueOf(100),"Stuff inserted" }, DOMException.INDEX_SIZE_ERR);

            ExpectException(charData, "replaceData", new Type[]{typeof(int), typeof(int), typeof(string)},
                    new object[]{JavaInteger.ValueOf(-1),JavaInteger.ValueOf(5),"Replacement stuff" }, DOMException.INDEX_SIZE_ERR);
            ExpectException(charData, "replaceData", new Type[]{typeof(int), typeof(int), typeof(string)},
                    new object[]{JavaInteger.ValueOf(100),JavaInteger.ValueOf(5),"Replacement stuff" }, DOMException.INDEX_SIZE_ERR);
            ExpectException(charData, "replaceData", new Type[]{typeof(int), typeof(int), typeof(string)},
                    new object[]{JavaInteger.ValueOf(2),JavaInteger.ValueOf(-1),"Replacement stuff" }, DOMException.INDEX_SIZE_ERR);

            ExpectException(charData, "substringData", new Type[]{typeof(int), typeof(int)},
                    new object[]{JavaInteger.ValueOf(-1),JavaInteger.ValueOf(5) }, DOMException.INDEX_SIZE_ERR);
            ExpectException(charData, "substringData", new Type[]{typeof(int), typeof(int)},
                    new object[]{JavaInteger.ValueOf(100),JavaInteger.ValueOf(5) }, DOMException.INDEX_SIZE_ERR);
            ExpectException(charData, "substringData", new Type[]{typeof(int), typeof(int)},
                    new object[]{JavaInteger.ValueOf(2),JavaInteger.ValueOf(-1) }, DOMException.INDEX_SIZE_ERR);

            //!! Throws NO_MODIFICATION_ALLOWED_ERR ********
            Node node = document.DocumentElement.GetElementsByTagName("dBodyLevel24").Item(0).FirstChild.ChildNodes.Item(0); // node gets ourEntityReference node's child text

            ExpectException(node, "appendData", new Type[]{typeof(string)},
                    new object[]{"new data" }, DOMException.NO_MODIFICATION_ALLOWED_ERR);
            ExpectException(node, "deleteData", new Type[]{typeof(int), typeof(int)},
                    new object[]{JavaInteger.ValueOf(5),JavaInteger.ValueOf(10) }, DOMException.NO_MODIFICATION_ALLOWED_ERR);
            ExpectException(node, "insertData", new Type[]{typeof(int), typeof(string)},
                    new object[]{JavaInteger.ValueOf(5),"Stuff inserted" }, DOMException.NO_MODIFICATION_ALLOWED_ERR);
            ExpectException(node, "replaceData", new Type[]{typeof(int), typeof(int), typeof(string)},
                    new object[]{JavaInteger.ValueOf(5),JavaInteger.ValueOf(10),"Replacementstuff" }, DOMException.NO_MODIFICATION_ALLOWED_ERR);
            ExpectException(node, "setData", new Type[]{typeof(string)},
                    new object[]{"New setdata stuff"}, DOMException.NO_MODIFICATION_ALLOWED_ERR);
        }

        /// <summary>This method tests ChildNodeList methods for the XML DOM implementation.</summary>
        [Test]
        public void TestChildNodeList()
        {
            Node node = document.DocumentElement.LastChild; // node gets doc's testBody element
            ClassicAssert.AreEqual(4, node.ChildNodes.Length);

            Node node2 = node.ChildNodes.Item(2);
            ClassicAssert.AreEqual("dBodyLevel23", node2.NodeName);
        }

        /// <summary>This method tests Comment methods for the XML DOM implementation.</summary>
        [Test]
        public void TestComment()
        {
            Node parent = document.DocumentElement.GetElementsByTagName("dBodyLevel23").Item(0);
            Node node = null;
            NodeList children = parent.ChildNodes;
            for (int i = 0; i < children.Length; i++) {
                Node child = children.Item(i);
                if (child.NodeType == NodeConstants.COMMENT_NODE) {
                    node = child;
                    break;
                }
            }
            ClassicAssert.IsNotNull(node, "Expected a Comment node under dBodyLevel23");
            ClassicAssert.AreEqual(NodeConstants.COMMENT_NODE, node.NodeType, "'testComment' did not select a Comment node");
            Node cloneNode = node.CloneNode(true);
            ClassicAssert.AreEqual(NodeConstants.COMMENT_NODE, cloneNode.NodeType, "'cloneNode' did not clone a Comment node");

            // Check nodes for equality, both their name and value
            ClassicAssert.AreEqual(node.NodeName, cloneNode.NodeName, "'cloneNode' did not clone the Comment node name correctly");
            ClassicAssert.AreEqual(node.NodeValue, cloneNode.NodeValue, "'cloneNode' did not clone the Comment node value correctly");
        }

        /// <summary>This method tests DeepNodeList methods for the XML DOM implementation</summary>
        [Test]
        public void TestDeepNodeList()
        {
            Node node = document.LastChild.LastChild; // node gets docBody element
            ClassicAssert.AreEqual(8, ((Element) node).GetElementsByTagName("*").Length);

            Node dBodyLevel32 = ((Element) node).GetElementsByTagName("*").Item(2); //This also runs through 'nextMatchingElementAfter"
            ClassicAssert.AreEqual("dBodyLevel32", dBodyLevel32.NodeName);

            Node dTestBody = document.LastChild;
            ClassicAssert.AreEqual("dTestBody", ((Element) dTestBody).GetElementsByTagName("dTestBody").Item(0).NodeName);
        }

        /// <summary>
        /// This method tests Document methods for the XML DOM implementation.
        ///
        /// ALL Document create methods are run in buildDocument except createAttribute which is in testAttribute.
        /// </summary>
        [Test]
        public void TestDocument()
        {
                string[] elementNames =  {"dFirstElement", "dTestBody", "dBodyLevel21","dBodyLevel31","dBodyLevel32",
                               "dBodyLevel22", "dBodyLevel33", "dBodyLevel34", "dBodyLevel23", "dBodyLevel24"};
                string[] newElementNames = {"dFirstElement", "dTestBody", "dBodyLevel22", "dBodyLevel33", "dBodyLevel34", "dBodyLevel23"};

                DocumentType checkDocType = CreateDocumentType(document, "testDocument1");
                DocumentType docType = document.Doctype;
                ClassicAssert.AreEqual(checkDocType.NodeName, docType.NodeName);
                ClassicAssert.AreEqual(checkDocType.NodeValue, docType.NodeValue);

                Node rootElement = document.LastChild;
                ClassicAssert.AreEqual(rootElement.NodeName, document.DocumentElement.NodeName);
                ClassicAssert.AreEqual(rootElement.NodeValue, document.DocumentElement.NodeValue);

                NodeList docElements = document.GetElementsByTagName("*");
                int docSize = docElements.Length;
                for (int i = 0; i < docSize; i++) {
                    Node n = (Node) docElements.Item(i);
                    ClassicAssert.AreEqual(elementNames[i], n.NodeName);
                }

                ClassicAssert.IsFalse(document.Equals(document.Implementation));

                Element newElement = document.CreateElement("NewElementTestsInsertBefore");
                //  doc.insertBefore(newElement,null);//!! Throws a HIERARCHY_REQUEST_ERR   *******
                //  doc.removeChild(docElements.item(9));//!! Throws a NOT_FOUND_ERR  ********

                DocumentFragment docFragment = document.CreateDocumentFragment();
                //Tests removeChild and stores removed branch for tree reconstruction
                docFragment.AppendChild(docElements.Item(1).RemoveChild(docElements.Item(9)));
                DocumentFragment docFragment2 = document.CreateDocumentFragment();
                //Tests removeChild and stores removed branch for tree reconstruction
                docFragment2.AppendChild(docElements.Item(1).RemoveChild(docElements.Item(2)));
                docSize = docElements.Length;
                for (int i = 0; i < docSize; i++) {
                    Node n = (Node) docElements.Item(i);
                    ClassicAssert.AreEqual(newElementNames[i], n.NodeName);
                }
                docElements.Item(1).InsertBefore(docFragment, null); //Reattaches removed branch to restore tree to the original
                docElements.Item(1).InsertBefore(docFragment2, docElements.Item(2)); //Reattaches removed branch to restore tree to the original

                docSize = docElements.Length;
                for (int i = 0; i < docSize; i++) {
                    Node n = (Node) docElements.Item(i);
                    ClassicAssert.AreEqual(elementNames[i], n.NodeName, "Comparison of restored document's elements failed at element number " + i + " : " + n.NodeName);
                }

            //  DTest tests = new DTest();
            //  Document z = tests.createDocument();
            //  tests.buildDocument(z, "z");

            //!! Throws WRONG_DOCUMENT_ERR **********
            //  OK &= Assertion.assert(tests.expectException(z, "appendChild", new Class[]{Node.class}, new Object[]{doc.createComment("Test doc d comment")}, DOMException.HIERARCHY_REQUEST_ERR ));

                //  z.appendChild(d.createComment("Test doc d comment"));// Tries to append z document with document d comment
                //  d.getDocumentElement().appendChild(z.createElement("newZdocElement"));// Tries to append d document with document z Element
                //  d.getLastChild().getLastChild().insertBefore(z.createElement("newZdocElement"),d.getLastChild().getLastChild().getFirstChild());// Tries to insert into d document with document z Element
                //  d.replaceChild(z.createElement("newZdocElement"),d.getLastChild().getLastChild().getFirstChild());  // Tries to replace in d document with document z Element

                //  doc.setNodeValue("This shouldn't work");//!! Throws a NO_MODIFICATION_ALLOWED_ERR ********

                Node node = document;
                Node node2 = document.CloneNode(true);
                bool result = TreeCompare(node, node2); // Deep clone test comparison of document cloneNode
                ClassicAssert.IsTrue(result, "Deep clone of the document failed!");

                // check on the ownerDocument of the cloned nodes
                Document doc2 = (Document) node2;
                ClassicAssert.AreSame(doc2.DocumentElement.OwnerDocument, doc2);

                // Deep clone test comparison is also in testNode

                // try adding a new element to the cloned document
                node2 = doc2.CreateElement("foo");
                doc2.DocumentElement.AppendChild(node2);
        }

        /// <summary>
        /// This method tests DocumentFragment methods for the XML DOM implementation     *
        /// FIXME exists to throw NO_MODIFICATION_ALLOWED_ERR ********
        /// </summary>
        [Test]
        public void TestDocumentFragment()
        {
            DocumentFragment testDocFragment = document.CreateDocumentFragment();

            //  testDocFragment.setNodeValue("This is a document fragment!");//!! Throws a NO_MODIFICATION_ALLOWED_ERR ********
        }

        /// <summary>This method tests DocumentType methods for the XML DOM implementation</summary>
        [Test]
        public void TestDocumentType()
        {
            Node node = document.FirstChild; // node gets doc's docType node
            Node node2 = node.CloneNode(true);
            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(node.NodeName, node2.NodeName, "'cloneNode' did not clone the document type node name correctly");
            ClassicAssert.AreEqual(node.NodeValue, node2.NodeValue, "'cloneNode' did not clone the document type node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            DocumentType docType = (DocumentType) document.FirstChild;
            NamedNodeMap docEntityMap = docType.Entities;
            ClassicAssert.AreEqual("ourEntityNode", docEntityMap.Item(0).NodeName);

            NamedNodeMap docNotationMap = docType.Notations;
            ClassicAssert.AreEqual("ourNotationNode", docNotationMap.Item(0).NodeName);

            //  doc.appendChild(newDocumentTypeImpl);//!! Throws a HIERARCHY_REQUEST_ERR    *******
            DocumentType newDocumentType = CreateDocumentType(document, "TestDocument");
            document.RemoveChild(document.FirstChild); // Tests removeChild
            document.InsertBefore(newDocumentType, document.DocumentElement);
            //** Other aspects of insertBefore are tested in buildDocument through appendChild*
        }

        [Test]

        public void TestDOMErrors()
        {
                try {
                    Element element = document.CreateElement("AnotherElement");
                    document.AppendChild(element);
                    Assert.Fail();
                } catch (DOMException expected) {
                    ClassicAssert.AreEqual(DOMException.HIERARCHY_REQUEST_ERR, expected.code);
                }
                try {
                    Text textNode = document.CreateTextNode("some more text");
                    Text textNode2 = document.CreateTextNode("yet more text");
                    textNode.AppendChild(textNode2);
                    Assert.Fail();
                } catch (DOMException expected) {
                    ClassicAssert.AreEqual(DOMException.HIERARCHY_REQUEST_ERR, expected.code);
                }

            //  OK &= Assertion.assert(tests.expectException(document, "insertBefore", new Class[]{Node.class, Node.class}, new Object[]{document.getElementsByTagName("docEntity").item(0), document.getElementsByTagName("docFirstElement").item(0)}, DOMException.HIERARCHY_REQUEST_ERR ));
            //  OK &= Assertion.assert(tests.expectException(document, "replaceChild", new Class[]{Node.class, Node.class}, new Object[]{document.getElementsByTagName("docCDATASection").item(0), document.getElementsByTagName("docFirstElement").item(0)}, DOMException.HIERARCHY_REQUEST_ERR ));

            //  OK &= Assertion.assert(tests.expectException(document.getElementsByTagName("docFirstElement").item(0), "setNodeValue", new Class[]{String.class}, new Object[]{"This shouldn't work!" }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));
            /*  OK &= Assertion.assert(tests.expectException(docReferenceEntity, "setNodeValue", new Class[]{String.class}, new Object[]{"This shouldn't work!" }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));
                OK &= Assertion.assert(tests.expectException(docEntity, "setNodeValue", new Class[]{String.class}, new Object[]{"This shouldn't work!" }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));
                OK &= Assertion.assert(tests.expectException(document, "setNodeValue", new Class[]{String.class}, new Object[]{"This shouldn't work!" }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));
                OK &= Assertion.assert(tests.expectException(docDocType, "setNodeValue", new Class[]{String.class}, new Object[]{"This shouldn't work!" }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));
                OK &= Assertion.assert(tests.expectException(docDocFragment, "setNodeValue", new Class[]{String.class}, new Object[]{"This shouldn't work!" }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));
                OK &= Assertion.assert(tests.expectException(docNotation, "setNodeValue", new Class[]{String.class}, new Object[]{"This shouldn't work!" }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));
                OK &= Assertion.assert(tests.expectException(docReferenceEntity, "appendChild", new Class[]{Node.class}, new Object[]{entityReferenceText2 }, DOMException.NO_MODIFICATION_ALLOWED_ERR ));


                OK &= Assertion.assert(tests.expectException(docBodyLevel32, "insertBefore", new Class[]{Node.class, Node.class}, new Object[]{docTextNode11,docBody }, DOMException.NOT_FOUND_ERR ));
                OK &= Assertion.assert(tests.expectException(docBodyLevel32, "removeChild", new Class[]{Node.class}, new Object[]{docFirstElement}, DOMException.NOT_FOUND_ERR ));
                OK &= Assertion.assert(tests.expectException(docBodyLevel32, "replaceChild", new Class[]{Node.class, Node.class}, new Object[]{docTextNode11,docFirstElement }, DOMException.NOT_FOUND_ERR ));
            */

            //!! Throws a NOT_FOUND_ERR ********

                 // docBodyLevel32.getAttributes().removeNamedItem(testAttribute.getName());    16  // To test removeNamedItem
        }

        /// <summary>This method tests DOMImplementation methods for the XML DOM implementation.</summary>
        [Test]
        public void TestDOMImplementation()
        {
            DOMImplementation implementation = document.Implementation;

            ClassicAssert.IsTrue(implementation.HasFeature("XML", "1.0"));
            ClassicAssert.IsFalse(implementation.HasFeature("HTML", "4.0"));
        }

        /// <summary>This method tests Element methods for the XML DOM implementation</summary>
        [Test]
        public void TestElement()
        {
            string[] attributeCompare = {"AnotherFirstElementAttribute", "dFirstElement", "testAttribute"};
            string[] elementNames =  {"dFirstElement", "dTestBody", "dBodyLevel21","dBodyLevel31","dBodyLevel32",
                           "dBodyLevel22","dBodyLevel33","dBodyLevel34","dBodyLevel23","dBodyLevel24"};
            string[] textCompare = {"dBodyLevel31'sChildTextNode11", "dBodyLevel31'sChildTextNode12", "dBodyLevel31'sChildTextNode13"};
            #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
            bool OK = true;
            #pragma warning restore CS0219
            Node node = document.DocumentElement; // node gets doc's firstElement
            Node node2 = node.CloneNode(true);
            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(node.NodeName, node2.NodeName, "'cloneNode' did not clone the element node name correctly");
            ClassicAssert.AreEqual(node.NodeValue, node2.NodeValue, "'cloneNode' did not clone the element node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            Element element = document.DocumentElement; // element gets doc's firstElement
            string compare = "";
            string attribute = element.GetAttribute(document + "'s test attribute");
            ClassicAssert.AreEqual("", element.GetAttribute(document + "'s test attribute"));
            ClassicAssert.IsNull(element.GetAttributeNode(document + "FirstElement"));

            Attr newAttributeNode = document.CreateAttribute("AnotherFirstElementAttribute");
            newAttributeNode.Value = "A new attribute which helps test calls in Element";
            element.SetAttributeNode(newAttributeNode);
            NamedNodeMap nodeMap = element.Attributes;
            int size = nodeMap.Length;
            for (int k = 0; k < size; k++) {
                Node n = (Node) nodeMap.Item(k);
                ClassicAssert.AreEqual(attributeCompare[k], n.NodeName);
            }
            NodeList docElements = document.GetElementsByTagName("*");
            int docSize = docElements.Length;
            for (int i = 0; i < docSize; i++) {
                Node n = (Node) docElements.Item(i);
                ClassicAssert.AreEqual(elementNames[i], n.NodeName);
            }
            element = (Element) document.GetElementsByTagName("dBodyLevel21").Item(0); // element gets Element test BodyLevel21
            Element element2 = (Element) document.GetElementsByTagName("dBodyLevel31").Item(0); // element2 gets Element test BodyLevel31
            NodeList text = ((Node) element2).ChildNodes;
            int textSize = text.Length;
            for (int j = 0; j < textSize; j++) {
                Node n = (Node) text.Item(j);
                ClassicAssert.AreEqual(textCompare[j], n.NodeValue);
            }
            element = document.DocumentElement; // element gets doc's firstElement
            element.Normalize(); // Concatenates all adjacent text nodes in this element's subtree
            NodeList text2 = ((Node) element2).ChildNodes;
            compare = "dBodyLevel31'sChildTextNode11dBodyLevel31'sChildTextNode12dBodyLevel31'sChildTextNode13";
            // PORT: renamed from n, which C# does not allow after the loops' n
            Node n2 = (Node) text2.Item(0);
            ClassicAssert.AreEqual(compare, n2.NodeValue);

            element.SetAttribute("FirstElementLastAttribute", "More attribute stuff for firstElement!!");
            element.RemoveAttribute("FirstElementLastAttribute");
            element.RemoveAttributeNode(newAttributeNode);

            //  doc.getLastChild().setNodeValue("This shouldn't work");//!! Throws a NO_MODIFICATION_ALLOWED_ERR***
        }

        /// <summary>This method tests Entity methods for the XML DOM implementation.</summary>
        [Test]
        public void TestEntity()
        {
            #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
            bool OK = true;
            #pragma warning restore CS0219
            Entity entity = (Entity) document.Doctype.Entities.GetNamedItem("ourEntityNode");
            Node node = entity;
            Node node2 = entity.CloneNode(true);
            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(node.NodeName, node2.NodeName, "'cloneNode' did not clone the entity node name correctly");
            ClassicAssert.AreEqual(node.NodeValue, node2.NodeValue, "'cloneNode' did not clone the entity node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            ((LiquidTechnologies.Xerces.Dom.EntityImpl) entity).NotationName = "testNotationName";
            #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
            string compare = "testNotationName";
            #pragma warning restore CS0219

            ClassicAssert.AreEqual("testNotationName", entity.NotationName);

            ((LiquidTechnologies.Xerces.Dom.EntityImpl) entity).PublicId = "testPublicId";
            ClassicAssert.AreEqual("testPublicId", entity.PublicId);

            ((LiquidTechnologies.Xerces.Dom.EntityImpl) entity).SystemId = "testSystemId";
            ClassicAssert.AreEqual("testSystemId", entity.SystemId);

            //  entity.setNodeValue("This shouldn't work");//!! Throws a NO_MODIFICATION_ALLOWED_ERR ********
        }

        /// <summary>This method tests EntityReference methods for the XML DOM implementation.</summary>
        [Test]
        public void TestEntityReference()
        {
            EntityReference entityReference = (EntityReference) document.LastChild.LastChild.LastChild.FirstChild;
            Node node = entityReference;
            Node node2 = node.CloneNode(true);
            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(node.NodeName, node2.NodeName, "'cloneNode' did not clone the entity reference node name correctly");
            ClassicAssert.AreEqual(node.NodeValue, node2.NodeValue, "'cloneNode' did not clone the entity reference node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            //  entityReference.setNodeValue("This shouldn't work");//!! Throws a NO_MODIFICATION_ALLOWED_ERR ********
        }

        /// <summary>
        /// This method tests Node methods for the XML DOM implementation.
        /// ******** This is only for a test of cloneNode "deep"*******
        /// ******** And for error tests*********
        /// </summary>
        [Test]
        public void TestNode()
        {
            Node node = document.DocumentElement;
            Node cloneNode = node.CloneNode(true);
            ClassicAssert.IsTrue(TreeCompare(node, cloneNode)); // Deep clone test of cloneNode

            //!! The following gives a did not clone successfully message*********
            Node node2 = node.FirstChild;
            ClassicAssert.IsFalse(TreeCompare(node, node2));

            // Deep clone test also in testDocument
        }

        /// <summary>This method tests Notation methods for the XML DOM implementation.</summary>
        [Test]
        public void TestNotation()
        {
            Notation notation = (Notation) document.Doctype.Notations.GetNamedItem("ourNotationNode");
            Node cloneNode = notation.CloneNode(true);
            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(notation.NodeName, cloneNode.NodeName, "'cloneNode' did not clone the notation node name correctly");
            ClassicAssert.AreEqual(notation.NodeValue, cloneNode.NodeValue, "'cloneNode' did not clone the notation node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            ((LiquidTechnologies.Xerces.Dom.NotationImpl) notation).PublicId = "testPublicId";
            ((LiquidTechnologies.Xerces.Dom.NotationImpl) notation).SystemId = "testSystemId";
            ClassicAssert.AreEqual("testPublicId", notation.PublicId);
            ClassicAssert.AreEqual("testSystemId", notation.SystemId);

            //  notation.setNodeValue("This shouldn't work");//!! Throws a NO_MODIFICATION_ALLOWED_ERR ********
        }

        /// <summary>This method tests ProcessingInstruction methods for the XML DOM implementation.</summary>
        [Test]
        public void TestPI()
        {
            ProcessingInstruction pI = (ProcessingInstruction) document.DocumentElement.FirstChild;// Get doc's ProcessingInstruction
            ProcessingInstruction pI2 = (LiquidTechnologies.Xerces.Dom.ProcessingInstructionImpl) pI.CloneNode(true);
            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(pI.NodeName, pI2.NodeName, "'cloneNode' did not clone the PI node name correctly");
            ClassicAssert.AreEqual(pI.NodeValue, pI2.NodeValue, "'cloneNode' did not clone the PI node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            string compare = "This is [#document: null]'s processing instruction";
            ClassicAssert.AreEqual(compare, pI.Data, "PI's 'getData' failed!");

            pI.Data = "PI's reset data";
            compare = "PI's reset data";
            ClassicAssert.AreEqual(compare, pI.Data, "PI's 'resetData' failed!");

            compare = "dTargetProcessorChannel";
            ClassicAssert.AreEqual(compare, pI.Target, "PI's 'getTarget' failed!");
        }

        /// <summary>This method tests Text methods for the XML DOM implementation.</summary>
        [Test]
        public void TestText()
        {
            document.DocumentElement.Normalize();
            Node node = document.DocumentElement.GetElementsByTagName("dBodyLevel31").Item(0).FirstChild; // charData gets textNode11
            Text text = (Text) node;
            Node node2 = node.CloneNode(true);

            // Check nodes for equality, both their name and value or lack thereof
            ClassicAssert.AreEqual(text.NodeName, node2.NodeName, "'cloneNode' did not clone the text node name correctly");
            ClassicAssert.AreEqual(text.NodeValue, node2.NodeValue, "'cloneNode' did not clone the text node value correctly");
            // Deep clone test comparison is in testNode & testDocument

            text.SplitText(25);
            // Three original text nodes were concatenated by 'normalize'
            string compare = "dBodyLevel31'sChildTextNo";
            ClassicAssert.AreEqual(compare, text.NodeValue, "First part of Text's split text failed!");
            compare = "de11dBodyLevel31'sChildTextNode12dBodyLevel31'sChildTextNode13";
            ClassicAssert.AreEqual(compare, text.NextSibling.NodeValue, "Second part of Text's split text failed!");

            // ERROR TESTS
            //!! Throws INDEX_SIZE_ERR ********************
            //  text.splitText(-1);
            //  text.splitText(100);
        }

        private static bool TreeCompare(Node node, Node node2)
        {
            // Check the subtree for equality
            Node kid = node.FirstChild;
            Node kid2 = node2.FirstChild;

            if (kid != null && kid2 != null) {
                if (!TreeCompare(kid, kid2)) {
                    return false;
                }
                else if (kid.NextSibling != null && kid2.NextSibling != null) {
                    while (kid.NextSibling != null && kid2.NextSibling != null) {
                        if (!TreeCompare(kid.NextSibling, kid2.NextSibling)) {
                            return false;
                        }
                        else {
                            kid = kid.NextSibling;
                            kid2 = kid2.NextSibling;
                        }
                    }
                }
                else if (!(kid.NextSibling == null && kid2.NextSibling == null)) {
                    return false;
                }
            }
            else if (kid != kid2) {
                return false;
            }

            // Check nodes for equality, both their name and value or lack thereof
            if (!object.Equals(node.NodeName, node2.NodeName)) {
                return false;
            }
            if (!object.Equals(node.NodeValue, node2.NodeValue)) {
                return false;
            }

            return true;
        }
    }
}
