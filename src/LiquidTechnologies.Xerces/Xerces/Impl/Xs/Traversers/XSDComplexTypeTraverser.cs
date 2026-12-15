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
// (org/apache/xerces/impl/xs/traversers/XSDComplexTypeTraverser.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// A complex type definition schema component traverser.
    ///
    /// <complexType
    ///   abstract = boolean : false
    ///   block = (#all | List of (extension | restriction))
    ///   final = (#all | List of (extension | restriction))
    ///   id = ID
    ///   mixed = boolean
    ///   name = NCName
    ///   defaultAttributesApply = boolean : true
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?, (simpleContent | complexContent | (openContent?, (group | all |
    ///   choice | sequence)?, ((attribute | attributeGroup)*, anyAttribute?), assert*)))
    /// </complexType>
    /// </summary>
    internal class XSDComplexTypeTraverser : XSDAbstractParticleTraverser
    {
        // size of stack to hold globals:
        private const int GLOBAL_NUM = 13;

        private static readonly XSWildcardDecl fErrorWildcard = CreateErrorWildcard();

        private static readonly XSParticleDecl fErrorContent = CreateErrorContent(fErrorWildcard);

        private static XSParticleDecl GetErrorContent()
        {
            return fErrorContent;
        }

        private static XSWildcardDecl GetErrorWildcard()
        {
            return fErrorWildcard;
        }

        private static XSParticleDecl CreateErrorContent(XSWildcardDecl wildcard)
        {
            XSParticleDecl particle = new XSParticleDecl();
            particle.fType = XSParticleDecl.PARTICLE_WILDCARD;
            particle.fValue = wildcard;
            particle.fMinOccurs = 0;
            particle.fMaxOccurs = SchemaSymbols.OCCURRENCE_UNBOUNDED;
            XSModelGroupImpl group = new XSModelGroupImpl();
            group.fCompositor = XSModelGroupImpl.MODELGROUP_SEQUENCE;
            group.fParticleCount = 1;
            group.fParticles = new XSParticleDecl[1];
            group.fParticles[0] = particle;
            XSParticleDecl errorContent = new XSParticleDecl();
            errorContent.fType = XSParticleDecl.PARTICLE_MODELGROUP;
            errorContent.fValue = group;
            return errorContent;
        }

        private static XSWildcardDecl CreateErrorWildcard()
        {
            XSWildcardDecl wildcard = new XSWildcardDecl();
            wildcard.fProcessContents = XSWildcardConstants.PC_SKIP;
            return wildcard;
        }

        // globals for building XSComplexTypeDecls
        private string fName = null;

        private string fTargetNamespace = null;

        private short fDerivedBy = XSConstants.DERIVATION_RESTRICTION;

        private short fFinal = XSConstants.DERIVATION_NONE;

        private short fBlock = XSConstants.DERIVATION_NONE;

        private short fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY;

        private XSTypeDefinition fBaseType = null;

        private XSAttributeGroupDecl fAttrGrp = null;

        private XSSimpleType fXSSimpleType = null;

        private XSParticleDecl fParticle = null;

        private bool fIsAbstract = false;

        private XSComplexTypeDecl fComplexTypeDecl = null;

        private XSAnnotationImpl[] fAnnotations = null;

        private XSOpenContentDecl fOpenContent = null;

        private XSAssertImpl[] fAssertions = null;

        // our own little stack to retain state when getGlobalDecls is called:
        private object[] fGlobalStore = null;

        private int fGlobalStorePos = 0;

        internal XSDComplexTypeTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        private static readonly bool DEBUG = false;

        private sealed class ComplexTypeRecoverableError : Exception
        {
            internal object[] errorSubstText = null;

            internal Element errorElem = null;

            // PORT: Java's getMessage() is null after the no-arg constructor; .NET's Message is not.
            internal string msgKey = null;

            internal ComplexTypeRecoverableError() : base()
            {
            }

            internal ComplexTypeRecoverableError(string msgKey, object[] args, Element e) : base(msgKey)
            {
                this.msgKey = msgKey;

                errorSubstText=args;
                errorElem = e;
            }
        }

        /// <summary>Traverse local complexType declarations</summary>
        /// <param name="Element"></param>
        /// <param name="XSDocumentInfo"></param>
        /// <param name="SchemaGrammar"></param>
        /// <returns>XSComplexTypeDecl</returns>
        internal virtual XSComplexTypeDecl TraverseLocal(Element complexTypeNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar, XSObject context)
        {


            object[] attrValues = fAttrChecker.CheckAttributes(complexTypeNode, false,
                    schemaDoc);
            string complexTypeName = GenAnonTypeName(complexTypeNode);
            ContentBackup();
            XSComplexTypeDecl type = TraverseComplexTypeDecl(complexTypeNode,
                    complexTypeName, attrValues, schemaDoc, grammar, context);
            ContentRestore();
            // need to add the type to the grammar for later constraint checking
            grammar.AddComplexTypeDecl(type, fSchemaHandler.Element2Locator(complexTypeNode));
            type.SetIsAnonymous();
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return type;
        }

        /// <summary>Traverse global complexType declarations</summary>
        /// <param name="Element"></param>
        /// <param name="XSDocumentInfo"></param>
        /// <param name="SchemaGrammar"></param>
        /// <returns>XSComplexTypeDecXSComplexTypeDecl</returns>
        internal virtual XSComplexTypeDecl TraverseGlobal(Element complexTypeNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            object[] attrValues = fAttrChecker.CheckAttributes(complexTypeNode, true,
                    schemaDoc);
            string complexTypeName = (string)  attrValues[XSAttributeChecker.ATTIDX_NAME];
            ContentBackup();
            XSComplexTypeDecl type = TraverseComplexTypeDecl(complexTypeNode,
                    complexTypeName, attrValues, schemaDoc, grammar, null);
            ContentRestore();
            // need to add the type to the grammar for later constraint checking
            grammar.AddComplexTypeDecl(type, fSchemaHandler.Element2Locator(complexTypeNode));

            if (complexTypeName == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_COMPLEXTYPE, SchemaSymbols.ATT_NAME}, complexTypeNode);
                type = null;
            } else {
                if (DOMUtil.GetLocalName(DOMUtil.GetParent(complexTypeNode)).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                       // XML Schema 1.1
                       // If parent of complex type is redefine, then we need to set the
                       // context of the redefined complex type
                       ((XSComplexTypeDecl)type.BaseType).Context = type;
                    }
                    grammar.AddGlobalComplexTypeDecl(type);
                }

                if (grammar.GetGlobalTypeDecl(type.Name) == null) {
                    grammar.AddGlobalComplexTypeDecl(type);
                }

                // also add it to extended map
                string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
                XSTypeDefinition type2 = grammar.GetGlobalTypeDecl(type.Name, loc);
                if (type2 == null) {
                    grammar.AddGlobalComplexTypeDecl(type, loc);
                }

                // handle duplicates
                if (fSchemaHandler.fTolerateDuplicates) {
                    if (type2 != null) {
                        if (type2 is XSComplexTypeDecl) {
                            type = (XSComplexTypeDecl) type2;
                        }
                    }
                    fSchemaHandler.AddGlobalTypeDecl(type);
                }
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return type;
        }

        internal virtual XSOpenContentDecl TraverseOpenContent(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar, bool isDefault)
        {

            // General Attribute Checking for elmNode
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, isDefault, schemaDoc);

            // Create open content declaration
            XSOpenContentDecl ocDecl = new XSOpenContentDecl();

            // get attribute values
            XInt modeAttr = (XInt) attrValues[XSAttributeChecker.ATTIDX_MODE];
            short ocMode = modeAttr.ShortValue();

            if (isDefault) {
                bool? appliesToEmptyAttr = ((bool?) attrValues[XSAttributeChecker.ATTIDX_APPLIESTOEMPTY]);
                ocDecl.fAppliesToEmpty = appliesToEmptyAttr.Value;
            }
            ocDecl.fMode = ocMode;

            // ---------------------------------------------------------------
            // First, handle any ANNOTATION declaration and get next child
            // ---------------------------------------------------------------
            Element child = DOMUtil.GetFirstChildElement(elmNode);
            if (child != null) {
                if (DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    AddAnnotation(TraverseAnnotationDecl(child, attrValues, false, schemaDoc));
                    child = DOMUtil.GetNextSiblingElement(child);
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(elmNode);
                    if (text != null) {
                        AddAnnotation(TraverseSyntheticAnnotation(elmNode, text, attrValues, false, schemaDoc));
                    }
                }
                if (child !=null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    ReportSchemaError("s4s-elt-invalid-content.1",
                            new object[]{SchemaSymbols.ELT_OPENCONTENT,SchemaSymbols.ELT_ANNOTATION}, child);
                }
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(elmNode);
                if (text != null) {
                    AddAnnotation(TraverseSyntheticAnnotation(elmNode, text, attrValues, false, schemaDoc));
                }
            }

            // ---------------------------------------------------------------
            // Process the wildcard
            // ---------------------------------------------------------------
            if (child == null) {
                if (ocMode != XSOpenContentConstants.MODE_NONE) {
                    ReportSchemaError("src-ct.6", new object[]{fName}, elmNode);
                }
            }
            else {
                string childName = DOMUtil.GetLocalName(child);
                if (!childName.Equals(SchemaSymbols.ELT_ANY, StringComparison.Ordinal) ||
                        DOMUtil.GetNextSiblingElement(child) != null) {
                    ReportSchemaError("s4s-elt-must-match.1",
                                        new object[]{SchemaSymbols.ELT_OPENCONTENT, "(annotation?, any?)", childName}, child);
                    fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                    return ocDecl;
                }
                Attr anyWcMinOccurs = DOMUtil.GetAttr(child, SchemaSymbols.ATT_MINOCCURS);
                Attr anyWcMaxOccurs = DOMUtil.GetAttr(child, SchemaSymbols.ATT_MAXOCCURS);
                if (anyWcMinOccurs != null || anyWcMaxOccurs != null) {
                    // prohibit the attributes "minOccurs" and "maxOccurs" to appear on an <any> wild-card if it exists within <openContent> or <defaultOpenContent>
                    // REVISIT...
                    ReportSchemaError("s4s-att-not-allowed", new object[]{DOMUtil.GetLocalName(elmNode)+"=>"+SchemaSymbols.ELT_ANY, SchemaSymbols.ATT_MINOCCURS+"|"+SchemaSymbols.ATT_MAXOCCURS}, child);
                }
                object[] wcAttrValues = fAttrChecker.CheckAttributes(child, false, schemaDoc);
                ocDecl.fWildcard = fSchemaHandler.fWildCardTraverser.TraverseWildcardDecl(child, wcAttrValues, schemaDoc, grammar);
                fAttrChecker.ReturnAttrArray(wcAttrValues, schemaDoc);
                if (ocMode == XSOpenContentConstants.MODE_NONE) {
                    ocDecl.fWildcard = null;
                    ReportSchemaError("src-ct11.3", new object[]{fName}, elmNode);
                }
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return ocDecl;
        }

        private XSComplexTypeDecl TraverseComplexTypeDecl(Element complexTypeDecl, string complexTypeName, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar, XSObject context)
        {

            fComplexTypeDecl = new XSComplexTypeDecl();
            fAttrGrp = new XSAttributeGroupDecl();
            bool? abstractAtt  = (bool?) attrValues[XSAttributeChecker.ATTIDX_ABSTRACT];
            XInt    blockAtt     = (XInt)    attrValues[XSAttributeChecker.ATTIDX_BLOCK];
            bool? mixedAtt     = (bool?) attrValues[XSAttributeChecker.ATTIDX_MIXED];
            XInt    finalAtt     = (XInt)    attrValues[XSAttributeChecker.ATTIDX_FINAL];

            fName = complexTypeName;
            fComplexTypeDecl.Name = fName;
            fTargetNamespace = schemaDoc.fTargetNamespace;

            fBlock = blockAtt == null ? schemaDoc.fBlockDefault : blockAtt.ShortValue();
            fFinal = finalAtt == null ? schemaDoc.fFinalDefault : finalAtt.ShortValue();
            //discard valid Block/Final 'Default' values that are invalid for Block/Final
            fBlock &= (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION);
            fFinal &= (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION);

            fIsAbstract = (abstractAtt != null && abstractAtt.Value);
            fAnnotations = null;
            fOpenContent = null;
            fAssertions = null;

            Element child = null;

            try {
                // XML Schema 1.1 - {attribute uses}
                //
                // If the defaultAttributesApply [attribute] of the <complexType> element is not present
                // or has actual value 'true', and the <schema> ancestor has an defaultAttributes attribute,
                // then properties {attribute uses} and {attribute wildcard} are computed as if there were
                // an <attributeGroup> [child] with empty content and a ref [attribute] whose actual value is
                // the same as that of the defaultAttributes [attribute].
                if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    /* NOTE: default value is true; i.e. if attribute is missing its value defaults to true */
                    bool? defaultAttributeAppliesAttr = (bool?) attrValues[XSAttributeChecker.ATTIDX_DEFAULTATTRAPPLY];
                    if (defaultAttributeAppliesAttr.Value == true && schemaDoc.fDefaultAGroup != null) {
                        MergeAttributes(schemaDoc.fDefaultAGroup, fAttrGrp, fName, true, complexTypeDecl);
                    }
                }

                // ---------------------------------------------------------------
                // First, handle any ANNOTATION declaration and get next child
                // ---------------------------------------------------------------
                child = DOMUtil.GetFirstChildElement(complexTypeDecl);
                if(child != null) {
                    if (DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        AddAnnotation(TraverseAnnotationDecl(child, attrValues, false, schemaDoc));
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(complexTypeDecl);
                        if (text != null) {
                            AddAnnotation(TraverseSyntheticAnnotation(complexTypeDecl, text, attrValues, false, schemaDoc));
                        }
                    }
                    if (child !=null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,SchemaSymbols.ELT_ANNOTATION},
                                child);
                    }
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(complexTypeDecl);
                    if (text != null) {
                        AddAnnotation(TraverseSyntheticAnnotation(complexTypeDecl, text, attrValues, false, schemaDoc));
                    }
                }
                // ---------------------------------------------------------------
                // Process the content of the complex type definition
                // ---------------------------------------------------------------
                if (child==null) {
                    //
                    // EMPTY complexType with complexContent
                    //

                    // set the base to the anyType
                    fBaseType = SchemaGrammar.GetXSAnyType(fSchemaHandler.fSchemaVersion);
                    fDerivedBy = XSConstants.DERIVATION_RESTRICTION;

                    // xsd 1.1 - the baseType and derivedBy fields are required to be set on the
                    // complex type declaration for later checking for targetNamespace constraints
                    // note that the default value for derivedBy is restriction
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                        fComplexTypeDecl.BaseType = fBaseType;
                    }

                    ProcessComplexContent(child, mixedAtt.Value, false,
                            schemaDoc, grammar);
                }
                else if (DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_SIMPLECONTENT, StringComparison.Ordinal)) {
                    //
                    // SIMPLE CONTENT
                    //
                    TraverseSimpleContent(child, schemaDoc, grammar);
                    Element elemTmp = DOMUtil.GetNextSiblingElement(child);
                    if (elemTmp != null) {
                        string siblingName = DOMUtil.GetLocalName(elemTmp);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,siblingName},
                                elemTmp);
                    }
                }
                else if (DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_COMPLEXCONTENT, StringComparison.Ordinal)) {
                    bool mixedAttPresent = (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1)
                        ? DOMUtil.GetAttr(complexTypeDecl, SchemaSymbols.ATT_MIXED) != null : false;
                    TraverseComplexContent(child, mixedAtt.Value,
                            mixedAttPresent, schemaDoc, grammar);
                    Element elemTmp = DOMUtil.GetNextSiblingElement(child);
                    if (elemTmp != null) {
                        string siblingName = DOMUtil.GetLocalName(elemTmp);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,siblingName},
                                elemTmp);
                    }
                }
                else {
                    //
                    // We must have ....
                    // GROUP, ALL, SEQUENCE or CHOICE, followed by optional
                    // attributes and assertions
                    // Note that it's possible that only attributes are specified.
                    //

                    // set the base to the anyType
                    fBaseType = SchemaGrammar.GetXSAnyType(fSchemaHandler.fSchemaVersion);
                    fDerivedBy = XSConstants.DERIVATION_RESTRICTION;

                    // xsd 1.1 - these fields are set on the complex type declaration
                    // for later checking for targetNamespace constraints
                    // note that the default value for derivedBy is restriction
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                        fComplexTypeDecl.BaseType = fBaseType;
                    }

                    ProcessComplexContent(child, mixedAtt.Value, false,
                            schemaDoc, grammar);
                }

            }
            catch (ComplexTypeRecoverableError e) {
                HandleComplexTypeError(e.msgKey, e.errorSubstText,
                        e.errorElem);
            }

            if (DEBUG) {
                Console.Out.WriteLine(fName);
            }
            fComplexTypeDecl.SetValues(fName, fTargetNamespace, fBaseType,
                    fDerivedBy, fFinal, fBlock, fContentType, fIsAbstract,
                    fAttrGrp, fXSSimpleType, fParticle, new XSObjectListImpl(fAnnotations,
                            fAnnotations == null? 0 : fAnnotations.Length), fOpenContent);

            // XML Schema 1.1
            // Store context information
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fComplexTypeDecl.Context = context;
            }

            fComplexTypeDecl.SetAssertions(fAssertions != null
                    ? new XSObjectListImpl(fAssertions, fAssertions.Length) : null);
            return fComplexTypeDecl;
        }

        private void TraverseSimpleContent(Element simpleContentElement, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {


            object[] simpleContentAttrValues = fAttrChecker.CheckAttributes(simpleContentElement, false,
                    schemaDoc);

            // -----------------------------------------------------------------------
            // Set content type
            // -----------------------------------------------------------------------
            fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE;
            fParticle = null;

            Element simpleContent = DOMUtil.GetFirstChildElement(simpleContentElement);
            if (simpleContent != null && DOMUtil.GetLocalName(simpleContent).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                AddAnnotation(TraverseAnnotationDecl(simpleContent, simpleContentAttrValues, false, schemaDoc));
                simpleContent = DOMUtil.GetNextSiblingElement(simpleContent);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(simpleContentElement);
                if (text != null) {
                    AddAnnotation(TraverseSyntheticAnnotation(simpleContentElement, text, simpleContentAttrValues, false, schemaDoc));
                }
            }

            // If there are no children, return
            if (simpleContent==null) {
                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.2",
                        new object[]{fName,SchemaSymbols.ELT_SIMPLECONTENT},
                        simpleContentElement);
            }

            // -----------------------------------------------------------------------
            // The content should be either "restriction" or "extension"
            // -----------------------------------------------------------------------
            string simpleContentName = DOMUtil.GetLocalName(simpleContent);
            if (simpleContentName.Equals(SchemaSymbols.ELT_RESTRICTION, StringComparison.Ordinal))
                fDerivedBy = XSConstants.DERIVATION_RESTRICTION;
            else if (simpleContentName.Equals(SchemaSymbols.ELT_EXTENSION, StringComparison.Ordinal)) {
                fDerivedBy = XSConstants.DERIVATION_EXTENSION;
                // xsd 1.1 - the derivedBy field is required to be set on the complex type
                // declaration for later checking for targetNamespace constraints
                if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    fComplexTypeDecl.DerivationMethod = XSConstants.DERIVATION_EXTENSION;
                }
            }
            else {
                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                        new object[]{fName,simpleContentName},
                        simpleContent);
            }
            Element elemTmp = DOMUtil.GetNextSiblingElement(simpleContent);
            if (elemTmp != null) {
                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                string siblingName = DOMUtil.GetLocalName(elemTmp);
                throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                        new object[]{fName,siblingName},
                        elemTmp);
            }

            object [] derivationTypeAttrValues = fAttrChecker.CheckAttributes(simpleContent, false,
                    schemaDoc);
            QName baseTypeName = (QName)  derivationTypeAttrValues[XSAttributeChecker.ATTIDX_BASE];


            // -----------------------------------------------------------------------
            // Need a base type.
            // -----------------------------------------------------------------------
            if (baseTypeName==null) {
                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError("s4s-att-must-appear",
                        new object[]{simpleContentName, "base"}, simpleContent);
            }

            XSTypeDefinition type = (XSTypeDefinition)fSchemaHandler.GetGlobalDecl(schemaDoc,
                    XSDHandler.TYPEDECL_TYPE, baseTypeName,
                    simpleContent);
            if (type==null) {
                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError();
            }

            fBaseType = type;

            // xsd 1.1 - the baseType field is set on the complex type declaration
            // for later checking for targetNamespace constraints
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fComplexTypeDecl.BaseType = fBaseType;
            }

            XSSimpleType baseValidator = null;
            XSComplexTypeDecl baseComplexType = null;
            int baseFinalSet = 0;

            // If the base type is complex, it must have simpleContent
            if ((type.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE)) {

                baseComplexType = (XSComplexTypeDecl)type;
                baseFinalSet = baseComplexType.Final;
                // base is a CT with simple content (both restriction and extension are OK)
                if (baseComplexType.ContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {
                    baseValidator = (XSSimpleType)baseComplexType.SimpleType;
                }
                // base is a CT with mixed/emptiable content (only restriction is OK)
                else if (fDerivedBy == XSConstants.DERIVATION_RESTRICTION &&
                        baseComplexType.ContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED &&
                        ((XSParticleDecl)baseComplexType.Particle).Emptiable()) {
                }
                else {
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("src-ct.2.1",
                            new object[]{fName, baseComplexType.Name}, simpleContent);
                }
            }
            else {
                baseValidator = (XSSimpleType)type;
                // base is a ST (only extension is OK)
                if (fDerivedBy == XSConstants.DERIVATION_RESTRICTION) {
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("src-ct.2.1",
                            new object[]{fName, baseValidator.Name}, simpleContent);
                }
                baseFinalSet=baseValidator.Final;
            }

            // -----------------------------------------------------------------------
            // Check that the base permits the derivation
            // -----------------------------------------------------------------------
            if ((baseFinalSet & fDerivedBy)!=0) {
                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                string errorKey = (fDerivedBy==XSConstants.DERIVATION_EXTENSION) ?
                        "cos-ct-extends.1.1" : "derivation-ok-restriction.1";
                throw new ComplexTypeRecoverableError(errorKey,
                        new object[]{fName, fBaseType.Name}, simpleContent);
            }

            // -----------------------------------------------------------------------
            // Skip over any potential annotations
            // -----------------------------------------------------------------------
            Element scElement = simpleContent;
            simpleContent = DOMUtil.GetFirstChildElement(simpleContent);
            if (simpleContent != null) {
                // traverse annotation if any

                if (DOMUtil.GetLocalName(simpleContent).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    AddAnnotation(TraverseAnnotationDecl(simpleContent, derivationTypeAttrValues, false, schemaDoc));
                    simpleContent = DOMUtil.GetNextSiblingElement(simpleContent);
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(scElement);
                    if (text != null) {
                        AddAnnotation(TraverseSyntheticAnnotation(scElement, text, derivationTypeAttrValues, false, schemaDoc));
                    }
                }

                if (simpleContent !=null &&
                        DOMUtil.GetLocalName(simpleContent).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)){
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                            new object[]{fName,SchemaSymbols.ELT_ANNOTATION},
                            simpleContent);
                }
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(scElement);
                if (text != null) {
                    AddAnnotation(TraverseSyntheticAnnotation(scElement, text, derivationTypeAttrValues, false, schemaDoc));
                }
            }

            // add any assertions from the base types, for assertions to be processed
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                AddAssertsFromBaseTypes(fBaseType);
            }

            // -----------------------------------------------------------------------
            // Process a RESTRICTION
            // -----------------------------------------------------------------------
            if (fDerivedBy == XSConstants.DERIVATION_RESTRICTION) {

                // -----------------------------------------------------------------------
                // There may be a simple type definition in the restriction element
                // The data type validator will be based on it, if specified
                // -----------------------------------------------------------------------
                bool needToSetContext = false;
                if (simpleContent !=null &&
                        DOMUtil.GetLocalName(simpleContent).Equals(SchemaSymbols.ELT_SIMPLETYPE , StringComparison.Ordinal)) {

                    XSSimpleType dv = fSchemaHandler.fSimpleTypeTraverser.TraverseLocal(
                            simpleContent, schemaDoc, grammar, null);
                    if (dv == null) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError();
                    }
                    //check that this datatype validator is validly derived from the base
                    //according to derivation-ok-restriction 5.1.2.1

                    if (baseValidator != null &&
                            !fSchemaHandler.fXSConstraints.CheckSimpleDerivationOk(dv, baseValidator,
                                    baseValidator.Final)) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("derivation-ok-restriction.5.2.2.1",
                                new object[]{fName, dv.Name, baseValidator.Name},
                                simpleContent);
                    }
                    // XML Schema 1.1 - need to set context of dv
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                       if (dv is XSSimpleTypeDecl) {
                           needToSetContext = true;
                       }
                    }
                    baseValidator = dv;
                    simpleContent = DOMUtil.GetNextSiblingElement(simpleContent);
                }
                // XML Schema 1.1 - anySimpleType or anyAtomicType are not allowed as base type
                // (XML Schema 1.0 allows anySimpleType)
                else if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1 &&
                        (baseValidator == SchemaGrammar.fAnySimpleType || baseValidator == SchemaGrammar.fAnyAtomicType)) {
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("cos-st-restricts.1.1",
                            new object[]{baseValidator.Name, GenAnonTypeName(simpleContentElement)}, simpleContentElement);
                }

                // this only happens when restricting a mixed/emptiable CT
                // but there is no <simpleType>, which is required
                if (baseValidator == null) {
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("src-ct.2.2",
                            new object[]{fName}, simpleContent);
                }

                // -----------------------------------------------------------------------
                // Traverse any facets
                // -----------------------------------------------------------------------
                Element attrOrAssertNode = null;
                XSFacets facetData = null;
                short presentFacets = 0 ;
                short fixedFacets = 0 ;

                if (simpleContent!=null) {
                    FacetInfo fi = TraverseFacets(simpleContent, fComplexTypeDecl, baseValidator, schemaDoc);
                    attrOrAssertNode = fi.nodeAfterFacets;
                    facetData = fi.facetdata;
                    presentFacets = fi.fPresentFacets;
                    fixedFacets = fi.fFixedFacets;
                }

                string name = GenAnonTypeName(simpleContentElement);
                fXSSimpleType = fSchemaHandler.fDVFactory.CreateTypeRestriction(name,schemaDoc.fTargetNamespace,(short)0,baseValidator,null);
                try{
                    fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
                    fValidationState.DatatypeXMLVersion = schemaDoc.fDatatypeXMLVersion;
                    fXSSimpleType.ApplyFacets(facetData, presentFacets, fixedFacets, fValidationState);
                }catch(InvalidDatatypeFacetException ex){
                    ReportSchemaError(ex.Key, ex.Args, simpleContent);
                    // Recreate the type, ignoring the facets
                    fXSSimpleType = fSchemaHandler.fDVFactory.CreateTypeRestriction(name,schemaDoc.fTargetNamespace,(short)0,baseValidator,null);
                }
                if (fXSSimpleType is XSSimpleTypeDecl) {
                    ((XSSimpleTypeDecl)fXSSimpleType).Anonymous = true;
                }

                // set context of local simple type (baseValidator)
                if (needToSetContext) {
                    ((XSSimpleTypeDecl)baseValidator).Context = fXSSimpleType;
                }

                // -----------------------------------------------------------------------
                // Traverse any attributes/asserts
                // -----------------------------------------------------------------------
                if (attrOrAssertNode != null) {
                    if (IsAttrOrAttrGroup(attrOrAssertNode)) {
                        Element node=TraverseAttrsAndAttrGrps(attrOrAssertNode,fAttrGrp,
                                schemaDoc,grammar,fComplexTypeDecl);
                        if (node != null) {
                            if (IsAssert(node)) {
                                TraverseAsserts(node, schemaDoc, grammar, fComplexTypeDecl);
                            } else {
                                // either XML Schema 1.0 or a non assert element
                                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                                throw new ComplexTypeRecoverableError(
                                        "s4s-elt-invalid-content.1",
                                        new object[] { fName,
                                                DOMUtil.GetLocalName(node) }, node);
                            }
                        }
                    } else if (IsAssert(attrOrAssertNode)) {
                        TraverseAsserts(attrOrAssertNode, schemaDoc, grammar, fComplexTypeDecl);
                    } else  {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,DOMUtil.GetLocalName(attrOrAssertNode)},
                                attrOrAssertNode);
                    }
                }

                try {
                    MergeAttributes(baseComplexType.AttrGrp, fAttrGrp, fName, false, simpleContentElement);
                } catch (ComplexTypeRecoverableError) {
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw;
                }
                // Prohibited uses must be removed after merge for RESTRICTION
                fAttrGrp.RemoveProhibitedAttrs();

                object[] errArgs=fAttrGrp.ValidRestrictionOf(fName, baseComplexType.AttrGrp, fSchemaHandler.fXSConstraints);
                if (errArgs != null) {
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError((string)errArgs[errArgs.Length-1],
                            errArgs, attrOrAssertNode);
                }

            }
            // -----------------------------------------------------------------------
            // Process a EXTENSION
            // -----------------------------------------------------------------------
            else {
                fXSSimpleType = baseValidator;
                if (simpleContent != null) {
                    // -----------------------------------------------------------------------
                    // Traverse any attributes/asserts
                    // -----------------------------------------------------------------------
                    Element attrOrAssertNode = simpleContent;
                    if (IsAttrOrAttrGroup(attrOrAssertNode)) {
                        Element node = TraverseAttrsAndAttrGrps(attrOrAssertNode,
                                fAttrGrp, schemaDoc, grammar, fComplexTypeDecl);

                        if (node != null) {
                            if (IsAssert(node)) {
                                TraverseAsserts(node, schemaDoc, grammar, fComplexTypeDecl);
                            } else {
                                // a non assert element after attributes is an error
                                fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                                throw new ComplexTypeRecoverableError(
                                        "s4s-elt-invalid-content.1",
                                        new object[] { fName,
                                                DOMUtil.GetLocalName(node) }, node);
                            }
                        }
                    }
                    else if (IsAssert(attrOrAssertNode)) {
                        TraverseAsserts(attrOrAssertNode, schemaDoc, grammar, fComplexTypeDecl);
                    }
                    else {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,DOMUtil.GetLocalName(attrOrAssertNode)},
                                attrOrAssertNode);
                    }
                    // Remove prohibited uses.   Should be done prior to any merge.
                    fAttrGrp.RemoveProhibitedAttrs();
                }

                if (baseComplexType != null) {
                    try {
                        MergeAttributes(baseComplexType.AttrGrp, fAttrGrp, fName, true, simpleContentElement);
                    } catch (ComplexTypeRecoverableError) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw;
                    }
                }
            }
            // and finally, since we've nothing more to traverse, we can
            // return the attributes (and thereby reset the namespace support)
            fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
            fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
        }

        private void TraverseComplexContent(Element complexContentElement, bool mixedOnType, bool mixedOnTypePresent, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            object[] complexContentAttrValues = fAttrChecker.CheckAttributes(complexContentElement, false,
                    schemaDoc);

            // -----------------------------------------------------------------------
            // Determine if this is mixed content
            // -----------------------------------------------------------------------
            bool mixedContent = mixedOnType;
            bool? mixedAtt     = (bool?) complexContentAttrValues[XSAttributeChecker.ATTIDX_MIXED];
            if (mixedAtt != null) {
                mixedContent = mixedAtt.Value;
                if (mixedOnTypePresent && mixedContent != mixedOnType) {
                    fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("src-ct11.4",
                            new object[]{fName}, complexContentElement);
                }
            }

            // -----------------------------------------------------------------------
            // Since the type must have complex content, set the simple type validators
            // to null
            // -----------------------------------------------------------------------
            fXSSimpleType = null;

            Element complexContent = DOMUtil.GetFirstChildElement(complexContentElement);
            if (complexContent != null && DOMUtil.GetLocalName(complexContent).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                AddAnnotation(TraverseAnnotationDecl(complexContent, complexContentAttrValues, false, schemaDoc));
                complexContent = DOMUtil.GetNextSiblingElement(complexContent);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(complexContentElement);
                if (text != null) {
                    AddAnnotation(TraverseSyntheticAnnotation(complexContentElement, text, complexContentAttrValues, false, schemaDoc));
                }
            }

            // If there are no children, return
            if (complexContent==null) {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.2",
                        new object[]{fName,SchemaSymbols.ELT_COMPLEXCONTENT},
                        complexContentElement);
            }

            // -----------------------------------------------------------------------
            // The content should be either "restriction" or "extension"
            // -----------------------------------------------------------------------
            string complexContentName = DOMUtil.GetLocalName(complexContent);
            if (complexContentName.Equals(SchemaSymbols.ELT_RESTRICTION, StringComparison.Ordinal))
                fDerivedBy = XSConstants.DERIVATION_RESTRICTION;
            else if (complexContentName.Equals(SchemaSymbols.ELT_EXTENSION, StringComparison.Ordinal)) {
                fDerivedBy = XSConstants.DERIVATION_EXTENSION;
                // xsd 1.1 - the derivedBy field is set on the complex type declaration
                // for later checking for targetNamespace constraints
                if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    fComplexTypeDecl.DerivationMethod = XSConstants.DERIVATION_EXTENSION;
                }
            }
            else {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                        new object[]{fName, complexContentName}, complexContent);
            }
            Element elemTmp = DOMUtil.GetNextSiblingElement(complexContent);
            if (elemTmp != null) {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                string siblingName = DOMUtil.GetLocalName(elemTmp);
                throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                        new object[]{fName, siblingName}, elemTmp);
            }

            object[] derivationTypeAttrValues = fAttrChecker.CheckAttributes(complexContent, false,
                    schemaDoc);
            QName baseTypeName = (QName)  derivationTypeAttrValues[XSAttributeChecker.ATTIDX_BASE];

            // -----------------------------------------------------------------------
            // Need a base type.  Check that it's a complex type
            // -----------------------------------------------------------------------
            if (baseTypeName==null) {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError("s4s-att-must-appear",
                        new object[]{complexContentName, "base"}, complexContent);
            }

            XSTypeDefinition type = (XSTypeDefinition)fSchemaHandler.GetGlobalDecl(schemaDoc,
                    XSDHandler.TYPEDECL_TYPE,
                    baseTypeName,
                    complexContent);

            if (type==null) {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError();
            }

            if (! (type is XSComplexTypeDecl)) {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                throw new ComplexTypeRecoverableError("src-ct.1",
                        new object[]{fName, type.Name}, complexContent);
            }
            XSComplexTypeDecl baseType = (XSComplexTypeDecl)type;
            fBaseType = baseType;

            // xsd 1.1 - the baseType field is set on the complex type declaration
            // for later checking for targetNamespace constraints
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fComplexTypeDecl.BaseType = fBaseType;
            }

            // -----------------------------------------------------------------------
            // Check that the base permits the derivation
            // -----------------------------------------------------------------------
            if ((baseType.Final & fDerivedBy)!=0) {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                string errorKey = (fDerivedBy==XSConstants.DERIVATION_EXTENSION) ?
                        "cos-ct-extends.1.1" : "derivation-ok-restriction.1";
                throw new ComplexTypeRecoverableError(errorKey,
                        new object[]{fName, fBaseType.Name}, complexContent);
            }

            // -----------------------------------------------------------------------
            // Skip over any potential annotations
            // -----------------------------------------------------------------------
            complexContent = DOMUtil.GetFirstChildElement(complexContent);

            if (complexContent != null) {
                // traverse annotation if any
                if (DOMUtil.GetLocalName(complexContent).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    AddAnnotation(TraverseAnnotationDecl(complexContent, derivationTypeAttrValues, false, schemaDoc));
                    complexContent = DOMUtil.GetNextSiblingElement(complexContent);
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(complexContent);
                    if (text != null) {
                        AddAnnotation(TraverseSyntheticAnnotation(complexContent, text, derivationTypeAttrValues, false, schemaDoc));
                    }
                }
                if (complexContent !=null &&
                        DOMUtil.GetLocalName(complexContent).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)){
                    fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                            new object[]{fName,SchemaSymbols.ELT_ANNOTATION}, complexContent);
                }
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(complexContent);
                if (text != null) {
                    AddAnnotation(TraverseSyntheticAnnotation(complexContent, text, derivationTypeAttrValues, false, schemaDoc));
                }
            }

            // add any assertions from the base types, for assertions to be processed
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                AddAssertsFromBaseTypes(fBaseType);
            }

            // -----------------------------------------------------------------------
            // Process the content.  Note:  should I try to catch any complexType errors
            // here in order to return the attr array?
            // -----------------------------------------------------------------------
            try {
                ProcessComplexContent(complexContent, mixedContent, true, schemaDoc,
                        grammar);
            } catch (ComplexTypeRecoverableError) {
                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                throw;
            }

            // -----------------------------------------------------------------------
            // Compose the final content and attribute uses
            // -----------------------------------------------------------------------
            XSParticleDecl baseContent = (XSParticleDecl)baseType.Particle;
            // XML Schema 1.1
            XSOpenContentDecl explicitOpenContent = null;

            if (fDerivedBy==XSConstants.DERIVATION_RESTRICTION) {

                // This is an RESTRICTION

                // N.B. derivation-ok-restriction.5.3 is checked under schema
                // full checking.   That's because we need to wait until locals are
                // traversed so that occurrence information is correct.
                if (fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED &&
                        baseType.ContentType != XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED) {
                    fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError("derivation-ok-restriction.5.4.1.2",
                            new object[]{fName, baseType.Name},
                            complexContent);
                }

                try {
                    MergeAttributes(baseType.AttrGrp, fAttrGrp, fName, false, complexContent);
                } catch (ComplexTypeRecoverableError) {
                    fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw;
                }
                // Remove prohibited uses.   Must be done after merge for RESTRICTION.
                fAttrGrp.RemoveProhibitedAttrs();

                if (baseType != SchemaGrammar.GetXSAnyType(fSchemaHandler.fSchemaVersion)) {
                    object[] errArgs = fAttrGrp.ValidRestrictionOf(fName, baseType.AttrGrp, fSchemaHandler.fXSConstraints);
                    if (errArgs != null) {
                        fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError((string)errArgs[errArgs.Length-1],
                                errArgs, complexContent);
                    }
                }
            }
            else {

                // This is an EXTENSION

                // Create the particle
                if (fParticle == null) {
                    fContentType = baseType.ContentType;
                    fXSSimpleType = (XSSimpleType)baseType.SimpleType;
                    fParticle = baseContent;
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                        explicitOpenContent = (XSOpenContentDecl) baseType.OpenContent;
                    }
                }
                else if (baseType.ContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY) {
                }
                else {
                    //
                    // Check if the contentType of the base is consistent with the new type
                    // cos-ct-extends.1.4.3.2
                    if (fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT &&
                            baseType.ContentType != XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT) {
                        fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("cos-ct-extends.1.4.3.2.2.1.a",
                                new object[]{fName}, complexContent);
                    }
                    else if (fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED &&
                            baseType.ContentType != XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED) {
                        fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("cos-ct-extends.1.4.3.2.2.1.b",
                                new object[]{fName}, complexContent);
                    }

                    // if the content of either type is an "all" model group, error.
                    bool baseIsAll = (((XSParticleDecl)baseType.Particle).fType == XSParticleDecl.PARTICLE_MODELGROUP
                                        && ((XSModelGroupImpl)(((XSParticleDecl)baseType.Particle)).fValue).fCompositor == XSModelGroupImpl.MODELGROUP_ALL);
                    bool derivedIsAll = (fParticle.fType == XSParticleDecl.PARTICLE_MODELGROUP
                                           && ((XSModelGroupImpl)fParticle.fValue).fCompositor == XSModelGroupImpl.MODELGROUP_ALL);

                    if (baseIsAll || derivedIsAll) {
                        // XML Schema 1.1
                        //
                        // 4.2.3.2 If the {term} of the base particle has {compositor} all
                        //   and the {term} of the effective content also has {compositor}
                        //   all, then a Particle whose properties are as follows:
                        // {min occurs}
                        //      the {min occurs} of the effective content.
                        // {max occurs}
                        //      1
                        // {term}
                        //      a model group whose {compositor} is all and whose {particles}
                        //        are the {particles} of the {term} of the base particle followed
                        //        by the {particles} of the {term} of the effective content.
                        if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1 && baseIsAll && derivedIsAll) {
                            // Schema Component Constraint: Particle Valid (Extension)
                            //   3.1 E's {min occurs} is the same as B's {min occurs}.
                            if (fParticle.fMinOccurs != baseContent.fMinOccurs) {
                                throw new ComplexTypeRecoverableError("cos-particle-extends.3.1",
                                        new object[]{}, complexContent);
                            }

                            XSModelGroupImpl group = new XSModelGroupImpl();
                            group.fCompositor = XSModelGroupImpl.MODELGROUP_ALL;
                            group.fParticleCount = ((XSModelGroupImpl)baseContent.fValue).fParticleCount + ((XSModelGroupImpl)fParticle.fValue).fParticleCount;
                            group.fParticles = new XSParticleDecl[group.fParticleCount];
                            Array.Copy(((XSModelGroupImpl)baseContent.fValue).fParticles, 0, group.fParticles, 0, ((XSModelGroupImpl)baseContent.fValue).fParticleCount);
                            Array.Copy(((XSModelGroupImpl)fParticle.fValue).fParticles, 0, group.fParticles, ((XSModelGroupImpl)baseContent.fValue).fParticleCount, ((XSModelGroupImpl)fParticle.fValue).fParticleCount);
                            group.fAnnotations = XSObjectListImpl.EMPTY_LIST;
                            // the particle to contain the above all
                            XSParticleDecl particle = new XSParticleDecl();
                            particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
                            particle.fValue = group;
                            particle.fAnnotations = XSObjectListImpl.EMPTY_LIST;
                            particle.fMinOccurs = fParticle.fMinOccurs;

                            fParticle = particle;
                            explicitOpenContent = (XSOpenContentDecl) baseType.OpenContent;
                        }
                        else {
                            fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                            fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                            throw new ComplexTypeRecoverableError("cos-all-limited.1.2",
                                    new object[]{}, complexContent);
                        }
                    }
                    // the "sequence" model group to contain both particles
                    else {
                        XSModelGroupImpl group = new XSModelGroupImpl();
                        group.fCompositor = XSModelGroupImpl.MODELGROUP_SEQUENCE;
                        group.fParticleCount = 2;
                        group.fParticles = new XSParticleDecl[2];
                        group.fParticles[0] = (XSParticleDecl)baseType.Particle;
                        group.fParticles[1] = fParticle;
                        group.fAnnotations = XSObjectListImpl.EMPTY_LIST;
                        // the particle to contain the above sequence
                        XSParticleDecl particle = new XSParticleDecl();
                        particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
                        particle.fValue = group;
                        particle.fAnnotations = XSObjectListImpl.EMPTY_LIST;

                        fParticle = particle;
                        if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                            explicitOpenContent = (XSOpenContentDecl) baseType.OpenContent;
                        }
                    }
                }

                // Remove prohibited uses.   Must be done before merge for EXTENSION.
                fAttrGrp.RemoveProhibitedAttrs();
                try {
                    MergeAttributes(baseType.AttrGrp, fAttrGrp, fName, true, complexContent);
                } catch (ComplexTypeRecoverableError) {
                    fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw;
                }
            }

            //------------------------------------------------------------------------
            // XML Schema 1.1
            // Applies open content, if present
            //------------------------------------------------------------------------
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                XSOpenContentDecl baseOpenContent = (XSOpenContentDecl) baseType.OpenContent;

                // Let the wildcard element be  the appropriate case among the following:
                //    5.1 If the <openContent> [child] is present , then the <openContent> [child].
                //    5.2 If the <openContent> [child] is not present, the <schema> ancestor has an <defaultOpenContent> [child], and one of the following is true
                //      5.2.1 the {variety} of the explicit content type is not empty
                //      5.2.2 the {variety} of the explicit content type is empty and the actual value of the appliesToEmpty [attribute] is true
                //      , then the <defaultOpenContent> [child] of the <schema>.
                //    5.3 otherwise absent.
                if (fOpenContent == null) {
                    if (schemaDoc.fDefaultOpenContent != null) {
                        if (fContentType != XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY || schemaDoc.fDefaultOpenContent.fAppliesToEmpty) {
                            fOpenContent = schemaDoc.fDefaultOpenContent;
                        }
                    }
                }

                // 6.1 If the wildcard element is absent or is present and has
                // mode = 'none', then the explicit content type.
                if (fOpenContent == null || fOpenContent.fMode == XSOpenContentConstants.MODE_NONE) {
                    fOpenContent = explicitOpenContent;
                }
                else {
                    // 6.2

                    // If the {variety} is empty, then a Particle as follows:
                    //   {min occurs} 1
                    //   {max occurs} 1
                    //   {term}       a model group whose {compositor} is sequence and whose {particles} is empty.
                    if (fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY) {
                        fParticle = XSConstraints.GetEmptySequence();
                        fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT;
                    }

                    // An Open Content as follows:
                    // Property    Value
                    // {mode}      The actual value of the mode [attribute] of the
                    //             wildcard element, if present, otherwise
                    //             interleave.
                    //
                    // {wildcard}  Let W be the wildcard corresponding to the <any>
                    //             [child] of the wildcard element. If the
                    //             {open content} of the explicit content type is
                    //             absent, then W; otherwise a wildcard whose
                    //             {process contents} and {annotations} are those of
                    //             W, and whose {namespace constraint} is the
                    //             wildcard union of the {namespace constraint} of W
                    //             and of {open content}.{wildcard} of the explicit
                    //             content type, as defined in Attribute Wildcard
                    //             Union (3.10.6.3).

                    // If explicit open content is null, no need to make any changes
                    if (explicitOpenContent != null && fOpenContent.fWildcard != null) {
                        XSOpenContentDecl oc = new XSOpenContentDecl();
                        oc.fMode = fOpenContent.fMode; // interleave by default
                        oc.fWildcard = fSchemaHandler.fXSConstraints.PerformUnionWith(fOpenContent.fWildcard, explicitOpenContent.fWildcard, fOpenContent.fWildcard.fProcessContents);
                        oc.fWildcard.fAnnotations = fOpenContent.fWildcard.fAnnotations;
                        fOpenContent = oc;
                    }
                }

                if (fDerivedBy == XSConstants.DERIVATION_EXTENSION && baseType.ContentType != XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY) {

                    // 1.4.3.2.2.3  One or more of the following is true:
                    //    1.4.3.2.2.3.1 B.{content type}.{open content} (call it BOT) is absent.
                    //    1.4.3.2.2.3.2 T.{content type}.{open content} (call it EOT) has {mode} interleave.
                    //    1.4.3.2.2.3.3 Both BOT and EOT have {mode} suffix.
                    //    1.4.3.2.2.4 If neither BOT nor EOT is absent, then BOT.{wildcard}.{namespace constraint} is a subset
                    //                of EOT.{wildcard}.{namespace constraint}, as defined by Wildcard Subset (3.10.6.2).

                    if (baseOpenContent != null && fOpenContent != baseOpenContent) {
                        // {open content} had a mode of 'none'
                        if (fOpenContent == null) {
                            fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                            fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                            throw new ComplexTypeRecoverableError("cos-ct-extends.1.4.3.2.2.3",
                                    new object[]{fName}, complexContent);
                        }
                        else {
                            // 1.4.3.2.2.3.2
                            // 1.4.3.2.2.3.3
                            if (fOpenContent.fMode == XSOpenContentConstants.MODE_SUFFIX) {
                                if (baseOpenContent.fMode != XSOpenContentConstants.MODE_SUFFIX) {
                                    fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                                    throw new ComplexTypeRecoverableError("cos-ct-extends.1.4.3.2.2.3.3",
                                            new object[]{fName}, complexContent);
                                }
                            }

                            // 1.4.3.2.2.4
                            if (!fSchemaHandler.fXSConstraints.IsSubsetOf(baseOpenContent.fWildcard, fOpenContent.fWildcard)) {
                                fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                                fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                                throw new ComplexTypeRecoverableError("cos-ct-extends.1.4.3.2.2.3.4",
                                        new object[]{fName}, complexContent);
                            }
                        }
                    }
                }
            } // end of fSchema11Support

            // and *finally* we can legitimately return the attributes!
            fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
            fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
        }

        // end of traverseComplexContent
        
        // This method merges attribute uses from the base, into the derived set.
        // The first duplicate attribute, if any, is returned.
        // LM: may want to merge with attributeGroup processing.
        private void MergeAttributes(XSAttributeGroupDecl fromAttrGrp, XSAttributeGroupDecl toAttrGrp, string typeName, bool extension, Element elem)
        {

            XSObjectList attrUseS = fromAttrGrp.AttributeUses;
            XSAttributeUseImpl  oneAttrUse = null;
            int attrCount = attrUseS.Length;
            for (int i=0; i<attrCount; i++) {
                oneAttrUse = (XSAttributeUseImpl)attrUseS.Item(i);
                XSAttributeUse existingAttrUse = toAttrGrp.GetAttributeUse(oneAttrUse.fAttrDecl.Namespace,
                        oneAttrUse.fAttrDecl.Name);
                if (existingAttrUse == null) {

                    string idName = toAttrGrp.AddAttributeUse(oneAttrUse, fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1);
                    if (idName != null) {
                        throw new ComplexTypeRecoverableError("ct-props-correct.5",
                                new object[]{typeName, idName, oneAttrUse.fAttrDecl.Name},
                                elem);
                    }
                }
                else if (existingAttrUse != oneAttrUse) {
                    if (extension) {
                        ReportSchemaError("ct-props-correct.4",
                                new object[]{typeName, oneAttrUse.fAttrDecl.Name},
                                elem);
                        // Recover by using the attribute use from the base type,
                        // to make the resulting schema "more valid".
                        toAttrGrp.ReplaceAttributeUse(existingAttrUse, oneAttrUse);
                    }
                }
            }
            // For extension, the wildcard must be formed by doing a union of the wildcards
            if (extension) {
                if (toAttrGrp.fAttributeWC==null) {
                    toAttrGrp.fAttributeWC = fromAttrGrp.fAttributeWC;
                }
                else if (fromAttrGrp.fAttributeWC != null) {
                    toAttrGrp.fAttributeWC = fSchemaHandler.fXSConstraints.PerformUnionWith(toAttrGrp.fAttributeWC, fromAttrGrp.fAttributeWC, toAttrGrp.fAttributeWC.fProcessContents);
                    if (toAttrGrp.fAttributeWC == null) {
                        // REVISIT: XML Schema 1.0 2nd edition doesn't actually specify this constraint. It's a bug in the spec
                        // which will eventually be fixed. We're just guessing what the error code will be. If it turns out to be
                        // something else we'll need to change it. -- mrglavas
                        throw new ComplexTypeRecoverableError("src-ct.5", new object[]{typeName}, elem);
                    }
                }
            }
        }

        /*
        * Find all assertions up in schema type hierarchy, and add them to the list of assertions to be processed.
        */
        private void AddAssertsFromBaseTypes(XSTypeDefinition baseSchemaType)
        {

            if (baseSchemaType != null) {
                if (baseSchemaType is XSComplexTypeDefinition) {
                   // if schema type is a 'complex type'
                   XSObjectList assertList = ((XSComplexTypeDefinition) baseSchemaType).Assertions;
                   for (int assertLstIdx = 0; assertLstIdx < assertList.Count; assertLstIdx++) {
                      // add assertion to the list, only if it's already not present
                      if (!AssertExists((XSAssertImpl) assertList[assertLstIdx])) {
                         AddAssertion((XSAssertImpl) assertList[assertLstIdx]);
                      }
                   }
                }
                else if (baseSchemaType is XSSimpleTypeDefinition) {
                    // if schema type is a 'simple type'
                    XSObjectList facets = ((XSSimpleTypeDefinition) baseSchemaType).MultiValueFacets;
                    for (int facetIdx = 0; facetIdx < facets.Length; facetIdx++) {
                        XSMultiValueFacet facet = (XSMultiValueFacet) facets.Item(facetIdx);
                        if (facet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_ASSERT) {
                            ArrayList assertionFacets = facet.Asserts;
                            for (int j = 0; j < assertionFacets.Count; j++) {
                               XSAssertImpl assertImpl = (XSAssertImpl)assertionFacets[j];
                               AddAssertion(assertImpl);
                            }
                            // among the facet list, there could be only one
                            // assertion facet (which is multi-valued). break from
                            // the loop.
                            break;

                        }
                    }
                }

                // invoke the method recursively (traverse up the type hierarchy)
                XSTypeDefinition ancestorType = baseSchemaType.BaseType;

                if (ancestorType != null && !((XS11TypeHelper.GetSchemaTypeName(ancestorType)).Equals(SchemaSymbols.ATTVAL_ANYTYPE, StringComparison.Ordinal) ||
                                               ancestorType.DerivedFrom(Constants.NS_XMLSCHEMA, SchemaSymbols.ATTVAL_ANYATOMICTYPE, XSConstants.DERIVATION_RESTRICTION))) {
                     AddAssertsFromBaseTypes(ancestorType);
                }
            }
        }

        // addAssertsFromBaseTypes
        
        
        /*
        * Check if an assertion already exists in the buffer.
        */
        private bool AssertExists(XSAssertImpl assertVal)
        {

            bool assertExists = false;

            if (fAssertions != null) {
              for (int i = 0; i < fAssertions.Length; i++) {
                if (fAssertions[i].Equals(assertVal)) {
                    assertExists = true;
                    break;
                }
              }
            }

            return assertExists;
        }

        // assertExists
        private void ProcessComplexContent(Element complexContentChild, bool isMixed, bool isDerivation, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            Element attrOrAssertNode = null;
            XSParticleDecl particle = null;

            // whether there is a particle with empty model group
            bool emptyParticle = false;
            string childName = (complexContentChild != null) ? DOMUtil.GetLocalName(complexContentChild) : null;

            // -------------------------------------------------------------
            // OPENCONTENT?, followed by GROUP, ALL, SEQUENCE or CHOICE,
            //   followed by attributes, if specified, followed by
            //   assertions if specified.
            // Note that it's possible that only attributes are specified.
            // -------------------------------------------------------------

            // XML Schema 1.1
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1 && childName != null &&
                    childName.Equals(SchemaSymbols.ELT_OPENCONTENT, StringComparison.Ordinal)) {
                fOpenContent = TraverseOpenContent(complexContentChild, schemaDoc, grammar, false);
                complexContentChild = DOMUtil.GetNextSiblingElement(complexContentChild);
                childName = (complexContentChild != null) ? DOMUtil.GetLocalName(complexContentChild) : null;
            }

            if (childName != null) {

                if (childName.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {

                    particle = fSchemaHandler.fGroupTraverser.TraverseLocal(complexContentChild,
                            schemaDoc, grammar);
                    attrOrAssertNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else if (childName.Equals(SchemaSymbols.ELT_SEQUENCE, StringComparison.Ordinal)) {
                    particle = TraverseSequence(complexContentChild,schemaDoc,grammar,
                            NOT_ALL_CONTEXT,fComplexTypeDecl);
                    if (particle != null) {
                        XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                        if (group.fParticleCount == 0)
                            emptyParticle = true;
                    }
                    attrOrAssertNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else if (childName.Equals(SchemaSymbols.ELT_CHOICE, StringComparison.Ordinal)) {
                    particle = TraverseChoice(complexContentChild,schemaDoc,grammar,
                            NOT_ALL_CONTEXT,fComplexTypeDecl);
                    if (particle != null && particle.fMinOccurs == 0) {
                        XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                        if (group.fParticleCount == 0)
                            emptyParticle = true;
                    }
                    attrOrAssertNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else if (childName.Equals(SchemaSymbols.ELT_ALL, StringComparison.Ordinal)) {
                    particle = TraverseAll(complexContentChild,schemaDoc,grammar,
                            PROCESSING_ALL_GP,fComplexTypeDecl);
                    if (particle != null) {
                        XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                        if (group.fParticleCount == 0)
                            emptyParticle = true;
                    }
                    attrOrAssertNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else {
                    // Should be attributes here - will check below...
                    attrOrAssertNode = complexContentChild;
                }
            }

            // Explicit content
            //
            // if the particle is empty because there is no non-annotation chidren,
            // we need to make the particle itself null (so that the effective
            // content is empty).
            if (emptyParticle) {
                // get the first child
                Element child = DOMUtil.GetFirstChildElement(complexContentChild);
                // if it's annotation, get the next one
                if (child != null) {
                    if (DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                }
                // if there is no (non-annotation) children, mark particle empty
                if (child == null)
                    particle = null;
                // child != null means we might have seen an element with
                // minOccurs == maxOccurs == 0
            }

            // Effective content
            //
            // 3.1 If the explicit content is empty then the appropriate case among the following:
            //     3.1.1 If the effective mixed is true, then A particle whose properties are as follows:
            //           {min occurs} 1
            //           {max occurs} 1
            //           {term}       a model group whose {compositor} is sequence and whose {particles} is empty
            //     3.1.2 otherwise empty
            // 3.2 otherwise the explicit content
            //
            if (particle == null && isMixed) {
                particle = XSConstraints.GetEmptySequence();
            }

            // XML Schema 1.1
            //
            // When dealing with a complex type that does not have a complexContent
            // or a simpleContent children, handle the wildcard element rules (open content)
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1 && !isDerivation) {
                // Let the wildcard element be  the appropriate case among the following:
                //    5.1 If the <openContent> [child] is present , then the <openContent> [child].
                //    5.2 If the <openContent> [child] is not present, the <schema> ancestor has an <defaultOpenContent> [child], and one of the following is true
                //      5.2.1 the {variety} of the explicit content type is not empty
                //      5.2.2 the {variety} of the explicit content type is empty and the actual value of the appliesToEmpty [attribute] is true
                //            , then the <defaultOpenContent> [child] of the <schema>.
                //    5.3 otherwise absent.
                if (fOpenContent == null) {
                    if (schemaDoc.fDefaultOpenContent != null) {
                        if (particle != null || schemaDoc.fDefaultOpenContent.fAppliesToEmpty) {
                            fOpenContent = schemaDoc.fDefaultOpenContent;
                        }
                    }
                }
                // 6.2 If the actual value of its mode [attribute] is 'none', then an absent {open content}
                else if (fOpenContent.fMode == XSOpenContentConstants.MODE_NONE) {
                    fOpenContent = null;
                }
            }
            // XML Schema 1.1
            //
            // Dealing with a complex type that has no complexContent/simpleContent child
            //
            // 6.3 Particle of Content type - based on wildcard element
            //
            if (particle == null && (!isDerivation && fOpenContent != null)) {
                particle = XSConstraints.GetEmptySequence();
            }

            fParticle = particle;

            // -----------------------------------------------------------------------
            // Set the content type
            // -----------------------------------------------------------------------
            if (fParticle == null)
                fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY;
            else if (isMixed)
                fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED;
            else
                fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT;


            // -------------------------------------------------------------
            // Now, process attributes
            // -------------------------------------------------------------
            if (attrOrAssertNode != null) {
                if (IsAttrOrAttrGroup(attrOrAssertNode)) {
                    Element node = TraverseAttrsAndAttrGrps(attrOrAssertNode,
                            fAttrGrp, schemaDoc, grammar, fComplexTypeDecl);

                    // Only remove prohibited attribute uses if this isn't a derived type
                    // Derivation-specific code worries about this elsewhere
                    if (!isDerivation) {
                        fAttrGrp.RemoveProhibitedAttrs();
                    }

                    if (node != null) {
                        if (IsAssert(node)) {
                            TraverseAsserts(node, schemaDoc, grammar, fComplexTypeDecl);
                        } else {
                            // a non assert element after attributes is an error
                            throw new ComplexTypeRecoverableError(
                                    "s4s-elt-invalid-content.1", new object[] {
                                            fName, DOMUtil.GetLocalName(node) },
                                    node);
                        }
                    }
                }
                else if (IsAssert(attrOrAssertNode)) {
                    TraverseAsserts(attrOrAssertNode, schemaDoc, grammar, fComplexTypeDecl);
                }
                else {
                    throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                            new object[]{fName,DOMUtil.GetLocalName(attrOrAssertNode)},
                            attrOrAssertNode);
                }
            }
        }

        // end processComplexContent
        private bool IsAttrOrAttrGroup(Element e)
        {
            string elementName = DOMUtil.GetLocalName(e);

            if (elementName.Equals(SchemaSymbols.ELT_ATTRIBUTE, StringComparison.Ordinal) ||
                    elementName.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal) ||
                    elementName.Equals(SchemaSymbols.ELT_ANYATTRIBUTE, StringComparison.Ordinal))
                return true;
            else
                return false;
        }

        /*
        * Check if a schema instruction is an 'assert' instruction.
        */
        private bool IsAssert(Element e)
        {

            return (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1
                    && DOMUtil.GetLocalName(e).Equals(SchemaSymbols.ELT_ASSERT, StringComparison.Ordinal));
        }

        /*
        * Traversal support for XML Schema 1.1, 'assertions'.
        */
        private void TraverseAsserts(Element assertElement, XSDocumentInfo schemaDoc, SchemaGrammar grammar, XSComplexTypeDecl enclosingCT)
        {

            object[] attrValues = fAttrChecker.CheckAttributes(assertElement, false, schemaDoc);
            string testStr = (string) attrValues[XSAttributeChecker.ATTIDX_XPATH];

            if (testStr != null) {
                // get 'annotation'
                Element childNode = DOMUtil.GetFirstChildElement(assertElement);
                XSAnnotationImpl annotation = null;
                // first child could be an annotation
                if (childNode != null) {
                    if (DOMUtil.GetLocalName(childNode).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        annotation = TraverseAnnotationDecl(childNode, attrValues, false, schemaDoc);
                        // now move on to the next child element
                        childNode = DOMUtil.GetNextSiblingElement(childNode);

                        if (childNode != null) {
                            // it's an error to have something after the annotation, in 'assert'
                            ReportSchemaError("s4s-elt-invalid-content.1", new object[] {
                                               DOMUtil.GetLocalName(assertElement),
                                               DOMUtil.GetLocalName(childNode) }, childNode);
                        }
                    } else {
                        string text = DOMUtil.GetSyntheticAnnotation(childNode);
                        if (text != null) {
                            annotation = TraverseSyntheticAnnotation(childNode, text, attrValues, false, schemaDoc);
                        }
                    }
                }

                XSObjectList annotations = null;
                if (annotation != null) {
                    annotations = new XSObjectListImpl();
                    ((XSObjectListImpl) annotations).AddXSObject(annotation);
                } else {
                    // if no annotations are present assign an empty list, for annotations.
                    annotations = XSObjectListImpl.EMPTY_LIST;
                }

                // create an assertion object
                XSAssertImpl assertImpl = new XSAssertImpl(enclosingCT, annotations, fSchemaHandler);
                Test testExpr = new Test(testStr, schemaDoc.fNamespaceSupport, assertImpl);
                string xpathDefaultNamespace = GetXPathDefaultNamespaceForAssert(assertElement, schemaDoc, attrValues);
                assertImpl.SetTest(testExpr, assertElement);
                assertImpl.XPathDefaultNamespace = xpathDefaultNamespace;
                SchemaNamespaceSupport schemaNamespaceSupport = NormalizeNsContextForAssertInOverride(schemaDoc, assertElement);
                assertImpl.XPath2NamespaceContext = schemaNamespaceSupport;
                string assertMessage = XMLChar.Trim(assertElement.GetAttributeNS(SchemaSymbols.URI_XERCES_EXTENSIONS, SchemaSymbols.ATT_ASSERT_MESSAGE));
                if (!"".Equals(assertMessage, StringComparison.Ordinal)) {
                   assertImpl.Message = assertMessage;
                }

                // add assertion object, to the list of assertions to be processed
                AddAssertion(assertImpl);

                Element sibling = DOMUtil.GetNextSiblingElement(assertElement);
                // if there is sibling element
                if (sibling != null) {
                    if (sibling.LocalName.Equals(SchemaSymbols.ELT_ASSERT, StringComparison.Ordinal)) {
                        // traverse sibling assertion elements recursively, till none is found
                        TraverseAsserts(sibling, schemaDoc, grammar, enclosingCT);
                    } else {
                        // a non-assert element after assert is an error
                        fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1", new object[] { fName, DOMUtil.GetLocalName(sibling) }, sibling);
                    }
                }
            } else {
                // 'test' attribute is mandatory on an <assert> element
                ReportSchemaError("src-assert.3.13.1", new object[] { DOMUtil.GetLocalName(assertElement), XS11TypeHelper.GetSchemaTypeName(enclosingCT) }, assertElement);
            }

            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
        }

        // traverseAsserts
        
        /*
        * For the case when xs:assert is present as descendant of xs:override, restoring part of namespace context
        * that is modified due to xs:override transformation.
        */
        private SchemaNamespaceSupport NormalizeNsContextForAssertInOverride(XSDocumentInfo schemaDoc, Element assertElement)
        {

            SchemaNamespaceSupport schemaNamespaceSupport = new SchemaNamespaceSupport(schemaDoc.fNamespaceSupport);
            XSDocumentInfo overridingSchemaDoc = fSchemaHandler.GetOverridingSchemaDocument(schemaDoc);
            Enumeration allPrefixes = null;

            if (overridingSchemaDoc != null) {
                allPrefixes = schemaNamespaceSupport.AllPrefixes;
                while (allPrefixes.HasMoreElements()) {
                    string prefix = (string)allPrefixes.NextElement();
                    if (IsNsDeclOnSchemaElementOfOverridenSchema(prefix, assertElement)) {
                        schemaNamespaceSupport.DeletePrefix(prefix);
                    }
                }

                Element overridingXsElem = fSchemaHandler.GetOverridingXSElement(schemaDoc);
                Attr[] attrNodes = DOMUtil.GetAttrs(overridingXsElem);
                for (int idx = 0; idx < attrNodes.Length; idx++) {
                    Attr attr = attrNodes[idx];
                    string attrName = attr.Name;
                    int indexOfColonInAttrName = attrName.IndexOf(':');
                    if (indexOfColonInAttrName != -1) {
                        string nsPrefix = attrName.Substring(indexOfColonInAttrName + 1);
                        string nsUri = attr.Value;
                        schemaNamespaceSupport.DeclarePrefix(nsPrefix, nsUri);
                    }
                }

                allPrefixes = overridingSchemaDoc.fNamespaceSupport.AllPrefixes;
                while (allPrefixes.HasMoreElements()) {
                    string prefix = (string)allPrefixes.NextElement();
                    if (!(prefix == XMLSymbols.PREFIX_XML || prefix == XMLSymbols.PREFIX_XMLNS || IsNsDeclOnComplexTypeTree(prefix, assertElement))) {
                        schemaNamespaceSupport.DeclarePrefix(prefix, overridingSchemaDoc.fNamespaceSupport.GetURI(prefix));
                    }
                }
            }

            return schemaNamespaceSupport;
        }

        // normalizeNsContextForAssertInOverride
        
        /*
        * During xs:assert evaluations that are descendant of xs:override, this method finds whether a given namespace prefix
        * is declared on xs:schema element of the overridden schema.
        */
        private bool IsNsDeclOnSchemaElementOfOverridenSchema(string prefix, Element assertElement)
        {

            bool isNamespaceDeclOnSchemaElement = false;

            Element docElement = DOMUtil.GetRoot(DOMUtil.GetDocument(assertElement));
            Attr[] attrNodes = DOMUtil.GetAttrs(docElement);
            for (int idx = 0; idx < attrNodes.Length; idx++) {
                Attr attr = attrNodes[idx];
                string attrName = attr.Name;
                int indexOfColonInAttrName = attrName.IndexOf(':');
                if (indexOfColonInAttrName != -1) {
                    string nsPrefix = attrName.Substring(indexOfColonInAttrName + 1);
                    if (nsPrefix.Equals(prefix, StringComparison.Ordinal)) {
                        isNamespaceDeclOnSchemaElement = true;
                        break;
                    }
                }
            }

            return isNamespaceDeclOnSchemaElement;
        }

        // isNsDeclOnSchemaElementOfOverridenSchema
        
        /*
        * During xs:assert evaluations that are descendant of xs:override, this method finds whether a given namespace prefix
        * is declared on XSD schema elements that are ancestors of xs:assert under evaluation, upto an XSD element that is child
        * of xs:schema element.
        */
        private bool IsNsDeclOnComplexTypeTree(string prefix, Element elem)
        {

            bool isNsDeclOnComplexTypeTree = false;

            Attr[] attrNodes = DOMUtil.GetAttrs(elem);
            for (int idx = 0; idx < attrNodes.Length; idx++) {
                Attr attr = attrNodes[idx];
                string attrName = attr.Name;
                int indexOfColonInAttrName = attrName.IndexOf(':');
                if (indexOfColonInAttrName != -1) {
                    string nsPrefix = attrName.Substring(indexOfColonInAttrName + 1);
                    if (nsPrefix.Equals(prefix, StringComparison.Ordinal)) {
                        isNsDeclOnComplexTypeTree = true;
                        break;
                    }
                }
            }

            if (!isNsDeclOnComplexTypeTree) {
                Element parentElem = DOMUtil.GetParent(elem);
                if (parentElem != DOMUtil.GetRoot(DOMUtil.GetDocument(parentElem))) {
                    isNsDeclOnComplexTypeTree = IsNsDeclOnComplexTypeTree(prefix, parentElem);
                }
            }

            return isNsDeclOnComplexTypeTree;
        }

        // isNsDeclOnComplexTypeTree
        
        /*
        * Get effective value of 'xpathDefaultNamespace' for assert.
        */
        private string GetXPathDefaultNamespaceForAssert(Element assertElement, XSDocumentInfo schemaDoc, object[] attrValues)
        {

            string xpathDefaultNamespace = (string) attrValues[XSAttributeChecker.ATTIDX_XPATHDEFAULTNS];

            if (xpathDefaultNamespace == null) {
                if (schemaDoc.fXpathDefaultNamespaceIs2PoundDefault) {
                    xpathDefaultNamespace = schemaDoc.fValidationContext.GetURI(XMLSymbols.EMPTY_STRING);
                    if (xpathDefaultNamespace != null) {
                        xpathDefaultNamespace = fSymbolTable.AddSymbol(xpathDefaultNamespace);
                    }
                }
                else {
                    xpathDefaultNamespace = schemaDoc.fXpathDefaultNamespace;
                }
            }

            if (xpathDefaultNamespace == null) {
                // REVISIT ...
                // attempt to determine value of 'xpathDefaultNamespace' by looking at ancestor xs:schema element. it's possible to
                // get value of 'xpathDefaultNamespace' from here, for example in case of <include> processing.
                Element schemaElementName = assertElement.OwnerDocument.DocumentElement;
                Attr xpathDefNamespaceAttrNode = schemaElementName.GetAttributeNode(SchemaSymbols.ATT_XPATH_DEFAULT_NS);
                if (xpathDefNamespaceAttrNode != null) {
                    xpathDefaultNamespace = xpathDefNamespaceAttrNode.Value;
                    if (SchemaSymbols.ATTVAL_TWOPOUNDTARGETNS.Equals(xpathDefaultNamespace, StringComparison.Ordinal)) {
                        xpathDefaultNamespace = schemaDoc.fTargetNamespace;
                    } else if (SchemaSymbols.ATTVAL_TWOPOUNDDEFAULTNS.Equals(xpathDefaultNamespace, StringComparison.Ordinal)) {
                        xpathDefaultNamespace = schemaDoc.fValidationContext.GetURI(XMLSymbols.EMPTY_STRING);
                        if (xpathDefaultNamespace != null) {
                            xpathDefaultNamespace = fSymbolTable.AddSymbol((string)xpathDefaultNamespace);
                        }
                        attrValues[XSAttributeChecker.ATTIDX_XPATHDEFAULTNS_TWOPOUNDDFLT] = true;
                    } else if (!xpathDefaultNamespace.Equals(SchemaSymbols.ATTVAL_TWOPOUNDLOCAL, StringComparison.Ordinal)){
                        // we have found namespace URI here
                        try {
                            TypeValidator anyUriDV = new AnyURIDV();
                            anyUriDV.GetActualValue(xpathDefaultNamespace, schemaDoc.fValidationContext);
                            xpathDefaultNamespace = fSymbolTable.AddSymbol(xpathDefaultNamespace);
                        } catch (InvalidDatatypeValueException) {
                            ReportSchemaError("cvc-datatype-valid.1.2.3", new object[] {xpathDefaultNamespace, "anyURI | ##defaultNamespace | ##targetNamespace | ##local"}, assertElement);
                        }
                    }
                }
            }

            return xpathDefaultNamespace;
        }

        // getXPathDefaultNamespaceForAssert
        
        
        /*
        * Generate a name for an anonymous type
        */
        private string GenAnonTypeName(Element complexTypeDecl)
        {

            // Generate a unique name for the anonymous type by concatenating together the
            // names of parent nodes
            // The name is quite good for debugging/error purposes, but we may want to
            // revisit how this is done for performance reasons (LM).
            StringBuilder typeName = new StringBuilder("#AnonType_");
            Element node = DOMUtil.GetParent(complexTypeDecl);
            while (node != null && (node != DOMUtil.GetRoot(DOMUtil.GetDocument(node)))) {
                typeName.Append(node.GetAttribute(SchemaSymbols.ATT_NAME));
                node = DOMUtil.GetParent(node);
            }
            return typeName.ToString();
        }

        private void HandleComplexTypeError(string messageId, object[] args, Element e)
        {

            if (messageId!=null) {
                ReportSchemaError(messageId, args, e);
            }

            //
            //  Mock up the typeInfo structure so that there won't be problems during
            //  validation
            //
            fBaseType = SchemaGrammar.GetXSAnyType(fSchemaHandler.fSchemaVersion);
            fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED;
            fXSSimpleType = null;
            fParticle = GetErrorContent();
            // REVISIT: do we need to remove all attribute uses already added into
            // the attribute group? maybe it's ok to leave them there. -SG
            fAttrGrp.fAttributeWC = GetErrorWildcard();
        }

        private void ContentBackup()
        {
            if(fGlobalStore == null) {
                fGlobalStore = new object [GLOBAL_NUM];
                fGlobalStorePos = 0;
            }
            if(fGlobalStorePos == fGlobalStore.Length) {
                object [] newArray = new object[fGlobalStorePos+GLOBAL_NUM];
                Array.Copy(fGlobalStore, 0, newArray, 0, fGlobalStorePos);
                fGlobalStore = newArray;
            }
            fGlobalStore[fGlobalStorePos++] = fComplexTypeDecl;
            fGlobalStore[fGlobalStorePos++] = fIsAbstract?true:false;
            fGlobalStore[fGlobalStorePos++] = fName ;
            fGlobalStore[fGlobalStorePos++] = fTargetNamespace;
            // let's save ourselves a couple of objects...
            fGlobalStore[fGlobalStorePos++] = JavaInteger.ValueOf((fDerivedBy << 16) + fFinal);
            fGlobalStore[fGlobalStorePos++] = JavaInteger.ValueOf((fBlock << 16) + fContentType);
            fGlobalStore[fGlobalStorePos++] = fBaseType;
            fGlobalStore[fGlobalStorePos++] = fAttrGrp;
            fGlobalStore[fGlobalStorePos++] = fParticle;
            fGlobalStore[fGlobalStorePos++] = fXSSimpleType;
            fGlobalStore[fGlobalStorePos++] = fAnnotations;
            fGlobalStore[fGlobalStorePos++] = fOpenContent;
            fGlobalStore[fGlobalStorePos++] = fAssertions;
        }

        private void ContentRestore()
        {
            fAssertions = (XSAssertImpl[])fGlobalStore[--fGlobalStorePos];
            fOpenContent = (XSOpenContentDecl)fGlobalStore[--fGlobalStorePos];
            fAnnotations = (XSAnnotationImpl [])fGlobalStore[--fGlobalStorePos];
            fXSSimpleType = (XSSimpleType)fGlobalStore[--fGlobalStorePos];
            fParticle = (XSParticleDecl)fGlobalStore[--fGlobalStorePos];
            fAttrGrp = (XSAttributeGroupDecl)fGlobalStore[--fGlobalStorePos];
            fBaseType = (XSTypeDefinition)fGlobalStore[--fGlobalStorePos];
            int i = ((int?)(fGlobalStore[--fGlobalStorePos])).Value;
            fBlock = (short)(i >> 16);
            fContentType = (short)i;
            i = ((int?)(fGlobalStore[--fGlobalStorePos])).Value;
            fDerivedBy = (short)(i >> 16);
            fFinal = (short)i;
            fTargetNamespace = (string)fGlobalStore[--fGlobalStorePos];
            fName = (string)fGlobalStore[--fGlobalStorePos];
            fIsAbstract = ((bool?)fGlobalStore[--fGlobalStorePos]).Value;
            fComplexTypeDecl = (XSComplexTypeDecl)fGlobalStore[--fGlobalStorePos];
        }

        private void AddAnnotation(XSAnnotationImpl annotation)
        {
            if(annotation == null)
                return;
            // it isn't very likely that there will be more than one annotation
            // in a complexType decl. This saves us from having to push/pop
            // one more object from the fGlobalStore, and that's bound
            // to be a savings for most applications
            if(fAnnotations == null) {
                fAnnotations = new XSAnnotationImpl[1];
            } else {
                XSAnnotationImpl [] tempArray = new XSAnnotationImpl[fAnnotations.Length + 1];
                Array.Copy(fAnnotations, 0, tempArray, 0, fAnnotations.Length);
                fAnnotations = tempArray;
            }
            fAnnotations[fAnnotations.Length-1] = annotation;
        }

        private void AddAssertion(XSAssertImpl assertion)
        {
            if (assertion == null) {
                return;
            }

            if (fAssertions == null) {
                fAssertions = new XSAssertImpl[1];
            }
            else {
                XSAssertImpl [] tempArray = new XSAssertImpl[fAssertions.Length + 1];
                Array.Copy(fAssertions, 0, tempArray, 0, fAssertions.Length);
                fAssertions = tempArray;
            }
            fAssertions[fAssertions.Length-1] = assertion;
        }
    }
}
