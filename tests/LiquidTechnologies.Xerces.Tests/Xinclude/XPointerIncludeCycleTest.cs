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
// (xinclude/XPointerIncludeCycleTest.java, commit 12a1d295).

using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni.Parser;
using Writer = LiquidTechnologies.Samples.Xni.Writer;

namespace LiquidTechnologies.Xerces.Tests.Xinclude
{
    /// <summary>
    /// Tests that an XPointer which selects a fragment that does not contain an
    /// include pointing back to the including document does not recurse forever.
    /// </summary>
    [TestFixture]
    public class XPointerIncludeCycleTest
    {
        private const string DOCUMENT = "tests/xinclude/tests/xpointer-cycle-a.xml";

        private static readonly string XINCLUDE_FEATURE = "http://apache.org/xml/features/xinclude";

        [Test]
        public void TestIncludeCycleOutsideSelectedFragment()
        {
            string output = Parse();

            ClassicAssert.AreEqual(1, CountOccurrences(output, "a chapter"));
            ClassicAssert.AreEqual(1, CountOccurrences(output, "b chapter"));
            // Includes inside the selected fragment must still be expanded.
            ClassicAssert.AreEqual(1, CountOccurrences(output, "nested content"));
        }

        private static string Parse()
        {
            XIncludeAwareParserConfiguration configuration =
                new XIncludeAwareParserConfiguration();
            configuration.SetFeature(XINCLUDE_FEATURE, true);
            StringWriter output = new StringWriter();
            Writer writer = new Writer(configuration);
            writer.SetOutput(output);
            writer.Parse(new XMLInputSource(null, DOCUMENT, null));
            return output.ToString();
        }

        private static int CountOccurrences(string text, string substring)
        {
            int count = 0;
            int index = 0;
            while ((index = text.JavaIndexOf(substring, index)) != -1) {
                count++;
                index += substring.Length;
            }
            return count;
        }
    }
}
