using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LiquidTechnologies.Samples.Sax;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Oracle
{
    /// <summary>
    /// Runs the ported <c>sax.DocumentTracer</c> sample over the files in <c>Oracle/SaxTracer/files.txt</c>
    /// and compares its output, line by line, with the Xerces-J sample's output written by
    /// <c>tools/oracle/sax-oracle.sh</c> (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    [NonParallelizable] // redirects Console.Out and changes the current directory
    public class SaxTracerOracleTest
    {
        private const string ConfigurationProperty = "org.apache.xerces.xni.parser.XMLParserConfiguration";

        private static string OracleDir
        {
            get { return Path.Combine(TestContext.CurrentContext.TestDirectory, "Oracle", "SaxTracer"); }
        }

        /// <summary>The traced files, relative to the Xerces-J root (and to the test output directory).</summary>
        public static IEnumerable<string> Files()
        {
            string dir = Path.Combine(Path.GetDirectoryName(typeof(SaxTracerOracleTest).Assembly.Location), "Oracle", "SaxTracer");
            return File.ReadAllLines(Path.Combine(dir, "files.txt")).Where(l => l.Trim().Length > 0);
        }

        [TestCaseSource(nameof(Files))]
        public void DocumentTracerMatchesJava(string file)
        {
            string[] expected = File.ReadAllLines(Path.Combine(OracleDir, file.Replace('/', '_') + ".txt"), Encoding.UTF8);
            string configuration = File.ReadAllText(Path.Combine(OracleDir, "configuration.txt")).Trim();

            string testDir = TestContext.CurrentContext.TestDirectory;
            string root = "file:///" + testDir.Replace('\\', '/').TrimStart('/') + "/";
            TextWriter savedOut = Console.Out;
            string savedDir = Environment.CurrentDirectory;
            string savedConfiguration = JavaSystem.GetProperty(ConfigurationProperty);
            var output = new StringWriter();
            try
            {
                Console.SetOut(output);
                Environment.CurrentDirectory = testDir;
                JavaSystem.SetProperty(ConfigurationProperty, configuration);
                DocumentTracer.Main(new[] { file });
            }
            finally
            {
                Console.SetOut(savedOut);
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

            // StringBuilder.Replace is ordinal (string.Replace(.., StringComparison) is not on net48)
            string[] actual = new StringBuilder(output.ToString())
                .Replace("\r\n", "\n")
                .Replace(root, "file:///ROOT/")
                .ToString()
                .Split('\n')
                .Select(l => l.StartsWith("setDocumentLocator(locator=", StringComparison.Ordinal) ? "setDocumentLocator(locator=*)" : l)
                .ToArray();
            if (actual.Length > 0 && actual[actual.Length - 1].Length == 0)
            {
                actual = actual.Take(actual.Length - 1).ToArray();
            }

            var diffs = new List<string>();
            for (int i = 0; i < Math.Max(expected.Length, actual.Length); i++)
            {
                string e = i < expected.Length ? expected[i] : "<missing>";
                string a = i < actual.Length ? actual[i] : "<missing>";
                if (e != a)
                {
                    diffs.Add("line " + (i + 1) + "\n  java: " + e + "\n  .net: " + a);
                }
            }
            Assert.That(diffs, Is.Empty, string.Join("\n", diffs.Take(20)));
        }
    }
}
