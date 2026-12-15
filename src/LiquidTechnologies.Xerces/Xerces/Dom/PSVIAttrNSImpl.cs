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
// (org/apache/xerces/dom/PSVIAttrNSImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Xs.ItemPSVIConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>Attribute namespace implementation; stores PSVI attribute items.</summary>
    public class PSVIAttrNSImpl : AttrNSImpl, AttributePSVI
    {
        /// <summary>Construct an attribute node.</summary>
        public PSVIAttrNSImpl(CoreDocumentImpl ownerDocument, string namespaceURI, string qualifiedName, string localName) : base(ownerDocument, namespaceURI, qualifiedName, localName)
        {
        }

        /// <summary>Construct an attribute node.</summary>
        public PSVIAttrNSImpl(CoreDocumentImpl ownerDocument, string namespaceURI, string qualifiedName) : base(ownerDocument, namespaceURI, qualifiedName)
        {
        }

        /// <summary>attribute declaration</summary>
        protected internal XSAttributeDeclaration fDeclaration = null;

        /// <summary>type of attribute, simpleType</summary>
        protected internal XSTypeDefinition fTypeDecl = null;

        /// <summary>
        /// If this attribute was explicitly given a
        /// value in the original document, this is true; otherwise, it is false
        /// </summary>
        protected internal bool fSpecified = true;

        /// <summary>Schema value</summary>
        protected internal ValidatedInfo fValue = new ValidatedInfo();

        /// <summary>validation attempted: none, partial, full</summary>
        protected internal short fValidationAttempted = ItemPSVIConstants.VALIDATION_NONE;

        /// <summary>validity: valid, invalid, unknown</summary>
        protected internal short fValidity = ItemPSVIConstants.VALIDITY_NOTKNOWN;

        /// <summary>error codes</summary>
        protected internal StringList fErrorCodes = null;

        /// <summary>error messages</summary>
        protected internal StringList fErrorMessages = null;

        /// <summary>validation context: could be QName or XPath expression</summary>
        protected internal string fValidationContext = null;

        //
        // AttributePSVI methods
        //
        
        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#constant()
        */
        public virtual ItemPSVI Constant()
        {
            return new AttributePSVImpl(true, this);
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#isConstant()
        */
        public virtual bool IsConstant
        {
            get
            {
                return false;
            }
        }

        /// <summary>[schema default]</summary>
        /// <returns>The canonical lexical representation of the declaration's {value constraint} value</returns>
        public virtual string SchemaDefault
        {
            get
            {
                return fDeclaration == null ? null : fDeclaration.ConstraintValue;
            }
        }

        /// <summary>[schema normalized value]</summary>
        /// <returns>the normalized value of this item after validation</returns>
        public virtual string SchemaNormalizedValue
        {
            get
            {
                return fValue.NormalizedValue;
            }
        }

        /// <summary>[schema specified]</summary>
        /// <returns>false value was specified in schema, true value comes from the infoset</returns>
        public virtual bool IsSchemaSpecified
        {
            get
            {
                return fSpecified;
            }
        }

        /// <summary>Determines the extent to which the document has been validated</summary>
        /// <returns>
        /// return the [validation attempted] property. The possible values are
        ///         NO_VALIDATION, PARTIAL_VALIDATION and FULL_VALIDATION
        /// </returns>
        public virtual short ValidationAttempted
        {
            get
            {
                return fValidationAttempted;
            }
        }

        /// <summary>
        /// Determine the validity of the node with respect
        /// to the validation being attempted
        /// </summary>
        /// <returns>
        /// return the [validity] property. Possible values are:
        ///         UNKNOWN_VALIDITY, INVALID_VALIDITY, VALID_VALIDITY
        /// </returns>
        public virtual short Validity
        {
            get
            {
                return fValidity;
            }
        }

        /// <summary>
        /// A list of error codes generated from validation attempts.
        /// Need to find all the possible subclause reports that need reporting
        /// </summary>
        /// <returns>list of error codes</returns>
        public virtual StringList ErrorCodes
        {
            get
            {
                if (fErrorCodes != null) {
                    return fErrorCodes;
                }
                return StringListImpl.EMPTY_LIST;
            }
        }

        /// <summary>
        /// A list of error messages generated from the validation attempt or
        /// an empty <c>StringList</c> if no errors occurred during the
        /// validation attempt. The indices of error messages in this list are
        /// aligned with those in the <c>[schema error code]</c> list.
        /// </summary>
        public virtual StringList ErrorMessages
        {
            get
            {
                if (fErrorMessages != null) {
                    return fErrorMessages;
                }
                return StringListImpl.EMPTY_LIST;
            }
        }

        // This is the only information we can provide in a pipeline.
        public virtual string ValidationContext
        {
            get
            {
                return fValidationContext;
            }
        }

        /// <summary>An item isomorphic to the type definition used to validate this element.</summary>
        /// <returns>a type declaration</returns>
        public virtual XSTypeDefinition TypeDefinition
        {
            get
            {
                return fTypeDecl;
            }
        }

        /// <summary>
        /// If and only if that type definition is a simple type definition
        /// with {variety} union, or a complex type definition whose {content type}
        /// is a simple thype definition with {variety} union, then an item isomorphic
        /// to that member of the union's {member type definitions} which actually
        /// validated the element item's normalized value.
        /// </summary>
        /// <returns>a simple type declaration</returns>
        public virtual XSSimpleTypeDefinition MemberTypeDefinition
        {
            get
            {
                return fValue.MemberTypeDefinition;
            }
        }

        /// <summary>
        /// An item isomorphic to the attribute declaration used to validate
        /// this attribute.
        /// </summary>
        /// <returns>an attribute declaration</returns>
        public virtual XSAttributeDeclaration AttributeDeclaration
        {
            get
            {
                return fDeclaration;
            }
        }

        /// <summary>Copy PSVI properties from another psvi item.</summary>
        /// <param name="attr">the source of attribute PSVI items</param>
        public virtual void SetPSVI(AttributePSVI attr)
        {
            this.fDeclaration = attr.AttributeDeclaration;
            this.fValidationContext = attr.ValidationContext;
            this.fValidity = attr.Validity;
            this.fValidationAttempted = attr.ValidationAttempted;
            this.fErrorCodes = attr.ErrorCodes;
            this.fErrorMessages = attr.ErrorMessages;
            this.fValue.CopyFrom(attr.SchemaValue);
            this.fTypeDecl = attr.TypeDefinition;
            this.fSpecified = attr.IsSchemaSpecified;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#getActualNormalizedValue()
        */
        public virtual object ActualNormalizedValue
        {
            get
            {
                return fValue.ActualValue;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#getActualNormalizedValueType()
        */
        public virtual short ActualNormalizedValueType
        {
            get
            {
                return fValue.ActualValueType;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#getItemValueTypes()
        */
        public virtual ShortList ItemValueTypes
        {
            get
            {
                return fValue.ListValueTypes;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#getSchemaValue()
        */
        public virtual XSValue SchemaValue
        {
            get
            {
                return fValue;
            }
        }
    }
}
