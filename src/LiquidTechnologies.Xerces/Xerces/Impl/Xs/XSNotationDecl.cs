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
// (org/apache/xerces/impl/xs/XSNotationDecl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for a NOTATION declaration
    /// schema component is a global &lt;notation&gt; element information item
    /// </summary>
    public class XSNotationDecl : XSNotationDeclaration
    {
        // name of the group
        public string fName = null;

        // target namespace of the group
        public string fTargetNamespace = null;

        // public id of the notation
        public string fPublicId = null;

        // system id of the notation
        public string fSystemId = null;

        // optional annotation
        public XSObjectList fAnnotations = null;

        // The namespace schema information item corresponding to the target namespace
        // of the notation declaration, if it is globally declared; or null otherwise.
        private XSNamespaceItem fNamespaceItem = null;

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.NOTATION_DECLARATION;
            }
        }

        /// <summary>
        /// The <c>name</c> of this <c>XSObject</c> depending on the
        /// <c>XSObject</c> type.
        /// </summary>
        public virtual string Name
        {
            get
            {
                return fName;
            }
        }

        /// <summary>
        /// The namespace URI of this node, or <c>null</c> if it is
        /// unspecified.  defines how a namespace URI is attached to schema
        /// components.
        /// </summary>
        public virtual string Namespace
        {
            get
            {
                return fTargetNamespace;
            }
        }

        /// <summary>Optional if {public identifier} is present. A URI reference.</summary>
        public virtual string SystemId
        {
            get
            {
                return fSystemId;
            }
        }

        /// <summary>
        /// Optional if {system identifier} is present. A public identifier,
        /// as defined in [XML 1.0 (Second Edition)].
        /// </summary>
        public virtual string PublicId
        {
            get
            {
                return fPublicId;
            }
        }

        /// <summary>Optional. Annotation.</summary>
        public virtual XSAnnotation Annotation
        {
            get
            {
                return (fAnnotations != null) ? (XSAnnotation) fAnnotations.Item(0) : null;
            }
        }

        /// <summary>Optional. Annotations.</summary>
        public virtual XSObjectList Annotations
        {
            get
            {
                return (fAnnotations != null) ? fAnnotations : XSObjectListImpl.EMPTY_LIST;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return fNamespaceItem;
            }
            internal set
            {
                fNamespaceItem = value;
            }
        }
    }
}
