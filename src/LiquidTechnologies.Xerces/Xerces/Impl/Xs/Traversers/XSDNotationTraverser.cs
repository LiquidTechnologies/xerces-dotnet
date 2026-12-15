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
// (org/apache/xerces/impl/xs/traversers/XSDNotationTraverser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The notation declaration schema component traverser.
    ///
    /// <notation
    ///   id = ID
    ///   name = NCName
    ///   public = anyURI
    ///   system = anyURI
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?)
    /// </notation>
    /// </summary>
    internal class XSDNotationTraverser : XSDAbstractTraverser
    {
        internal XSDNotationTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        internal virtual XSNotationDecl Traverse(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking for elmNode
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, true, schemaDoc);
            //get attributes
            string  nameAttr   = (string) attrValues[XSAttributeChecker.ATTIDX_NAME];

            string  publicAttr = (string) attrValues[XSAttributeChecker.ATTIDX_PUBLIC];
            string  systemAttr = (string) attrValues[XSAttributeChecker.ATTIDX_SYSTEM];
            if (nameAttr == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_NOTATION, SchemaSymbols.ATT_NAME}, elmNode);
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return null;
            }

            if (systemAttr == null && publicAttr == null) {
                ReportSchemaError("PublicSystemOnNotation", null, elmNode);
                publicAttr = "missing";
            }

            XSNotationDecl notation = new XSNotationDecl();
            notation.fName = nameAttr;
            notation.fTargetNamespace = schemaDoc.fTargetNamespace;
            notation.fPublicId = publicAttr;
            notation.fSystemId = systemAttr;

            //check content
            Element content = DOMUtil.GetFirstChildElement(elmNode);
            XSAnnotationImpl annotation = null;

            if (content != null && DOMUtil.GetLocalName(content).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                annotation = TraverseAnnotationDecl(content, attrValues, false, schemaDoc);
                content = DOMUtil.GetNextSiblingElement(content);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(elmNode);
                if (text != null) {
                    annotation = TraverseSyntheticAnnotation(elmNode, text, attrValues, false, schemaDoc);
                }
            }
            XSObjectList annotations;
            if (annotation != null) {
                annotations = new XSObjectListImpl();
                ((XSObjectListImpl) annotations).AddXSObject(annotation);
            } else {
                annotations = XSObjectListImpl.EMPTY_LIST;
            }
            notation.fAnnotations = annotations;
            if (content!=null){
                object[] args = new object [] {SchemaSymbols.ELT_NOTATION, "(annotation?)", DOMUtil.GetLocalName(content)};
                ReportSchemaError("s4s-elt-must-match.1", args, content);

            }
            if (grammar.GetGlobalNotationDecl(notation.fName) == null) {
                grammar.AddGlobalNotationDecl(notation);
            }

            // also add it to extended map
            string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
            XSNotationDecl notation2 = grammar.GetGlobalNotationDecl(notation.fName, loc);
            if (notation2 == null) {
                grammar.AddGlobalNotationDecl(notation, loc);
            }

            // handle duplicates
            if (fSchemaHandler.fTolerateDuplicates) {
                if (notation2 != null) {
                    notation = notation2;
                }
                fSchemaHandler.AddGlobalNotationDecl(notation);
            }
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return notation;
        }
    }
}
