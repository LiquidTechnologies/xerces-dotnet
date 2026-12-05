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
// (org/apache/xerces/impl/xs/XSElementDecl.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Alternative;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for an element declaration
    /// schema component is an &lt;element&gt; element information item
    /// </summary>
    public class XSElementDecl : XSElementDeclaration
    {
        // scopes
        public const short SCOPE_ABSENT = 0;

        public const short SCOPE_GLOBAL = 1;

        public const short SCOPE_LOCAL = 2;

        // name of the element
        public string fName = null;

        // target namespace of the element
        public string fTargetNamespace = null;

        // type of the element
        public XSTypeDefinition fType = null;

        public QName fUnresolvedTypeName = null;

        // misc flag of the element: nillable/abstract/fixed
        internal short fMiscFlags = 0;

        public short fScope = XSConstants.SCOPE_ABSENT;

        // enclosing parent, when the scope is local
        internal XSObject fEnclosingParent = null;

        // block set (disallowed substitutions) of the element
        public short fBlock = XSConstants.DERIVATION_NONE;

        // final set (substitution group exclusions) of the element
        public short fFinal = XSConstants.DERIVATION_NONE;

        // optional annotation
        public XSObjectList fAnnotations = null;

        // value constraint value
        public ValidatedInfo fDefault = null;

        // the substitution groups affiliation of the element
        public XSElementDecl[] fSubGroup = null;

        // identity constraints
        internal const int INITIAL_SIZE = 2;

        internal int fIDCPos = 0;

        internal IdentityConstraint[] fIDConstraints = new IdentityConstraint[INITIAL_SIZE];

        internal int fTypeAlternativePos = 0;

        internal XSTypeAlternativeImpl[] fTypeAlternatives = new XSTypeAlternativeImpl[INITIAL_SIZE];

        internal XSTypeAlternativeImpl fDefaultTypeDef = null;

        // The namespace schema information item corresponding to the target namespace
        // of the element declaration, if it is globally declared; or null otherwise.
        private XSNamespaceItem fNamespaceItem = null;

        private const short CONSTRAINT_MASK = 3;

        private const short NILLABLE = 4;

        private const short ABSTRACT = 8;

        public virtual void SetIsNillable()
        {
            fMiscFlags |= NILLABLE;
        }

        public virtual void SetIsAbstract()
        {
            fMiscFlags |= ABSTRACT;
        }

        public virtual void SetIsGlobal()
        {
            fScope = SCOPE_GLOBAL;
        }

        public virtual void SetIsLocal(XSObject enclosingParent)
        {
            fScope = SCOPE_LOCAL;
            fEnclosingParent = enclosingParent;
        }

        public virtual void AddIDConstraint(IdentityConstraint idc)
        {
            if (fIDCPos == fIDConstraints.Length) {
                fIDConstraints = Resize(fIDConstraints, fIDCPos*2);
            }
            fIDConstraints[fIDCPos++] = idc;
        }

        public virtual IdentityConstraint[] IDConstraints
        {
            get
            {
                if (fIDCPos == 0) {
                    return null;
                }
                if (fIDCPos < fIDConstraints.Length) {
                    fIDConstraints = Resize(fIDConstraints, fIDCPos);
                }
                return fIDConstraints;
            }
        }

        internal static IdentityConstraint[] Resize(IdentityConstraint[] oldArray, int newSize)
        {
            IdentityConstraint[] newArray = new IdentityConstraint[newSize];
            Array.Copy(oldArray, 0, newArray, 0, Math.Min(oldArray.Length, newSize));
            return newArray;
        }

        /// <summary>
        /// Checks whether there is a possibility that the type table
        /// is complete. (ie the last alternative element in the table
        /// has no test attribute)
        /// </summary>
        public virtual bool IsTypeTableOK
        {
            get
            {
                if (fTypeAlternativePos > 1) {
                    for (int i=0; i<fTypeAlternativePos-1; i++) {
                        if (fTypeAlternatives[i].Test == null) {
                            return false;
                        }
                    }
                }
                return true;
            }
        }

        public virtual void AddTypeAlternative(XSTypeAlternativeImpl typeAlternative)
        {
            if (fTypeAlternativePos == fTypeAlternatives.Length) {
                fTypeAlternatives = Resize(fTypeAlternatives, fTypeAlternativePos*2);
            }
            fTypeAlternatives[fTypeAlternativePos++] = typeAlternative;
        }

        public virtual XSTypeAlternativeImpl[] TypeAlternatives
        {
            get
            {
                if (fTypeAlternativePos == 0) {
                    return null;
                }
                if (fTypeAlternativePos < fTypeAlternatives.Length) {
                    fTypeAlternatives = Resize(fTypeAlternatives, fTypeAlternativePos);
                }
                return fTypeAlternatives;
            }
        }

        public virtual XSTypeAlternativeImpl DefaultTypeDefinition
        {
            get
            {
                return fDefaultTypeDef;
            }
        }

        public virtual void SetDefaultTypeDefinition()
        {
            if (fTypeAlternativePos == 0) {
                //no type alternatives found on the element decl
                fDefaultTypeDef = null;
            }
            else {
                //now that we have at least one type alternative we can assign a value
                //to the default type definition attribute
                if (fTypeAlternatives[fTypeAlternativePos-1].Test == null) {
                    fDefaultTypeDef = fTypeAlternatives[fTypeAlternativePos-1];
                }
                else {
                    fDefaultTypeDef = new XSTypeAlternativeImpl(fName, fType, XSObjectListImpl.EMPTY_LIST);
                }
            }
        }

        internal static XSTypeAlternativeImpl[] Resize(XSTypeAlternativeImpl[] oldArray, int newSize)
        {
            XSTypeAlternativeImpl[] newArray = new XSTypeAlternativeImpl[newSize];
            Array.Copy(oldArray, 0, newArray, 0, Math.Min(oldArray.Length, newSize));
            return newArray;
        }

        /// <summary>get the string description of this element</summary>
        private string fDescription = null;

        public override string ToString()
        {
            if (fDescription == null) {
                if (fTargetNamespace != null) {
                    StringBuilder buffer = new StringBuilder(
                        fTargetNamespace.Length +
                        ((fName != null) ? fName.Length : 4) + 3);
                    buffer.Append('"');
                    buffer.Append(fTargetNamespace);
                    buffer.Append('"');
                    buffer.Append(':');
                    buffer.Append(fName);
                    fDescription = buffer.ToString();
                }
                else {
                    fDescription = fName;
                }
            }
            return fDescription;
        }

        /// <summary>get the hash code</summary>
        public override int GetHashCode()
        {
            int code = fName.JavaHashCode();
            if (fTargetNamespace != null)
                code = (code<<16)+fTargetNamespace.JavaHashCode();
            return code;
        }

        /// <summary>whether two decls are the same</summary>
        public override bool Equals(object o)
        {
            return o == this;
        }

        /// <summary>Reset current element declaration</summary>
        public virtual void Reset()
        {
            fScope = XSConstants.SCOPE_ABSENT;
            fName = null;
            fTargetNamespace = null;
            fType = null;
            fUnresolvedTypeName = null;
            fMiscFlags = 0;
            fBlock = XSConstants.DERIVATION_NONE;
            fFinal = XSConstants.DERIVATION_NONE;
            fDefault = null;
            fAnnotations = null;
            fSubGroup = null;
            // reset identity constraints
            for (int i=0;i<fIDCPos;i++) {
                fIDConstraints[i] = null;
            }

            fIDCPos = 0;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.ELEMENT_DECLARATION;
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

        /// <summary>Either a simple type definition or a complex type definition.</summary>
        public virtual XSTypeDefinition TypeDefinition
        {
            get
            {
                return fType;
            }
        }

        /// <summary>
        /// Optional. Either global or a complex type definition (
        /// <c>ctDefinition</c>). This property is absent in the case of
        /// declarations within named model groups: their scope will be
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
        /// complex type definition or model group definition identified by the
        /// <c>scope</c> property.
        /// </summary>
        public virtual XSObject Parent
        {
            get
            {
                return fEnclosingParent;
            }
        }

        /// <summary>A value constraint: one of default, fixed.</summary>
        public virtual short ConstraintType
        {
            get
            {
                return (short)(fMiscFlags & CONSTRAINT_MASK);
            }
            set
            {
                // first clear the bits
                fMiscFlags = unchecked((short)(fMiscFlags ^ ((fMiscFlags & CONSTRAINT_MASK))));
                // then set the proper one
                #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                fMiscFlags = unchecked((short)(fMiscFlags | ((value & CONSTRAINT_MASK))));
                #pragma warning restore CS0675
            }
        }

        /// <summary>
        /// A value constraint: The actual value (with respect to the {type
        /// definition})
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

        /// <summary>
        /// If {nillable} is true, then an element may also be valid if it carries
        /// the namespace qualified attribute with [local name] nil from
        /// namespace http://www.w3.org/2001/XMLSchema-instance and value true
        /// (see xsi:nil (2.6.2)) even if it has no text or element content
        /// despite a {content type} which would otherwise require content.
        /// </summary>
        public virtual bool Nillable
        {
            get
            {
                return ((fMiscFlags & NILLABLE) != 0);
            }
        }

        /// <summary>{identity-constraint definitions} A set of constraint definitions.</summary>
        public virtual XSNamedMap IdentityConstraints
        {
            get
            {
                return new XSNamedMapImpl(fIDConstraints, fIDCPos);
            }
        }

        /// <summary>
        /// {substitution group affiliation} Optional. A top-level element
        /// definition.
        /// </summary>
        public virtual XSElementDeclaration SubstitutionGroupAffiliation
        {
            get
            {
                return fSubGroup != null && fSubGroup.Length > 0 ? fSubGroup[0] : null;
            }
        }

        /// <summary>
        /// Convenience method. Check if <c>exclusion</c> is a substitution
        /// group exclusion for this element declaration.
        /// </summary>
        /// <param name="exclusion">
        /// Extension, restriction or none. Represents final
        ///   set for the element.
        /// </param>
        /// <returns>
        /// True if <c>exclusion</c> is a part of the substitution
        ///   group exclusion subset.
        /// </returns>
        public virtual bool IsSubstitutionGroupExclusion(short exclusion)
        {
            return (fFinal & exclusion) != 0;
        }

        /// <summary>
        /// Specifies if this declaration can be nominated as
        /// the {substitution group affiliation} of other
        /// element declarations having the same {type definition}
        /// or types derived therefrom.
        /// </summary>
        /// <returns>A bit flag representing {extension, restriction} or NONE.</returns>
        public virtual short SubstitutionGroupExclusions
        {
            get
            {
                return fFinal;
            }
        }

        /// <summary>
        /// Convenience method. Check if <c>disallowed</c> is a disallowed
        /// substitution for this element declaration.
        /// </summary>
        /// <param name="disallowed">
        /// Substitution, extension, restriction or none.
        ///   Represents a block set for the element.
        /// </param>
        /// <returns>
        /// True if <c>disallowed</c> is a part of the substitution
        ///   group exclusion subset.
        /// </returns>
        public virtual bool IsDisallowedSubstitution(short disallowed)
        {
            return (fBlock & disallowed) != 0;
        }

        /// <summary>The supplied values for {disallowed substitutions}</summary>
        /// <returns>A bit flag representing {substitution, extension, restriction} or NONE.</returns>
        public virtual short DisallowedSubstitutions
        {
            get
            {
                return fBlock;
            }
        }

        /// <summary>{abstract} A boolean.</summary>
        public virtual bool Abstract
        {
            get
            {
                return ((fMiscFlags & ABSTRACT) != 0);
            }
        }

        public virtual void AddAnnotation(XSAnnotation annotation)
        {
            if (fAnnotations == XSObjectListImpl.EMPTY_LIST) {
                fAnnotations = new XSObjectListImpl();
            }
            ((XSObjectListImpl)fAnnotations).AddXSObject(annotation);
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
    }
}
