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
    /// <summary>Rounding modes of <c>java.math.RoundingMode</c>.</summary>
    public enum RoundingMode
    {
        /// <summary>Away from zero.</summary>
        UP = 0,
        /// <summary>Towards zero.</summary>
        DOWN = 1,
        /// <summary>Towards positive infinity.</summary>
        CEILING = 2,
        /// <summary>Towards negative infinity.</summary>
        FLOOR = 3,
        /// <summary>Nearest neighbour, ties away from zero.</summary>
        HALF_UP = 4,
        /// <summary>Nearest neighbour, ties towards zero.</summary>
        HALF_DOWN = 5,
        /// <summary>Nearest neighbour, ties to the even neighbour.</summary>
        HALF_EVEN = 6,
        /// <summary>Exact result required.</summary>
        UNNECESSARY = 7,
    }

    /// <summary>
    /// Immutable arbitrary-precision signed decimal with Java <c>java.math.BigDecimal</c>
    /// semantics: an unscaled <see cref="BigInteger"/> value and a 32-bit scale, value =
    /// unscaled × 10^-scale. <see cref="ToString()"/>, <see cref="Equals(object)"/> (scale-sensitive)
    /// and <see cref="CompareTo(BigDecimal)"/> (scale-insensitive) follow Java.
    /// </summary>
    [Serializable]
    public sealed class BigDecimal : IComparable<BigDecimal>, IComparable, IEquatable<BigDecimal>
    {
        /// <summary>Java <c>ROUND_UP</c>.</summary>
        public const int ROUND_UP = 0;
        /// <summary>Java <c>ROUND_DOWN</c>.</summary>
        public const int ROUND_DOWN = 1;
        /// <summary>Java <c>ROUND_CEILING</c>.</summary>
        public const int ROUND_CEILING = 2;
        /// <summary>Java <c>ROUND_FLOOR</c>.</summary>
        public const int ROUND_FLOOR = 3;
        /// <summary>Java <c>ROUND_HALF_UP</c>.</summary>
        public const int ROUND_HALF_UP = 4;
        /// <summary>Java <c>ROUND_HALF_DOWN</c>.</summary>
        public const int ROUND_HALF_DOWN = 5;
        /// <summary>Java <c>ROUND_HALF_EVEN</c>.</summary>
        public const int ROUND_HALF_EVEN = 6;
        /// <summary>Java <c>ROUND_UNNECESSARY</c>.</summary>
        public const int ROUND_UNNECESSARY = 7;

        /// <summary>0, scale 0.</summary>
        public static readonly BigDecimal ZERO = new BigDecimal(BigInteger.Zero, 0);
        /// <summary>1, scale 0.</summary>
        public static readonly BigDecimal ONE = new BigDecimal(BigInteger.One, 0);
        /// <summary>10, scale 0.</summary>
        public static readonly BigDecimal TEN = new BigDecimal(new BigInteger(10), 0);

        private readonly BigInteger fUnscaled;
        private readonly int fScale;

        /// <summary>Creates a value of <paramref name="unscaledVal"/> × 10^-<paramref name="scale"/>.</summary>
        public BigDecimal(BigInteger unscaledVal, int scale)
        {
            fUnscaled = unscaledVal;
            fScale = scale;
        }

        /// <summary>Creates an integer value with scale 0.</summary>
        public BigDecimal(BigInteger val) : this(val, 0)
        {
        }

        /// <summary>
        /// Creates an integer value with scale 0 from the port's nullable BigInteger (Java passes a
        /// possibly-null BigInteger reference).
        /// </summary>
        /// <exception cref="NullReferenceException">if <paramref name="val"/> is null, as in Java.</exception>
        public BigDecimal(BigInteger? val) : this(val ?? throw new NullReferenceException(), 0)
        {
        }

        /// <summary>Creates an integer value with scale 0.</summary>
        public BigDecimal(int val) : this(new BigInteger(val), 0)
        {
        }

        /// <summary>Creates an integer value with scale 0.</summary>
        public BigDecimal(long val) : this(new BigInteger(val), 0)
        {
        }

        /// <summary>
        /// Exact decimal expansion of a binary double (Java <c>new BigDecimal(double)</c>).
        /// Prefer <see cref="ValueOf(double)"/>, which uses the canonical string form.
        /// </summary>
        public BigDecimal(double val)
        {
            if (double.IsNaN(val) || double.IsInfinity(val))
            {
                throw new FormatException("Infinite or NaN");
            }
            long bits = BitConverter.DoubleToInt64Bits(val);
            int sign = (bits >> 63) == 0 ? 1 : -1;
            int exponent = (int)((bits >> 52) & 0x7ffL);
            long significand = exponent == 0 ? (bits & ((1L << 52) - 1)) << 1 : (bits & ((1L << 52) - 1)) | (1L << 52);
            exponent -= 1075;
            if (significand == 0)
            {
                fUnscaled = BigInteger.Zero;
                fScale = 0;
                return;
            }
            while ((significand & 1) == 0)
            {
                significand >>= 1;
                exponent++;
            }
            BigInteger v = new BigInteger(sign * significand);
            if (exponent >= 0)
            {
                fUnscaled = v * BigInteger.Pow(2, exponent);
                fScale = 0;
            }
            else
            {
                fUnscaled = v * BigInteger.Pow(5, -exponent);
                fScale = -exponent;
            }
        }

        /// <summary>Parses a decimal string (Java <c>new BigDecimal(String)</c>), e.g. <c>-1.23E-10</c>.</summary>
        /// <exception cref="FormatException">if the string is not a valid representation.</exception>
        public BigDecimal(string val)
        {
            if (val == null)
            {
                throw new NullReferenceException();
            }
            int n = val.Length;
            int i = 0;
            bool neg = false;
            if (n > 0 && (val[0] == '-' || val[0] == '+'))
            {
                neg = val[0] == '-';
                i = 1;
            }
            var digits = new StringBuilder();
            int scale = 0;
            bool dot = false;
            bool any = false;
            for (; i < n; i++)
            {
                char c = val[i];
                if (c >= '0' && c <= '9')
                {
                    digits.Append(c);
                    any = true;
                    if (dot)
                    {
                        scale++;
                    }
                }
                else if (c == '.' && !dot)
                {
                    dot = true;
                }
                else if (c == 'e' || c == 'E')
                {
                    break;
                }
                else
                {
                    throw new FormatException("Character " + c + " is neither a decimal digit number, decimal point, nor \"e\" notation exponential mark.");
                }
            }
            if (!any)
            {
                throw new FormatException("No digits found.");
            }
            if (i < n)
            {
                string e = val.Substring(i + 1);
                if (e.Length == 0)
                {
                    throw new FormatException("No exponent digits.");
                }
                long exp = JavaLong.ParseLong(e);
                long ns = scale - exp;
                if (ns > int.MaxValue || ns < int.MinValue)
                {
                    throw new FormatException("Scale out of range.");
                }
                scale = (int)ns;
            }
            BigInteger u = BigInteger.Parse(digits.ToString(), NumberStyles.None, CultureInfo.InvariantCulture);
            fUnscaled = neg ? -u : u;
            fScale = scale;
        }

        /// <summary>Java <c>BigDecimal.valueOf(long)</c>.</summary>
        public static BigDecimal ValueOf(long val)
        {
            return new BigDecimal(new BigInteger(val), 0);
        }

        /// <summary>Java <c>BigDecimal.valueOf(long unscaled, int scale)</c>.</summary>
        public static BigDecimal ValueOf(long unscaledVal, int scale)
        {
            return new BigDecimal(new BigInteger(unscaledVal), scale);
        }

        /// <summary>Java <c>BigDecimal.valueOf(double)</c>: uses Java's <c>Double.toString</c>.</summary>
        public static BigDecimal ValueOf(double val)
        {
            return new BigDecimal(JavaDouble.ToString(val));
        }

        /// <summary>The scale.</summary>
        public int Scale()
        {
            return fScale;
        }

        /// <summary>The unscaled value.</summary>
        public BigInteger UnscaledValue()
        {
            return fUnscaled;
        }

        /// <summary>-1, 0 or 1.</summary>
        public int Signum()
        {
            return fUnscaled.Sign;
        }

        /// <summary>The number of decimal digits in the unscaled value (1 for zero).</summary>
        public int Precision()
        {
            return DigitCount(fUnscaled);
        }

        private static int DigitCount(BigInteger v)
        {
            if (v.IsZero)
            {
                return 1;
            }
            return BigInteger.Abs(v).ToString(CultureInfo.InvariantCulture).Length;
        }

        /// <summary>this + augend; scale is max of the scales.</summary>
        public BigDecimal Add(BigDecimal augend)
        {
            Align(this, augend, out BigInteger a, out BigInteger b, out int scale);
            return new BigDecimal(a + b, scale);
        }

        /// <summary>this - subtrahend; scale is max of the scales.</summary>
        public BigDecimal Subtract(BigDecimal subtrahend)
        {
            Align(this, subtrahend, out BigInteger a, out BigInteger b, out int scale);
            return new BigDecimal(a - b, scale);
        }

        /// <summary>this × multiplicand; scale is the sum of the scales.</summary>
        public BigDecimal Multiply(BigDecimal multiplicand)
        {
            return new BigDecimal(fUnscaled * multiplicand.fUnscaled, CheckScale((long)fScale + multiplicand.fScale));
        }

        /// <summary>-this.</summary>
        public BigDecimal Negate()
        {
            return new BigDecimal(-fUnscaled, fScale);
        }

        /// <summary>|this|.</summary>
        public BigDecimal Abs()
        {
            return fUnscaled.Sign < 0 ? Negate() : this;
        }

        /// <summary>this ^ n (n &gt;= 0); scale is this.scale × n.</summary>
        public BigDecimal Pow(int n)
        {
            if (n < 0 || n > 999999999)
            {
                throw new ArithmeticException("Invalid operation");
            }
            return new BigDecimal(BigInteger.Pow(fUnscaled, n), CheckScale((long)fScale * n));
        }

        /// <summary>
        /// Exact quotient (Java <c>divide(BigDecimal)</c>); preferred scale is this.scale - divisor.scale.
        /// </summary>
        /// <exception cref="ArithmeticException">if the quotient has a non-terminating decimal expansion or the divisor is zero.</exception>
        public BigDecimal Divide(BigDecimal divisor)
        {
            if (divisor.fUnscaled.IsZero)
            {
                throw new ArithmeticException(fUnscaled.IsZero ? "Division undefined" : "Division by zero");
            }
            int preferred = CheckScale((long)fScale - divisor.fScale);
            if (fUnscaled.IsZero)
            {
                return new BigDecimal(BigInteger.Zero, preferred);
            }
            BigInteger a = fUnscaled;
            BigInteger b = divisor.fUnscaled;
            if (b.Sign < 0)
            {
                a = -a;
                b = -b;
            }
            BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(a), b);
            a /= g;
            b /= g;
            int twos = 0;
            int fives = 0;
            BigInteger r = b;
            while (r.IsEven && !r.IsZero)
            {
                r /= 2;
                twos++;
            }
            while ((r % 5).IsZero)
            {
                r /= 5;
                fives++;
            }
            if (!r.IsOne)
            {
                throw new ArithmeticException("Non-terminating decimal expansion; no exact representable decimal result.");
            }
            int k = Math.Max(twos, fives);
            BigInteger q = a * (BigInteger.Pow(10, k) / b);
            BigDecimal result = new BigDecimal(q, CheckScale((long)preferred + k));
            return result.StripZerosToScale(preferred);
        }

        /// <summary>Quotient with the given scale and rounding.</summary>
        public BigDecimal Divide(BigDecimal divisor, int scale, RoundingMode roundingMode)
        {
            if (divisor.fUnscaled.IsZero)
            {
                throw new ArithmeticException(fUnscaled.IsZero ? "Division undefined" : "Division by zero");
            }
            // value = (u1 * 10^-s1) / (u2 * 10^-s2) = (u1/u2) * 10^(s2-s1); want unscaled at 'scale'
            long shift = (long)scale + divisor.fScale - fScale;
            BigInteger num = fUnscaled;
            BigInteger den = divisor.fUnscaled;
            if (shift >= 0)
            {
                num *= BigInteger.Pow(10, (int)shift);
            }
            else
            {
                den *= BigInteger.Pow(10, (int)-shift);
            }
            return new BigDecimal(DivideAndRound(num, den, roundingMode), scale);
        }

        /// <summary>Quotient with the given scale and legacy rounding constant.</summary>
        public BigDecimal Divide(BigDecimal divisor, int scale, int roundingMode)
        {
            return Divide(divisor, scale, ToMode(roundingMode));
        }

        /// <summary>Quotient with this.scale and the given rounding.</summary>
        public BigDecimal Divide(BigDecimal divisor, RoundingMode roundingMode)
        {
            return Divide(divisor, fScale, roundingMode);
        }

        /// <summary>Quotient with this.scale and the legacy rounding constant.</summary>
        public BigDecimal Divide(BigDecimal divisor, int roundingMode)
        {
            return Divide(divisor, fScale, ToMode(roundingMode));
        }

        /// <summary>Integer part of the quotient (Java <c>divideToIntegralValue</c>), preferred scale this.scale - divisor.scale.</summary>
        public BigDecimal DivideToIntegralValue(BigDecimal divisor)
        {
            BigDecimal q = Divide(divisor, 0, RoundingMode.DOWN);
            int preferred = CheckScale((long)fScale - divisor.fScale);
            return preferred > 0 ? q.SetScale(preferred) : q.StripZerosToScale(preferred);
        }

        /// <summary>this - divideToIntegralValue(divisor) × divisor.</summary>
        public BigDecimal Remainder(BigDecimal divisor)
        {
            return Subtract(DivideToIntegralValue(divisor).Multiply(divisor));
        }

        /// <summary>Changes the scale; throws if rounding would be needed.</summary>
        public BigDecimal SetScale(int newScale)
        {
            return SetScale(newScale, RoundingMode.UNNECESSARY);
        }

        /// <summary>Changes the scale with the legacy rounding constant.</summary>
        public BigDecimal SetScale(int newScale, int roundingMode)
        {
            return SetScale(newScale, ToMode(roundingMode));
        }

        /// <summary>Changes the scale with the given rounding.</summary>
        public BigDecimal SetScale(int newScale, RoundingMode roundingMode)
        {
            if (newScale == fScale)
            {
                return this;
            }
            if (newScale > fScale)
            {
                return new BigDecimal(fUnscaled * BigInteger.Pow(10, CheckScale((long)newScale - fScale)), newScale);
            }
            BigInteger div = BigInteger.Pow(10, CheckScale((long)fScale - newScale));
            return new BigDecimal(DivideAndRound(fUnscaled, div, roundingMode), newScale);
        }

        /// <summary>Rounds to <paramref name="precision"/> significant digits (0 = unlimited).</summary>
        public BigDecimal Round(int precision, RoundingMode mode)
        {
            if (precision <= 0)
            {
                return this;
            }
            int drop = Precision() - precision;
            if (drop <= 0)
            {
                return this;
            }
            BigDecimal r = SetScale(CheckScale((long)fScale - drop), mode);
            if (r.Precision() > precision)
            {
                r = r.SetScale(CheckScale((long)r.fScale - 1), mode);
            }
            return r;
        }

        /// <summary>Moves the decimal point left by n places.</summary>
        public BigDecimal MovePointLeft(int n)
        {
            BigDecimal r = new BigDecimal(fUnscaled, CheckScale((long)fScale + n));
            return r.fScale < 0 ? r.SetScale(0) : r;
        }

        /// <summary>Moves the decimal point right by n places.</summary>
        public BigDecimal MovePointRight(int n)
        {
            BigDecimal r = new BigDecimal(fUnscaled, CheckScale((long)fScale - n));
            return r.fScale < 0 ? r.SetScale(0) : r;
        }

        /// <summary>this × 10^n with scale this.scale - n.</summary>
        public BigDecimal ScaleByPowerOfTen(int n)
        {
            return new BigDecimal(fUnscaled, CheckScale((long)fScale - n));
        }

        /// <summary>Removes trailing zeros (zero becomes 0 with scale 0).</summary>
        public BigDecimal StripTrailingZeros()
        {
            if (fUnscaled.IsZero)
            {
                return ZERO;
            }
            return StripZerosToScale(int.MinValue);
        }

        private BigDecimal StripZerosToScale(int preferredScale)
        {
            BigInteger u = fUnscaled;
            int s = fScale;
            while (s > preferredScale && !u.IsZero)
            {
                BigInteger q = BigInteger.DivRem(u, 10, out BigInteger rem);
                if (!rem.IsZero)
                {
                    break;
                }
                u = q;
                s--;
            }
            return s == fScale ? this : new BigDecimal(u, s);
        }

        /// <summary>Numeric comparison, ignoring scale (2.0 equals 2.00).</summary>
        public int CompareTo(BigDecimal other)
        {
            Align(this, other, out BigInteger a, out BigInteger b, out _);
            return a.CompareTo(b);
        }

        int IComparable.CompareTo(object obj)
        {
            return CompareTo((BigDecimal)obj);
        }

        /// <summary>The smaller of this and val.</summary>
        public BigDecimal Min(BigDecimal val)
        {
            return CompareTo(val) <= 0 ? this : val;
        }

        /// <summary>The larger of this and val.</summary>
        public BigDecimal Max(BigDecimal val)
        {
            return CompareTo(val) >= 0 ? this : val;
        }

        /// <summary>Java <c>equals</c>: equal value <em>and</em> scale.</summary>
        public bool Equals(BigDecimal? other)
        {
            return other != null && fScale == other.fScale && fUnscaled.Equals(other.fUnscaled);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            return Equals(obj as BigDecimal);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return unchecked((31 * fUnscaled.GetHashCode()) + fScale);
        }

        /// <summary>Integer part (truncated).</summary>
        public BigInteger ToBigInteger()
        {
            return fScale <= 0 ? fUnscaled * BigInteger.Pow(10, -fScale) : BigInteger.Divide(fUnscaled, BigInteger.Pow(10, fScale));
        }

        /// <summary>Integer part; throws if there is a non-zero fraction.</summary>
        public BigInteger ToBigIntegerExact()
        {
            return SetScale(0, RoundingMode.UNNECESSARY).fUnscaled;
        }

        /// <summary>Java <c>intValue()</c>: low 32 bits of the integer part.</summary>
        public int IntValue()
        {
            return unchecked((int)(uint)(ToBigInteger() & uint.MaxValue));
        }

        /// <summary>Java <c>longValue()</c>: low 64 bits of the integer part.</summary>
        public long LongValue()
        {
            return unchecked((long)(ulong)(ToBigInteger() & ulong.MaxValue));
        }

        /// <summary>Java <c>intValueExact()</c>.</summary>
        public int IntValueExact()
        {
            BigInteger v = ToBigIntegerExact();
            if (v < int.MinValue || v > int.MaxValue)
            {
                throw new ArithmeticException("Overflow");
            }
            return (int)v;
        }

        /// <summary>Nearest double.</summary>
        public double DoubleValue()
        {
            return double.Parse(ToString(), CultureInfo.InvariantCulture);
        }

        /// <summary>Nearest float.</summary>
        public float FloatValue()
        {
            return (float)DoubleValue();
        }

        /// <summary>The unit in the last place: 1 × 10^-scale.</summary>
        public BigDecimal Ulp()
        {
            return new BigDecimal(BigInteger.One, fScale);
        }

        /// <summary>
        /// Java <c>toString()</c>: plain notation when scale &gt;= 0 and the adjusted exponent is
        /// &gt;= -6, otherwise scientific notation (<c>1.23E+5</c>, <c>1E-7</c>).
        /// </summary>
        public override string ToString()
        {
            string digits = BigInteger.Abs(fUnscaled).ToString(CultureInfo.InvariantCulture);
            long adjusted = -(long)fScale + (digits.Length - 1);
            var sb = new StringBuilder();
            if (fUnscaled.Sign < 0)
            {
                sb.Append('-');
            }
            if (fScale >= 0 && adjusted >= -6)
            {
                AppendPlain(sb, digits, fScale);
                return sb.ToString();
            }
            sb.Append(digits[0]);
            if (digits.Length > 1)
            {
                sb.Append('.');
                sb.Append(digits, 1, digits.Length - 1);
            }
            sb.Append('E');
            if (adjusted >= 0)
            {
                sb.Append('+');
            }
            sb.Append(adjusted.ToString(CultureInfo.InvariantCulture));
            return sb.ToString();
        }

        /// <summary>Java <c>toPlainString()</c>: never uses an exponent.</summary>
        public string ToPlainString()
        {
            string digits = BigInteger.Abs(fUnscaled).ToString(CultureInfo.InvariantCulture);
            var sb = new StringBuilder();
            if (fUnscaled.Sign < 0)
            {
                sb.Append('-');
            }
            if (fScale <= 0)
            {
                sb.Append(digits);
                if (!fUnscaled.IsZero)
                {
                    sb.Append('0', -fScale);
                }
                return sb.ToString();
            }
            AppendPlain(sb, digits, fScale);
            return sb.ToString();
        }

        private static void AppendPlain(StringBuilder sb, string digits, int scale)
        {
            if (scale == 0)
            {
                sb.Append(digits);
            }
            else if (digits.Length > scale)
            {
                sb.Append(digits, 0, digits.Length - scale);
                sb.Append('.');
                sb.Append(digits, digits.Length - scale, scale);
            }
            else
            {
                sb.Append("0.");
                sb.Append('0', scale - digits.Length);
                sb.Append(digits);
            }
        }

        private static void Align(BigDecimal x, BigDecimal y, out BigInteger a, out BigInteger b, out int scale)
        {
            if (x.fScale == y.fScale)
            {
                a = x.fUnscaled;
                b = y.fUnscaled;
                scale = x.fScale;
            }
            else if (x.fScale > y.fScale)
            {
                a = x.fUnscaled;
                b = y.fUnscaled * BigInteger.Pow(10, x.fScale - y.fScale);
                scale = x.fScale;
            }
            else
            {
                a = x.fUnscaled * BigInteger.Pow(10, y.fScale - x.fScale);
                b = y.fUnscaled;
                scale = y.fScale;
            }
        }

        private static int CheckScale(long scale)
        {
            if (scale > int.MaxValue || scale < int.MinValue)
            {
                throw new ArithmeticException(scale > 0 ? "Underflow" : "Overflow");
            }
            return (int)scale;
        }

        private static RoundingMode ToMode(int legacy)
        {
            if (legacy < ROUND_UP || legacy > ROUND_UNNECESSARY)
            {
                throw new ArgumentException("Invalid rounding mode");
            }
            return (RoundingMode)legacy;
        }

        private static BigInteger DivideAndRound(BigInteger num, BigInteger den, RoundingMode mode)
        {
            BigInteger q = BigInteger.DivRem(num, den, out BigInteger rem);
            if (rem.IsZero)
            {
                return q;
            }
            int sign = num.Sign * den.Sign;
            int cmpHalf = (BigInteger.Abs(rem) * 2).CompareTo(BigInteger.Abs(den));
            bool increment;
            switch (mode)
            {
                case RoundingMode.UNNECESSARY:
                    throw new ArithmeticException("Rounding necessary");
                case RoundingMode.UP:
                    increment = true;
                    break;
                case RoundingMode.DOWN:
                    increment = false;
                    break;
                case RoundingMode.CEILING:
                    increment = sign > 0;
                    break;
                case RoundingMode.FLOOR:
                    increment = sign < 0;
                    break;
                case RoundingMode.HALF_UP:
                    increment = cmpHalf >= 0;
                    break;
                case RoundingMode.HALF_DOWN:
                    increment = cmpHalf > 0;
                    break;
                case RoundingMode.HALF_EVEN:
                    increment = cmpHalf > 0 || (cmpHalf == 0 && !q.IsEven);
                    break;
                default:
                    throw new ArgumentException("Invalid rounding mode");
            }
            return increment ? q + sign : q;
        }
    }
}
