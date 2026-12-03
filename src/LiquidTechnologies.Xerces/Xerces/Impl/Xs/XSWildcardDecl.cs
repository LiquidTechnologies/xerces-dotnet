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
// (org/apache/xerces/impl/xs/XSWildcardDecl.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xs.XSWildcardConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for a wildcard declaration
    /// schema component is an &lt;any&gt; or &lt;anyAttribute&gt; element information item
    /// </summary>
    public class XSWildcardDecl : XSWildcard
    {
        public static readonly string ABSENT = null;

        // the type of wildcard: any, other, or list
        public short fType = NSCONSTRAINT_ANY;

        // the type of process contents: strict, lax, or skip
        public short fProcessContents = PC_STRICT;

        // the namespace list:
        // for NSCONSTRAINT_LIST, it means one of the namespaces in the list
        // for NSCONSTRAINT_NOT, it means not any of the namespaces in the list
        public string[] fNamespaceList;

        // optional annotation
        public XSObjectList fAnnotations = null;

        // I'm trying to implement the following constraint exactly as what the
        // spec describes. Sometimes it seems redundant, and sometimes there seems
        // to be much easier solutions. But it makes it easy to understand,
        // easy to maintain, and easy to find a bug (either in the code, or in the
        // spec). -SG
        //
        // NOTE: Schema spec only requires that ##other not(tNS,absent).
        //       The way we store ##other is not(NS1,NS2,...,NSN), which covers
        //       what's required by Schema, and allows future enhanced features.
        //
        // In the following in-line comments:
        // - Bullet removed from w3c specification.
        // + Bullet added as proposed by Sandy Gao, IBM.
        // / Since we store ##other as not(NS1,NS2,...,NSN), we need to put some
        //   comments on where we didn't follow the spec exactly.
        // * When we really support not(NS1,NS2,...,NSN), we need to revisit these items.
        /// <summary>Validation Rule: Wildcard allows Namespace Name</summary>
        public virtual bool AllowNamespace(string @namespace)
        {
            // For a value which is either a namespace name or absent to be valid with respect to a wildcard constraint (the value of a {namespace constraint}) one of the following must be true:

            // 1 The constraint must be any.
            if (fType == NSCONSTRAINT_ANY)
                return true;

            // 2 All of the following must be true:
            // 2.1 The constraint is a pair of not and a namespace name or absent ([Definition:]  call this the namespace test).
            // 2.2 The value must not be identical to the namespace test.
            // 2.3 The value must not be absent.
            // / we store ##other as not(list), so our actual rule is
            // / 2 The constraint is a pair of not and a set, and the value is not in such set.
            if (fType == NSCONSTRAINT_NOT) {
                bool found = false;
                int listNum = fNamespaceList.Length;
                for (int i = 0; i < listNum && !found; i++) {
                    if (@namespace == fNamespaceList[i])
                        found = true;
                }

                if (!found)
                    return true;
            }

            // 3 The constraint is a set, and the value is identical to one of the members of the set.
            if (fType == NSCONSTRAINT_LIST) {
                int listNum = fNamespaceList.Length;
                for (int i = 0; i < listNum; i++) {
                    if (@namespace == fNamespaceList[i])
                        return true;
                }
            }

            // none of the above conditions applied, so return false.
            return false;
        }

        /// <summary>Schema Component Constraint: Wildcard Subset</summary>
        public virtual bool IsSubsetOf(XSWildcardDecl superWildcard)
        {
            // if the super is null (not expressible), return false
            if (superWildcard == null)
                return false;

            // For a namespace constraint (call it sub) to be an intensional subset of another
            // namespace constraint (call it super) one of the following must be true:

            // 1 super must be any.
            if (superWildcard.fType == NSCONSTRAINT_ANY) {
                return true;
            }

            // 2 All of the following must be true:
            //   2.1 sub must be a pair of not and a namespace name or absent.
            //   2.2 super must be a pair of not and the same value.
            //   * we can't just compare whether the namespace are the same value
            //     since we store other as not(list)
            if (fType == NSCONSTRAINT_NOT) {
                if (superWildcard.fType == NSCONSTRAINT_NOT &&
                    fNamespaceList[0] == superWildcard.fNamespaceList[0]) {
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
            if (fType == NSCONSTRAINT_LIST) {
                if (superWildcard.fType == NSCONSTRAINT_LIST &&
                    Subset2sets(fNamespaceList, superWildcard.fNamespaceList)) {
                    return true;
                }

                if (superWildcard.fType == NSCONSTRAINT_NOT &&
                    !ElementInSet(superWildcard.fNamespaceList[0], fNamespaceList) &&
                    !ElementInSet(ABSENT, fNamespaceList)) {
                    return true;
                }
            }

            // none of the above conditions applied, so return false.
            return false;
        }

        // isSubsetOf
        /// <summary>Check whether this wildcard has a weaker process contents than the super.</summary>
        public virtual bool WeakerProcessContents(XSWildcardDecl superWildcard)
        {
            return fProcessContents == XSWildcardConstants.PC_LAX &&
                   superWildcard.fProcessContents == XSWildcardConstants.PC_STRICT ||
                   fProcessContents == XSWildcardConstants.PC_SKIP &&
                   superWildcard.fProcessContents != XSWildcardConstants.PC_SKIP;
        }

        /// <summary>Schema Component Constraint: Attribute Wildcard Union</summary>
        public virtual XSWildcardDecl PerformUnionWith(XSWildcardDecl wildcard, short processContents)
        {
            // if the other wildcard is not expressible, the result is still not expressible
            if (wildcard == null)
                return null;

            // For a wildcard's {namespace constraint} value to be the intensional union of two
            // other such values (call them O1 and O2): the appropriate case among the following
            // must be true:

            XSWildcardDecl unionWildcard = new XSWildcardDecl();
            unionWildcard.fProcessContents = processContents;

            // 1 If O1 and O2 are the same value, then that value must be the value.
            if (AreSame(wildcard)) {
                unionWildcard.fType = fType;
                unionWildcard.fNamespaceList = fNamespaceList;
            }

            // 2 If either O1 or O2 is any, then any must be the value.
            else if ( (fType == NSCONSTRAINT_ANY) || (wildcard.fType == NSCONSTRAINT_ANY) ) {
                unionWildcard.fType = NSCONSTRAINT_ANY;
            }

            // 3 If both O1 and O2 are sets of (namespace names or absent), then the union of
            //   those sets must be the value.
            else if ( (fType == NSCONSTRAINT_LIST) && (wildcard.fType == NSCONSTRAINT_LIST) ) {
                unionWildcard.fType = NSCONSTRAINT_LIST;
                unionWildcard.fNamespaceList = Union2sets(fNamespaceList, wildcard.fNamespaceList);
            }

            // -4 If the two are negations of different namespace names, then the intersection
            //    is not expressible.
            // +4 If the two are negations of different namespace names or absent, then
            //    a pair of not and absent must be the value.
            // * now we store ##other as not(list), the result should be
            //   not(intersection of two lists).
            else if (fType == NSCONSTRAINT_NOT && wildcard.fType == NSCONSTRAINT_NOT) {
                unionWildcard.fType = NSCONSTRAINT_NOT;
                unionWildcard.fNamespaceList = new string[2];
                unionWildcard.fNamespaceList[0] = ABSENT;
                unionWildcard.fNamespaceList[1] = ABSENT;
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
            else if ( ((fType == NSCONSTRAINT_NOT) && (wildcard.fType == NSCONSTRAINT_LIST)) ||
                      ((fType == NSCONSTRAINT_LIST) && (wildcard.fType == NSCONSTRAINT_NOT)) ) {
                string[] other = null;
                string[] list = null;

                if (fType == NSCONSTRAINT_NOT) {
                    other = fNamespaceList;
                    list = wildcard.fNamespaceList;
                }
                else {
                    other = wildcard.fNamespaceList;
                    list = fNamespaceList;
                }

                bool foundAbsent = ElementInSet(ABSENT, list);

                if (other[0] != ABSENT) {
                    bool foundNS = ElementInSet(other[0], list);
                    if (foundNS && foundAbsent) {
                        unionWildcard.fType = NSCONSTRAINT_ANY;
                    } else if (foundNS && !foundAbsent) {
                        unionWildcard.fType = NSCONSTRAINT_NOT;
                        unionWildcard.fNamespaceList = new string[2];
                        unionWildcard.fNamespaceList[0] = ABSENT;
                        unionWildcard.fNamespaceList[1] = ABSENT;
                    } else if (!foundNS && foundAbsent) {
                        return null;
                    } else { // !foundNS && !foundAbsent
                        unionWildcard.fType = NSCONSTRAINT_NOT;
                        unionWildcard.fNamespaceList = other;
                    }
                } else { // other[0] == ABSENT
                    if (foundAbsent) {
                        unionWildcard.fType = NSCONSTRAINT_ANY;
                    } else { // !foundAbsent
                        unionWildcard.fType = NSCONSTRAINT_NOT;
                        unionWildcard.fNamespaceList = other;
                    }
                }
            }

            return unionWildcard;
        }

        // performUnionWith
        /// <summary>Schema Component Constraint: Attribute Wildcard Intersection</summary>
        public virtual XSWildcardDecl PerformIntersectionWith(XSWildcardDecl wildcard, short processContents)
        {
            // if the other wildcard is not expressible, the result is still not expressible
            if (wildcard == null)
                return null;

            // For a wildcard's {namespace constraint} value to be the intensional intersection of
            // two other such values (call them O1 and O2): the appropriate case among the following
            // must be true:

            XSWildcardDecl intersectWildcard = new XSWildcardDecl();
            intersectWildcard.fProcessContents = processContents;

            // 1 If O1 and O2 are the same value, then that value must be the value.
            if (AreSame(wildcard)) {
                intersectWildcard.fType = fType;
                intersectWildcard.fNamespaceList = fNamespaceList;
            }

            // 2 If either O1 or O2 is any, then the other must be the value.
            else if ( (fType == NSCONSTRAINT_ANY) || (wildcard.fType == NSCONSTRAINT_ANY) ) {
                // both cannot be ANY, if we have reached here.
                XSWildcardDecl other = this;

                if (fType == NSCONSTRAINT_ANY)
                    other = wildcard;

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
            else if ( ((fType == NSCONSTRAINT_NOT) && (wildcard.fType == NSCONSTRAINT_LIST)) ||
                      ((fType == NSCONSTRAINT_LIST) && (wildcard.fType == NSCONSTRAINT_NOT)) ) {
                string[] list = null;
                string[] other = null;

                if (fType == NSCONSTRAINT_NOT) {
                    other = fNamespaceList;
                    list = wildcard.fNamespaceList;
                }
                else {
                    other = wildcard.fNamespaceList;
                    list = fNamespaceList;
                }

                int listSize = list.Length;
                string[] intersect = new string[listSize];
                int newSize = 0;
                for (int i = 0; i < listSize; i++) {
                    if (list[i] != other[0] && list[i] != ABSENT)
                        intersect[newSize++] = list[i];
                }

                intersectWildcard.fType = NSCONSTRAINT_LIST;
                intersectWildcard.fNamespaceList = new string[newSize];
                Array.Copy(intersect, 0, intersectWildcard.fNamespaceList, 0, newSize);
            }

            // 4 If both O1 and O2 are sets of (namespace names or absent), then the intersection of those
            //   sets must be the value.
            else if ( (fType == NSCONSTRAINT_LIST) && (wildcard.fType == NSCONSTRAINT_LIST) ) {
                intersectWildcard.fType = NSCONSTRAINT_LIST;
                intersectWildcard.fNamespaceList = Intersect2sets(fNamespaceList, wildcard.fNamespaceList);
            }

            // -5 If the two are negations of different namespace names, then the intersection is not expressible.
            // +5 If the two are negations of namespace names or absent, then The
            //    appropriate case among the following must be true:
            //    +5.1 If the two are negations of different namespace names, then the
            //         intersection is not expressible.
            //    +5.2 If one of the two is a pair of not and absent, the other must be
            //         the value.
            // * when we have not(list), the operation is just not(onelist+otherlist)
            else if (fType == NSCONSTRAINT_NOT && wildcard.fType == NSCONSTRAINT_NOT) {
                if (fNamespaceList[0] != ABSENT && wildcard.fNamespaceList[0] != ABSENT)
                    return null;

                XSWildcardDecl other = this;
                if (fNamespaceList[0] == ABSENT)
                    other = wildcard;

                intersectWildcard.fType = other.fType;
                intersectWildcard.fNamespaceList = other.fNamespaceList;
            }

            return intersectWildcard;
        }

        // performIntersectionWith
        private bool AreSame(XSWildcardDecl wildcard)
        {
            if (fType == wildcard.fType) {
                // ##any, true
                if (fType == NSCONSTRAINT_ANY)
                    return true;

                // ##other, only check the negated value
                // * when we support not(list), we need to check in the same way
                //   as for NSCONSTRAINT_LIST.
                if (fType == NSCONSTRAINT_NOT)
                    return fNamespaceList[0] == wildcard.fNamespaceList[0];

                // ## list, must have the same length,
                // and each item in one list must appear in the other one
                // (we are assuming that there are no duplicate items in a list)
                if (fNamespaceList.Length == wildcard.fNamespaceList.Length) {
                    for (int i=0; i<fNamespaceList.Length; i++) {
                        if (!ElementInSet(fNamespaceList[i], wildcard.fNamespaceList))
                            return false;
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

        /// <summary>get the string description of this wildcard</summary>
        private string fDescription = null;

        public override string ToString()
        {
            if (fDescription == null) {
                StringBuilder buffer = new StringBuilder();
                buffer.Append("WC[");
                switch (fType) {
                case NSCONSTRAINT_ANY:
                    buffer.Append(SchemaSymbols.ATTVAL_TWOPOUNDANY);
                    break;
                case NSCONSTRAINT_NOT:
                    buffer.Append(SchemaSymbols.ATTVAL_TWOPOUNDOTHER);
                    buffer.Append(":\"");
                    if (fNamespaceList[0] != null)
                        buffer.Append(fNamespaceList[0]);
                    buffer.Append("\"");
                    break;
                case NSCONSTRAINT_LIST:
                    if (fNamespaceList.Length == 0)
                        break;
                    buffer.Append("\"");
                    if (fNamespaceList[0] != null)
                        buffer.Append(fNamespaceList[0]);
                    buffer.Append("\"");
                    for (int i = 1; i < fNamespaceList.Length; i++) {
                        buffer.Append(",\"");
                        if (fNamespaceList[i] != null)
                            buffer.Append(fNamespaceList[i]);
                        buffer.Append("\"");
                    }
                    break;
                }
                buffer.Append(']');
                fDescription = buffer.ToString();
            }

            return fDescription;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.WILDCARD;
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

        /// <summary>Namespace constraint: A constraint type: any, not, list.</summary>
        public virtual short ConstraintType
        {
            get
            {
                return fType;
            }
        }

        /// <summary>
        /// Namespace constraint. For <c>constraintType</c>
        /// LIST_NSCONSTRAINT, the list contains allowed namespaces. For
        /// <c>constraintType</c> NOT_NSCONSTRAINT, the list contains
        /// disallowed namespaces.
        /// </summary>
        public virtual StringList NsConstraintList
        {
            get
            {
                return new StringListImpl(fNamespaceList, fNamespaceList == null ? 0 : fNamespaceList.Length);
            }
        }

        /// <summary>
        /// {process contents} One of skip, lax or strict. Valid constants values
        /// are: PC_SKIP, PC_LAX, PC_STRICT.
        /// </summary>
        public virtual short ProcessContents
        {
            get
            {
                return fProcessContents;
            }
        }

        /// <summary>String valid of {process contents}. One of "skip", "lax" or "strict".</summary>
        public virtual string ProcessContentsAsString
        {
            get
            {
                switch (fProcessContents) {
                    case XSWildcardConstants.PC_SKIP: return "skip";
                    case XSWildcardConstants.PC_LAX: return "lax";
                    case XSWildcardConstants.PC_STRICT: return "strict";
                    default: return "invalid value";
                }
            }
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
                return null;
            }
        }
    }
}
