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
// (schema/annotations/XSFacetAnnotationsTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Annotations
{
    /// <summary>Tests methods getAnnotation and getAnnotations on XSFacet XSModel components.</summary>
    [TestFixture]
    public class XSFacetAnnotationsTest : TestCase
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
                Console.Error.WriteLine("SETUP FAILED: XSFacetTest");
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
        public void TestST1Annotation()
        {
            St1AnnotationTest(false);
            St1AnnotationTest(true);
        }

        private void St1AnnotationTest(bool? synth)
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST1", "XSFacetTest");
            // Item 0 is whitespace
            XSFacet length = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = length.Annotation;
            ClassicAssert.IsNull(annotation, "TEST1_NO_ANNOTATION_" + synth);
            XSObjectList annotations = length.Annotations;
            ClassicAssert.AreEqual(0, annotations
                    .Length, "TEST1_NO_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestST2Annotation()
        {
            St2AnnotationTest(false);
            St2AnnotationTest(true);
        }

        private void St2AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT3\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");
            string expected2 = Trim("<annotation id=\"ANNOT4\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST2", "XSFacetTest");
            // Item 0 is whitespace
            XSFacet minLength = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = minLength.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST2_NO_ANNOTATION_" + synth);
            XSObjectList annotations = minLength.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST2_NO_ANNOTATIONS_" + synth);

            XSFacet maxLength = (XSFacet) st.Facets.Item(2);
            annotation = maxLength.Annotation;
            ClassicAssert.AreEqual(expected2, Trim(annotation
                    .AnnotationString), "TEST2_NO_ANNOTATION_" + synth);
            annotations = maxLength.Annotations;
            ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST2_NO_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #3.</summary>
        [Test]
        public void TestST3Annotation()
        {
            St3AnnotationTest(false);
            St3AnnotationTest(true);
        }

        private void St3AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT5\" sn:attr=\"SYNTH2\""
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST3", "XSFacetTest");
            XSFacet whitespace = (XSFacet) st.Facets.Item(0);

            XSAnnotation annotation = whitespace.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST3_ANNOTATION_" + synth);
            XSObjectList annotations = whitespace.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES3_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #4.</summary>
        [Test]
        public void TestST4Annotation()
        {
            St4AnnotationTest(false);
            St4AnnotationTest(true);
        }

        private void St4AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT6\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST4", "XSFacetTest");
            // Item 0 is minInclusive
            XSFacet minInclusive = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = minInclusive.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST4_ANNOTATION_" + synth);
            XSObjectList annotations = minInclusive.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES4_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #5.</summary>
        [Test]
        public void TestST5Annotation()
        {
            St5AnnotationTest(false);
            St5AnnotationTest(true);
        }

        private void St5AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT7\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST5", "XSFacetTest");
            // Item 0 is minInclusive
            XSFacet maxInclusive = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = maxInclusive.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST5_ANNOTATION_" + synth);
            XSObjectList annotations = maxInclusive.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES5_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #6.</summary>
        [Test]
        public void TestST6Annotation()
        {
            St6AnnotationTest(false);
            St6AnnotationTest(true);
        }

        private void St6AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT8\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST6", "XSFacetTest");
            // Item 0 is minInclusive
            XSFacet fractionDigits = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = fractionDigits.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST6_ANNOTATION_" + synth);
            XSObjectList annotations = fractionDigits.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES6_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #7.</summary>
        [Test]
        public void TestST7Annotation()
        {
            St7AnnotationTest(false);
            St7AnnotationTest(true);
        }

        private void St7AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH2\" id=\"ANNOT9\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("elem1",
                    "XSFacetTest");

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) elem
                    .TypeDefinition;
            // Item 0 is minInclusive
            XSFacet fractionDigits = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = fractionDigits.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST7_ANNOTATION_" + synth);
            XSObjectList annotations = fractionDigits.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES7_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #8.</summary>
        [Test]
        public void TestST8Annotation()
        {
            St8AnnotationTest(false);
            St8AnnotationTest(true);
        }

        private void St8AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT10\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("elem2",
                    "XSFacetTest");

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) elem
                    .TypeDefinition;
            // Item 0 is minInclusive
            XSFacet fractionDigits = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = fractionDigits.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST8_ANNOTATION_" + synth);
            XSObjectList annotations = fractionDigits.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES8_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #9.</summary>
        [Test]
        public void TestS9Annotation()
        {
            St9AnnotationTest(false);
            St9AnnotationTest(true);
        }

        private void St9AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH2\" id=\"ANNOT11\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("elem3",
                    "XSFacetTest");

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) elem
                    .TypeDefinition;
            // Item 0 is minInclusive
            XSFacet fractionDigits = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = fractionDigits.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST9_ANNOTATION_" + synth);
            XSObjectList annotations = fractionDigits.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES79_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #10.</summary>
        [Test]
        public void TestST10Annotation()
        {
            St10AnnotationTest(false);
            St10AnnotationTest(true);
        }

        private void St10AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH2\" id=\"ANNOT12\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("elem4",
                    "XSFacetTest");

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) elem
                    .TypeDefinition;
            XSAttributeUse attr = (XSAttributeUse) ct.AttributeUses.Item(0);
            XSSimpleTypeDefinition st = attr.AttrDeclaration
                    .TypeDefinition;
            // Item 0 is minInclusive
            XSFacet fractionDigits = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = fractionDigits.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST10_ANNOTATION_" + synth);
            XSObjectList annotations = fractionDigits.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES10_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #11.</summary>
        [Test]
        public void TestST11Annotation()
        {
            St11AnnotationTest(false);
            St11AnnotationTest(true);
        }

        private void St11AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT14\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\"  xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST7", "XSFacetTest");
            // Item 0 is minInclusive
            XSFacet maxInclusive = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = maxInclusive.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST11_ANNOTATION_" + synth);
            XSObjectList annotations = maxInclusive.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES11_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #12.</summary>
        [Test]
        public void TestST12Annotation()
        {
            St12AnnotationTest(false);
            St12AnnotationTest(true);
        }

        private void St12AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT15\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\"  xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST8", "XSFacetTest");
            // Item 0 is minInclusive
            XSFacet length = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = length.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST12_ANNOTATION_" + synth);
            XSObjectList annotations = length.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES12_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #13.</summary>
        [Test]
        public void TestST13Annotation()
        {
            St13AnnotationTest(false);
            St13AnnotationTest(true);
        }

        private void St13AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT16\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\"  xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition stu = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST9", "XSFacetTest");
            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) stu
                    .MemberTypes.Item(0);
            // Item 0 is minInclusive
            XSFacet length = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = length.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST12_ANNOTATION_" + synth);
            XSObjectList annotations = length.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES13_ANNOTATIONS_" + synth);
        }

        /// <summary>
        /// Test #14. REVISIT: Bug if there's a synthetic annotation on a facet we
        /// don't generate it.
        /// </summary>
        [Test]
        public void TestST14Annotation()
        {
            St14AnnotationTest(false);
            St14AnnotationTest(true);
        }

        private void St14AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT17\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\"  xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            string expected1 = Trim("<annotation sn:attr=\"SYNTH1\" " +
                    "xmlns=\"http://www.w3.org/2001/XMLSchema\" " +
                    "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\"> " +
                    "<documentation>SYNTHETIC_ANNOTATION</documentation></annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST10", "XSFacetTest");
            // Item 0 is minInclusive
            XSFacet minLength = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = minLength.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST14_ANNOTATION_" + synth);
            XSObjectList annotations = minLength.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES14_ANNOTATIONS_" + synth);

            if (synth.Value == true) {
                // Item 0 is minInclusive
                XSFacet maxLength = (XSFacet) st.Facets.Item(2);

                annotation = maxLength.Annotation;
                ClassicAssert.AreEqual(expected1, Trim(annotation.AnnotationString), "TEST14_ANNOTATION_" + synth);
                annotations = maxLength.Annotations;
                ClassicAssert.AreEqual(expected1, Trim(((XSAnnotation) annotations.Item(0))
                                .AnnotationString), "TES14_ANNOTATIONS_" + synth);
            }
        }

        /// <summary>
        /// Test #15. REVISIT: Looks like a bug here...Notations do not generate
        /// synthetic annotations REVISIT: Bug if there's a synthetic annotation on a
        /// facet we don't generate it.
        /// </summary>
        [Test]
        public void TestST15Annotation()
        {
            St15AnnotationTest(false);
            St15AnnotationTest(true);
        }

        private void St15AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH1\" " +
                    "xmlns=\"http://www.w3.org/2001/XMLSchema\" " +
                    "xmlns:sv=\"XSFacetTest\" xmlns:sn=\"SyntheticAnnotation\"> " +
                    "<documentation>SYNTHETIC_ANNOTATION</documentation></annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) model
                    .GetTypeDefinition("ST11", "XSFacetTest");
            // Item 0 is minInclusive
            XSFacet maxLength = (XSFacet) st.Facets.Item(1);

            if (synth.Value == true) {
                XSAnnotation annotation = maxLength.Annotation;
                ClassicAssert.AreEqual(expected, Trim(annotation.AnnotationString), "TEST15_ANNOTATION_" + synth);
                XSObjectList annotations = maxLength.Annotations;
                ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0))
                                .AnnotationString), "TES15_ANNOTATIONS_" + synth);
            } else {
                XSAnnotation annotation = maxLength.Annotation;
                ClassicAssert.IsNull(annotation, "TEST15_ANNOTATION_" + synth);
                XSObjectList annotations = maxLength.Annotations;
                ClassicAssert.AreEqual(0, annotations
                        .Length, "TES15_ANNOTATIONS_" + synth);
            }
        }

        /// <summary>Test #16.</summary>
        [Test]
        public void TestST16Annotation()
        {
            St16AnnotationTest(false);
            St16AnnotationTest(true);
        }

        private void St16AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT18\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSFacetTest\"  xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSFacetTest01.xsd"));

            XSAttributeDeclaration attr = model.GetAttributeDeclaration("attr",
                    "XSFacetTest");

            XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) attr
                    .TypeDefinition;
            // Item 0 is minInclusive
            XSFacet maxLength = (XSFacet) st.Facets.Item(1);

            XSAnnotation annotation = maxLength.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST16_ANNOTATION_" + synth);
            XSObjectList annotations = maxLength.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TES16_ANNOTATIONS_" + synth);
        }
    }
}
