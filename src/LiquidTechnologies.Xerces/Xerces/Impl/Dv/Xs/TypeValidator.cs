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
// (org/apache/xerces/impl/dv/xs/TypeValidator.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>
    /// All primitive types plus ID/IDREF/ENTITY/INTEGER are derived from this abstract
    /// class. It provides extra information XSSimpleTypeDecl requires from each
    /// type: allowed facets, converting String to actual value, check equality,
    /// comparison, etc.
    /// </summary>
    public abstract class TypeValidator
    {
        private static readonly bool USE_CODE_POINT_COUNT_FOR_STRING_LENGTH = GetUseCodePointCountForStringLength();

        private static bool GetUseCodePointCountForStringLength()
        {
            try {
              return JavaBoolean.GetBoolean("org.apache.xerces.impl.dv.xs.useCodePointCountForStringLength");
            } catch (Exception) { // System.getProperty and Boolean.getBoolean can fail due to severe environment or runtime conditions that throw sub-classes of java.lang.Error.
              return false;
            }
        }

        /// <summary>
        /// Converts a string to an actual value.
        /// For example: for number types (decimal, double, float, and types derived from them),
        /// get the BigDecimal, Double, or Float objects.
        /// For string and derived types, they just return the string itself.
        ///
        /// </summary>
        /// <param name="content">the string value that needs to be converted to an actual value</param>
        /// <param name="context">the validation context</param>
        /// <exception cref="InvalidDatatypeValueException">if the content is invalid</exception>
        public abstract object GetActualValue(string content, ValidationContext context);

        /// <summary>
        /// Check extra rules.
        /// For ID, IDREF, and ENTITY types, do some extra checking after the value is checked
        /// to be valid with respect to both lexical representation and facets.
        /// </summary>
        /// <param name="value">the value for which additional checks will be made</param>
        /// <param name="context">the validation context</param>
        /// <exception cref="InvalidDatatypeValueException">if the value is invalid</exception>
        public virtual void CheckExtraRules(object value, ValidationContext context)
        {
        }

        // the following methods might not be supported by every DV.
        // but XSSimpleTypeDecl should know which type supports which methods,
        // and it's an *internal* error if a method is called on a DV that
        // doesn't support it.
        
        //order constants
        public const short LESS_THAN = -1;

        public const short EQUAL = 0;

        public const short GREATER_THAN = 1;

        public const short INDETERMINATE = 2;

        /// <summary>
        /// Is identical checks whether the two values are identical.
        /// For example; this distinguishes -0.0 from 0.0
        /// Where there is distinction between identity and equality, this method will
        /// be overwritten.
        /// </summary>
        /// <param name="value1">a value to compare</param>
        /// <param name="value2">a value to compare</param>
        /// <returns>true if the values are identical</returns>
        public virtual bool IsIdentical(object value1, object value2)
        {
            return value1.Equals(value2);
        }

        // note that this exists because Xerces predates JDK 1.2, should really use java.lang.Comparable now
        /// <summary>
        /// Checks the order relation between two values.
        /// The parameters are in compiled form (from <see cref="GetActualValue(String,">ValidationContext)</see>)
        /// This class should be overridden with the first value calling <c>compareTo()</c> with
        /// the second value.
        /// <em>Note</em>: The default behaviour in TypeValidator is to return -1
        /// </summary>
        /// <param name="value1">a value to compare</param>
        /// <param name="value2">a value to compare</param>
        /// <returns>either -1, 0, or 1 to indicate if the first arg should be considered before, same, or after the second arg</returns>
        public virtual int Compare(object value1, object value2)
        {
            return -1;
        }

        /// <summary>
        /// Get the length of the value.
        /// The parameters are in compiled form (from <see cref="GetActualValue(String,">ValidationContext)</see>)
        /// </summary>
        /// <param name="value">the data to check</param>
        /// <returns>the length of the value</returns>
        public virtual int GetDataLength(object value)
        {
            if (value is string) {
                string str = (string)value;
                if (!USE_CODE_POINT_COUNT_FOR_STRING_LENGTH) {
                    return str.Length;
                }
                return GetCodePointLength(str);
            }
            return -1;
        }

        /// <summary>
        /// Get the number of digits of the value.
        /// The parameters are in compiled form (from <see cref="GetActualValue(String,">ValidationContext)</see>)
        /// </summary>
        /// <param name="value">the data to check</param>
        /// <returns>the number of digits of the value</returns>
        public virtual int GetTotalDigits(object value)
        {
            return -1;
        }

        /// <summary>
        /// Get the number of fraction digits of the value.
        /// The parameters are in compiled form (from <see cref="GetActualValue(String,">ValidationContext)</see>)
        /// </summary>
        /// <param name="value">the data to check</param>
        /// <returns>the number of fraction digits of the value</returns>
        public virtual int GetFractionDigits(object value)
        {
            return -1;
        }

        // Returns the length of the string in Unicode code points.
        private int GetCodePointLength(string value)
        {
            // Count the number of surrogate pairs, and subtract them from
            // the total length.
            int len = value.Length;
            int surrogatePairCount = 0;
            for (int i = 0; i < len - 1; ++i) {
                if (XMLChar.IsHighSurrogate(value[i])) {
                    if (XMLChar.IsLowSurrogate(value[++i])) {
                        ++surrogatePairCount;
                    }
                    else {
                        --i;
                    }
                }
            }
            return len - surrogatePairCount;
        }

        /// <summary>
        /// Check whether the char is a digit or not
        /// check whether the character is in the range <c>0x30 ~ 0x39</c>
        /// </summary>
        /// <param name="ch">the char value to check</param>
        /// <returns>true if the char is an ASCII digit</returns>
        public static bool IsDigit(char ch)
        {
            return ch >= '0' && ch <= '9';
        }

        /// <summary>
        /// Get the numeric value of the digit, or -1.
        /// If the character is in the range <c>0x30 ~ 0x39</c>, return its int value (0~9), otherwise, return -1
        /// </summary>
        /// <param name="ch">the char value to check</param>
        /// <returns>the numeric value of the digit, or -1</returns>
        public static int GetDigit(char ch)
        {
            return IsDigit(ch) ? ch - '0' : -1;
        }

        //get the number of precision of the value
        //the parameters are in compiled form (from getActualValue)
        public virtual int GetPrecision(object value)
        {
            return 0;
        }

        //whether this value has a precision. false indicate it's a special value.
        public virtual bool HasPrecision(object value)
        {
            return false;
        }

        public virtual bool HasTimeZone(object value)
        {
            return false;
        }
    }
}
