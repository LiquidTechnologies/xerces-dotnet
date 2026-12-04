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
// (xinclude/Test.java, commit d1046958).

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using Writer = LiquidTechnologies.Samples.Xni.Writer;

namespace LiquidTechnologies.Xerces.Tests.Xinclude
{
    /// <summary>
    /// Tests for XInclude implementation.
    /// Use -f option to see the error message log
    /// </summary>
    [TestFixture]
    public class Test : XMLErrorHandler
    {
        protected internal static readonly string NAMESPACES_FEATURE_ID = "http://xml.org/sax/features/namespaces";

        protected internal static readonly string VALIDATION_FEATURE_ID = "http://xml.org/sax/features/validation";

        protected internal static readonly string SCHEMA_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/schema";

        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        protected internal static readonly string ERROR_HANDLER = "http://apache.org/xml/properties/internal/error-handler";

        // this array contains whether the test number NN (contained in file testNN.xml)
        // is meant to be a pass or fail test
        // true means the test should pass
        private const int NUM_TESTS = 41;

        private static readonly bool[] TEST_RESULTS = new bool[] {
            true, true, true, true, true, true, false, true, false, true,
            false, false, false, false, true, true, true, false, true, true,
            true, false, true, false, false, false, true, true, false, true,
            true, false, true, true, true, true, true, true, false, false,
            true,
        };

        private Writer fWriter;

        private TextWriter fOutputWriter;

        [SetUp]
        public void SetUp()
        {
            XMLParserConfiguration parserConfig = new XIncludeParserConfiguration();
            parserConfig.SetFeature(NAMESPACES_FEATURE_ID, true);
            parserConfig.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, true);
            parserConfig.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
            fWriter = new Writer(parserConfig);
            // this has to be done AFTER fWriter is created
            parserConfig.SetProperty(ERROR_HANDLER, this);
        }

        /// <summary>
        /// PORT: Java's suite() adds one test per file, named test01 ... test41, each running
        /// runTest(testnum); here they are the cases of one parameterised test with those names.
        /// </summary>
        public static IEnumerable<TestCaseData> Suite()
        {
            for (int i = 1; i <= NUM_TESTS; i++) {
                string num = i < 10 ? "0" + i : JavaString.ValueOf(i);
                yield return new TestCaseData(i).SetName("Test" + num);
            }
        }

        [TestCaseSource(nameof(Suite))]
        public void RunTest(int testnum)
        {
            string testname = "tests/xinclude/tests/test";
            string expectedOutputFilename = "tests/xinclude/output/test";
            if (testnum < 10) {
                testname += "0" + testnum;
                expectedOutputFilename += "0" + testnum;
            }
            else {
                testname += testnum;
                expectedOutputFilename += testnum;
            }
            testname += ".xml";
            if (TEST_RESULTS[testnum - 1]) {
                expectedOutputFilename += ".xml";
            }
            else {
                expectedOutputFilename += ".txt";
            }

            bool passed = true;
            StringWriter myWriter = new StringWriter();
            StringBuilder buffer = myWriter.GetStringBuilder();
            try {
                fOutputWriter = myWriter; // PORT: Java wraps the StringWriter in a PrintWriter
                fWriter.SetOutput(myWriter);
                fWriter.Parse(new XMLInputSource(null, testname, null));
            }
            catch (XNIException) {
                passed = false;
            }
            catch (IOException e) {
                Assert.Fail("Unexpected IO problem: " + e.Message);
            }

            string results = StripUserDir(buffer);
            ProcessTestResults(passed, TEST_RESULTS[testnum - 1], testnum, expectedOutputFilename, results);
        }

