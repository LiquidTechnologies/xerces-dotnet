/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: DatatypeConstants.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/datatype/DatatypeConstants.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype
{
    /// <summary>Utility class to contain basic Datatype values as constants.</summary>
    public sealed class DatatypeConstants
    {
        /// <summary>Private constructor to prevent instantiation.</summary>
        private DatatypeConstants()
        {
        }

        /// <summary>Value for first month of year.</summary>
        public const int JANUARY = 1;

        /// <summary>Value for second month of year.</summary>
        public const int FEBRUARY = 2;

        /// <summary>Value for third month of year.</summary>
        public const int MARCH = 3;

        /// <summary>Value for fourth month of year.</summary>
        public const int APRIL = 4;

        /// <summary>Value for fifth month of year.</summary>
        public const int MAY = 5;

        /// <summary>Value for sixth month of year.</summary>
        public const int JUNE = 6;

        /// <summary>Value for seventh month of year.</summary>
        public const int JULY = 7;

        /// <summary>Value for eighth month of year.</summary>
        public const int AUGUST = 8;

        /// <summary>Value for ninth month of year.</summary>
        public const int SEPTEMBER = 9;

        /// <summary>Value for tenth month of year.</summary>
        public const int OCTOBER = 10;

        /// <summary>Value for eleven month of year.</summary>
        public const int NOVEMBER = 11;

        /// <summary>Value for twelve month of year.</summary>
        public const int DECEMBER = 12;

        /// <summary>Comparison result.</summary>
        public const int LESSER = -1;

        /// <summary>Comparison result.</summary>
        public const int EQUAL = 0;

        /// <summary>Comparison result.</summary>
        public const int GREATER = 1;

        /// <summary>Comparison result.</summary>
        public const int INDETERMINATE = 2;

        /// <summary>Designation that an "int" field is not set.</summary>
        public const int FIELD_UNDEFINED = int.MinValue;

        /// <summary>A constant that represents the years field.</summary>
        public static readonly Field YEARS = new Field("YEARS", 0);

        /// <summary>A constant that represents the months field.</summary>
        public static readonly Field MONTHS = new Field("MONTHS", 1);

        /// <summary>A constant that represents the days field.</summary>
        public static readonly Field DAYS = new Field("DAYS", 2);

        /// <summary>A constant that represents the hours field.</summary>
        public static readonly Field HOURS = new Field("HOURS", 3);

        /// <summary>A constant that represents the minutes field.</summary>
        public static readonly Field MINUTES = new Field("MINUTES", 4);

        /// <summary>A constant that represents the seconds field.</summary>
        public static readonly Field SECONDS = new Field("SECONDS", 5);

        /// <summary>
        /// Type-safe enum class that represents six fields
        /// of the <see cref="Duration"/> class.
        /// </summary>
        public sealed class Field
        {
            /// <summary><c>String</c> representation of <ode>Field</c>.</summary>
            private readonly string str;

            /// <summary>
            /// Unique id of the field.
            ///
            /// This value allows the <see cref="Duration"/> class to use switch
            /// statements to process fields.
            /// </summary>
            private readonly int id;

            /// <summary>Construct a <c>Field</c> with specified values.</summary>
            /// <param name="str"><c>String</c> representation of <c>Field</c></param>
            /// <param name="id"><c>int</c> representation of <c>Field</c></param>
            internal Field(string str, int id)
            {
                this.str = str;
                this.id = id;
            }

            /// <summary>
            /// Returns a field name in English. This method
            /// is intended to be used for debugging/diagnosis
            /// and not for display to end-users.
            /// </summary>
            /// <returns>a non-null valid String constant.</returns>
            public override string ToString()
            {
                return str;
            }

            /// <summary>Get id of this Field.</summary>
            /// <returns>Id of field.</returns>
            public int Id
            {
                get
                {
                    return id;
                }
            }
        }

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>dateTime</c>.</summary>
        public static readonly QName DATETIME = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "dateTime");

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>time</c>.</summary>
        public static readonly QName TIME = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "time");

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>date</c>.</summary>
        public static readonly QName DATE = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "date");

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>gYearMonth</c>.</summary>
        public static readonly QName GYEARMONTH = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "gYearMonth");

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>gMonthDay</c>.</summary>
        public static readonly QName GMONTHDAY = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "gMonthDay");

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>gYear</c>.</summary>
        public static readonly QName GYEAR = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "gYear");

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>gMonth</c>.</summary>
        public static readonly QName GMONTH = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "gMonth");

        /// <summary>Fully qualified name for W3C XML Schema 1.0 datatype <c>gDay</c>.</summary>
        public static readonly QName GDAY = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "gDay");

        /// <summary>Fully qualified name for W3C XML Schema datatype <c>duration</c>.</summary>
        public static readonly QName DURATION = new QName(XMLConstants.W3C_XML_SCHEMA_NS_URI, "duration");

        /// <summary>Fully qualified name for XQuery 1.0 and XPath 2.0 datatype <c>dayTimeDuration</c>.</summary>
        public static readonly QName DURATION_DAYTIME = new QName(XMLConstants.W3C_XPATH_DATATYPE_NS_URI, "dayTimeDuration");

        /// <summary>Fully qualified name for XQuery 1.0 and XPath 2.0 datatype <c>yearMonthDuration</c>.</summary>
        public static readonly QName DURATION_YEARMONTH = new QName(XMLConstants.W3C_XPATH_DATATYPE_NS_URI, "yearMonthDuration");

        /// <summary>W3C XML Schema max timezone offset is -14:00. Zone offset is in minutes.</summary>
        public const int MAX_TIMEZONE_OFFSET = -14 * 60;

        /// <summary>W3C XML Schema min timezone offset is +14:00. Zone offset is in minutes.</summary>
        public const int MIN_TIMEZONE_OFFSET = 14 * 60;
    }
}
