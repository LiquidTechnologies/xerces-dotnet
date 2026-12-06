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
// (org/apache/xerces/impl/xs/XSConstraints.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>Constraints shared by traversers and validator</summary>
    public abstract class XSConstraints
    {
        // IHR: Visited on 2006-11-17
        // Added a boolean return value to particleValidRestriction (it was a void function)
        // to help the checkRecurseLax to know when expansion has happened and no order is required
        // (IHR@xbrl.org) (Ignacio@Hernandez-Ros.com)
        internal const int OCCURRENCE_UNKNOWN = SchemaSymbols.OCCURRENCE_UNBOUNDED-1;

        // TODO: using 1.0 xs:string
        internal static readonly XSSimpleType STRING_TYPE = (XSSimpleType)SchemaGrammar.GetS4SGrammar(Constants.SCHEMA_VERSION_1_0).GetGlobalTypeDecl(SchemaSymbols.ATTVAL_STRING);

        private static readonly XSParticleDecl fEmptyParticle = CreateEmptyParticle();

        public static XSParticleDecl GetEmptySequence()
        {
            return fEmptyParticle;
        }

        private static XSParticleDecl CreateEmptyParticle()
        {
            XSModelGroupImpl group = new XSModelGroupImpl();
            group.fCompositor = XSModelGroupImpl.MODELGROUP_SEQUENCE;
            group.fParticleCount = 0;
            group.fParticles = null;
            group.fAnnotations = XSObjectListImpl.EMPTY_LIST;
            XSParticleDecl particle = new XSParticleDecl();
            particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
            particle.fValue = group;
            particle.fAnnotations = XSObjectListImpl.EMPTY_LIST;
            return particle;
        }

        internal static readonly XSConstraints XS_1_0_CONSTRAINTS = new XS10Constraints(Constants.SCHEMA_VERSION_1_0);

        internal static readonly XSConstraints XS_1_0_CONSTRAINTS_EXTENDED = new XS10Constraints(Constants.SCHEMA_VERSION_1_0_EXTENDED);

        internal static readonly XSConstraints XS_1_1_CONSTRAINTS = new XS11Constraints();

        private readonly XSComplexTypeDecl fAnyType;

        protected internal readonly short fSchemaVersion;

        protected internal XSConstraints(XSComplexTypeDecl anyType, short schemaVersion)
        {
            fAnyType = anyType;
            fSchemaVersion = schemaVersion;
        }

        public short SchemaVersion
        {
            get
            {
                return fSchemaVersion;
            }
        }

        public virtual bool IsTypeTablesEquivalent(XSElementDecl elementDecl1, XSElementDecl elementDecl2)
        {
            return true;
        }

        /// <summary>
        /// check whether derived is valid derived from base, given a subset
        /// of {restriction, extension}.B
        /// </summary>
        public virtual bool CheckTypeDerivationOk(XSTypeDefinition derived, XSTypeDefinition @base, short block)
        {
            // if derived is anyType, then it's valid only if base is anyType too
            if (derived == fAnyType)
                return derived == @base;
            // if derived is anySimpleType, then it's valid only if the base
            // is ur-type
            if (derived == SchemaGrammar.fAnySimpleType) {
                return (@base == fAnyType ||
                        @base == SchemaGrammar.fAnySimpleType);
            }

            // if derived is simple type
            if (derived.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                // if base is complex type
                if (@base.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    // if base is anyType, change base to anySimpleType,
                    // otherwise, not valid
                    if (@base == fAnyType)
                        @base = SchemaGrammar.fAnySimpleType;
                    else
                        return false;
                }
                return CheckSimpleDerivation((XSSimpleType)derived,
                        (XSSimpleType)@base, block);
            }
            else {
                return CheckComplexDerivation((XSComplexTypeDecl)derived, @base, block);
            }
        }

        /// <summary>
        /// check whether simple type derived is valid derived from base,
        /// given a subset of {restriction, extension}.
        /// </summary>
        public virtual bool CheckSimpleDerivationOk(XSSimpleType derived, XSTypeDefinition @base, short block)
        {
            // if derived is anySimpleType, then it's valid only if the base
            // is ur-type
            if (derived == SchemaGrammar.fAnySimpleType) {
                return (@base == fAnyType ||
                        @base == SchemaGrammar.fAnySimpleType);
            }

            // if base is complex type
            if (@base.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                // if base is anyType, change base to anySimpleType,
                // otherwise, not valid
                if (@base == fAnyType)
                    @base = SchemaGrammar.fAnySimpleType;
                else
                    return false;
            }
            return CheckSimpleDerivation((XSSimpleType)derived,
                    (XSSimpleType)@base, block);
        }

        /// <summary>
        /// check whether complex type derived is valid derived from base,
        /// given a subset of {restriction, extension}.
        /// </summary>
        public virtual bool CheckComplexDerivationOk(XSComplexTypeDecl derived, XSTypeDefinition @base, short block)
        {
            // if derived is anyType, then it's valid only if base is anyType too
            if (derived == fAnyType)
                return derived == @base;
            return CheckComplexDerivation((XSComplexTypeDecl)derived, @base, block);
        }

        /// <summary>
        /// Note: this will be a private method, and it assumes that derived is not
        ///       anySimpleType, and base is not anyType. Another method will be
        ///       introduced for public use, which will call this method.
        /// </summary>
        private bool CheckSimpleDerivation(XSSimpleType derived, XSSimpleType @base, short block)
        {
            // 1 They are the same type definition.
            if (derived == @base)
                return true;

            // 2 All of the following must be true:
            // 2.1 restriction is not in the subset, or in the {final} of its own {base type definition};
            if ((block & XSConstants.DERIVATION_RESTRICTION) != 0 ||
                    (derived.BaseType.Final & XSConstants.DERIVATION_RESTRICTION) != 0) {
                return false;
            }

            // 2.2 One of the following must be true:
            // 2.2.1 D's base type definition is B.
            XSSimpleType directBase = (XSSimpleType)derived.BaseType;
            if (directBase == @base)
                return true;

            // 2.2.2 D's base type definition is not the simple ur-type definition and is validly derived from B given the subset, as defined by this constraint.
            if (directBase != SchemaGrammar.fAnySimpleType &&
                    CheckSimpleDerivation(directBase, @base, block)) {
                return true;
            }

            // 2.2.3 D's {variety} is list or union and B is the simple ur-type definition.
            if ((derived.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST ||
                    derived.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) &&
                    @base == SchemaGrammar.fAnySimpleType) {
                return true;
            }

            // 2.2.4 B's {variety} is union and D is validly derived from a type definition in B's {member type definitions} given the subset, as defined by this constraint.
            if (@base.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                if (CheckEmptyFacets(@base)) {
                    XSObjectList subUnionMemberDV = @base.MemberTypes;
                    int subUnionSize = subUnionMemberDV.Length;
                    for (int i=0; i<subUnionSize; i++) {
                        @base = (XSSimpleType)subUnionMemberDV.Item(i);
                        if (CheckSimpleDerivation(derived, @base, block)) {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Note: this will be a private method, and it assumes that derived is not
        ///       anyType. Another method will be introduced for public use,
        ///       which will call this method.
        /// </summary>
        private bool CheckComplexDerivation(XSComplexTypeDecl derived, XSTypeDefinition @base, short block)
        {
            // 2.1 B and D must be the same type definition.
            if (derived == @base)
                return true;

            // 1 If B and D are not the same type definition, then the {derivation method} of D must not be in the subset.
            if ((derived.fDerivedBy & block) != 0)
                return false;

            // 2 One of the following must be true:
            XSTypeDefinition directBase = derived.fBaseType;
            // 2.2 B must be D's {base type definition}.
            if (directBase == @base)
                return true;

            // 2.3 All of the following must be true:
            // 2.3.1 D's {base type definition} must not be the ur-type definition.
            if (directBase == fAnyType ||
                    directBase == SchemaGrammar.fAnySimpleType) {
                return false;
            }

            // 2.3.2 The appropriate case among the following must be true:
            // 2.3.2.1 If D's {base type definition} is complex, then it must be validly derived from B given the subset as defined by this constraint.
            if (directBase.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE)
                return CheckComplexDerivation((XSComplexTypeDecl)directBase, @base, block);

            // 2.3.2.2 If D's {base type definition} is simple, then it must be validly derived from B given the subset as defined in Type Derivation OK (Simple) (3.14.6).
            if (directBase.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                // if base is complex type
                if (@base.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    // if base is anyType, change base to anySimpleType,
                    // otherwise, not valid
                    if (@base == fAnyType)
                        @base = SchemaGrammar.fAnySimpleType;
                    else
                        return false;
                }
                return CheckSimpleDerivation((XSSimpleType)directBase,
                        (XSSimpleType)@base, block);
            }

            return false;
        }

        /// <summary>
        /// check whether a value is a valid default for some type
        /// returns the compiled form of the value
        /// The parameter value could be either a String or a ValidatedInfo object
        /// </summary>
        public virtual object ElementDefaultValidImmediate(XSTypeDefinition type, string value, ValidationContext context, ValidatedInfo vinfo)
        {

            XSSimpleType dv = null;

            // e-props-correct
            // For a string to be a valid default with respect to a type definition the appropriate case among the following must be true:
            // 1 If the type definition is a simple type definition, then the string must be valid with respect to that definition as defined by String Valid (3.14.4).
            if (type.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                dv = (XSSimpleType)type;
            }

            // 2 If the type definition is a complex type definition, then all of the following must be true:
            else {
                // 2.1 its {content type} must be a simple type definition or mixed.
                XSComplexTypeDecl ctype = (XSComplexTypeDecl)type;
                // 2.2 The appropriate case among the following must be true:
                // 2.2.1 If the {content type} is a simple type definition, then the string must be valid with respect to that simple type definition as defined by String Valid (3.14.4).
                if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {
                    dv = ctype.fXSSimpleType;
                }
                // 2.2.2 If the {content type} is mixed, then the {content type}'s particle must be emptiable as defined by Particle Emptiable (3.9.6).
                else if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED) {
                    if (!((XSParticleDecl)ctype.Particle).Emptiable())
                        return null;
                }
                else {
                    return null;
                }
            }

            // get the simple type declaration, and validate
            object actualValue = null;
            if (dv == null) {
                // complex type with mixed. to make sure that we store correct
                // information in vinfo and return the correct value, we use
                // "string" type for validation
                dv = STRING_TYPE;
            }
            try {
                // validate the original lexical rep, and set the actual value
                actualValue = dv.Validate(value, context, vinfo);
                // validate the canonical lexical rep
                if (vinfo != null)
                    actualValue = dv.Validate(vinfo.StringValue(), context, vinfo);
            } catch (InvalidDatatypeValueException) {
                return null;
            }

            return actualValue;
        }

        internal virtual void ReportSchemaError(XMLErrorReporter errorReporter, SimpleLocator loc, string key, object[] args)
        {
            if (loc != null) {
                errorReporter.ReportError(loc, XSMessageFormatter.SCHEMA_DOMAIN,
                        key, args, XMLErrorReporter.SEVERITY_ERROR);
            }
            else {
                errorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                        key, args, XMLErrorReporter.SEVERITY_ERROR);
            }
        }

        /// <summary>
        /// used to check the 3 constraints against each complex type
        /// (should be each model group):
        /// Unique Particle Attribution, Particle Derivation (Restriction),
        /// Element Declrations Consistent.
        /// </summary>
        public virtual void FullSchemaChecking(XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter)
        {
            // get all grammars, and put all substitution group information
            // in the substitution group handler
            SchemaGrammar[] grammars = grammarBucket.Grammars;
            for (int i = grammars.Length-1; i >= 0; i--) {
                SGHandler.AddSubstitutionGroup(grammars[i].SubstitutionGroups);
            }

            XSParticleDecl fakeDerived = new XSParticleDecl();
            XSParticleDecl fakeBase = new XSParticleDecl();
            fakeDerived.fType = XSParticleDecl.PARTICLE_MODELGROUP;
            fakeBase.fType = XSParticleDecl.PARTICLE_MODELGROUP;
            // before worrying about complexTypes, let's get
            // groups redefined by restriction out of the way.
            for (int g = grammars.Length-1; g >= 0; g--) {
                XSGroupDecl [] redefinedGroups = grammars[g].RedefinedGroupDecls;
                SimpleLocator [] rgLocators = grammars[g].RGLocators;
                for(int i=0; i<redefinedGroups.Length; ) {
                    XSGroupDecl derivedGrp = redefinedGroups[i++];
                    XSModelGroupImpl derivedMG = derivedGrp.fModelGroup;
                    XSGroupDecl baseGrp = redefinedGroups[i++];
                    XSModelGroupImpl baseMG = baseGrp.fModelGroup;
                    fakeDerived.fValue = derivedMG;
                    fakeBase.fValue = baseMG;
                    if(baseMG == null) {
                        if(derivedMG != null) { // can't be a restriction!
                            ReportSchemaError(errorReporter, rgLocators[i/2-1],
                                    "src-redefine.6.2.2",
                                    new object[]{derivedGrp.fName, "rcase-Recurse.2"});
                        }
                    } else if (derivedMG == null) {
                        if (!fakeBase.Emptiable()) {
                            ReportSchemaError(errorReporter, rgLocators[i/2-1],
                                    "src-redefine.6.2.2",
                                    new object[]{derivedGrp.fName, "rcase-Recurse.2"});
                        }
                    } else {
                        GroupSubsumption(fakeDerived, fakeBase, grammarBucket,
                                SGHandler, cmBuilder, errorReporter, derivedGrp.fName,
                                rgLocators[i/2-1]);
                    }
                }
            }

            // for each complex type, check the 3 constraints.
            // types need to be checked
            XSComplexTypeDecl[] types;
            SimpleLocator [] ctLocators;
            // to hold the errors
            // REVISIT: do we want to report all errors? or just one?
            //XMLSchemaError1D errors = new XMLSchemaError1D();
            // whether need to check this type again;
            // whether only do UPA checking
            bool further, fullChecked;
            // if do all checkings, how many need to be checked again.
            int keepType;
            // i: grammar; j: type; k: error
            // for all grammars
            SymbolHash elemTable = new SymbolHash();
            JavaStack stack = new JavaStack();
            ArrayList wcList = (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) ? new ArrayList() : null;
            for (int i = grammars.Length-1, j; i >= 0; i--) {
                // get whether to skip EDC, and types need to be checked
                keepType = 0;
                fullChecked = grammars[i].fFullChecked;
                types = grammars[i].UncheckedComplexTypeDecls;
                ctLocators = grammars[i].UncheckedCTLocators;
                // for each type
                for (j = 0; j < types.Length; j++) {
                    // if we've already full-checked this grammar, then
                    // skip the EDC constraint
                    if (!fullChecked) {
                        // 1. Element Decl Consistent
                        if (types[j].fParticle!=null) {
                            elemTable.Clear();
                            try {
                                CheckElementDeclsConsistent(types[j], types[j].fParticle,
                                        elemTable, SGHandler, grammarBucket,
                                        wcList, stack);
                            }
                            catch (XMLSchemaException e) {
                                ReportSchemaError(errorReporter, ctLocators[j],
                                        e.Key,
                                        e.Args);
                            }
                        }
                    }

                    // 2. Particle Derivation

                    if (types[j].fBaseType != null &&
                            types[j].fBaseType != fAnyType &&
                            types[j].fDerivedBy == XSConstants.DERIVATION_RESTRICTION &&
                            (types[j].fBaseType is XSComplexTypeDecl)) {

                        XSParticleDecl derivedParticle=types[j].fParticle;
                        XSComplexTypeDecl bType = (XSComplexTypeDecl)(types[j].fBaseType);
                        XSParticleDecl baseParticle= bType.fParticle;
                        // When there is open content, particle is never null.
                        // Open contents are handled in typeSubsumption().
                        if (derivedParticle==null) {
                            if (baseParticle!=null && !baseParticle.Emptiable()) {
                                ReportSchemaError(errorReporter,ctLocators[j],
                                        "derivation-ok-restriction.5.3.2",
                                        new object[]{types[j].fName, types[j].fBaseType.Name});
                            }
                        }
                        else if (baseParticle!=null) {
                            TypeSubsumption(types[j], bType, grammarBucket,
                                    SGHandler, cmBuilder, errorReporter, ctLocators[j]);
                        }
                        else {
                            ReportSchemaError(errorReporter, ctLocators[j],
                                    "derivation-ok-restriction.5.4.2",
                                    new object[]{types[j].fName});
                        }
                    }
                    // 3. UPA
                    // get the content model and check UPA
                    XSCMValidator cm = types[j].GetContentModel(cmBuilder, true);
                    further = false;
                    if (cm != null) {
                        try {
                            further = cm.CheckUniqueParticleAttribution(SGHandler, this);
                        } catch (XMLSchemaException e) {
                            ReportSchemaError(errorReporter, ctLocators[j],
                                    e.Key,
                                    e.Args);
                        }
                    }
                    // now report all errors
                    // REVISIT: do we want to report all errors? or just one?
                    /*for (k = errors.getErrorCodeNum()-1; k >= 0; k--) {
                        reportSchemaError(errorReporter, ctLocators[j],
                                          errors.getErrorCode(k),
                                          errors.getArgs(k));
                    }*/

                    // if we are doing all checkings, and this one needs further
                    // checking, store it in the type array.
                    if (!fullChecked && further)
                        types[keepType++] = types[j];

                    // clear errors for the next type.
                    // REVISIT: do we want to report all errors? or just one?
                    //errors.clear();
                }
                // we've done with the types in this grammar. if we are checking
                // all constraints, need to trim type array to a proper size:
                // only contain those need further checking.
                // and mark this grammar that it only needs UPA checking.
                if (!fullChecked) {
                    grammars[i].SetUncheckedTypeNum(keepType);
                    grammars[i].fFullChecked = true;
                }
            }
        }

        /*
        * Check that a given particle is a valid restriction of a base particle.
        * NOTE: deprecated
        */
        public virtual void CheckElementDeclsConsistent(XSComplexTypeDecl type, XSParticleDecl particle, SymbolHash elemDeclHash, SubstitutionGroupHandler sgHandler)
        {

            // check for elements in the tree with the same name and namespace

            int pType = particle.fType;

            if (pType == XSParticleDecl.PARTICLE_WILDCARD)
                return;

            if (pType == XSParticleDecl.PARTICLE_ELEMENT) {
                XSElementDecl elem = (XSElementDecl)(particle.fValue);
                FindElemInTable(type, elem, elemDeclHash);

                if (elem.fScope == XSConstants.SCOPE_GLOBAL) {
                    // Check for subsitution groups.
                    XSElementDecl[] subGroup = sgHandler.GetSubstitutionGroup(elem, fSchemaVersion);
                    for (int i = 0; i < subGroup.Length; i++) {
                        FindElemInTable(type, subGroup[i], elemDeclHash);
                    }
                }
                return;
            }

            XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
            for (int i = 0; i < group.fParticleCount; i++)
                CheckElementDeclsConsistent(type, group.fParticles[i], elemDeclHash, sgHandler);
        }

        protected internal virtual void CheckElementDeclsConsistent(XSComplexTypeDecl type, XSParticleDecl particle, SymbolHash elemDeclHash, SubstitutionGroupHandler sgHandler, XSGrammarBucket grammarBucket, IList wcList, JavaStack stack)
        {

            // check for elements in the tree with the same name and namespace

            if (stack.Count > 0) {
                stack.Clear();
            }

            for (;;) {
                int pType = particle.fType;

                if (pType == XSParticleDecl.PARTICLE_WILDCARD) {
                    // no op
                }
                else  if (pType == XSParticleDecl.PARTICLE_ELEMENT) {
                    XSElementDecl elem = (XSElementDecl)(particle.fValue);
                    FindElemInTable(type, elem, elemDeclHash);

                    if (elem.fScope == XSConstants.SCOPE_GLOBAL) {
                        // Check for subsitution groups.
                        XSElementDecl[] subGroup = sgHandler.GetSubstitutionGroup(elem, fSchemaVersion);
                        for (int i = 0; i < subGroup.Length; i++) {
                            FindElemInTable(type, subGroup[i], elemDeclHash);
                        }
                    }
                }
                else {
                    XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                    for (int i = group.fParticleCount - 1; i >= 0 ; i--)
                        stack.Push(group.fParticles[i]);
                }

                if (stack.JavaIsEmpty()) {
                    break;
                }
                particle = (XSParticleDecl) stack.Pop();
            }
        }

        public virtual void FindElemInTable(XSComplexTypeDecl type, XSElementDecl elem, SymbolHash elemDeclHash)
        {

            XSElementDecl existingElem = FindExistingElement(elem, elemDeclHash);

            // First time or is same element
            if (existingElem == null || existingElem == elem) {
                return;
            }

            if (elem.fType != existingElem.fType) {
                // Types are not the same
                throw new XMLSchemaException("cos-element-consistent", new object[] {type.fName, elem.fName});
            }
        }

        protected internal virtual XSElementDecl FindExistingElement(XSElementDecl elem, SymbolHash elemDeclHash)
        {
            // How can we avoid this concat?  LM.
            string name = elem.fName + "," + elem.fTargetNamespace;
            XSElementDecl existingElem = (XSElementDecl)(elemDeclHash.Get(name));

            if (existingElem == null) {
                // just add it in
                elemDeclHash.Put(name, elem);
            }

            return existingElem;
        }

        // to check whether two element overlap, as defined in constraint UPA
        protected internal virtual bool OverlapUPA(XSElementDecl element1, XSElementDecl element2, SubstitutionGroupHandler sgHandler)
        {
            // if the two element have the same name and namespace,
            if (element1.fName == element2.fName &&
                    element1.fTargetNamespace == element2.fTargetNamespace) {
                return true;
            }

            // or if there is an element decl in element1's substitution group,
            // who has the same name/namespace with element2
            XSElementDecl[] subGroup1 = sgHandler.GetSubstitutionGroup(element1, fSchemaVersion);
            for (int i = subGroup1.Length-1; i >= 0; i--) {
                if (subGroup1[i].fName == element2.fName &&
                        subGroup1[i].fTargetNamespace == element2.fTargetNamespace) {
                    return true;
                }
            }

            // or if there is an element decl in element2's substitution group,
            // who has the same name/namespace with element1
            XSElementDecl[] subGroup2 = sgHandler.GetSubstitutionGroup(element2, fSchemaVersion);
            for (int i = subGroup2.Length-1; i >= 0; i--) {
                if (subGroup2[i].fName == element1.fName &&
                        subGroup2[i].fTargetNamespace == element1.fTargetNamespace) {
                    return true;
                }
            }

            // or if the 2 substitution groups overlap.
            for (int i = subGroup1.Length-1; i >= 0; i--) {
                for (int j = subGroup2.Length-1; j >= 0; j--) {
                    if (subGroup1[i].fName == subGroup2[j].fName &&
                            subGroup1[i].fTargetNamespace == subGroup2[j].fTargetNamespace) {
                        return true;
                    }
                }
            }

            return false;
        }

        public virtual bool OverlapUPA(XSWildcardDecl wildcard1, XSWildcardDecl wildcard2)
        {
            // if the intersection of the two wildcards is not any and
            // and the {namespaces} of such intersection is not the empty set
            XSWildcardDecl intersect = PerformIntersectionWith(wildcard1, wildcard2, wildcard1.fProcessContents);
            if (intersect == null ||
                    intersect.fType != XSWildcardConstants.NSCONSTRAINT_LIST ||
                    intersect.fNamespaceList.Length != 0) {
                return true;
            }

            return false;
        }

        // call one of the above methods according to the type of decls
        public virtual bool OverlapUPA(object decl1, object decl2, SubstitutionGroupHandler sgHandler)
        {
            if (decl1 is XSElementDecl) {
                if (decl2 is XSElementDecl) {
                    return OverlapUPA((XSElementDecl)decl1,
                            (XSElementDecl)decl2,
                            sgHandler);
                }
                else {
                    return OverlapUPA((XSElementDecl)decl1,
                            (XSWildcardDecl)decl2,
                            sgHandler);
                }
            }
            else {
                if (decl2 is XSElementDecl) {
                    return OverlapUPA((XSElementDecl)decl2,
                            (XSWildcardDecl)decl1,
                            sgHandler);
                }
                else {
                    return OverlapUPA((XSWildcardDecl)decl1,
                            (XSWildcardDecl)decl2);
                }
            }
        }

        /// <summary>Wildcard constraints - helper methods</summary>
        internal virtual bool AreSame(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard)
        {
            if (wildcard.fType == otherWildcard.fType) {
                // ##any, true
                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) {
                    return true;
                }

                // ##other, only check the negated value
                // * when we support not(list), we need to check in the same way
                //   as for NSCONSTRAINT_LIST.
                // not(list) is supported - no need for that check
                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                    return wildcard.fNamespaceList[0] == otherWildcard.fNamespaceList[0];
                }

                // ## list, must have the same length,
                // and each item in one list must appear in the other one
                // (we are assuming that there are no duplicate items in a list)
                if (wildcard.fNamespaceList.Length == otherWildcard.fNamespaceList.Length) {
                    for (int i=0; i<wildcard.fNamespaceList.Length; i++) {
                        if (!ElementInSet(wildcard.fNamespaceList[i], otherWildcard.fNamespaceList)) {
                            return false;
                        }
                    }
                    return true;
                }
            }

            return false;
        }

        // areSame
        internal virtual string[] Intersect2sets(string[] one, string[] theOther)
        {
            string[] result = new string[Math.Min(one.Length,theOther.Length)];

            // simple implemention,
            int count = 0;
            for (int i=0; i<one.Length; i++) {
                if (ElementInSet(one[i], theOther))
                    result[count++] = one[i];
            }

            string[] result2 = new string[count];
            Array.Copy(result, 0, result2, 0, count);

            return result2;
        }

        internal virtual string[] Union2sets(string[] one, string[] theOther)
        {
            string[] result1 = new string[one.Length];

            // simple implemention,
            int count = 0;
            for (int i=0; i<one.Length; i++) {
                if (!ElementInSet(one[i], theOther))
                    result1[count++] = one[i];
            }

            string[] result2 = new string[count+theOther.Length];
            Array.Copy(result1, 0, result2, 0, count);
            Array.Copy(theOther, 0, result2, count, theOther.Length);

            return result2;
        }

        internal virtual bool Subset2sets(string[] subSet, string[] superSet)
        {
            for (int i=0; i<subSet.Length; i++) {
                if (!ElementInSet(subSet[i], superSet))
                    return false;
            }

            return true;
        }

        internal virtual bool ElementInSet(string ele, string[] set)
        {
            bool found = false;
            for (int i=0; i<set.Length && !found; i++) {
                if (ele==set[i])
                    found = true;
            }

            return found;
        }

        internal virtual bool Disjoint2sets(string[] one, string[] theOther)
        {
            for (int i=0; i<one.Length; i++) {
                if (ElementInSet(one[i], theOther))
                    return false;
            }
            return true;
        }

        // End wildcard constraints - helper methods
        
        // Wildcard constraint checking - abstract methods
        public abstract bool IsSubsetOf(XSWildcardDecl wildcard, XSWildcardDecl superWildcard);

        public abstract XSWildcardDecl PerformUnionWith(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard, short processContents);

        public abstract XSWildcardDecl PerformIntersectionWith(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard, short processContents);

        protected internal abstract bool CheckEmptyFacets(XSSimpleType baseType);

        // to check whether an element overlaps with a wildcard,
        // as defined in constraint UPA
        public abstract bool OverlapUPA(XSElementDecl element, XSWildcardDecl wildcard, SubstitutionGroupHandler sgHandler);

        protected internal abstract void GroupSubsumption(XSParticleDecl dParticle, XSParticleDecl bParticle, XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter, string dName, SimpleLocator locator);

        protected internal abstract void TypeSubsumption(XSComplexTypeDecl dType, XSComplexTypeDecl bType, XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter, SimpleLocator locator);
    }
}
