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
// (org/apache/xerces/impl/xs/traversers/XSDComplexTypeTraverser.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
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
    /// A complex type definition schema component traverser.
    ///
    /// <complexType
    ///   abstract = boolean : false
    ///   block = (#all | List of (extension | restriction))
    ///   final = (#all | List of (extension | restriction))
    ///   id = ID
    ///   mixed = boolean : false
    ///   name = NCName
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?, (simpleContent | complexContent |
    ///            ((group | all | choice | sequence)?,
    ///            ((attribute | attributeGroup)*, anyAttribute?))))
    /// </complexType>
    /// </summary>
    internal class XSDComplexTypeTraverser : XSDAbstractParticleTraverser
    {
        // size of stack to hold globals:
        private const int GLOBAL_NUM = 11;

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
        internal virtual XSComplexTypeDecl TraverseLocal(Element complexTypeNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {


            object[] attrValues = fAttrChecker.CheckAttributes(complexTypeNode, false,
                    schemaDoc);
            string complexTypeName = GenAnonTypeName(complexTypeNode);
            ContentBackup();
            XSComplexTypeDecl type = TraverseComplexTypeDecl(complexTypeNode,
                    complexTypeName, attrValues, schemaDoc, grammar);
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
                    complexTypeName, attrValues, schemaDoc, grammar);
            ContentRestore();
            // need to add the type to the grammar for later constraint checking
            grammar.AddComplexTypeDecl(type, fSchemaHandler.Element2Locator(complexTypeNode));

            if (complexTypeName == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_COMPLEXTYPE, SchemaSymbols.ATT_NAME}, complexTypeNode);
                type = null;
            } else {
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

        private XSComplexTypeDecl TraverseComplexTypeDecl(Element complexTypeDecl, string complexTypeName, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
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

            Element child = null;

            try {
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
                    fBaseType = SchemaGrammar.fAnyType;
                    fDerivedBy = XSConstants.DERIVATION_RESTRICTION;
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
                    TraverseComplexContent(child, mixedAtt.Value,
                            schemaDoc, grammar);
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
                    // GROUP, ALL, SEQUENCE or CHOICE, followed by optional attributes
                    // Note that it's possible that only attributes are specified.
                    //

                    // set the base to the anyType
                    fBaseType = SchemaGrammar.fAnyType;
                    fDerivedBy = XSConstants.DERIVATION_RESTRICTION;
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
                            fAnnotations == null? 0 : fAnnotations.Length));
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
            else if (simpleContentName.Equals(SchemaSymbols.ELT_EXTENSION, StringComparison.Ordinal))
                fDerivedBy = XSConstants.DERIVATION_EXTENSION;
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

            // -----------------------------------------------------------------------
            // Process a RESTRICTION
            // -----------------------------------------------------------------------
            if (fDerivedBy == XSConstants.DERIVATION_RESTRICTION) {

                // -----------------------------------------------------------------------
                // There may be a simple type definition in the restriction element
                // The data type validator will be based on it, if specified
                // -----------------------------------------------------------------------
                if (simpleContent !=null &&
                        DOMUtil.GetLocalName(simpleContent).Equals(SchemaSymbols.ELT_SIMPLETYPE , StringComparison.Ordinal)) {

                    XSSimpleType dv = fSchemaHandler.fSimpleTypeTraverser.TraverseLocal(
                            simpleContent, schemaDoc, grammar);
                    if (dv == null) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError();
                    }
                    //check that this datatype validator is validly derived from the base
                    //according to derivation-ok-restriction 5.1.2.1

                    if (baseValidator != null &&
                            !XSConstraints.CheckSimpleDerivationOk(dv, baseValidator,
                                    baseValidator.Final)) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("derivation-ok-restriction.5.2.2.1",
                                new object[]{fName, dv.Name, baseValidator.Name},
                                simpleContent);
                    }
                    baseValidator = dv;
                    simpleContent = DOMUtil.GetNextSiblingElement(simpleContent);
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
                Element attrNode = null;
                XSFacets facetData = null;
                short presentFacets = 0 ;
                short fixedFacets = 0 ;

                if (simpleContent!=null) {
                    FacetInfo fi = TraverseFacets(simpleContent, fComplexTypeDecl, baseValidator, schemaDoc);
                    attrNode = fi.nodeAfterFacets;
                    facetData = fi.facetdata;
                    presentFacets = fi.fPresentFacets;
                    fixedFacets = fi.fFixedFacets;
                }

                string name = GenAnonTypeName(simpleContentElement);
                fXSSimpleType = fSchemaHandler.fDVFactory.CreateTypeRestriction(name,schemaDoc.fTargetNamespace,(short)0,baseValidator,null);
                try{
                    fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
                    fXSSimpleType.ApplyFacets(facetData, presentFacets, fixedFacets, fValidationState);
                }catch(InvalidDatatypeFacetException ex){
                    ReportSchemaError(ex.Key, ex.Args, simpleContent);
                    // Recreate the type, ignoring the facets
                    fXSSimpleType = fSchemaHandler.fDVFactory.CreateTypeRestriction(name,schemaDoc.fTargetNamespace,(short)0,baseValidator,null);
                }
                if (fXSSimpleType is XSSimpleTypeDecl) {
                    ((XSSimpleTypeDecl)fXSSimpleType).Anonymous = true;
                }

                // -----------------------------------------------------------------------
                // Traverse any attributes
                // -----------------------------------------------------------------------
                if (attrNode != null) {
                    if (!IsAttrOrAttrGroup(attrNode)) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,DOMUtil.GetLocalName(attrNode)},
                                attrNode);
                    }
                    Element node=TraverseAttrsAndAttrGrps(attrNode,fAttrGrp,
                            schemaDoc,grammar,fComplexTypeDecl);
                    if (node!=null) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,DOMUtil.GetLocalName(node)},
                                node);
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

                object[] errArgs=fAttrGrp.ValidRestrictionOf(fName, baseComplexType.AttrGrp);
                if (errArgs != null) {
                    fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                    fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                    throw new ComplexTypeRecoverableError((string)errArgs[errArgs.Length-1],
                            errArgs, attrNode);
                }

            }
            // -----------------------------------------------------------------------
            // Process a EXTENSION
            // -----------------------------------------------------------------------
            else {
                fXSSimpleType = baseValidator;
                if (simpleContent != null) {
                    // -----------------------------------------------------------------------
                    // Traverse any attributes
                    // -----------------------------------------------------------------------
                    Element attrNode = simpleContent;
                    if (!IsAttrOrAttrGroup(attrNode)) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,DOMUtil.GetLocalName(attrNode)},
                                attrNode);
                    }
                    Element node=TraverseAttrsAndAttrGrps(attrNode,fAttrGrp,
                            schemaDoc,grammar,fComplexTypeDecl);

                    if (node!=null) {
                        fAttrChecker.ReturnAttrArray(simpleContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                                new object[]{fName,DOMUtil.GetLocalName(node)},
                                node);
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

        private void TraverseComplexContent(Element complexContentElement, bool mixedOnType, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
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
            else if (complexContentName.Equals(SchemaSymbols.ELT_EXTENSION, StringComparison.Ordinal))
                fDerivedBy = XSConstants.DERIVATION_EXTENSION;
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

                if (baseType != SchemaGrammar.fAnyType) {
                    object[] errArgs = fAttrGrp.ValidRestrictionOf(fName, baseType.AttrGrp);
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
                    if (fParticle.fType == XSParticleDecl.PARTICLE_MODELGROUP &&
                            ((XSModelGroupImpl)fParticle.fValue).fCompositor == XSModelGroupImpl.MODELGROUP_ALL ||
                            ((XSParticleDecl)baseType.Particle).fType == XSParticleDecl.PARTICLE_MODELGROUP &&
                            ((XSModelGroupImpl)(((XSParticleDecl)baseType.Particle)).fValue).fCompositor == XSModelGroupImpl.MODELGROUP_ALL) {
                        fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
                        fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
                        throw new ComplexTypeRecoverableError("cos-all-limited.1.2",
                                new object[]{}, complexContent);
                    }
                    // the "sequence" model group to contain both particles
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

            // and *finally* we can legitimately return the attributes!
            fAttrChecker.ReturnAttrArray(complexContentAttrValues, schemaDoc);
            fAttrChecker.ReturnAttrArray(derivationTypeAttrValues, schemaDoc);
        }

        // end of traverseComplexContent
        
        
        // This method merges attribute uses from the base, into the derived set.
        // LM: may want to merge with attributeGroup processing.
        private void MergeAttributes(XSAttributeGroupDecl fromAttrGrp, XSAttributeGroupDecl toAttrGrp, string typeName, bool extension, Element elem)
        {

            XSObjectList attrUseS = fromAttrGrp.AttributeUses;
            XSAttributeUseImpl oneAttrUse = null;
            int attrCount = attrUseS.Length;
            for (int i=0; i<attrCount; i++) {
                oneAttrUse = (XSAttributeUseImpl)attrUseS.Item(i);
                XSAttributeUse existingAttrUse = toAttrGrp.GetAttributeUse(oneAttrUse.fAttrDecl.Namespace,
                        oneAttrUse.fAttrDecl.Name);
                if (existingAttrUse == null) {

                    string idName = toAttrGrp.AddAttributeUse(oneAttrUse);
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
                    toAttrGrp.fAttributeWC = toAttrGrp.fAttributeWC.PerformUnionWith(fromAttrGrp.fAttributeWC, toAttrGrp.fAttributeWC.fProcessContents);
                    if (toAttrGrp.fAttributeWC == null) {
                        // REVISIT: XML Schema 1.0 2nd edition doesn't actually specify this constraint. It's a bug in the spec
                        // which will eventually be fixed. We're just guessing what the error code will be. If it turns out to be
                        // something else we'll need to change it. -- mrglavas
                        throw new ComplexTypeRecoverableError("src-ct.5", new object[]{typeName}, elem);
                    }
                }

            }
        }

        private void ProcessComplexContent(Element complexContentChild, bool isMixed, bool isDerivation, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            Element attrNode = null;
            XSParticleDecl particle = null;

            // whether there is a particle with empty model group
            bool emptyParticle = false;
            if (complexContentChild != null) {
                // -------------------------------------------------------------
                // GROUP, ALL, SEQUENCE or CHOICE, followed by attributes, if specified.
                // Note that it's possible that only attributes are specified.
                // -------------------------------------------------------------


                string childName = DOMUtil.GetLocalName(complexContentChild);

                if (childName.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {

                    particle = fSchemaHandler.fGroupTraverser.TraverseLocal(complexContentChild,
                            schemaDoc, grammar);
                    attrNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else if (childName.Equals(SchemaSymbols.ELT_SEQUENCE, StringComparison.Ordinal)) {
                    particle = TraverseSequence(complexContentChild,schemaDoc,grammar,
                            NOT_ALL_CONTEXT,fComplexTypeDecl);
                    if (particle != null) {
                        XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                        if (group.fParticleCount == 0)
                            emptyParticle = true;
                    }
                    attrNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else if (childName.Equals(SchemaSymbols.ELT_CHOICE, StringComparison.Ordinal)) {
                    particle = TraverseChoice(complexContentChild,schemaDoc,grammar,
                            NOT_ALL_CONTEXT,fComplexTypeDecl);
                    if (particle != null && particle.fMinOccurs == 0) {
                        XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                        if (group.fParticleCount == 0)
                            emptyParticle = true;
                    }
                    attrNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else if (childName.Equals(SchemaSymbols.ELT_ALL, StringComparison.Ordinal)) {
                    particle = TraverseAll(complexContentChild,schemaDoc,grammar,
                            PROCESSING_ALL_GP,fComplexTypeDecl);
                    if (particle != null) {
                        XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                        if (group.fParticleCount == 0)
                            emptyParticle = true;
                    }
                    attrNode = DOMUtil.GetNextSiblingElement(complexContentChild);
                }
                else {
                    // Should be attributes here - will check below...
                    attrNode = complexContentChild;
                }
            }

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

            if (particle == null && isMixed) {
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
            if (attrNode != null) {
                if (!IsAttrOrAttrGroup(attrNode)) {
                    throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                            new object[]{fName,DOMUtil.GetLocalName(attrNode)},
                            attrNode);
                }
                Element node =
                    TraverseAttrsAndAttrGrps(attrNode,fAttrGrp,schemaDoc,grammar,fComplexTypeDecl);
                if (node!=null) {
                    throw new ComplexTypeRecoverableError("s4s-elt-invalid-content.1",
                            new object[]{fName,DOMUtil.GetLocalName(node)},
                            node);
                }
                // Only remove prohibited attribute uses if this isn't a derived type
                // Derivation-specific code worries about this elsewhere
                if (!isDerivation) {
                    fAttrGrp.RemoveProhibitedAttrs();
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

        private void TraverseSimpleContentDecl(Element simpleContentDecl)
        {
        }

        private void TraverseComplexContentDecl(Element complexContentDecl, bool mixedOnComplexTypeDecl)
        {
        }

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
            fBaseType = SchemaGrammar.fAnyType;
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
        }

        private void ContentRestore()
        {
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
    }
}
