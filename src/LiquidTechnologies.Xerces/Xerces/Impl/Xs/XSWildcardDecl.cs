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
// (org/apache/xerces/impl/xs/XSWildcardDecl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xni;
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

        /*
        * XML Schema 1.1
        */
        // disallowed names list
        public QName[] fDisallowedNamesList = null;

        // ##defined
        public bool fDisallowedDefined = false;

        // ##definedSibling
        public bool fDisallowedSibling = false;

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

        /// <summary>
        /// XML Schema 1.1
        ///
        /// Validation Rule: Wildcard allows Name
        /// </summary>
        public bool AllowQName(QName name)
        {
            return AllowName(name.uri, name.localpart);
        }

        public bool AllowName(string uri, string localPart)
        {
            // 1 The namespace name is valid with respect to C, as defined in Wildcard allows Namespace Name (3.10.4.3);
            // 2 C.{disallowed names} does not contain E.
            if (AllowNamespace(uri)) {
                if (fDisallowedNamesList == null || fDisallowedNamesList.Length == 0) {
                    return true;
                }
                return IsNameAllowed(uri, localPart);
            }

            // failed
            return false;
        }

        private bool IsNameAllowed(string @namespace, string localpart)
        {
            for (int i=0; i < fDisallowedNamesList.Length; i++) {
                if (fDisallowedNamesList[i].uri == @namespace && fDisallowedNamesList[i].localpart == localpart) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Check whether this wildcard has a weaker process contents than the super.</summary>
        public virtual bool WeakerProcessContents(XSWildcardDecl superWildcard)
        {
            return fProcessContents == XSWildcardConstants.PC_LAX &&
                   superWildcard.fProcessContents == XSWildcardConstants.PC_STRICT ||
                   fProcessContents == XSWildcardConstants.PC_SKIP &&
                   superWildcard.fProcessContents != XSWildcardConstants.PC_SKIP;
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
                    buffer.Append(':');
                    // fall through
                    goto case NSCONSTRAINT_LIST; // PORT: Java falls through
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
                if (fDisallowedNamesList != null) {
                    buffer.Append(", notQName(");
                    if (fDisallowedNamesList.Length > 0) {
                        buffer.Append(fDisallowedNamesList[0]);
                        for (int i = 1; i < fDisallowedNamesList.Length; i++) {
                            buffer.Append(", ");
                            buffer.Append(fDisallowedNamesList[i]);
                        }
                    }
                    if (fDisallowedDefined) {
                        buffer.Append(", ");
                        buffer.Append(SchemaSymbols.ATTVAL_TWOPOUNDDEFINED);
                    }
                    if (fDisallowedSibling) {
                        buffer.Append(", ");
                        buffer.Append(SchemaSymbols.ATTVAL_TWOPOUNDDEFINEDSIBLING);
                    }
                    buffer.Append(')');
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
