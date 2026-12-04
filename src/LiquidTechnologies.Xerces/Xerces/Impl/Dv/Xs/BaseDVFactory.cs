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
// (org/apache/xerces/impl/dv/xs/BaseDVFactory.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>the factory to create/return built-in schema DVs and create user-defined DVs</summary>
    public class BaseDVFactory : SchemaDVFactory
    {
        internal static readonly string URI_SCHEMAFORSCHEMA = "http://www.w3.org/2001/XMLSchema";

        // there are 27 types. 53 is the closest prime number to 27*2=54.
        internal static SymbolHash fBaseTypes = new SymbolHash(53);

        static BaseDVFactory()
        {
            CreateBuiltInTypes(fBaseTypes);
        }

        /// <summary>
        /// Get a built-in simple type of the given name
        /// REVISIT: its still not decided within the Schema WG how to define the
        ///          ur-types and if all simple types should be derived from a
        ///          complex type, so as of now we ignore the fact that anySimpleType
        ///          is derived from anyType, and pass 'null' as the base of
        ///          anySimpleType. It needs to be changed as per the decision taken.
        /// </summary>
        /// <param name="name">the name of the datatype</param>
        /// <returns>the datatype validator of the given name</returns>
        public override XSSimpleType GetBuiltInType(string name)
        {
            return (XSSimpleType)fBaseTypes.Get(name);
        }

        /// <summary>
        /// get all built-in simple types, which are stored in a hashtable keyed by
        /// the name
        /// </summary>
        /// <returns>a hashtable which contains all built-in simple types</returns>
        public override SymbolHash BuiltInTypes
        {
            get
            {
                return (SymbolHash)fBaseTypes.MakeClone();
            }
        }

        /// <summary>
        /// Create a new simple type which is derived by restriction from another
        /// simple type.
        /// </summary>
        /// <param name="name">name of the new type, could be null</param>
        /// <param name="targetNamespace">target namespace of the new type, could be null</param>
        /// <param name="finalSet">value of "final"</param>
        /// <param name="base">base type of the new type</param>
        /// <param name="annotations">set of annotations</param>
        /// <returns>the newly created simple type</returns>
        public override XSSimpleType CreateTypeRestriction(string name, string targetNamespace, short finalSet, XSSimpleType @base, XSObjectList annotations)
        {
            return new XSSimpleTypeDecl((XSSimpleTypeDecl)@base, name, targetNamespace, finalSet, false, annotations);
        }

        /// <summary>
        /// Create a new simple type which is derived by list from another simple
        /// type.
        /// </summary>
        /// <param name="name">name of the new type, could be null</param>
        /// <param name="targetNamespace">target namespace of the new type, could be null</param>
        /// <param name="finalSet">value of "final"</param>
        /// <param name="itemType">item type of the list type</param>
        /// <param name="annotations">set of annotations</param>
        /// <returns>the newly created simple type</returns>
        public override XSSimpleType CreateTypeList(string name, string targetNamespace, short finalSet, XSSimpleType itemType, XSObjectList annotations)
        {
            return new XSSimpleTypeDecl(name, targetNamespace, finalSet, (XSSimpleTypeDecl)itemType, false, annotations);
        }

        /// <summary>
        /// Create a new simple type which is derived by union from a list of other
        /// simple types.
        /// </summary>
        /// <param name="name">name of the new type, could be null</param>
        /// <param name="targetNamespace">target namespace of the new type, could be null</param>
        /// <param name="finalSet">value of "final"</param>
        /// <param name="memberTypes">member types of the union type</param>
        /// <param name="annotations">set of annotations</param>
        /// <returns>the newly created simple type</returns>
        public override XSSimpleType CreateTypeUnion(string name, string targetNamespace, short finalSet, XSSimpleType[] memberTypes, XSObjectList annotations)
        {
            int typeNum = memberTypes.Length;
            XSSimpleTypeDecl[] mtypes = new XSSimpleTypeDecl[typeNum];
            Array.Copy(memberTypes, 0, mtypes, 0, typeNum);

            return new XSSimpleTypeDecl(name, targetNamespace, finalSet, mtypes, annotations);
        }

        // create all built-in types
        internal static void CreateBuiltInTypes(SymbolHash types)
        {
            // base schema simple type names
            string ANYSIMPLETYPE     = "anySimpleType";
            string ANYURI            = "anyURI";
            string BASE64BINARY      = "base64Binary";
            string BOOLEAN           = "boolean";
            string BYTE              = "byte";
            string DATE              = "date";
            string DATETIME          = "dateTime";
            string DAY               = "gDay";
            string DECIMAL           = "decimal";
            string INT               = "int";
            string INTEGER           = "integer";
            string LONG              = "long";
            string NEGATIVEINTEGER   = "negativeInteger";
            string MONTH             = "gMonth";
            string MONTHDAY          = "gMonthDay";
            string NONNEGATIVEINTEGER= "nonNegativeInteger";
            string NONPOSITIVEINTEGER= "nonPositiveInteger";
            string POSITIVEINTEGER   = "positiveInteger";
            string SHORT             = "short";
            string STRING            = "string";
            string TIME              = "time";
            string UNSIGNEDBYTE      = "unsignedByte";
            string UNSIGNEDINT       = "unsignedInt";
            string UNSIGNEDLONG      = "unsignedLong";
            string UNSIGNEDSHORT     = "unsignedShort";
            string YEAR              = "gYear";
            string YEARMONTH         = "gYearMonth";

            XSFacets facets = new XSFacets();

            XSSimpleTypeDecl anySimpleType = XSSimpleTypeDecl.fAnySimpleType;
            types.Put(ANYSIMPLETYPE, anySimpleType);
            XSSimpleTypeDecl stringDV = new XSSimpleTypeDecl(anySimpleType, STRING, XSSimpleTypeDecl.DV_STRING, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.STRING_DT);
            types.Put(STRING, stringDV);
            types.Put(BOOLEAN, new XSSimpleTypeDecl(anySimpleType, BOOLEAN, XSSimpleTypeDecl.DV_BOOLEAN, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, true, false, true, XSConstants.BOOLEAN_DT));
            XSSimpleTypeDecl decimalDV = new XSSimpleTypeDecl(anySimpleType, DECIMAL, XSSimpleTypeDecl.DV_DECIMAL, XSSimpleTypeDefinitionConstants.ORDERED_TOTAL, false, false, true, true, XSConstants.DECIMAL_DT);
            types.Put(DECIMAL, decimalDV);

            types.Put(ANYURI, new XSSimpleTypeDecl(anySimpleType, ANYURI, XSSimpleTypeDecl.DV_ANYURI, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.ANYURI_DT));
            types.Put(BASE64BINARY, new XSSimpleTypeDecl(anySimpleType, BASE64BINARY, XSSimpleTypeDecl.DV_BASE64BINARY, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.BASE64BINARY_DT));
            types.Put(DATETIME, new XSSimpleTypeDecl(anySimpleType, DATETIME, XSSimpleTypeDecl.DV_DATETIME, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.DATETIME_DT));
            types.Put(TIME, new XSSimpleTypeDecl(anySimpleType, TIME, XSSimpleTypeDecl.DV_TIME, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.TIME_DT));
            types.Put(DATE, new XSSimpleTypeDecl(anySimpleType, DATE, XSSimpleTypeDecl.DV_DATE, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.DATE_DT));
            types.Put(YEARMONTH, new XSSimpleTypeDecl(anySimpleType, YEARMONTH, XSSimpleTypeDecl.DV_GYEARMONTH, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GYEARMONTH_DT));
            types.Put(YEAR, new XSSimpleTypeDecl(anySimpleType, YEAR, XSSimpleTypeDecl.DV_GYEAR, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GYEAR_DT));
            types.Put(MONTHDAY, new XSSimpleTypeDecl(anySimpleType, MONTHDAY, XSSimpleTypeDecl.DV_GMONTHDAY, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GMONTHDAY_DT));
            types.Put(DAY, new XSSimpleTypeDecl(anySimpleType, DAY, XSSimpleTypeDecl.DV_GDAY, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GDAY_DT));
            types.Put(MONTH, new XSSimpleTypeDecl(anySimpleType, MONTH, XSSimpleTypeDecl.DV_GMONTH, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GMONTH_DT));

            XSSimpleTypeDecl integerDV = new XSSimpleTypeDecl(decimalDV, INTEGER, XSSimpleTypeDecl.DV_INTEGER, XSSimpleTypeDefinitionConstants.ORDERED_TOTAL, false, false, true, true, XSConstants.INTEGER_DT);
            types.Put(INTEGER, integerDV);

            facets.maxInclusive = "0";
            XSSimpleTypeDecl nonPositiveDV = new XSSimpleTypeDecl(integerDV, NONPOSITIVEINTEGER, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NONPOSITIVEINTEGER_DT);
            nonPositiveDV.ApplyFacets1(facets , XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0);
            types.Put(NONPOSITIVEINTEGER, nonPositiveDV);

            facets.maxInclusive = "-1";
            XSSimpleTypeDecl negativeDV = new XSSimpleTypeDecl(nonPositiveDV, NEGATIVEINTEGER, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NEGATIVEINTEGER_DT);
            negativeDV.ApplyFacets1(facets , XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0);
            types.Put(NEGATIVEINTEGER, negativeDV);

            facets.maxInclusive = "9223372036854775807";
            facets.minInclusive = "-9223372036854775808";
            XSSimpleTypeDecl longDV = new XSSimpleTypeDecl(integerDV, LONG, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.LONG_DT);
            longDV.ApplyFacets1(facets , (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            types.Put(LONG, longDV);


            facets.maxInclusive = "2147483647";
            facets.minInclusive =  "-2147483648";
            XSSimpleTypeDecl intDV = new XSSimpleTypeDecl(longDV, INT, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.INT_DT);
            intDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            types.Put(INT, intDV);

            facets.maxInclusive = "32767";
            facets.minInclusive = "-32768";
            XSSimpleTypeDecl shortDV = new XSSimpleTypeDecl(intDV, SHORT , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.SHORT_DT);
            shortDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            types.Put(SHORT, shortDV);

            facets.maxInclusive = "127";
            facets.minInclusive = "-128";
            XSSimpleTypeDecl byteDV = new XSSimpleTypeDecl(shortDV, BYTE , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.BYTE_DT);
            byteDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            types.Put(BYTE, byteDV);

            facets.minInclusive =  "0" ;
            XSSimpleTypeDecl nonNegativeDV = new XSSimpleTypeDecl(integerDV, NONNEGATIVEINTEGER , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NONNEGATIVEINTEGER_DT);
            nonNegativeDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE, (short)0 );
            types.Put(NONNEGATIVEINTEGER, nonNegativeDV);

            facets.maxInclusive = "18446744073709551615" ;
            XSSimpleTypeDecl unsignedLongDV = new XSSimpleTypeDecl(nonNegativeDV, UNSIGNEDLONG , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDLONG_DT);
            unsignedLongDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            types.Put(UNSIGNEDLONG, unsignedLongDV);

            facets.maxInclusive = "4294967295" ;
            XSSimpleTypeDecl unsignedIntDV = new XSSimpleTypeDecl(unsignedLongDV, UNSIGNEDINT , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDINT_DT);
            unsignedIntDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            types.Put(UNSIGNEDINT, unsignedIntDV);

            facets.maxInclusive = "65535" ;
            XSSimpleTypeDecl unsignedShortDV = new XSSimpleTypeDecl(unsignedIntDV, UNSIGNEDSHORT , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDSHORT_DT);
            unsignedShortDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            types.Put(UNSIGNEDSHORT, unsignedShortDV);

            facets.maxInclusive = "255" ;
            XSSimpleTypeDecl unsignedByteDV = new XSSimpleTypeDecl(unsignedShortDV, UNSIGNEDBYTE , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDBYTE_DT);
            unsignedByteDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            types.Put(UNSIGNEDBYTE, unsignedByteDV);

            facets.minInclusive = "1" ;
            XSSimpleTypeDecl positiveIntegerDV = new XSSimpleTypeDecl(nonNegativeDV, POSITIVEINTEGER , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.POSITIVEINTEGER_DT);
            positiveIntegerDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE, (short)0 );
            types.Put(POSITIVEINTEGER, positiveIntegerDV);
        }

        //createBuiltInTypes(SymbolHash)
    }
}
