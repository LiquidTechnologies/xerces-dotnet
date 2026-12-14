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
// (schema/config/FeaturePropagationTest.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    [TestFixture]
    public class FeaturePropagationTest
    {
        public readonly string FEATURE_STRING_DEFAULT_FALSE = "http://apache.org/xml/features/honour-all-schemaLocations";

        public readonly string FEATURE_STRING_DEFAULT_TRUE = "http://apache.org/xml/features/validation/schema-full-checking";

        public readonly string SECURITY_MANAGER = "http://apache.org/xml/properties/security-manager";

        [Test]
        public void TestPropertyReset()
        {
            SchemaFactory factory = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            Schema schema = MakeSchema(factory, null);
            Validator validator = schema.NewValidator();
            object beforeReset = validator.GetProperty(SECURITY_MANAGER);
            validator.SetProperty(SECURITY_MANAGER, null);
            object changed = validator.GetProperty(SECURITY_MANAGER);
            ClassicAssert.IsFalse(beforeReset != changed, "Property value should have changed after calling setProperty().");
            validator.Reset();
            object afterReset = validator.GetProperty(SECURITY_MANAGER);
            ClassicAssert.IsTrue(beforeReset == afterReset, "Property value should be the same after calling reset()");
        }

        [Test]
        public void TestFeatureReset()
        {
            SchemaFactory factory = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            Schema schema = MakeSchema(factory, null);
            Validator validator = schema.NewValidator();
            validator.SetFeature(FEATURE_STRING_DEFAULT_TRUE, false);
            validator.SetFeature(FEATURE_STRING_DEFAULT_FALSE, true);
            validator.Reset();
            bool value = validator.GetFeature(FEATURE_STRING_DEFAULT_TRUE);
            ClassicAssert.IsTrue(value, "After reset, value of feature on Validator should be true.");
            value = validator.GetFeature(FEATURE_STRING_DEFAULT_FALSE);
            ClassicAssert.IsFalse(value, "After reset, value of feature on Validator should be false.");
        }

        [Test]
        public void TestSecureProcessingFeaturePropagationAndReset()
        {
            SchemaFactory factory = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            bool value;
            value = factory.GetFeature(XMLConstants.FEATURE_SECURE_PROCESSING);
            ClassicAssert.IsFalse(value, "Default value of feature on SchemaFactory should have been false.");
            factory.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
            Schema schema = MakeSchema(factory, null);
            Validator validator = schema.NewValidator();
            value = validator.GetFeature(XMLConstants.FEATURE_SECURE_PROCESSING);
            ClassicAssert.IsTrue(value, "Value of feature on Validator should have been true.");
            validator.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, false);
            value = validator.GetFeature(XMLConstants.FEATURE_SECURE_PROCESSING);
            ClassicAssert.IsFalse(value, "Value of feature on Validator should have been false.");
            validator.Reset();
            value = validator.GetFeature(XMLConstants.FEATURE_SECURE_PROCESSING);
            ClassicAssert.IsTrue(value, "After reset, value of feature on Validator should be true.");
        }

        /*
        * Using four basically identical tests to try out the different
        * instance classes of Schema.  They shouldn't differ, because the relevant
        * code is in a common base class.
        */
        [Test]
        public void TestFeaturePropagationNull()
        {
            CheckFeaturesOnValidator(null);
        }

        [Test]
        public void TestFeaturePropagationEmpty()
        {
            CheckFeaturesOnValidator(new Source[] {});
        }

        [Test]
        public void TestFeaturePropagationSingle()
        {
            CheckFeaturesOnValidator(new Source[] {MakeSource("base.xsd")});
        }

        [Test]
        public void TestFeaturePropagationMultiple()
        {
            CheckFeaturesOnValidator(new Source[] {MakeSource("base.xsd"), MakeSource("idc.xsd")});
        }

        private void CheckFeaturesOnValidator(Source[] sources)
        {
            try {
                SchemaFactory factory = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
                Schema schema = MakeSchema(factory, sources);
                Validator validator = schema.NewValidator();
                bool value;
                value = validator.GetFeature(FEATURE_STRING_DEFAULT_TRUE);
                ClassicAssert.IsTrue(value, "Default value of feature on Validator should have been true.");
                value = validator.GetFeature(FEATURE_STRING_DEFAULT_FALSE);
                ClassicAssert.IsFalse(value, "Default value of feature on Validator should have been false.");

                // checking that the value propagates to the validator
                factory.SetFeature(FEATURE_STRING_DEFAULT_TRUE, false);
                factory.SetFeature(FEATURE_STRING_DEFAULT_FALSE, true);
                schema = MakeSchema(factory, sources);
                validator = schema.NewValidator();
                value = validator.GetFeature(FEATURE_STRING_DEFAULT_TRUE);
                ClassicAssert.IsFalse(value, "Value of feature on Validator should have been false.");
                value = validator.GetFeature(FEATURE_STRING_DEFAULT_FALSE);
                ClassicAssert.IsTrue(value, "Value of feature on Validator should have been true.");

                // checking that the validator contains a copy of the features, not a reference
                factory.SetFeature(FEATURE_STRING_DEFAULT_TRUE, true);
                factory.SetFeature(FEATURE_STRING_DEFAULT_FALSE, false);
                value = validator.GetFeature(FEATURE_STRING_DEFAULT_TRUE);
                ClassicAssert.IsFalse(value, "Value of feature on Validator should have stayed false.");
                value = validator.GetFeature(FEATURE_STRING_DEFAULT_FALSE);
                ClassicAssert.IsTrue(value, "Value of feature on Validator should have stayed true.");
            }
            catch (SAXNotRecognizedException e) {
                Assert.Fail(e.Message);
            }
            catch (SAXNotSupportedException e) {
                Assert.Fail(e.Message);
            }
        }

        private Schema MakeSchema(SchemaFactory factory, Source[] sources)
        {
            if (sources == null) {
                return factory.NewSchema();
            }
            else {
                return factory.NewSchema(sources);
            }
        }

        private Source MakeSource(string xsd)
        {
            // PORT: Java finds the file on the class path by the test's package (schema/config).
            string packageDir = System.IO.Path.Combine(TestContext.CurrentContext.TestDirectory, "tests", "schema", "config");
            string schemaPath = packageDir + System.IO.Path.DirectorySeparatorChar + xsd;
            Uri schemaURL = File.Exists(schemaPath) ? new Uri(System.IO.Path.GetFullPath(schemaPath)) : null;
            if (schemaURL == null) {
                throw new FileNotFoundException("Couldn't find schema file: " + schemaPath);
            }
            return new StreamSource(schemaURL.AbsoluteUri);
        }
    }
}
