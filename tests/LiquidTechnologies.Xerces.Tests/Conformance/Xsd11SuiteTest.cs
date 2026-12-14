/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: XSD 1.1 Phase 5. Runs the W3C XML Schema 1.1 test suite as
// tools/oracle/ConformanceOracle.java (xsd11Suite) does and compares each result with Xerces-J's
// (Oracle/Conformance/xsd11.txt).

using System;
using System.Collections.Generic;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using NUnit.Framework;
using static LiquidTechnologies.Xerces.Tests.Conformance.ConformanceTest;
using JaxpSchema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

namespace LiquidTechnologies.Xerces.Tests.Conformance
{
    /// <summary>
    /// The W3C XML Schema 1.1 test suite, as kept in Xerces-J's <c>xml-schema-1.1-tests</c> branch
    /// (<c>w3c_xmlschema11-testsuite</c>), run through the port and compared with Xerces-J's results
    /// test by test: parity with Xerces-J, including where Xerces-J does not conform. The suite is
    /// not in the repository: set <c>XERCES_XSD11_SUITE_DIR</c> to the <c>w3c_xmlschema11-testsuite</c>
    /// folder of a xerces-dotnet-tests checkout. A test runs as XSD 1.1 (XMLSchema11Factory) when 1.1
    /// is among the versions that apply to it or it has an expected result for 1.1, otherwise as
    /// XSD 1.0. Tests that exhaust Xerces-J's stack (Java result <c>crash</c>) are not run.
    /// Differences are written to <c>conformance-xsd11.diff.txt</c> in the test output folder.
    /// </summary>
    [TestFixture]
    [Explicit("Needs the W3C XML Schema 1.1 suite: set XERCES_XSD11_SUITE_DIR")]
    [Category("Conformance")]
    [NonParallelizable]
    public class Xsd11SuiteTest
    {
        /// <summary>The suite files of <c>impl</c>, one per contributor.</summary>
        private static readonly string[] Suites = { "ibm", "ms", "oracle", "saxon", "sun", "wg" };

        private static SchemaFactory NewFactory(bool xsd11)
        {
            return xsd11 ? new XMLSchema11Factory() : (SchemaFactory)new XMLSchemaFactory();
        }

        /// <summary>The names in each folder, for <see cref="Canonical"/>.</summary>
        private static readonly Dictionary<string, string[]> fFolders = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// The full path with each existing part in its case on disk, as Java's
        /// <c>File.getCanonicalPath</c> gives it on Windows: the suite's hrefs do not always match the
        /// case of the files (<c>UnitsLength.testSet</c> is <c>unitsLength.testSet</c>), and the
        /// oracle holds the canonical form. Parts that do not exist are kept as written.
        /// </summary>
        private static string Canonical(string path)
        {
            string full = Path.GetFullPath(path);
            string root = Path.GetPathRoot(full);
            string current = root;
            bool exists = true;
            foreach (string part in full.Substring(root.Length).Split(new[] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries))
            {
                string name = part;
                if (exists)
                {
                    if (!fFolders.TryGetValue(current, out string[] names))
                    {
                        names = Directory.Exists(current) ? Directory.GetFileSystemEntries(current) : new string[0];
                        for (int i = 0; i < names.Length; i++)
                        {
                            names[i] = Path.GetFileName(names[i]);
                        }
                        fFolders[current] = names;
                    }
                    string match = Array.Find(names, n => string.Equals(n, part, StringComparison.OrdinalIgnoreCase));
                    if (match != null)
                    {
                        name = match;
                    }
                    else
                    {
                        exists = false;
                    }
                }
                current = Path.Combine(current, name);
            }
            return current;
        }

        private static string CanonicalUri(string path)
        {
            return Uri(Canonical(path));
        }

        /// <summary><see cref="Failure"/>, with a missing file reported in Java's words
        /// (<c>FileInputStream</c>: "&lt;path&gt; (The system cannot find the file specified)").</summary>
        private static string JavaFailure(Collector c, Exception e)
        {
            if (e is FileNotFoundException missing && missing.FileName != null)
            {
                Failure(c, e);
                return c.Result() + "\texception FileNotFoundException: " + Normalize(missing.FileName) + " (The system cannot find the file specified)";
            }
            return Failure(c, e);
        }

        /// <summary>
        /// The same result although the lines differ: Xerces-J fails with a NullPointerException
        /// where the port fails with a NullReferenceException at the same point (saxon cta9010err,
        /// wild078, wild079, wild081: <c>XS11Constraints.isTypeTablesEquivalent</c> reads the length
        /// of a null type table). Java's message names a local variable, which .NET cannot give.
        /// </summary>
        private static bool Equivalent(string java, string net)
        {
            const string Exception = "\texception ";
            int j = java.IndexOf(Exception, StringComparison.Ordinal);
            int n = net.IndexOf(Exception, StringComparison.Ordinal);
            return j >= 0 && j == n
                && string.CompareOrdinal(java, 0, net, 0, j) == 0
                && string.CompareOrdinal(java, j + Exception.Length, "NullPointerException:", 0, "NullPointerException:".Length) == 0
                && string.CompareOrdinal(net, n + Exception.Length, "NullReferenceException:", 0, "NullReferenceException:".Length) == 0;
        }

