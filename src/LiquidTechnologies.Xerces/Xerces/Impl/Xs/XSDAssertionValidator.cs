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
// (org/apache/xerces/impl/xs/XSDAssertionValidator.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>An XML Schema validator subcomponent handling assertions processing.</summary>
    public class XSDAssertionValidator
    {
        // the context XMLSchemaValidator instance
        internal XMLSchemaValidatorImpl fXmlSchemaValidator = null;

        // assertion processor object reference
        internal XMLAssertHandler fAssertionProcessor = null;

        // variable to track if attributes on current element, have assertions
        internal bool fAttributesHaveAsserts = false;

        /*
        * Class constructor.
        */
        public XSDAssertionValidator(XMLSchemaValidatorImpl xmlSchemaValidator)
        {
            this.fXmlSchemaValidator = xmlSchemaValidator;
        }

        /*
        * Assertions processing interface during the XNI event, 'handleCharacters' in XMLSchemaValidator.
        */
        public virtual void CharacterDataHandler(XMLString text)
        {

            if (fAssertionProcessor != null) {
               fAssertionProcessor.Characters(text);
            }
        }

        // characterDataHandler
        
        
        /*
        * Assertions processing interface during the XNI event, 'handleStartElement' in XMLSchemaValidator.
        */
        public virtual void HandleStartElement(QName element, XMLAttributes attributes)
        {

            // get list of assertions for processing
            IList assertionList = GetAssertsForEvaluation(element, attributes);

            // instantiate the assertions processor
            if (assertionList != null && fAssertionProcessor == null) {
               ConstructAssertProcessor(assertionList);
            }

            // handling, assertions on, simpleType with variety list whose itemType is union.
            // only supporting, when all the union member types are with variety atomic.
            int unionTypeNoOfMembers = 0;
            int noOfUnionAtomicTypes = 0;
            if (assertionList == null) {
                XSTypeDefinition typeDefn = fXmlSchemaValidator.fCurrentPSVI.TypeDefinition;
                if (typeDefn != null && typeDefn.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                   XSSimpleTypeDefinition xsSimpleTypeDefn = (XSSimpleTypeDefinition)typeDefn;
                   if (xsSimpleTypeDefn.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                       XSSimpleTypeDefinition xsItemTypeDefn = xsSimpleTypeDefn.ItemType;
                       if (xsItemTypeDefn.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                           XSObjectList memberTypes = xsItemTypeDefn.MemberTypes;
                           unionTypeNoOfMembers = memberTypes.Length;
                           assertionList = new ArrayList();
                           for (int idx = 0; idx < memberTypes.Length; idx++) {
                               XSSimpleTypeDefinition memberType = (XSSimpleTypeDefinition)
                                                                                   memberTypes[idx];
                               if (memberType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                                  noOfUnionAtomicTypes++;
                                  XSSimpleTypeDecl xsSimpleTypeDecl = (XSSimpleTypeDecl)memberType;
                                  assertionList.Add(xsSimpleTypeDecl);  // add the simpleType definition itself, to list
                               }
                           }
                       }
                   }
                }
            }

            // instantiate the assertions processor
            if (unionTypeNoOfMembers > 0 && unionTypeNoOfMembers == noOfUnionAtomicTypes &&
                                               assertionList != null && fAssertionProcessor == null) {
               ConstructAssertProcessor(assertionList);
            }

            // invoke the assertions processor method
            if (fAssertionProcessor != null) {
                // construct the augmentations object, for assertions
                AugmentationsImpl assertAugs = new AugmentationsImpl();
                assertAugs.PutItem(XSAssertConstants.assertList, assertionList);
                assertAugs.PutItem(XSAssertConstants.isAttrHaveAsserts, JavaBoolean.ValueOf(fAttributesHaveAsserts));
                fAttributesHaveAsserts = false;
                fAssertionProcessor.StartElement(element, attributes, assertAugs);
            }
            else {
                ConstructAssertProcessor(null);
                if (fAssertionProcessor != null) {
                   fAssertionProcessor.StartElement(element, attributes, null);
                   fAssertionProcessor = null;
                }
            }
        }

        // handleStartElement
        
        // construct and initialize, an assert processor
        private void ConstructAssertProcessor(IList assertionList)
        {
            // construct parameter values for the assertion processor
            NamespaceSupport xpathNamespaceContext = null;
            if (assertionList != null) {
                if (assertionList is XSObjectList) {
                    xpathNamespaceContext = ((XSAssertImpl)((XSObjectList) assertionList).Item(0)).XPath2NamespaceContext;
                }
                else {
                    ArrayList assertVector = (ArrayList) assertionList;
                    if (assertVector[0] is XSAssertImpl) {
                       xpathNamespaceContext = ((XSAssertImpl)assertVector[0]).XPath2NamespaceContext;
                    }
                    else {
                       XSSimpleTypeDecl xsSimpleTypeDecl = (XSSimpleTypeDecl)assertVector[0];
                       if (xsSimpleTypeDecl.Assertions != null && xsSimpleTypeDecl.Assertions.Count > 0) {
                          xpathNamespaceContext = ((XSAssertImpl)(xsSimpleTypeDecl.Assertions)[0]).XPath2NamespaceContext;
                       }
                    }
                }
            }

            IDictionary assertProcessorParams = new Hashtable();
            if (xpathNamespaceContext == null) {
                xpathNamespaceContext = new NamespaceSupport();
            }
            assertProcessorParams[Constants.XPATH2_NAMESPACE_CONTEXT] = xpathNamespaceContext;
            assertProcessorParams[Constants.XML_BASE_URI] = fXmlSchemaValidator.fLocator.ExpandedSystemId;
            // initialize the assertions processor
            InitializeAssertProcessor(assertProcessorParams);
        }

        // constructAssertProcessor
        
        
        /*
        * Assertions processing interface during the XNI event, 'handleEndElement' in XMLSchemaValidator.
        */
        public virtual void HandleEndElement(QName element, Augmentations augs)
        {

            if (fAssertionProcessor != null) {
                try {
                    fAssertionProcessor.EndElement(element, augs);
                } catch (Exception ex) {
                    throw new XNIException(ex.Message, ex);
                }
            }
        }

        // handleEndElement
        
        
        /*
        * Assertions processing interface during the XNI event, 'comment' in XMLSchemaValidator.
        */
        public virtual void Comment(XMLString text)
        {
            if (fAssertionProcessor != null) {
                fAssertionProcessor.Comment(text);
            }
        }

        // comment
        
        
        /*
        * Assertions processing interface during the XNI event, 'processingInstruction' in XMLSchemaValidator.
        */
        public virtual void ProcessingInstruction(string target, XMLString data)
        {
            if (fAssertionProcessor != null) {
                fAssertionProcessor.ProcessingInstruction(target, data);
            }
        }

        // processingInstruction
        
        
        /*
        * Accumulate a list of assertions (get from the underlying XSModel instance) to be processed
        * for the current context. Return the assertions list.
        */
        private IList GetAssertsForEvaluation(QName element, XMLAttributes attributes)
        {

            IList assertionList = null;

            XSTypeDefinition typeDefn = fXmlSchemaValidator.fCurrentPSVI.TypeDefinition;
            if (typeDefn != null) {
                if (typeDefn.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    // if element's schema type is a "complex type"
                    XSObjectListImpl complexTypeAsserts = GetAssertsFromComplexType((XSComplexTypeDefinition) typeDefn, attributes);
                    if (complexTypeAsserts.Size() > 0) {
                        assertionList = complexTypeAsserts;
                    }
                }
                else {
                    // if element's schema type is a "simple type"
                    assertionList = GetAssertsFromSimpleType((XSSimpleTypeDefinition) typeDefn);
                }
            }

            return assertionList;
        }

        // getAssertsForEvaluation
        
        
        /*
        * Accumulate assertions from a complex type.
        */
        private XSObjectListImpl GetAssertsFromComplexType(XSComplexTypeDefinition complexTypeDef, XMLAttributes attributes)
        {

            XSObjectListImpl complexTypeAsserts = new XSObjectListImpl();

            XSObjectList primaryAssertions = complexTypeDef.Assertions; // assertions stored in the traverser layer

            if (primaryAssertions.Length > 0) {
                for (int assertIdx = 0; assertIdx < primaryAssertions.Length; assertIdx++) {
                    complexTypeAsserts.AddXSObject((XSAssert) primaryAssertions[assertIdx]);
                }
            }

            // add assertion facets from complexType -> simpleContent. few assertions are already available in complexType model object,
            // and few others are retrieved here.
            XSSimpleTypeDefinition simpleContentType = complexTypeDef.SimpleType;
            if (simpleContentType != null) {
                if (complexTypeDef.DerivationMethod == XSConstants.DERIVATION_RESTRICTION) {
                    // add assertions for complexType -> simpleContent -> restriction cases
                    ArrayList simpleContentAsserts = XS11TypeHelper.GetAssertsFromSimpleType(simpleContentType);
                    for (int assertIdx = 0; assertIdx < simpleContentAsserts.Count; assertIdx++) {
                        complexTypeAsserts.AddXSObject((XSAssert) simpleContentAsserts[assertIdx]);
                    }
                }
                else if (XS11TypeHelper.IsComplexTypeDerivedFromSTList(complexTypeDef, XSConstants.DERIVATION_EXTENSION)) {
                    // add assertions from the list->itemType of base schema simple type
                    ArrayList baseItemTypeAsserts = XS11TypeHelper.GetAssertsFromSimpleType(((XSSimpleTypeDefinition)complexTypeDef.BaseType).ItemType);
                    for (int assertIdx = 0; assertIdx < baseItemTypeAsserts.Count; assertIdx++) {
                        complexTypeAsserts.AddXSObject((XSAssert) baseItemTypeAsserts[assertIdx]);
                    }
                }
            }

            // find assertions from attributes of a complex type, and add them to the parent assertions list
            XSObjectListImpl attrAsserts = GetAssertsFromAttributes(attributes);
            int attrAssertCount = attrAsserts.Length;
            for (int attrAssertIdx = 0; attrAssertIdx < attrAssertCount; attrAssertIdx++) {
                complexTypeAsserts.AddXSObject(attrAsserts.Item(attrAssertIdx));
            }
            if (attrAssertCount > 0) {
               fAttributesHaveAsserts = true;
            }

            return complexTypeAsserts;
        }

        // getAssertsFromComplexType
        
        
        /*
        * Get assertions from attributes of a complex type.
        */
        private XSObjectListImpl GetAssertsFromAttributes(XMLAttributes attributes)
        {

            XSObjectListImpl attrAssertList = new XSObjectListImpl();

            IList xsTypeList = new ArrayList();
            for (int attrIndx = 0; attrIndx < attributes.Length; attrIndx++) {
                Augmentations attrAugs = attributes.GetAugmentations(attrIndx);
                AttributePSVImpl attrPSVI = (AttributePSVImpl) attrAugs.GetItem(Constants.ATTRIBUTE_PSVI);
                XSSimpleTypeDefinition attrType = (XSSimpleTypeDefinition) attrPSVI.TypeDefinition;
                if (attrType != null && !XS11TypeHelper.IsListContainsType(xsTypeList, attrType)) {
                    // since different attributes may be validated by the same type, so we deduplicate the type list here
                    // to only store unique assertions.
                    xsTypeList.Add(attrType);
                    IList attrAsserts = GetAssertsFromSimpleType(attrType);
                    // copy assertions to the parent list
                    if (attrAsserts != null) {
                       for (Iterator iter = attrAsserts.ToIterator(); iter.HasNext();) {
                           attrAssertList.AddXSObject((XSAssertImpl)iter.Next());
                       }
                    }
                }
            }

            return attrAssertList;
        }

        // getAssertsFromAttributes
        
        
        /*
        * Get assertions from a simpleType.
        */
        public virtual IList GetAssertsFromSimpleType(XSSimpleTypeDefinition simpleTypeDef)
        {

            IList simpleTypeAsserts = null;

            XSObjectListImpl facetList = (XSObjectListImpl) simpleTypeDef.MultiValueFacets;
            if (facetList.Length == 0 && simpleTypeDef.ItemType != null) {
                // facets for "simpleType -> list"
                facetList = (XSObjectListImpl) simpleTypeDef.ItemType.MultiValueFacets;
            }
            else if (simpleTypeDef.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                // special handling for assertions on "simpleType -> union" cases. Adding an assertion here, for determining the NamespaceContext.
                XSAssertImpl assertImpl = GetFirstAssertFromUnionMemberTypes(simpleTypeDef.MemberTypes);
                if (assertImpl != null) {
                    simpleTypeAsserts = new ArrayList();
                    simpleTypeAsserts.Add(assertImpl);
                }
            }

            // iterate all the schema facets having the simpleType variety "atomic | list", and accumulate assertions from them
            for (int facetIdx = 0; facetIdx < facetList.Length; facetIdx++) {
                XSMultiValueFacet facet = (XSMultiValueFacet) facetList.Item(facetIdx);
                if (facet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_ASSERT) {
                    if (simpleTypeAsserts == null) {
                        simpleTypeAsserts = new ArrayList();
                    }
                    simpleTypeAsserts.AddRange(facet.Asserts);
                }
            }

            return simpleTypeAsserts;
        }

        // getAssertsFromSimpleType
        
        
        /*
        * Get the 1st assertion from the member types of simpleType having variety union. Needed to get an schema
        * "namespace context" which is available for example, in the 1st assertion in the assertions list.
        */
        private XSAssertImpl GetFirstAssertFromUnionMemberTypes(XSObjectList unionMemberTypes)
        {

            XSAssertImpl assertImpl = null;

            for (int memberTypeIdx = 0; memberTypeIdx < unionMemberTypes.Length; memberTypeIdx++) {
                XSSimpleTypeDefinition unionMemberType = (XSSimpleTypeDefinition) unionMemberTypes.Item(memberTypeIdx);
                if (!SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(unionMemberType.Namespace, StringComparison.Ordinal)) {
                   ArrayList memberTypeAsserts = XS11TypeHelper.GetAssertsFromSimpleType(unionMemberType);
                   if (!memberTypeAsserts.JavaIsEmpty()) {
                      assertImpl = (XSAssertImpl) memberTypeAsserts[0];
                      break;
                   }
                }
            }

            return assertImpl;
        }

        // getFirstAssertFromUnionMemberTypes
        
        
        /*
        * Method to initialize the assertions processor.
        */
        private void InitializeAssertProcessor(IDictionary assertParams)
        {

            string assertProcessorProp;
            try {
                assertProcessorProp = SecuritySupport.GetSystemProperty("org.apache.xerces.assertProcessor");
            }
            catch (System.Security.SecurityException) {
                assertProcessorProp = null;
            }

            if (assertProcessorProp == null || assertProcessorProp.Length == 0) {
                // if assertion processor is not specified via a system property,
                // initialize it to an "Eclipse XPath 2.0" processor.
                fAssertionProcessor = new XMLAssertXPath2EngineImpl(assertParams);
            }
            else {
                try {
                    object cl = ObjectFactory.FindClassLoader();
                    Type assertClass = ObjectFactory.FindProviderClass(assertProcessorProp, cl, true);
                    fAssertionProcessor = (XMLAssertHandler) JavaClass.NewInstance(assertClass);
                }
                catch (TypeLoadException ex) {
                    throw new XNIException(ex.Message, ex);
                }
                catch (MissingMethodException ex) {
                    throw new XNIException(ex.Message, ex);
                }
                catch (MemberAccessException ex) {
                    throw new XNIException(ex.Message, ex);
                }
            }

            fAssertionProcessor.SetProperty("http://apache.org/xml/properties/assert/validator", fXmlSchemaValidator);
        }

        // initializeAssertProcessor
        
        /*
        * Extra checks for assertion evaluations for simpleType definitions with variety union, for attributes of one element.
        */
        internal virtual void ExtraCheckForSTUnionAssertsAttrs(XMLAttributes attributes)
        {

            XMLAttributes attrsImpl = (XMLAttributesImpl)attributes;

            for (int attrIdx = 0; attrIdx < attrsImpl.Length; attrIdx++) {
                Augmentations attrAugs = attrsImpl.GetAugmentations(attrIdx);
                AttributePSVImpl attrPsvi = (AttributePSVImpl)attrAugs.GetItem(Constants.ATTRIBUTE_PSVI);
                XSSimpleTypeDefinition attrSimpleType = (XSSimpleTypeDefinition) attrPsvi.TypeDefinition;
                IList isAssertProcessingNeededForSTUnionAttrs = fXmlSchemaValidator.IsAssertProcessingNeededForSTUnionAttrs;
                if (attrSimpleType != null && attrSimpleType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION &&
                    ((XSSimpleType) attrSimpleType.BaseType).Variety != XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                    if (XS11TypeHelper.IsAtomicStrValueValidForSTUnion(attrSimpleType.MemberTypes, attrsImpl.GetValue(attrIdx),
                                                                       attrPsvi.fValue, Constants.SCHEMA_VERSION_1_1)) {
                        isAssertProcessingNeededForSTUnionAttrs.Add(JavaBoolean.ValueOf(false));
                    }
                    else {
                        isAssertProcessingNeededForSTUnionAttrs.Add(JavaBoolean.ValueOf(true));
                    }
                }
                else {
                    isAssertProcessingNeededForSTUnionAttrs.Add(JavaBoolean.ValueOf(true));
                }
            }
        }

        // extraCheckForSTUnionAssertsAttrs
        
        /*
        * Extra checks for assertion evaluations for simpleType definitions with variety union, for an element.
        */
        internal virtual void ExtraCheckForSTUnionAssertsElem(XSSimpleType simpleTypeDv, string content, ValidatedInfo validatedInfo)
        {
            if (simpleTypeDv.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION &&
                ((XSSimpleType) simpleTypeDv.BaseType).Variety != XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                if (XS11TypeHelper.IsAtomicStrValueValidForSTUnion(simpleTypeDv.MemberTypes, content,
                                                                   validatedInfo, Constants.SCHEMA_VERSION_1_1)) {
                    fXmlSchemaValidator.SetIsAssertProcessingNeededForSTUnionElem(false);
                }
            }
        }

        // extraCheckForSTUnionAssertsElem
    }
}
