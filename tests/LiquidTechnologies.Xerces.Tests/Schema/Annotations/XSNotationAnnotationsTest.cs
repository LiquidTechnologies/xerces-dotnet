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
// (schema/annotations/XSNotationAnnotationsTest.java, commit 12a1d295).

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
    /// Tests methods getAnnotation and getAnnotations on XSNotationDeclaration
    /// XSModel components.
    /// </summary>
    [TestFixture]
    public class XSNotationAnnotationsTest : TestCase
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
                Console.Error.WriteLine("SETUP FAILED: XSNotationAnnotationsTest");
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
        public void TestNoAnnotation()
        {
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSNotationAnnotationsTest01.xsd"));

            XSNotationDeclaration notation = model.GetNotationDeclaration(
                    "notation1", "XSNotationAnnotationsTest");
            XSAnnotation annotation = notation.Annotation;
            ClassicAssert.IsNull(annotation, "TEST1_NO_ANNOTATION");

            XSObjectList annotations = notation.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST1_NO_ANNOTATIONS");
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestSyntheticAnnotations()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSNotationAnnotationsTest01.xsd"));

            XSNotationDeclaration notation = model.GetNotationDeclaration(
                    "notation2", "XSNotationAnnotationsTest");
            XSAnnotation annotation = notation.Annotation;
            ClassicAssert.IsNotNull(annotation, "TEST2_ANNOTATION");

            XSObjectList annotations = notation.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "TEST2_ANNOTATIONS");
        }

        /// <summary>Test #3.</summary>
        [Test]
        public void TestNoSyntheticAnnotations()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSNotationAnnotationsTest01.xsd"));

            XSNotationDeclaration notation = model.GetNotationDeclaration(
                    "notation2", "XSNotationAnnotationsTest");
            XSAnnotation annotation = notation.Annotation;
            ClassicAssert.IsNull(annotation, "TEST3_NO_ANNOTATION");

            XSObjectList annotations = notation.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST3_NO_ANNOTATIONS");
        }

        /// <summary>Test #4.</summary>
        [Test]
        public void TestAnnotations()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSNotationAnnotationsTest01.xsd"));

            AnnotationsTest4(model);

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);
            model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSNotationAnnotationsTest01.xsd"));

            AnnotationsTest4(model);
        }

        private void AnnotationsTest4(XSModel model)
        {
            string expected = "<annotation id=\"ANNOT1\" xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSNotationAnnotationsTest\" xmlns:sn=\"SyntheticAnnotation\" > "
                    + "<appinfo>APPINFO1</appinfo>" + "</annotation>";

            XSNotationDeclaration notation = model.GetNotationDeclaration(
                    "notation3", "XSNotationAnnotationsTest");
            XSAnnotation annotation = notation.Annotation;
            ClassicAssert.IsNotNull(annotation, "TEST4_ANNOTATION");
            ClassicAssert.AreEqual(Trim(expected), Trim(annotation
                    .AnnotationString), "TEST4_ANNOTATION_EQ");

            XSObjectList annotations = notation.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "TEST4_ANNOTATIONS");
            ClassicAssert.AreEqual(Trim(expected), Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST4_ANNOTATIONS_EQ");
        }

        /// <summary>Test #5.</summary>
        [Test]
        public void TestAnnotationsWithSynth()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);
            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSNotationAnnotationsTest01.xsd"));

            AnnotationsTest5(model);

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);
            model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSNotationAnnotationsTest01.xsd"));

            AnnotationsTest5(model);
        }

        private void AnnotationsTest5(XSModel model)
        {
            string expected = "<annotation sn:att=\"synth\" id=\"ANNOT2\" xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSNotationAnnotationsTest\" xmlns:sn=\"SyntheticAnnotation\" > "
                    + "<documentation>DOC1</documentation>" + "</annotation>";

            XSNotationDeclaration notation = model.GetNotationDeclaration(
                    "notation4", "XSNotationAnnotationsTest");
            XSAnnotation annotation = notation.Annotation;
            ClassicAssert.IsNotNull(annotation, "TEST5_ANNOTATION");
            ClassicAssert.AreEqual(Trim(expected), Trim(annotation
                    .AnnotationString), "TEST5_ANNOTATION_EQ");

            XSObjectList annotations = notation.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "TEST5_ANNOTATIONS");
            ClassicAssert.AreEqual(Trim(expected), Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST5_ANNOTATIONS_EQ");
        }
    }
}
