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
// (org/apache/xerces/parsers/IntegratedParserConfiguration.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is configuration uses a scanner that integrates both scanning of the document
    /// and binding namespaces.
    ///
    /// If namespace feature is turned on, the pipeline is constructured with the
    /// following components:
    /// XMLNSDocumentScannerImpl -> XMLNSDTDValidator -> (optional) XMLSchemaValidator
    ///
    /// If the namespace feature is turned off the default document scanner implementation
    /// is used (XMLDocumentScannerImpl).
    ///
    /// In addition to the features and properties recognized by the base
    /// parser configuration, this class recognizes these additional
    /// features and properties:
    /// <ul>
    /// <li>Features
    ///  <ul>
    ///  <li>http://apache.org/xml/features/validation/schema</li>
    ///  <li>http://apache.org/xml/features/validation/schema-full-checking</li>
    ///  <li>http://apache.org/xml/features/validation/schema/normalized-value</li>
    ///  <li>http://apache.org/xml/features/validation/schema/element-default</li>
    ///  </ul>
    /// <li>Properties
    ///  <ul>
    ///   <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///   <li>http://apache.org/xml/properties/internal/entity-manager</li>
    ///   <li>http://apache.org/xml/properties/internal/document-scanner</li>
    ///   <li>http://apache.org/xml/properties/internal/dtd-scanner</li>
    ///   <li>http://apache.org/xml/properties/internal/grammar-pool</li>
    ///   <li>http://apache.org/xml/properties/internal/validator/dtd</li>
    ///   <li>http://apache.org/xml/properties/internal/datatype-validator-factory</li>
    ///  </ul>
    /// </ul>
    /// </summary>
    public class IntegratedParserConfiguration : StandardParserConfiguration
    {
        //
        // REVISIT: should this configuration depend on the others
        //          like DTD/Standard one?
        //
        /// <summary>Document scanner that does namespace binding.</summary>
        protected internal XMLNSDocumentScannerImpl fNamespaceScanner;

        /// <summary>Default Xerces implementation of scanner</summary>
        protected internal XMLDocumentScannerImpl fNonNSScanner;

        /// <summary>DTD Validator that does not bind namespaces</summary>
        protected internal XMLDTDValidator fNonNSDTDValidator;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public IntegratedParserConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public IntegratedParserConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table and
        /// grammar pool.
        ///
        /// <strong>REVISIT:</strong>
        /// Grammar pool will be updated when the new validation engine is
        /// implemented.
        /// </summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        /// <param name="grammarPool">The grammar pool to use.</param>
        public IntegratedParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
        {
        }

        // <init>(SymbolTable,XMLGrammarPool)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table,
        /// grammar pool, and parent settings.
        ///
        /// <strong>REVISIT:</strong>
        /// Grammar pool will be updated when the new validation engine is
        /// implemented.
        /// </summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        /// <param name="grammarPool">The grammar pool to use.</param>
        /// <param name="parentSettings">The parent settings.</param>
        public IntegratedParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {


            // create components
            fNonNSScanner = new XMLDocumentScannerImpl();
            fNonNSDTDValidator = new XMLDTDValidator();

            // add components
            AddComponent((XMLComponent)fNonNSScanner);
            AddComponent((XMLComponent)fNonNSDTDValidator);
        }

        // <init>(SymbolTable,XMLGrammarPool)
        /// <summary>Configures the pipeline.</summary>
        protected internal override void ConfigurePipeline()
        {

            // use XML 1.0 datatype library
            SetProperty(DATATYPE_VALIDATOR_FACTORY, fDatatypeValidatorFactory);

            // setup DTD pipeline
            ConfigureDTDPipeline();

            // setup document pipeline
            if (true.Equals(fFeatures[NAMESPACES])) {
                fProperties[NAMESPACE_BINDER] = fNamespaceBinder;
                fScanner = fNamespaceScanner;
                fProperties[DOCUMENT_SCANNER] = fNamespaceScanner;
                if (fDTDValidator != null) {
                    fProperties[DTD_VALIDATOR] = fDTDValidator;
                    fNamespaceScanner.SetDTDValidator(fDTDValidator);
                    fNamespaceScanner.DocumentHandler = fDTDValidator;
                    fDTDValidator.DocumentSource = fNamespaceScanner;
                    fDTDValidator.DocumentHandler = fDocumentHandler;
                    if (fDocumentHandler != null) {
                        fDocumentHandler.DocumentSource = fDTDValidator;
                    }
                    fLastComponent = fDTDValidator;
                }
                else {
                    fNamespaceScanner.DocumentHandler = fDocumentHandler;
                    fNamespaceScanner.SetDTDValidator(null);
                    if (fDocumentHandler != null) {
                        fDocumentHandler.DocumentSource = fNamespaceScanner;
                    }
                    fLastComponent = fNamespaceScanner;
                }
            }
            else {
                fScanner = fNonNSScanner;
                fProperties[DOCUMENT_SCANNER] = fNonNSScanner;
                if (fNonNSDTDValidator != null) {
                    fProperties[DTD_VALIDATOR] = fNonNSDTDValidator;
                    fNonNSScanner.DocumentHandler = fNonNSDTDValidator;
                    fNonNSDTDValidator.DocumentSource = fNonNSScanner;
                    fNonNSDTDValidator.DocumentHandler = fDocumentHandler;
                    if (fDocumentHandler != null) {
                        fDocumentHandler.DocumentSource = fNonNSDTDValidator;
                    }
                    fLastComponent = fNonNSDTDValidator;
                }
                else {
                    fScanner.DocumentHandler = fDocumentHandler;
                    if (fDocumentHandler != null) {
                        fDocumentHandler.DocumentSource = fScanner;
                    }
                    fLastComponent = fScanner;
                }
            }

            // setup document pipeline
            if (true.Equals(fFeatures[XMLSCHEMA_VALIDATION])) {
                // If schema validator was not in the pipeline insert it.
                if (fSchemaValidator == null) {
                    fSchemaValidator = new XMLSchemaValidatorImpl();

                    // add schema component
                    fProperties[SCHEMA_VALIDATOR] = fSchemaValidator;
                    AddComponent(fSchemaValidator);
                    // add schema message formatter
                    if (fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                        XSMessageFormatter xmft = new XSMessageFormatter();
                        fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, xmft);
                    }

                }

                fLastComponent.DocumentHandler = fSchemaValidator;
                fSchemaValidator.DocumentSource = fLastComponent;
                fSchemaValidator.DocumentHandler = fDocumentHandler;
                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fSchemaValidator;
                }
                fLastComponent = fSchemaValidator;
            }
        }

        // configurePipeline()
        /// <summary>Create a document scanner: this scanner performs namespace binding</summary>
        protected internal override XMLDocumentScanner CreateDocumentScanner()
        {
            fNamespaceScanner = new XMLNSDocumentScannerImpl();
            return fNamespaceScanner;
        }

        // createDocumentScanner():XMLDocumentScanner
        /// <summary>Create a DTD validator: this validator performs namespace binding.</summary>
        protected internal override XMLDTDValidator CreateDTDValidator()
        {
            return new XMLNSDTDValidator();
        }

        // createDTDValidator():XMLDTDValidator
    }
}
