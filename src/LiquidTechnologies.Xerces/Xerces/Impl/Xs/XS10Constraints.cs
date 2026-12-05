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
// (org/apache/xerces/impl/xs/XS10Constraints.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>XML Schema 1.0 constraints</summary>
    internal class XS10Constraints : XSConstraints
    {
        public XS10Constraints(short schemaVersion) : base(SchemaGrammar.GetXSAnyType(schemaVersion), schemaVersion)
        {
        }

        public override bool OverlapUPA(XSElementDecl element, XSWildcardDecl wildcard, SubstitutionGroupHandler sgHandler)
        {
            // if the wildcard allows the element
            if (wildcard.AllowNamespace(element.fTargetNamespace))
                return true;

            // or if the wildcard allows any element in the substitution group
            XSElementDecl[] subGroup = sgHandler.GetSubstitutionGroup(element, fSchemaVersion);
            for (int i = subGroup.Length-1; i >= 0; i--) {
                if (wildcard.AllowNamespace(subGroup[i].fTargetNamespace))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Schema Component Constraint: Wildcard Subset
        ///
        ///  wildcard.isSubsetOf(superWildcard)
        /// </summary>
        public override bool IsSubsetOf(XSWildcardDecl wildcard, XSWildcardDecl superWildcard)
        {
            // if the super is null (not expressible), return false
            if (superWildcard == null) {
                return false;
            }

            // For a namespace constraint (call it sub) to be an intensional subset of another
            // namespace constraint (call it super) one of the following must be true:

            // 1 super must be any.
            if (superWildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) {
                return true;
            }

            // 2 All of the following must be true:
            //   2.1 sub must be a pair of not and a namespace name or absent.
            //   2.2 super must be a pair of not and the same value.
            //   * we can't just compare whether the namespace are the same value
            //     since we store other as not(list)
            if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                if (superWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT &&
                    wildcard.fNamespaceList[0] == superWildcard.fNamespaceList[0]) {
                    return true;
                }
            }

            // 3 All of the following must be true:
            //   3.1 sub must be a set whose members are either namespace names or absent.
            //   3.2 One of the following must be true:
            //       3.2.1 super must be the same set or a superset thereof.
            //       -3.2.2 super must be a pair of not and a namespace name or absent and
            //              that value must not be in sub's set.
            //       +3.2.2 super must be a pair of not and a namespace name or absent and
            //              either that value or absent must not be in sub's set.
            //       * since we store ##other as not(list), we acturally need to make sure
            //         that none of the namespaces in super.list is in sub.list.
            if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) {
                if (superWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST &&
                    Subset2sets(wildcard.fNamespaceList, superWildcard.fNamespaceList)) {
                    return true;
                }

                if (superWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT &&
                    !ElementInSet(superWildcard.fNamespaceList[0], wildcard.fNamespaceList) &&
                    !ElementInSet(XSWildcardDecl.ABSENT, wildcard.fNamespaceList)) {
                    return true;
                }
            }

            // none of the above conditions applied, so return false.
            return false;
        }

        // isSubsetOf
        /// <summary>Schema Component Constraint: Attribute Wildcard Union</summary>
        public override XSWildcardDecl PerformUnionWith(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard, short processContents)
        {
            // if the other wildcard is not expressible, the result is still not expressible
            if (otherWildcard == null)
                return null;

            // For a wildcard's {namespace constraint} value to be the intensional union of two
            // other such values (call them O1 and O2): the appropriate case among the following
            // must be true:

            XSWildcardDecl unionWildcard = new XSWildcardDecl();
            unionWildcard.fProcessContents = processContents;

            // 1 If O1 and O2 are the same value, then that value must be the value.
            if (AreSame(wildcard, otherWildcard)) {
                unionWildcard.fType = wildcard.fType;
                unionWildcard.fNamespaceList = wildcard.fNamespaceList;
            }

            // 2 If either O1 or O2 is any, then any must be the value.
            else if ( (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) || (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) ) {
                unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_ANY;
            }

            // 3 If both O1 and O2 are sets of (namespace names or absent), then the union of
            //   those sets must be the value.
            else if ( (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) ) {
                unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_LIST;
                unionWildcard.fNamespaceList = Union2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList);
            }

            // -4 If the two are negations of different namespace names, then the intersection
            //    is not expressible.
            // +4 If the two are negations of different namespace names or absent, then
            //    a pair of not and absent must be the value.
            // * now we store ##other as not(list), the result should be
            //   not(intersection of two lists).
            else if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT && otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                unionWildcard.fNamespaceList = new string[2];
                unionWildcard.fNamespaceList[0] = XSWildcardDecl.ABSENT;
                unionWildcard.fNamespaceList[1] = XSWildcardDecl.ABSENT;
            }

            // 5 If either O1 or O2 is a pair of not and a namespace name and the other is a set of
            //   (namespace names or absent), then The appropriate case among the following must be true:
            //      -5.1 If the set includes the negated namespace name, then any must be the value.
            //      -5.2 If the set does not include the negated namespace name, then whichever of O1 or O2
            //           is a pair of not and a namespace name must be the value.
            //    +5.1 If the negated value is a namespace name, then The appropriate case
            //         among the following must be true:
            //        +5.1.1 If the set includes both the namespace name and absent, then any
            //               must be the value.
            //        +5.1.2 If the set includes the namespace name but does not include
            //               absent, then a pair of not and absent must be the value.
            //        +5.1.3 If the set does not include the namespace name but includes
            //               absent, then the union is not expressible.
            //        +5.1.4 If the set does not include either the namespace name or absent,
            //               then whichever of O1 or O2 is a pair of not and a namespace name must be
            //               the value.
            //    +5.2 If the negated value is absent, then The appropriate case among the
            //         following must be true:
            //        +5.2.1 If the set includes absent, then any must be the value.
            //        +5.2.2 If the set does not include absent, then whichever of O1 or O2 is
            //               a pair of not and a namespace name must be the value.
            // * when we have not(list), the operation is just not(otherlist-list)
            else if ( ((wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST)) ||
                      ((wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT)) ) {
                string[] local = null;
                string[] list = null;

                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                    local = wildcard.fNamespaceList;
                    list = otherWildcard.fNamespaceList;
                }
                else {
                    local = otherWildcard.fNamespaceList;
                    list = wildcard.fNamespaceList;
                }

                bool foundAbsent = ElementInSet(XSWildcardDecl.ABSENT, list);

                if (local[0] != XSWildcardDecl.ABSENT) {
                    bool foundNS = ElementInSet(local[0], list);
                    if (foundNS && foundAbsent) {
                        unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_ANY;
                    } else if (foundNS && !foundAbsent) {
                        unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                        unionWildcard.fNamespaceList = new string[2];
                        unionWildcard.fNamespaceList[0] = XSWildcardDecl.ABSENT;
                        unionWildcard.fNamespaceList[1] = XSWildcardDecl.ABSENT;
                    } else if (!foundNS && foundAbsent) {
                        return null;
                    } else { // !foundNS && !foundAbsent
                        unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                        unionWildcard.fNamespaceList = local;
                    }
                } else { // other[0] == ABSENT
                    if (foundAbsent) {
                        unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_ANY;
                    } else { // !foundAbsent
                        unionWildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                        unionWildcard.fNamespaceList = local;
                    }
                }
            }

            return unionWildcard;
        }

        // performUnionWith
        /// <summary>Schema Component Constraint: Attribute Wildcard Intersection</summary>
        public override XSWildcardDecl PerformIntersectionWith(XSWildcardDecl wildcard, XSWildcardDecl otherWildcard, short processContents)
        {
            // if the other wildcard is not expressible, the result is still not expressible
            if (otherWildcard == null)
                return null;

            // For a wildcard's {namespace constraint} value to be the intensional intersection of
            // two other such values (call them O1 and O2): the appropriate case among the following
            // must be true:

            XSWildcardDecl intersectWildcard = new XSWildcardDecl();
            intersectWildcard.fProcessContents = processContents;

            // 1 If O1 and O2 are the same value, then that value must be the value.
            if (AreSame(wildcard, otherWildcard)) {
                intersectWildcard.fType = wildcard.fType;
                intersectWildcard.fNamespaceList = wildcard.fNamespaceList;
            }

            // 2 If either O1 or O2 is any, then the other must be the value.
            else if ( (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) || (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY) ) {
                // both cannot be ANY, if we have reached here.
                XSWildcardDecl other = wildcard;

                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_ANY)
                    other = otherWildcard;

                intersectWildcard.fType = other.fType;
                intersectWildcard.fNamespaceList = other.fNamespaceList;
            }

            // -3 If either O1 or O2 is a pair of not and a namespace name and the other is a set of
            //    (namespace names or absent), then that set, minus the negated namespace name if
            //    it was in the set, must be the value.
            // +3 If either O1 or O2 is a pair of not and a namespace name and the other
            //    is a set of (namespace names or absent), then that set, minus the negated
            //    namespace name if it was in the set, then minus absent if it was in the
            //    set, must be the value.
            // * when we have not(list), the operation is just list-otherlist
            else if ( ((wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST)) ||
                      ((wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT)) ) {
                string[] list = null;
                string[] other = null;

                if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                    other = wildcard.fNamespaceList;
                    list = otherWildcard.fNamespaceList;
                }
                else {
                    other = otherWildcard.fNamespaceList;
                    list = wildcard.fNamespaceList;
                }

                int listSize = list.Length;
                string[] intersect = new string[listSize];
                int newSize = 0;
                for (int i = 0; i < listSize; i++) {
                    if (list[i] != other[0] && list[i] != XSWildcardDecl.ABSENT)
                        intersect[newSize++] = list[i];
                }

                intersectWildcard.fType = XSWildcardConstants.NSCONSTRAINT_LIST;
                intersectWildcard.fNamespaceList = new string[newSize];
                Array.Copy(intersect, 0, intersectWildcard.fNamespaceList, 0, newSize);
            }

            // 4 If both O1 and O2 are sets of (namespace names or absent), then the intersection of those
            //   sets must be the value.
            else if ( (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) && (otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_LIST) ) {
                intersectWildcard.fType = XSWildcardConstants.NSCONSTRAINT_LIST;
                intersectWildcard.fNamespaceList = Intersect2sets(wildcard.fNamespaceList, otherWildcard.fNamespaceList);
            }

            // -5 If the two are negations of different namespace names, then the intersection is not expressible.
            // +5 If the two are negations of namespace names or absent, then The
            //    appropriate case among the following must be true:
            //    +5.1 If the two are negations of different namespace names, then the
            //         intersection is not expressible.
            //    +5.2 If one of the two is a pair of not and absent, the other must be
            //         the value.
            // * when we have not(list), the operation is just not(onelist+otherlist)
            else if (wildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT && otherWildcard.fType == XSWildcardConstants.NSCONSTRAINT_NOT) {
                if (wildcard.fNamespaceList[0] != XSWildcardDecl.ABSENT && otherWildcard.fNamespaceList[0] != XSWildcardDecl.ABSENT)
                    return null;

                XSWildcardDecl local = wildcard;
                if (wildcard.fNamespaceList[0] == XSWildcardDecl.ABSENT)
                    local = otherWildcard;

                intersectWildcard.fType = local.fType;
                intersectWildcard.fNamespaceList = local.fNamespaceList;
            }

            return intersectWildcard;
        }

        // performIntersectionWith
        protected internal override void GroupSubsumption(XSParticleDecl dParticle, XSParticleDecl bParticle, XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter, string dName, SimpleLocator locator)
        {
            try {
                ParticleValidRestriction(dParticle, SGHandler, bParticle, SGHandler);
            } catch (XMLSchemaException e) {
                string key = e.Key;
                ReportSchemaError(errorReporter, locator,
                        key,
                        e.Args);
                ReportSchemaError(errorReporter, locator,
                        "src-redefine.6.2.2",
                        new object[]{dName, key});
            }
        }

        protected internal override void TypeSubsumption(XSComplexTypeDecl dType, XSComplexTypeDecl bType, XSGrammarBucket grammarBucket, SubstitutionGroupHandler SGHandler, CMBuilder cmBuilder, XMLErrorReporter errorReporter, SimpleLocator locator)
        {
            try {
                ParticleValidRestriction(dType.fParticle, SGHandler, bType.fParticle, SGHandler);
            } catch (XMLSchemaException e) {
                ReportSchemaError(errorReporter, locator,
                        e.Key,
                        e.Args);
                ReportSchemaError(errorReporter, locator,
                        "derivation-ok-restriction.5.4.2",
                        new object[]{dType.fName});
            }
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

        // Check that a given particle is a valid restriction of a base particle.
        //
        // IHR: 2006/11/17
        // Returns a boolean indicating if there has been expansion of substitution group
        // in the bParticle.
        // With this information the checkRecurseLax function knows when is
        // to keep the order and when to ignore it.
        private bool ParticleValidRestriction(XSParticleDecl dParticle, SubstitutionGroupHandler dSGHandler, XSParticleDecl bParticle, SubstitutionGroupHandler bSGHandler)
        {
            return ParticleValidRestriction(dParticle, dSGHandler, bParticle, bSGHandler, true);
        }

        private bool ParticleValidRestriction(XSParticleDecl dParticle, SubstitutionGroupHandler dSGHandler, XSParticleDecl bParticle, SubstitutionGroupHandler bSGHandler, bool checkWCOccurrence)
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
                    XSElementDecl[] subGroup = dSGHandler.GetSubstitutionGroup(dElement, fSchemaVersion);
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
                    XSElementDecl[] bsubGroup = bSGHandler.GetSubstitutionGroup(bElement, fSchemaVersion);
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

        private void AddElementToParticleVector(IList v, XSElementDecl d)
        {

            XSParticleDecl p = new XSParticleDecl();
            p.fValue = d;
            p.fType = XSParticleDecl.PARTICLE_ELEMENT;
            v.Add(p);
        }

        private XSParticleDecl GetNonUnaryGroup(XSParticleDecl p)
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

        private void CheckNameAndTypeOK(XSElementDecl dElement, int dMin, int dMax, XSElementDecl bElement, int bMin, int bMax)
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

        private void CheckIDConstraintRestriction(XSElementDecl derivedElemDecl, XSElementDecl baseElemDecl)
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
        private bool CheckOccurrenceRange(int min1, int max1, int min2, int max2)
        {

            if ((min1 >= min2) &&
                    ((max2==SchemaSymbols.OCCURRENCE_UNBOUNDED) ||
                            (max1!=SchemaSymbols.OCCURRENCE_UNBOUNDED && max1<=max2)))
                return true;
            else
                return false;
        }

        private void CheckNSCompat(XSElementDecl elem, int min1, int max1, XSWildcardDecl wildcard, int min2, int max2, bool checkWCOccurrence)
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

        private void CheckNSSubset(XSWildcardDecl dWildcard, int min1, int max1, XSWildcardDecl bWildcard, int min2, int max2)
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
            if (!IsSubsetOf(dWildcard, bWildcard)) {
                throw new XMLSchemaException("rcase-NSSubset.1", null);
            }

            if (dWildcard.WeakerProcessContents(bWildcard)) {
                throw new XMLSchemaException("rcase-NSSubset.3",
                        new object[]{dWildcard.ProcessContentsAsString,
                        bWildcard.ProcessContentsAsString});
            }
        }

        private void CheckNSRecurseCheckCardinality(IList children, int min1, int max1, SubstitutionGroupHandler dSGHandler, XSParticleDecl wildcard, int min2, int max2, bool checkWCOccurrence)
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

        private void CheckRecurse(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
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

        private void CheckRecurseUnordered(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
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

        private void CheckRecurseLax(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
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

        private void CheckMapAndSum(IList dChildren, int min1, int max1, SubstitutionGroupHandler dSGHandler, IList bChildren, int min2, int max2, SubstitutionGroupHandler bSGHandler)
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

        protected internal sealed override bool CheckEmptyFacets(XSSimpleType baseType)
        {
            return true;
        }
    }
}
