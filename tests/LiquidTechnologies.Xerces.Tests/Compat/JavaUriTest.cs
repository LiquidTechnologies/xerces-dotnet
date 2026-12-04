using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// Checks <see cref="JavaUri"/> against java.net.URI: parsing (components, or rejection) and
    /// resolution, for the strings in Oracle/jdk-uri.txt (written by tools/oracle/JdkOracle.java; not
    /// part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class JavaUriTest
    {
        private static IEnumerable<string[]> Lines(string kind)
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Oracle", "jdk-uri.txt");
            return File.ReadAllLines(path, Encoding.UTF8).Select(l => l.Split('\t')).Where(f => f[0] == kind);
        }

        private static string Unescape(string s)
        {
            if (s == "<null>")
            {
                return null;
            }
            return Regex.Replace(s, @"\\u([0-9a-f]{4})",
                                 m => ((char)int.Parse(m.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToString());
        }

        private static string Show(string s)
        {
            return s == null ? "<null>" : s;
        }

        [Test]
        public void ParseMatchesJava()
        {
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines("U"))
            {
                n++;
                string input = Unescape(f[1]);
                string actual;
                try
                {
                    var u = new JavaUri(input);
                    actual = string.Join("\t", Show(u.GetScheme()), Show(u.GetRawAuthority()), Show(u.GetRawPath()),
                                         Show(u.GetRawQuery()), Show(u.GetRawFragment()));
                    Assert.That(u.ToString(), Is.EqualTo(input));
                }
                catch (UriFormatException)
                {
                    actual = "E";
                }
                string expected = string.Join("\t", f.Skip(2).Select(x => Show(Unescape(x))));
                if (actual != expected)
                {
                    diffs.Add(f[1] + ": java " + expected + " | .net " + actual);
                }
            }
            Assert.That(n, Is.GreaterThan(0));
            Assert.That(diffs, Is.Empty, diffs.Count + " differences:\n" + string.Join("\n", diffs.Take(30)));
        }

        [Test]
        public void CreateThrowsArgumentException()
        {
            Assert.That(() => JavaUri.Create("a b"), Throws.ArgumentException);
            Assert.That(JavaUri.Create("http://a/").IsAbsolute(), Is.True);
            Assert.That(JavaUri.Create("a/b").IsAbsolute(), Is.False);
        }

        [Test]
        public void ResolveMatchesJava()
        {
            var bases = new Dictionary<string, JavaUri>();
            var diffs = new List<string>();
            int n = 0;
            foreach (string[] f in Lines("R"))
            {
                n++;
                string b = Unescape(f[1]);
                if (!bases.TryGetValue(b, out JavaUri baseUri))
                {
                    bases[b] = baseUri = new JavaUri(b);
                }
                string actual;
                try
                {
                    actual = baseUri.Resolve(Unescape(f[2])).ToString();
                }
                catch (ArgumentException)
                {
                    actual = "E";
                }
                string expected = f[3] == "E" ? "E" : Unescape(f[3]);
                if (actual != expected)
                {
                    diffs.Add(f[1] + " + " + f[2] + ": java " + expected + " | .net " + actual);
                }
            }
            Assert.That(n, Is.GreaterThan(0));
            Assert.That(diffs, Is.Empty, diffs.Count + " differences:\n" + string.Join("\n", diffs.Take(30)));
        }
    }
}
