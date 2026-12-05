// PORT-HANDWRITTEN
// Stand-ins for the Eclipse Platform and the OSGi Bundle, so the converted xercesj/xpath20 tests run
// outside Eclipse; the same as the Java ones the oracle runs with (tools/oracle/xpath2/org/...).

using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace LiquidTechnologies.XPath2.Tests.Osgi
{
    /// <summary>
    /// Eclipse <c>Platform</c>: <see cref="GetBundle"/> returns the test data folder the Java oracle maps
    /// the bundle to (<c>org.w3c.xqts.testsuite</c> → <c>TestFiles/XQTS</c>,
    /// <c>org.eclipse.wst.xml.xpath2.processor.tests</c> → <c>TestFiles/ProcessorTests</c>), copied to
    /// the test output folder; <c>null</c> for any other bundle.
    /// </summary>
    public static class Platform
    {
        private static readonly Dictionary<string, string> Bundles = new Dictionary<string, string>
        {
            { "org.w3c.xqts.testsuite", "XQTS" },
            { "org.eclipse.wst.xml.xpath2.processor.tests", "ProcessorTests" },
        };

        public static Bundle GetBundle(string name)
        {
            return Bundles.TryGetValue(name, out string dir) ? new Bundle(Path.Combine(DataDirectory, dir)) : null;
        }

        /// <summary>The folder holding the copied test data (the test output folder).</summary>
        public static string DataDirectory => TestContext.CurrentContext.TestDirectory;

        /// <summary>
        /// Java <c>Class.getResourceAsStream(name)</c> for the tests' class path, which in the oracle is
        /// <c>TestFiles/ProcessorTests</c> (holding <c>org/eclipse/wst/xml/xpath2/processor/test/xml/note.xml</c>);
        /// <c>null</c> when there is no such resource.
        /// </summary>
        public static Stream GetResourceAsStream(string name)
        {
            string path = Path.Combine(DataDirectory, "ProcessorTests", name.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(path) ? File.OpenRead(path) : null;
        }
    }

    /// <summary>OSGi <c>Bundle</c>: only <see cref="GetEntry"/> is used by the tests.</summary>
    public class Bundle
    {
        private readonly string root;

        public Bundle(string root)
        {
            this.root = root;
        }

        /// <summary>The file URL of a bundle path, or <c>null</c> when there is no such entry (as in OSGi).</summary>
        public virtual Uri GetEntry(string path)
        {
            string f = Path.Combine(root, (path.StartsWith("/", StringComparison.Ordinal) ? path.Substring(1) : path).Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(f) && !Directory.Exists(f))
            {
                return null;
            }
            return new Uri(f);
        }
    }
}
