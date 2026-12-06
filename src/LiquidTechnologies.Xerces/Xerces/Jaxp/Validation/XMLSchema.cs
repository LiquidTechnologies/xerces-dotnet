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
// (org/apache/xerces/jaxp/validation/XMLSchema.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>Implementation of Schema for W3C XML Schemas.</summary>
    internal sealed class XMLSchema : AbstractXMLSchema
    {
        /// <summary>The grammar pool is immutable</summary>
        private readonly XMLGrammarPool fGrammarPool;

        /// <summary>Whether to consider this schema to be fully composed</summary>
        private readonly bool fFullyComposed;

        /// <summary>Constructors</summary>
        public XMLSchema(XMLGrammarPool grammarPool, string xsdVersion) : this(grammarPool, true, xsdVersion)
        {
        }

        public XMLSchema(XMLGrammarPool grammarPool, bool fullyComposed, string xsdVersion) : base(xsdVersion)
        {

            fGrammarPool = grammarPool;
            fFullyComposed = fullyComposed;
        }

        /*
        * XSGrammarPoolContainer methods
        */
        /// <summary>Returns the grammar pool contained inside the container.</summary>
        /// <returns>the grammar pool contained inside the container</returns>
        public override XMLGrammarPool GrammarPool
        {
            get
            {
                return fGrammarPool;
            }
        }

        /// <summary>
        /// Returns whether the schema components contained in this object
        /// can be considered to be a fully composed schema and should be
        /// used to exclusion of other schema components which may be
        /// present elsewhere.
        /// </summary>
        /// <returns>
        /// whether the schema components contained in this object
        /// can be considered to be a fully composed schema
        /// </returns>
        public override bool IsFullyComposed
        {
            get
            {
                return fFullyComposed;
            }
        }
    }
}
