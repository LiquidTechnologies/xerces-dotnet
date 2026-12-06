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
// (org/apache/xerces/impl/xs/XS11Constraints.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Alternative;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>XML Schema 1.1 constraints</summary>
    internal class XS11Constraints : XSConstraints
    {
        public XS11Constraints() : base(SchemaGrammar.GetXSAnyType(Constants.SCHEMA_VERSION_1_1), Constants.SCHEMA_VERSION_1_1)
        {
        }

        public override bool OverlapUPA(XSElementDecl element, XSWildcardDecl wildcard, SubstitutionGroupHandler sgHandler)
        {
            return false;
        }

        /// <summary>Check that a given particle is a valid restriction of a base particle.</summary>
        protected internal sealed override void CheckElementDeclsConsistent(XSComplexTypeDecl type, XSParticleDecl particle, SymbolHash elemDeclHash, SubstitutionGroupHandler sgHandler, XSGrammarBucket grammarBucket, IList wcList, JavaStack elemDeclStack)
        {

            // check for elements in the tree with the same name and namespace
            if (particle.fType == XSParticleDecl.PARTICLE_WILDCARD) {
                return;
            }

            // clear wildcard decl list and element decl stack
            if (wcList.Count > 0) {
                wcList.Clear();
            }

            if (elemDeclStack.Count > 0) {
                elemDeclStack.Clear();
            }

            // check for open content
            if (type.fOpenContent != null) {
                XSWildcardDecl wc = type.fOpenContent.fWildcard;
                if (wc != null && wc.fProcessContents != XSWildcardConstants.PC_SKIP) {
                    wcList.Add(wc);
                }
            }

            if (particle.fType == XSParticleDecl.PARTICLE_ELEMENT) {
                elemDeclStack.Push((XSElementDecl)(particle.fValue));
            }
            else  {
                PreprocessModelGroupParticle((XSModelGroupImpl)particle.fValue, wcList, elemDeclStack);
            }

            // process element declarations
            while (!elemDeclStack.Empty()) {
                XSElementDecl elem = (XSElementDecl)elemDeclStack.Pop();

                FindElemInTable(type, elem, elemDeclHash);

                if (elem.fScope == XSConstants.SCOPE_GLOBAL) {
                    // Check for substitution groups.
                    XSElementDecl[] subGroup = sgHandler.GetSubstitutionGroup(elem, fSchemaVersion);
                    for (int i = 0; i < subGroup.Length; i++) {
                        FindElemInTable(type, subGroup[i], elemDeclHash);
                    }
                }
                else {
                    CheckExtraEDCRules(type, elem, grammarBucket, wcList);
                }
            }
        }

        public sealed override void FindElemInTable(XSComplexTypeDecl type, XSElementDecl elem, SymbolHash elemDeclHash)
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

            if (XS11TypeHelper.IsTypeTablesComparable(elem.TypeAlternatives, existingElem.TypeAlternatives) && !IsTypeTablesEquivalent(elem, existingElem)) {
                // Type tables are not equivalent
                throw new XMLSchemaException("cos-element-consistent.4.b", new object[] {type.fName, elem.fName});
            }
        }

        protected internal virtual void PreprocessModelGroupParticle(XSModelGroupImpl group, IList wcList, JavaStack elemDeclStack)
        {
            for (int i = group.fParticleCount - 1; i >=0 ; i--) {
                XSParticleDecl particle = group.fParticles[i];
                int pType = particle.fType;
                if (pType == XSParticleDecl.PARTICLE_WILDCARD) {
                    XSWildcardDecl wc = (XSWildcardDecl) particle.fValue;
                    if (wc.fProcessContents != XSWildcardConstants.PC_SKIP) {
                        wcList.Add(wc);
                    }
                }
                else if (pType == XSParticleDecl.PARTICLE_ELEMENT) {
                    elemDeclStack.Push((XSElementDecl)particle.fValue);
                }
                else {
                    PreprocessModelGroupParticle((XSModelGroupImpl)particle.fValue, wcList, elemDeclStack);
                }
            }
        }

        private void CheckExtraEDCRules(XSComplexTypeDecl type, XSElementDecl elem, XSGrammarBucket grammarBucket, IList wcList)
        {

            // If all of the following are true:
            //  1 The {particles} property contains (either directly, indirectly,
            //    or implicitly) one or more element declarations with the same
            //    expanded name Q; call these element declarations EDS.
            //  2 At least one of the following is true
            //    2.1 The {particles} property contains one or more strict or lax
            //        wildcard particles which match Q.
            //    2.2 The Model Group is the {term} of the content model of some
            //        Complex Type Definition CTD and CTD.{content type} has an
            //        {open content} with a strict or lax Wildcard which matches Q.
            //  3 There exists a top-level element declaration G with the expanded
            //    name Q.
            //  then the {type table}s of EDS and the {type table} of G must either
            //  all be absent or else all be present and equivalent.
            for (int i=0; i<wcList.Count; i++) {
                XSWildcardDecl wc = (XSWildcardDecl) wcList[i];
                if (wc.AllowName(elem.fTargetNamespace, elem.fName)) {
                    SchemaGrammar grammar = grammarBucket.GetGrammar(elem.fTargetNamespace);
                    if (grammar != null) {
                        XSElementDecl gElem = grammar.GetGlobalElementDecl(elem.fName);
                        if (gElem != null) {
                            if (gElem != elem && XS11TypeHelper.IsTypeTablesComparable(elem.TypeAlternatives, gElem.TypeAlternatives) && !IsTypeTablesEquivalent(elem, gElem)) {
                                // Type tables are not equivalent
                                throw new XMLSchemaException("cos-element-consistent.4.b", new object[] {type.fName, elem.fName});
                            }
                        }
                    }
                }
            }
        }

        /*
        * Check if two type tables are equivalent.
        */
        public sealed override bool IsTypeTablesEquivalent(XSElementDecl elementDecl1, XSElementDecl elementDecl2)
        {

            bool typeTablesEquivalent = true;

            XSTypeAlternativeImpl[] typeTable1 = elementDecl1.TypeAlternatives;
            XSTypeAlternativeImpl[] typeTable2 = elementDecl2.TypeAlternatives;

            // if two type tables have different length
            if (typeTable1.Length != typeTable2.Length) {
                typeTablesEquivalent = false;
            }

            if (typeTablesEquivalent) {
                for (int typeAltIdx = 0; typeAltIdx < typeTable1.Length; typeAltIdx++) {
                    XSTypeAlternativeImpl typeAlt1 = typeTable1[typeAltIdx];
                    XSTypeAlternativeImpl typeAlt2 = typeTable2[typeAltIdx];
                    if (!IsTypeAlternativesEquivalent(typeAlt1, typeAlt2)) {
                        typeTablesEquivalent = false;
                        break;
                    }
                }
            }

            if (typeTablesEquivalent && !elementDecl1.IsTypeTableOK) {
                typeTablesEquivalent = IsTypeAlternativesEquivalent(elementDecl1.DefaultTypeDefinition, elementDecl2.DefaultTypeDefinition);
            }

            return typeTablesEquivalent;
        }

        // isTypeTablesEquivalent
        
        /*
        * Check if two type alternative components are equivalent.
        */
        private bool IsTypeAlternativesEquivalent(XSTypeAlternativeImpl typeAlt1, XSTypeAlternativeImpl typeAlt2)
        {

            string defNamespace1 = typeAlt1.XPathDefaultNamespace;
            string defNamespace2 = typeAlt2.XPathDefaultNamespace;
            string testStr1 = (typeAlt1.Test == null) ? null : typeAlt1.Test.ToString();
            string testStr2 = (typeAlt2.Test == null) ? null : typeAlt2.Test.ToString();
            XSTypeDefinition typeDefn1 = typeAlt1.TypeDefinition;
            XSTypeDefinition typeDefn2 = typeAlt2.TypeDefinition;
            string baseURI1 = typeAlt1.BaseURI;
            string baseURI2 = typeAlt2.BaseURI;

            // 2 T1.{test}.{default namespace}  and T2.{test}.{default namespace}
            //   either are both absent or have the same value.
            // 3 T1.{test}.{base URI} and T2.{test}.{base URI} either are both
            //   absent or have the same value.
            // 4 T1.{test}.{expression} and T2.{test}.{expression} have the same
            //   value.
            // 5 T1.{type definition} and T2.{type definition} are the same type
            //   definition.
            if (defNamespace1 != defNamespace2 || typeDefn1 != typeDefn2
                    || (testStr1 == null && testStr2 != null)
                    || (testStr1 != null && !testStr1.Equals(testStr2, StringComparison.Ordinal))
                    || (baseURI1 == null && baseURI2 != null)
                    || (baseURI1 != null && !baseURI1.Equals(baseURI2, StringComparison.Ordinal))) {
                return false;
            }

            // 1 T1.{test}.{namespace bindings} and T2.{test}.{namespace bindings}
            //   have the same number of Namespace Bindings, and for each entry in
            //   T1.{test}.{namespace bindings}  there is a corresponding entry in
            //   T2.{test}.{namespace bindings}  with the same {prefix} and
            //   {namespace}.
            NamespaceSupport nsContext1 = typeAlt1.NamespaceContext;
            NamespaceSupport nsContext2 = typeAlt2.NamespaceContext;
            Enumeration prefixes1 =  nsContext1.AllPrefixes;
            Enumeration prefixes2 =  nsContext2.AllPrefixes;

            // REVISIT: optimize (same number + prefix/uri mapping)
            while (prefixes1.HasMoreElements()) {
                if (!prefixes2.HasMoreElements()) {
                    return false;
                }

                string prefix1 = (string) prefixes1.NextElement();
                string prefix2 = (string) prefixes2.NextElement();

                if (nsContext1.GetURI(prefix1) != nsContext2.GetURI(prefix1)
                        || nsContext1.GetURI(prefix2) != nsContext2.GetURI(prefix2)) {
                    return false;
                }
            }

            return !prefixes2.HasMoreElements();
        }

        // isTypeAlternativesEquivalent
        /// <summary>Schema Component Constraint: Wildcard Subset</summary>
        public override bool IsSubsetOf(XSWildcardDecl wildcard, XSWildcardDecl superWildcard)
        {
            // if the super is null (not expressible), return false
            if (superWildcard == null) {
                return false;
            }

            // sub is a wildcard subset of super if and only if one of the following is true
            //  1 super has {variety} = any.
            if (superWildcard.fType != XSWildcardConstants.NSCONSTRAINT_ANY) {

                // sub has a variety of enumeration
                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) {
                    //  2 Both sub and super have {variety} = enumeration, and super's {namespaces} is a superset of sub's {namespaces}.
                    if (superWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) {
                        if (!Subset2sets(wildcard.fNamespaceList, superWildcard.fNamespaceList)) {
                            return false;
                        }
                    }
                    //  3 The {variety} of sub is enumeration, the {variety} of super is not, and the {namespaces} of the two are disjoint.
                    else if (!Disjoint2sets(wildcard.fNamespaceList, superWildcard.fNamespaceList)){
                        return false;
                    }
                }

                // 4 Both sub and super have {variety} = not, and super's {namespaces} is a subset of sub's {namespaces}.
                else if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                    if (superWildcard.fType != XSWildcardConstants.NSCONSTRAINT_NOT || !Subset2sets(superWildcard.fNamespaceList, wildcard.fNamespaceList)) {
                        return false;
                    }
                }
                else {
                    // Sub is any super is not. Not a subset.
                    return false;
                }
            }

            // And all of the following must be true:
            //  1 Each QName member of super.{disallowed names} is not allowed by sub, as defined in Wildcard allows Expanded Name (3.10.4.2).
            //  2 If super.{disallowed names} contains defined, then sub.{disallowed names} also contains defined.
            //  3 If super.{disallowed names} contains sibling, then sub.{disallowed names} also contains sibling.
            if ((superWildcard.fDisallowedDefined && !wildcard.fDisallowedDefined)
                    || (superWildcard.fDisallowedSibling && wildcard.fDisallowedSibling)
                    || (superWildcard.fDisallowedNamesList != null && AllowedNames(wildcard, superWildcard))) {
                return false;
            }

            return true;
        }

        public override XSWildcardDecl PerformUnionWith(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard, short processContents)
        {
            // if the other wildcard is not expressible, the result is still not expressible
            if (otherWildcard == null) {
                return null;
            }

            // The {variety} and {namespaces} of O are consistent with O being the wildcard
            // union of O1 and O2 if and only if one of the following is true
            XSWildcardDecl unionWildcard = new XSWildcardDecl();
            unionWildcard.fProcessContents = processContents;

            // 1 O, O1, and O2 all have the same {variety} and {namespaces}.
            if (AreSame(wildcard, otherWildcard)) {
                unionWildcard.fType = wildcard.fType;
                unionWildcard.fNamespaceList = wildcard.fNamespaceList;
            }
            // 2 Either O1 or O2 has {variety} any, and O has {variety} any.
            else if ( (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) || (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) ) {
                unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_ANY;
            }
            // 3 O, O1, and O2 all have {variety} enumeration, and O's {namespaces} is the union
            //   of O1's {namespaces} and O2's {namespaces}.
            else if ( (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) ) {
                unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_LIST;
                unionWildcard.fNamespaceList = Union2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList);
            }
            // 4 O1 and O2 both have {variety} not, and one of the following is true
            else if ( (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) ) {
                //   4.1 The intersection of the {namespaces} of O1 and O2 is the empty set, and O has {variety} = any.
                string[] nsList = Intersect2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList);
                if (nsList.Length == 0) {
                    unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_ANY;
                }
                //   4.2 O also has {variety} not, and the {namespaces} of O is the non-empty intersection of the {namespaces} of O1 and O2.
                else {
                    unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                    unionWildcard.fNamespaceList = nsList;
                }
            }
            // 5 Either O1 or O2 has {variety} not and {namespaces} S1, and the other has {variety} enumeration and {namespaces} S2, and one of the following is true
            //   5.1 The set difference S1 minus S2 is the empty set, and O has {variety} = any.
            //   5.2 O has {variety} = not and the {namespaces} of O is the non-empty set difference S1 minus S2.
            else {
                string[] nsList = (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT)
                    ? Difference2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList) : Difference2sets(otherWildcard.fNamespaceList, wildcard.fNamespaceList);
                if (nsList.Length == 0) {
                    unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_ANY;
                }
                else {
                    unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                    unionWildcard.fNamespaceList = nsList;
                }
            }

            // The {disallowed names} property of O is consistent with O being the wildcard union of O1 and O2
            // if and only if O's {disallowed names} includes all and only the following:
            // 1 QName members of O1's {disallowed names} that are not allowed by O2, as defined in Wildcard allows Expanded Name (3.10.4.2).
            // 2 QName members of O2's {disallowed names} that are not allowed by O1.
            unionWildcard.fDisallowedNamesList = DisallowedNamesUnion(wildcard, otherWildcard);

            // 3 The keyword defined if it is contained in both O1's and O2's {disallowed names}.;
            unionWildcard.fDisallowedDefined = wildcard.fDisallowedDefined && otherWildcard.fDisallowedDefined;

            return unionWildcard;
        }

        public override XSWildcardDecl PerformIntersectionWith(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard, short processContents)
        {
            // if the other wildcard is not expressible, the result is still not expressible
            if (otherWildcard == null) {
                return null;
            }

            // The {variety} and {namespaces} of O are consistent with O being the wildcard intersection of O1 and O2 if and only if
            XSWildcardDecl intersectWildcard = new XSWildcardDecl();
            intersectWildcard.fProcessContents = processContents;

            // 1 O, O1, and O2 have the same {variety} and {namespaces}.
            if (AreSame(wildcard, otherWildcard)) {
                intersectWildcard.fType = wildcard.fType;
                intersectWildcard.fNamespaceList = wildcard.fNamespaceList;
            }
            // 2 Either O1 or O2 has {variety} = any and O has {variety} and {namespaces} identical to those of the other.
            else if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY || otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) {
                // both cannot be ANY, if we have reached here.
                XSWildcardDecl localWildcard = wildcard;

                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) {
                    localWildcard = otherWildcard;
                }

                intersectWildcard.fType = localWildcard.fType;
                intersectWildcard.fNamespaceList = localWildcard.fNamespaceList;
            }
            // 3 O, O1, and O2 all have {variety} = enumeration, and the {namespaces} of O is the intersection of the {namespaces} of O1 and O2.
            else if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST && otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) {
                intersectWildcard.fType = XSWildcardConstants.NSCONSTRAINT_LIST;
                intersectWildcard.fNamespaceList = Intersect2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList);
            }
            // 4 O, O1, and O2 all have {variety} not, and the {namespaces} of O is the union of the {namespaces} of O1 and O2.
            else if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT && otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                intersectWildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                intersectWildcard.fNamespaceList = Union2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList);
            }
            // 5 Either O1 or O2 has {variety} = not and {namespaces} = S1 and the other has {variety} = enumeration and {namespaces} = S2, and O has {variety} = enumeration and {namespaces} = the set difference S2 minus S1.
            else {
                intersectWildcard.fType = XSWildcardConstants.NSCONSTRAINT_LIST;
                intersectWildcard.fNamespaceList = (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT)
                    ? Difference2sets(otherWildcard.fNamespaceList, wildcard.fNamespaceList) : Difference2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList);
            }

            // The {disallowed names} property of O is consistent with O being the wildcard intersection of O1 and O2
            // if and only if O's {disallowed names} includes all and only the following:
            // 1 QName members of O1's {disallowed names} that are allowed by O2, as defined in Wildcard allows Expanded Name (3.10.4.2).
            // 2 QName members of O2's {disallowed names} that are allowed by O1.
            // 3 The intersection of O1's {disallowed names} and O2's {disallowed names}.
            // 4 The keyword defined if it is a member of either {disallowed names}.
            intersectWildcard.fDisallowedNamesList = DisallowedNamesIntersection(wildcard, otherWildcard);
            intersectWildcard.fDisallowedDefined = wildcard.fDisallowedDefined || otherWildcard.fDisallowedDefined;

            return intersectWildcard;
        }

        // REVISIT: update the method in XSConstraints (remove the check for not(list))
        /// <summary>Wildcard constraints - helper methods</summary>
        internal override bool AreSame(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard)
        {
            if (wildcard.fType == otherWildcard.fType) {
                // ##any, true
                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) {
                    return true;
                }

                // ## list [enumeration] or [not], must have the same length,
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
        private bool AllowedNames(XSWildcardDecl wildcard, XSWildcardDecl superWildcard)
        {
            for (int i = 0; i < superWildcard.fDisallowedNamesList.Length; i++) {
                if (wildcard.AllowQName(superWildcard.fDisallowedNamesList[i])) {
                    return true;
                }
            }
            return false;
        }

        // A namespace name or absent that is allowed by o1, as defined in Wildcard allows Namespace
        // Name (3.10.4.3), but not by o2
        private bool DisallowedNamespaces(XSWildcardDecl o1, XSWildcardDecl o2)
        {
            // o2 has variety of {any} so it allows any namesapce
            if (o2.fType == XSWildcardConstants.NSCONSTRAINT_ANY) {
                return false;
            }

            // o1 allows any namespace, but o2 is restrictive
            if (o1.fType == XSWildcardConstants.NSCONSTRAINT_ANY) {
                return true;
            }

            // o1 allows a list of namespace, so check to see if any of the
            // namespaces in the list is disallowed by o2
            if (o1.fType == XSWildcardConstants.NSCONSTRAINT_LIST) {
                for (int i = 0; i < o1.fNamespaceList.Length; i++) {
                    if (!o2.AllowNamespace(o1.fNamespaceList[i])) {
                        return true;
                    }
                }
                return false;
            }

            // o2 disallows a list of namespaces, so check to see if any
            // of the namespaces in the list is allowed by o1
            if (o2.fType == XSWildcardConstants.NSCONSTRAINT_NOT){
                for (int i=0; i<o2.fNamespaceList.Length; i++) {
                    if (o1.AllowNamespace(o2.fNamespaceList[i])) {
                        return true;
                    }
                }
                return false;
            }

            // o1 is not, and o2 is enumaration, so o2 is more restrictive
            return true;
        }

        // returns the set difference set1 minus set2
        private string[] Difference2sets(string[] set1, string[] set2)
        {
            string[] result = new string[set1.Length];

            // simple implemention,
            int count = 0;
            for (int i=0; i<set1.Length; i++) {
                if (!ElementInSet(set1[i], set2))
                    result[count++] = set1[i];
            }

            string[] result2 = new string[count];
            Array.Copy(result, 0, result2, 0, count);

            return result2;
        }

        private QName[] DisallowedNamesUnion(XSWildcardDecl one, XSWildcardDecl theOther)
        {
            int len1 = (one.fDisallowedNamesList == null) ? 0 : one.fDisallowedNamesList.Length;
            int len2 = (theOther.fDisallowedNamesList == null) ? 0 : theOther.fDisallowedNamesList.Length;
            QName[] result = new QName[len1 + len2];

            // simple implementation
            int count = 0;
            for (int i=0; i<len1; i++) {
                if (!theOther.AllowQName(one.fDisallowedNamesList[i])) {
                    result[count++] = one.fDisallowedNamesList[i];
                }
            }
            for (int i=0; i<len2; i++) {
                if (!one.AllowQName(theOther.fDisallowedNamesList[i])) {
                    result[count++] = theOther.fDisallowedNamesList[i];
                }
            }
            QName[] result2 = new QName[count];
            Array.Copy(result, 0, result2, 0, count);
            return result2;
        }

        // 1 QName members of O1's {disallowed names} that are allowed by O2, as defined in Wildcard allows Expanded Name (3.10.4).
        // 2 QName members of O2's {disallowed names} that are allowed by O1.
        // 3 The intersection of O1's {disallowed names} and O2's {disallowed names}.
        private QName[] DisallowedNamesIntersection(XSWildcardDecl one, XSWildcardDecl theOther)
        {
            int len1 = (one.fDisallowedNamesList == null) ? 0 : one.fDisallowedNamesList.Length;
            int len2 = (theOther.fDisallowedNamesList == null) ? 0 : theOther.fDisallowedNamesList.Length;
            QName[] result = new QName[len1 + len2];

            // simple implementation
            int count = 0;
            for (int i=0; i<len1; i++) {
                QName qname = one.fDisallowedNamesList[i];
                if (theOther.AllowQName(qname)) {
                    result[count++] = qname;
                }
                // intersection of O1.disallowed names and O2.disallowed names
                else if (ElementInSet(qname, theOther.fDisallowedNamesList)) {
                    result[count++] = qname;
                }
            }
            for (int i=0; i<len2; i++) {
                if (one.AllowQName(theOther.fDisallowedNamesList[i])) {
                    result[count++] = theOther.fDisallowedNamesList[i];
                }
            }

            QName[] result2 = new QName[count];
            Array.Copy(result, 0, result2, 0, count);
            return result2;
        }

        private bool ElementInSet(QName ele, QName[] eleSet)
        {
            bool found = false;
            int length = (eleSet == null) ? 0 : eleSet.Length;
            for (int i=0; i<length && !found; i++) {
                if (ele.Equals(eleSet[i])) {
                    found = true;
                }
            }

            return found;
        }

        protected internal override void GroupSubsumption(XSParticleDecl dParticle, XSParticleDecl bParticle, XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter, string dName, SimpleLocator locator)
        {
            // When we get here, particles are not null. Neither are content models.
            XSCMValidator cmd = cmBuilder.GetContentModel(dParticle);
            XSCMValidator cmb = cmBuilder.GetContentModel(bParticle);
            if (!new XS11CMRestriction(cmb, cmd, SGHandler, grammarBucket, cmBuilder, this).Check()) {
                ReportSchemaError(errorReporter, locator,
                        "src-redefine.6.2.2",
                        new object[]{dName, ""});
            }
        }

        protected internal override void TypeSubsumption(XSComplexTypeDecl dType, XSComplexTypeDecl bType, XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter, SimpleLocator locator)
        {
            // When we get here, particles are not null. Neither are content models.
            XSCMValidator cmd = dType.GetContentModel(cmBuilder);
            XSCMValidator cmb = bType.GetContentModel(cmBuilder);
            if (!new XS11CMRestriction(cmb, cmd, SGHandler, grammarBucket, cmBuilder, this).Check()) {
                ReportSchemaError(errorReporter, locator,
                        "derivation-ok-restriction.5.4.2",
                        new object[]{dType.fName});
            }
        }

        protected internal sealed override bool CheckEmptyFacets(XSSimpleType baseType)
        {
            return baseType.MultiValueFacets == XSObjectListImpl.EMPTY_LIST;
        }
    }
}
