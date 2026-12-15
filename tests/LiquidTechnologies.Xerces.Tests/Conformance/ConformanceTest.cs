/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: Phase 11. Runs the W3C conformance suites as tools/oracle/ConformanceOracle.java
// does and compares each result with Xerces-J's (Oracle/Conformance/*.txt).

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Parsers;
using NUnit.Framework;
using JaxpSchema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

namespace LiquidTechnologies.Xerces.Tests.Conformance
{
    /// <summary>
    /// The W3C XML Conformance Test Suite (xmlts20130923) and XML Schema Test Suite (xsts-2007-06-20),
    /// run through the port and compared with Xerces-J's results test by test: parity with Xerces-J,
    /// including where Xerces-J does not conform. The suites are not in the repository: download
    /// them from www.w3.org, extract them to <c>xmlts/</c> and <c>xsts/</c> below one folder and set
    /// <c>XERCES_CONFORMANCE_DIR</c> to it. Explicit: about two minutes, and the suites are needed.
    /// Tests that exhaust Xerces-J's stack or heap (Java result <c>crash</c>) are not run: a .NET stack
    /// overflow ends the process. Differences are written to <c>conformance-*.diff.txt</c> in the test
    /// output folder.
    /// </summary>
    [TestFixture]
    [Explicit("Needs the W3C conformance suites: set XERCES_CONFORMANCE_DIR")]
    [Category("Conformance")]
    [NonParallelizable]
    public class ConformanceTest
    {
        internal const string CRASH = "crash";
        internal const string TS = "http://www.w3.org/XML/2004/xml-schema-test-suite/";
        internal const string XLINK = "http://www.w3.org/1999/xlink";

        private static string fRoot;

        private static string SuitesDirectory()
        {
            return SuitesDirectory("XERCES_CONFORMANCE_DIR", "the folder holding xmlts/ and xsts/");
        }

        /// <summary>The folder named by <paramref name="variable"/>, which also becomes the root
        /// that <see cref="Normalize"/> takes out of paths.</summary>
        internal static string SuitesDirectory(string variable, string what)
        {
            string dir = Environment.GetEnvironmentVariable(variable);
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                Assert.Ignore("Set " + variable + " to " + what + ".");
            }
            string root = Path.GetFullPath(dir).Replace('\\', '/');
            fRoot = root.EndsWith("/", StringComparison.Ordinal) ? root : root + "/";
            return root;
        }

        internal static string Uri(string path)
        {
            return "file:///" + Path.GetFullPath(path).Replace('\\', '/');
        }

        internal static string Normalize(string s)
        {
            if (s == null)
            {
                return "null";
            }
            string back = fRoot.Replace('/', '\\');
            var b = new StringBuilder(s);
            foreach (string form in new[] { "file:///" + fRoot, "file://" + fRoot, "file:/" + fRoot, fRoot, back })
            {
                b.Replace(form, "");
            }
            return b.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').ToString();
        }

        /// <summary>Java's String.hashCode.</summary>
        private static int JavaHash(string s)
        {
            int h = 0;
            foreach (char c in s)
            {
                h = unchecked((31 * h) + c);
            }
            return h;
        }

        internal class Collector : DefaultHandler
        {
            internal int ErrorCount;
            internal int FatalCount;
            private string fFirstError;
            private string fFirstFatal;

            private static string Describe(SAXParseException e)
            {
                return e.LineNumber + ":" + e.ColumnNumber + " " + Normalize(e.Message);
            }

            public override void Warning(SAXParseException e)
            {
            }

            public override void Error(SAXParseException e)
            {
                if (ErrorCount++ == 0)
                {
                    fFirstError = Describe(e);
                }
            }

            public override void FatalError(SAXParseException e)
            {
                if (FatalCount++ == 0)
                {
                    fFirstFatal = Describe(e);
                }
                throw e;
            }

            internal virtual string Result()
            {
                return "errors=" + ErrorCount + " fatal=" + FatalCount
                    + "\tE " + (fFirstError ?? "-") + "\tF " + (fFirstFatal ?? "-");
            }
        }

        private sealed class EventCollector : Collector
        {
            private readonly StringBuilder fEvents = new StringBuilder();
            private readonly StringBuilder fText = new StringBuilder();
            private int fCount;

            private void Flush()
            {
                if (fText.Length > 0)
                {
                    fEvents.Append('T').Append(fText).Append('\n');
                    fText.Length = 0;
                    fCount++;
                }
            }

            private void Event(string e)
            {
                Flush();
                fEvents.Append(e).Append('\n');
                fCount++;
            }

            public override void StartElement(string uri, string localName, string qName, Attributes atts)
            {
                var b = new StringBuilder("S").Append(uri).Append('|').Append(localName).Append('|').Append(qName);
                for (int i = 0; i < atts.Length; i++)
                {
                    b.Append(' ').Append(atts.GetURI(i)).Append('|').Append(atts.GetQName(i)).Append('=').Append(atts.GetValue(i));
                }
                Event(b.ToString());
            }

