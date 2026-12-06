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
// (org/apache/xerces/impl/dtd/DTDGrammarBucket.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// This very simple class is the skeleton of what the DTDValidator could use
    /// to store various grammars that it gets from the GrammarPool.  As in the
    /// case of XSGrammarBucket, one thinks of this object as being closely
    /// associated with its validator; when fully mature, this class will be
    /// filled from the GrammarPool when the DTDValidator is invoked on a
    /// document, and, if a new DTD grammar is parsed, the new set will be
    /// offered back to the GrammarPool for possible inclusion.
    /// </summary>
    public class DTDGrammarBucket
    {
        // REVISIT:  make this class smarter and *way* more complete!
        
        //
        // Data
        //
        /// <summary>Grammars associated with element root name.</summary>
        protected internal readonly Hashtable fGrammars;

        // the unique grammar from fGrammars (or that we're
        // building) that is used in validation.
        protected internal DTDGrammar fActiveGrammar;

        // is the "active" grammar standalone?
        protected internal bool fIsStandalone;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DTDGrammarBucket()
        {
            fGrammars = new Hashtable();
        }

        // <init>()
        
        //
        // Public methods
        //
        /// <summary>
        /// Puts the specified grammar into the grammar pool and associate it to
        /// a root element name (this being internal, the lack of generality is irrelevant).
        /// </summary>
        /// <param name="grammar">The grammar.</param>
        public virtual void PutGrammar(DTDGrammar grammar)
        {
            XMLDTDDescription desc = (XMLDTDDescription)grammar.GrammarDescription;
            fGrammars[desc] = grammar;
        }

        // putGrammar(DTDGrammar)
        
        // retrieve a DTDGrammar given an XMLDTDDescription
        public virtual DTDGrammar GetGrammar(XMLGrammarDescription desc)
        {
            return (DTDGrammar)(fGrammars[(XMLDTDDescription)desc]);
        }

        // putGrammar(DTDGrammar)
        public virtual void Clear()
        {
            fGrammars.Clear();
            fActiveGrammar = null;
            fIsStandalone = false;
        }

        internal virtual bool Standalone
        {
            get
            {
                return fIsStandalone;
            }
            set
            {
                fIsStandalone = value;
            }
        }

        internal virtual DTDGrammar ActiveGrammar
        {
            get
            {
                return fActiveGrammar;
            }
            set
            {
                fActiveGrammar = value;
            }
        }
    }
}
