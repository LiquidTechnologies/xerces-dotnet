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
// (org/apache/xerces/parsers/SAXParser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is the main Xerces SAX parser class. It uses the abstract SAX
    /// parser with a document scanner, a dtd scanner, and a validator, as
    /// well as a grammar pool.
    /// </summary>
    public class SAXParser : AbstractSAXParser
    {
        //
        // Constants
        //
        
        // features
        /// <summary>Feature identifier: notify built-in refereces.</summary>
        protected internal static readonly string NOTIFY_BUILTIN_REFS = Constants.XERCES_FEATURE_PREFIX + Constants.NOTIFY_BUILTIN_REFS_FEATURE;

        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        NOTIFY_BUILTIN_REFS,
    };

        // properties
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: XML grammar pool.</summary>
        protected internal static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX+Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,
        XMLGRAMMAR_POOL,
    };

        //
        // Constructors
        //
        /// <summary>Constructs a SAX parser using the specified parser configuration.</summary>
        public SAXParser(XMLParserConfiguration config) : base(config)
        {
        }

        // <init>(XMLParserConfiguration)
        /// <summary>Constructs a SAX parser using the dtd/xml schema parser configuration.</summary>
        public SAXParser() : this(null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a SAX parser using the specified symbol table.</summary>
        public SAXParser(SymbolTable symbolTable) : this(symbolTable, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a SAX parser using the specified symbol table and
        /// grammar pool.
        /// </summary>
        public SAXParser(SymbolTable symbolTable, XMLGrammarPool grammarPool) : base((XMLParserConfiguration)ObjectFactory.CreateObject(
            "org.apache.xerces.xni.parser.XMLParserConfiguration",
            "org.apache.xerces.parsers.XIncludeAwareParserConfiguration"
            ))
        {


            // set features
            fConfiguration.AddRecognizedFeatures(RECOGNIZED_FEATURES);
            fConfiguration.SetFeature(NOTIFY_BUILTIN_REFS, true);

            // set properties
            fConfiguration.AddRecognizedProperties(RECOGNIZED_PROPERTIES);
            if (symbolTable != null) {
                fConfiguration.SetProperty(SYMBOL_TABLE, symbolTable);
            }
            if (grammarPool != null) {
                fConfiguration.SetProperty(XMLGRAMMAR_POOL, grammarPool);
            }
        }

        // <init>(SymbolTable,XMLGrammarPool)
    }
}
