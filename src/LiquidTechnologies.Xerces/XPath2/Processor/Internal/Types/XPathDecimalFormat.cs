/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *    David Carver - initial API and implementation
 *    Jesper Steen Moller - bug 283404 - fixed locale
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XPathDecimalFormat.java, xercesj/xpath20 commit be006f92).

using System;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>
    /// This is an XPath specific implementation of DecimalFormat to handle
    /// some of the xpath specific formatting requirements.   Specifically
    /// it allows for E# to be represented to indicate that the exponent value
    /// is optional.  Otherwise all existing DecimalFormat patterns are handled
    /// as is.
    /// </summary>
    /// <seealso cref="1.1"/>
    public class XPathDecimalFormat : DecimalFormat
    {
        private const string NEG_INFINITY = "-INF";

        private const string POS_INFINITY = "INF";

        public XPathDecimalFormat(string pattern) : base(pattern, new DecimalFormatSymbols(CultureInfo.GetCultureInfo("en-US")))
        {
            // Xpath hardcodes this to US locale
        }

        /// <summary>Formats the string dropping a Zero Exponent Value if it exists.</summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public virtual string XpathFormat(object obj)
        {
            return FormatXPath(obj);
        }

        private string FormatXPath(object obj)
        {
            string curPattern = ToPattern();
            string newPattern = curPattern.ReplaceAll("E0", "");
            if (obj is float) {
                return FormatFloatValue(obj, curPattern, newPattern);
            }
            if (obj is double) {
                return FormatDoubleValue(obj, curPattern, newPattern);
            }
            return base.Format(obj, new StringBuilder(), new FieldPosition(0)).ToString();
        }

        private string FormatDoubleValue(object obj, string curPattern, string newPattern)
        {
            double? doubleValue = (double?) obj;
            if (IsDoubleNegativeInfinity(doubleValue)) {
                return NEG_INFINITY;
            }
            if (IsDoublePositiveInfinity(doubleValue)) {
                return POS_INFINITY;
            }
            DoubleXPathPattern(obj, curPattern, newPattern);
            return Format(obj, new StringBuilder(), new FieldPosition(0)).ToString();
        }

        private void DoubleXPathPattern(object obj, string curPattern, string newPattern)
        {
            BigDecimal doubValue = new BigDecimal((((double?) obj)).Value);
            BigDecimal minValue = new BigDecimal("-1E6");
            BigDecimal maxValue = new BigDecimal("1E6");
            if (doubValue.CompareTo(minValue) > 0 && doubValue.CompareTo(maxValue) < 0) {
                ApplyPattern(newPattern);
            } else { //if (doubValue.compareTo(minValue) < 0) {
                ApplyPattern(curPattern.ReplaceAll("0\\.#", "0.0"));
            }
        }

        private bool IsDoublePositiveInfinity(double? doubleValue)
        {
            return doubleValue.Value == double.PositiveInfinity;
        }

        private bool IsDoubleNegativeInfinity(double? doubleValue)
        {
            return doubleValue.Value == double.NegativeInfinity;
        }

        private string FormatFloatValue(object obj, string curPattern, string newPattern)
        {
            float? floatValue = (float?) obj;
            if (IsFloatNegInfinity(floatValue)) {
                return NEG_INFINITY;
            }
            if (IsFloatPosInfinity(floatValue)) {
                return POS_INFINITY;
            }
            FloatXPathPattern(curPattern, newPattern, floatValue);
            return Format(obj, new StringBuilder(), new FieldPosition(0)).ToString();
        }

        private bool IsFloatPosInfinity(float? floatValue)
        {
            return floatValue.Value == float.PositiveInfinity;
        }

        private bool IsFloatNegInfinity(float? floatValue)
        {
            return floatValue.Value == float.NegativeInfinity;
        }

        private void FloatXPathPattern(string curPattern, string newPattern, float? floatValue)
        {
            if (floatValue.Value > -1E6f && floatValue.Value < 1E6f) {

                ApplyPattern(newPattern);
            } else if (floatValue.Value <= -1E6f) {
                ApplyPattern(curPattern.ReplaceAll("0\\.#", "0.0" ));
            }
        }
    }
}
