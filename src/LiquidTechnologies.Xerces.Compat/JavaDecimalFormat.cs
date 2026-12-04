/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// The part of Java's <c>java.text.DecimalFormat</c> that the XPath 2.0 engine uses
    /// (<c>XPathDecimalFormat</c> subclasses it): patterns of the form
    /// <c>[#...]0[.0...#...][E0...]</c> with US symbols, <see cref="ToPattern"/>,
    /// <see cref="ApplyPattern"/> and formatting of double, float, <see cref="BigDecimal"/> and
    /// integer values with HALF_EVEN rounding. Checked against the JDK by
    /// <c>Compat/JavaDecimalFormatTest</c> (tools/oracle/JdkOracle.java). Other pattern features
    /// (grouping, prefixes and suffixes, percent, quotes, several integer digits with an exponent)
    /// are not supported and throw <see cref="NotSupportedException"/>.
    /// </summary>
    public class DecimalFormat
    {
        private const string Infinity = "∞";
        private const string NaN = "NaN";

        private int minInt;
        private int maxInt;
        private int minFrac;
        private int maxFrac;
        private bool useExponent;
        private int minExpDigits;

        /// <summary>Java <c>DecimalFormat(String pattern, DecimalFormatSymbols symbols)</c>.</summary>
        public DecimalFormat(string pattern, DecimalFormatSymbols symbols)
        {
            if (symbols == null)
            {
                throw new NullReferenceException();
            }
            Apply(pattern);
        }

        /// <summary>Java <c>applyPattern</c>.</summary>
        public virtual void ApplyPattern(string pattern)
        {
            Apply(pattern);
        }

        private void Apply(string pattern)
        {
            if (pattern == null)
            {
                throw new NullReferenceException();
            }
            int i = 0;
            int hashes = 0;
            int zeros = 0;
            while (i < pattern.Length && pattern[i] == '#')
            {
                hashes++;
                i++;
            }
            while (i < pattern.Length && pattern[i] == '0')
            {
                zeros++;
                i++;
            }
            int fracZeros = 0;
            int fracHashes = 0;
            if (i < pattern.Length && pattern[i] == '.')
            {
                i++;
                while (i < pattern.Length && pattern[i] == '0')
                {
                    fracZeros++;
                    i++;
                }
                while (i < pattern.Length && pattern[i] == '#')
                {
                    fracHashes++;
                    i++;
                }
            }
            int expZeros = 0;
            bool exp = false;
            if (i < pattern.Length && pattern[i] == 'E')
            {
                exp = true;
                i++;
                while (i < pattern.Length && pattern[i] == '0')
                {
                    expZeros++;
                    i++;
                }
                if (expZeros == 0)
                {
                    throw new ArgumentException("Malformed exponential pattern \"" + pattern + "\"");
                }
            }
            if (i != pattern.Length || zeros == 0)
            {
                throw new NotSupportedException("DecimalFormat pattern not supported by the port: \"" + pattern + "\"");
            }
            if (exp && (hashes != 0 || zeros != 1))
            {
                throw new NotSupportedException("DecimalFormat exponent pattern not supported by the port: \"" + pattern + "\"");
            }
            minInt = zeros;
            maxInt = exp ? hashes + zeros : int.MaxValue;
            minFrac = fracZeros;
            maxFrac = fracZeros + fracHashes;
            useExponent = exp;
            minExpDigits = expZeros;
        }

        /// <summary>Java <c>toPattern</c>.</summary>
        public virtual string ToPattern()
        {
            var sb = new StringBuilder();
            if (!useExponent)
            {
                sb.Append('#');
            }
            sb.Append('0', minInt);
            if (maxFrac > 0)
            {
                sb.Append('.');
                sb.Append('0', minFrac);
                sb.Append('#', maxFrac - minFrac);
            }
            if (useExponent)
            {
                sb.Append('E');
                sb.Append('0', minExpDigits);
            }
            return sb.ToString();
        }

        /// <summary>Java <c>format(Object, StringBuffer, FieldPosition)</c>.</summary>
        public virtual StringBuilder Format(object number, StringBuilder toAppendTo, FieldPosition pos)
        {
            switch (number)
            {
                case double d:
                    return Format(d, toAppendTo, pos);
                case float f:
                    return Format((double)f, toAppendTo, pos);
                case BigDecimal b:
                    return FormatDecimal(b.Signum() < 0, b.UnscaledValue(), b.Scale(), toAppendTo);
                case BigInteger bi:
                    return FormatDecimal(bi.Sign < 0, bi, 0, toAppendTo);
                case long l:
                    return FormatDecimal(l < 0, new BigInteger(l), 0, toAppendTo);
                case int n:
                    return FormatDecimal(n < 0, new BigInteger(n), 0, toAppendTo);
                case short s:
                    return FormatDecimal(s < 0, new BigInteger(s), 0, toAppendTo);
                case sbyte sb:
                    return FormatDecimal(sb < 0, new BigInteger(sb), 0, toAppendTo);
                default:
                    throw new ArgumentException("Cannot format given Object as a Number");
            }
        }

        /// <summary>Java <c>format(double, StringBuffer, FieldPosition)</c>.</summary>
        public virtual StringBuilder Format(double number, StringBuilder result, FieldPosition fieldPosition)
        {
            if (double.IsNaN(number))
            {
                return result.Append(NaN);
            }
            bool negative = number < 0 || (number == 0 && 1 / number < 0);
            if (double.IsInfinity(number))
            {
                return result.Append(negative ? "-" : string.Empty).Append(Infinity);
            }
            double a = Math.Abs(number);
            var digits = new StringBuilder();
            int decimalAt = 0;
            bool exact = true;
            bool roundedUp = false;
            if (a != 0)
            {
                LegacyDigits.Convert(BitConverter.DoubleToInt64Bits(a), out string s, out decimalAt, out exact, out roundedUp);
                digits.Append(s);
            }
            int keep = useExponent ? 1 + maxFrac : SafeAdd(maxFrac, decimalAt);
            Round(digits, ref decimalAt, keep, exact, roundedUp);
            return Emit(negative, digits, decimalAt, result);
        }

        /// <summary>Java <c>format(double)</c>.</summary>
        public string Format(double number)
        {
            return Format(number, new StringBuilder(), new FieldPosition(0)).ToString();
        }

        /// <summary>Java <c>format(long)</c>.</summary>
        public string Format(long number)
        {
            return Format((object)number, new StringBuilder(), new FieldPosition(0)).ToString();
        }

        private StringBuilder FormatDecimal(bool negative, BigInteger unscaled, int scale, StringBuilder result)
        {
            string s = BigInteger.Abs(unscaled).ToString(CultureInfo.InvariantCulture);
            var digits = new StringBuilder(s.TrimEnd('0'));
            int decimalAt = digits.Length == 0 ? 0 : s.Length - scale;
            int keep = useExponent ? 1 + maxFrac : SafeAdd(maxFrac, decimalAt);
            // a decimal's digits are exact: a 5 that is the last digit is a true tie
            Round(digits, ref decimalAt, keep, true, false);
            return Emit(negative, digits, decimalAt, result);
        }

        private static int SafeAdd(int a, int b)
        {
            long r = (long)a + b;
            return r > int.MaxValue ? int.MaxValue : (int)r;
        }

        /// <summary>
        /// Rounds the digits (value 0.digits * 10^decimalAt, no trailing zeros) to 'keep' digits,
        /// HALF_EVEN as Java's DigitList does. A 5 that is the last digit is decided by how the
        /// digits were made: digits already rounded up stay (the value is below the tie), inexact
        /// digits round up (the value is above it), exact digits round to even.
        /// </summary>
        private static void Round(StringBuilder digits, ref int decimalAt, int keep, bool exact, bool roundedUp)
        {
            int count = digits.Length;
            if (count == 0 || keep >= count)
            {
                return;
            }
            if (keep < 0)
            {
                digits.Length = 0;
                return;
            }
            char c = digits[keep];
            bool up;
            if (c > '5')
            {
                up = true;
            }
            else if (c < '5')
            {
                up = false;
            }
            else if (keep < count - 1)
            {
                up = true; // a non-zero digit follows (no trailing zeros)
            }
            else if (roundedUp)
            {
                up = false;
            }
            else if (!exact)
            {
                up = true;
            }
            else
            {
                up = keep > 0 && (digits[keep - 1] - '0') % 2 != 0;
            }
            digits.Length = keep;
            if (up)
            {
                int i = keep - 1;
                while (i >= 0 && digits[i] == '9')
                {
                    i--;
                }
                if (i < 0)
                {
                    digits.Length = 0;
                    digits.Append('1');
                    decimalAt++;
                    return;
                }
                digits[i]++;
                digits.Length = i + 1;
            }
            int end = digits.Length;
            while (end > 0 && digits[end - 1] == '0')
            {
                end--;
            }
            digits.Length = end;
        }

        private StringBuilder Emit(bool negative, StringBuilder digits, int decimalAt, StringBuilder result)
        {
            if (negative)
            {
                result.Append('-');
            }
            int count = digits.Length;
            if (useExponent)
            {
                int exponent = count == 0 ? 0 : decimalAt - 1;
                result.Append(count == 0 ? '0' : digits[0]);
                int fracDigits = Math.Max(count - 1, minFrac);
                if (fracDigits > 0)
                {
                    result.Append('.');
                    for (int i = 1; i <= fracDigits; i++)
                    {
                        result.Append(i < count ? digits[i] : '0');
                    }
                }
                result.Append('E');
                if (exponent < 0)
                {
                    result.Append('-');
                }
                string e = Math.Abs((long)exponent).ToString(CultureInfo.InvariantCulture);
                result.Append('0', Math.Max(0, minExpDigits - e.Length));
                result.Append(e);
                return result;
            }
            // integer part
            int intDigits = count == 0 ? 0 : Math.Max(decimalAt, 0);
            result.Append('0', Math.Max(0, minInt - intDigits));
            for (int i = 0; i < intDigits; i++)
            {
                result.Append(i < count ? digits[i] : '0');
            }
            // fraction part
            var frac = new StringBuilder();
            if (count > 0 && count > decimalAt)
            {
                if (decimalAt < 0)
                {
                    frac.Append('0', -decimalAt);
                }
                for (int i = Math.Max(decimalAt, 0); i < count; i++)
                {
                    frac.Append(digits[i]);
                }
            }
            if (frac.Length < minFrac)
            {
                frac.Append('0', minFrac - frac.Length);
            }
            if (frac.Length > 0)
            {
                result.Append('.').Append(frac);
            }
            return result;
        }
    }

    /// <summary>
    /// The decimal digits <see cref="DecimalFormat"/> formats a double from. Java's DecimalFormat
    /// does not use the shortest digits of <c>Double.toString</c> (JDK 19+, see
    /// <see cref="JavaFloatingDecimal"/>) but those of the older conversion: integer values below
    /// 2^63 are written exactly (low digits beyond the precision of the bits are dropped, rounding
    /// half up), other values by Steele and White's free-format digit generation, which stops when
    /// the remainder is within the rounding interval (with a second digit forced outside
    /// 10^-3..10^7, and with the 32/64-bit arithmetic overflow of the original). This is a
    /// re-implementation from that behaviour, checked against the JDK on 399,027 doubles (digits and
    /// tie decisions) and by <c>Compat/JavaDecimalFormatTest</c>.
    /// </summary>
    internal static class LegacyDigits
    {
        private static readonly int[] Insignificant =
        {
            0, 0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6, 6, 7, 7, 7, 8, 8, 8, 9, 9, 9, 9,
            10, 10, 10, 11, 11, 11, 12, 12, 12, 12, 13, 13, 13, 14, 14, 14, 15, 15, 15, 15, 16, 16, 16, 17, 17, 17,
            18, 18, 18, 19,
        };

        /// <summary>Bit length of 5^i, i &lt; 27.</summary>
        private static readonly int[] Bits5Table =
        {
            1, 3, 5, 7, 10, 12, 14, 17, 19, 21, 24, 26, 28, 31, 33, 35, 38, 40, 42, 45, 47, 49, 52, 54, 56, 59, 61,
        };

        private static int Bits5(int i)
        {
            return Bits5Table[i];
        }

        /// <summary>
        /// Digits (no trailing zeros) of a positive finite double given by its bits, with
        /// value = 0.digits * 10^decimalAt; whether the digits are the exact value and whether the
        /// last step rounded them up.
        /// </summary>
        internal static void Convert(long bits, out string digits, out int decimalAt, out bool exact, out bool roundedUp)
        {
            int be = (int)((bits >> 52) & 0x7FF);
            long fract = bits & 0xFFFFFFFFFFFFFL;
            int binExp;
            int nSignificantBits;
            if (be == 0)
            {
                int lz = 64 - BitLength(fract);
                int shift = lz - (63 - 52);
                fract <<= shift;
                binExp = 1 - shift;
                nSignificantBits = 64 - lz;
            }
            else
            {
                fract |= 1L << 52;
                binExp = be;
                nSignificantBits = 53;
            }
            binExp -= 1023;
            int tailZeros = TrailingZeros(fract);
            int nFractBits = 53 - tailZeros;
            int nTinyBits = Math.Max(0, nFractBits - binExp - 1);
            if (binExp <= 62 && binExp >= -21 && nTinyBits == 0 && nFractBits + Bits5(0) < 64)
            {
                // an integer: its digits, less those beyond the precision of the bits
                int insignificant = binExp > nSignificantBits ? InsignificantForPow2(binExp - nSignificantBits - 1) : 0;
                long lvalue = binExp >= 52 ? fract << (binExp - 52) : (long)((ulong)fract >> (52 - binExp));
                LongDigits(lvalue, insignificant, out digits, out decimalAt);
                exact = false;
                roundedUp = false;
                return;
            }
            int decExp = EstimateDecExp(fract, binExp);
            int b5 = Math.Max(0, -decExp);
            int b2 = b5 + nTinyBits + binExp;
            int s5 = Math.Max(0, decExp);
            int s2 = s5 + nTinyBits;
            int m5 = b5;
            int m2 = b2 - nSignificantBits;
            fract = (long)((ulong)fract >> tailZeros);
            b2 -= nFractBits - 1;
            int common2 = Math.Min(b2, s2);
            b2 -= common2;
            s2 -= common2;
            m2 -= common2;
            if (nFractBits == 1)
            {
                m2 -= 1;
            }
            if (m2 < 0)
            {
                b2 -= m2;
                s2 -= m2;
                m2 = 0;
            }
            int bBits = nFractBits + b2 + (b5 < 27 ? Bits5(b5) : b5 * 3);
            int tenSBits = s2 + 1 + (s5 + 1 < 27 ? Bits5(s5 + 1) : (s5 + 1) * 3);
            int width = bBits < 64 && tenSBits < 64 ? (bBits < 32 && tenSBits < 32 ? 32 : 64) : 0;
            BigInteger b = Wrap((new BigInteger(fract) * BigInteger.Pow(5, b5)) << b2, width);
            BigInteger s = Wrap(BigInteger.Pow(5, s5) << s2, width);
            BigInteger m = Wrap(BigInteger.Pow(5, m5) << m2, width);
            BigInteger tens = Wrap(s * 10, width);
            var d = new List<int>();
            int q = (int)(b / s);
            b = Wrap(10 * (b % s), width);
            m = Wrap(m * 10, width);
            bool low = b < m;
            bool high = Wrap(b + m, width) > tens;
            if (q == 0 && !high)
            {
                decExp--;
            }
            else
            {
                d.Add(q);
            }
            if (decExp < -3 || decExp >= 8)
            {
                high = low = false;
            }
            while (!low && !high)
            {
                q = (int)(b / s);
                b = Wrap(10 * (b % s), width);
                m = Wrap(m * 10, width);
                if (width == 0 || m > 0)
                {
                    low = b < m;
                    high = Wrap(b + m, width) > tens;
                }
                else
                {
                    low = high = true; // m overflowed
                }
                d.Add(q);
            }
            BigInteger lowDigitDifference = Wrap((b << 1) - tens, width);
            exact = b.IsZero;
            roundedUp = false;
            decimalAt = decExp + 1;
            if (high)
            {
                bool up = !low || (lowDigitDifference.IsZero ? (d[d.Count - 1] & 1) == 1 : lowDigitDifference > 0);
                if (up)
                {
                    roundedUp = true;
                    int i = d.Count - 1;
                    while (i >= 0 && d[i] == 9)
                    {
                        d[i] = 0;
                        i--;
                    }
                    if (i < 0)
                    {
                        d.Insert(0, 1);
                        d.RemoveAt(d.Count - 1);
                        decimalAt++;
                    }
                    else
                    {
                        d[i]++;
                    }
                }
            }
            var sb = new StringBuilder(d.Count);
            foreach (int x in d)
            {
                sb.Append((char)('0' + x));
            }
            digits = sb.ToString().TrimEnd('0');
            if (digits.Length == 0)
            {
                digits = "0";
            }
        }

        private static int InsignificantForPow2(int p2)
        {
            return p2 > 1 && p2 < Insignificant.Length ? Insignificant[p2] : 0;
        }

        private static void LongDigits(long lvalue, int insignificant, out string digits, out int decimalAt)
        {
            int decExponent = 0;
            if (insignificant != 0)
            {
                long pow10 = 1;
                for (int i = 0; i < insignificant; i++)
                {
                    pow10 *= 10;
                }
                long residue = lvalue % pow10;
                lvalue /= pow10;
                decExponent += insignificant;
                if (residue >= (pow10 >> 1))
                {
                    lvalue++;
                }
            }
            string s = lvalue.ToString(CultureInfo.InvariantCulture);
            string t = s.TrimEnd('0');
            digits = t;
            decimalAt = decExponent + s.Length;
        }

        private static int EstimateDecExp(long fractBits, int binExp)
        {
            double d2 = BitConverter.Int64BitsToDouble(0x3FF0000000000000L | (fractBits & 0xFFFFFFFFFFFFFL));
            double d = (d2 - 1.5D) * 0.289529654D + 0.176091259 + (double)binExp * 0.301029995663981;
            return (int)Math.Floor(d);
        }

        /// <summary>v as a two's complement integer of the given width (0: unbounded).</summary>
        private static BigInteger Wrap(BigInteger v, int width)
        {
            if (width == 0)
            {
                return v;
            }
            BigInteger m = BigInteger.One << width;
            BigInteger r = v & (m - 1);
            return r >= (m >> 1) ? r - m : r;
        }

        private static int BitLength(long v)
        {
            int n = 0;
            while (v != 0)
            {
                n++;
                v = (long)((ulong)v >> 1);
            }
            return n;
        }

        private static int TrailingZeros(long v)
        {
            int n = 0;
            while ((v & 1) == 0)
            {
                n++;
                v = (long)((ulong)v >> 1);
            }
            return n;
        }
    }

    /// <summary>
    /// Java's <c>java.text.DecimalFormatSymbols</c>, as far as <see cref="DecimalFormat"/> needs it:
    /// the port formats with the US symbols (the XPath 2.0 engine always passes <c>Locale.US</c>).
    /// </summary>
    public class DecimalFormatSymbols
    {
        /// <summary>Java <c>DecimalFormatSymbols(Locale)</c>.</summary>
        public DecimalFormatSymbols(CultureInfo locale)
        {
            Locale = locale ?? throw new NullReferenceException();
        }

        /// <summary>The locale passed to the constructor.</summary>
        public CultureInfo Locale { get; }
    }

    /// <summary>Java's <c>java.text.FieldPosition</c> (accepted and ignored by <see cref="DecimalFormat"/>).</summary>
    public class FieldPosition
    {
        /// <summary>Java <c>FieldPosition(int)</c>.</summary>
        public FieldPosition(int field)
        {
            Field = field;
        }

        /// <summary>Java <c>getField</c>.</summary>
        public int Field { get; }
    }
}
