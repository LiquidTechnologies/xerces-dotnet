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
// (schema/config/RootSimpleTypeDefinitionTest.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class RootSimpleTypeDefinitionTest : BaseTest
    {
        private QName typeString;

        private QName typeNonNegInt;

        private const string INVALID_TYPE_ERROR = "cvc-type.3.1.3";

        private const string MININCLUSIVE_DERIVATION_ERROR = "cvc-minInclusive-valid";

        protected internal override string XMLDocument
        {
            get
            {
                return "simpleType.xml";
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
                return new string[] { INVALID_TYPE_ERROR, MININCLUSIVE_DERIVATION_ERROR };
            }
        }

        public RootSimpleTypeDefinitionTest()
        {

            // This is a roundabout way of making sure that we're not using an
            // interned string (so that == doesn't work)
            string ns = "x" + XMLConstants.W3C_XML_SCHEMA_NS_URI;
            ns = ns.Substring(1);
            typeString = new QName(ns, "string", "xsd");
            typeNonNegInt = new QName(ns, "nonNegativeInteger", "xsd");
        }

        [Test]
        public void TestSettingSimpleType()
        {
            try {
                fValidator.SetProperty(ROOT_TYPE, typeString);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting property: " + e1.Message);
            }

            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementNull(fRootNode.ElementDeclaration);
            AssertTypeName("string", fRootNode.TypeDefinition.Name);
        }

        [Test]
        public void TestSettingInvalidSimpleType()
        {
            try {
                fValidator.SetProperty(ROOT_TYPE, typeNonNegInt);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting property: " + e1.Message);
            }

            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            AssertError(INVALID_TYPE_ERROR);
            AssertError(MININCLUSIVE_DERIVATION_ERROR);
            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementNull(fRootNode.ElementDeclaration);
            AssertTypeName("nonNegativeInteger", fRootNode.TypeDefinition.Name);
        }
    }
}
