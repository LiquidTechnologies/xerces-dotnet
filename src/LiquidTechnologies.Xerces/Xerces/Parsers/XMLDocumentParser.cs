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
// (org/apache/xerces/parsers/XMLDocumentParser.java, commit d1046958).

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
    /// This is a concrete vanilla XML parser class. It uses the abstract parser
    /// with either a BasicConfiguration object or the one specified by the
    /// application.
    /// </summary>
    public class XMLDocumentParser : AbstractXMLDocumentParser
    {
        //
        // Constructors
        //
        /// <summary>
        /// Constructs a document parser using the default basic parser
        /// configuration.
        /// </summary>
        public XMLDocumentParser() : base((XMLParserConfiguration)ObjectFactory.CreateObject(
            "org.apache.xerces.xni.parser.XMLParserConfiguration",
            "org.apache.xerces.parsers.XIncludeAwareParserConfiguration"
            ))
        {
        }

        // <init>()
        /// <summary>Constructs a document parser using the specified parser configuration.</summary>
        public XMLDocumentParser(XMLParserConfiguration config) : base(config)
        {
        }

        // <init>(ParserConfiguration)
        /// <summary>Constructs a document parser using the specified symbol table.</summary>
        public XMLDocumentParser(SymbolTable symbolTable) : base((XMLParserConfiguration)ObjectFactory.CreateObject(
            "org.apache.xerces.xni.parser.XMLParserConfiguration",
            "org.apache.xerces.parsers.XIncludeAwareParserConfiguration"
            ))
        {

            fConfiguration.SetProperty(Constants.XERCES_PROPERTY_PREFIX+Constants.SYMBOL_TABLE_PROPERTY, symbolTable);
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a document parser using the specified symbol table and
        /// grammar pool.
        /// </summary>
        public XMLDocumentParser(SymbolTable symbolTable, XMLGrammarPool grammarPool) : base((XMLParserConfiguration)ObjectFactory.CreateObject(
            "org.apache.xerces.xni.parser.XMLParserConfiguration",
            "org.apache.xerces.parsers.XIncludeAwareParserConfiguration"
            ))
        {

            fConfiguration.SetProperty(Constants.XERCES_PROPERTY_PREFIX+Constants.SYMBOL_TABLE_PROPERTY, symbolTable);
            fConfiguration.SetProperty(Constants.XERCES_PROPERTY_PREFIX+Constants.XMLGRAMMAR_POOL_PROPERTY, grammarPool);
        }
    }
}
