using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Oracle
{
    /// <summary>
    /// Compares the port with Xerces-J. The expected files in this folder were written by
    /// <c>tools/oracle/XercesOracle.java</c> running against the Java original; each test computes
    /// the same lines with the port (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class XercesOracleTest
    {
        private static string[] Expected(string name)
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Oracle", name);
            return File.ReadAllLines(path, Encoding.UTF8);
        }

        private static void AssertLines(string[] expected, IList<string> actual)
        {
            var diffs = new List<string>();
            for (int i = 0; i < Math.Max(expected.Length, actual.Count); i++)
            {
                string e = i < expected.Length ? expected[i] : "<missing>";
                string a = i < actual.Count ? actual[i] : "<missing>";
                if (e != a)
                {
                    diffs.Add("line " + (i + 1) + "\n  java: " + e + "\n  .net: " + a);
                }
            }
            Assert.That(diffs, Is.Empty, string.Join("\n", diffs.Take(20)));
        }

        private static string Esc(string s)
        {
            if (s == null)
            {
                return "<null>";
            }
            var b = new StringBuilder();
            foreach (char c in s)
            {
                switch (c)
                {
                    case '\\': b.Append("\\\\"); break;
                    case '\n': b.Append("\\n"); break;
                    case '\r': b.Append("\\r"); break;
                    case '\t': b.Append("\\t"); break;
                    default:
                        if (c < 0x20 || c > 0x7e)
                        {
                            b.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            b.Append(c);
                        }
                        break;
                }
            }
            return b.ToString();
        }

        private static string Unesc(string s)
        {
            var b = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != '\\')
                {
                    b.Append(s[i]);
                    continue;
                }
                char c = s[++i];
                switch (c)
                {
                    case 'n': b.Append('\n'); break;
                    case 'r': b.Append('\r'); break;
                    case 't': b.Append('\t'); break;
                    case 'u':
                        b.Append((char)int.Parse(s.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                        i += 4;
                        break;
                    default: b.Append(c); break;
                }
            }
            return b.ToString();
        }

        private static string B(bool b) => b ? "true" : "false";

        private static string Hex(int i) => i.ToString("x", CultureInfo.InvariantCulture);

        [Test]
        public void XmlCharClassesMatchJava()
        {
            var actual = new List<string>();
            int runStart = 0;
            string runValue = null;
            for (int c = 0; c <= 0x10000; c++)
            {
                string v = c == 0x10000 ? null : Flags(c);
                if (runValue != null && runValue != v)
                {
                    actual.Add(Hex(runStart) + " " + Hex(c - 1) + " " + runValue);
                    runStart = c;
                }
                if (runValue == null)
                {
                    runStart = c;
                }
                runValue = v;
            }
            foreach (int s in new[] { 0x10000, 0x1F600, 0xEFFFF, 0x10FFFF, 0x110000 })
            {
                actual.Add("sup " + Hex(s) + " " + B(XMLChar.IsSupplemental(s)) + " " + B(XMLChar.IsValid(s)) + " "
                    + B(XML11Char.IsXML11Valid(s)) + " " + B(XML11Char.IsXML11NameStart(s)) + " " + B(XML11Char.IsXML11Name(s)));
            }
            AssertLines(Expected("xmlchar.txt"), actual);
        }

        private static string Flags(int c)
        {
            bool[] a = { XMLChar.IsValid(c), XMLChar.IsInvalid(c), XMLChar.IsContent(c), XMLChar.IsMarkup(c),
                XMLChar.IsSpace(c), XMLChar.IsNameStart(c), XMLChar.IsName(c), XMLChar.IsNCNameStart(c),
                XMLChar.IsNCName(c), XMLChar.IsPubid(c), XMLChar.IsHighSurrogate(c), XMLChar.IsLowSurrogate(c) };
            bool[] b = { XML11Char.IsXML11Space(c), XML11Char.IsXML11Valid(c), XML11Char.IsXML11Invalid(c),
                XML11Char.IsXML11ValidLiteral(c), XML11Char.IsXML11Content(c), XML11Char.IsXML11InternalEntityContent(c),
                XML11Char.IsXML11NameStart(c), XML11Char.IsXML11Name(c), XML11Char.IsXML11NCNameStart(c),
                XML11Char.IsXML11NCName(c), XML11Char.IsXML11NameHighSurrogate(c) };
            return Hex(Mask(a)) + " " + Hex(Mask(b));
        }

        private static int Mask(bool[] bits)
        {
            int m = 0;
            for (int i = 0; i < bits.Length; i++)
            {
                if (bits[i])
                {
                    m |= 1 << i;
                }
            }
            return m;
        }

        [Test]
        public void NameValidationMatchesJava()
        {
            string[] expected = Expected("names.txt");
            var actual = new List<string>();
            foreach (string line in expected)
            {
                string s = Unesc(line.Substring(0, line.IndexOf("\t", StringComparison.Ordinal)));
                actual.Add(Esc(s) + "\t" + B(XMLChar.IsValidName(s)) + " " + B(XMLChar.IsValidNCName(s)) + " " + B(XMLChar.IsValidNmtoken(s))
                    + " " + B(XMLChar.IsValidIANAEncoding(s)) + " " + B(XMLChar.IsValidJavaEncoding(s))
                    + " " + B(XML11Char.IsXML11ValidName(s)) + " " + B(XML11Char.IsXML11ValidNCName(s)) + " " + B(XML11Char.IsXML11ValidNmtoken(s)));
            }
            AssertLines(expected, actual);
        }

        private const string BASE = "http://a/b/c/d;p?q";

        [Test]
        public void UriParsingAndResolutionMatchJava()
        {
            string[] expected = Expected("uri.txt");
            var actual = new List<string>();
            foreach (string line in expected)
            {
                string[] f = line.Split('\t');
                string input = Unesc(f[1]);
                switch (f[0])
                {
                    case "abs":
                        actual.Add("abs\t" + f[1] + "\t" + Describe(null, input, false));
                        break;
                    case "absgen":
                        actual.Add("absgen\t" + f[1] + "\t" + Describe(null, input, true));
                        break;
                    case "rel":
                        actual.Add("rel\t" + f[1] + "\t" + Describe(BASE, input, false));
                        break;
                    case "pair":
                        int bar = f[1].IndexOf(" | ", StringComparison.Ordinal);
                        actual.Add("pair\t" + f[1] + "\t" + Describe(Unesc(f[1].Substring(0, bar)), Unesc(f[1].Substring(bar + 3)), false));
                        break;
                    case "wf":
                        actual.Add("wf\t" + f[1] + "\t" + B(URI.IsWellFormedAddress(input)));
                        break;
                }
            }
            AssertLines(expected, actual);
        }

        private static string Describe(string @base, string spec, bool generic)
        {
            try
            {
                URI u = @base == null ? new URI(spec, generic) : new URI(new URI(@base), spec);
                return Esc(u.ToString()) + "\t" + Esc(u.Scheme) + "|" + Esc(u.Userinfo) + "|" + Esc(u.Host) + "|"
                    + u.Port.ToString(CultureInfo.InvariantCulture) + "|" + Esc(u.RegBasedAuthority) + "|" + Esc(u.Path) + "|"
                    + Esc(u.QueryString) + "|" + Esc(u.Fragment) + "|" + B(u.IsGenericURI) + "|" + Esc(u.SchemeSpecificPart);
            }
            catch (Exception e)
            {
                return "!" + JavaExceptionName(e) + ": " + Esc(e.Message);
            }
        }

        private static string JavaExceptionName(Exception e)
        {
            switch (e)
            {
                case URI.MalformedURIException _:
                    return "org.apache.xerces.util.URI$MalformedURIException";
                case NullReferenceException _:
                    return "java.lang.NullPointerException";
                default:
                    return e.GetType().FullName;
            }
        }

        [Test]
        public void EncodingMapMatchesJava()
        {
            var actual = new List<string>();
            Dump(actual, "iana2java", "fIANA2JavaMap");
            Dump(actual, "java2iana", "fJava2IANAMap");
            AssertLines(Expected("encodingmap.txt"), actual);
        }

        private static void Dump(List<string> actual, string tag, string field)
        {
            var map = (IDictionary)typeof(EncodingMap).GetField(field, BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            var keys = map.Keys.Cast<string>().ToList();
            keys.Sort(StringComparer.Ordinal);
            foreach (string k in keys)
            {
                actual.Add(tag + "\t" + k + "\t" + map[k]);
            }
        }

        private static readonly string[] BUNDLES =
        {
            "org.apache.xerces.impl.msg.XMLMessages", "org.apache.xerces.impl.msg.XMLSchemaMessages",
            "org.apache.xerces.impl.msg.DatatypeMessages", "org.apache.xerces.impl.msg.SAXMessages",
            "org.apache.xerces.impl.msg.DOMMessages", "org.apache.xerces.impl.msg.JAXPValidationMessages",
            "org.apache.xerces.impl.msg.XIncludeMessages", "org.apache.xerces.impl.msg.XPointerMessages",
            "org.apache.xerces.impl.msg.XMLSerializerMessages", "org.apache.xerces.impl.xpath.regex.message",
        };

        [Test]
        public void MessageBundlesAndFormattingMatchJava()
        {
            // the bundles are embedded in the Xerces assembly: make sure it is loaded
            Assert.That(typeof(LiquidTechnologies.Xerces.Impl.Msg.XMLMessageFormatter).Assembly, Is.Not.Null);
            object[] arguments = { "A0", "A1", null, "A3", "A4", "A5", "A6", "A7" };
            var actual = new List<string>();
            foreach (string name in BUNDLES)
            {
                WriteBundle(actual, name, CultureInfo.InvariantCulture, arguments);
            }
            WriteBundle(actual, "org.apache.xerces.impl.xpath.regex.message", CultureInfo.GetCultureInfo("fr"), arguments);
            WriteBundle(actual, "org.apache.xerces.impl.xpath.regex.message", CultureInfo.GetCultureInfo("ja"), arguments);
            AssertLines(Expected("messages.txt"), actual);
        }

        private static void WriteBundle(List<string> actual, string name, CultureInfo locale, object[] arguments)
        {
            ResourceBundle bundle = ResourceBundle.GetBundle(name, locale);
            var keys = bundle.GetKeys().ToList();
            keys.Sort(StringComparer.Ordinal);
            string tag = name.Substring(name.LastIndexOf('.') + 1) + (locale.Name.Length > 0 ? "_" + locale.TwoLetterISOLanguageName : "");
            foreach (string key in keys)
            {
                string raw = bundle.GetString(key);
                string formatted;
                try
                {
                    formatted = MessageFormat.Format(raw, arguments);
                }
                catch (ArgumentException)
                {
                    formatted = "!IllegalArgumentException";
                }
                actual.Add(tag + "\t" + key + "\t" + Esc(raw) + "\t" + Esc(formatted));
            }
        }
    }
}