        private static bool HasToken(string list, string token)
        {
            foreach (string t in list.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (t == token)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The version list that applies to a test: its own, else its group's, else its
        /// test set's.</summary>
        private static string Versions(Element test, Element group, Element set)
        {
            foreach (Element e in new[] { test, group, set })
            {
                if (e.HasAttribute("version"))
                {
                    return e.GetAttribute("version");
                }
            }
            return "";
        }

        private static bool IsXsd11(Element test, Element group, Element set)
        {
            if (HasToken(Versions(test, group, set), "1.1"))
            {
                return true;
            }
            foreach (Element e in Children(test, "expected"))
            {
                if (HasToken(e.GetAttribute("version"), "1.1"))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The expected validity for the version run: the expected element for that
        /// version, else one without a version, else the first.</summary>
        private static string Expected11(Element test, bool xsd11)
        {
            List<Element> list = Children(test, "expected");
            if (list.Count == 0)
            {
                return "-";
            }
            string version = xsd11 ? "1.1" : "1.0";
            foreach (Element e in list)
            {
                if (HasToken(e.GetAttribute("version"), version))
                {
                    return e.GetAttribute("validity");
                }
            }
            foreach (Element e in list)
            {
                if (!e.HasAttribute("version"))
                {
                    return e.GetAttribute("validity");
                }
            }
            return list[0].GetAttribute("validity");
        }

        [Test]
        public void XmlSchema11TestSuite()
        {
            string root = SuitesDirectory("XERCES_XSD11_SUITE_DIR", "the w3c_xmlschema11-testsuite folder of a xerces-dotnet-tests checkout");
            Dictionary<string, string> oracle = LoadOracle("xsd11.txt", 6, out List<string> expected);
            var actual = new List<string>();
            OnLargeStack(() =>
            {
                string impl = Path.Combine(root, "impl");
                foreach (string contributor in Suites)
                {
                    string suite = Path.Combine(impl, "suite." + contributor + ".xml");
                    foreach (Element reference in Children(Load(suite).DocumentElement, "testSetRef"))
                    {
                        string setFile = Path.GetFullPath(Path.Combine(impl, reference.GetAttributeNS(XLINK, "href")));
                        string setDir = Path.GetDirectoryName(setFile);
                        Element set = Load(setFile).DocumentElement;
                        string setName = Normalize(CanonicalUri(setFile));
                        foreach (Element group in Children(set, "testGroup"))
                        {
                            string groupName = group.GetAttribute("name");
                            JaxpSchema schema = null;
                            foreach (Element schemaTest in Children(group, "schemaTest"))
                            {
                                bool xsd11 = IsXsd11(schemaTest, group, set);
                                string key = "S\t" + setName + "\t" + groupName + "\t" + schemaTest.GetAttribute("name")
                                    + "\t" + (xsd11 ? "1.1" : "1.0") + "\t" + Expected11(schemaTest, xsd11);
                                schema = null;
                                if (oracle.TryGetValue(key, out string java) && java.EndsWith("\t" + CRASH, StringComparison.Ordinal))
                                {
                                    actual.Add(java);
                                    continue;
                                }
                                var sources = new List<Source>();
                                foreach (Element doc in Children(schemaTest, "schemaDocument"))
                                {
                                    sources.Add(new StreamSource(CanonicalUri(Path.Combine(setDir, doc.GetAttributeNS(XLINK, "href")))));
                                }
                                var c = new Collector();
                                string outcome;
                                try
                                {
                                    SchemaFactory factory = NewFactory(xsd11);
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
                                    outcome = JavaFailure(c, e);
                                }
                                actual.Add(key + "\t" + outcome);
                            }
                            foreach (Element instanceTest in Children(group, "instanceTest"))
                            {
                                bool xsd11 = IsXsd11(instanceTest, group, set);
                                string key = "I\t" + setName + "\t" + groupName + "\t" + instanceTest.GetAttribute("name")
                                    + "\t" + (xsd11 ? "1.1" : "1.0") + "\t" + Expected11(instanceTest, xsd11);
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
                                        SchemaFactory factory = NewFactory(xsd11);
                                        factory.ErrorHandler = c;
                                        s = factory.NewSchema();
                                    }
                                    Element doc = Children(instanceTest, "instanceDocument")[0];
                                    Validator validator = s.NewValidator();
                                    validator.ErrorHandler = c;
                                    validator.Validate(new StreamSource(CanonicalUri(Path.Combine(setDir, doc.GetAttributeNS(XLINK, "href")))));
                                    outcome = c.Result();
                                }
                                catch (SAXParseException)
                                {
                                    outcome = c.Result();
                                }
                                catch (Exception e)
                                {
                                    outcome = JavaFailure(c, e);
                                }
                                actual.Add(key + "\t" + outcome);
                            }
                        }
                    }
                }
            });
            Compare("xsd11", expected, actual, Equivalent);
        }
    }
}
