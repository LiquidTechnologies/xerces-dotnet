using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// Checks <see cref="DecimalFormat"/> against java.text.DecimalFormat (US symbols) on the
    /// patterns the XPath 2.0 engine uses and every pattern its applyPattern calls reach, for the
    /// values in Oracle/decimalformat.txt (written by tools/oracle/JdkOracle.java; not part of the
    /// Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class JavaDecimalFormatTest
    {
        private static IEnumerable<string[]> Lines()
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Oracle", "decimalformat.txt");
            return File.ReadAllLines(path, Encoding.UTF8).Select(l => l.Split('\t'));
        }

        private static DecimalFormat Create(string pattern)
        {
            return new DecimalFormat(pattern, new DecimalFormatSymbols(CultureInfo.GetCultureInfo("en-US")));
        }

        [Test]
        public void ToPatternMatchesJava()
        {
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines().Where(f => f[0] == "P"))
            {
                n++;
                string actual = Create(f[1]).ToPattern();
                if (actual != f[2])
                {
                    diffs.Add(f[1] + ": java " + f[2] + ", .net " + actual);
                }
                // applyPattern on an existing instance gives the same pattern
                DecimalFormat df = Create("0.#E0");
                df.ApplyPattern(f[1]);
                if (df.ToPattern() != f[2])
                {
                    diffs.Add(f[1] + " (applyPattern): java " + f[2] + ", .net " + df.ToPattern());
                }
            }
            Assert.That(n, Is.GreaterThan(0));
            Assert.That(diffs, Is.Empty, string.Join("\n", diffs.Take(20)));
        }

        [TestCase("D")]
        [TestCase("F")]
        [TestCase("B")]
        public void FormatMatchesJava(string kind)
        {
            var formats = new Dictionary<string, DecimalFormat>();
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines().Where(f => f[0] == kind))
            {
                n++;
                if (!formats.TryGetValue(f[1], out DecimalFormat df))
                {
                    formats[f[1]] = df = Create(f[1]);
                }
                object value;
                switch (kind)
                {
                    case "D":
                        value = BitConverter.Int64BitsToDouble(Convert.ToInt64(f[2], 16));
                        break;
                    case "F":
                        value = BitConverter.ToSingle(BitConverter.GetBytes(Convert.ToUInt32(f[2], 16)), 0);
                        break;
                    default:
                        value = new BigDecimal(f[2]);
                        break;
                }
                string actual = df.Format(value, new StringBuilder(), new FieldPosition(0)).ToString();
                if (actual != f[3])
                {
                    diffs.Add(f[1] + " " + f[2] + ": java " + f[3] + ", .net " + actual);
                }
            }
            Assert.That(n, Is.GreaterThan(0));
            Assert.That(diffs, Is.Empty, diffs.Count + " differences:\n" + string.Join("\n", diffs.Take(30)));
        }

        [TestCase("0.00##")]
        [TestCase("#,##0.0")]
        [TestCase("0.0%")]
        [TestCase("00.#E0")]
        public void UnsupportedPatternsThrow(string pattern)
        {
            if (pattern == "0.00##")
            {
                Assert.That(Create(pattern).ToPattern(), Is.EqualTo("#0.00##"));
                return;
            }
            Assert.That(() => Create(pattern), Throws.InstanceOf<NotSupportedException>());
        }
    }
}
