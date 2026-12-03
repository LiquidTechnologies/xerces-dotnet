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
// (org/apache/xerces/impl/xs/XSConstraints.java, commit d1046958).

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
    public class XSConstraints
    {
        // IHR: Visited on 2006-11-17
        // Added a boolean return value to particleValidRestriction (it was a void function)
        // to help the checkRecurseLax to know when expansion has happened and no order is required
        // (IHR@xbrl.org) (Ignacio@Hernandez-Ros.com)
        internal const int OCCURRENCE_UNKNOWN = SchemaSymbols.OCCURRENCE_UNBOUNDED-1;

        internal static readonly XSSimpleType STRING_TYPE = (XSSimpleType)SchemaGrammar.SG_SchemaNS.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_STRING);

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

        private static readonly Comparator ELEMENT_PARTICLE_COMPARATOR = new ElementParticleComparator();

        /// <summary>PORT: Java anonymous Comparator (namespace, then local name).</summary>
        private sealed class ElementParticleComparator : Comparator
        {
            public int Compare(object o1, object o2) {
                XSParticleDecl pDecl1 = (XSParticleDecl) o1;
                XSParticleDecl pDecl2 = (XSParticleDecl) o2;
                XSElementDecl decl1 = (XSElementDecl) pDecl1.fValue;
                XSElementDecl decl2 = (XSElementDecl) pDecl2.fValue;

                string namespace1 = decl1.Namespace;
                string namespace2 = decl2.Namespace;
                string name1 = decl1.Name;
                string name2 = decl2.Name;

                bool sameNamespace = (namespace1 == namespace2);
                int namespaceComparison = 0;

                if (!sameNamespace) {
                    if (namespace1 != null) {
                        if (namespace2 != null){
                            namespaceComparison = namespace1.CompareToOrdinal(namespace2);
                        }
                        else {
                            namespaceComparison = 1;
                        }
                    }
                    else {
                        namespaceComparison = -1;
                    }
                }
                //This assumes that the names are never null.
                return namespaceComparison != 0 ? namespaceComparison : name1.CompareToOrdinal(name2);
            }

        }

        /// <summary>
        /// check whether derived is valid derived from base, given a subset
        /// of {restriction, extension}.B
        /// </summary>
        public static bool CheckTypeDerivationOk(XSTypeDefinition derived, XSTypeDefinition @base, short block)
        {
            // if derived is anyType, then it's valid only if base is anyType too
            if (derived == SchemaGrammar.fAnyType)
                return derived == @base;
            // if derived is anySimpleType, then it's valid only if the base
            // is ur-type
            if (derived == SchemaGrammar.fAnySimpleType) {
                return (@base == SchemaGrammar.fAnyType ||
                        @base == SchemaGrammar.fAnySimpleType);
            }

            // if derived is simple type
            if (derived.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                // if base is complex type
                if (@base.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    // if base is anyType, change base to anySimpleType,
                    // otherwise, not valid
                    if (@base == SchemaGrammar.fAnyType)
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
        public static bool CheckSimpleDerivationOk(XSSimpleType derived, XSTypeDefinition @base, short block)
        {
            // if derived is anySimpleType, then it's valid only if the base
            // is ur-type
            if (derived == SchemaGrammar.fAnySimpleType) {
                return (@base == SchemaGrammar.fAnyType ||
                        @base == SchemaGrammar.fAnySimpleType);
            }

            // if base is complex type
            if (@base.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                // if base is anyType, change base to anySimpleType,
                // otherwise, not valid
                if (@base == SchemaGrammar.fAnyType)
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
        public static bool CheckComplexDerivationOk(XSComplexTypeDecl derived, XSTypeDefinition @base, short block)
        {
            // if derived is anyType, then it's valid only if base is anyType too
            if (derived == SchemaGrammar.fAnyType)
                return derived == @base;
            return CheckComplexDerivation((XSComplexTypeDecl)derived, @base, block);
        }

        /// <summary>
        /// Note: this will be a private method, and it assumes that derived is not
        ///       anySimpleType, and base is not anyType. Another method will be
        ///       introduced for public use, which will call this method.
        /// </summary>
        private static bool CheckSimpleDerivation(XSSimpleType derived, XSSimpleType @base, short block)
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
                XSObjectList subUnionMemberDV = @base.MemberTypes;
                int subUnionSize = subUnionMemberDV.Length;
                for (int i=0; i<subUnionSize; i++) {
                    @base = (XSSimpleType)subUnionMemberDV.Item(i);
                    if (CheckSimpleDerivation(derived, @base, block))
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Note: this will be a private method, and it assumes that derived is not
        ///       anyType. Another method will be introduced for public use,
        ///       which will call this method.
        /// </summary>
        private static bool CheckComplexDerivation(XSComplexTypeDecl derived, XSTypeDefinition @base, short block)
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
            if (directBase == SchemaGrammar.fAnyType ||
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
                    if (@base == SchemaGrammar.fAnyType)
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
        public static object ElementDefaultValidImmediate(XSTypeDefinition type, string value, ValidationContext context, ValidatedInfo vinfo)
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

        internal static void ReportSchemaError(XMLErrorReporter errorReporter, SimpleLocator loc, string key, object[] args)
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
        public static void FullSchemaChecking(XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter)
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
                        try {
                            ParticleValidRestriction(fakeDerived, SGHandler, fakeBase, SGHandler);
                        } catch (XMLSchemaException e) {
                            string key = e.Key;
                            ReportSchemaError(errorReporter, rgLocators[i/2-1],
                                    key,
                                    e.Args);
                            ReportSchemaError(errorReporter, rgLocators[i/2-1],
                                    "src-redefine.6.2.2",
                                    new object[]{derivedGrp.fName, key});
                        }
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
                                        elemTable, SGHandler);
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
                            types[j].fBaseType != SchemaGrammar.fAnyType &&
                            types[j].fDerivedBy == XSConstants.DERIVATION_RESTRICTION &&
                            (types[j].fBaseType is XSComplexTypeDecl)) {

                        XSParticleDecl derivedParticle=types[j].fParticle;
                        XSParticleDecl baseParticle=
                            ((XSComplexTypeDecl)(types[j].fBaseType)).fParticle;
                        if (derivedParticle==null) {
                            if (baseParticle!=null && !baseParticle.Emptiable()) {
                                ReportSchemaError(errorReporter,ctLocators[j],
                                        "derivation-ok-restriction.5.3.2",
                                        new object[]{types[j].fName, types[j].fBaseType.Name});
                            }
                        }
                        else if (baseParticle!=null) {
                            try {
                                ParticleValidRestriction(types[j].fParticle,
                                        SGHandler,
                                        ((XSComplexTypeDecl)(types[j].fBaseType)).fParticle,
                                        SGHandler);
                            } catch (XMLSchemaException e) {
                                ReportSchemaError(errorReporter, ctLocators[j],
                                        e.Key,
                                        e.Args);
                                ReportSchemaError(errorReporter, ctLocators[j],
                                        "derivation-ok-restriction.5.4.2",
                                        new object[]{types[j].fName});
                            }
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
                            further = cm.CheckUniqueParticleAttribution(SGHandler);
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
        Check that a given particle is a valid restriction of a base particle.
        */
        public static void CheckElementDeclsConsistent(XSComplexTypeDecl type, XSParticleDecl particle, SymbolHash elemDeclHash, SubstitutionGroupHandler sgHandler)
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
                    XSElementDecl[] subGroup = sgHandler.GetSubstitutionGroup(elem);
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

        public static void FindElemInTable(XSComplexTypeDecl type, XSElementDecl elem, SymbolHash elemDeclHash)
        {

            // How can we avoid this concat?  LM.
            string name = elem.fName + "," + elem.fTargetNamespace;

            XSElementDecl existingElem = null;
            if ((existingElem = (XSElementDecl)(elemDeclHash.Get(name))) == null) {
                // just add it in
                elemDeclHash.Put(name, elem);
            }
            else {
                // If this is the same check element, we're O.K.
                if (elem == existingElem)
                    return;

                if (elem.fType != existingElem.fType) {
                    // Types are not the same
                    throw new XMLSchemaException("cos-element-consistent",
                            new object[] {type.fName, elem.fName});

                }
            }
        }

        // Check that a given particle is a valid restriction of a base particle.
        //
        // IHR: 2006/11/17
        // Returns a boolean indicating if there has been expansion of substitution group
        // in the bParticle.
        // With this information the checkRecurseLax function knows when is
        // to keep the order and when to ignore it.
        private static bool ParticleValidRestriction(XSParticleDecl dParticle, SubstitutionGroupHandler dSGHandler, XSParticleDecl bParticle, SubstitutionGroupHandler bSGHandler)
        {
            return ParticleValidRestriction(dParticle, dSGHandler, bParticle, bSGHandler, true);
        }

        private static bool ParticleValidRestriction(XSParticleDecl dParticle, SubstitutionGroupHandler dSGHandler, XSParticleDecl bParticle, SubstitutionGroupHandler bSGHandler, bool checkWCOccurrence)
        {

            ArrayList dChildren = null;
            ArrayList bChildren = null;
            int dMinEffectiveTotalRange=OCCURRENCE_UNKNOWN;
            int dMaxEffectiveTotalRange=OCCURRENCE_UNKNOWN;

            // By default there has been no expansion
            bool bExpansionHappened = false;

            // Check for empty particles.   If either base or derived particle is empty,
            // (and the other isn't) it's an error.
            if (dParticle.IsEmpty && !bParticle.Emptiable()) {
                throw new XMLSchemaException("cos-particle-restrict.a", null);
            }
            else if (!dParticle.IsEmpty && bParticle.IsEmpty) {
                throw new XMLSchemaException("cos-particle-restrict.b", null);
            }

            //
            // Do setup prior to invoking the Particle (Restriction) cases.
            // This involves:
            //   - removing pointless occurrences for groups, and retrieving a vector of
            //     non-pointless children
            //   - turning top-level elements with substitution groups into CHOICE groups.
            //

            short dType = dParticle.fType;
            //
            // Handle pointless groups for the derived particle
            //
            if (dType == XSParticleDecl.PARTICLE_MODELGROUP) {
                dType = ((XSModelGroupImpl)dParticle.fValue).fCompositor;

                // Find a group, starting with this particle, with more than 1 child.   There
                // may be none, and the particle of interest trivially becomes an element or
                // wildcard.
                XSParticleDecl dtmp = GetNonUnaryGroup(dParticle);
                if (dtmp != dParticle) {
                    // Particle has been replaced.   Retrieve new type info.
                    dParticle = dtmp;
                    dType = dParticle.fType;
                    if (dType == XSParticleDecl.PARTICLE_MODELGROUP)
                        dType = ((XSModelGroupImpl)dParticle.fValue).fCompositor;
                }

                // Fill in a vector with the children of the particle, removing any
                // pointless model groups in the process.
                dChildren = RemovePointlessChildren(dParticle);
            }

            int dMinOccurs = dParticle.fMinOccurs;
            int dMaxOccurs = dParticle.fMaxOccurs;

            //
            // For elements which are the heads of substitution groups, treat as CHOICE
            //
            if (dSGHandler != null && dType == XSParticleDecl.PARTICLE_ELEMENT) {
                XSElementDecl dElement = (XSElementDecl)dParticle.fValue;

                if (dElement.fScope == XSConstants.SCOPE_GLOBAL) {
                    // Check for subsitution groups.   Treat any element that has a
                    // subsitution group as a choice.   Fill in the children vector with the
                    // members of the substitution group
                    XSElementDecl[] subGroup = dSGHandler.GetSubstitutionGroup(dElement);
                    if (subGroup.Length >0 ) {
                        // Now, set the type to be CHOICE.  The "group" will have the same
                        // occurrence information as the original particle.
                        dType = XSModelGroupImpl.MODELGROUP_CHOICE;
                        dMinEffectiveTotalRange = dMinOccurs;
                        dMaxEffectiveTotalRange = dMaxOccurs;

                        // Fill in the vector of children
                        dChildren = new ArrayList(subGroup.Length+1);
                        for (int i = 0; i < subGroup.Length; i++) {
                            AddElementToParticleVector(dChildren, subGroup[i]);
                        }
                        AddElementToParticleVector(dChildren, dElement);
                        JavaCollections.Sort(dChildren, ELEMENT_PARTICLE_COMPARATOR);

                        // Set the handler to null, to indicate that we've finished handling
                        // substitution groups for this particle.
                        dSGHandler = null;
                    }
                }
            }

            short bType = bParticle.fType;
            //
            // Handle pointless groups for the base particle
            //
            if (bType == XSParticleDecl.PARTICLE_MODELGROUP) {
                bType = ((XSModelGroupImpl)bParticle.fValue).fCompositor;

                // Find a group, starting with this particle, with more than 1 child.   There
                // may be none, and the particle of interest trivially becomes an element or
                // wildcard.
                XSParticleDecl btmp = GetNonUnaryGroup(bParticle);
                if (btmp != bParticle) {
                    // Particle has been replaced.   Retrieve new type info.
                    bParticle = btmp;
                    bType = bParticle.fType;
                    if (bType == XSParticleDecl.PARTICLE_MODELGROUP)
                        bType = ((XSModelGroupImpl)bParticle.fValue).fCompositor;
                }

                // Fill in a vector with the children of the particle, removing any
                // pointless model groups in the process.
                bChildren = RemovePointlessChildren(bParticle);
            }

            int bMinOccurs = bParticle.fMinOccurs;
            int bMaxOccurs = bParticle.fMaxOccurs;

            if (bSGHandler != null && bType == XSParticleDecl.PARTICLE_ELEMENT) {
                XSElementDecl bElement = (XSElementDecl)bParticle.fValue;

                if (bElement.fScope == XSConstants.SCOPE_GLOBAL) {
                    // Check for subsitution groups.   Treat any element that has a
                    // subsitution group as a choice.   Fill in the children vector with the
                    // members of the substitution group
                    XSElementDecl[] bsubGroup = bSGHandler.GetSubstitutionGroup(bElement);
                    if (bsubGroup.Length >0 ) {
                        // Now, set the type to be CHOICE
                        bType = XSModelGroupImpl.MODELGROUP_CHOICE;

                        bChildren = new ArrayList(bsubGroup.Length+1);
                        for (int i = 0; i < bsubGroup.Length; i++) {
                            AddElementToParticleVector(bChildren, bsubGroup[i]);
                        }
                        AddElementToParticleVector(bChildren, bElement);
                        JavaCollections.Sort(bChildren, ELEMENT_PARTICLE_COMPARATOR);
                        // Set the handler to null, to indicate that we've finished handling
                        // substitution groups for this particle.
                        bSGHandler = null;

                        // if we are here expansion of bParticle happened
                        bExpansionHappened = true;
                    }
                }
            }

            //
            // O.K. - Figure out which particle derivation rule applies and call it
            //
            switch (dType) {
                case XSParticleDecl.PARTICLE_ELEMENT:
                {
                    switch (bType) {

                        // Elt:Elt NameAndTypeOK
                        case XSParticleDecl.PARTICLE_ELEMENT:
                        {
                            CheckNameAndTypeOK((XSElementDecl)dParticle.fValue,dMinOccurs,dMaxOccurs,
                                    (XSElementDecl)bParticle.fValue,bMinOccurs,bMaxOccurs);
                            return bExpansionHappened;
                        }

                        // Elt:Any NSCompat
                        case XSParticleDecl.PARTICLE_WILDCARD:
                        {
                            CheckNSCompat((XSElementDecl)dParticle.fValue,dMinOccurs,dMaxOccurs,
                                    (XSWildcardDecl)bParticle.fValue,bMinOccurs,bMaxOccurs,
                                    checkWCOccurrence);
                            return bExpansionHappened;
                        }

                        // Elt:All RecurseAsIfGroup
                        case XSModelGroupImpl.MODELGROUP_CHOICE:
                        {
                            // Treat the element as if it were in a group of the same type
                            // as the base Particle
                            dChildren = new ArrayList();
                            dChildren.Add(dParticle);

                            CheckRecurseLax(dChildren, 1, 1, dSGHandler,
                                    bChildren, bMinOccurs, bMaxOccurs, bSGHandler);
                            return bExpansionHappened;
                        }
                        case XSModelGroupImpl.MODELGROUP_SEQUENCE:
                        case XSModelGroupImpl.MODELGROUP_ALL:
                        {
                            // Treat the element as if it were in a group of the same type
                            // as the base Particle
                            dChildren = new ArrayList();
                            dChildren.Add(dParticle);

                            CheckRecurse(dChildren, 1, 1, dSGHandler,
                                    bChildren, bMinOccurs, bMaxOccurs, bSGHandler);
                            return bExpansionHappened;
                        }

                        default:
                        {
                            throw new XMLSchemaException("Internal-Error",
                                    new object[]{"in particleValidRestriction"});
                        }
                    }
                }

                case XSParticleDecl.PARTICLE_WILDCARD:
                {
                    switch (bType) {

                        // Any:Any NSSubset
                        case XSParticleDecl.PARTICLE_WILDCARD:
                        {
                            CheckNSSubset((XSWildcardDecl)dParticle.fValue, dMinOccurs, dMaxOccurs,
                                    (XSWildcardDecl)bParticle.fValue, bMinOccurs, bMaxOccurs);
                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_CHOICE:
                        case XSModelGroupImpl.MODELGROUP_SEQUENCE:
                        case XSModelGroupImpl.MODELGROUP_ALL:
                        case XSParticleDecl.PARTICLE_ELEMENT:
                        {
                            throw new XMLSchemaException("cos-particle-restrict.2",
                                    new object[]{"any:choice,sequence,all,elt"});
                        }

                        default:
                        {
                            throw new XMLSchemaException("Internal-Error",
                                    new object[]{"in particleValidRestriction"});
                        }
                    }
                }

                case XSModelGroupImpl.MODELGROUP_ALL:
                {
                    switch (bType) {

                        // All:Any NSRecurseCheckCardinality
                        case XSParticleDecl.PARTICLE_WILDCARD:
                        {
                            if (dMinEffectiveTotalRange == OCCURRENCE_UNKNOWN)
                                dMinEffectiveTotalRange = dParticle.MinEffectiveTotalRange();
                            if (dMaxEffectiveTotalRange == OCCURRENCE_UNKNOWN)
                                dMaxEffectiveTotalRange = dParticle.MaxEffectiveTotalRange();

                            CheckNSRecurseCheckCardinality(dChildren, dMinEffectiveTotalRange,
                                    dMaxEffectiveTotalRange,
                                    dSGHandler,
                                    bParticle,bMinOccurs,bMaxOccurs,
                                    checkWCOccurrence);

                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_ALL:
                        {
                            CheckRecurse(dChildren, dMinOccurs, dMaxOccurs, dSGHandler,
                                    bChildren, bMinOccurs, bMaxOccurs, bSGHandler);
                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_CHOICE:
                        case XSModelGroupImpl.MODELGROUP_SEQUENCE:
                        case XSParticleDecl.PARTICLE_ELEMENT:
                        {
                            throw new XMLSchemaException("cos-particle-restrict.2",
                                    new object[]{"all:choice,sequence,elt"});
                        }

                        default:
                        {
                            throw new XMLSchemaException("Internal-Error",
                                    new object[]{"in particleValidRestriction"});
                        }
                    }
                }

                case XSModelGroupImpl.MODELGROUP_CHOICE:
                {
                    switch (bType) {

                        // Choice:Any NSRecurseCheckCardinality
                        case XSParticleDecl.PARTICLE_WILDCARD:
                        {
                            if (dMinEffectiveTotalRange == OCCURRENCE_UNKNOWN)
                                dMinEffectiveTotalRange = dParticle.MinEffectiveTotalRange();
                            if (dMaxEffectiveTotalRange == OCCURRENCE_UNKNOWN)
                                dMaxEffectiveTotalRange = dParticle.MaxEffectiveTotalRange();

                            CheckNSRecurseCheckCardinality(dChildren, dMinEffectiveTotalRange,
                                    dMaxEffectiveTotalRange,
                                    dSGHandler,
                                    bParticle,bMinOccurs,bMaxOccurs,
                                    checkWCOccurrence);
                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_CHOICE:
                        {
                            CheckRecurseLax(dChildren, dMinOccurs, dMaxOccurs, dSGHandler,
                                    bChildren, bMinOccurs, bMaxOccurs, bSGHandler);
                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_ALL:
                        case XSModelGroupImpl.MODELGROUP_SEQUENCE:
                        case XSParticleDecl.PARTICLE_ELEMENT:
                        {
                            throw new XMLSchemaException("cos-particle-restrict.2",
                                    new object[]{"choice:all,sequence,elt"});
                        }

                        default:
                        {
                            throw new XMLSchemaException("Internal-Error",
                                    new object[]{"in particleValidRestriction"});
                        }
                    }
                }


                case XSModelGroupImpl.MODELGROUP_SEQUENCE:
                {
                    switch (bType) {

                        // Choice:Any NSRecurseCheckCardinality
                        case XSParticleDecl.PARTICLE_WILDCARD:
                        {
                            if (dMinEffectiveTotalRange == OCCURRENCE_UNKNOWN)
                                dMinEffectiveTotalRange = dParticle.MinEffectiveTotalRange();
                            if (dMaxEffectiveTotalRange == OCCURRENCE_UNKNOWN)
                                dMaxEffectiveTotalRange = dParticle.MaxEffectiveTotalRange();

                            CheckNSRecurseCheckCardinality(dChildren, dMinEffectiveTotalRange,
                                    dMaxEffectiveTotalRange,
                                    dSGHandler,
                                    bParticle,bMinOccurs,bMaxOccurs,
                                    checkWCOccurrence);
                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_ALL:
                        {
                            CheckRecurseUnordered(dChildren, dMinOccurs, dMaxOccurs, dSGHandler,
                                    bChildren, bMinOccurs, bMaxOccurs, bSGHandler);
                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_SEQUENCE:
                        {
                            CheckRecurse(dChildren, dMinOccurs, dMaxOccurs, dSGHandler,
                                    bChildren, bMinOccurs, bMaxOccurs, bSGHandler);
                            return bExpansionHappened;
                        }

                        case XSModelGroupImpl.MODELGROUP_CHOICE:
                        {
                            int min1 = dMinOccurs * dChildren.Count;
                            int max1 = (dMaxOccurs == SchemaSymbols.OCCURRENCE_UNBOUNDED)?
                                    dMaxOccurs : dMaxOccurs * dChildren.Count;
                            CheckMapAndSum(dChildren, min1, max1, dSGHandler,
                                    bChildren, bMinOccurs, bMaxOccurs, bSGHandler);
                            return bExpansionHappened;
                        }

                        case XSParticleDecl.PARTICLE_ELEMENT:
                        {
                            throw new XMLSchemaException("cos-particle-restrict.2",
                                    new object[]{"seq:elt"});
                        }

                        default:
                        {
                            throw new XMLSchemaException("Internal-Error",
                                    new object[]{"in particleValidRestriction"});
                        }
                    }
                }

            }

            return bExpansionHappened;
        }

        private static void AddElementToParticleVector(IList v, XSElementDecl d)
        {

            XSParticleDecl p = new XSParticleDecl();
            p.fValue = d;
            p.fType = XSParticleDecl.PARTICLE_ELEMENT;
            v.Add(p);
        }

        private static XSParticleDecl GetNonUnaryGroup(XSParticleDecl p)
        {

            if (p.fType == XSParticleDecl.PARTICLE_ELEMENT ||
                    p.fType == XSParticleDecl.PARTICLE_WILDCARD)
                return p;

            if (p.fMinOccurs==1 && p.fMaxOccurs==1 &&
                    p.fValue!=null && ((XSModelGroupImpl)p.fValue).fParticleCount == 1)
                return GetNonUnaryGroup(((XSModelGroupImpl)p.fValue).fParticles[0]);
            else
                return p;
        }

        private static ArrayList RemovePointlessChildren(XSParticleDecl p)
        {

            if (p.fType == XSParticleDecl.PARTICLE_ELEMENT ||
                    p.fType == XSParticleDecl.PARTICLE_WILDCARD)
                return null;

            ArrayList children = new ArrayList();

            XSModelGroupImpl group = (XSModelGroupImpl)p.fValue;
            for (int i = 0; i < group.fParticleCount; i++)
                GatherChildren(group.fCompositor, group.fParticles[i], children);

            return children;
        }

        private static void GatherChildren(int parentType, XSParticleDecl p, IList children)
        {

            int min = p.fMinOccurs;
            int max = p.fMaxOccurs;
            int type = p.fType;
            if (type == XSParticleDecl.PARTICLE_MODELGROUP)
                type = ((XSModelGroupImpl)p.fValue).fCompositor;

            if (type == XSParticleDecl.PARTICLE_ELEMENT ||
                    type== XSParticleDecl.PARTICLE_WILDCARD) {
                children.Add(p);
                return;
            }

            if (! (min==1 && max==1)) {
                children.Add(p);
            }
            else if (parentType == type) {
                XSModelGroupImpl group = (XSModelGroupImpl)p.fValue;
                for (int i = 0; i < group.fParticleCount; i++)
                    GatherChildren(type, group.fParticles[i], children);
            }
            else if (!p.IsEmpty) {
                children.Add(p);
            }
        }

        private static void CheckNameAndTypeOK(XSElementDecl dElement, int dMin, int dMax, XSElementDecl bElement, int bMin, int bMax)
        {


            //
            // Check that the names are the same
            //
            if (dElement.fName != bElement.fName ||
                    dElement.fTargetNamespace != bElement.fTargetNamespace) {
                throw new XMLSchemaException(
                        "rcase-NameAndTypeOK.1",new object[]{dElement.fName,
                                dElement.fTargetNamespace, bElement.fName, bElement.fTargetNamespace});
            }

            //
            // Check nillable
            //
            if (!bElement.Nillable && dElement.Nillable) {
                throw new XMLSchemaException("rcase-NameAndTypeOK.2",
                        new object[]{dElement.fName});
            }

            //
            // Check occurrence range
            //
            if (!CheckOccurrenceRange(dMin, dMax, bMin, bMax)) {
                throw new XMLSchemaException("rcase-NameAndTypeOK.3",
                        new object[]{
                        dElement.fName,
                        JavaInteger.ToString(dMin),
                        dMax==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(dMax),
                                JavaInteger.ToString(bMin),
                                bMax==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(bMax)});
            }

            //
            // Check for consistent fixed values
            //
            if (bElement.ConstraintType == XSConstants.VC_FIXED) {
                // derived one has to have a fixed value
                if (dElement.ConstraintType != XSConstants.VC_FIXED) {
                    throw new XMLSchemaException("rcase-NameAndTypeOK.4.a",
                            new object[]{dElement.fName, bElement.fDefault.StringValue()});
                }

                // get simple type
                bool isSimple = false;
                if (dElement.fType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE ||
                        ((XSComplexTypeDecl)dElement.fType).fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {
                    isSimple = true;
                }

                // if there is no simple type, then compare based on string
                if (!isSimple && !bElement.fDefault.normalizedValue.Equals(dElement.fDefault.normalizedValue, StringComparison.Ordinal) ||
                        isSimple && !bElement.fDefault.actualValue.Equals(dElement.fDefault.actualValue)) {
                    throw new XMLSchemaException("rcase-NameAndTypeOK.4.b",
                            new object[]{dElement.fName,
                            dElement.fDefault.StringValue(),
                            bElement.fDefault.StringValue()});
                }
            }

            //
            // Check identity constraints
            //
            CheckIDConstraintRestriction(dElement, bElement);

            //
            // Check for disallowed substitutions
            //
            int blockSet1 = dElement.fBlock;
            int blockSet2 = bElement.fBlock;
            if (((blockSet1 & blockSet2)!=blockSet2) ||
                    (blockSet1==XSConstants.DERIVATION_NONE && blockSet2!=XSConstants.DERIVATION_NONE))
                throw new XMLSchemaException("rcase-NameAndTypeOK.6",
                        new object[]{dElement.fName});


            //
            // Check that the derived element's type is derived from the base's.
            //
            if (!CheckTypeDerivationOk(dElement.fType, bElement.fType,
                    (short)(XSConstants.DERIVATION_EXTENSION|XSConstants.DERIVATION_LIST|XSConstants.DERIVATION_UNION))) {
                throw new XMLSchemaException("rcase-NameAndTypeOK.7",
                        new object[]{dElement.fName, dElement.fType.Name, bElement.fType.Name});
            }
        }

        private static void CheckIDConstraintRestriction(XSElementDecl derivedElemDecl, XSElementDecl baseElemDecl)
        {
            // The restriction must refer to the same identity-constraint components.
            for (int i = 0; i < derivedElemDecl.fIDCPos; i++) {
                for (int j = 0; j < baseElemDecl.fIDCPos; j++) {
                    if (derivedElemDecl.fIDConstraints[i] == baseElemDecl.fIDConstraints[j]) {
                        goto derivedConstraints_continue;
                    }
                }
                throw new XMLSchemaException("rcase-NameAndTypeOK.5",
                        new object[]{derivedElemDecl.fName});
                derivedConstraints_continue: ;
            }
        }

        // checkIDConstraintRestriction
        private static bool CheckOccurrenceRange(int min1, int max1, int min2, int max2)
        {

            if ((min1 >= min2) &&
                    ((max2==SchemaSymbols.OCCURRENCE_UNBOUNDED) ||
                            (max1!=SchemaSymbols.OCCURRENCE_UNBOUNDED && max1<=max2)))
                return true;
            else
                return false;
        }

        private static void CheckNSCompat(XSElementDecl elem, int min1, int max1, XSWildcardDecl wildcard, int min2, int max2, bool checkWCOccurrence)
        {

            // check Occurrence ranges
            if (checkWCOccurrence && !CheckOccurrenceRange(min1,max1,min2,max2)) {
                throw new XMLSchemaException("rcase-NSCompat.2",
                        new object[]{
                        elem.fName,
                        JavaInteger.ToString(min1),
                        max1==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max1),
                                JavaInteger.ToString(min2),
                                max2==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max2)});
            }

            // check wildcard allows namespace of element
            if (!wildcard.AllowNamespace(elem.fTargetNamespace))  {
                throw new XMLSchemaException("rcase-NSCompat.1",
                        new object[]{elem.fName,elem.fTargetNamespace});
            }
        }

        private static void CheckNSSubset(XSWildcardDecl dWildcard, int min1, int max1, XSWildcardDecl bWildcard, int min2, int max2)
        {

            // check Occurrence ranges
            if (!CheckOccurrenceRange(min1,max1,min2,max2)) {
                throw new XMLSchemaException("rcase-NSSubset.2", new object[]{
                        JavaInteger.ToString(min1),
                        max1==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max1),
                                JavaInteger.ToString(min2),
                                max2==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max2)});
            }

            // check wildcard subset
            if (!dWildcard.IsSubsetOf(bWildcard)) {
                throw new XMLSchemaException("rcase-NSSubset.1", null);
            }

            if (dWildcard.WeakerProcessContents(bWildcard)) {
                throw new XMLSchemaException("rcase-NSSubset.3",
                        new object[]{dWildcard.ProcessContentsAsString,
                        bWildcard.ProcessContentsAsString});
            }
        }

        private static void CheckNSRecurseCheckCardinality(IList children, int min1, int max1, SubstitutionGroupHandler dSGHandler, XSParticleDecl wildcard, int min2, int max2, bool checkWCOccurrence)
        {


            // check Occurrence ranges
            if (checkWCOccurrence && !CheckOccurrenceRange(min1,max1,min2,max2)) {
                throw new XMLSchemaException("rcase-NSRecurseCheckCardinality.2", new object[]{
                        JavaInteger.ToString(min1),
                        max1==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max1),
                                JavaInteger.ToString(min2),
                                max2==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max2)});
            }

            // Check that each member of the group is a valid restriction of the wildcard
            int count = children.Count;
            try {
                for (int i = 0; i < count; i++) {
                    XSParticleDecl particle1 = (XSParticleDecl)children[i];
                    ParticleValidRestriction(particle1, dSGHandler, wildcard, null, false);

                }
            }
            // REVISIT: should we really just ignore original cause of this error?
            //          how can we report it?
            catch (XMLSchemaException) {
                throw new XMLSchemaException("rcase-NSRecurseCheckCardinality.1", null);
            }
        }

        private static void CheckRecurse(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
        {

            // check Occurrence ranges
            if (!CheckOccurrenceRange(min1,max1,min2,max2)) {
                throw new XMLSchemaException("rcase-Recurse.1", new object[]{
                        JavaInteger.ToString(min1),
                        max1==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max1),
                        JavaInteger.ToString(min2),
                        max2==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max2)});
            }

            int count1= dChildren.Count;
            int count2= bChildren.Count;

            int current = 0;
            for (int i = 0; i<count1; i++) {

                XSParticleDecl particle1 = (XSParticleDecl)dChildren[i];
                for (int j = current; j<count2; j++) {
                    XSParticleDecl particle2 = (XSParticleDecl)bChildren[j];
                    current +=1;
                    try {
                        ParticleValidRestriction(particle1, dSGHandler, particle2, bSGHandler);
                        goto label_continue;
                    }
                    catch (XMLSchemaException) {
                        if (!particle2.Emptiable())
                            throw new XMLSchemaException("rcase-Recurse.2", null);
                    }
                }
                throw new XMLSchemaException("rcase-Recurse.2", null);
                label_continue: ;
            }

            // Now, see if there are some elements in the base we didn't match up
            for (int j=current; j < count2; j++) {
                XSParticleDecl particle2 = (XSParticleDecl)bChildren[j];
                if (!particle2.Emptiable()) {
                    throw new XMLSchemaException("rcase-Recurse.2", null);
                }
            }
        }

        private static void CheckRecurseUnordered(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
        {


            // check Occurrence ranges
            if (!CheckOccurrenceRange(min1,max1,min2,max2)) {
                throw new XMLSchemaException("rcase-RecurseUnordered.1", new object[]{
                        JavaInteger.ToString(min1),
                        max1==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max1),
                        JavaInteger.ToString(min2),
                        max2==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max2)});
            }

            int count1= dChildren.Count;
            int count2 = bChildren.Count;

            bool[] foundIt= new bool[count2];

            for (int i = 0; i<count1; i++) {
                XSParticleDecl particle1 = (XSParticleDecl)dChildren[i];

                for (int j = 0; j<count2; j++) {
                    XSParticleDecl particle2 = (XSParticleDecl)bChildren[j];
                    try {
                        ParticleValidRestriction(particle1, dSGHandler, particle2, bSGHandler);
                        if (foundIt[j])
                            throw new XMLSchemaException("rcase-RecurseUnordered.2", null);
                        else
                            foundIt[j]=true;

                        goto label_continue;
                    }
                    catch (XMLSchemaException) {
                    }
                }
                // didn't find a match.  Detect an error
                throw new XMLSchemaException("rcase-RecurseUnordered.2", null);
                label_continue: ;
            }

            // Now, see if there are some elements in the base we didn't match up
            for (int j=0; j < count2; j++) {
                XSParticleDecl particle2 = (XSParticleDecl)bChildren[j];
                if (!foundIt[j] && !particle2.Emptiable()) {
                    throw new XMLSchemaException("rcase-RecurseUnordered.2", null);
                }
            }
        }

        private static void CheckRecurseLax(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
        {

            // check Occurrence ranges
            if (!CheckOccurrenceRange(min1,max1,min2,max2)) {
                throw new XMLSchemaException("rcase-RecurseLax.1", new object[]{
                        JavaInteger.ToString(min1),
                        max1==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max1),
                                JavaInteger.ToString(min2),
                                max2==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max2)});
            }

            int count1= dChildren.Count;
            int count2 = bChildren.Count;

            int current = 0;
            for (int i = 0; i<count1; i++) {

                XSParticleDecl particle1 = (XSParticleDecl)dChildren[i];
                for (int j = current; j<count2; j++) {
                    XSParticleDecl particle2 = (XSParticleDecl)bChildren[j];
                    current +=1;
                    try {
                        // IHR: go back one element on b list because the next element may match
                        // this as well.
                        if (ParticleValidRestriction(particle1, dSGHandler, particle2, bSGHandler))
                            current--;
                        goto label_continue;
                    }
                    catch (XMLSchemaException) {
                    }
                }
                // didn't find a match.  Detect an error
                throw new XMLSchemaException("rcase-RecurseLax.2", null);

                label_continue: ;
            }
        }

        private static void CheckMapAndSum(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
        {

            // See if the sequence group is a valid restriction of the choice

            // Here is an example of a valid restriction:
            //   <choice minOccurs="2">
            //       <a/>
            //       <b/>
            //       <c/>
            //   </choice>
            //
            //   <sequence>
            //        <b/>
            //        <a/>
            //   </sequence>

            // check Occurrence ranges
            if (!CheckOccurrenceRange(min1,max1,min2,max2)) {
                throw new XMLSchemaException("rcase-MapAndSum.2",
                        new object[]{JavaInteger.ToString(min1),
                        max1==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max1),
                                JavaInteger.ToString(min2),
                                max2==SchemaSymbols.OCCURRENCE_UNBOUNDED?"unbounded":JavaInteger.ToString(max2)});
            }

            int count1 = dChildren.Count;
            int count2 = bChildren.Count;

            for (int i = 0; i<count1; i++) {

                XSParticleDecl particle1 = (XSParticleDecl)dChildren[i];
                for (int j = 0; j<count2; j++) {
                    XSParticleDecl particle2 = (XSParticleDecl)bChildren[j];
                    try {
                        ParticleValidRestriction(particle1, dSGHandler, particle2, bSGHandler);
                        goto label_continue;
                    }
                    catch (XMLSchemaException) {
                    }
                }
                // didn't find a match.  Detect an error
                throw new XMLSchemaException("rcase-MapAndSum.1", null);
                label_continue: ;
            }
        }

        // to check whether two element overlap, as defined in constraint UPA
        public static bool OverlapUPA(XSElementDecl element1, XSElementDecl element2, SubstitutionGroupHandler sgHandler)
        {
            // if the two element have the same name and namespace,
            if (element1.fName == element2.fName &&
                    element1.fTargetNamespace == element2.fTargetNamespace) {
                return true;
            }

            // or if there is an element decl in element1's substitution group,
            // who has the same name/namespace with element2
            XSElementDecl[] subGroup = sgHandler.GetSubstitutionGroup(element1);
            for (int i = subGroup.Length-1; i >= 0; i--) {
                if (subGroup[i].fName == element2.fName &&
                        subGroup[i].fTargetNamespace == element2.fTargetNamespace) {
                    return true;
                }
            }

            // or if there is an element decl in element2's substitution group,
            // who has the same name/namespace with element1
            subGroup = sgHandler.GetSubstitutionGroup(element2);
            for (int i = subGroup.Length-1; i >= 0; i--) {
                if (subGroup[i].fName == element1.fName &&
                        subGroup[i].fTargetNamespace == element1.fTargetNamespace) {
                    return true;
                }
            }

            return false;
        }

        // to check whether an element overlaps with a wildcard,
        // as defined in constraint UPA
        public static bool OverlapUPA(XSElementDecl element, XSWildcardDecl wildcard, SubstitutionGroupHandler sgHandler)
        {
            // if the wildcard allows the element
            if (wildcard.AllowNamespace(element.fTargetNamespace))
                return true;

            // or if the wildcard allows any element in the substitution group
            XSElementDecl[] subGroup = sgHandler.GetSubstitutionGroup(element);
            for (int i = subGroup.Length-1; i >= 0; i--) {
                if (wildcard.AllowNamespace(subGroup[i].fTargetNamespace))
                    return true;
            }

            return false;
        }

        public static bool OverlapUPA(XSWildcardDecl wildcard1, XSWildcardDecl wildcard2)
        {
            // if the intersection of the two wildcard is not empty list
            XSWildcardDecl intersect = wildcard1.PerformIntersectionWith(wildcard2, wildcard1.fProcessContents);
            if (intersect == null ||
                    intersect.fType != XSWildcardConstants.NSCONSTRAINT_LIST ||
                    intersect.fNamespaceList.Length != 0) {
                return true;
            }

            return false;
        }

        // call one of the above methods according to the type of decls
        public static bool OverlapUPA(object decl1, object decl2, SubstitutionGroupHandler sgHandler)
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
    }
}
