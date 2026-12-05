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
using System.Numerics;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary><c>java.lang.Integer</c> parsing and formatting.</summary>
    public static class JavaInteger
    {
        /// <summary>Java <c>Integer.parseInt(s)</c>: optional sign, digits only, no whitespace.</summary>
        /// <exception cref="FormatException">if the string is not a valid int.</exception>
        public static int ParseInt(string s)
        {
            return ParseInt(s, 10);
        }

        /// <summary>Java <c>Integer.parseInt(s, radix)</c>.</summary>
        public static int ParseInt(string s, int radix)
        {
            long v = JavaLong.Parse(s, radix, int.MinValue, int.MaxValue, "int");
            return (int)v;
        }

        /// <summary>Java <c>Integer.toString(i)</c>.</summary>
        public static string ToString(int i)
        {
            return i.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Java <c>Integer.toString(i, radix)</c>.</summary>
        public static string ToString(int i, int radix)
        {
            return JavaLong.ToString(i, radix);
        }

        /// <summary>Java <c>Integer.valueOf(String)</c>.</summary>
        public static int? ValueOf(string s)
        {
            return ParseInt(s);
        }

        /// <summary>Java <c>Integer.valueOf(String, radix)</c>.</summary>
        public static int? ValueOf(string s, int radix)
        {
            return ParseInt(s, radix);
        }

        /// <summary>Java <c>Integer.valueOf(int)</c> (boxing).</summary>
        public static int? ValueOf(int i)
        {
            return i;
        }

        /// <summary>Java <c>Integer.toHexString(i)</c> (unsigned, lower case).</summary>
        public static string ToHexString(int i)
        {
            return ((uint)i).ToString("x", CultureInfo.InvariantCulture);
        }
    }

    /// <summary><c>java.lang.Long</c> parsing and formatting.</summary>
    /// <summary>Java <c>java.lang.Short</c> statics.</summary>
    public static class JavaShort
    {
        /// <summary>Java <c>Short.parseShort(s)</c>.</summary>
        public static short ParseShort(string s)
        {
            return (short)JavaLong.Parse(s, 10, short.MinValue, short.MaxValue, "short");
        }

        /// <summary>Java <c>Short.valueOf(s)</c>.</summary>
        public static short? ValueOf(string s)
        {
            return ParseShort(s);
        }

        /// <summary>Java <c>Short.valueOf(short)</c>.</summary>
        public static short? ValueOf(short s)
        {
            return s;
        }
    }

    /// <summary>Java <c>java.lang.Byte</c> statics (Java byte is C# sbyte).</summary>
    public static class JavaByte
    {
        /// <summary>Java <c>Byte.parseByte(s)</c>.</summary>
        public static sbyte ParseByte(string s)
        {
            return (sbyte)JavaLong.Parse(s, 10, sbyte.MinValue, sbyte.MaxValue, "byte");
        }

        /// <summary>Java <c>Byte.valueOf(s)</c>.</summary>
        public static sbyte? ValueOf(string s)
        {
            return ParseByte(s);
        }

        /// <summary>Java <c>Byte.valueOf(byte)</c>.</summary>
        public static sbyte? ValueOf(sbyte b)
        {
            return b;
        }
    }

    public static class JavaLong
    {
        /// <summary>Java <c>Long.valueOf(s)</c>.</summary>
        public static long? ValueOf(string s)
        {
            return ParseLong(s);
        }

        /// <summary>Java <c>Long.valueOf(long)</c>.</summary>
        public static long? ValueOf(long l)
        {
            return l;
        }

        /// <summary>Java <c>Long.parseLong(s)</c>.</summary>
        public static long ParseLong(string s)
        {
            return Parse(s, 10, long.MinValue, long.MaxValue, "long");
        }

        /// <summary>Java <c>Long.parseLong(s, radix)</c>.</summary>
        public static long ParseLong(string s, int radix)
        {
            return Parse(s, radix, long.MinValue, long.MaxValue, "long");
        }

        internal static long Parse(string s, int radix, long min, long max, string what)
        {
            if (s == null)
            {
                throw new FormatException("null");
            }
            if (s.Length == 0)
            {
                throw new FormatException("For input string: \"\"");
            }
            int i = 0;
            bool negative = false;
            if (s[0] == '-' || s[0] == '+')
            {
                negative = s[0] == '-';
                i = 1;
                if (s.Length == 1)
                {
                    throw new FormatException("For input string: \"" + s + "\"");
                }
            }
            System.Numerics.BigInteger result = System.Numerics.BigInteger.Zero;
            for (; i < s.Length; i++)
            {
                int d = JavaCharacter.Digit(s[i], radix);
                if (d < 0)
                {
                    throw new FormatException("For input string: \"" + s + "\"");
                }
                result = (result * radix) + d;
                if (result > (System.Numerics.BigInteger)max + 1)
                {
                    throw new FormatException("For input string: \"" + s + "\"");
                }
            }
            if (negative)
            {
                result = -result;
            }
            if (result < min || result > max)
            {
                throw new FormatException("For input string: \"" + s + "\" (out of " + what + " range)");
            }
            return (long)result;
        }

        /// <summary>Java <c>Long.toString(l)</c>.</summary>
        public static string ToString(long l)
        {
            return l.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Java <c>Long.toString(l, radix)</c>.</summary>
        public static string ToString(long l, int radix)
        {
            if (radix < 2 || radix > 36)
            {
                radix = 10;
            }
            if (radix == 10)
            {
                return l.ToString(CultureInfo.InvariantCulture);
            }
            if (l == 0)
            {
                return "0";
            }
            var sb = new StringBuilder();
            bool neg = l < 0;
            System.Numerics.BigInteger v = System.Numerics.BigInteger.Abs(l);
            while (!v.IsZero)
            {
                int d = (int)(v % radix);
                sb.Insert(0, (char)(d < 10 ? '0' + d : 'a' + d - 10));
                v /= radix;
            }
            if (neg)
            {
                sb.Insert(0, '-');
            }
            return sb.ToString();
        }
    }

    /// <summary><c>java.lang.Double</c> parsing and formatting with Java semantics.</summary>
    public static class JavaDouble
    {
        /// <summary>
        /// Java <c>Double.parseDouble</c>: trims chars &lt;= U+0020, accepts an optional sign,
        /// <c>NaN</c>, <c>Infinity</c>, decimal and hexadecimal floating literals and an optional
        /// trailing <c>f</c>/<c>F</c>/<c>d</c>/<c>D</c>. Out-of-range values become infinity or zero.
        /// </summary>
        /// <exception cref="FormatException">if the string is not a valid Java double literal.</exception>
        public static double Parse(string s)
        {
            return ParseCore(s, false);
        }

        // single: round decimal literals directly to float precision (avoids double rounding).
        internal static double ParseCore(string s, bool single)
        {
            if (s == null)
            {
                throw new NullReferenceException();
            }
            string t = s.JavaTrim();
            if (t.Length == 0)
            {
                throw new FormatException(s.Length == 0 ? "empty String" : "For input string: \"" + s + "\"");
            }
            int i = 0;
            bool neg = false;
            if (t[0] == '+' || t[0] == '-')
            {
                neg = t[0] == '-';
                i = 1;
            }
            string body = t.Substring(i);
            if (body == "NaN")
            {
                return double.NaN;
            }
            if (body == "Infinity")
            {
                return neg ? double.NegativeInfinity : double.PositiveInfinity;
            }
            if (body.Length > 0 && "fFdD".IndexOf(body[body.Length - 1]) >= 0)
            {
                body = body.Substring(0, body.Length - 1);
            }
            double v;
            if (body.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                v = ParseHex(body.Substring(2), s);
            }
            else
            {
                if (!IsDecimalLiteral(body))
                {
                    throw new FormatException("For input string: \"" + s + "\"");
                }
                // PORT: exact conversion; .NET Framework's double.Parse is not correctly rounded.
                v = single ? JavaFloatingDecimal.ParseFloat(body) : JavaFloatingDecimal.ParseDouble(body);
            }
            return neg ? -v : v;
        }

        private static bool IsDecimalLiteral(string b)
        {
            int i = 0;
            int n = b.Length;
            int digits = 0;
            while (i < n && b[i] >= '0' && b[i] <= '9')
            {
                i++;
                digits++;
            }
            if (i < n && b[i] == '.')
            {
                i++;
                while (i < n && b[i] >= '0' && b[i] <= '9')
                {
                    i++;
                    digits++;
                }
            }
            if (digits == 0)
            {
                return false;
            }
            if (i < n && (b[i] == 'e' || b[i] == 'E'))
            {
                i++;
                if (i < n && (b[i] == '+' || b[i] == '-'))
                {
                    i++;
                }
                int ed = 0;
                while (i < n && b[i] >= '0' && b[i] <= '9')
                {
                    i++;
                    ed++;
                }
                if (ed == 0)
                {
                    return false;
                }
            }
            return i == n;
        }

        private static double ParseHex(string h, string original)
        {
            int p = h.IndexOfAny(new[] { 'p', 'P' });
            if (p < 0)
            {
                throw new FormatException("For input string: \"" + original + "\"");
            }
            string mant = h.Substring(0, p);
            int exp = JavaInteger.ParseInt(h.Substring(p + 1));
            double v = 0;
            int dot = mant.IndexOf('.');
            string intPart = dot < 0 ? mant : mant.Substring(0, dot);
            string frac = dot < 0 ? string.Empty : mant.Substring(dot + 1);
            if (intPart.Length + frac.Length == 0)
            {
                throw new FormatException("For input string: \"" + original + "\"");
            }
            foreach (char c in intPart + frac)
            {
                int d = JavaCharacter.Digit(c, 16);
                if (d < 0)
                {
                    throw new FormatException("For input string: \"" + original + "\"");
                }
                v = (v * 16) + d;
            }
            return v * Math.Pow(2, exp - (4 * frac.Length));
        }

        /// <summary>
        /// Java <c>Double.toString(d)</c> (JDK 19+): the shortest digits (at least two) that round
        /// to <paramref name="d"/>, closest to it; plain notation with at least one fraction digit
        /// for 10^-3 &lt;= |d| &lt; 10^7, otherwise <c>d.dddE±n</c>.
        /// </summary>
        public static string ToString(double d)
        {
            if (double.IsNaN(d))
            {
                return "NaN";
            }
            if (double.IsPositiveInfinity(d))
            {
                return "Infinity";
            }
            if (double.IsNegativeInfinity(d))
            {
                return "-Infinity";
            }
            if (d == 0)
            {
                return (1 / d) < 0 ? "-0.0" : "0.0";
            }
            double a = Math.Abs(d);
            JavaFloatingDecimal.Shortest(a, out string digits, out int exp);
            return Format(d < 0, digits, exp, a >= 1e-3 && a < 1e7);
        }

        internal static void SplitExponential(string e, out string digits, out int exp)
        {
            int ei = e.IndexOf('E');
            string mant = e.Substring(0, ei).Replace(".", string.Empty);
            exp = int.Parse(e.Substring(ei + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            mant = mant.TrimEnd('0');
            digits = mant.Length == 0 ? "0" : mant;
        }

        internal static string Format(bool negative, string digits, int exp, bool plain)
        {
            var sb = new StringBuilder();
            if (negative)
            {
                sb.Append('-');
            }
            if (plain)
            {
                if (exp < 0)
                {
                    sb.Append("0.");
                    sb.Append('0', -exp - 1);
                    sb.Append(digits);
                }
                else if (digits.Length > exp + 1)
                {
                    sb.Append(digits, 0, exp + 1);
                    sb.Append('.');
                    sb.Append(digits, exp + 1, digits.Length - exp - 1);
                }
                else
                {
                    sb.Append(digits);
                    sb.Append('0', exp + 1 - digits.Length);
                    sb.Append(".0");
                }
            }
            else
            {
                sb.Append(digits[0]);
                sb.Append('.');
                sb.Append(digits.Length > 1 ? digits.Substring(1) : "0");
                sb.Append('E');
                sb.Append(exp.ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Java <c>Double.compare</c>: a total order in which -0.0 &lt; 0.0 and NaN is greater
        /// than every other value (including positive infinity) and equal to itself.
        /// </summary>
        public static int Compare(double a, double b)
        {
            if (a < b)
            {
                return -1;
            }
            if (a > b)
            {
                return 1;
            }
            long ab = DoubleToLongBits(a);
            long bb = DoubleToLongBits(b);
            return ab == bb ? 0 : (ab < bb ? -1 : 1);
        }

        /// <summary>Java <c>Double.doubleToLongBits</c>.</summary>
        public static long DoubleToLongBits(double d)
        {
            return double.IsNaN(d) ? 0x7ff8000000000000L : BitConverter.DoubleToInt64Bits(d);
        }
    }

    /// <summary><c>java.lang.Float</c> parsing and formatting with Java semantics.</summary>
    public static class JavaFloat
    {
        /// <summary>Java <c>Float.parseFloat</c> (see <see cref="JavaDouble.Parse(string)"/>).</summary>
        public static float Parse(string s)
        {
            return (float)JavaDouble.ParseCore(s, true);
        }

        /// <summary>Java <c>Float.toString(f)</c>.</summary>
        public static string ToString(float f)
        {
            if (float.IsNaN(f))
            {
                return "NaN";
            }
            if (float.IsPositiveInfinity(f))
            {
                return "Infinity";
            }
            if (float.IsNegativeInfinity(f))
            {
                return "-Infinity";
            }
            if (f == 0)
            {
                return (1 / f) < 0 ? "-0.0" : "0.0";
            }
            float a = Math.Abs(f);
            JavaFloatingDecimal.Shortest(a, out string digits, out int exp);
            return JavaDouble.Format(f < 0, digits, exp, a >= 1e-3f && a < 1e7f);
        }

        /// <summary>
        /// Java <c>Float.compare</c>: a total order in which -0.0 &lt; 0.0 and NaN is greater
        /// than every other value (including positive infinity) and equal to itself.
        /// </summary>
        public static int Compare(float a, float b)
        {
            return JavaDouble.Compare(a, b);
        }

        /// <summary>Java <c>Float.floatToIntBits</c> (all NaNs collapse to 0x7fc00000).</summary>
        public static int FloatToIntBits(float f)
        {
            return float.IsNaN(f) ? 0x7fc00000 : BitConverter.ToInt32(BitConverter.GetBytes(f), 0);
        }
    }

    /// <summary>
    /// Java <c>java.lang.Number</c> conversions for values typed as <c>object</c> (the port maps
    /// <c>Number</c> to <c>object</c>): boxed primitives, <see cref="BigInteger"/> and
    /// <see cref="BigDecimal"/>.
    /// </summary>
    public static class JavaNumber
    {
        /// <summary>Java <c>Number.intValue()</c> (narrowing keeps the low 32 bits).</summary>
        public static int IntValue(object n)
        {
            return unchecked((int)LongValue(n));
        }

        /// <summary>Java <c>Number.longValue()</c> (narrowing keeps the low 64 bits).</summary>
        public static long LongValue(object n)
        {
            switch (n)
            {
                case BigInteger bi:
                    return unchecked((long)(ulong)(bi & ulong.MaxValue));
                case BigDecimal bd:
                    return bd.LongValue();
                case double d:
                    return JavaMath.ToLong(d);
                case float f:
                    return JavaMath.ToLong(f);
                case null:
                    throw new NullReferenceException();
                default:
                    return Convert.ToInt64(n, CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Java <c>Number.doubleValue()</c>.</summary>
        public static double DoubleValue(object n)
        {
            switch (n)
            {
                case BigInteger bi:
                    return (double)bi;
                case BigDecimal bd:
                    return bd.DoubleValue();
                case null:
                    throw new NullReferenceException();
                default:
                    return Convert.ToDouble(n, CultureInfo.InvariantCulture);
            }
        }
    }


    /// <summary><c>java.lang.Math</c> functions whose semantics differ from <see cref="Math"/>.</summary>
    public static class JavaMath
    {
        /// <summary>Java <c>Math.round(double)</c>: floor(d + 0.5), NaN → 0, saturating.</summary>
        public static long Round(double d)
        {
            return ToLong(Math.Floor(d + 0.5d));
        }

        /// <summary>Java <c>Math.round(float)</c>.</summary>
        public static int Round(float f)
        {
            return ToInt(Math.Floor(f + 0.5f));
        }

        /// <summary>
        /// Java <c>Math.ceil(double)</c>: a result of zero keeps the argument's sign (-0.5 → -0.0).
        /// .NET Framework's <see cref="Math.Ceiling(double)"/> returns +0.0 there (.NET Core does not).
        /// </summary>
        public static double Ceil(double d)
        {
            double r = Math.Ceiling(d);
            return r == 0 && (d < 0 || IsNegativeZero(d)) ? -0.0d : r;
        }

        /// <summary>Java <c>Math.floor(double)</c>: <c>floor(-0.0)</c> is -0.0 on every runtime.</summary>
        public static double Floor(double d)
        {
            double r = Math.Floor(d);
            return r == 0 && IsNegativeZero(d) ? -0.0d : r;
        }

        private static bool IsNegativeZero(double d)
        {
            return d == 0 && BitConverter.DoubleToInt64Bits(d) < 0;
        }

        /// <summary>Java <c>Double.intValue()</c>/<c>Float.intValue()</c>: <see cref="ToInt"/>.</summary>
        public static int ToJavaInt(this double d)
        {
            return ToInt(d);
        }

        /// <summary>Java <c>Double.longValue()</c>/<c>Float.longValue()</c>: <see cref="ToLong"/>.</summary>
        public static long ToJavaLong(this double d)
        {
            return ToLong(d);
        }

        /// <summary>Java <c>(int) d</c>: truncates, NaN → 0, saturates at the int range.</summary>
        public static int ToInt(double d)
        {
            if (double.IsNaN(d))
            {
                return 0;
            }
            if (d >= int.MaxValue)
            {
                return int.MaxValue;
            }
            if (d <= int.MinValue)
            {
                return int.MinValue;
            }
            return (int)d;
        }

        /// <summary>Java <c>(long) d</c>: truncates, NaN → 0, saturates at the long range.</summary>
        public static long ToLong(double d)
        {
            if (double.IsNaN(d))
            {
                return 0;
            }
            if (d >= long.MaxValue)
            {
                return long.MaxValue;
            }
            if (d <= long.MinValue)
            {
                return long.MinValue;
            }
            return (long)d;
        }

        /// <summary>Java <c>Math.floorDiv(long, long)</c>.</summary>
        public static long FloorDiv(long x, long y)
        {
            long r = x / y;
            if ((x % y != 0) && ((x ^ y) < 0))
            {
                r--;
            }
            return r;
        }

        /// <summary>Java <c>Math.floorMod(long, long)</c>.</summary>
        public static long FloorMod(long x, long y)
        {
            return x - (FloorDiv(x, y) * y);
        }

        /// <summary>Java <c>Math.floorDiv(int, int)</c>.</summary>
        public static int FloorDiv(int x, int y)
        {
            return (int)FloorDiv((long)x, y);
        }

        /// <summary>Java <c>Math.floorMod(int, int)</c>.</summary>
        public static int FloorMod(int x, int y)
        {
            return (int)FloorMod((long)x, y);
        }
    }

    /// <summary><c>java.lang.Character</c> classification with Java semantics.</summary>
    public static class JavaCharacter
    {
        // Java Character general category values (Character.getType).
#pragma warning disable CS1591 // the Java constant names are self-describing
        public const sbyte UNASSIGNED = 0;
        public const sbyte UPPERCASE_LETTER = 1;
        public const sbyte LOWERCASE_LETTER = 2;
        public const sbyte TITLECASE_LETTER = 3;
        public const sbyte MODIFIER_LETTER = 4;
        public const sbyte OTHER_LETTER = 5;
        public const sbyte NON_SPACING_MARK = 6;
        public const sbyte ENCLOSING_MARK = 7;
        public const sbyte COMBINING_SPACING_MARK = 8;
        public const sbyte DECIMAL_DIGIT_NUMBER = 9;
        public const sbyte LETTER_NUMBER = 10;
        public const sbyte OTHER_NUMBER = 11;
        public const sbyte SPACE_SEPARATOR = 12;
        public const sbyte LINE_SEPARATOR = 13;
        public const sbyte PARAGRAPH_SEPARATOR = 14;
        public const sbyte CONTROL = 15;
        public const sbyte FORMAT = 16;
        public const sbyte PRIVATE_USE = 18;
        public const sbyte SURROGATE = 19;
        public const sbyte DASH_PUNCTUATION = 20;
        public const sbyte START_PUNCTUATION = 21;
        public const sbyte END_PUNCTUATION = 22;
        public const sbyte CONNECTOR_PUNCTUATION = 23;
        public const sbyte OTHER_PUNCTUATION = 24;
        public const sbyte MATH_SYMBOL = 25;
        public const sbyte CURRENCY_SYMBOL = 26;
        public const sbyte MODIFIER_SYMBOL = 27;
        public const sbyte OTHER_SYMBOL = 28;
        public const sbyte INITIAL_QUOTE_PUNCTUATION = 29;
        public const sbyte FINAL_QUOTE_PUNCTUATION = 30;
#pragma warning restore CS1591

        // UnicodeCategory (by enum value) -> Java category
        private static readonly sbyte[] CategoryMap =
        {
            UPPERCASE_LETTER, LOWERCASE_LETTER, TITLECASE_LETTER, MODIFIER_LETTER, OTHER_LETTER,
            NON_SPACING_MARK, COMBINING_SPACING_MARK, ENCLOSING_MARK, DECIMAL_DIGIT_NUMBER,
            LETTER_NUMBER, OTHER_NUMBER, SPACE_SEPARATOR, LINE_SEPARATOR, PARAGRAPH_SEPARATOR,
            CONTROL, FORMAT, SURROGATE, PRIVATE_USE, CONNECTOR_PUNCTUATION, DASH_PUNCTUATION,
            START_PUNCTUATION, END_PUNCTUATION, INITIAL_QUOTE_PUNCTUATION, FINAL_QUOTE_PUNCTUATION,
            OTHER_PUNCTUATION, MATH_SYMBOL, CURRENCY_SYMBOL, MODIFIER_SYMBOL, OTHER_SYMBOL, UNASSIGNED,
        };

        /// <summary>
        /// Java <c>Character.getType(int)</c>: the general category of a code point. The .NET
        /// Unicode tables are used, so code points whose category changed between Unicode versions
        /// can differ from the JDK's.
        /// </summary>
        public static int GetType(int codePoint)
        {
            if (codePoint < 0 || codePoint > 0x10FFFF)
            {
                return UNASSIGNED;
            }
            if (codePoint >= 0xD800 && codePoint <= 0xDFFF)
            {
                return SURROGATE;
            }
            UnicodeCategory cat = codePoint < 0x10000
                ? CharUnicodeInfo.GetUnicodeCategory((char) codePoint)
                : CharUnicodeInfo.GetUnicodeCategory(char.ConvertFromUtf32(codePoint), 0);
            return CategoryMap[(int) cat];
        }

        /// <summary>Java <c>Character.getType(char)</c>.</summary>
        public static int GetType(char c)
        {
            return GetType((int) c);
        }

        /// <summary>Java <c>Character.valueOf(char)</c>.</summary>
        public static char? ValueOf(char c)
        {
            return c;
        }

        /// <summary>Java <c>Character.isWhitespace</c>.</summary>
        public static bool IsWhitespace(char c)
        {
            if (c == ' ' || c == ' ' || c == ' ')
            {
                return false;
            }
            if ((c >= '\t' && c <= '\r') || (c >= '\u001C' && c <= '\u001F'))
            {
                return true;
            }
            UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(c);
            return cat == UnicodeCategory.SpaceSeparator || cat == UnicodeCategory.LineSeparator
                || cat == UnicodeCategory.ParagraphSeparator;
        }

        /// <summary>Java <c>Character.isDigit</c> (Unicode Nd).</summary>
        public static bool IsDigit(char c)
        {
            return char.IsDigit(c);
        }

        /// <summary>Java <c>Character.isLetter</c>.</summary>
        public static bool IsLetter(char c)
        {
            return char.IsLetter(c);
        }

        /// <summary>Java <c>Character.isLetterOrDigit</c>.</summary>
        public static bool IsLetterOrDigit(char c)
        {
            return char.IsLetterOrDigit(c);
        }

        /// <summary>Java <c>Character.digit(c, radix)</c> (ASCII and Unicode Nd digits, ASCII letters).</summary>
        public static int Digit(char c, int radix)
        {
            int d;
            if (c >= '0' && c <= '9')
            {
                d = c - '0';
            }
            else if (c >= 'a' && c <= 'z')
            {
                d = c - 'a' + 10;
            }
            else if (c >= 'A' && c <= 'Z')
            {
                d = c - 'A' + 10;
            }
            else if (char.IsDigit(c))
            {
                d = (int)char.GetNumericValue(c);
            }
            else
            {
                return -1;
            }
            return d < radix ? d : -1;
        }

        /// <summary>Java <c>Character.toChars(codePoint)</c>.</summary>
        public static char[] ToChars(int codePoint)
        {
            if (codePoint < 0 || codePoint > 0x10FFFF)
            {
                throw new ArgumentException("Not a valid Unicode code point: 0x" + codePoint.ToString("X", CultureInfo.InvariantCulture));
            }
            if (codePoint < 0x10000)
            {
                return new[] { (char)codePoint };
            }
            int v = codePoint - 0x10000;
            return new[] { (char)(0xD800 + (v >> 10)), (char)(0xDC00 + (v & 0x3FF)) };
        }

        /// <summary>Java <c>Character.toCodePoint(high, low)</c>.</summary>
        public static int ToCodePoint(char high, char low)
        {
            return ((high - 0xD800) << 10) + (low - 0xDC00) + 0x10000;
        }
    }
}
