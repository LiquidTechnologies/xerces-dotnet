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
// (xinclude/XIncludeCycleTest.java, commit 12a1d295).

using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using Writer = LiquidTechnologies.Samples.Xni.Writer;

namespace LiquidTechnologies.Xerces.Tests.Xinclude
{
    /// <summary>
    /// Tests that mutually recursive XIncludes are detected and reported as fatal
    /// errors instead of causing unbounded recursion.
    /// </summary>
    [TestFixture]
    public class XIncludeCycleTest : XMLErrorHandler
    {
        private const string DOCUMENT = "tests/xinclude/tests/xinclude-cycle-a.xml";

        private static readonly string XINCLUDE_FEATURE = "http://apache.org/xml/features/xinclude";

        private static readonly string ERROR_HANDLER = "http://apache.org/xml/properties/internal/error-handler";

        private bool fRecursiveIncludeReported;

        [Test]
        public void TestRecursiveIncludeWithoutXPointerIsReported()
        {
            fRecursiveIncludeReported = false;

            XIncludeAwareParserConfiguration configuration =
                new XIncludeAwareParserConfiguration();
            configuration.SetFeature(XINCLUDE_FEATURE, true);
            StringWriter output = new StringWriter();
            Writer writer = new Writer(configuration);
            writer.SetOutput(output);
            configuration.SetProperty(ERROR_HANDLER, this);

            try {
                writer.Parse(new XMLInputSource(null, DOCUMENT, null));
                Assert.Fail("Expected the recursive include to be reported");
            } catch (XNIException) {
                // The recursive include is a fatal error.
            }

            ClassicAssert.IsTrue(fRecursiveIncludeReported, "Recursive include was not reported");
        }

        public virtual void Warning(string domain, string key, XMLParseException exception)
        {
        }

        public virtual void Error(string domain, string key, XMLParseException exception)
        {
        }

        public virtual void FatalError(string domain, string key, XMLParseException exception)
        {
            if ("RecursiveInclude".Equals(key, StringComparison.Ordinal)
                    || (exception.Message != null
                        && exception.Message.IndexOf("Recursive include", StringComparison.Ordinal) >= 0)) {
                fRecursiveIncludeReported = true;
            }
        }
    }
}
