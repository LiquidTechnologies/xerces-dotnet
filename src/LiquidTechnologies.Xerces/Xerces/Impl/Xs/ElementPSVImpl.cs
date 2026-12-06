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
// (org/apache/xerces/impl/xs/ElementPSVImpl.java, commit 12a1d295).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using static LiquidTechnologies.Xerces.Xs.ItemPSVIConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// Element PSV infoset augmentations implementation.
    /// The following information will be available at the startElement call:
    /// name, namespace, type, notation, validation context
    ///
    /// The following information will be available at the endElement call:
    /// nil, specified, normalized value, member type, validity, error codes,
    /// default
    /// </summary>
    public class ElementPSVImpl : ElementPSVI
    {
        /// <summary>element declaration</summary>
        protected internal XSElementDeclaration fDeclaration = null;

        /// <summary>type of element, could be xsi:type</summary>
        protected internal XSTypeDefinition fTypeDecl = null;

        /// <summary>
        /// true if clause 3.2 of Element Locally Valid (Element) (3.3.4)
        /// is satisfied, otherwise false
        /// </summary>
        protected internal bool fNil = false;

        /// <summary>true if the element value was provided by the schema; false otherwise.</summary>
        protected internal bool fSpecified = false;

        /// <summary>Schema value</summary>
        protected internal ValidatedInfo fValue = new ValidatedInfo();

        /// <summary>http://www.w3.org/TR/xmlschema-1/#e-notation</summary>
        protected internal XSNotationDeclaration fNotation = null;

        /// <summary>validation attempted: none, partial, full</summary>
        protected internal short fValidationAttempted = ItemPSVIConstants.VALIDATION_NONE;

        /// <summary>validity: valid, invalid, unknown</summary>
        protected internal short fValidity = ItemPSVIConstants.VALIDITY_NOTKNOWN;

        /// <summary>error codes and error messages</summary>
        protected internal string[] fErrors = null;

        /// <summary>validation context: could be QName or XPath expression</summary>
        protected internal string fValidationContext = null;

        /// <summary>deferred XSModel *</summary>
        protected internal SchemaGrammar[] fGrammars = null;

        /// <summary>the schema information property</summary>
        protected internal XSModel fSchemaInformation = null;

        /// <summary>true if this object is immutable *</summary>
        protected internal bool fIsConstant;

        /// <summary>inherited attributes *</summary>
        protected internal ObjectList fInheritedAttributes = null;

        /// <summary>failed assertions *</summary>
        protected internal ObjectList fFailedAssertions = null;

        /// <summary>type alternative *</summary>
        protected internal XSTypeAlternative fTypeAlternative = null;

        public ElementPSVImpl()
        {
        }

        public ElementPSVImpl(bool isConstant, ElementPSVI elementPSVI)
        {
            fDeclaration = elementPSVI.ElementDeclaration;
            fTypeDecl = elementPSVI.TypeDefinition;
            fNil = elementPSVI.Nil;
            fSpecified = elementPSVI.IsSchemaSpecified;
            fValue.CopyFrom(elementPSVI.SchemaValue);
            fNotation = elementPSVI.Notation;
            fValidationAttempted = elementPSVI.ValidationAttempted;
            fValidity = elementPSVI.Validity;
            fValidationContext = elementPSVI.ValidationContext;
            fTypeAlternative = elementPSVI.TypeAlternative;
            fInheritedAttributes = elementPSVI.InheritedAttributes;
            fFailedAssertions = elementPSVI.FailedAssertions;
            if (elementPSVI is ElementPSVImpl) {
                ElementPSVImpl elementPSVIImpl = (ElementPSVImpl) elementPSVI;
                fErrors = (elementPSVIImpl.fErrors != null) ?
                        (string[]) elementPSVIImpl.fErrors.Clone() : null;
                elementPSVIImpl.CopySchemaInformationTo(this);
            }
            else {
                StringList errorCodes = elementPSVI.ErrorCodes;
                int length = errorCodes.Length;
                if (length > 0) {
                    StringList errorMessages = elementPSVI.ErrorMessages;
                    string[] errors = new string[length << 1];
                    for (int i = 0, j = 0; i < length; ++i) {
                        errors[j++] = errorCodes.Item(i);
                        errors[j++] = errorMessages.Item(i);
                    }
                    fErrors = errors;
                }
                fSchemaInformation = elementPSVI.SchemaInformation;
            }
            fIsConstant = isConstant;
        }

        //
        // ElementPSVI methods
        //
        
        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#constant()
        */
        public virtual ItemPSVI Constant()
        {
            if (IsConstant) {
                return this;
            }
            return new ElementPSVImpl(true, this);
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.ItemPSVI#isConstant()
        */
        public virtual bool IsConstant
        {
            get
            {
                return fIsConstant;
            }
        }

        /// <summary>[schema default]</summary>
        /// <returns>The canonical lexical representation of the declaration's {value constraint} value.</returns>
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
        /// <returns>true - value was specified in schema, false - value comes from the infoset</returns>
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
        /// <returns>Array of error codes</returns>
        public virtual StringList ErrorCodes
        {
            get
            {
                if (fErrors == null || fErrors.Length == 0) {
                    return StringListImpl.EMPTY_LIST;
                }
                return new PSVIErrorList(fErrors, true);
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
                if (fErrors == null || fErrors.Length == 0) {
                    return StringListImpl.EMPTY_LIST;
                }
                return new PSVIErrorList(fErrors, false);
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

        /// <summary>[nil]</summary>
        /// <returns>true if clause 3.2 of Element Locally Valid (Element) (3.3.4) above is satisfied, otherwise false</returns>
        public virtual bool Nil
        {
            get
            {
                return fNil;
            }
        }

        /// <summary>[notation]</summary>
        /// <returns>The notation declaration.</returns>
        public virtual XSNotationDeclaration Notation
        {
            get
            {
                return fNotation;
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
        /// An item isomorphic to the element declaration used to validate
        /// this element.
        /// </summary>
        /// <returns>an element declaration</returns>
        public virtual XSElementDeclaration ElementDeclaration
        {
            get
            {
                return fDeclaration;
            }
        }

        /// <summary>[schema information]</summary>
        /// <returns>
        /// The schema information property if it's the validation root,
        ///         null otherwise.
        /// </returns>
        public virtual XSModel SchemaInformation
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                if (fSchemaInformation == null && fGrammars != null) {
                    fSchemaInformation = new XSModelImpl(fGrammars);
                }
                return fSchemaInformation;
            }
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

        /// <summary>Inherited attributes.</summary>
        /// <returns>
        /// inherited attributes list, or an empty list
        /// if there are no inherited attributes.
        /// </returns>
        public virtual ObjectList InheritedAttributes
        {
            get
            {
                if (fInheritedAttributes != null) {
                    return fInheritedAttributes;
                }
                return ObjectListImpl.EMPTY_LIST;
            }
        }

        /// <summary>Failed assertions.</summary>
        /// <returns>
        /// failed assertions list, or an empty list
        /// if none of assertions failed.
        /// </returns>
        public virtual ObjectList FailedAssertions
        {
            get
            {
                if (fFailedAssertions != null) {
                    return fFailedAssertions;
                }
                return ObjectListImpl.EMPTY_LIST;
            }
        }

        /*
        * (non-Javadoc)
        * @see org.apache.xerces.xs.ElementPSVI#getTypeAlternative()
        */
        public virtual XSTypeAlternative TypeAlternative
        {
            get
            {
                return fTypeAlternative;
            }
        }

        /// <summary>Reset() should be called in validator startElement(..) method.</summary>
        public virtual void Reset()
        {
            fDeclaration = null;
            fTypeDecl = null;
            fNil = false;
            fSpecified = false;
            fNotation = null;
            fValidationAttempted = ItemPSVIConstants.VALIDATION_NONE;
            fValidity = ItemPSVIConstants.VALIDITY_NOTKNOWN;
            fErrors = null;
            fValidationContext = null;
            fValue.Reset();
            fTypeAlternative = null;
            fInheritedAttributes = null;
            fFailedAssertions = null;
        }

        public virtual void CopySchemaInformationTo(ElementPSVImpl target)
        {
            target.fGrammars = fGrammars;
            target.fSchemaInformation = fSchemaInformation;
        }
    }
}
