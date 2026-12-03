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
// (org/apache/xerces/impl/xs/traversers/XSDAbstractIDConstraintTraverser.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xpath;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Util;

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
                sXpath = new Selector.XPath(sText, fSymbolTable,
                        schemaDoc.fNamespaceSupport);
                Selector selector = new Selector(sXpath, ic);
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
                    Field.XPath fXpath = new Field.XPath(fText, fSymbolTable,
                            schemaDoc.fNamespaceSupport);
                    Field field = new Field(fXpath, ic);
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
    }
}
