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
// (schema/config/IdentityConstraintCheckingTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class IdentityConstraintCheckingTest : BaseTest
    {
        // These values are unstable, since they're not actually error keys, but
        // simply
        // the first part of the error message.
        public const string DUPLICATE_UNIQUE = "cvc-identity-constraint.4.1";

        public const string DUPLICATE_KEY = "cvc-identity-constraint.4.2.2";

        public const string INVALID_KEYREF = "cvc-identity-constraint.4.3";

        protected internal override string XMLDocument
        {
            get
            {
                return "idc.xml";
            }
        }

        protected internal override string SchemaFile
        {
            get
            {
                return "idc.xsd";
            }
        }

        protected internal override string[] RelevantErrorIDs
        {
            get
            {
                return new string[] { DUPLICATE_UNIQUE, DUPLICATE_KEY, INVALID_KEYREF };
            }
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
                fValidator.SetFeature(IDC_CHECKING, false);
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
                fValidator.SetFeature(IDC_CHECKING, true);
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
            AssertError(DUPLICATE_UNIQUE);
            AssertError(DUPLICATE_KEY);
            AssertError(INVALID_KEYREF);

            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("itemList", fRootNode.ElementDeclaration
                    .Name);
            AssertTypeName("itemListType", fRootNode.TypeDefinition.Name);

            // this one is valid because it's the first one to define the unique
            // value
            PSVIElementNSImpl child = base.GetChild(1);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("item", child.ElementDeclaration.Name);
            AssertTypeName("itemType", child.TypeDefinition.Name);

            // invalid because it repeats the unique value
            child = base.GetChild(2);
            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("item", child.ElementDeclaration.Name);
            AssertTypeName("itemType", child.TypeDefinition.Name);

            // invalid because it repeats the key
            child = base.GetChild(3);
            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("item", child.ElementDeclaration.Name);
            AssertTypeName("itemType", child.TypeDefinition.Name);

            // valid because key references aren't figured out until the validation
            // root
            child = base.GetChild(4);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("itemRef", child.ElementDeclaration.Name);
            AssertTypeName("string", child.TypeDefinition.Name);
        }

        private void CheckValidResult()
        {
            AssertNoError(DUPLICATE_UNIQUE);
            AssertNoError(DUPLICATE_KEY);
            AssertNoError(INVALID_KEYREF);

            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("itemList", fRootNode.ElementDeclaration
                    .Name);
            AssertTypeName("itemListType", fRootNode.TypeDefinition.Name);

            PSVIElementNSImpl child = base.GetChild(1);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("item", child.ElementDeclaration.Name);
            AssertTypeName("itemType", child.TypeDefinition.Name);

            child = base.GetChild(2);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("item", child.ElementDeclaration.Name);
            AssertTypeName("itemType", child.TypeDefinition.Name);

            child = base.GetChild(3);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("item", child.ElementDeclaration.Name);
            AssertTypeName("itemType", child.TypeDefinition.Name);

            child = base.GetChild(4);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("itemRef", child.ElementDeclaration.Name);
            AssertTypeName("string", child.TypeDefinition.Name);
        }
    }
}
