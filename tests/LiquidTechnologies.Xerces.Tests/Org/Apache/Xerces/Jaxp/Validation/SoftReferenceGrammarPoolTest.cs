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
// (org/apache/xerces/jaxp/validation/SoftReferenceGrammarPoolTest.java, commit d1046958).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Jaxp.Validation;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Jaxp.Validation
{
    /// <summary>Tests cleanup of queued grammar references.</summary>
    [TestFixture]
    public class SoftReferenceGrammarPoolTest
    {
        private sealed class TestGrammar : Grammar
        {
            private readonly XMLGrammarDescription fDescription;

            internal TestGrammar(XMLGrammarDescription description)
            {
                fDescription = description;
            }

            public XMLGrammarDescription GrammarDescription
            {
                get
                {
                    return fDescription;
                }
            }
        }

        private static XSDDescription CreateDescription()
        {
            XSDDescription description = new XSDDescription();
            description.TargetNamespace = "urn:test";
            return description;
        }

        private static SoftReferenceGrammarPool.Entry FirstEntry(SoftReferenceGrammarPool pool)
        {
            for (int i = 0; i < pool.fGrammars.Length; i++) {
                if (pool.fGrammars[i] != null) {
                    return pool.fGrammars[i];
                }
            }
            Assert.Fail("No grammar pool entry found.");
            return null;
        }

        [Test]

        public void TestClearWithQueuedReference()
        {
            SoftReferenceGrammarPool pool = new SoftReferenceGrammarPool();
            XSDDescription description = CreateDescription();
            Grammar grammar = new TestGrammar(description);
            pool.PutGrammar(grammar);

            SoftReferenceGrammarPool.Entry entry = FirstEntry(pool);
            ClassicAssert.IsTrue(entry.grammar.Enqueue());

            pool.Clear();
            ClassicAssert.IsNull(pool.GetGrammar(description));
            ClassicAssert.AreEqual(0, pool.fGrammarCount);
        }

        [Test]

        public void TestReplaceQueuedReference()
        {
            SoftReferenceGrammarPool pool = new SoftReferenceGrammarPool();
            XSDDescription description = CreateDescription();
            Grammar first = new TestGrammar(description);
            Grammar second = new TestGrammar(description);
            pool.PutGrammar(first);

            SoftReferenceGrammarPool.Entry entry = FirstEntry(pool);
            ClassicAssert.IsTrue(entry.grammar.Enqueue());

            pool.PutGrammar(second);
            ClassicAssert.AreSame(second, pool.GetGrammar(description));
            ClassicAssert.AreEqual(1, pool.fGrammarCount);
        }
    }
}
