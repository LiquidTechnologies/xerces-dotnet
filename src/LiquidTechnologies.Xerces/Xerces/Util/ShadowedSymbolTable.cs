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
// (org/apache/xerces/util/ShadowedSymbolTable.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// Shadowed symbol table.
    ///
    /// The table has a reference to the main symbol table and is
    /// not allowed to add new symbols to the main symbol table.
    /// New symbols are added to the shadow symbol table and are local
    /// to the component using this table.
    /// </summary>
    public sealed class ShadowedSymbolTable : SymbolTable
    {
        //
        // Data
        //
        /// <summary>Main symbol table.</summary>
        internal SymbolTable fSymbolTable;

        //
        // Constructors
        //
        /// <summary>Constructs a shadow of the specified symbol table.</summary>
        public ShadowedSymbolTable(SymbolTable symbolTable)
        {
            fSymbolTable = symbolTable;
        }

        // <init>(SymbolTable)
        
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

            if (fSymbolTable.ContainsSymbol(symbol)) {
                return fSymbolTable.AddSymbol(symbol);
            }
            return base.AddSymbol(symbol);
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

            if (fSymbolTable.ContainsSymbol(buffer, offset, length)) {
                return fSymbolTable.AddSymbol(buffer, offset, length);
            }
            return base.AddSymbol(buffer, offset, length);
        }

        // addSymbol(char[],int,int):String
        /// <summary>
        /// Returns a hashcode value for the specified symbol. The value
        /// returned by this method must be identical to the value returned
        /// by the <c>hash(char[],int,int)</c> method when called
        /// with the character array that comprises the symbol string.
        /// </summary>
        /// <param name="symbol">The symbol to hash.</param>
        public override int Hash(string symbol)
        {
            return fSymbolTable.Hash(symbol);
        }

        // hash(String):int
        /// <summary>
        /// Returns a hashcode value for the specified symbol information.
        /// The value returned by this method must be identical to the value
        /// returned by the <c>hash(String)</c> method when called
        /// with the string object created from the symbol information.
        /// </summary>
        /// <param name="buffer">The character buffer containing the symbol.</param>
        /// <param name="offset">
        /// The offset into the character buffer of the start
        ///               of the symbol.
        /// </param>
        /// <param name="length">The length of the symbol.</param>
        public override int Hash(char[] buffer, int offset, int length)
        {
            return fSymbolTable.Hash(buffer, offset, length);
        }

        // hash(char[],int,int):int
    }
}
