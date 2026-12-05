/*******************************************************************************
 * Copyright (c) 2010 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - initial API and implementation
 *     Mukul Gandhi - bug 318313 - improvements to computation of typed values of nodes, when validated by XML Schema 
 *                                 primitive types.
 *     Mukul Gandhi - bug 323900 - improving computing the typed value of element and attribute nodes, where the schema
 *                                 type of nodes are simple, with varieties 'list' and 'union'.
 *     Mukul Gandhi - bug 341862 - improvements to computation of typed value of xs:boolean nodes.                                                                   
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/SchemaTypeValueFactory.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>
    /// A factory class implementation, to construct PsychoPath schema type representation corresponding
    /// to XML Schema types.
    /// </summary>
    public class SchemaTypeValueFactory
    {
        public static AnyType NewSchemaTypeValue(short typeDef, string strValue)
        {

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.ANYURI_DT) {
                return new XSAnyURI(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.BOOLEAN_DT) {
                string normalizedBooleanStrValue = ("1".Equals(strValue, StringComparison.Ordinal) || "true".Equals(strValue, StringComparison.Ordinal)) ? "true" : "false";
                return new XSBoolean(JavaBoolean.ValueOf(normalizedBooleanStrValue).Value);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.DATE_DT) {
                return XSDate.Parse_date(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.DATETIME_DT) {
                return XSDateTime.ParseDateTime(strValue);
            }

            // decimal and it's subtypes
            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.DECIMAL_DT) {
                return new XSDecimal(new BigDecimal(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.INTEGER_DT) {
                return new XSInteger(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.LONG_DT) {
                return new XSLong(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.INT_DT) {
                return new XSInt(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.SHORT_DT) {
                return new XSShort(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.BYTE_DT) {
                return new XSByte(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NONNEGATIVEINTEGER_DT) {
                return new XSNonNegativeInteger(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.POSITIVEINTEGER_DT) {
                return new XSPositiveInteger(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.UNSIGNEDLONG_DT) {
                return new XSUnsignedLong(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.UNSIGNEDINT_DT) {
                return new XSUnsignedInt(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.UNSIGNEDSHORT_DT) {
                return new XSUnsignedShort(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.UNSIGNEDBYTE_DT) {
                return new XSUnsignedByte(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NONPOSITIVEINTEGER_DT) {
                return new XSNonPositiveInteger(JavaBigInteger.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NEGATIVEINTEGER_DT) {
                return new XSNegativeInteger(JavaBigInteger.Parse(strValue));
            }
            // end of, decimal types

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.DOUBLE_DT) {
                return new XSDouble(JavaDouble.Parse(strValue));
            }

            // duration and it's subtypes
            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.DURATION_DT) {
                return XSDuration.ParseDTDuration(strValue);
            }

            if (typeDef == XPath20TypeHelper.DAYTIMEDURATION_DT) {
                return XSDayTimeDuration.ParseDTDuration(strValue);
            }

            if (typeDef == XPath20TypeHelper.YEARMONTHDURATION_DT) {
                return XSYearMonthDuration.ParseYMDuration(strValue);
            }
            // end of, duration types

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.FLOAT_DT) {
                return new XSFloat(JavaFloat.Parse(strValue));
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.GDAY_DT) {
                return XSGDay.Parse_gDay(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.GMONTH_DT) {
                return XSGMonth.Parse_gMonth(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.GMONTHDAY_DT) {
                return XSGMonthDay.Parse_gMonthDay(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.GYEAR_DT) {
                return XSGYear.Parse_gYear(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.GYEARMONTH_DT) {
                return XSGYearMonth.Parse_gYearMonth(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NOTATION_DT) {
                return new XSString(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.QNAME_DT) {
                return QName.Parse_QName(strValue);
            }

            // string and it's subtypes
            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.STRING_DT) {
                return new XSString(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NORMALIZEDSTRING_DT) {
                return new XSNormalizedString(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.TOKEN_DT) {
                return new XSToken(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NAME_DT) {
                return new XSName(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NCNAME_DT) {
                return new XSNCName(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.ENTITY_DT) {
                return new XSEntity(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.ID_DT) {
                return new XSID(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.IDREF_DT) {
                return new XSIDREF(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.NMTOKEN_DT) {
                return new XSNMTOKEN(strValue);
            }
            // end of, string types

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.TIME_DT) {
                return XSTime.Parse_time(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.BASE64BINARY_DT) {
                return new XSBase64Binary(strValue);
            }

            if (typeDef == global::LiquidTechnologies.Xerces.Xs.XSConstants.HEXBINARY_DT) {
                return new XSHexBinary(strValue);
            }

            // create a XSString value, as fallback option
            return new XSString(strValue);
        }

        // newSchemaTypeValue
    }
}
