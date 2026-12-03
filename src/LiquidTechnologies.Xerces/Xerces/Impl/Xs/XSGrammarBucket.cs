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
// (org/apache/xerces/impl/xs/XSGrammarBucket.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>A class used to hold the internal schema grammar set for the current instance</summary>
    public class XSGrammarBucket
    {
        // Data
        /// <summary>Hashtable that maps between Namespace and a Grammar</summary>
        internal Hashtable fGrammarRegistry = new Hashtable();

        internal SchemaGrammar fNoNSGrammar = null;

        /// <summary>Get the schema grammar for the specified namespace</summary>
        /// <param name="namespace"></param>
        /// <returns>SchemaGrammar associated with the namespace</returns>
        public virtual SchemaGrammar GetGrammar(string @namespace)
        {
            if (@namespace == null)
                return fNoNSGrammar;
            return (SchemaGrammar)fGrammarRegistry[@namespace];
        }

        /// <summary>
        /// Put a schema grammar into the registry
        /// This method is for internal use only: it assumes that a grammar with
        /// the same target namespace is not already in the bucket.
        /// </summary>
        /// <param name="grammar">the grammar to put in the registry</param>
        public virtual void PutGrammar(SchemaGrammar grammar)
        {
            if (grammar.TargetNamespace == null)
                fNoNSGrammar = grammar;
            else
                fGrammarRegistry[grammar.TargetNamespace] = grammar;
        }

        /// <summary>
        /// put a schema grammar and any grammars imported by it (directly or
        /// inderectly) into the registry. when a grammar with the same target
        /// namespace is already in the bucket, and different from the one being
        /// added, it's an error, and no grammar will be added into the bucket.
        /// </summary>
        /// <param name="grammar">the grammar to put in the registry</param>
        /// <param name="deep">whether to add imported grammars</param>
        /// <returns>whether the process succeeded</returns>
        public virtual bool PutGrammar(SchemaGrammar grammar, bool deep)
        {
            // whether there is one with the same tns
            SchemaGrammar sg = GetGrammar(grammar.fTargetNamespace);
            if (sg != null) {
                // if the one we have is different from the one passed, it's an error
                return sg == grammar;
            }
            // not deep import, then just add this one grammar
            if (!deep) {
                PutGrammar(grammar);
                return true;
            }

            // get all imported grammars, and make a copy of the Vector, so that
            // we can recursively process the grammars, and add distinct ones
            // to the same vector
            ArrayList currGrammars = (ArrayList)grammar.ImportedGrammars;
            if (currGrammars == null) {
                PutGrammar(grammar);
                return true;
            }

            ArrayList grammars = ((ArrayList)currGrammars.Clone());
            SchemaGrammar sg1, sg2;
            ArrayList gs;
            // for all (recursively) imported grammars
            for (int i = 0; i < grammars.Count; i++) {
                // get the grammar
                sg1 = (SchemaGrammar)grammars[i];
                // check whether the bucket has one with the same tns
                sg2 = GetGrammar(sg1.fTargetNamespace);
                if (sg2 == null) {
                    // we need to add grammars imported by sg1 too
                    gs = sg1.ImportedGrammars;
                    // for all grammars imported by sg2, but not in the vector
                    // we add them to the vector
                    if(gs == null) continue;
                    for (int j = gs.Count - 1; j >= 0; j--) {
                        sg2 = (SchemaGrammar)gs[j];
                        if (!grammars.Contains(sg2))
                            grammars.Add(sg2);
                    }
                }
                // we found one with the same target namespace
                // if the two grammars are not the same object, then it's an error
                else if (sg2 != sg1) {
                    return false;
                }
            }

            // now we have all imported grammars stored in the vector. add them
            PutGrammar(grammar);
            for (int i = grammars.Count - 1; i >= 0; i--)
                PutGrammar((SchemaGrammar)grammars[i]);

            return true;
        }

        /// <summary>
        /// put a schema grammar and any grammars imported by it (directly or
        /// inderectly) into the registry. when a grammar with the same target
        /// namespace is already in the bucket, and different from the one being
        /// added, no grammar will be added into the bucket.
        /// </summary>
        /// <param name="grammar">the grammar to put in the registry</param>
        /// <param name="deep">whether to add imported grammars</param>
        /// <param name="ignoreConflict">
        /// whether to ignore grammars that already exist in the grammar
        ///                       bucket or not - including 'grammar' parameter.
        /// </param>
        /// <returns>whether the process succeeded</returns>
        public virtual bool PutGrammar(SchemaGrammar grammar, bool deep, bool ignoreConflict)
        {
            if (!ignoreConflict) {
                return PutGrammar(grammar, deep);
            }

            // if grammar already exist in the bucket, we ignore the request
            SchemaGrammar sg = GetGrammar(grammar.fTargetNamespace);
            if (sg == null) {
                PutGrammar(grammar);
            }

            // not adding the imported grammars
            if (!deep) {
                return true;
            }

            // get all imported grammars, and make a copy of the Vector, so that
            // we can recursively process the grammars, and add distinct ones
            // to the same vector
            ArrayList currGrammars = (ArrayList)grammar.ImportedGrammars;
            if (currGrammars == null) {
                return true;
            }

            ArrayList grammars = ((ArrayList)currGrammars.Clone());
            SchemaGrammar sg1, sg2;
            ArrayList gs;
            // for all (recursively) imported grammars
            for (int i = 0; i < grammars.Count; i++) {
                // get the grammar
                sg1 = (SchemaGrammar)grammars[i];
                // check whether the bucket has one with the same tns
                sg2 = GetGrammar(sg1.fTargetNamespace);
                if (sg2 == null) {
                    // we need to add grammars imported by sg1 too
                    gs = sg1.ImportedGrammars;
                    // for all grammars imported by sg2, but not in the vector
                    // we add them to the vector
                    if(gs == null) continue;
                    for (int j = gs.Count - 1; j >= 0; j--) {
                        sg2 = (SchemaGrammar)gs[j];
                        if (!grammars.Contains(sg2))
                            grammars.Add(sg2);
                    }
                }
                // we found one with the same target namespace, ignore it
                else  {
                    grammars.Remove(sg1);
                }
            }

            // now we have all imported grammars stored in the vector. add them
            for (int i = grammars.Count - 1; i >= 0; i--) {
                PutGrammar((SchemaGrammar)grammars[i]);
            }

            return true;
        }

        /// <summary>get all grammars in the registry</summary>
        /// <returns>an array of SchemaGrammars.</returns>
        public virtual SchemaGrammar[] Grammars
        {
            get
            {
                // get the number of grammars
                int count = fGrammarRegistry.Count + (fNoNSGrammar==null ? 0 : 1);
                SchemaGrammar[] grammars = new SchemaGrammar[count];
                // get grammars with target namespace
                Enumeration schemas = fGrammarRegistry.Values.ToEnumeration();
                int i = 0;
                while (schemas.HasMoreElements())
                    grammars[i++] = (SchemaGrammar)schemas.NextElement();
                // add the grammar without target namespace, if any
                if (fNoNSGrammar != null)
                    grammars[count-1] = fNoNSGrammar;
                return grammars;
            }
        }

        /// <summary>
        /// Clear the registry.
        /// REVISIT: update to use another XSGrammarBucket
        /// </summary>
        public virtual void Reset()
        {
            fNoNSGrammar = null;
            fGrammarRegistry.Clear();
        }
    }
}
