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
// (org/apache/xerces/impl/xs/identity/KeyRef.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xs.XSIDCDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Identity
{
    /// <summary>Schema key reference identity constraint.</summary>
    public class KeyRef : IdentityConstraint
    {
        //
        // Data
        //
        /// <summary>The key (or unique) being referred to.</summary>
        protected internal readonly UniqueOrKey fKey;

        //
        // Constructors
        //
        /// <summary>Constructs a keyref with the specified name.</summary>
        public KeyRef(string @namespace, string identityConstraintName, string elemName, UniqueOrKey key) : base(@namespace, identityConstraintName, elemName)
        {

            fKey = key;
            type = IC_KEYREF;
        }

        // <init>(String,String,String)
        
        //
        // Public methods
        //
        /// <summary>Returns the key being referred to.</summary>
        public virtual UniqueOrKey Key
        {
            get
            {
                return fKey;
            }
        }

        // getKey(): int
        /// <summary>
        /// {referenced key} Required if {identity-constraint category} is keyref,
        /// forbidden otherwise. An identity-constraint definition with
        /// {identity-constraint category} equal to key or unique.
        /// </summary>
        public override XSIDCDefinition RefKey
        {
            get
            {
                return fKey;
            }
        }
    }
}
