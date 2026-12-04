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
// (schema/config/BaseTest.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    using Schema = LiquidTechnologies.Apis.Javax.Xml.Validation.Schema;

    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public abstract class BaseTest
    {
        protected internal static readonly string ROOT_TYPE = Constants.XERCES_PROPERTY_PREFIX
        + Constants.ROOT_TYPE_DEFINITION_PROPERTY;

        protected internal static readonly string IGNORE_XSI_TYPE = Constants.XERCES_FEATURE_PREFIX
        + Constants.IGNORE_XSI_TYPE_FEATURE;

        protected internal static readonly string ID_IDREF_CHECKING = Constants.XERCES_FEATURE_PREFIX
        + Constants.ID_IDREF_CHECKING_FEATURE;

        protected internal static readonly string IDC_CHECKING = Constants.XERCES_FEATURE_PREFIX
        + Constants.IDC_CHECKING_FEATURE;

        protected internal static readonly string UNPARSED_ENTITY_CHECKING = Constants.XERCES_FEATURE_PREFIX
        + Constants.UNPARSED_ENTITY_CHECKING_FEATURE;

        protected internal static readonly string USE_GRAMMAR_POOL_ONLY = Constants.XERCES_FEATURE_PREFIX
        + Constants.USE_GRAMMAR_POOL_ONLY_FEATURE;

        protected internal static readonly string DYNAMIC_VALIDATION = Constants.XERCES_FEATURE_PREFIX
        + Constants.DYNAMIC_VALIDATION_FEATURE;

        protected internal static readonly string DOCUMENT_CLASS_NAME = Constants.XERCES_PROPERTY_PREFIX
        + Constants.DOCUMENT_CLASS_NAME_PROPERTY;

        protected internal Validator fValidator;

        protected internal SpecialCaseErrorHandler fErrorHandler;

        protected internal Document fDocument;

        protected internal ElementPSVI fRootNode;

        protected internal Uri fDocumentURL;

        protected internal Uri fSchemaURL;

        protected internal abstract string SchemaFile { get; }

        protected internal abstract string XMLDocument { get; }

        private string savedConfiguration;

        protected BaseTest()
        {
            fErrorHandler = new SpecialCaseErrorHandler(RelevantErrorIDs);
        }

        [SetUp]
        public virtual void SetUp()
        {
            // PORT: DocumentBuilderFactory's DOMParser names XIncludeAwareParserConfiguration (Phase 8)
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11);

            DocumentBuilderFactory docFactory = DocumentBuilderFactory
            .NewInstance();
            docFactory.SetAttribute(DOCUMENT_CLASS_NAME,
            "org.apache.xerces.dom.PSVIDocumentImpl");
            docFactory.IsNamespaceAware = true;
            DocumentBuilder builder = docFactory.NewDocumentBuilder();
            // build the location URL of the document
            // PORT: Java finds the files on the class path by the test's package (schema/config);
            // here they are under tests/schema/config in the test output.
            string packageDir = Path.Combine(TestContext.CurrentContext.TestDirectory, "tests", "schema", "config");
            string documentPath = packageDir + "/" + XMLDocument;
            fDocumentURL = File.Exists(documentPath) ? new Uri(Path.GetFullPath(documentPath)) : null;
            if (fDocumentURL == null) {
                throw new FileNotFoundException("Couldn't find xml file for test: " + documentPath);
            }
            fDocument = builder.Parse(fDocumentURL.AbsoluteUri);
            fRootNode = (ElementPSVI) fDocument.DocumentElement;
            SchemaFactory sf = SchemaFactory
            .NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            sf.SetFeature(USE_GRAMMAR_POOL_ONLY, UseGrammarPoolOnly);
            string schemaPath = packageDir + "/" + SchemaFile;
            fSchemaURL = File.Exists(schemaPath) ? new Uri(Path.GetFullPath(schemaPath)) : null;
            if (fSchemaURL == null) {
                throw new FileNotFoundException("Couldn't find schema file for test: " + schemaPath);
            }
            Schema schema = sf.NewSchema(fSchemaURL);
            fValidator = schema.NewValidator();
            fValidator.ErrorHandler = fErrorHandler;
            fValidator.SetFeature(DYNAMIC_VALIDATION, false);
        }

        [TearDown]
        public virtual void TearDown()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
            fValidator = null;
            fDocument = null;
            fRootNode = null;
            fErrorHandler.Reset();
        }

        protected internal virtual void ValidateDocument()
        {
            Source source = new DOMSource(fDocument);
            source.SystemId = fDocumentURL.AbsoluteUri;
            Result result = new DOMResult(fDocument);
            fValidator.Validate(source, result);
        }

        protected internal virtual void ValidateFragment()
        {
            Source source = new DOMSource((Node) fRootNode);
            source.SystemId = fDocumentURL.AbsoluteUri;
            Result result = new DOMResult((Node) fRootNode);
            fValidator.Validate(source, result);
        }

        protected internal virtual PSVIElementNSImpl GetChild(int n)
        {
            int numFound = 0;
            Node child = ((Node) fRootNode).FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    numFound++;
                    if (numFound == n) {
                        return (PSVIElementNSImpl) child;
                    }
                }
                child = child.NextSibling;
            }
            return null;
        }

        protected internal virtual string[] RelevantErrorIDs
        {
            get
            {
                return new string[] {};
            }
        }

        protected internal virtual bool UseGrammarPoolOnly
        {
            get
            {
                return false;
            }
        }

        // specialized asserts
        protected internal virtual void AssertValidity(short expectedValidity, short actualValidity)
        {
            string expectedString = expectedValidity == ItemPSVIConstants.VALIDITY_VALID ? "valid"
                    : (expectedValidity == ItemPSVIConstants.VALIDITY_INVALID ? "invalid"
                            : "notKnown");
            string actualString = actualValidity == ItemPSVIConstants.VALIDITY_VALID ? "valid"
                    : (actualValidity == ItemPSVIConstants.VALIDITY_INVALID ? "invalid"
                            : "notKnown");
            string message = "{validity} was <" + actualString
            + "> but it should have been <" + expectedString + ">";
            ClassicAssert.AreEqual(expectedValidity, actualValidity, message);
        }

        protected internal virtual void AssertValidationAttempted(short expectedAttempted, short actualAttempted)
        {
            string expectedString = expectedAttempted == ItemPSVIConstants.VALIDATION_FULL ? "full"
                    : (expectedAttempted == ItemPSVIConstants.VALIDATION_PARTIAL ? "partial"
                            : "none");
            string actualString = actualAttempted == ItemPSVIConstants.VALIDATION_FULL ? "full"
                    : (actualAttempted == ItemPSVIConstants.VALIDATION_PARTIAL ? "partial"
                            : "none");
            string message = "{validity} was <" + actualString
            + "> but it should have been <" + expectedString + ">";
            ClassicAssert.AreEqual(expectedAttempted, actualAttempted, message);
        }

        protected internal virtual void AssertElementName(string expectedName, string actualName)
        {
            ClassicAssert.AreEqual(expectedName, actualName, "Local name of element declaration is wrong.");
        }

        protected internal virtual void AssertElementNull(XSElementDeclaration elem)
        {
            ClassicAssert.IsNull(elem, "Element declaration should be null.");
        }

        protected internal virtual void AssertElementNamespace(string expectedName, string actualName)
        {
            ClassicAssert.AreEqual(expectedName, actualName, "Namespace of element declaration is wrong.");
        }

        protected internal virtual void AssertElementNamespaceNull(string actualName)
        {
            ClassicAssert.IsNull(actualName, "Local name of element declaration should be null.");
        }

        protected internal virtual void AssertTypeName(string expectedName, string actualName)
        {
            ClassicAssert.AreEqual(expectedName, actualName, "Local name of type definition is wrong.");
        }

        protected internal virtual void AssertTypeNull(XSTypeDefinition type)
        {
            ClassicAssert.IsNull(type, "Type definition should be null.");
        }

        protected internal virtual void AssertTypeNamespace(string expectedName, string actualName)
        {
            ClassicAssert.AreEqual(expectedName, actualName, "Namespace of type definition is wrong.");
        }

        protected internal virtual void AssertTypeNamespaceNull(string actualName)
        {
            ClassicAssert.IsNull(actualName, "Namespace of type definition should be null.");
        }

        protected internal virtual void AssertError(string error)
        {
            ClassicAssert.IsTrue(fErrorHandler.SpecialCaseFound(error), "Error <" + error + "> should have occured, but did not.");
        }

        protected internal virtual void AssertNoError(string error)
        {
            ClassicAssert.IsFalse(fErrorHandler
                    .SpecialCaseFound(error), "Error <" + error
                    + "> should not have occured (but it did)");
        }

        protected internal virtual void AssertAnyType(XSTypeDefinition type)
        {
            ClassicAssert.AreEqual(SchemaGrammar.fAnyType, type, "Type is supposed to be anyType");
        }
    }
}
