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
// (xni/parser/PSVIConfiguration.java, commit 12a1d295).

using System;
using LiquidTechnologies.Samples.Xni;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Samples.Xni.Parser
{
    /// <summary>
    /// This is the DTD/ XML Schema parser configuration that includes PSVIWriter component.
    /// The document will be fully assessed and will produce PSVI as required by XML Schema specification
    /// configuration including XML Schema Validator in the pipeline.
    /// </summary>
    public class PSVIConfiguration : XIncludeAwareParserConfiguration
    {
        /// <summary>PSVI Writer</summary>
        protected internal PSVIWriter fPSVIWriter;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs a document parser using the default symbol table and grammar
        /// pool or the ones specified by the application (through the properties).
        /// </summary>
        public PSVIConfiguration() : this(null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a document parser using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public PSVIConfiguration(SymbolTable symbolTable) : this(symbolTable, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a document parser using the specified symbol table and
        /// grammar pool.
        ///
        /// <strong>REVISIT:</strong>
        /// Grammar pool will be updated when the new validation engine is
        /// implemented.
        /// </summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        /// <param name="grammarPool">The grammar pool to use.</param>
        public PSVIConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public PSVIConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {

            fPSVIWriter = CreatePSVIWriter();
            if (fPSVIWriter != null) {
                AddCommonComponent(fPSVIWriter);
            }
        }

        // <init>(SymbolTable,XMLGrammarPool)
        /// <summary>Configures the pipeline.</summary>
        protected override void ConfigurePipeline()
        {
            base.ConfigurePipeline();
            AddPSVIWriterToPipeline();
        }

        // configurePipeline()
        /// <summary>Configures the XML 1.1 pipeline.</summary>
        protected override void ConfigureXML11Pipeline()
        {
            base.ConfigureXML11Pipeline();
            AddPSVIWriterToPipeline();
        }

        // configureXML11Pipeline()
        /// <summary>Adds PSVI writer to the pipeline.</summary>
        protected internal virtual void AddPSVIWriterToPipeline()
        {
            if (fSchemaValidator != null) {
                fSchemaValidator.DocumentHandler = fPSVIWriter;
                fPSVIWriter.DocumentSource = fSchemaValidator;
                fPSVIWriter.DocumentHandler = fDocumentHandler;
                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fPSVIWriter;
                }
            }
        }

        // addPSVIWriterToPipeline()
        /// <summary>Create a PSVIWriter</summary>
        protected internal virtual PSVIWriter CreatePSVIWriter()
        {
            return new PSVIWriter();
        }
    }
}
