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
// (org/apache/xerces/impl/xs/SubstitutionGroupHandler.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>To store and validate information about substitutionGroup</summary>
    public class SubstitutionGroupHandler
    {
        private static readonly XSElementDecl[] EMPTY_GROUP = new XSElementDecl[0];

        // global element declaration resolver
        private readonly XSElementDeclHelper fXSElementDeclHelper;

        /// <summary>Default constructor</summary>
        public SubstitutionGroupHandler(XSElementDeclHelper elementDeclHelper)
        {
            fXSElementDeclHelper = elementDeclHelper;
        }

        // 3.9.4 Element Sequence Locally Valid (Particle) 2.3.3
        // check whether one element decl matches an element with the given qname
        public virtual XSElementDecl GetMatchingElemDecl(QName element, XSElementDecl exemplar, short schemaVersion)
        {
            // SAX filters can supply equal name strings from outside the symbol table.
            if (object.Equals(exemplar.fName, element.localpart)
                    && object.Equals(exemplar.fTargetNamespace, element.uri)) {
                return exemplar;
            }

            // if the exemplar is not a global element decl, then it's not possible
            // to be substituted by another element.
            if (exemplar.fScope != XSConstants.SCOPE_GLOBAL) {
                return null;
            }

            // if the decl blocks substitution, return false
            if ((exemplar.fBlock & XSConstants.DERIVATION_SUBSTITUTION) != 0) {
                return null;
            }

            // get the decl for the element
            XSElementDecl eDecl = fXSElementDeclHelper.GetGlobalElementDecl(element);
            if (eDecl == null) {
                return null;
            }

            // and check by using substitutionGroup information
            if (SubstitutionGroupOK(eDecl, exemplar, exemplar.fBlock, schemaVersion)) {
                return eDecl;
            }

            return null;
        }

        // 3.3.6 Substitution Group OK (Transitive)
        // check whether element can substitute exemplar
        protected internal virtual bool SubstitutionGroupOK(XSElementDecl element, XSElementDecl exemplar, short blockingConstraint, short schemaVersion)
        {
            // For an element declaration (call it D) to be validly substitutable for another element declaration (call it C) subject to a blocking constraint (a subset of {substitution, extension, restriction}, the value of a {disallowed substitutions}) one of the following must be true:
            // 1. D and C are the same element declaration.
            if (element == exemplar) {
                return true;
            }

            // 2 All of the following must be true:
            // 2.1 The blocking constraint does not contain substitution.
            if ((blockingConstraint & XSConstants.DERIVATION_SUBSTITUTION) != 0) {
                return false;
            }

            // 2.2 There is a chain of {substitution group affiliation}s from D to C, that is, either D's {substitution group affiliation} is C, or D's {substitution group affiliation}'s {substitution group affiliation} is C, or . . .
            XSElementDecl[] subGroup = element.fSubGroup;
            if (subGroup == null || !CheckSubstitutionGroupAffil(subGroup, exemplar)) {
                return false;
            }

            // 2.3 The set of all {derivation method}s involved in the derivation of D's {type definition} from C's {type definition} does not intersect with the union of the blocking constraint, C's {prohibited substitutions} (if C is complex, otherwise the empty set) and the {prohibited substitutions} (respectively the empty set) of any intermediate {type definition}s in the derivation of D's {type definition} from C's {type definition}.
            // prepare the combination of {derivation method} and
            // {disallowed substitution}
            return TypeDerivationOK(element.fType, exemplar.fType, blockingConstraint, schemaVersion);
        }

        // Recursively check if there is a element in substitution group matching exemplar
        private bool CheckSubstitutionGroupAffil(XSElementDecl[] subGroupArray, XSElementDecl examplar)
        {
            for (int i=0; i<subGroupArray.Length; i++) {
                XSElementDecl element = subGroupArray[i];
                if (element == examplar)
                    return true;
                if (element.fSubGroup != null)
                    if (CheckSubstitutionGroupAffil(element.fSubGroup, examplar)) return true;
            }
            return false;
        }

        private bool TypeDerivationOK(XSTypeDefinition derived, XSTypeDefinition @base, short blockingConstraint, short schemaVersion)
        {

            short devMethod = 0, blockConstraint = blockingConstraint;

            // "derived" should be derived from "base"
            // add derivation methods of derived types to devMethod;
            // add block of base types to blockConstraint.
            XSTypeDefinition type = derived;
            while (type != @base && !SchemaGrammar.IsAnyType(type)) {
                if (type.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    devMethod |= ((XSComplexTypeDecl)type).fDerivedBy;
                }
                else {
                    devMethod |= XSConstants.DERIVATION_RESTRICTION;
                }
                type = type.BaseType;
                // type == null means the current type is anySimpleType,
                // whose base type should be anyType
                if (type == null) {
                    type = SchemaGrammar.GetXSAnyType(schemaVersion);
                }
                if (type.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    blockConstraint |= ((XSComplexTypeDecl)type).fBlock;
                }
            }
            if (type != @base) {
                // If the base is a union, check if "derived" is allowed through any of the member types.
                if (@base.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    XSSimpleTypeDefinition st = (XSSimpleTypeDefinition) @base;
                    if (st.Variety ==  XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                        XSObjectList memberTypes = st.MemberTypes;
                        int length = memberTypes.Length;
                        for (int i = 0; i < length; ++i) {
                            if (TypeDerivationOK(derived, (XSTypeDefinition) memberTypes.Item(i), blockingConstraint, schemaVersion)) {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            if ((devMethod & blockConstraint) != 0) {
                return false;
            }
            return true;
        }

        // check whether element is in exemplar's substitution group
        public virtual bool InSubstitutionGroup(XSElementDecl element, XSElementDecl exemplar, short schemaVersion)
        {
            // [Definition:]  Every element declaration (call this HEAD) in the {element declarations} of a schema defines a substitution group, a subset of those {element declarations}, as follows:
            // Define PSG, the potential substitution group for HEAD, as follows:
            // 1 The element declaration itself is in PSG;
            // 2 PSG is closed with respect to {substitution group affiliation}, that is, if any element declaration in the {element declarations} has a {substitution group affiliation} in PSG, then it is also in PSG itself.
            // HEAD's actual substitution group is then the set consisting of each member of PSG such that all of the following must be true:
            // 1 Its {abstract} is false.
            // 2 It is validly substitutable for HEAD subject to an empty blocking constraint, as defined in Substitution Group OK (Transitive) (3.3.6).
            return SubstitutionGroupOK(element, exemplar, exemplar.fBlock, schemaVersion);
        }

        // to store substitution group information
        // the key to the hashtable is an element decl, and the value is
        // - a Vector, which contains all elements that has this element as their
        //   substitution group affilication
        // - an array of OneSubGroup, which contains its substitution group before block.
        internal Hashtable fSubGroupsB = new Hashtable();

        private static readonly OneSubGroup[] EMPTY_VECTOR = new OneSubGroup[0];

        // The real substitution groups (after "block")
        internal Hashtable fSubGroups = new Hashtable();

        /// <summary>clear the internal registry of substitutionGroup information</summary>
        public virtual void Reset()
        {
            fSubGroupsB.Clear();
            fSubGroups.Clear();
        }

        /// <summary>add a list of substitution group information.</summary>
        public virtual void AddSubstitutionGroup(XSElementDecl[] elements)
        {
            XSElementDecl element;
            XSElementDecl[] subHeads;
            ArrayList subGroup;
            // for all elements with substitution group affiliation
            for (int i = elements.Length-1; i >= 0; i--) {
                element = elements[i];
                subHeads = element.fSubGroup;

                // check whether this an entry for this element
                for (int j=0; j<subHeads.Length; j++) {
                    XSElementDecl subHead = subHeads[j];
                    subGroup = (ArrayList)fSubGroupsB[subHead];
                    if (subGroup == null) {
                        // if not, create a new one
                        subGroup = new ArrayList();
                        fSubGroupsB[subHead] = subGroup;
                    }
                    // add to the vector
                    subGroup.Add(element);
                }
            }
        }

        /// <summary>
        /// get all elements that can substitute the given element,
        /// according to the spec, we shouldn't consider the {block} constraints.
        ///
        /// from the spec, substitution group of a given element decl also contains
        /// the element itself. but the array returned from this method doesn't
        /// containt this element.
        /// </summary>
        public virtual XSElementDecl[] GetSubstitutionGroup(XSElementDecl element, short schemaVersion)
        {
            // If we already have sub group for this element, just return it.
            object subGroup = fSubGroups[element];
            if (subGroup != null)
                return (XSElementDecl[])subGroup;

            if ((element.fBlock & XSConstants.DERIVATION_SUBSTITUTION) != 0) {
                fSubGroups[element] = EMPTY_GROUP;
                return EMPTY_GROUP;
            }

            // Otherwise, get all potential sub group elements
            // (without considering "block" on this element
            OneSubGroup[] groupB = GetSubGroupB(element, new OneSubGroup(), schemaVersion);
            int len = groupB.Length, rlen = 0;
            XSElementDecl[] ret = new XSElementDecl[len];
            // For each of such elements, check whether the derivation methods
            // overlap with "block". If not, add it to the sub group
            for (int i = 0 ; i < len; i++) {
                if ((element.fBlock & groupB[i].dMethod) == 0)
                    ret[rlen++] = groupB[i].sub;
            }
            // Resize the array if necessary
            if (rlen < len) {
                XSElementDecl[] ret1 = new XSElementDecl[rlen];
                Array.Copy(ret, 0, ret1, 0, rlen);
                ret = ret1;
            }
            // Store the subgroup
            fSubGroups[element] = ret;

            return ret;
        }

        // Get potential sub group element (without considering "block")
        private OneSubGroup[] GetSubGroupB(XSElementDecl element, OneSubGroup methods, short schemaVersion)
        {
            object subGroup = fSubGroupsB[element];

            // substitution group for this one is empty
            if (subGroup == null) {
                fSubGroupsB[element] = EMPTY_VECTOR;
                return EMPTY_VECTOR;
            }

            // we've already calculated the element, just return.
            if (subGroup is OneSubGroup[])
                return (OneSubGroup[])subGroup;

            // we only have the *direct* substitutions
            ArrayList group = (ArrayList)subGroup, newGroup = new ArrayList();
            OneSubGroup[] group1;
            // then for each of the direct substitutions, get its substitution
            // group, and combine the groups together.
            short dMethod, bMethod, dSubMethod, bSubMethod;
            for (int i = group.Count-1, j; i >= 0; i--) {
                // Check whether this element is blocked. If so, ignore it.
                XSElementDecl sub = (XSElementDecl)group[i];
                if (!GetDBMethods(sub.fType, element.fType, methods, schemaVersion))
                    continue;
                // Remember derivation methods and blocks from the types
                dMethod = methods.dMethod;
                bMethod = methods.bMethod;
                // Add this one to potential group
                newGroup.Add(new OneSubGroup(sub, methods.dMethod, methods.bMethod));
                // Get potential group for this element
                group1 = GetSubGroupB(sub, methods, schemaVersion);
                for (j = group1.Length-1; j >= 0; j--) {
                    // For each of them, check whether it's blocked (by type)
                    dSubMethod = (short)(dMethod | group1[j].dMethod);
                    bSubMethod = (short)(bMethod | group1[j].bMethod);
                    // Ignore it if it's blocked
                    if ((dSubMethod & bSubMethod) != 0)
                        continue;
                    newGroup.Add(new OneSubGroup(group1[j].sub, dSubMethod, bSubMethod));
                }
            }
            // Convert to an array
            OneSubGroup[] ret = new OneSubGroup[newGroup.Count];
            for (int i = newGroup.Count-1; i >= 0; i--) {
                ret[i] = (OneSubGroup)newGroup[i];
            }
            // Store the potential sub group
            fSubGroupsB[element] = ret;

            return ret;
        }

        private bool GetDBMethods(XSTypeDefinition typed, XSTypeDefinition typeb, OneSubGroup methods, short schemaVersion)
        {
            short dMethod = 0, bMethod = 0;
            while (typed != typeb && !SchemaGrammar.IsAnyType(typed)) {
                if (typed.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE)
                    dMethod |= ((XSComplexTypeDecl)typed).fDerivedBy;
                else
                    dMethod |= XSConstants.DERIVATION_RESTRICTION;
                typed = typed.BaseType;
                // type == null means the current type is anySimpleType,
                // whose base type should be anyType
                if (typed == null)
                    typed = SchemaGrammar.GetXSAnyType(schemaVersion);
                if (typed.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE)
                    bMethod |= ((XSComplexTypeDecl)typed).fBlock;
            }
            // No derivation relation, or blocked, return false
            if (typed != typeb || (dMethod & bMethod) != 0)
                return false;

            // Remember the derivation methods and blocks, return true.
            methods.dMethod = dMethod;
            methods.bMethod = bMethod;
            return true;
        }

        // Record the information about how one element substitute another one
        private sealed class OneSubGroup
        {
            internal OneSubGroup()
            {
            }

            internal OneSubGroup(XSElementDecl sub, short dMethod, short bMethod)
            {
                this.sub = sub;
                this.dMethod = dMethod;
                this.bMethod = bMethod;
            }

            // The element that substitutes another one
            internal XSElementDecl sub;

            // The combination of all derivation methods from sub's type to
            // the head's type
            internal short dMethod;

            // The combination of {block} of the types in the derivation chain
            // excluding sub's type
            internal short bMethod;
        }
    }
}
