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
// (schema/annotations/XSAttributeGroupAnnotationsTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Annotations
{
    /// <summary>
    /// Tests methods getAnnotation and getAnnotations of XSAttributeGroupDefinition
    /// XSModel components
    /// </summary>
    [TestFixture]
    public class XSAttributeGroupAnnotationsTest : TestCase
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
                Console.Error.WriteLine("SETUP FAILED: XSAttributeGroupAnnotationsTest");
            }
        }

        /// <summary>
        /// This method is called after every test case method, to tear down the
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
        public void TestNoAnnotation()
        {
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest01.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");
            XSAnnotation annotation = AG.Annotation;

            ClassicAssert.IsNull(annotation);
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestNoAnnotations()
        {
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest01.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");
            XSObjectList annotations = AG.Annotations;

            ClassicAssert.AreEqual(0, annotations.Length);
        }

        /// <summary>Test #3.</summary>
        [Test]
        public void TestAnnotation()
        {
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest02.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");
            XSAnnotation annotation = AG.Annotation;

            string expectedResult = "<annotation id=\"ANNOT1\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSAttributeGroupAnnotationsTest\" >"
                    + "<appinfo source=\"None\">"
                    + "<!-- No Appinfo -->"
                    + "</appinfo><documentation>ANNOT1 should be seen</documentation>"
                    + "</annotation>";

            string actual = annotation.AnnotationString;

            ClassicAssert.AreEqual(Trim(expectedResult), Trim(actual));
        }

        /// <summary>Test #4.</summary>
        [Test]
        public void TestAnnotations()
        {
            string resourceURL = GetResourceURL("XSAttributeGroupAnnotationsTest02.xsd");
            XSModel model = fSchemaLoader.LoadURI(resourceURL);

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");
            XSObjectList annotations = AG.Annotations;

            string expectedResult = "<annotation id=\"ANNOT1\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSAttributeGroupAnnotationsTest\" >"
                    + "<appinfo source=\"None\">"
                    + "<!-- No Appinfo -->"
                    + "</appinfo><documentation>ANNOT1 should be seen</documentation>"
                    + "</annotation>";

            for (int i = 0; i < annotations.Length; i++) {
                XSAnnotation annotation = (XSAnnotation) annotations.Item(i);
                string actual = annotation.AnnotationString;
                ClassicAssert.AreEqual(Trim(expectedResult), Trim(actual));
            }

            AG = model.GetAttributeGroup("AG2", "XSAttributeGroupAnnotationsTest");
            annotations = AG.Annotations;

            expectedResult = "<annotation id=\"ANNOT2\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSAttributeGroupAnnotationsTest\" >"
                    + "</annotation>";

            for (int i = 0; i < annotations.Length; i++) {
                XSAnnotation annotation = (XSAnnotation) annotations.Item(i);
                string actual = annotation.AnnotationString;
                ClassicAssert.AreEqual(Trim(expectedResult), Trim(actual));
            }
        }

        /// <summary>Test #5.</summary>
        [Test]
        public void TestSyntheticAnnotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest03.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");
            XSAnnotation annotation = AG.Annotation;

            ClassicAssert.IsNotNull(annotation, "Synthetic Annotation Null");
        }

        /// <summary>Test #6.</summary>
        [Test]
        public void TestSyntheticAnnotation6()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest03.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");
            XSObjectList annotations = AG.Annotations;

            ClassicAssert.AreEqual(1, annotations.Length, "Synthetic Annotation Empty");
        }

        /// <summary>Test #7</summary>
        [Test]
        public void TestNoSyntheticAnnotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest03.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");
            XSAnnotation annotation = AG.Annotation;

            ClassicAssert.IsNull(annotation, "Synthetic Annotation Not Null");
        }

        /// <summary>Test #8</summary>
        [Test]
        public void TestSyntheticAnnotationsAbsent()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest03.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG1",
                    "XSAttributeGroupAnnotationsTest");
            XSObjectList annotations = AG.Annotations;

            ClassicAssert.AreEqual(0, annotations.Length, "Synthetic Annotation Empty");
        }

        /// <summary>Test #9.</summary>
        [Test]
        public void TestAnnotationsInGroup()
        {
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSAttributeGroupAnnotationsTest04.xsd"));

            XSAttributeGroupDefinition AG = model.GetAttributeGroup("AG",
                    "XSAttributeGroupAnnotationsTest");

            XSObjectList annotations = AG.Annotations;

            string expectedResult = "<annotation id=\"ANNOT1\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSAttributeGroupAnnotationsTest\" >"
                    + "<appinfo source=\"None\">"
                    + "<!-- No Appinfo -->"
                    + "</appinfo><documentation>ANNOT1 should be seen</documentation>"
                    + "</annotation>";

            for (int i = 0; i < annotations.Length; i++) {
                XSAnnotation annotation = (XSAnnotation) annotations.Item(i);
                string actual = annotation.AnnotationString;
                ClassicAssert.AreEqual(Trim(expectedResult), Trim(actual));
            }
        }
    }
}
