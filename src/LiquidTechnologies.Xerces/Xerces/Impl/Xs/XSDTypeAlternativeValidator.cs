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
// (org/apache/xerces/impl/xs/XSDTypeAlternativeValidator.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs.Alternative;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>An XML Schema validator subcomponent handling "type alternative" processing.</summary>
    public class XSDTypeAlternativeValidator
    {
        // the context XMLSchemaValidator instance
        internal XMLSchemaValidatorImpl fXmlSchemaValidator = null;

        /*
        * Class constructor.
        */
        public XSDTypeAlternativeValidator(XMLSchemaValidatorImpl xmlSchemaValidator)
        {
            this.fXmlSchemaValidator = xmlSchemaValidator;
        }

        /*
        * Determine the schema type applicable (represented as XSTypeAlternative component) for an element declaration, using type alternative information.
        */
        public virtual XSTypeAlternative GetTypeAlternative(XSElementDecl currentElemDecl, QName element, XMLAttributes attributes, IList inheritableAttrList, NamespaceContext instanceNamespaceContext, string expandedSystemId)
        {

            XSTypeAlternative selectedTypeAlternative = null;

            XSTypeAlternativeImpl[] typeAlternatives = currentElemDecl.TypeAlternatives;
            if (typeAlternatives != null) {
                // Construct a list of attributes needed for CTA processing. This includes inherited attributes as well.
                XMLAttributes ctaAttributes = GetAttributesForCTA(attributes, inheritableAttrList);
                for (int typeAltIdx = 0; typeAltIdx < typeAlternatives.Length; typeAltIdx++) {
                    Test ctaTest = typeAlternatives[typeAltIdx].Test;
                    if (ctaTest != null && ctaTest.EvaluateTest(element, ctaAttributes, instanceNamespaceContext, expandedSystemId)) {
                        selectedTypeAlternative = typeAlternatives[typeAltIdx];
                        break;
                    }
                }
                //if a type alternative is not selected by xs:alternative components, try to assign the default type
                if (selectedTypeAlternative == null) {
                    selectedTypeAlternative = currentElemDecl.DefaultTypeDefinition;
                }
            }

            return selectedTypeAlternative;
        }

        // getTypeAlternative
        
        
        /*
        * Construct a list of attributes, needed for CTA processing. This includes inherited attributes as well.
        */
        private XMLAttributes GetAttributesForCTA(XMLAttributes attributes, IList inheritableAttrList)
        {

            XMLAttributes ctaAttributes = new XMLAttributesImpl();

            // copy attributes from the original list of attributes
            for (int attrIndx = 0; attrIndx < attributes.Length; attrIndx++) {
                QName attrQName = new QName();
                attributes.GetName(attrIndx, attrQName);
                ctaAttributes.AddAttribute(attrQName, attributes.GetType(attrIndx), attributes.GetValue(attrIndx));
            }

            // add inherited attributes to the CTA attributes list
            for (int elemIndx = inheritableAttrList.Count - 1; elemIndx > -1; elemIndx--) {
                AttributePSVI inhAttrPsvi = (AttributePSVI) inheritableAttrList[elemIndx];
                XSAttributeDeclaration inhrAttrDecl = inhAttrPsvi.AttributeDeclaration;
                // if an inherited attribute is not overridden by the current element, add it to the CTA attributes list
                if (!IsInheritedAttributeOverridden(ctaAttributes, inhrAttrDecl)) {
                    QName attrQName = new QName();
                    attrQName.SetValues(null, inhrAttrDecl.Name, inhrAttrDecl.Name, inhrAttrDecl.Namespace);
                    ctaAttributes.AddAttribute(attrQName, null, inhAttrPsvi.SchemaValue.NormalizedValue);
                }
            }

            return ctaAttributes;
        }

        // getAttributesForCTA
        
        
        /*
        * Check if an inherited attribute already exists in the current attributes list.
        */
        private bool IsInheritedAttributeOverridden(XMLAttributes attributes, XSAttributeDeclaration inhrAttrDecl)
        {
            bool attrExists = false;
            for (int attrIndx = 0; attrIndx < attributes.Length; attrIndx++) {
                if ((attributes.GetLocalName(attrIndx)).Equals(inhrAttrDecl.Name, StringComparison.Ordinal) && XS11TypeHelper.IsURIEqual(attributes.GetURI(attrIndx), inhrAttrDecl.Namespace)) {
                    attrExists = true;
                    break;
                }
            }
            return attrExists;
        }

        // isInheritedAttributeOverridden
        
        /*
        * For the current element being processed by XML Schema validator, find all inheritable attributes for this element.
        * Save these inheritable attributes, into a global Vector list for later processing.
        */
        internal virtual void SaveInheritableAttributes(XSElementDecl currentElemDecl, XMLAttributes attributes)
        {

            if (currentElemDecl != null && currentElemDecl.fType is XSComplexTypeDecl) {
                XSComplexTypeDecl complexTypeDecl = (XSComplexTypeDecl) currentElemDecl.fType;
                XSObjectListImpl attributeUses = (XSObjectListImpl) complexTypeDecl.AttributeUses;
                // iterate all the attribute declarations of the complex type, for the current element
                for (int attrUsesIndx = 0; attrUsesIndx < attributeUses.Length; attrUsesIndx++) {
                    XSAttributeUse attrUse = (XSAttributeUse) attributeUses.Get(attrUsesIndx);
                    if (attrUse.Inheritable) {
                        // this is an inheritable attribute. copy into an global Vector list.
                        XSAttributeDeclaration attrDecl = (XSAttributeDeclaration) attrUse.AttrDeclaration;
                        Augmentations attrAugs = attributes.GetAugmentations(attrDecl.Namespace, attrDecl.Name);
                        if (attrAugs != null) {
                            (fXmlSchemaValidator.InheritableAttrList).Add((AttributePSVI)attrAugs.GetItem(Constants.ATTRIBUTE_PSVI));
                        }
                    }
                }
            }
        }

        // saveInheritableAttributes
        
        /*
        * Get inherited attributes for copying into an element PSVI.
        */
        internal virtual ObjectList InheritedAttributesForPSVI
        {
            get
            {

                ObjectList inheritedAttributesList = null;
                ArrayList inheritableAttrList = fXmlSchemaValidator.InheritableAttrList;

                if (inheritableAttrList.Count > 0) {
                    object[] inheritedAttributesArray = new object[inheritableAttrList.Count];
                    for (int inhrAttrIdx = 0; inhrAttrIdx < inheritableAttrList.Count; inhrAttrIdx++) {
                        inheritedAttributesArray[inhrAttrIdx] = inheritableAttrList[inhrAttrIdx];
                    }
                    inheritedAttributesList = new ObjectListImpl(inheritedAttributesArray, inheritedAttributesArray.Length);
                }

                return inheritedAttributesList;
            }
        }

        // getInheritedAttributesForPSVI
    }
}
