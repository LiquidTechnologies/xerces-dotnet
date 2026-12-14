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
// (org/apache/xerces/jaxp/datatype/XMLGregorianCalendarTest.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Jaxp.Datatype;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Jaxp.Datatype
{
    [TestFixture]
    public class XMLGregorianCalendarTest
    {
        private readonly DatatypeFactory factory = new DatatypeFactoryImpl();

        [Test]

        public void TestParsesUtcMonth()
        {
            XMLGregorianCalendar calendar = factory.NewXMLGregorianCalendar("--07Z");
            ClassicAssert.AreEqual(DatatypeConstants.GMONTH, calendar.XMLSchemaType);
            ClassicAssert.AreEqual(7, calendar.Month);
            ClassicAssert.AreEqual(0, calendar.Timezone);
        }

        [Test]

        public void TestFormatsMonthWithoutLegacySuffix()
        {
            AssertMonthFormat("--07", "--07");
            AssertMonthFormat("--07Z", "--07Z");
            AssertMonthFormat("--07+05:30", "--07+05:30");
            AssertMonthFormat("--07-05:30", "--07-05:30");
        }

        [Test]

        public void TestAcceptsLegacyMonthInput()
        {
            AssertMonthFormat("--07--", "--07");
            AssertMonthFormat("--07--Z", "--07Z");
            AssertMonthFormat("--07--+05:30", "--07+05:30");
            AssertMonthFormat("--07---05:30", "--07-05:30");
        }

        [Test]

        public void TestParsesMonthDayWithNegativeOffset()
        {
            XMLGregorianCalendar calendar = factory.NewXMLGregorianCalendar("--07-15-05:30");
            ClassicAssert.AreEqual(DatatypeConstants.GMONTHDAY, calendar.XMLSchemaType);
            ClassicAssert.AreEqual("--07-15-05:30", calendar.ToXMLFormat());
        }

        [Test]

        public void TestRejectsMalformedMonths()
        {
            foreach (string invalid in new string[] {"--00Z", "--13Z", "--07-Z", "--07Zjunk"}) {
                try {
                    factory.NewXMLGregorianCalendar(invalid);
                    Assert.Fail("Accepted malformed gMonth: " + invalid);
                } catch (ArgumentException) {
                    // Expected.
                }
            }
        }

        [Test]

        public void TestHashCodeDistinguishesDatesAcrossMonths()
        {
            HashSet<int> hashes = new HashSet<int>();
            int[] leapYearMonthLengths = {31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
            for (int month = 1; month <= leapYearMonthLengths.Length; month++) {
                for (int day = 1; day <= leapYearMonthLengths[month - 1]; day++) {
                    hashes.Add(factory.NewXMLGregorianCalendarDate(2024, month, day, 0).JavaHashCode());
                }
            }
            ClassicAssert.AreEqual(366, hashes.Count);
        }

        [Test]

        public void TestHashCodeDistinguishesMinutesFromSeconds()
        {
            XMLGregorianCalendar thirtyOneSeconds = factory.NewXMLGregorianCalendar("2024-01-01T00:00:31Z");
            XMLGregorianCalendar oneMinute = factory.NewXMLGregorianCalendar("2024-01-01T00:01:00Z");
            ClassicAssert.IsTrue(thirtyOneSeconds.JavaHashCode() != oneMinute.JavaHashCode(), "One minute and 31 seconds should have distinct hashes");
        }

        [Test]

        public void TestEqualCalendarsHaveEqualHashes()
        {
            AssertEqualHashes("2026-01-02T00:30:00+01:00", "2026-01-01T23:30:00Z");
            AssertEqualHashes("2026-01-01T23:30:00Z", "2026-01-01T23:30:00.000Z");
            AssertEqualHashes("--07", "--07--");
        }

        private void AssertEqualHashes(string firstValue, string secondValue)
        {
            XMLGregorianCalendar first = factory.NewXMLGregorianCalendar(firstValue);
            XMLGregorianCalendar second = factory.NewXMLGregorianCalendar(secondValue);
            ClassicAssert.AreEqual(first, second);
            ClassicAssert.AreEqual(first.JavaHashCode(), second.JavaHashCode());
        }

        private void AssertMonthFormat(string input, string expected)
        {
            XMLGregorianCalendar calendar = factory.NewXMLGregorianCalendar(input);
            ClassicAssert.AreEqual(DatatypeConstants.GMONTH, calendar.XMLSchemaType);
            ClassicAssert.AreEqual(expected, calendar.ToXMLFormat(), input);
        }
    }
}
