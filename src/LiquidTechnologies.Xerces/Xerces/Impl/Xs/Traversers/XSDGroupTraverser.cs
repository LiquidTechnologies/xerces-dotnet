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
// (org/apache/xerces/impl/xs/traversers/XSDGroupTraverser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The model group schema component traverser.
    ///
    /// <group
    ///   name = NCName>
    ///   Content: (annotation?, (all | choice | sequence))
    /// </group>
    /// </summary>
    internal class XSDGroupTraverser : XSDAbstractParticleTraverser
    {
        internal XSDGroupTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        internal virtual XSParticleDecl TraverseLocal(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking for elmNode declared locally
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, false,
                    schemaDoc);
            QName refAttr = (QName) attrValues[XSAttributeChecker.ATTIDX_REF];
            XInt  minAttr = (XInt)  attrValues[XSAttributeChecker.ATTIDX_MINOCCURS];
            XInt  maxAttr = (XInt)  attrValues[XSAttributeChecker.ATTIDX_MAXOCCURS];

            XSGroupDecl group = null;

            // ref should be here.
            if (refAttr == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{"group (local)", "ref"}, elmNode);
            } else {
                // get global decl
                // index is a particle index.
                group = (XSGroupDecl)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.GROUP_TYPE, refAttr, elmNode);
            }

            XSAnnotationImpl annotation = null;
            // no children other than "annotation?" are allowed
            Element child = DOMUtil.GetFirstChildElement(elmNode);
            if (child != null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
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
                ReportSchemaError("s4s-elt-must-match.1", new object[]{"group (local)", "(annotation?)", DOMUtil.GetLocalName(elmNode)}, elmNode);
            }

            int minOccurs = minAttr.IntValue();
            int maxOccurs = maxAttr.IntValue();

            XSParticleDecl particle = null;

            // not empty group, not empty particle
            if (group != null && group.fModelGroup != null &&
                    !(minOccurs == 0 && maxOccurs == 0)) {
                // create a particle to contain this model group
                if (fSchemaHandler.fDeclPool != null) {
                    particle = fSchemaHandler.fDeclPool.ParticleDecl;
                } else {
                    particle = new XSParticleDecl();
                }
                particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
                particle.fValue = group.fModelGroup;
                particle.fMinOccurs = minOccurs;
                particle.fMaxOccurs = maxOccurs;
                if (group.fModelGroup.fCompositor == XSModelGroupImpl.MODELGROUP_ALL) {
                    long? defaultVals = (long?)attrValues[XSAttributeChecker.ATTIDX_FROMDEFAULT];
                    particle = CheckOccurrences(particle, SchemaSymbols.ELT_GROUP,
                            (Element)elmNode.ParentNode, GROUP_REF_WITH_ALL,
                            defaultVals.Value);
                }
                if (refAttr != null) {
                    XSObjectList annotations;
                    if (annotation != null) {
                        annotations = new XSObjectListImpl();
                        ((XSObjectListImpl) annotations).AddXSObject(annotation);
                    } else {
                        annotations = XSObjectListImpl.EMPTY_LIST;
                    }
                    particle.fAnnotations = annotations;
                } else {
                    particle.fAnnotations = group.fAnnotations;
                }
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return particle;
        }

        // traverseLocal
        internal virtual XSGroupDecl TraverseGlobal(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking for elmNode declared globally
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, true,
                    schemaDoc);
            string  strNameAttr = (string)  attrValues[XSAttributeChecker.ATTIDX_NAME];

            // must have a name
            if (strNameAttr == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{"group (global)", "name"}, elmNode);
            }

            // Create the group defi up-front, so it can be passed
            // to the traversal methods
            XSGroupDecl group = new XSGroupDecl();
            XSParticleDecl particle = null;

            // must have at least one child
            Element l_elmChild = DOMUtil.GetFirstChildElement(elmNode);
            XSAnnotationImpl annotation = null;
            if (l_elmChild == null) {
                ReportSchemaError("s4s-elt-must-match.2",
                        new object[]{"group (global)", "(annotation?, (all | choice | sequence))"},
                        elmNode);
            } else {
                string childName = l_elmChild.LocalName;
                if (childName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    annotation = TraverseAnnotationDecl(l_elmChild, attrValues, true, schemaDoc);
                    l_elmChild = DOMUtil.GetNextSiblingElement(l_elmChild);
                    if (l_elmChild != null)
                        childName = l_elmChild.LocalName;
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(elmNode);
                    if (text != null) {
                        annotation = TraverseSyntheticAnnotation(elmNode, text, attrValues, false, schemaDoc);
                    }
                }

                if (l_elmChild == null) {
                    ReportSchemaError("s4s-elt-must-match.2",
                            new object[]{"group (global)", "(annotation?, (all | choice | sequence))"},
                            elmNode);
                } else if (childName.Equals(SchemaSymbols.ELT_ALL, StringComparison.Ordinal)) {
                    particle = TraverseAll(l_elmChild, schemaDoc, grammar, CHILD_OF_GROUP, group);
                } else if (childName.Equals(SchemaSymbols.ELT_CHOICE, StringComparison.Ordinal)) {
                    particle = TraverseChoice(l_elmChild, schemaDoc, grammar, CHILD_OF_GROUP, group);
                } else if (childName.Equals(SchemaSymbols.ELT_SEQUENCE, StringComparison.Ordinal)) {
                    particle = TraverseSequence(l_elmChild, schemaDoc, grammar, CHILD_OF_GROUP, group);
                } else {
                    ReportSchemaError("s4s-elt-must-match.1",
                            new object[]{"group (global)", "(annotation?, (all | choice | sequence))", DOMUtil.GetLocalName(l_elmChild)},
                            l_elmChild);
                }

                if (l_elmChild != null &&
                        DOMUtil.GetNextSiblingElement(l_elmChild) != null) {
                    ReportSchemaError("s4s-elt-must-match.1",
                            new object[]{"group (global)", "(annotation?, (all | choice | sequence))",
                            DOMUtil.GetLocalName(DOMUtil.GetNextSiblingElement(l_elmChild))},
                            DOMUtil.GetNextSiblingElement(l_elmChild));
                }
            }

            // add global group declaration to the grammar
            if (strNameAttr != null) {
                group.fName = strNameAttr;
                group.fTargetNamespace = schemaDoc.fTargetNamespace;
                if (particle == null) {
                    particle = XSConstraints.GetEmptySequence();
                }
                group.fModelGroup = (XSModelGroupImpl)particle.fValue;
                XSObjectList annotations;
                if (annotation != null) {
                    annotations = new XSObjectListImpl();
                    ((XSObjectListImpl) annotations).AddXSObject(annotation);
                } else {
                    annotations = XSObjectListImpl.EMPTY_LIST;
                }
                group.fAnnotations = annotations;

                // Add group declaration to grammar
                if (grammar.GetGlobalGroupDecl(group.fName) == null ||
                    DOMUtil.GetLocalName(DOMUtil.GetParent(elmNode)).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                    grammar.AddGlobalGroupDecl(group);
                }

                // also add it to extended map
                string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
                XSGroupDecl group2 = grammar.GetGlobalGroupDecl(group.fName, loc);
                if (group2 == null) {
                    grammar.AddGlobalGroupDecl(group, loc);
                }

                // handle duplicates
                if (fSchemaHandler.fTolerateDuplicates) {
                    if (group2 != null) {
                        group = group2;
                    }
                    fSchemaHandler.AddGlobalGroupDecl(group);
                }
            }
            else {
                // name attribute is not there, don't return this group.
                group = null;
            }

            if (group != null) {
                // store groups redefined by restriction in the grammar so
                // that we can get at them at full-schema-checking time.
                object redefinedGrp = fSchemaHandler.GetGrpOrAttrGrpRedefinedByRestriction(XSDHandler.GROUP_TYPE,
                        new QName(XMLSymbols.EMPTY_STRING, strNameAttr, strNameAttr, schemaDoc.fTargetNamespace),
                        schemaDoc, elmNode);
                if (redefinedGrp != null) {
                    // store in grammar
                    grammar.AddRedefinedGroupDecl(group, (XSGroupDecl)redefinedGrp,
                            fSchemaHandler.Element2Locator(elmNode));
                }
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return group;
        }

        // traverseGlobal
    }
}
