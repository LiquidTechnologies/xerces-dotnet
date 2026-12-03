/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Globalization;
using System.Numerics;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Exact (BigInteger) implementation of the digit selection of Java's
    /// <c>Double.toString</c>/<c>Float.toString</c> (JDK 19+ specification): among the decimals
    /// that round to the value, take those of minimal length (at least 2 digits), and pick the one
    /// closest to the value, ties to an even last digit. Independent of the runtime's own
    /// floating-point formatting and parsing, which differ between .NET Framework and .NET.
    /// </summary>
    internal static class JavaFloatingDecimal
    {
        /// <summary>Digits (no trailing zeros) and decimal exponent of a positive finite double.</summary>
        internal static void Shortest(double a, out string digits, out int exp10)
        {
            long bits = BitConverter.DoubleToInt64Bits(a);
            int be = (int)((bits >> 52) & 0x7FF);
            long frac = bits & 0xFFFFFFFFFFFFFL;
            long m;
            int e;
            bool lowerHalfGap;
            if (be == 0)
            {
                m = frac;
                e = -1074;
                lowerHalfGap = false;
            }
            else
            {
                m = frac | (1L << 52);
                e = be - 1075;
                lowerHalfGap = frac == 0 && be > 1;
            }
            Shortest(m, e, lowerHalfGap, out digits, out exp10);
        }

        /// <summary>Digits (no trailing zeros) and decimal exponent of a positive finite float.</summary>
        internal static void Shortest(float a, out string digits, out int exp10)
        {
            int bits = BitConverter.ToInt32(BitConverter.GetBytes(a), 0);
            int be = (bits >> 23) & 0xFF;
            int frac = bits & 0x7FFFFF;
            long m;
            int e;
            bool lowerHalfGap;
            if (be == 0)
            {
                m = frac;
                e = -149;
                lowerHalfGap = false;
            }
            else
            {
                m = frac | (1 << 23);
                e = be - 150;
                lowerHalfGap = frac == 0 && be > 1;
            }
            Shortest(m, e, lowerHalfGap, out digits, out exp10);
        }

        // value = m * 2^e; the rounding interval is (m - 1/2 ulp_low, m + 1/2 ulp), closed when m is even
        private static void Shortest(long m, int e, bool lowerHalfGap, out string digits, out int exp10)
        {
            // Interval bounds and value in units of 2^(e-2).
            BigInteger value4 = new BigInteger(m) * 4;
            BigInteger high4 = value4 + 2;
            BigInteger low4 = value4 - (lowerHalfGap ? 1 : 2);
            bool inclusive = (m & 1) == 0;

            // Exact decimal expansion of the value: I * 10^k.
            BigInteger exactInt;
            int k;
            if (e >= 0)
            {
                exactInt = new BigInteger(m) << e;
                k = 0;
            }
            else
            {
                exactInt = new BigInteger(m) * BigInteger.Pow(5, -e);
                k = e;
            }
            string exact = exactInt.ToString(CultureInfo.InvariantCulture);
            int valueExp10 = exact.Length - 1 + k;

            for (int p = 2; p <= exact.Length + 1; p++)
            {
                // The p-digit decimals just below and above the value: D * 10^(valueExp10 - p + 1).
                int scaleExp = valueExp10 - p + 1;
                BigInteger down;
                bool isExact;
                if (exact.Length <= p)
                {
                    down = exactInt * BigInteger.Pow(10, p - exact.Length);
                    isExact = true;
                }
                else
                {
                    BigInteger div = BigInteger.Pow(10, exact.Length - p);
                    down = BigInteger.DivRem(exactInt, div, out BigInteger rem);
                    isExact = rem.IsZero;
                }
                BigInteger up = isExact ? down : down + 1;

                bool downIn = InInterval(down, scaleExp, e, low4, high4, inclusive);
                bool upIn = !isExact && InInterval(up, scaleExp, e, low4, high4, inclusive);
                if (!downIn && !upIn)
                {
                    continue;
                }
                BigInteger chosen;
                if (downIn && upIn)
                {
                    // closer to the value; ties to an even last digit
                    int cmp = CompareDistance(down, up, scaleExp, exactInt, k);
                    chosen = cmp < 0 ? down : cmp > 0 ? up : (down.IsEven ? down : up);
                }
                else
                {
                    chosen = downIn ? down : up;
                }
                string s = chosen.ToString(CultureInfo.InvariantCulture);
                // A carry (e.g. 9.9 -> 10) lengthens the digits by one: the exponent moves up.
                exp10 = scaleExp + s.Length - 1;
                s = s.TrimEnd('0');
                digits = s.Length == 0 ? "0" : s;
                return;
            }

            // Unreachable: the exact expansion itself is always in the interval.
            digits = exact.TrimEnd('0');
            exp10 = valueExp10;
        }

        /// <summary>
        /// Correctly rounded (half-even) conversion of a validated unsigned decimal literal
        /// (<c>digits[.digits][(e|E)[sign]digits]</c>) to a double.
        /// </summary>
        internal static double ParseDouble(string literal)
        {
            long bits = ParseBinary(literal, 53, -1074, 1023);
            return BitConverter.Int64BitsToDouble(bits);
        }

        /// <summary>Correctly rounded conversion of a validated unsigned decimal literal to a float.</summary>
        internal static float ParseFloat(string literal)
        {
            int bits = (int)ParseBinary(literal, 24, -149, 127);
            return BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
        }

        // Returns the IEEE bits (sign clear) of the nearest value with 'precision' significand bits,
        // smallest subnormal unit 2^minUnitExp and exponent bias 'bias'.
        private static long ParseBinary(string literal, int precision, int minUnitExp, int bias)
        {
            ParseDecimal(literal, out BigInteger d, out long e10);
            if (d.IsZero)
            {
                return 0;
            }
            int nd = d.ToString(CultureInfo.InvariantCulture).Length;
            long infinityBits = (long)((2 * bias) + 1) << (precision - 1);
            // value is in [10^(nd+e10-1), 10^(nd+e10)): settle huge exponents before BigInteger.Pow
            int maxExp10 = precision == 53 ? 310 : 40;
            int minExp10 = precision == 53 ? -326 : -47;
            if (nd + e10 - 1 > maxExp10)
            {
                return infinityBits;
            }
            if (nd + e10 < minExp10)
            {
                return 0;
            }
            int exp10 = (int)e10;
            BigInteger num = exp10 >= 0 ? d * BigInteger.Pow(10, exp10) : d;
            BigInteger den = exp10 >= 0 ? BigInteger.One : BigInteger.Pow(10, -exp10);

            // floor(log2(value))
            int log2 = BitLength(num) - BitLength(den);
            BigInteger lhs = log2 >= 0 ? num : num << -log2;
            BigInteger rhs = log2 >= 0 ? den << log2 : den;
            if (lhs < rhs)
            {
                log2--;
            }

            // significand = round(value / 2^unit)
            int unit = Math.Max(log2 - (precision - 1), minUnitExp);
            BigInteger n2 = unit < 0 ? num << -unit : num;
            BigInteger d2 = unit > 0 ? den << unit : den;
            BigInteger q = BigInteger.DivRem(n2, d2, out BigInteger r);
            int c = (r * 2).CompareTo(d2);
            if (c > 0 || (c == 0 && !q.IsEven))
            {
                q += 1;
            }
            BigInteger limit = BigInteger.One << precision;
            if (q >= limit)
            {
                q >>= 1;     // a carry gives exactly 2^precision
                unit++;
            }
            if (q < (limit >> 1))
            {
                return (long)q;   // subnormal (unit == minUnitExp) or zero
            }
            long field = unit + (precision - 1) + bias;
            if (field >= (2 * bias) + 1)
            {
                return infinityBits;
            }
            return (field << (precision - 1)) | ((long)q - (1L << (precision - 1)));
        }

        private static void ParseDecimal(string b, out BigInteger d, out long e10)
        {
            var digits = new System.Text.StringBuilder(b.Length);
            long exp = 0;
            int i = 0;
            int n = b.Length;
            while (i < n && b[i] >= '0' && b[i] <= '9')
            {
                digits.Append(b[i++]);
            }
            if (i < n && b[i] == '.')
            {
                i++;
                while (i < n && b[i] >= '0' && b[i] <= '9')
                {
                    digits.Append(b[i++]);
                    exp--;
                }
            }
            if (i < n && (b[i] == 'e' || b[i] == 'E'))
            {
                i++;
                bool negExp = false;
                if (i < n && (b[i] == '+' || b[i] == '-'))
                {
                    negExp = b[i] == '-';
                    i++;
                }
                long x = 0;
                while (i < n && b[i] >= '0' && b[i] <= '9')
                {
                    if (x < 100000000000L)
                    {
                        x = (x * 10) + (b[i] - '0');
                    }
                    i++;
                }
                exp += negExp ? -x : x;
            }
            string s = digits.ToString().TrimStart('0');
            if (s.Length == 0)
            {
                d = BigInteger.Zero;
                e10 = 0;
                return;
            }
            // drop trailing zeros into the exponent to keep the numbers small
            int t = s.Length;
            while (t > 1 && s[t - 1] == '0')
            {
                t--;
            }
            exp += s.Length - t;
            d = BigInteger.Parse(s.Substring(0, t), NumberStyles.None, CultureInfo.InvariantCulture);
            e10 = exp;
        }

        private static int BitLength(BigInteger v)
        {
            byte[] bytes = v.ToByteArray();   // little-endian two's complement, v > 0
            int top = bytes.Length - 1;
            while (top > 0 && bytes[top] == 0)
            {
                top--;
            }
            int bits = top * 8;
            for (int b = bytes[top]; b != 0; b >>= 1)
            {
                bits++;
            }
            return bits;
        }

        // Is D * 10^scaleExp within the interval (low4, high4) * 2^(e-2)?
        private static bool InInterval(BigInteger d, int scaleExp, int e, BigInteger low4, BigInteger high4, bool inclusive)
        {
            // Compare d * 10^scaleExp * 2^(2-e) with low4 and high4 as num/den.
            int pow2 = scaleExp + 2 - e;
            int pow5 = scaleExp;
            BigInteger num = d;
            BigInteger den = BigInteger.One;
            if (pow2 >= 0)
            {
                num <<= pow2;
            }
            else
            {
                den <<= -pow2;
            }
            if (pow5 >= 0)
            {
                num *= BigInteger.Pow(5, pow5);
            }
            else
            {
                den *= BigInteger.Pow(5, -pow5);
            }
            int cl = num.CompareTo(low4 * den);
            int ch = num.CompareTo(high4 * den);
            return inclusive ? (cl >= 0 && ch <= 0) : (cl > 0 && ch < 0);
        }

        // Sign of |down - x| - |up - x| where x = exactInt * 10^k and the candidates are * 10^scaleExp.
        private static int CompareDistance(BigInteger down, BigInteger up, int scaleExp, BigInteger exactInt, int k)
        {
            int minExp = Math.Min(scaleExp, k);
            BigInteger x = exactInt * BigInteger.Pow(10, k - minExp);
            BigInteger s = BigInteger.Pow(10, scaleExp - minExp);
            BigInteger dDown = x - (down * s);
            BigInteger dUp = (up * s) - x;
            return dDown.CompareTo(dUp);
        }
    }
}
