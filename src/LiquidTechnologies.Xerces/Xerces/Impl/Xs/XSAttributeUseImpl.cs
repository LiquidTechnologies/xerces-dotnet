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
// (org/apache/xerces/impl/xs/XSAttributeUseImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for an attribute use
    /// schema component is a local &lt;attribute&gt; element information item
    /// </summary>
    public class XSAttributeUseImpl : XSAttributeUse
    {
        // the referred attribute decl
        public XSAttributeDecl fAttrDecl = null;

        // use information: SchemaSymbols.USE_OPTIONAL, REQUIRED, PROHIBITED
        public short fUse = SchemaSymbols.USE_OPTIONAL;

        // value constraint type: default, fixed or !specified
        public short fConstraintType = XSConstants.VC_NONE;

        // value constraint value
        public ValidatedInfo fDefault = null;

        // optional annotation
        public XSObjectList fAnnotations = null;

        // inheritable attribute flag
        public bool fInheritable = false;

        public virtual void Reset()
        {
            fDefault = null;
            fAttrDecl = null;
            fUse = SchemaSymbols.USE_OPTIONAL;
            fConstraintType = XSConstants.VC_NONE;
            fAnnotations = null;
            fInheritable = false;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.ATTRIBUTE_USE;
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
                return null;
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
                return null;
            }
        }

        /// <summary>
        /// {required} determines whether this use of an attribute declaration
        /// requires an appropriate attribute information item to be present, or
        /// merely allows it.
        /// </summary>
        public virtual bool Required
        {
            get
            {
                return fUse == SchemaSymbols.USE_REQUIRED;
            }
        }

        /// <summary>
        /// {attribute declaration} provides the attribute declaration itself,
        /// which will in turn determine the simple type definition used.
        /// </summary>
        public virtual XSAttributeDeclaration AttrDeclaration
        {
            get
            {
                return fAttrDecl;
            }
        }

        /// <summary>Value Constraint: one of default, fixed.</summary>
        public virtual short ConstraintType
        {
            get
            {
                return fConstraintType;
            }
        }

        /// <summary>
        /// Value Constraint: The actual value (with respect to the {type
        /// definition}).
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

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return null;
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

        /// <summary>Optional. Annotations.</summary>
        public virtual XSObjectList Annotations
        {
            get
            {
                return (fAnnotations != null) ? fAnnotations : XSObjectListImpl.EMPTY_LIST;
            }
        }

        /// <summary>Tells whether this attribute is declared inheritable.</summary>
        public virtual bool Inheritable
        {
            get
            {
                return fInheritable;
            }
        }
    }
}
