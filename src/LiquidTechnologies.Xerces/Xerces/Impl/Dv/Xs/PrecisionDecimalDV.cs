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

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for <precisionDecimal> datatype (W3C Schema 1.1)</summary>
    internal class PrecisionDecimalDV : TypeValidator
    {
        private class XPrecisionDecimal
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
            internal int precision = 0;

            // the string representing the integer part
            internal string ivalue = "";

            // the string representing the fraction part
            internal string fvalue = "";

            internal int pvalue = 0;

            internal XPrecisionDecimal(string content)
            {
                if(content.Equals("NaN", StringComparison.Ordinal)) {
                    ivalue = "NaN";
                    sign = 0;
                    return;
                }
                if(content.Equals("+INF", StringComparison.Ordinal) || content.Equals("INF", StringComparison.Ordinal)) {
                    ivalue = "INF";
                    return;
                }
                if(content.Equals("-INF", StringComparison.Ordinal)) {
                    ivalue = "-INF";
                    return;
                }
                InitD(content);
            }

            internal virtual void InitD(string content)
            {
                int len = content.Length;
                if (len == 0) {
                    throw new FormatException();
                }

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
                    if (content[intEnd] != '.' && content[intEnd] != 'E' && content[intEnd] != 'e') {
                        throw new FormatException();
                    }

                    if (content[intEnd] == '.') {
                        // fraction part starts after '.', and ends at the end of the input
                        fracStart = intEnd + 1;

                        // find location of E or e (if present)
                        // Find the ending position of the fracion part
                        for (fracEnd = fracStart;
                             fracEnd < len && TypeValidator.IsDigit(content[fracEnd]);
                             fracEnd++);

                        fracDigits = fracEnd - fracStart;
                        if (fracDigits > 0) {
                            fvalue = content.Substring(fracStart, fracEnd - fracStart);
                        }
                        if (fracEnd < len) {
                            if (content[fracEnd] != 'E' && content[fracEnd] != 'e') {
                                throw new FormatException();
                            }
                            if (content[fracEnd + 1] == '+') {
                                fracEnd++;
                            }
                            pvalue = JavaInteger.ParseInt(content.Substring(fracEnd + 1, len - (fracEnd + 1)));
                        }
                    }
                    else {
                        int increment = (content[intEnd + 1] == '+') ? 1 :0;
                        pvalue = JavaInteger.ParseInt(content.Substring(intEnd + 1 + increment, len - (intEnd + 1 + increment)));
                    }
                }

                // no integer part, no fraction part, error.
                if (intStart == intEnd && fracStart == fracEnd) {
                    throw new FormatException();
                }

                intDigits = intEnd - actualIntStart;
                if (intDigits > 0) {
                    ivalue = content.Substring(actualIntStart, intEnd - actualIntStart);
                    totalDigits = intDigits + fracDigits;
                }
                else {
                    totalDigits = fracDigits;
                    for (int i = 0; i < fracDigits; i++,totalDigits--) {
                        if (fvalue[i] != '0') {
                            break;
                        }
                    }
                    if (totalDigits == 0) {
                        totalDigits = 1;
                    }
                }

                precision = fracDigits - pvalue;
            }

            public override bool Equals(object val)
            {
                if (val == this) {
                    return true;
                }

                if (!(val is XPrecisionDecimal)) {
                    return false;
                }

                XPrecisionDecimal oval = (XPrecisionDecimal)val;
                if (sign == 0 && oval.sign == 0) {
                    // Both are NaN. Treat as "equal".
                    return true;
                }
                return this.CompareTo(oval) == EQUAL;
            }

            /// <returns></returns>
            private int CompareFractionalPart(XPrecisionDecimal oval)
            {
                if (fvalue.Equals(oval.fvalue, StringComparison.Ordinal)) {
                    return EQUAL;
                }

                StringBuilder temp1 = new StringBuilder(fvalue);
                StringBuilder temp2 = new StringBuilder(oval.fvalue);

                TruncateTrailingZeros(temp1, temp2);
                return temp1.ToString().CompareToOrdinal(temp2.ToString());
            }

            private void TruncateTrailingZeros(StringBuilder fValue, StringBuilder otherFValue)
            {
                for (int i = fValue.Length - 1;i >= 0; i--) {
                    if (fValue[i] == '0') {
                        fValue.DeleteCharAt(i);
                    }
                    else {
                        break;
                    }
                }

                for (int i = otherFValue.Length - 1;i >= 0; i--) {
                    if(otherFValue[i] == '0') {
                        otherFValue.DeleteCharAt(i);
                    }
                    else {
                        break;
                    }
                }
            }

            public virtual int CompareTo(XPrecisionDecimal val)
            {
                // seen NaN
                if (sign == 0 || val.sign == 0) {
                    return INDETERMINATE;
                }

                //INF is greater than everything and equal to itself
                if (ivalue.Equals("INF", StringComparison.Ordinal) || val.ivalue.Equals("INF", StringComparison.Ordinal)) {
                    if (ivalue.Equals(val.ivalue, StringComparison.Ordinal)) {
                        return EQUAL;
                    }
                    else if (ivalue.Equals("INF", StringComparison.Ordinal)) {
                        return GREATER_THAN;
                    }
                    return LESS_THAN;
                }

                //-INF is smaller than everything and equal itself
                if (ivalue.Equals("-INF", StringComparison.Ordinal) || val.ivalue.Equals("-INF", StringComparison.Ordinal)) {
                    if (ivalue.Equals(val.ivalue, StringComparison.Ordinal)) {
                        return EQUAL;
                    }
                    else if (ivalue.Equals("-INF", StringComparison.Ordinal)) {
                        return LESS_THAN;
                    }
                    return GREATER_THAN;
                }

                if (sign != val.sign) {
                    // Return equal if both are 0
                    if (IsZero() && val.IsZero()) {
                        return EQUAL;
                    }
                    return sign > val.sign ? GREATER_THAN : LESS_THAN;
                }

                return sign * Compare(val);
            }

            private bool IsZero()
            {
                // Either "000" or "0.00"
                return totalDigits == 1 && intDigits == 0 &&
                       (fracDigits == 0 || fvalue[fracDigits-1] == '0');
            }

            // To enable comparison - the exponent part of the decimal will be limited
            // to the max value of int.
            private int Compare(XPrecisionDecimal val)
            {
                if (pvalue == val.pvalue) {
                    return IntComp(val);
                }
                else if (pvalue > val.pvalue) {
                   int expDiff = pvalue - val.pvalue;
                   StringBuilder buffer = new StringBuilder(ivalue);
                   StringBuilder fbuffer = new StringBuilder(fvalue);
                   for(int i = 0;i < expDiff; i++) {
                        if (i < fracDigits) {
                            buffer.Append(fvalue[i]);
                            fbuffer.DeleteCharAt(0);
                        }
                        else  {
                            buffer.Append('0');
                        }
                    }
                    // remove leading zeroes in integer part
                    while (buffer.Length > 0 && buffer[0] == '0') buffer.DeleteCharAt(0);
                    return CompareDecimal(buffer.ToString(), fbuffer.ToString(), val.ivalue, val.fvalue);
                }
                else {
                    int expDiff = val.pvalue - pvalue;
                    StringBuilder buffer = new StringBuilder(val.ivalue);
                    StringBuilder fbuffer = new StringBuilder(val.fvalue);
                    for(int i = 0;i < expDiff; i++) {
                        if (i < val.fracDigits) {
                            buffer.Append(val.fvalue[i]);
                            fbuffer.DeleteCharAt(0);
                        }
                        else  {
                            buffer.Append('0');
                        }
                    }
                    // remove leading zeroes in integer part
                    while (buffer.Length > 0 && buffer[0] == '0') buffer.DeleteCharAt(0);
                    return CompareDecimal(ivalue, fvalue, buffer.ToString(), fbuffer.ToString());
                }
            }

            /// <param name="val"></param>
            /// <returns></returns>
            private int IntComp(XPrecisionDecimal val)
            {
                if (intDigits != val.intDigits) {
                    return intDigits > val.intDigits ? GREATER_THAN : LESS_THAN;
                }

                return CompareDecimal(ivalue, fvalue, val.ivalue, val.fvalue);
            }

            /// <param name="val"></param>
            /// <returns></returns>
            private int CompareDecimal(string iValue, string fValue, string otherIValue, string otherFValue)
            {
                if (iValue.Length != otherIValue.Length) {
                    return iValue.Length > otherIValue.Length ? GREATER_THAN : LESS_THAN;
                }

                int ret = iValue.CompareToOrdinal(otherIValue);
                if (ret != 0) {
                    return ret > 0 ? GREATER_THAN : LESS_THAN;
                }

                if (fValue.Equals(otherFValue, StringComparison.Ordinal)) {
                    return EQUAL;
                }

                StringBuilder temp1 = new StringBuilder(fValue);
                StringBuilder temp2 = new StringBuilder(otherFValue);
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
                // REVISIT

                // A workaround for now
                if (ivalue.Equals("INF", StringComparison.Ordinal) || ivalue.Equals("-INF", StringComparison.Ordinal) || ivalue.Equals("NaN", StringComparison.Ordinal)) {
                    canonical = ivalue;
                }
                else {
                    StringBuilder tempBuf = new StringBuilder();
                    if (intDigits > 0) {
                        tempBuf.Append(ivalue);
                    }
                    if (fracDigits > 0) {
                        tempBuf.Append('.');
                        tempBuf.Append(fvalue);
                    }
                    if (pvalue != 0) {
                        tempBuf.Append('E');
                        tempBuf.Append(pvalue);
                    }
                    canonical = tempBuf.ToString();
                }
            }

            /// <param name="decimal"></param>
            /// <returns></returns>
            public virtual bool IsIdentical(XPrecisionDecimal @decimal)
            {
                if (ivalue.Equals(@decimal.ivalue, StringComparison.Ordinal) && (ivalue.Equals("INF", StringComparison.Ordinal) || ivalue.Equals("-INF", StringComparison.Ordinal) || ivalue.Equals("NaN", StringComparison.Ordinal))) {
                    return true;
                }

                if (sign == @decimal.sign && intDigits == @decimal.intDigits && fracDigits == @decimal.fracDigits && pvalue == @decimal.pvalue
                        && ivalue.Equals(@decimal.ivalue, StringComparison.Ordinal) && fvalue.Equals(@decimal.fvalue, StringComparison.Ordinal)) {
                    return true;
                }
                return false;
            }

            /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
            public override int GetHashCode()
            {
                return base.GetHashCode();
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

        public override int GetTotalDigits(object value)
        {
            return ((XPrecisionDecimal)value).totalDigits;
        }

        public override bool IsIdentical(object value1, object value2)
        {
            if (!(value2 is XPrecisionDecimal) || !(value1 is XPrecisionDecimal)) {
                return false;
            }
            return ((XPrecisionDecimal)value1).IsIdentical((XPrecisionDecimal)value2);
        }

        public override int GetPrecision(object value)
        {
            return ((XPrecisionDecimal)value).precision;
        }

        public override bool HasPrecision(object value)
        {
            XPrecisionDecimal pd = (XPrecisionDecimal)value;
            // Can't be NaN (sign==0) or +-INF. != is OK. See initD().
            return pd.sign != 0 && pd.ivalue != "INF" && pd.ivalue != "-INF";
        }
    }
}
