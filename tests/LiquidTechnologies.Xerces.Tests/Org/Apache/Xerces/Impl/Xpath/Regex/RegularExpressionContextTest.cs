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
// (org/apache/xerces/impl/xpath/regex/RegularExpressionContextTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xpath.Regex;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Xpath.Regex
{
    [TestFixture]
    public class RegularExpressionContextTest
    {
        [Test]
        public void TestFailedSchemaStringMatchReleasesContext()
        {
            RegularExpression expression = new RegularExpression("a", "X");
            ClassicAssert.IsFalse(expression.Matches("b"));
            ClassicAssert.IsFalse(expression.context.inuse);
            ClassicAssert.IsTrue(expression.Matches("a"));
        }

        [Test]

        public void TestFailedSchemaCharArrayMatchReleasesContext()
        {
            RegularExpression expression = new RegularExpression("a", "X");
            ClassicAssert.IsFalse(expression.Matches(new char[] {'b'}));
            ClassicAssert.IsFalse(expression.context.inuse);
            ClassicAssert.IsTrue(expression.Matches(new char[] {'a'}));
        }

        [Test]

        public void TestFailedSchemaCharacterIteratorMatchReleasesContext()
        {
            RegularExpression expression = new RegularExpression("a", "X");
            ClassicAssert.IsFalse(expression.Matches(new StringCharacterIterator("b")));
            ClassicAssert.IsFalse(expression.context.inuse);
            ClassicAssert.IsTrue(expression.Matches(new StringCharacterIterator("a")));
        }
    }
}
