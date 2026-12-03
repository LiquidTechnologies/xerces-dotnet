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
// (org/apache/xerces/impl/xs/traversers/XSDAttributeTraverser.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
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
    ///   {any attributes with non-schema namespace . . .}&gt;
    ///   Content: (annotation?, (simpleType?))
    /// &lt;/attribute&gt;
    /// </summary>
    internal class XSDAttributeTraverser : XSDAbstractTraverser
    {
        public XSDAttributeTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        protected internal virtual XSAttributeUseImpl TraverseLocal(Element attrDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, XSComplexTypeDecl enclosingCT)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(attrDecl, false, schemaDoc);

            string defaultAtt = (string) attrValues[XSAttributeChecker.ATTIDX_DEFAULT];
            string fixedAtt   = (string) attrValues[XSAttributeChecker.ATTIDX_FIXED];
            string nameAtt    = (string) attrValues[XSAttributeChecker.ATTIDX_NAME];
            QName  refAtt     = (QName)  attrValues[XSAttributeChecker.ATTIDX_REF];
            XInt   useAtt     = (XInt)   attrValues[XSAttributeChecker.ATTIDX_USE];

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
                attribute = TraverseNamedAttr(attrDecl, attrValues, schemaDoc, grammar, false, enclosingCT);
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
                // Get the annotation associated witht the local attr decl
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

            // a-props-correct

            if (defaultAtt != null && attrUse != null) {
                // 2 if there is a {value constraint}, the canonical lexical representation of its value must be valid with respect to the {type definition} as defined in String Valid (3.14.4).
                fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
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
                if (((XSSimpleType)attribute.TypeDefinition).IsIDType ) {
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
                            !attrUse.fAttrDecl.ValInfo.actualValue.Equals(attrUse.fDefault.actualValue)) {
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
        internal virtual XSAttributeDecl TraverseNamedAttr(Element attrDecl, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar, bool isGlobal, XSComplexTypeDecl enclosingCT)
        {

            string  defaultAtt = (string) attrValues[XSAttributeChecker.ATTIDX_DEFAULT];
            string  fixedAtt   = (string) attrValues[XSAttributeChecker.ATTIDX_FIXED];
            XInt    formAtt    = (XInt)   attrValues[XSAttributeChecker.ATTIDX_FORM];
            string  nameAtt    = (string) attrValues[XSAttributeChecker.ATTIDX_NAME];
            QName   typeAtt    = (QName)  attrValues[XSAttributeChecker.ATTIDX_TYPE];

            // Step 1: get declaration information
            XSAttributeDecl attribute = null;
            if (fSchemaHandler.fDeclPool !=null) {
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
            short scope = XSAttributeDecl.SCOPE_ABSENT;
            if (isGlobal) {
                tnsAtt = schemaDoc.fTargetNamespace;
                scope = XSAttributeDecl.SCOPE_GLOBAL;
            }
            else {
                if (enclosingCT != null) {
                    enclCT = enclosingCT;
                    scope = XSAttributeDecl.SCOPE_LOCAL;
                }
                if (formAtt != null) {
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
                    attrType = fSchemaHandler.fSimpleTypeTraverser.TraverseLocal(child, schemaDoc, grammar);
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
            attribute.SetValues(nameAtt, tnsAtt, attrType, constraintType, scope,
                    attDefault, enclCT, annotations);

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
            CheckNotationType(nameAtt, attrType, attrDecl);

            // a-props-correct

            // 2 if there is a {value constraint}, the canonical lexical representation of its value must be valid with respect to the {type definition} as defined in String Valid (3.14.4).
            if (attDefault != null) {
                fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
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
                            attDefault, enclCT, annotations);
                }
            }

            // 3 If the {type definition} is or is derived from ID then there must not be a {value constraint}.
            if (attDefault != null) {
                if (attrType.IsIDType ) {
                    ReportSchemaError("a-props-correct.3", new object[]{nameAtt}, attrDecl);
                    // Recover by removing the default value
                    attDefault = null;
                    constraintType = XSConstants.VC_NONE;
                    attribute.SetValues(nameAtt, tnsAtt, attrType, constraintType, scope,
                            attDefault, enclCT, annotations);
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
