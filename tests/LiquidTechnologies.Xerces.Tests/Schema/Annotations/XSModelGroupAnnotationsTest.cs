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
// (schema/annotations/XSModelGroupAnnotationsTest.java, commit 12a1d295).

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
    /// Tests methods getAnnotation and getAnnotations on XSModelGroup XSModel
    /// components.
    /// </summary>
    [TestFixture]
    public class XSModelGroupAnnotationsTest : TestCase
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
                Console.Error.WriteLine("SETUP FAILED: XSModelGroupDefinitionTest");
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
        public void TestGroup1Annotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));
            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("group1",
                    "XSModelGroup");

            XSModelGroup group = mgd.ModelGroup;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.IsNull(annotation, "TEST1_NO_ANNOTATION");
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST1_NO_ANNOTATIONS");
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestGroup2Annotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("group2",
                    "XSModelGroup");
            XSModelGroup group = mgd.ModelGroup;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.IsNull(annotation, "TEST2_NO_ANNOTATION");
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST2_NO_ANNOTATIONS");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            mgd = model.GetModelGroupDefinition("group2", "XSModelGroup");
            group = mgd.ModelGroup;

            annotation = group.Annotation;
            ClassicAssert.IsNotNull(annotation, "TEST2_SYNTH_ANNOTATION");
            annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations.Length, "TEST2_SYNTH_ANNOTATIONS");
        }

        /// <summary>Test #3.</summary>
        private void Group3AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT1\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" xmlns:sv=\"XSModelGroup\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("group3",
                    "XSModelGroup");
            XSModelGroup groupChoice = mgd.ModelGroup;
            XSParticle choiceparticle = (XSParticle) groupChoice.Particles
                    .Item(0);
            XSModelGroup group = (XSModelGroup) choiceparticle.Term;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST3_NO_ANNOTATION_" + synth);
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST3_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST3_NO_ANNOTATIONS_" + synth);
        }

        [Test]

        public void TestGroup3Annotation()
        {
            Group3AnnotationTest(false);
            Group3AnnotationTest(true);
        }

        /// <summary>Test #4.</summary>
        private void Group4AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation sn:att=\"SA1\"  id=\"ANNOT2\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("group4",
                    "XSModelGroup");
            XSModelGroup group = mgd.ModelGroup;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST4_NO_ANNOTATION_" + synth);
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST4_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST4_NO_ANNOTATIONS_" + synth);
        }

        [Test]

        public void TestGroup4Annotation()
        {
            Group4AnnotationTest(false);
            Group4AnnotationTest(true);
        }

        /// <summary>Test #5.</summary>
        private void Group5AnnotationTest(bool? synth)
        {
            string expected1 = Trim("<annotation sn:att=\"SA2\"  id=\"ANNOT3\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");
            string expected2 = Trim("<annotation sn:att=\"SA2\"  id=\"ANNOT4\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("group5",
                    "XSModelGroup");
            XSModelGroup group = mgd.ModelGroup;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.AreEqual(expected1, Trim(annotation.AnnotationString), "TEST5.1_NO_ANNOTATION_" + synth);
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST5.1_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected1, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST5.1_NO_ANNOTATIONS_" + synth);

            group = (XSModelGroup) ((XSParticle) group.Particles.Item(0))
                    .Term;
            annotation = group.Annotation;
            ClassicAssert.AreEqual(expected2, Trim(annotation.AnnotationString), "TEST5.2_NO_ANNOTATION_" + synth);
            annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST5.2_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST5.2_NO_ANNOTATIONS_" + synth);
        }

        [Test]

        public void TestGroup5Annotation()
        {
            Group5AnnotationTest(false);
            Group5AnnotationTest(true);
        }

        /// <summary>Test #6.</summary>
        private void Group6AnnotationTest(bool? synth)
        {
            string expected1 = Trim("<annotation sn:att=\"SA2\"  id=\"ANNOT5\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");
            string expected2 = Trim("<annotation sn:att=\"SA3\"  id=\"ANNOT6\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");
            string expected3 = Trim("<annotation id=\"ANNOT7\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("group6",
                    "XSModelGroup");
            XSModelGroup group = mgd.ModelGroup;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.AreEqual(expected1, Trim(annotation.AnnotationString), "TEST6.1_NO_ANNOTATION_" + synth);
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST6.1_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected1, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6.1_NO_ANNOTATIONS_" + synth);

            group = (XSModelGroup) ((XSParticle) group.Particles.Item(0))
                    .Term;
            annotation = group.Annotation;
            ClassicAssert.AreEqual(expected2, Trim(annotation.AnnotationString), "TEST6.2_NO_ANNOTATION_" + synth);
            annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST6.2_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6.2_NO_ANNOTATIONS_" + synth);

            group = (XSModelGroup) ((XSParticle) group.Particles.Item(0))
                    .Term;
            annotation = group.Annotation;
            ClassicAssert.AreEqual(expected3, Trim(annotation.AnnotationString), "TEST6.3_NO_ANNOTATION_" + synth);
            annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST6.3_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected3, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6.3_NO_ANNOTATIONS_" + synth);
        }

        [Test]

        public void TestGroup6Annotation()
        {
            Group6AnnotationTest(false);
            Group6AnnotationTest(true);
        }

        /// <summary>Test #7.</summary>
        private void Group7AnnotationTest(bool? synth)
        {
            string expected1 = Trim("<annotation sn:att=\"SA1\"  id=\"ANNOT8\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");
            string expected2 = Trim("<annotation sn:att=\"SA1\"  "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "<documentation>SYNTHETIC_ANNOTATION</documentation></annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("group7",
                    "XSModelGroup");
            XSModelGroup group = mgd.ModelGroup;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.AreEqual(expected1, Trim(annotation.AnnotationString), "TEST7.1_ANNOTATION_" + synth);
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST7.1_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected1, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7.1_ANNOTATIONS_" + synth);

            if (synth == true) {
                group = (XSModelGroup) ((XSParticle) group.Particles.Item(0))
                        .Term;
                annotation = group.Annotation;
                ClassicAssert.AreEqual(expected2, Trim(annotation.AnnotationString), "TEST7.2_ANNOTATION_" + synth);
                annotations = group.Annotations;
                ClassicAssert.AreEqual(1, annotations
                        .Length, "TEST7.2_ANNOTATIONS_" + synth);
                ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0))
                                .AnnotationString), "TEST7.2_ANNOTATIONS_" + synth);
            }
        }

        [Test]

        public void TestGroup7Annotation()
        {
            Group7AnnotationTest(false);
            Group7AnnotationTest(true);
        }

        /// <summary>Test #8.</summary>
        private void Group8AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation sn:att=\"SA1\"  id=\"ANNOT2\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT1", "XSModelGroup");
            XSParticle particle = ct.Particle;
            XSModelGroup group = (XSModelGroup) particle.Term;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST8_NO_ANNOTATION_" + synth);
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST8_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST8_NO_ANNOTATIONS_" + synth);
        }

        [Test]

        public void TestGroup8Annotation()
        {
            Group8AnnotationTest(false);
            Group8AnnotationTest(true);
        }

        /// <summary>Test #9.</summary>
        private void Group9AnnotationTest(bool? synth)
        {
            string expected = Trim("<annotation sn:att=\"SA2\"  id=\"ANNOT12\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSModelGroupTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT3", "XSModelGroup");
            XSParticle particle = ct.Particle;
            XSModelGroup group = (XSModelGroup) particle.Term;

            XSAnnotation annotation = group.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST9_NO_ANNOTATION_" + synth);
            XSObjectList annotations = group.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST9_NO_ANNOTATIONS_" + synth);
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST9_NO_ANNOTATIONS_" + synth);
        }

        [Test]

        public void TestGroup9Annotation()
        {
            Group9AnnotationTest(false);
            Group9AnnotationTest(true);
        }

        // REVISIT: This appears to be a bad test. -- mrglavas
        /** public void testGroup10Annotation() {
        String expected = trim("<annotation "
        + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
        + "xmlns:sv=\"XSModelGroup\" xmlns:sn=\"SyntheticAnnotation\" > "
        + "</annotation>");
        
        XSModel model = fSchemaLoader
        .loadURI(getResourceURL("XSModelGroupTest01.xsd"));
        
        XSComplexTypeDefinition type = (XSComplexTypeDefinition) model
        .getTypeDefinition("CT4", "XSModelGroup");
        XSModelGroup modelGroup = (XSModelGroup) type.getParticle().getTerm();
        
        XSAnnotation annotation = modelGroup.getAnnotation();
        XSObjectList annotations = modelGroup.getAnnotations();
        assertNull("TEST10_NO_ANNOTATIONS_CT4", annotation);
        assertEquals("TEST10_NO_ANNOTATIONS_CT4", annotations.getLength(), 0);
        
        type = (XSComplexTypeDefinition) model.getTypeDefinition("CT5",
        "XSModelGroup");
        annotation = modelGroup.getAnnotation();
        annotations = modelGroup.getAnnotations();
        assertNull("TEST10_NO_ANNOTATIONS_CT5", annotation);
        assertEquals("TEST10_NO_ANNOTATIONS_CT5", annotations.getLength(), 0);
        
        XSParticle part = (XSParticle) type.getParticle();
        assertEquals("TEST10_NO_ANNOTATIONS_CT5", expected,
        trim(((XSAnnotation) part.getAnnotations().item(0))
        .getAnnotationString()));
        } **/
    }
}
