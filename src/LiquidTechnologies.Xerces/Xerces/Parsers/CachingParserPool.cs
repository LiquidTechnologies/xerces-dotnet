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
// (org/apache/xerces/parsers/CachingParserPool.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// A parser pool that enables caching of grammars. The caching parser
    /// pool is constructed with a specific symbol table and grammar pool
    /// that has already been populated with the grammars used by the
    /// application.
    ///
    /// Once the caching parser pool is constructed, specific parser
    /// instances are created by calling the appropriate factory method
    /// on the parser pool.
    ///
    /// <strong>Note:</strong> There is a performance penalty for using
    /// a caching parser pool due to thread safety. Access to the symbol
    /// table and grammar pool must be synchronized to ensure the safe
    /// operation of the symbol table and grammar pool.
    ///
    /// <strong>Note:</strong> If performance is critical, then another
    /// mechanism needs to be used instead of the caching parser pool.
    /// One approach would be to create parser instances that do not
    /// share these structures. Instead, each instance would get its
    /// own copy to use while parsing. This avoids the synchronization
    /// overhead at the expense of more memory and the time required
    /// to copy the structures for each new parser instance. And even
    /// when a parser instance is re-used, there is a potential for a
    /// memory leak due to new symbols being added to the symbol table
    /// over time. In other words, always take caution to make sure
    /// that your application is thread-safe and avoids leaking memory.
    /// </summary>
    public class CachingParserPool
    {
        //
        // Constants
        //
        /// <summary>Default shadow symbol table (false).</summary>
        public static readonly bool DEFAULT_SHADOW_SYMBOL_TABLE = false;

        /// <summary>Default shadow grammar pool (false).</summary>
        public static readonly bool DEFAULT_SHADOW_GRAMMAR_POOL = false;

        //
        // Data
        //
        /// <summary>
        /// Symbol table. The symbol table that the caching parser pool is
        /// constructed with is automatically wrapped in a synchronized
        /// version for thread-safety.
        /// </summary>
        protected internal SymbolTable fSynchronizedSymbolTable;

        /// <summary>
        /// Grammar pool. The grammar pool that the caching parser pool is
        /// constructed with is automatically wrapped in a synchronized
        /// version for thread-safety.
        /// </summary>
        protected internal XMLGrammarPool fSynchronizedGrammarPool;

        /// <summary>
        /// Shadow the symbol table for new parser instances. If true,
        /// new parser instances use shadow copies of the main symbol
        /// table and are not allowed to add new symbols to the main
        /// symbol table. New symbols are added to the shadow symbol
        /// table and are local to the parser instance.
        /// </summary>
        protected internal bool fShadowSymbolTable = DEFAULT_SHADOW_SYMBOL_TABLE;

        /// <summary>
        /// Shadow the grammar pool for new parser instances. If true,
        /// new parser instances use shadow copies of the main grammar
        /// pool and are not allowed to add new grammars to the main
        /// grammar pool. New grammars are added to the shadow grammar
        /// pool and are local to the parser instance.
        /// </summary>
        protected internal bool fShadowGrammarPool = DEFAULT_SHADOW_GRAMMAR_POOL;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public CachingParserPool() : this(new SymbolTable(), new XMLGrammarPoolImpl())
        {
        }

        // <init>()
        /// <summary>
        /// Constructs a caching parser pool with the specified symbol table
        /// and grammar pool.
        /// </summary>
        /// <param name="symbolTable">The symbol table.</param>
        /// <param name="grammarPool">The grammar pool.</param>
        public CachingParserPool(SymbolTable symbolTable, XMLGrammarPool grammarPool)
        {
            fSynchronizedSymbolTable = new SynchronizedSymbolTable(symbolTable);
            fSynchronizedGrammarPool = new SynchronizedGrammarPool(grammarPool);
        }

        // <init>(SymbolTable,XMLGrammarPool)
        
        //
        // Public methods
        //
        /// <summary>Returns the symbol table.</summary>
        public virtual SymbolTable SymbolTable
        {
            get
            {
                return fSynchronizedSymbolTable;
            }
        }

        // getSymbolTable():SymbolTable
        /// <summary>Returns the grammar pool.</summary>
        public virtual XMLGrammarPool XMLGrammarPool
        {
            get
            {
                return fSynchronizedGrammarPool;
            }
        }

        // getXMLGrammarPool():XMLGrammarPool
        
        // setters and getters
        /// <summary>
        /// Sets whether new parser instance receive shadow copies of the
        /// main symbol table.
        /// </summary>
        /// <param name="shadow">
        /// If true, new parser instances use shadow copies
        ///               of the main symbol table and are not allowed to
        ///               add new symbols to the main symbol table. New
        ///               symbols are added to the shadow symbol table and
        ///               are local to the parser instance. If false, new
        ///               parser instances are allowed to add new symbols
        ///               to the main symbol table.
        /// </param>
        public virtual void SetShadowSymbolTable(bool shadow)
        {
            fShadowSymbolTable = shadow;
        }

        // setShadowSymbolTable(boolean)
        
        // factory methods
        /// <summary>Creates a new DOM parser.</summary>
        public virtual DOMParser CreateDOMParser()
        {
            SymbolTable symbolTable = fShadowSymbolTable
                                    ? new ShadowedSymbolTable(fSynchronizedSymbolTable)
                                    : fSynchronizedSymbolTable;
            XMLGrammarPool grammarPool = fShadowGrammarPool
                                    ? new ShadowedGrammarPool(fSynchronizedGrammarPool)
                                    : fSynchronizedGrammarPool;
            return new DOMParser(symbolTable, grammarPool);
        }

        // createDOMParser():DOMParser
        /// <summary>Creates a new SAX parser.</summary>
        public virtual SAXParser CreateSAXParser()
        {
            SymbolTable symbolTable = fShadowSymbolTable
                                    ? new ShadowedSymbolTable(fSynchronizedSymbolTable)
                                    : fSynchronizedSymbolTable;
            XMLGrammarPool grammarPool = fShadowGrammarPool
                                    ? new ShadowedGrammarPool(fSynchronizedGrammarPool)
                                    : fSynchronizedGrammarPool;
            return new SAXParser(symbolTable, grammarPool);
        }

        // createSAXParser():SAXParser
        
        //
        // Classes
        //
        /// <summary>Synchronized grammar pool.</summary>
        public sealed class SynchronizedGrammarPool : XMLGrammarPool
        {
            //
            // Data
            //
            /// <summary>Main grammar pool.</summary>
            private XMLGrammarPool fGrammarPool;

            //
            // Constructors
            //
            /// <summary>Constructs a synchronized grammar pool.</summary>
            public SynchronizedGrammarPool(XMLGrammarPool grammarPool)
            {
                fGrammarPool = grammarPool;
            }

            // <init>(XMLGrammarPool)
            
            //
            // GrammarPool methods
            //
            
            // retrieve the initial set of grammars for the validator
            // to work with.
            // REVISIT:  does this need to be synchronized since it's just reading?
            // @param grammarType type of the grammars to be retrieved.
            // @return the initial grammar set the validator may place in its "bucket"
            public Grammar[] RetrieveInitialGrammarSet(string grammarType)
            {
                lock (fGrammarPool) {
                    return fGrammarPool.RetrieveInitialGrammarSet(grammarType);
                }
            }

            // retrieveInitialGrammarSet(String):  Grammar[]
            
            // retrieve a particular grammar.
            // REVISIT:  does this need to be synchronized since it's just reading?
            // @param gDesc description of the grammar to be retrieved
            // @return Grammar corresponding to gDesc, or null if none exists.
            public Grammar RetrieveGrammar(XMLGrammarDescription gDesc)
            {
                lock (fGrammarPool) {
                    return fGrammarPool.RetrieveGrammar(gDesc);
                }
            }

            // retrieveGrammar(XMLGrammarDesc):  Grammar
            
            // give the grammarPool the option of caching these grammars.
            // This certainly must be synchronized.
            // @param grammarType The type of the grammars to be cached.
            // @param grammars the Grammars that may be cached (unordered, Grammars previously
            //  given to the validator may be included).
            public void CacheGrammars(string grammarType, Grammar[] grammars)
            {
                lock (fGrammarPool) {
                    fGrammarPool.CacheGrammars(grammarType, grammars);
                }
            }

            // cacheGrammars(String, Grammar[]);
            /// <summary>lock the grammar pool</summary>
            public void LockPool()
            {
                lock (fGrammarPool) {
                    fGrammarPool.LockPool();
                }
            }

            // lockPool()
            /// <summary>clear the grammar pool</summary>
            public void Clear()
            {
                lock (fGrammarPool) {
                    fGrammarPool.Clear();
                }
            }

            // lockPool()
            /// <summary>unlock the grammar pool</summary>
            public void UnlockPool()
            {
                lock (fGrammarPool) {
                    fGrammarPool.UnlockPool();
                }
            }

            // unlockPool()
            
            /***
            * Methods corresponding to original (pre Xerces2.0.0final)
            * grammarPool have been commented out.
            */
            /**
            * Puts the specified grammar into the grammar pool.
            *
            * @param key Key to associate with grammar.
            * @param grammar Grammar object.
            */
            /******
            public void putGrammar(String key, Grammar grammar) {
            synchronized (fGrammarPool) {
            fGrammarPool.putGrammar(key, grammar);
            }
            } // putGrammar(String,Grammar)
            *******/
            
            /**
            * Returns the grammar associated to the specified key.
            *
            * @param key The key of the grammar.
            */
            /**********
            public Grammar getGrammar(String key) {
            synchronized (fGrammarPool) {
            return fGrammarPool.getGrammar(key);
            }
            } // getGrammar(String):Grammar
            ***********/
            
            /**
            * Removes the grammar associated to the specified key from the
            * grammar pool and returns the removed grammar.
            *
            * @param key The key of the grammar.
            */
            /**********
            public Grammar removeGrammar(String key) {
            synchronized (fGrammarPool) {
            return fGrammarPool.removeGrammar(key);
            }
            } // removeGrammar(String):Grammar
            ******/
            
            /**
            * Returns true if the grammar pool contains a grammar associated
            * to the specified key.
            *
            * @param key The key of the grammar.
            */
            /**********
            public boolean containsGrammar(String key) {
            synchronized (fGrammarPool) {
            return fGrammarPool.containsGrammar(key);
            }
            } // containsGrammar(String):boolean
            ********/
        }

        // class SynchronizedGrammarPool
        /// <summary>
        /// Shadowed grammar pool.
        /// This class is predicated on the existence of a concrete implementation;
        /// so using our own doesn't seem to bad an idea.
        /// </summary>
        public sealed class ShadowedGrammarPool : XMLGrammarPoolImpl
        {
            //
            // Data
            //
            /// <summary>Main grammar pool.</summary>
            private XMLGrammarPool fGrammarPool;

            //
            // Constructors
            //
            /// <summary>Constructs a shadowed grammar pool.</summary>
            public ShadowedGrammarPool(XMLGrammarPool grammarPool)
            {
                fGrammarPool = grammarPool;
            }

            // <init>(GrammarPool)
            
            //
            // GrammarPool methods
            //
            /// <summary>
            /// Retrieve the initial set of grammars for the validator to work with.
            /// REVISIT:  does this need to be synchronized since it's just reading?
            /// </summary>
            /// <param name="grammarType">Type of the grammars to be retrieved.</param>
            /// <returns>The initial grammar set the validator may place in its "bucket"</returns>
            public override Grammar[] RetrieveInitialGrammarSet(string grammarType)
            {
                Grammar [] grammars = base.RetrieveInitialGrammarSet(grammarType);
                if (grammars != null) return grammars;
                return fGrammarPool.RetrieveInitialGrammarSet(grammarType);
            }

            // retrieveInitialGrammarSet(String):  Grammar[]
            /// <summary>
            /// Retrieve a particular grammar.
            /// REVISIT:  does this need to be synchronized since it's just reading?
            /// </summary>
            /// <param name="gDesc">Description of the grammar to be retrieved</param>
            /// <returns>Grammar corresponding to gDesc, or null if none exists.</returns>
            public override Grammar RetrieveGrammar(XMLGrammarDescription gDesc)
            {
                Grammar g = base.RetrieveGrammar(gDesc);
                if(g != null) return g;
                return fGrammarPool.RetrieveGrammar(gDesc);
            }

            // retrieveGrammar(XMLGrammarDesc):  Grammar
            /// <summary>
            /// Give the grammarPool the option of caching these grammars.
            /// This certainly must be synchronized.
            /// </summary>
            /// <param name="grammarType">The type of the grammars to be cached.</param>
            /// <param name="grammars">
            /// The Grammars that may be cached (unordered, Grammars previously
            ///  		      given to the validator may be included).
            /// </param>
            public override void CacheGrammars(string grammarType, Grammar[] grammars)
            {
                // better give both grammars a shot...
                base.CacheGrammars(grammarType, grammars);
                fGrammarPool.CacheGrammars(grammarType, grammars);
            }

            // cacheGrammars(grammarType, Grammar[]);
            /// <summary>Returns the grammar associated to the specified description.</summary>
            /// <param name="desc">The description of the grammar.</param>
            public override Grammar GetGrammar(XMLGrammarDescription desc)
            {

                if (base.ContainsGrammar(desc)) {
                    return base.GetGrammar(desc);
                }
                return null;
            }

            // getGrammar(XMLGrammarDescription):Grammar
            /// <summary>
            /// Returns true if the grammar pool contains a grammar associated
            /// to the specified description.
            /// </summary>
            /// <param name="desc">The description of the grammar.</param>
            public override bool ContainsGrammar(XMLGrammarDescription desc)
            {
                return base.ContainsGrammar(desc);
            }

            // containsGrammar(XMLGrammarDescription):boolean
        }

        // class ShadowedGrammarPool
    }
}
