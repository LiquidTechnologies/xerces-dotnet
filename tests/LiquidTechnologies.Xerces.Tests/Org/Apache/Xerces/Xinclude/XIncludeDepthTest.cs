/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *      http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/xinclude/XIncludeDepthTest.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xinclude;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Xinclude
{
    /// <summary>Tests that deeply nested XInclude processing does not exhaust the stack.</summary>
    [TestFixture]
    public class XIncludeDepthTest
    {
        private const int DEPTH = 5000;

        private const int SEARCH_DEPTH = 100000;

        private static readonly string ERROR_HANDLER = "http://apache.org/xml/properties/internal/error-handler";

        [Test]
        public void TestRecursiveIncludeSearchWalksDeepParentChain()
        {
            XIncludeHandler handler = new XIncludeHandler();
            for (int i = 0; i < SEARCH_DEPTH; i++) {
                XIncludeHandler child = new XIncludeHandler();
                child.SetParent(handler);
                handler = child;
            }
            ClassicAssert.IsFalse(handler.SearchForRecursiveIncludes(
                    "http://example.com/not-included.xml"));
        }

        [Test]
        public void TestRecursiveIncludeSearchHandlesNullSystemId()
        {
            XIncludeHandler handler = new XIncludeHandler();
            handler.fCurrentBaseURI.ExpandedSystemId = "http://example.com/current.xml";
            ClassicAssert.IsFalse(handler.SearchForRecursiveIncludes(null));
        }

        [Test]
        public void TestIncludeChainBelowMaximumDepthIsExpanded()
        {
            DirectoryInfo directory = CreateTempDirectory("xinclude-depth");
            try {
                Parse(CreateIncludeChain(directory, 50));
            }
            finally {
                Delete(directory);
            }
        }

        [Test]
        public void TestDeepIncludeChainDoesNotOverflowStack()
        {
            DirectoryInfo directory = CreateTempDirectory("xinclude-depth");
            try {
                FileInfo root = CreateIncludeChain(directory, DEPTH);
                try {
                    Parse(root);
                    Assert.Fail("Expected an include depth error");
                }
                catch (XNIException expected) {
                    // PORT: Java checks the cause is not a StackOverflowError; a .NET stack overflow
                    // ends the process, so reaching this point already shows there was none.
                    ClassicAssert.IsFalse(expected.InnerException is InsufficientExecutionStackException);
                }
            }
            finally {
                Delete(directory);
            }
        }

        /// <summary>PORT: Java Files.createTempDirectory(prefix).</summary>
        private static DirectoryInfo CreateTempDirectory(string prefix)
        {
            return Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), prefix + Guid.NewGuid().ToString("N")));
        }

        private static void Parse(FileInfo root)
        {
            XMLParserConfiguration configuration =
                    new XIncludeParserConfiguration();
            configuration.SetFeature(
                    "http://xml.org/sax/features/namespaces", true);
            configuration.SetProperty(ERROR_HANDLER, new IgnoringErrorHandler());
            configuration.Parse(new XMLInputSource(
                    null, new Uri(root.FullName).AbsoluteUri, null));
        }

        /// <summary>PORT: Java anonymous XMLErrorHandler that ignores every report.</summary>
        private sealed class IgnoringErrorHandler : XMLErrorHandler
        {
            public void Warning(string domain, string key, XMLParseException exception)
            {
            }

            public void Error(string domain, string key, XMLParseException exception)
            {
            }

            public void FatalError(string domain, string key, XMLParseException exception)
            {
            }
        }

        private static FileInfo CreateIncludeChain(DirectoryInfo directory, int depth)
        {
            string xincludeNamespace = "http://www.w3.org/2001/XInclude";
            FileInfo root = null;
            for (int i = 0; i < depth; i++) {
                FileInfo file = new FileInfo(Path.Combine(directory.FullName, i + ".xml"));
                if (i == 0) {
                    root = file;
                }
                using (TextWriter writer = new StreamWriter(file.FullName, false, new UTF8Encoding(false))) {
                    writer.Write("<doc xmlns:xi='" + xincludeNamespace + "'>");
                    if (i + 1 < depth) {
                        writer.Write("<xi:include href='" + (i + 1) + ".xml'/>");
                    }
                    else {
                        writer.Write("<leaf/>");
                    }
                    writer.Write("</doc>");
                }
            }
            return root;
        }

        /// <summary>PORT: Java deletes the files (also marked deleteOnExit) and the directory.</summary>
        private static void Delete(DirectoryInfo directory)
        {
            directory.Delete(true);
        }
    }
}
