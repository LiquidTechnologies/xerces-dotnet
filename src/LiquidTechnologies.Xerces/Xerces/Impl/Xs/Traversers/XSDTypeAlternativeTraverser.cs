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
// (org/apache/xerces/impl/xs/traversers/XSDTypeAlternativeTraverser.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xpath;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Alternative;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using XPath = LiquidTechnologies.XPath2.Processor.Ast.XPath;
using XPathException = LiquidTechnologies.Xerces.Impl.Xpath.XPathException;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The traverser implementation for XML Schema 1.1 'type alternative' component.
    ///
    /// <alternative
    ///    id = ID
    ///    test = an XPath expression
    ///    type = QName
    ///    xpathDefaultNamespace = (anyURI | (##defaultNamespace | ##targetNamespace | ##local))
    ///    {any attributes with non-schema namespace . . .}>
    ///    Content: (annotation?, (simpleType | complexType)?)
    /// </alternative>
    /// </summary>
    internal class XSDTypeAlternativeTraverser : XSDAbstractTraverser
    {
        private static readonly XSSimpleType fErrorType;

        private bool fIsFullXPathModeForCTA;

        private string[] fctaXPathModes = {"cta-subset", "cta-full"};

        static XSDTypeAlternativeTraverser()
        {
            SchemaGrammar grammar = SchemaGrammar.GetS4SGrammar(Constants.SCHEMA_VERSION_1_1);
            fErrorType = (XSSimpleType)grammar.GetGlobalTypeDecl("error");
        }

        internal XSDTypeAlternativeTraverser(XSDHandler handler, XSAttributeChecker attrChecker) : base(handler, attrChecker)
        {

            fIsFullXPathModeForCTA = handler.fFullXPathForCTA;
        }

        /// <summary>
        /// Traverse the given alternative element and update the
        /// schema grammar. Validate the content of the type alternative
        /// element.
        /// </summary>
        public virtual void Traverse(Element altElement, XSElementDecl element, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            object[] attrValues = fAttrChecker.CheckAttributes(altElement, false, schemaDoc);
            QName typeAtt = (QName) attrValues[XSAttributeChecker.ATTIDX_TYPE];
            string testStr = (string) attrValues[XSAttributeChecker.ATTIDX_XPATH];
            string xpathDefaultNS = (string) attrValues[XSAttributeChecker.ATTIDX_XPATHDEFAULTNS];

            // get 'annotation'
            Element childNode = DOMUtil.GetFirstChildElement(altElement);
            XSAnnotationImpl annotation = null;
            //first child could be an annotation
            if (childNode != null && DOMUtil.GetLocalName(childNode).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                annotation = TraverseAnnotationDecl(childNode, attrValues, false, schemaDoc);
                //now move on to the next child element
                childNode = DOMUtil.GetNextSiblingElement(childNode);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(altElement);
                if (text != null) {
                    annotation = TraverseSyntheticAnnotation(altElement, text, attrValues, false, schemaDoc);
                }
                //here we remain in the first child element
            }

            XSObjectList annotations = null;
            if (annotation != null) {
                annotations = new XSObjectListImpl();
                ((XSObjectListImpl)annotations).AddXSObject(annotation);
            }
            else {
                //if no annotations are present add an empty list to the type alternative
                annotations = XSObjectListImpl.EMPTY_LIST;
            }

            // get 'type definition'
            XSTypeDefinition alternativeType = null;
            bool hasAnonType = false;

            if (typeAtt != null) {
                alternativeType = (XSTypeDefinition)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.TYPEDECL_TYPE, typeAtt, altElement);
            }

            // check whether the childNode still points to something...
            // if it does it must be an anonymous type declaration
            if (childNode != null) {
                // traverse any anonymous type declarations present
                // do not care whether the type attr is present or not
                string childName = DOMUtil.GetLocalName(childNode);
                XSTypeDefinition typeDef = null;
                if (childName.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) {
                    typeDef = fSchemaHandler.fComplexTypeTraverser.TraverseLocal(childNode, schemaDoc, grammar, element);
                    hasAnonType = true;
                    childNode = DOMUtil.GetNextSiblingElement(childNode);
                }
                else if (childName.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)) {
                    typeDef = fSchemaHandler.fSimpleTypeTraverser.TraverseLocal(childNode, schemaDoc, grammar, element);
                    hasAnonType = true;
                    childNode = DOMUtil.GetNextSiblingElement(childNode);
                }

                if (alternativeType == null) {
                    alternativeType = typeDef;
                }

                // type and either <simpleType> or <complexType> are mutually exclusive.
                if (hasAnonType && (typeAtt != null)) {
                    ReportSchemaError("src-type-alternative.3.12.13.1", null, altElement);
                }
            }

            // if the type definition component is not present..
            // i.e. test attr value is absent and no anonymous types are defined
            if (typeAtt == null && !hasAnonType) {
                ReportSchemaError("src-type-alternative.3.12.13.2", null, altElement);
            }

            // fall back to the element declaration's type
            if (alternativeType == null) {
                alternativeType = element.fType;
            }
            // Element Properties Correct
            // 7.1 T is validly substitutable for E.{type definition}, subject to
            //     the blocking keywords of E.{disallowed substitutions}.
            // 7.2 T is the type xs:error
            else if (alternativeType != fErrorType){
                short block = element.fBlock;
                if (element.fType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    block |= ((XSComplexTypeDecl) element.fType).ProhibitedSubstitutions;
                }
                if (!fSchemaHandler.fXSConstraints.CheckTypeDerivationOk(alternativeType, element.fType, block)) {
                    ReportSchemaError(
                            "e-props-correct.7",
                            new object[] {element.Name, XS11TypeHelper.GetSchemaTypeName(alternativeType),
                                          XS11TypeHelper.GetSchemaTypeName(element.fType)},
                            altElement);
                    // fall back to element declaration's type
                    alternativeType = element.fType;
                }
            }

            // not expecting any more children
            if (childNode != null) {
                ReportSchemaError("s4s-elt-must-match.1", new object[]{"type alternative", "(annotation?, (simpleType | complexType)?)",
                                                                       DOMUtil.GetLocalName(childNode)}, childNode);
            }

            // create type alternative component
            XSTypeAlternativeImpl typeAlternative = new XSTypeAlternativeImpl(element.fName, alternativeType, annotations);

            // now look for other optional attributes like test and xpathDefaultNamespace
            if (testStr != null) {
                Test testExpr = null;
                try {
                    if (fIsFullXPathModeForCTA) {
                        // if full XPath 2.0 support is enabled for CTA, use Eclipse XPath 2.0 engine for XPath evaluation
                        XPathParser xpp = new JFlexCupParser();
                        XPath xp = xpp.Parse("boolean(" + testStr + ")", true);
                        IDictionary eclipseXpathParams = new Hashtable();
                        eclipseXpathParams[Constants.XPATH2_NAMESPACE_CONTEXT] = schemaDoc.fNamespaceSupport;
                        AbstractXPath2EngineImpl abstractXpathEngineImpl = new AbstractXPath2EngineImpl();
                        StaticChecker name_check = new StaticNameResolver(abstractXpathEngineImpl.InitXPath2DynamicContext(null, null,
                                                                                                                      eclipseXpathParams));
                        name_check.Check(xp);
                        testExpr = new Test(xp, testStr, typeAlternative, schemaDoc.fNamespaceSupport);
                    }
                    else {
                        // if XPath subset is enabled for CTA (this is also the default option), use Xerces native XPath parser for CTA
                        testExpr = new Test(new XPath20(testStr, fSymbolTable, new NamespaceSupport(schemaDoc.fNamespaceSupport)),
                                                                                                    typeAlternative,
                                                                                                    new NamespaceSupport(schemaDoc.fNamespaceSupport));
                    }
                }
                catch (XPathException) {
                    // if XPath expression couldn't compile, create a "test" without an expression
                    testExpr = new Test((XPath20) null, typeAlternative, new NamespaceSupport(schemaDoc.fNamespaceSupport));
                    ReportSchemaError("c-cta-xpath", new object[] {testStr, fctaXPathModes[0]}, altElement);
                }
                catch(XPathParserException ex) {
                    // XPath parser exception. create a "test" without an expression.
                    testExpr = new Test((XPath20) null, typeAlternative, new NamespaceSupport(schemaDoc.fNamespaceSupport));
                    if (SchemaSymbols.XS11_XPATHEXPR_COMPILE_WRN_MESG_1.Equals(ex.Message, StringComparison.Ordinal)) {
                        fSchemaHandler.ReportSchemaWarning("c-cta-xpath-b", new object[] {testStr, fctaXPathModes[1]}, altElement);
                    }
                    else {
                        ReportSchemaError("c-cta-xpath", new object[] {testStr, fctaXPathModes[1]}, altElement);
                    }
                } catch (StaticError serr) {
                    // if XPath expression couldn't compile, and there's a static error in XPath expression, create a "test" without an expression
                    testExpr = new Test((XPath20) null, typeAlternative, new NamespaceSupport(schemaDoc.fNamespaceSupport));
                    ReportSchemaError("c-cta-xpath-serr", new object[] {testStr, fctaXPathModes[1], serr.Code()}, altElement);
                }
                typeAlternative.Test = testExpr;
            }
            else {
                typeAlternative.NamespaceContext = new NamespaceSupport(schemaDoc.fNamespaceSupport);
            }

            // REVISIT : is using Document.getDocumentURI() correct to retrieve base URI in every case, for type alternatives?
            string baseURI = fSchemaHandler.GetDocumentURI(altElement);
            if (baseURI != null) {
                typeAlternative.BaseURI = baseURI;
            }

            if (xpathDefaultNS == null) {
                if (schemaDoc.fXpathDefaultNamespaceIs2PoundDefault) {
                    xpathDefaultNS = schemaDoc.fValidationContext.GetURI(XMLSymbols.EMPTY_STRING);
                    if (xpathDefaultNS != null) {
                        xpathDefaultNS = fSymbolTable.AddSymbol(xpathDefaultNS);

                    }
                }
                else {
                    xpathDefaultNS = schemaDoc.fXpathDefaultNamespace;
                }
            }
            if (xpathDefaultNS != null) {
                //set the xpathDefaultNamespace attribute value
                typeAlternative.SetXPathDefauleNamespace(xpathDefaultNS);
            }

            grammar.AddTypeAlternative(element, typeAlternative);
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
        }

        // traverse
    }
}
