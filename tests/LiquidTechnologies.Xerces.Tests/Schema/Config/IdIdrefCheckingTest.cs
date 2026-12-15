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
// (schema/config/IdIdrefCheckingTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class IdIdrefCheckingTest : BaseTest
    {
        public const string DUPLICATE_ID = "cvc-id.2";

        public const string NO_ID_BINDING = "cvc-id.1";

        protected internal override string XMLDocument
        {
            get
            {
                return "idIdref.xml";
            }
        }

        protected internal override string SchemaFile
        {
            get
            {
                return "base.xsd";
            }
        }

        protected internal override string[] RelevantErrorIDs
        {
            get
            {
                return new string[] { DUPLICATE_ID, NO_ID_BINDING };
            }
        }


        public override void SetUp()
        {
            base.SetUp();
        }

        public override void TearDown()
        {
            base.TearDown();
        }

        [Test]
        public void TestDefault()
        {
            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckDefault();
        }

        [Test]
        public void TestSetFalse()
        {
            try {
                fValidator.SetFeature(ID_IDREF_CHECKING, false);
            } catch (SAXException) {
                Assert.Fail("Error setting feature.");
            }
            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckValidResult();
        }

        [Test]
        public void TestSetTrue()
        {
            try {
                fValidator.SetFeature(ID_IDREF_CHECKING, true);
            } catch (SAXException) {
                Assert.Fail("Error setting feature.");
            }
            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckDefault();
        }

        private void CheckDefault()
        {
            AssertError(DUPLICATE_ID);
            AssertError(NO_ID_BINDING);

            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("A", fRootNode.ElementDeclaration.Name);
            AssertTypeName("X", fRootNode.TypeDefinition.Name);

            PSVIElementNSImpl child = base.GetChild(1);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("idType", child.TypeDefinition.Name);

            child = base.GetChild(2);
            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("idType", child.TypeDefinition.Name);

            child = base.GetChild(3);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("idrefType", child.TypeDefinition.Name);
        }

        private void CheckValidResult()
        {
            AssertNoError(DUPLICATE_ID);
            AssertNoError(NO_ID_BINDING);

            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("A", fRootNode.ElementDeclaration.Name);
            AssertTypeName("X", fRootNode.TypeDefinition.Name);

            PSVIElementNSImpl child = base.GetChild(1);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("idType", child.TypeDefinition.Name);

            child = base.GetChild(2);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("idType", child.TypeDefinition.Name);

            child = base.GetChild(3);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("idrefType", child.TypeDefinition.Name);
        }
    }
}
