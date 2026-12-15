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

// $Id: XMLGregorianCalendar.java 759822 2009-03-30 01:15:11Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/datatype/XMLGregorianCalendar.java, commit 12a1d295).

using System;
using System.Globalization;
using System.Numerics;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype
{
    /// <summary>
    /// Representation for W3C XML Schema 1.0 date/time datatypes.
    /// Specifically, these date/time datatypes are
    /// <a href="#DATETIME"><c>dateTime</c></a>,
    /// <a href="#TIME"><c>time</c></a>,
    /// <a href="#DATE"><c>date</c></a>,
    /// <a href="#GYEARMONTH"><c>gYearMonth</c></a>,
    /// <a href="#GMONTHDAY"><c>gMonthDay</c></a>,
    /// <a href="#GYEAR"><c>gYear</c></a>
    /// <a href="#GMONTH"><c>gMonth</c></a> and
    /// <a href="#GDAY"><c>gDay</c></a> defined in the XML Namespace
    /// <c>"http://www.w3.org/2001/XMLSchema"</c>.
    /// These datatypes are normatively defined in
    /// <a href="http://www.w3.org/TR/xmlschema-2/#dateTime">W3C XML Schema 1.0 Part 2, Section 3.2.7-14</a>.
    ///
    /// The table below defines the mapping between XML Schema 1.0
    /// date/time datatype fields and this class' fields. It also summarizes
    /// the value constraints for the date and time fields defined in
    /// <a href="http://www.w3.org/TR/xmlschema-2/#isoformats">W3C XML Schema 1.0 Part 2, Appendix D,
    /// <i>ISO 8601 Date and Time Formats</i></a>.
    ///
    /// <a name="datetimefieldsmapping"/>
    /// <table border="2" rules="all" cellpadding="2">
    ///   <thead>
    ///     <tr>
    ///       <th align="center" colspan="3">
    ///         Date/Time Datatype Field Mapping Between XML Schema 1.0 and Java Representation
    ///       </th>
    ///     </tr>
    ///   </thead>
    ///   <tbody>
    ///     <tr>
    ///       <th>XML Schema 1.0<br/>
    ///           datatype<br/>
    ///            field</th>
    ///       <th>Related<br/>XMLGregorianCalendar<br/>Accessor(s)</th>
    ///       <th>Value Range</th>
    ///     </tr>
    ///     <a name="datetimefield-year"/>
    ///     <tr>
    ///       <td> year </td>
    ///       <td> <see cref="Year"/> + <see cref="Eon"/> or<br/>
    ///            <see cref="EonAndYear"/>
    ///       </td>
    ///       <td> <c>getYear()</c> is a value between -(10^9-1) to (10^9)-1
    ///            or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.<br/>
    ///            <see cref="Eon"/> is high order year value in billion of years.<br/>
    ///            <c>getEon()</c> has values greater than or equal to (10^9) or less than or equal to -(10^9).
    ///            A value of null indicates field is undefined.</br>
    ///            Given that <a href="http://www.w3.org/2001/05/xmlschema-errata#e2-63">XML Schema 1.0 errata</a> states that the year zero
    ///            will be a valid lexical value in a future version of XML Schema,
    ///            this class allows the year field to be set to zero. Otherwise,
    ///            the year field value is handled exactly as described
    ///            in the errata and [ISO-8601-1988]. Note that W3C XML Schema 1.0
    ///            validation does not allow for the year field to have a value of zero.
    ///            </td>
    ///     </tr>
    ///     <a name="datetimefield-month"/>
    ///     <tr>
    ///       <td> month </td>
    ///       <td> <see cref="Month"/> </td>
    ///       <td> 1 to 12 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/> </td>
    ///     </tr>
    ///     <a name="datetimefield-day"/>
    ///     <tr>
    ///       <td> day </td>
    ///       <td> <see cref="Day"/> </td>
    ///       <td> Independent of month, max range is 1 to 31 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.<br/>
    ///            The normative value constraint stated relative to month
    ///            field's value is in <a href="http://www.w3.org/TR/xmlschema-2/#isoformats">W3C XML Schema 1.0 Part 2, Appendix D</a>.
    ///       </td>
    ///     </tr>
    ///     <tr id="datetimefield-hour">
    ///       <td>hour</td>
    ///       <td><see cref="Hour"/></td>
    ///       <td>
    ///         0 to 24 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
    ///         For a value of 24, the minute and second field must be zero per
    ///         <a href="http://www.w3.org/2001/05/xmlschema-errata#e2-45">XML Schema Errata</a>.
    ///       </td>
    ///     </tr>
    ///     <a name="datetimefield-minute"/>
    ///     <tr>
    ///       <td> minute </td>
    ///       <td> <see cref="Minute"/> </td>
    ///       <td> 0 to 59 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/> </td>
    ///     </tr>
    ///     <a name="datetimefield-second"/>
    ///     <tr>
    ///       <td>second</td>
    ///       <td>
    ///         <see cref="Second"/> + <see cref="Millisecond"/>/1000 or<br/>
    ///         <see cref="Second"/> + <see cref="FractionalSecond"/>
    ///       </td>
    ///       <td>
    ///         <see cref="Second"/> from 0 to 60 or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.<br/>
    ///         <i>(Note: 60 only allowable for leap second.)</i><br/>
    ///         <see cref="FractionalSecond"/> allows for infinite precision over the range from 0.0 to 1.0 when
    ///         the <see cref="Second"/> is defined.<br/>
    ///         <c>FractionalSecond</c> is optional and has a value of <c>null</c> when it is undefined.<br />
    ///            <see cref="Millisecond"/> is the convenience
    ///            millisecond precision of value of <see cref="FractionalSecond"/>.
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
    /// above are checked by factory methods, @{link DatatypeFactory},
    /// setter methods and parse methods of
    /// this class. <c>IllegalArgumentException</c> is thrown when a
    /// parameter's value is outside the value constraint for the field or
    /// if the composite
    /// values constitute an invalid XMLGregorianCalendar instance (for example, if
    /// the 31st of June is specified).
    ///
    ///
    /// The following operations are defined for this class:
    /// <ul>
    ///   <li>accessors/mutators for independent date/time fields</li>
    ///   <li>conversion between this class and W3C XML Schema 1.0 lexical representation,
    ///     <see cref="ToString"/>, <see cref="DatatypeFactory.NewXMLGregorianCalendar(String">lexicalRepresentation)</see></li>
    ///   <li>conversion between this class and <see cref="JavaGregorianCalendar"/>,
    ///     <see cref="ToGregorianCalendar(java.util.TimeZone">timezone, java.util.Locale aLocale, XMLGregorianCalendar defaults)</see>,
    ///     <see cref="DatatypeFactory"/></li>
    ///   <li>partial order relation comparator method, <see cref="Compare(XMLGregorianCalendar">xmlGregorianCalendar)</see></li>
    ///   <li><see cref="Equals"/> defined relative to <see cref="Compare(XMLGregorianCalendar">xmlGregorianCalendar)</see>.</li>
    ///   <li>addition operation with <see cref="Duration"/>
    ///      instance as defined in <a href="http://www.w3.org/TR/xmlschema-2/#adding-durations-to-dateTimes">
    ///      W3C XML Schema 1.0 Part 2, Appendix E, <i>Adding durations to dateTimes</i></a>.
    ///   </li>
    /// </ul>
    ///
    /// </summary>
    /// <seealso cref="Duration"/>
    /// <seealso cref="DatatypeFactory"/>
    public abstract class XMLGregorianCalendar
    {
        /// <summary>
        /// Unset all fields to undefined.
        ///
        /// Set all int fields to <see cref="DatatypeConstants.FIELD_UNDEFINED"/> and reference fields
        /// to null.
        /// </summary>
        public abstract void Clear();

        /// <summary>
        /// Reset this <c>XMLGregorianCalendar</c> to its original values.
        ///
        /// <c>XMLGregorianCalendar</c> is reset to the same values as when it was created with
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendar"/>,
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendar(String">lexicalRepresentation)</see>,
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendar(">BigInteger year,
        ///   int month,
        ///   int day,
        ///   int hour,
        ///   int minute,
        ///   int second,
        ///   BigDecimal fractionalSecond,
        ///   int timezone)</see>,
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendar(">int year,
        ///   int month,
        ///   int day,
        ///   int hour,
        ///   int minute,
        ///   int second,
        ///   int millisecond,
        ///   int timezone)</see>,
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendar(GregorianCalendar">cal)</see>,
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendarDate(">int year,
        ///   int month,
        ///   int day,
        ///   int timezone)</see>,
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendarTime(">int hours,
        ///   int minutes,
        ///   int seconds,
        ///   int timezone)</see>,
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendarTime(">int hours,
        ///   int minutes,
        ///   int seconds,
        ///   BigDecimal fractionalSecond,
        ///   int timezone)</see> or
        /// <see cref="DatatypeFactory.NewXMLGregorianCalendarTime(">int hours,
        ///   int minutes,
        ///   int seconds,
        ///   int milliseconds,
        ///   int timezone)</see>.
        ///
        ///
        /// <c>reset()</c> is designed to allow the reuse of existing <c>XMLGregorianCalendar</c>s
        /// thus saving resources associated with the creation of new <c>XMLGregorianCalendar</c>s.
        /// </summary>
        public abstract void Reset();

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
        public abstract void SetYear(BigInteger? year);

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
        public virtual void SetTime(int hour, int minute, int second)
        {

            SetTime(
                hour,
                minute,
                second,
                null // fractional
            );
        }

        /// <summary>
        /// Set time as one unit, including the optional infinite precision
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
        ///   field is not set.
        /// </param>
        /// <exception cref="ArgumentException">
        /// if any parameter is
        /// outside value constraints for the field as specified in
        /// <a href="#datetimefieldmapping">date/time field mapping table</a>.
        /// </exception>
        public virtual void SetTime(int hour, int minute, int second, BigDecimal? fractional)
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
        public virtual void SetTime(int hour, int minute, int second, int millisecond)
        {

            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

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
        public abstract BigInteger? Eon { get; }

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
        public abstract int Year { get; set; }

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
        public abstract BigInteger? EonAndYear { get; }

        /// <summary>
        /// Return number of month or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-month">month field of date/time field mapping table</a>.
        /// </summary>
        /// <returns>year  of this <c>XMLGregorianCalendar</c>.</returns>
        public abstract int Month { get; set; }

        /// <summary>
        /// Return day in month or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-day">day field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetDay"/>
        public abstract int Day { get; set; }

        /// <summary>
        /// Return timezone offset in minutes or
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/> if this optional field is not defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-timezone">timezone field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetTimezone"/>
        public abstract int Timezone { get; set; }

        /// <summary>
        /// Return hours or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        /// Returns <see cref="DatatypeConstants.FIELD_UNDEFINED"/> if this field is not defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-hour">hour field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetTime"/>
        public abstract int Hour { get; set; }

        /// <summary>
        /// Return minutes or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        /// Returns <see cref="DatatypeConstants.FIELD_UNDEFINED"/> if this field is not defined.
        ///
        /// Value constraints for this value are summarized in
        /// <a href="#datetimefield-minute">minute field of date/time field mapping table</a>.
        /// </summary>
        /// <seealso cref="SetTime"/>
        public abstract int Minute { get; set; }

        /// <summary>
        /// Return seconds or <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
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
        public abstract int Second { get; set; }

        /// <summary>
        /// Return millisecond precision of <see cref="FractionalSecond"/>.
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
        public virtual int Millisecond
        {
            get
            {

                BigDecimal? fractionalSeconds = FractionalSecond;

                // is field undefined?
                if (fractionalSeconds == null) {
                    return DatatypeConstants.FIELD_UNDEFINED;
                }

                return FractionalSecond!.MovePointRight(3).IntValue();
            }
            // <summary>
            // Set milliseconds.
            //
            // Unset this field by invoking the setter with a parameter value of <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
            // </summary>
            // <param name="millisecond">
            // value constraints summarized in
            //   <a href="#datetimefield-millisecond">millisecond field of date/time field mapping table</a>.
            // </param>
            // <exception cref="ArgumentException">
            // if <c>millisecond</c> parameter is outside value constraints for the field as specified
            //   in <a href="#datetimefieldmapping">date/time field mapping table</a>.
            // </exception>
            set
            {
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
        /// xs:dateTime second field, represented by <see cref="Second"/>,
        /// does not return <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        /// </summary>
        /// <returns>fractional seconds  of this <c>XMLGregorianCalendar</c>.</returns>
        /// <seealso cref="Second"/>
        /// <seealso cref="SetTime"/>
        public abstract BigDecimal? FractionalSecond { get; set; }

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
        /// <param name="xmlGregorianCalendar">Instance of <c>XMLGregorianCalendar</c> to compare</param>
        /// <returns>
        /// The relationship between <c>this</c> <c>XMLGregorianCalendar</c> and
        ///   the specified <c>xmlGregorianCalendar</c> as
        ///   <see cref="DatatypeConstants.LESSER"/>,
        ///   <see cref="DatatypeConstants.EQUAL"/>,
        ///   <see cref="DatatypeConstants.GREATER"/> or
        ///   <see cref="DatatypeConstants.INDETERMINATE"/>.
        /// </returns>
        /// <exception cref="NullReferenceException">if <c>xmlGregorianCalendar</c> is null.</exception>
        public abstract int Compare(XMLGregorianCalendar xmlGregorianCalendar);

        /// <summary>
        /// Normalize this instance to UTC.
        ///
        /// 2000-03-04T23:00:00+03:00 normalizes to 2000-03-04T20:00:00Z
        /// Implements W3C XML Schema Part 2, Section 3.2.7.3 (A).
        /// </summary>
        /// <returns><c>this</c> <c>XMLGregorianCalendar</c> normalized to UTC.</returns>
        public abstract XMLGregorianCalendar Normalize();

        /// <summary>Indicates whether parameter <c>obj</c> is "equal to" this one.</summary>
        /// <param name="obj">to compare.</param>
        /// <returns>
        /// <c>true</c> when <c>obj</c> is an instance of <c>XMLGregorianCalendar</c>
        ///   and  <see cref="Compare(XMLGregorianCalendar">obj)</see> returns <see cref="DatatypeConstants.EQUAL"/>, otherwise <c>false</c>.
        /// </returns>
        public override bool Equals(object? obj)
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

            // Following two dates compare to EQUALS since in different timezones.
            // 2000-01-15T12:00:00-05:00 == 2000-01-15T13:00:00-04:00
            //
            // Must ensure both instances generate same hashcode by normalizing
            // this to UTC timezone.
            int timezone = Timezone;
            if (timezone == DatatypeConstants.FIELD_UNDEFINED) {
                timezone = 0;
            }
            XMLGregorianCalendar gc = this;
            if (timezone != 0) {
                gc = this.Normalize();
            }
            return gc.Year
            + gc.Month
            + gc.Day
            + gc.Hour
            + gc.Minute
            + gc.Second;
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
        public abstract string ToXMLFormat();

        /// <summary>
        /// Return the name of the XML Schema date/time type that this instance
        /// maps to. Type is computed based on fields that are set.
        ///
        /// <table border="2" rules="all" cellpadding="2">
        ///   <thead>
        ///     <tr>
        ///       <th align="center" colspan="7">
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
        public abstract QName XMLSchemaType { get; }

        /// <summary>
        /// Returns a <c>String</c> representation of this <c>XMLGregorianCalendar</c> <c>Object</c>.
        ///
        /// The result is a lexical representation generated by <see cref="ToXMLFormat"/>.
        /// </summary>
        /// <returns>A non-<c>null</c> valid <c>String</c> representation of this <c>XMLGregorianCalendar</c>.</returns>
        /// <exception cref="InvalidOperationException">
        /// if the combination of set fields
        ///    does not match one of the eight defined XML Schema builtin date/time datatypes.
        /// </exception>
        /// <seealso cref="ToXMLFormat"/>
        public override string ToString()
        {

            return ToXMLFormat();
        }

        /// <summary>Validate instance by <c>getXMLSchemaType()</c> constraints.</summary>
        /// <returns>true if data values are valid.</returns>
        public abstract bool IsValid { get; }

        /// <summary>
        /// Add <c>duration</c> to this instance.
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
        public abstract void Add(Duration duration);

        /// <summary>
        /// Convert this <c>XMLGregorianCalendar</c> to a <see cref="JavaGregorianCalendar"/>.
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
        /// <table border="2" rules="all" cellpadding="2">
        ///   <thead>
        ///     <tr>
        ///       <th align="center" colspan="2">
        ///          Field by Field Conversion from this class to
        ///          <c>java.util.GregorianCalendar</c>
        ///       </th>
        ///     </tr>
        ///   </thead>
        ///   <tbody>
        ///     <tr>
        ///        <td><c>java.util.GregorianCalendar</c> field</td>
        ///        <td><c>javax.xml.datatype.XMLGregorianCalendar</c> field</td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>ERA</c></td>
        ///       <td><see cref="EonAndYear"/><c>.signum() < 0 ? GregorianCalendar.BC : GregorianCalendar.AD</c></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>YEAR</c></td>
        ///       <td><see cref="EonAndYear"/><c>.abs().intValue()</c><i>*</i></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>MONTH</c></td>
        ///       <td><see cref="Month"/> - <see cref="DatatypeConstants.JANUARY"/> + <see cref="JavaGregorianCalendar.JANUARY"/></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>DAY_OF_MONTH</c></td>
        ///       <td><see cref="Day"/></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>HOUR_OF_DAY</c></td>
        ///       <td><see cref="Hour"/></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>MINUTE</c></td>
        ///       <td><see cref="Minute"/></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>SECOND</c></td>
        ///       <td><see cref="Second"/></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>MILLISECOND</c></td>
        ///       <td>get millisecond order from <see cref="FractionalSecond"/><i>*</i> </td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>GregorianCalendar.setTimeZone(TimeZone)</c></td>
        ///       <td><see cref="Timezone"/> formatted into Custom timezone id</td>
        ///     </tr>
        ///   </tbody>
        /// </table>
        /// <i>*</i> designates possible loss of precision during the conversion due
        /// to source datatype having higher precision than target datatype.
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
        public abstract JavaGregorianCalendar ToGregorianCalendar();

        /// <summary>
        /// Convert this <c>XMLGregorianCalendar</c> along with provided parameters
        /// to a <see cref="JavaGregorianCalendar"/> instance.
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
        /// <li>else when <c>this.getTimezone() != FIELD_UNDEFINED</c>,
        /// create a <c>java.util.TimeZone</c> with a custom timezone id
        /// using the <c>this.getTimezone()</c>.</li>
        /// <li>else when <c>defaults.getTimezone() != FIELD_UNDEFINED</c>,
        /// create a <c>java.util.TimeZone</c> with a custom timezone id
        /// using <c>defaults.getTimezone()</c>.</li>
        /// <li>else use the <c>GregorianCalendar</c> default timezone value
        /// for the host is defined as specified by
        /// <c>java.util.TimeZone.getDefault()</c>.</li></ul>
        ///
        /// To ensure consistency in conversion implementations, the new
        /// <c>GregorianCalendar</c> should be instantiated in following
        /// manner.
        /// <ul>
        ///   <li>Create a new <c>java.util.GregorianCalendar(TimeZone,
        ///       Locale)</c> with TimeZone set as specified above and the
        ///       <c>Locale</c> parameter.
        ///   </li>
        ///   <li>Initialize all GregorianCalendar fields by calling <see cref="JavaGregorianCalendar.Clear"/></li>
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
        ///                 field for this instance is FIELD_UNDEFINED or null.
        ///                 If <c>defaults</c>is <c>null</c> or a field
        ///                 within the specified <c>defaults</c> is undefined,
        ///                 just use <c>java.util.GregorianCalendar</c> defaults.
        /// </param>
        /// <returns>a java.util.GregorianCalendar conversion of this instance.</returns>
        public abstract JavaGregorianCalendar ToGregorianCalendar(JavaTimeZone? timezone, CultureInfo? aLocale, XMLGregorianCalendar? defaults);

        /// <summary>
        /// Returns a <c>java.util.TimeZone</c> for this class.
        ///
        /// If timezone field is defined for this instance,
        /// returns TimeZone initialized with custom timezone id
        /// of zoneoffset. If timezone field is undefined,
        /// try the defaultZoneoffset that was passed in.
        /// If defaultZoneoffset is FIELD_UNDEFINED, return
        /// default timezone for this host.
        /// (Same default as java.util.GregorianCalendar).
        /// </summary>
        /// <param name="defaultZoneoffset">
        /// default zoneoffset if this zoneoffset is
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        /// </param>
        /// <returns>TimeZone for this.</returns>
        public abstract JavaTimeZone GetTimeZone(int defaultZoneoffset);

        /// <summary>Creates and returns a copy of this object.</summary>
        /// <returns>copy of this <c>Object</c></returns>
        public abstract object Clone();
    }
}
