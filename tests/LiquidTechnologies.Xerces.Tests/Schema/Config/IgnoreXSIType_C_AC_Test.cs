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
// (schema/config/IgnoreXSIType_C_AC_Test.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class IgnoreXSIType_C_AC_Test : BaseTest
    {
        protected internal override string XMLDocument
        {
            get
            {
                return "xsitype_C_AC.xml";
            }
        }

        protected internal override string SchemaFile
        {
            get
            {
                return "base.xsd";
            }
        }


        [Test]
        public void TestDefaultDocument()
        {
            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            // default value of the feature is false
            CheckFalseResult();
        }

        [Test]
        public void TestDefaultFragment()
        {
            try {
                ValidateFragment();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            // default value of the feature is false
            CheckFalseResult();
        }

        [Test]
        public void TestSetFalseDocument()
        {
            try {
                fValidator.SetFeature(IGNORE_XSI_TYPE, false);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting feature: " + e1.Message);
            }

            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckFalseResult();
        }

        [Test]
        public void TestSetFalseFragment()
        {
            try {
                fValidator.SetFeature(IGNORE_XSI_TYPE, false);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting feature: " + e1.Message);
            }

            try {
                ValidateFragment();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckFalseResult();
        }

        [Test]
        public void TestSetTrueDocument()
        {
            try {
                fValidator.SetFeature(IGNORE_XSI_TYPE, true);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting feature: " + e1.Message);
            }

            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckTrueResult();
        }

        [Test]
        public void TestSetTrueFragment()
        {
            try {
                fValidator.SetFeature(IGNORE_XSI_TYPE, true);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting feature: " + e1.Message);
            }

            try {
                ValidateFragment();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckTrueResult();
        }

        private void CheckTrueResult()
        {
            AssertValidity(ItemPSVIConstants.VALIDITY_NOTKNOWN, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_PARTIAL, fRootNode
                    .ValidationAttempted);
            AssertElementNull(fRootNode.ElementDeclaration);
            AssertAnyType(fRootNode.TypeDefinition);

            PSVIElementNSImpl child = base.GetChild(1);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("Y", child.TypeDefinition.Name);
            AssertTypeNamespaceNull(child.TypeDefinition.Namespace);

            child = base.GetChild(2);
            AssertValidity(ItemPSVIConstants.VALIDITY_NOTKNOWN, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_PARTIAL, child
                    .ValidationAttempted);
            AssertElementNull(child.ElementDeclaration);
            AssertAnyType(child.TypeDefinition);
        }

        private void CheckFalseResult()
        {
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementNull(fRootNode.ElementDeclaration);
            AssertTypeName("Y", fRootNode.TypeDefinition.Name);
            AssertTypeNamespaceNull(fRootNode.TypeDefinition.Namespace);

            PSVIElementNSImpl child = base.GetChild(1);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementName("A", child.ElementDeclaration.Name);
            AssertTypeName("Y", child.TypeDefinition.Name);
            AssertTypeNamespaceNull(child.TypeDefinition.Namespace);

            child = base.GetChild(2);
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, child.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, child
                    .ValidationAttempted);
            AssertElementNull(child.ElementDeclaration);
            AssertTypeName("Y", child.TypeDefinition.Name);
            AssertTypeNamespaceNull(child.TypeDefinition.Namespace);
        }
    }
}
