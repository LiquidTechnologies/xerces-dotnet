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
// (org/apache/xerces/impl/xs/XSAttributeDecl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for an attribute declaration
    /// schema component is an &lt;attribute&gt; element information item
    /// </summary>
    public class XSAttributeDecl : XSAttributeDeclaration
    {
        // scopes
        public const short SCOPE_ABSENT = 0;

        public const short SCOPE_GLOBAL = 1;

        public const short SCOPE_LOCAL = 2;

        // the name of the attribute
        internal string fName = null;

        // the target namespace of the attribute
        internal string fTargetNamespace = null;

        // the simple type of the attribute
        internal XSSimpleType fType = null;

        public QName fUnresolvedTypeName = null;

        // value constraint type: default, fixed or !specified
        internal short fConstraintType = XSConstants.VC_NONE;

        // scope
        internal short fScope = XSConstants.SCOPE_ABSENT;

        // enclosing complex type or attribute group definition, when the scope is local
        internal XSObject fEnclosingParent = null;

        // optional annotations
        internal XSObjectList fAnnotations = null;

        // value constraint value
        internal ValidatedInfo fDefault = null;

        // The namespace schema information item corresponding to the target namespace
        // of the attribute declaration, if it is globally declared; or null otherwise.
        private XSNamespaceItem fNamespaceItem = null;

        internal bool fInheritable = false;

        public virtual void SetValues(string name, string targetNamespace, XSSimpleType simpleType, short constraintType, short scope, ValidatedInfo valInfo, XSObject enclosingParent, XSObjectList annotations, bool inheritable)
        {
            fName = name;
            fTargetNamespace = targetNamespace;
            fType = simpleType;
            fConstraintType = constraintType;
            fScope = scope;
            fDefault = valInfo;
            fEnclosingParent = enclosingParent;
            fAnnotations = annotations;
            fInheritable = inheritable;
        }

        public virtual void Reset()
        {
            fName = null;
            fTargetNamespace = null;
            fType = null;
            fUnresolvedTypeName = null;
            fConstraintType = XSConstants.VC_NONE;
            fScope = XSConstants.SCOPE_ABSENT;
            fDefault = null;
            fAnnotations = null;
            fInheritable = false;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.ATTRIBUTE_DECLARATION;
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

        /// <summary>A simple type definition</summary>
        public virtual XSSimpleTypeDefinition TypeDefinition
        {
            get
            {
                return fType;
            }
        }

        /// <summary>
        /// Optional. Either global or a complex type definition (
        /// <c>ctDefinition</c>). This property is absent in the case of
        /// declarations within attribute group definitions: their scope will be
        /// determined when they are used in the construction of complex type
        /// definitions.
        /// </summary>
        public virtual short Scope
        {
            get
            {
                return fScope;
            }
        }

        /// <summary>
        /// Locally scoped declarations are available for use only within the
        /// complex type definition identified by the <c>scope</c>
        /// property.
        /// </summary>
        public virtual XSComplexTypeDefinition EnclosingCTDefinition
        {
            get
            {
                return (fEnclosingParent is XSComplexTypeDecl)
                            ? (XSComplexTypeDecl)fEnclosingParent : null;
            }
        }

        /// <summary>
        /// Locally scoped declarations are available for use only within the
        /// complex type definition or attribute group definition identified
        /// by the <c>scope</c> property.
        /// </summary>
        public virtual XSObject Parent
        {
            get
            {
                return fEnclosingParent;
            }
        }

        /// <summary>Value constraint: one of default, fixed.</summary>
        public virtual short ConstraintType
        {
            get
            {
                return fConstraintType;
            }
        }

        /// <summary>
        /// Value constraint: The actual value (with respect to the {type
        /// definition}) Should we return Object instead of DOMString?
        /// </summary>
        public virtual string ConstraintValue
        {
            get
            {
                // REVISIT: SCAPI: what's the proper representation
                return ConstraintType == XSConstants.VC_NONE ?
                       null :
                       fDefault.StringValue();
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

        public virtual ValidatedInfo ValInfo
        {
            get
            {
                return fDefault;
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

        public virtual object ActualVC
        {
            get
            {
                return ConstraintType == XSConstants.VC_NONE ?
                       null :
                       fDefault.actualValue;
            }
        }

        public virtual short ActualVCType
        {
            get
            {
                return ConstraintType == XSConstants.VC_NONE ?
                       XSConstants.UNAVAILABLE_DT :
                       fDefault.actualValueType;
            }
        }

        public virtual ShortList ItemValueTypes
        {
            get
            {
                return ConstraintType == XSConstants.VC_NONE ?
                       null :
                       fDefault.itemValueTypes;
            }
        }

        public virtual XSValue ValueConstraintValue
        {
            get
            {
                return fDefault;
            }
        }

        public virtual bool Inheritable
        {
            get
            {
                return fInheritable;
            }
        }
    }
}
