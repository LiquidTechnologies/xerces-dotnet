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
// (org/apache/xerces/impl/xs/traversers/XSDWildcardTraverser.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The wildcard schema component traverser.
    ///
    /// &lt;any
    ///   id = ID
    ///   maxOccurs = (nonNegativeInteger | unbounded)  : 1
    ///   minOccurs = nonNegativeInteger : 1
    ///   namespace = ((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )  : ##any
    ///   processContents = (lax | skip | strict) : strict
    ///   {any attributes with non-schema namespace . . .}&gt;
    ///   Content: (annotation?)
    /// &lt;/any&gt;
    ///
    /// &lt;anyAttribute
    ///   id = ID
    ///   namespace = ((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )  : ##any
    ///   processContents = (lax | skip | strict) : strict
    ///   {any attributes with non-schema namespace . . .}&gt;
    ///   Content: (annotation?)
    /// &lt;/anyAttribute&gt;
    /// </summary>
    internal class XSDWildcardTraverser : XSDAbstractTraverser
    {
        /// <summary>constructor</summary>
        /// <param name="handler"></param>
        /// <param name="errorReporter"></param>
        /// <param name="gAttrCheck"></param>
        internal XSDWildcardTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        /// <summary>Traverse &lt;any&gt;</summary>
        /// <param name="elmNode"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns>the wildcard node index</returns>
        internal virtual XSParticleDecl TraverseAny(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking for elmNode
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, false, schemaDoc);
            XSWildcardDecl wildcard = TraverseWildcardDecl(elmNode, attrValues, schemaDoc, grammar);

            // for <any>, need to create a new particle to reflect the min/max values
            XSParticleDecl particle = null;
            if (wildcard != null) {
                int min = ((XInt)attrValues[XSAttributeChecker.ATTIDX_MINOCCURS]).IntValue();
                int max = ((XInt)attrValues[XSAttributeChecker.ATTIDX_MAXOCCURS]).IntValue();
                if (max != 0) {
                    if (fSchemaHandler.fDeclPool !=null) {
                        particle = fSchemaHandler.fDeclPool.ParticleDecl;
                    } else {
                        particle = new XSParticleDecl();
                    }
                    particle.fType = XSParticleDecl.PARTICLE_WILDCARD;
                    particle.fValue = wildcard;
                    particle.fMinOccurs = min;
                    particle.fMaxOccurs = max;
                    particle.fAnnotations = wildcard.fAnnotations;
                }
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return particle;
        }

        /// <summary>Traverse &lt;anyAttribute&gt;</summary>
        /// <param name="elmNode"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns>the wildcard node index</returns>
        internal virtual XSWildcardDecl TraverseAnyAttribute(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking for elmNode
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, false, schemaDoc);
            XSWildcardDecl wildcard = TraverseWildcardDecl(elmNode, attrValues, schemaDoc, grammar);
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return wildcard;
        }

        /// <param name="elmNode"></param>
        /// <param name="attrValues"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns>the wildcard node index</returns>
        internal virtual XSWildcardDecl TraverseWildcardDecl(Element elmNode, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            //get all attributes
            XSWildcardDecl wildcard = new XSWildcardDecl();
            // namespace type
            XInt namespaceTypeAttr = (XInt) attrValues[XSAttributeChecker.ATTIDX_NAMESPACE];
            wildcard.fType = (namespaceTypeAttr != null) ? namespaceTypeAttr.ShortValue() : XSWildcardConstants.NSCONSTRAINT_ANY;
            // namespace list
            wildcard.fNamespaceList = (string[])attrValues[XSAttributeChecker.ATTIDX_NAMESPACE_LIST];
            // process contents
            XInt processContentsAttr = (XInt) attrValues[XSAttributeChecker.ATTIDX_PROCESSCONTENTS];
            wildcard.fProcessContents = processContentsAttr.ShortValue();

            // handle XML Schema 1.1 attributes
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                ProcessExtraAttributes(elmNode, attrValues, wildcard);
            }

            //check content
            Element child = DOMUtil.GetFirstChildElement(elmNode);
            XSAnnotationImpl annotation = null;
            if (child != null)
            {
                if (DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                    child = DOMUtil.GetNextSiblingElement(child);
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(elmNode);
                    if (text != null) {
                        annotation = TraverseSyntheticAnnotation(elmNode, text, attrValues, false, schemaDoc);
                    }
                }

                if (child != null) {
                    ReportSchemaError("s4s-elt-must-match.1", new object[]{"wildcard", "(annotation?)", DOMUtil.GetLocalName(child)}, elmNode);
                }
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
            wildcard.fAnnotations = annotations;

            return wildcard;
        }

        // traverseWildcardDecl
        private void ProcessExtraAttributes(Element elmNode, object[] attrValues, XSWildcardDecl wildcard)
        {

            // notNamespace
            string[] notNamespaceTypeAttr = (string[]) attrValues[XSAttributeChecker.ATTIDX_NOTNAMESPACE];
            if (notNamespaceTypeAttr != null) {
                XInt namespaceTypeAttr = (XInt) attrValues[XSAttributeChecker.ATTIDX_NAMESPACE];
                // 1 namespace and notNamespace must not both be present.
                if (namespaceTypeAttr != null) {
                    ReportSchemaError("src-wildcard.1", null, elmNode);
                }
                else {
                    wildcard.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                    wildcard.fNamespaceList = notNamespaceTypeAttr;

                    // 2 If {variety} is not, {namespaces} has at least one member.
                    if (notNamespaceTypeAttr.Length == 0) {
                        ReportSchemaError("wc-props-correct.2", null, elmNode);
                    }
                }
            }

            // notQName
            ArrayList notQNameAttr = (ArrayList) attrValues[XSAttributeChecker.ATTIDX_NOTQNAME];
            if (notQNameAttr != null && notQNameAttr.Count > 0) {
                // get disallowed names and keywords
                wildcard.fDisallowedNamesList = (QName[]) notQNameAttr[0];
                wildcard.fDisallowedDefined = ((bool?)notQNameAttr[1]).Value;
                wildcard.fDisallowedSibling = ((bool?)notQNameAttr[2]).Value;

                // 4 The namespace name of each QName member in {disallowed names} is allowed by
                //   the {namespace constraint}, as defined in Wildcard allows Namespace Name (3.10.4.3).
                for (int i=0; i<wildcard.fDisallowedNamesList.Length; i++) {
                    QName name = wildcard.fDisallowedNamesList[i];
                    if (!wildcard.AllowNamespace(name.uri)) {
                        ReportSchemaError("wc-props-correct.4", new object[] {name.uri, name.localpart}, elmNode);
                    }
                }
            }
        }
    }
}
