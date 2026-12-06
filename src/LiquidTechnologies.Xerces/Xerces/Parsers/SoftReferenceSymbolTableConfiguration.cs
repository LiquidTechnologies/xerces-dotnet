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
// (org/apache/xerces/parsers/SoftReferenceSymbolTableConfiguration.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This parser configuration extends the default configuration allowing Xerces to
    /// handle usage scenarios where the names in the XML documents being parsed are mostly
    /// unique by installing a memory sensitive <c>SymbolTable</c>. The internalized
    /// strings stored in this <c>SymbolTable</c> are softly reachable and may be
    /// cleared by the garbage collector in response to memory demand.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Util.SoftReferenceSymbolTable"/>
    public class SoftReferenceSymbolTableConfiguration : XIncludeAwareParserConfiguration
    {
        /// <summary>Default constructor.</summary>
        public SoftReferenceSymbolTableConfiguration() : this(new SoftReferenceSymbolTable(), null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public SoftReferenceSymbolTableConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table and
        /// grammar pool.
        /// </summary>
        /// <param name="symbolTable">the symbol table to use</param>
        /// <param name="grammarPool">the grammar pool to use</param>
        public SoftReferenceSymbolTableConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public SoftReferenceSymbolTableConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {
        }
    }
}
