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
// (org/apache/xerces/jaxp/datatype/DurationImpl.java, commit 12a1d295).

using System;
using System.Globalization;
using System.Numerics;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Jaxp.Datatype
{
    /// <summary>
    /// Immutable representation of a time span as defined in
    /// the W3C XML Schema 1.0 specification.
    ///
    /// A Duration object represents a period of Gregorian time,
    /// which consists of six fields (years, months, days, hours,
    /// minutes, and seconds) plus a sign (+/-) field.
    ///
    /// The first five fields have non-negative (>=0) integers or null
    /// (which represents that the field is not set),
    /// and the seconds field has a non-negative decimal or null.
    /// A negative sign indicates a negative duration.
    ///
    /// This class provides a number of methods that make it easy
    /// to use for the duration datatype of XML Schema 1.0 with
    /// the errata.
    ///
    /// <h2>Order relationship</h2>
    /// Duration objects only have partial order, where two values A and B
    /// maybe either:
    /// <ol>
    ///  <li>A&lt;B (A is shorter than B)
    ///  <li>A&gt;B (A is longer than B)
    ///  <li>A==B   (A and B are of the same duration)
    ///  <li>A&lt;>B (Comparison between A and B is indeterminate)
    /// </ol>
    /// For example, 30 days cannot be meaningfully compared to one month.
    /// The <see cref="Compare"/> method implements this
    /// relationship.
    ///
    /// See the <see cref="IsLongerThan"/> method for details about
    /// the order relationship among <see cref="Duration"/> objects.
    ///
    ///
    ///
    /// <h2>Operations over Duration</h2>
    /// This class provides a set of basic arithmetic operations, such
    /// as addition, subtraction and multiplication.
    /// Because durations don't have total order, an operation could
    /// fail for some combinations of operations. For example, you cannot
    /// subtract 15 days from 1 month. See the javadoc of those methods
    /// for detailed conditions where this could happen.
    ///
    /// Also, division of a duration by a number is not provided because
    /// the <see cref="Duration"/> class can only deal with finite precision
    /// decimal numbers. For example, one cannot represent 1 sec divided by 3.
    ///
    /// However, you could substitute a division by 3 with multiplying
    /// by numbers such as 0.3 or 0.333.
    ///
    ///
    ///
    /// <h2>Range of allowed values</h2>
    ///
    /// Because some operations of <see cref="Duration"/> rely on <see cref="JavaCalendar"/>
    /// even though <see cref="Duration"/> can hold very large or very small values,
    /// some of the methods may not work correctly on such <see cref="Duration"/>s.
    /// The impacted methods document their dependency on <see cref="JavaCalendar"/>.
    /// </summary>
    /// <seealso cref="XMLGregorianCalendar.Add"/>
    [Serializable]
    internal class DurationImpl : Duration
    {
        /// <summary>Internal array of value Fields.</summary>
        private static readonly DatatypeConstants.Field[] FIELDS = new DatatypeConstants.Field[]{
        DatatypeConstants.YEARS,
        DatatypeConstants.MONTHS,
        DatatypeConstants.DAYS,
        DatatypeConstants.HOURS,
        DatatypeConstants.MINUTES,
        DatatypeConstants.SECONDS
    };

        /// <summary>BigDecimal value of 0.</summary>
        private static readonly BigDecimal ZERO = BigDecimal.ValueOf(0);

        /// <summary>
        /// Indicates the sign. -1, 0 or 1 if the duration is negative,
        /// zero, or positive.
        /// </summary>
        private readonly int signum;

        /// <summary>Years of this <c>Duration</c>.</summary>
        private readonly BigInteger? years;

        /// <summary>Months of this <c>Duration</c>.</summary>
        private readonly BigInteger? months;

        /// <summary>Days of this <c>Duration</c>.</summary>
        private readonly BigInteger? days;

        /// <summary>Hours of this <c>Duration</c>.</summary>
        private readonly BigInteger? hours;

        /// <summary>Minutes of this <c>Duration</c>.</summary>
        private readonly BigInteger? minutes;

        /// <summary>Seconds of this <c>Duration</c>.</summary>
        private readonly BigDecimal seconds;

        /// <summary>Returns the sign of this duration in -1,0, or 1.</summary>
        /// <returns>
        /// -1 if this duration is negative, 0 if the duration is zero,
        ///      and 1 if the duration is postive.
        /// </returns>
        public override int Sign
        {
            get
            {

                return signum;
            }
        }

        /// <summary>TODO: Javadoc</summary>
        /// <param name="isPositive">Sign.</param>
        /// <returns>1 if positive, else -1.</returns>
        private int CalcSignum(bool isPositive)
        {
            if ((years == null || years.Signum() == 0)
                 && (months == null || months.Signum() == 0)
                 && (days == null || days.Signum() == 0)
                 && (hours == null || hours.Signum() == 0)
                 && (minutes == null || minutes.Signum() == 0)
                 && (seconds == null || seconds.Signum() == 0)) {
                return 0;
            }

            if (isPositive) {
                return 1;
            }
            else {
                return -1;
            }
        }

        /// <summary>
        /// Constructs a new Duration object by specifying each field individually.
        ///
        /// All the parameters are optional as long as at least one field is present.
        /// If specified, parameters have to be zero or positive.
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
        /// <exception cref="ArgumentException">
        /// If years, months, days, hours, minutes and
        ///    seconds parameters are all <c>null</c>. Or if any
        ///    of those parameters are negative.
        /// </exception>
        protected internal DurationImpl(bool isPositive, BigInteger? years, BigInteger? months, BigInteger? days, BigInteger? hours, BigInteger? minutes, BigDecimal seconds)
        {

            this.years = years;
            this.months = months;
            this.days = days;
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;

            this.signum = CalcSignum(isPositive);

            // sanity check
            if (years == null
                && months == null
                && days == null
                && hours == null
                && minutes == null
                && seconds == null) {
                throw new ArgumentException(
                //"all the fields are null"
                DatatypeMessageFormatter.FormatMessage(null, "AllFieldsNull", null)
                );
            }
            TestNonNegative(years, DatatypeConstants.YEARS);
            TestNonNegative(months, DatatypeConstants.MONTHS);
            TestNonNegative(days, DatatypeConstants.DAYS);
            TestNonNegative(hours, DatatypeConstants.HOURS);
            TestNonNegative(minutes, DatatypeConstants.MINUTES);
            TestNonNegative(seconds, DatatypeConstants.SECONDS);
        }

        /// <summary>
        /// Makes sure that the given number is non-negative. If it is not,
        /// throw <see cref="ArgumentException"/>.
        /// </summary>
        /// <param name="n">Number to test.</param>
        /// <param name="f">Field to test.</param>
        private static void TestNonNegative(BigInteger? n, DatatypeConstants.Field f)
        {
            if (n != null && n.Signum() < 0) {
                throw new ArgumentException(
                    DatatypeMessageFormatter.FormatMessage(null, "NegativeField", new object[]{f.ToString()})
                );
            }
        }

        /// <summary>
        /// Makes sure that the given number is non-negative. If it is not,
        /// throw <see cref="ArgumentException"/>.
        /// </summary>
        /// <param name="n">Number to test.</param>
        /// <param name="f">Field to test.</param>
        private static void TestNonNegative(BigDecimal n, DatatypeConstants.Field f)
        {
            if (n != null && n.Signum() < 0) {

                throw new ArgumentException(
                    DatatypeMessageFormatter.FormatMessage(null, "NegativeField", new object[]{f.ToString()})
                );
            }
        }

        /// <summary>
        /// Constructs a new Duration object by specifying each field
        /// individually.
        ///
        /// This method is functionally equivalent to
        /// invoking another constructor by wrapping
        /// all non-zero parameters into <see cref="BigInteger"/> and <see cref="BigDecimal"/>.
        /// Zero value of int parameter is equivalent of null value of
        /// the corresponding field.
        /// </summary>
        /// <seealso cref="DurationImpl"/>
        protected internal DurationImpl(bool isPositive, int years, int months, int days, int hours, int minutes, int seconds) : this(isPositive, Wrap(years), Wrap(months), Wrap(days), Wrap(hours), Wrap(minutes), seconds != 0 ? BigDecimal.ValueOf(seconds) : null)
        {
        }

        /// <summary>TODO: Javadoc</summary>
        /// <param name="i">int to convert to BigInteger.</param>
        /// <returns>BigInteger representation of int.</returns>
        private static BigInteger? Wrap(int i)
        {
            // field may not be set
            if (i == DatatypeConstants.FIELD_UNDEFINED) {
                return null;
            }

            // int -> BigInteger
            return new BigInteger(i);
        }

        /// <summary>
        /// Constructs a new Duration object by specifying the duration
        /// in milliseconds.
        ///
        /// The DAYS, HOURS, MINUTES and SECONDS fields are used to
        /// represent the specifed duration in a reasonable way.
        /// That is, the constructed object <c>x</c> satisfies
        /// the following conditions:
        /// <ul>
        ///  <li>x.getHours()&lt;24
        ///  <li>x.getMinutes()&lt;60
        ///  <li>x.getSeconds()&lt;60
        /// </ul>
        /// </summary>
        /// <param name="durationInMilliSeconds">The length of the duration in milliseconds.</param>
        protected internal DurationImpl(long durationInMilliSeconds)
        {

            bool is0x8000000000000000L = false;
            long l = durationInMilliSeconds;

            if (l > 0) {
                signum = 1;
            }
            else if (l < 0) {
                signum = -1;
                if (l == long.MinValue) {
                    // negating 0x8000000000000000L causes an overflow
                    l++;
                    is0x8000000000000000L = true;
                }
                l *= -1;
            }
            else {
                signum = 0;
            }

            this.years = null;
            this.months = null;

            this.seconds =
                BigDecimal.ValueOf((l % 60000L) + (is0x8000000000000000L ? 1 : 0), 3);

            l /= 60000L;
            this.minutes = (l == 0) ? null : new BigInteger(l % 60L);

            l /= 60L;
            this.hours = (l == 0) ? null : new BigInteger(l % 24L);

            l /= 24L;
            this.days = (l == 0) ? null : new BigInteger(l);
        }

        /// <summary>
        /// Constructs a new Duration object by
        /// parsing its string representation
        /// "PnYnMnDTnHnMnS" as defined in XML Schema 1.0 section 3.2.6.1.
        ///
        ///
        /// The string representation may not have any leading
        /// and trailing whitespaces.
        ///
        ///
        /// For example, this method parses strings like
        /// "P1D" (1 day), "-PT100S" (-100 sec.), "P1DT12H" (1 days and 12 hours).
        ///
        ///
        /// The parsing is done field by field so that
        /// the following holds for any lexically correct string x:
        /// <pre>
        /// new Duration(x).toString().equals(x)
        /// </pre>
        ///
        /// Returns a non-null valid duration object that holds the value
        /// indicated by the lexicalRepresentation parameter.
        /// </summary>
        /// <param name="lexicalRepresentation">Lexical representation of a duration.</param>
        /// <exception cref="ArgumentException">
        /// If the given string does not conform to the aforementioned
        ///      specification.
        /// </exception>
        /// <exception cref="NullReferenceException">If the given string is null.</exception>
        protected internal DurationImpl(string lexicalRepresentation)
        {
            // only if I could use the JDK1.4 regular expression ....

            string s = lexicalRepresentation;
            bool positive;
            int[] idx = new int[1];
            int length = s.Length;
            bool timeRequired = false;

            if (lexicalRepresentation == null) {
               throw new NullReferenceException();
            }

            idx[0] = 0;
            if (length != idx[0] && s[idx[0]] == '-') {
                idx[0]++;
                positive = false;
            }
            else {
                positive = true;
            }

            if (length != idx[0] && s[idx[0]++] != 'P') {
                throw new ArgumentException(s); //,idx[0]-1);
            }


            // phase 1: chop the string into chunks
            // (where a chunk is '<number><a symbol>'
            //--------------------------------------
            int dateLen = 0;
            string[] dateParts = new string[3];
            int[] datePartsIndex = new int[3];
            while (length != idx[0]
                   && IsDigit(s[idx[0]])
                   && dateLen < 3) {
                datePartsIndex[dateLen] = idx[0];
                dateParts[dateLen++] = ParsePiece(s, idx);
            }

            if (length != idx[0]) {
                if (s[idx[0]++] == 'T') {
                    timeRequired = true;
                }
                else {
                    throw new ArgumentException(s); // ,idx[0]-1);
                }
            }

            int timeLen = 0;
            string[] timeParts = new string[3];
            int[] timePartsIndex = new int[3];
            while (length != idx[0]
                                 && IsDigitOrPeriod(s[idx[0]])
                                 && timeLen < 3) {
                timePartsIndex[timeLen] = idx[0];
                timeParts[timeLen++] = ParsePiece(s, idx);
            }

            if (timeRequired && timeLen == 0) {
                throw new ArgumentException(s); // ,idx[0]);
            }

            if (length != idx[0]) {
                throw new ArgumentException(s); // ,idx[0]);
            }
            if (dateLen == 0 && timeLen == 0) {
                throw new ArgumentException(s); // ,idx[0]);
            }

            // phase 2: check the ordering of chunks
            //--------------------------------------
            OrganizeParts(s, dateParts, datePartsIndex, dateLen, "YMD");
            OrganizeParts(s, timeParts, timePartsIndex, timeLen, "HMS");

            // parse into numbers
            years = ParseBigInteger(s, dateParts[0], datePartsIndex[0]);
            months = ParseBigInteger(s, dateParts[1], datePartsIndex[1]);
            days = ParseBigInteger(s, dateParts[2], datePartsIndex[2]);
            hours = ParseBigInteger(s, timeParts[0], timePartsIndex[0]);
            minutes = ParseBigInteger(s, timeParts[1], timePartsIndex[1]);
            seconds = ParseBigDecimal(s, timeParts[2], timePartsIndex[2]);
            signum = CalcSignum(positive);
        }

        /// <summary>TODO: Javadoc</summary>
        /// <param name="ch">char to test.</param>
        /// <returns>true if ch is a digit, else false.</returns>
        private static bool IsDigit(char ch)
        {
            return '0' <= ch && ch <= '9';
        }

        /// <summary>TODO: Javadoc</summary>
        /// <param name="ch">to test.</param>
        /// <returns>true if ch is a digit or a period, else false.</returns>
        private static bool IsDigitOrPeriod(char ch)
        {
            return IsDigit(ch) || ch == '.';
        }

        /// <summary>TODO: Javadoc</summary>
        /// <param name="whole">String to parse.</param>
        /// <param name="idx">TODO: ???</param>
        /// <returns>Result of parsing.</returns>
        /// <exception cref="ArgumentException">If whole cannot be parsed.</exception>
        private static string ParsePiece(string whole, int[] idx)
        {
            int start = idx[0];
            while (idx[0] < whole.Length
                && IsDigitOrPeriod(whole[idx[0]])) {
                idx[0]++;
                }
            if (idx[0] == whole.Length) {
                throw new ArgumentException(whole); // ,idx[0]);
            }

            idx[0]++;

            return whole.Substring(start, (idx[0]) - start);
        }

        /// <summary>TODO: Javadoc.</summary>
        /// <param name="whole">TODO: ???</param>
        /// <param name="parts">TODO: ???</param>
        /// <param name="partsIndex">TODO: ???</param>
        /// <param name="len">TODO: ???</param>
        /// <param name="tokens">TODO: ???</param>
        /// <exception cref="ArgumentException">TODO: ???</exception>
        private static void OrganizeParts(string whole, string[] parts, int[] partsIndex, int len, string tokens)
        {

            int idx = tokens.Length;
            for (int i = len - 1; i >= 0; i--) {
                if (parts[i] == null) {
                    throw new ArgumentException(whole);
                }
                int nidx =
                    tokens.JavaLastIndexOf(parts[i][parts[i].Length - 1], idx - 1);
                if (nidx == -1) {
                    throw new ArgumentException(whole);
                    // ,partsIndex[i]+parts[i].length()-1);
                }

                for (int j = nidx + 1; j < idx; j++) {
                    parts[j] = null;
                }
                idx = nidx;
                parts[idx] = parts[i];
                partsIndex[idx] = partsIndex[i];
            }
            for (idx--; idx >= 0; idx--) {
                parts[idx] = null;
            }
        }

        /// <summary>TODO: Javadoc</summary>
        /// <param name="whole">TODO: ???.</param>
        /// <param name="part">TODO: ???.</param>
        /// <param name="index">TODO: ???.</param>
        /// <returns>TODO: ???.</returns>
        /// <exception cref="ArgumentException">TODO: ???.</exception>
        private static BigInteger? ParseBigInteger(string whole, string part, int index)
        {
            if (part == null) {
                return null;
            }
            part = part.Substring(0, part.Length - 1);
            //        try {
            return JavaBigInteger.Parse(part);
            //        } catch( NumberFormatException e ) {
            //            throw new ParseException( whole, index );
            //        }
        }

        /// <summary>TODO: Javadoc.</summary>
        /// <param name="whole">TODO: ???.</param>
        /// <param name="part">TODO: ???.</param>
        /// <param name="index">TODO: ???.</param>
        /// <returns>TODO: ???.</returns>
        /// <exception cref="ArgumentException">TODO: ???.</exception>
        private static BigDecimal ParseBigDecimal(string whole, string part, int index)
        {
            if (part == null) {
                return null;
            }
            part = part.Substring(0, part.Length - 1);
            // NumberFormatException is IllegalArgumentException
            //        try {
            return new BigDecimal(part);
            //        } catch( NumberFormatException e ) {
            //            throw new ParseException( whole, index );
            //        }
        }

        /// <summary>Four constants defined for the comparison of durations.</summary>
        private static readonly XMLGregorianCalendar[] TEST_POINTS = new XMLGregorianCalendar[] {
        XMLGregorianCalendarImpl.Parse("1696-09-01T00:00:00Z"),
        XMLGregorianCalendarImpl.Parse("1697-02-01T00:00:00Z"),
        XMLGregorianCalendarImpl.Parse("1903-03-01T00:00:00Z"),
        XMLGregorianCalendarImpl.Parse("1903-07-01T00:00:00Z")
    };

        /// <summary>
        /// Partial order relation comparison with this <c>Duration</c> instance.
        ///
        /// Comparison result must be in accordance with
        /// <a href="http://www.w3.org/TR/xmlschema-2/#duration-order">W3C XML Schema 1.0 Part 2, Section 3.2.7.6.2,
        /// <i>Order relation on duration</i></a>.
        ///
        /// Return:
        /// <ul>
        ///   <li><see cref="DatatypeConstants.LESSER"/> if this <c>Duration</c> is shorter than <c>duration</c> parameter</li>
        ///   <li><see cref="DatatypeConstants.EQUAL"/> if this <c>Duration</c> is equal to <c>duration</c> parameter</li>
        ///   <li><see cref="DatatypeConstants.GREATER"/> if this <c>Duration</c> is longer than <c>duration</c> parameter</li>
        ///   <li><see cref="DatatypeConstants.INDETERMINATE"/> if a conclusive partial order relation cannot be determined</li>
        /// </ul>
        /// </summary>
        /// <param name="duration">to compare</param>
        /// <returns>
        /// the relationship between <c>this</c> <c>Duration</c>and <c>duration</c> parameter as
        ///   <see cref="DatatypeConstants.LESSER"/>, <see cref="DatatypeConstants.EQUAL"/>, <see cref="DatatypeConstants.GREATER"/>
        ///   or <see cref="DatatypeConstants.INDETERMINATE"/>.
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// If the underlying implementation
        ///   cannot reasonably process the request, e.g. W3C XML Schema allows for
        ///   arbitrarily large/small/precise values, the request may be beyond the
        ///   implementations capability.
        /// </exception>
        /// <exception cref="NullReferenceException">if <c>duration</c> is <c>null</c>.</exception>
        /// <seealso cref="IsShorterThan"/>
        /// <seealso cref="IsLongerThan"/>
        public override int Compare(Duration rhs)
        {

            BigInteger? maxintAsBigInteger = new BigInteger(int.MaxValue);

            // check for fields that are too large in this Duration
            if (years != null && years.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.YEARS.ToString(), years.ToString(CultureInfo.InvariantCulture)})
                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " years too large to be supported by this implementation "
                            //+ years.toString()
                        );
            }
            if (months != null && months.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.MONTHS.ToString(), months.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " months too large to be supported by this implementation "
                            //+ months.toString()
                        );
            }
            if (days != null && days.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.DAYS.ToString(), days.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " days too large to be supported by this implementation "
                            //+ days.toString()
                        );
            }
            if (hours != null && hours.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.HOURS.ToString(), hours.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " hours too large to be supported by this implementation "
                            //+ hours.toString()
                        );
            }
            if (minutes != null && minutes.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.MINUTES.ToString(), minutes.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " minutes too large to be supported by this implementation "
                            //+ minutes.toString()
                        );
            }
            if (seconds != null && seconds.ToBigInteger().CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.SECONDS.ToString(), ToString(seconds)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " seconds too large to be supported by this implementation "
                            //+ seconds.toString()
                        );
            }

            // check for fields that are too large in rhs Duration
            BigInteger? rhsYears = (BigInteger) rhs.GetField(DatatypeConstants.YEARS);
            if (rhsYears != null && rhsYears.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.YEARS.ToString(), rhsYears.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " years too large to be supported by this implementation "
                            //+ rhsYears.toString()
                        );
            }
            BigInteger? rhsMonths = (BigInteger) rhs.GetField(DatatypeConstants.MONTHS);
            if (rhsMonths != null && rhsMonths.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.MONTHS.ToString(), rhsMonths.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " months too large to be supported by this implementation "
                            //+ rhsMonths.toString()
                        );
            }
            BigInteger? rhsDays = (BigInteger) rhs.GetField(DatatypeConstants.DAYS);
            if (rhsDays != null && rhsDays.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.DAYS.ToString(), rhsDays.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " days too large to be supported by this implementation "
                            //+ rhsDays.toString()
                        );
            }
            BigInteger? rhsHours = (BigInteger) rhs.GetField(DatatypeConstants.HOURS);
            if (rhsHours != null && rhsHours.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.HOURS.ToString(), rhsHours.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " hours too large to be supported by this implementation "
                            //+ rhsHours.toString()
                        );
            }
            BigInteger? rhsMinutes = (BigInteger) rhs.GetField(DatatypeConstants.MINUTES);
            if (rhsMinutes != null && rhsMinutes.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.MINUTES.ToString(), rhsMinutes.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " minutes too large to be supported by this implementation "
                            //+ rhsMinutes.toString()
                        );
            }
            BigDecimal rhsSecondsAsBigDecimal = (BigDecimal) rhs.GetField(DatatypeConstants.SECONDS);
            BigInteger? rhsSeconds = null;
            if ( rhsSecondsAsBigDecimal != null ) {
                    rhsSeconds =  rhsSecondsAsBigDecimal.ToBigInteger();
            }
            if (rhsSeconds != null && rhsSeconds.CompareTo(maxintAsBigInteger) == 1) {
                throw new NotSupportedException(
                            DatatypeMessageFormatter.FormatMessage(null, "TooLarge",
                                new object[]{this.GetType().Name + "#compare(Duration duration)" + DatatypeConstants.SECONDS.ToString(), rhsSeconds.ToString(CultureInfo.InvariantCulture)})

                            //this.getClass().getName() + "#compare(Duration duration)"
                            //+ " seconds too large to be supported by this implementation "
                            //+ rhsSeconds.toString()
                        );
            }

            // turn this Duration into a GregorianCalendar
            JavaGregorianCalendar lhsCalendar = new JavaGregorianCalendar(
                    1970,
                    1,
                    1,
                    0,
                    0,
                    0);
            lhsCalendar.Add(JavaGregorianCalendar.YEAR, Years * Sign);
            lhsCalendar.Add(JavaGregorianCalendar.MONTH, Months * Sign);
            lhsCalendar.Add(JavaGregorianCalendar.DAY_OF_YEAR, Days * Sign);
            lhsCalendar.Add(JavaGregorianCalendar.HOUR_OF_DAY, Hours * Sign);
            lhsCalendar.Add(JavaGregorianCalendar.MINUTE, Minutes * Sign);
            lhsCalendar.Add(JavaGregorianCalendar.SECOND, Seconds * Sign);

            // turn compare Duration into a GregorianCalendar
            JavaGregorianCalendar rhsCalendar = new JavaGregorianCalendar(
                    1970,
                    1,
                    1,
                    0,
                    0,
                    0);
            rhsCalendar.Add(JavaGregorianCalendar.YEAR, rhs.Years * rhs.Sign);
            rhsCalendar.Add(JavaGregorianCalendar.MONTH, rhs.Months * rhs.Sign);
            rhsCalendar.Add(JavaGregorianCalendar.DAY_OF_YEAR, rhs.Days * rhs.Sign);
            rhsCalendar.Add(JavaGregorianCalendar.HOUR_OF_DAY, rhs.Hours * rhs.Sign);
            rhsCalendar.Add(JavaGregorianCalendar.MINUTE, rhs.Minutes * rhs.Sign);
            rhsCalendar.Add(JavaGregorianCalendar.SECOND, rhs.Seconds * rhs.Sign);


            if (lhsCalendar.Equals(rhsCalendar)) {
                return DatatypeConstants.EQUAL;
            }

            return CompareDates(this, rhs);
        }

        /// <summary>Compares 2 given durations. (refer to W3C Schema Datatypes "3.2.6 duration")</summary>
        /// <param name="duration1">Unnormalized duration</param>
        /// <param name="duration2">Unnormalized duration</param>
        /// <returns>
        /// INDETERMINATE if the order relationship between date1 and date2 is indeterminate.
        /// EQUAL if the order relation between date1 and date2 is EQUAL.
        /// If the strict parameter is true, return LESS_THAN if date1 is less than date2 and
        /// return GREATER_THAN if date1 is greater than date2.
        /// If the strict parameter is false, return LESS_THAN if date1 is less than OR equal to date2 and
        /// return GREATER_THAN if date1 is greater than OR equal to date2
        /// </returns>
        private int CompareDates(Duration duration1, Duration duration2)
        {

            int resultA = DatatypeConstants.INDETERMINATE;
            int resultB = DatatypeConstants.INDETERMINATE;

            XMLGregorianCalendar tempA = (XMLGregorianCalendar)TEST_POINTS[0].Clone();
            XMLGregorianCalendar tempB = (XMLGregorianCalendar)TEST_POINTS[0].Clone();

            //long comparison algorithm is required
            tempA.Add(duration1);
            tempB.Add(duration2);
            resultA =  tempA.Compare(tempB);
            if ( resultA == DatatypeConstants.INDETERMINATE ) {
                return DatatypeConstants.INDETERMINATE;
            }

            tempA = (XMLGregorianCalendar)TEST_POINTS[1].Clone();
            tempB = (XMLGregorianCalendar)TEST_POINTS[1].Clone();

            tempA.Add(duration1);
            tempB.Add(duration2);
            resultB = tempA.Compare(tempB);
            resultA = CompareResults(resultA, resultB);
            if (resultA == DatatypeConstants.INDETERMINATE) {
                return DatatypeConstants.INDETERMINATE;
            }

            tempA = (XMLGregorianCalendar)TEST_POINTS[2].Clone();
            tempB = (XMLGregorianCalendar)TEST_POINTS[2].Clone();

            tempA.Add(duration1);
            tempB.Add(duration2);
            resultB = tempA.Compare(tempB);
            resultA = CompareResults(resultA, resultB);
            if (resultA == DatatypeConstants.INDETERMINATE) {
                return DatatypeConstants.INDETERMINATE;
            }

            tempA = (XMLGregorianCalendar)TEST_POINTS[3].Clone();
            tempB = (XMLGregorianCalendar)TEST_POINTS[3].Clone();

            tempA.Add(duration1);
            tempB.Add(duration2);
            resultB = tempA.Compare(tempB);
            resultA = CompareResults(resultA, resultB);

            return resultA;
        }

        private int CompareResults(int resultA, int resultB)
        {

            if ( resultB == DatatypeConstants.INDETERMINATE ) {
                return DatatypeConstants.INDETERMINATE;
            }
            else if ( resultA!=resultB) {
                return DatatypeConstants.INDETERMINATE;
            }
            return resultA;
        }

        /// <summary>Returns a hash code consistent with the definition of the equals method.</summary>
        /// <seealso cref="object.HashCode"/>
        public override int GetHashCode()
        {
            // component wise hash is not correct because 1day = 24hours
            JavaCalendar cal = TEST_POINTS[0].ToGregorianCalendar();
            this.AddTo(cal);
            return (int) GetCalendarTimeInMillis(cal);
        }

        /// <summary>
        /// Returns a string representation of this duration object.
        ///
        ///
        /// The result is formatter according to the XML Schema 1.0
        /// spec and can be always parsed back later into the
        /// equivalent duration object by
        /// the <see cref="DurationImpl"/> constructor.
        ///
        ///
        /// Formally, the following holds for any <see cref="Duration"/>
        /// object x.
        /// <pre>
        /// new Duration(x.toString()).equals(x)
        /// </pre>
        /// </summary>
        /// <returns>Always return a non-null valid String object.</returns>
        public override string ToString()
        {
            StringBuilder buf = new StringBuilder();
            if (signum < 0) {
                buf.Append('-');
            }
            buf.Append('P');

            if (years != null) {
                buf.Append(years).Append('Y');
            }
            if (months != null) {
                buf.Append(months).Append('M');
            }
            if (days != null) {
                buf.Append(days).Append('D');
            }

            if (hours != null || minutes != null || seconds != null) {
                buf.Append('T');
                if (hours != null) {
                    buf.Append(hours).Append('H');
                }
                if (minutes != null) {
                    buf.Append(minutes).Append('M');
                }
                if (seconds != null) {
                    buf.Append(ToString(seconds)).Append('S');
                }
            }

            return buf.ToString();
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
        /// Checks if a field is set.
        ///
        /// A field of a duration object may or may not be present.
        /// This method can be used to test if a field is present.
        /// </summary>
        /// <param name="field">
        /// one of the six Field constants (YEARS,MONTHS,DAYS,HOURS,
        ///      MINUTES, or SECONDS.)
        /// </param>
        /// <returns>true if the field is present. false if not.</returns>
        /// <exception cref="NullReferenceException">If the field parameter is null.</exception>
        public override bool IsSet(DatatypeConstants.Field field)
        {

            if (field == null) {
                string methodName2 = "javax.xml.datatype.Duration" + "#isSet(DatatypeConstants.Field field)" ;
                throw new NullReferenceException(
                    //"cannot be called with field == null"
                    DatatypeMessageFormatter.FormatMessage(null, "FieldCannotBeNull", new object[]{methodName2})
                );
            }

            if (field == DatatypeConstants.YEARS) {
                return years != null;
            }

            if (field == DatatypeConstants.MONTHS) {
                return months != null;
            }

            if (field == DatatypeConstants.DAYS) {
                return days != null;
            }

            if (field == DatatypeConstants.HOURS) {
                return hours != null;
            }

            if (field == DatatypeConstants.MINUTES) {
                return minutes != null;
            }

            if (field == DatatypeConstants.SECONDS) {
                return seconds != null;
            }
            string methodName = "javax.xml.datatype.Duration" + "#isSet(DatatypeConstants.Field field)";

            throw new ArgumentException(
                DatatypeMessageFormatter.FormatMessage(null,"UnknownField", new object[]{methodName, field.ToString()})
            );
        }

        /// <summary>
        /// Gets the value of a field.
        ///
        /// Fields of a duration object may contain arbitrary large value.
        /// Therefore this method is designed to return a <see cref="object"/> object.
        ///
        /// In case of YEARS, MONTHS, DAYS, HOURS, and MINUTES, the returned
        /// number will be a non-negative integer. In case of seconds,
        /// the returned number may be a non-negative decimal value.
        /// </summary>
        /// <param name="field">
        /// one of the six Field constants (YEARS,MONTHS,DAYS,HOURS,
        ///      MINUTES, or SECONDS.)
        /// </param>
        /// <returns>
        /// If the specified field is present, this method returns
        ///      a non-null non-negative <see cref="object"/> object that
        ///      represents its value. If it is not present, return null.
        ///      For YEARS, MONTHS, DAYS, HOURS, and MINUTES, this method
        ///      returns a <see cref="BigInteger"/> object. For SECONDS, this
        ///      method returns a <see cref="BigDecimal"/>.
        /// </returns>
        /// <exception cref="NullReferenceException">If the field parameter is null.</exception>
        public override object GetField(DatatypeConstants.Field field)
        {

            if (field == null) {
                string methodName1 = "javax.xml.datatype.Duration" + "#isSet(DatatypeConstants.Field field) " ;

                throw new NullReferenceException(
                    DatatypeMessageFormatter.FormatMessage(null,"FieldCannotBeNull", new object[]{methodName1})
                    );
            }

            if (field == DatatypeConstants.YEARS) {
                return years;
            }

            if (field == DatatypeConstants.MONTHS) {
                return months;
            }

            if (field == DatatypeConstants.DAYS) {
                return days;
            }

            if (field == DatatypeConstants.HOURS) {
                return hours;
            }

            if (field == DatatypeConstants.MINUTES) {
                return minutes;
            }

            if (field == DatatypeConstants.SECONDS) {
                return seconds;
            }
            /**
            throw new IllegalArgumentException(
                "javax.xml.datatype.Duration"
                + "#(getSet(DatatypeConstants.Field field) called with an unknown field: "
                + field.toString()
            );
            */
            string methodName = "javax.xml.datatype.Duration" + "#(getSet(DatatypeConstants.Field field)";

            throw new ArgumentException(
                DatatypeMessageFormatter.FormatMessage(null,"UnknownField", new object[]{methodName, field.ToString()})
            );
        }

        /// <summary>
        /// Obtains the value of the YEARS field as an integer value,
        /// or 0 if not present.
        ///
        ///
        /// This method is a convenience method around the
        /// <see cref="GetField"/> method.
        ///
        ///
        /// Note that since this method returns <c>int</c>, this
        /// method will return an incorrect value for <see cref="Duration"/>s
        /// with the year field that goes beyond the range of <c>int</c>.
        /// Use <c>getField(YEARS)</c> to avoid possible loss of precision.
        ///
        /// </summary>
        /// <returns>
        /// If the YEARS field is present, return
        ///      its value as an integer by using the <see cref="object.IntValue"/>
        ///      method. If the YEARS field is not present, return 0.
        /// </returns>
        public override int Years
        {
            get
            {
                return GetInt(DatatypeConstants.YEARS);
            }
        }

        /// <summary>
        /// Obtains the value of the MONTHS field as an integer value,
        /// or 0 if not present.
        ///
        /// This method works just like <see cref="Years"/> except
        /// that this method works on the MONTHS field.
        /// </summary>
        /// <returns>Months of this <c>Duration</c>.</returns>
        public override int Months
        {
            get
            {
                return GetInt(DatatypeConstants.MONTHS);
            }
        }

        /// <summary>
        /// Obtains the value of the DAYS field as an integer value,
        /// or 0 if not present.
        ///
        /// This method works just like <see cref="Years"/> except
        /// that this method works on the DAYS field.
        /// </summary>
        /// <returns>Days of this <c>Duration</c>.</returns>
        public override int Days
        {
            get
            {
                return GetInt(DatatypeConstants.DAYS);
            }
        }

        /// <summary>
        /// Obtains the value of the HOURS field as an integer value,
        /// or 0 if not present.
        ///
        /// This method works just like <see cref="Years"/> except
        /// that this method works on the HOURS field.
        /// </summary>
        /// <returns>Hours of this <c>Duration</c>.</returns>
        public override int Hours
        {
            get
            {
                return GetInt(DatatypeConstants.HOURS);
            }
        }

        /// <summary>
        /// Obtains the value of the MINUTES field as an integer value,
        /// or 0 if not present.
        ///
        /// This method works just like <see cref="Years"/> except
        /// that this method works on the MINUTES field.
        /// </summary>
        /// <returns>Minutes of this <c>Duration</c>.</returns>
        public override int Minutes
        {
            get
            {
                return GetInt(DatatypeConstants.MINUTES);
            }
        }

        /// <summary>
        /// Obtains the value of the SECONDS field as an integer value,
        /// or 0 if not present.
        ///
        /// This method works just like <see cref="Years"/> except
        /// that this method works on the SECONDS field.
        /// </summary>
        /// <returns>
        /// seconds in the integer value. The fraction of seconds
        ///   will be discarded (for example, if the actual value is 2.5,
        ///   this method returns 2)
        /// </returns>
        public override int Seconds
        {
            get
            {
                return GetInt(DatatypeConstants.SECONDS);
            }
        }

        /// <summary>
        /// Return the requested field value as an int.
        ///
        /// If field is not set, i.e. == null, 0 is returned.
        /// </summary>
        /// <param name="field">To get value for.</param>
        /// <returns>int value of field or 0 if field is not set.</returns>
        private int GetInt(DatatypeConstants.Field field)
        {
            object n = GetField(field);
            if (n == null) {
                return 0;
            }
            else {
                return JavaNumber.IntValue(n);
            }
        }

        /// <summary>
        /// Returns the length of the duration in milli-seconds.
        ///
        /// If the seconds field carries more digits than milli-second order,
        /// those will be simply discarded (or in other words, rounded to zero.)
        /// For example, for any Calendar value <c>x<c>,
        /// <pre>
        /// <c>new Duration("PT10.00099S").getTimeInMills(x) == 10000</c>.
        /// <c>new Duration("-PT10.00099S").getTimeInMills(x) == -10000</c>.
        /// </pre>
        ///
        ///
        /// Note that this method uses the <see cref="AddTo"/> method,
        /// which may work incorectly with <see cref="Duration"/> objects with
        /// very large values in its fields. See the <see cref="AddTo"/>
        /// method for details.
        /// </summary>
        /// <param name="startInstant">
        /// The length of a month/year varies. The <c>startInstant</c> is
        ///      used to disambiguate this variance. Specifically, this method
        ///      returns the difference between <c>startInstant</c> and
        ///      <c>startInstant+duration</c>
        /// </param>
        /// <returns>
        /// milliseconds between <c>startInstant</c> and
        ///   <c>startInstant</c> plus this <c>Duration</c>
        /// </returns>
        /// <exception cref="NullReferenceException">
        /// if <c>startInstant</c> parameter
        /// is null.
        /// </exception>
        public override long GetTimeInMillis(JavaCalendar startInstant)
        {
            JavaCalendar cal = (JavaCalendar) startInstant.Clone();
            AddTo(cal);
            return GetCalendarTimeInMillis(cal) - GetCalendarTimeInMillis(startInstant);
        }

        /// <summary>
        /// Returns the length of the duration in milli-seconds.
        ///
        /// If the seconds field carries more digits than milli-second order,
        /// those will be simply discarded (or in other words, rounded to zero.)
        /// For example, for any <c>Date</c> value <c>x<c>,
        /// <pre>
        /// <c>new Duration("PT10.00099S").getTimeInMills(x) == 10000</c>.
        /// <c>new Duration("-PT10.00099S").getTimeInMills(x) == -10000</c>.
        /// </pre>
        ///
        ///
        /// Note that this method uses the <see cref="AddTo"/> method,
        /// which may work incorectly with <see cref="Duration"/> objects with
        /// very large values in its fields. See the <see cref="AddTo"/>
        /// method for details.
        /// </summary>
        /// <param name="startInstant">
        /// The length of a month/year varies. The <c>startInstant</c> is
        ///      used to disambiguate this variance. Specifically, this method
        ///      returns the difference between <c>startInstant</c> and
        ///      <c>startInstant+duration</c>.
        /// </param>
        /// <exception cref="NullReferenceException">If the startInstant parameter is null.</exception>
        /// <returns>
        /// milliseconds between <c>startInstant</c> and
        ///   <c>startInstant</c> plus this <c>Duration</c>
        /// </returns>
        /// <seealso cref="GetTimeInMillis"/>
        public override long GetTimeInMillis(JavaDate startInstant)
        {
            JavaCalendar cal = new JavaGregorianCalendar();
            cal.SetTime(startInstant);
            this.AddTo(cal);
            return GetCalendarTimeInMillis(cal) - startInstant.GetTime();
        }

        //    /**
        //     * Returns an equivalent but "normalized" duration value.
        //     *
        //     * Intuitively, the normalization moves YEARS into
        //     * MONTHS (by x12) and moves DAYS, HOURS, and MINUTES fields
        //     * into SECONDS (by x86400, x3600, and x60 respectively.)
        //     *
        //     *
        //     * Formally, this method satisfies the following conditions:
        //     * <ul>
        //     *  <li>x.normalize().equals(x)
        //     *  <li>!x.normalize().isSet(Duration.YEARS)
        //     *  <li>!x.normalize().isSet(Duration.DAYS)
        //     *  <li>!x.normalize().isSet(Duration.HOURS)
        //     *  <li>!x.normalize().isSet(Duration.MINUTES)
        //     * </ul>
        //     *
        //     * @return
        //     *      always return a non-null valid value.
        //     */
        //    public Duration normalize() {
        //        return null;
        //    }
        /// <summary>
        /// Converts the years and months fields into the days field
        /// by using a specific time instant as the reference point.
        ///
        /// For example, duration of one month normalizes to 31 days
        /// given the start time instance "July 8th 2003, 17:40:32".
        ///
        /// Formally, the computation is done as follows:
        /// <ol>
        ///  <li>The given Calendar object is cloned.
        ///  <li>The years, months and days fields will be added to
        ///      the <see cref="JavaCalendar"/> object
        ///      by using the <see cref="JavaCalendar.Add"/> method.
        ///  <li>The difference between two Calendars are computed in terms of days.
        ///  <li>The computed days, along with the hours, minutes and seconds
        ///      fields of this duration object is used to construct a new
        ///      Duration object.
        /// </ol>
        ///
        /// Note that since the Calendar class uses <c>int</c> to
        /// hold the value of year and month, this method may produce
        /// an unexpected result if this duration object holds
        /// a very large value in the years or months fields.
        /// </summary>
        /// <param name="startTimeInstant"><c>Calendar</c> reference point.</param>
        /// <returns><c>Duration</c> of years and months of this <c>Duration</c> as days.</returns>
        /// <exception cref="NullReferenceException">If the startTimeInstant parameter is null.</exception>
        public override Duration NormalizeWith(JavaCalendar startTimeInstant)
        {

            JavaCalendar c = (JavaCalendar) startTimeInstant.Clone();

            // using int may cause overflow, but
            // Calendar internally treats value as int anyways.
            c.Add(JavaCalendar.YEAR, Years * signum);
            c.Add(JavaCalendar.MONTH, Months * signum);
            c.Add(JavaCalendar.DAY_OF_MONTH, Days * signum);

            // obtain the difference in terms of days
            long diff = GetCalendarTimeInMillis(c) - GetCalendarTimeInMillis(startTimeInstant);
            int days = (int) (diff / (1000L * 60L * 60L * 24L));

            return new DurationImpl(
                    days >= 0,
                    null,
                    null,
                    Wrap(Math.Abs(days)),
                    (BigInteger) GetField(DatatypeConstants.HOURS),
                    (BigInteger) GetField(DatatypeConstants.MINUTES),
                    (BigDecimal) GetField(DatatypeConstants.SECONDS));
        }

        /// <summary>
        /// Computes a new duration whose value is <c>factor</c> times
        /// longer than the value of this duration.
        ///
        /// This method is provided for the convenience.
        /// It is functionally equivalent to the following code:
        /// <pre>
        /// multiply(new BigDecimal(String.valueOf(factor)))
        /// </pre>
        /// </summary>
        /// <param name="factor">Factor times longer of new <c>Duration</c> to create.</param>
        /// <returns>New <c>Duration</c> that is <c>factor</c>times longer than this <c>Duration</c>.</returns>
        /// <seealso cref="Multiply"/>
        public override Duration Multiply(int factor)
        {
            return Multiply(BigDecimal.ValueOf(factor));
        }

        /// <summary>
        /// Computes a new duration whose value is <c>factor</c> times
        /// longer than the value of this duration.
        ///
        ///
        /// For example,
        /// <pre>
        /// "P1M" (1 month) * "12" = "P12M" (12 months)
        /// "PT1M" (1 min) * "0.3" = "PT18S" (18 seconds)
        /// "P1M" (1 month) * "1.5" = IllegalStateException
        /// </pre>
        ///
        ///
        /// Since the <see cref="Duration"/> class is immutable, this method
        /// doesn't change the value of this object. It simply computes
        /// a new Duration object and returns it.
        ///
        ///
        /// The operation will be performed field by field with the precision
        /// of <see cref="BigDecimal"/>. Since all the fields except seconds are
        /// restricted to hold integers,
        /// any fraction produced by the computation will be
        /// carried down toward the next lower unit. For example,
        /// if you multiply "P1D" (1 day) with "0.5", then it will be 0.5 day,
        /// which will be carried down to "PT12H" (12 hours).
        /// When fractions of month cannot be meaningfully carried down
        /// to days, or year to months, this will cause an
        /// <see cref="InvalidOperationException"/> to be thrown.
        /// For example if you multiple one month by 0.5.
        ///
        ///
        /// To avoid <see cref="InvalidOperationException"/>, use
        /// the <see cref="NormalizeWith"/> method to remove the years
        /// and months fields.
        /// </summary>
        /// <param name="factor">to multiply by</param>
        /// <returns>returns a non-null valid <see cref="Duration"/> object</returns>
        /// <exception cref="InvalidOperationException">
        /// if operation produces fraction in
        /// the months field.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// if the <c>factor</c> parameter is
        /// <c>null</c>.
        /// </exception>
        public override Duration Multiply(BigDecimal factor)
        {
            BigDecimal carry = ZERO;
            int factorSign = factor.Signum();
            factor = factor.Abs();

            BigDecimal[] buf = new BigDecimal[6];

            for (int i = 0; i < 5; i++) {
                BigDecimal bd = GetFieldAsBigDecimal(FIELDS[i]);
                bd = bd.Multiply(factor).Add(carry);

                buf[i] = bd.SetScale(0, BigDecimal.ROUND_DOWN);

                bd = bd.Subtract(buf[i]);
                if (i == 1) {
                    if (bd.Signum() != 0) {
                        throw new InvalidOperationException(); // illegal carry-down
                    } else {
                        carry = ZERO;
                    }
                }
                else {
                    carry = bd.Multiply(FACTORS[i]);
                }
            }

            if (seconds != null) {
                buf[5] = seconds.Multiply(factor).Add(carry);
            }
            else {
                buf[5] = carry;
            }

            return new DurationImpl(
                this.signum * factorSign >= 0,
                ToBigInteger(buf[0], null == years),
                ToBigInteger(buf[1], null == months),
                ToBigInteger(buf[2], null == days),
                ToBigInteger(buf[3], null == hours),
                ToBigInteger(buf[4], null == minutes),
                (buf[5].Signum() == 0 && seconds == null) ? null : buf[5]);
        }

        /// <summary>
        /// Gets the value of the field as a <see cref="BigDecimal"/>.
        ///
        /// If the field is unset, return 0.
        /// </summary>
        /// <param name="f">Field to get value for.</param>
        /// <returns>non-null valid <see cref="BigDecimal"/>.</returns>
        private BigDecimal GetFieldAsBigDecimal(DatatypeConstants.Field f)
        {
            if (f == DatatypeConstants.SECONDS) {
                if (seconds != null) {
                    return seconds;
                }
                else {
                    return ZERO;
                }
            }
            else {
                BigInteger? bi = (BigInteger) GetField(f);
                if (bi == null) {
                    return ZERO;
                }
                else {
                    return new BigDecimal(bi);
                }
            }
        }

        /// <summary>BigInteger value of BigDecimal value.</summary>
        /// <param name="value">Value to convert.</param>
        /// <param name="canBeNull">Can returned value be null?</param>
        /// <returns>BigInteger value of BigDecimal, possibly null.</returns>
        private static BigInteger? ToBigInteger(BigDecimal value, bool canBeNull)
        {
            if (canBeNull && value.Signum() == 0) {
                return null;
            }
            else {
                return value.UnscaledValue();
            }
        }

        /// <summary>
        /// 1 unit of FIELDS[i] is equivalent to <c>FACTORS[i]</c> unit of
        /// FIELDS[i+1].
        /// </summary>
        private static readonly BigDecimal[] FACTORS = new BigDecimal[] {
        BigDecimal.ValueOf(12),
        null/*undefined*/,
        BigDecimal.ValueOf(24),
        BigDecimal.ValueOf(60),
        BigDecimal.ValueOf(60)
    };

        /// <summary>
        /// Computes a new duration whose value is <c>this+rhs</c>.
        ///
        /// For example,
        /// <pre>
        /// "1 day" + "-3 days" = "-2 days"
        /// "1 year" + "1 day" = "1 year and 1 day"
        /// "-(1 hour,50 minutes)" + "-20 minutes" = "-(1 hours,70 minutes)"
        /// "15 hours" + "-3 days" = "-(2 days,9 hours)"
        /// "1 year" + "-1 day" = IllegalStateException
        /// </pre>
        ///
        /// Since there's no way to meaningfully subtract 1 day from 1 month,
        /// there are cases where the operation fails in
        /// <see cref="InvalidOperationException"/>.
        ///
        ///
        /// Formally, the computation is defined as follows.
        ///
        /// Firstly, we can assume that two <see cref="Duration"/>s to be added
        /// are both positive without losing generality (i.e.,
        /// <c>(-X)+Y=Y-X</c>, <c>X+(-Y)=X-Y</c>,
        /// <c>(-X)+(-Y)=-(X+Y)</c>)
        ///
        ///
        /// Addition of two positive <see cref="Duration"/>s are simply defined as
        /// field by field addition where missing fields are treated as 0.
        ///
        /// A field of the resulting <see cref="Duration"/> will be unset if and
        /// only if respective fields of two input <see cref="Duration"/>s are unset.
        ///
        /// Note that <c>lhs.add(rhs)</c> will be always successful if
        /// <c>lhs.signum()*rhs.signum()!=-1</c> or both of them are
        /// normalized.
        /// </summary>
        /// <param name="rhs"><c>Duration</c> to add to this <c>Duration</c></param>
        /// <returns>non-null valid Duration object.</returns>
        /// <exception cref="NullReferenceException">If the rhs parameter is null.</exception>
        /// <exception cref="InvalidOperationException">
        /// If two durations cannot be meaningfully added. For
        ///      example, adding negative one day to one month causes
        ///      this exception.
        /// </exception>
        /// <seealso cref="Subtract"/>
        public override Duration Add(Duration rhs)
        {
            Duration lhs = this;
            BigDecimal[] buf = new BigDecimal[6];

            buf[0] = Sanitize((BigInteger) lhs.GetField(DatatypeConstants.YEARS),
                lhs.Sign).Add(Sanitize((BigInteger) rhs.GetField(DatatypeConstants.YEARS),  rhs.Sign));
            buf[1] = Sanitize((BigInteger) lhs.GetField(DatatypeConstants.MONTHS),
                lhs.Sign).Add(Sanitize((BigInteger) rhs.GetField(DatatypeConstants.MONTHS), rhs.Sign));
            buf[2] = Sanitize((BigInteger) lhs.GetField(DatatypeConstants.DAYS),
                lhs.Sign).Add(Sanitize((BigInteger) rhs.GetField(DatatypeConstants.DAYS),   rhs.Sign));
            buf[3] = Sanitize((BigInteger) lhs.GetField(DatatypeConstants.HOURS),
                lhs.Sign).Add(Sanitize((BigInteger) rhs.GetField(DatatypeConstants.HOURS),  rhs.Sign));
            buf[4] = Sanitize((BigInteger) lhs.GetField(DatatypeConstants.MINUTES),
                lhs.Sign).Add(Sanitize((BigInteger) rhs.GetField(DatatypeConstants.MINUTES), rhs.Sign));
            buf[5] = Sanitize((BigDecimal) lhs.GetField(DatatypeConstants.SECONDS),
                lhs.Sign).Add(Sanitize((BigDecimal) rhs.GetField(DatatypeConstants.SECONDS), rhs.Sign));

            // align sign
            AlignSigns(buf, 0, 2); // Y,M
            AlignSigns(buf, 2, 6); // D,h,m,s

            // make sure that the sign bit is consistent across all 6 fields.
            int s = 0;
            for (int i = 0; i < 6; i++) {
                if (s * buf[i].Signum() < 0) {
                    throw new InvalidOperationException();
                }
                if (s == 0) {
                    s = buf[i].Signum();
                }
            }

            return new DurationImpl(
                s >= 0,
                ToBigInteger(Sanitize(buf[0], s),
                    lhs.GetField(DatatypeConstants.YEARS) == null && rhs.GetField(DatatypeConstants.YEARS) == null),
                ToBigInteger(Sanitize(buf[1], s),
                    lhs.GetField(DatatypeConstants.MONTHS) == null && rhs.GetField(DatatypeConstants.MONTHS) == null),
                ToBigInteger(Sanitize(buf[2], s),
                    lhs.GetField(DatatypeConstants.DAYS) == null && rhs.GetField(DatatypeConstants.DAYS) == null),
                ToBigInteger(Sanitize(buf[3], s),
                    lhs.GetField(DatatypeConstants.HOURS) == null && rhs.GetField(DatatypeConstants.HOURS) == null),
                ToBigInteger(Sanitize(buf[4], s),
                    lhs.GetField(DatatypeConstants.MINUTES) == null && rhs.GetField(DatatypeConstants.MINUTES) == null),
                 (buf[5].Signum() == 0
                 && lhs.GetField(DatatypeConstants.SECONDS) == null
                 && rhs.GetField(DatatypeConstants.SECONDS) == null) ? null : Sanitize(buf[5], s));
        }

        private static void AlignSigns(BigDecimal[] buf, int start, int end)
        {
            // align sign
            bool touched;

            do { // repeat until all the sign bits become consistent
                touched = false;
                int s = 0; // sign of the left fields

                for (int i = start; i < end; i++) {
                    if (s * buf[i].Signum() < 0) {
                        // this field has different sign than its left field.
                        touched = true;

                        // compute the number of unit that needs to be borrowed.
                        BigDecimal borrow =
                            buf[i].Abs().Divide(
                                FACTORS[i - 1],
                                BigDecimal.ROUND_UP);
                        if (buf[i].Signum() > 0) {
                            borrow = borrow.Negate();
                        }

                        // update values
                        buf[i - 1] = buf[i - 1].Subtract(borrow);
                        buf[i] = buf[i].Add(borrow.Multiply(FACTORS[i - 1]));
                    }
                    if (buf[i].Signum() != 0) {
                        s = buf[i].Signum();
                    }
                }
            } while (touched);
        }

        /// <summary>
        /// Compute <c>value*signum</c> where value==null is treated as
        /// value==0.
        /// </summary>
        /// <param name="value">Value to sanitize.</param>
        /// <param name="signum">0 to sanitize to 0, > 0 to sanitize to <c>value</c>, < 0 to sanitize to negative <c>value</c>.</param>
        /// <returns>non-null <see cref="BigDecimal"/>.</returns>
        private static BigDecimal Sanitize(BigInteger? value, int signum)
        {
            if (signum == 0 || value == null) {
                return ZERO;
            }
            if (signum > 0) {
                return new BigDecimal(value);
            }
            return new BigDecimal(value.Negate());
        }

        /// <summary>Compute <c>value*signum</c> where <c>value==null</c> is treated as <c>value==0</c>.</summary>
        /// <param name="value">Value to sanitize.</param>
        /// <param name="signum">0 to sanitize to 0, > 0 to sanitize to <c>value</c>, < 0 to sanitize to negative <c>value</c>.</param>
        /// <returns>non-null <see cref="BigDecimal"/>.</returns>
        internal static BigDecimal Sanitize(BigDecimal value, int signum)
        {
            if (signum == 0 || value == null) {
                return ZERO;
            }
            if (signum > 0) {
                return value;
            }
            return value.Negate();
        }

        /// <summary>
        /// Computes a new duration whose value is <c>this-rhs</c>.
        ///
        /// For example:
        /// <pre>
        /// "1 day" - "-3 days" = "4 days"
        /// "1 year" - "1 day" = IllegalStateException
        /// "-(1 hour,50 minutes)" - "-20 minutes" = "-(1hours,30 minutes)"
        /// "15 hours" - "-3 days" = "3 days and 15 hours"
        /// "1 year" - "-1 day" = "1 year and 1 day"
        /// </pre>
        ///
        /// Since there's no way to meaningfully subtract 1 day from 1 month,
        /// there are cases where the operation fails in <see cref="InvalidOperationException"/>.
        ///
        /// Formally the computation is defined as follows.
        /// First, we can assume that two <see cref="Duration"/>s are both positive
        /// without losing generality.  (i.e.,
        /// <c>(-X)-Y=-(X+Y)</c>, <c>X-(-Y)=X+Y</c>,
        /// <c>(-X)-(-Y)=-(X-Y)</c>)
        ///
        /// Then two durations are subtracted field by field.
        /// If the sign of any non-zero field <c>F</c> is different from
        /// the sign of the most significant field,
        /// 1 (if <c>F</c> is negative) or -1 (otherwise)
        /// will be borrowed from the next bigger unit of <c>F</c>.
        ///
        /// This process is repeated until all the non-zero fields have
        /// the same sign.
        ///
        /// If a borrow occurs in the days field (in other words, if
        /// the computation needs to borrow 1 or -1 month to compensate
        /// days), then the computation fails by throwing an
        /// <see cref="InvalidOperationException"/>.
        /// </summary>
        /// <param name="rhs"><c>Duration</c> to substract from this <c>Duration</c>.</param>
        /// <returns>New <c>Duration</c> created from subtracting <c>rhs</c> from this <c>Duration</c>.</returns>
        /// <exception cref="InvalidOperationException">
        /// If two durations cannot be meaningfully subtracted. For
        ///      example, subtracting one day from one month causes
        ///      this exception.
        /// </exception>
        /// <exception cref="NullReferenceException">If the rhs parameter is null.</exception>
        /// <seealso cref="Add"/>
        public override Duration Subtract(Duration rhs)
        {
            return Add(rhs.Negate());
        }

        /// <summary>
        /// Returns a new <see cref="Duration"/> object whose
        /// value is <c>-this</c>.
        ///
        ///
        /// Since the <see cref="Duration"/> class is immutable, this method
        /// doesn't change the value of this object. It simply computes
        /// a new Duration object and returns it.
        /// </summary>
        /// <returns>always return a non-null valid <see cref="Duration"/> object.</returns>
        public override Duration Negate()
        {
            return new DurationImpl(
                signum <= 0,
                years,
                months,
                days,
                hours,
                minutes,
                seconds);
        }

        /// <summary>Returns the sign of this duration in -1,0, or 1.</summary>
        /// <returns>
        /// -1 if this duration is negative, 0 if the duration is zero,
        ///      and 1 if the duration is postive.
        /// </returns>
        public virtual int Signum()
        {
            return signum;
        }

        /// <summary>
        /// Adds this duration to a <see cref="JavaCalendar"/> object.
        ///
        ///
        /// Calls <see cref="JavaCalendar.Add"/> in the
        /// order of YEARS, MONTHS, DAYS, HOURS, MINUTES, SECONDS, and MILLISECONDS
        /// if those fields are present. Because the <see cref="JavaCalendar"/> class
        /// uses int to hold values, there are cases where this method
        /// won't work correctly (for example, if values of fields
        /// exceed the range of int.)
        ///
        ///
        ///
        /// Also, since this duration class is a Gregorian duration, this
        /// method will not work correctly if the given <see cref="JavaCalendar"/>
        /// object is based on some other calendar systems.
        ///
        ///
        ///
        /// Any fractional parts of this <see cref="Duration"/> object
        /// beyond milliseconds will be simply ignored. For example, if
        /// this duration is "P1.23456S", then 1 is added to SECONDS,
        /// 234 is added to MILLISECONDS, and the rest will be unused.
        ///
        ///
        ///
        /// Note that because <see cref="JavaCalendar.Add(int,">int)</see> is using
        /// <c>int</c>, <see cref="Duration"/> with values beyond the
        /// range of <c>int</c> in its fields
        /// will cause overflow/underflow to the given <see cref="JavaCalendar"/>.
        /// <see cref="XMLGregorianCalendar.Add"/> provides the same
        /// basic operation as this method while avoiding
        /// the overflow/underflow issues.
        ///
        /// </summary>
        /// <param name="calendar">A calendar object whose value will be modified.</param>
        /// <exception cref="NullReferenceException">if the calendar parameter is null.</exception>
        public override void AddTo(JavaCalendar calendar)
        {
            calendar.Add(JavaCalendar.YEAR, Years * signum);
            calendar.Add(JavaCalendar.MONTH, Months * signum);
            calendar.Add(JavaCalendar.DAY_OF_MONTH, Days * signum);
            calendar.Add(JavaCalendar.HOUR, Hours * signum);
            calendar.Add(JavaCalendar.MINUTE, Minutes * signum);
            calendar.Add(JavaCalendar.SECOND, Seconds * signum);

            if (seconds != null) {
                BigDecimal fraction =
                    seconds.Subtract(seconds.SetScale(0, BigDecimal.ROUND_DOWN));
                int millisec = fraction.MovePointRight(3).IntValue();
                calendar.Add(JavaCalendar.MILLISECOND, millisec * signum);
            }
        }

        /// <summary>
        /// Adds this duration to a <see cref="JavaDate"/> object.
        ///
        ///
        /// The given date is first converted into
        /// a <see cref="JavaGregorianCalendar"/>, then the duration
        /// is added exactly like the <see cref="AddTo"/> method.
        ///
        ///
        /// The updated time instant is then converted back into a
        /// <see cref="JavaDate"/> object and used to update the given <see cref="JavaDate"/> object.
        ///
        ///
        /// This somewhat redundant computation is necessary to unambiguously
        /// determine the duration of months and years.
        /// </summary>
        /// <param name="date">A date object whose value will be modified.</param>
        /// <exception cref="NullReferenceException">if the date parameter is null.</exception>
        public override void AddTo(JavaDate date)
        {
            JavaCalendar cal = new JavaGregorianCalendar();
            cal.SetTime(date); // this will throw NPE if date==null
            this.AddTo(cal);
            date.SetTime(GetCalendarTimeInMillis(cal));
        }

        /// <summary>
        /// Calls the <see cref="JavaCalendar.GetTimeInMillis"/> method.
        /// Prior to JDK1.4, this method was protected and therefore
        /// cannot be invoked directly.
        ///
        /// In future, this should be replaced by
        /// <c>cal.getTimeInMillis()</c>
        /// </summary>
        private static long GetCalendarTimeInMillis(JavaCalendar cal)
        {
            return cal.GetTime().GetTime();
        }
    }
}
