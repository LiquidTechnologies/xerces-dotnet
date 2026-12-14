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
// (org/apache/xerces/impl/xs/assertion/XSAssertionXPath2Value.java, commit 12a1d295).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Assertion
{
    /// <summary>An interface defining methods to work with XPath 2.0 dynamic context variable "$value" that is needed for assertions evaluation.</summary>
    public interface XSAssertionXPath2Value
    {
        /*
        * Determine "string value" of XPath 2.0 context variable $value.
        */
        string GetStringValueOf_value(Element rootNodeOfAssertTree, ElementPSVI pElemPSVI);

        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context. This method may
        * delegate to other methods of this interface for doing its responsibilities.
        */
        void SetXDMTypedValueOf_value(Element rootNodeOfAssertTree, string value, XSSimpleTypeDefinition listOrUnionType, XSTypeDefinition attrType, bool isTypeDerivedFromList, DynamicContext xpath2DynamicContext);

        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context, when the value is for simpleType variety atomic.
        */
        void SetXDMTypedValueOf_valueForSTVarietyAtomic(string value, short xsdTypecode, DynamicContext xpath2DynamicContext);

        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context, when the value is for simpleType variety list.
        */
        void SetXDMTypedValueOf_valueForSTVarietyList(Element rootNodeOfAssertTree, string listStrValue, XSSimpleTypeDefinition itemType, bool isTypeDerivedFromList, DynamicContext xpath2DynamicContext);

        /*
        * Given a string value, this method sets an XPath 2.0 typed value for variable "$value" in XPath dynamic context, when the value is for simpleType variety union.
        */
        void SetXDMTypedValueOf_valueForSTVarietyUnion(string value, XSObjectList memberTypes, DynamicContext xpath2DynamicContext);
    }
}
