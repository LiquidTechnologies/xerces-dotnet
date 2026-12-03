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
// (dom/util/Assertion.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests.Dom.Util
{
    public class Assertion
    {
        public static bool Verify(bool result)
        {
            return Verify(result, null);
        }

        public static bool Verify(bool result, string error)
        {
            if (!result) {
                Console.Error.Write("Assertion failed: ");
                if (error != null) {
                Console.Error.Write(error);
                }
                Console.Error.WriteLine();
                Console.Error.WriteLine(GetSourceLocation());
            }
            return result;
        }

        public static bool Equals(string s1, string s2)
        {
                bool result = ((s1 != null && s1.Equals(s2, StringComparison.Ordinal))
                      || (s1 == null && s2 == null));
            if (!result) {
                Verify(result);
                Console.Error.WriteLine("  was: equals(" + s1 + ", \"" + s2 + "\")");
            }
            return result;
        }

        public static string GetSourceLocation()
        {
            Exception ex = new Exception("assertion failed");
            StringWriter writer = new StringWriter();
            TextWriter printer = JavaWriters.PrintWriter(writer);
            ex.PrintStackTrace(printer);
            string buf = writer.ToString();
            // skip the first line as well as every line related to this class
            int index = buf.LastIndexOf("dom.util.Assertion.", StringComparison.Ordinal);
            index = buf.JavaIndexOf('\n', index);
            return buf.Substring(index + 1);
        }
    }
}
