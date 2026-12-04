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
// (org/apache/xerces/parsers/XPointerParserConfiguration.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xinclude;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xpointer;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This parser configuration includes an <c>XPointerHandler</c> in the pipeline
    /// before the schema validator, or as the last component in the pipeline if there is
    /// no schema validator.  Using this pipeline will enable processing according to the
    /// XML Inclusions specification with XPointers, to the conformance level described in
    /// <c>XPointerHandler.</c>.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerHandler"/>
    public class XPointerParserConfiguration : XML11Configuration
    {
        private XPointerHandler fXPointerHandler;

        private XIncludeHandler fXIncludeHandler;

        /// <summary>Feature identifier: allow notation and unparsed entity events to be sent out of order.</summary>
        protected internal static readonly string ALLOW_UE_AND_NOTATION_EVENTS = Constants.SAX_FEATURE_PREFIX + Constants.ALLOW_DTD_EVENTS_AFTER_ENDDTD_FEATURE;

        /// <summary>Feature identifier: fixup base URIs.</summary>
        protected internal static readonly string XINCLUDE_FIXUP_BASE_URIS = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FIXUP_BASE_URIS_FEATURE;

        /// <summary>Feature identifier: fixup language.</summary>
        protected internal static readonly string XINCLUDE_FIXUP_LANGUAGE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FIXUP_LANGUAGE_FEATURE;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string XPOINTER_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.XPOINTER_HANDLER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string XINCLUDE_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.XINCLUDE_HANDLER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string NAMESPACE_CONTEXT = Constants.XERCES_PROPERTY_PREFIX + Constants.NAMESPACE_CONTEXT_PROPERTY;

        /// <summary>Default constructor.</summary>
        public XPointerParserConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public XPointerParserConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table and
        /// grammar pool.
        /// </summary>
        /// <param name="symbolTable">the symbol table to use</param>
        /// <param name="grammarPool">the grammar pool to use</param>
        public XPointerParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public XPointerParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {


            fXIncludeHandler = new XIncludeHandler();
            AddCommonComponent(fXIncludeHandler);

            fXPointerHandler = new XPointerHandler();
            AddCommonComponent(fXPointerHandler);

            string[] recognizedFeatures = {
                ALLOW_UE_AND_NOTATION_EVENTS,
                XINCLUDE_FIXUP_BASE_URIS,
                XINCLUDE_FIXUP_LANGUAGE
            };
            AddRecognizedFeatures(recognizedFeatures);

            // add default recognized properties
            string[] recognizedProperties =
                { XINCLUDE_HANDLER, XPOINTER_HANDLER, NAMESPACE_CONTEXT };
            AddRecognizedProperties(recognizedProperties);

            SetFeature(ALLOW_UE_AND_NOTATION_EVENTS, true);
            SetFeature(XINCLUDE_FIXUP_BASE_URIS, true);
            SetFeature(XINCLUDE_FIXUP_LANGUAGE, true);

            SetProperty(XINCLUDE_HANDLER, fXIncludeHandler);
            SetProperty(XPOINTER_HANDLER, fXPointerHandler);
            SetProperty(NAMESPACE_CONTEXT, new XIncludeNamespaceSupport());
        }

        // <init>(SymbolTable,XMLGrammarPool)}
        /// <summary>Configures the pipeline.</summary>
        protected internal override void ConfigurePipeline()
        {
            base.ConfigurePipeline();

            //configure DTD pipeline
            fDTDScanner.DTDHandler = fDTDProcessor;
            fDTDProcessor.DTDSource = fDTDScanner;

            fDTDProcessor.DTDHandler = fXPointerHandler;
            fXPointerHandler.DTDSource = fDTDProcessor;
            fXPointerHandler.DTDHandler = fDTDHandler;
            if (fDTDHandler != null) {
                fDTDHandler.DTDSource = fXPointerHandler;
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
                fLastComponent = fXPointerHandler;
            }

            XMLDocumentHandler next = prev.DocumentHandler;
            prev.DocumentHandler = fXPointerHandler;
            fXPointerHandler.DocumentSource = prev;

            if (next != null) {
                fXPointerHandler.DocumentHandler = next;
                next.DocumentSource = fXPointerHandler;
            }
        }

        // configurePipeline()
        protected internal override void ConfigureXML11Pipeline()
        {
            base.ConfigureXML11Pipeline();

            // configure XML 1.1. DTD pipeline
            fXML11DTDScanner.DTDHandler = fXML11DTDProcessor;
            fXML11DTDProcessor.DTDSource = fXML11DTDScanner;

            fDTDProcessor.DTDHandler = fXPointerHandler;
            fXPointerHandler.DTDSource = fXML11DTDProcessor;
            fXPointerHandler.DTDHandler = fDTDHandler;
            if (fDTDHandler != null) {
                fDTDHandler.DTDSource = fXPointerHandler;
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
                fLastComponent = fXPointerHandler;
            }

            XMLDocumentHandler next = prev.DocumentHandler;
            prev.DocumentHandler = fXPointerHandler;
            fXPointerHandler.DocumentSource = prev;

            if (next != null) {
                fXPointerHandler.DocumentHandler = next;
                next.DocumentSource = fXPointerHandler;
            }
        }

        // configureXML11Pipeline()
        public override void SetProperty(string propertyId, object value)
        {

            //if (propertyId.equals(XINCLUDE_HANDLER)) {
            //}

            base.SetProperty(propertyId, value);
        }

        // setProperty(String,Object)
    }
}
