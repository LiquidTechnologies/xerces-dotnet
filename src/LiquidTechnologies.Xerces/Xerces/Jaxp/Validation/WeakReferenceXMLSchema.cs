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
// (org/apache/xerces/jaxp/validation/WeakReferenceXMLSchema.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>
    /// An implementation of Schema for W3C XML Schemas
    /// that keeps a weak reference to its grammar pool. If
    /// no validators currently have a reference to the
    /// grammar pool, the garbage collector is free to reclaim
    /// its memory.
    /// </summary>
    internal sealed class WeakReferenceXMLSchema : AbstractXMLSchema
    {
        /// <summary>Weak reference to grammar pool.</summary>
        private JavaWeakReference<XMLGrammarPool> fGrammarPool = new JavaWeakReference<XMLGrammarPool>(null);

        public WeakReferenceXMLSchema(string xsdVersion) : base(xsdVersion)
        {
        }

        /*
        * XSGrammarPoolContainer methods
        */
        public override XMLGrammarPool GrammarPool
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                XMLGrammarPool grammarPool = (XMLGrammarPool) fGrammarPool.Get();
                // If there's no grammar pool then either we haven't created one
                // yet or the garbage collector has already cleaned out the previous one.
                if (grammarPool == null) {
                    grammarPool = new SoftReferenceGrammarPool();
                    fGrammarPool = new JavaWeakReference<XMLGrammarPool>(grammarPool);
                }
                return grammarPool;
            }
        }

        public override bool IsFullyComposed
        {
            get
            {
                return false;
            }
        }
    }
}
