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
// (org/apache/xerces/impl/xs/XMLAssertXPath2EngineImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// A class implementing an XPath interface for XML Schema 1.1 "assertions" evaluation. This class interfaces with
    /// the "XPath 2.0" engine (https://www.eclipse.org/webtools) for XPath expression evaluations for XSD assertions.
    ///
    /// An instance of this class constructs Xerces PSVI enabled DOM trees (which are in-memory XDM representation for
    /// XPath 2.0 engine) from XNI event calls. XSD assertions are evaluated on these PSVI XDM instances in a bottom
    /// up fashion.
    /// </summary>
    public class XMLAssertXPath2EngineImpl : XMLAssertAdapter
    {
        // class fields declarations
        
        // XSModel instance representing the schema information needed by XPath 2.0 engine
        private XSModel fSchemaXSmodel = null;

        // XPath 2.0 dynamic context reference
        private DynamicContext fXpath2DynamicContext;

        // reference to the Eclipse XPath evaluator
        private AbstractXPath2EngineImpl fAbstrXpathEngineImpl = null;

        // the DOM root of assertions tree
        private Document fAssertDocument = null;

        // an DOM element object to track construction of assertion DOM tree. Value of this object changes as per the XNI document events.
        private Element fCurrentAssertDomNode = null;

        // a stack holding the DOM roots for assertions evaluation
        private JavaStack fAssertRootStack = null;

        // a stack parallel to 'fAssertRootStack' storing all assertions for a single XDM tree
        private JavaStack fAssertListStack = null;

        // XMLSchemaValidator reference. set from the XMLSchemaValidator object itself.
        private XMLSchemaValidatorImpl fXmlSchemaValidator = null;

        // parameters to pass to XPath engine (for e.g, the XML namespace bindings)
        private IDictionary fAssertParams = null;

        // failed assertions for an "element information item"
        private XSAssert[] fFailedAssertions = null;

        // state to save the <assert> root type information, of the current assertion evaluation
        private XSTypeDefinition fAssertRootTypeDef = null;

        // for some cases, consecutive calls to method 'characters(XMLString text)' of this
        // class may be received. we need to, concatenate the character buffers of such consecutive
        // method calls, and create only one XDM text node for these consecutive calls. the
        // following two variables handle that.
        private bool fIsTextNodeCall = false;

        private StringBuilder fTextNodeStrBuff = new StringBuilder();

        /*
        * Class constructor.
        */
        public XMLAssertXPath2EngineImpl(IDictionary assertParams)
        {
            // initializing the class variables
            this.fAssertDocument = new PSVIDocumentImpl();
            this.fAssertRootStack = new JavaStack();
            this.fAssertListStack = new JavaStack();
            this.fAssertParams = assertParams;
        }

        /*
        * Initialize the Eclipse XPath processor.
        */
        public virtual void InitXPathProcessor()
        {
            fXmlSchemaValidator = (XMLSchemaValidatorImpl) GetProperty("http://apache.org/xml/properties/assert/validator");
            fAbstrXpathEngineImpl = new AbstractXPath2EngineImpl();
            fXpath2DynamicContext = fAbstrXpathEngineImpl.InitXPath2DynamicContext(fSchemaXSmodel, fAssertDocument, fAssertParams);
        }

        // initXPathProcessor
        
        
        /*
        * (non-Javadoc)
        * @see org.apache.xerces.xni.parser.XMLAssertAdapter#startElement
        *      (org.apache.xerces.xni.QName, org.apache.xerces.xni.XMLAttributes,
        *       org.apache.xerces.xni.Augmentations)
        */
        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            if (fIsTextNodeCall) {
                if (fCurrentAssertDomNode != null) {
                    // add a child text node to the assertions, DOM tree
                    fCurrentAssertDomNode.AppendChild(fAssertDocument.CreateTextNode(fTextNodeStrBuff.ToString()));
                }
                fIsTextNodeCall = false;
                fTextNodeStrBuff = new StringBuilder();
            }

            if (fCurrentAssertDomNode == null) {
                fCurrentAssertDomNode = new PSVIElementNSImpl((CoreDocumentImpl) fAssertDocument, element.uri, element.rawname);
                object xmlBaseUri = fAssertParams[Constants.XML_BASE_URI];
                if (xmlBaseUri != null) {
                   PSVIAttrNSImpl attrNode = new PSVIAttrNSImpl((PSVIDocumentImpl)fAssertDocument, "http://www.w3.org/XML/1998/namespace", "xml:base", "base");
                   attrNode.NodeValue = (fAssertParams[Constants.XML_BASE_URI]).ToString();
                   fCurrentAssertDomNode.SetAttributeNode(attrNode);
                }
                fAssertDocument.AppendChild(fCurrentAssertDomNode);
            } else {
                Element elem = new PSVIElementNSImpl((CoreDocumentImpl) fAssertDocument, element.uri, element.rawname);
                fCurrentAssertDomNode.AppendChild(elem);
                fCurrentAssertDomNode = elem;
            }

            // add attribute nodes to DOM element node
            for (int attIndex = 0; attIndex < attributes.Length; attIndex++) {
                PSVIAttrNSImpl attrNode = new PSVIAttrNSImpl((PSVIDocumentImpl)fAssertDocument, attributes.GetURI(attIndex), attributes.GetQName(attIndex), attributes.GetLocalName(attIndex));
                attrNode.NodeValue = attributes.GetValue(attIndex);
                // set PSVI information for the attribute
                AttributePSVImpl attrPSVI = (AttributePSVImpl) (attributes.GetAugmentations(attIndex)).GetItem(Constants.ATTRIBUTE_PSVI);
                if (attrPSVI != null) {
                   attrNode.SetPSVI(attrPSVI);
                }
                fCurrentAssertDomNode.SetAttributeNode(attrNode);
            }

            if (augs != null) {
                // if we have assertions applicable to this element, store the element reference and the assertions
                // on it on the runtime stacks
                IList assertionList = (IList) augs.GetItem(XSAssertConstants.assertList);
                if (assertionList != null) {
                    fAssertRootStack.Push(fCurrentAssertDomNode);
                    fAssertListStack.Push(assertionList);
                    InitXPathProcessor();
                }

                // evaluate assertions from attributes. evaluation of assertions on attributes in startElement call,
                // helps us setting the PSVI results for attributes appropriately.
                if (((bool?)augs.GetItem(XSAssertConstants.isAttrHaveAsserts)).Value) {
                    EvaluateAssertsFromAttributes(element, attributes);
                }
            }
            else {
                // handling, assertions on attribute simpleType definition, with variety list whose itemType is union
                for (int attrIdx = 0; attrIdx < attributes.Length; attrIdx++) {
                    QName attrQname = new QName();
                    attributes.GetName(attrIdx, attrQname);
                    string attrValue = attributes.GetValue(attrIdx);
                    Augmentations attrAugs = attributes.GetAugmentations(attrIdx);
                    AttributePSVImpl attrPsvi = (AttributePSVImpl)attrAugs.GetItem(Constants.ATTRIBUTE_PSVI);
                    if (attrPsvi != null) {
                        XSSimpleTypeDefinition attrSimpleType = (XSSimpleTypeDefinition) attrPsvi.TypeDefinition;
                        if (attrSimpleType != null) {
                           if (attrSimpleType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                              XSSimpleTypeDefinition xsItemTypeDefn = attrSimpleType.ItemType;
                              if (xsItemTypeDefn.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                                 XSObjectList memberTypes = xsItemTypeDefn.MemberTypes;
                                 int unionTypeNoOfMembers = memberTypes.Length;
                                 int noOfUnionAtomicTypes = 0;
                                 IList memberTypeList = new ArrayList();
                                 for (int idx = 0; idx < memberTypes.Length; idx++) {
                                    XSSimpleTypeDefinition memberType = (XSSimpleTypeDefinition)memberTypes[idx];
                                    if (memberType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                                       noOfUnionAtomicTypes++;
                                       XSSimpleTypeDecl xsSimpleTypeDecl = (XSSimpleTypeDecl)memberType;
                                       memberTypeList.Add(xsSimpleTypeDecl);
                                    }
                                 }
                                 if (unionTypeNoOfMembers == noOfUnionAtomicTypes) {
                                     // tokenize the list value by a sequence of white spaces
                                     StringTokenizer listStrTokens = new StringTokenizer(attrValue, " \n\t\r");
                                     while (listStrTokens.HasMoreTokens()) {
                                        string listItemStrValue = listStrTokens.NextToken();
                                        // iterate over all the member types of union
                                        bool isValidationForListItemSuccessful = false;
                                        for (int idx = 0; idx < memberTypeList.Count; idx++) {
                                            XSSimpleTypeDecl xsSimpleTypeDecl = (XSSimpleTypeDecl)memberTypeList[idx];
                                            if (XS11TypeHelper.IsStrValueValidForASimpleType(listItemStrValue, xsSimpleTypeDecl, Constants.SCHEMA_VERSION_1_1)) {
                                                ArrayList assertVector = xsSimpleTypeDecl.Assertions;
                                                if (assertVector != null) {
                                                   int noOfAsserts = assertVector.Count;
                                                   int noOfAssertSuccesses = 0;
                                                   for (int idx1 = 0; idx1 < assertVector.Count; idx1++) {
                                                       fAssertParams[Constants.XPATH2_NAMESPACE_CONTEXT] = ((XSAssertImpl)assertVector[idx1]).XPath2NamespaceContext;
                                                       InitXPathProcessor();
                                                       SetXDMTypedValueOf_valueForSTVarietyAtomic(listItemStrValue, GetXercesXSDTypeCodeFor_value((XSTypeDefinition)xsSimpleTypeDecl),
                                                                                                                                     fXpath2DynamicContext);
                                                       AssertionError assertError = EvaluateOneAssertion(element, (XSAssertImpl)assertVector[idx1], listItemStrValue, false, true);
                                                       if (assertError == null) {
                                                          noOfAssertSuccesses++;
                                                       }
                                                   }
                                                   if (noOfAsserts == noOfAssertSuccesses) {
                                                      isValidationForListItemSuccessful = true;
                                                      break;
                                                   }
                                                }
                                                else {
                                                   isValidationForListItemSuccessful = true;
                                                }
                                            }

                                            if (isValidationForListItemSuccessful) {
                                               break;
                                            }
                                        }

                                        if (!isValidationForListItemSuccessful) {
                                            fXmlSchemaValidator.ReportSchemaError("cvc-datatype-valid_attr.4.1.4", new object[] {attrValue, element.rawname, attrQname.rawname,
                                                                                                                                 listItemStrValue, XS11TypeHelper.GetSchemaTypeName(
                                                                                                                                 (XSTypeDefinition) attrSimpleType.ItemType)});
                                        }
                                     }
                                 }
                              }
                           }
                        }
                    }
                }
            }
        }

        // startElement
        
        
        /*
        * Evaluate assertions from attributes.
        */
        private void EvaluateAssertsFromAttributes(QName element, XMLAttributes attributes)
        {

            for (int attrIdx = 0; attrIdx < attributes.Length; attrIdx++) {
                QName attrQname = new QName();
                attributes.GetName(attrIdx, attrQname);
                string attrValue = attributes.GetValue(attrIdx);
                Augmentations attrAugs = attributes.GetAugmentations(attrIdx);
                AttributePSVImpl attrPsvi = (AttributePSVImpl)attrAugs.GetItem(Constants.ATTRIBUTE_PSVI);
                XSSimpleTypeDefinition attrSimpleType = (XSSimpleTypeDefinition) attrPsvi.TypeDefinition;
                if (attrSimpleType != null) {
                    IList attrAssertList = fXmlSchemaValidator.AssertionValidator.GetAssertsFromSimpleType(attrSimpleType);
                    if (attrAssertList != null) {
                        bool isTypeDerivedFromList = IsTypeDerivedFromSTList(attrSimpleType);
                        bool isTypeDerivedFromUnion = IsTypeDerivedFromSTUnion(attrSimpleType);
                        for (int assertIdx = 0; assertIdx < attrAssertList.Count; assertIdx++) {
                            XSAssertImpl assertImpl = (XSAssertImpl)attrAssertList[assertIdx];
                            assertImpl.AttrName = attrQname.localpart;
                            EvaluateOneAssertionFromSimpleType(element, attrValue, attrAugs, attrSimpleType, isTypeDerivedFromList,
                                                               isTypeDerivedFromUnion, assertImpl, true, attrQname, false);
                            // evaluate assertions on itemType of xs:list
                            XSSimpleTypeDefinition attrItemType = attrSimpleType.ItemType;
                            if (isTypeDerivedFromList && attrItemType != null) {
                                EvaluateAssertsFromItemTypeOfSTList(element, attrItemType, attrValue, false);
                            }
                        }
                    }
                }
            }
        }

        // evaluateAssertsFromAttributes
        
        
        /*
        * (non-Javadoc)
        * @see org.apache.xerces.xni.parser.XMLAssertAdapter#endElement(org.apache.xerces.xni.QName,
        *      org.apache.xerces.xni.Augmentations)
        */
        public override void EndElement(QName element, Augmentations augs)
        {

            if (fCurrentAssertDomNode != null) {
                if (fIsTextNodeCall) {
                   // add a child text node to the assertions, DOM tree
                   fCurrentAssertDomNode.AppendChild(fAssertDocument.CreateTextNode(fTextNodeStrBuff.ToString()));
                   fIsTextNodeCall = false;
                   fTextNodeStrBuff = new StringBuilder();
                }

                // set PSVI information on the element
                ElementPSVI elemPSVI = (ElementPSVI) augs.GetItem(Constants.ELEMENT_PSVI);
                ((PSVIElementNSImpl) fCurrentAssertDomNode).SetPSVI(elemPSVI);

                // handling default values of elements (adding them as 'text' node within the assertion XDM tree)
                XSElementDecl elemDecl = (XSElementDecl) elemPSVI.ElementDeclaration;
                if (elemDecl != null && elemDecl.fDefault != null && !fCurrentAssertDomNode.HasChildNodes()) {
                    fCurrentAssertDomNode.AppendChild(fAssertDocument.CreateTextNode(elemDecl.fDefault.normalizedValue));
                }

                if (!fAssertRootStack.Empty() && (fCurrentAssertDomNode == fAssertRootStack.Peek())) {
                     // get XSModel instance
                     fSchemaXSmodel =  ((PSVIElementNSImpl) fCurrentAssertDomNode).SchemaInformation;
                     // pop the assertion root stack to go one level up
                     fAssertRootStack.Pop();
                     // get assertions from the stack, and pass on to the assertions evaluator
                     ProcessAllAssertionsOnElement(element, (IList) fAssertListStack.Pop(), augs);
                     // set value of [failed assertions] PSVI property
                     if (fFailedAssertions != null && elemPSVI != null) {
                         SetFailedAssertionsPSVIResult(elemPSVI);
                         fFailedAssertions = null;
                     }
                }

                if (fCurrentAssertDomNode.ParentNode is Element) {
                    fCurrentAssertDomNode = (Element) fCurrentAssertDomNode.ParentNode;
                }
            }
        }

        // endElement
        
        
        /* (non-Javadoc)
        * @see org.apache.xerces.impl.xs.assertion.XMLAssertAdapter#comment(org.apache.xerces.xni.XMLString)
        */
        public override void Comment(XMLString text)
        {
            if (fCurrentAssertDomNode != null) {
                if (fIsTextNodeCall) {
                    // add a child text node to the assertions, DOM tree
                    fCurrentAssertDomNode.AppendChild(fAssertDocument.CreateTextNode(fTextNodeStrBuff.ToString()));
                    fIsTextNodeCall = false;
                    fTextNodeStrBuff = new StringBuilder();
                }

                // add a comment node to the assertions, DOM tree
                fCurrentAssertDomNode.AppendChild(fAssertDocument.CreateComment(new string(text.ch, text.offset, text.length)));
            }
        }

        // comment
        
        
        /* (non-Javadoc)
        * @see org.apache.xerces.impl.xs.assertion.XMLAssertAdapter#processingInstruction(java.lang.String, org.apache.xerces.xni.XMLString)
        */
        public override void ProcessingInstruction(string target, XMLString data)
        {
            if (fCurrentAssertDomNode != null) {
                if (fIsTextNodeCall) {
                   // add a child text node to the assertions, DOM tree
                   fCurrentAssertDomNode.AppendChild(fAssertDocument.CreateTextNode(fTextNodeStrBuff.ToString()));
                   fIsTextNodeCall = false;
                   fTextNodeStrBuff = new StringBuilder();
                }

                // add a PI node to the assertions, DOM tree
                fCurrentAssertDomNode.AppendChild(fAssertDocument.CreateProcessingInstruction(target, new string(data.ch, data.offset, data.length)));
            }
        }

        // processingInstruction
        
        
        /*
        * set value of [failed assertions] PSVI property.
        */
        private void SetFailedAssertionsPSVIResult(ElementPSVI elemPSVI)
        {
            XSAssert[] tempArray = new XSAssert[fFailedAssertions.Length];
            Array.Copy(fFailedAssertions, 0, tempArray, 0, fFailedAssertions.Length);
            ((ElementPSVImpl)elemPSVI).fFailedAssertions = new ObjectListImpl(tempArray, tempArray.Length);
        }

        // setFailedAssertionsPSVIResult
        
        
        /*
        * Method to evaluate all relevant XML Schema 1.1 assertions, for an XML document instance
        * element tree.
        */
        private void ProcessAllAssertionsOnElement(QName element, IList assertions, Augmentations augs)
        {

            // initialize the XPath engine
            InitXPathProcessor();

            // determine "string value" of XPath2 context variable $value
            ElementPSVI elemPsvi = (ElementPSVI) augs.GetItem(Constants.ELEMENT_PSVI);
            string value = GetStringValueOf_value(fCurrentAssertDomNode, elemPsvi);

            // evaluate assertions
            if (assertions is XSObjectList) {
                // assertions from a "complex type" definition
                ElementPSVImpl modifiedRootNodePsvi = SavePsviInfoWithUntypingOfAssertRoot(elemPsvi, true);
                EvaluateAssertionsFromComplexType(element, assertions, value, augs);
                RestorePsviInfoForXPathContext(modifiedRootNodePsvi);
            }
            else if (assertions is ArrayList) {
                // assertions from a "simple type" definition
                EvaluateAssertionsFromSimpleType(element, assertions, value, augs);
            }
        }

        // processAllAssertionsOnElement
        
        
        /*
        * Save PSVI information of <assert> root node, and possibly make root node of <assert> in an untyped state.
        */
        private ElementPSVImpl SavePsviInfoWithUntypingOfAssertRoot(ElementPSVI elemPsvi, bool isSetXsAny)
        {
            ElementPSVImpl assertRootPsvi = new ElementPSVImpl(true, elemPsvi);
            fAssertRootTypeDef = assertRootPsvi.TypeDefinition;
            if (isSetXsAny) {
               assertRootPsvi.fTypeDecl = new SchemaGrammar.XSAnyType();
               ((PSVIElementNSImpl)fCurrentAssertDomNode).SetPSVI(assertRootPsvi);
            }
            return assertRootPsvi;
        }

        // savePsviInfoWithUntypingOfAssertRoot
        
        
        /*
        * Restore PSVI information for the XPath evaluation context.
        */
        private void RestorePsviInfoForXPathContext(ElementPSVI elemPsvi)
        {
            ElementPSVImpl assertRootPsvi = (ElementPSVImpl)elemPsvi;
            if (fAssertRootTypeDef != null) {
               assertRootPsvi.fTypeDecl = fAssertRootTypeDef;
               ((PSVIElementNSImpl)fCurrentAssertDomNode).SetPSVI(assertRootPsvi);
            }
        }

        // restorePsviInfoForXPathContext
        
        
        /*
        * Evaluate assertions from a "simple type" definition, on elements.
        */
        private void EvaluateAssertionsFromSimpleType(QName element, IList assertions, string value, Augmentations augs)
        {

            if (assertions[0] is XSSimpleTypeDecl) {
               // handling, assertions on, simpleType with variety list whose itemType is union

               // tokenize the list value by a sequence of white spaces
               StringTokenizer listStrTokens = new StringTokenizer(value, " \n\t\r");
               while (listStrTokens.HasMoreTokens()) {
                  string listItemStrValue = listStrTokens.NextToken();
                  // iterate over all the member types of union
                  bool isValidationForListItemSuccessful = false;
                  for (int idx = 0; idx < assertions.Count; idx++) {
                      XSSimpleTypeDecl xsSimpleTypeDecl = (XSSimpleTypeDecl)assertions[idx];
                      if (XS11TypeHelper.IsStrValueValidForASimpleType(listItemStrValue, xsSimpleTypeDecl, Constants.SCHEMA_VERSION_1_1)) {
                          ArrayList assertVector = xsSimpleTypeDecl.Assertions;
                          if (assertVector != null) {
                             int noOfAsserts = assertVector.Count;
                             int noOfAssertSuccesses = 0;
                             for (int idx1 = 0; idx1 < assertVector.Count; idx1++) {
                                 SetXDMTypedValueOf_valueForSTVarietyAtomic(listItemStrValue, GetXercesXSDTypeCodeFor_value((XSTypeDefinition)xsSimpleTypeDecl),
                                                                                                               fXpath2DynamicContext);
                                 AssertionError assertError = EvaluateOneAssertion(element, (XSAssertImpl)assertVector[idx1], listItemStrValue, false, true);
                                 if (assertError == null) {
                                    noOfAssertSuccesses++;
                                 }
                             }
                             if (noOfAsserts == noOfAssertSuccesses) {
                                isValidationForListItemSuccessful = true;
                                break;
                             }
                          }
                          else {
                             isValidationForListItemSuccessful = true;
                          }
                      }

                      if (isValidationForListItemSuccessful) {
                         break;
                      }
                  }

                  if (!isValidationForListItemSuccessful) {
                      XSSimpleTypeDefinition simpleTypeDefn = (XSSimpleTypeDefinition)((ElementPSVI)
                                                                                         augs.GetItem(Constants.ELEMENT_PSVI)).TypeDefinition;
                      fXmlSchemaValidator.ReportSchemaError("cvc-datatype-valid.4.1.4", new object[] {value, element.rawname,
                                                                                              listItemStrValue, XS11TypeHelper.GetSchemaTypeName(
                                                                                              (XSTypeDefinition) simpleTypeDefn.ItemType)});
                  }
               }
            }
            else {
                XSSimpleTypeDefinition simpleTypeDefn = (XSSimpleTypeDefinition) ((ElementPSVI) augs.GetItem(Constants.ELEMENT_PSVI)).TypeDefinition;
                bool isTypeDerivedFromList = IsTypeDerivedFromSTList(simpleTypeDefn);
                bool isTypeDerivedFromUnion = IsTypeDerivedFromSTUnion(simpleTypeDefn);

                ArrayList assertList = (ArrayList) assertions;
                for (int assertIdx = 0; assertIdx < assertList.Count; assertIdx++) {
                    XSAssertImpl assertImpl = (XSAssertImpl) assertList[assertIdx];
                    string xPathDefaultNamespace = assertImpl.XPathDefaultNamespace;
                    if (xPathDefaultNamespace != null) {
                        fXpath2DynamicContext.Add_namespace(null, xPathDefaultNamespace);
                    }
                    EvaluateOneAssertionFromSimpleType(element, value, augs, simpleTypeDefn, isTypeDerivedFromList, isTypeDerivedFromUnion, assertImpl, false, null, false);
                }

                // evaluate assertions on itemType of xs:list
                if (isTypeDerivedFromList && simpleTypeDefn.ItemType != null) {
                    EvaluateAssertsFromItemTypeOfSTList(element, simpleTypeDefn.ItemType, value, false);
                }
            }
        }

        // evaluateAssertionsFromSimpleType
        
        
        /*
        * Evaluate one assertion instance for a simpleType (this assertion could be from an attribute, simpleType on element or a complexType with simple content).
        */
        public virtual bool? EvaluateOneAssertionFromSimpleType(QName element, string value, Augmentations augs, XSSimpleTypeDefinition simpleTypeDefn, bool isTypeDerivedFromList, bool isTypeDerivedFromUnion, XSAssertImpl assertImpl, bool isAttribute, QName attrQname, bool isAssertEvaluationFromSchema)
        {

            bool? isAssertSucceeded = true;

            if (simpleTypeDefn.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                // evaluating assertions for "simpleType -> restriction" (not derived by union)
                if (isAttribute) {
                    SetXDMTypedValueOf_value(fCurrentAssertDomNode, value, null, simpleTypeDefn, false, fXpath2DynamicContext);
                }
                else {
                    SetXDMTypedValueOf_value(fCurrentAssertDomNode, value, null, null, false, fXpath2DynamicContext);
                }
                AssertionError assertError = EvaluateOneAssertion(element, assertImpl, value, false, false);
                if (assertError != null) {
                    if (isAssertEvaluationFromSchema) {
                       isAssertSucceeded = false;
                    }
                    else {
                       ReportAssertionsError(assertError);
                    }
                }
            }
            else if (simpleTypeDefn.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                // evaluating assertions for "simpleType -> list"
                isAssertSucceeded = EvaluateAssertionOnSTListValue(element, value, assertImpl, false, simpleTypeDefn.ItemType, isTypeDerivedFromList, isAssertEvaluationFromSchema);
            }
            else if (!isAttribute && ((bool?)augs.GetItem(XSAssertConstants.isAssertProcNeededForUnionElem)).Value) {
                // evaluating assertions for "simpleType -> union" for an element
                if (!EvaluateAssertionOnSTUnion(element, simpleTypeDefn, isTypeDerivedFromUnion, assertImpl, value, augs)) {
                    if (isAssertEvaluationFromSchema) {
                       isAssertSucceeded = false;
                    }
                    else {
                       fXmlSchemaValidator.ReportSchemaError("cvc-type.3.1.3", new object[] {element.rawname, value});
                    }
                }
            }
            else if (isAttribute && ((bool?)augs.GetItem(XSAssertConstants.isAssertProcNeededForUnionAttr)).Value) {
                // evaluating assertions for "simpleType -> union" for an attribute
                if (!EvaluateAssertionOnSTUnion(element, simpleTypeDefn, isTypeDerivedFromUnion, assertImpl, value, augs)) {
                    if (isAssertEvaluationFromSchema) {
                       isAssertSucceeded = false;
                    }
                    else {
                       fXmlSchemaValidator.ReportSchemaError("cvc-attribute.3", new object[] {element.rawname, attrQname.localpart, value, ((XSSimpleTypeDecl)simpleTypeDefn).TypeName});
                    }
                }
            }

            return isAssertSucceeded;
        }

        // evaluateOneAssertionFromSimpleType
        
        
        /*
        * Evaluate assertions from itemType with variety 'atomic' on a simpleType->list.
        */
        public virtual bool? EvaluateAssertsFromItemTypeOfSTList(QName element, XSSimpleTypeDefinition listItemType, string value, bool isAssertEvaluationFromSchema)
        {

            bool? isAssertSucceeded = true;

            ArrayList itemTypeAsserts = XS11TypeHelper.GetAssertsFromSimpleType(listItemType);

            if (listItemType.Variety ==  XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC && itemTypeAsserts.Count > 0) {
                for (int assertIdx = 0; assertIdx < itemTypeAsserts.Count; assertIdx++) {
                    XSAssertImpl itemTypeAssert = (XSAssertImpl) itemTypeAsserts[assertIdx];
                    StringTokenizer listStrTokens = new StringTokenizer(value, " \n\t\r");
                    while (listStrTokens.HasMoreTokens()) {
                        string listItemStrValue = listStrTokens.NextToken();
                        SetXDMTypedValueOf_valueForSTVarietyList(fCurrentAssertDomNode, listItemStrValue, listItemType, false, fXpath2DynamicContext);
                        AssertionError assertError = EvaluateOneAssertion(element, itemTypeAssert, listItemStrValue, false, true);
                        if (assertError != null) {
                           if (isAssertEvaluationFromSchema) {
                              isAssertSucceeded = false;
                           }
                           else {
                              assertError.IsTypeDerivedFromList = false;
                              ReportAssertionsError(assertError);
                           }
                        }
                    }
                }
            }

            return isAssertSucceeded;
        }

        // evaluateAssertsFromItemTypeOfSTList
        
        
        /*
        * Evaluate assertion on a simpleType xs:list value.
        */
        private bool? EvaluateAssertionOnSTListValue(QName element, string listStrValue, XSAssertImpl assertImpl, bool xpathContextExists, XSSimpleTypeDefinition itemType, bool isTypeDerivedFromList, bool isAssertEvaluationFromSchema)
        {

            bool? isAssertSucceeded = true;

            AssertionError assertError = null;

            if (isTypeDerivedFromList) {
                SetXDMTypedValueOf_valueForSTVarietyList(fCurrentAssertDomNode, listStrValue, itemType, isTypeDerivedFromList, fXpath2DynamicContext);
                assertError = EvaluateOneAssertion(element, assertImpl, listStrValue, xpathContextExists, true);
                if (assertError != null) {
                    if (isAssertEvaluationFromSchema) {
                       isAssertSucceeded = false;
                    }
                    else {
                       assertError.IsTypeDerivedFromList = isTypeDerivedFromList;
                       ReportAssertionsError(assertError);
                    }
                }
            }
            else {
                // evaluate assertion on all of list items
                // tokenize the list value by a sequence of white spaces
                StringTokenizer listStrTokens = new StringTokenizer(listStrValue, " \n\t\r");
                while (listStrTokens.HasMoreTokens()) {
                    string listItemStrValue = listStrTokens.NextToken();
                    SetXDMTypedValueOf_valueForSTVarietyList(fCurrentAssertDomNode, listItemStrValue, itemType, isTypeDerivedFromList, fXpath2DynamicContext);
                    assertError = EvaluateOneAssertion(element, assertImpl, listItemStrValue, xpathContextExists, true);
                    if (assertError != null) {
                        if (isAssertEvaluationFromSchema) {
                           isAssertSucceeded = false;
                        }
                        else {
                           ReportAssertionsError(assertError);
                        }
                    }
                }
            }

            return isAssertSucceeded;
        }

        // evaluateAssertionOnSTListValue
        
        
        /*
        * Evaluate assertion on a simpleType with variety xs:union.
        */
        private bool EvaluateAssertionOnSTUnion(QName element, XSSimpleTypeDefinition simpleTypeDefn, bool isTypeDerivedFromUnion, XSAssertImpl assertImpl, string value, Augmentations augs)
        {

            bool isValueValid = true;

            XSObjectList memberTypes = simpleTypeDefn.MemberTypes;
            if (memberTypes != null && memberTypes.Length > 0 && !isTypeDerivedFromUnion) {
                if (IsValidationFailedForSTUnion(memberTypes, element, value, augs, false)) {
                    isValueValid = false;
                    if (assertImpl.AttrName == null) {
                        // assertion evaluation was for an element
                        fXmlSchemaValidator.ReportSchemaError("cvc-assertions-valid-union-elem", new object[] {value, element.rawname, ((XSSimpleTypeDecl)simpleTypeDefn).TypeName});
                    }
                    else {
                        // assertion evaluation was for an attribute
                        fXmlSchemaValidator.ReportSchemaError("cvc-assertions-valid-union-attr", new object[] {value, assertImpl.AttrName, element.rawname, ((XSSimpleTypeDecl)simpleTypeDefn).TypeName});
                    }
                    fXmlSchemaValidator.ReportSchemaError("cvc-datatype-valid.1.2.3", new object[] {value, ((XSSimpleTypeDecl)simpleTypeDefn).TypeName});
                }
             }
             else if (isTypeDerivedFromUnion) {
                 SetXDMTypedValueOf_valueForSTVarietyUnion(value, memberTypes, fXpath2DynamicContext);
                 AssertionError assertError = EvaluateOneAssertion(element, assertImpl, value, false, false);
                 if (assertError != null) {
                     isValueValid = false;
                     ReportAssertionsError(assertError);
                 }
             }

            return isValueValid;
        }

        // evaluateAssertionOnSTUnion
        
        
        /*
        * Evaluate assertions from a "complex type" definition.
        */
        private void EvaluateAssertionsFromComplexType(QName element, IList assertions, string value, Augmentations augs)
        {

            ElementPSVI elemPsvi = (ElementPSVI) augs.GetItem(Constants.ELEMENT_PSVI);

            if (value != null) {
                // complex type with simple content
                RestorePsviInfoForXPathContext(elemPsvi);
                SetXDMValueOf_valueForCTWithSimpleContent(value, (XSComplexTypeDefinition)elemPsvi.TypeDefinition, fXpath2DynamicContext);
                SavePsviInfoWithUntypingOfAssertRoot(elemPsvi, true);
            } else {
                // complex type with complex content. set xpath context variable $value to an empty sequence.
                fXpath2DynamicContext.Set_variable(new LiquidTechnologies.XPath2.Processor.Internal.Types.QName("value"), XS11TypeHelper.GetXPath2ResultSequence(new ArrayList()));
            }

            XSObjectList assertList = (XSObjectList) assertions;
            for (int assertIdx = 0; assertIdx < assertList.Count; assertIdx++) {
                XSAssertImpl assertImpl = (XSAssertImpl) assertList[assertIdx];
                string xPathDefaultNamespace = assertImpl.XPathDefaultNamespace;
                if (xPathDefaultNamespace != null) {
                    fXpath2DynamicContext.Add_namespace(null, xPathDefaultNamespace);
                }
                // NOTE: asserts from attributes are not evaluated here. they are evaluated in method startElement -> evaluateAssertsFromAttributes.
                if (assertImpl.Type == XSConstants.ASSERTION) {
                    // is an xs:assert component
                    AssertionError assertError = EvaluateOneAssertion(element, assertImpl, value, true, false);
                    if (assertError != null) {
                        ReportAssertionsError(assertError);
                    }
                }
                else if (assertImpl.AttrName == null) {
                    // complex type with simple content
                    XSSimpleTypeDefinition simpleTypeDefn = null;
                    XSTypeDefinition xsTypeDefn = assertImpl.TypeDefinition;
                    if (xsTypeDefn is XSComplexTypeDefinition) {
                        simpleTypeDefn = ((XSComplexTypeDefinition) xsTypeDefn).SimpleType;
                    }
                    else {
                        simpleTypeDefn = (XSSimpleTypeDefinition) xsTypeDefn;
                    }
                    XSComplexTypeDefinition complexTypeDef = (XSComplexTypeDefinition)elemPsvi.TypeDefinition;
                    if (XS11TypeHelper.IsComplexTypeDerivedFromSTList(complexTypeDef, XSConstants.DERIVATION_EXTENSION)) {
                        // reassign value to simple type instance
                        simpleTypeDefn = (XSSimpleTypeDefinition)complexTypeDef.BaseType;
                    }
                    bool isTypeDerivedFromList = IsTypeDerivedFromSTList(simpleTypeDefn);
                    bool isTypeDerivedFromUnion = IsTypeDerivedFromSTUnion(simpleTypeDefn);
                    RestorePsviInfoForXPathContext(elemPsvi);
                    EvaluateOneAssertionFromSimpleType(element, value, augs, simpleTypeDefn, isTypeDerivedFromList, isTypeDerivedFromUnion, assertImpl, false, null, false);
                    SavePsviInfoWithUntypingOfAssertRoot(elemPsvi, true);
                    // evaluate assertions on itemType of xs:list
                    XSSimpleTypeDefinition listItemType = simpleTypeDefn.ItemType;
                    if (isTypeDerivedFromList && listItemType != null) {
                        RestorePsviInfoForXPathContext(elemPsvi);
                        EvaluateAssertsFromItemTypeOfSTList(element, listItemType, value, false);
                        SavePsviInfoWithUntypingOfAssertRoot(elemPsvi, true);;
                    }
                }
            }
        }

        // evaluateAssertionsFromComplexType
        
        
        /*
        * Method to evaluate an assertion. Returns the evaluation error details in an AssertionError object.
        */
        public virtual AssertionError EvaluateOneAssertion(QName element, XSAssertImpl assertImpl, string value, bool xPathContextExists, bool isList)
        {

            AssertionError assertionError = null;

            try {
                XPath xpathObject = assertImpl.CompiledXPathExpr;

                bool result;
                if (value == null || xPathContextExists == true) {
                    result = fAbstrXpathEngineImpl.EvaluateXPathExpr(xpathObject, fCurrentAssertDomNode);
                }
                else {
                    // XPath context is "undefined"
                    result = fAbstrXpathEngineImpl.EvaluateXPathExpr(xpathObject, null);
                }

                if (!result) {
                   // assertion evaluation is false
                   assertionError = new AssertionError(this, "cvc-assertion", element, assertImpl, value, isList, null);
                }
            }
            catch(Exception ex) {
                assertionError = new AssertionError(this, "cvc-assertion", element, assertImpl, value, isList, ex);
            }

            // if an assertion failed, add reference of that assertion to the failed assertions list.
            // NOTE: [failed assertions] property need to be set only for "element information items" and not for attributes.
            if (assertionError != null && assertImpl.AttrName == null) {
                if (fFailedAssertions == null) {
                    fFailedAssertions = new XSAssertImpl[1];
                }
                else {
                    XSAssertImpl [] tempArray = new XSAssertImpl[fFailedAssertions.Length + 1];
                    Array.Copy(fFailedAssertions, 0, tempArray, 0, fFailedAssertions.Length);
                    fFailedAssertions = tempArray;
                }
                fFailedAssertions[fFailedAssertions.Length-1] = (XSAssert) assertImpl;
            }

            return assertionError;
        }

        // evaluateOneAssertion
        
        
        /*
        * Determine if an validation episode must fail due to assertions evaluation for "simpleType -> union" member types.
        */
        public virtual bool IsValidationFailedForSTUnion(XSObjectList memberTypes, QName element, string value, Augmentations augs, bool isAssertEvaluationFromSchema)
        {

            bool isValidationFailedForUnion = true;

            for (int memberTypeIdx = 0; memberTypeIdx < memberTypes.Length; memberTypeIdx++) {
                XSSimpleTypeDefinition memType = (XSSimpleTypeDefinition) memberTypes.Item(memberTypeIdx);
                if (!SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(memType.Namespace, StringComparison.Ordinal) && !XS11TypeHelper.SimpleTypeHasAsserts(memType)
                                                                && XS11TypeHelper.IsStrValueValidForASimpleType(value, (XSSimpleType)memType,
                                                                        Constants.SCHEMA_VERSION_1_1)) {
                   isValidationFailedForUnion = false;
                   break;
                }
                else if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(memType.Namespace, StringComparison.Ordinal) && XS11TypeHelper.IsStrValueValidForASimpleType(value,
                                                                        (XSSimpleType)memType, Constants.SCHEMA_VERSION_1_1)) {
                   isValidationFailedForUnion = false;
                   break;
                }
                else if (!SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(memType.Namespace, StringComparison.Ordinal)) {
                   XSObjectList memberTypeFacets = memType.MultiValueFacets;
                   for (int memberTypeFacetIdx = 0; memberTypeFacetIdx < memberTypeFacets.Length; memberTypeFacetIdx++) {
                      XSMultiValueFacet facet = (XSMultiValueFacet) memberTypeFacets.Item(memberTypeFacetIdx);
                      if (facet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_ASSERT) {
                         ArrayList assertFacets = facet.Asserts;
                         int assertsSucceeded = 0;
                         for (Iterator iter = assertFacets.ToIterator(); iter.HasNext(); ) {
                            XSAssertImpl assertImpl = (XSAssertImpl) iter.Next();
                            try {
                              SetXDMTypedValueOf_value(fCurrentAssertDomNode, value, memType, null, false, fXpath2DynamicContext);
                              AssertionError assertError = EvaluateOneAssertion(element, assertImpl, value, false, false);
                              if (assertError == null) {
                                 assertsSucceeded++;
                              }
                            }
                            catch (Exception) {
                               // NO OP
                            }
                          }
                          if (assertsSucceeded == assertFacets.Count) {
                             // all assertions on a 'union' member type have evaluated to 'true', therefore
                             // validation with union has succeeded wrt assertions.
                             if (!isAssertEvaluationFromSchema) {
                                 // update memberType PSVI property
                                 ItemPSVI elemPSVI = (ItemPSVI)augs.GetItem(Constants.ELEMENT_PSVI);
                                 ItemPSVI attrPSVI = (ItemPSVI)augs.GetItem(Constants.ATTRIBUTE_PSVI);
                                 if (elemPSVI != null) {
                                     ((ElementPSVImpl) elemPSVI).fValue.memberType = (XSSimpleType) memType;
                                 }
                                 else {
                                     ((AttributePSVImpl) attrPSVI).fValue.memberType = (XSSimpleType) memType;
                                 }
                             }
                             isValidationFailedForUnion = false;
                             break;
                          }
                       }
                    }
                    if (!isValidationFailedForUnion) {
                       break;
                    }
                 }
            }

            return isValidationFailedForUnion;
        }

        // isValidationFailedForSTUnion
        
        
        /*
        * (non-Javadoc)
        * @see org.apache.xerces.xni.parser.XMLAssertAdapter#characters
        *      (org.apache.xerces.xni.XMLString)
        */
        public override void Characters(XMLString text)
        {
            if (fCurrentAssertDomNode != null) {
                fIsTextNodeCall = true;
                fTextNodeStrBuff.Append(new string(text.ch, text.offset, text.length));
            }
        }

        public virtual DynamicContext DynamicContext
        {
            get
            {
                return fXpath2DynamicContext;
            }
        }

        /*
        * Method to report assertions error messages.
        */
        private void ReportAssertionsError(AssertionError assertError)
        {

            string key = assertError.ErrorCode;
            QName element = assertError.Element;
            XSAssertImpl assertImpl = assertError.Assertion;
            bool isList = assertError.IsList;
            string value = assertError.Value;

            // construct the message fragment in case of XPath DynamicError or StaticError
            string exceptionMesg = "";
            Exception exception = assertError.Exception;
            if (exception is DynamicError) {
                exceptionMesg = ((DynamicError) exception).Code() + " : " + ((DynamicError) exception).Message;
            }
            else if (exception is StaticError) {
                exceptionMesg = ((StaticError) exception).Code() + " : " + ((StaticError) exception).Message;
            }
            if (!"".Equals(exceptionMesg, StringComparison.Ordinal) && !exceptionMesg.EndsWith(".", StringComparison.Ordinal)) {
                exceptionMesg = exceptionMesg + ".";
            }

            string typeNameStr = XS11TypeHelper.GetSchemaTypeName(assertImpl.TypeDefinition);

            string elemNameAnnotation = element.rawname;
            if (assertImpl.AttrName != null) {
                elemNameAnnotation = element.rawname + " (attribute => " + assertImpl.AttrName+ ")";
            }

            string listAssertErrMessage = "";
            if (isList) {
               if (assertError.IsTypeDerivedFromList) {
                   listAssertErrMessage =  "Assertion failed for xs:list instance '" + value + "'.";
               }
               else {
                   listAssertErrMessage =  "Assertion failed for an xs:list member value '" + value + "'.";
               }
            }

            string mesgSuffix = "".Equals(listAssertErrMessage, StringComparison.Ordinal) ? exceptionMesg : (listAssertErrMessage + ("".Equals(exceptionMesg, StringComparison.Ordinal) ? "" : " " + exceptionMesg));
            string userDefinedMessage = assertImpl.Message;
            if (userDefinedMessage != null) {
               // substitute all placeholder macro instances of "{$value}" with atomic value stored in variable "value"
               if (value != null && !"".Equals(value, StringComparison.Ordinal)) {
                   userDefinedMessage = userDefinedMessage.ReplaceAll(SchemaSymbols.ASSERT_ERRORMSG_PLACEHOLDER_REGEX, value);
               }

               if (!userDefinedMessage.EndsWith(".", StringComparison.Ordinal)) {
                   userDefinedMessage = userDefinedMessage + ".";
               }
               userDefinedMessage = "Assertion failed for schema type '" + typeNameStr + "'. " + userDefinedMessage;
               fXmlSchemaValidator.ReportSchemaError("cvc-assertion-failure-mesg", new object[] {userDefinedMessage, mesgSuffix});
            }
            else {
               if (assertImpl.AssertKind == XSConstants.ASSERTION) {
                  // error for xs:assert component
                  fXmlSchemaValidator.ReportSchemaError(key, new object[] {elemNameAnnotation, assertImpl.Test.XPathStr, typeNameStr, mesgSuffix});
               }
               else {
                   // errors for xs:assertion facet
                   fXmlSchemaValidator.ReportSchemaError("cvc-assertions-valid", new object[] {value, assertImpl.Test.XPathStr, exceptionMesg});
                   fXmlSchemaValidator.ReportSchemaError(key, new object[] {elemNameAnnotation, assertImpl.Test.XPathStr, typeNameStr, mesgSuffix});
               }
            }
        }

        // reportAssertionsError
        
        
        /*
        * Class to store "assertion evaluation" error details.
        */
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        public sealed class AssertionError
        {
            private readonly XMLAssertXPath2EngineImpl outer;

            // instance variables
            private readonly string errorCode;

            private readonly QName element;

            private readonly XSAssertImpl assertImpl;

            private readonly string value;

            // does this error concerns "simpleType -> list"
            private readonly bool isList;

            private bool isTypeDerivedFromList = false;

            internal Exception ex = null;

            // class constructor
            public AssertionError(XMLAssertXPath2EngineImpl outer, string errorCode, QName element, XSAssertImpl assertImpl, string value, bool isList, Exception ex)
            {
                this.outer = outer;
                this.errorCode = errorCode;
                this.element = element;
                this.assertImpl = assertImpl;
                this.value = value;
                this.isList = isList;
                this.ex = ex;
            }

            public string ErrorCode
            {
                get
                {
                    return errorCode;
                }
            }

            public QName Element
            {
                get
                {
                    return element;
                }
            }

            public XSAssertImpl Assertion
            {
                get
                {
                    return assertImpl;
                }
            }

            public string Value
            {
                get
                {
                    return value;
                }
            }

            public bool IsList
            {
                get
                {
                    return isList;
                }
            }

            public bool IsTypeDerivedFromList
            {
                get
                {
                    return isTypeDerivedFromList;
                }
                set
                {
                    this.isTypeDerivedFromList = value;
                }
            }

            public Exception Exception
            {
                get
                {
                    return ex;
                }
            }
        }

        // class AssertionError
        
        
        /*
        * Check if a simple type definition has a base type whose variety is simpleType->list.
        */
        private bool IsTypeDerivedFromSTList(XSSimpleTypeDefinition simpleTypeDefn)
        {
            return ((XSSimpleType) simpleTypeDefn.BaseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST;
        }

        /*
        * Check if a simple type definition has a base type whose variety is simpleType->union.
        */
        private bool IsTypeDerivedFromSTUnion(XSSimpleTypeDefinition simpleTypeDefn)
        {
            return ((XSSimpleType) simpleTypeDefn.BaseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION;
        }
    }
}
