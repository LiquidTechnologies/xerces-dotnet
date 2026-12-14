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
// (org/apache/xerces/impl/xs/traversers/XSDAbstractTraverser.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Util;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// Class <c>XSDAbstractTraverser</c> serves as the base class for all
    /// other <c>XSD???Traverser</c>s. It holds the common data and provides
    /// a unified way to initialize these data.
    /// </summary>
    internal abstract class XSDAbstractTraverser
    {
        protected internal const string NO_NAME = "(no name)";

        // Flags for checkOccurrences to indicate any special
        // restrictions on minOccurs and maxOccurs relating to "all".
        //    NOT_ALL_CONTEXT    - not processing an <all>
        //    PROCESSING_ALL_EL  - processing an <element> in an <all>
        //    GROUP_REF_WITH_ALL - processing <group> reference that contained <all>
        //    CHILD_OF_GROUP     - processing a child of a model group definition
        //    PROCESSING_ALL_GP  - processing an <all> group itself
        protected internal const int NOT_ALL_CONTEXT = 0;

        protected internal const int PROCESSING_ALL_EL = 1;

        protected internal const int GROUP_REF_WITH_ALL = 2;

        protected internal const int CHILD_OF_GROUP = 4;

        protected internal const int PROCESSING_ALL_GP = 8;

        //Shared data
        protected internal XSDHandler fSchemaHandler = null;

        protected internal SymbolTable fSymbolTable = null;

        protected internal XSAttributeChecker fAttrChecker = null;

        protected internal bool fValidateAnnotations = false;

        // a vector to store all the assertions up in the type hierarchy
        private ArrayList baseAsserts = new ArrayList();

        // used to validate default/fixed attribute values
        internal ValidationState fValidationState = new ValidationState();

        internal XSDAbstractTraverser(XSDHandler handler, XSAttributeChecker attrChecker)
        {
            fSchemaHandler = handler;
            fAttrChecker = attrChecker;
        }

        internal virtual void Reset(SymbolTable symbolTable, bool validateAnnotations, CultureInfo locale)
        {
            fSymbolTable = symbolTable;
            fValidateAnnotations = validateAnnotations;
            fValidationState.SetExtraChecking(false);
            fValidationState.SetSymbolTable(symbolTable);
            fValidationState.Locale = locale;
            fValidationState.TypeValidatorHelper = fSchemaHandler.fTypeValidatorHelper;
        }

        // traverse the annotation declaration
        // REVISIT: how to pass the parentAttrs? as DOM attributes?
        //          as name/value pairs (string)? in parsed form?
        // @return XSAnnotationImpl object
        internal virtual XSAnnotationImpl TraverseAnnotationDecl(Element annotationDecl, object[] parentAttrs, bool isGlobal, XSDocumentInfo schemaDoc)
        {
            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(annotationDecl, isGlobal, schemaDoc);
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            string contents = DOMUtil.GetAnnotation(annotationDecl);
            Element child = DOMUtil.GetFirstChildElement(annotationDecl);
            if (child != null) {
                do {
                    string name = DOMUtil.GetLocalName(child);

                    // the only valid children of "annotation" are
                    // "appinfo" and "documentation"
                    if (!((name.Equals(SchemaSymbols.ELT_APPINFO, StringComparison.Ordinal)) ||
                            (name.Equals(SchemaSymbols.ELT_DOCUMENTATION, StringComparison.Ordinal)))) {
                        ReportSchemaError("src-annotation", new object[]{name}, child);
                    }
                    else {
                        // General Attribute Checking
                        // There is no difference between global or local appinfo/documentation,
                        // so we assume it's always global.
                        attrValues = fAttrChecker.CheckAttributes(child, true, schemaDoc);
                        fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                    }

                    child = DOMUtil.GetNextSiblingElement(child);
                }
                while (child != null);
            }
            // if contents was null, must have been some kind of error;
            // nothing to contribute to PSVI
            if (contents == null) return null;

            // find the grammar; fSchemaHandler must be known!
            SchemaGrammar grammar = fSchemaHandler.GetGrammar(schemaDoc.fTargetNamespace);
            // fish out local attributes passed from parent
            ArrayList annotationLocalAttrs = (ArrayList)parentAttrs[XSAttributeChecker.ATTIDX_NONSCHEMA];
            // optimize for case where there are no local attributes
            if(annotationLocalAttrs != null && !annotationLocalAttrs.JavaIsEmpty()) {
                StringBuilder localStrBuffer = new StringBuilder(64);
                localStrBuffer.Append(' ');
                // Vector should contain rawname value pairs
                int i = 0;
                while (i < annotationLocalAttrs.Count) {
                    string rawname = (string)annotationLocalAttrs[i++];
                    int colonIndex = rawname.IndexOf(':');
                    string prefix, localpart;
                    if (colonIndex == -1) {
                        prefix = "";
                        localpart = rawname;
                    }
                    else {
                        prefix = rawname.Substring(0, colonIndex);
                        localpart = rawname.Substring(colonIndex+1);
                    }
                    string uri = schemaDoc.fNamespaceSupport.GetURI(fSymbolTable.AddSymbol(prefix));
                    if (annotationDecl.GetAttributeNS(uri, localpart).Length != 0) {
                        i++; // skip the next value, too
                        continue;
                    }
                    localStrBuffer.Append(rawname)
                    .Append("=\"");
                    string value = (string)annotationLocalAttrs[i++];
                    // search for pesky "s and <s within attr value:
                    value = ProcessAttValue(value);
                    localStrBuffer.Append(value)
                    .Append("\" ");
                }
                // and now splice it into place; immediately after the annotation token, for simplicity's sake
                StringBuilder contentBuffer = new StringBuilder(contents.Length + localStrBuffer.Length);
                int annotationTokenEnd = contents.IndexOf(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal);
                // annotation must occur somewhere or we're in big trouble...
                if(annotationTokenEnd == -1) return null;
                annotationTokenEnd += SchemaSymbols.ELT_ANNOTATION.Length;
                contentBuffer.Append(contents.Substring(0, annotationTokenEnd));
                contentBuffer.Append(localStrBuffer.ToString());
                contentBuffer.Append(contents.Substring(annotationTokenEnd, contents.Length - annotationTokenEnd));
                string annotation = contentBuffer.ToString();
                if (fValidateAnnotations) {
                    schemaDoc.AddAnnotation(new XSAnnotationInfo(annotation, annotationDecl));
                }
                return new XSAnnotationImpl(annotation, grammar);
            } else {
                if (fValidateAnnotations) {
                    schemaDoc.AddAnnotation(new XSAnnotationInfo(contents, annotationDecl));
                }
                return new XSAnnotationImpl(contents, grammar);
            }
        }

        internal virtual XSAnnotationImpl TraverseSyntheticAnnotation(Element annotationParent, string initialContent, object[] parentAttrs, bool isGlobal, XSDocumentInfo schemaDoc)
        {

            string contents = initialContent;

            // find the grammar; fSchemaHandler must be known!
            SchemaGrammar grammar = fSchemaHandler.GetGrammar(schemaDoc.fTargetNamespace);
            // fish out local attributes passed from parent
            ArrayList annotationLocalAttrs = (ArrayList)parentAttrs[XSAttributeChecker.ATTIDX_NONSCHEMA];
            // optimize for case where there are no local attributes
            if (annotationLocalAttrs != null && !annotationLocalAttrs.JavaIsEmpty()) {
                StringBuilder localStrBuffer = new StringBuilder(64);
                localStrBuffer.Append(' ');
                // Vector should contain rawname value pairs
                int i = 0;
                while (i < annotationLocalAttrs.Count) {
                    string rawname = (string)annotationLocalAttrs[i++];
                    int colonIndex = rawname.IndexOf(':');
                    string prefix, localpart;
                    if (colonIndex == -1) {
                        prefix = "";
                        localpart = rawname;
                    }
                    else {
                        prefix = rawname.Substring(0, colonIndex);
                        localpart = rawname.Substring(colonIndex+1);
                    }
                    string uri = schemaDoc.fNamespaceSupport.GetURI(fSymbolTable.AddSymbol(prefix));
                    localStrBuffer.Append(rawname)
                    .Append("=\"");
                    string value = (string)annotationLocalAttrs[i++];
                    // search for pesky "s and <s within attr value:
                    value = ProcessAttValue(value);
                    localStrBuffer.Append(value)
                    .Append("\" ");
                }
                // and now splice it into place; immediately after the annotation token, for simplicity's sake
                StringBuilder contentBuffer = new StringBuilder(contents.Length + localStrBuffer.Length);
                int annotationTokenEnd = contents.IndexOf(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal);
                // annotation must occur somewhere or we're in big trouble...
                if(annotationTokenEnd == -1) return null;
                annotationTokenEnd += SchemaSymbols.ELT_ANNOTATION.Length;
                contentBuffer.Append(contents.Substring(0, annotationTokenEnd));
                contentBuffer.Append(localStrBuffer.ToString());
                contentBuffer.Append(contents.Substring(annotationTokenEnd, contents.Length - annotationTokenEnd));
                string annotation = contentBuffer.ToString();
                if (fValidateAnnotations) {
                    schemaDoc.AddAnnotation(new XSAnnotationInfo(annotation, annotationParent));
                }
                return new XSAnnotationImpl(annotation, grammar);
            } else {
                if (fValidateAnnotations) {
                    schemaDoc.AddAnnotation(new XSAnnotationInfo(contents, annotationParent));
                }
                return new XSAnnotationImpl(contents, grammar);
            }
        }

        // the QName simple type used to resolve qnames
        // REVISIT: using 1.0 xs:QName
        private static readonly XSSimpleType fQNameDV = (XSSimpleType)SchemaGrammar.GetS4SGrammar(Constants.SCHEMA_VERSION_1_0).GetGlobalTypeDecl(SchemaSymbols.ATTVAL_QNAME);

        // Temp data structures to be re-used in traversing facets
        private StringBuilder fPattern = new StringBuilder();

        private readonly XSFacets xsFacets = new XSFacets();

        internal sealed class FacetInfo
        {
            internal readonly XSFacets facetdata;

            internal readonly Element nodeAfterFacets;

            internal readonly short fPresentFacets;

            internal readonly short fFixedFacets;

            internal FacetInfo(XSFacets facets, Element nodeAfterFacets, short presentFacets, short fixedFacets)
            {
                facetdata = facets;
                this.nodeAfterFacets = nodeAfterFacets;
                fPresentFacets = presentFacets;
                fFixedFacets = fixedFacets;
            }
        }

        /*
        * Finding all assertions up in the type hierarchy
        */
        private void GetAssertsFromBaseTypes(XSSimpleType baseValidator)
        {
            XSObjectList multiValFacetsOfBaseType = baseValidator.MultiValueFacets;

            for (int i = 0; i < multiValFacetsOfBaseType.Length; i++) {
                XSMultiValueFacet mvFacet = (XSMultiValueFacet) multiValFacetsOfBaseType.Item(i);
                if (mvFacet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_ASSERT) {
                    // add asserts to the global Vector object
                    ArrayList assertsToAdd = mvFacet.Asserts;
                    for (int j = 0; j < assertsToAdd.Count; j++) {
                       // add assertion to the list, only if it's already not present
                       if (!AssertExists((XSAssertImpl)assertsToAdd[j])) {
                           baseAsserts.Add(assertsToAdd[j]);
                       }
                    }
                    break;
                }
            }

            // invoke the method recursively. go up the type hierarchy.
            if (baseValidator.BaseType != null) {
                GetAssertsFromBaseTypes((XSSimpleType)baseValidator.BaseType);
            }
        }

        // getAssertsFromBaseTypes
        
        /*
        * Check if an assertion already exists in the buffer
        */
        private bool AssertExists(XSAssertImpl assertVal)
        {
            bool assertExists = false;

            for (int i = 0; i < baseAsserts.Count; i++) {
                if (((XSAssertImpl)baseAsserts[i]).Equals(assertVal)) {
                    assertExists = true;
                    break;
                }
            }

            return assertExists;
        }

        // assertExists
        internal virtual FacetInfo TraverseFacets(Element content, XSTypeDefinition typeDef, XSSimpleType baseValidator, XSDocumentInfo schemaDoc)
        {

            short facetsPresent = 0 ;
            short facetsFixed = 0; // facets that have fixed="true"
            string facet;
            bool hasQName = ContainsQName(baseValidator);
            ArrayList enumData = null;
            ArrayList assertData = null;
            XSObjectListImpl enumAnnotations = null;
            XSObjectListImpl patternAnnotations = null;
            ArrayList enumNSDecls = hasQName ? new ArrayList() : null;
            int currentFacet = 0;
            xsFacets.Reset();
            bool seenPattern = false;
            Element contextNode = (Element)content.ParentNode;
            bool hasLengthFacet = false, hasMinLengthFacet = false, hasMaxLengthFacet = false;
            while (content != null) {
                // General Attribute Checking
                object[] attrs = null;
                facet = DOMUtil.GetLocalName(content);
                if (facet.Equals(SchemaSymbols.ELT_ENUMERATION, StringComparison.Ordinal)) {
                    attrs = fAttrChecker.CheckAttributes(content, false, schemaDoc, hasQName);
                    string enumVal = (string)attrs[XSAttributeChecker.ATTIDX_VALUE];
                    // The facet can't be used if the value is missing. Ignore
                    // this facet element.
                    if (enumVal == null) {
                        ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_ENUMERATION, SchemaSymbols.ATT_VALUE}, content);
                        fAttrChecker.ReturnAttrArray(attrs, schemaDoc);
                        content = DOMUtil.GetNextSiblingElement(content);
                        continue;
                    }

                    NamespaceSupport nsDecls = (NamespaceSupport)attrs[XSAttributeChecker.ATTIDX_ENUMNSDECLS];

                    // for NOTATION types, need to check whether there is a notation
                    // declared with the same name as the enumeration value.
                    if (baseValidator.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC &&
                            baseValidator.PrimitiveKind == XSSimpleTypeConstants.PRIMITIVE_NOTATION) {
                        // need to use the namespace context returned from checkAttributes
                        schemaDoc.fValidationContext.SetNamespaceSupport(nsDecls);
                        object notation = null;
                        try{
                            QName temp = (QName)fQNameDV.Validate(enumVal, schemaDoc.fValidationContext, null);
                            // try to get the notation decl. if failed, getGlobalDecl
                            // reports an error, so we don't need to report one again.
                            notation = fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.NOTATION_TYPE, temp, content);
                        }catch(InvalidDatatypeValueException ex){
                            ReportSchemaError(ex.Key, ex.Args, content);
                        }
                        if (notation == null) {
                            // Either the QName value is invalid, or it doens't
                            // resolve to a notation declaration.
                            // Ignore this facet, to avoid instance validation problems
                            fAttrChecker.ReturnAttrArray(attrs, schemaDoc);
                            content = DOMUtil.GetNextSiblingElement(content);
                            continue;
                        }
                        // restore to the normal namespace context
                        schemaDoc.fValidationContext.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
                    }
                    if (enumData == null){
                        enumData = new ArrayList();
                        enumAnnotations = new XSObjectListImpl();
                    }
                    enumData.Add(enumVal);
                    enumAnnotations.AddXSObject(null);
                    if (hasQName)
                        enumNSDecls.Add(nsDecls);
                    Element child = DOMUtil.GetFirstChildElement( content );

                    if (child != null &&
                        DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        // traverse annotation if any
                        enumAnnotations.AddXSObject(enumAnnotations.Length-1,TraverseAnnotationDecl(child, attrs, false, schemaDoc));
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(content);
                        if (text != null) {
                            enumAnnotations.AddXSObject(enumAnnotations.Length-1, TraverseSyntheticAnnotation(content, text, attrs, false, schemaDoc));
                        }
                    }
                    if (child !=null) {
                        ReportSchemaError("s4s-elt-must-match.1", new object[]{"enumeration", "(annotation?)", DOMUtil.GetLocalName(child)}, child);
                    }
                }
                else if (facet.Equals(SchemaSymbols.ELT_PATTERN, StringComparison.Ordinal)) {
                    attrs = fAttrChecker.CheckAttributes(content, false, schemaDoc);
                    string patternVal = (string)attrs[XSAttributeChecker.ATTIDX_VALUE];
                    // The facet can't be used if the value is missing. Ignore
                    // this facet element.
                    if (patternVal == null) {
                        ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_PATTERN, SchemaSymbols.ATT_VALUE}, content);
                        fAttrChecker.ReturnAttrArray(attrs, schemaDoc);
                        content = DOMUtil.GetNextSiblingElement(content);
                        continue;
                    }

                    seenPattern = true;
                    if (fPattern.Length == 0) {
                        fPattern.Append(patternVal);
                    } else {
                        // ---------------------------------------------
                        //datatypes: 5.2.4 pattern: src-multiple-pattern
                        // ---------------------------------------------
                        fPattern.Append('|');
                        fPattern.Append(patternVal);
                    }
                    Element child = DOMUtil.GetFirstChildElement( content );
                    if (child != null &&
                            DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        // traverse annotation if any
                        if (patternAnnotations == null){
                            patternAnnotations = new XSObjectListImpl();
                        }
                        patternAnnotations.AddXSObject(TraverseAnnotationDecl(child, attrs, false, schemaDoc));
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(content);
                        if (text != null) {
                            if (patternAnnotations == null){
                                patternAnnotations = new XSObjectListImpl();
                            }
                            patternAnnotations.AddXSObject(TraverseSyntheticAnnotation(content, text, attrs, false, schemaDoc));
                        }
                    }
                    if (child !=null) {
                        ReportSchemaError("s4s-elt-must-match.1", new object[]{"pattern", "(annotation?)", DOMUtil.GetLocalName(child)}, child);
                    }
                }
                // process 'assertion' facet. introduced in XML Schema 1.1
                else if (facet.Equals(SchemaSymbols.ELT_ASSERTION, StringComparison.Ordinal) && fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    attrs = fAttrChecker.CheckAttributes(content, false, schemaDoc);
                    string testStr = (string) attrs[XSAttributeChecker.ATTIDX_XPATH];
                    string xpathDefaultNamespace = (string) attrs[XSAttributeChecker.ATTIDX_XPATHDEFAULTNS];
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

                    if (testStr != null) {
                        // get 'annotation'
                        Element childNode = DOMUtil.GetFirstChildElement(content);
                        XSAnnotationImpl annotation = null;

                        // first child could be an annotation
                        if (childNode != null) {
                            if (DOMUtil.GetLocalName(childNode).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                                annotation = TraverseAnnotationDecl(childNode, attrs, false, schemaDoc);
                                // now move on to the next child element
                                childNode = DOMUtil.GetNextSiblingElement(childNode);
                                if (childNode != null) {
                                    // it's an error to have something after the annotation, in an assertion
                                    ReportSchemaError("s4s-elt-invalid-content.1", new object[]{DOMUtil.GetLocalName(content), DOMUtil.GetLocalName(childNode)}, childNode);
                                }
                            } else {
                                string text = DOMUtil.GetSyntheticAnnotation(childNode);
                                if (text != null) {
                                    annotation = TraverseSyntheticAnnotation(childNode, text, attrs, false, schemaDoc);
                                }
                            }
                        }

                        XSObjectList annotations = null;
                        if (annotation != null) {
                            annotations = new XSObjectListImpl();
                            ((XSObjectListImpl)annotations).AddXSObject(annotation);
                        }
                        else {
                            //if no annotations are present add an empty list to the assertion
                            annotations = XSObjectListImpl.EMPTY_LIST;
                        }

                        // create an assertion object
                        XSAssertImpl assertImpl = new XSAssertImpl(typeDef, annotations, fSchemaHandler);
                        Test testExpr = new Test(testStr, schemaDoc.fNamespaceSupport, assertImpl);
                        assertImpl.AssertKind = XSConstants.ASSERTION_FACET;
                        assertImpl.SetTest(testExpr, content);
                        assertImpl.XPathDefaultNamespace = xpathDefaultNamespace;
                        assertImpl.XPath2NamespaceContext = new SchemaNamespaceSupport(schemaDoc.fNamespaceSupport);
                        string assertMessage = XMLChar.Trim(content.GetAttributeNS(SchemaSymbols.URI_XERCES_EXTENSIONS, SchemaSymbols.ATT_ASSERT_MESSAGE));
                        if (!"".Equals(assertMessage, StringComparison.Ordinal)) {
                           assertImpl.Message = assertMessage;
                        }

                        if (assertData == null) {
                           assertData = new ArrayList();
                        }
                        // add assertion object, to the list of assertions to be processed
                        assertData.Add(assertImpl);
                    } else {
                        // 'test' attribute is mandatory on an <assertion> element
                        ReportSchemaError("src-assert.3.13.1", new object[] { DOMUtil.GetLocalName(content), XS11TypeHelper.GetSchemaTypeName(typeDef) }, content);
                    }
                } else {
                    if (facet.Equals(SchemaSymbols.ELT_MINLENGTH, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MINLENGTH;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_MAXLENGTH, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_MAXEXCLUSIVE, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_MAXINCLUSIVE, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_MINEXCLUSIVE, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_MININCLUSIVE, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_TOTALDIGITS, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_FRACTIONDIGITS, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_WHITESPACE, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_WHITESPACE;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_LENGTH, StringComparison.Ordinal)) {
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_LENGTH;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_MAXSCALE, StringComparison.Ordinal)) {  //XML Schema 1.1
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MAXSCALE;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_MINSCALE, StringComparison.Ordinal)) {  //XML Schema 1.1
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_MINSCALE;
                    }
                    else if (facet.Equals(SchemaSymbols.ELT_EXPLICITTIMEZONE, StringComparison.Ordinal) && fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1){  //XML Schema 1.1
                        currentFacet = XSSimpleTypeDefinitionConstants.FACET_EXPLICITTIMEZONE;
                    }
                    else {
                        break;   // a non-facet
                    }

                    attrs = fAttrChecker.CheckAttributes(content, false, schemaDoc);

                    // check for duplicate facets
                    if ((facetsPresent & currentFacet) != 0) {
                        // Ignore this facet, to avoid corrupting the previous facet
                        ReportSchemaError("src-single-facet-value", new object[]{facet}, content);
                        fAttrChecker.ReturnAttrArray(attrs, schemaDoc);
                        content = DOMUtil.GetNextSiblingElement(content);
                        continue;
                    }

                    // The facet can't be used if the value is missing. Ignore
                    // this facet element.
                    if (attrs[XSAttributeChecker.ATTIDX_VALUE] == null) {
                        // Report an error if the "value" attribute is missing.
                        // If it's not missing, then its value is invalid, and an
                        // error should have already been reported by the
                        // attribute checker.
                        if (content.GetAttributeNodeNS(null, "value") == null) {
                            ReportSchemaError("s4s-att-must-appear", new object[]{content.LocalName, SchemaSymbols.ATT_VALUE}, content);
                        }
                        fAttrChecker.ReturnAttrArray(attrs, schemaDoc);
                        content = DOMUtil.GetNextSiblingElement(content);
                        continue;
                    }

                    #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                    facetsPresent = unchecked((short)(facetsPresent | (currentFacet)));
                    #pragma warning restore CS0675
                    // check for fixed facet
                    if (((bool?)attrs[XSAttributeChecker.ATTIDX_FIXED]).Value) {
                        #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                        facetsFixed = unchecked((short)(facetsFixed | (currentFacet)));
                        #pragma warning restore CS0675
                    }
                    switch (currentFacet) {
                    case XSSimpleTypeDefinitionConstants.FACET_MINLENGTH:
                        xsFacets.minLength = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).IntValue();
                        hasMinLengthFacet = true;
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH:
                        xsFacets.maxLength = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).IntValue();
                        hasMaxLengthFacet = true;
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE:
                        xsFacets.maxExclusive = (string)attrs[XSAttributeChecker.ATTIDX_VALUE];
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE:
                        xsFacets.maxInclusive = (string)attrs[XSAttributeChecker.ATTIDX_VALUE];
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE:
                        xsFacets.minExclusive = (string)attrs[XSAttributeChecker.ATTIDX_VALUE];
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE:
                        xsFacets.minInclusive = (string)attrs[XSAttributeChecker.ATTIDX_VALUE];
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS:
                        xsFacets.totalDigits = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).IntValue();
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS:
                        xsFacets.fractionDigits = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).IntValue();
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_WHITESPACE:
                        xsFacets.whiteSpace = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).ShortValue();
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_LENGTH:
                        xsFacets.length = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).IntValue();
                        hasLengthFacet = true;
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXSCALE:
                        xsFacets.maxScale = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).IntValue(); //XML Schema 1.1
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_MINSCALE:
                        xsFacets.minScale = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).IntValue(); //XML Schema 1.1
                        break;
                    case XSSimpleTypeDefinitionConstants.FACET_EXPLICITTIMEZONE:
                        xsFacets.explicitTimezone = ((XInt)attrs[XSAttributeChecker.ATTIDX_VALUE]).ShortValue();
                        break;
                    }

                    Element child = DOMUtil.GetFirstChildElement( content );
                    XSAnnotationImpl annotation = null;
                    if (child != null &&
                        DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        // traverse annotation if any
                        annotation = TraverseAnnotationDecl(child, attrs, false, schemaDoc);
                        child = DOMUtil.GetNextSiblingElement(child);
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(content);
                        if (text != null) {
                            annotation = TraverseSyntheticAnnotation(content, text, attrs, false, schemaDoc);
                        }
                   }
                    switch (currentFacet) {
                    case XSSimpleTypeDefinitionConstants.FACET_MINLENGTH:
                        xsFacets.minLengthAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH:
                        xsFacets.maxLengthAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE:
                        xsFacets.maxExclusiveAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE:
                        xsFacets.maxInclusiveAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE:
                        xsFacets.minExclusiveAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE:
                        xsFacets.minInclusiveAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS:
                        xsFacets.totalDigitsAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS:
                        xsFacets.fractionDigitsAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_WHITESPACE:
                        xsFacets.whiteSpaceAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_LENGTH:
                        xsFacets.lengthAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_MAXSCALE:       //XML Schema 1.1
                        xsFacets.maxScaleAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_MINSCALE:       //XML Schema 1.1
                        xsFacets.minScaleAnnotation = annotation;
                    break;
                    case XSSimpleTypeDefinitionConstants.FACET_EXPLICITTIMEZONE:    //XML Schema 1.1
                        xsFacets.explicitTimezoneAnnotation = annotation;
                    break;
                    }
                    if (child != null) {
                        ReportSchemaError("s4s-elt-must-match.1", new object[]{facet, "(annotation?)", DOMUtil.GetLocalName(child)}, child);
                    }
                }
                fAttrChecker.ReturnAttrArray(attrs, schemaDoc);
                content = DOMUtil.GetNextSiblingElement(content);
            }

            // retrieve all assert definitions, from all base types all the way up in the
            // type hierarchy. sets a global variable, 'baseAsserts' with all the base
            // asserts.
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                GetAssertsFromBaseTypes(baseValidator);

                // add all base assertions to the list of assertions to be processed
                if (baseAsserts.Count > 0) {
                    if (assertData == null) {
                        assertData = new ArrayList();
                    }
                    assertData.AddRange(baseAsserts);
                    baseAsserts.Clear();  // clear vector baseAsserts
                }
            }

            if (enumData !=null) {
                facetsPresent |= XSSimpleTypeDefinitionConstants.FACET_ENUMERATION;
                xsFacets.enumeration = enumData;
                xsFacets.enumNSDecls = enumNSDecls;
                xsFacets.enumAnnotations = enumAnnotations;
            }
            if (seenPattern) {
                facetsPresent |= XSSimpleTypeDefinitionConstants.FACET_PATTERN;
                xsFacets.pattern = fPattern.ToString();
                xsFacets.patternAnnotations = patternAnnotations;
            }
            if (assertData != null) {
               facetsPresent |= XSSimpleTypeDefinitionConstants.FACET_ASSERT;
               xsFacets.assertFacets = assertData;
            }

            fPattern.Length = 0;

            // check if length, minLength and maxLength facets contradict with enumeration facets.
            // currently considers the case when the baseValidator is a built-in type.
            if (enumData != null) {
               if (hasLengthFacet) {
                  CheckEnumerationAndLengthInconsistency(baseValidator, enumData, contextNode, XS11TypeHelper.GetSchemaTypeName(typeDef));
               }
               if (hasMinLengthFacet) {
                  CheckEnumerationAndMinLengthInconsistency(baseValidator, enumData, contextNode, XS11TypeHelper.GetSchemaTypeName(typeDef));
               }
               if (hasMaxLengthFacet) {
                  CheckEnumerationAndMaxLengthInconsistency(baseValidator, enumData, contextNode, XS11TypeHelper.GetSchemaTypeName(typeDef));
               }
            }

            return new FacetInfo(xsFacets, content, facetsPresent, facetsFixed);
        }

        /*
        * Check whether values of xs:maxLength and xs:enumeration are consistent. Report a warning message if they are not.
        */
        private void CheckEnumerationAndMaxLengthInconsistency(XSSimpleType baseValidator, IList enumData, Element contextNode, string typeName)
        {
            if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(baseValidator.Namespace, StringComparison.Ordinal) &&
                SchemaSymbols.ATTVAL_HEXBINARY.Equals(baseValidator.Name, StringComparison.Ordinal)) {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    if (enumVal.Length / 2 > xsFacets.maxLength) {
                        ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_MAXLENGTH, typeName}, contextNode);
                    }
                }
            }
            else if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(baseValidator.Namespace, StringComparison.Ordinal) &&
                     SchemaSymbols.ATTVAL_BASE64BINARY.Equals(baseValidator.Name, StringComparison.Ordinal)) {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    sbyte[] decodedVal = Base64.Decode(enumVal);
                    if (decodedVal != null && (JavaString.NewString(decodedVal)).Length > xsFacets.maxLength) {
                       ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_MAXLENGTH, typeName}, contextNode);
                    }
                }
            }
            else {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    if (enumVal.Length > xsFacets.maxLength) {
                        ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_MAXLENGTH, typeName}, contextNode);
                    }
                }
            }
        }

        // checkEnumerationAndMaxLengthInconsistency
        
        /*
        * Check whether values of xs:minLength and xs:enumeration are consistent. Report a warning message if they are not.
        */
        private void CheckEnumerationAndMinLengthInconsistency(XSSimpleType baseValidator, IList enumData, Element contextNode, string typeName)
        {
            if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(baseValidator.Namespace, StringComparison.Ordinal) &&
                SchemaSymbols.ATTVAL_HEXBINARY.Equals(baseValidator.Name, StringComparison.Ordinal)) {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    if (enumVal.Length / 2 < xsFacets.minLength) {
                        ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_MINLENGTH, typeName}, contextNode);
                    }
                }
            }
            else if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(baseValidator.Namespace, StringComparison.Ordinal) &&
                     SchemaSymbols.ATTVAL_BASE64BINARY.Equals(baseValidator.Name, StringComparison.Ordinal)) {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    sbyte[] decodedVal = Base64.Decode(enumVal);
                    if (decodedVal != null && (JavaString.NewString(decodedVal)).Length < xsFacets.minLength) {
                       ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_MINLENGTH, typeName}, contextNode);
                    }
                }
            }
            else {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    if (enumVal.Length < xsFacets.minLength) {
                        ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_MINLENGTH, typeName}, contextNode);
                    }
                }
            }
        }

        // checkEnumerationAndMinLengthInconsistency
        
        /*
        * Check whether values of xs:length and xs:enumeration are consistent. Report a warning message if they are not.
        */
        private void CheckEnumerationAndLengthInconsistency(XSSimpleType baseValidator, IList enumData, Element contextNode, string typeName)
        {
            if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(baseValidator.Namespace, StringComparison.Ordinal) &&
                SchemaSymbols.ATTVAL_HEXBINARY.Equals(baseValidator.Name, StringComparison.Ordinal)) {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    if (enumVal.Length / 2 != xsFacets.length) {
                        ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_LENGTH, typeName}, contextNode);
                    }
                }
            }
            else if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(baseValidator.Namespace, StringComparison.Ordinal) &&
                     SchemaSymbols.ATTVAL_BASE64BINARY.Equals(baseValidator.Name, StringComparison.Ordinal)) {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    sbyte[] decodedVal = Base64.Decode(enumVal);
                    if (decodedVal != null && (JavaString.NewString(decodedVal)).Length != xsFacets.length) {
                       ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_LENGTH, typeName}, contextNode);
                    }
                }
            }
            else {
                for (int enumIdx = 0; enumIdx < enumData.Count; enumIdx++) {
                    string enumVal = ((string)enumData[enumIdx]);
                    if (enumVal.Length != xsFacets.length) {
                        ReportSchemaWarning("FacetsContradict", new object[]{enumVal, SchemaSymbols.ELT_LENGTH, typeName}, contextNode);
                    }
                }
            }
        }

        // checkEnumerationAndLengthInconsistency
        
        
        // return whether QName/NOTATION is part of the given type
        private bool ContainsQName(XSSimpleType type)
        {
            if (type.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                short primitive = type.PrimitiveKind;
                return (primitive == XSSimpleTypeConstants.PRIMITIVE_QNAME ||
                        primitive == XSSimpleTypeConstants.PRIMITIVE_NOTATION);
            }
            else if (type.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                return ContainsQName((XSSimpleType)type.ItemType);
            }
            else if (type.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                XSObjectList members = type.MemberTypes;
                for (int i = 0; i < members.Length; i++) {
                    if (ContainsQName((XSSimpleType)members.Item(i)))
                        return true;
                }
            }
            return false;
        }

        //
        // Traverse a set of attribute and attribute group elements
        // Needed by complexType and attributeGroup traversal
        // This method will return the first non-attribute/attrgrp found
        //
        internal virtual Element TraverseAttrsAndAttrGrps(Element firstAttr, XSAttributeGroupDecl attrGrp, XSDocumentInfo schemaDoc, SchemaGrammar grammar, XSObject enclosingParent)
        {

            Element child=null;
            XSAttributeGroupDecl tempAttrGrp = null;
            XSAttributeUseImpl tempAttrUse = null;
            XSAttributeUse otherUse = null;
            string childName;
            IDictionary attrGroupCounts = new Hashtable();

            for (child=firstAttr; child!=null; child=DOMUtil.GetNextSiblingElement(child)) {
                childName = DOMUtil.GetLocalName(child);
                if (childName.Equals(SchemaSymbols.ELT_ATTRIBUTE, StringComparison.Ordinal)) {
                    tempAttrUse = fSchemaHandler.fAttributeTraverser.TraverseLocal(child,
                            schemaDoc,
                            grammar,
                            enclosingParent);
                    if (tempAttrUse == null) continue;
                    if (tempAttrUse.fUse == SchemaSymbols.USE_PROHIBITED) {
                        // Revisit: not passing schema version information, since we do not check for
                        //          attributes of type id when the attribute use is prohibited.
                        attrGrp.AddAttributeUse(tempAttrUse);
                        continue;
                    }
                    otherUse = attrGrp.GetAttributeUseNoProhibited(
                            tempAttrUse.fAttrDecl.Namespace,
                            tempAttrUse.fAttrDecl.Name);
                    if (otherUse==null) {
                        string idName = attrGrp.AddAttributeUse(tempAttrUse, fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1);
                        // For XML Schema 1.1, we return null
                        if (idName != null) {
                            string code = (enclosingParent is XSAttributeGroupDecl) ? "ag-props-correct.3" : "ct-props-correct.5";
                            string name = enclosingParent.Name;
                            ReportSchemaError(code, new object[]{name, tempAttrUse.fAttrDecl.Name, idName}, child);
                        }
                    }
                    else if (otherUse != tempAttrUse) {
                        string code = (enclosingParent is XSAttributeGroupDecl) ? "ag-props-correct.2" : "ct-props-correct.4";
                        string name = enclosingParent.Name;
                        ReportSchemaError(code, new object[]{name, tempAttrUse.fAttrDecl.Name}, child);
                    }
                }
                else if (childName.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal)) {
                    //REVISIT: do we need to save some state at this point??
                    tempAttrGrp = fSchemaHandler.fAttributeGroupTraverser.TraverseLocal(child, schemaDoc, grammar);
                    if(tempAttrGrp == null) continue;
                    SetAttributeGroupCount(attrGroupCounts, tempAttrGrp.Name, tempAttrGrp.Namespace);
                    XSObjectList attrUseS = tempAttrGrp.AttributeUses;
                    XSAttributeUseImpl oneAttrUse;
                    int attrCount = attrUseS.Length;
                    for (int i=0; i<attrCount; i++) {
                        oneAttrUse = (XSAttributeUseImpl)attrUseS.Item(i);
                        if (oneAttrUse.fUse == SchemaSymbols.USE_PROHIBITED) {
                            // Revisit: not passing schema version information, since we do not check for
                            //          attributes of type id when the attribute use is prohibited.
                            attrGrp.AddAttributeUse(oneAttrUse);
                            continue;
                        }
                        otherUse = attrGrp.GetAttributeUseNoProhibited(
                                oneAttrUse.fAttrDecl.Namespace,
                                oneAttrUse.fAttrDecl.Name);
                        if (otherUse==null) {
                            string idName = attrGrp.AddAttributeUse(oneAttrUse, fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1);
                            // For XML Schema 1.1, we return null
                            if (idName != null) {
                                string code = (enclosingParent is XSAttributeGroupDecl) ? "ag-props-correct.3" : "ct-props-correct.5";
                                string name = enclosingParent.Name;
                                ReportSchemaError(code, new object[]{name, oneAttrUse.fAttrDecl.Name, idName}, child);
                            }
                        }
                        else if (oneAttrUse != otherUse) {
                            string code = (enclosingParent is XSAttributeGroupDecl) ? "ag-props-correct.2" : "ct-props-correct.4";
                            string name = enclosingParent.Name;
                            ReportSchemaError(code, new object[]{name, oneAttrUse.fAttrDecl.Name}, child);
                        }
                    }

                    if (tempAttrGrp.fAttributeWC != null) {
                        if (attrGrp.fAttributeWC == null) {
                            attrGrp.fAttributeWC = tempAttrGrp.fAttributeWC;
                        }
                        // perform intersection of attribute wildcard
                        else {
                            attrGrp.fAttributeWC = fSchemaHandler.fXSConstraints.
                            PerformIntersectionWith(attrGrp.fAttributeWC, tempAttrGrp.fAttributeWC, attrGrp.fAttributeWC.fProcessContents);
                            if (attrGrp.fAttributeWC == null) {
                                string code = (enclosingParent is XSAttributeGroupDecl) ? "src-attribute_group.2" : "src-ct.4";
                                string name = enclosingParent.Name;
                                ReportSchemaError(code, new object[]{name}, child);
                            }
                        }
                    }
                }
                else
                    break;
            } // for

            // check if any <attributeGroup> QName occurs more than once. display a warning for each such occurrence.
            ICollection keySet = attrGroupCounts.Keys;
            for (Iterator iter = keySet.ToIterator(); iter.HasNext();) {
                QName qname = (QName)iter.Next();
                int? count = (int?)attrGroupCounts[qname];
                if (count.Value > 1) {
                    ReportSchemaWarning("src-ct.7", new object[]{qname.localpart, enclosingParent.Name}, (Element)firstAttr.ParentNode);
                }
            }

            if (child != null) {
                childName = DOMUtil.GetLocalName(child);
                if (childName.Equals(SchemaSymbols.ELT_ANYATTRIBUTE, StringComparison.Ordinal)) {
                    XSWildcardDecl tempAttrWC = fSchemaHandler.fWildCardTraverser.
                    TraverseAnyAttribute(child, schemaDoc, grammar);
                    if (attrGrp.fAttributeWC == null) {
                        attrGrp.fAttributeWC = tempAttrWC;
                    }
                    // perform intersection of attribute wildcard
                    else {
                        attrGrp.fAttributeWC = fSchemaHandler.fXSConstraints.
                        PerformIntersectionWith(tempAttrWC, attrGrp.fAttributeWC, tempAttrWC.fProcessContents);
                        if (attrGrp.fAttributeWC == null) {
                            string code = (enclosingParent is XSAttributeGroupDecl) ? "src-attribute_group.2" : "src-ct.4";
                            string name = enclosingParent.Name;
                            ReportSchemaError(code, new object[]{name}, child);
                        }
                    }
                    child = DOMUtil.GetNextSiblingElement(child);
                }
            }

            // Success
            return child;
        }

        /*
        * Store the count of <attributeGroup> keyed by its QName, encountered within a complex type definition.
        */
        private void SetAttributeGroupCount(IDictionary attrGroupCounts, string name, string @namespace)
        {
            QName qName = new QName(null, name, name, @namespace);
            if (attrGroupCounts.Contains(qName)) {
                int? count =  (int?)attrGroupCounts[qName];
                attrGroupCounts[qName] = new int?(count.Value + 1);
            }
            else {
                attrGroupCounts[qName] = new int?(1);
            }
        }

        internal virtual void ReportSchemaError(string key, object[] args, Element ele)
        {
            fSchemaHandler.ReportSchemaError(key, args, ele);
        }

        internal virtual void ReportSchemaWarning(string key, object[] args, Element ele)
        {
            fSchemaHandler.ReportSchemaWarning(key, args, ele);
        }

        /// <summary>
        /// Element/Attribute traversers call this method to check whether
        /// the type is NOTATION without enumeration facet
        /// </summary>
        internal virtual void CheckNotationType(string refName, XSTypeDefinition typeDecl, Element elem)
        {
            if (typeDecl.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE &&
                    ((XSSimpleType)typeDecl).Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC &&
                    ((XSSimpleType)typeDecl).PrimitiveKind == XSSimpleTypeConstants.PRIMITIVE_NOTATION) {
                if ((((XSSimpleType)typeDecl).DefinedFacets & XSSimpleTypeDefinitionConstants.FACET_ENUMERATION) == 0) {
                    ReportSchemaError("enumeration-required-notation", new object[]{typeDecl.Name, refName, DOMUtil.GetLocalName(elem)}, elem);
                }
            }
        }

        // Checks constraints for minOccurs, maxOccurs
        protected internal virtual XSParticleDecl CheckOccurrences(XSParticleDecl particle, string particleName, Element parent, int allContextFlags, long defaultVals)
        {

            int min = particle.fMinOccurs;
            int max = particle.fMaxOccurs;
            bool defaultMin = (defaultVals & (1 << XSAttributeChecker.ATTIDX_MINOCCURS)) != 0;
            bool defaultMax = (defaultVals & (1 << XSAttributeChecker.ATTIDX_MAXOCCURS)) != 0;

            bool processingAllEl = ((allContextFlags & PROCESSING_ALL_EL) != 0);
            bool processingAllGP = ((allContextFlags & PROCESSING_ALL_GP) != 0);
            bool groupRefWithAll = ((allContextFlags & GROUP_REF_WITH_ALL) != 0);
            bool isGroupChild    = ((allContextFlags & CHILD_OF_GROUP) != 0);

            // Neither minOccurs nor maxOccurs may be specified
            // for the child of a model group definition.
            if (isGroupChild) {
                if (!defaultMin) {
                    object[] args = new object[]{particleName, "minOccurs"};
                    ReportSchemaError("s4s-att-not-allowed", args, parent);
                    min = 1;
                }
                if (!defaultMax) {
                    object[] args = new object[]{particleName, "maxOccurs"};
                    ReportSchemaError("s4s-att-not-allowed", args, parent);
                    max = 1;
                }
            }

            // If minOccurs=maxOccurs=0, no component is specified
            if (min == 0 && max == 0) {
                particle.fType = XSParticleDecl.PARTICLE_EMPTY;
                return null;
            }

            // For the elements referenced in an <all>, minOccurs attribute
            // must be zero or one, and maxOccurs attribute must be one.
            // For a complex type definition that contains an <all> or a
            // reference a <group> whose model group is an all model group,
            // minOccurs and maxOccurs must be one.
            if (processingAllEl) {
                // XML Schema 1.1 - maxOccurs can have a value > 1
                if (max != 1 && fSchemaHandler.fSchemaVersion != Constants.SCHEMA_VERSION_1_1) {
                    ReportSchemaError("cos-all-limited.2", new object[]{
                            (max == SchemaSymbols.OCCURRENCE_UNBOUNDED) ? SchemaSymbols.ATTVAL_UNBOUNDED : JavaInteger.ToString(max),
                            ((XSElementDecl)particle.fValue).Name}, parent);
                    max = 1;
                    if (min > 1)
                        min = 1;
                }
            }
            else if (processingAllGP || groupRefWithAll) {
                if (max != 1) {
                    ReportSchemaError("cos-all-limited.1.2", null, parent);
                    if (min > 1)
                        min = 1;
                    max = 1;
                }
            }

            particle.fMinOccurs = min;
            particle.fMaxOccurs = max;

            return particle;
        }

        private static string ProcessAttValue(string original)
        {
            int length = original.Length;
            // normally, nothing will happen
            for (int i = 0; i < length; ++i) {
                char currChar = original[i];
                if (currChar == '"' || currChar == '<' || currChar == '&' ||
                        currChar == 0x09 || currChar == 0x0A || currChar == 0x0D) {
                    return EscapeAttValue(original, i);
                }
            }
            return original;
        }

        // this is not terribly performant!
        private static string EscapeAttValue(string original, int from)
        {
            int i;
            int length = original.Length;
            StringBuilder newVal = new StringBuilder(length);
            newVal.Append(original.Substring(0, from));
            for (i = from; i < length; ++i) {
                char currChar = original[i];
                if (currChar == '"') {
                    newVal.Append("&quot;");
                }
                else if (currChar == '<') {
                    newVal.Append("&lt;");
                }
                else if (currChar == '&') {
                    newVal.Append("&amp;");
                }
                // Must escape 0x09, 0x0A and 0x0D if they appear in attribute
                // value so that they may be round-tripped. They would otherwise
                // be transformed to a 0x20 during attribute value normalization.
                else if (currChar == 0x09) {
                    newVal.Append("&#x9;");
                }
                else if (currChar == 0x0A) {
                    newVal.Append("&#xA;");
                }
                else if (currChar == 0x0D) {
                    newVal.Append("&#xD;");
                }
                else {
                    newVal.Append(currChar);
                }
            }
            return newVal.ToString();
        }
    }
}
