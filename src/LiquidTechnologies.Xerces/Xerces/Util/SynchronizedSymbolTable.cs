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
// (org/apache/xerces/util/SynchronizedSymbolTable.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// Synchronized symbol table.
    ///
    /// This class moved into the util package since it's needed by multiple
    /// other classes (CachingParserPool, XMLGrammarCachingConfiguration).
    /// </summary>
    public sealed class SynchronizedSymbolTable : SymbolTable
    {
        //
        // Data
        //
        /// <summary>Main symbol table.</summary>
        internal SymbolTable fSymbolTable;

        //
        // Constructors
        //
        /// <summary>Constructs a synchronized symbol table.</summary>
        public SynchronizedSymbolTable(SymbolTable symbolTable)
        {
            fSymbolTable = symbolTable;
        }

        // <init>(SymbolTable)
        
        // construct synchronized symbol table of default size
        public SynchronizedSymbolTable()
        {
            fSymbolTable = new SymbolTable();
        }

        // init()
        
        // construct synchronized symbol table of given size
        public SynchronizedSymbolTable(int size)
        {
            fSymbolTable = new SymbolTable(size);
        }

        // init(int)
        
        //
        // SymbolTable methods
        //
        /// <summary>
        /// Adds the specified symbol to the symbol table and returns a
        /// reference to the unique symbol. If the symbol already exists,
        /// the previous symbol reference is returned instead, in order
        /// guarantee that symbol references remain unique.
        /// </summary>
        /// <param name="symbol">The new symbol.</param>
        public override string AddSymbol(string symbol)
        {

            lock (fSymbolTable) {
                return fSymbolTable.AddSymbol(symbol);
            }
        }

        // addSymbol(String)
        /// <summary>
        /// Adds the specified symbol to the symbol table and returns a
        /// reference to the unique symbol. If the symbol already exists,
        /// the previous symbol reference is returned instead, in order
        /// guarantee that symbol references remain unique.
        /// </summary>
        /// <param name="buffer">The buffer containing the new symbol.</param>
        /// <param name="offset">The offset into the buffer of the new symbol.</param>
        /// <param name="length">The length of the new symbol in the buffer.</param>
        public override string AddSymbol(char[] buffer, int offset, int length)
        {

            lock (fSymbolTable) {
                return fSymbolTable.AddSymbol(buffer, offset, length);
            }
        }

        // addSymbol(char[],int,int):String
        /// <summary>
        /// Returns true if the symbol table already contains the specified
        /// symbol.
        /// </summary>
        /// <param name="symbol">The symbol to look for.</param>
        public override bool ContainsSymbol(string symbol)
        {

            lock (fSymbolTable) {
                return fSymbolTable.ContainsSymbol(symbol);
            }
        }

        // containsSymbol(String):boolean
        /// <summary>
        /// Returns true if the symbol table already contains the specified
        /// symbol.
        /// </summary>
        /// <param name="buffer">The buffer containing the symbol to look for.</param>
        /// <param name="offset">The offset into the buffer.</param>
        /// <param name="length">The length of the symbol in the buffer.</param>
        public override bool ContainsSymbol(char[] buffer, int offset, int length)
        {

            lock (fSymbolTable) {
                return fSymbolTable.ContainsSymbol(buffer, offset, length);
            }
        }

        // containsSymbol(char[],int,int):boolean
    }
}
