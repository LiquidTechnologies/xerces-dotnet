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

//$Id: DatatypeFactory.java 884950 2009-11-27 18:46:18Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/datatype/DatatypeFactory.java, commit 12a1d295).

using System;
using System.Numerics;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype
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
    public abstract class DatatypeFactory
    {
        /// <summary>
        /// Default property name as defined in JSR 206: Java(TM) API for XML Processing (JAXP) 1.3.
        ///
        /// Default value is <c>javax.xml.datatype.DatatypeFactory</c>.
        /// </summary>
        public const string DATATYPEFACTORY_PROPERTY = "javax.xml.datatype.DatatypeFactory";

        /// <summary>
        /// Default implementation class name as defined in JSR 206: Java(TM) API for XML Processing (JAXP) 1.3.
        ///
        /// Default value is <c>org.apache.xerces.jaxp.datatype.DatatypeFactoryImpl</c>.
        /// </summary>
        public static readonly string DATATYPEFACTORY_IMPLEMENTATION_CLASS = "org.apache.xerces.jaxp.datatype.DatatypeFactoryImpl";

        /// <summary>
        /// Protected constructor to prevent instantiation outside of package.
        ///
        /// Use <see cref="NewInstance"/> to create a <c>DatatypeFactory</c>.
        /// </summary>
        protected internal DatatypeFactory()
        {
        }

        /// <summary>
        /// Obtain a new instance of a <c>DatatypeFactory</c>.
        ///
        /// The implementation resolution mechanisms are <a href="#DatatypeFactory.newInstance">defined</a> in this
        /// <c>Class</c>'s documentation.
        /// </summary>
        /// <returns>New instance of a <c>DocumentBuilderFactory</c></returns>
        /// <exception cref="DatatypeConfigurationException">
        /// If the implementation is not
        ///   available or cannot be instantiated.
        /// </exception>
        public static DatatypeFactory NewInstance()
        {
            try {
                return (DatatypeFactory) FactoryFinder.Find(
                        /* The default property name according to the JAXP spec */
                        DATATYPEFACTORY_PROPERTY,
                        /* The fallback implementation class name */
                        DATATYPEFACTORY_IMPLEMENTATION_CLASS);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new DatatypeConfigurationException(e.Message, e.Exception);
            }
        }

        /// <returns>New instance of a <c>DocumentBuilderFactory</c></returns>
        /// <exception cref="DatatypeConfigurationException">
        /// If the implementation is not
        ///   available or cannot be instantiated.
        /// </exception>
        public static DatatypeFactory NewInstance(string factoryClassName, object? classLoader)
        {
            if (factoryClassName == null) {
                throw new DatatypeConfigurationException("factoryClassName cannot be null.");
            }
            if (classLoader == null) {
                classLoader = SecuritySupport.GetContextClassLoader();
            }
            try {
                return (DatatypeFactory) FactoryFinder.NewInstance(factoryClassName, classLoader);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new DatatypeConfigurationException(e.Message, e.Exception);
            }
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
        /// All six values are set and available from the created <see cref="Duration"/>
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
        public abstract Duration NewDuration(string lexicalRepresentation);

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
        /// and are available using the <c>get</c> methods of  the created <see cref="Duration"/>.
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
        /// <param name="durationInMilliSeconds">Duration in milliseconds to create.</param>
        /// <returns>New <c>Duration</c> representing <c>durationInMilliSeconds</c>.</returns>
        public abstract Duration NewDuration(long durationInMilliSeconds);

        /// <summary>
        /// Obtain a new instance of a <c>Duration</c>
        /// specifying the <c>Duration</c> as isPositive, years, months, days, hours, minutes, seconds.
        ///
        /// The XML Schema specification states that values can be of an arbitrary size.
        /// Implementations may chose not to or be incapable of supporting arbitrarily large and/or small values.
        /// An <see cref="NotSupportedException"/> will be thrown with a message indicating implementation limits
        /// if implementation capacities are exceeded.
        ///
        /// A <c>null</c> value indicates that field is not set.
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
        public abstract Duration NewDuration(bool isPositive, BigInteger? years, BigInteger? months, BigInteger? days, BigInteger? hours, BigInteger? minutes, BigDecimal? seconds);

        /// <summary>
        /// Obtain a new instance of a <c>Duration</c>
        /// specifying the <c>Duration</c> as isPositive, years, months, days, hours, minutes, seconds.
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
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
        /// <seealso cref="NewDuration"/>
        public virtual Duration NewDuration(bool isPositive, int years, int months, int days, int hours, int minutes, int seconds)
        {

            // years may not be set
            BigInteger? realYears = (years != DatatypeConstants.FIELD_UNDEFINED) ? new BigInteger((long) years) : null;

            // months may not be set
            BigInteger? realMonths = (months != DatatypeConstants.FIELD_UNDEFINED) ? new BigInteger((long) months) : null;

            // days may not be set
            BigInteger? realDays = (days != DatatypeConstants.FIELD_UNDEFINED) ? new BigInteger((long) days) : null;

            // hours may not be set
            BigInteger? realHours = (hours != DatatypeConstants.FIELD_UNDEFINED) ? new BigInteger((long) hours) : null;

            // minutes may not be set
            BigInteger? realMinutes = (minutes != DatatypeConstants.FIELD_UNDEFINED) ? new BigInteger((long) minutes) : null;

            // seconds may not be set
            BigDecimal? realSeconds = (seconds != DatatypeConstants.FIELD_UNDEFINED) ? BigDecimal.ValueOf((long) seconds) : null;

            return NewDuration(
                    isPositive,
                    realYears,
                    realMonths,
                    realDays,
                    realHours,
                    realMinutes,
                    realSeconds
            );
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:dayTimeDuration</c> by parsing its <c>String</c> representation,
        /// "<em>PnDTnHnMnS</em>", <a href="http://www.w3.org/TR/xpath-datamodel#dt-dayTimeDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:dayTimeDuration</a>.
        ///
        /// The datatype <c>xdt:dayTimeDuration</c> is a subtype of <c>xs:duration</c>
        /// whose lexical representation contains only day, hour, minute, and second components.
        /// This datatype resides in the namespace <c>http://www.w3.org/2003/11/xpath-datatypes</c>.
        ///
        /// All four values are set and available from the created <see cref="Duration"/>
        ///
        /// The XML Schema specification states that values can be of an arbitrary size.
        /// Implementations may chose not to or be incapable of supporting arbitrarily large and/or small values.
        /// An <see cref="NotSupportedException"/> will be thrown with a message indicating implementation limits
        /// if implementation capacities are exceeded.
        /// </summary>
        /// <param name="lexicalRepresentation">Lexical representation of a duration.</param>
        /// <returns>New <c>Duration</c> created using the specified <c>lexicalRepresentation</c>.</returns>
        /// <exception cref="ArgumentException">If the given string does not conform to the aforementioned specification.</exception>
        /// <exception cref="NotSupportedException">If implementation cannot support requested values.</exception>
        /// <exception cref="NullReferenceException">If <c>lexicalRepresentation</c> is <c>null</c>.</exception>
        public virtual Duration NewDurationDayTime(string lexicalRepresentation)
        {
            if (lexicalRepresentation == null) {
                throw new NullReferenceException("The lexical representation cannot be null.");
            }
            // The lexical representation must match the pattern [^YM]*(T.*)?
            int pos = lexicalRepresentation.IndexOf('T');
            int length = (pos >= 0) ? pos : lexicalRepresentation.Length;
            for (int i = 0; i < length; ++i) {
                char c = lexicalRepresentation[i];
                if (c == 'Y' || c == 'M') {
                    throw new ArgumentException("Invalid dayTimeDuration value: " + lexicalRepresentation);
                }
            }
            return NewDuration(lexicalRepresentation);
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:dayTimeDuration</c> using the specified milliseconds as defined in
        /// <a href="http://www.w3.org/TR/xpath-datamodel#dt-dayTimeDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:dayTimeDuration</a>.
        ///
        /// The datatype <c>xdt:dayTimeDuration</c> is a subtype of <c>xs:duration</c>
        /// whose lexical representation contains only day, hour, minute, and second components.
        /// This datatype resides in the namespace <c>http://www.w3.org/2003/11/xpath-datatypes</c>.
        ///
        /// All four values are set by computing their values from the specified milliseconds
        /// and are available using the <c>get</c> methods of  the created <see cref="Duration"/>.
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
        /// so the result of <see cref="Duration.Days"/> can be influenced.
        ///
        /// Any remaining milliseconds after determining the day, hour, minute and second are discarded.
        /// </summary>
        /// <param name="durationInMilliseconds">Milliseconds of <c>Duration</c> to create.</param>
        /// <returns>New <c>Duration</c> created with the specified <c>durationInMilliseconds</c>.</returns>
        public virtual Duration NewDurationDayTime(long durationInMilliseconds)
        {
            long _durationInMilliseconds = durationInMilliseconds;
            if (_durationInMilliseconds == 0) {
                return NewDuration(true, DatatypeConstants.FIELD_UNDEFINED,
                        DatatypeConstants.FIELD_UNDEFINED, 0, 0, 0, 0);
            }
            bool tooLong = false;
            bool isPositive;
            if (_durationInMilliseconds < 0) {
                isPositive = false;
                if (_durationInMilliseconds == long.MinValue) {
                    _durationInMilliseconds++;
                    tooLong = true;
                }
                _durationInMilliseconds *= -1;
            }
            else {
                isPositive = true;
            }

            long val = _durationInMilliseconds;
            int milliseconds = (int) (val % 60000L); // 60000 milliseconds per minute
            if (tooLong) {
                ++milliseconds;
            }
            if (milliseconds % 1000 == 0) {
                int iSeconds = milliseconds / 1000;
                val = val / 60000L;
                int iMinutes = (int) (val % 60L); // 60 minutes per hour
                val = val / 60L;
                int iHours = (int) (val % 24L); // 24 hours per day
                long iDays = val / 24L;
                if (iDays <= ((long) int.MaxValue)) {
                    return NewDuration(isPositive, DatatypeConstants.FIELD_UNDEFINED,
                            DatatypeConstants.FIELD_UNDEFINED, (int) iDays, iHours, iMinutes, iSeconds);
                }
                else {
                    return NewDuration(isPositive, null, null,
                            new BigInteger(iDays), new BigInteger(iHours),
                            new BigInteger(iMinutes), BigDecimal.ValueOf(milliseconds, 3));
                }
            }

            BigDecimal seconds = BigDecimal.ValueOf(milliseconds, 3);
            val = val / 60000L;
            BigInteger? minutes = new BigInteger(val % 60L); // 60 minutes per hour
            val = val / 60L;
            BigInteger? hours = new BigInteger(val % 24L); // 24 hours per day
            val = val / 24L;
            BigInteger? days = new BigInteger(val);
            return NewDuration(isPositive, null, null, days, hours, minutes, seconds);
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:dayTimeDuration</c> using the specified
        /// <c>day</c>, <c>hour</c>, <c>minute</c> and <c>second</c> as defined in
        /// <a href="http://www.w3.org/TR/xpath-datamodel#dt-dayTimeDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:dayTimeDuration</a>.
        ///
        /// The datatype <c>xdt:dayTimeDuration</c> is a subtype of <c>xs:duration</c>
        /// whose lexical representation contains only day, hour, minute, and second components.
        /// This datatype resides in the namespace <c>http://www.w3.org/2003/11/xpath-datatypes</c>.
        ///
        /// The XML Schema specification states that values can be of an arbitrary size.
        /// Implementations may chose not to or be incapable of supporting arbitrarily large and/or small values.
        /// An <see cref="NotSupportedException"/> will be thrown with a message indicating implementation limits
        /// if implementation capacities are exceeded.
        ///
        /// A <c>null</c> value indicates that field is not set.
        /// </summary>
        /// <param name="isPositive">
        /// Set to <c>false</c> to create a negative duration. When the length
        ///   of the duration is zero, this parameter will be ignored.
        /// </param>
        /// <param name="day">Day of <c>Duration</c>.</param>
        /// <param name="hour">Hour of <c>Duration</c>.</param>
        /// <param name="minute">Minute of <c>Duration</c>.</param>
        /// <param name="second">Second of <c>Duration</c>.</param>
        /// <returns>
        /// New <c>Duration</c> created with the specified <c>day</c>, <c>hour</c>, <c>minute</c>
        /// and <c>second</c>.
        /// </returns>
        /// <exception cref="ArgumentException">If any values would create an invalid <c>Duration</c>.</exception>
        /// <exception cref="NotSupportedException">If implementation cannot support requested values.</exception>
        public virtual Duration NewDurationDayTime(bool isPositive, BigInteger? day, BigInteger? hour, BigInteger? minute, BigInteger? second)
        {

            return NewDuration(
                    isPositive,
                    null,  // years
                    null, // months
                    day,
                    hour,
                    minute,
                    (second != null)? new BigDecimal(second.Value):null
            );
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:dayTimeDuration</c> using the specified
        /// <c>day</c>, <c>hour</c>, <c>minute</c> and <c>second</c> as defined in
        /// <a href="http://www.w3.org/TR/xpath-datamodel#dt-dayTimeDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:dayTimeDuration</a>.
        ///
        /// The datatype <c>xdt:dayTimeDuration</c> is a subtype of <c>xs:duration</c>
        /// whose lexical representation contains only day, hour, minute, and second components.
        /// This datatype resides in the namespace <c>http://www.w3.org/2003/11/xpath-datatypes</c>.
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
        /// </summary>
        /// <param name="isPositive">
        /// Set to <c>false</c> to create a negative duration. When the length
        ///   of the duration is zero, this parameter will be ignored.
        /// </param>
        /// <param name="day">Day of <c>Duration</c>.</param>
        /// <param name="hour">Hour of <c>Duration</c>.</param>
        /// <param name="minute">Minute of <c>Duration</c>.</param>
        /// <param name="second">Second of <c>Duration</c>.</param>
        /// <returns>
        /// New <c>Duration</c> created with the specified <c>day</c>, <c>hour</c>, <c>minute</c>
        /// and <c>second</c>.
        /// </returns>
        /// <exception cref="ArgumentException">If any values would create an invalid <c>Duration</c>.</exception>
        public virtual Duration NewDurationDayTime(bool isPositive, int day, int hour, int minute, int second)
        {
            return NewDuration(isPositive,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    day, hour, minute, second);
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:yearMonthDuration</c> by parsing its <c>String</c> representation,
        /// "<em>PnYnM</em>", <a href="http://www.w3.org/TR/xpath-datamodel#dt-yearMonthDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:yearMonthDuration</a>.
        ///
        /// The datatype <c>xdt:yearMonthDuration</c> is a subtype of <c>xs:duration</c>
        /// whose lexical representation contains only year and month components.
        /// This datatype resides in the namespace <see cref="XMLConstants.W3C_XPATH_DATATYPE_NS_URI"/>.
        ///
        /// Both values are set and available from the created <see cref="Duration"/>
        ///
        /// The XML Schema specification states that values can be of an arbitrary size.
        /// Implementations may chose not to or be incapable of supporting arbitrarily large and/or small values.
        /// An <see cref="NotSupportedException"/> will be thrown with a message indicating implementation limits
        /// if implementation capacities are exceeded.
        /// </summary>
        /// <param name="lexicalRepresentation">Lexical representation of a duration.</param>
        /// <returns>New <c>Duration</c> created using the specified <c>lexicalRepresentation</c>.</returns>
        /// <exception cref="ArgumentException">If the <c>lexicalRepresentation</c> does not conform to the specification.</exception>
        /// <exception cref="NotSupportedException">If implementation cannot support requested values.</exception>
        /// <exception cref="NullReferenceException">If <c>lexicalRepresentation</c> is <c>null</c>.</exception>
        public virtual Duration NewDurationYearMonth(string lexicalRepresentation)
        {
            if (lexicalRepresentation == null) {
                throw new NullReferenceException("The lexical representation cannot be null.");
            }
            // The lexical representation must match the pattern [^DT]*.
            int length = lexicalRepresentation.Length;
            for (int i = 0; i < length; ++i) {
                char c = lexicalRepresentation[i];
                if (c == 'D' || c == 'T') {
                    throw new ArgumentException("Invalid yearMonthDuration value: " + lexicalRepresentation);
                }
            }
            return NewDuration(lexicalRepresentation);
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:yearMonthDuration</c> using the specified milliseconds as defined in
        /// <a href="http://www.w3.org/TR/xpath-datamodel#dt-yearMonthDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:yearMonthDuration</a>.
        ///
        /// The datatype <c>xdt:yearMonthDuration</c> is a subtype of <c>xs:duration</c>
        /// whose lexical representation contains only year and month components.
        /// This datatype resides in the namespace <see cref="XMLConstants.W3C_XPATH_DATATYPE_NS_URI"/>.
        ///
        /// Both values are set by computing their values from the specified milliseconds
        /// and are available using the <c>get</c> methods of  the created <see cref="Duration"/>.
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
        /// so the result of <see cref="Duration.Months"/> can be influenced.
        ///
        /// Any remaining milliseconds after determining the year and month are discarded.
        /// </summary>
        /// <param name="durationInMilliseconds">Milliseconds of <c>Duration</c> to create.</param>
        /// <returns>New <c>Duration</c> created using the specified <c>durationInMilliseconds</c>.</returns>
        public virtual Duration NewDurationYearMonth(long durationInMilliseconds)
        {

            return NewDuration(durationInMilliseconds);
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:yearMonthDuration</c> using the specified
        /// <c>year</c> and <c>month</c> as defined in
        /// <a href="http://www.w3.org/TR/xpath-datamodel#dt-yearMonthyDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:yearMonthDuration</a>.
        ///
        /// The XML Schema specification states that values can be of an arbitrary size.
        /// Implementations may chose not to or be incapable of supporting arbitrarily large and/or small values.
        /// An <see cref="NotSupportedException"/> will be thrown with a message indicating implementation limits
        /// if implementation capacities are exceeded.
        ///
        /// A <c>null</c> value indicates that field is not set.
        /// </summary>
        /// <param name="isPositive">
        /// Set to <c>false</c> to create a negative duration. When the length
        ///   of the duration is zero, this parameter will be ignored.
        /// </param>
        /// <param name="year">Year of <c>Duration</c>.</param>
        /// <param name="month">Month of <c>Duration</c>.</param>
        /// <returns>New <c>Duration</c> created using the specified <c>year</c> and <c>month</c>.</returns>
        /// <exception cref="ArgumentException">If any values would create an invalid <c>Duration</c>.</exception>
        /// <exception cref="NotSupportedException">If implementation cannot support requested values.</exception>
        public virtual Duration NewDurationYearMonth(bool isPositive, BigInteger? year, BigInteger? month)
        {

            return NewDuration(
                    isPositive,
                    year,
                    month,
                    null, // days
                    null, // hours
                    null, // minutes
                    null  // seconds
            );
        }

        /// <summary>
        /// Create a <c>Duration</c> of type <c>xdt:yearMonthDuration</c> using the specified
        /// <c>year</c> and <c>month</c> as defined in
        /// <a href="http://www.w3.org/TR/xpath-datamodel#dt-yearMonthyDuration">
        ///   XQuery 1.0 and XPath 2.0 Data Model, xdt:yearMonthDuration</a>.
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
        /// </summary>
        /// <param name="isPositive">
        /// Set to <c>false</c> to create a negative duration. When the length
        ///   of the duration is zero, this parameter will be ignored.
        /// </param>
        /// <param name="year">Year of <c>Duration</c>.</param>
        /// <param name="month">Month of <c>Duration</c>.</param>
        /// <returns>New <c>Duration</c> created using the specified <c>year</c> and <c>month</c>.</returns>
        /// <exception cref="ArgumentException">If any values would create an invalid <c>Duration</c>.</exception>
        public virtual Duration NewDurationYearMonth(bool isPositive, int year, int month)
        {
            return NewDuration(isPositive, year, month,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED);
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
        public abstract XMLGregorianCalendar NewXMLGregorianCalendar();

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
        public abstract XMLGregorianCalendar NewXMLGregorianCalendar(string lexicalRepresentation);

        /// <summary>
        /// Create an <c>XMLGregorianCalendar</c> from a <see cref="JavaGregorianCalendar"/>.
        ///
        /// <table border="2" rules="all" cellpadding="2">
        ///   <thead>
        ///     <tr>
        ///       <th align="center" colspan="2">
        ///          Field by Field Conversion from
        ///          <see cref="JavaGregorianCalendar"/> to an <see cref="XMLGregorianCalendar"/>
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
        ///         <c>(ZONE_OFFSET + DST_OFFSET) / (60*1000)</c><br/>
        ///         <em>(in minutes)</em>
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
        /// To compute the return value's <c>TimeZone</c> field,
        /// <ul>
        /// <li>when <c>this.getTimezone() != FIELD_UNDEFINED</c>,
        /// create a <c>java.util.TimeZone</c> with a custom timezone id
        /// using the <c>this.getTimezone()</c>.</li>
        /// <li>else use the <c>GregorianCalendar</c> default timezone value
        /// for the host is defined as specified by
        /// <c>java.util.TimeZone.getDefault()</c>.</li>
        /// </summary>
        /// <param name="cal"><c>java.util.GregorianCalendar</c> used to create <c>XMLGregorianCalendar</c></param>
        /// <returns><c>XMLGregorianCalendar</c> created from <c>java.util.GregorianCalendar</c></returns>
        /// <exception cref="NullReferenceException">If <c>cal</c> is <c>null</c>.</exception>
        public abstract XMLGregorianCalendar NewXMLGregorianCalendar(JavaGregorianCalendar cal);

        /// <summary>
        /// Constructor allowing for complete value spaces allowed by
        /// W3C XML Schema 1.0 recommendation for xsd:dateTime and related
        /// builtin datatypes. Note that <c>year</c> parameter supports
        /// arbitrarily large numbers and fractionalSecond has infinite
        /// precision.
        ///
        /// A <c>null</c> value indicates that field is not set.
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
        public abstract XMLGregorianCalendar NewXMLGregorianCalendar(BigInteger? year, int month, int day, int hour, int minute, int second, BigDecimal? fractionalSecond, int timezone);

        /// <summary>
        /// Constructor of value spaces that a
        /// <c>java.util.GregorianCalendar</c> instance would need to convert to an
        /// <c>XMLGregorianCalendar</c> instance.
        ///
        /// <c>XMLGregorianCalendar eon</c> and
        /// <c>fractionalSecond</c> are set to <c>null</c>
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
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
        public virtual XMLGregorianCalendar NewXMLGregorianCalendar(int year, int month, int day, int hour, int minute, int second, int millisecond, int timezone)
        {

            // year may be undefined
            BigInteger? realYear = (year != DatatypeConstants.FIELD_UNDEFINED) ? new BigInteger((long) year) : null;

            // millisecond may be undefined
            // millisecond must be >= 0 millisecond <= 1000
            BigDecimal? realMillisecond = null; // undefined value
            if (millisecond != DatatypeConstants.FIELD_UNDEFINED) {
                if (millisecond < 0 || millisecond > 1000) {
                    throw new ArgumentException(
                            "javax.xml.datatype.DatatypeFactory#newXMLGregorianCalendar("
                            + "int year, int month, int day, int hour, int minute, int second, int millisecond, int timezone)"
                            + "with invalid millisecond: " + millisecond
                    );
                }
                realMillisecond = BigDecimal.ValueOf((long) millisecond, 3);
            }

            return NewXMLGregorianCalendar(
                    realYear,
                    month,
                    day,
                    hour,
                    minute,
                    second,
                    realMillisecond,
                    timezone
            );
        }

        /// <summary>
        /// Create a Java representation of XML Schema builtin datatype <c>date</c> or <c>g*</c>.
        ///
        /// For example, an instance of <c>gYear</c> can be created invoking this factory
        /// with <c>month</c> and <c>day</c> parameters set to
        /// <see cref="DatatypeConstants.FIELD_UNDEFINED"/>.
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
        /// </summary>
        /// <param name="year">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="month">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="day">of <c>XMLGregorianCalendar</c> to be created.</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// If any individual parameter's value is outside the maximum value constraint for the field
        ///   as determined by the Date/Time Data Mapping table in <see cref="XMLGregorianCalendar"/>
        ///   or if the composite values constitute an invalid <c>XMLGregorianCalendar</c> instance
        ///   as determined by <see cref="XMLGregorianCalendar.IsValid"/>.
        /// </exception>
        public virtual XMLGregorianCalendar NewXMLGregorianCalendarDate(int year, int month, int day, int timezone)
        {

            return NewXMLGregorianCalendar(
                    year,
                    month,
                    day,
                    DatatypeConstants.FIELD_UNDEFINED, // hour
                    DatatypeConstants.FIELD_UNDEFINED, // minute
                    DatatypeConstants.FIELD_UNDEFINED, // second
                    DatatypeConstants.FIELD_UNDEFINED, // millisecond
                    timezone);
        }

        /// <summary>
        /// Create a Java instance of XML Schema builtin datatype <c>time</c>.
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
        /// </summary>
        /// <param name="hours">number of hours</param>
        /// <param name="minutes">number of minutes</param>
        /// <param name="seconds">number of seconds</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <exception cref="ArgumentException">
        /// If any individual parameter's value is outside the maximum value constraint for the field
        ///   as determined by the Date/Time Data Mapping table in <see cref="XMLGregorianCalendar"/>
        ///   or if the composite values constitute an invalid <c>XMLGregorianCalendar</c> instance
        ///   as determined by <see cref="XMLGregorianCalendar.IsValid"/>.
        /// </exception>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        public virtual XMLGregorianCalendar NewXMLGregorianCalendarTime(int hours, int minutes, int seconds, int timezone)
        {

            return NewXMLGregorianCalendar(
                    DatatypeConstants.FIELD_UNDEFINED, // Year
                    DatatypeConstants.FIELD_UNDEFINED, // Month
                    DatatypeConstants.FIELD_UNDEFINED, // Day
                    hours,
                    minutes,
                    seconds,
                    DatatypeConstants.FIELD_UNDEFINED, //Millisecond
                    timezone);
        }

        /// <summary>
        /// Create a Java instance of XML Schema builtin datatype time.
        ///
        /// A <c>null</c> value indicates that field is not set.
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
        /// </summary>
        /// <param name="hours">number of hours</param>
        /// <param name="minutes">number of minutes</param>
        /// <param name="seconds">number of seconds</param>
        /// <param name="fractionalSecond">value of <c>null</c> indicates that this optional field is not set.</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// If any individual parameter's value is outside the maximum value constraint for the field
        ///   as determined by the Date/Time Data Mapping table in <see cref="XMLGregorianCalendar"/>
        ///   or if the composite values constitute an invalid <c>XMLGregorianCalendar</c> instance
        ///   as determined by <see cref="XMLGregorianCalendar.IsValid"/>.
        /// </exception>
        public virtual XMLGregorianCalendar NewXMLGregorianCalendarTime(int hours, int minutes, int seconds, BigDecimal? fractionalSecond, int timezone)
        {

            return NewXMLGregorianCalendar(
                    null, // year
                    DatatypeConstants.FIELD_UNDEFINED, // month
                    DatatypeConstants.FIELD_UNDEFINED, // day
                    hours,
                    minutes,
                    seconds,
                    fractionalSecond,
                    timezone);
        }

        /// <summary>
        /// Create a Java instance of XML Schema builtin datatype time.
        ///
        /// A <see cref="DatatypeConstants.FIELD_UNDEFINED"/> value indicates that field is not set.
        /// </summary>
        /// <param name="hours">number of hours</param>
        /// <param name="minutes">number of minutes</param>
        /// <param name="seconds">number of seconds</param>
        /// <param name="milliseconds">number of milliseconds</param>
        /// <param name="timezone">offset in minutes. <see cref="DatatypeConstants.FIELD_UNDEFINED"/> indicates optional field is not set.</param>
        /// <returns><c>XMLGregorianCalendar</c> created from parameter values.</returns>
        /// <seealso cref="DatatypeConstants.FIELD_UNDEFINED"/>
        /// <exception cref="ArgumentException">
        /// If any individual parameter's value is outside the maximum value constraint for the field
        ///   as determined by the Date/Time Data Mapping table in <see cref="XMLGregorianCalendar"/>
        ///   or if the composite values constitute an invalid <c>XMLGregorianCalendar</c> instance
        ///   as determined by <see cref="XMLGregorianCalendar.IsValid"/>.
        /// </exception>
        public virtual XMLGregorianCalendar NewXMLGregorianCalendarTime(int hours, int minutes, int seconds, int milliseconds, int timezone)
        {

            // millisecond may be undefined
            // millisecond must be >= 0 millisecond <= 1000
            BigDecimal? realMilliseconds = null; // undefined value
            if (milliseconds != DatatypeConstants.FIELD_UNDEFINED) {
                if (milliseconds < 0 || milliseconds > 1000) {
                    throw new ArgumentException(
                            "javax.xml.datatype.DatatypeFactory#newXMLGregorianCalendarTime("
                            + "int hours, int minutes, int seconds, int milliseconds, int timezone)"
                            + "with invalid milliseconds: " + milliseconds
                    );
                }
                realMilliseconds = BigDecimal.ValueOf((long) milliseconds, 3);
            }

            return NewXMLGregorianCalendarTime(
                    hours,
                    minutes,
                    seconds,
                    realMilliseconds,
                    timezone
            );
        }
    }
}
