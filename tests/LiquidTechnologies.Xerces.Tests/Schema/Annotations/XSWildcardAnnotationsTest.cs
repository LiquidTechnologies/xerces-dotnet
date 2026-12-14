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
// (schema/annotations/XSWildcardAnnotationsTest.java, commit 12a1d295).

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
    /// Tests methods getAnnotation and getAnnotations on XSWildcard XSModel
    /// components.
    /// </summary>
    [TestFixture]
    public class XSWildcardAnnotationsTest : TestCase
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
                Console.Error.WriteLine("SETUP FAILED: XSWildcardTest");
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
        public void TestAttrWCNoAnnotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSWildcardTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("test",
                    "XSWildcardTest");
            XSWildcard attrWC = ((XSComplexTypeDefinition) elem.TypeDefinition)
                    .AttributeWildcard;

            XSAnnotation annotation = attrWC.Annotation;
            ClassicAssert.IsNull(annotation, "TEST1_ATTRWC_NO_ANNOTATION");

            XSObjectList annotations = attrWC.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST1_ATTRWC_NO_ANNOTATIONS");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSWildcardTest01.xsd"));

            elem = model.GetElementDeclaration("test", "XSWildcardTest");
            attrWC = ((XSComplexTypeDefinition) elem.TypeDefinition)
                    .AttributeWildcard;

            annotation = attrWC.Annotation;
            ClassicAssert.IsNotNull(annotation, "TEST1_ATTRWC_SYNTH_ANNOTATION");

            annotations = attrWC.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST1_ATTRWC_SYNTHO_ANNOTATIONS");
        }

        /// <summary>Test #2.</summary>
        [Test]
        public void TestAttrWCAnnotation()
        {
            AttrWCAnnotationTest(false);
            AttrWCAnnotationTest(true);
        }

        private XSModel GetXSModel(bool synthetic)
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSWildcardTest01.xsd"));

            return model;
        }

        private void AttrWCAnnotationTest(bool synthetic)
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH\" "
                    + "id=\"ANNOT4\" xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSWildcardTest\" xmlns:sn=\"SyntheticAnnotation\" > "
                    + "<appinfo>APPINFO</appinfo><documentation>DOC</documentation>"
                    + "</annotation>");

            XSModel model = GetXSModel(synthetic);

            XSElementDeclaration elem = model.GetElementDeclaration("root",
                    "XSWildcardTest");
            XSWildcard attrWC = ((XSComplexTypeDefinition) elem.TypeDefinition)
                    .AttributeWildcard;

            XSAnnotation annotation = attrWC.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation.AnnotationString), "TEST2_ATTRWC_ANNOTATION_" + synthetic);

            XSObjectList annotations = attrWC.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST2_ATTRWC_ANNOTATIONS_" + synthetic);
        }

        /// <summary>Test #3.</summary>
        [Test]
        public void TestAttGpWCAnnotations()
        {
            AttrgpWCAnnotationTest(false);
            AttrgpWCAnnotationTest(true);
        }

        private void AttrgpWCAnnotationTest(bool synthetic)
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH\" "
                    + "id=\"ANNOT5\" xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSWildcardTest\" xmlns:sn=\"SyntheticAnnotation\" > "
                    + "<appinfo>APPINFO</appinfo><documentation>DOC</documentation>"
                    + "</annotation>");

            XSModel model = GetXSModel(synthetic);

            XSAttributeGroupDefinition attgp = model.GetAttributeGroup("attgrp",
                    "XSWildcardTest");
            XSWildcard attrWC = attgp.AttributeWildcard;

            XSAnnotation annotation = attrWC.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation.AnnotationString), "TEST3_ATTRWC_ANNOTATION_" + synthetic);

            XSObjectList annotations = attrWC.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST3_ATTRWC_ANNOTATIONS_" + synthetic);
        }

        /// <summary>Test #4.</summary>
        [Test]
        public void TestElemWCNoAnnotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            false);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSWildcardTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("root",
                    "XSWildcardTest");
            XSParticle seq = ((XSComplexTypeDefinition) elem.TypeDefinition)
                    .Particle;
            XSModelGroup mg = (XSModelGroup) seq.Term;
            XSParticle anyPart = (XSParticle) mg.Particles.Item(1);
            XSWildcard elemWC = (XSWildcard) anyPart.Term;

            XSAnnotation annotation = elemWC.Annotation;
            ClassicAssert.IsNull(annotation, "TEST4_ELEMWC_NO_ANNOTATION");

            XSObjectList annotations = elemWC.Annotations;
            ClassicAssert.AreEqual(0, annotations.Length, "TEST4_ELEMWC_NO_ANNOTATIONS");
        }

        /// <summary>Test #5.</summary>
        [Test]
        public void TestElemWCSynthAnnotation()
        {
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSWildcardTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("root",
                    "XSWildcardTest");
            XSParticle seq = ((XSComplexTypeDefinition) elem.TypeDefinition)
                    .Particle;
            XSModelGroup mg = (XSModelGroup) seq.Term;
            XSParticle anyPart = (XSParticle) mg.Particles.Item(2);
            XSWildcard elemWC = (XSWildcard) anyPart.Term;

            XSAnnotation annotation = elemWC.Annotation;
            ClassicAssert.IsNotNull(annotation, "TEST5_ELEMWC_SYNTH_ANNOTATION");

            XSObjectList annotations = elemWC.Annotations;
            ClassicAssert.AreEqual(1, annotations
                    .Length, "TEST5_ELEMWC_SYNTH_ANNOTATIONS");
        }

        /// <summary>Test #6.</summary>
        [Test]
        public void TestElemWCAnnotation()
        {
            string expected = Trim("<annotation id=\"ANNOT1\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSWildcardTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "</annotation>");
            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSWildcardTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("root",
                    "XSWildcardTest");
            XSParticle seq = ((XSComplexTypeDefinition) elem.TypeDefinition)
                    .Particle;
            XSModelGroup mg = (XSModelGroup) seq.Term;
            XSParticle anyPart = (XSParticle) mg.Particles.Item(3);
            XSWildcard elemWC = (XSWildcard) anyPart.Term;

            XSAnnotation annotation = elemWC.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST6_ELEMWC_ANNOTATION");

            XSObjectList annotations = elemWC.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST6_ELEMWC_ANNOTATIONS");
        }

        /// <summary>Test #7.</summary>
        [Test]
        public void TestElemWCAnnotationnoSynth()
        {
            string expected = Trim("<annotation sn:attr=\"SYNTH\"  id=\"ANNOT2\" "
                    + "xmlns=\"http://www.w3.org/2001/XMLSchema\" "
                    + "xmlns:sv=\"XSWildcardTest\" xmlns:sn=\"SyntheticAnnotation\" >"
                    + "<appinfo>APPINFO</appinfo><documentation>DOC</documentation>"
                    + "</annotation>");

            fConfig
                    .SetParameter(
                            "http://apache.org/xml/features/generate-synthetic-annotations",
                            true);

            XSModel model = fSchemaLoader
                    .LoadURI(GetResourceURL("XSWildcardTest01.xsd"));

            XSElementDeclaration elem = model.GetElementDeclaration("root",
                    "XSWildcardTest");
            XSParticle seq = ((XSComplexTypeDefinition) elem.TypeDefinition)
                    .Particle;
            XSModelGroup mg = (XSModelGroup) seq.Term;
            XSParticle anyPart = (XSParticle) mg.Particles.Item(4);
            XSWildcard elemWC = (XSWildcard) anyPart.Term;

            XSAnnotation annotation = elemWC.Annotation;
            ClassicAssert.AreEqual(expected, Trim(annotation
                    .AnnotationString), "TEST7_ELEMWC_ANNOTATION");

            XSObjectList annotations = elemWC.Annotations;
            ClassicAssert.AreEqual(expected, Trim(((XSAnnotation) annotations.Item(0)).AnnotationString), "TEST7_ELEMWC_ANNOTATIONS");
        }
    }
}
