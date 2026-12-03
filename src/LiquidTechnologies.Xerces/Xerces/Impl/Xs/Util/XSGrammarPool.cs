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
// (org/apache/xerces/impl/xs/util/XSGrammarPool.java, commit d1046958).

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>
    /// Add a method that return an <c>XSModel</c> that represents components in
    /// the schema grammars in this pool implementation.
    /// </summary>
    public class XSGrammarPool : XMLGrammarPoolImpl
    {
        /// <summary>
        /// Return an <c>XSModel</c> that represents components in
        /// the schema grammars in this pool implementation.
        /// </summary>
        /// <returns>an <c>XSModel</c> representing this schema grammar</returns>
        public virtual XSModel ToXSModel()
        {
            return ToXSModel(Constants.SCHEMA_VERSION_1_0);
        }

        public virtual XSModel ToXSModel(short schemaVersion)
        {
            List<Grammar> list = new();
            for (int i = 0; i < fGrammars.Length; i++) {
                for (Entry entry = fGrammars[i] ; entry != null ; entry = entry.next) {
                    if (entry.desc.GrammarType.Equals(XMLGrammarDescriptionConstants.XML_SCHEMA, StringComparison.Ordinal)) {
                        list.Add(entry.grammar);
                    }
                }
            }
            int size = list.Count;
            if (size == 0) {
                return ToXSModel(new SchemaGrammar[0], schemaVersion);
            }
            SchemaGrammar[] gs = (SchemaGrammar[])list.ToArray();
            return ToXSModel(gs, schemaVersion);
        }

        protected internal virtual XSModel ToXSModel(SchemaGrammar[] grammars, short schemaVersion)
        {
            return new XSModelImpl(grammars, schemaVersion);
        }
    }
}
