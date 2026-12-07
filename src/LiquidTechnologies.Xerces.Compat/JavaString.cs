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

using System;
using System.Globalization;
using System.IO;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// <c>java.lang.String</c> behaviour that differs from .NET, as extension methods so ported
    /// code keeps the Java expression shape (<c>s.trim()</c> → <c>s.JavaTrim()</c>).
    /// </summary>
    public static class JavaStringExtensions
    {
        /// <summary>
        /// Java <c>StringBuffer.delete(start, end)</c>: removes the characters from start up to
        /// (not including) end, which may be past the length.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">if start is negative, past the length or greater than end.</exception>
        public static System.Text.StringBuilder Delete(this System.Text.StringBuilder sb, int start, int end)
        {
            if (end > sb.Length)
            {
                end = sb.Length;
            }
            if (start < 0 || start > end)
            {
                throw new ArgumentOutOfRangeException(nameof(start));
            }
            return sb.Remove(start, end - start);
        }

        /// <summary>Java <c>String.codePointAt(index)</c>.</summary>
        public static int CodePointAt(this string s, int index)
        {
            char c = s[index];
            if (char.IsHighSurrogate(c) && index + 1 < s.Length && char.IsLowSurrogate(s[index + 1]))
            {
                return char.ConvertToUtf32(c, s[index + 1]);
            }
            return c;
        }

        /// <summary>Java <c>String.codePoints()</c>, collected (callers only call <c>toArray()</c> on it).</summary>
        public static System.Collections.Generic.List<int> CodePoints(this string s)
        {
            var result = new System.Collections.Generic.List<int>(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                int cp = CodePointAt(s, i);
                if (cp > 0xFFFF)
                {
                    i++;
                }
                result.Add(cp);
            }
            return result;
        }

        /// <summary>Java <c>String.getBytes()</c>: the default charset, UTF-8 (Java 18+), unpaired surrogates as <c>?</c>.</summary>
        public static sbyte[] GetBytes(this string s)
        {
            byte[] b = System.Text.Encoding.GetEncoding("utf-8", new System.Text.EncoderReplacementFallback("?"),
                                                         System.Text.DecoderFallback.ReplacementFallback).GetBytes(s);
            sbyte[] r = new sbyte[b.Length];
            Buffer.BlockCopy(b, 0, r, 0, b.Length);
            return r;
        }

        /// <summary>
        /// Java <c>String.replaceAll(regex, replacement)</c>. The regex is run by .NET (the patterns
        /// the port meets are plain); the replacement has Java's syntax: <c>$n</c> is group n,
        /// <c>\x</c> is a literal x.
        /// </summary>
        /// <exception cref="ArgumentException">a malformed replacement (Java IllegalArgumentException).</exception>
        public static string ReplaceAll(this string s, string regex, string replacement)
        {
            var re = new System.Text.RegularExpressions.Regex(regex, System.Text.RegularExpressions.RegexOptions.CultureInvariant);
            return re.Replace(s, m => JavaReplacement(m, replacement));
        }

        /// <summary>
        /// Java <c>String.replaceFirst(regex, replacement)</c>: as <see cref="ReplaceAll"/>, for the
        /// first match only.
        /// </summary>
        /// <exception cref="ArgumentException">a malformed replacement (Java IllegalArgumentException).</exception>
        public static string ReplaceFirst(this string s, string regex, string replacement)
        {
            var re = new System.Text.RegularExpressions.Regex(regex, System.Text.RegularExpressions.RegexOptions.CultureInvariant);
            return re.Replace(s, m => JavaReplacement(m, replacement), 1);
        }

        private static string JavaReplacement(System.Text.RegularExpressions.Match m, string replacement)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < replacement.Length; i++)
            {
                char c = replacement[i];
                if (c == '\\')
                {
                    if (++i >= replacement.Length)
                    {
                        throw new ArgumentException("character to be escaped is missing");
                    }
                    sb.Append(replacement[i]);
                }
                else if (c == '$')
                {
                    if (++i >= replacement.Length || replacement[i] < '0' || replacement[i] > '9')
                    {
                        throw new ArgumentException("Illegal group reference");
                    }
                    int g = replacement[i] - '0';
                    while (i + 1 < replacement.Length && replacement[i + 1] >= '0' && replacement[i + 1] <= '9'
                           && g * 10 + (replacement[i + 1] - '0') < m.Groups.Count)
                    {
                        g = g * 10 + (replacement[++i] - '0');
                    }
                    if (g >= m.Groups.Count)
                    {
                        throw new ArgumentOutOfRangeException("No group " + g, (Exception?)null);
                    }
                    if (m.Groups[g].Success)
                    {
                        sb.Append(m.Groups[g].Value);
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        /// <summary>Java <c>String.getBytes(charsetName)</c> (Java byte is C# sbyte).</summary>
        /// <exception cref="ArgumentException">if the charset is unknown (Java UnsupportedEncodingException).</exception>
        public static sbyte[] GetBytes(this string s, string charsetName)
        {
            byte[] b = JavaCharset.ForOutput(charsetName).GetBytes(s);
            sbyte[] r = new sbyte[b.Length];
            Buffer.BlockCopy(b, 0, r, 0, b.Length);
            return r;
        }

        /// <summary>Java <c>StringBuffer.setCharAt(index, c)</c>.</summary>
        public static void SetCharAt(this System.Text.StringBuilder sb, int index, char c)
        {
            sb[index] = c;
        }

        /// <summary>Java <c>StringBuffer.deleteCharAt(index)</c>.</summary>
        public static System.Text.StringBuilder DeleteCharAt(this System.Text.StringBuilder sb, int index)
        {
            return sb.Remove(index, 1);
        }

        /// <summary>Java <c>List.subList(from, to)</c>, as a copy (callers do not write through the view).</summary>
        public static System.Collections.Generic.List<T> SubList<T>(this System.Collections.Generic.List<T> list, int fromIndex, int toIndex)
        {
            return list.GetRange(fromIndex, toIndex - fromIndex);
        }
        /// <summary>Java <c>String.trim()</c>: removes leading and trailing chars &lt;= U+0020.</summary>
        public static string JavaTrim(this string s)
        {
            int start = 0;
            int end = s.Length;
            while (start < end && s[start] <= ' ')
            {
                start++;
            }
            while (end > start && s[end - 1] <= ' ')
            {
                end--;
            }
            return (start == 0 && end == s.Length) ? s : s.Substring(start, end - start);
        }

        /// <summary>
        /// Java <c>String.getChars(srcBegin, srcEnd, dst, dstBegin)</c> (end index, not a count).
        /// </summary>
        public static void GetChars(this string s, int srcBegin, int srcEnd, char[] dst, int dstBegin)
        {
            s.CopyTo(srcBegin, dst, dstBegin, srcEnd - srcBegin);
        }

        /// <summary>
        /// Java <c>String.substring(beginIndex, endIndex)</c> (end index, not a length). The
        /// converter emits this only where it could not rewrite the call to
        /// <c>Substring(begin, end - begin)</c>.
        /// </summary>
        public static string JavaSubstring(this string s, int beginIndex, int endIndex)
        {
            return s.Substring(beginIndex, endIndex - beginIndex);
        }

        /// <summary>Java <c>String.substring(beginIndex)</c>.</summary>
        public static string JavaSubstring(this string s, int beginIndex)
        {
            return s.Substring(beginIndex);
        }

        /// <summary>
        /// Java <c>String.indexOf(ch, fromIndex)</c>: a negative start is 0 and a start past the
        /// end gives -1 (.NET <c>IndexOf</c> throws for both).
        /// </summary>
        public static int JavaIndexOf(this string s, char ch, int fromIndex)
        {
            if (fromIndex < 0)
            {
                fromIndex = 0;
            }
            return fromIndex >= s.Length ? -1 : s.IndexOf(ch, fromIndex);
        }

        /// <summary>Java <c>String.indexOf(str, fromIndex)</c> (ordinal; see <see cref="JavaIndexOf(string, char, int)"/>).</summary>
        public static int JavaIndexOf(this string s, string str, int fromIndex)
        {
            if (fromIndex < 0)
            {
                fromIndex = 0;
            }
            if (fromIndex > s.Length)
            {
                return str.Length == 0 ? s.Length : -1;
            }
            return s.IndexOf(str, fromIndex, StringComparison.Ordinal);
        }

        /// <summary>
        /// Java <c>String.lastIndexOf(ch, fromIndex)</c>: searches backwards from
        /// <paramref name="fromIndex"/>; a start past the end searches the whole string and a
        /// negative start gives -1.
        /// </summary>
        public static int JavaLastIndexOf(this string s, char ch, int fromIndex)
        {
            if (fromIndex < 0)
            {
                return -1;
            }
            if (fromIndex >= s.Length)
            {
                fromIndex = s.Length - 1;
            }
            return fromIndex < 0 ? -1 : s.LastIndexOf(ch, fromIndex);
        }

        /// <summary>
        /// Java <c>String.lastIndexOf(str, fromIndex)</c>: the largest k &lt;= fromIndex at which
        /// <paramref name="str"/> starts (.NET <c>LastIndexOf</c> instead requires the whole match
        /// to end by the start index).
        /// </summary>
        public static int JavaLastIndexOf(this string s, string str, int fromIndex)
        {
            int k = Math.Min(fromIndex, s.Length - str.Length);
            for (; k >= 0; k--)
            {
                if (string.CompareOrdinal(s, k, str, 0, str.Length) == 0)
                {
                    return k;
                }
            }
            return -1;
        }

        /// <summary>
        /// Java <c>String.split(regex)</c>: splits on the regular expression and drops trailing
        /// empty strings (an empty input gives one empty string).
        /// </summary>
        public static string[] JavaSplit(this string s, string regex)
        {
            if (s.Length == 0)
            {
                return new[] { "" };
            }
            string[] parts = System.Text.RegularExpressions.Regex.Split(s, regex, System.Text.RegularExpressions.RegexOptions.CultureInvariant);
            int n = parts.Length;
            while (n > 0 && parts[n - 1].Length == 0)
            {
                n--;
            }
            if (n == parts.Length)
            {
                return parts;
            }
            string[] r = new string[n];
            Array.Copy(parts, r, n);
            return r;
        }

        /// <summary>Java <c>String.intern()</c>.</summary>
        public static string Intern(this string s)
        {
            return string.Intern(s);
        }

        /// <summary>Java <c>String.equalsIgnoreCase</c> (ordinal, case-insensitive; <c>null</c>-safe argument).</summary>
        public static bool EqualsIgnoreCase(this string s, string other)
        {
            return other != null && string.Equals(s, other, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Java <c>String.compareTo</c>: the difference of the first differing UTF-16 code units,
        /// else the difference of the lengths.
        /// </summary>
        public static int CompareToOrdinal(this string s, string other)
        {
            if (s == null || other == null)
            {
                throw new NullReferenceException();
            }
            int n = Math.Min(s.Length, other.Length);
            for (int i = 0; i < n; i++)
            {
                if (s[i] != other[i])
                {
                    return s[i] - other[i];
                }
            }
            return s.Length - other.Length;
        }

        /// <summary>Java <c>String.hashCode()</c> (stable across processes, unlike .NET's).</summary>
        public static int JavaHashCode(this string s)
        {
            int h = 0;
            foreach (char c in s)
            {
                h = unchecked((31 * h) + c);
            }
            return h;
        }

        /// <summary>Java <c>String.regionMatches</c>.</summary>
        public static bool RegionMatches(this string s, bool ignoreCase, int toffset, string other, int ooffset, int len)
        {
            if (toffset < 0 || ooffset < 0 || toffset > (long)s.Length - len || ooffset > (long)other.Length - len)
            {
                return false;
            }
            return string.Compare(s, toffset, other, ooffset, len,
                ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) == 0;
        }

        /// <summary>Java <c>String.regionMatches</c> (case-sensitive).</summary>
        public static bool RegionMatches(this string s, int toffset, string other, int ooffset, int len)
        {
            return RegionMatches(s, false, toffset, other, ooffset, len);
        }

        /// <summary>Java <c>Throwable.printStackTrace()</c>.</summary>
        public static void PrintStackTrace(this Exception e)
        {
            Console.Error.WriteLine(e);
        }

        /// <summary>Java <c>Throwable.printStackTrace(PrintWriter)</c>.</summary>
        public static void PrintStackTrace(this Exception e, TextWriter writer)
        {
            writer.WriteLine(e);
        }

        private const string SuppressedKey = "LiquidTechnologies.Xerces.Compat.Suppressed";

        /// <summary>
        /// Java <c>Throwable.addSuppressed</c>: .NET exceptions have no suppressed list, so it is kept
        /// in <see cref="Exception.Data"/> (read it back with <see cref="GetSuppressed"/>).
        /// </summary>
        public static void AddSuppressed(this Exception e, Exception exception)
        {
            if (exception == e)
            {
                throw new ArgumentException("Self-suppression not permitted", nameof(exception));
            }
            if (exception == null)
            {
                throw new ArgumentNullException(nameof(exception), "Cannot suppress a null exception.");
            }
            if (!(e.Data[SuppressedKey] is System.Collections.Generic.List<Exception> list))
            {
                list = new System.Collections.Generic.List<Exception>();
                e.Data[SuppressedKey] = list;
            }
            list.Add(exception);
        }

        /// <summary>Java <c>Throwable.getSuppressed</c>.</summary>
        public static Exception[] GetSuppressed(this Exception e)
        {
            return e.Data[SuppressedKey] is System.Collections.Generic.List<Exception> list
                ? list.ToArray() : new Exception[0];
        }
    }

    /// <summary>Static <c>java.lang.String</c> helpers.</summary>
    public static class JavaString
    {
        /// <summary>Java <c>String.valueOf(Object)</c>: <c>"null"</c> for <c>null</c>.</summary>
        public static string ValueOf(object o)
        {
            switch (o)
            {
                case null:
                    return "null";
                case bool b:
                    return b ? "true" : "false";
                case double d:
                    return JavaDouble.ToString(d);
                case float f:
                    return JavaFloat.ToString(f);
                case char[] chars:
                    return new string(chars);
                case IFormattable formattable:
                    return formattable.ToString(null, CultureInfo.InvariantCulture);
                default:
                    return o.ToString();
            }
        }

        /// <summary>
        /// Java <c>new String(byte[])</c>: decodes with the default charset, UTF-8 (Java 18+;
        /// malformed input becomes U+FFFD, as in Java).
        /// </summary>
        public static string NewString(sbyte[] bytes)
        {
            byte[] b = new byte[bytes.Length];
            Buffer.BlockCopy(bytes, 0, b, 0, bytes.Length);
            return new System.Text.UTF8Encoding(false, false).GetString(b);
        }

        /// <summary>Java <c>String.valueOf(char[], int, int)</c>.</summary>
        public static string ValueOf(char[] data, int offset, int count)
        {
            return new string(data, offset, count);
        }
    }
}
