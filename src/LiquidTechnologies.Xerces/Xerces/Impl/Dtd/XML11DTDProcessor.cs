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
// (org/apache/xerces/impl/dtd/XML11DTDProcessor.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// This class extends XMLDTDProcessor by giving it
    /// the ability to parse XML 1.1 documents correctly.  It can also be used
    /// as a DTD loader, so that XML 1.1 external subsets can
    /// be processed correctly (hence it's rather anomalous-appearing
    /// derivation from XMLDTDLoader).
    /// </summary>
    public class XML11DTDProcessor : XMLDTDLoader
    {
        // constructors
        public XML11DTDProcessor() : base()
        {
        }

        // <init>()
        public XML11DTDProcessor(SymbolTable symbolTable) : base(symbolTable)
        {
        }

        // init(SymbolTable)
        public XML11DTDProcessor(SymbolTable symbolTable, XMLGrammarPool grammarPool) : base(symbolTable, grammarPool)
        {
        }

        // init(SymbolTable, XMLGrammarPool)
        internal XML11DTDProcessor(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLErrorReporter errorReporter, XMLEntityResolver entityResolver) : base(symbolTable, grammarPool, errorReporter, entityResolver)
        {
        }

        // init(SymbolTable, XMLGrammarPool, XMLErrorReporter, XMLEntityResolver)
        
        // overridden methods
        protected internal override bool IsValidNmtoken(string nmtoken)
        {
            return XML11Char.IsXML11ValidNmtoken(nmtoken);
        }

        // isValidNmtoken(String):  boolean
        protected internal override bool IsValidName(string name)
        {
            return XML11Char.IsXML11ValidName(name);
        }

        // isValidNmtoken(String):  boolean
        protected internal override XMLDTDScannerImpl CreateDTDScanner(SymbolTable symbolTable, XMLErrorReporter errorReporter, XMLEntityManager entityManager)
        {
            return new XML11DTDScannerImpl(symbolTable, errorReporter, entityManager);
        }

        // createDTDScanner(SymbolTable, XMLErrorReporter, XMLEntityManager) : XMLDTDScannerImpl
        protected internal override short ScannerVersion
        {
            get
            {
                return Constants.XML_VERSION_1_1;
            }
        }

        // getScannerVersion() : short
    }
}