        private void ProcessTestResults(bool passed, bool expectedPass, int testnum, string expectedOutputFile, string results)
        {
            string name = "test" + (testnum < 10 ? "0" : "") + testnum; // PORT: Java getName()
            try {
                ClassicAssert.AreEqual(expectedPass, passed, "Test " + name + ": pass/fail mismatch");
                // PORT: Java FileReader reads the platform charset; the expected outputs are UTF-8
                using (TextReader expected = new StreamReader(expectedOutputFile, new UTF8Encoding(false)))
                {
                    ClassicAssert.IsTrue(CompareOutput(expected, new StringReader(results)),
                        "Test " + name + ": output mismatch");
                }
            }
            catch (IOException e) {
                Assert.Fail("Unexpected IO problem attempting to verify results: " + e.Message);
            }
        }

        public virtual void Error(string domain, string key, XMLParseException exception)
        {
            PrintError("Error", exception);
        }

        public virtual void FatalError(string domain, string key, XMLParseException exception)
        {
            PrintError("Fatal Error", exception);
        }

        public virtual void Warning(string domain, string key, XMLParseException exception)
        {
            PrintError("Warning", exception);
        }

        protected internal virtual void PrintError(string type, XMLParseException ex)
        {
            fOutputWriter.Write("[");
            fOutputWriter.Write(type);
            fOutputWriter.Write("] ");
            string systemId = ex.ExpandedSystemId;
            if (systemId != null) {
                int index = systemId.LastIndexOf('/');
                if (index != -1)
                    systemId = systemId.Substring(index + 1);
                fOutputWriter.Write(systemId);
            }
            fOutputWriter.Write(':');
            fOutputWriter.Write(ex.LineNumber);
            fOutputWriter.Write(':');
            fOutputWriter.Write(ex.ColumnNumber);
            fOutputWriter.WriteLine();
            fOutputWriter.Flush();
        }

        /// <summary>
        /// Compares the two inputs line by line. PORT: Java loops while both LineNumberReaders are
        /// ready(), then checks for a remaining line; reading until both end is the same comparison.
        /// </summary>
        protected internal virtual bool CompareOutput(TextReader expected, TextReader actual)
        {
            string expectedLine;
            string actualLine;
            do {
                expectedLine = expected.ReadLine();
                actualLine = actual.ReadLine();
                if (!string.Equals(expectedLine, actualLine, StringComparison.Ordinal)) {
                    return false;
                }
            } while (expectedLine != null);

            expected.Close();
            actual.Close();
            return true;
        }

        private string StripUserDir(StringBuilder buf)
        {
            string userDir = JavaSystem.GetProperty("user.dir");
            string userURI = "file://";
            if (userDir[0] != '/') {
                userURI += "/";
            }
            userURI += userDir.Replace('\\', '/');
            string str = GetPathWithoutEscapes(buf.ToString());

            int start = 0, end = 0;
            // strip ones in URI form
            while ((start = str.JavaIndexOf(userURI, start)) != -1) {
                end = start + userURI.Length;
                // we add one, to get rid of the '/' after the user directory path
                str = str.Substring(0, start) + str.Substring(end + 1);
            }

            while ((start = str.JavaIndexOf(userDir, start)) != -1) {
                end = start + userDir.Length;
                // we add one, to get rid of the '/' after the user directory path
                str = str.Substring(0, start) + str.Substring(end + 1);
            }
            return str;
        }

        private static string GetPathWithoutEscapes(string origPath)
        {
            if (origPath != null && origPath.Length != 0 && origPath.IndexOf("%", StringComparison.Ordinal) != -1) {
                StringTokenizer tokenizer = new StringTokenizer(origPath, "%");
                StringBuilder result = new StringBuilder(origPath.Length);
                int size = tokenizer.CountTokens();
                result.Append(tokenizer.NextToken());
                for(int i = 1; i < size; ++i) {
                    string token = tokenizer.NextToken();
                    result.Append((char)JavaInteger.ParseInt(token.Substring(0, 2), 16));
                    result.Append(token.Substring(2));
                }
                return result.ToString();
            }
            return origPath;
        }
    }
}
