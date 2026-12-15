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
// (org/apache/xerces/jaxp/datatype/DatatypeFactoryImpl.java, commit 12a1d295).

using System;
using System.Numerics;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Jaxp.Datatype
{
    /// <summary>
    /// Factory that creates new <c>javax.xml.datatype</c> <c>Object</c>s that map XML to/from Java <c>Object</c>s.
    ///
    /// <p id="DatatypeFactory.newInstance"><see cref="NewInstance"/> is used to create a new <c>DatatypeFactory</c>.
    /// The following implementation resolution mechanisms are used in the following order:
    /// <ol>
    ///    <li>
    ///      If the system property specified by <see cref="DATATYPEFACTORY_PROPERTY"/>, "<c>javax.xml.datatype.DatatypeFactory</c>",
    ///      exists, a class with the name of the property's value is instantiated.
    ///      Any Exception thrown during the instantiation process is wrapped as a <see cref="DatatypeConfigurationException"/>.
    ///    </li>
    ///    <li>
    ///      If the file ${JAVA_HOME}/lib/jaxp.properties exists, it is loaded in a <see cref="Properties"/> <c>Object</c>.
    ///      The <c>Properties</c> <c>Object </c> is then queried for the property as documented in the prior step
    ///      and processed as documented in the prior step.
    ///    </li>
    ///    <li>
    ///      The services resolution mechanism is used, e.g. <c>META-INF/services/java.xml.datatype.DatatypeFactory</c>.
    ///      Any Exception thrown during the instantiation process is wrapped as a <see cref="DatatypeConfigurationException"/>.
    ///    </li>
    ///    <li>
    ///      The final mechanism is to attempt to instantiate the <c>Class</c> specified by
    ///      <see cref="DATATYPEFACTORY_IMPLEMENTATION_CLASS"/>, "<c>javax.xml.datatype.DatatypeFactoryImpl</c>".
    ///      Any Exception thrown during the instantiation process is wrapped as a <see cref="DatatypeConfigurationException"/>.
    ///    </li>
    /// </ol>
    /// </summary>
    public class DatatypeFactoryImpl : DatatypeFactory
    {
        /// <summary>
        /// Public constructor is empty..
        ///
        /// Use <see cref="DatatypeFactory.NewInstance"/> to create a <c>DatatypeFactory</c>.
        /// </summary>
        public DatatypeFactoryImpl()
        {
        }

        /// <summary>
        /// Obtain a new instance of a <c>Duration</c>
        /// specifying the <c>Duration</c> as its string representation, "PnYnMnDTnHnMnS",
        /// as defined in XML Schema 1.0 section 3.2.6.1.
        ///
        /// XML Schema Part 2: Datatypes, 3.2.6 duration, defines <c>duration</c> as:
        /// <blockquote>
        /// duration represents a duration of time.
        /// The value space of duration is a six-dimensional space where the coordinates designate the
        /// Gregorian year, month, day, hour, minute, and second components defined in Section 5.5.3.2 of [ISO 8601], respectively.
        /// These components are ordered in their significance by their order of appearance i.e. as
        /// year, month, day, hour, minute, and second.
        /// </blockquote>
        /// All six values are set and availabe from the created <see cref="Duration"/>
        ///
        /// The XML Schema specification states that values can be of an arbitrary size.
        /// Implementations may chose not to or be incapable of supporting arbitrarily large and/or small values.
        /// An <see cref="NotSupportedException"/> will be thrown with a message indicating implementation limits
        /// if implementation capacities are exceeded.
        /// </summary>
        /// <param name="lexicalRepresentation"><c>String</c> representation of a <c>Duration</c>.</param>
        /// <returns>New <c>Duration</c> created from parsing the <c>lexicalRepresentation</c>.</returns>
        /// <exception cref="ArgumentException">If <c>lexicalRepresentation</c> is not a valid representation of a <c>Duration</c>.</exception>
        /// <exception cref="NotSupportedException">If implementation cannot support requested values.</exception>
        /// <exception cref="NullReferenceException">if <c>lexicalRepresentation</c> is <c>null</c>.</exception>
        public override Duration NewDuration(string lexicalRepresentation)
        {

            return new DurationImpl(lexicalRepresentation);
        }

        /// <summary>
        /// Obtain a new instance of a <c>Duration</c>
        /// specifying the <c>Duration</c> as milliseconds.
        ///
        /// XML Schema Part 2: Datatypes, 3.2.6 duration, defines <c>duration</c> as:
        /// <blockquote>
        /// duration represents a duration of time.
        /// The value space of duration is a six-dimensional space where the coordinates designate the
        /// Gregorian year, month, day, hour, minute, and second components defined in Section 5.5.3.2 of [ISO 8601], respectively.
        /// These components are ordered in their significance by their order of appearance i.e. as
        /// year, month, day, hour, minute, and second.
        /// </blockquote>
        /// All six values are set by computing their values from the specified milliseconds
        /// and are availabe using the <c>get</c> methods of  the created <see cref="Duration"/>.
        /// The values conform to and are defined by:
        /// <ul>
        ///   <li>ISO 8601:2000(E) Section 5.5.3.2 Alternative format</li>
        ///   <li><a href="http://www.w3.org/TR/xmlschema-2/#isoformats">
        ///     W3C XML Schema 1.0 Part 2, Appendix D, ISO 8601 Date and Time Formats</a>
        ///   </li>
        ///   <li><see cref="XMLGregorianCalendar"/>  Date/Time Datatype Field Mapping Between XML Schema 1.0 and Java Representation</li>
        /// </ul>
        ///
        /// The default start instance is defined by <see cref="JavaGregorianCalendar"/>'s use of the start of the epoch: i.e.,
        /// <see cref="JavaCalendar.YEAR"/> = 1970,
        /// <see cref="JavaCalendar.MONTH"/> = <see cref="JavaCalendar.JANUARY"/>,
        /// <see cref="JavaCalendar.DATE"/> = 1, etc.
        /// This is important as there are variations in the Gregorian Calendar,
        /// e.g. leap years have different days in the month = <see cref="JavaCalendar.FEBRUARY"/>
        /// so the result of <see cref="Duration.Months"/> and <see cref="Duration.Days"/> can be influenced.
        /// </summary>
        /// <param name="durationInMilliseconds">Duration in milliseconds to create.</param>
        /// <returns>New <c>Duration</c> representing <c>durationInMilliseconds</c>.</returns>
        public override Duration NewDuration(long durationInMilliseconds)
        {

            return new DurationImpl(durationInMilliseconds);
        }

        /// <summary>
        /// Obtain a new instance of a <c>Duration</c>
        /// specifying the <c>Duration</c> as isPositive, years, months, days, hours, minutes, seconds.
        ///
        /// The XML Schema specification states that values can be of an arbitrary size.
        /// Implementations may chose not to or be incapable of supporting arbitrarily large and/or small values.
        /// An <see cref="NotSupportedException"/> will be thrown with a message indicating implementation limits
        /// if implementation capacities are exceeded.
        /// </summary>
        /// <param name="isPositive">
        /// Set to <c>false</c> to create a negative duration. When the length
        ///   of the duration is zero, this parameter will be ignored.
        /// </param>
        /// <param name="years">of this <c>Duration</c></param>
        /// <param name="months">of this <c>Duration</c></param>
        /// <param name="days">of this <c>Duration</c></param>
        /// <param name="hours">of this <c>Duration</c></param>
        /// <param name="minutes">of this <c>Duration</c></param>
        /// <param name="seconds">of this <c>Duration</c></param>
        /// <returns>New <c>Duration</c> created from the specified values.</returns>
        /// <exception cref="ArgumentException">If values are not a valid representation of a <c>Duration</c>.</exception>
        /// <exception cref="NotSupportedException">If implementation cannot support requested values.</exception>
        /// <exception cref="NullReferenceException">If any values are <c>null</c>.</exception>
        /// <seealso cref="NewDuration"/>
        public override Duration NewDuration(bool isPositive, BigInteger? years, BigInteger? months, BigInteger? days, BigInteger? hours, BigInteger? minutes, BigDecimal seconds)
        {

            return new DurationImpl(
                    isPositive,
                    years,
                    months,
                    days,
                    hours,
                    minutes,
                    seconds
            );
        }

        /// <summary>
        /// Create a new instance of an <c>XMLGregorianCalendar</c>.
        ///
        /// All date/time datatype fields set to <see cref="DatatypeConstants.FIELD_UNDEFINED"/> or null.
        /// </summary>
        /// <returns>
        /// New <c>XMLGregorianCalendar</c> with all date/time datatype fields set to
        ///   <see cref="DatatypeConstants.FIELD_UNDEFINED"/> or null.
        /// </returns>
        public override XMLGregorianCalendar NewXMLGregorianCalendar()
        {

            return new XMLGregorianCalendarImpl();
        }

        /// <summary>
        /// Create a new XMLGregorianCalendar by parsing the String as a lexical representation.
        ///
        /// Parsing the lexical string representation is defined in
        /// <a href="http://www.w3.org/TR/xmlschema-2/#dateTime-order">XML Schema 1.0 Part 2, Section 3.2.[7-14].1,
        /// <em>Lexical Representation</em>.</a>
        ///
        /// The string representation may not have any leading and trailing whitespaces.
        ///
        /// The parsing is done field by field so that
        /// the following holds for any lexically correct String x:
        /// <pre>
        /// newXMLGregorianCalendar(x).toXMLFormat().equals(x)
        /// </pre>
        /// Except for the noted lexical/canonical representation mismatches
        /// listed in <a href="http://www.w3.org/2001/05/xmlschema-errata#e2-45">
        /// XML Schema 1.0 errata, Section 3.2.7.2</a>.
        /// </summary>
        /// <param name="lexicalRepresentation">Lexical representation of one the eight XML Schema date/time datatypes.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from the <c>lexicalRepresentation</c>.</returns>
        /// <exception cref="ArgumentException">If the <c>lexicalRepresentation</c> is not a valid <c>XMLGregorianCalendar</c>.</exception>
        /// <exception cref="NullReferenceException">If <c>lexicalRepresentation</c> is <c>null</c>.</exception>
        public override XMLGregorianCalendar NewXMLGregorianCalendar(string lexicalRepresentation)
        {

            return new XMLGregorianCalendarImpl(lexicalRepresentation);
        }

        /// <summary>
        /// Create an <c>XMLGregorianCalendar</c> from a <see cref="JavaGregorianCalendar"/>.
        ///
        /// <table border="1" rules="all" cellpadding="2">
        ///   <thead>
        ///     <tr>
        ///       <th style="text-align: center;" colspan="2">
        ///          Field by Field Conversion from <see cref="JavaGregorianCalendar"/> to an <see cref="XMLGregorianCalendar"/>
        ///       </th>
        ///     </tr>
        ///     <tr>
        ///        <th><c>java.util.GregorianCalendar</c> field</th>
        ///        <th><c>javax.xml.datatype.XMLGregorianCalendar</c> field</th>
        ///     </tr>
        ///   </thead>
        ///   <tbody>
        ///     <tr>
        ///       <td><c>ERA == GregorianCalendar.BC ? -YEAR : YEAR</c></td>
        ///       <td><see cref="XMLGregorianCalendar.SetYear(int">year)</see></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>MONTH + 1</c></td>
        ///       <td><see cref="XMLGregorianCalendar.SetMonth(int">month)</see></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>DAY_OF_MONTH</c></td>
        ///       <td><see cref="XMLGregorianCalendar.SetDay(int">day)</see></td>
        ///     </tr>
        ///     <tr>
        ///       <td><c>HOUR_OF_DAY, MINUTE, SECOND, MILLISECOND</c></td>
        ///       <td><see cref="XMLGregorianCalendar.SetTime(int">hour, int minute, int second, BigDecimal fractional)</see></td>
        ///     </tr>
        ///     <tr>
        ///       <td>
        ///         <c>(ZONE_OFFSET + DST_OFFSET) / (60*1000)</c> <em>(in minutes)</em>
        ///       </td>
        ///       <td><see cref="XMLGregorianCalendar.SetTimezone(int">offset)</see><sup><em>*</em></sup>
        ///       </td>
        ///     </tr>
        ///   </tbody>
        /// </table>
        /// <em>*</em>conversion loss of information. It is not possible to represent
        /// a <c>java.util.GregorianCalendar</c> daylight savings timezone id in the
        /// XML Schema 1.0 date/time datatype representation.
        ///
        /// To compute the return value's <c>TimeZone</c> field:
        /// <ul>
        ///   <li>when <c>this.getTimezone() != FIELD_UNDEFINED</c>, create a
        ///   <c>java.util.TimeZone</c> with a custom timezone id using
        ///   the <c>this.getTimezone()</c>.</li>
        ///   <li>else use the <see cref="JavaGregorianCalendar"/> default timezone value
        ///   for the host is defined as specified by <see cref="JavaTimeZone.GetDefault"/>.</li>
        /// </ul>
        /// </summary>
        /// <param name="cal"><see cref="JavaGregorianCalendar"/> used to create <c>XMLGregorianCalendar</c></param>
        /// <returns><c>XMLGregorianCalendar</c> created from <see cref="JavaGregorianCalendar"/></returns>
        /// <exception cref="NullReferenceException">if <c>cal</c> is <c>null</c></exception>
        public override XMLGregorianCalendar NewXMLGregorianCalendar(JavaGregorianCalendar cal)
        {

            return new XMLGregorianCalendarImpl(cal);
        }

        /// <summary>
        /// Constructor of value spaces that a
        /// <c>java.util.GregorianCalendar</c> instance would need to convert to an
        /// <c>XMLGregorianCalendar</c> instance.
        ///
        /// <c>XMLGregorianCalendar eon</c> and
        /// <c>fractionalSecond</c> are set to <c>null</c>
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field isnot set.
        /// </summary>
        /// <param name="year">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="month">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="day">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="hour">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="minute">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="second">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="millisecond">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="timezone">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from specified values.</returns>
        /// <exception cref="ArgumentException">
        /// If any individual parameter's value is outside the maximum value constraint for the field
        ///   as determined by the Date/Time Data Mapping table in <see cref="XMLGregorianCalendar"/>
        ///   or if the composite values constitute an invalid <c>XMLGregorianCalendar</c> instance
        ///   as determined by <see cref="XMLGregorianCalendar.IsValid"/>.
        /// </exception>
        public override XMLGregorianCalendar NewXMLGregorianCalendar(int year, int month, int day, int hour, int minute, int second, int millisecond, int timezone)
        {
            return XMLGregorianCalendarImpl.CreateDateTime(
                    year,
                    month,
                    day,
                    hour,
                    minute,
                    second,
                    millisecond,
                    timezone);
        }

        /// <summary>
        /// Constructor allowing for complete value spaces allowed by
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
        /// <returns><c>XMLGregorianCalendar</c> created from specified values.</returns>
        /// <exception cref="ArgumentException">
        /// If any individual parameter's value is outside the maximum value constraint for the field
        ///   as determined by the Date/Time Data Mapping table in <see cref="XMLGregorianCalendar"/>
        ///   or if the composite values constitute an invalid <c>XMLGregorianCalendar</c> instance
        ///   as determined by <see cref="XMLGregorianCalendar.IsValid"/>.
        /// </exception>
        /// <exception cref="NullReferenceException">If any parameters are <c>null</c>.</exception>
        public override XMLGregorianCalendar NewXMLGregorianCalendar(BigInteger? year, int month, int day, int hour, int minute, int second, BigDecimal fractionalSecond, int timezone)
        {

            return new XMLGregorianCalendarImpl(
                    year,
                    month,
                    day,
                    hour,
                    minute,
                    second,
                    fractionalSecond,
                    timezone
            );
        }
    }
}
