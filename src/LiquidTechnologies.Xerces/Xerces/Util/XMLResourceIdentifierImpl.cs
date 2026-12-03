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
// (org/apache/xerces/util/XMLResourceIdentifierImpl.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// The XMLResourceIdentifierImpl class is an implementation of the
    /// XMLResourceIdentifier interface which defines the location identity
    /// of a resource.
    /// </summary>
    public class XMLResourceIdentifierImpl : XMLResourceIdentifier
    {
        //
        // Data
        //
        /// <summary>The public identifier.</summary>
        protected internal string fPublicId;

        /// <summary>The literal system identifier.</summary>
        protected internal string fLiteralSystemId;

        /// <summary>The base system identifier.</summary>
        protected internal string fBaseSystemId;

        /// <summary>The expanded system identifier.</summary>
        protected internal string fExpandedSystemId;

        /// <summary>The namespace of the resource.</summary>
        protected internal string fNamespace;

        //
        // Constructors
        //
        /// <summary>Constructs an empty resource identifier.</summary>
        public XMLResourceIdentifierImpl()
        {
        }

        // <init>()
        /// <summary>Constructs a resource identifier.</summary>
        /// <param name="publicId">the public identifier</param>
        /// <param name="literalSystemId">the literal system identifier</param>
        /// <param name="baseSystemId">the URI against which the system identifier should be resolved</param>
        /// <param name="expandedSystemId">the literalSystemId resolved against baseSystemId</param>
        public XMLResourceIdentifierImpl(string publicId, string literalSystemId, string baseSystemId, string expandedSystemId)
        {
            SetValues(publicId, literalSystemId, baseSystemId,
                      expandedSystemId, null);
        }

        // <init>(String,String,String,String)
        /// <summary>Constructs a resource identifier.</summary>
        /// <param name="publicId">the public identifier</param>
        /// <param name="literalSystemId">the literal system identifier</param>
        /// <param name="baseSystemId">the URI against which the system identifier should be resolved</param>
        /// <param name="expandedSystemId">the literalSystemId resolved against baseSystemId</param>
        /// <param name="namespace">the namespace</param>
        public XMLResourceIdentifierImpl(string publicId, string literalSystemId, string baseSystemId, string expandedSystemId, string @namespace)
        {
            SetValues(publicId, literalSystemId, baseSystemId,
                      expandedSystemId, @namespace);
        }

        // <init>(String,String,String,String,String)
        
        //
        // Public methods
        //
        /// <summary>Sets the values of the resource identifier.</summary>
        public virtual void SetValues(string publicId, string literalSystemId, string baseSystemId, string expandedSystemId)
        {
            SetValues(publicId, literalSystemId, baseSystemId,
                      expandedSystemId, null);
        }

        // setValues(String,String,String,String)
        /// <summary>Sets the values of the resource identifier.</summary>
        public virtual void SetValues(string publicId, string literalSystemId, string baseSystemId, string expandedSystemId, string @namespace)
        {
            fPublicId = publicId;
            fLiteralSystemId = literalSystemId;
            fBaseSystemId = baseSystemId;
            fExpandedSystemId = expandedSystemId;
            fNamespace = @namespace;
        }

        // setValues(String,String,String,String,String)
        /// <summary>Clears the values.</summary>
        public virtual void Clear()
        {
            fPublicId = null;
            fLiteralSystemId = null;
            fBaseSystemId = null;
            fExpandedSystemId = null;
            fNamespace = null;
        }

        // setNamespace(String)
        
        //
        // XMLResourceIdentifier methods
        //
        /// <summary>Returns the public identifier.</summary>
        public virtual string PublicId
        {
            get
            {
                return fPublicId;
            }
            // <summary>Sets the public identifier.</summary>
            set
            {
                fPublicId = value;
            }
        }

        // getPublicId():String
        /// <summary>Returns the literal system identifier.</summary>
        public virtual string LiteralSystemId
        {
            get
            {
                return fLiteralSystemId;
            }
            // <summary>Sets the literal system identifier.</summary>
            set
            {
                fLiteralSystemId = value;
            }
        }

        // getLiteralSystemId():String
        /// <summary>Returns the base URI against which the literal SystemId is to be resolved.</summary>
        public virtual string BaseSystemId
        {
            get
            {
                return fBaseSystemId;
            }
            // <summary>Sets the base of the system identifier.</summary>
            // <param name="baseSystemId">the URI against which the system identifier should be resolved</param>
            set
            {
                fBaseSystemId = value;
            }
        }

        // getBaseSystemId():String
        /// <summary>Returns the expanded system identifier.</summary>
        public virtual string ExpandedSystemId
        {
            get
            {
                return fExpandedSystemId;
            }
            // <summary>Sets the expanded system identifier.</summary>
            set
            {
                fExpandedSystemId = value;
            }
        }

        // getExpandedSystemId():String
        /// <summary>Returns the namespace of the resource.</summary>
        public virtual string Namespace
        {
            get
            {
                return fNamespace;
            }
            // <summary>Sets the namespace of the resource.</summary>
            set
            {
                fNamespace = value;
            }
        }

        // getNamespace():String
        
        //
        // Object methods
        //
        /// <summary>Returns a hash code for this object.</summary>
        public override int GetHashCode()
        {
            int code = 0;
            if (fPublicId != null) {
                code += fPublicId.JavaHashCode();
            }
            if (fLiteralSystemId != null) {
                code += fLiteralSystemId.JavaHashCode();
            }
            if (fBaseSystemId != null) {
                code += fBaseSystemId.JavaHashCode();
            }
            if (fExpandedSystemId != null) {
                code += fExpandedSystemId.JavaHashCode();
            }
            if (fNamespace != null) {
                code += fNamespace.JavaHashCode();
            }
            return code;
        }

        // hashCode():int
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {
            StringBuilder str = new StringBuilder();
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
