using System;
using System.Numerics;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// Checks <see cref="BigDecimal"/> against java.math.BigDecimal (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class BigDecimalTest
    {
        [TestCase("1.50", "1.50", 2)]
        [TestCase("-0.000001", "-0.000001", 6)]
        [TestCase("0.0000001", "1E-7", 7)]
        [TestCase("1E+3", "1E+3", -3)]
        [TestCase("123.4e2", "1.234E+4", -1)]
        [TestCase("0E-10", "0E-10", 10)]
        [TestCase("+7", "7", 0)]
        public void ParseAndToString(string input, string expected, int scale)
        {
            BigDecimal d = new BigDecimal(input);
            Assert.That(d.ToString(), Is.EqualTo(expected));
            Assert.That(d.Scale(), Is.EqualTo(scale));
        }

        [Test]
        public void PlainString()
        {
            Assert.That(new BigDecimal("1E+3").ToPlainString(), Is.EqualTo("1000"));
            Assert.That(new BigDecimal("1E-7").ToPlainString(), Is.EqualTo("0.0000001"));
            Assert.That(new BigDecimal("-12.345").ToPlainString(), Is.EqualTo("-12.345"));
        }

        [Test]
        public void InvalidStringThrows()
        {
            Assert.That(() => new BigDecimal("1.2.3"), Throws.InstanceOf<FormatException>());
            Assert.That(() => new BigDecimal(""), Throws.InstanceOf<FormatException>());
        }

        [Test]
        public void Arithmetic()
        {
            Assert.That(new BigDecimal("1.5").Add(new BigDecimal("2.25")).ToString(), Is.EqualTo("3.75"));
            Assert.That(new BigDecimal("1.5").Subtract(new BigDecimal("2.25")).ToString(), Is.EqualTo("-0.75"));
            Assert.That(new BigDecimal("1.5").Multiply(new BigDecimal("2.25")).ToString(), Is.EqualTo("3.375"));
            Assert.That(new BigDecimal("1").Divide(new BigDecimal("3"), 5, RoundingMode.HALF_UP).ToString(), Is.EqualTo("0.33333"));
            Assert.That(new BigDecimal("1").Divide(new BigDecimal("8")).ToString(), Is.EqualTo("0.125"));
            Assert.That(() => new BigDecimal("1").Divide(new BigDecimal("3")), Throws.InstanceOf<ArithmeticException>());
            Assert.That(new BigDecimal("7.5").Remainder(new BigDecimal("2")).ToString(), Is.EqualTo("1.5"));
            Assert.That(new BigDecimal("-1.5").Negate().ToString(), Is.EqualTo("1.5"));
        }

        [TestCase("1.25", 1, RoundingMode.HALF_EVEN, "1.2")]
        [TestCase("1.35", 1, RoundingMode.HALF_EVEN, "1.4")]
        [TestCase("1.25", 1, RoundingMode.HALF_UP, "1.3")]
        [TestCase("1.25", 1, RoundingMode.HALF_DOWN, "1.2")]
        [TestCase("-1.21", 1, RoundingMode.CEILING, "-1.2")]
        [TestCase("-1.21", 1, RoundingMode.FLOOR, "-1.3")]
        [TestCase("1.21", 1, RoundingMode.UP, "1.3")]
        [TestCase("1.29", 1, RoundingMode.DOWN, "1.2")]
        [TestCase("1.2", 3, RoundingMode.UNNECESSARY, "1.200")]
        public void SetScale(string input, int scale, RoundingMode mode, string expected)
        {
            Assert.That(new BigDecimal(input).SetScale(scale, mode).ToString(), Is.EqualTo(expected));
        }

        [Test]
        public void SetScaleUnnecessaryThrowsWhenRoundingNeeded()
        {
            Assert.That(() => new BigDecimal("1.25").SetScale(1, RoundingMode.UNNECESSARY), Throws.InstanceOf<ArithmeticException>());
        }

        [Test]
        public void EqualsIsScaleSensitiveButCompareToIsNot()
        {
            BigDecimal a = new BigDecimal("2.0");
            BigDecimal b = new BigDecimal("2.00");
            Assert.That(a.Equals(b), Is.False);
            Assert.That(a.CompareTo(b), Is.EqualTo(0));
            Assert.That(a.StripTrailingZeros().Equals(b.StripTrailingZeros()), Is.True);
        }

        [Test]
        public void StripTrailingZeros()
        {
            Assert.That(new BigDecimal("1.500").StripTrailingZeros().ToString(), Is.EqualTo("1.5"));
            Assert.That(new BigDecimal("100").StripTrailingZeros().ToString(), Is.EqualTo("1E+2"));
        }

        [Test]
        public void DoubleConstructorIsExactButValueOfUsesToString()
        {
            Assert.That(new BigDecimal(0.1).ToString(),
                Is.EqualTo("0.1000000000000000055511151231257827021181583404541015625"));
            Assert.That(BigDecimal.ValueOf(0.1).ToString(), Is.EqualTo("0.1"));
            Assert.That(BigDecimal.ValueOf(123, 3).ToString(), Is.EqualTo("0.123"));
        }

        [Test]
        public void Conversions()
        {
            Assert.That(new BigDecimal("-12.9").ToBigInteger(), Is.EqualTo(new BigInteger(-12)));
            Assert.That(new BigDecimal("12.9").IntValue(), Is.EqualTo(12));
            Assert.That(new BigDecimal("18446744073709551617").IntValue(), Is.EqualTo(1), "low 32 bits");
            Assert.That(new BigDecimal("9223372036854775808").LongValue(), Is.EqualTo(long.MinValue), "low 64 bits");
            Assert.That(new BigDecimal("0.125").DoubleValue(), Is.EqualTo(0.125));
            Assert.That(new BigDecimal("123.45").Precision(), Is.EqualTo(5));
            Assert.That(new BigDecimal("-3").Signum(), Is.EqualTo(-1));
        }

        [Test]
        public void MovePoint()
        {
            Assert.That(new BigDecimal("123.45").MovePointLeft(2).ToString(), Is.EqualTo("1.2345"));
            Assert.That(new BigDecimal("123.45").MovePointRight(3).ToString(), Is.EqualTo("123450"));
        }
    }
}
