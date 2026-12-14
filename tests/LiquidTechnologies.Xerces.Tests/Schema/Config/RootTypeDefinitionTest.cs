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
// (schema/config/RootTypeDefinitionTest.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    [TestFixture]
    public class RootTypeDefinitionTest : BaseTest
    {
        private QName unknownType;

        private QName typeX;

        private QName typeY;

        private QName typeZ;

        private QName typeOtherNamespace;

        private const string UNKNOWN_TYPE_ERROR = "cvc-type.1";

        private const string INVALID_DERIVATION_ERROR = "cvc-elt.4.3";

        protected internal override string XMLDocument
        {
            get
            {
                return "base.xml";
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
                return new string[] { UNKNOWN_TYPE_ERROR, INVALID_DERIVATION_ERROR };
            }
        }

        public RootTypeDefinitionTest()
        {

            unknownType = new QName("W");
            typeX = new QName("X");
            typeY = new QName("Y");
            typeZ = new QName("Z");
            typeOtherNamespace = new QName("xslt.unittests", "W", "unit");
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
        public void TestUsingDocumentBuilderFactory()
        {
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            dbf.SetAttribute(ROOT_TYPE, typeX);
            dbf.SetAttribute(DOCUMENT_CLASS_NAME,"org.apache.xerces.dom.PSVIDocumentImpl");
            dbf.IsNamespaceAware = true;
            dbf.IsValidating = false;

            SchemaFactory sf = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            dbf.Schema = sf.NewSchema(fSchemaURL);

            DocumentBuilder db = dbf.NewDocumentBuilder();
            fDocument = db.Parse(fDocumentURL.AbsoluteUri);
            fRootNode = (ElementPSVI) fDocument.DocumentElement;

            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementNull(fRootNode.ElementDeclaration);
            AssertTypeName("X", fRootNode.TypeDefinition.Name);
        }

        [Test]
        public void TestSettingNull()
        {
            try {
                fValidator.SetProperty(ROOT_TYPE, null);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting property: " + e1.Message);
            }

            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            CheckDefault();
        }

        [Test]
        public void TestSettingToUnknownType()
        {
            try {
                fValidator.SetProperty(ROOT_TYPE, unknownType);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting property: " + e1.Message);
            }

            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            AssertError(UNKNOWN_TYPE_ERROR);
            CheckDefault();
        }

        [Test]
        public void TestSettingToEqualType()
        {
            try {
                fValidator.SetProperty(ROOT_TYPE, typeX);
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
            AssertTypeName("X", fRootNode.TypeDefinition.Name);
        }

        [Test]
        public void TestSettingToDerivedType()
        {
            // this is required to make it a valid type Y node
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(null, "attr", "typeY");
            try {
                fValidator.SetProperty(ROOT_TYPE, typeY);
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
            AssertTypeName("Y", fRootNode.TypeDefinition.Name);
        }

        [Test]
        public void TestSettingToNonDerivedType()
        {
            try {
                fValidator.SetProperty(ROOT_TYPE, typeZ);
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
            AssertTypeName("Z", fRootNode.TypeDefinition.Name);
        }

        [Test]
        public void TestSettingToOtherSchemaType()
        {
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(SchemaSymbols.URI_XSI,
                    SchemaSymbols.XSI_SCHEMALOCATION,
            "xslt.unittests otherNamespace.xsd");
            try {
                fValidator.SetProperty(ROOT_TYPE, typeOtherNamespace);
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
            AssertTypeName("W", fRootNode.TypeDefinition.Name);
            AssertTypeNamespace("xslt.unittests", fRootNode.TypeDefinition
                    .Namespace);
        }

        [Test]
        public void TestSettingTypeAndXSIType()
        {
            // this is required to make it a valid type Y node
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(null, "attr", "typeY");
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(SchemaSymbols.URI_XSI,
                    SchemaSymbols.XSI_TYPE, "Y");
            try {
                fValidator.SetProperty(ROOT_TYPE, typeX);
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
            AssertTypeName("Y", fRootNode.TypeDefinition.Name);
        }

        [Test]
        public void TestSettingTypeAndInvalidXSIType()
        {
            ((PSVIElementNSImpl) fRootNode).SetAttributeNS(SchemaSymbols.URI_XSI,
                    SchemaSymbols.XSI_TYPE, "Z");
            try {
                fValidator.SetProperty(ROOT_TYPE, typeX);
            } catch (SAXException e1) {
                Assert.Fail("Problem setting property: " + e1.Message);
            }

            try {
                ValidateDocument();
            } catch (Exception e) {
                Assert.Fail("Validation failed: " + e.Message);
            }

            AssertError(INVALID_DERIVATION_ERROR);
            AssertValidity(ItemPSVIConstants.VALIDITY_INVALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementNull(fRootNode.ElementDeclaration);
            AssertTypeName("Z", fRootNode.TypeDefinition.Name);
        }

        private void CheckDefault()
        {
            AssertValidity(ItemPSVIConstants.VALIDITY_VALID, fRootNode.Validity);
            AssertValidationAttempted(ItemPSVIConstants.VALIDATION_FULL, fRootNode
                    .ValidationAttempted);
            AssertElementName("A", fRootNode.ElementDeclaration.Name);
            AssertTypeName("X", fRootNode.TypeDefinition.Name);
        }
    }
}
