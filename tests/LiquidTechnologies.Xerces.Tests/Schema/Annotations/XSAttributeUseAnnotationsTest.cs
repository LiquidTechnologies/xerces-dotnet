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
// (schema/annotations/XSAttributeUseAnnotationsTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Annotations
{
    /// <summary>Tests methods getAnnotations on XSAttributeUse XSModel components.</summary>
    [TestFixture]
    public class XSAttributeUseAnnotationsTest : TestCase
    {
        /// <summary>
        /// Members that are initialized by setUp() and cleaned up by tearDown().
        ///
        ///
        /// Note that setUp() and tearDown() are called for <em>each</em> test.
        /// Different tests do <em>not</em> share the same instance member.
        /// </summary>
        private XSLoader fSchemaLoader;

        private DOMConfiguration fConfig;

        /// <summary>
        /// This method is called before every test case method, to set up the test
        /// fixture.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            try {
                // get DOM Implementation using DOM Registry
                JavaSystem.SetProperty(DOMImplementationRegistry.PROPERTY,
                        "org.apache.xerces.dom.DOMXSImplementationSourceImpl");
                DOMImplementationRegistry registry = DOMImplementationRegistry
                        .NewInstance();

                XSImplementation impl = (XSImplementation) registry
                        .GetDOMImplementation("XS-Loader");

                fSchemaLoader = impl.CreateXSLoader(null);

                fConfig = fSchemaLoader.Config;

                // set validation feature
                fConfig.SetParameter("validate", true);

            } catch (Exception) {
                Assert.Fail("Expecting a NullPointerException");
                Console.Error.WriteLine("SETUP FAILED: XSAttributeUseAnnotationsTest");
            }
        }

        /// <summary>
        /// This method is called before every test case method, to tears down the
        /// test fixture.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);
        }

        /// <summary>Test #1.</summary>
        [Test]
        public void TestAttrUseNoAnnotations()
        {
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeUseAnnotationsTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT", "XSAttributeUseAnnotationsTest");

            XSObjectList attrUses = ct.AttributeUses;

            // Attr ref
            XSAttributeUse attr = (XSAttributeUse) attrUses.Item(0);
            XSObjectList annotations = attr.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "REF");

            // local attr
            attr = (XSAttributeUse) attrUses.Item(1);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "LOCAL");

            // attr grp ref
            attr = (XSAttributeUse) attrUses.Item(2);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "GROUP");
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestAttrUseNoSynthAnnotations()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeUseAnnotationsTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT", "XSAttributeUseAnnotationsTest");

            XSObjectList attrUses = ct.AttributeUses;

            // Attr ref
            XSAttributeUse attr = (XSAttributeUse) attrUses.Item(0);
            XSObjectList annotations = attr.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "REF");

            // local attr
            attr = (XSAttributeUse) attrUses.Item(1);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "LOCAL");

            // attr grp ref
            attr = (XSAttributeUse) attrUses.Item(2);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "GROUP");
        }

        /// <summary>Test #3</summary>
        [Test]
        public void TestAttrUseSynthAnnotations()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeUseAnnotationsTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT", "XSAttributeUseAnnotationsTest");

            XSObjectList attrUses = ct.AttributeUses;

            // Attr ref
            XSAttributeUse attr = (XSAttributeUse) attrUses.Item(0);
            XSObjectList annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "REF");

            // local attr
            attr = (XSAttributeUse) attrUses.Item(1);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "LOCAL");

            // attr grp ref
            attr = (XSAttributeUse) attrUses.Item(2);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "GROUP");
        }

        /// <summary>Test #4.</summary>
        [Test]
        public void TestAttrUseAnnotations()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeUseAnnotationsTest02.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT", "XSAttributeUseAnnotationsTest");

            XSObjectList attrUses = ct.AttributeUses;

            // Attr ref
            XSAttributeUse attr = (XSAttributeUse) attrUses.Item(0);
            XSObjectList annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "REF");

            // local attr
            attr = (XSAttributeUse) attrUses.Item(1);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "LOCAL");

            // attr grp ref
            // The attribute in the group has an annotation element
            attr = (XSAttributeUse) attrUses.Item(2);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "GROUP");
        }

        /// <summary>Test #5.</summary>
        [Test]
        public void TestAttrUseAnnotationsSynthetic()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeUseAnnotationsTest02.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT", "XSAttributeUseAnnotationsTest");

            XSObjectList attrUses = ct.AttributeUses;

            // Attr ref
            XSAttributeUse attr = (XSAttributeUse) attrUses.Item(0);
            XSObjectList annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "REF");

            // local attr
            attr = (XSAttributeUse) attrUses.Item(1);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "LOCAL");

            // attr grp ref
            // The attribute in the group has an annotation element
            attr = (XSAttributeUse) attrUses.Item(2);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "GROUP");
        }

        /// <summary>Test #6.</summary>
        [Test]
        public void TestWildAttrUseAnnotationsSynthetic()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeUseAnnotationsTest03.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT", "XSAttributeUseAnnotationsTest");

            XSObjectList attrUses = ct.AttributeUses;

            // Attr ref
            XSAttributeUse attr = (XSAttributeUse) attrUses.Item(0);
            XSObjectList annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "REF");

            XSAnnotation annotation = attr.AttrDeclaration.Annotation;
            string expected = "<annotation sn:att=\"ATT1\"  id=\"ANNOT1\" xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSAttributeUseAnnotationsTest\" xmlns:sn=\"SyntheticAnnotationNS\" > "
                    + "<appinfo>APPINFO1</appinfo>" + "</annotation>";
            ClassicAssert.AreEqual(Trim(expected), Trim(annotation
                    .AnnotationString), "REF_STRING");

            annotations = attr.AttrDeclaration.Annotations;
            ClassicAssert.AreEqual(Trim(expected), Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "REF_STRING_ANNOTATIONS");

            // local attr
            attr = (XSAttributeUse) attrUses.Item(1);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "LOCAL");

            annotation = attr.AttrDeclaration.Annotation;
            expected = "<annotation sn:att=\"ATT11\"  id=\"ANNOT6\" xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSAttributeUseAnnotationsTest\" xmlns:sn=\"SyntheticAnnotationNS\" > "
                    + "<appinfo>APPINFO6</appinfo>" + "</annotation>";
            ClassicAssert.AreEqual(Trim(expected), Trim(annotation
                    .AnnotationString), "LOCAL_STRING");

            annotations = attr.AttrDeclaration.Annotations;
            ClassicAssert.AreEqual(Trim(expected), Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "LOCAL_STRING_ANNOTATIONS");

            // attr grp ref
            // The attribute in the group has an annotation element
            attr = (XSAttributeUse) attrUses.Item(2);
            annotations = attr.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "GROUP");

            annotation = attr.AttrDeclaration.Annotation;
            expected = "<annotation id=\"ANNOT3\" xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSAttributeUseAnnotationsTest\" xmlns:sn=\"SyntheticAnnotationNS\" > "
                    + "<appinfo>APPINFO3</appinfo>" + "</annotation>";
            ClassicAssert.AreEqual(Trim(expected), Trim(annotation
                    .AnnotationString), "GROUP_STRING");

            annotations = attr.AttrDeclaration.Annotations;
            ClassicAssert.AreEqual(Trim(expected), Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "GROUP_STRING_ANNOTATIONS");
        }
    }
}
