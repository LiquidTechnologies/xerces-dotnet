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
// (org/apache/xerces/impl/xs/traversers/XSDElementTraverser.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The element declaration schema component traverser.
    /// <element
    ///   abstract = boolean : false
    ///   block = (#all | List of (extension | restriction | substitution))
    ///   default = string
    ///   final = (#all | List of (extension | restriction))
    ///   fixed = string
    ///   form = (qualified | unqualified)
    ///   id = ID
    ///   maxOccurs = (nonNegativeInteger | unbounded)  : 1
    ///   minOccurs = nonNegativeInteger : 1
    ///   name = NCName
    ///   nillable = boolean : false
    ///   ref = QName
    ///   substitutionGroup = QName
    ///   type = QName
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?, ((simpleType | complexType)?, alternative*, (unique | key | keyref)*))
    /// </element>
    /// </summary>
    internal class XSDElementTraverser : XSDAbstractTraverser
    {
        protected internal readonly XSElementDecl fTempElementDecl = new XSElementDecl();

        // this controls what happens when a local element is encountered.
        // We may not encounter all local elements when first parsing.
        internal bool fDeferTraversingLocalElements;

        internal XSDElementTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        /// <summary>
        /// Traverse a locally declared element (or an element reference).
        ///
        /// To handle the recursive cases efficiently, we delay the traversal
        /// and return an empty particle node. We'll fill in this particle node
        /// later after we've done with all the global declarations.
        /// This method causes a number of data structures in the schema handler to be filled in.
        /// </summary>
        /// <param name="elmDecl"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns>the particle</returns>
        internal virtual XSParticleDecl TraverseLocal(Element elmDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, int allContextFlags, XSObject parent)
        {

            XSParticleDecl particle = null;
            if (fSchemaHandler.fDeclPool !=null) {
                particle = fSchemaHandler.fDeclPool.ParticleDecl;
            } else {
                particle = new XSParticleDecl();
            }
            if (fDeferTraversingLocalElements) {
                // The only thing we care about now is whether this element has
                // minOccurs=0. This affects (if the element appears in a complex
                // type) whether a type has emptiable content.
                particle.fType = XSParticleDecl.PARTICLE_ELEMENT;
                Attr attr = elmDecl.GetAttributeNode(SchemaSymbols.ATT_MINOCCURS);
                if (attr != null) {
                    string min = attr.Value;
                    try {
                        int m = JavaInteger.ParseInt(XMLChar.Trim(min));
                        if (m >= 0)
                            particle.fMinOccurs = m;
                    }
                    catch (FormatException) {
                    }
                }
                fSchemaHandler.FillInLocalElemInfo(elmDecl, schemaDoc, allContextFlags, parent, particle);
            } else {
                TraverseLocal(particle, elmDecl, schemaDoc, grammar, allContextFlags, parent, null);
                // If it's an empty particle, return null.
                if (particle.fType == XSParticleDecl.PARTICLE_EMPTY)
                    particle = null;
            }

            return particle;
        }

        /// <summary>
        /// Traverse a locally declared element (or an element reference).
        ///
        /// This is the real traversal method. It's called after we've done with
        /// all the global declarations.
        /// </summary>
        /// <param name="index"></param>
        protected internal virtual void TraverseLocal(XSParticleDecl particle, Element elmDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, int allContextFlags, XSObject parent, string[] localNSDecls)
        {

            if (localNSDecls != null) {
                schemaDoc.fNamespaceSupport.SetEffectiveContext(localNSDecls);
            }

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(elmDecl, false, schemaDoc);

            QName refAtt = (QName) attrValues[XSAttributeChecker.ATTIDX_REF];
            XInt  minAtt = (XInt)  attrValues[XSAttributeChecker.ATTIDX_MINOCCURS];
            XInt  maxAtt = (XInt)  attrValues[XSAttributeChecker.ATTIDX_MAXOCCURS];

            XSElementDecl element = null;
            XSAnnotationImpl annotation = null;
            if (elmDecl.GetAttributeNode(SchemaSymbols.ATT_REF) != null) {
                if (refAtt != null) {
                    element = (XSElementDecl)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.ELEMENT_TYPE, refAtt, elmDecl);

                    Element child = DOMUtil.GetFirstChildElement(elmDecl);
                    if (child != null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(elmDecl);
                        if (text != null) {
                            annotation = TraverseSyntheticAnnotation(elmDecl, text, attrValues, false, schemaDoc);
                        }
                    }
                    // Element Declaration Representation OK
                    // 2 If the item's parent is not <schema>, then all of the following must be true:
                    // 2.1 One of ref or name must be present, but not both.
                    // 2.2 If ref is present, then all of <complexType>, <simpleType>, <key>, <keyref>, <unique>, nillable, default, fixed, form, block and type must be absent, i.e. only minOccurs, maxOccurs, id are allowed in addition to ref, along with <annotation>.
                    if (child != null) {
                        ReportSchemaError("src-element.2.2", new object[]{refAtt.rawname, DOMUtil.GetLocalName(child)}, child);
                    }
                } else {
                    element = null;
                }
            } else {
                element = TraverseNamedElement(elmDecl, attrValues, schemaDoc, grammar, false, parent);
            }

            particle.fMinOccurs = minAtt.IntValue();
            particle.fMaxOccurs = maxAtt.IntValue();
            if (element != null) {
                particle.fType = XSParticleDecl.PARTICLE_ELEMENT;
                particle.fValue = element;
            }
            else {
                particle.fType = XSParticleDecl.PARTICLE_EMPTY;
            }
            if (refAtt != null) {
                XSObjectList annotations;
                if (annotation != null) {
                    annotations = new XSObjectListImpl();
                    ((XSObjectListImpl) annotations).AddXSObject(annotation);
                } else {
                    annotations = XSObjectListImpl.EMPTY_LIST;
                }
                particle.fAnnotations = annotations;
            } else {
                particle.fAnnotations = ((element != null) ? element.fAnnotations
                        : XSObjectListImpl.EMPTY_LIST);
            }
            long? defaultVals = (long?)attrValues[XSAttributeChecker.ATTIDX_FROMDEFAULT];
            CheckOccurrences(particle, SchemaSymbols.ELT_ELEMENT,
                    (Element)elmDecl.ParentNode, allContextFlags,
                    defaultVals.Value);

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
        }

        /// <summary>Traverse a globally declared element.</summary>
        /// <param name="elmDecl"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns>the element declaration</returns>
        internal virtual XSElementDecl TraverseGlobal(Element elmDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking'

            object[] attrValues = fAttrChecker.CheckAttributes(elmDecl, true, schemaDoc);
            XSElementDecl element = TraverseNamedElement(elmDecl, attrValues, schemaDoc, grammar, true, null);
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
            return element;
        }

        /// <summary>Traverse a globally declared element.</summary>
        /// <param name="elmDecl"></param>
        /// <param name="attrValues"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <param name="isGlobal"></param>
        /// <returns>the element declaration</returns>
        internal virtual XSElementDecl TraverseNamedElement(Element elmDecl, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar, bool isGlobal, XSObject parent)
        {

                    bool? abstractAtt  = (bool?) attrValues[XSAttributeChecker.ATTIDX_ABSTRACT];
                    XInt    blockAtt     = (XInt)    attrValues[XSAttributeChecker.ATTIDX_BLOCK];
                    string  defaultAtt   = (string)  attrValues[XSAttributeChecker.ATTIDX_DEFAULT];
                    XInt    finalAtt     = (XInt)    attrValues[XSAttributeChecker.ATTIDX_FINAL];
                    string  fixedAtt     = (string)  attrValues[XSAttributeChecker.ATTIDX_FIXED];
                    XInt    formAtt      = (XInt)    attrValues[XSAttributeChecker.ATTIDX_FORM];
                    string  nameAtt      = (string)  attrValues[XSAttributeChecker.ATTIDX_NAME];
                    bool? nillableAtt  = (bool?) attrValues[XSAttributeChecker.ATTIDX_NILLABLE];
                    ArrayList  subGroupAtt  = (ArrayList)  attrValues[XSAttributeChecker.ATTIDX_SUBSGROUP];
                    string  targetNsAtt  = (string)  attrValues[XSAttributeChecker.ATTIDX_TARGETNAMESPACE];
                    QName   typeAtt      = (QName)   attrValues[XSAttributeChecker.ATTIDX_TYPE];

                    // Step 1: get declaration information

                    XSElementDecl element = null;
                    if (fSchemaHandler.fDeclPool !=null) {
                        element = fSchemaHandler.fDeclPool.ElementDecl;
                    } else {
                        element = new XSElementDecl();
                    }
                    // get 'name'
                    if (nameAtt != null)
                        element.fName = fSymbolTable.AddSymbol(nameAtt);

                    // get 'target namespace'
                    if (isGlobal) {
                        element.fTargetNamespace = schemaDoc.fTargetNamespace;
                        element.SetIsGlobal();
                    }
                    else {
                        // Sanity check, parent should not be null
                        if (parent != null) {
                            if (parent is XSComplexTypeDecl || fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                                element.SetIsLocal(parent);
                            }
                        }

                        if (targetNsAtt!=null) {
                            // XML Schema 1.1, set the target namespace to be the value of the targetNamespace attribute if one is defined
                            targetNsAtt = fSymbolTable.AddSymbol(targetNsAtt);
                            element.fTargetNamespace = targetNsAtt;
                        } else if (formAtt != null) {
                            if (formAtt.IntValue() == SchemaSymbols.FORM_QUALIFIED)
                                element.fTargetNamespace = schemaDoc.fTargetNamespace;
                            else
                                element.fTargetNamespace = null;
                        } else if (schemaDoc.fAreLocalElementsQualified) {
                            element.fTargetNamespace = schemaDoc.fTargetNamespace;
                        } else {
                            element.fTargetNamespace = null;
                        }
                    }

                    // get 'block', 'final', 'nillable', 'abstract'
                    element.fBlock = blockAtt == null ? schemaDoc.fBlockDefault : blockAtt.ShortValue();
                    element.fFinal = finalAtt == null ? schemaDoc.fFinalDefault : finalAtt.ShortValue();
                    // discard valid Block/Final 'Default' values that are invalid for Block/Final
                    element.fBlock &= (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION | XSConstants.DERIVATION_SUBSTITUTION);
                    element.fFinal &= (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION);

                    if (nillableAtt.Value)
                        element.SetIsNillable();
                    if (abstractAtt != null && abstractAtt.Value)
                        element.SetIsAbstract();

                    // get 'value constraint'
                    if (fixedAtt != null) {
                        element.fDefault = new ValidatedInfo();
                        element.fDefault.normalizedValue = fixedAtt;
                        element.ConstraintType = XSConstants.VC_FIXED;
                    } else if (defaultAtt != null) {
                        element.fDefault = new ValidatedInfo();
                        element.fDefault.normalizedValue = defaultAtt;
                        element.ConstraintType = XSConstants.VC_DEFAULT;
                    } else {
                        element.ConstraintType = XSConstants.VC_NONE;
                    }

                    // get 'substitutionGroup affiliation'
                    if (subGroupAtt != null && !subGroupAtt.JavaIsEmpty()) {
                        ArrayList elemDecl = new ArrayList();
                        for (int i=0; i<subGroupAtt.Count; i++) {
                            QName subGroup = (QName)subGroupAtt[i];

                            // returns null if element is already parsed
                            XSElementDecl globalDecl = (XSElementDecl)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.ELEMENT_TYPE, subGroup, elmDecl);
                            if (globalDecl != null) {
                                elemDecl.Add(globalDecl);
                            }
                        }

                        int validSubgroupElemDeclSize = elemDecl.Count;
                        if (validSubgroupElemDeclSize > 0) {
                            element.fSubGroup = (XSElementDecl[])elemDecl.ToArray(typeof(XSElementDecl));
                        }
                    }

                    // get 'annotation'
                    Element child = DOMUtil.GetFirstChildElement(elmDecl);
                    XSAnnotationImpl annotation = null;
                    if(child != null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(elmDecl);
                        if (text != null) {
                            annotation = TraverseSyntheticAnnotation(elmDecl, text, attrValues, false, schemaDoc);
                        }
                    }

                    XSObjectList annotations;
                    if (annotation != null) {
                        annotations = new XSObjectListImpl();
                        ((XSObjectListImpl)annotations).AddXSObject(annotation);
                    } else {
                        annotations = XSObjectListImpl.EMPTY_LIST;
                    }
                    element.fAnnotations = annotations;

                    // get 'type definition'
                    XSTypeDefinition elementType = null;
                    bool haveAnonType = false;

                    // Handle Anonymous type if there is one
                    if (child != null) {
                        string childName = DOMUtil.GetLocalName(child);

                        if (childName.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) {
                            elementType = fSchemaHandler.fComplexTypeTraverser.TraverseLocal(child, schemaDoc, grammar, element);
                            haveAnonType = true;
                            child = DOMUtil.GetNextSiblingElement(child);
                        }
                        else if (childName.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)) {
                            elementType = fSchemaHandler.fSimpleTypeTraverser.TraverseLocal(child, schemaDoc, grammar, element);
                            haveAnonType = true;
                            child = DOMUtil.GetNextSiblingElement(child);
                        }
                    }

                    // Handler type attribute
                    if (elementType == null && typeAtt != null) {
                        elementType = (XSTypeDefinition)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.TYPEDECL_TYPE, typeAtt, elmDecl);
                        if (elementType == null) {
                            element.fUnresolvedTypeName = typeAtt;
                        }
                    }

                    // Get it from the substitutionGroup declaration
                    if (elementType == null && element.fSubGroup != null) {
                        elementType = element.fSubGroup[0].fType;
                    }

                    if (elementType == null) {
                        elementType = SchemaGrammar.GetXSAnyType(fSchemaHandler.fSchemaVersion);
                    }

                    element.fType = elementType;

                    // get 'identity constraint'

                    // see if there's something here; it had better be key, keyref or unique.
                    if (child != null) {
                        string childName = DOMUtil.GetLocalName(child);

                        // if XML Schema 1.1, check for alternative types first
                        if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                            while (childName.Equals(SchemaSymbols.ELT_ALTERNATIVE, StringComparison.Ordinal)) {
                                fSchemaHandler.fTypeAlternativeTraverser.Traverse(child, element, schemaDoc, grammar);
                                child = DOMUtil.GetNextSiblingElement(child);
                                if (child != null) {
                                    childName = DOMUtil.GetLocalName(child);
                                }
                                else {
                                    if (!element.IsTypeTableOK) {
                                        ReportSchemaError("src-element.5", new object[]{nameAtt}, elmDecl);
                                    }
                                    element.SetDefaultTypeDefinition();
                                    if (element.DefaultTypeDefinition != null) {
                                        element.DefaultTypeDefinition.NamespaceContext = new NamespaceSupport(schemaDoc.fNamespaceSupport);
                                    }
                                    break;
                                }
                            }
                        }

                        while (child != null &&
                                (childName.Equals(SchemaSymbols.ELT_KEY, StringComparison.Ordinal) ||
                                        childName.Equals(SchemaSymbols.ELT_KEYREF, StringComparison.Ordinal) ||
                                        childName.Equals(SchemaSymbols.ELT_UNIQUE, StringComparison.Ordinal))) {

                            // if the identity constraint contains the ref attribute,
                            // defer traversal until all the named identity constraints have been traversed
                            if (DOMUtil.GetAttr(child, SchemaSymbols.ATT_REF) != null) {
                                fSchemaHandler.StoreIdentityConstraintReferral(child, schemaDoc, element);
                            }
                            else if (childName.Equals(SchemaSymbols.ELT_KEY, StringComparison.Ordinal) ||
                                    childName.Equals(SchemaSymbols.ELT_UNIQUE, StringComparison.Ordinal)) {
                                // need to set <key>/<unique> to hidden before traversing it,
                                // because it has global scope
                                DOMUtil.SetHidden(child, fSchemaHandler.fHiddenNodes);
                                fSchemaHandler.fUniqueOrKeyTraverser.Traverse(child, element, schemaDoc, grammar);
                                if(DOMUtil.GetAttrValue(child, SchemaSymbols.ATT_NAME).Length != 0 ) {
                                    fSchemaHandler.CheckForDuplicateNames(
                                            (schemaDoc.fTargetNamespace == null) ? ","+DOMUtil.GetAttrValue(child, SchemaSymbols.ATT_NAME)
                                                    : schemaDoc.fTargetNamespace+","+ DOMUtil.GetAttrValue(child, SchemaSymbols.ATT_NAME),
                                                    XSDHandler.ATTRIBUTE_TYPE, fSchemaHandler.IDRegistry, fSchemaHandler.IDRegistry_sub,
                                                    child, schemaDoc);
                                }
                            } else if (childName.Equals(SchemaSymbols.ELT_KEYREF, StringComparison.Ordinal)) {
                                fSchemaHandler.StoreKeyRef(child, schemaDoc, element);
                            }
                            child = DOMUtil.GetNextSiblingElement(child);
                            if (child != null) {
                                childName = DOMUtil.GetLocalName(child);
                            }
                        }
                    }

                    // Step 3: check against schema for schemas

                    // required attributes
                    if (nameAtt == null) {
                        if (isGlobal)
                            ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_ELEMENT, SchemaSymbols.ATT_NAME}, elmDecl);
                        else
                            ReportSchemaError("src-element.2.1", null, elmDecl);
                        nameAtt = NO_NAME;
                    }

                    // element
                    if (child != null) {
                        if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                            ReportSchemaError("s4s-elt-must-match.1", new object[]{nameAtt, "(annotation?, (simpleType | complexType)?, alternative*, (unique | key | keyref)*))", DOMUtil.GetLocalName(child)}, child);
                        }
                        else {
                            ReportSchemaError("s4s-elt-must-match.1", new object[]{nameAtt, "(annotation?, (simpleType | complexType)?, (unique | key | keyref)*))", DOMUtil.GetLocalName(child)}, child);
                        }
                    }

                    // Step 4: check 3.3.3 constraints

                    // src-element

                    // 1 default and fixed must not both be present.
                    if (defaultAtt != null && fixedAtt != null) {
                        ReportSchemaError("src-element.1", new object[]{nameAtt}, elmDecl);
                    }

                    // 2 If the item's parent is not <schema>, then all of the following must be true:
                    // 2.1 One of ref or name must be present, but not both.
                    // This is checked in XSAttributeChecker

                    // 2.2 If ref is present, then all of <complexType>, <simpleType>, <key>, <keyref>, <unique>, nillable, default, fixed, form, block and type must be absent, i.e. only minOccurs, maxOccurs, id are allowed in addition to ref, along with <annotation>.
                    // Attributes are checked in XSAttributeChecker, elements are checked in "traverse" method

                    // 3 type and either <simpleType> or <complexType> are mutually exclusive.
                    if (haveAnonType && (typeAtt != null)) {
                        ReportSchemaError("src-element.3", new object[]{nameAtt}, elmDecl);
                    }

                    // 4 If the targetNamespace attribute is present, then all of the following are true:
                    if (targetNsAtt != null) {
                        // 4.2 The form attribute must not be present.
                        if (formAtt != null) {
                            ReportSchemaError("src-element.4.2", new object[] {nameAtt}, elmDecl);
                        }
                        // 4.3 If the ancestor <schema> does not have a targetNamespace [attribute] or its 'actual value' is different from the 'actual value' of targetNamespace of <attribute>:
                        string schemaTns = schemaDoc.fTargetNamespace;
                        if (schemaTns==null || targetNsAtt!=schemaTns) {
                            // 4.3.1 <element> must have <complexType> as an ancestor
                            if (parent==null || !(parent is XSComplexTypeDecl)) {
                                ReportSchemaError("src-element.4.3.1", new object[] {nameAtt}, elmDecl);
                            }
                            // 4.3.2 There must be a <restriction> ancestor between the <attribute> and the nearest <complexType> ancestor, and the 'actual value' of the base [attribute] of <restriction> does not 'match' the name of 'xs:anyType'.
                            else if ((((XSComplexTypeDecl)parent).DerivationMethod != XSConstants.DERIVATION_RESTRICTION) || (((XSComplexTypeDecl)parent).BaseType == SchemaGrammar.GetXSAnyType(fSchemaHandler.fSchemaVersion))) {
                                ReportSchemaError("src-element.4.3.2", new object[] {nameAtt}, elmDecl);
                            }
                        }
                    }

                    // Step 5: check 3.3.6 constraints
                    // check for NOTATION type
                    // Only for XML Schema 1.0
                    if (fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1) {
                        CheckNotationType(nameAtt, elementType, elmDecl);
                    }

                    // e-props-correct

                    // 2 If there is a {value constraint}, the canonical lexical representation of its value must be valid with respect to the {type definition} as defined in Element Default Valid (Immediate) (3.3.6).
                    if (element.fDefault != null) {
                        fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
                        fValidationState.DatatypeXMLVersion = schemaDoc.fDatatypeXMLVersion;
                        if (fSchemaHandler.fXSConstraints.ElementDefaultValidImmediate(element.fType, element.fDefault.normalizedValue, fValidationState, element.fDefault) == null) {
                            ReportSchemaError("e-props-correct.2", new object[]{nameAtt, element.fDefault.normalizedValue}, elmDecl);
                            element.fDefault = null;
                            element.ConstraintType = XSConstants.VC_NONE;
                        }
                    }

                    // 4 If there is an {substitution group affiliation}, the {type definition} of the element declaration must be validly derived from the {type definition} of the {substitution group affiliation}, given the value of the {substitution group exclusions} of the {substitution group affiliation}, as defined in Type Derivation OK (Complex) (3.4.6) (if the {type definition} is complex) or as defined in Type Derivation OK (Simple) (3.14.6) (if the {type definition} is simple).
                    if (element.fSubGroup != null) {
                        for (int i=0; i< element.fSubGroup.Length; i++) {
                            if (!fSchemaHandler.fXSConstraints.CheckTypeDerivationOk(element.fType, element.fSubGroup[i].fType, element.fSubGroup[i].fFinal)) {
                                ReportSchemaError("e-props-correct.4", new object[]{nameAtt, ((QName)subGroupAtt[i]).prefix +":"+((QName)subGroupAtt[i]).localpart}, elmDecl);
            //TODO: remove the subGroup from the list?????
                            }
                        }
                    }

                    // Only applies to XML Schema 1.0
                    //
                    // 5 If the {type definition} or {type definition}'s {content type} is or is derived from ID then there must not be a {value constraint}.
                    if (fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1 && element.fDefault != null) {
                        if ((elementType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE &&
                                ((XSSimpleType)elementType).IsIDType) ||
                                (elementType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE &&
                                        ((XSComplexTypeDecl)elementType).ContainsTypeID())) {
                            ReportSchemaError("e-props-correct.5", new object[]{element.fName}, elmDecl);
                            element.fDefault = null;
                            element.ConstraintType = XSConstants.VC_NONE;
                        }
                    }

                    // Element without a name. Return null.
                    if (element.fName == null)
                        return null;

                    // Step 5: register the element decl to the grammar
                    if (isGlobal) {
                        grammar.AddGlobalElementDeclAll(element);

                        if (grammar.GetGlobalElementDecl(element.fName) == null) {
                            grammar.AddGlobalElementDecl(element);
                        }

                        // we also add the element to the tolerate duplicates list as well
                        string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
                        XSElementDecl element2 = grammar.GetGlobalElementDecl(element.fName, loc);
                        if (element2 == null) {
                            grammar.AddGlobalElementDecl(element, loc);
                        }

                        // if we are tolerating duplicates, and we found a duplicate declaration
                        // use the duplicate one instead
                        if (fSchemaHandler.fTolerateDuplicates) {
                            if (element2 != null) {
                                element = element2;
                            }
                            fSchemaHandler.AddGlobalElementDecl(element);
                        }
                    }

                    return element;
        }

        internal override void Reset(SymbolTable symbolTable, bool validateAnnotations, CultureInfo locale)
        {
            base.Reset(symbolTable, validateAnnotations, locale);
            fDeferTraversingLocalElements = true;
        }

        // reset()
    }
}
