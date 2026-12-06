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
// (org/apache/xerces/jaxp/validation/ReadOnlyGrammarPool.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>
    /// Filter <see cref="XMLGrammarPool"/> that exposes a
    /// read-only view of the underlying pool.
    /// </summary>
    internal sealed class ReadOnlyGrammarPool : XMLGrammarPool
    {
        private readonly XMLGrammarPool core;

        public ReadOnlyGrammarPool(XMLGrammarPool pool)
        {
            this.core = pool;
        }

        public void CacheGrammars(string grammarType, Grammar[] grammars)
        {
            // noop. don't let caching to happen
        }

        public void Clear()
        {
            // noop. cache is read-only.
        }

        public void LockPool()
        {
            // noop. this pool is always read-only
        }

        public Grammar RetrieveGrammar(XMLGrammarDescription desc)
        {
            return core.RetrieveGrammar(desc);
        }

        public Grammar[] RetrieveInitialGrammarSet(string grammarType)
        {
            return core.RetrieveInitialGrammarSet(grammarType);
        }

        public void UnlockPool()
        {
            // noop. this pool is always read-only.
        }
    }
}
