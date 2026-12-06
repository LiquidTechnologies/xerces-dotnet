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
// (org/apache/xerces/impl/xpath/regex/RegexParserDepthTest.java, commit 12a1d295).

using System;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Impl.Xpath.Regex;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Xpath.Regex
{
    /// <summary>Tests that deeply nested regular expressions do not exhaust the stack.</summary>
    [TestFixture]
    public class RegexParserDepthTest
    {
        private const int DEPTH = 5000;

        [Test]

        public void TestDeeplyNestedParenthesesDoNotOverflowStack()
        {
            string pattern = CreatePattern(DEPTH);
            Match match = new Match();
            ClassicAssert.IsTrue(new RegularExpression(pattern).Matches("a", match), "Default regex mode should match the nested literal");
            ClassicAssert.AreEqual("a", match.GetCapturedText(1));
            ClassicAssert.AreEqual("a", match.GetCapturedText(DEPTH));
            ClassicAssert.IsTrue(new RegularExpression(pattern, "X").Matches("a"), "XML Schema regex mode should match the nested literal");
        }

        private string CreatePattern(int depth)
        {
            StringBuilder pattern = new StringBuilder(depth * 2 + 1);
            for (int i = 0; i < depth; i++) {
                pattern.Append('(');
            }
            pattern.Append('a');
            for (int i = 0; i < depth; i++) {
                pattern.Append(')');
            }
            return pattern.ToString();
        }
    }
}
