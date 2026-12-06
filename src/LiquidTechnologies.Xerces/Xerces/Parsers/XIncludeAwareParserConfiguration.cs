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
// (org/apache/xerces/parsers/XIncludeAwareParserConfiguration.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xinclude;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This class is the configuration used to parse XML 1.0 and XML 1.1 documents
    /// and provides support for XInclude. This is the default Xerces configuration.
    /// </summary>
    public class XIncludeAwareParserConfiguration : XML11Configuration
    {
        /// <summary>Feature identifier: allow notation and unparsed entity events to be sent out of order.</summary>
        protected internal static readonly string ALLOW_UE_AND_NOTATION_EVENTS = Constants.SAX_FEATURE_PREFIX + Constants.ALLOW_DTD_EVENTS_AFTER_ENDDTD_FEATURE;

        /// <summary>Feature identifier: fixup base URIs.</summary>
        protected internal static readonly string XINCLUDE_FIXUP_BASE_URIS = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FIXUP_BASE_URIS_FEATURE;

        /// <summary>Feature identifier: fixup language.</summary>
        protected internal static readonly string XINCLUDE_FIXUP_LANGUAGE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FIXUP_LANGUAGE_FEATURE;

        /// <summary>Feature identifier: XInclude processing</summary>
        protected internal static readonly string XINCLUDE_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FEATURE;

        /// <summary>Property identifier: XInclude handler.</summary>
        protected internal static readonly string XINCLUDE_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.XINCLUDE_HANDLER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string NAMESPACE_CONTEXT = Constants.XERCES_PROPERTY_PREFIX + Constants.NAMESPACE_CONTEXT_PROPERTY;

        //
        // Components
        //
        /// <summary>XInclude handler.</summary>
        protected internal XIncludeHandler fXIncludeHandler;

        /// <summary>Non-XInclude NamespaceContext.</summary>
        protected internal NamespaceSupport fNonXIncludeNSContext;

        /// <summary>XInclude NamespaceContext.</summary>
        protected internal XIncludeNamespaceSupport fXIncludeNSContext;

        /// <summary>Current NamespaceContext.</summary>
        protected internal NamespaceContext fCurrentNSContext;

        /// <summary>Flag indicating whether XInclude processsing is enabled.</summary>
        protected internal bool fXIncludeEnabled = false;

        /// <summary>Default constructor.</summary>
        public XIncludeAwareParserConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">the symbol table to use</param>
        public XIncludeAwareParserConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table and
        /// grammar pool.
        /// </summary>
        /// <param name="symbolTable">the symbol table to use</param>
        /// <param name="grammarPool">the grammar pool to use</param>
        public XIncludeAwareParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
        {
        }

        // <init>(SymbolTable,XMLGrammarPool)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table,
        /// grammar pool, and parent settings.
        /// </summary>
        /// <param name="symbolTable">the symbol table to use</param>
        /// <param name="grammarPool">the grammar pool to use</param>
        /// <param name="parentSettings">the parent settings</param>
        public XIncludeAwareParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {


            string[] recognizedFeatures = {
                    ALLOW_UE_AND_NOTATION_EVENTS,
                    XINCLUDE_FIXUP_BASE_URIS,
                    XINCLUDE_FIXUP_LANGUAGE
            };
            AddRecognizedFeatures(recognizedFeatures);

            // add default recognized properties
            string[] recognizedProperties =
            { XINCLUDE_HANDLER, NAMESPACE_CONTEXT };
            AddRecognizedProperties(recognizedProperties);

            SetFeature(ALLOW_UE_AND_NOTATION_EVENTS, true);
            SetFeature(XINCLUDE_FIXUP_BASE_URIS, true);
            SetFeature(XINCLUDE_FIXUP_LANGUAGE, true);

            fNonXIncludeNSContext = new NamespaceSupport();
            fCurrentNSContext = fNonXIncludeNSContext;
            SetProperty(NAMESPACE_CONTEXT, fNonXIncludeNSContext);
        }

        /// <summary>Configures the pipeline.</summary>
        protected internal override void ConfigurePipeline()
        {
            base.ConfigurePipeline();
            if (fXIncludeEnabled) {
                // If the XInclude handler was not in the pipeline insert it.
                if (fXIncludeHandler == null) {
                    fXIncludeHandler = new XIncludeHandler();
                    // add XInclude component
                    SetProperty(XINCLUDE_HANDLER, fXIncludeHandler);
                    AddCommonComponent(fXIncludeHandler);
                    fXIncludeHandler.Reset(this);
                }
                // Setup NamespaceContext
                if (fCurrentNSContext != fXIncludeNSContext) {
                    if (fXIncludeNSContext == null) {
                        fXIncludeNSContext = new XIncludeNamespaceSupport();
                    }
                    fCurrentNSContext = fXIncludeNSContext;
                    SetProperty(NAMESPACE_CONTEXT, fXIncludeNSContext);
                }
                //configure DTD pipeline
                fDTDScanner.DTDHandler = fDTDProcessor;
                fDTDProcessor.DTDSource = fDTDScanner;
                fDTDProcessor.DTDHandler = fXIncludeHandler;
                fXIncludeHandler.DTDSource = fDTDProcessor;
                fXIncludeHandler.DTDHandler = fDTDHandler;
                if (fDTDHandler != null) {
                    fDTDHandler.DTDSource = fXIncludeHandler;
                }

                // configure XML document pipeline: insert after DTDValidator and
                // before XML Schema validator
                XMLDocumentSource prev = null;
                if (true.Equals(fFeatures[XMLSCHEMA_VALIDATION])) {
                    // we don't have to worry about fSchemaValidator being null, since
                    // super.configurePipeline() instantiated it if the feature was set
                    prev = fSchemaValidator.DocumentSource;
                }
                // Otherwise, insert after the last component in the pipeline
                else {
                    prev = fLastComponent;
                    fLastComponent = fXIncludeHandler;
                }

                XMLDocumentHandler next = prev.DocumentHandler;
                prev.DocumentHandler = fXIncludeHandler;
                fXIncludeHandler.DocumentSource = prev;
                if (next != null) {
                    fXIncludeHandler.DocumentHandler = next;
                    next.DocumentSource = fXIncludeHandler;
                }
            }
            else {
                // Setup NamespaceContext
                if (fCurrentNSContext != fNonXIncludeNSContext) {
                    fCurrentNSContext = fNonXIncludeNSContext;
                    SetProperty(NAMESPACE_CONTEXT, fNonXIncludeNSContext);
                }
            }
        }

        // configurePipeline()
        protected internal override void ConfigureXML11Pipeline()
        {
            base.ConfigureXML11Pipeline();
            if (fXIncludeEnabled) {
                // If the XInclude handler was not in the pipeline insert it.
                if (fXIncludeHandler == null) {
                    fXIncludeHandler = new XIncludeHandler();
                    // add XInclude component
                    SetProperty(XINCLUDE_HANDLER, fXIncludeHandler);
                    AddCommonComponent(fXIncludeHandler);
                    fXIncludeHandler.Reset(this);
                }
                // Setup NamespaceContext
                if (fCurrentNSContext != fXIncludeNSContext) {
                    if (fXIncludeNSContext == null) {
                        fXIncludeNSContext = new XIncludeNamespaceSupport();
                    }
                    fCurrentNSContext = fXIncludeNSContext;
                    SetProperty(NAMESPACE_CONTEXT, fXIncludeNSContext);
                }
                // configure XML 1.1. DTD pipeline
                fXML11DTDScanner.DTDHandler = fXML11DTDProcessor;
                fXML11DTDProcessor.DTDSource = fXML11DTDScanner;
                fXML11DTDProcessor.DTDHandler = fXIncludeHandler;
                fXIncludeHandler.DTDSource = fXML11DTDProcessor;
                fXIncludeHandler.DTDHandler = fDTDHandler;
                if (fDTDHandler != null) {
                    fDTDHandler.DTDSource = fXIncludeHandler;
                }

                // configure XML document pipeline: insert after DTDValidator and
                // before XML Schema validator
                XMLDocumentSource prev = null;
                if (true.Equals(fFeatures[XMLSCHEMA_VALIDATION])) {
                    // we don't have to worry about fSchemaValidator being null, since
                    // super.configurePipeline() instantiated it if the feature was set
                    prev = fSchemaValidator.DocumentSource;
                }
                // Otherwise, insert after the last component in the pipeline
                else {
                    prev = fLastComponent;
                    fLastComponent = fXIncludeHandler;
                }

                XMLDocumentHandler next = prev.DocumentHandler;
                prev.DocumentHandler = fXIncludeHandler;
                fXIncludeHandler.DocumentSource = prev;
                if (next != null) {
                    fXIncludeHandler.DocumentHandler = next;
                    next.DocumentSource = fXIncludeHandler;
                }
            }
            else {
                // Setup NamespaceContext
                if (fCurrentNSContext != fNonXIncludeNSContext) {
                    fCurrentNSContext = fNonXIncludeNSContext;
                    SetProperty(NAMESPACE_CONTEXT, fNonXIncludeNSContext);
                }
            }
        }

        // configureXML11Pipeline()
        public override bool GetFeature(string featureId)
        {
            if (featureId.Equals(PARSER_SETTINGS, StringComparison.Ordinal)) {
                return fConfigUpdated;
            }
            else if (featureId.Equals(XINCLUDE_FEATURE, StringComparison.Ordinal)) {
                return fXIncludeEnabled;
            }
            return base.GetFeature0(featureId);
        }

        // getFeature(String):boolean
        public override void SetFeature(string featureId, bool state)
        {
            if (featureId.Equals(XINCLUDE_FEATURE, StringComparison.Ordinal)) {
                fXIncludeEnabled = state;
                fConfigUpdated = true;
                return;
            }
            base.SetFeature(featureId,state);
        }
    }
}
