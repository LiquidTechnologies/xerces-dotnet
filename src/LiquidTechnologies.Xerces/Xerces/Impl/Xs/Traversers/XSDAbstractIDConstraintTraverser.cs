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
// (org/apache/xerces/impl/xs/traversers/XSDAbstractIDConstraintTraverser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xpath;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// This class contains code that all three IdentityConstraint
    /// traversers (the XSDUniqueTraverser, XSDKeyTraverser and
    /// XSDKeyrefTraverser) rely upon.
    /// </summary>
    internal class XSDAbstractIDConstraintTraverser : XSDAbstractTraverser
    {
        public XSDAbstractIDConstraintTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        internal virtual bool TraverseIdentityConstraint(IdentityConstraint ic, Element icElem, XSDocumentInfo schemaDoc, object[] icElemAttrs)
        {

            // General Attribute Checking will have been done on icElem by caller

            // check for <annotation> and get selector
            Element sElem = DOMUtil.GetFirstChildElement(icElem);
            if(sElem == null) {
                ReportSchemaError("s4s-elt-must-match.2",
                        new object[]{"identity constraint", "(annotation?, selector, field+)"},
                        icElem);
                return false;
            }

            // General Attribute Checking on sElem
            // first child could be an annotation
            if (DOMUtil.GetLocalName(sElem).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                ic.AddAnnotation(TraverseAnnotationDecl(sElem, icElemAttrs, false, schemaDoc));
                sElem = DOMUtil.GetNextSiblingElement(sElem);
                // if no more children report an error
                if(sElem == null) {
                    ReportSchemaError("s4s-elt-must-match.2", new object[]{"identity constraint", "(annotation?, selector, field+)"}, icElem);
                    return false;
                }
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(icElem);
                if (text != null) {
                    ic.AddAnnotation(TraverseSyntheticAnnotation(icElem, text, icElemAttrs, false, schemaDoc));
                }
            }

            // must be <selector>
            if(!DOMUtil.GetLocalName(sElem).Equals(SchemaSymbols.ELT_SELECTOR, StringComparison.Ordinal)) {
                ReportSchemaError("s4s-elt-must-match.1", new object[]{"identity constraint", "(annotation?, selector, field+)", SchemaSymbols.ELT_SELECTOR}, sElem);
                return false;
            }
            object [] attrValues = fAttrChecker.CheckAttributes(sElem, false, schemaDoc);

            // make sure <selector>'s content is fine:
            Element selChild = DOMUtil.GetFirstChildElement(sElem);

            if (selChild !=null) {
                // traverse annotation if any
                if (DOMUtil.GetLocalName(selChild).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    ic.AddAnnotation(TraverseAnnotationDecl(selChild, attrValues, false, schemaDoc));
                    selChild = DOMUtil.GetNextSiblingElement(selChild);
                }
                else {
                    ReportSchemaError("s4s-elt-must-match.1", new object[]{SchemaSymbols.ELT_SELECTOR, "(annotation?)", DOMUtil.GetLocalName(selChild)}, selChild);
                }
                if (selChild != null) {
                    ReportSchemaError("s4s-elt-must-match.1", new object [] {SchemaSymbols.ELT_SELECTOR, "(annotation?)", DOMUtil.GetLocalName(selChild)}, selChild);
                }
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(sElem);
                if (text != null) {
                    ic.AddAnnotation(TraverseSyntheticAnnotation(icElem, text, attrValues, false, schemaDoc));
                }
            }

            string sText = ((string)attrValues[XSAttributeChecker.ATTIDX_XPATH]);
            if(sText == null) {
                ReportSchemaError("s4s-att-must-appear", new object [] {SchemaSymbols.ELT_SELECTOR, SchemaSymbols.ATT_XPATH}, sElem);
                return false;
            }
            sText = XMLChar.Trim(sText);

            Selector.XPath sXpath = null;
            try {
                sXpath = new Selector.XPath(sText, fSymbolTable, schemaDoc.fNamespaceSupport);
                Selector selector = new Selector(sXpath, ic, GetXPathDefaultNamespace(attrValues, schemaDoc));
                ic.Selector = selector;
            }
            catch (XPathException e) {
                ReportSchemaError(e.Key, new object[]{sText}, sElem);
                // put back attr values...
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return false;
            }

            // put back attr values...
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            // get fields
            Element fElem = DOMUtil.GetNextSiblingElement(sElem);
            if(fElem == null) {
                ReportSchemaError("s4s-elt-must-match.2", new object[]{"identity constraint", "(annotation?, selector, field+)"}, sElem);
                return false;
            }
            while (fElem != null) {
                if(!DOMUtil.GetLocalName(fElem).Equals(SchemaSymbols.ELT_FIELD, StringComparison.Ordinal)) {
                    ReportSchemaError("s4s-elt-must-match.1", new object[]{"identity constraint", "(annotation?, selector, field+)", SchemaSymbols.ELT_FIELD}, fElem);
                    fElem = DOMUtil.GetNextSiblingElement(fElem);
                    continue;
                }

                // General Attribute Checking
                attrValues = fAttrChecker.CheckAttributes(fElem, false, schemaDoc);

                // and make sure <field>'s content is fine:
                Element fieldChild = DOMUtil.GetFirstChildElement(fElem);
                if (fieldChild != null) {
                    // traverse annotation
                    if (DOMUtil.GetLocalName(fieldChild).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        ic.AddAnnotation(TraverseAnnotationDecl(fieldChild, attrValues, false, schemaDoc));
                        fieldChild = DOMUtil.GetNextSiblingElement(fieldChild);
                    }
                }
                if (fieldChild != null) {
                    ReportSchemaError("s4s-elt-must-match.1", new object [] {SchemaSymbols.ELT_FIELD, "(annotation?)", DOMUtil.GetLocalName(fieldChild)}, fieldChild);
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(fElem);
                    if (text != null) {
                        ic.AddAnnotation(TraverseSyntheticAnnotation(icElem, text, attrValues, false, schemaDoc));
                    }
                }
                string fText = ((string)attrValues[XSAttributeChecker.ATTIDX_XPATH]);
                if (fText == null) {
                    ReportSchemaError("s4s-att-must-appear", new object [] {SchemaSymbols.ELT_FIELD, SchemaSymbols.ATT_XPATH}, fElem);
                    fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                    return false;
                }
                fText = XMLChar.Trim(fText);

                try {
                    Field.XPath fXpath = new Field.XPath(fText, fSymbolTable, schemaDoc.fNamespaceSupport);
                    Field field = new Field(fXpath, ic, GetXPathDefaultNamespace(attrValues, schemaDoc));
                    ic.AddField(field);
                }
                catch (XPathException e) {
                    ReportSchemaError(e.Key, new object[]{fText}, fElem);
                    // put back attr values...
                    fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                    return false;
                }
                fElem = DOMUtil.GetNextSiblingElement(fElem);
                // put back attr values...
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
            }

            return ic.FieldCount > 0;
        }

        // traverseIdentityConstraint(IdentityConstraint,Element, XSDocumentInfo)
        
        /*
        * Get the value of xpathDefaultNamespace attribute for xs:selector or xs:field.
        */
        private string GetXPathDefaultNamespace(object[] attrValues, XSDocumentInfo schemaDoc)
        {
            string xpathDefaultNamespace = ((string)attrValues[XSAttributeChecker.ATTIDX_XPATHDEFAULTNS]);
            if (xpathDefaultNamespace == null) {
                xpathDefaultNamespace = schemaDoc.fXpathDefaultNamespace;
            }
            return xpathDefaultNamespace;
        }

        // getXPathDefaultNamespace
        internal virtual void TraverseIdentityConstraintReferral(Element icElem, XSElementDecl element, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(icElem, false, schemaDoc);
            QName referredIcQName = (QName)attrValues[XSAttributeChecker.ATTIDX_REF];
            IdentityConstraint referredIc = null;
            if (referredIcQName != null) {
                referredIc = (IdentityConstraint)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.IDENTITYCONSTRAINT_TYPE, referredIcQName, icElem);
                // TODO: If the referredIc had a problem such as the refer attribute did not resolve to a unique/key,
                //       the referredIc will not have been built but it will be hidden.
                //       When we try to get its declaration, it will display Internal error.
                //       Same thing happens when a keyref has refer attribute which is its own name.  But the internal error would be correct.
            }
            if (referredIc == null) {
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return;
            }

            short referralIcCategory;
            string icCategoryName = DOMUtil.GetLocalName(icElem);

            // Check that the category of referred ic is same as this
            if (icCategoryName.Equals(SchemaSymbols.ELT_UNIQUE, StringComparison.Ordinal)) {
                referralIcCategory = XSIDCDefinitionConstants.IC_UNIQUE;
            } else if (icCategoryName.Equals(SchemaSymbols.ELT_KEY, StringComparison.Ordinal)) {
                referralIcCategory = XSIDCDefinitionConstants.IC_KEY;
            } else {
                referralIcCategory = XSIDCDefinitionConstants.IC_KEYREF;
            }

            if (referredIc.Category != referralIcCategory) {
                ReportSchemaError("src-identity-constraint.5", new object[]{DOMUtil.GetLocalName(icElem)}, icElem);
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return;
            }

            // Check ic structure; the only child allowed is annotation
            Element annoElem = DOMUtil.GetFirstChildElement(icElem);
            if (annoElem != null) {
                if (DOMUtil.GetLocalName(annoElem).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    // when annotation is found, we add it to the annotation list of the enclosing element directly
                    element.AddAnnotation(TraverseAnnotationDecl(annoElem, attrValues, false, schemaDoc));
                    annoElem = DOMUtil.GetNextSiblingElement(annoElem);
                } else {
                    ReportSchemaError("s4s-elt-must-match.1", new object [] {icElem.LocalName, "(annotation?)", DOMUtil.GetLocalName(annoElem)}, annoElem);
                    return;
                }
                if (annoElem != null) {
                    ReportSchemaError("s4s-elt-must-match.1", new object [] {icElem.LocalName, "(annotation?)", DOMUtil.GetLocalName(annoElem)}, annoElem);
                    return;
                }
            } else {
                string text = DOMUtil.GetSyntheticAnnotation(icElem);
                if (text != null) {
                    element.AddAnnotation(TraverseSyntheticAnnotation(icElem, text, attrValues, false, schemaDoc));
                }
            }

            // Add the annotations of the ic to the enclosing element
            /*XSObjectListImpl annotationsList = (XSObjectListImpl)referredIc.getAnnotations();
            if (annotationsList != XSObjectListImpl.EMPTY_LIST) {
                // copy the ic annotations into the enclosing element
                for (int i=0; i<annotationsList.getLength(); i++) {
                    element.addAnnotation((XSAnnotation)annotationsList.item(i));
                }
            }*/

            // add ic reference to element decl
            // and stuff this in the grammar
            grammar.AddIDConstraintDecl(element, referredIc);

            // and put back attributes
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
        }

        // traverseIdentityConstraintReferral(Element, XSElementDecl, XSDocumentInfo, SchemaGrammar)
    }
}
