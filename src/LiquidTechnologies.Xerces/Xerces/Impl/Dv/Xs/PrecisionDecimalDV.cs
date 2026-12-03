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
// (org/apache/xerces/impl/dv/xs/PrecisionDecimalDV.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for <precisionDecimal> datatype (W3C Schema 1.1)</summary>
    internal class PrecisionDecimalDV : TypeValidator
    {
        internal class XPrecisionDecimal
        {
            // sign: 0 for absent; 1 for positive values; -1 for negative values (except in case of INF, -INF)
            internal int sign = 1;

            // total digits. >= 1
            internal int totalDigits = 0;

            // integer digits when sign != 0
            internal int intDigits = 0;

            // fraction digits when sign != 0
            internal int fracDigits = 0;

            //precision
            //int precision = 0;
            // the string representing the integer part
            internal string ivalue = "";

            // the string representing the fraction part
            internal string fvalue = "";

            internal int pvalue = 0;

            internal XPrecisionDecimal(string content)
            {
                if(content.Equals("NaN", StringComparison.Ordinal)) {
                    ivalue = content;
                    sign = 0;
                }
                if(content.Equals("+INF", StringComparison.Ordinal) || content.Equals("INF", StringComparison.Ordinal) || content.Equals("-INF", StringComparison.Ordinal)) {
                    ivalue = content[0] == '+' ? content.Substring(1) : content;
                    return;
                }
                InitD(content);
            }

            internal virtual void InitD(string content)
            {
                int len = content.Length;
                if (len == 0)
                    throw new FormatException();

                // these 4 variables are used to indicate where the integre/fraction
                // parts start/end.
                int intStart = 0, intEnd = 0, fracStart = 0, fracEnd = 0;

                // Deal with leading sign symbol if present
                if (content[0] == '+') {
                    // skip '+', so intStart should be 1
                    intStart = 1;
                }
                else if (content[0] == '-') {
                    intStart = 1;
                    sign = -1;
                }

                // skip leading zeroes in integer part
                int actualIntStart = intStart;
                while (actualIntStart < len && content[actualIntStart] == '0') {
                    actualIntStart++;
                }

                // Find the ending position of the integer part
                for (intEnd = actualIntStart; intEnd < len && TypeValidator.IsDigit(content[intEnd]); intEnd++);

                // Not reached the end yet
                if (intEnd < len) {
                    // the remaining part is not ".DDD" or "EDDD" or "eDDD", error
                    if (content[intEnd] != '.' && content[intEnd] != 'E' && content[intEnd] != 'e')
                        throw new FormatException();

                    if(content[intEnd] == '.') {
                        // fraction part starts after '.', and ends at the end of the input
                        fracStart = intEnd + 1;

                        // find location of E or e (if present)
                        // Find the ending position of the fracion part
                        for (fracEnd = fracStart;
                        fracEnd < len && TypeValidator.IsDigit(content[fracEnd]);
                        fracEnd++);
                    }
                    else {
                        pvalue = JavaInteger.ParseInt(content.Substring(intEnd + 1, len - (intEnd + 1)));
                    }
                }

                // no integer part, no fraction part, error.
                if (intStart == intEnd && fracStart == fracEnd)
                    throw new FormatException();

                // ignore trailing zeroes in fraction part
                /*while (fracEnd > fracStart && content.charAt(fracEnd-1) == '0') {
                 fracEnd--;
                 }*/

                // check whether there is non-digit characters in the fraction part
                for (int fracPos = fracStart; fracPos < fracEnd; fracPos++) {
                    if (!TypeValidator.IsDigit(content[fracPos]))
                        throw new FormatException();
                }

                intDigits = intEnd - actualIntStart;
                fracDigits = fracEnd - fracStart;

                if (intDigits > 0) {
                    ivalue = content.Substring(actualIntStart, intEnd - actualIntStart);
                }

                if (fracDigits > 0) {
                    fvalue = content.Substring(fracStart, fracEnd - fracStart);
                    if(fracEnd < len) {
                        pvalue = JavaInteger.ParseInt(content.Substring(fracEnd + 1, len - (fracEnd + 1)));
                    }
                }
                totalDigits = intDigits + fracDigits;
            }

            public override bool Equals(object val)
            {
                if (val == this)
                    return true;

                if (!(val is XPrecisionDecimal))
                    return false;
                XPrecisionDecimal oval = (XPrecisionDecimal)val;

                return this.CompareTo(oval) == EQUAL;
            }

            /// <returns></returns>
            private int CompareFractionalPart(XPrecisionDecimal oval)
            {
                if(fvalue.Equals(oval.fvalue, StringComparison.Ordinal))
                    return EQUAL;

                StringBuilder temp1 = new StringBuilder(fvalue);
                StringBuilder temp2 = new StringBuilder(oval.fvalue);

                TruncateTrailingZeros(temp1, temp2);
                return temp1.ToString().CompareToOrdinal(temp2.ToString());
            }

            private void TruncateTrailingZeros(StringBuilder fValue, StringBuilder otherFValue)
            {
                for(int i = fValue.Length - 1;i >= 0; i--)
                    if(fValue[i] == '0')
                        fValue.DeleteCharAt(i);
                    else
                        break;

                for(int i = otherFValue.Length - 1;i >= 0; i--)
                    if(otherFValue[i] == '0')
                        otherFValue.DeleteCharAt(i);
                    else
                        break;
            }

            public virtual int CompareTo(XPrecisionDecimal val)
            {

                // seen NaN
                if(sign == 0)
                    return INDETERMINATE;

                //INF is greater than everything and equal to itself
                if(ivalue.Equals("INF", StringComparison.Ordinal) || val.ivalue.Equals("INF", StringComparison.Ordinal)) {
                    if(ivalue.Equals(val.ivalue, StringComparison.Ordinal))
                        return EQUAL;
                    else if(ivalue.Equals("INF", StringComparison.Ordinal))
                        return GREATER_THAN;
                    return LESS_THAN;
                }

                //-INF is smaller than everything and equal itself
                if(ivalue.Equals("-INF", StringComparison.Ordinal) || val.ivalue.Equals("-INF", StringComparison.Ordinal)) {
                    if(ivalue.Equals(val.ivalue, StringComparison.Ordinal))
                        return EQUAL;
                    else if(ivalue.Equals("-INF", StringComparison.Ordinal))
                        return LESS_THAN;
                    return GREATER_THAN;
                }

                if (sign != val.sign)
                    return sign > val.sign ? GREATER_THAN : LESS_THAN;

                return sign * Compare(val);
            }

            // To enable comparison - the exponent part of the decimal will be limited
            // to the max value of int.
            private int Compare(XPrecisionDecimal val)
            {

                if(pvalue != 0 || val.pvalue != 0) {
                    if(pvalue == val.pvalue)
                        return IntComp(val);
                    else {

                        if(intDigits + pvalue != val.intDigits + val.pvalue)
                            return intDigits + pvalue > val.intDigits + val.pvalue ? GREATER_THAN : LESS_THAN;

                        //otherwise the 2 combined values are the same
                        if(pvalue > val.pvalue) {
                            int expDiff = pvalue - val.pvalue;
                            StringBuilder buffer = new StringBuilder(ivalue);
                            StringBuilder fbuffer = new StringBuilder(fvalue);
                            for(int i = 0;i < expDiff; i++) {
                                if(i < fracDigits) {
                                    buffer.Append(fvalue[i]);
                                    fbuffer.DeleteCharAt(i);
                                }
                                else
                                    buffer.Append('0');
                            }
                            return CompareDecimal(buffer.ToString(), val.ivalue, fbuffer.ToString(), val.fvalue);
                        }
                        else {
                            int expDiff = val.pvalue - pvalue;
                            StringBuilder buffer = new StringBuilder(val.ivalue);
                            StringBuilder fbuffer = new StringBuilder(val.fvalue);
                            for(int i = 0;i < expDiff; i++) {
                                if(i < val.fracDigits) {
                                    buffer.Append(val.fvalue[i]);
                                    fbuffer.DeleteCharAt(i);
                                }
                                else
                                    buffer.Append('0');
                            }
                            return CompareDecimal(ivalue, buffer.ToString(), fvalue, fbuffer.ToString());
                        }
                    }
                }
                else {
                    return IntComp(val);
                }
            }

            /// <param name="val"></param>
            /// <returns></returns>
            private int IntComp(XPrecisionDecimal val)
            {
                if (intDigits != val.intDigits)
                    return intDigits > val.intDigits ? GREATER_THAN : LESS_THAN;

                return CompareDecimal(ivalue, val.ivalue, fvalue, val.fvalue);
            }

            /// <param name="val"></param>
            /// <returns></returns>
            private int CompareDecimal(string iValue, string fValue, string otherIValue, string otherFValue)
            {
                int ret = iValue.CompareToOrdinal(otherIValue);
                if (ret != 0)
                    return ret > 0 ? GREATER_THAN : LESS_THAN;

                if(fValue.Equals(otherFValue, StringComparison.Ordinal))
                    return EQUAL;

                StringBuilder temp1=new StringBuilder(fValue);
                StringBuilder temp2=new StringBuilder(otherFValue);

                TruncateTrailingZeros(temp1, temp2);
                ret = temp1.ToString().CompareToOrdinal(temp2.ToString());
                return ret == 0 ? EQUAL : (ret > 0 ? GREATER_THAN : LESS_THAN);
            }

            private string canonical;

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override string ToString()
            {
                if (canonical == null) {
                    MakeCanonical();
                }
                return canonical;
            }

            private void MakeCanonical()
            {
                // REVISIT: to be determined by working group
                canonical = "TBD by Working Group";
            }

            /// <param name="decimal"></param>
            /// <returns></returns>
            public virtual bool IsIdentical(XPrecisionDecimal @decimal)
            {
                if(ivalue.Equals(@decimal.ivalue, StringComparison.Ordinal) && (ivalue.Equals("INF", StringComparison.Ordinal) || ivalue.Equals("-INF", StringComparison.Ordinal) || ivalue.Equals("NaN", StringComparison.Ordinal)))
                    return true;

                if(sign == @decimal.sign && intDigits == @decimal.intDigits && fracDigits == @decimal.fracDigits && pvalue == @decimal.pvalue
                        && ivalue.Equals(@decimal.ivalue, StringComparison.Ordinal) && fvalue.Equals(@decimal.fvalue, StringComparison.Ordinal))
                    return true;
                return false;
            }

            /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.impl.dv.xs.TypeValidator#getAllowedFacets()
        */
        public override short AllowedFacets
        {
            get
            {
                return ( XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION |XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE |XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE  | XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS | XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.impl.dv.xs.TypeValidator#getActualValue(java.lang.String, org.apache.xerces.impl.dv.ValidationContext)
        */
        public override object GetActualValue(string content, ValidationContext context)
        {
            try {
                return new XPrecisionDecimal(content);
            } catch (FormatException) {
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "precisionDecimal"});
            }
        }

        public override int Compare(object value1, object value2)
        {
            return ((XPrecisionDecimal)value1).CompareTo((XPrecisionDecimal)value2);
        }

        public override int GetFractionDigits(object value)
        {
            return ((XPrecisionDecimal)value).fracDigits;
        }

        public override int GetTotalDigits(object value)
        {
            return ((XPrecisionDecimal)value).totalDigits;
        }

        public override bool IsIdentical(object value1, object value2)
        {
            if(!(value2 is XPrecisionDecimal) || !(value1 is XPrecisionDecimal))
                return false;
            return ((XPrecisionDecimal)value1).IsIdentical((XPrecisionDecimal)value2);
        }
    }
}
