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
// (org/apache/xerces/impl/dv/xs/DoubleDV.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Represent the schema type "double"</summary>
    public class DoubleDV : TypeValidator
    {
        public override short AllowedFacets
        {
            get
            {
                return ( XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION |XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE |XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE  | XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE  );
            }
        }

        //getAllowedFacets()
        
        //convert a String to Double form, we have to take care of cases specified in spec like INF, -INF and NaN
        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return new XDouble(content);
            } catch (FormatException){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "double"});
            }
        }

        //getActualValue()
        
        // Can't call Double#compareTo method, because it's introduced in jdk 1.2
        public override int Compare(object value1, object value2)
        {
            return ((XDouble)value1).CompareTo((XDouble)value2);
        }

        //compare()
        
        //distinguishes between identity and equality for double datatype
        //0.0 is equal but not identical to -0.0
        public override bool IsIdentical(object value1, object value2)
        {
            if (value2 is XDouble) {
                return ((XDouble)value1).IsIdentical((XDouble)value2);
            }
            return false;
        }

        //isIdentical()
        /// <summary>
        /// Returns true if it's possible that the given
        /// string represents a valid floating point value
        /// (excluding NaN, INF and -INF).
        /// </summary>
        internal static bool IsPossibleFP(string val)
        {
            int length = val.Length;
            for (int i = 0; i < length; ++i) {
                char c = val[i];
                if (!(c >= '0' && c <= '9' || c == '.' ||
                    c == '-' || c == '+' || c == 'E' || c == 'e')) {
                    return false;
                }
            }
            return true;
        }

        private sealed class XDouble : XSDouble
        {
            private readonly double value;

            public XDouble(string s)
            {
                if (IsPossibleFP(s)) {
                    value = JavaDouble.Parse(s);
                }
                else if ( s.Equals("INF", StringComparison.Ordinal) ) {
                    value = double.PositiveInfinity;
                }
                else if ( s.Equals("-INF", StringComparison.Ordinal) ) {
                    value = double.NegativeInfinity;
                }
                else if ( s.Equals("NaN" , StringComparison.Ordinal) ) {
                    value = double.NaN;
                }
                else {
                    throw new FormatException(s);
                }
            }

            public override bool Equals(object val)
            {
                if (val == this)
                    return true;

                if (!(val is XDouble))
                    return false;
                XDouble oval = (XDouble)val;

                // NOTE: we don't distinguish 0.0 from -0.0
                if (value == oval.value)
                    return true;

                if (double.IsNaN(value) && double.IsNaN(oval.value))
                    return true;

                return false;
            }

            public override int GetHashCode()
            {
                // This check is necessary because doubleToLongBits(+0) != doubleToLongBits(-0)
                if (value == 0d) {
                    return 0;
                }
                long v = JavaDouble.DoubleToLongBits(value);
                return (int) (v ^ (v >>> 32));
            }

            // NOTE: 0.0 is equal but not identical to -0.0
            public bool IsIdentical(XDouble val)
            {
                if (val == this) {
                    return true;
                }

                if (value == val.value) {
                    return (value != 0.0d ||
                        (JavaDouble.DoubleToLongBits(value) == JavaDouble.DoubleToLongBits(val.value)));
                }

                if (double.IsNaN(value) && double.IsNaN(val.value))
                    return true;

                return false;
            }

            internal int CompareTo(XDouble val)
            {
                double oval = val.value;

                // this < other
                if (value < oval)
                    return -1;
                // this > other
                if (value > oval)
                    return 1;
                // this == other
                // NOTE: we don't distinguish 0.0 from -0.0
                if (value == oval)
                    return 0;

                // one of the 2 values or both is/are NaN(s)

                if (double.IsNaN(value)) {
                    // this = NaN = other
                    if (double.IsNaN(oval))
                        return 0;
                    // this is NaN <> other
                    return INDETERMINATE;
                }

                // other is NaN <> this
                return INDETERMINATE;
            }

            private string canonical;

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override string ToString()
            {
                if (canonical == null) {
                    if (value == double.PositiveInfinity)
                        canonical = "INF";
                    else if (value == double.NegativeInfinity)
                        canonical = "-INF";
                    else if (double.IsNaN(value))
                        canonical = "NaN";
                    // NOTE: we don't distinguish 0.0 from -0.0
                    else if (value == 0)
                        canonical = "0.0E1";
                    else {
                        // REVISIT: use the java algorithm for now, because we
                        // don't know what to output for 1.1d (which is no
                        // actually 1.1)
                        canonical = JavaDouble.ToString(value);
                        // if it contains 'E', then it should be a valid schema
                        // canonical representation
                        if (canonical.IndexOf('E') == -1) {
                            int len = canonical.Length;
                            // at most 3 longer: E, -, 9
                            char[] chars = new char[len+3];
                            canonical.GetChars(0, len, chars, 0);
                            // expected decimal point position
                            int edp = chars[0] == '-' ? 2 : 1;
                            // for non-zero integer part
                            if (value >= 1 || value <= -1) {
                                // decimal point position
                                int dp = canonical.IndexOf('.');
                                // move the digits: ddd.d --> d.ddd
                                for (int i = dp; i > edp; i--) {
                                    chars[i] = chars[i-1];
                                }
                                chars[edp] = '.';
                                // trim trailing zeros: d00.0 --> d.000 --> d.
                                while (chars[len-1] == '0')
                                    len--;
                                // add the last zero if necessary: d. --> d.0
                                if (chars[len-1] == '.')
                                    len++;
                                // append E: d.dd --> d.ddE
                                chars[len++] = 'E';
                                // how far we shifted the decimal point
                                int shift = dp - edp;
                                // append the exponent --> d.ddEd
                                // the exponent is at most 7
                                chars[len++] = (char)(shift + '0');
                            }
                            else {
                                // non-zero digit point
                                int nzp = edp + 1;
                                // skip zeros: 0.003
                                while (chars[nzp] == '0')
                                    nzp++;
                                // put the first non-zero digit to the left of '.'
                                chars[edp-1] = chars[nzp];
                                chars[edp] = '.';
                                // move other digits (non-zero) to the right of '.'
                                for (int i = nzp+1, j = edp+1; i < len; i++, j++)
                                    chars[j] = chars[i];
                                // adjust the length
                                len -= nzp - edp;
                                // append 0 if nessary: 0.03 --> 3. --> 3.0
                                if (len == edp + 1)
                                    chars[len++] = '0';
                                // append E-: d.dd --> d.ddE-
                                chars[len++] = 'E';
                                chars[len++] = '-';
                                // how far we shifted the decimal point
                                int shift = nzp - edp;
                                // append the exponent --> d.ddEd
                                // the exponent is at most 3
                                chars[len++] = (char)(shift + '0');
                            }
                            canonical = new string(chars, 0, len);
                        }
                    }
                }
                return canonical;
            }

            public double Value
            {
                get
                {
                    return value;
                }
            }
        }
    }
}
