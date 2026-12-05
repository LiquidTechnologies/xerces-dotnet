/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver - initial API and implementation
 *     Jesper Steen Moller - bug 283404 - added locale sensitivity test
 *******************************************************************************/
// Ported to C# by Liquid Technologies from xercesj/xpath20
// (org/eclipse/wst/xml/xpath2/processor/test/XPathDecimalFormatTest.java).
// PORT-HANDWRITTEN: ported by hand as NUnit tests (Phase D), not by tools/port/xpath2/tests.sh.

using System.Globalization;
using System.Threading;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    [TestFixture]
    [NonParallelizable]
    public class XPathDecimalFormatTest
    {
        private const string DOUBLE_FORMAT = "0.################E0";
        private const string FLOAT_FORMAT = "0.#######E0";

        // PORT: Java's Locale.setDefault is the thread's CurrentCulture, restored after each test
        private CultureInfo savedCulture;

        [SetUp]
        public void SetUp()
        {
            savedCulture = Thread.CurrentThread.CurrentCulture;
        }

        [TearDown]
        public void TearDown()
        {
            Thread.CurrentThread.CurrentCulture = savedCulture;
        }

        [Test]
        public void TestDoublePositiveInfinity()
        {
            XPathDecimalFormat format = new XPathDecimalFormat(DOUBLE_FORMAT);
            double? value = double.PositiveInfinity;
            string result = format.XpathFormat(value);
            ClassicAssert.AreEqual("INF", result, "Unexpected XPath format String:");
        }

        [Test]
        public void TestDoubleNegativeInfinity()
        {
            XPathDecimalFormat format = new XPathDecimalFormat(DOUBLE_FORMAT);
            double? value = double.NegativeInfinity;
            string result = format.XpathFormat(value);
            ClassicAssert.AreEqual("-INF", result, "Unexpected XPath format string:");
        }

        [Test]
        public void TestFloatPositiveInfinity()
        {
            XPathDecimalFormat format = new XPathDecimalFormat(FLOAT_FORMAT);
            float? value = float.PositiveInfinity;
            string result = format.XpathFormat(value);
            ClassicAssert.AreEqual("INF", result, "Unexpected XPath format string:");
        }

        [Test]
        public void TestFloatNegativeInfinity()
        {
            XPathDecimalFormat format = new XPathDecimalFormat(FLOAT_FORMAT);
            float? value = float.NegativeInfinity;
            string result = format.XpathFormat(value);
            ClassicAssert.AreEqual("-INF", result, "Unexpected XPath format string:");
        }

        [Test]
        public void TestLocaleInsensitivity()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("de");
            XPathDecimalFormat format = new XPathDecimalFormat(FLOAT_FORMAT);
            float? value = 1.2f;
            string result = format.XpathFormat(value);
            ClassicAssert.AreEqual("1.2", result, "Unexpected XPath format string:");
        }
    }
}
