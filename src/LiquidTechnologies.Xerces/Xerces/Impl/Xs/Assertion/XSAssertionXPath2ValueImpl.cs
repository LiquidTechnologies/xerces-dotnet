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
// (org/apache/xerces/impl/xs/assertion/XSAssertionXPath2ValueImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;
using XSConstants = LiquidTechnologies.Xerces.Xs.XSConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Assertion
{
    /// <summary>
    /// This class defines methods to work with XPath 2.0 dynamic context
    /// variable "$value", that is needed for XSD assertions evaluation.
    /// </summary>
    public class XSAssertionXPath2ValueImpl : XSAssertionXPath2Value
    {
        // reference of root node of assert tree
        private Element fRootNodeOfAssertTree = null;

        /*
        * Determine "string value" of XPath 2.0 context variable $value.
        */
        public virtual string GetStringValueOf_value(Element rootNodeOfAssertTree, ElementPSVI pElemPSVI)
        {
            string strValueOf_value = "";

            XSTypeDefinition typeDef = pElemPSVI.TypeDefinition;
            if (typeDef is XSComplexTypeDefinition) {
                XSComplexTypeDefinition complexTypeDef = (XSComplexTypeDefinition)typeDef;
                if (!(complexTypeDef.ContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE)) {
                    strValueOf_value = null;
                }
            }

            if (strValueOf_value != null) {
                fRootNodeOfAssertTree = rootNodeOfAssertTree;
                NodeList childNodeList = rootNodeOfAssertTree.ChildNodes;
                // there could be adjacent text nodes in the DOM tree. merge them to get the value.
                StringBuilder textValueContents = new StringBuilder();
                int childListLength = childNodeList.Length;
                int textChildCount = 0;
                // we're only interested in text and element nodes here. store count of them in this variable.
                int effectiveChildNodeCount = 0;
                for (int childNodeIndex = 0; childNodeIndex < childListLength; childNodeIndex++) {
                    Node node = childNodeList.Item(childNodeIndex);
                    short nodeType = node.NodeType;
                    if (nodeType == NodeConstants.TEXT_NODE) {
                        textChildCount++;
                        effectiveChildNodeCount++;
                        textValueContents.Append(node.NodeValue);
                    }
                    else if (nodeType == NodeConstants.ELEMENT_NODE) {
                        effectiveChildNodeCount++;
                    }
                }

                if (textChildCount == effectiveChildNodeCount) {
                    // the DOM tree we're working with just now has simple content. therefore we can find the desired string value.
                    if ((pElemPSVI.TypeDefinition).DerivedFrom(SchemaSymbols.URI_SCHEMAFORSCHEMA,
                                                                    SchemaSymbols.ATTVAL_STRING,
                                                                    XSConstants.DERIVATION_RESTRICTION)) {
                        // if element's schema type is derived by restriction from xs:string, white-space normalization is not needed for the
                        // string value for context variable $value.
                        strValueOf_value = textValueContents.ToString();
                    }
                    else {
                        // white-space normalization is needed for the string value of $value in case of derivation from non xs:string atomic types
                        strValueOf_value = XMLChar.Trim(textValueContents.ToString());
                    }
                }
            }

            return strValueOf_value;
        }

        // getStringValueOf$value
        
        
        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context.
        * This method delegates to other methods of interface XSAssertionXPath2Value to carry some of it's tasks.
        */
        public virtual void SetXDMTypedValueOf_value(Element rootNodeOfAssertTree, string value, XSSimpleTypeDefinition listOrUnionType, XSTypeDefinition attrType, bool isTypeDerivedFromList, DynamicContext xpath2DynamicContext)
        {

            // xsd type short code initializer
            short xsdTypecode = -100;

            if (listOrUnionType != null) {
                if (isTypeDerivedFromList || listOrUnionType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                    // $value is a sequence of atomic values (with type annotation xs:anyAtomicType*).
                    // tokenize the list value by a sequence of white spaces.
                    StringTokenizer listStrTokens = new StringTokenizer(value, " \n\t\r");
                    IList xdmItemList = new ArrayList();
                    while (listStrTokens.HasMoreTokens()) {
                        string itemValue = listStrTokens.NextToken();
                        if (listOrUnionType.ItemType != null) {
                           xdmItemList.Add(SchemaTypeValueFactory.NewSchemaTypeValue((listOrUnionType.ItemType).BuiltInKind, itemValue));
                        }
                        else {
                           xdmItemList.Add(SchemaTypeValueFactory.NewSchemaTypeValue(listOrUnionType.BuiltInKind, itemValue));
                        }
                    }
                    xpath2DynamicContext.Set_variable(new LiquidTechnologies.XPath2.Processor.Internal.Types.QName("value"),
                                                      XS11TypeHelper.GetXPath2ResultSequence(xdmItemList));
                }
                else {
                   xsdTypecode = GetXercesXSDTypeCodeFor_value(listOrUnionType);
                   SetXDMTypedValueOf_valueForSTVarietyAtomic(value, xsdTypecode, xpath2DynamicContext);
                }
            }
            else {
               if (attrType != null) {
                  // is value of an attribute
                  xsdTypecode = GetXercesXSDTypeCodeFor_value(attrType);
                  SetXDMTypedValueOf_valueForSTVarietyAtomic(value, xsdTypecode, xpath2DynamicContext);
               }
               else {
                  // is "simple type" value of an element
                  XSTypeDefinition typeDef = ((PSVIElementNSImpl) rootNodeOfAssertTree).TypeDefinition;
                  if (typeDef is XSComplexTypeDefinition && ((XSComplexTypeDefinition) typeDef).SimpleType != null) {
                      SetXDMValueOf_valueForCTWithSimpleContent(value, (XSComplexTypeDefinition) typeDef, xpath2DynamicContext);
                  }
                  else if (typeDef is XSComplexTypeDefinition && ((XSComplexTypeDefinition) typeDef).SimpleType == null) {
                      // set xpath context variable $value to an empty sequence
                      xpath2DynamicContext.Set_variable(new LiquidTechnologies.XPath2.Processor.Internal.Types.QName("value"),
                                                        XS11TypeHelper.GetXPath2ResultSequence(new ArrayList()));
                  }
                  else {
                      xsdTypecode = GetXercesXSDTypeCodeFor_value(typeDef);
                      SetXDMTypedValueOf_valueForSTVarietyAtomic(value, xsdTypecode, xpath2DynamicContext);
                  }
               }
            }
        }

        // setXDMTypedValueOf$value
        
        
        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context,
        * when the value is for simpleType variety atomic.
        */
        public virtual void SetXDMTypedValueOf_valueForSTVarietyAtomic(string value, short xsdTypecode, DynamicContext xpath2DynamicContext)
        {
            AnyType eclipsePathType = SchemaTypeValueFactory.NewSchemaTypeValue(xsdTypecode, value);
            xpath2DynamicContext.Set_variable(new LiquidTechnologies.XPath2.Processor.Internal.Types.QName("value"),
                                              (AnyAtomicType) eclipsePathType);
        }

        // setXDMTypedValueOf$valueForSTVarietyAtomic
        
        
        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context,
        * when the value is for simpleType variety list.
        */
        public virtual void SetXDMTypedValueOf_valueForSTVarietyList(Element rootNodeOfAssertTree, string listStrValue, XSSimpleTypeDefinition itemType, bool isTypeDerivedFromList, DynamicContext xpath2DynamicContext)
        {

            if (itemType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                // itemType of xs:list has variety 'union'
                IList xdmItemList = new ArrayList();
                XSObjectList memberTypes = itemType.MemberTypes;
                // tokenize the list value by a sequence of white spaces
                StringTokenizer values = new StringTokenizer(listStrValue, " \n\t\r");
                while (values.HasMoreTokens()) {
                    string itemValue = values.NextToken();
                    XSSimpleTypeDefinition listItemTypeForUnion = GetActualXDMItemTypeForSTVarietyUnion(memberTypes, itemValue);
                    xdmItemList.Add(SchemaTypeValueFactory.NewSchemaTypeValue(listItemTypeForUnion.BuiltInKind, itemValue));
                }
                xpath2DynamicContext.Set_variable(new LiquidTechnologies.XPath2.Processor.Internal.Types.QName("value"),
                                                  XS11TypeHelper.GetXPath2ResultSequence(xdmItemList));
            }
            else {
               SetXDMTypedValueOf_value(rootNodeOfAssertTree, listStrValue, itemType, null, isTypeDerivedFromList, xpath2DynamicContext);
            }
        }

        // setXDMTypedValueOf$valueForSTVarietyList
        
        
        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context,
        * when the value is for simpleType with variety union.
        */
        public virtual void SetXDMTypedValueOf_valueForSTVarietyUnion(string value, XSObjectList memberTypes, DynamicContext xpath2DynamicContext)
        {
            // check member types of union in order to find that which member type can successfully validate the string value
            // first, and set the type annotation of XPath2 context variable $value with this member type definition.
            for (int memTypeIdx = 0; memTypeIdx < memberTypes.Length; memTypeIdx++) {
                XSSimpleType simpleTypeDv = (XSSimpleType) memberTypes.Item(memTypeIdx);
                if (XS11TypeHelper.IsStrValueValidForASimpleType(value, simpleTypeDv, Constants.SCHEMA_VERSION_1_1)) {
                  if (simpleTypeDv.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                      SetXDMTypedValueOf_valueForSTVarietyList(fRootNodeOfAssertTree, value, simpleTypeDv,
                                                               ((XSSimpleTypeDefinition)simpleTypeDv.BaseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST,
                                                               xpath2DynamicContext);
                  }
                  else {
                      SetXDMTypedValueOf_valueForSTVarietyAtomic(value, GetXercesXSDTypeCodeFor_value(simpleTypeDv), xpath2DynamicContext);
                  }
                  break;
                }
            }
        }

        // setXDMTypedValueOf$valueForSTVarietyUnion
        
        
        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context,
        * if element has a complex type with simple content.
        */
        protected internal virtual void SetXDMValueOf_valueForCTWithSimpleContent(string value, XSComplexTypeDefinition typeDef, DynamicContext xpath2DynamicContext)
        {

            XSComplexTypeDefinition cmplxTypeDef = (XSComplexTypeDefinition)typeDef;
            XSSimpleTypeDefinition complexTypeSimplContentType = cmplxTypeDef.SimpleType;
            if (complexTypeSimplContentType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                // simple content type has variety xs:list
                XSSimpleTypeDefinition listItemType = complexTypeSimplContentType.ItemType;
                // $value is a sequence of atomic values (with type annotation xs:anyAtomicType*).
                // tokenize the list value by a sequence of white spaces.
                StringTokenizer values = new StringTokenizer(value, " \n\t\r");
                IList xdmItemList = new ArrayList();
                if (listItemType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                   // itemType of xs:list has variety 'union'
                   XSObjectList memberTypes = listItemType.MemberTypes;
                   while (values.HasMoreTokens()) {
                       string itemValue = values.NextToken();
                       XSSimpleTypeDefinition listItemTypeForUnion = GetActualXDMItemTypeForSTVarietyUnion(memberTypes, itemValue);
                       xdmItemList.Add(SchemaTypeValueFactory.NewSchemaTypeValue(listItemTypeForUnion.BuiltInKind, itemValue));
                   }
                }
                else {
                   // every list item has a same type (the itemType of xs:list)
                   while (values.HasMoreTokens()) {
                       string itemValue = values.NextToken();
                       xdmItemList.Add(SchemaTypeValueFactory.NewSchemaTypeValue(listItemType.BuiltInKind, itemValue));
                   }
                }

                // assign an XPath2 sequence to xpath context variable $value
                xpath2DynamicContext.Set_variable(new LiquidTechnologies.XPath2.Processor.Internal.Types.QName("value"),
                                                  XS11TypeHelper.GetXPath2ResultSequence(xdmItemList));
            }
            else if (complexTypeSimplContentType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                // simple content type has variety xs:union
                XSSimpleTypeDefinition simpleContentTypeForUnion = GetActualXDMItemTypeForSTVarietyUnion(complexTypeSimplContentType.MemberTypes, value);
                if (simpleContentTypeForUnion.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                    SetXDMTypedValueOf_valueForSTVarietyList(fRootNodeOfAssertTree, value, simpleContentTypeForUnion,
                                                             ((XSSimpleTypeDefinition)simpleContentTypeForUnion.BaseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST,
                                                             xpath2DynamicContext);
                }
                else {
                    SetXDMTypedValueOf_valueForSTVarietyAtomic(value, GetXercesXSDTypeCodeFor_value(simpleContentTypeForUnion), xpath2DynamicContext);
                }
            }
            else {
                // simple content type has variety atomic
                SetXDMTypedValueOf_valueForSTVarietyAtomic(value, GetXercesXSDTypeCodeFor_value(cmplxTypeDef.SimpleType), xpath2DynamicContext);
            }
        }

        // setXDMValueOf$valueForCTWithSimpleContent
        
        
        /*
        * Find the built-in Xerces schema 'type code' for XPath2 variable $value. This function
        * recursively searches the XML schema type hierarchy navigating up the base types, to
        * find the needed built-in type.
        */
        public virtual short GetXercesXSDTypeCodeFor_value(XSTypeDefinition elementType)
        {

            if (Constants.NS_XMLSCHEMA.Equals(elementType.Namespace, StringComparison.Ordinal)) {
                short typeCode = -100;  // xsd type short code initializer

                bool isxsd11Type = false;

                // the following 'if else' clauses are written to process few special cases,
                // handling few of schema types within Eclipse XPath engine
                string elementTypeName = elementType.Name;
                if ("dayTimeDuration".Equals(elementTypeName, StringComparison.Ordinal)) {
                    typeCode = XPath20TypeHelper.DAYTIMEDURATION_DT;
                    isxsd11Type = true;
                }
                else if ("yearMonthDuration".Equals(elementTypeName, StringComparison.Ordinal)) {
                    typeCode = XPath20TypeHelper.YEARMONTHDURATION_DT;
                    isxsd11Type = true;
                }

                return (isxsd11Type) ? typeCode : ((XSSimpleTypeDefinition) elementType).BuiltInKind;
            }
            else {
                return GetXercesXSDTypeCodeFor_value(elementType.BaseType);
            }
        }

        // getXercesXSDTypeCodeFor$value
        
        
        /*
        * Find the actual schema type of XDM item instance, if source schema type is simpleType with variety union.
        */
        private XSSimpleTypeDefinition GetActualXDMItemTypeForSTVarietyUnion(XSObjectList memberTypes, string xdmItemStrValue)
        {

            XSSimpleTypeDefinition xdmItemType = null;

            // iterate the member types of union in order, to find that which schema type can successfully
            // validate an atomic value first
            int memberTypesLength = memberTypes.Length;
            for (int memTypeIdx = 0; memTypeIdx < memberTypesLength; memTypeIdx++) {
               XSSimpleType memSimpleType = (XSSimpleType) memberTypes.Item(memTypeIdx);
               if (XS11TypeHelper.IsStrValueValidForASimpleType(xdmItemStrValue, memSimpleType, Constants.SCHEMA_VERSION_1_1)) {
                  // no more memberTypes need to be checked
                  xdmItemType = memSimpleType;
                  break;
               }
            }

            return xdmItemType;
        }

        // getActualXDMItemTypeForSTVarietyUnion
    }
}
