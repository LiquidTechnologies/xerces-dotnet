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
// (org/apache/xerces/jaxp/validation/SimpleXMLSchema.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>
    /// Implementation of Schema for W3C XML Schemas which
    /// contains schema components from one target namespace.
    /// </summary>
    internal sealed class SimpleXMLSchema : AbstractXMLSchema, XMLGrammarPool
    {
        /// <summary>Zero length grammar array.</summary>
        private static readonly Grammar[] ZERO_LENGTH_GRAMMAR_ARRAY = new Grammar [0];

        private readonly Grammar fGrammar;

        private readonly Grammar[] fGrammars;

        private readonly XMLGrammarDescription fGrammarDescription;

        public SimpleXMLSchema(Grammar grammar, string xsdVersion) : base(xsdVersion)
        {

            fGrammar = grammar;
            fGrammars = new Grammar[] {grammar};
            fGrammarDescription = grammar.GrammarDescription;
        }

        /*
        * XMLGrammarPool methods
        */
        public Grammar[] RetrieveInitialGrammarSet(string grammarType)
        {
            return XMLGrammarDescriptionConstants.XML_SCHEMA.Equals(grammarType, StringComparison.Ordinal) ?
                    (Grammar[]) fGrammars.Clone() : ZERO_LENGTH_GRAMMAR_ARRAY;
        }

        public void CacheGrammars(string grammarType, Grammar[] grammars)
        {
        }

        public Grammar RetrieveGrammar(XMLGrammarDescription desc)
        {
            return fGrammarDescription.Equals(desc) ? fGrammar : null;
        }

        public void LockPool()
        {
        }

        public void UnlockPool()
        {
        }

        public void Clear()
        {
        }

        /*
        * XSGrammarPoolContainer methods
        */
        public override XMLGrammarPool GrammarPool
        {
            get
            {
                return this;
            }
        }

        public override bool IsFullyComposed
        {
            get
            {
                return true;
            }
        }
    }
}
