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
// (org/apache/xerces/impl/xs/traversers/XSDAttributeTraverser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The attribute declaration schema component traverser.
    ///
    /// &lt;attribute
    ///   default = string
    ///   fixed = string
    ///   form = (qualified | unqualified)
    ///   id = ID
    ///   name = NCName
    ///   ref = QName
    ///   type = QName
    ///   use = (optional | prohibited | required) : optional
    ///   inheritable = boolean
    ///   {any attributes with non-schema namespace . . .}&gt;
    ///   Content: (annotation?, (simpleType?))
    /// &lt;/attribute&gt;
    /// </summary>
    internal class XSDAttributeTraverser : XSDAbstractTraverser
    {
        public XSDAttributeTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        protected internal virtual XSAttributeUseImpl TraverseLocal(Element attrDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, XSObject enclosingParent)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(attrDecl, false, schemaDoc);

            string defaultAtt = (string) attrValues[XSAttributeChecker.ATTIDX_DEFAULT];
            string fixedAtt   = (string) attrValues[XSAttributeChecker.ATTIDX_FIXED];
            string nameAtt    = (string) attrValues[XSAttributeChecker.ATTIDX_NAME];
            QName  refAtt     = (QName)  attrValues[XSAttributeChecker.ATTIDX_REF];
            XInt   useAtt     = (XInt)   attrValues[XSAttributeChecker.ATTIDX_USE];
            bool? inheritableAtt = (bool?) attrValues[XSAttributeChecker.ATTIDX_INHERITABLE];

            // get 'attribute declaration'
            XSAttributeDecl attribute = null;
            XSAnnotationImpl annotation = null;
            if (attrDecl.GetAttributeNode(SchemaSymbols.ATT_REF) != null) {
                if (refAtt != null) {
                    attribute = (XSAttributeDecl)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.ATTRIBUTE_TYPE, refAtt, attrDecl);

                    Element child = DOMUtil.GetFirstChildElement(attrDecl);
                    if (child != null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(attrDecl);
                        if (text != null) {
                            annotation = TraverseSyntheticAnnotation(attrDecl, text, attrValues, false, schemaDoc);
                        }
                    }

                    if (child != null) {
                        ReportSchemaError("src-attribute.3.2", new object[]{refAtt.rawname}, child);
                    }
                    // for error reporting
                    nameAtt = refAtt.localpart;
                } else {
                    attribute = null;
                }
            } else {
                attribute = TraverseNamedAttr(attrDecl, attrValues, schemaDoc, grammar, false, enclosingParent);
            }

            // get 'value constraint'
            short consType = XSConstants.VC_NONE;
            if (defaultAtt != null) {
                consType = XSConstants.VC_DEFAULT;
            } else if (fixedAtt != null) {
                consType = XSConstants.VC_FIXED;
                defaultAtt = fixedAtt;
                fixedAtt = null;
            }

            XSAttributeUseImpl attrUse = null;
            if (attribute != null) {
                if (fSchemaHandler.fDeclPool !=null) {
                    attrUse = fSchemaHandler.fDeclPool.AttributeUse;
                } else {
                    attrUse = new XSAttributeUseImpl();
                }
                attrUse.fAttrDecl = attribute;
                attrUse.fUse = useAtt.ShortValue();
                attrUse.fConstraintType = consType;
                if (defaultAtt != null) {
                    attrUse.fDefault = new ValidatedInfo();
                    attrUse.fDefault.normalizedValue = defaultAtt;
                }

                if (fSchemaHandler.fSchemaVersion >= Constants.SCHEMA_VERSION_1_1) {
                    if (attrDecl.GetAttributeNode(SchemaSymbols.ATT_INHERITABLE) != null) {
                        attrUse.fInheritable = inheritableAtt.Value;
                    }
                    else {
                        attrUse.fInheritable = attribute.Inheritable;
                    }
                }
                else {
                    attrUse.fInheritable = false;
                }

                // Get the annotation associated with the local attr decl
                if (attrDecl.GetAttributeNode(SchemaSymbols.ATT_REF) == null) {
                    attrUse.fAnnotations = attribute.Annotations;
                } else {
                    XSObjectList annotations;
                    if (annotation != null) {
                        annotations = new XSObjectListImpl();
                        ((XSObjectListImpl) annotations).AddXSObject(annotation);
                    } else {
                        annotations = XSObjectListImpl.EMPTY_LIST;
                    }
                    attrUse.fAnnotations = annotations;
                }
            }

            //src-attribute

            // 1 default and fixed must not both be present.
            if (defaultAtt != null && fixedAtt != null) {
                ReportSchemaError("src-attribute.1", new object[]{nameAtt}, attrDecl);
            }

            // 2 If default and use are both present, use must have the actual value optional.
            if (consType == XSConstants.VC_DEFAULT &&
                    useAtt != null && useAtt.IntValue() != SchemaSymbols.USE_OPTIONAL) {
                ReportSchemaError("src-attribute.2", new object[]{nameAtt}, attrDecl);
                // Recover by honouring the default value
                attrUse.fUse = SchemaSymbols.USE_OPTIONAL;
            }

            // 5 If fixed and use are both present, use must not have the actual value prohibited
            if (consType == XSConstants.VC_FIXED &&
                    useAtt != null && useAtt.IntValue() == SchemaSymbols.USE_PROHIBITED && fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                ReportSchemaError("src-attribute.5", new object[]{nameAtt}, attrDecl);
                // Recover by honouring the default value
                attrUse.fUse = SchemaSymbols.USE_OPTIONAL;
            }

            // a-props-correct

            if (defaultAtt != null && attrUse != null) {
                // 2 if there is a {value constraint}, the canonical lexical representation of its value must be valid with respect to the {type definition} as defined in String Valid (3.14.4).
                fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
                fValidationState.DatatypeXMLVersion = schemaDoc.fDatatypeXMLVersion;
                try {
                    CheckDefaultValid(attrUse);
                }
                catch (InvalidDatatypeValueException ide) {
                    ReportSchemaError(ide.Key, ide.Args, attrDecl);
                    ReportSchemaError("a-props-correct.2", new object[]{nameAtt, defaultAtt}, attrDecl);
                    // Recover by removing the default value
                    attrUse.fDefault = null;
                    attrUse.fConstraintType = XSConstants.VC_NONE;
                }

                // 3 If the {type definition} is or is derived from ID then there must not be a {value constraint}.
                //
                // Only applies to XML Schema 1.0
                if (fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1 && ((XSSimpleType)attribute.TypeDefinition).IsIDType ) {
                    ReportSchemaError("a-props-correct.3", new object[]{nameAtt}, attrDecl);
                    // Recover by removing the default value
                    attrUse.fDefault = null;
                    attrUse.fConstraintType = XSConstants.VC_NONE;
                }

                // check 3.5.6 constraint
                // Attribute Use Correct
                // 2 If the {attribute declaration} has a fixed {value constraint}, then if the attribute use itself has a {value constraint}, it must also be fixed and its value must match that of the {attribute declaration}'s {value constraint}.
                if (attrUse.fAttrDecl.ConstraintType == XSConstants.VC_FIXED &&
                        attrUse.fConstraintType != XSConstants.VC_NONE) {
                    if (attrUse.fConstraintType != XSConstants.VC_FIXED ||
                            !EqualityHelper.IsEqual(attrUse.fAttrDecl.ValInfo, attrUse.fDefault, fSchemaHandler.fSchemaVersion)) {
                        ReportSchemaError("au-props-correct.2", new object[]{nameAtt, attrUse.fAttrDecl.ValInfo.StringValue()}, attrDecl);
                        // Recover by using the decl's {value constraint}
                        attrUse.fDefault = attrUse.fAttrDecl.ValInfo;
                        attrUse.fConstraintType = XSConstants.VC_FIXED;
                    }
                }
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
            return attrUse;
        }

        protected internal virtual XSAttributeDecl TraverseGlobal(Element attrDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(attrDecl, true, schemaDoc);
            XSAttributeDecl attribute = TraverseNamedAttr(attrDecl, attrValues, schemaDoc, grammar, true, null);
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
            return attribute;
        }

        /// <summary>Traverse a globally declared attribute.</summary>
        /// <param name="attrDecl"></param>
        /// <param name="attrValues"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <param name="isGlobal"></param>
        /// <returns>the attribute declaration index</returns>
        internal virtual XSAttributeDecl TraverseNamedAttr(Element attrDecl, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar, bool isGlobal, XSObject enclosingParent)
        {

            string  defaultAtt     = (string) attrValues[XSAttributeChecker.ATTIDX_DEFAULT];
            string  fixedAtt       = (string) attrValues[XSAttributeChecker.ATTIDX_FIXED];
            XInt    formAtt        = (XInt)   attrValues[XSAttributeChecker.ATTIDX_FORM];
            string  nameAtt        = (string) attrValues[XSAttributeChecker.ATTIDX_NAME];
            string  targetNsAtt    = (string) attrValues[XSAttributeChecker.ATTIDX_TARGETNAMESPACE];
            QName   typeAtt        = (QName)  attrValues[XSAttributeChecker.ATTIDX_TYPE];
            bool?  inheritableAtt   = (bool?) attrValues[XSAttributeChecker.ATTIDX_INHERITABLE];

            // Step 1: get declaration information
            XSAttributeDecl attribute = null;
            if (fSchemaHandler.fDeclPool != null) {
                attribute = fSchemaHandler.fDeclPool.AttributeDecl;
            } else {
                attribute = new XSAttributeDecl();
            }

            // get 'name'
            if (nameAtt != null)
                nameAtt = fSymbolTable.AddSymbol(nameAtt);

            // get 'target namespace'
            string tnsAtt = null;
            XSComplexTypeDecl enclCT = null;
            XSObject enclParent = null;
            short scope = XSAttributeDecl.SCOPE_ABSENT;
            if (isGlobal) {
                tnsAtt = schemaDoc.fTargetNamespace;
                scope = XSAttributeDecl.SCOPE_GLOBAL;
            }
            else {
                // For XML 1.0, we only store information about enclosing complex types
                // For XML 1.1, we store information about enclosing complex types or attribute groups
                if (enclosingParent != null) {
                    if (enclosingParent is XSComplexTypeDecl) {
                        enclCT = (XSComplexTypeDecl) enclosingParent;
                        enclParent = enclosingParent;
                        scope = XSAttributeDecl.SCOPE_LOCAL;
                    }
                    else if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                        enclParent = enclosingParent;
                        scope = XSAttributeDecl.SCOPE_LOCAL;
                    }
                }
                if (targetNsAtt != null) {
                    // XML Schema 1.1, set the target namespace to be the value of the targetNamespace attribute if one is defined
                    tnsAtt = fSymbolTable.AddSymbol(targetNsAtt);
                } else if (formAtt != null) {
                    if (formAtt.IntValue() == SchemaSymbols.FORM_QUALIFIED)
                        tnsAtt = schemaDoc.fTargetNamespace;
                } else if (schemaDoc.fAreLocalAttributesQualified) {
                    tnsAtt = schemaDoc.fTargetNamespace;
                }
            }
            // get 'value constraint'
            // for local named attribute, value constraint is absent
            ValidatedInfo attDefault = null;
            short constraintType = XSConstants.VC_NONE;
            if (isGlobal) {
                if (fixedAtt != null) {
                    attDefault = new ValidatedInfo();
                    attDefault.normalizedValue = fixedAtt;
                    constraintType = XSConstants.VC_FIXED;
                } else if (defaultAtt != null) {
                    attDefault = new ValidatedInfo();
                    attDefault.normalizedValue = defaultAtt;
                    constraintType = XSConstants.VC_DEFAULT;
                }
            }

            // get 'annotation'
            Element child = DOMUtil.GetFirstChildElement(attrDecl);
            XSAnnotationImpl annotation = null;
            if (child != null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                child = DOMUtil.GetNextSiblingElement(child);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(attrDecl);
                if (text != null) {
                    annotation = TraverseSyntheticAnnotation(attrDecl, text, attrValues, false, schemaDoc);
                }
            }

            // get 'type definition'
            XSSimpleType attrType = null;
            bool haveAnonType = false;

            // Handle Anonymous type if there is one
            if (child != null) {
                string childName = DOMUtil.GetLocalName(child);

                if (childName.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)) {
                    attrType = fSchemaHandler.fSimpleTypeTraverser.TraverseLocal(child, schemaDoc, grammar, attribute);
                    haveAnonType = true;
                    child = DOMUtil.GetNextSiblingElement(child);
                }
            }

            // Handle type attribute
            if (attrType == null && typeAtt != null) {
                XSTypeDefinition type = (XSTypeDefinition)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.TYPEDECL_TYPE, typeAtt, attrDecl);
                if (type != null && type.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    attrType = (XSSimpleType)type;
                }
                else {
                    ReportSchemaError("src-resolve", new object[]{typeAtt.rawname, "simpleType definition"}, attrDecl);
                    if (type == null) {
                        attribute.fUnresolvedTypeName = typeAtt;
                    }
                }
            }

            if (attrType == null) {
                attrType = SchemaGrammar.fAnySimpleType;
            }

            XSObjectList annotations;
            if (annotation != null) {
                annotations = new XSObjectListImpl();
                ((XSObjectListImpl)annotations).AddXSObject(annotation);
            } else {
                annotations = XSObjectListImpl.EMPTY_LIST;
            }

            bool inheritable = false;
            if (inheritableAtt != null) {
                inheritable = inheritableAtt.Value;
            }

            attribute.SetValues(nameAtt, tnsAtt, attrType, constraintType, scope,
                    attDefault, enclParent, annotations, inheritable);

            // Step 3: check against schema for schemas

            // required attributes
            if (nameAtt == null) {
                if (isGlobal)
                    ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_ATTRIBUTE, SchemaSymbols.ATT_NAME}, attrDecl);
                else
                    ReportSchemaError("src-attribute.3.1", null, attrDecl);
                nameAtt = NO_NAME;
            }

            // element
            if (child != null) {
                ReportSchemaError("s4s-elt-must-match.1", new object[]{nameAtt, "(annotation?, (simpleType?))", DOMUtil.GetLocalName(child)}, child);
            }

            // Step 4: check 3.2.3 constraints

            // src-attribute

            // 1 default and fixed must not both be present.
            if (defaultAtt != null && fixedAtt != null) {
                ReportSchemaError("src-attribute.1", new object[]{nameAtt}, attrDecl);
            }

            // 2 If default and use are both present, use must have the actual value optional.
            // This is checked in "traverse" method

            // 3 If the item's parent is not <schema>, then all of the following must be true:
            // 3.1 One of ref or name must be present, but not both.
            // This is checked in XSAttributeChecker

            // 3.2 If ref is present, then all of <simpleType>, form and type must be absent.
            // Attributes are checked in XSAttributeChecker, elements are checked in "traverse" method

            // 4 type and <simpleType> must not both be present.
            if (haveAnonType && (typeAtt != null)) {
                ReportSchemaError( "src-attribute.4", new object[]{nameAtt}, attrDecl);
            }

            // Step 5: check 3.2.6 constraints
            // check for NOTATION type
            // Only for XML Schema 1.0
            if (fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1) {
                CheckNotationType(nameAtt, attrType, attrDecl);
            }

            // 6 If the targetNamespace attribute is present then all of the following must be true:
            if (targetNsAtt != null) {
                // 6.2 The form attribute must not be present.
                if (formAtt != null) {
                    ReportSchemaError("src-attribute.6.2", new object[] {nameAtt}, attrDecl);
                }
                // 6.3 If the ancestor <schema> does not have a targetNamespace [attribute] or its 'actual value' is different from the 'actual value' of targetNamespace of <attribute>:
                string schemaTns = schemaDoc.fTargetNamespace;
                if (schemaTns==null || tnsAtt!=schemaTns) {
                    // 6.3.1 <attribute> must have <complexType> as an ancestor
                    if (enclCT == null) {
                        ReportSchemaError("src-attribute.6.3.1", new object[] {nameAtt}, attrDecl);
                    }
                    // 6.3.2 There must be a <restriction> ancestor between the <attribute> and the nearest <complexType> ancestor, and the 'actual value' of the base [attribute] of <restriction> does not 'match' the name of 'xs:anyType'.
                    else if ((enclCT.DerivationMethod != XSConstants.DERIVATION_RESTRICTION) || enclCT.BaseType == SchemaGrammar.GetXSAnyType(fSchemaHandler.fSchemaVersion)) {
                        ReportSchemaError("src-attribute.6.3.2", new object[] {nameAtt}, attrDecl);
                    }
                }
            }

            // a-props-correct

            // 2 if there is a {value constraint}, the canonical lexical representation of its value must be valid with respect to the {type definition} as defined in String Valid (3.14.4).
            if (attDefault != null) {
                fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
                fValidationState.DatatypeXMLVersion = schemaDoc.fDatatypeXMLVersion;
                try {
                    CheckDefaultValid(attribute);
                }
                catch (InvalidDatatypeValueException ide) {
                    ReportSchemaError(ide.Key, ide.Args, attrDecl);
                    ReportSchemaError("a-props-correct.2", new object[]{nameAtt, attDefault.normalizedValue}, attrDecl);
                    // Recover by removing the default value
                    attDefault = null;
                    constraintType = XSConstants.VC_NONE;
                    attribute.SetValues(nameAtt, tnsAtt, attrType, constraintType, scope,
                            attDefault, enclParent, annotations, inheritable);
                }
            }

            // 3 If the {type definition} is or is derived from ID then there must not be a {value constraint}.
            //
            // Only applies to XML Schema 1.0
            if (fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1 && attDefault != null) {
                if (attrType.IsIDType ) {
                    ReportSchemaError("a-props-correct.3", new object[]{nameAtt}, attrDecl);
                    // Recover by removing the default value
                    attDefault = null;
                    constraintType = XSConstants.VC_NONE;
                    attribute.SetValues(nameAtt, tnsAtt, attrType, constraintType, scope,
                            attDefault, enclParent, annotations, inheritable);
                }
            }

            // no-xmlns

            // The {name} of an attribute declaration must not match xmlns.
            if (nameAtt != null && nameAtt.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)) {
                ReportSchemaError("no-xmlns", null, attrDecl);
                return null;
            }

            // no-xsi

            // The {target namespace} of an attribute declaration, whether local or top-level, must not match http://www.w3.org/2001/XMLSchema-instance (unless it is one of the four built-in declarations given in the next section).
            if (tnsAtt != null && tnsAtt.Equals(SchemaSymbols.URI_XSI, StringComparison.Ordinal)) {
                ReportSchemaError("no-xsi", new object[]{SchemaSymbols.URI_XSI}, attrDecl);
                return null;
            }

            // Attribute without a name. Return null.
            if (nameAtt.Equals(NO_NAME, StringComparison.Ordinal))
                return null;

            // Step 2: register attribute decl to the grammar
            if (isGlobal) {
                if (grammar.GetGlobalAttributeDecl(nameAtt) == null) {
                    grammar.AddGlobalAttributeDecl(attribute);
                }

                // also add it to extended map
                string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
                XSAttributeDecl attribute2 = grammar.GetGlobalAttributeDecl(nameAtt, loc);
                if (attribute2  == null) {
                    grammar.AddGlobalAttributeDecl(attribute, loc);
                }

                if (fSchemaHandler.fTolerateDuplicates) {
                    if (attribute2  != null) {
                        attribute = attribute2;
                    }
                    fSchemaHandler.AddGlobalAttributeDecl(attribute);
                }
            }

            return attribute;
        }

        // throws an error if the constraint value is invalid for the given type
        internal virtual void CheckDefaultValid(XSAttributeDecl attribute)
        {
            // validate the original lexical rep, and set the actual value
            ((XSSimpleType)attribute.TypeDefinition).Validate(attribute.ValInfo.normalizedValue, fValidationState, attribute.ValInfo);
            // validate the canonical lexical rep
            ((XSSimpleType)attribute.TypeDefinition).Validate(attribute.ValInfo.StringValue(), fValidationState, attribute.ValInfo);
        }

        // throws an error if the constraint value is invalid for the given type
        internal virtual void CheckDefaultValid(XSAttributeUseImpl attrUse)
        {
            // validate the original lexical rep, and set the actual value
            ((XSSimpleType)attrUse.fAttrDecl.TypeDefinition).Validate(attrUse.fDefault.normalizedValue, fValidationState, attrUse.fDefault);
            // validate the canonical lexical rep
            ((XSSimpleType)attrUse.fAttrDecl.TypeDefinition).Validate(attrUse.fDefault.StringValue(), fValidationState, attrUse.fDefault);
        }
    }
}
