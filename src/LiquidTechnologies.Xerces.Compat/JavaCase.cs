/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Globalization;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>String.toUpperCase()</c> / <c>toLowerCase()</c> in a locale other than tr, az and lt
    /// (the oracles run in en-US): the full Unicode case mappings, so <c>"straße"</c> becomes
    /// <c>"STRASSE"</c> and U+0130 becomes <c>"i̇"</c>, from the table JavaCaseData.cs that
    /// tools/oracle/JavaCaseGen.java generates from the JDK. .NET's <c>ToUpperInvariant</c> maps one
    /// char to one char and follows the platform's Unicode data (NLS on .NET Framework, ICU on .NET).
    /// Used where the result is data (the XPath functions fn:upper-case and fn:lower-case); names and
    /// keywords keep <c>ToUpperInvariant</c>.
    /// </summary>
    public static class JavaCase
    {
        private const int CapitalSigma = 0x03A3;

        /// <summary>Java <c>s.toUpperCase()</c>.</summary>
        public static string ToJavaUpperCase(this string s)
        {
            return Map(s, JavaCaseData.UpperKeys, JavaCaseData.UpperValues, false);
        }

        /// <summary>
        /// Java <c>s.toLowerCase()</c>, with Java's Final_Sigma rule: a capital sigma that ends a word
        /// after a cased letter becomes U+03C2. Word boundaries are approximated by letters, digits
        /// and marks (Java asks a word BreakIterator).
        /// </summary>
        public static string ToJavaLowerCase(this string s)
        {
            return Map(s, JavaCaseData.LowerKeys, JavaCaseData.LowerValues, true);
        }

        private static string Map(string s, int[] keys, string[] values, bool lower)
        {
            if (s == null)
            {
                throw new NullReferenceException();
            }
            StringBuilder? sb = null;
            for (int i = 0; i < s.Length;)
            {
                int cp = CodePointAt(s, i);
                int n = cp > 0xFFFF ? 2 : 1;
                string? mapped = null;
                if (lower && cp == CapitalSigma && IsFinalCased(s, i))
                {
                    mapped = "ς";
                }
                else
                {
                    int k = Array.BinarySearch(keys, cp);
                    if (k >= 0)
                    {
                        mapped = values[k];
                    }
                }
                if (mapped != null && sb == null)
                {
                    sb = new StringBuilder(s.Length + 8);
                    sb.Append(s, 0, i);
                }
                if (sb != null)
                {
                    if (mapped != null)
                    {
                        sb.Append(mapped);
                    }
                    else
                    {
                        sb.Append(s, i, n);
                    }
                }
                i += n;
            }
            return sb == null ? s : sb.ToString();
        }

        /// <summary>As Java's ConditionalSpecialCasing.isFinalCased.</summary>
        private static bool IsFinalCased(string s, int index)
        {
            for (int i = index; i > 0;)
            {
                int cp = CodePointBefore(s, i);
                if (!IsWordChar(cp))
                {
                    return false;
                }
                if (IsCased(cp))
                {
                    for (int j = index + 1; j < s.Length;)
                    {
                        int c = CodePointAt(s, j);
                        if (!IsWordChar(c))
                        {
                            break;
                        }
                        if (IsCased(c))
                        {
                            return false;
                        }
                        j += c > 0xFFFF ? 2 : 1;
                    }
                    return true;
                }
                i -= cp > 0xFFFF ? 2 : 1;
            }
            return false;
        }

        private static int CodePointAt(string s, int i)
        {
            return char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])
                ? char.ConvertToUtf32(s[i], s[i + 1]) : s[i];
        }

        private static int CodePointBefore(string s, int i)
        {
            return char.IsLowSurrogate(s[i - 1]) && i - 2 >= 0 && char.IsHighSurrogate(s[i - 2])
                ? char.ConvertToUtf32(s[i - 2], s[i - 1]) : s[i - 1];
        }

        private static UnicodeCategory Category(int cp)
        {
            return cp > 0xFFFF
                ? CharUnicodeInfo.GetUnicodeCategory(char.ConvertFromUtf32(cp), 0)
                : CharUnicodeInfo.GetUnicodeCategory((char)cp);
        }

        private static bool IsCased(int cp)
        {
            UnicodeCategory c = Category(cp);
            return c == UnicodeCategory.UppercaseLetter || c == UnicodeCategory.LowercaseLetter
                || c == UnicodeCategory.TitlecaseLetter;
        }

        private static bool IsWordChar(int cp)
        {
            switch (Category(cp))
            {
                case UnicodeCategory.UppercaseLetter:
                case UnicodeCategory.LowercaseLetter:
                case UnicodeCategory.TitlecaseLetter:
                case UnicodeCategory.ModifierLetter:
                case UnicodeCategory.OtherLetter:
                case UnicodeCategory.NonSpacingMark:
                case UnicodeCategory.SpacingCombiningMark:
                case UnicodeCategory.EnclosingMark:
                case UnicodeCategory.DecimalDigitNumber:
                case UnicodeCategory.ConnectorPunctuation:
                    return true;
                default:
                    return false;
            }
        }
    }
}
