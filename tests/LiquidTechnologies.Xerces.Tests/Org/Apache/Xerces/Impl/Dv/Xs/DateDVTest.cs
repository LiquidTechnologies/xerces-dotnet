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
// (org/apache/xerces/impl/dv/xs/DateDVTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Validation;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Dv.Xs
{
    /// <summary>Tests <see cref="DateDV"/>.</summary>
    [TestFixture]
    public class DateDVTest
    {
        [Test]
        public void TestCanonicalValue()
        {
            AssertCanonicalValue("2003-12-31Z", "2003-12-31Z");
            AssertCanonicalValue("2003-12-31Z", "2003-12-31+00:00");
            AssertCanonicalValue("2003-12-31Z", "2003-12-31-00:00");

            AssertCanonicalValue("2004-01-01+11:00", "2003-12-31-13:00");
            AssertCanonicalValue("2003-12-30-11:00", "2003-12-31+13:00");

            AssertCanonicalValue("2004-01-01+10:47", "2003-12-31-13:13");
            AssertCanonicalValue("2003-12-30-10:47", "2003-12-31+13:13");

            // The recoverable time zone must be between +12:00 and -11:59 so check its wrapping the right end.
            AssertCanonicalValue("2003-12-31+12:00", "2003-12-31+12:00");
            AssertCanonicalValue("2004-01-01+12:00", "2003-12-31-12:00");

            AssertCanonicalValue("2003-12-31+01:00", "2003-12-31+01:00");
            AssertCanonicalValue("2003-12-31-01:00", "2003-12-31-01:00");

            AssertCanonicalValue("2011-06-01+03:00", "2011-06-01+03:00");
            AssertCanonicalValue("2011-06-01-01:00", "2011-06-01-01:00");
            AssertCanonicalValue("2011-06-01Z", "2011-06-01Z");
            AssertCanonicalValue("2011-06-01+00:01", "2011-06-01+00:01");
            AssertCanonicalValue("2011-06-01Z", "2011-06-01+00:00");
            AssertCanonicalValue("2011-06-01", "2011-06-01");
            AssertCanonicalValue("2011-06-01-00:01", "2011-06-01-00:01");
            AssertCanonicalValue("2011-06-01Z", "2011-06-01-00:00");
            AssertCanonicalValue("2011-05-31-10:00", "2011-06-01+14:00");
            AssertCanonicalValue("2011-05-31-10:30", "2011-06-01+13:30");
            AssertCanonicalValue("2011-06-02+10:00", "2011-06-01-14:00");
            AssertCanonicalValue("2011-06-02+10:30", "2011-06-01-13:30");
            AssertCanonicalValue("2011-06-01+12:00", "2011-06-01+12:00");
            AssertCanonicalValue("2011-06-01-11:59", "2011-06-01-11:59");
            AssertCanonicalValue("2011-05-31-11:59", "2011-06-01+12:01");
            AssertCanonicalValue("2011-06-02+12:00", "2011-06-01-12:00");

            try {
                AssertCanonicalValue("This will go boom when parsing rather than give an odd toString.",
                        "2003-12-31+12312:123123");
                Assert.Fail();
            }
            catch (InvalidDatatypeValueException) {
            }
        }

        private static ValidationState Xsd10Context()
        {
            ValidationState context = new ValidationState();
            context.TypeValidatorHelper = TypeValidatorHelper.GetInstance(Constants.SCHEMA_VERSION_1_0);
            return context;
        }

        private void AssertCanonicalValue(string expected, string input)
        {
            object actualValue = new DateDV().GetActualValue(input, Xsd10Context());
            string canonicalValue = actualValue.ToString();
            ClassicAssert.AreEqual(expected, canonicalValue, input);
            ClassicAssert.AreEqual(actualValue, new DateDV().GetActualValue(canonicalValue, Xsd10Context()));
        }
    }
}
