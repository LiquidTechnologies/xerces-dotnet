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
// (org/apache/xerces/impl/xs/XSComplexTypeDecl.java, commit 12a1d295).

using System;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Xs.XSComplexTypeDefinitionConstants;
using static LiquidTechnologies.Xerces.Xs.XSTypeDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for a complexType
    /// schema component is a &lt;complexType&gt; element information item
    /// </summary>
    public class XSComplexTypeDecl : XSComplexTypeDefinition, TypeInfo
    {
        // name of the complexType
        internal string fName = null;

        // target namespace of the complexType
        internal string fTargetNamespace = null;

        // base type of the complexType
        internal XSTypeDefinition fBaseType = null;

        // derivation method of the complexType
        internal short fDerivedBy = XSConstants.DERIVATION_RESTRICTION;

        // final set of the complexType
        internal short fFinal = XSConstants.DERIVATION_NONE;

        // block set (prohibited substitution) of the complexType
        internal short fBlock = XSConstants.DERIVATION_NONE;

        // flags: whether is abstract; whether contains ID type;
        //        whether it's an anonymous tpye
        internal short fMiscFlags = 0;

        // the attribute group that holds the attribute uses and attribute wildcard
        internal XSAttributeGroupDecl fAttrGrp = null;

        // the content type of the complexType
        internal short fContentType = CONTENTTYPE_EMPTY;

        // if the content type is simple, then the corresponding simpleType
        internal XSSimpleType fXSSimpleType = null;

        // if the content type is element or mixed, the particle
        internal XSParticleDecl fParticle = null;

        // if there is a particle, the content model corresponding to that particle
        internal XSCMValidator fCMValidator = null;

        // the content model that's sufficient for computing UPA
        internal XSCMValidator fUPACMValidator = null;

        // list of annotations affiliated with this type
        internal XSObjectListImpl fAnnotations = null;

        // The namespace schema information item corresponding to the target namespace
        // of the complex type definition, if it is globally declared; or null otherwise.
        private XSNamespaceItem fNamespaceItem = null;

        // the open content
        internal XSOpenContentDecl fOpenContent = null;

        // list of assertions affiliated with this type
        internal XSObjectListImpl fAssertions = null;

        // context
        internal XSObject fContext = null;

        // DOM Level 3 TypeInfo Derivation Method constants
        internal const int DERIVATION_ANY = 0;

        internal const int DERIVATION_RESTRICTION = 1;

        internal const int DERIVATION_EXTENSION = 2;

        internal const int DERIVATION_UNION = 4;

        internal const int DERIVATION_LIST = 8;

        public XSComplexTypeDecl()
        {
            // do-nothing constructor for now.
        }

        public virtual void SetValues(string name, string targetNamespace, XSTypeDefinition baseType, short derivedBy, short schemaFinal, short block, short contentType, bool isAbstract, XSAttributeGroupDecl attrGrp, XSSimpleType simpleType, XSParticleDecl particle, XSObjectListImpl annotations, XSOpenContentDecl openContent)
        {
            fTargetNamespace = targetNamespace;
            fBaseType = baseType;
            fDerivedBy = derivedBy;
            fFinal = schemaFinal;
            fBlock = block;
            fContentType = contentType;
            if(isAbstract)
                fMiscFlags |= CT_IS_ABSTRACT;
            fAttrGrp = attrGrp;
            fXSSimpleType = simpleType;
            fParticle = particle;
            fAnnotations = annotations;
            fOpenContent = openContent;
        }

        public virtual short TypeCategory
        {
            get
            {
                return COMPLEX_TYPE;
            }
        }

        public virtual string TypeName
        {
            get
            {
                return fName;
            }
        }

        public virtual short FinalSet
        {
            get
            {
                return fFinal;
            }
        }

        public virtual string TargetNamespace
        {
            get
            {
                return fTargetNamespace;
            }
        }

        // flags for the misc flag
        private const short CT_IS_ABSTRACT = 1;

        private const short CT_HAS_TYPE_ID = 2;

        private const short CT_IS_ANONYMOUS = 4;

        // methods to get/set misc flag
        public virtual bool ContainsTypeID()
        {
            return((fMiscFlags & CT_HAS_TYPE_ID) != 0);
        }

        public virtual void SetIsAbstractType()
        {
            fMiscFlags |= CT_IS_ABSTRACT;
        }

        public virtual void SetContainsTypeID()
        {
            fMiscFlags |= CT_HAS_TYPE_ID;
        }

        public virtual void SetIsAnonymous()
        {
            fMiscFlags |= CT_IS_ANONYMOUS;
        }

        public virtual void SetAssertions(XSObjectListImpl assertions)
        {
            fAssertions = assertions;
        }

        public virtual XSCMValidator GetContentModel(CMBuilder cmBuilder)
        {
            return GetContentModel(cmBuilder, false);
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual XSCMValidator GetContentModel(CMBuilder cmBuilder, bool forUPA)
        {
            if (fCMValidator == null) {
                if (forUPA) {
                    if (fUPACMValidator == null) {
                        fUPACMValidator = cmBuilder.GetContentModel(this, true);

                        if (fUPACMValidator != null && !fUPACMValidator.IsCompactedForUPA) {
                            fCMValidator = fUPACMValidator;
                        }
                    }
                    return fUPACMValidator;
                }
                else {
                    fCMValidator = cmBuilder.GetContentModel(this, false);
                }
            }

            return fCMValidator;
        }

        // some utility methods:
        
        // return the attribute group for this complex type
        public virtual XSAttributeGroupDecl AttrGrp
        {
            get
            {
                return fAttrGrp;
            }
        }

        public override string ToString()
        {
            StringBuilder str = new StringBuilder();
            AppendTypeInfo(str);
            return str.ToString();
        }

        internal virtual void AppendTypeInfo(StringBuilder str)
        {
            string[] contentType= {"EMPTY", "SIMPLE", "ELEMENT", "MIXED"};
            string[] derivedBy= {"EMPTY", "EXTENSION", "RESTRICTION"};

            str.Append("Complex type name='").Append(fTargetNamespace).Append(',').Append(TypeName).Append("', ");
            if (fBaseType != null) {
                str.Append(" base type name='").Append(fBaseType.Name).Append("', ");
            }
            str.Append(" content type='").Append(contentType[fContentType]).Append("', ");
            str.Append(" isAbstract='").Append(JavaString.ValueOf(Abstract)).Append("', ");
            str.Append(" hasTypeId='").Append(JavaString.ValueOf(ContainsTypeID())).Append("', ");
            str.Append(" final='").Append(fFinal).Append("', ");
            str.Append(" block='").Append(fBlock).Append("', ");
            if (fParticle != null) {
                str.Append(" particle='").Append(fParticle.ToString()).Append("', ");
            }
            str.Append(" derivedBy='").Append(derivedBy[fDerivedBy]).Append("'. ");
        }

        public virtual bool DerivedFromType(XSTypeDefinition ancestor, short derivationMethod)
        {
            // ancestor is null, retur false
            if (ancestor == null)
                return false;
            // ancestor is anyType, return true
            if (SchemaGrammar.IsAnyType(ancestor))
                return true;
            // recursively get base, and compare it with ancestor
            XSTypeDefinition type = this;
            while (type != ancestor &&                     // compare with ancestor
                   type != SchemaGrammar.fAnySimpleType &&  // reached anySimpleType
                   !SchemaGrammar.IsAnyType(type)) {        // reached anyType
                type = type.BaseType;
            }

            return type == ancestor;
        }

        public virtual bool DerivedFrom(string ancestorNS, string ancestorName, short derivationMethod)
        {
            // ancestor is null, retur false
            if (ancestorName == null)
                return false;
            // ancestor is anyType, return true
            if (ancestorNS != null &&
                ancestorNS.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal) &&
                ancestorName.Equals(SchemaSymbols.ATTVAL_ANYTYPE, StringComparison.Ordinal)) {
                return true;
            }

            // recursively get base, and compare it with ancestor
            XSTypeDefinition type = this;
            while (!(ancestorName.Equals(type.Name, StringComparison.Ordinal) &&
                     ((ancestorNS == null && type.Namespace == null) ||
                      (ancestorNS != null && ancestorNS.Equals(type.Namespace, StringComparison.Ordinal)))) &&   // compare with ancestor
                   type != SchemaGrammar.fAnySimpleType &&  // reached anySimpleType
                   !SchemaGrammar.IsAnyType(type)) {        // reached anyType
                type = (XSTypeDefinition)type.BaseType;
            }

            return type != SchemaGrammar.fAnySimpleType && !SchemaGrammar.IsAnyType(type);
        }

        /// <summary>
        /// Checks if a type is derived from another given the the name, namespace
        /// and derivation method. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">The derivation method</param>
        /// <returns>
        /// boolean True if the ancestor type is derived from the reference
        ///         type by the specifiied derivation method.
        /// </returns>
        public virtual bool IsDOMDerivedFrom(string ancestorNS, string ancestorName, int derivationMethod)
        {
            // ancestor is null, retur false
            if (ancestorName == null)
                return false;

            // ancestor is anyType, return true
            if (ancestorNS != null
                    && ancestorNS.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal)
                    && ancestorName.Equals(SchemaSymbols.ATTVAL_ANYTYPE, StringComparison.Ordinal)
                    && (derivationMethod == DERIVATION_RESTRICTION
                    && derivationMethod == DERIVATION_EXTENSION)) {
                return true;
            }

            // restriction
            if ((derivationMethod & DERIVATION_RESTRICTION) != 0) {
                if (IsDerivedByRestriction(ancestorNS, ancestorName,
                        derivationMethod, this)) {
                    return true;
                }
            }

            // extension
            if ((derivationMethod & DERIVATION_EXTENSION) != 0) {
                if (IsDerivedByExtension(ancestorNS, ancestorName,
                        derivationMethod, this)) {
                    return true;
                }
            }

            // list or union
            if ((((derivationMethod & DERIVATION_LIST) != 0) || ((derivationMethod & DERIVATION_UNION) != 0))
                    && ((derivationMethod & DERIVATION_RESTRICTION) == 0)
                    && ((derivationMethod & DERIVATION_EXTENSION) == 0)) {

                if (ancestorNS.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal)
                        && ancestorName.Equals(SchemaSymbols.ATTVAL_ANYTYPE, StringComparison.Ordinal)) {
                    ancestorName = SchemaSymbols.ATTVAL_ANYSIMPLETYPE;
                }

                if(!(fName.Equals(SchemaSymbols.ATTVAL_ANYTYPE, StringComparison.Ordinal)
                                && fTargetNamespace.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal))){
                    if (fBaseType != null && fBaseType is XSSimpleTypeDecl) {

                        return ((XSSimpleTypeDecl) fBaseType).IsDOMDerivedFrom(ancestorNS,
                                ancestorName, derivationMethod);
                    } else if (fBaseType != null
                            && fBaseType is XSComplexTypeDecl) {
                        return ((XSComplexTypeDecl) fBaseType).IsDOMDerivedFrom(
                                ancestorNS, ancestorName, derivationMethod);
                    }
                }
            }

            // If the value of the parameter is 0 i.e. no bit (corresponding to
            // restriction, list, extension or union) is set to 1 for the
            // derivationMethod parameter.
            if (((derivationMethod  & DERIVATION_EXTENSION) == 0)
                    && (((derivationMethod & DERIVATION_RESTRICTION) == 0)
                            && ((derivationMethod & DERIVATION_LIST) == 0)
                            && ((derivationMethod & DERIVATION_UNION) == 0))) {
                return IsDerivedByAny(ancestorNS, ancestorName, derivationMethod, this);
            }

            return false;
        }

        /// <summary>
        /// Checks if a type is derived from another by any combination of
        /// restriction, list ir union. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">A short indication the method of derivation</param>
        /// <param name="type">The reference type definition</param>
        /// <returns>
        /// boolean True if the type is derived by any method for the
        ///         reference type
        /// </returns>
        private bool IsDerivedByAny(string ancestorNS, string ancestorName, int derivationMethod, XSTypeDefinition type)
        {
            XSTypeDefinition oldType = null;
            bool derivedFrom = false;
            while (type != null && type != oldType) {

                // If the ancestor type is reached or is the same as this type.
                if ((ancestorName.Equals(type.Name, StringComparison.Ordinal))
                        && ((ancestorNS == null && type.Namespace == null)
                            || (ancestorNS != null && ancestorNS.Equals(type.Namespace, StringComparison.Ordinal)))) {
                    derivedFrom = true;
                    break;
                }

                // Check if this type is derived from the base by restriction or
                // extension
                if (IsDerivedByRestriction(ancestorNS, ancestorName,
                        derivationMethod, type)) {
                    return true;
                } else if (!IsDerivedByExtension(ancestorNS, ancestorName,
                        derivationMethod, type)) {
                    return true;
                }
                oldType = type;
                type = type.BaseType;
            }

            return derivedFrom;
        }

        /// <summary>
        /// Checks if a type is derived from another by restriction. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">A short indication the method of derivation *</param>
        /// <param name="type">The reference type definition</param>
        /// <returns>
        /// boolean True if the type is derived by restriction for the
        ///         reference type
        /// </returns>
        private bool IsDerivedByRestriction(string ancestorNS, string ancestorName, int derivationMethod, XSTypeDefinition type)
        {

            XSTypeDefinition oldType = null;
            while (type != null && type != oldType) {

                // ancestor is anySimpleType, return false
                if (ancestorNS != null
                        && ancestorNS.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal)
                        && ancestorName.Equals(SchemaSymbols.ATTVAL_ANYSIMPLETYPE, StringComparison.Ordinal)) {
                    return false;
                }

                // if the name and namespace of this type is the same as the
                // ancestor return true
                if ((ancestorName.Equals(type.Name, StringComparison.Ordinal))
                        && (ancestorNS != null && ancestorNS.Equals(type.Namespace, StringComparison.Ordinal))
                                || ((type.Namespace == null && ancestorNS == null))) {

                    return true;
                }

                // If the base type is a complexType with simpleContent
                if (type is XSSimpleTypeDecl) {
                    if (ancestorNS.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal)
                            && ancestorName.Equals(SchemaSymbols.ATTVAL_ANYTYPE, StringComparison.Ordinal)) {
                        ancestorName = SchemaSymbols.ATTVAL_ANYSIMPLETYPE;
                    }
                    return ((XSSimpleTypeDecl) type).IsDOMDerivedFrom(ancestorNS,
                            ancestorName, derivationMethod);
                } else {
                    // If the base type is a complex type
                    // Every derivation step till the base type should be
                    // restriction. If not return false
                    if (((XSComplexTypeDecl) type).DerivationMethod != XSConstants.DERIVATION_RESTRICTION) {
                        return false;
                    }
                }
                oldType = type;
                type = type.BaseType;

            }

            return false;
        }

        /// <summary>
        /// Checks if a type is derived from another by extension. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">A short indication the method of derivation</param>
        /// <param name="type">The reference type definition</param>
        /// <returns>
        /// boolean True if the type is derived by extension for the
        ///         reference type
        /// </returns>
        private bool IsDerivedByExtension(string ancestorNS, string ancestorName, int derivationMethod, XSTypeDefinition type)
        {

            bool extension = false;
            XSTypeDefinition oldType = null;
            while (type != null && type != oldType) {
                // If ancestor is anySimpleType return false.
                if (ancestorNS != null
                        && ancestorNS.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal)
                        && ancestorName.Equals(SchemaSymbols.ATTVAL_ANYSIMPLETYPE, StringComparison.Ordinal)
                        && SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(type.Namespace, StringComparison.Ordinal)
                                && SchemaSymbols.ATTVAL_ANYTYPE.Equals(type.Name, StringComparison.Ordinal)) {
                    break;
                }

                if ((ancestorName.Equals(type.Name, StringComparison.Ordinal))
                        && ((ancestorNS == null && type.Namespace == null)
                            || (ancestorNS != null && ancestorNS.Equals(type.Namespace, StringComparison.Ordinal)))) {
                    // returns true if atleast one derivation step was extension
                    return extension;
                }

                // If the base type is a complexType with simpleContent
                if (type is XSSimpleTypeDecl) {
                    if (ancestorNS.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal)
                            && ancestorName.Equals(SchemaSymbols.ATTVAL_ANYTYPE, StringComparison.Ordinal)) {
                        ancestorName = SchemaSymbols.ATTVAL_ANYSIMPLETYPE;
                    }

                    // derivationMethod extension will always return false for a
                    // simpleType,
                    // we treat it like a restriction
                    if ((derivationMethod & DERIVATION_EXTENSION) != 0) {
                        return extension
                        & ((XSSimpleTypeDecl) type).IsDOMDerivedFrom(
                                ancestorNS, ancestorName,
                                (derivationMethod & DERIVATION_RESTRICTION));
                    } else {
                        return extension
                        & ((XSSimpleTypeDecl) type).IsDOMDerivedFrom(
                                ancestorNS, ancestorName, derivationMethod);
                    }

                } else {
                    // If the base type is a complex type
                    // At least one derivation step upto the ancestor type should be
                    // extension.
                    if (((XSComplexTypeDecl) type).DerivationMethod == XSConstants.DERIVATION_EXTENSION) {
                        extension = extension | true;
                    }
                }
                oldType = type;
                type = type.BaseType;
            }

            return false;
        }

        public virtual void Reset()
        {
            fName = null;
            fTargetNamespace = null;
            fBaseType = null;
            fDerivedBy = XSConstants.DERIVATION_RESTRICTION;
            fFinal = XSConstants.DERIVATION_NONE;
            fBlock = XSConstants.DERIVATION_NONE;

            fMiscFlags = 0;

            // reset attribute group
            fAttrGrp.Reset();
            fContentType = CONTENTTYPE_EMPTY;
            fXSSimpleType = null;
            fParticle = null;
            fCMValidator = null;
            fUPACMValidator = null;
            if(fAnnotations != null) {
                // help out the garbage collector
                fAnnotations.ClearXSObjectList();
            }
            fAnnotations = null;
            if (fAssertions != null) {
                fAssertions.Clear();
            }
            fAssertions = null;
            fContext = null;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.TYPE_DEFINITION;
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
                return Anonymous ? null : fName;
            }
            set
            {
                fName = value;
            }
        }

        /// <summary>
        /// A boolean that specifies if the type definition is anonymous.
        /// Convenience attribute. This is a field is not part of
        /// XML Schema component model.
        /// </summary>
        public virtual bool Anonymous
        {
            get
            {
                return((fMiscFlags & CT_IS_ANONYMOUS) != 0);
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

        /// <summary>
        /// {base type definition} Either a simple type definition or a complex
        /// type definition.
        /// </summary>
        public virtual XSTypeDefinition BaseType
        {
            get
            {
                return fBaseType;
            }
            set
            {
                fBaseType = value;
            }
        }

        /// <summary>
        /// {derivation method} Either extension or restriction. The valid constant
        /// value for this <c>XSConstants</c> EXTENSION, RESTRICTION.
        /// </summary>
        /// <returns>the derivation method as a short</returns>
        /// <seealso cref="XSConstants.DERIVATION_EXTENSION"/>
        /// <seealso cref="XSConstants.DERIVATION_RESTRICTION"/>
        public virtual short DerivationMethod
        {
            get
            {
                return fDerivedBy;
            }
            set
            {
                fDerivedBy = value;
            }
        }

        /// <summary>
        /// {final} For complex type definition it is a subset of {extension,
        /// restriction}. For simple type definition it is a subset of
        /// {extension, list, restriction, union}.
        /// </summary>
        /// <param name="derivation">
        /// Extension, restriction, list, union constants
        ///   (defined in <c>XSConstants</c>).
        /// </param>
        /// <returns>True if derivation is in the final set, otherwise false.</returns>
        public virtual bool IsFinal(short derivation)
        {
            return (fFinal & derivation) != 0;
        }

        /// <summary>{final} For complex type definition it is a subset of {extension, restriction}.</summary>
        /// <returns>
        /// A bit flag that represents:
        ///         {extension, restriction) or none for complexTypes;
        ///         {extension, list, restriction, union} or none for simpleTypes;
        /// </returns>
        public virtual short Final
        {
            get
            {
                return fFinal;
            }
        }

        /// <summary>
        /// {abstract} A boolean. Complex types for which {abstract} is true must
        /// not be used as the {type definition} for the validation of element
        /// information items.
        /// </summary>
        public virtual bool Abstract
        {
            get
            {
                return((fMiscFlags & CT_IS_ABSTRACT) != 0);
            }
        }

        /// <summary>{attribute uses} A set of attribute uses.</summary>
        public virtual XSObjectList AttributeUses
        {
            get
            {
                return fAttrGrp.AttributeUses;
            }
        }

        /// <summary>{attribute wildcard} Optional. A wildcard.</summary>
        public virtual XSWildcard AttributeWildcard
        {
            get
            {
                return fAttrGrp.AttributeWildcard;
            }
        }

        /// <summary>
        /// {content type} One of empty, a simple type definition (see
        /// <c>simpleType</c>, or mixed, element-only (see
        /// <c>cmParticle</c>).
        /// </summary>
        public virtual short ContentType
        {
            get
            {
                return fContentType;
            }
        }

        /// <summary>
        /// A simple type definition corresponding to simple content model,
        /// otherwise <c>null</c>
        /// </summary>
        public virtual XSSimpleTypeDefinition SimpleType
        {
            get
            {
                return fXSSimpleType;
            }
        }

        /// <summary>
        /// A particle for mixed or element-only content model, otherwise
        /// <c>null</c>
        /// </summary>
        public virtual XSParticle Particle
        {
            get
            {
                return fParticle;
            }
        }

        /// <summary>{prohibited substitutions} A subset of {extension, restriction}.</summary>
        /// <param name="prohibited">
        /// extention or restriction constants (defined in
        ///   <c>XSConstants</c>).
        /// </param>
        /// <returns>
        /// True if prohibited is a prohibited substitution, otherwise
        ///   false.
        /// </returns>
        public virtual bool IsProhibitedSubstitution(short prohibited)
        {
            return (fBlock & prohibited) != 0;
        }

        /// <summary>{prohibited substitutions}</summary>
        /// <returns>A bit flag corresponding to prohibited substitutions</returns>
        public virtual short ProhibitedSubstitutions
        {
            get
            {
                return fBlock;
            }
        }

        /// <summary>Optional. Annotation.</summary>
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

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSComplexTypeDefinition#getAttributeUse(java.lang.String, java.lang.String)
        */
        public virtual XSAttributeUse GetAttributeUse(string @namespace, string name)
        {
            return fAttrGrp.GetAttributeUse(@namespace, name);
        }

        public virtual string TypeNamespace
        {
            get
            {
                return Namespace;
            }
        }

        public virtual bool IsDerivedFrom(string typeNamespaceArg, string typeNameArg, int derivationMethod)
        {
            return IsDOMDerivedFrom(typeNamespaceArg, typeNameArg, derivationMethod);
        }

        public virtual XSOpenContent OpenContent
        {
            get
            {
                return fOpenContent;
            }
        }

        public virtual XSObjectList Assertions
        {
            get
            {
                return (fAssertions != null) ? fAssertions : XSObjectListImpl.EMPTY_LIST;
            }
        }

        public virtual XSObject Context
        {
            get
            {
                return fContext;
            }
            set
            {
                fContext = value;
            }
        }
    }
}
