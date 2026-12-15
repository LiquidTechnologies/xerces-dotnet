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
// (schema/override/OverrideHandlerTest.java, XML Schema 1.1 merge commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Traversers;
using LiquidTechnologies.Xerces.Util;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace LiquidTechnologies.Xerces.Tests.Schema.Override
{
    [TestFixture]
    public class OverrideHandlerTest : BaseOverrideTest
    {
        internal Hashtable fId2DocMap;

        internal OverrideTransformationManager fOverrideHandler;

        internal LinkedList<TestNode> fDependencyList;

        internal string fDirectedGraph;

        public OverrideHandlerTest()
        {
            fId2DocMap = CreateId2DocMapScenario_1();
        }

        [SetUp]
        public void SetUp()
        {
            fDependencyList = new LinkedList<TestNode>();
            fDirectedGraph = "";
            XSHandlerDelegate schemaHandler = new XSHandlerDelegate(Constants.SCHEMA_VERSION_1_1, null);
            fOverrideHandler = new OverrideTransformationManager(schemaHandler, new DOMOverrideImpl(schemaHandler));
        }

        [Test]
        public void TestHasGlobalDecerations()
        {
            string[] testSchemas = {"schemaA.xsd","schemaA_1.xsd"};
            OverrideTransformationManager overrideHandler = new OverrideTransformationManager(null, null);

            Document dom1 = ParseXmlDom(GetResourceURL(testSchemas[0]));
            ClassicAssert.IsFalse(overrideHandler.HasGlobalDecl(dom1.DocumentElement));

            dom1 = ParseXmlDom(GetResourceURL(testSchemas[1]));
            ClassicAssert.IsTrue(overrideHandler.HasGlobalDecl(dom1.DocumentElement));
        }

        [Test]
        public void TestHasCompositionalDecerations()
        {
            string[] testSchemas = {"schemaA.xsd","schemaA_1.xsd","schemaA_2.xsd"};
            OverrideTransformationManager overrideHandler = new OverrideTransformationManager(null, null);

            Document dom1 = ParseXmlDom(GetResourceURL(testSchemas[0]));
            ClassicAssert.IsTrue(overrideHandler.HasCompositionalDecl(dom1.DocumentElement));

            dom1 = ParseXmlDom(GetResourceURL(testSchemas[1]));
            ClassicAssert.IsTrue(overrideHandler.HasCompositionalDecl(dom1.DocumentElement));

            dom1 = ParseXmlDom(GetResourceURL(testSchemas[2]));
            ClassicAssert.IsFalse(overrideHandler.HasCompositionalDecl(dom1.DocumentElement));
        }

        [Test]
        public void TestDependencyNoSchemaRepeats()
        {
            TestNode root = CreateDependancyMap1();
            string id = "A.xsd";
            Element domSchemaRoot = (Element) fId2DocMap[id];
            fDirectedGraph = id;
            fOverrideHandler.CheckSchemaRoot(id, null,domSchemaRoot);
            PerformDependencyChecking(root,domSchemaRoot);
            Console.Out.WriteLine(fDirectedGraph);
        }

        [Test]
        public void TestDependencySchemaRepeats()
        {
            fId2DocMap = CreateId2DocMapScenario_2();
            TestNode root = CreateDependancyMap2();
            string id = "A.xsd";
            Element domSchemaRoot = (Element) fId2DocMap[id];
            fDirectedGraph = id;
            fOverrideHandler.CheckSchemaRoot(id, null,domSchemaRoot);
            PerformDependencyChecking(root,domSchemaRoot);
            Console.Out.WriteLine(fDirectedGraph);
        }

        [Test]
        public void TestDependencySchemaRepeats_Collision()
        {
            fId2DocMap = CreateId2DocMapScenario_3();
            TestNode root = CreateDependancyMap3();
            string id = "A.xsd";
            Element domSchemaRoot = (Element) fId2DocMap[id];
            fDirectedGraph = id;
            fOverrideHandler.CheckSchemaRoot(id, null,domSchemaRoot);
            PerformDependencyChecking(root,domSchemaRoot);
            Console.Out.WriteLine(fDirectedGraph);
        }

        [Test]
        public void TestDependencySchemaRepeats_Cycles()
        {
            fId2DocMap = CreateId2DocMapScenario_4();
            TestNode root = CreateDependancyMap4();
            string id = "A.xsd";
            Element domSchemaRoot = (Element) fId2DocMap[id];
            fDirectedGraph = id;
            fOverrideHandler.CheckSchemaRoot(id, null,domSchemaRoot);
            PerformDependencyChecking(root,domSchemaRoot);
            Console.Out.WriteLine(fDirectedGraph);
        }

        [Test]
        public void TestDependencySchemaRepeats_Collision_2()
        {
            fId2DocMap = CreateId2DocMapScenario_5();
            TestNode root = CreateDependancyMap5();
            string id = "A.xsd";
            Element domSchemaRoot = (Element) fId2DocMap[id];
            fDirectedGraph = id;
            fOverrideHandler.CheckSchemaRoot(id, null,domSchemaRoot);
            PerformDependencyChecking(root,domSchemaRoot);
            Console.Out.WriteLine(fDirectedGraph);
        }

        //"A inc B inc C";
        public virtual TestNode CreateDependancyMap1()
        {
            TestNode parent = new TestNode();
            parent.expectedState = OverrideTransformationManager.STATE_INCLUDE;

            TestNode child = new TestNode();
            child.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            parent.AddChildNode(child);

            TestNode desc = new TestNode();
            desc.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            child.AddChildNode(desc);

            FillDependencyList(parent);
            return parent;
        }

        public virtual TestNode CreateDependancyMap2()
        {
            TestNode parent = new TestNode();
            parent.expectedState = OverrideTransformationManager.STATE_INCLUDE;

            TestNode child = new TestNode();
            child.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            parent.AddChildNode(child);

            TestNode desc = new TestNode();
            desc.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            child.AddChildNode(desc);

            TestNode desc2 = new TestNode();
            desc2.expectedState = OverrideTransformationManager.STATE_DUPLICATE;
            desc.AddChildNode(desc2);

            FillDependencyList(parent);
            return parent;
        }

        public virtual TestNode CreateDependancyMap3()
        {
            TestNode parent = new TestNode();
            parent.expectedState = OverrideTransformationManager.STATE_INCLUDE;

            TestNode child = new TestNode();
            child.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            parent.AddChildNode(child);

            TestNode desc = new TestNode();
            desc.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            child.AddChildNode(desc);

            TestNode desc2 = new TestNode();
            desc2.expectedState = OverrideTransformationManager.STATE_COLLISION;
            desc.AddChildNode(desc2);

            FillDependencyList(parent);
            return parent;
        }

        public virtual TestNode CreateDependancyMap4()
        {
            //A
            TestNode parent = new TestNode();
            parent.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            //-->B
            TestNode child = new TestNode();
            child.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            parent.AddChildNode(child);
            //-->C
            TestNode desc = new TestNode();
            desc.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            child.AddChildNode(desc);
            //-->A'
            TestNode desc2 = new TestNode();
            desc2.expectedState = OverrideTransformationManager.STATE_CONTINUE;
            desc.AddChildNode(desc2);
            //-->B'
            TestNode desc3 = new TestNode();
            desc3.expectedState = OverrideTransformationManager.STATE_CONTINUE;
            desc2.AddChildNode(desc3);
            //-->C'
            TestNode desc4 = new TestNode();
            desc4.expectedState = OverrideTransformationManager.STATE_DUPLICATE;
            desc3.AddChildNode(desc4);

            FillDependencyList(parent);
            return parent;
        }

        public virtual TestNode CreateDependancyMap5()
        {
            //A
            TestNode parent = new TestNode();
            parent.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            //-->B
            TestNode child = new TestNode();
            child.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            parent.AddChildNode(child);
            //-->C
            TestNode desc = new TestNode();
            desc.expectedState = OverrideTransformationManager.STATE_INCLUDE;
            child.AddChildNode(desc);
            //-->A'
            TestNode desc2 = new TestNode();
            desc2.expectedState = OverrideTransformationManager.STATE_CONTINUE;
            desc.AddChildNode(desc2);
            //-->B'
            TestNode desc3 = new TestNode();
            desc3.expectedState = OverrideTransformationManager.STATE_COLLISION;
            desc2.AddChildNode(desc3);


            FillDependencyList(parent);
            return parent;
        }

        private void FillDependencyList(TestNode parent)
        {
            if(parent!=null){
                fDependencyList.AddLast(parent);
                Iterator children = parent.Children;

                while(children.HasNext()){
                    FillDependencyList((TestNode)children.Next());
                }
            }
        }

        public virtual void Print(int state)
        {
            if(state == OverrideTransformationManager.STATE_DUPLICATE){
                Console.Out.WriteLine("CYCLE");
            }
            else if(state == OverrideTransformationManager.STATE_CONTINUE){
                Console.Out.WriteLine("CONTINUE");
            }
            else if(state == OverrideTransformationManager.STATE_COLLISION){
                Console.Out.WriteLine("COLLISION");
            }
            else{
                Console.Out.WriteLine("INCLUDE");
            }
        }

        public virtual void PerformDependencyChecking(TestNode tNode, Element root)
        {
            ClassicAssert.AreEqual(tNode.expectedState, fOverrideHandler.CurrentState);
            Print(tNode.expectedState);
            fDependencyList.RemoveFirst();
            if(root == null){
                return;
            }

            for (Element child = DOMUtil.GetFirstChildElement(root);
            child != null;
            child = DOMUtil.GetNextSiblingElement(child)){

                string localName = GetLocalName(child);

                if (localName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)){
                    continue;
                }
                else if(localName.Equals(SchemaSymbols.ELT_INCLUDE, StringComparison.Ordinal)){
                    string id = DOMUtil.GetAttrValue(child, SchemaSymbols.ATT_SCHEMALOCATION);
                    Console.Out.WriteLine("<include> id : " + id);
                    Element domNode = (Element) fId2DocMap[id];
                    Element target = (Element) fOverrideHandler.Transform(id, null, domNode);
                    fDirectedGraph+= "--inc-->" + id;
                    PerformDependencyChecking(fDependencyList.First.Value, target);
                    if(fOverrideHandler.CurrentState == OverrideTransformationManager.STATE_DUPLICATE ||
                                fOverrideHandler.CurrentState == OverrideTransformationManager.STATE_COLLISION)
                       fDirectedGraph+= "\n";
                }
                else if(localName.Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)){

                }
                else if(localName.Equals(SchemaSymbols.ELT_OVERRIDE, StringComparison.Ordinal)){
                    string id = DOMUtil.GetAttrValue(child, SchemaSymbols.ATT_SCHEMALOCATION);
                    Console.Out.WriteLine("<override> id : " + id);
                    Element domNode = (Element) fId2DocMap[id];
                    Element overridden = (Element)fOverrideHandler.Transform(id, child, domNode);
                    fDirectedGraph+= "--ov-->" + id;
                    PerformDependencyChecking(fDependencyList.First.Value, overridden);
                    if(fOverrideHandler.CurrentState == OverrideTransformationManager.STATE_DUPLICATE ||
                                fOverrideHandler.CurrentState == OverrideTransformationManager.STATE_COLLISION)
                       fDirectedGraph+= "\n";
                }
            }
        }

        public virtual Hashtable CreateId2DocMapScenario_1()
        {
            Hashtable map = new Hashtable();
            map.Add("A.xsd",ParseXmlDom(GetResourceURL("scenario_1/A.xsd")).DocumentElement);
            map.Add("B.xsd",ParseXmlDom(GetResourceURL("scenario_1/B.xsd")).DocumentElement);
            map.Add("C.xsd",ParseXmlDom(GetResourceURL("scenario_1/C.xsd")).DocumentElement);

            return map;
        }

        public virtual Hashtable CreateId2DocMapScenario_2()
        {
            Hashtable map = new Hashtable();
            map.Add("A.xsd",ParseXmlDom(GetResourceURL("scenario_2/A.xsd")).DocumentElement);
            map.Add("B.xsd",ParseXmlDom(GetResourceURL("scenario_2/B.xsd")).DocumentElement);
            map.Add("C.xsd",ParseXmlDom(GetResourceURL("scenario_2/C.xsd")).DocumentElement);

            return map;
        }

        public virtual Hashtable CreateId2DocMapScenario_3()
        {
            Hashtable map = new Hashtable();
            map.Add("A.xsd",ParseXmlDom(GetResourceURL("scenario_3/A.xsd")).DocumentElement);
            map.Add("B.xsd",ParseXmlDom(GetResourceURL("scenario_3/B.xsd")).DocumentElement);
            map.Add("C.xsd",ParseXmlDom(GetResourceURL("scenario_3/C.xsd")).DocumentElement);

            return map;
        }

        public virtual Hashtable CreateId2DocMapScenario_4()
        {
            Hashtable map = new Hashtable();
            map.Add("A.xsd",ParseXmlDom(GetResourceURL("scenario_4/A.xsd")).DocumentElement);
            map.Add("B.xsd",ParseXmlDom(GetResourceURL("scenario_4/B.xsd")).DocumentElement);
            map.Add("C.xsd",ParseXmlDom(GetResourceURL("scenario_4/C.xsd")).DocumentElement);

            return map;
        }

        public virtual Hashtable CreateId2DocMapScenario_5()
        {
            Hashtable map = new Hashtable();
            map.Add("A.xsd",ParseXmlDom(GetResourceURL("scenario_5/A.xsd")).DocumentElement);
            map.Add("B.xsd",ParseXmlDom(GetResourceURL("scenario_5/B.xsd")).DocumentElement);
            map.Add("C.xsd",ParseXmlDom(GetResourceURL("scenario_5/C.xsd")).DocumentElement);

            return map;
        }

        // PORT: Java uses this internal type in public member signatures; C# needs the same access.
        public class TestNode
        {
            internal ArrayList children = new ArrayList();

            internal int expectedState;

            public TestNode()
            {
            }

            public virtual void AddChildNode(TestNode child)
            {
                children.Add(child);
            }

            public virtual Iterator Children
            {
                get
                {
                    return this.children.ToIterator();
                }
            }
        }
    }
}
