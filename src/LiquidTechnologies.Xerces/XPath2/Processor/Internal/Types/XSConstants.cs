/*******************************************************************************
 * Copyright (c) 2010 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - initial API and implementation
 *     Mukul Gandhi - bug 318313 - improvements to computation of typed values of nodes,
 *                                 when validated by XML Schema primitive types
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSConstants.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>Constants representing XML Schema built-in types</summary>
    public class XSConstants
    {
        public const string TIME = "time";

        public const string STRING = "string";

        public const string Q_NAME = "QName";

        public const string NOTATION = "NOTATION";

        public const string G_YEAR_MONTH = "gYearMonth";

        public const string G_YEAR = "gYear";

        public const string G_MONTH_DAY = "gMonthDay";

        public const string G_MONTH = "gMonth";

        public const string G_DAY = "gDay";

        public const string FLOAT = "float";

        public const string YEAR_MONTH_DURATION = "yearMonthDuration";

        public const string DAY_TIME_DURATION = "dayTimeDuration";

        public const string DURATION = "duration";

        public const string DOUBLE = "double";

        public const string NEGATIVE_INTEGER = "negativeInteger";

        public const string NON_POSITIVE_INTEGER = "nonPositiveInteger";

        public const string UNSIGNED_BYTE = "unsignedByte";

        public const string UNSIGNED_SHORT = "unsignedShort";

        public const string UNSIGNED_INT = "unsignedInt";

        public const string UNSIGNED_LONG = "unsignedLong";

        public const string POSITIVE_INTEGER = "positiveInteger";

        public const string NON_NEGATIVE_INTEGER = "nonNegativeInteger";

        public const string BYTE = "byte";

        public const string SHORT = "short";

        public const string INT = "int";

        public const string LONG = "long";

        public const string INTEGER = "integer";

        public const string DECIMAL = "decimal";

        public const string DATE_TIME = "dateTime";

        public const string DATE = "date";

        public const string BOOLEAN = "boolean";

        public const string ANY_URI = "anyURI";
    }
}
