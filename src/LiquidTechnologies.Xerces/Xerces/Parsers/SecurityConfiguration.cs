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
// (org/apache/xerces/parsers/SecurityConfiguration.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This configuration allows Xerces to behave in a security-conscious manner; that is,
    /// it permits applications to instruct Xerces to limit certain
    /// operations that could be exploited by malicious document authors to cause a denail-of-service
    /// attack when the document is parsed.
    ///
    /// In addition to the features and properties recognized by the base
    /// parser configuration, this class recognizes these additional
    /// features and properties:
    /// <ul>
    /// <li>Properties
    ///  <ul>
    ///   <li>http://apache.org/xml/properties/security-manager</li>
    ///  </ul>
    /// </ul>
    /// </summary>
    public class SecurityConfiguration : XIncludeAwareParserConfiguration
    {
        //
        // Constants
        //
        protected internal static readonly string SECURITY_MANAGER_PROPERTY = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public SecurityConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public SecurityConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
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
        public SecurityConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public SecurityConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {


            // create the SecurityManager property:
            SetProperty(SECURITY_MANAGER_PROPERTY, new SecurityManager());
        }

        // <init>(SymbolTable,XMLGrammarPool)
    }
}
