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
// (schema/annotations/XSParticleAnnotationsTest.java, commit 12a1d295).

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
    /// Tests methods getAnnotation and getAnnotations on XSParticle XSModel
    /// components.
    /// </summary>
    [TestFixture]
    public class XSParticleAnnotationsTest : TestCase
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
                Console.Error.WriteLine("SETUP FAILED: XSParticleTest");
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
        public void TestNoAnnotations()
        {
            NoAnnotationsTest(false);
            NoAnnotationsTest(true);
        }

        private void NoAnnotationsTest(bool? synth)
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSParticleTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT1", "XSParticleTest");

            XSModelGroup sequence = (XSModelGroup) ct.Particle.Term;
            XSParticle element = (XSParticle) sequence.Particles.Item(0);
            XSObjectList annotations = element.Annotations;
            ClassicAssert.AreEqual(0, annotations
                    .Length, "TEST1_NO_ANNOTATIONS_" + synth);

            XSParticle any = (XSParticle) sequence.Particles.Item(1);
            annotations = any.Annotations;
            ClassicAssert.AreEqual(0, annotations
                    .Length, "TEST1_NO_ANNOTATIONS_" + synth);

            XSParticle choice = (XSParticle) sequence.Particles.Item(1);
            annotations = choice.Annotations;
            ClassicAssert.AreEqual(0, annotations
                    .Length, "TEST1_NO_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestSynthAnnotations()
        {
            SynthAnnotationsTest(false);
            SynthAnnotationsTest(true);
        }

        private void SynthAnnotationsTest(bool? synth)
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSParticleTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT2", "XSParticleTest");

            XSModelGroup sequence = (XSModelGroup) ct.Particle.Term;
            XSParticle element = (XSParticle) sequence.Particles.Item(0);
            XSObjectList annotations = element.Annotations;
            ClassicAssert.AreEqual((synth.Value == true) ? 1 : 0, annotations.Length, "TEST2_NO_ANNOTATIONS_" + synth);

            XSParticle any = (XSParticle) sequence.Particles.Item(1);
            annotations = any.Annotations;
            ClassicAssert.AreEqual((synth.Value == true) ? 1 : 0, annotations.Length, "TEST2_NO_ANNOTATIONS_" + synth);

            XSParticle choice = (XSParticle) sequence.Particles.Item(1);
            annotations = choice.Annotations;
            ClassicAssert.AreEqual((synth.Value == true) ? 1 : 0, annotations.Length, "TEST2_NO_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #3.</summary>
        [Test]
        public void TestAllSynthAnnotations()
        {
            SynthAllAnnotationsTest(false);
            SynthAllAnnotationsTest(true);
        }

        private void SynthAllAnnotationsTest(bool? synth)
        {
            string expected = Trim("<annotation sn:attr1=\"SYNTH1\" ns2:attr2=\"SYNTH2\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" xmlns:sn=\"SyntheticAnnotation\" "
                    + "xmlns:ns2=\"TEST\" >"
                    + "<documentation>SYNTHETIC_ANNOTATION</documentation>"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSParticleTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT3", "XSParticleTest");

            XSParticle all = ct.Particle;
            XSObjectList annotations = all.Annotations;
            ClassicAssert.AreEqual((synth.Value == true) ? 1 : 0, annotations
                    .Length, "TEST3_ANNOTATIONS_" + synth);
            if ((synth.Value == true))
                ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0))
                                .AnnotationString), "TEST3_ANNOTATIONS_" + synth);

            XSParticle element = (XSParticle) ((XSModelGroup) all.Term)
                    .Particles.Item(0);
            annotations = element.Annotations;
            ClassicAssert.AreEqual((synth.Value == true) ? 1 : 0, annotations
                    .Length, "TEST3_ANNOTATIONS_" + synth);
        }

        /// <summary>Test #4.</summary>
        [Test]
        public void Test4Annotations()
        {
            AnnotationsTest4(false);
            AnnotationsTest4(true);
        }

        private void AnnotationsTest4(bool? synth)
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH1\"  "
                    + "id=\"ANNOT1\" xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");
            string expected2 = Trim("<annotation sn:attr=\"SYNTH1\"  "
                    + "id=\"ANNOT2\" xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");
            string expected3 = Trim("<annotation "
                    + "id=\"ANNOT3\" xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSParticleTest01.xsd"));

            XSModelGroupDefinition mgd = model.GetModelGroupDefinition("GRP4",
                    "XSParticleTest");
            XSModelGroup all = mgd.ModelGroup;

            XSObjectList annotations = all.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST4_ANNOTATIONS_" + synth);

            XSParticle element = (XSParticle) all.Particles.Item(0);
            annotations = element.Annotations;
            ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST4_ANNOTATIONS_2_" + synth);

            XSElementDeclaration elementDecl = (XSElementDeclaration) element
                    .Term;
            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) elementDecl
                    .TypeDefinition;
            XSParticle choice = ct.Particle;
            annotations = choice.Annotations;
            ClassicAssert.AreEqual(expected3, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST4_ANNOTATIONS_3_" + synth);
        }

        /// <summary>Test #5.</summary>
        [Test]
        public void Test5Annotations()
        {
            AnnotationsTest5(false);
            AnnotationsTest5(true);
        }

        private void AnnotationsTest5(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT5\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" ></annotation>");
            string expected2 = Trim("<annotation id=\"ANNOT4\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" ></annotation>");
            string expected3 = Trim("<annotation sn:attr=\"SYNTH\"  "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "<documentation>SYNTHETIC_ANNOTATION</documentation></annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSParticleTest01.xsd"));

            XSElementDeclaration elem1 = model.GetElementDeclaration("elem1",
                    "XSParticleTest");
            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) elem1
                    .TypeDefinition;
            XSComplexTypeDefinition ctb = (XSComplexTypeDefinition) ct
                    .BaseType;
            XSParticle sequence = ctb.Particle;
            XSModelGroup sequencegrp = (XSModelGroup) sequence.Term;
            XSParticle elem2 = (XSParticle) sequencegrp.Particles.Item(0);
            XSElementDeclaration elemDecl2 = (XSElementDeclaration) elem2.Term;

            XSObjectList annotations = elem2.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST5_ANNOTATIONS_1_" + synth);

            annotations = elemDecl2.Annotations;
            ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST5_ANNOTATIONS_2_" + synth);

            if ((synth.Value == true)) {
                XSParticle elem3 = (XSParticle) sequencegrp.Particles.Item(1);
                XSElementDeclaration elemDecl3 = (XSElementDeclaration) elem3
                        .Term;

                annotations = elem3.Annotations;
                ClassicAssert.AreEqual(0, annotations
                        .Length, "TEST5_ANNOTATIONS_3_" + synth);

                annotations = elemDecl3.Annotations;
                ClassicAssert.AreEqual(expected3, Trim(((XSAnnotation) annotations.Item(0))
                                .AnnotationString), "TEST5_ANNOTATIONS_4_" + synth);
            }
        }

        /// <summary>Test #6.</summary>
        [Test]
        public void Test6Annotations()
        {
            AnnotationsTest6(false);
            AnnotationsTest6(true);
        }

        private void AnnotationsTest6(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT7\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" ></annotation>");
            string expected2 = Trim("<annotation id=\"ANNOT6\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" ></annotation>");
            string expected3 = Trim("<annotation sn:attr=\"SYNTH\"  "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "<documentation>SYNTHETIC_ANNOTATION</documentation></annotation>");
            string expected4 = Trim("<annotation id=\"ANNOT8\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" ></annotation>");
            string expected5 = Trim("<annotation id=\"ANNOT8\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" ></annotation>");
            string expected6 = Trim("<annotation sn:attr=\"SYNTH\"  "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "<documentation>SYNTHETIC_ANNOTATION</documentation></annotation>");
            string expected7 = Trim("<annotation sn:attr=\"SYNTH\" id=\"ANNOT9\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" ></annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSParticleTest01.xsd"));

            XSElementDeclaration elem1 = model.GetElementDeclaration("elem2",
                    "XSParticleTest");
            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) elem1
                    .TypeDefinition;
            XSParticle sequence = ct.Particle;
            XSModelGroup sequencegrp = (XSModelGroup) sequence.Term;

            XSParticle elem2 = (XSParticle) sequencegrp.Particles.Item(0);
            XSElementDeclaration elemDecl2 = (XSElementDeclaration) elem2.Term;
            XSObjectList annotations = elem2.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6_ANNOTATIONS_1_" + synth);

            annotations = elemDecl2.Annotations;
            ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6_ANNOTATIONS_2_" + synth);

            if (synth.Value == true) {
                XSParticle elem3 = (XSParticle) sequencegrp.Particles.Item(1);
                XSElementDeclaration elemDecl3 = (XSElementDeclaration) elem3
                        .Term;

                annotations = elem3.Annotations;
                ClassicAssert.AreEqual(0, annotations
                        .Length, "TEST6_ANNOTATIONS_3_" + synth);

                annotations = elemDecl3.Annotations;
                ClassicAssert.AreEqual(expected3, Trim(((XSAnnotation) annotations.Item(0))
                                .AnnotationString), "TEST6_ANNOTATIONS_4_" + synth);
            }

            // PORT: renamed from elem3/elemDecl3, which C# does not allow after the inner block's
            XSParticle elem3b = (XSParticle) sequencegrp.Particles.Item(2);
            XSElementDeclaration elemDecl3b = (XSElementDeclaration) elem3b.Term;
            annotations = elem3b.Annotations;
            ClassicAssert.AreEqual(expected4, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6_ANNOTATIONS_1_" + synth);

            annotations = elemDecl3b.Annotations;
            ClassicAssert.AreEqual(expected5, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6_ANNOTATIONS_2_" + synth);

            if (synth.Value == true) {
                XSParticle elem4 = (XSParticle) sequencegrp.Particles.Item(3);
                XSElementDeclaration elemDecl4 = (XSElementDeclaration) elem4
                        .Term;

                annotations = elem4.Annotations;
                ClassicAssert.AreEqual(1, annotations
                        .Length, "TEST6_ANNOTATIONS_3_" + synth);

                annotations = elemDecl4.Annotations;
                ClassicAssert.AreEqual(expected6, Trim(((XSAnnotation) annotations.Item(0))
                                .AnnotationString), "TEST6_ANNOTATIONS_4_" + synth);
            }

            XSParticle any = (XSParticle) sequencegrp.Particles.Item(4);
            annotations = any.Annotations;
            ClassicAssert.AreEqual(expected7, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6_ANNOTATIONS_1_" + synth);
        }

        /// <summary>Test #7.</summary>
        [Test]
        public void Test7Annotations()
        {
            AnnotationsTest7(false);
            AnnotationsTest7(true);
        }

        private void AnnotationsTest7(bool? synth)
        {
            string expected = Trim("<annotation id=\"ANNOT10\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");
            string expected1 = Trim("<annotation id=\"ANNOT11\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");
            string expected2 = Trim("<annotation id=\"ANNOT12\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");
            string expected3 = Trim("<annotation id=\"ANNOT14\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");
            string expected4 = Trim("<annotation id=\"ANNOT15\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");
            string expected5 = Trim("<annotation id=\"ANNOT13\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSParticleTest\" "
                    + "xmlns:sn=\"SyntheticAnnotation\" >" + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            synth);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSParticleTest01.xsd"));

            XSComplexTypeDefinition ct = (XSComplexTypeDefinition) model
                    .GetTypeDefinition("CT4", "XSParticleTest");
            XSParticle choice = ct.Particle;

            XSObjectList annotations = choice.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_1_" + synth);

            XSModelGroup mg = (XSModelGroup) choice.Term;
            annotations = mg.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_2_" + synth);

            XSParticle seq = (XSParticle) mg.Particles.Item(0);
            annotations = seq.Annotations;
            ClassicAssert.AreEqual(expected1, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_3_" + synth);
            mg = (XSModelGroup) seq.Term;
            annotations = mg.Annotations;
            ClassicAssert.AreEqual(expected1, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_4_" + synth);

            XSParticle elem1 = (XSParticle) mg.Particles.Item(0);
            annotations = elem1.Annotations;
            ClassicAssert.AreEqual(expected2, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_5_" + synth);
            XSElementDeclaration elem = (XSElementDeclaration) elem1.Term;
            XSComplexTypeDefinition ct2 = (XSComplexTypeDefinition) elem
                    .TypeDefinition;
            XSParticle all = ct2.Particle;
            annotations = all.Annotations;
            ClassicAssert.AreEqual(expected3, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_6_" + synth);
            mg = (XSModelGroup) all.Term;
            annotations = mg.Annotations;
            ClassicAssert.AreEqual(expected3, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_7_" + synth);

            XSParticle seq2 = (XSParticle) mg.Particles.Item(0);
            annotations = seq2.Annotations;
            ClassicAssert.AreEqual(expected4, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_8_" + synth);

            mg = (XSModelGroup) seq.Term;
            XSParticle any = (XSParticle) mg.Particles.Item(1);
            annotations = any.Annotations;
            ClassicAssert.AreEqual(expected5, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ANNOTATIONS_9_" + synth);
        }
    }
}
