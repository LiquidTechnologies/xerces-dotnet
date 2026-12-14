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
// (org/apache/xerces/dom/XPathCollationSupport.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using System.Globalization;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// This class provides, collation support for XalanJ's XPath 3.1
    /// implementation.
    ///
    /// Ref : https://www.w3.org/TR/xpath-functions-31/#collations
    /// </summary>
    public class XPathCollationSupport
    {
        public static readonly string UNICODE_CODEPOINT_COLLATION_URI = "http://www.w3.org/2005/xpath-functions/collation/codepoint";

        public static readonly string UNICODE_COLLATION_ALGORITHM_URI = "http://www.w3.org/2013/collation/UCA";

        public static readonly string HTML_ASCII_CASE_INSENSITIVE_COLLATION_URI = "http://www.w3.org/2005/xpath-functions/collation/html-ascii-case-insensitive";

        private const string UCA_KEYWORD_FALLBACK = "fallback";

        private const string UCA_FALLBACK_YES = "yes";

        private const string UCA_FALLBACK_NO = "no";

        private const string UCA_KEYWORD_LANG = "lang";

        private const string UCA_KEYWORD_STRENGTH = "strength";

        private const string UCA_STRENGTH_PRIMARY = "primary";

        private const string UCA_STRENGTH_SECONDARY = "secondary";

        private const string UCA_STRENGTH_TERTIARY = "tertiary";

        private const string UCA_STRENGTH_IDENTICAL = "identical";

        private const string DEFAULT_UCA_FALLBACK_VALUE = UCA_FALLBACK_YES;

        private readonly CultureInfo DEFAULT_UCA_LOCALE = CultureInfo.CurrentCulture;

        private const string DEFAULT_UCA_STRENGTH_VALUE = UCA_STRENGTH_TERTIARY;

        private const string UCA_QUERY_STRING_PREFIX = "?";

        private const string UCA_QUERY_STRING_PARTS_DELIM = ";";

        private const string UCA_QUERY_STRING_PART_SUB_DELIM = "=";

        private List<UCAParameter> fUcaSupportedParameters = new List<UCAParameter>();

        private string fQueryStrFallbackValue = null;

        private string fDefaultCollationUri = null;

        /// <summary>Class constructor.</summary>
        public XPathCollationSupport(string defaultCollationUri)
        {
            fDefaultCollationUri = defaultCollationUri;
            BuildSupportedUCAParamList();
        }

        /// <summary>This method, compares two string values, using a specified collation.</summary>
        /// <param name="str1">the first string</param>
        /// <param name="str2">the second string</param>
        /// <param name="collationUri">collation uri</param>
        /// <returns>
        /// the string comparison result represented as an integer value. The value -1
        ///                           indicates that string 'str1' collates before string 'str2', the value 1
        ///                           indicates that string 'str1' collates after string 'str2', the value 0
        ///                           indicates that string 'str1' is equal to string 'str2'.
        /// </returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException"></exception>
        public virtual int CompareStringsUsingCollation(string str1, string str2, string collationUri)
        {
            int comparisonResult = 0;

            if (UNICODE_CODEPOINT_COLLATION_URI.Equals(collationUri, StringComparison.Ordinal)) {
               comparisonResult = CompareStringsUsingUnicodeCodepointCollation(str1, str2);
            }
            else if (collationUri.StartsWith(UNICODE_COLLATION_ALGORITHM_URI, StringComparison.Ordinal)) {
               try {
                  Collator strComparisonCollator = GetUCACollatorFromCollationUri(collationUri);

                  if (strComparisonCollator != null) {
                     comparisonResult = strComparisonCollator.Compare(str1, str2);
                  }
                  else if (UCA_FALLBACK_YES.Equals(fQueryStrFallbackValue, StringComparison.Ordinal)) {
                     comparisonResult = CompareStringsUsingCollation(str1, str2, fDefaultCollationUri);
                  }
                  else {
                     throw new LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException("FOCH0002 : The requested collation '" + collationUri +
                                                                                                                        "' is not supported.");
                  }
               }
               catch (LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException ex) {
                  throw new LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException(ex.Message);
               }

               if (comparisonResult < 0) {
                  comparisonResult = -1;
               }
               else if (comparisonResult > 0) {
                  comparisonResult = 1;
               }
            }
            else if (HTML_ASCII_CASE_INSENSITIVE_COLLATION_URI.Equals(collationUri, StringComparison.Ordinal)) {
               int str1Len = str1.Length;
               int str2Len = str2.Length;

               int idx1 = 0;
               int idx2 = 0;

               while (true) {
                  if (idx1 == str1Len) {
                     if (idx2 == str2Len) {
                        comparisonResult = 0;
                        break;
                     } else {
                        comparisonResult = -1;
                        break;
                     }
                  }

                  if (idx2 == str2Len) {
                     comparisonResult = 1;
                     break;
                  }

                  int codepoint1 = str1.CodePointAt(idx1);
                  idx1 += 1;

                  int codepoint2 = str2.CodePointAt(idx2);
                  idx2 += 1;

                  if ((codepoint1 >= 'a') && (codepoint1 <= 'z')) {
                     codepoint1 += 'A' - 'a';
                  }

                  if ((codepoint2 >= 'a') && (codepoint2 <= 'z')) {
                     codepoint2 += 'A' - 'a';
                  }

                  int codepointDiff = codepoint1 - codepoint2;
                  if (codepointDiff != 0) {
                     if (codepointDiff < 0) {
                        comparisonResult = -1;
                     }
                     else {
                        comparisonResult = 1;
                     }
                     break;
                  }
               }
            }
            else {
               throw new LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException("FOCH0002 : The requested collation '" + collationUri + "' "
                                                                                                                + "is not supported.");
            }

            return comparisonResult;
        }

        /// <summary>
        /// Given a string, get a corresponding primitive integer array of
        /// the codepoints of all the characters of the string in order.
        /// </summary>
        public virtual int[] GetCodepointsFromString(string str)
        {
            int[] codePointsArr = null;

            codePointsArr = (str.CodePoints()).ToArray();

            return codePointsArr;
        }

        /// <summary>
        /// This method compares, two string values using 'Unicode Codepoint Collation'
        /// as specified by XPath 3.1 F&O spec.
        /// </summary>
        /// <param name="str1">the first string</param>
        /// <param name="str2">the second string</param>
        /// <returns>an integer value denoting, the result of comparison</returns>
        private int CompareStringsUsingUnicodeCodepointCollation(string str1, string str2)
        {
            int comparisonResult = 0;

            int[] codePointsArr1 = GetCodepointsFromString(str1);
            int[] codePointsArr2 = GetCodepointsFromString(str2);

            comparisonResult = CompareCodepointArrays(codePointsArr1, codePointsArr2);

            return comparisonResult;
        }

        /// <summary>
        /// This method compares two int[] arrays comprising unicode codepoints
        /// (corresponding to the strings to be compared), according to 'Unicode
        /// Codepoint Collation' as defined by XPath 3.1 F&O spec.
        /// </summary>
        private int CompareCodepointArrays(int[] codePointsArr1, int[] codePointsArr2)
        {

            int comparisonResult = 0;

            if (((codePointsArr1 == null) || (codePointsArr1.Length == 0)) &&
                ((codePointsArr2 == null) || (codePointsArr2.Length == 0))) {
               // both strings are equal
               comparisonResult = 0;
            }
            else if (((codePointsArr1 == null) || (codePointsArr1.Length == 0)) &&
                     ((codePointsArr2 != null) && (codePointsArr2.Length > 0))) {
               // the first string collates before the second one
               comparisonResult = -1;
            }
            else if (((codePointsArr1 != null) && (codePointsArr1.Length > 0)) &&
                     ((codePointsArr2 == null) || (codePointsArr2.Length == 0))) {
               // the first string collates after the second one
               comparisonResult = 1;
            }
            else {
               // both the strings to be compared, have non empty code point
               // arrays.
               int arr1FirstCodepoint = codePointsArr1[0];
               int arr2FirstCodepoint = codePointsArr2[0];
               if (arr1FirstCodepoint < arr2FirstCodepoint) {
                  comparisonResult = -1;
               }
               else if (arr1FirstCodepoint > arr2FirstCodepoint) {
                  comparisonResult = 1;
               }
               else {
                  List<int> list1 = GetIntegerListFromIntArray(codePointsArr1);
                  List<int> list2 = GetIntegerListFromIntArray(codePointsArr2);

                  // get all, except the first item in the list 'list1'
                  list1 = list1.SubList(1, list1.Count);

                  // get all, except the first item in the list 'list2'
                  list2 = list2.SubList(1, list2.Count);

                  // recursive call to this function
                  comparisonResult = CompareCodepointArrays(GetIntArrayFromIntegerList(list1),
                                                                            GetIntArrayFromIntegerList(list2));
               }
            }

            return comparisonResult;
        }

        /// <summary>
        /// Given an array of primitive integers, get the corresponding
        /// list of type List<Integer>.
        /// </summary>
        private List<int> GetIntegerListFromIntArray(int[] intArr)
        {
            List<int> integerList = new List<int>();

            for (int idx = 0; idx < intArr.Length; idx++) {
               integerList.Add(intArr[idx]);
            }

            return integerList;
        }

        /// <summary>
        /// Given a list of type List<Integer>, get the corresponding array
        /// of primitive integers.
        /// </summary>
        private int[] GetIntArrayFromIntegerList(List<int> integerList)
        {
            int[] intArray = new int[integerList.Count];

            for (int idx = 0; idx < integerList.Count; idx++) {
               intArray[idx] = (integerList[idx]);
            }

            return intArray;
        }

        /// <summary>
        /// This method implements, 'Unicode Collation Algorithm' as specified by XPath 3.1 F&O spec
        /// (which in turn is based on UTS #10 [Unicode Technical Standard #10 : Unicode Collation
        /// Algorithm]).
        /// </summary>
        /// <param name="collationUri">
        /// the requested collation uri, during XPath 3.1 string comparisons,
        ///                         and sorting of strings.
        /// </param>
        /// <returns>
        /// a configured Java object of type java.text.Collator, that callers of
        ///                         this method can use to do locale specific string comparisons.
        /// </returns>
        /// <exception cref="TransformerException"></exception>
        private Collator GetUCACollatorFromCollationUri(string collationUri)
        {

            Collator strComparisonCollator = null;

            try {
                if (collationUri.Equals(UNICODE_COLLATION_ALGORITHM_URI, StringComparison.Ordinal)) {
                   strComparisonCollator = GetDefaultUCACollator();
                }
                else {
                   int ucaUriPrefixLength = UNICODE_COLLATION_ALGORITHM_URI.Length;
                   string uriAndQueryStrDelim = collationUri.Substring(ucaUriPrefixLength, (ucaUriPrefixLength + 1) - ucaUriPrefixLength);

                   if (UCA_QUERY_STRING_PREFIX.Equals(uriAndQueryStrDelim, StringComparison.Ordinal)) {
                      string uriQueryStr = collationUri.Substring(collationUri.IndexOf(UCA_QUERY_STRING_PREFIX, StringComparison.Ordinal) + 1);
                      Dictionary<string, string> queryStrMap = GetUCAQueryStrComponents(uriQueryStr);

                      string queryStrFallbackValue = queryStrMap.Get(UCA_KEYWORD_FALLBACK);
                      string queryStrLangCode = queryStrMap.Get(UCA_KEYWORD_LANG);
                      string queryStrStrengthValue = queryStrMap.Get(UCA_KEYWORD_STRENGTH);

                      if (queryStrFallbackValue == null) {
                         fQueryStrFallbackValue = DEFAULT_UCA_FALLBACK_VALUE;
                      }
                      else {
                         fQueryStrFallbackValue = queryStrFallbackValue;
                      }

                      if (queryStrLangCode == null) {
                         queryStrLangCode = JavaLocale.GetCountry(DEFAULT_UCA_LOCALE);
                      }

                      if (queryStrStrengthValue == null) {
                         queryStrStrengthValue = DEFAULT_UCA_STRENGTH_VALUE;
                      }

                      strComparisonCollator = Collator.GetInstance(new CultureInfo(queryStrLangCode));

                      switch (queryStrStrengthValue) {
                         case UCA_STRENGTH_PRIMARY :
                            strComparisonCollator.SetStrength(Collator.PRIMARY);
                            break;
                         case UCA_STRENGTH_SECONDARY :
                            strComparisonCollator.SetStrength(Collator.SECONDARY);
                            break;
                         case UCA_STRENGTH_TERTIARY :
                            strComparisonCollator.SetStrength(Collator.TERTIARY);
                            break;
                         case UCA_STRENGTH_IDENTICAL :
                            strComparisonCollator.SetStrength(Collator.IDENTICAL);
                            break;
                         default:
                            // no op
                             break; // PORT: Java falls out of the switch
                      }
                   }
                   else {
                      throw new TransformerException("FOCH0002 : The first character if present after collation uri '" +
                                                                             UNICODE_COLLATION_ALGORITHM_URI + "' must be "
                                                                             + "'" + UCA_QUERY_STRING_PREFIX + "', to denote the "
                                                                             + "start of query string within the collation uri.");
                   }
                }
            }
            catch (Exception ex) {
                throw new TransformerException(ex.Message);
            }

            return strComparisonCollator;
        }

        /// <summary>
        /// Get the java.text.Collator object, corresponding to XalanJ's
        /// default collation when using 'Unicode Collation Algorithm' (UCA).
        /// </summary>
        private Collator GetDefaultUCACollator()
        {

            Collator strComparisonCollator = Collator.GetInstance(DEFAULT_UCA_LOCALE);

            switch (DEFAULT_UCA_STRENGTH_VALUE) {
                case UCA_STRENGTH_PRIMARY :
                   #pragma warning disable CS0162 // PORT: unreachable in the Java source too
                   strComparisonCollator.SetStrength(Collator.PRIMARY);
                   #pragma warning restore CS0162
                   break;
                case UCA_STRENGTH_SECONDARY :
                   #pragma warning disable CS0162 // PORT: unreachable in the Java source too
                   strComparisonCollator.SetStrength(Collator.SECONDARY);
                   #pragma warning restore CS0162
                   break;
                case UCA_STRENGTH_TERTIARY :
                   strComparisonCollator.SetStrength(Collator.TERTIARY);
                   break;
                case UCA_STRENGTH_IDENTICAL :
                   #pragma warning disable CS0162 // PORT: unreachable in the Java source too
                   strComparisonCollator.SetStrength(Collator.IDENTICAL);
                   #pragma warning restore CS0162
                   break;
                default :
                   // no op
            }

            return strComparisonCollator;
        }

        /// <summary>
        /// From the requested collation uri, build a corresponding java.util.Map
        /// object representation.
        /// </summary>
        private Dictionary<string, string> GetUCAQueryStrComponents(string uriQueryStr)
        {
            Dictionary<string, string> queryStrMap = new Dictionary<string, string>();

            string[] queryStrParts = uriQueryStr.JavaSplit(UCA_QUERY_STRING_PARTS_DELIM);

            for (int idx = 0; idx < queryStrParts.Length; idx++) {
               string queryStrPart = queryStrParts[idx];
               int delimIdx = queryStrPart.IndexOf(UCA_QUERY_STRING_PART_SUB_DELIM, StringComparison.Ordinal);
               string keyword = queryStrPart.Substring(0, delimIdx);
               string value = queryStrPart.Substring(delimIdx + 1);
               if (!queryStrMap.ContainsKey(keyword)) {
                  if (IsUCAKeywordAndValueOk(keyword, value)) {
                     queryStrMap.Put(keyword, value);
                  }
                  else {
                     throw new TransformerException("FOCH0002 : The keyword '"+keyword+"' and corresponding value '" +
                                                                                           value + "', provided within the "
                                                                                           + "requested collation uri is not supported.");
                  }
               }
               else {
                  throw new TransformerException("FOCH0002 : The keyword '" + keyword + "' occurs more than once, within "
                                                                                             + "the specified collation uri.");
               }
            }

            return queryStrMap;
        }

        /// <summary>
        /// Check whether, within requested collation uri's query string, the given
        /// keyword and value is supported by XalanJ's XPath 3.1 processor.
        /// </summary>
        private bool IsUCAKeywordAndValueOk(string keyword, string value)
        {
            bool isUCAKeywordAndValueOk = false;

            for (int idx = 0; idx < fUcaSupportedParameters.Count; idx++) {
               UCAParameter ucaParameter = fUcaSupportedParameters[idx];
               if ((ucaParameter.KeywordName).Equals(keyword, StringComparison.Ordinal)) {
                  List<string> paramValues = ucaParameter.ParamValues;
                  if (paramValues.Contains(value)) {
                     isUCAKeywordAndValueOk = true;
                     break;
                  }
               }
            }

            return isUCAKeywordAndValueOk;
        }

        /// <summary>
        /// This method configures, the collation support provided by
        /// XalanJ XPath 3.1 implementation.
        /// </summary>
        private void BuildSupportedUCAParamList()
        {
            List<string> fallbackList = new List<string>();
            fallbackList.Add(UCA_FALLBACK_YES);
            fallbackList.Add(UCA_FALLBACK_NO);
            UCAParameter ucaFallbackParam = new UCAParameter(this, UCA_KEYWORD_FALLBACK, fallbackList);

            string[] isoLanguageCodes = JavaLocale.GetISOLanguages();
            List<string> isoLanguageList = JavaArrays.AsList(isoLanguageCodes);
            UCAParameter ucaLanguageParam = new UCAParameter(this, UCA_KEYWORD_LANG, isoLanguageList);

            List<string> collationStrengthList = new List<string>();
            collationStrengthList.Add(UCA_STRENGTH_PRIMARY);
            collationStrengthList.Add(UCA_STRENGTH_SECONDARY);
            collationStrengthList.Add(UCA_STRENGTH_TERTIARY);
            collationStrengthList.Add(UCA_STRENGTH_IDENTICAL);
            UCAParameter ucaCollationStrengthParam = new UCAParameter(this, UCA_KEYWORD_STRENGTH, collationStrengthList);

            fUcaSupportedParameters.Add(ucaFallbackParam);
            fUcaSupportedParameters.Add(ucaLanguageParam);
            fUcaSupportedParameters.Add(ucaCollationStrengthParam);
        }

        /// <summary>
        /// An object of this class, stores data for one 'Unicode
        /// Collation Algorithm' (UCA) collation uri query parameter/
        /// keyword (the words 'parameter' and 'keyword' are synonym,
        /// here).
        ///
        /// XalanJ's XPath 3.1 implementation, currently supports only
        /// following UCA parameters : 'fallback', 'lang', 'strength'.
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private class UCAParameter
        {
            private readonly XPathCollationSupport outer;

            // Variable denoting, UCA keyword name (for e.g,
            // 'fallback', 'lang', 'strength').
            private string keywordName;

            // Variable denoting, permitted values for an UCA keyword (for e.g,
            // the 'fallback' parameter has possible values 'yes', 'no'. The
            // 'strength' parameter has possible values 'primary', 'secondary',
            // 'tertiary', 'identical').
            private List<string> paramValues;

            public UCAParameter(XPathCollationSupport outer, string keywordName, List<string> paramValues)
            {
                this.outer = outer;
                this.keywordName = keywordName;
                this.paramValues = paramValues;
            }

            public virtual string KeywordName
            {
                get
                {
                    return keywordName;
                }
            }

            public virtual List<string> ParamValues
            {
                get
                {
                    return paramValues;
                }
            }
        }
    }
}
