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
// (org/apache/xerces/impl/dv/xs/BaseSchemaDVFactory.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>the base factory to create/return built-in schema DVs and create user-defined DVs</summary>
    public abstract class BaseSchemaDVFactory : SchemaDVFactory
    {
        internal static readonly string URI_SCHEMAFORSCHEMA = "http://www.w3.org/2001/XMLSchema";

        protected internal XSDeclarationPool fDeclPool = null;

        // create common built-in types
        protected internal static void CreateBuiltInTypes(SymbolHash builtInTypes, XSSimpleTypeDecl baseAtomicType)
        {
            // all schema simple type names
            string ANYSIMPLETYPE     = "anySimpleType";
            string ANYURI            = "anyURI";
            string BASE64BINARY      = "base64Binary";
            string BOOLEAN           = "boolean";
            string BYTE              = "byte";
            string DATE              = "date";
            string DATETIME          = "dateTime";
            string DAY               = "gDay";
            string DECIMAL           = "decimal";
            string DOUBLE            = "double";
            string DURATION          = "duration";
            string ENTITY            = "ENTITY";
            #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
            string ENTITIES          = "ENTITIES";
            #pragma warning restore CS0219
            string FLOAT             = "float";
            string HEXBINARY         = "hexBinary";
            string ID                = "ID";
            string IDREF             = "IDREF";
            #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
            string IDREFS            = "IDREFS";
            #pragma warning restore CS0219
            string INT               = "int";
            string INTEGER           = "integer";
            string LONG              = "long";
            string NAME              = "Name";
            string NEGATIVEINTEGER   = "negativeInteger";
            string MONTH             = "gMonth";
            string MONTHDAY          = "gMonthDay";
            string NCNAME            = "NCName";
            string NMTOKEN           = "NMTOKEN";
            #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
            string NMTOKENS          = "NMTOKENS";
            #pragma warning restore CS0219
            string LANGUAGE          = "language";
            string NONNEGATIVEINTEGER= "nonNegativeInteger";
            string NONPOSITIVEINTEGER= "nonPositiveInteger";
            string NORMALIZEDSTRING  = "normalizedString";
            string NOTATION          = "NOTATION";
            string POSITIVEINTEGER   = "positiveInteger";
            string QNAME             = "QName";
            string SHORT             = "short";
            string STRING            = "string";
            string TIME              = "time";
            string TOKEN             = "token";
            string UNSIGNEDBYTE      = "unsignedByte";
            string UNSIGNEDINT       = "unsignedInt";
            string UNSIGNEDLONG      = "unsignedLong";
            string UNSIGNEDSHORT     = "unsignedShort";
            string YEAR              = "gYear";
            string YEARMONTH         = "gYearMonth";

            XSFacets facets = new XSFacets();

            builtInTypes.Put(ANYSIMPLETYPE, XSSimpleTypeDecl.fAnySimpleType);

            XSSimpleTypeDecl stringDV = new XSSimpleTypeDecl(baseAtomicType, STRING, XSSimpleTypeDecl.DV_STRING, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false , true, XSConstants.STRING_DT);
            builtInTypes.Put(STRING, stringDV);
            builtInTypes.Put(BOOLEAN, new XSSimpleTypeDecl(baseAtomicType, BOOLEAN, XSSimpleTypeDecl.DV_BOOLEAN, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, true, false, true, XSConstants.BOOLEAN_DT));
            XSSimpleTypeDecl decimalDV = new XSSimpleTypeDecl(baseAtomicType, DECIMAL, XSSimpleTypeDecl.DV_DECIMAL, XSSimpleTypeDefinitionConstants.ORDERED_TOTAL, false, false, true, true, XSConstants.DECIMAL_DT);
            builtInTypes.Put(DECIMAL, decimalDV);

            builtInTypes.Put(ANYURI, new XSSimpleTypeDecl(baseAtomicType, ANYURI, XSSimpleTypeDecl.DV_ANYURI, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.ANYURI_DT));
            builtInTypes.Put(BASE64BINARY, new XSSimpleTypeDecl(baseAtomicType, BASE64BINARY, XSSimpleTypeDecl.DV_BASE64BINARY, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.BASE64BINARY_DT));

            XSSimpleTypeDecl durationDV = new XSSimpleTypeDecl(baseAtomicType, DURATION, XSSimpleTypeDecl.DV_DURATION, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.DURATION_DT);
            builtInTypes.Put(DURATION, durationDV);

            builtInTypes.Put(DATETIME, new XSSimpleTypeDecl(baseAtomicType, DATETIME, XSSimpleTypeDecl.DV_DATETIME, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.DATETIME_DT));
            builtInTypes.Put(TIME, new XSSimpleTypeDecl(baseAtomicType, TIME, XSSimpleTypeDecl.DV_TIME, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.TIME_DT));
            builtInTypes.Put(DATE, new XSSimpleTypeDecl(baseAtomicType, DATE, XSSimpleTypeDecl.DV_DATE, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.DATE_DT));
            builtInTypes.Put(YEARMONTH, new XSSimpleTypeDecl(baseAtomicType, YEARMONTH, XSSimpleTypeDecl.DV_GYEARMONTH, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GYEARMONTH_DT));
            builtInTypes.Put(YEAR, new XSSimpleTypeDecl(baseAtomicType, YEAR, XSSimpleTypeDecl.DV_GYEAR, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GYEAR_DT));
            builtInTypes.Put(MONTHDAY, new XSSimpleTypeDecl(baseAtomicType, MONTHDAY, XSSimpleTypeDecl.DV_GMONTHDAY, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GMONTHDAY_DT));
            builtInTypes.Put(DAY, new XSSimpleTypeDecl(baseAtomicType, DAY, XSSimpleTypeDecl.DV_GDAY, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GDAY_DT));
            builtInTypes.Put(MONTH, new XSSimpleTypeDecl(baseAtomicType, MONTH, XSSimpleTypeDecl.DV_GMONTH, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.GMONTH_DT));

            XSSimpleTypeDecl integerDV = new XSSimpleTypeDecl(decimalDV, INTEGER, XSSimpleTypeDecl.DV_INTEGER, XSSimpleTypeDefinitionConstants.ORDERED_TOTAL, false, false, true, true, XSConstants.INTEGER_DT);
            builtInTypes.Put(INTEGER, integerDV);

            facets.maxInclusive = "0";
            XSSimpleTypeDecl nonPositiveDV = new XSSimpleTypeDecl(integerDV, NONPOSITIVEINTEGER, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NONPOSITIVEINTEGER_DT);
            nonPositiveDV.ApplyFacets1(facets , XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0);
            builtInTypes.Put(NONPOSITIVEINTEGER, nonPositiveDV);

            facets.maxInclusive = "-1";
            XSSimpleTypeDecl negativeDV = new XSSimpleTypeDecl(nonPositiveDV, NEGATIVEINTEGER, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NEGATIVEINTEGER_DT);
            negativeDV.ApplyFacets1(facets , XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0);
            builtInTypes.Put(NEGATIVEINTEGER, negativeDV);

            facets.maxInclusive = "9223372036854775807";
            facets.minInclusive = "-9223372036854775808";
            XSSimpleTypeDecl longDV = new XSSimpleTypeDecl(integerDV, LONG, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.LONG_DT);
            longDV.ApplyFacets1(facets , (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            builtInTypes.Put(LONG, longDV);

            facets.maxInclusive = "2147483647";
            facets.minInclusive =  "-2147483648";
            XSSimpleTypeDecl intDV = new XSSimpleTypeDecl(longDV, INT, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.INT_DT);
            intDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            builtInTypes.Put(INT, intDV);

            facets.maxInclusive = "32767";
            facets.minInclusive = "-32768";
            XSSimpleTypeDecl shortDV = new XSSimpleTypeDecl(intDV, SHORT , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.SHORT_DT);
            shortDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            builtInTypes.Put(SHORT, shortDV);

            facets.maxInclusive = "127";
            facets.minInclusive = "-128";
            XSSimpleTypeDecl byteDV = new XSSimpleTypeDecl(shortDV, BYTE , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.BYTE_DT);
            byteDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE), (short)0 );
            builtInTypes.Put(BYTE, byteDV);

            facets.minInclusive =  "0" ;
            XSSimpleTypeDecl nonNegativeDV = new XSSimpleTypeDecl(integerDV, NONNEGATIVEINTEGER , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NONNEGATIVEINTEGER_DT);
            nonNegativeDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE, (short)0 );
            builtInTypes.Put(NONNEGATIVEINTEGER, nonNegativeDV);

            facets.maxInclusive = "18446744073709551615" ;
            XSSimpleTypeDecl unsignedLongDV = new XSSimpleTypeDecl(nonNegativeDV, UNSIGNEDLONG , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDLONG_DT);
            unsignedLongDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            builtInTypes.Put(UNSIGNEDLONG, unsignedLongDV);

            facets.maxInclusive = "4294967295" ;
            XSSimpleTypeDecl unsignedIntDV = new XSSimpleTypeDecl(unsignedLongDV, UNSIGNEDINT , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDINT_DT);
            unsignedIntDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            builtInTypes.Put(UNSIGNEDINT, unsignedIntDV);

            facets.maxInclusive = "65535" ;
            XSSimpleTypeDecl unsignedShortDV = new XSSimpleTypeDecl(unsignedIntDV, UNSIGNEDSHORT , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDSHORT_DT);
            unsignedShortDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            builtInTypes.Put(UNSIGNEDSHORT, unsignedShortDV);

            facets.maxInclusive = "255" ;
            XSSimpleTypeDecl unsignedByteDV = new XSSimpleTypeDecl(unsignedShortDV, UNSIGNEDBYTE , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.UNSIGNEDBYTE_DT);
            unsignedByteDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE, (short)0 );
            builtInTypes.Put(UNSIGNEDBYTE, unsignedByteDV);

            facets.minInclusive = "1" ;
            XSSimpleTypeDecl positiveIntegerDV = new XSSimpleTypeDecl(nonNegativeDV, POSITIVEINTEGER , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.POSITIVEINTEGER_DT);
            positiveIntegerDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE, (short)0 );
            builtInTypes.Put(POSITIVEINTEGER, positiveIntegerDV);

            builtInTypes.Put(FLOAT, new XSSimpleTypeDecl(baseAtomicType, FLOAT, XSSimpleTypeDecl.DV_FLOAT, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, true, true, true, true, XSConstants.FLOAT_DT));
            builtInTypes.Put(DOUBLE, new XSSimpleTypeDecl(baseAtomicType, DOUBLE, XSSimpleTypeDecl.DV_DOUBLE, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, true, true, true, true, XSConstants.DOUBLE_DT));
            builtInTypes.Put(HEXBINARY, new XSSimpleTypeDecl(baseAtomicType, HEXBINARY, XSSimpleTypeDecl.DV_HEXBINARY, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.HEXBINARY_DT));
            builtInTypes.Put(NOTATION, new XSSimpleTypeDecl(baseAtomicType, NOTATION, XSSimpleTypeDecl.DV_NOTATION, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.NOTATION_DT));

            facets.whiteSpace =  XSSimpleTypeConstants.WS_REPLACE;
            XSSimpleTypeDecl normalizedDV = new XSSimpleTypeDecl(stringDV, NORMALIZEDSTRING , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NORMALIZEDSTRING_DT);
            normalizedDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0 );
            builtInTypes.Put(NORMALIZEDSTRING, normalizedDV);

            facets.whiteSpace = XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl tokenDV = new XSSimpleTypeDecl(normalizedDV, TOKEN , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.TOKEN_DT);
            tokenDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0 );
            builtInTypes.Put(TOKEN, tokenDV);

            facets.whiteSpace = XSSimpleTypeConstants.WS_COLLAPSE;
            facets.pattern  = "([a-zA-Z]{1,8})(-[a-zA-Z0-9]{1,8})*";
            XSSimpleTypeDecl languageDV = new XSSimpleTypeDecl(tokenDV, LANGUAGE , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.LANGUAGE_DT);
            languageDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_WHITESPACE | XSSimpleTypeDefinitionConstants.FACET_PATTERN) ,(short)0);
            builtInTypes.Put(LANGUAGE, languageDV);

            facets.whiteSpace =  XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl nameDV = new XSSimpleTypeDecl(tokenDV, NAME , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NAME_DT);
            nameDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0, XSSimpleTypeDecl.SPECIAL_PATTERN_NAME);
            builtInTypes.Put(NAME, nameDV);

            facets.whiteSpace = XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl ncnameDV = new XSSimpleTypeDecl(nameDV, NCNAME , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NCNAME_DT) ;
            ncnameDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0, XSSimpleTypeDecl.SPECIAL_PATTERN_NCNAME);
            builtInTypes.Put(NCNAME, ncnameDV);

            builtInTypes.Put(QNAME, new XSSimpleTypeDecl(baseAtomicType, QNAME, XSSimpleTypeDecl.DV_QNAME, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.QNAME_DT));

            builtInTypes.Put(ID, new XSSimpleTypeDecl(ncnameDV,  ID, XSSimpleTypeDecl.DV_ID, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false , true, XSConstants.ID_DT));
            XSSimpleTypeDecl idrefDV = new XSSimpleTypeDecl(ncnameDV,  IDREF , XSSimpleTypeDecl.DV_IDREF, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.IDREF_DT);
            builtInTypes.Put(IDREF, idrefDV);

            /*facets.minLength = 1;
            XSSimpleTypeDecl tempDV = new XSSimpleTypeDecl(null, URI_SCHEMAFORSCHEMA, (short)0, idrefDV, true, null);
            XSSimpleTypeDecl idrefsDV = new XSSimpleTypeDecl(tempDV, IDREFS, URI_SCHEMAFORSCHEMA, (short)0, false, null);
            idrefsDV.applyFacets1(facets, XSSimpleType.FACET_MINLENGTH, (short)0);
            builtInTypes.put(IDREFS, idrefsDV);*/

            XSSimpleTypeDecl entityDV = new XSSimpleTypeDecl(ncnameDV, ENTITY , XSSimpleTypeDecl.DV_ENTITY, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.ENTITY_DT);
            builtInTypes.Put(ENTITY, entityDV);

            /*facets.minLength = 1;
            tempDV = new XSSimpleTypeDecl(null, URI_SCHEMAFORSCHEMA, (short)0, entityDV, true, null);
            XSSimpleTypeDecl entitiesDV = new XSSimpleTypeDecl(tempDV, ENTITIES, URI_SCHEMAFORSCHEMA, (short)0, false, null);
            entitiesDV.applyFacets1(facets, XSSimpleType.FACET_MINLENGTH, (short)0);
            builtInTypes.put(ENTITIES, entitiesDV);*/

            facets.whiteSpace  = XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl nmtokenDV = new XSSimpleTypeDecl(tokenDV, NMTOKEN, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NMTOKEN_DT);
            nmtokenDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0, XSSimpleTypeDecl.SPECIAL_PATTERN_NMTOKEN);
            builtInTypes.Put(NMTOKEN, nmtokenDV);

            /*facets.minLength = 1;
            tempDV = new XSSimpleTypeDecl(null, URI_SCHEMAFORSCHEMA, (short)0, nmtokenDV, true, null);
            XSSimpleTypeDecl nmtokensDV = new XSSimpleTypeDecl(tempDV, NMTOKENS, URI_SCHEMAFORSCHEMA, (short)0, false, null);
            nmtokensDV.applyFacets1(facets, XSSimpleType.FACET_MINLENGTH, (short)0);
            builtInTypes.put(NMTOKENS, nmtokensDV);*/
        }

        //createBuiltInTypes()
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

            if (fDeclPool != null) {
               XSSimpleTypeDecl st= fDeclPool.SimpleTypeDecl;
               return st.SetRestrictionValues((XSSimpleTypeDecl)@base, name, targetNamespace, finalSet, annotations);
            }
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
            if (fDeclPool != null) {
               XSSimpleTypeDecl st= fDeclPool.SimpleTypeDecl;
               return st.SetListValues(name, targetNamespace, finalSet, (XSSimpleTypeDecl)itemType, annotations);
            }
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

            if (fDeclPool != null) {
               XSSimpleTypeDecl st= fDeclPool.SimpleTypeDecl;
               return st.SetUnionValues(name, targetNamespace, finalSet, mtypes, annotations);
            }
            return new XSSimpleTypeDecl(name, targetNamespace, finalSet, mtypes, annotations);
        }

        public virtual void SetDeclPool(XSDeclarationPool declPool)
        {
            fDeclPool = declPool;
        }

        /// <summary>Implementation internal *</summary>
        public virtual XSSimpleTypeDecl NewXSSimpleTypeDecl()
        {
            return new XSSimpleTypeDecl();
        }
    }
}
