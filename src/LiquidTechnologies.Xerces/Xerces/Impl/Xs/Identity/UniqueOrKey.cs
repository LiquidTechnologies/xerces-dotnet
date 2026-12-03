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
// (org/apache/xerces/impl/xs/identity/UniqueOrKey.java, commit d1046958).

using System;
using static LiquidTechnologies.Xerces.Xs.XSIDCDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Identity
{
    /// <summary>
    /// Schema unique or key identity constraint.
    /// These two kinds of identity constraint have been combined to save
    /// the creation of a separate Vector object for any element that
    /// has both.  A short int is used to distinguish which this object is.
    /// </summary>
    public class UniqueOrKey : IdentityConstraint
    {
        //
        // Constructors
        //
        /// <summary>Constructs a unique or a key identity constraint.</summary>
        public UniqueOrKey(string @namespace, string identityConstraintName, string elemName, short type) : base(@namespace, identityConstraintName, elemName)
        {

            this.type = type;
        }

        // <init>(String,String)
        
        //
        // Public methods
        //
    }
}