            public override void EndElement(string uri, string localName, string qName)
            {
                Event("E" + qName);
            }

            public override void Characters(char[] ch, int start, int length)
            {
                fText.Append(ch, start, length);
            }

            public override void IgnorableWhitespace(char[] ch, int start, int length)
            {
                Event("W" + new string(ch, start, length));
            }

            public override void ProcessingInstruction(string target, string data)
            {
                Event("P" + target + " " + data);
            }

            public override void StartPrefixMapping(string prefix, string uri)
            {
                Event("M" + prefix + "=" + uri);
            }

            internal override string Result()
            {
                Flush();
                return base.Result() + "\tevents=" + fCount + ":" + JavaHash(fEvents.ToString());
            }
        }

        /// <summary>The stack traces of .NET exceptions, written next to the diff report.</summary>
        private static readonly StringBuilder fTraces = new StringBuilder();

        internal static string Failure(Collector c, Exception e)
        {
            lock (fTraces)
            {
                fTraces.Append(e).Append("\n\n");
            }
            return c.Result() + "\texception " + e.GetType().Name + ": " + Normalize(e.Message);
        }

        // ---- running and comparing ----

        internal static Dictionary<string, string> LoadOracle(string name, int keyFields, out List<string> lines)
        {
            lines = new List<string>(File.ReadAllLines(Path.Combine("Oracle", "Conformance", name), Encoding.UTF8));
            var results = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string line in lines)
            {
                results[Key(line, keyFields)] = line;
            }
            return results;
        }

        private static string Key(string line, int keyFields)
        {
            int index = -1;
            for (int i = 0; i < keyFields; i++)
            {
                index = line.IndexOf('\t', index + 1);
            }
            return line.Substring(0, index);
        }

        /// <summary>Runs <paramref name="body"/> on a thread with a large stack (the suites have
        /// deeply nested content models), rethrowing its failure.</summary>
        internal static void OnLargeStack(Action body)
        {
            Exception failure = null;
            var thread = new System.Threading.Thread(() =>
            {
                try
                {
                    body();
                }
                catch (Exception e)
                {
                    failure = e;
                }
            }, 512 * 1024 * 1024);
            thread.Start();
            thread.Join();
            if (failure != null)
            {
                throw new AggregateException(failure);
            }
        }

        /// <summary>Compares the results line by line; <paramref name="equivalent"/>, if given, says
        /// whether two differing lines are still the same result.</summary>
        internal static void Compare(string name, List<string> expected, List<string> actual, Func<string, string, bool> equivalent = null)
        {
            var differences = new StringBuilder();
            int count = 0;
            int n = Math.Max(expected.Count, actual.Count);
            for (int i = 0; i < n; i++)
            {
                string e = i < expected.Count ? expected[i] : "<missing>";
                string a = i < actual.Count ? actual[i] : "<missing>";
                if (e != a && (equivalent == null || !equivalent(e, a)))
                {
                    count++;
                    differences.Append("java: ").Append(e).Append('\n').Append(".net: ").Append(a).Append("\n\n");
                }
            }
            string report = Path.Combine(TestContext.CurrentContext.WorkDirectory, "conformance-" + name + ".diff.txt");
            File.WriteAllText(report, differences.ToString(), Encoding.UTF8);
            lock (fTraces)
            {
                File.WriteAllText(Path.Combine(TestContext.CurrentContext.WorkDirectory, "conformance-" + name + ".exceptions.txt"), fTraces.ToString(), Encoding.UTF8);
                fTraces.Clear();
            }
            TestContext.Out.WriteLine(name + ": " + actual.Count + " results, " + count + " differ from Xerces-J (" + report + ")");
            Assert.That(count, Is.Zero, name + ": " + count + " results differ from Xerces-J; see " + report + "\n"
                + (differences.Length > 4000 ? differences.ToString(0, 4000) : differences.ToString()));
        }

        // ---- XML conformance suite ----

        [Test]
        public void XmlConformanceSuite()
        {
            string root = SuitesDirectory();
            Dictionary<string, string> oracle = LoadOracle("xmlconf.txt", 4, out List<string> expected);
            var actual = new List<string>();
            OnLargeStack(() =>
            {
                var dom = new DOMParser();
                dom.Parse(Uri(Path.Combine(root, "xmlts", "xmlconf", "xmlconf.xml")));
                NodeList tests = dom.Document.GetElementsByTagName("TEST");
                for (int i = 0; i < tests.Length; i++)
                {
                    var test = (Element)tests.Item(i);
                    string uri = new System.Uri(new System.Uri(test.BaseURI), test.GetAttribute("URI")).ToString();
                    bool namespaces = test.GetAttribute("NAMESPACE") != "no";
                    foreach (string mode in new[] { "nv", "val" })
                    {
                        string key = Normalize(uri) + "\t" + test.GetAttribute("ID") + "\t" + test.GetAttribute("TYPE") + "\t" + mode;
                        if (oracle.TryGetValue(key, out string java) && java.EndsWith("\t" + CRASH, StringComparison.Ordinal))
                        {
                            actual.Add(java);
                            continue;
                        }
                        Collector c = mode == "nv" ? new EventCollector() : new Collector();
                        string outcome;
                        try
                        {
                            var parser = new SAXParser();
                            parser.SetFeature("http://xml.org/sax/features/namespaces", namespaces);
                            parser.SetFeature("http://xml.org/sax/features/validation", mode == "val");
                            parser.ErrorHandler = c;
                            parser.ContentHandler = c;
                            parser.Parse(uri);
                            outcome = c.Result();
                        }
                        catch (SAXParseException)
                        {
                            outcome = c.Result();
                        }
                        catch (Exception e)
                        {
                            outcome = Failure(c, e);
                        }
                        actual.Add(key + "\t" + outcome);
                    }
                }
            });
            Compare("xmlconf", expected, actual);
        }

        // ---- XML Schema test suite ----

        internal static List<Element> Children(Element parent, string localName)
        {
            var list = new List<Element>();
            for (Node n = parent.FirstChild; n != null; n = n.NextSibling)
            {
                if (n.NodeType == NodeConstants.ELEMENT_NODE && n.NamespaceURI == TS && n.LocalName == localName)
                {
                    list.Add((Element)n);
                }
            }
            return list;
        }

        private static string Expected(Element test)
        {
            List<Element> e = Children(test, "expected");
            return e.Count == 0 ? "-" : e[0].GetAttribute("validity");
        }

        internal static Document Load(string path)
        {
            var parser = new DOMParser();
            parser.SetFeature("http://xml.org/sax/features/namespaces", true);
            parser.Parse(Uri(path));
            return parser.Document;
        }

        [Test]
        public void XmlSchemaTestSuite()
        {
            string root = SuitesDirectory();
            Dictionary<string, string> oracle = LoadOracle("xsts.txt", 5, out List<string> expected);
            var actual = new List<string>();
            OnLargeStack(() =>
            {
                string suite = Path.Combine(root, "xsts", "xmlschema2006-11-06", "suite.xml");
                foreach (Element reference in Children(Load(suite).DocumentElement, "testSetRef"))
                {
                    string setFile = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(suite), reference.GetAttributeNS(XLINK, "href")));
                    string setDir = Path.GetDirectoryName(setFile);
                    string setName = Normalize(Uri(setFile));
                    foreach (Element group in Children(Load(setFile).DocumentElement, "testGroup"))
                    {
                        string groupName = group.GetAttribute("name");
                        JaxpSchema schema = null;
                        foreach (Element schemaTest in Children(group, "schemaTest"))
                        {
                            string key = "S\t" + setName + "\t" + groupName + "\t" + schemaTest.GetAttribute("name") + "\t" + Expected(schemaTest);
                            if (oracle.TryGetValue(key, out string java) && java.EndsWith("\t" + CRASH, StringComparison.Ordinal))
                            {
                                actual.Add(java);
                                continue;
                            }
                            var sources = new List<Source>();
                            foreach (Element doc in Children(schemaTest, "schemaDocument"))
                            {
                                sources.Add(new StreamSource(Uri(Path.Combine(setDir, doc.GetAttributeNS(XLINK, "href")))));
                            }
                            var c = new Collector();
                            string outcome;
                            try
                            {
                                var factory = new XMLSchemaFactory();
                                factory.ErrorHandler = c;
                                schema = factory.NewSchema(sources.ToArray());
                                outcome = c.Result();
                            }
                            catch (SAXParseException)
                            {
                                outcome = c.Result();
                            }
                            catch (Exception e)
                            {
                                outcome = Failure(c, e);
                            }
                            actual.Add(key + "\t" + outcome);
                        }
                        foreach (Element instanceTest in Children(group, "instanceTest"))
                        {
                            string key = "I\t" + setName + "\t" + groupName + "\t" + instanceTest.GetAttribute("name") + "\t" + Expected(instanceTest);
                            if (oracle.TryGetValue(key, out string java) && java.EndsWith("\t" + CRASH, StringComparison.Ordinal))
                            {
                                actual.Add(java);
                                continue;
                            }
                            var c = new Collector();
                            string outcome;
                            try
                            {
                                JaxpSchema s = schema;
                                if (s == null)
                                {
                                    var factory = new XMLSchemaFactory();
                                    factory.ErrorHandler = c;
                                    s = factory.NewSchema();
                                }
                                Element doc = Children(instanceTest, "instanceDocument")[0];
                                Validator validator = s.NewValidator();
                                validator.ErrorHandler = c;
                                validator.Validate(new StreamSource(Uri(Path.Combine(setDir, doc.GetAttributeNS(XLINK, "href")))));
                                outcome = c.Result();
                            }
                            catch (SAXParseException)
                            {
                                outcome = c.Result();
                            }
                            catch (Exception e)
                            {
                                outcome = Failure(c, e);
                            }
                            actual.Add(key + "\t" + outcome);
                        }
                    }
                }
            });
            Compare("xsts", expected, actual);
        }
    }
}
