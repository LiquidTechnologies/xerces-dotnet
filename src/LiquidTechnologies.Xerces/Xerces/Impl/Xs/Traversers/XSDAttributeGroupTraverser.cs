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
// (org/apache/xerces/impl/xs/traversers/XSDAttributeGroupTraverser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The attribute group definition schema component traverser.
    ///
    /// &lt;attributeGroup
    ///   id = ID
    ///   name = NCName
    ///   ref = QName
    ///   {any attributes with non-schema namespace . . .}&gt;
    ///   Content: (annotation?, ((attribute | attributeGroup)*, anyAttribute?))
    /// &lt;/attributeGroup&gt;
    /// </summary>
    internal class XSDAttributeGroupTraverser : XSDAbstractTraverser
    {
        internal XSDAttributeGroupTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        internal virtual XSAttributeGroupDecl TraverseLocal(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking for elmNode declared locally
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, false, schemaDoc);

            // get attribute
            QName   refAttr = (QName)   attrValues[XSAttributeChecker.ATTIDX_REF];

            XSAttributeGroupDecl attrGrp = null;

            // ref should be here.
            if (refAttr == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{"attributeGroup (local)", "ref"}, elmNode);
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return null;
            }

            // get global decl
            attrGrp = (XSAttributeGroupDecl)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.ATTRIBUTEGROUP_TYPE, refAttr, elmNode);

            // no children are allowed here except annotation, which is optional.
            Element child = DOMUtil.GetFirstChildElement(elmNode);
            if (child != null) {
                string childName = DOMUtil.GetLocalName(child);
                if (childName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                    child = DOMUtil.GetNextSiblingElement(child);
                } else {
                    string text = DOMUtil.GetSyntheticAnnotation(child);
                    if (text != null) {
                        TraverseSyntheticAnnotation(child, text, attrValues, false, schemaDoc);
                    }
                }

                if (child != null) {
                    object[] args = new object [] {refAttr.rawname, "(annotation?)", DOMUtil.GetLocalName(child)};
                    ReportSchemaError("s4s-elt-must-match.1", args, child);
                }
            } // if

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
            return attrGrp;
        }

        // traverseLocal
        internal virtual XSAttributeGroupDecl TraverseGlobal(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            XSAttributeGroupDecl attrGrp = new XSAttributeGroupDecl();

            // General Attribute Checking for elmNode declared globally
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, true, schemaDoc);

            string  nameAttr   = (string) attrValues[XSAttributeChecker.ATTIDX_NAME];

            // global declaration must have a name
            if (nameAttr == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{"attributeGroup (global)", "name"}, elmNode);
                nameAttr = NO_NAME;
            }

            attrGrp.fName = nameAttr;
            attrGrp.fTargetNamespace = schemaDoc.fTargetNamespace;

            // check the content
            Element child = DOMUtil.GetFirstChildElement(elmNode);
            XSAnnotationImpl annotation = null;

            if (child!=null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                child = DOMUtil.GetNextSiblingElement(child);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(elmNode);
                if (text != null) {
                    annotation = TraverseSyntheticAnnotation(elmNode, text, attrValues, false, schemaDoc);
                }
            }

            // Traverse the attribute and attribute group elements and fill in the
            // attributeGroup structure

            Element nextNode = TraverseAttrsAndAttrGrps(child, attrGrp, schemaDoc, grammar,attrGrp);
            if (nextNode!=null) {
                // An invalid element was found...
                object[] args = new object [] {nameAttr, "(annotation?, ((attribute | attributeGroup)*, anyAttribute?))", DOMUtil.GetLocalName(nextNode)};
                ReportSchemaError("s4s-elt-must-match.1", args, nextNode);
            }

            if (nameAttr.Equals(NO_NAME, StringComparison.Ordinal)) {
                // if a global group doesn't have a name, then don't add it.
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return null;
            }

            // Remove prohibited attributes from the set
            attrGrp.RemoveProhibitedAttrs();

            // check for restricted redefine:
            XSAttributeGroupDecl redefinedAttrGrp = (XSAttributeGroupDecl)fSchemaHandler.GetGrpOrAttrGrpRedefinedByRestriction(
                    XSDHandler.ATTRIBUTEGROUP_TYPE,
                    new QName(XMLSymbols.EMPTY_STRING, nameAttr, nameAttr, schemaDoc.fTargetNamespace),
                    schemaDoc, elmNode);
            if(redefinedAttrGrp != null) {
                object[] errArgs = attrGrp.ValidRestrictionOf(nameAttr, redefinedAttrGrp, fSchemaHandler.fXSConstraints);
                if (errArgs != null) {
                    ReportSchemaError((string)errArgs[errArgs.Length-1], errArgs, child);
                    ReportSchemaError("src-redefine.7.2.2", new object [] {nameAttr, errArgs[errArgs.Length-1]}, child);
                }
            }

            XSObjectList annotations;
            if (annotation != null) {
                annotations = new XSObjectListImpl();
                ((XSObjectListImpl)annotations).AddXSObject(annotation);
            } else {
                annotations = XSObjectListImpl.EMPTY_LIST;
            }

            attrGrp.fAnnotations = annotations;

            // make an entry in global declarations.
            if (grammar.GetGlobalAttributeGroupDecl(attrGrp.fName) == null ||
                DOMUtil.GetLocalName(DOMUtil.GetParent(elmNode)).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                grammar.AddGlobalAttributeGroupDecl(attrGrp);
            }

            // also add it to extended map
            string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
            XSAttributeGroupDecl attrGrp2 = grammar.GetGlobalAttributeGroupDecl(attrGrp.fName, loc);
            if (attrGrp2 == null) {
                grammar.AddGlobalAttributeGroupDecl(attrGrp, loc);
            }

            // handle duplicates
            if (fSchemaHandler.fTolerateDuplicates) {
                if (attrGrp2 != null) {
                    attrGrp = attrGrp2;
                }
                fSchemaHandler.AddGlobalAttributeGroupDecl(attrGrp);
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
            return attrGrp;
        }

        // traverseGlobal
    }
}
