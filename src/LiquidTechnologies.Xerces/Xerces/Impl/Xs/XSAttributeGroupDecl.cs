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
// (org/apache/xerces/impl/xs/XSAttributeGroupDecl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for an attribute group declaration
    /// schema component is a global &lt;attributeGroup&gt; element information item
    /// </summary>
    public class XSAttributeGroupDecl : XSAttributeGroupDefinition
    {
        // name of the attribute group
        public string fName = null;

        // target namespace of the attribute group
        public string fTargetNamespace = null;

        // number of attribute uses included by this attribute group
        internal int fAttrUseNum = 0;

        // attribute uses included by this attribute group
        private const int INITIAL_SIZE = 5;

        internal XSAttributeUseImpl[] fAttributeUses = new XSAttributeUseImpl[INITIAL_SIZE];

        // attribute wildcard included by this attribute group
        public XSWildcardDecl fAttributeWC = null;

        // whether there is an attribute use whose type is or is derived from ID.
        public string fIDAttrName = null;

        // optional annotation
        public XSObjectList fAnnotations;

        protected internal volatile XSObjectListImpl fAttrUses = null;

        // The namespace schema information item corresponding to the target namespace
        // of the attribute group definition, if it is globally declared; or null otherwise.
        private XSNamespaceItem fNamespaceItem = null;

        // add an attribute use
        // if the type is derived from ID, but there is already another attribute
        // use of type ID, then return the name of the other attribute use;
        // otherwise, return null
        public virtual string AddAttributeUse(XSAttributeUseImpl attrUse)
        {

            // if this attribute use is prohibited, then don't check whether it's
            // of type ID
            if (attrUse.fUse != SchemaSymbols.USE_PROHIBITED) {
                if (attrUse.fAttrDecl.fType.IsIDType) {
                    // if there is already an attribute use of type ID,
                    // return its name (and don't add it to the list, to avoid
                    // interruption to instance validation.
                    if (fIDAttrName == null)
                        fIDAttrName = attrUse.fAttrDecl.fName;
                    else
                        return fIDAttrName;
                }
            }

            if (fAttrUseNum == fAttributeUses.Length) {
                fAttributeUses = Resize(fAttributeUses, fAttrUseNum*2);
            }
            fAttributeUses[fAttrUseNum++] = attrUse;

            return null;
        }

        public virtual string AddAttributeUse(XSAttributeUseImpl attrUse, bool allowMultipleIds)
        {

            // if this attribute use is prohibited, then don't check whether it's
            // of type ID
            //
            // XML Schema 1.1 allows multiple attributes of type ID, so no need to set
            // fIDAttrName
            if (attrUse.fUse != SchemaSymbols.USE_PROHIBITED && !allowMultipleIds) {
                if (attrUse.fAttrDecl.fType.IsIDType) {
                    // if there is already an attribute use of type ID,
                    // return its name (and don't add it to the list, to avoid
                    // interruption to instance validation.
                    if (fIDAttrName == null)
                        fIDAttrName = attrUse.fAttrDecl.fName;
                    else
                        return fIDAttrName;
                }
            }

            if (fAttrUseNum == fAttributeUses.Length) {
                fAttributeUses = Resize(fAttributeUses, fAttrUseNum*2);
            }
            fAttributeUses[fAttrUseNum++] = attrUse;

            return null;
        }

        public virtual void ReplaceAttributeUse(XSAttributeUse oldUse, XSAttributeUseImpl newUse)
        {
            for (int i=0; i<fAttrUseNum; i++) {
                if (fAttributeUses[i] == oldUse) {
                    fAttributeUses[i] = newUse;
                }
            }
        }

        public virtual XSAttributeUse GetAttributeUse(string @namespace, string name)
        {
            for (int i=0; i<fAttrUseNum; i++) {
                if ( (fAttributeUses[i].fAttrDecl.fTargetNamespace == @namespace) &&
                     (fAttributeUses[i].fAttrDecl.fName == name) )
                    return fAttributeUses[i];
            }

            return null;
        }

        public virtual XSAttributeUse GetAttributeUseNoProhibited(string @namespace, string name)
        {
            for (int i=0; i<fAttrUseNum; i++) {
                if ( (fAttributeUses[i].fAttrDecl.fTargetNamespace == @namespace) &&
                     (fAttributeUses[i].fAttrDecl.fName == name) &&
                     (fAttributeUses[i].fUse != SchemaSymbols.USE_PROHIBITED))
                    return fAttributeUses[i];
            }

            return null;
        }

        public virtual void RemoveProhibitedAttrs()
        {
                    if (fAttrUseNum == 0) return;
                    // Remove all prohibited attributes.
                    int count = 0;
                    XSAttributeUseImpl[] uses = new XSAttributeUseImpl[fAttrUseNum];
                    for (int i = 0; i < fAttrUseNum; i++) {
                        if (fAttributeUses[i].fUse != SchemaSymbols.USE_PROHIBITED) {
                            uses[count++] = fAttributeUses[i];
                        }
                    }
                    fAttributeUses = uses;
                    fAttrUseNum = count;

                    // Do not remove attributes that have the same name as the prohibited
                    // ones, because they are specified at the same level. Prohibited
                    // attributes are only to remove attributes from the base type in a
                    // restriction.
            //        int newCount = 0;
            //        if (pCount > 0) {
            //            OUTER: for (int i = 0; i < fAttrUseNum; i++) {
            //                if (fAttributeUses[i].fUse == SchemaSymbols.USE_PROHIBITED)
            //                    continue;
            //                for (int j = 1; j <= pCount; j++) {
            //                    if (fAttributeUses[i].fAttrDecl.fName == pUses[fAttrUseNum-pCount].fAttrDecl.fName &&
            //                        fAttributeUses[i].fAttrDecl.fTargetNamespace == pUses[fAttrUseNum-pCount].fAttrDecl.fTargetNamespace) {
            //                        continue OUTER;
            //                    }
            //                }
            //                pUses[newCount++] = fAttributeUses[i];
            //            }
            //            fAttributeUses = pUses;
            //            fAttrUseNum = newCount;
            //        }
        }

        /// <summary>
        /// Check that the attributes in this group validly restrict those from a base group.
        /// If an error is found, an Object[] is returned. This contains the arguments for the error message
        /// describing the error. The last element in the array (at index arr.length - 1) is the the error code.
        /// Returns null if there is no error.
        ///
        /// REVISIT: is there a better way of returning the appropriate information for the error?
        /// </summary>
        /// <param name="typeName">the name of the type containing this attribute group, used for error reporting purposes</param>
        /// <param name="baseGroup">the XSAttributeGroupDecl that is the base we are checking against</param>
        public virtual object[] ValidRestrictionOf(string typeName, XSAttributeGroupDecl baseGroup, XSConstraints xsConstraints)
        {

            object[] errorArgs = null;
            XSAttributeUseImpl attrUse = null;
            XSAttributeDecl attrDecl = null;
            XSAttributeUseImpl baseAttrUse = null;
            XSAttributeDecl baseAttrDecl = null;

            for (int i=0; i<fAttrUseNum; i++) {

                attrUse = fAttributeUses[i];
                attrDecl = attrUse.fAttrDecl;

                // Look for a match in the base
                baseAttrUse = (XSAttributeUseImpl)baseGroup.GetAttributeUse(attrDecl.fTargetNamespace,attrDecl.fName);
                if (baseAttrUse != null) {
                    //
                    // derivation-ok-restriction.  Constraint 2.1.1
                    //

                    if (baseAttrUse.Required && !attrUse.Required) {
                        errorArgs = new object[]{typeName, attrDecl.fName,
                                                 attrUse.fUse == SchemaSymbols.USE_OPTIONAL ? SchemaSymbols.ATTVAL_OPTIONAL : SchemaSymbols.ATTVAL_PROHIBITED,
                                                 "derivation-ok-restriction.2.1.1"};
                        return errorArgs;
                    }

                    // if this attribute is prohibited in the derived type, don't
                    // need to check any of the following constraints.
                    if (attrUse.fUse == SchemaSymbols.USE_PROHIBITED) {
                        continue;
                    }

                    baseAttrDecl = baseAttrUse.fAttrDecl;
                    //
                    // derivation-ok-restriction.  Constraint 2.1.1
                    //
                    if (! xsConstraints.CheckSimpleDerivationOk(attrDecl.fType,
                                                                baseAttrDecl.fType,
                                                                baseAttrDecl.fType.Final) ) {
                        errorArgs = new object[]{typeName, attrDecl.fName, attrDecl.fType.Name,
                                                 baseAttrDecl.fType.Name, "derivation-ok-restriction.2.1.2"};
                        return errorArgs;
                    }

                    //
                    // derivation-ok-restriction.  Constraint 2.1.3
                    //
                    int baseConsType=baseAttrUse.fConstraintType!=XSConstants.VC_NONE?
                                     baseAttrUse.fConstraintType:baseAttrDecl.ConstraintType;
                    int thisConstType = attrUse.fConstraintType!=XSConstants.VC_NONE?
                                        attrUse.fConstraintType:attrDecl.ConstraintType;

                    if (baseConsType == XSConstants.VC_FIXED) {

                        if (thisConstType != XSConstants.VC_FIXED) {
                            errorArgs = new object[]{typeName, attrDecl.fName,
                                                     "derivation-ok-restriction.2.1.3.a"};
                            return errorArgs;
                        } else {
                            // check the values are the same.
                            ValidatedInfo baseFixedValue=(baseAttrUse.fDefault!=null ?
                                                          baseAttrUse.fDefault: baseAttrDecl.fDefault);
                            ValidatedInfo thisFixedValue=(attrUse.fDefault!=null ?
                                                          attrUse.fDefault: attrDecl.fDefault);

                            if (!EqualityHelper.IsEqual(baseFixedValue, thisFixedValue, xsConstraints.SchemaVersion)) {
                                errorArgs = new object[]{typeName, attrDecl.fName, thisFixedValue.StringValue(),
                                                         baseFixedValue.StringValue(), "derivation-ok-restriction.2.1.3.b"};
                                return errorArgs;
                            }

                        }

                    }

                    if (baseAttrUse.Inheritable != attrUse.Inheritable) {
                        errorArgs = new object[]{typeName, attrDecl.fName, "cos-content-act-restrict.5.3"};
                        return errorArgs;
                    }
                } else {
                    // No matching attribute in base - there should be a matching wildcard

                    //
                    // derivation-ok-restriction.  Constraint 2.2
                    //
                    if (baseGroup.fAttributeWC == null) {
                        errorArgs = new object[]{typeName, attrDecl.fName,
                                                 "derivation-ok-restriction.2.2.a"};
                        return errorArgs;
                    }
                    else if (!baseGroup.fAttributeWC.AllowNamespace(attrDecl.fTargetNamespace)) {
                        errorArgs = new object[]{typeName, attrDecl.fName,
                                                 attrDecl.fTargetNamespace==null?"":attrDecl.fTargetNamespace,
                                                 "derivation-ok-restriction.2.2.b"};
                        return errorArgs;
                    }
                }
            }

            //
            // Check that any REQUIRED attributes in the base have matching attributes
            // in this group
            // derivation-ok-restriction.  Constraint 3
            //
            for (int i=0; i<baseGroup.fAttrUseNum; i++) {

                baseAttrUse = baseGroup.fAttributeUses[i];

                if (baseAttrUse.fUse == SchemaSymbols.USE_REQUIRED) {

                    baseAttrDecl = baseAttrUse.fAttrDecl;
                    // Look for a match in this group
                    if (GetAttributeUse(baseAttrDecl.fTargetNamespace,baseAttrDecl.fName) == null) {
                        errorArgs = new object[]{typeName, baseAttrUse.fAttrDecl.fName,
                                                 "derivation-ok-restriction.3"};
                        return errorArgs;
                    }
                }
            }


            // Now, check wildcards
            //
            // derivation-ok-restriction.  Constraint 4
            //
            if (fAttributeWC != null) {
                if (baseGroup.fAttributeWC == null) {
                    errorArgs = new object[]{typeName, "derivation-ok-restriction.4.1"};
                    return errorArgs;
                }
                if (! xsConstraints.IsSubsetOf(fAttributeWC, baseGroup.fAttributeWC)) {
                    errorArgs = new object[]{typeName, "derivation-ok-restriction.4.2"};
                    return errorArgs;
                }
                if (fAttributeWC.WeakerProcessContents(baseGroup.fAttributeWC)) {
                    errorArgs = new object[]{typeName,
                                             fAttributeWC.ProcessContentsAsString,
                                             baseGroup.fAttributeWC.ProcessContentsAsString,
                                             "derivation-ok-restriction.4.3"};
                    return errorArgs;
                }
            }

            return null;
        }

        internal static XSAttributeUseImpl[] Resize(XSAttributeUseImpl[] oldArray, int newSize)
        {
            XSAttributeUseImpl[] newArray = new XSAttributeUseImpl[newSize];
            Array.Copy(oldArray, 0, newArray, 0, Math.Min(oldArray.Length, newSize));
            return newArray;
        }

        // reset the attribute group declaration
        public virtual void Reset()
        {
            fName = null;
            fTargetNamespace = null;
            // reset attribute uses
            for (int i=0;i<fAttrUseNum;i++) {
                fAttributeUses[i] = null;
            }
            fAttrUseNum = 0;
            fAttributeWC = null;
            fAnnotations = null;
            fIDAttrName = null;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.ATTRIBUTE_GROUP;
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

        /// <summary>{attribute uses} A set of attribute uses.</summary>
        public virtual XSObjectList AttributeUses
        {
            get
            {
                if (fAttrUses == null) {
                    if (fAttrUseNum > 0) {
                        lock (this) {
                            if (fAttrUses == null) {
                                fAttrUses = new XSObjectListImpl(fAttributeUses, fAttrUseNum);
                            }
                        }
                    }
                    else {
                        fAttrUses = XSObjectListImpl.EMPTY_LIST;
                    }
                }
                return fAttrUses;
            }
        }

        /// <summary>{attribute wildcard} Optional. A wildcard.</summary>
        public virtual XSWildcard AttributeWildcard
        {
            get
            {
                return fAttributeWC;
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
                return fNamespaceItem;
            }
            internal set
            {
                fNamespaceItem = value;
            }
        }
    }
}
