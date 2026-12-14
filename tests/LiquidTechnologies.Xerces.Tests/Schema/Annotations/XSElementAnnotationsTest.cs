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
// (schema/annotations/XSElementAnnotationsTest.java, commit 12a1d295).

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
    /// Tests methods getAnnotation and getAnnotations on XSElementDeclaration
    /// XSModel components.
    /// </summary>
    [TestFixture]
    public class XSElementAnnotationsTest : TestCase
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
                Console.Error.WriteLine("SETUP FAILED: XSElementTest");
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
        public void TestElem1Annotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSElementTest01.xsd"));
            XSElementDeclaration elem = model.GetElementDeclaration("elem1",
                    "XSElement");

            XSAnnotation annotation = elem.Annotation;
            ClassicAssert.IsNull(annotation, "TEST1_NO_ANNOTATION");
            XSObjectList annotations = elem.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST1_NO_ANNOTATIONS");
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestElem2Annotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSElementTest01.xsd"));
            XSElementDeclaration elem = model.GetElementDeclaration("elem2",
                    "XSElement");

            XSAnnotation annotation = elem.Annotation;
            ClassicAssert.IsNull(annotation, "TEST2_NO_ANNOTATION");
            XSObjectList annotations = elem.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST2_NO_ANNOTATIONS");
        }

        /// <summary>Test #3.</summary>
        [Test]
        public void TestElem2SynthAnnotation()
        {
            string expected = Trim("<annotation sn:att=\"SYNTH\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSElement\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "<documentation>SYNTHETIC_ANNOTATION</documentation>"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSElementTest01.xsd"));
            XSElementDeclaration elem = model.GetElementDeclaration("elem2",
                    "XSElement");

            XSAnnotation annotation = elem.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST3_ANNOTATION");
            XSObjectList annotations = elem.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST3_ANNOTATIONS");
        }

        /// <summary>Test #4.</summary>
        [Test]
        public void TestElem3Annotation()
        {
            string expected = Trim("<annotation id=\"ANNOT1\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSElement\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSElementTest01.xsd"));
            XSElementDeclaration elem = model.GetElementDeclaration("elem3",
                    "XSElement");

            XSAnnotation annotation = elem.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST3_ANNOTATION");
            XSObjectList annotations = elem.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST3_ANNOTATIONS");
        }

        /// <summary>Test #5.</summary>
        [Test]
        public void TestElem4Annotation()
        {
            string expected = Trim("<annotation sn:att=\"SYNTH\"  id=\"ANNOT2\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSElement\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSElementTest01.xsd"));
            XSElementDeclaration elem = model.GetElementDeclaration("elem4",
                    "XSElement");

            XSAnnotation annotation = elem.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST4_NO_SYNTH_ANNOTATION");
            XSObjectList annotations = elem.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST4_NO_SYNTH_ANNOTATIONS");
        }

        /// <summary>Test #6.</summary>
        [Test]
        public void TestElem5Annotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSElementTest01.xsd"));
            XSElementDeclaration elem = model.GetElementDeclaration("elem5",
                    "XSElement");

            XSAnnotation annotation = elem.Annotation;
            ClassicAssert.IsNull(annotation, "TEST5_NO_ANNOTATION");
            XSObjectList annotations = elem.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST5_NO_ANNOTATIONS");
        }

        /// <summary>Test #6.</summary>
        [Test]
        public void TestElem6Annotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSElementTest01.xsd"));
            XSElementDeclaration elem = model.GetElementDeclaration("elem6",
                    "XSElement");

            XSAnnotation annotation = elem.Annotation;
            ClassicAssert.IsNull(annotation, "TEST5_NO_ANNOTATION");
            XSObjectList annotations = elem.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST5_NO_ANNOTATIONS");
        }
    }
}
