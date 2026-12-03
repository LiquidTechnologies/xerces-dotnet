using System;
using System.Numerics;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// Checks the Compat number shims against Java behaviour (not part of the Xerces-J suite).
    /// Expected values are what JDK 25 produces.
    /// </summary>
    [TestFixture]
    public class JavaNumbersTest
    {
        [TestCase(1.0, "1.0")]
        [TestCase(0.1, "0.1")]
        [TestCase(100.0, "100.0")]
        [TestCase(1234567.0, "1234567.0")]
        [TestCase(1.0E7, "1.0E7")]
        [TestCase(0.001, "0.001")]
        [TestCase(1.0E-4, "1.0E-4")]
        [TestCase(123456789.0, "1.23456789E8")]
        [TestCase(-0.0, "-0.0")]
        [TestCase(-2.5, "-2.5")]
        [TestCase(0.30000000000000004, "0.30000000000000004")]
        [TestCase(double.Epsilon, "4.9E-324")]
        [TestCase(double.MaxValue, "1.7976931348623157E308")]
        [TestCase(1.0E23, "1.0E23")]
        [TestCase(2.0E-3, "0.002")]
        [TestCase(9007199254740993.0, "9.007199254740992E15")]
        [TestCase(5.0E-324 * 4, "2.0E-323")]
        [TestCase(2.2250738585072014E-308, "2.2250738585072014E-308")]
        [TestCase(double.NaN, "NaN")]
        [TestCase(double.PositiveInfinity, "Infinity")]
        [TestCase(double.NegativeInfinity, "-Infinity")]
        public void DoubleToString(double d, string expected)
        {
            Assert.That(JavaDouble.ToString(d), Is.EqualTo(expected));
        }

        [TestCase(1.1f, "1.1")]
        [TestCase(0.1f, "0.1")]
        [TestCase(1.0E10f, "1.0E10")]
        [TestCase(float.MaxValue, "3.4028235E38")]
        [TestCase(float.Epsilon, "1.4E-45")]
        [TestCase(1.0E-5f, "1.0E-5")]
        [TestCase(16777216f, "1.6777216E7")]
        public void FloatToString(float f, string expected)
        {
            Assert.That(JavaFloat.ToString(f), Is.EqualTo(expected));
        }

        [TestCase("1e3", 1000.0)]
        [TestCase(" 12.5 ", 12.5)]
        [TestCase("1.5d", 1.5)]
        [TestCase("2f", 2.0)]
        [TestCase("-Infinity", double.NegativeInfinity)]
        [TestCase("0x1p3", 8.0)]
        [TestCase(".5", 0.5)]
        [TestCase("1e400", double.PositiveInfinity)]
        public void DoubleParse(string s, double expected)
        {
            Assert.That(JavaDouble.Parse(s), Is.EqualTo(expected));
        }

        [Test]
        public void ParseIsCorrectlyRounded()
        {
            Assert.That(JavaDouble.Parse("2.2250738585072011e-308"), Is.EqualTo(2.225073858507201E-308));
            // the C# compiler parses literals with correct rounding, so they are a valid oracle
            Assert.That(JavaDouble.Parse("1.2361325132242689E-217"), Is.EqualTo(1.2361325132242689E-217));
            Assert.That(JavaDouble.Parse("4.9E-324"), Is.EqualTo(double.Epsilon));
            Assert.That(JavaDouble.Parse("2.4703282292062327E-324"), Is.EqualTo(0.0), "below half the smallest subnormal");
            Assert.That(JavaDouble.Parse("2.4703282292062328E-324"), Is.EqualTo(double.Epsilon));
            Assert.That(JavaDouble.Parse("1.7976931348623158E308"), Is.EqualTo(double.MaxValue));
            Assert.That(JavaDouble.Parse("1.7976931348623159E308"), Is.EqualTo(double.PositiveInfinity));
            Assert.That(JavaDouble.Parse("1e-99999999999"), Is.EqualTo(0.0));
            Assert.That(JavaDouble.Parse("0.000e5"), Is.EqualTo(0.0));
            // float: a direct decimal -> float rounding, not (float)double, which would round twice
            float f = JavaFloat.Parse("1.00000017881393432617187499");
            Assert.That(BitConverter.ToInt32(BitConverter.GetBytes(f), 0), Is.EqualTo(0x3F800001));
            Assert.That(JavaFloat.Parse("1.4E-45"), Is.EqualTo(float.Epsilon));
        }

        [Test]
        public void DoubleParseNaNAndErrors()
        {
            Assert.That(double.IsNaN(JavaDouble.Parse("NaN")), Is.True);
            Assert.That(() => JavaDouble.Parse("abc"), Throws.InstanceOf<FormatException>());
            Assert.That(() => JavaDouble.Parse(""), Throws.InstanceOf<FormatException>());
            Assert.That(() => JavaDouble.Parse("1,5"), Throws.InstanceOf<FormatException>());
        }

        [Test]
        public void CompareIsATotalOrder()
        {
            Assert.That(JavaDouble.Compare(-0.0, 0.0), Is.EqualTo(-1));
            Assert.That(JavaDouble.Compare(double.NaN, double.PositiveInfinity), Is.EqualTo(1));
            Assert.That(JavaDouble.Compare(double.NaN, double.NaN), Is.EqualTo(0));
            Assert.That(JavaDouble.Compare(1.0, 2.0), Is.EqualTo(-1));
            Assert.That(JavaFloat.Compare(0.0f, -0.0f), Is.EqualTo(1));
            Assert.That(JavaFloat.Compare(float.NaN, 1f), Is.EqualTo(1));
        }

        [Test]
        public void DoubleToStringRoundTripsRandomValues()
        {
            Random r = new Random(12345);
            byte[] b = new byte[8];
            for (int i = 0; i < 20000; i++)
            {
                r.NextBytes(b);
                double d = BitConverter.ToDouble(b, 0);
                if (double.IsNaN(d) || double.IsInfinity(d))
                {
                    continue;
                }
                string s = JavaDouble.ToString(d);
                Assert.That(JavaDouble.Parse(s), Is.EqualTo(d), s);
            }
        }

        [Test]
        public void IntegerConversions()
        {
            Assert.That(JavaInteger.ParseInt("+42"), Is.EqualTo(42));
            Assert.That(JavaInteger.ParseInt("-2147483648"), Is.EqualTo(int.MinValue));
            Assert.That(() => JavaInteger.ParseInt("2147483648"), Throws.InstanceOf<FormatException>());
            Assert.That(() => JavaInteger.ParseInt(" 1"), Throws.InstanceOf<FormatException>());
            Assert.That(JavaInteger.ParseInt("ff", 16), Is.EqualTo(255));
            Assert.That(JavaInteger.ToHexString(-1), Is.EqualTo("ffffffff"));
            Assert.That(JavaInteger.ToString(-255, 16), Is.EqualTo("-ff"));
            Assert.That(JavaLong.ParseLong("-9223372036854775808"), Is.EqualTo(long.MinValue));
        }

        [Test]
        public void MathRoundingAndNarrowing()
        {
            Assert.That(JavaMath.Round(2.5), Is.EqualTo(3L));
            Assert.That(JavaMath.Round(-2.5), Is.EqualTo(-2L));
            Assert.That(JavaMath.Round(-0.5), Is.EqualTo(0L));
            Assert.That(JavaMath.ToInt(double.NaN), Is.EqualTo(0));
            Assert.That(JavaMath.ToInt(1e20), Is.EqualTo(int.MaxValue));
            Assert.That(JavaMath.ToLong(-1e30), Is.EqualTo(long.MinValue));
            Assert.That(JavaMath.FloorDiv(-7, 2), Is.EqualTo(-4));
            Assert.That(JavaMath.FloorMod(-7, 2), Is.EqualTo(1));
        }

        [Test]
        public void NumberNarrowingKeepsLowBits()
        {
            BigInteger big = (BigInteger.One << 64) + 5;
            Assert.That(JavaNumber.IntValue(big), Is.EqualTo(5));
            Assert.That(JavaNumber.LongValue(BigInteger.MinusOne), Is.EqualTo(-1L));
            Assert.That(JavaNumber.IntValue(new BigDecimal("4294967297.9")), Is.EqualTo(1));
            Assert.That(JavaNumber.IntValue(7), Is.EqualTo(7));
            Assert.That(JavaNumber.DoubleValue(new BigDecimal("0.25")), Is.EqualTo(0.25));
        }

        [Test]
        public void CharacterClassification()
        {
            Assert.That(JavaCharacter.IsWhitespace('\t'), Is.True);
            Assert.That(JavaCharacter.IsWhitespace(' '), Is.False, "no-break space is not Java whitespace");
            Assert.That(JavaCharacter.Digit('f', 16), Is.EqualTo(15));
            Assert.That(JavaCharacter.Digit('g', 16), Is.EqualTo(-1));
            Assert.That(JavaCharacter.ToChars(0x1F600), Is.EqualTo(new[] { '\uD83D', '\uDE00' }));
        }
    }
}
