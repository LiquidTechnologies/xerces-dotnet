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
// (org/apache/xerces/util/XMLEntityDescriptionImpl.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This class is an implementation of the XMLEntityDescription
    /// interface which describes the properties of an entity.
    /// </summary>
    public class XMLEntityDescriptionImpl : XMLResourceIdentifierImpl, XMLEntityDescription
    {
        //
        // Constructors
        //
        /// <summary>Constructs an empty entity description.</summary>
        public XMLEntityDescriptionImpl()
        {
        }

        // <init>()
        /// <summary>Constructs an entity description.</summary>
        /// <param name="entityName">the name of the entity</param>
        /// <param name="publicId">the public identifier</param>
        /// <param name="literalSystemId">the literal system identifier</param>
        /// <param name="baseSystemId">the base URI against which the system identifier is resolved</param>
        /// <param name="expandedSystemId">the expanded system identifier resolved against the base system identifier</param>
        public XMLEntityDescriptionImpl(string entityName, string publicId, string literalSystemId, string baseSystemId, string expandedSystemId)
        {
            SetDescription(entityName, publicId, literalSystemId, baseSystemId, expandedSystemId);
        }

        // <init>(String,String,String,String,String)
        /// <summary>Constructs a resource identifier.</summary>
        /// <param name="entityName">the name of the entity</param>
        /// <param name="publicId">the public identifier</param>
        /// <param name="literalSystemId">the literal system identifier</param>
        /// <param name="baseSystemId">the base URI against which the system identifier is resolved</param>
        /// <param name="expandedSystemId">the expanded system identifier resolved against the base system identifier</param>
        /// <param name="namespace">the namespace</param>
        public XMLEntityDescriptionImpl(string entityName, string publicId, string literalSystemId, string baseSystemId, string expandedSystemId, string @namespace)
        {
            SetDescription(entityName, publicId, literalSystemId, baseSystemId, expandedSystemId, @namespace);
        }

        // <init>(String,String,String,String,String,String)
        
        //
        // Data
        //
        /// <summary>The name of the entity.</summary>
        protected internal string fEntityName;

        // setEntityName(String)
        /// <summary>Returns the name of the entity.</summary>
        /// <returns>the name of the entity</returns>
        public virtual string EntityName
        {
            get
            {
                return fEntityName;
            }
            // <summary>Sets the name of the entity.</summary>
            // <param name="name">the name of the entity</param>
            set
            {
                fEntityName = value;
            }
        }

        // getEntityName():String
        /// <summary>Sets the values of this entity description.</summary>
        /// <param name="entityName">the name of the entity</param>
        /// <param name="publicId">the public identifier</param>
        /// <param name="literalSystemId">the literal system identifier</param>
        /// <param name="baseSystemId">the base URI against which the system identifier is resolved</param>
        /// <param name="expandedSystemId">the expanded system identifier resolved against the base system identifier</param>
        public virtual void SetDescription(string entityName, string publicId, string literalSystemId, string baseSystemId, string expandedSystemId)
        {
            SetDescription(entityName, publicId, literalSystemId, baseSystemId, expandedSystemId, null);
        }

        // setDescription(String,String,String,String,String)
        /// <summary>Sets the values of this entity description.</summary>
        /// <param name="entityName">the name of the entity</param>
        /// <param name="publicId">the public identifier</param>
        /// <param name="literalSystemId">the literal system identifier</param>
        /// <param name="baseSystemId">the base URI against which the system identifier is resolved</param>
        /// <param name="expandedSystemId">the expanded system identifier resolved against the base system identifier</param>
        /// <param name="namespace">the namespace</param>
        public virtual void SetDescription(string entityName, string publicId, string literalSystemId, string baseSystemId, string expandedSystemId, string @namespace)
        {
            fEntityName = entityName;
            SetValues(publicId, literalSystemId, baseSystemId, expandedSystemId, @namespace);
        }

        // setDescription(String,String,String,String,String,String)
        /// <summary>Clears the values.</summary>
        public override void Clear()
        {
            base.Clear();
            fEntityName = null;
        }

        // clear()
        
        //
        // Object methods
        //
        /// <summary>Returns a hash code for this object.</summary>
        public override int GetHashCode()
        {
            int code = base.GetHashCode();
            if (fEntityName != null) {
                code += fEntityName.JavaHashCode();
            }
            return code;
        }

        // hashCode():int
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {
            StringBuilder str = new StringBuilder();
            if (fEntityName != null) {
                str.Append(fEntityName);
            }
            str.Append(':');
            if (fPublicId != null) {
                str.Append(fPublicId);
            }
            str.Append(':');
            if (fLiteralSystemId != null) {
                str.Append(fLiteralSystemId);
            }
            str.Append(':');
            if (fBaseSystemId != null) {
                str.Append(fBaseSystemId);
            }
            str.Append(':');
            if (fExpandedSystemId != null) {
                str.Append(fExpandedSystemId);
            }
            str.Append(':');
            if (fNamespace != null) {
                str.Append(fNamespace);
            }
            return str.ToString();
        }

        // toString():String
    }
}
