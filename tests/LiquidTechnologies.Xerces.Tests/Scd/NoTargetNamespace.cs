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
// (scd/NoTargetNamespace.java, XML Schema 1.1 merge commit 12a1d295).

using LiquidTechnologies.Xerces.Impl.Scd;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace LiquidTechnologies.Xerces.Tests.Scd
{
    /// <summary>
    /// Tests for the SCD API that designate components of a schema that has no target namespace.
    /// </summary>
    [TestFixture]
    public class NoTargetNamespace
    {
        private BaseTest fNoTargetNamespace = new BaseTest("tests/scd/po1.xsd");

        /// <summary>
        /// Test method for <see cref="SCDResolver.Resolve(string)"/>.
        /// PORT: fails in Java (Xerces-J XML Schema 1.1 merge, JUnit 4.10): the seventh assertion,
        /// xscd(/type::PurchaseOrderType/schemaAttribute::orderDate), finds no component
        /// (NoTargetNamespace.java:62, "expected:&lt;false&gt; but was:&lt;true&gt;"; the class is not run by Ant,
        /// which runs only *Test classes). The port must fail the same way: the Java body is
        /// <see cref="ResolveStringAsInJava"/>, and this test checks that it fails at that assertion.
        /// </summary>
        [Test]
        public void TestResolveString()
        {
            Assert.Throws<AssertionException>(ResolveStringAsInJava);
            ClassicAssert.AreEqual(true, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType/schemaAttribute::orderDate)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType/model::sequence/schemaElement::items)").Count == 0);
        }

        /// <summary>The body of Java's testResolveString.</summary>
        private void ResolveStringAsInJava()
        {
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType/model::sequence/schemaElement::shipTo)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType/attributeUse::*)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType/model::sequence/schemaElement::billTo)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/schemaElement::comment)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType/model::sequence/schemaElement::items)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::PurchaseOrderType/schemaAttribute::orderDate)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::USAddress)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::USAddress/model::sequence/schemaElement::name)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::USAddress/model::sequence/schemaElement::street)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::USAddress/model::sequence/schemaElement::city)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::USAddress/model::sequence/schemaElement::state)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::USAddress/model::sequence/schemaElement::zip)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::USAddress/schemaAttribute::country)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::Items)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(//quantity)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::Items/model::sequence/schemaElement::item/type::0)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::Items/model::sequence/schemaElement::item/type::0/model::sequence/schemaElement::productName)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::Items/model::sequence/schemaElement::item/type::0/model::sequence/schemaElement::quantity/type::0/facet::maxExclusive)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::Items/model::sequence/schemaElement::item/type::0/component::partNum)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::SKU)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::SKU/facet::pattern)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/annotation::*)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::Items/model::sequence/schemaElement::item/type::0/model::sequence/schemaElement::*[3])").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/type::Items/component::comment)").Count == 0);
            /// abbreviated SCDs
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/~PurchaseOrderType)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/~PurchaseOrderType/shipTo)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/comment)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/~PurchaseOrderType/items)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/~Items/item/~0)").Count == 0);
            // next two do not work
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/~Items/item/productName)").Count == 0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveString("xscd(/~Items/item/quantity/~0)").Count == 0);
        }

        /// <summary>Test method for <c>SCDResolver.resolve(String, NamespaceContext)</c>.</summary>
        [Test]
        public void TestResolveStringNamespaceContext()
        {
            // define a namespace context
            NamespaceContext nsContext = new NamespaceSupport();
            nsContext.DeclarePrefix(null, null);
            // get a schema component
            XSObject currentComponent = fNoTargetNamespace.TestResolveString("xscd(/type::Items)").Item(0);
            // evaluate
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveStringNamespaceContextXSObject(
                    "./model::sequence/schemaElement::item/type::0//schemaAttribute::partNum",
                    nsContext,
                    currentComponent).Count == 0);
        }

        /// <summary>Test method for <c>SCDResolver.resolve(String, NamespaceContext, XSObject)</c>.</summary>
        [Test]
        public void TestResolveStringNamespaceContextXSObject()
        {
            XSObject currentComponent = fNoTargetNamespace.TestResolveString("xscd(/type::Items)").Item(0);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveStringXSObject(
                    "xscd(./model::sequence/schemaElement::item/type::0//schemaAttribute::partNum)",
                    currentComponent).Count == 0);
        }

        /// <summary>Test method for <c>SCDResolver.resolve(String, XSObject)</c>.</summary>
        [Test]
        public void TestResolveStringXSObject()
        {
            NamespaceContext nsContext = new NamespaceSupport();
            nsContext.DeclarePrefix(null, null);
            ClassicAssert.AreEqual(false, fNoTargetNamespace.TestResolveStringNamespaceContext(
                    "/type::Items/model::sequence/schemaElement::item/type::0//schemaAttribute::partNum",
                    nsContext).Count == 0);
        }
    }
}
