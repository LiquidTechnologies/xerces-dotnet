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
// (org/apache/xerces/impl/xs/util/XS11TypeHelper.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Alternative;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Class defining utility/helper methods to support XML Schema 1.1 implementation.</summary>
    public class XS11TypeHelper
    {
        /*
        * Class constructor.
        */
        private XS11TypeHelper()
        {
            // a private constructor, to prohibit instantiating this class from an outside class/application.
            // this is a good practice, since all methods of this class are "static".
        }

        /*
        * Checks if the two schema type components are identical.
        */
        public static bool IsSchemaTypesIdentical(XSTypeDefinition typeDefn1, XSTypeDefinition typeDefn2)
        {
            bool typesIdentical = false;

            string type1Name = typeDefn1.Name;
            string type2Name = typeDefn2.Name;

            if (("anyType".Equals(type1Name, StringComparison.Ordinal) && "anyType".Equals(type2Name, StringComparison.Ordinal)) ||
                ("anySimpleType".Equals(type1Name, StringComparison.Ordinal) && "anySimpleType".Equals(type2Name, StringComparison.Ordinal))) {
                   typesIdentical = true;
            }

            if (!typesIdentical && IsURIEqual(typeDefn1.Namespace, typeDefn2.Namespace)) {
                // if targetNamespace of types are same, then check for  equality of type names and of the base type
                if ((type1Name == null && type2Name == null) ||
                        (type1Name != null && type1Name.Equals(type2Name, StringComparison.Ordinal)) && (IsSchemaTypesIdentical(typeDefn1.BaseType, typeDefn2.BaseType))) {
                    typesIdentical = true;
                }
            }

            return typesIdentical;
        }

        // isSchemaTypesIdentical
        
        
        /*
        * Check if two URI values are equal.
        */
        public static bool IsURIEqual(string uri1, string uri2)
        {
            return (uri1 == uri2 || (uri1 != null && uri1.Equals(uri2, StringComparison.Ordinal)));
        }

        // isURIEqual
        
        
        /*
        * Determine if a string value is valid with respect to any of the simpleType -> union's member types which
        * are in XML Schema namespace. If this method returns a boolean 'true', then the value is valid with respect
        * to entire union schema component.
        */
        public static bool IsAtomicStrValueValidForSTUnion(XSObjectList memberTypes, string content, ValidatedInfo validatedInfo, short schemaVersion)
        {

            bool isValueValid = false;

            // check the union member types in order to find validity of an atomic value. the validity of atomic value wrt
            // to the 1st available type in union's member type collection, is sufficient to achieve the objective of this method.
            for (int memTypeIdx = 0; memTypeIdx < memberTypes.Length; memTypeIdx++) {
                XSSimpleType simpleTypeDv = (XSSimpleType) memberTypes.Item(memTypeIdx);
                if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(simpleTypeDv.Namespace, StringComparison.Ordinal) &&
                                                             XS11TypeHelper.IsStrValueValidForASimpleType(content, simpleTypeDv, schemaVersion)) {
                    isValueValid = true;
                    validatedInfo.memberType = simpleTypeDv;
                    break;
                }
            }

            return isValueValid;
        }

        // isAtomicStrValueValidForSTUnion
        
        
        /*
        * Determine if a string value is valid with a given simpleType definition.
        * Using Xerces API 'XSSimpleType.validate' for this need.
        */
        public static bool IsStrValueValidForASimpleType(string value, XSSimpleType simplType, short schemaVersion)
        {

            bool isStrValueValid = true;

            try {
                // construct necessary context objects
                ValidatedInfo validatedInfo = new ValidatedInfo();
                ValidationState validationState = new ValidationState();
                validationState.TypeValidatorHelper = TypeValidatorHelper.GetInstance(schemaVersion);

                // attempt to validate the "string value" with a simpleType definition
                simplType.Validate(value, validationState, validatedInfo);
            }
            catch (InvalidDatatypeValueException){
                isStrValueValid = false;
            }

            return isStrValueValid;
        }

        // isStrValueValidForASimpleType
        
        
        /*
        * Validate a QName value (check lexical form for correctness, and whether the prefix is declared),
        * and report any possible errors.
        */
        public static void ValidateQNameValue(string qNameStr, NamespaceContext namespaceContext, XMLErrorReporter errorReporter)
        {

            string[] parsedQname = ParseQnameString(qNameStr);
            string prefix = parsedQname[0];
            string localpart = parsedQname[1];

            // both prefix (if any) and localpart of QName, must be valid NCName
            if ((prefix.Length > 0 && !XMLChar.IsValidNCName(prefix)) || !XMLChar.IsValidNCName(localpart)) {
                errorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN, "cvc-datatype-valid.1.2.1",
                                          new object[] {qNameStr, "QName"}, XMLErrorReporter.SEVERITY_ERROR);
            }

            // try to resolve QName prefix to a namespace URI, and report an error if resolution fails.
            string uri = namespaceContext.GetURI(prefix.Intern());
            if (prefix.Length > 0 && uri == null) {
                errorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN, "UndeclaredPrefix",
                                          new object[] {qNameStr, prefix}, XMLErrorReporter.SEVERITY_ERROR);
            }
        }

        // validateQNameValue
        
        
        /*
        * Parse a QName string value into prefix and local-name pairs.
        */
        private static string[] ParseQnameString(string qNameStr)
        {

            string[] parsedQName = new string[2];

            string prefix, localpart;
            int colonptr = qNameStr.IndexOf(':');
            if (colonptr > 0) {
                prefix = qNameStr.Substring(0, colonptr);
                localpart = qNameStr.Substring(colonptr + 1);
            } else {
                prefix = SchemaSymbols.EMPTY_STRING;
                localpart = qNameStr;
            }
            parsedQName[0] = prefix;
            parsedQName[1] = localpart;

            return parsedQName;
        }

        // parseQnameString
        
        
        /*
        * Get assertions list of a simpleType definition.
        */
        public static ArrayList GetAssertsFromSimpleType(XSSimpleTypeDefinition simplType)
        {

            ArrayList simpleTypeAsserts = new ArrayList();

            XSObjectListImpl facetList = (XSObjectListImpl) simplType.MultiValueFacets;
            for (int facetIdx = 0; facetIdx < facetList.Length; facetIdx++) {
                XSMultiValueFacet facet = (XSMultiValueFacet) facetList.Item(facetIdx);
                if (facet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_ASSERT) {
                    simpleTypeAsserts = facet.Asserts;
                }
            }

            return simpleTypeAsserts;
        }

        // getAssertsFromSimpleType
        
        
        /*
        * Check if a simple type has assertion facets.
        */
        public static bool SimpleTypeHasAsserts(XSSimpleTypeDefinition simpleType)
        {

            bool simpleTypehasAsserts = false;

            XSObjectList simpleTypeFacets = simpleType.MultiValueFacets;
            int simpleTypeFacetsLength = simpleTypeFacets.Length;
            for (int facetIdx = 0; facetIdx < simpleTypeFacetsLength; facetIdx++) {
                XSMultiValueFacet facet = (XSMultiValueFacet) simpleTypeFacets.Item(facetIdx);
                if (facet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_ASSERT && facet.Asserts.Count > 0) {
                    simpleTypehasAsserts = true;
                    break;
                }
            }

            return simpleTypehasAsserts;
        }

        // simpleTypeHasAsserts
        
        
        /*
        * Find if a list contains a specified schema type.
        */
        public static bool IsListContainsType(IList typeList, XSTypeDefinition targetType)
        {

            bool typeExists = false;
            for (Iterator iter = typeList.ToIterator(); iter.HasNext();) {
                if (XS11TypeHelper.IsSchemaTypesIdentical((XSTypeDefinition) iter.Next(), targetType)) {
                    typeExists = true;
                    break;
                }
            }
            return typeExists;
        }

        // isListContainsType
        
        
        /*
        * Find if a complexType is derived from a simpleType->list component.
        */
        public static bool IsComplexTypeDerivedFromSTList(XSComplexTypeDefinition complexTypeDef, short derivationMethod)
        {

            XSTypeDefinition baseType = complexTypeDef.BaseType;
            return complexTypeDef.DerivationMethod == derivationMethod && baseType is XSSimpleTypeDefinition &&
                   ((XSSimpleTypeDefinition)baseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST;
        }

        // isComplexTypeDerivedFromSTList
        
        
        /*
        * Get name of an XSD type definition as a string value (which will typically be the value of "name" attribute of a
        * type definition, or an internal name determined by the validator for anonymous types).
        */
        public static string GetSchemaTypeName(XSTypeDefinition typeDefn)
        {

            string typeNameStr = "";
            if (typeDefn is XSSimpleTypeDefinition) {
                typeNameStr = ((XSSimpleTypeDecl) typeDefn).TypeName;
            }
            else {
                typeNameStr = ((XSComplexTypeDecl) typeDefn).TypeName;
            }

            return typeNameStr;
        }

        // getSchemaTypeName
        
        
        /*
        * Check if a simpleType definition is one of special types (i.e xs:anyAtomicType or xs:anySimpleType).
        */
        public static bool IsSpecialSimpleType(XSSimpleType simpleType)
        {
            bool isSpecialSimpleType = false;
            string typeName = simpleType.Name;
            if (Constants.NS_XMLSCHEMA.Equals(simpleType.Namespace, StringComparison.Ordinal) && (SchemaSymbols.ATTVAL_ANYATOMICTYPE.Equals(typeName, StringComparison.Ordinal) ||
                                                                             SchemaSymbols.ATTVAL_ANYSIMPLETYPE.Equals(typeName, StringComparison.Ordinal))) {
                isSpecialSimpleType = true;
            }
            return isSpecialSimpleType;
        }

        // isSpecialSimpleType
        
        
        /*
        * Construct an Eclipse XPath2 "result sequence" given a list of XDM items as input.
        */
        public static ResultSequence GetXPath2ResultSequence(IList xdmItems)
        {

            ResultSequence xpath2Seq = ResultSequenceFactory.Create_new();

            for (Iterator iter = xdmItems.ToIterator(); iter.HasNext(); ) {
                xpath2Seq.Add((AnyType) iter.Next());
            }

            return xpath2Seq;
        }

        // getXPath2ResultSequence
        
        
        /*
        * Check if two type tables can be compared, for the purpose of XSD CTA evaluation.
        */
        public static bool IsTypeTablesComparable(XSTypeAlternativeImpl[] typeTable1, XSTypeAlternativeImpl[] typeTable2)
        {
            bool typeTablesComparable = true;

            if (typeTable1 == null && typeTable2 == null) {
                typeTablesComparable = false;
            }

            return typeTablesComparable;
        }

        // isTypeTablesComparable
    }
}
