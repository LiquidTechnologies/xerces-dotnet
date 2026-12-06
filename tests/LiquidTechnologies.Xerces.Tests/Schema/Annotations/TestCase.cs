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
// (schema/annotations/TestCase.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Schema.Annotations
{
    /// <summary>
    /// Base of the annotation tests (Java: extends junit.framework.TestCase).
    /// </summary>
    public abstract class TestCase
    {
        /// <summary>
        /// PORT: Java finds the file on the class path (the tests folder) in the folder of the test
        /// class's package (schema.annotations, schema.override); here it is under tests/schema/annotations
        /// or tests/schema/override in the test output, by the namespace of the test class.
        /// </summary>
        protected internal virtual string GetResourceURL(string path)
        {
            // build the location URL of the document
            string packageDir = GetType().Namespace.Substring("LiquidTechnologies.Xerces.Tests.".Length).ToLowerInvariant()
                .Replace('.', Path.DirectorySeparatorChar);
            string documentPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "tests", packageDir, path);
            if (!File.Exists(documentPath)) {
                string message = "Couldn't find xml file for test: " + documentPath;
                Assert.Fail(message);
            }
            return new Uri(documentPath).AbsoluteUri;
        }

        protected internal virtual string Trim(string toTrim)
        {
            string replaced = toTrim.Replace('\t', ' ');
            replaced =  replaced.Replace('\n', ' ');
            replaced =  replaced.JavaTrim();

            int i = 0, j = 0;
            char[] src = replaced.ToCharArray();
            char[] dest = new char[src.Length];

            while (i < src.Length) {
                if (src [i] != ' ' ) {
                    dest[j] = src [i];
                    j++;
                }
                i++;
            }
            return new string(dest,0,j-1);
        }
    }
}
