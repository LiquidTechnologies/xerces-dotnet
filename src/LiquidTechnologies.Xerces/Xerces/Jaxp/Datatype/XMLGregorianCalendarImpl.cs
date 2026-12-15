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
// (org/apache/xerces/jaxp/datatype/XMLGregorianCalendarImpl.java, commit 12a1d295).

using System;
using System.Globalization;
using System.Numerics;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Jaxp.Datatype
{
    /// <summary>
    /// Representation for W3C XML Schema 1.0 date/time datatypes.
    /// Specifically, these date/time datatypes are
    /// <see cref="DatatypeConstants.DATETIME">dateTime</see>,
    /// <see cref="DatatypeConstants.TIME">time</see>,
    /// <see cref="DatatypeConstants.DATE">date</see>,
    /// <see cref="DatatypeConstants.GYEARMONTH">gYearMonth</see>,
    /// <see cref="DatatypeConstants.GMONTHDAY">gMonthDay</see>,
    /// <see cref="DatatypeConstants.GYEAR">gYear</see>,
    /// <see cref="DatatypeConstants.GMONTH">gMonth</see> and
    /// <see cref="DatatypeConstants.GDAY">gDay</see>
    /// defined in the XML Namespace
    /// <c>"http://www.w3.org/2001/XMLSchema"</c>.
    /// These datatypes are normatively defined in
    /// <a href="http://www.w3.org/TR/xmlschema-2/#dateTime">W3C XML Schema 1.0 Part 2, Section 3.2.7-14</a>.
    ///
    /// The table below defines the mapping between XML Schema 1.0 date/time datatype fields and this class' fields.
    /// It also summarizes the value constraints for the date and time fields defined in
    /// <a href="http://www.w3.org/TR/xmlschema-2/#isoformats">W3C XML Schema 1.0 Part 2, Appendix D, <i>ISO 8601 Date and Time Formats</i></a>.
    ///
    ///
    /// <a name="datetimefieldsmapping"></a>
    /// <table border="1">
    ///   <caption>Mappings between XML Schema 1.0 datetime fields and XMLGregorianCalendar accessors</caption>
    ///   <thead>
    ///     <tr>
    ///       <th style="text-align: center;" colspan="3">
    ///         Date/time datatype field mapping between XML Schema 1.0 and Java representation
    ///       </th>
    ///     </tr>
    ///   </thead>
    ///   <tbody>
    ///     <tr>
    ///       <th>datatype</th>
    ///       <th>XMLGregorianCalendar Accessor(s)</th>
    ///       <th>Value Range</th>
    ///     </tr>
    ///     <tr id="datetimefield-year">
    ///       <td> year </td>
    ///       <td> <see cref="Year"/> + <see cref="Eon"/> or <see cref="EonAndYear"/> </td>
    ///       <td> <c>getYear()</c> is a value between -(10^9-1) to (10^9)-1
    ///            or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
    ///            <see cref="Eon"/> is high order year value in billion of years.
    ///            <c>getEon()</c> has values greater than or equal to (10^9) or less than or equal to -(10^9).
    ///            A value of null indicates field is undefined.
    ///            Given that <a href="http://www.w3.org/2001/05/xmlschema-errata#e2-63">XML Schema 1.0 errata</a> states that the year zero
    ///            will be a valid lexical value in a future version of XML Schema,
    ///            this class allows the year field to be set to zero. Otherwise,
    ///            the year field value is handled exactly as described
    ///            in the errata and [ISO-8601-1988]. Note that W3C XML Schema 1.0
    ///            validation does not allow for the year field to have a value of zero.
    ///            </td>
    ///     </tr>
    ///     <tr id="datetimefield-month">
    ///       <td> month </td>
    ///       <td> <see cref="Month"/> </td>
    ///       <td> 1 to 12 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/> </td>
    ///     </tr>
    ///     <tr id="datetimefield-day">
    ///       <td> day </td>
    ///       <td> <see cref="Day"/> </td>
    ///       <td> Independent of month, max range is 1 to 31 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
    ///            The normative value constraint stated relative to month
    ///            field's value is in <a href="http://www.w3.org/TR/xmlschema-2/#isoformats">W3C XML Schema 1.0 Part 2, Appendix D</a>.
    ///       </td>
    ///     </tr>
    ///     <tr id="datetimefield-hour">
    ///       <td> hour </td>
    ///       <td> <see cref="Hour"/> </td>
    ///       <td>
    ///         0 to 24 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>
    ///         <a href="http://www.w3.org/2001/05/xmlschema-errata#e2-45">For a value of 24, the minute and second field must be zero.</a>
    ///       </td>
    ///     </tr>
    ///     <tr id="datetimefield-minute">
    ///       <td> minute </td>
    ///       <td> <see cref="Minute"/> </td>
    ///       <td> 0 to 59 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/> </td>
    ///     </tr>
    ///     <tr id="datetimefield-second">
    ///       <td>second</td>
    ///       <td>
    ///         <see cref="Second"/> + <see cref="Millisecond"/>/1000 or
    ///         <see cref="Second"/> + <see cref="FractionalSecond"/>
    ///       </td>
    ///       <td>
    ///         <see cref="Second"/> from 0 to 60 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
    ///         <i>(Note: 60 only allowable for leap second.)</i>
    ///         <see cref="FractionalSecond"/> allows for infinite precision over the range from 0.0 to 1.0 when
    ///         the <see cref="Second"/> is defined.
    ///         <c>FractionalSecond</c> is optional and has a value of <c>null</c> when it is undefined.
    ///         <see cref="Millisecond"/> is the convenience millisecond precision of value of <see cref="FractionalSecond"/>.
    ///       </td>
    ///     </tr>
    ///     <tr id="datetimefield-timezone">
    ///       <td> timezone </td>
    ///       <td> <see cref="Timezone"/> </td>
    ///       <td> Number of minutes or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
    ///         Value range from -14 hours (-14 * 60 minutes) to 14 hours (14 * 60 minutes).
    ///       </td>
    ///     </tr>
    ///   </tbody>
    ///  </table>
    ///
    /// All maximum value space constraints listed for the fields in the table
    /// above are checked by factory methods, setter methods and parse methods of
    /// this class. <c>IllegalArgumentException</c> is thrown when
    /// parameter's value is outside the maximum value constraint for the field.
    /// Validation checks, for example, whether days in month should be
    /// limited to 29, 30 or 31 days, that are dependent on the values of other
    /// fields are not checked by these methods.
    ///
    ///
    /// The following operations are defined for this class:
    /// <ul>
    ///   <li>factory methods to create instances</li>
    ///   <li>accessors/mutators for independent date/time fields</li>
    ///   <li>conversion between this class and W3C XML Schema 1.0 lexical representation</li>
    ///   <li>conversion between this class and <c>java.util.GregorianCalendar</c></li>
    ///   <li>partial order relation comparator method, <see cref="Compare"/></li>
    ///   <li><see cref="Equals"/> defined relative to <see cref="Compare"/>.</li>
    ///   <li> addition operation with <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype.Duration"/>.
    /// instance as defined in <a href="http://www.w3.org/TR/xmlschema-2/#adding-durations-to-dateTimes">
    /// W3C XML Schema 1.0 Part 2, Appendix E, <i>Adding durations to dateTimes</i></a>.</li>
    /// </ul>
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype.Duration"/>
    [Serializable]
    internal class XMLGregorianCalendarImpl : XMLGregorianCalendar
    {
        /// <summary>Backup values *</summary>
        private BigInteger? orig_eon;

        private int orig_year = DatatypeConstants.FIELD_UNDEFINED;

        private int orig_month = DatatypeConstants.FIELD_UNDEFINED;

        private int orig_day = DatatypeConstants.FIELD_UNDEFINED;

        private int orig_hour = DatatypeConstants.FIELD_UNDEFINED;

        private int orig_minute = DatatypeConstants.FIELD_UNDEFINED;

        private int orig_second = DatatypeConstants.FIELD_UNDEFINED;

        private BigDecimal orig_fracSeconds;

        private int orig_timezone = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Eon of this <c>XMLGregorianCalendar</c>.</summary>
        private BigInteger? eon = null;

        /// <summary>Year of this <c>XMLGregorianCalendar</c>.</summary>
        private int year = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Month of this <c>XMLGregorianCalendar</c>.</summary>
        private int month = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Day of this <c>XMLGregorianCalendar</c>.</summary>
        private int day = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Timezone of this <c>XMLGregorianCalendar</c> in minutes.</summary>
        private int timezone = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Hour of this <c>XMLGregorianCalendar</c>.</summary>
        private int hour = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Minute of this <c>XMLGregorianCalendar</c>.</summary>
        private int minute = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Second of this <c>XMLGregorianCalendar</c>.</summary>
        private int second = DatatypeConstants.FIELD_UNDEFINED;

        /// <summary>Fractional second of this <c>XMLGregorianCalendar</c>.</summary>
        private BigDecimal fractionalSecond = null;

        /// <summary>BigInteger constant; representing a billion.</summary>
        private static readonly BigInteger? BILLION_B = new BigInteger(1000000000);

        /// <summary>int constant; representing a billion.</summary>
        private const int BILLION_I = 1000000000;

        /// <summary>
        /// Obtain a pure Gregorian Calendar by calling
        ///   GregorianCalendar.setChange(PURE_GREGORIAN_CHANGE). 
        /// </summary>
        private static readonly JavaDate PURE_GREGORIAN_CHANGE = new JavaDate(long.MinValue);

        /// <summary>Year index for MIN_ and MAX_FIELD_VALUES.</summary>
        private const int YEAR = 0;

        /// <summary>Month index for MIN_ and MAX_FIELD_VALUES.</summary>
        private const int MONTH = 1;

        /// <summary>Day index for MIN_ and MAX_FIELD_VALUES.</summary>
        private const int DAY = 2;

        /// <summary>Hour index for MIN_ and MAX_FIELD_VALUES.</summary>
        private const int HOUR = 3;

        /// <summary>Minute index for MIN_ and MAX_FIELD_VALUES.</summary>
        private const int MINUTE = 4;

        /// <summary>Second index for MIN_ and MAX_FIELD_VALUES.</summary>
        private const int SECOND = 5;

        /// <summary>Second index for MIN_ and MAX_FIELD_VALUES.</summary>
        private const int MILLISECOND = 6;

        /// <summary>Timezone index for MIN_ and MAX_FIELD_VALUES</summary>
        private const int TIMEZONE = 7;

        /// <summary>Minimum field values indexed by YEAR..TIMEZONE.</summary>
        private static readonly int[] MIN_FIELD_VALUE = { 
        int.MinValue,  //Year field can be smaller than this,
        // only constraint on integer value of year. 
        DatatypeConstants.JANUARY, 
        1,       //day of month
        0,       //hour
        0,       //minute
        0,       //second
        0,       //millisecond
        -14 * 60 //timezone
    };

        /// <summary>Maximum field values indexed by YEAR..TIMEZONE.</summary>
        private static readonly int[] MAX_FIELD_VALUE = { 
        int.MaxValue,  // Year field can be bigger than this, 
        // only constraint on integer value of year.
        DatatypeConstants.DECEMBER,              
        31,       //day of month                         
        24,       //hour
        59,       //minute
        60,       //second (leap second allows for 60)
        999,      //millisecond
        14 * 60   //timezone
    };

        /// <summary>field names indexed by YEAR..TIMEZONE.</summary>
        private static readonly string[] FIELD_NAME = { 
        "Year",
        "Month",
        "Day",
        "Hour",
        "Minute",
        "Second",
        "Millisecond",
        "Timezone"
    };

        /// <summary>
        /// Use as a template for default field values when
        /// converting to a <see cref="JavaGregorianCalendar"/>, set to a leap
        /// year date of January 1, 0400 at midnight.
        ///
        /// Fields that are optional for an <c>xsd:dateTime</c> instances are defaulted to not being set to any value.
        /// <c>XMLGregorianCalendar</c> fields millisecond, fractional second and timezone return the value indicating
        /// that the field is not set, <see cref="DatatypeConstants.FIELD_UNDEFINED"/> for millisecond and timezone
        /// and <c>null</c> for fractional second.
        /// </summary>
        /// <seealso cref="ToGregorianCalendar"/>
        public static readonly XMLGregorianCalendar LEAP_YEAR_DEFAULT = CreateDateTime(
                400,  //year
                DatatypeConstants.JANUARY,  //month
                1,  // day
                0,  // hour
                0,  // minute
                0,  // second
                DatatypeConstants.FIELD_UNDEFINED,  // milliseconds
                DatatypeConstants.FIELD_UNDEFINED // timezone
        );

        // Constructors
        /// <summary>
        /// Constructs a new XMLGregorianCalendar object.
        ///
        /// String parsing documented by <see cref="Parse"/>.
        ///
        /// Returns a non-null valid XMLGregorianCalendar object that holds the
        /// value indicated by the lexicalRepresentation parameter.
        /// </summary>
        /// <param name="lexicalRepresentation">
        /// Lexical representation of one the eight
        ///      XML Schema date/time datatypes.
        /// </param>
        /// <exception cref="ArgumentException">
        /// If the given string does not conform as documented in
        ///      <see cref="Parse"/>.
        /// </exception>
        /// <exception cref="NullReferenceException">If the given string is null.</exception>
        protected internal XMLGregorianCalendarImpl(string lexicalRepresentation)
        {

            // compute format string for this lexical representation.
            string format = null;
            string lexRep = lexicalRepresentation;
            const int NOT_FOUND = -1;
            int lexRepLength = lexRep.Length;

            // current parser needs a format string,
            // use following heuristics to figure out what xml schema date/time
            // datatype this lexical string could represent.
            if (lexRep.IndexOf('T') != NOT_FOUND) {
                // found Date Time separater, must be xsd:DateTime
                format = "%Y-%M-%DT%h:%m:%s" + "%z";
            }
            else if (lexRepLength >= 3 && lexRep[2] == ':') {
                // found ":", must be xsd:Time
                format = "%h:%m:%s" +"%z";
            }
            else if (lexRep.StartsWith("--", StringComparison.Ordinal)) {
                // check for GDay || GMonth || GMonthDay
                if (lexRepLength >= 3 && lexRep[2] == '-') {
                    // GDAY
                    // Fix 4971612: invalid SCCS macro substitution in data string
                    format = "---%D" + "%z";
                }
                else if (lexRep.RegionMatches(4, "--", 0, 2)) {
                    // Accept the first-edition gMonth form for compatibility.
                    format = "--%M--%z";
                }
                else if (lexRepLength == 4
                        || (lexRepLength == 5 && lexRep[4] == 'Z')
                        || (lexRepLength == 10 && (lexRep[4] == '+' || lexRep[4] == '-'))) {
                    format = "--%M%z";
                }
                else {
                    // GMonthDay or invalid lexicalRepresentation
                    format = "--%M-%D" + "%z";
                }
            }
            else {
                // check for Date || GYear | GYearMonth
                int countSeparator = 0;

                // start at index 1 to skip potential negative sign for year.


                int timezoneOffset = lexRep.IndexOf(':');
                if (timezoneOffset != NOT_FOUND) {

                    // found timezone, strip it off for distinguishing
                    // between Date, GYear and GYearMonth so possible
                    // negative sign in timezone is not mistaken as
                    // a separator.
                    lexRepLength -= 6;
                }

                for (int i=1; i < lexRepLength; i++) {
                    if (lexRep[i] == '-') {
                        countSeparator++;
                    }
                }
                if (countSeparator == 0) {
                    // GYear
                    format = "%Y" + "%z";
                }
                else if (countSeparator == 1) {
                    // GYearMonth
                    format = "%Y-%M" + "%z";
                }
                else {
                    // Date or invalid lexicalRepresentation
                    // Fix 4971612: invalid SCCS macro substitution in data string
                    format = "%Y-%M-%D" + "%z";
                }
            }
            Parser p = new Parser(this, format, lexRep);
            p.Parse();

            // check for validity
            if (!IsValid) {
                throw new ArgumentException(
                        DatatypeMessageFormatter.FormatMessage(null,"InvalidXGCRepresentation", new object[]{lexicalRepresentation})
                        //"\"" + lexicalRepresentation + "\" is not a valid representation of an XML Gregorian Calendar value."
                );
            }
            Save();
        }

        private void Save()
        {
            orig_eon = eon;
            orig_year = year;
            orig_month = month;
            orig_day = day;
            orig_hour = hour;
            orig_minute = minute;
            orig_second = second;
            orig_fracSeconds = fractionalSecond;
            orig_timezone = timezone;
        }

        /// <summary>
        /// Create an instance with all date/time datatype fields set to
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/> or null respectively.
        /// </summary>
        public XMLGregorianCalendarImpl()
        {

            // field initializers already do the correct initialization.
        }

        /// <summary>
        /// Private constructor allowing for complete value spaces allowed by
        /// W3C XML Schema 1.0 recommendation for xsd:dateTime and related
        /// builtin datatypes. Note that <c>year</c> parameter supports
        /// arbitrarily large numbers and fractionalSecond has infinite
        /// precision.
        /// </summary>
        /// <param name="year">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="month">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="day">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="hour">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="minute">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="second">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="fractionalSecond">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="timezone">of <c>XMLGregorianCalendar</c> to be created.</param>
        protected internal XMLGregorianCalendarImpl(BigInteger? year, int month, int day, int hour, int minute, int second, BigDecimal fractionalSecond, int timezone)
        {

            SetYear(year); // PORT: setYear(BigInteger)
            Month = month;
            Day = day;
            SetTime(hour, minute, second, fractionalSecond);
            Timezone = timezone;

            // check for validity
            if (!IsValid) {

                throw new ArgumentException(
                    DatatypeMessageFormatter.FormatMessage(null,
                        "InvalidXGCValue-fractional",
                        new object[] { year, JavaInteger.ValueOf(month), JavaInteger.ValueOf(day),
                        JavaInteger.ValueOf(hour), JavaInteger.ValueOf(minute), JavaInteger.ValueOf(second),
                        fractionalSecond, JavaInteger.ValueOf(timezone)})
                );

                /**
                    String yearString = "null";
                    if (year != null) {
                        yearString = year.toString();
                    }
                    String fractionalSecondString = "null";
                    if (fractionalSecond != null) {
                        fractionalSecondString = fractionalSecond.toString();
                    }

                    throw new IllegalArgumentException(
                        "year = " + yearString
                        + ", month = " + month
                        + ", day = " + day
                        + ", hour = " + hour
                        + ", minute = " + minute
                        + ", second = " + second
                        + ", fractionalSecond = " + fractionalSecondString
                        + ", timezone = " + timezone
                        + ", is not a valid representation of an XML Gregorian Calendar value."
                    );
                    */

            }

            Save();
        }

        /// <summary>
        /// Private constructor of value spaces that a
        /// <c>java.util.GregorianCalendar</c> instance would need to convert to an
        /// <c>XMLGregorianCalendar</c> instance.
        ///
        /// <c>XMLGregorianCalendar eon</c> and
        /// <c>fractionalSecond</c> are set to <c>null</c>
        /// </summary>
        /// <param name="year">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="month">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="day">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="hour">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="minute">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="second">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="millisecond">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="timezone">of <c>XMLGregorianCalendar</c> to be created.</param>
        private XMLGregorianCalendarImpl(int year, int month, int day, int hour, int minute, int second, int millisecond, int timezone)
        {

            Year = year;
            Month = month;
            Day = day;
            SetTime(hour, minute, second);
            Timezone = timezone;
            BigDecimal realMilliseconds = null;
            if (millisecond != DatatypeConstants.FIELD_UNDEFINED) {
                realMilliseconds = BigDecimal.ValueOf(millisecond, 3);
            }
            FractionalSecond = realMilliseconds;

            if (!IsValid) {

                throw new ArgumentException(
                        DatatypeMessageFormatter.FormatMessage(null,
                                "InvalidXGCValue-milli",
                                new object[] { JavaInteger.ValueOf(year), JavaInteger.ValueOf(month), JavaInteger.ValueOf(day),
                                JavaInteger.ValueOf(hour), JavaInteger.ValueOf(minute), JavaInteger.ValueOf(second),
                                JavaInteger.ValueOf(millisecond), JavaInteger.ValueOf(timezone)})
                );
                /*
                    throw new IllegalArgumentException(
                        "year = " + year
                        + ", month = " + month
                        + ", day = " + day
                        + ", hour = " + hour
                        + ", minute = " + minute
                        + ", second = " + second
                        + ", millisecond = " + millisecond
                        + ", timezone = " + timezone
                        + ", is not a valid representation of an XML Gregorian Calendar value."
                        );
                 */

            }
            Save();
        }

        /// <summary>
        /// Convert a <c>java.util.GregorianCalendar</c> to XML Schema 1.0
        /// representation.
        ///
        /// <table border="1">
        ///   <thead>
        ///     <tr>
        ///       <th colspan="2">
        ///          Field by Field Conversion from
        ///          <c>java.util.GregorianCalendar</c> to this class
        ///       </th>
        ///     </tr>
        ///   </thead>
        ///   <tbody>
        ///     <tr>
        ///        <th><c>javax.xml.datatype.XMLGregorianCalendar</c> field</th>
        ///        <th><c>java.util.GregorianCalendar</c> field</th>
        ///     </tr>
        ///     <tr>
        ///       <th><see cref="SetYear"/></th>
        ///       <th><c>ERA == GregorianCalendar.BC ? -YEAR : YEAR</c></th>
        ///     </tr>
        ///     <tr>
        ///       <th><see cref="SetMonth"/></th>
        ///       <th><c>MONTH + 1</c></th>
        ///     </tr>
        ///     <tr>
        ///       <th><see cref="SetDay"/></th>
        ///       <th><c>DAY_OF_MONTH</c></th>
        ///     </tr>
        ///     <tr>
        ///       <th><see cref="SetTime(int,int,int,">BigDecimal)</see></th>
        ///       <th><c>HOUR_OF_DAY, MINUTE, SECOND, MILLISECOND</c></th>
        ///     </tr>
        ///     <tr>
        ///       <th><see cref="SetTimezone"/><i>*</i></th>
        ///       <th><c>(ZONE_OFFSET + DST_OFFSET) / (60*1000)</c><br/>
        ///       <i>(in minutes)</i>
        ///       </th>
        ///     </tr>
        ///   </tbody>
        /// </table>
        /// <i>*</i>conversion loss of information. It is not possible to represent
        /// a <c>java.util.GregorianCalendar</c> daylight savings timezone id in the
        /// XML Schema 1.0 date/time datatype representation.
        ///
        /// To compute the return value's <c>TimeZone</c> field,
        /// <ul>
        /// <li>when <c>this.getTimezone() != DatatypeConstants.FIELD_UNDEFINED</c>,
        /// create a <c>java.util.TimeZone</c> with a custom timezone id
        /// using the <c>this.getTimezone()</c>.</li>
        /// <li>else use the <c>GregorianCalendar</c> default timezone value
        /// for the host is defined as specified by
        /// <c>java.util.TimeZone.getDefault()</c>.</li>
        /// </summary>
        /// <param name="cal"><c>java.util.GregorianCalendar</c> used to create <c>XMLGregorianCalendar</c></param>
        public XMLGregorianCalendarImpl(JavaGregorianCalendar cal)
        {

            int year = cal.Get(JavaCalendar.YEAR);
            if (cal.Get(JavaCalendar.ERA) == JavaGregorianCalendar.BC) {
                year = -year;
            }
            this.Year = year;

            // Calendar.MONTH is zero based, XSD Date datatype's month field starts
            // with JANUARY as 1.
            this.Month = cal.Get(JavaCalendar.MONTH) + 1;
            this.Day = cal.Get(JavaCalendar.DAY_OF_MONTH);
            this.SetTime(
                    cal.Get(JavaCalendar.HOUR_OF_DAY),
                    cal.Get(JavaCalendar.MINUTE),
                    cal.Get(JavaCalendar.SECOND),
                    cal.Get(JavaCalendar.MILLISECOND));

            // Calendar ZONE_OFFSET and DST_OFFSET fields are in milliseconds.
            int offsetInMinutes = (cal.Get(JavaCalendar.ZONE_OFFSET) + cal.Get(JavaCalendar.DST_OFFSET)) / (60 * 1000);
            this.Timezone = offsetInMinutes;
            Save();
        }

        // Factories
        /// <summary>
        /// Create a Java representation of XML Schema builtin datatype <c>dateTime</c>.
        /// All possible fields are specified for this factory method.
        /// </summary>
        /// <param name="year">represents both high-order eons and low-order year.</param>
        /// <param name="month">of <c>dateTime</c></param>
        /// <param name="day">of <c>dateTime</c></param>
        /// <param name="hours">of <c>dateTime</c></param>
        /// <param name="minutes">of <c>dateTime</c></param>
        /// <param name="seconds">of <c>dateTime</c></param>
        /// <param name="fractionalSecond">value of null indicates optional field is absent.</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// if any parameter is outside value
        /// constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public static XMLGregorianCalendar CreateDateTime(BigInteger? year, int month, int day, int hours, int minutes, int seconds, BigDecimal fractionalSecond, int timezone)
        {

            return new XMLGregorianCalendarImpl(
                    year,
                    month,
                    day,
                    hours,
                    minutes,
                    seconds,
                    fractionalSecond,
                    timezone);
        }

        /// <summary>Create a Java instance of XML Schema builtin datatype dateTime.</summary>
        /// <param name="year">represents both high-order eons and low-order year.</param>
        /// <param name="month">of <c>dateTime</c></param>
        /// <param name="day">of <c>dateTime</c></param>
        /// <param name="hour">of <c>dateTime</c></param>
        /// <param name="minute">of <c>dateTime</c></param>
        /// <param name="second">of <c>dateTime</c></param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <exception cref="ArgumentException">
        /// if any parameter is outside value constraints for the field as specified in
        ///   <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        public static XMLGregorianCalendar CreateDateTime(int year, int month, int day, int hour, int minute, int second)
        {

            return new XMLGregorianCalendarImpl(
                    year,
                    month,
                    day,
                    hour,
                    minute,
                    second,
                    DatatypeConstants.FIELD_UNDEFINED,  //millisecond
                    DatatypeConstants.FIELD_UNDEFINED //timezone
            );
        }

        /// <summary>
        /// Create a Java representation of XML Schema builtin datatype <c>dateTime</c>.
        /// All possible fields are specified for this factory method.
        /// </summary>
        /// <param name="year">represents low-order year.</param>
        /// <param name="month">of <c>dateTime</c></param>
        /// <param name="day">of <c>dateTime</c></param>
        /// <param name="hours">of <c>dateTime</c></param>
        /// <param name="minutes">of <c>dateTime</c></param>
        /// <param name="seconds">of <c>dateTime</c></param>
        /// <param name="milliseconds">of <c>dateTime</c>. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <exception cref="ArgumentException">
        /// if any parameter is outside value constraints for the field as specified in
        ///   <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        public static XMLGregorianCalendar CreateDateTime(int year, int month, int day, int hours, int minutes, int seconds, int milliseconds, int timezone)
        {

            return new XMLGregorianCalendarImpl(
                    year,
                    month,
                    day,
                    hours,
                    minutes,
                    seconds,
                    milliseconds,
                    timezone);
        }

        /// <summary>
        /// Create a Java representation of XML Schema builtin datatype <c>date</c> or <c>g*</c>.
        ///
        /// For example, an instance of <c>gYear</c> can be created invoking this factory
        /// with <c>month</c> and <c>day</c> parameters set to
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        /// </summary>
        /// <param name="year">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="month">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="day">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// if any parameter is outside value
        /// constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public static XMLGregorianCalendar CreateDate(int year, int month, int day, int timezone)
        {

            return new XMLGregorianCalendarImpl(
                    year,
                    month,
                    day,
                    DatatypeConstants.FIELD_UNDEFINED, // hour
                    DatatypeConstants.FIELD_UNDEFINED, // minute
                    DatatypeConstants.FIELD_UNDEFINED, // second
                    DatatypeConstants.FIELD_UNDEFINED, // millisecond
                    timezone);
        }

        /// <summary>Create a Java instance of XML Schema builtin datatype <c>time</c>.</summary>
        /// <param name="hours">number of hours</param>
        /// <param name="minutes">number of minutes</param>
        /// <param name="seconds">number of seconds</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// if any parameter is outside value
        /// constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public static XMLGregorianCalendar CreateTime(int hours, int minutes, int seconds, int timezone)
        {

            return new XMLGregorianCalendarImpl(
                    DatatypeConstants.FIELD_UNDEFINED, // Year
                    DatatypeConstants.FIELD_UNDEFINED, // Month
                    DatatypeConstants.FIELD_UNDEFINED, // Day
                    hours,
                    minutes,
                    seconds,
                    DatatypeConstants.FIELD_UNDEFINED, //Millisecond
                    timezone);
        }

        /// <summary>Create a Java instance of XML Schema builtin datatype time.</summary>
        /// <param name="hours">number of hours</param>
        /// <param name="minutes">number of minutes</param>
        /// <param name="seconds">number of seconds</param>
        /// <param name="fractionalSecond">value of <c>null</c> indicates that this optional field is not set.</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// if any parameter is outside value
        /// constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public static XMLGregorianCalendar CreateTime(int hours, int minutes, int seconds, BigDecimal fractionalSecond, int timezone)
        {

            return new XMLGregorianCalendarImpl(
                    null,            // Year
                    DatatypeConstants.FIELD_UNDEFINED, // month
                    DatatypeConstants.FIELD_UNDEFINED, // day
                    hours,
                    minutes,
                    seconds,
                    fractionalSecond,
                    timezone);
        }

        /// <summary>Create a Java instance of XML Schema builtin datatype time.</summary>
        /// <param name="hours">number of hours</param>
        /// <param name="minutes">number of minutes</param>
        /// <param name="seconds">number of seconds</param>
        /// <param name="milliseconds">number of milliseconds</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// if any parameter is outside value
        /// constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public static XMLGregorianCalendar CreateTime(int hours, int minutes, int seconds, int milliseconds, int timezone)
        {

            return new XMLGregorianCalendarImpl(
                    DatatypeConstants.FIELD_UNDEFINED, // year
                    DatatypeConstants.FIELD_UNDEFINED, // month
                    DatatypeConstants.FIELD_UNDEFINED, // day
                    hours,
                    minutes,
                    seconds,
                    milliseconds,
                    timezone);
        }

        // Accessors
        /// <summary>
        /// Return high order component for XML Schema 1.0 dateTime datatype field for
        /// <c>year</c>.
        /// <c>null</c> if this optional part of the year field is not defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-year">year field of date/time field mapping table</a>.
        /// </summary>
        /// <returns>
        /// eon of this <c>XMLGregorianCalendar</c>. The value
        /// returned is an integer multiple of 10^9.
        /// </returns>
        /// <seealso cref="Year"/>
        /// <seealso cref="EonAndYear"/>
        public override BigInteger? Eon
        {
            get
            {
                return eon;
            }
        }

        /// <summary>
        /// Return low order component for XML Schema 1.0 dateTime datatype field for
        /// <c>year</c> or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-year">year field of date/time field mapping table</a>.
        /// </summary>
        /// <returns>year  of this <c>XMLGregorianCalendar</c>.</returns>
        /// <seealso cref="Eon"/>
        /// <seealso cref="EonAndYear"/>
        public override int Year
        {
            get
            {
                return year;
            }
            // <summary>
            // Set year of XSD <c>dateTime</c> year field.
            //
            // Unset this field by invoking the setter with a parameter value of
            // <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
            //
            // Note: if the absolute value of the <c>year</c> parameter
            // is less than 10^9, the eon component of the XSD year field is set to
            // <c>null</c> by this method.
            // </summary>
            // <param name="year">
            // value constraints are summarized in <a href="#datetimefield-year">year field of date/time field mapping table</a>.
            //   If year is <see cref="DatatypeConstants.FIELD_UNDEFINED"/>, then eon is set to <c>null</c>.
            // </param>
            set
            {
                if (value == DatatypeConstants.FIELD_UNDEFINED) {
                    this.year = DatatypeConstants.FIELD_UNDEFINED;
                    this.eon = null;
                }
                else if (Math.Abs(value) < BILLION_I) {
                    this.year = value;
                    this.eon = null;
                }
                else {
                    BigInteger? theYear = new BigInteger((long) value);
                    BigInteger? remainder = theYear.Remainder(BILLION_B);
                    this.year = remainder.IntValue();
                    SetEon(theYear.Subtract(remainder));
                }
            }
        }

        /// <summary>
        /// Return XML Schema 1.0 dateTime datatype field for
        /// <c>year</c>.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-year">year field of date/time field mapping table</a>.
        /// </summary>
        /// <returns>
        /// sum of <c>eon</c> and <c>BigInteger.valueOf(year)</c>
        /// when both fields are defined. When only <c>year</c> is defined,
        /// return it. When both <c>eon</c> and <c>year</c> are not
        /// defined, return <c>null</c>.
        /// </returns>
        /// <seealso cref="Eon"/>
        /// <seealso cref="Year"/>
        public override BigInteger? EonAndYear
        {
            get
            {

                // both are defined
                if (year != DatatypeConstants.FIELD_UNDEFINED
                    && eon != null) {

                    return eon.Add(new BigInteger((long) year));
                }

                // only year is defined
                if (year != DatatypeConstants.FIELD_UNDEFINED
                    && eon == null) {

                    return new BigInteger((long) year);
                }

                // neither are defined
                // or only eon is defined which is not valid without a year
                return null;
            }
        }

        /// <summary>
        /// Return number of month or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-month">month field of date/time field mapping table</a>.
        /// </summary>
        /// <returns>year  of this <c>XMLGregorianCalendar</c>.</returns>
        public override int Month
        {
            get
            {
                return month;
            }
            // <summary>
            // Set month.
            //
            // Unset this field by invoking the setter with a parameter value of <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
            // </summary>
            // <param name="month">value constraints summarized in <a href="#datetimefield-month">month field of date/time field mapping table</a>.</param>
            // <exception cref="ArgumentException">
            // if <c>month</c> parameter is
            // outside value constraints for the field as specified in
            // <a href="#datetimefieldmapping">date/time field mapping table</a>.
            // </exception>
            set
            {
                CheckFieldValueConstraint(MONTH, value);
                this.month = value;
            }
        }

        /// <summary>
        /// Return day in month or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-day">day field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetDay"/>
        public override int Day
        {
            get
            {
                return day;
            }
            // <summary>
            // Set days in month.
            //
            // Unset this field by invoking the setter with a parameter value of <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
            // </summary>
            // <param name="day">value constraints summarized in <a href="#datetimefield-day">day field of date/time field mapping table</a>.</param>
            // <exception cref="ArgumentException">
            // if <c>day</c> parameter is
            // outside value constraints for the field as specified in
            // <a href="#datetimefieldmapping">date/time field mapping table</a>.
            // </exception>
            set
            {
                CheckFieldValueConstraint(DAY, value);
                this.day = value;
            }
        }

        /// <summary>
        /// Return timezone offset in minutes or
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/> if this optional field is not defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-timezone">timezone field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetTimezone"/>
        public override int Timezone
        {
            get
            {
                return timezone;
            }
            // <summary>
            // Set the number of minutes in the timezone offset.
            //
            // Unset this field by invoking the setter with a parameter value of <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
            // </summary>
            // <param name="offset">
            // value constraints summarized in <a href="#datetimefield-timezone">
            //   timezone field of date/time field mapping table</a>.
            // </param>
            // <exception cref="ArgumentException">
            // if <c>offset</c> parameter is
            // outside value constraints for the field as specified in
            // <a href="#datetimefieldmapping">date/time field mapping table</a>.
            // </exception>
            set
            {
                CheckFieldValueConstraint(TIMEZONE, value);
                this.timezone = value;
            }
        }

        /// <summary>
        /// Return hours or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        /// Returns <see cref="DatatypeConstants.FIELD_UNDEFINED"/> if this field is not defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-hour">hour field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetTime"/>
        public override int Hour
        {
            get
            {
                return hour;
            }
            set
            {
                CheckFieldValueConstraint(HOUR, value);
                this.hour = value;
            }
        }

        /// <summary>
        /// Return minutes or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.<\p>
        /// Returns <see cref="DatatypeConstants.FIELD_UNDEFINED"/> if this field is not defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-minute">minute field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetTime"/>
        public override int Minute
        {
            get
            {
                return minute;
            }
            set
            {
                CheckFieldValueConstraint(MINUTE, value);
                this.minute = value;
            }
        }

        /// <summary>
        /// Return seconds or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.<\p>
        ///
        /// Returns <see cref="DatatypeConstants.FIELD_UNDEFINED"/> if this field is not defined.
        /// When this field is not defined, the optional xs:dateTime
        /// fractional seconds field, represented by
        /// <see cref="FractionalSecond"/> and <see cref="Millisecond"/>,
        /// must not be defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-second">second field of date/time field mapping table</a>.
        /// </summary>
        /// <returns>Second  of this <c>XMLGregorianCalendar</c>.</returns>
        /// <seealso cref="FractionalSecond"/>
        /// <seealso cref="Millisecond"/>
        /// <seealso cref="SetTime"/>
        public override int Second
        {
            get
            {
                return second;
            }
            set
            {
                CheckFieldValueConstraint(SECOND, value);
                this.second  = value;
            }
        }

        /// <returns>result of adding second and fractional second field</returns>
        private BigDecimal GetSeconds()
        {

            if (second == DatatypeConstants.FIELD_UNDEFINED) {
                return DECIMAL_ZERO;
            }
            BigDecimal result = BigDecimal.ValueOf((long)second);
            if (fractionalSecond != null){
                return result.Add(fractionalSecond);
            }
            else {
                return result;
            }
        }

        /// <summary>
        /// Return millisecond precision of <see cref="FractionalSecond"/>.<\p>
        ///
        /// This method represents a convenience accessor to infinite
        /// precision fractional second value returned by
        /// <see cref="FractionalSecond"/>. The returned value is the rounded
        /// down to milliseconds value of
        /// <see cref="FractionalSecond"/>. When <see cref="FractionalSecond"/>
        /// returns <c>null</c>, this method must return
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-second">second field of date/time field mapping table</a>.
        /// </summary>
        /// <returns>Millisecond  of this <c>XMLGregorianCalendar</c>.</returns>
        /// <seealso cref="FractionalSecond"/>
        /// <seealso cref="SetTime"/>
        public override int Millisecond
        {
            get
            {
                if (fractionalSecond == null) {
                    return DatatypeConstants.FIELD_UNDEFINED;
                }
                else {
                    // TODO: Non-optimal solution for now.
                    // Efficient implementation would only store as BigDecimal
                    // when needed and millisecond otherwise.
                    return fractionalSecond.MovePointRight(3).IntValue();
                }
            }
            set
            {
                if (value == DatatypeConstants.FIELD_UNDEFINED) {
                    fractionalSecond = null;
                }
                else {
                    CheckFieldValueConstraint(MILLISECOND, value);
                    fractionalSecond = BigDecimal.ValueOf(value, 3);
                }
            }
        }

        /// <summary>
        /// Return fractional seconds.
        ///
        /// <c>null</c> is returned when this optional field is not defined.
        ///
        /// Value constraints are detailed in
        /// <a href="#datetimefield-second">second field of date/time field mapping table</a>.
        ///
        /// This optional field can only have a defined value when the
        /// xs:dateTime second field, represented by (<see cref="Second"/>,
        /// does not return <see cref="DatatypeConstants.FIELD_UNDEFINED"/>).
        /// </summary>
        /// <returns>fractional seconds  of this <c>XMLGregorianCalendar</c>.</returns>
        /// <seealso cref="Second"/>
        /// <seealso cref="SetTime"/>
        public override BigDecimal FractionalSecond
        {
            get
            {
                return fractionalSecond;
            }
            set
            {
                if (value != null) {
                    if ((value.CompareTo(DECIMAL_ZERO) < 0) ||
                            (value.CompareTo(DECIMAL_ONE) > 0)) {
                        throw new ArgumentException(DatatypeMessageFormatter.FormatMessage(null,
                                "InvalidFractional", new object[]{value}));
                    }
                }
                this.fractionalSecond = value;
            }
        }

        // setters
        /// <summary>
        /// Set low and high order component of XSD <c>dateTime</c> year field.
        ///
        /// Unset this field by invoking the setter with a parameter value of <c>null</c>.
        /// </summary>
        /// <param name="year">value constraints summarized in <a href="#datetimefield-year">year field of date/time field mapping table</a>.</param>
        /// <exception cref="ArgumentException">
        /// if <c>year</c> parameter is
        /// outside value constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public override void SetYear(BigInteger? year)
        {
            if (year == null) {
                this.eon = null;
                this.year = DatatypeConstants.FIELD_UNDEFINED;
            }
            else {
                BigInteger? temp = year.Remainder(BILLION_B);
                this.year = temp.IntValue();
                SetEon(year.Subtract(temp));
            }
        }

        /// <summary>
        /// Set high order part of XSD <c>dateTime</c> year field.
        ///
        /// Unset this field by invoking the setter with a parameter value of
        /// <c>null</c>.
        /// </summary>
        /// <param name="eon">value constraints summarized in <a href="#datetimefield-year">year field of date/time field mapping table</a>.</param>
        private void SetEon(BigInteger? eon)
        {
            if (eon != null && eon.CompareTo(BigInteger.Zero) == 0) {
                // Treat ZERO as field being undefined.
                this.eon = null;
            }
            else {
                this.eon = eon;
            }
        }

        /// <summary>Set time as one unit.</summary>
        /// <param name="hour">
        /// value constraints are summarized in
        /// <a href="#datetimefield-hour">hour field of date/time field mapping table</a>.
        /// </param>
        /// <param name="minute">
        /// value constraints are summarized in
        /// <a href="#datetimefield-minute">minute field of date/time field mapping table</a>.
        /// </param>
        /// <param name="second">
        /// value constraints are summarized in
        /// <a href="#datetimefield-second">second field of date/time field mapping table</a>.
        /// </param>
        /// <seealso cref="SetTime"/>
        /// <exception cref="ArgumentException">
        /// if any parameter is
        /// outside value constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public override void SetTime(int hour, int minute, int second)
        {
            SetTime(hour, minute, second, null);
        }

        private void CheckFieldValueConstraint(int field, int value)
        {
            if ((value < MIN_FIELD_VALUE[field] && value != DatatypeConstants.FIELD_UNDEFINED) ||
                    value > MAX_FIELD_VALUE[field]) {
                /**
                throw new IllegalArgumentException("invalid value " + value +
                               " for " + FIELD_NAME[field] +
                               " field");
                 */
                throw new ArgumentException(
                        DatatypeMessageFormatter.FormatMessage(null, "InvalidFieldValue", new object[]{ JavaInteger.ValueOf(value), FIELD_NAME[field]})
                );
            }
        }

        /// <summary>
        /// Set time as one unit, including the optional infinite precison
        /// fractional seconds.
        /// </summary>
        /// <param name="hour">
        /// value constraints are summarized in
        /// <a href="#datetimefield-hour">hour field of date/time field mapping table</a>.
        /// </param>
        /// <param name="minute">
        /// value constraints are summarized in
        /// <a href="#datetimefield-minute">minute field of date/time field mapping table</a>.
        /// </param>
        /// <param name="second">
        /// value constraints are summarized in
        /// <a href="#datetimefield-second">second field of date/time field mapping table</a>.
        /// </param>
        /// <param name="fractional">
        /// value of <c>null</c> indicates this optional
        ///                   field is not set.
        /// </param>
        /// <exception cref="ArgumentException">
        /// if any parameter is
        /// outside value constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public override void SetTime(int hour, int minute, int second, BigDecimal fractional)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            FractionalSecond = fractional;
        }

        /// <summary>Set time as one unit, including optional milliseconds.</summary>
        /// <param name="hour">
        /// value constraints are summarized in
        /// <a href="#datetimefield-hour">hour field of date/time field mapping table</a>.
        /// </param>
        /// <param name="minute">
        /// value constraints are summarized in
        /// <a href="#datetimefield-minute">minute field of date/time field mapping table</a>.
        /// </param>
        /// <param name="second">
        /// value constraints are summarized in
        /// <a href="#datetimefield-second">second field of date/time field mapping table</a>.
        /// </param>
        /// <param name="millisecond">
        /// value of <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates this
        ///                    optional field is not set.
        /// </param>
        /// <exception cref="ArgumentException">
        /// if any parameter is
        /// outside value constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public override void SetTime(int hour, int minute, int second, int millisecond)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        // comparisons
        /// <summary>
        /// Compare two instances of W3C XML Schema 1.0 date/time datatypes
        /// according to partial order relation defined in
        /// <a href="http://www.w3.org/TR/xmlschema-2/#dateTime-order">W3C XML Schema 1.0 Part 2, Section 3.2.7.3,
        /// <i>Order relation on dateTime</i></a>.
        ///
        /// <c>xsd:dateTime</c> datatype field mapping to accessors of
        /// this class are defined in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </summary>
        /// <param name="rhs">instance of <c>XMLGregorianCalendar</c> to compare</param>
        /// <returns>
        /// the relationship between <c>lhs</c> and <c>rhs</c> as
        ///   <see cref="DatatypeConstants.LESSER"/>,
        ///   <see cref="DatatypeConstants.EQUAL"/>,
        ///   <see cref="DatatypeConstants.GREATER"/> or
        ///   <see cref="DatatypeConstants.INDETERMINATE"/>.
        /// </returns>
        /// <exception cref="NullReferenceException">
        /// if <c>lhs</c> or <c>rhs</c>
        /// parameters are null.
        /// </exception>
        public override int Compare(XMLGregorianCalendar rhs)
        {

            //MLGregorianCalendar lhs = this;

            int result = DatatypeConstants.INDETERMINATE;
            XMLGregorianCalendar P = this;
            XMLGregorianCalendar Q = rhs;

            if (P.Timezone == Q.Timezone) {
                // Optimization:
                // both instances are in same timezone or
                // both are FIELD_UNDEFINED.
                // Avoid costly normalization of timezone to 'Z' time.
                return InternalCompare(P, Q);

            }
            else if (P.Timezone != DatatypeConstants.FIELD_UNDEFINED &&
                    Q.Timezone != DatatypeConstants.FIELD_UNDEFINED) {

                // Both instances have different timezones.
                // Normalize to UTC time and compare.
                P = P.Normalize();
                Q = Q.Normalize();
                return InternalCompare(P, Q);
            }
            else if (P.Timezone != DatatypeConstants.FIELD_UNDEFINED) {

                if (P.Timezone != 0) {
                    P = P.Normalize();
                }

                // C. step 1
                XMLGregorianCalendar MinQ = NormalizeToTimezone(Q, DatatypeConstants.MIN_TIMEZONE_OFFSET);
                result = InternalCompare(P, MinQ);
                if (result == DatatypeConstants.LESSER) {
                    return result;
                }

                // C. step 2
                XMLGregorianCalendar MaxQ = NormalizeToTimezone(Q, DatatypeConstants.MAX_TIMEZONE_OFFSET);
                result = InternalCompare(P, MaxQ);
                if (result == DatatypeConstants.GREATER) {
                    return result;
                }
                else {
                    // C. step 3
                    return DatatypeConstants.INDETERMINATE;
                }
            }
            else { // Q.getTimezone() != DatatypeConstants.FIELD_UNDEFINED
                // P has no timezone and Q does.
                if (Q.Timezone != 0 ) {
                    Q = NormalizeToTimezone(Q, Q.Timezone);
                }

                // D. step 1
                XMLGregorianCalendar MaxP = NormalizeToTimezone(P, DatatypeConstants.MAX_TIMEZONE_OFFSET);
                result = InternalCompare(MaxP, Q);
                if (result == DatatypeConstants.LESSER) {
                    return result;
                }

                // D. step 2
                XMLGregorianCalendar MinP = NormalizeToTimezone(P, DatatypeConstants.MIN_TIMEZONE_OFFSET);
                result = InternalCompare(MinP, Q);
                if (result == DatatypeConstants.GREATER) {
                    return result;
                }
                else {
                    // D. step 3
                    return DatatypeConstants.INDETERMINATE;
                }
            }
        }

        /// <summary>
        /// Normalize this instance to UTC.
        ///
        /// 2000-03-04T23:00:00+03:00 normalizes to 2000-03-04T20:00:00Z
        /// Implements W3C XML Schema Part 2, Section 3.2.7.3 (A).
        /// </summary>
        public override XMLGregorianCalendar Normalize()
        {

            XMLGregorianCalendar normalized = NormalizeToTimezone(this, timezone);

            // if timezone was undefined, leave it undefined
            if (Timezone == DatatypeConstants.FIELD_UNDEFINED) {
                normalized.Timezone = DatatypeConstants.FIELD_UNDEFINED;
            }

            // if milliseconds was undefined, leave it undefined
            if (Millisecond == DatatypeConstants.FIELD_UNDEFINED) {
                normalized.Millisecond = DatatypeConstants.FIELD_UNDEFINED;
            }

            return normalized;
        }

        /// <summary>
        /// Normalize this instance to UTC.
        ///
        /// 2000-03-04T23:00:00+03:00 normalizes to 2000-03-04T20:00:00Z
        /// Implements W3C XML Schema Part 2, Section 3.2.7.3 (A).
        /// </summary>
        private XMLGregorianCalendar NormalizeToTimezone(XMLGregorianCalendar cal, int timezone)
        {

            int minutes = timezone;
            XMLGregorianCalendar result = (XMLGregorianCalendar) cal.Clone();

            // normalizing to UTC time negates the timezone offset before
            // addition.
            minutes = -minutes;
            Duration d = new DurationImpl(minutes >= 0, // isPositive
                    0, //years
                    0, //months
                    0, //days
                    0, //hours
                    minutes < 0 ? -minutes : minutes, // absolute
                            0  //seconds
            );
            result.Add(d);

            // set to zulu UTC time.
            result.Timezone = 0;
            return result;
        }

        /// <summary>Implements Step B from http://www.w3.org/TR/xmlschema-2/#dateTime-order</summary>
        /// <param name="P">
        /// calendar instance with normalized timezone offset or
        ///          having same timezone as Q
        /// </param>
        /// <param name="Q">
        /// calendar instance with normalized timezone offset or
        ///          having same timezone as P
        /// </param>
        /// <returns>
        /// result of comparing P and Q, value of
        ///   <see cref="DatatypeConstants.EQUAL"/>,
        ///   <see cref="DatatypeConstants.LESSER"/>,
        ///   <see cref="DatatypeConstants.GREATER"/> or
        ///   <see cref="DatatypeConstants.INDETERMINATE"/>.
        /// </returns>
        private static int InternalCompare(XMLGregorianCalendar P, XMLGregorianCalendar Q)
        {

            int result;

            // compare Year.
            if (P.Eon == Q.Eon) {
                // Eon field is only equal when null.
                // optimized case for comparing year not requiring eon field.
                result = CompareField(P.Year, Q.Year);
                if (result != DatatypeConstants.EQUAL) {
                    return result;
                }
            }
            else {
                result = CompareField(P.EonAndYear, Q.EonAndYear);
                if (result != DatatypeConstants.EQUAL) {
                    return result;
                }
            }

            result = CompareField(P.Month, Q.Month);
            if (result != DatatypeConstants.EQUAL) {
                return result;
            }

            result = CompareField(P.Day, Q.Day);
            if (result != DatatypeConstants.EQUAL) {
                return result;
            }

            result = CompareField(P.Hour, Q.Hour);
            if (result != DatatypeConstants.EQUAL) {
                return result;
            }

            result = CompareField(P.Minute, Q.Minute);
            if (result != DatatypeConstants.EQUAL) {
                return result;
            }
            result = CompareField(P.Second, Q.Second);
            if (result != DatatypeConstants.EQUAL) {
                return result;
            }

            result = CompareField(P.FractionalSecond, Q.FractionalSecond);
            return result;
        }

        /// <summary>
        /// Implement Step B from
        /// http://www.w3.org/TR/xmlschema-2/#dateTime-order.
        /// </summary>
        private static int CompareField(int Pfield, int Qfield)
        {
            if (Pfield == Qfield) {
                //fields are either equal in value or both undefined.
                // Step B. 1.1 AND optimized result of performing 1.1-1.4.
                return DatatypeConstants.EQUAL;
            }
            else {
                if (Pfield == DatatypeConstants.FIELD_UNDEFINED || Qfield == DatatypeConstants.FIELD_UNDEFINED) {
                    // Step B. 1.2
                    return DatatypeConstants.INDETERMINATE;
                }
                else {
                    // Step B. 1.3-4.
                    return (Pfield < Qfield ? DatatypeConstants.LESSER : DatatypeConstants.GREATER);
                }
            }
        }

        private static int CompareField(BigInteger? Pfield, BigInteger? Qfield)
        {
            if (Pfield == null) {
                return (Qfield == null ? DatatypeConstants.EQUAL : DatatypeConstants.INDETERMINATE);
            }
            if (Qfield == null) {
                return DatatypeConstants.INDETERMINATE;
            }
            return Pfield.CompareTo(Qfield);
        }

        private static int CompareField(BigDecimal Pfield, BigDecimal Qfield)
        {
            // optimization. especially when both arguments are null.
            if (Pfield == Qfield) {
                return DatatypeConstants.EQUAL;
            }

            if (Pfield == null) {
                Pfield = DECIMAL_ZERO;
            }

            if (Qfield == null) {
                Qfield = DECIMAL_ZERO;
            }

            return Pfield.CompareTo(Qfield);
        }

        /// <summary>Indicates whether parameter <c>obj</c> is "equal to" this one.</summary>
        /// <param name="obj">to compare.</param>
        /// <returns><c>true</c> when <c>compare(this,(XMLGregorianCalendar)obj) == EQUAL.</c>.</returns>
        public override bool Equals(object obj)
        {
            if (obj == this) {
                return true;
            }
            if (obj is XMLGregorianCalendar) {
                return Compare((XMLGregorianCalendar) obj) == DatatypeConstants.EQUAL;
            }
            return false;
        }

        /// <summary>Returns a hash code consistent with the definition of the equals method.</summary>
        /// <returns>hash code of this object.</returns>
        public override int GetHashCode()
        {
            // Equal calendars can use different timezone offsets. Hash them in UTC.
            int timezone = Timezone;
            XMLGregorianCalendar calendar = this;
            if (timezone != 0 && timezone != DatatypeConstants.FIELD_UNDEFINED) {
                calendar = NormalizeToTimezone(this, timezone);
            }

            // Use a multiplier larger than any month-through-second field, including leap seconds.
            int hash = calendar.Year;
            hash = 71 * hash + calendar.Month;
            hash = 71 * hash + calendar.Day;
            hash = 71 * hash + calendar.Hour;
            hash = 71 * hash + calendar.Minute;
            return 71 * hash + calendar.Second;
        }

        /// <summary>
        /// Constructs a new XMLGregorianCalendar object by
        /// parsing its lexical string representation as defined in
        /// <a href="http://www.w3.org/TR/xmlschema-2/#dateTime-order">XML Schema 1.0 Part 2, Section 3.2.[7-14].1,
        /// <i>Lexical Representation</i>.</a>
        ///
        /// The string representation may not have any leading and trailing whitespaces.
        ///
        /// The parsing is done field by field so that
        /// the following holds for any lexically correct string x:
        /// <pre>
        /// new XMLGregorianCalendar(x).toXMLFormat().equals(x)
        /// </pre>
        /// Except for the noted lexical/canonical representation mismatches
        /// listed in <a href="http://www.w3.org/2001/05/xmlschema-errata#e2-45">
        /// XML Schema 1.0 errata, Section 3.2.7.2</a>.
        /// The first-edition <c>gMonth</c> form with trailing hyphens is also
        /// accepted, and formats as the second-edition form.
        ///
        /// Returns a non-null valid XMLGregorianCalendar object that holds the value
        /// indicated by the lexicalRepresentation parameter.
        /// </summary>
        /// <param name="lexicalRepresentation">Lexical representation of one the 8 XML Schema calendar datatypes.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parsing <c>lexicalRepresentation</c> parameter.</returns>
        /// <exception cref="ArgumentException">
        /// If the given string does not conform to the aforementioned
        ///      specification.
        /// </exception>
        /// <exception cref="NullReferenceException">If the given string is null.</exception>
        public static XMLGregorianCalendar Parse(string lexicalRepresentation)
        {

            return new XMLGregorianCalendarImpl(lexicalRepresentation);
        }

        /// <summary>
        /// Return the lexical representation of <c>this</c> instance.
        /// The format is specified in
        /// <a href="http://www.w3.org/TR/xmlschema-2/#dateTime-order">XML Schema 1.0 Part 2, Section 3.2.[7-14].1,
        /// <i>Lexical Representation</i>".</a>
        ///
        /// Specific target lexical representation format is determined by
        /// <see cref="XMLSchemaType"/>.
        /// </summary>
        /// <returns>XML, as <c>String</c>, representation of this <c>XMLGregorianCalendar</c></returns>
        /// <exception cref="InvalidOperationException">
        /// if the combination of set fields
        ///    does not match one of the eight defined XML Schema builtin date/time datatypes.
        /// </exception>
        public override string ToXMLFormat()
        {

            QName typekind = XMLSchemaType;

            string formatString = null;
            if (typekind == DatatypeConstants.DATETIME) {
                formatString = "%Y-%M-%DT%h:%m:%s"+ "%z";
            }
            else if (typekind == DatatypeConstants.DATE) {
                // Fix 4971612: invalid SCCS macro substitution in data string
                formatString = "%Y-%M-%D" +"%z";
            }
            else if (typekind == DatatypeConstants.TIME) {
                formatString = "%h:%m:%s"+ "%z";
            }
            else if (typekind == DatatypeConstants.GMONTH) {
                formatString = "--%M%z";
            }
            else if (typekind == DatatypeConstants.GDAY) {
                // Fix 4971612: invalid SCCS macro substitution in data string
                formatString = "---%D" + "%z";
            }
            else if (typekind == DatatypeConstants.GYEAR) {
                formatString = "%Y" + "%z";
            }
            else if (typekind == DatatypeConstants.GYEARMONTH) {
                // Fix 4971612: invalid SCCS macro substitution in data string
                formatString = "%Y-%M" + "%z";
            }
            else if (typekind == DatatypeConstants.GMONTHDAY) {
                // Fix 4971612: invalid SCCS macro substitution in data string
                formatString = "--%M-%D" +"%z";
            }
            return Format(formatString);
        }

        /// <summary>
        /// Return the name of the XML Schema date/time type that this instance
        /// maps to. Type is computed based on fields that are set.
        ///
        /// <table border="1">
        ///   <thead>
        ///     <tr>
        ///       <th colspan="7">
        ///         Required fields for XML Schema 1.0 Date/Time Datatypes.<br/>
        ///         <i>(timezone is optional for all date/time datatypes)</i>
        ///       </th>
        ///     </tr>
        ///   </thead>
        ///   <tbody>
        ///     <tr>
        ///       <td>Datatype</td>
        ///       <td>year</td>
        ///       <td>month</td>
        ///       <td>day</td>
        ///       <td>hour</td>
        ///       <td>minute</td>
        ///       <td>second</td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.DATETIME"/></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.DATE"/></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.TIME"/></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.GYEARMONTH"/></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.GMONTHDAY"/></td>
        ///       <td></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.GYEAR"/></td>
        ///       <td>X</td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.GMONTH"/></td>
        ///       <td></td>
        ///       <td>X</td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.GDAY"/></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td>X</td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///     </tr>
        ///   </tbody>
        /// </table>
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// if the combination of set fields
        ///    does not match one of the eight defined XML Schema builtin
        ///    date/time datatypes.
        /// </exception>
        /// <returns>
        /// One of the following class constants:
        ///   <see cref="DatatypeConstants.DATETIME"/>,
        ///   <see cref="DatatypeConstants.TIME"/>,
        ///   <see cref="DatatypeConstants.DATE"/>,
        ///   <see cref="DatatypeConstants.GYEARMONTH"/>,
        ///   <see cref="DatatypeConstants.GMONTHDAY"/>,
        ///   <see cref="DatatypeConstants.GYEAR"/>,
        ///   <see cref="DatatypeConstants.GMONTH"/> or
        ///   <see cref="DatatypeConstants.GDAY"/>.
        /// </returns>
        public override QName XMLSchemaType
        {
            get
            {

                // DATETIME
                if (year != DatatypeConstants.FIELD_UNDEFINED
                    && month != DatatypeConstants.FIELD_UNDEFINED
                    && day != DatatypeConstants.FIELD_UNDEFINED
                    && hour != DatatypeConstants.FIELD_UNDEFINED
                    && minute != DatatypeConstants.FIELD_UNDEFINED
                    && second != DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.DATETIME;
                }

                // DATE
                if (year != DatatypeConstants.FIELD_UNDEFINED
                    && month != DatatypeConstants.FIELD_UNDEFINED
                    && day != DatatypeConstants.FIELD_UNDEFINED
                    && hour == DatatypeConstants.FIELD_UNDEFINED
                    && minute == DatatypeConstants.FIELD_UNDEFINED
                    && second == DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.DATE;
                }

                // TIME
                if (year == DatatypeConstants.FIELD_UNDEFINED
                    && month == DatatypeConstants.FIELD_UNDEFINED
                    && day == DatatypeConstants.FIELD_UNDEFINED
                    && hour != DatatypeConstants.FIELD_UNDEFINED
                    && minute != DatatypeConstants.FIELD_UNDEFINED
                    && second != DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.TIME;
                }


                // GYEARMONTH
                if (year != DatatypeConstants.FIELD_UNDEFINED
                    && month != DatatypeConstants.FIELD_UNDEFINED
                    && day == DatatypeConstants.FIELD_UNDEFINED
                    && hour == DatatypeConstants.FIELD_UNDEFINED
                    && minute == DatatypeConstants.FIELD_UNDEFINED
                    && second == DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.GYEARMONTH;
                }

                // GMONTHDAY
                if (year == DatatypeConstants.FIELD_UNDEFINED
                    && month != DatatypeConstants.FIELD_UNDEFINED
                    && day != DatatypeConstants.FIELD_UNDEFINED
                    && hour == DatatypeConstants.FIELD_UNDEFINED
                    && minute == DatatypeConstants.FIELD_UNDEFINED
                    && second == DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.GMONTHDAY;
                }

                // GYEAR
                if (year != DatatypeConstants.FIELD_UNDEFINED
                    && month == DatatypeConstants.FIELD_UNDEFINED
                    && day == DatatypeConstants.FIELD_UNDEFINED
                    && hour == DatatypeConstants.FIELD_UNDEFINED
                    && minute == DatatypeConstants.FIELD_UNDEFINED
                    && second == DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.GYEAR;
                }

                // GMONTH
                if (year == DatatypeConstants.FIELD_UNDEFINED
                    && month != DatatypeConstants.FIELD_UNDEFINED
                    && day == DatatypeConstants.FIELD_UNDEFINED
                    && hour == DatatypeConstants.FIELD_UNDEFINED
                    && minute == DatatypeConstants.FIELD_UNDEFINED
                    && second == DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.GMONTH;
                }

                // GDAY
                if (year == DatatypeConstants.FIELD_UNDEFINED
                    && month == DatatypeConstants.FIELD_UNDEFINED
                    && day != DatatypeConstants.FIELD_UNDEFINED
                    && hour == DatatypeConstants.FIELD_UNDEFINED
                    && minute == DatatypeConstants.FIELD_UNDEFINED
                    && second == DatatypeConstants.FIELD_UNDEFINED) {
                    return DatatypeConstants.GDAY;
                }

                // unknown
                throw new InvalidOperationException(
                    this.GetType().Name
                    + "#getXMLSchemaType() :"
                    + DatatypeMessageFormatter.FormatMessage(null, "InvalidXGCFields", null)
                );
            }
        }

        /// <summary>Validate instance by <c>getXMLSchemaType()</c> constraints.</summary>
        /// <returns>true if data values are valid.</returns>
        public override bool IsValid
        {
            get
            {
                // since setters do not allow for invalid values,
                // (except for exceptional case of year field of zero),
                // no need to check for anything except for constraints
                // between fields.

                // check if days in month is valid. Can be dependent on leap year.
                if (month != DatatypeConstants.FIELD_UNDEFINED && day != DatatypeConstants.FIELD_UNDEFINED) {
                    if (year != DatatypeConstants.FIELD_UNDEFINED) {
                        if (eon == null) {
                            if (day > MaximumDayInMonthFor(year, month)) {
                                return false;
                            }
                        }
                        else if (day > MaximumDayInMonthFor(EonAndYear, month)) {
                            return false;
                        }
                    }
                    // Use 2000 as a default since it's a leap year.
                    else if (day > MaximumDayInMonthFor(2000, month)) {
                        return false;
                    }
                }

                // http://www.w3.org/2001/05/xmlschema-errata#e2-45
                if (hour == 24 && (minute != 0 || second != 0 ||
                        (fractionalSecond != null && fractionalSecond.CompareTo(DECIMAL_ZERO) != 0))) {
                    return false;
                }

                // XML Schema 1.0 specification defines year value of zero as
                // invalid. Allow this class to set year field to zero
                // since XML Schema 1.0 errata states that lexical zero will
                // be allowed in next version and treated as 1 B.C.E.
                if (eon == null && year == 0) {
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Add <c>duration</c> to this instance.<\p>
        ///
        /// The computation is specified in
        /// <a href="http://www.w3.org/TR/xmlschema-2/#adding-durations-to-dateTimes">XML Schema 1.0 Part 2, Appendix E,
        /// <i>Adding durations to dateTimes</i>></a>.
        /// <a href="#datetimefieldsmapping">date/time field mapping table</a>
        /// defines the mapping from XML Schema 1.0 <c>dateTime</c> fields
        /// to this class' representation of those fields.
        /// </summary>
        /// <param name="duration">Duration to add to this <c>XMLGregorianCalendar</c>.</param>
        /// <exception cref="NullReferenceException">when <c>duration</c> parameter is <c>null</c>.</exception>
        public override void Add(Duration duration)
        {

            /*
             * Extracted from
             * http://www.w3.org/TR/xmlschema-2/#adding-durations-to-dateTimes
             * to ensure implemented properly. See spec for definitions of methods
             * used in algorithm.
             *
             * Given a dateTime S and a duration D, specifies how to compute a
             * dateTime E where E is the end of the time period with start S and
             * duration D i.e. E = S + D.
             *
             * The following is the precise specification.
             * These steps must be followed in the same order.
             * If a field in D is not specified, it is treated as if it were zero.
             * If a field in S is not specified, it is treated in the calculation
             * as if it were the minimum allowed value in that field, however,
             * after the calculation is concluded, the corresponding field in
             * E is removed (set to unspecified).
             *
             * Months (may be modified additionally below)
             *  temp := S[month] + D[month]
             *  E[month] := modulo(temp, 1, 13)
             *  carry := fQuotient(temp, 1, 13)
             */

            bool[] fieldUndefined= {
                    false,
                    false,
                    false,
                    false,
                    false,
                    false
            };

            int signum = duration.Sign;

            int startMonth = Month;
            if (startMonth == DatatypeConstants.FIELD_UNDEFINED) {
                startMonth = MIN_FIELD_VALUE[MONTH];
                fieldUndefined[MONTH] = true;
            }

            BigInteger? dMonths = Sanitize(duration.GetField(DatatypeConstants.MONTHS), signum);
            BigInteger? temp = new BigInteger((long) startMonth).Add(dMonths);
            Month = temp.Subtract(BigInteger.One).Mod(TWELVE).IntValue() + 1;
            BigInteger? carry =
                new BigDecimal(temp.Subtract(BigInteger.One)).Divide(new BigDecimal(TWELVE), BigDecimal.ROUND_FLOOR).ToBigInteger();

            /* Years (may be modified additionally below)
             *  E[year] := S[year] + D[year] + carry
             */
            BigInteger? startYear = EonAndYear;
            if (startYear == null) {
                fieldUndefined[YEAR] = true;
                startYear = BigInteger.Zero;
            }
            BigInteger? dYears = Sanitize(duration.GetField(DatatypeConstants.YEARS), signum);
            BigInteger? endYear = startYear.Add(dYears).Add(carry);
            SetYear(endYear);

            /* Zone
             *  E[zone] := S[zone]
             *
             * no-op since adding to this, not to a new end point.
             */

            /* Seconds
             *  temp := S[second] + D[second]
             *  E[second] := modulo(temp, 60)
             *  carry := fQuotient(temp, 60)
             */
            BigDecimal startSeconds;
            if (Second == DatatypeConstants.FIELD_UNDEFINED) {
                fieldUndefined[SECOND] = true;
                startSeconds = DECIMAL_ZERO;
            }
            else {
                // seconds + fractionalSeconds
                startSeconds = GetSeconds();
            }

            // Duration seconds is SECONDS + FRACTIONALSECONDS.
            BigDecimal dSeconds = DurationImpl.Sanitize((BigDecimal) duration.GetField(DatatypeConstants.SECONDS), signum);
            BigDecimal tempBD = startSeconds.Add(dSeconds);
            BigDecimal fQuotient =
                new BigDecimal(new BigDecimal(tempBD.ToBigInteger()).Divide(DECIMAL_SIXTY, BigDecimal.ROUND_FLOOR).ToBigInteger());
            BigDecimal endSeconds = tempBD.Subtract(fQuotient.Multiply(DECIMAL_SIXTY));

            carry = fQuotient.ToBigInteger();
            Second = endSeconds.IntValue();
            BigDecimal tempFracSeconds = endSeconds.Subtract(new BigDecimal(new BigInteger((long) Second)));
            if (tempFracSeconds.CompareTo(DECIMAL_ZERO) < 0) {
                FractionalSecond = DECIMAL_ONE.Add(tempFracSeconds);
                if (Second == 0) {
                    Second = 59;
                    carry = carry.Subtract(BigInteger.One);
                }
                else {
                    Second = Second - 1;
                }
            }
            else {
                FractionalSecond = tempFracSeconds;
            }

            /* Minutes
             *  temp := S[minute] + D[minute] + carry
             *  E[minute] := modulo(temp, 60)
             *  carry := fQuotient(temp, 60)
             */
            int startMinutes = Minute;
            if (startMinutes == DatatypeConstants.FIELD_UNDEFINED) {
                fieldUndefined[MINUTE] = true;
                startMinutes = MIN_FIELD_VALUE[MINUTE];
            }
            BigInteger? dMinutes = Sanitize(duration.GetField(DatatypeConstants.MINUTES), signum);

            temp = new BigInteger(startMinutes).Add(dMinutes).Add(carry);
            Minute = temp.Mod(SIXTY).IntValue();
            carry = new BigDecimal(temp).Divide(DECIMAL_SIXTY, BigDecimal.ROUND_FLOOR).ToBigInteger();

            /* Hours
             *  temp := S[hour] + D[hour] + carry
             *  E[hour] := modulo(temp, 24)
             *  carry := fQuotient(temp, 24)
             */
            int startHours = Hour;
            if (startHours == DatatypeConstants.FIELD_UNDEFINED) {
                fieldUndefined[HOUR] = true;
                startHours = MIN_FIELD_VALUE[HOUR];
            }
            BigInteger? dHours = Sanitize(duration.GetField(DatatypeConstants.HOURS), signum);

            temp = new BigInteger(startHours).Add(dHours).Add(carry);
            Hour = temp.Mod(TWENTY_FOUR).IntValue();
            carry = new BigDecimal(temp).Divide(new BigDecimal(TWENTY_FOUR), BigDecimal.ROUND_FLOOR).ToBigInteger();

            /* Days
             *  if S[day] > maximumDayInMonthFor(E[year], E[month])
             *       + tempDays := maximumDayInMonthFor(E[year], E[month])
             *  else if S[day] < 1
             *       + tempDays := 1
             *  else
             *       + tempDays := S[day]
             *  E[day] := tempDays + D[day] + carry
             *  START LOOP
             *       + IF E[day] < 1
             *             # E[day] := E[day] +
             *                 maximumDayInMonthFor(E[year], E[month] - 1)
             *             # carry := -1
             *       + ELSE IF E[day] > maximumDayInMonthFor(E[year], E[month])
             *             # E[day] :=
             *                    E[day] - maximumDayInMonthFor(E[year], E[month])
             *             # carry := 1
             *       + ELSE EXIT LOOP
             *       + temp := E[month] + carry
             *       + E[month] := modulo(temp, 1, 13)
             *       + E[year] := E[year] + fQuotient(temp, 1, 13)
             *       + GOTO START LOOP
             */
            BigInteger? tempDays;
            int startDay = Day;
            if (startDay == DatatypeConstants.FIELD_UNDEFINED) {
                fieldUndefined[DAY] = true;
                startDay = MIN_FIELD_VALUE[DAY];
            }
            BigInteger? dDays = Sanitize(duration.GetField(DatatypeConstants.DAYS), signum);
            int maxDayInMonth = MaximumDayInMonthFor(EonAndYear, Month);
            if (startDay > maxDayInMonth) {
                tempDays =  new BigInteger(maxDayInMonth);
            }
            else if (startDay < 1) {
                tempDays = BigInteger.One;
            }
            else {
                tempDays = new BigInteger(startDay);
            }
            BigInteger? endDays = tempDays.Add(dDays).Add(carry);
            int monthCarry;
            int intTemp;
            while (true) {
                if (endDays.CompareTo(BigInteger.One) < 0) {
                    // calculate days in previous month, watch for month roll over
                    BigInteger? mdimf = null;
                    if (month >= 2) {
                        mdimf = new BigInteger(MaximumDayInMonthFor(EonAndYear, Month - 1));
                    }
                    else {
                        // roll over to December of previous year
                        mdimf = new BigInteger(MaximumDayInMonthFor(EonAndYear.Subtract(new BigInteger((long) 1)), 12));
                    }
                    endDays = endDays.Add(mdimf);
                    monthCarry = -1;
                }
                else if (endDays.CompareTo(new BigInteger(MaximumDayInMonthFor(EonAndYear, Month))) > 0) {
                    endDays = endDays.Add(new BigInteger(-MaximumDayInMonthFor(EonAndYear, Month)));
                    monthCarry = 1;
                }
                else {
                    break;
                }

                intTemp = Month + monthCarry;
                int endMonth = (intTemp - 1) % (13 - 1);
                int quotient;
                if (endMonth < 0) {
                    endMonth = (13 - 1) + endMonth + 1;
                    quotient = BigDecimal.ValueOf(intTemp - 1).Divide(new BigDecimal(TWELVE), BigDecimal.ROUND_UP).IntValue();
                }
                else {
                    quotient = (intTemp - 1) / (13 - 1);
                    endMonth += 1;
                }
                Month = endMonth;
                if (quotient != 0)  {
                    SetYear(EonAndYear.Add(new BigInteger(quotient)));
                }
            }
            Day = endDays.IntValue();

            // set fields that where undefined before this addition, back to undefined.
            for (int i = YEAR; i <= SECOND; i++) {
                if (fieldUndefined[i]) {
                    switch (i) {
                        case YEAR:
                            Year = DatatypeConstants.FIELD_UNDEFINED;
                            break;
                        case MONTH:
                            Month = DatatypeConstants.FIELD_UNDEFINED;
                            break;
                        case DAY:
                            Day = DatatypeConstants.FIELD_UNDEFINED;
                            break;
                        case HOUR:
                            Hour = DatatypeConstants.FIELD_UNDEFINED;
                            break;
                        case MINUTE:
                            Minute = DatatypeConstants.FIELD_UNDEFINED;
                            break;
                        case SECOND:
                            Second = DatatypeConstants.FIELD_UNDEFINED;
                            FractionalSecond = null;
                            break;
                    }
                }
            }
        }

        private static readonly BigInteger? FOUR = new BigInteger(4);

        private static readonly BigInteger? HUNDRED = new BigInteger(100);

        private static readonly BigInteger? FOUR_HUNDRED = new BigInteger(400);

        private static readonly BigInteger? SIXTY = new BigInteger(60);

        private static readonly BigInteger? TWENTY_FOUR = new BigInteger(24);

        private static readonly BigInteger? TWELVE = new BigInteger(12);

        private static readonly BigDecimal DECIMAL_ZERO = BigDecimal.ValueOf(0);

        private static readonly BigDecimal DECIMAL_ONE = BigDecimal.ValueOf(1);

        private static readonly BigDecimal DECIMAL_SIXTY = BigDecimal.ValueOf(60);

        private class DaysInMonth
        {
            internal static readonly int[] table = { 0,  // XML Schema months start at 1.
            31, 28, 31, 30, 31, 30,
            31, 31, 30, 31, 30, 31};
        }

        private static int MaximumDayInMonthFor(BigInteger? year, int month)
        {
            if (month != DatatypeConstants.FEBRUARY) {
                return DaysInMonth.table[month];
            }
            else {
                if (year.Mod(FOUR_HUNDRED).Equals(BigInteger.Zero) ||
                        (!year.Mod(HUNDRED).Equals(BigInteger.Zero) &&
                                year.Mod(FOUR).Equals(BigInteger.Zero))) {
                    // is a leap year.
                    return 29;
                }
                else {
                    return DaysInMonth.table[month];
                }
            }
        }

        private static int MaximumDayInMonthFor(int year, int month)
        {
            if (month != DatatypeConstants.FEBRUARY) {
                return DaysInMonth.table[month];
            }
            else {
                if ( ((year %400) == 0) ||
                        ( ((year % 100) != 0) && ((year % 4) == 0))) {
                    // is a leap year.
                    return 29;
                }
                else {
                    return DaysInMonth.table[DatatypeConstants.FEBRUARY];
                }
            }
        }

        /// <summary>
        /// Convert <c>this</c> to <c>java.util.GregorianCalendar</c>.
        ///
        /// When <c>this</c> instance has an undefined field, this
        /// conversion relies on the <c>java.util.GregorianCalendar</c> default
        /// for its corresponding field. A notable difference between
        /// XML Schema 1.0 date/time datatypes and <c>java.util.GregorianCalendar</c>
        /// is that Timezone value is optional for date/time datatypes and it is
        /// a required field for <c>java.util.GregorianCalendar</c>. See javadoc
        /// for <c>java.util.TimeZone.getDefault()</c> on how the default
        /// is determined. To explicitly specify the <c>TimeZone</c>
        /// instance, see
        /// <see cref="ToGregorianCalendar(TimeZone,">Locale, XMLGregorianCalendar)</see>.
        ///
        /// <table border="1">
        ///   <thead>
        ///     <tr>
        ///       <th colspan="2">
        ///          Field by Field Conversion from this class to
        ///          <c>java.util.GregorianCalendar</c>
        ///       </th>
        ///     </tr>
        ///   </thead>
        ///   <tbody>
        ///     <tr>
        ///        <th><c>java.util.GregorianCalendar</c> field</th>
        ///        <th><c>javax.xml.datatype.XMLGregorianCalendar</c> field</th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>ERA</c></th>
        ///       <th><see cref="EonAndYear"/><c>.signum() < 0 ? GregorianCalendar.BC : GregorianCalendar.AD</c></th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>YEAR</c></th>
        ///       <th><see cref="EonAndYear"/><c>.abs().intValue()</c><i>*</i></th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>MONTH</c></th>
        ///       <th><see cref="Month"/><c> - 1</c></th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>DAY_OF_MONTH</c></th>
        ///       <th><see cref="Day"/></th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>AM_PM</c></th>
        ///       <th><see cref="Hour"/> < 12 : Calendar.AM : Calendar.PM</th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>HOUR_OF_DAY</c></th>
        ///       <th><see cref="Hour"/></th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>MINUTE</c></th>
        ///       <th><see cref="Minute"/></th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>SECOND</c></th>
        ///       <th><see cref="Second"/></th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>MILLISECOND</c></th>
        ///       <th>get millisecond order from <see cref="FractionalSecond"/><i>*</i> </th>
        ///     </tr>
        ///     <tr>
        ///       <th><c>GregorianCalendar.setTimeZone(TimeZone)</c></th>
        ///       <th><see cref="Timezone"/> formatted into Custom timezone id</th>
        ///     </tr>
        ///   </tbody>
        /// </table>
        /// <i>*</i> designates possible loss of precision during the conversion due
        /// to source datatype having higer precison than target datatype.
        ///
        /// To ensure consistency in conversion implementations, the new
        /// <c>GregorianCalendar</c> should be instantiated in following
        /// manner.
        /// <ul>
        ///   <li>Using <c>timeZone</c> value as defined above, create a new
        /// <c>java.util.GregorianCalendar(timeZone,Locale.getDefault())</c>.
        ///   </li>
        ///   <li>Initialize all GregorianCalendar fields by calling {(@link GegorianCalendar#clear()}.</li>
        ///   <li>Obtain a pure Gregorian Calendar by invoking
        ///   <c>GregorianCalendar.setGregorianChange(
        ///   new Date(Long.MIN_VALUE))</c>.</li>
        ///   <li>Its fields ERA, YEAR, MONTH, DAY_OF_MONTH, HOUR_OF_DAY,
        ///       MINUTE, SECOND and MILLISECOND are set using the method
        ///       <c>Calendar.set(int,int)</c></li>
        /// </ul>
        ///
        /// </summary>
        /// <seealso cref="ToGregorianCalendar"/>
        public override JavaGregorianCalendar ToGregorianCalendar()
        {

            JavaGregorianCalendar result = null;
            int DEFAULT_TIMEZONE_OFFSET = DatatypeConstants.FIELD_UNDEFINED;
            JavaTimeZone tz = GetTimeZone(DEFAULT_TIMEZONE_OFFSET);
            CultureInfo locale = CultureInfo.CurrentCulture;

            result = new JavaGregorianCalendar(tz, locale);
            result.Clear();
            result.SetGregorianChange(PURE_GREGORIAN_CHANGE);

            // if year( and eon) are undefined, leave default Calendar values
            if (year != DatatypeConstants.FIELD_UNDEFINED) {
                if (eon == null) {
                    result.Set(JavaCalendar.ERA, year < 0 ? JavaGregorianCalendar.BC : JavaGregorianCalendar.AD);
                    result.Set(JavaCalendar.YEAR, Math.Abs(year));
                }
                else {
                    BigInteger? eonAndYear = EonAndYear;
                    result.Set(JavaCalendar.ERA, eonAndYear.Signum() == -1 ? JavaGregorianCalendar.BC : JavaGregorianCalendar.AD);
                    result.Set(JavaCalendar.YEAR, eonAndYear.Abs().IntValue());
                }
            }

            // only set month if it is set
            if (month != DatatypeConstants.FIELD_UNDEFINED) {
                // Calendar.MONTH is zero based while XMLGregorianCalendar month field is not.
                result.Set(JavaCalendar.MONTH, month  - 1);
            }

            // only set day if it is set
            if (day != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.DAY_OF_MONTH, day);
            }

            // only set hour if it is set
            if (hour != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.HOUR_OF_DAY, hour);
            }

            // only set minute if it is set
            if (minute != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.MINUTE, minute);
            }

            // only set second if it is set
            if (second != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.SECOND, second);
            }

            // only set millisend if it is set
            if (fractionalSecond != null) {
                result.Set(JavaCalendar.MILLISECOND, Millisecond);
            }

            return result;
        }

        /// <summary>
        /// Convert <c>this</c> along with provided parameters
        /// to <c>java.util.GregorianCalendar</c> instance.
        ///
        ///  Since XML Schema 1.0 date/time datetypes has no concept of
        /// timezone ids or daylight savings timezone ids, this conversion operation
        /// allows the user to explicitly specify one with
        /// <c>timezone</c> parameter.
        ///
        /// To compute the return value's <c>TimeZone</c> field,
        /// <ul>
        /// <li>when parameter <c>timeZone</c> is non-null,
        /// it is the timezone field.</li>
        /// <li>else when <c>this.getTimezone() != DatatypeConstants.FIELD_UNDEFINED</c>,
        /// create a <c>java.util.TimeZone</c> with a custom timezone id
        /// using the <c>this.getTimezone()</c>.</li>
        /// <li>else when <c>defaults.getTimezone() != DatatypeConstants.FIELD_UNDEFINED</c>,
        /// create a <c>java.util.TimeZone</c> with a custom timezone id
        /// using <c>defaults.getTimezone()</c>.</li>
        /// <li>else use the <c>GregorianCalendar</c> default timezone value
        /// for the host is definedas specified by
        /// <c>java.util.TimeZone.getDefault()</c>.</li>
        ///
        /// To ensure consistency in conversion implementations, the new
        /// <c>GregorianCalendar</c> should be instantiated in following
        /// manner.
        /// <ul>
        ///   <li>Create a new <c>java.util.GregorianCalendar(TimeZone,
        ///       Locale)</c> with TimeZone set as specified above and the
        ///       <c>Locale</c> parameter.
        ///   </li>
        ///   <li>Initialize all GregorianCalendar fields by calling {(@link GegorianCalendar#clear()}.</li>
        ///   <li>Obtain a pure Gregorian Calendar by invoking
        ///   <c>GregorianCalendar.setGregorianChange(
        ///   new Date(Long.MIN_VALUE))</c>.</li>
        ///   <li>Its fields ERA, YEAR, MONTH, DAY_OF_MONTH, HOUR_OF_DAY,
        ///       MINUTE, SECOND and MILLISECOND are set using the method
        ///       <c>Calendar.set(int,int)</c></li>
        /// </ul>
        /// </summary>
        /// <param name="timezone">provide Timezone. <c>null</c> is a legal value.</param>
        /// <param name="aLocale">
        /// provide explicit Locale. Use default GregorianCalendar locale if
        ///                 value is <c>null</c>.
        /// </param>
        /// <param name="defaults">
        /// provide default field values to use when corresponding
        ///                 field for this instance is DatatypeConstants.FIELD_UNDEFINED or null.
        ///                 If <c>defaults</c>is <c>null</c> or a field
        ///                 within the specified <c>defaults</c> is undefined,
        ///                 just use <c>java.util.GregorianCalendar</c> defaults.
        /// </param>
        /// <returns>a java.util.GregorianCalendar conversion of this instance.</returns>
        /// <seealso cref="LEAP_YEAR_DEFAULT"/>
        public override JavaGregorianCalendar ToGregorianCalendar(JavaTimeZone timezone, CultureInfo aLocale, XMLGregorianCalendar defaults)
        {
            JavaGregorianCalendar result = null;
            JavaTimeZone tz = timezone;
            if (tz == null) {
                int defaultZoneoffset = DatatypeConstants.FIELD_UNDEFINED;
                if (defaults != null) {
                    defaultZoneoffset = defaults.Timezone;
                }
                tz = GetTimeZone(defaultZoneoffset);
            }
            if (aLocale == null) {
                aLocale = CultureInfo.CurrentCulture;
            }
            result = new JavaGregorianCalendar(tz, aLocale);
            result.Clear();
            result.SetGregorianChange(PURE_GREGORIAN_CHANGE);

            // if year( and eon) are undefined, leave default Calendar values
            if (year != DatatypeConstants.FIELD_UNDEFINED) {
                if (eon == null) {
                    result.Set(JavaCalendar.ERA, year < 0 ? JavaGregorianCalendar.BC : JavaGregorianCalendar.AD);
                    result.Set(JavaCalendar.YEAR, Math.Abs(year));
                }
                else {
                    BigInteger? eonAndYear = EonAndYear;
                    result.Set(JavaCalendar.ERA, eonAndYear.Signum() == -1 ? JavaGregorianCalendar.BC : JavaGregorianCalendar.AD);
                    result.Set(JavaCalendar.YEAR, eonAndYear.Abs().IntValue());
                }
            }
            else {
                // use default if set
                if (defaults != null) {
                    int defaultYear = defaults.Year;
                    if (defaultYear != DatatypeConstants.FIELD_UNDEFINED) {
                        if (defaults.Eon == null) {
                            result.Set(JavaCalendar.ERA, defaultYear < 0 ? JavaGregorianCalendar.BC : JavaGregorianCalendar.AD);
                            result.Set(JavaCalendar.YEAR, Math.Abs(defaultYear));
                        }
                        else {
                            BigInteger? defaultEonAndYear = defaults.EonAndYear;
                            result.Set(JavaCalendar.ERA, defaultEonAndYear.Signum() == -1 ? JavaGregorianCalendar.BC : JavaGregorianCalendar.AD);
                            result.Set(JavaCalendar.YEAR, defaultEonAndYear.Abs().IntValue());
                        }
                    }
                }
            }

            // only set month if it is set
            if (month != DatatypeConstants.FIELD_UNDEFINED) {
                // Calendar.MONTH is zero based while XMLGregorianCalendar month field is not.
                result.Set(JavaCalendar.MONTH, month  - 1);
            }
            else {
                // use default if set
                int defaultMonth = (defaults != null) ? defaults.Month : DatatypeConstants.FIELD_UNDEFINED;
                if (defaultMonth != DatatypeConstants.FIELD_UNDEFINED) {
                    // Calendar.MONTH is zero based while XMLGregorianCalendar month field is not.
                    result.Set(JavaCalendar.MONTH, defaultMonth  - 1);
                }
            }

            // only set day if it is set
            if (day != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.DAY_OF_MONTH, day);
            }
            else {
                // use default if set
                int defaultDay = (defaults != null) ? defaults.Day : DatatypeConstants.FIELD_UNDEFINED;
                if (defaultDay != DatatypeConstants.FIELD_UNDEFINED) {
                    result.Set(JavaCalendar.DAY_OF_MONTH, defaultDay);
                }
            }

            // only set hour if it is set
            if (hour != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.HOUR_OF_DAY, hour);
            }
            else {
                // use default if set
                int defaultHour = (defaults != null) ? defaults.Hour : DatatypeConstants.FIELD_UNDEFINED;
                if (defaultHour != DatatypeConstants.FIELD_UNDEFINED) {
                    result.Set(JavaCalendar.HOUR_OF_DAY, defaultHour);
                }
            }

            // only set minute if it is set
            if (minute != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.MINUTE, minute);
            }
            else {
                // use default if set
                int defaultMinute = (defaults != null) ? defaults.Minute : DatatypeConstants.FIELD_UNDEFINED;
                if (defaultMinute != DatatypeConstants.FIELD_UNDEFINED) {
                    result.Set(JavaCalendar.MINUTE, defaultMinute);
                }
            }

            // only set second if it is set
            if (second != DatatypeConstants.FIELD_UNDEFINED) {
                result.Set(JavaCalendar.SECOND, second);
            }
            else {
                // use default if set
                int defaultSecond = (defaults != null) ? defaults.Second : DatatypeConstants.FIELD_UNDEFINED;
                if (defaultSecond != DatatypeConstants.FIELD_UNDEFINED) {
                    result.Set(JavaCalendar.SECOND, defaultSecond);
                }
            }

            // only set millisend if it is set
            if (fractionalSecond != null) {
                result.Set(JavaCalendar.MILLISECOND, Millisecond);
            }
            else {
                // use default if set
                BigDecimal defaultFractionalSecond = (defaults != null) ? defaults.FractionalSecond : null;
                if (defaultFractionalSecond != null) {
                    result.Set(JavaCalendar.MILLISECOND, defaults.Millisecond);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns a <c>java.util.TimeZone</c> for this class.
        ///
        /// If timezone field is defined for this instance,
        /// returns TimeZone initialized with custom timezone id
        /// of zoneoffset. If timezone field is undefined,
        /// try the defaultZoneoffset that was passed in.
        /// If defaultZoneoffset is DatatypeConstants.FIELD_UNDEFINED, return
        /// default timezone for this host.
        /// (Same default as java.util.GregorianCalendar).
        /// </summary>
        /// <param name="defaultZoneoffset">
        /// default zoneoffset if this zoneoffset is
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        /// </param>
        /// <returns>TimeZone for this.</returns>
        public override JavaTimeZone GetTimeZone(int defaultZoneoffset)
        {
            JavaTimeZone result = null;
            int zoneoffset = Timezone;

            if (zoneoffset == DatatypeConstants.FIELD_UNDEFINED) {
                zoneoffset = defaultZoneoffset;
            }
            if (zoneoffset == DatatypeConstants.FIELD_UNDEFINED) {
                result = JavaTimeZone.GetDefault();
            }
            else {
                // zoneoffset is in minutes. Convert to custom timezone id format.
                char sign = zoneoffset < 0 ? '-' : '+';
                if (sign == '-') {
                    zoneoffset = -zoneoffset;
                }
                int hour = zoneoffset / 60;
                int minutes = zoneoffset - (hour * 60);

                // Javadoc for java.util.TimeZone documents max length
                // for customTimezoneId is 8 when optional ':' is not used.
                // Format is
                // "GMT" ('-'|''+') (digit digit?) (digit digit)?
                //                   hour          minutes
                StringBuilder customTimezoneId = new StringBuilder(8);
                customTimezoneId.Append("GMT");
                customTimezoneId.Append(sign);
                customTimezoneId.Append(hour);
                if (minutes != 0) {
                    if (minutes < 10) {
                        customTimezoneId.Append('0');
                    }
                    customTimezoneId.Append(minutes);
                }
                result = JavaTimeZone.GetTimeZone(customTimezoneId.ToString());
            }
            return result;
        }

        /// <summary>Creates and returns a copy of this object.</summary>
        /// <returns>copy of this <c>Object</c></returns>
        public override object Clone()
        {
             // Both this.eon and this.fractionalSecond are instances
             // of immutable classes, so they do not need to be cloned.
            return new XMLGregorianCalendarImpl(EonAndYear,
                             this.month, this.day,
                 this.hour, this.minute, this.second,
                 this.fractionalSecond,
                 this.timezone);
        }

        /// <summary>
        /// Unset all fields to undefined.
        ///
        /// Set all int fields to <see cref="DatatypeConstants.FIELD_UNDEFINED"/> and reference fields
        /// to null.
        /// </summary>
        public override void Clear()
        {
            eon = null;
            year = DatatypeConstants.FIELD_UNDEFINED;
            month = DatatypeConstants.FIELD_UNDEFINED;
            day = DatatypeConstants.FIELD_UNDEFINED;
            timezone = DatatypeConstants.FIELD_UNDEFINED;  // in minutes
            hour = DatatypeConstants.FIELD_UNDEFINED;
            minute = DatatypeConstants.FIELD_UNDEFINED;
            second = DatatypeConstants.FIELD_UNDEFINED;
            fractionalSecond = null;
        }

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private sealed class Parser
        {
            private readonly XMLGregorianCalendarImpl outer;

            private readonly string format;

            private readonly string value;

            private readonly int flen;

            private readonly int vlen;

            private int fidx;

            private int vidx;

            internal Parser(XMLGregorianCalendarImpl outer, string format, string value)
            {
                this.outer = outer;
                this.format = format;
                this.value = value;
                this.flen = format.Length;
                this.vlen = value.Length;
            }

            /// <summary>
            /// Parse a formated <c>String</c> into an <c>XMLGregorianCalendar</c>.
            ///
            /// If <c>String</c> is not formated as a legal <c>XMLGregorianCalendar</c> value,
            /// an <c>IllegalArgumentException</c> is thrown.
            /// </summary>
            /// <exception cref="ArgumentException">If <c>String</c> is not formated as a legal <c>XMLGregorianCalendar</c> value.</exception>
            public void Parse()
            {
                while (fidx < flen) {
                    char fch = format[fidx++];

                    if (fch != '%') { // not a meta character
                        Skip(fch);
                        continue;
                    }

                    // seen meta character. we don't do error check against the format
                    switch (format[fidx++]) {
                        case 'Y' : // year
                            ParseYear();
                            break;

                        case 'M' : // month
                            outer.Month = ParseInt(2, 2);
                            break;

                        case 'D' : // days
                            outer.Day = ParseInt(2, 2);
                            break;

                        case 'h' : // hours
                            outer.Hour = ParseInt(2, 2);
                            break;

                        case 'm' : // minutes
                            outer.Minute = ParseInt(2, 2);
                            break;

                        case 's' : // parse seconds.
                            outer.Second = ParseInt(2, 2);

                            if (Peek() == '.') {
                                outer.FractionalSecond = ParseBigDecimal();
                            }
                            break;

                        case 'z' : // time zone. missing, 'Z', or [+-]nn:nn
                            char vch = Peek();
                            if (vch == 'Z') {
                                vidx++;
                                outer.Timezone = 0;
                            }
                            else if (vch == '+' || vch == '-') {
                                vidx++;
                                int h = ParseInt(2, 2);
                                Skip(':');
                                int m = ParseInt(2, 2);
                                outer.Timezone = (h * 60 + m) * (vch == '+' ? 1 : -1);
                            }
                            break;

                        default :
                            // illegal meta character. impossible.
                            throw new InvalidOperationException();
                    }
                }

                if (vidx != vlen) {
                    // some tokens are left in the input
                    throw new ArgumentException(value); //,vidx);
                }
            }

            private char Peek()
            {
                if (vidx == vlen) {
                    return unchecked((char) -1);
                }
                return value[vidx];
            }

            private char Read()
            {
                if (vidx == vlen) {
                    throw new ArgumentException(value); //,vidx);
                }
                return value[vidx++];
            }

            private void Skip(char ch)
            {
                if (Read() != ch) {
                    throw new ArgumentException(value); //,vidx-1);
                }
            }

            private void ParseYear()
            {
                int vstart = vidx;
                int sign = 0;

                // skip leading negative, if it exists
                if (Peek() == '-') {
                    vidx++;
                    sign = 1;
                }
                while (IsDigit(Peek())) {
                    vidx++;
                }
                int digits = vidx - vstart - sign;
                if (digits < 4) {
                    // we are expecting more digits
                    throw new ArgumentException(value); //,vidx);
                }
                string yearString = value.Substring(vstart, vidx - vstart);
                if (digits < 10) {
                    outer.Year = JavaInteger.ParseInt(yearString);
                }
                else {
                    outer.SetYear(JavaBigInteger.Parse(yearString));
                }
            }

            private int ParseInt(int minDigits, int maxDigits)
            {
                int vstart = vidx;
                while (IsDigit(Peek()) && (vidx - vstart) < maxDigits) {
                    vidx++;
                }
                if ((vidx - vstart) < minDigits) {
                    // we are expecting more digits
                    throw new ArgumentException(value); //,vidx);
                }

                // NumberFormatException is IllegalArgumentException
                //           try {
                return JavaInteger.ParseInt(value.Substring(vstart, vidx - vstart));
                //            } catch( NumberFormatException e ) {
                //                // if the value is too long for int, NumberFormatException is thrown
                //                throw new IllegalArgumentException(value,vstart);
                //            }
            }

            private BigDecimal ParseBigDecimal()
            {
                int vstart = vidx;

                if (Peek() == '.') {
                    vidx++;
                } else {
                    throw new ArgumentException(value);
                }
                while (IsDigit(Peek())) {
                    vidx++;
                }
                return new BigDecimal(value.Substring(vstart, vidx - vstart));
            }
        }

        private static bool IsDigit(char ch)
        {
            return '0' <= ch && ch <= '9';
        }

        private string Format(string format)
        {
            StringBuilder buf = new StringBuilder();
            int fidx=0,flen=format.Length;

            while(fidx<flen) {
                char fch = format[fidx++];
                if(fch!='%') {// not a meta char
                    buf.Append(fch);
                    continue;
                }

                switch(format[fidx++]) {
                    case 'Y':
                        if (eon == null) {
                            int absYear = year;
                            if (absYear < 0) {
                                buf.Append('-');
                                absYear = -year;
                            }
                            PrintNumber(buf, absYear, 4);
                        }
                        else {
                            PrintNumber(buf, EonAndYear, 4);
                        }
                        break;
                    case 'M':
                        PrintNumber(buf,Month,2);
                        break;
                    case 'D':
                        PrintNumber(buf,Day,2);
                        break;
                    case 'h':
                        PrintNumber(buf,Hour,2);
                        break;
                    case 'm':
                        PrintNumber(buf,Minute,2);
                        break;
                    case 's':
                        PrintNumber(buf,Second,2);
                        if (FractionalSecond != null) {
                            string frac = ToString(FractionalSecond);
                            //skip leading zero.
                            buf.Append(frac.Substring(1, frac.Length - 1));
                        }
                        break;
                    case 'z':
                        int offset = Timezone;
                        if (offset == 0) {
                            buf.Append('Z');
                        }
                        else if (offset != DatatypeConstants.FIELD_UNDEFINED) {
                            if (offset < 0) {
                                buf.Append('-');
                                offset *= -1;
                            }
                            else {
                                buf.Append('+');
                            }
                            PrintNumber(buf,offset/60,2);
                            buf.Append(':');
                            PrintNumber(buf,offset%60,2);
                        }
                        break;
                    default:
                        throw new InvalidOperationException();  // impossible
                }
            }

            return buf.ToString();
        }

        /// <summary>Prints an integer as a String.</summary>
        /// <param name="out">The formatted string will be appended into this buffer.</param>
        /// <param name="number">The integer to be printed.</param>
        /// <param name="nDigits">
        /// The field will be printed by using at least this
        ///      number of digits. For example, 5 will be printed as "0005"
        ///      if nDigits==4.
        /// </param>
        private void PrintNumber(StringBuilder @out, int number, int nDigits)
        {
            string s = JavaString.ValueOf(number);
            for (int i = s.Length; i < nDigits; i++) {
                @out.Append('0');
            }
            @out.Append(s);
        }

        /// <summary>Prints an BigInteger as a String.</summary>
        /// <param name="out">The formatted string will be appended into this buffer.</param>
        /// <param name="number">The integer to be printed.</param>
        /// <param name="nDigits">
        /// The field will be printed by using at least this
        ///      number of digits. For example, 5 will be printed as "0005"
        ///      if nDigits==4.
        /// </param>
        private void PrintNumber(StringBuilder @out, BigInteger? number, int nDigits)
        {
            string s = number.ToString(CultureInfo.InvariantCulture);
            for (int i=s.Length; i < nDigits; i++) {
                @out.Append('0');
            }
            @out.Append(s);
        }

        /// <summary>
        /// Turns <see cref="BigDecimal"/> to a string representation.
        ///
        /// Due to a behavior change in the <see cref="BigDecimal.ToString"/>
        /// method in JDK1.5, this had to be implemented here.
        /// </summary>
        /// <param name="bd"><c>BigDecimal</c> to format as a <c>String</c></param>
        /// <returns><c>String</c> representation of <c>BigDecimal</c></returns>
        private string ToString(BigDecimal bd)
        {
            string intString = bd.UnscaledValue().ToString(CultureInfo.InvariantCulture);
            int scale = bd.Scale();

            if (scale == 0) {
                return intString;
            }

            /* Insert decimal point */
            StringBuilder buf;
            int insertionPoint = intString.Length - scale;
            if (insertionPoint == 0) { /* Point goes right before intVal */
                return "0." + intString;
            }
            else if (insertionPoint > 0) { /* Point goes inside intVal */
                buf = new StringBuilder(intString);
                buf.Insert(insertionPoint, '.');
            }
            else { /* We must insert zeros between point and intVal */
                buf = new StringBuilder(3 - insertionPoint + intString.Length);
                buf.Append("0.");
                for (int i = 0; i < -insertionPoint; i++) {
                    buf.Append('0');
                }
                buf.Append(intString);
            }
            return buf.ToString();
        }

        /// <summary>
        /// Compute <c>value*signum</c> where value==null is treated as
        /// value==0.
        /// </summary>
        /// <returns>non-null <see cref="BigInteger"/>.</returns>
        internal static BigInteger? Sanitize(object value, int signum)
        {
            if (signum == 0 || value == null) {
                return BigInteger.Zero;
            }
            return (signum <  0)? ((BigInteger)value).Negate() : (BigInteger)value;
        }

        /// <summary>
        /// <c>reset()</c> is designed to allow the reuse of existing
        /// <c>XMLGregorianCalendar</c>s thus saving resources associated
        ///  with the creation of new <c>XMLGregorianCalendar</c>s.
        /// </summary>
        public override void Reset()
        {
            eon = orig_eon;
            year = orig_year;
            month = orig_month;
            day = orig_day;
            hour = orig_hour;
            minute = orig_minute;
            second = orig_second;
            fractionalSecond = orig_fracSeconds;
            timezone = orig_timezone;
        }
    }
}
