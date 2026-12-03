/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Numerics;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.math.BigInteger</c> methods on <see cref="BigInteger"/> and on
    /// <c>BigInteger?</c> (the port's type where Java uses a null BigInteger for "not set"). A null
    /// receiver or argument throws <see cref="NullReferenceException"/>, as Java does.
    /// </summary>
    public static class JavaBigInteger
    {
        private static BigInteger V(BigInteger? x)
        {
            if (!x.HasValue)
            {
                throw new NullReferenceException();
            }
            return x.Value;
        }

        /// <summary>Java <c>signum()</c>: -1, 0 or 1.</summary>
        public static int Signum(this BigInteger x) => x.Sign;

        /// <summary>Java <c>signum()</c>.</summary>
        public static int Signum(this BigInteger? x) => V(x).Sign;

        /// <summary>Java <c>add(val)</c>.</summary>
        public static BigInteger Add(this BigInteger x, BigInteger? val) => x + V(val);

        /// <summary>Java <c>add(val)</c>.</summary>
        public static BigInteger Add(this BigInteger? x, BigInteger? val) => V(x) + V(val);

        /// <summary>Java <c>subtract(val)</c>.</summary>
        public static BigInteger Subtract(this BigInteger x, BigInteger? val) => x - V(val);

        /// <summary>Java <c>subtract(val)</c>.</summary>
        public static BigInteger Subtract(this BigInteger? x, BigInteger? val) => V(x) - V(val);

        /// <summary>Java <c>multiply(val)</c>.</summary>
        public static BigInteger Multiply(this BigInteger x, BigInteger? val) => x * V(val);

        /// <summary>Java <c>multiply(val)</c>.</summary>
        public static BigInteger Multiply(this BigInteger? x, BigInteger? val) => V(x) * V(val);

        /// <summary>Java <c>divide(val)</c>: truncates toward zero.</summary>
        /// <exception cref="ArithmeticException">if val is zero (Java ArithmeticException).</exception>
        public static BigInteger Divide(this BigInteger x, BigInteger? val) => Div(x, V(val));

        /// <summary>Java <c>divide(val)</c>.</summary>
        public static BigInteger Divide(this BigInteger? x, BigInteger? val) => Div(V(x), V(val));

        /// <summary>Java <c>remainder(val)</c>: the sign of the dividend.</summary>
        public static BigInteger Remainder(this BigInteger x, BigInteger? val) => Rem(x, V(val));

        /// <summary>Java <c>remainder(val)</c>.</summary>
        public static BigInteger Remainder(this BigInteger? x, BigInteger? val) => Rem(V(x), V(val));

        /// <summary>Java <c>mod(m)</c>: always non-negative; m must be positive.</summary>
        public static BigInteger Mod(this BigInteger x, BigInteger? m) => ModPos(x, V(m));

        /// <summary>Java <c>mod(m)</c>.</summary>
        public static BigInteger Mod(this BigInteger? x, BigInteger? m) => ModPos(V(x), V(m));

        /// <summary>Java <c>negate()</c>.</summary>
        public static BigInteger Negate(this BigInteger x) => -x;

        /// <summary>Java <c>negate()</c>.</summary>
        public static BigInteger Negate(this BigInteger? x) => -V(x);

        /// <summary>Java <c>abs()</c>.</summary>
        public static BigInteger Abs(this BigInteger x) => BigInteger.Abs(x);

        /// <summary>Java <c>abs()</c>.</summary>
        public static BigInteger Abs(this BigInteger? x) => BigInteger.Abs(V(x));

        /// <summary>Java <c>pow(exponent)</c>.</summary>
        public static BigInteger Pow(this BigInteger x, int exponent) => BigInteger.Pow(x, exponent);

        /// <summary>Java <c>pow(exponent)</c>.</summary>
        public static BigInteger Pow(this BigInteger? x, int exponent) => BigInteger.Pow(V(x), exponent);

        /// <summary>Java <c>intValue()</c>: the low 32 bits (no overflow check).</summary>
        public static int IntValue(this BigInteger x) => unchecked((int)(uint)(x & uint.MaxValue));

        /// <summary>Java <c>intValue()</c>.</summary>
        public static int IntValue(this BigInteger? x) => IntValue(V(x));

        /// <summary>Java <c>longValue()</c>: the low 64 bits (no overflow check).</summary>
        public static long LongValue(this BigInteger x) => unchecked((long)(ulong)(x & ulong.MaxValue));

        /// <summary>Java <c>longValue()</c>.</summary>
        public static long LongValue(this BigInteger? x) => LongValue(V(x));

        /// <summary>Java <c>toString()</c> for a nullable receiver (the value's ToString with the provider).</summary>
        public static string ToString(this BigInteger? x, IFormatProvider provider) => V(x).ToString(provider);

        /// <summary>Java <c>compareTo(val)</c> for a nullable receiver.</summary>
        public static int CompareTo(this BigInteger? x, BigInteger? val) => V(x).CompareTo(V(val));

        /// <summary>
        /// Java <c>new BigInteger(String)</c>: an optional sign and decimal digits only (no
        /// whitespace, no grouping).
        /// </summary>
        /// <exception cref="FormatException">if the string is not a valid integer (Java NumberFormatException).</exception>
        public static BigInteger Parse(string val)
        {
            if (val == null)
            {
                throw new NullReferenceException();
            }
            int start = val.Length > 0 && (val[0] == '-' || val[0] == '+') ? 1 : 0;
            if (start == val.Length)
            {
                throw new FormatException("Zero length BigInteger");
            }
            for (int i = start; i < val.Length; i++)
            {
                if (val[i] < '0' || val[i] > '9')
                {
                    throw new FormatException("For input string: \"" + val + "\"");
                }
            }
            return BigInteger.Parse(val, System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture);
        }

        private static BigInteger Div(BigInteger x, BigInteger y)
        {
            if (y.IsZero)
            {
                throw new ArithmeticException("BigInteger divide by zero");
            }
            return BigInteger.Divide(x, y);
        }

        private static BigInteger Rem(BigInteger x, BigInteger y)
        {
            if (y.IsZero)
            {
                throw new ArithmeticException("BigInteger divide by zero");
            }
            return BigInteger.Remainder(x, y);
        }

        private static BigInteger ModPos(BigInteger x, BigInteger m)
        {
            if (m.Sign <= 0)
            {
                throw new ArithmeticException("BigInteger: modulus not positive");
            }
            BigInteger r = BigInteger.Remainder(x, m);
            return r.Sign < 0 ? r + m : r;
        }
    }
}
