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
// (org/apache/xerces/impl/dv/xs/DecimalDV.java, commit d1046958).

using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Represent the schema type "decimal"</summary>
    public class DecimalDV : TypeValidator
    {
        public sealed override short AllowedFacets
        {
            get
            {
                return ( XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION |XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE |XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE  | XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS | XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS);
            }
        }

        public override object GetActualValue(string content, ValidationContext context)
        {
            try {
                return new XDecimal(content);
            } catch (FormatException) {
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "decimal"});
            }
        }

        public sealed override int Compare(object value1, object value2)
        {
            return ((XDecimal)value1).CompareTo((XDecimal)value2);
        }

        public sealed override int GetTotalDigits(object value)
        {
            return ((XDecimal)value).totalDigits;
        }

        public sealed override int GetFractionDigits(object value)
        {
            return ((XDecimal)value).fracDigits;
        }

        // Avoid using the heavy-weight java.math.BigDecimal
        internal class XDecimal : XSDecimal
        {
            // sign: 0 for vlaue 0; 1 for positive values; -1 for negative values
            internal int sign = 1;

            // total digits. >= 1
            internal int totalDigits = 0;

            // integer digits when sign != 0
            internal int intDigits = 0;

            // fraction digits when sign != 0
            internal int fracDigits = 0;

            // the string representing the integer part
            internal string ivalue = "";

            // the string representing the fraction part
            internal string fvalue = "";

            // whether the canonical form contains decimal point
            internal bool integer = false;

            internal XDecimal(string content)
            {
                InitD(content);
            }

            internal XDecimal(string content, bool integer)
            {
                if (integer)
                    InitI(content);
                else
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
                    // keep '-', so intStart is stil 0
                    intStart = 1;
                    sign = -1;
                }

                // skip leading zeroes in integer part
                int actualIntStart = intStart;
                while (actualIntStart < len && content[actualIntStart] == '0') {
                    actualIntStart++;
                }

                // Find the ending position of the integer part
                for (intEnd = actualIntStart;
                     intEnd < len && TypeValidator.IsDigit(content[intEnd]);
                     intEnd++);

                // Not reached the end yet
                if (intEnd < len) {
                    // the remaining part is not ".DDD", error
                    if (content[intEnd] != '.')
                        throw new FormatException();

                    // fraction part starts after '.', and ends at the end of the input
                    fracStart = intEnd + 1;
                    fracEnd = len;
                }

                // no integer part, no fraction part, error.
                if (intStart == intEnd && fracStart == fracEnd)
                    throw new FormatException();

                // ignore trailing zeroes in fraction part
                while (fracEnd > fracStart && content[fracEnd-1] == '0') {
                    fracEnd--;
                }

                // check whether there is non-digit characters in the fraction part
                for (int fracPos = fracStart; fracPos < fracEnd; fracPos++) {
                    if (!TypeValidator.IsDigit(content[fracPos]))
                        throw new FormatException();
                }

                intDigits = intEnd - actualIntStart;
                fracDigits = fracEnd - fracStart;
                totalDigits = intDigits + fracDigits;

                if (intDigits > 0) {
                    ivalue = content.Substring(actualIntStart, intEnd - actualIntStart);
                    if (fracDigits > 0)
                        fvalue = content.Substring(fracStart, fracEnd - fracStart);
                }
                else {
                    if (fracDigits > 0) {
                        fvalue = content.Substring(fracStart, fracEnd - fracStart);
                    }
                    else {
                        // ".00", treat it as "0"
                        sign = 0;
                    }
                }
            }

            internal virtual void InitI(string content)
            {
                int len = content.Length;
                if (len == 0)
                    throw new FormatException();

                // these 2 variables are used to indicate where the integre start/end.
                int intStart = 0, intEnd = 0;

                // Deal with leading sign symbol if present
                if (content[0] == '+') {
                    // skip '+', so intStart should be 1
                    intStart = 1;
                }
                else if (content[0] == '-') {
                    // keep '-', so intStart is stil 0
                    intStart = 1;
                    sign = -1;
                }

                // skip leading zeroes in integer part
                int actualIntStart = intStart;
                while (actualIntStart < len && content[actualIntStart] == '0') {
                    actualIntStart++;
                }

                // Find the ending position of the integer part
                for (intEnd = actualIntStart;
                     intEnd < len && TypeValidator.IsDigit(content[intEnd]);
                     intEnd++);

                // Not reached the end yet, error
                if (intEnd < len)
                    throw new FormatException();

                // no integer part, error.
                if (intStart == intEnd)
                    throw new FormatException();

                intDigits = intEnd - actualIntStart;
                fracDigits = 0;
                totalDigits = intDigits;

                if (intDigits > 0) {
                    ivalue = content.Substring(actualIntStart, intEnd - actualIntStart);
                }
                else {
                    // "00", treat it as "0"
                    sign = 0;
                }

                integer = true;
            }

            public override bool Equals(object val)
            {
                if (val == this)
                    return true;

                if (!(val is XDecimal))
                    return false;
                XDecimal oval = (XDecimal)val;

                if (sign != oval.sign)
                   return false;
                if (sign == 0)
                    return true;

                return intDigits == oval.intDigits && fracDigits == oval.fracDigits &&
                       ivalue.Equals(oval.ivalue, StringComparison.Ordinal) && fvalue.Equals(oval.fvalue, StringComparison.Ordinal);
            }

            public virtual int CompareTo(XDecimal val)
            {
                if (sign != val.sign)
                    return sign > val.sign ? 1 : -1;
                if (sign == 0)
                    return 0;
                return sign * IntComp(val);
            }

            private int IntComp(XDecimal val)
            {
                if (intDigits != val.intDigits)
                    return intDigits > val.intDigits ? 1 : -1;
                int ret = ivalue.CompareToOrdinal(val.ivalue);
                if (ret != 0)
                    return ret > 0 ? 1 : -1;;
                ret = fvalue.CompareToOrdinal(val.fvalue);
                return ret == 0 ? 0 : (ret > 0 ? 1 : -1);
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
                if (sign == 0) {
                    if (integer)
                        canonical = "0";
                    else
                        canonical = "0.0";
                    return;
                }
                if (integer && sign > 0) {
                    canonical = ivalue;
                    return;
                }
                // for -0.1, total digits is 1, so we need 3 extra spots
                StringBuilder buffer = new StringBuilder(totalDigits+3);
                if (sign == -1)
                    buffer.Append('-');
                if (intDigits != 0)
                    buffer.Append(ivalue);
                else
                    buffer.Append('0');
                if (!integer) {
                    buffer.Append('.');
                    if (fracDigits != 0) {
                        buffer.Append(fvalue);
                    }
                    else {
                        buffer.Append('0');
                    }
                }
                canonical = buffer.ToString();
            }

            public virtual BigDecimal BigDecimal
            {
                get
                {
                    if (sign == 0) {
                        return new BigDecimal(BigInteger.Zero);
                    }
                    return new BigDecimal(ToString());
                }
            }

            public virtual BigInteger BigInteger
            {
                get
                {
                    if (fracDigits != 0) {
                        throw new FormatException();
                    }
                    if (sign == 0) {
                        return BigInteger.Zero;
                    }
                    if (sign == 1) {
                        return JavaBigInteger.Parse(ivalue);
                    }
                    return JavaBigInteger.Parse("-" + ivalue);
                }
            }

            public virtual long Long
            {
                get
                {
                    if (fracDigits != 0) {
                        throw new FormatException();
                    }
                    if (sign == 0) {
                        return 0L;
                    }
                    if (sign == 1) {
                        return JavaLong.ParseLong(ivalue);
                    }
                    return JavaLong.ParseLong("-" + ivalue);
                }
            }

            public virtual int Int
            {
                get
                {
                    if (fracDigits != 0) {
                        throw new FormatException();
                    }
                    if (sign == 0) {
                        return 0;
                    }
                    if (sign == 1) {
                        return JavaInteger.ParseInt(ivalue);
                    }
                    return JavaInteger.ParseInt("-" + ivalue);
                }
            }

            public virtual short Short
            {
                get
                {
                    if (fracDigits != 0) {
                        throw new FormatException();
                    }
                    if (sign == 0) {
                        return 0;
                    }
                    if (sign == 1) {
                        return JavaShort.ParseShort(ivalue);
                    }
                    return JavaShort.ParseShort("-" + ivalue);
                }
            }

            public virtual sbyte Byte
            {
                get
                {
                    if (fracDigits != 0) {
                        throw new FormatException();
                    }
                    if (sign == 0) {
                        return 0;
                    }
                    if (sign == 1) {
                        return JavaByte.ParseByte(ivalue);
                    }
                    return JavaByte.ParseByte("-" + ivalue);
                }
            }

            /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }
    }
}
