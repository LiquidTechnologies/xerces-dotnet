using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using LiquidTechnologies.XPath2.Processor.Regex;
using NUnit.Framework;

namespace LiquidTechnologies.XPath2.Tests.Regex
{
    /// <summary>
    /// Compares the hand-written regex (LiquidTechnologies.XPath2.Processor.Regex) with the engine's
    /// Java regex package on the corpus of tools/oracle/xpath2/RegexOracle.java (Oracle/Java-regex.txt):
    /// compilation (errors with description and index), find() with groups, matches()/lookingAt()
    /// and replaceAll(). Not part of the xpath20 suite.
    /// </summary>
    [TestFixture]
    public class RegexOracleTest
    {
        private static List<string[]> lines;
        private readonly Dictionary<string, Pattern> patterns = new Dictionary<string, Pattern>();

        private static IEnumerable<string[]> Lines(string kind)
        {
            if (lines == null)
            {
                string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Oracle", "Java-regex.txt");
                lines = File.ReadAllLines(path, Encoding.UTF8).Select(l => l.Split('\t')).ToList();
            }
            return lines.Where(f => f[0] == kind);
        }

        private static string Unescape(string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 5 < s.Length && s[i + 1] == 'u')
                {
                    sb.Append((char)int.Parse(s.Substring(i + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                    i += 5;
                }
                else
                {
                    sb.Append(s[i]);
                }
            }
            return sb.ToString();
        }

        private static string Escape(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s)
            {
                if (c < 0x20 || c == 0x7f || c == '\\' || char.IsSurrogate(c))
                {
                    sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        /// <summary>As AbstractRegExFunction.compileAndExecute.</summary>
        private static int Flags(string flags)
        {
            int flag = Pattern.UNIX_LINES;
            foreach (char c in flags)
            {
                switch (c)
                {
                    case 'm':
                        flag |= Pattern.MULTILINE;
                        break;
                    case 's':
                        flag |= Pattern.DOTALL;
                        break;
                    case 'i':
                        flag |= Pattern.CASE_INSENSITIVE;
                        break;
                    case 'x':
                        flag |= Pattern.IGNORE_WHITESPACE;
                        break;
                }
            }
            return flag;
        }

        private Pattern Get(string[] f)
        {
            string key = f[1] + "\t" + f[2];
            if (!patterns.TryGetValue(key, out Pattern p))
            {
                patterns[key] = p = Pattern.Compile(Unescape(f[1]), Flags(f[2]));
            }
            return p;
        }

        private static void Check(List<string> diffs, int n)
        {
            Assert.That(n, Is.GreaterThan(0));
            Assert.That(diffs, Is.Empty, diffs.Count + " of " + n + " differ:\n" + string.Join("\n", diffs.Take(40)));
        }

        [Test]
        public void CompileMatchesJava()
        {
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines("C"))
            {
                n++;
                string actual;
                try
                {
                    Get(f);
                    actual = "OK";
                }
                catch (PatternSyntaxException e)
                {
                    actual = "E\t" + Escape(e.GetDescription()) + "\t" + e.GetIndex();
                }
                catch (Exception e)
                {
                    actual = "E\t!" + e.GetType().FullName + ": " + e.Message;
                }
                string expected = string.Join("\t", f.Skip(3));
                if (actual != expected)
                {
                    diffs.Add(f[1] + " /" + f[2] + ": java " + expected + " | .net " + actual);
                }
            }
            Check(diffs, n);
        }

        [Test]
        public void FindMatchesJava()
        {
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines("F"))
            {
                n++;
                var sb = new StringBuilder();
                try
                {
                    Matcher m = Get(f).Matcher(Unescape(f[3]));
                    int count = 0;
                    while (m.Find() && count++ < 50)
                    {
                        if (sb.Length > 0)
                        {
                            sb.Append(';');
                        }
                        sb.Append(m.Start()).Append('-').Append(m.End());
                        for (int g = 1; g <= m.GroupCount(); g++)
                        {
                            sb.Append(',').Append(m.Start(g)).Append('-').Append(m.End(g));
                        }
                    }
                }
                catch (Exception e)
                {
                    sb.Append('!').Append(e.GetType().FullName);
                }
                if (sb.ToString() != f[4])
                {
                    diffs.Add(f[1] + " /" + f[2] + " on " + f[3] + ": java " + f[4] + " | .net " + sb);
                }
            }
            Check(diffs, n);
        }

        [Test]
        public void MatchesAndLookingAtMatchJava()
        {
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines("M"))
            {
                n++;
                Pattern p = Get(f);
                string input = Unescape(f[3]);
                string actual = (p.Matcher(input).Matches() ? "1" : "0") + " " + (p.Matcher(input).LookingAt() ? "1" : "0");
                if (actual != f[4])
                {
                    diffs.Add(f[1] + " /" + f[2] + " on " + f[3] + ": java " + f[4] + " | .net " + actual);
                }
            }
            Check(diffs, n);
        }

        [Test]
        public void ReplaceAllMatchesJava()
        {
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines("R"))
            {
                n++;
                string actual;
                try
                {
                    actual = Escape(Get(f).Matcher(Unescape(f[3])).ReplaceAll(Unescape(f[4])));
                }
                catch (ArgumentOutOfRangeException)
                {
                    actual = "E:java.lang.IndexOutOfBoundsException";
                }
                catch (InvalidOperationException)
                {
                    actual = "E:java.lang.IllegalStateException";
                }
                catch (ArgumentException)
                {
                    actual = "E:java.lang.IllegalArgumentException";
                }
                if (actual != f[5])
                {
                    diffs.Add(f[1] + " /" + f[2] + " on " + f[3] + " with " + f[4] + ": java " + f[5] + " | .net " + actual);
                }
            }
            Check(diffs, n);
        }
    }
}
