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
// (schema/override/OverrideTransformTest.java, XML Schema 1.1 merge commit 12a1d295).

using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs.Traversers;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace LiquidTechnologies.Xerces.Tests.Schema.Override
{
    [TestFixture]
    public class OverrideTransformTest : BaseOverrideTest
    {
        internal string[] fOverridingDocs = {"overriding.xsd","overriding1.xsd","overriding2.xsd"};

        internal string[] fOverriddenDocs = {"overridden.xsd","overridden1.xsd","overridden2.xsd"};

        internal string[] fExpectedDocs = {"result.xsd","result1.xsd","result2.xsd"};

        internal OverrideTransformer fTransformer = new DOMOverrideImpl(new XSHandlerDelegate(Constants.SCHEMA_VERSION_1_1, null));

        [SetUp]
        public void SetUp()
        {
        }

        [Test]
        public void TestNormalOverrideTransform()
        {
            DoOverrideTest(fOverridingDocs[0],fOverriddenDocs[0], fExpectedDocs[0]);
        }

        [Test]
        public void TestOverrideWithMerge()
        {
            DoOverrideTest(fOverridingDocs[1],fOverriddenDocs[1], fExpectedDocs[1]);
        }

        [Test]
        public void TestOverrideWithInclude()
        {
            DoOverrideTest(fOverridingDocs[2],fOverriddenDocs[2], fExpectedDocs[2]);
        }

        public virtual void DoOverrideTest(string overridingElem, string overriddenElem, string exResultElem)
        {
            Document dom1 = ParseXmlDom(GetResourceURL(overridingElem));
            NodeList list = dom1.DocumentElement.ChildNodes;
            Node overrideElem = list.Item(1);

            Document dom2 = ParseXmlDom(GetResourceURL(overriddenElem));
            Node overridenElem = dom2.DocumentElement;
            Node overridenElem2 = overridenElem;


            Node result=null;
            try {
                result = fTransformer.Transform((Element)overrideElem, (Element)overridenElem2);
            } catch (OverrideTransformException e) {
                // TODO Auto-generated catch block
                e.PrintStackTrace();
            }
            //This is the transformed overridden schema
            Document resultDoc = ParseXmlDom(GetResourceURL(exResultElem));
            Node resultElem = resultDoc.DocumentElement;
            result.Normalize();
            resultElem.Normalize();

            ClassicAssert.IsTrue(resultElem.IsEqualNode(result), "Error performing Override Transformations");
        }
    }
}
