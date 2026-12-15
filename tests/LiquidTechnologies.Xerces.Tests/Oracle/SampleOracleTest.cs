using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Oracle
{
    /// <summary>
    /// Runs a ported sample (<c>sax.DocumentTracer</c>, or the one named in <c>sample.txt</c>) over the
    /// files in <c>Oracle/&lt;folder&gt;/files.txt</c> and compares its output (standard output, then
    /// <c>#stderr</c> and standard error), line by line, with the Xerces-J sample's output written by
    /// <c>tools/oracle/sample-oracle.sh</c> (not part of the Xerces-J suite). Each folder names the
    /// parser configuration (<c>configuration.txt</c>) and, optionally, the sample options (<c>args.txt</c>).
    /// </summary>
    [TestFixture]
    [NonParallelizable] // redirects Console.Out/Error and JavaSystem.Out and changes the current directory
    public class SampleOracleTest
    {
        private const string ConfigurationProperty = "org.apache.xerces.xni.parser.XMLParserConfiguration";

        /// <summary>What the sample prints, then " - " and the message, when parse() throws.</summary>
        private const string ParseErrorPrefix = "error: Parse error occurred";

        /// <summary>The oracle folders under Oracle/.</summary>
        private static readonly string[] Folders = { "SaxTracer", "SaxTracerValidating", "DomWriter", "DomWriterCanonical",
                                                     "SaxTracerSchema", "DomWriterSchema", "JaxpTypeInfoWriter",
                                                     "SaxTracerXInclude", "DomDOM3", "DomAddLines", "DomElementPrinter",
                                                     "DomGetElementsByTagName", "XniTracer", "XniPSVIWriter", "XniCSV",
                                                     "XsQueryXS", "SimpleTypeUsage",
                                                     "JaxpTypeInfoWriter11", "XsXSSerializer",
                                                     // TestFiles/port/type-permutations*: every way of defining a
                                                     // type, as XSD 1.0, the same schema as 1.1, and the 1.1-only schema
                                                     "JaxpTypeInfoWriterTypes", "JaxpTypeInfoWriterTypesAs11",
                                                     "JaxpTypeInfoWriterTypes11" };

        /// <summary>The samples by Java class name.</summary>
        private static readonly Dictionary<string, Action<string[]>> Samples = new Dictionary<string, Action<string[]>>(StringComparer.Ordinal)
        {
            { "sax.DocumentTracer", LiquidTechnologies.Samples.Sax.DocumentTracer.Main },
            { "dom.Writer", LiquidTechnologies.Samples.Dom.Writer.Main },
            { "jaxp.TypeInfoWriter", LiquidTechnologies.Samples.Jaxp.TypeInfoWriter.Main },
            { "dom.DOM3", LiquidTechnologies.Samples.Dom.DOM3.Main },
            { "dom.DOMAddLines", LiquidTechnologies.Samples.Dom.DOMAddLines.Main },
            { "dom.ElementPrinter", LiquidTechnologies.Samples.Dom.ElementPrinter.Main },
            { "dom.GetElementsByTagName", LiquidTechnologies.Samples.Dom.GetElementsByTagName.Main },
            { "xni.DocumentTracer", LiquidTechnologies.Samples.Xni.DocumentTracer.Main },
            { "xni.Writer", LiquidTechnologies.Samples.Xni.Writer.Main },
            { "xs.QueryXS", LiquidTechnologies.Samples.Xs.QueryXS.Main },
            { "xs.XSSerializer", LiquidTechnologies.Samples.Xs.XSSerializer.Main },
            { "simpletype.SimpleTypeUsage", LiquidTechnologies.Samples.Simpletype.SimpleTypeUsage.Main },
        };

        static SampleOracleTest()
        {
            // the xni samples take their parser configuration by Java class name (-p), as the samples
            // executable registers them (Program.cs)
            JavaClass.Register("xni.parser.CSVConfiguration", typeof(LiquidTechnologies.Samples.Xni.Parser.CSVConfiguration));
            JavaClass.Register("xni.parser.PSVIConfiguration", typeof(LiquidTechnologies.Samples.Xni.Parser.PSVIConfiguration));
        }

        private static string OracleRoot
        {
            get { return Path.Combine(Path.GetDirectoryName(typeof(SampleOracleTest).Assembly.Location), "Oracle"); }
        }

        /// <summary>(folder, traced file relative to the Xerces-J root and to the test output directory).</summary>
        public static IEnumerable<TestCaseData> Cases()
        {
            foreach (string folder in Folders)
            {
                foreach (string file in File.ReadAllLines(Path.Combine(OracleRoot, folder, "files.txt")).Where(l => l.Trim().Length > 0))
                {
                    yield return new TestCaseData(folder, file).SetName(folder + "(" + file + ")");
                }
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void SampleMatchesJava(string folder, string file)
        {
            string dir = Path.Combine(OracleRoot, folder);
            string[] expected = Lines(File.ReadAllText(Path.Combine(dir, file.Replace('/', '_') + ".txt"), Encoding.UTF8), null).ToArray();
            string configuration = File.ReadAllText(Path.Combine(dir, "configuration.txt")).Trim();
            string sampleFile = Path.Combine(dir, "sample.txt");
            Action<string[]> sample = Samples[File.Exists(sampleFile) ? File.ReadAllText(sampleFile).Trim() : "sax.DocumentTracer"];
            string argsFile = Path.Combine(dir, "args.txt");
            var args = new List<string>();
            if (File.Exists(argsFile))
            {
                args.AddRange(File.ReadAllText(argsFile).Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
            }
            args.Add(file);

            string testDir = TestContext.CurrentContext.TestDirectory;
            string root = "file:///" + testDir.Replace('\\', '/').TrimStart('/') + "/";
            TextWriter savedOut = Console.Out;
            TextWriter savedErr = Console.Error;
            string savedDir = Environment.CurrentDirectory;
            string savedConfiguration = JavaSystem.GetProperty(ConfigurationProperty);
            var output = new StringWriter();
            var error = new StringWriter();
            var outputStream = new MemoryStream(); // System.out passed as an OutputStream (dom.Writer)
            try
            {
                Console.SetOut(output);
                Console.SetError(error);
                JavaSystem.SetOut(outputStream);
                Environment.CurrentDirectory = testDir;
                JavaSystem.SetProperty(ConfigurationProperty, configuration);
                sample(args.ToArray());
            }
            finally
            {
                Console.SetOut(savedOut);
                Console.SetError(savedErr);
                JavaSystem.SetOut(null);
                Environment.CurrentDirectory = savedDir;
                if (savedConfiguration == null)
                {
                    JavaSystem.ClearProperty(ConfigurationProperty);
                }
                else
                {
                    JavaSystem.SetProperty(ConfigurationProperty, savedConfiguration);
                }
            }

            var actual = new List<string>(Lines(output.ToString() + Encoding.UTF8.GetString(outputStream.ToArray()), root));
            List<string> errLines = Lines(error.ToString(), root);
            // An I/O failure: the exception message and stack trace are platform text
            int parseError = errLines.FindIndex(l => l.StartsWith(ParseErrorPrefix + " - ", StringComparison.Ordinal));
            if (parseError >= 0)
            {
                errLines.RemoveRange(parseError, errLines.Count - parseError);
                errLines.Add(ParseErrorPrefix);
            }
            if (errLines.Count > 0)
            {
                actual.Add("#stderr");
                actual.AddRange(errLines);
            }

            expected = SortSameLocationErrors(expected.ToList()).ToArray();
            actual = SortSameLocationErrors(actual);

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

        /// <summary>
        /// Sorts each run of consecutive error lines reported at one location ("[Error] file:line:col: ").
        /// Such a run comes from iterating a Java HashSet/HashMap (ValidationState.checkIDRefID: one
        /// error per missing IDREF target), whose order Java does not specify; it follows Java's string
        /// hash codes, not anything the port reproduces.
        /// </summary>
        private static List<string> SortSameLocationErrors(List<string> lines)
        {
            int i = 0;
            while (i < lines.Count)
            {
                string location = ErrorLocation(lines[i]);
                int j = i + 1;
                while (location != null && j < lines.Count && ErrorLocation(lines[j]) == location)
                {
                    j++;
                }
                if (j - i > 1)
                {
                    lines.Sort(i, j - i, StringComparer.Ordinal);
                }
                i = j;
            }
            return lines;
        }

        /// <summary>"[Type] systemId:line:col: " of an ErrorHandler line, else null.</summary>
        private static string ErrorLocation(string line)
        {
            if (!line.StartsWith("[", StringComparison.Ordinal))
            {
                return null;
            }
            int end = line.IndexOf(": ", StringComparison.Ordinal);
            return end < 0 ? null : line.Substring(0, end + 2);
        }

        /// <summary>An XInclude resource error's reason when it is the platform's file-not-found text.</summary>
        private static readonly Regex FileNotFoundReason = new Regex(@"(Reason: ).*(cannot find the|No such file|Could not find).*$");

        /// <summary>
        /// The oracle script's normalizations: no CR (LF lines), file:///ROOT/ (unless root is null),
        /// no locator hash code, an XInclude file-not-found reason as "Reason: &lt;file not found&gt;".
        /// </summary>
        private static List<string> Lines(string text, string root)
        {
            // StringBuilder.Replace is ordinal (string.Replace(.., StringComparison) is not on net48)
            StringBuilder sb = new StringBuilder(text).Replace("\r", "");
            if (root != null)
            {
                sb.Replace(root, "file:///ROOT/");
            }
            List<string> lines = sb
                .ToString()
                .Split('\n')
                .Select(l => l.StartsWith("setDocumentLocator(locator=", StringComparison.Ordinal) ? "setDocumentLocator(locator=*)" : l)
                .Select(l => FileNotFoundReason.Replace(l, "$1<file not found>"))
                .ToList();
            if (lines.Count > 0 && lines[lines.Count - 1].Length == 0)
            {
                lines.RemoveAt(lines.Count - 1);
            }
            return lines;
        }
    }
}
