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
// (xinclude/MalformedXPointerTest.java, commit d1046958).

using System;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using Writer = LiquidTechnologies.Samples.Xni.Writer;

namespace LiquidTechnologies.Xerces.Tests.Xinclude
{
    /// <summary>Tests malformed XPointer expressions.</summary>
    [TestFixture]
    public class MalformedXPointerTest
    {
        // Timeout in milliseconds.
        private const int PARSE_TIMEOUT = 10000;

        [Test]
        public void TestInvalidControlCharacterInElementSchemeDoesNotHang()
        {
            AssertMalformedXPointerRejected("tests/xinclude/tests/test45.xml");
        }

        [Test]
        public void TestUnbalancedOpenParenthesisDoesNotHang()
        {
            AssertMalformedXPointerRejected("tests/xinclude/tests/test42.xml");
        }

        [Test]
        public void TestExtraWrappingParenthesesAreRejected()
        {
            AssertMalformedXPointerRejected("tests/xinclude/tests/test43.xml");
        }

        [Test]
        public void TestInvalidControlCharacterDoesNotHang()
        {
            AssertMalformedXPointerRejected("tests/xinclude/tests/test44.xml");
        }

        /// <summary>
        /// PORT: Java runs the parse as a FutureTask on a daemon thread and waits with a timeout;
        /// here it is a thread-pool Task (background threads, like daemon threads).
        /// </summary>
        private static void AssertMalformedXPointerRejected(string testFile)
        {
            Task parseTask = Task.Run(() => {
                XMLParserConfiguration parserConfig = new XIncludeParserConfiguration();
                Writer writer = new Writer(parserConfig);
                writer.SetOutput(new StringWriter());
                writer.Parse(new XMLInputSource(null, testFile, null));
            });

            try {
                if (!parseTask.Wait(PARSE_TIMEOUT)) {
                    Assert.Fail("Parsing the malformed XPointer did not terminate within "
                            + PARSE_TIMEOUT + " ms");
                }
                Assert.Fail("Malformed XPointer was accepted: " + testFile);
            } catch (AggregateException e) {
                Exception cause = e.InnerException;
                if (!(cause is XNIException)) {
                    throw new AssertionException("Unexpected exception: " + cause, cause);
                }
            }
        }
    }
}
