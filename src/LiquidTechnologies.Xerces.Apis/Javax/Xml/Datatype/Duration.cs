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

//$Id: Duration.java 759828 2009-03-30 01:26:29Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/datatype/Duration.java, commit 12a1d295).

using System;
using System.Globalization;
using System.Numerics;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype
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
    ///
    /// For example, 30 days cannot be meaningfully compared to one month.
    /// The <see cref="Compare(Duration">duration)</see> method implements this
    /// relationship.
    ///
    /// See the <see cref="IsLongerThan"/> method for details about
    /// the order relationship among <c>Duration</c> objects.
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
    /// the <c>Duration</c> class can only deal with finite precision
    /// decimal numbers. For example, one cannot represent 1 sec divided by 3.
    ///
    /// However, you could substitute a division by 3 with multiplying
    /// by numbers such as 0.3 or 0.333.
    ///
    /// <h2>Range of allowed values</h2>
    ///
    /// Because some operations of <c>Duration</c> rely on <see cref="JavaCalendar"/>
    /// even though <see cref="Duration"/> can hold very large or very small values,
    /// some of the methods may not work correctly on such <c>Duration</c>s.
    /// The impacted methods document their dependency on <see cref="JavaCalendar"/>.
    /// </summary>
    /// <seealso cref="XMLGregorianCalendar.Add"/>
    public abstract class Duration
    {
        /// <summary>
        /// Return the name of the XML Schema date/time type that this instance
        /// maps to. Type is computed based on fields that are set,
        /// i.e. <see cref="IsSet(DatatypeConstants.Field">field)</see> == <c>true</c>.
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
        ///       <td><see cref="DatatypeConstants.DURATION"/></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.DURATION_DAYTIME"/></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///     </tr>
        ///     <tr>
        ///       <td><see cref="DatatypeConstants.DURATION_YEARMONTH"/></td>
        ///       <td>X</td>
        ///       <td>X</td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///       <td></td>
        ///     </tr>
        ///   </tbody>
        /// </table>
        /// </summary>
        /// <returns>
        /// one of the following constants:
        ///   <see cref="DatatypeConstants.DURATION"/>,
        ///   <see cref="DatatypeConstants.DURATION_DAYTIME"/> or
        ///   <see cref="DatatypeConstants.DURATION_YEARMONTH"/>.
        /// </returns>
        /// <exception cref="InvalidOperationException">If the combination of set fields does not match one of the XML Schema date/time datatypes.</exception>
        public virtual QName XMLSchemaType
        {
            get
            {

                bool yearSet = IsSet(DatatypeConstants.YEARS);
                bool monthSet = IsSet(DatatypeConstants.MONTHS);
                bool daySet = IsSet(DatatypeConstants.DAYS);
                bool hourSet = IsSet(DatatypeConstants.HOURS);
                bool minuteSet = IsSet(DatatypeConstants.MINUTES);
                bool secondSet = IsSet(DatatypeConstants.SECONDS);

                // DURATION
                if (yearSet
                        && monthSet
                        && daySet
                        && hourSet
                        && minuteSet
                        && secondSet) {
                    return DatatypeConstants.DURATION;
                }

                // DURATION_DAYTIME
                if (!yearSet
                        && !monthSet
                        && daySet
                        && hourSet
                        && minuteSet
                        && secondSet) {
                    return DatatypeConstants.DURATION_DAYTIME;
                }

                // DURATION_YEARMONTH
                if (yearSet
                        && monthSet
                        && !daySet
                        && !hourSet
                        && !minuteSet
                        && !secondSet) {
                    return DatatypeConstants.DURATION_YEARMONTH;
                }

                // nothing matches
                // PORT: JavaString.ValueOf writes the flags as Java does ("true", not "True").
                throw new InvalidOperationException(
                        "javax.xml.datatype.Duration#getXMLSchemaType():"
                        + " this Duration does not match one of the XML Schema date/time datatypes:"
                        + " year set = " + JavaString.ValueOf(yearSet)
                        + " month set = " + JavaString.ValueOf(monthSet)
                        + " day set = " + JavaString.ValueOf(daySet)
                        + " hour set = " + JavaString.ValueOf(hourSet)
                        + " minute set = " + JavaString.ValueOf(minuteSet)
                        + " second set = " + JavaString.ValueOf(secondSet)
                );
            }
        }

        /// <summary>Returns the sign of this duration in -1,0, or 1.</summary>
        /// <returns>
        /// -1 if this duration is negative, 0 if the duration is zero,
        ///      and 1 if the duration is positive.
        /// </returns>
        public abstract int Sign { get; }

        /// <summary>
        /// Get the years value of this <c>Duration</c> as an <c>int</c> or <c>0</c> if not present.
        ///
        /// <c>getYears()</c> is a convenience method for
        /// <see cref="GetField(DatatypeConstants.Field">field) getField(DatatypeConstants.YEARS)</see>.
        ///
        /// As the return value is an <c>int</c>, an incorrect value will be returned for <c>Duration</c>s
        /// with years that go beyond the range of an <c>int</c>.
        /// Use <see cref="GetField(DatatypeConstants.Field">field) getField(DatatypeConstants.YEARS)</see> to avoid possible loss of precision.
        /// </summary>
        /// <returns>If the years field is present, return its value as an <c>int</c>, else return <c>0</c>.</returns>
        public virtual int Years
        {
            get
            {
                return GetFieldValueAsInt(DatatypeConstants.YEARS);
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
        public virtual int Months
        {
            get
            {
                return GetFieldValueAsInt(DatatypeConstants.MONTHS);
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
        public virtual int Days
        {
            get
            {
                return GetFieldValueAsInt(DatatypeConstants.DAYS);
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
        public virtual int Hours
        {
            get
            {
                return GetFieldValueAsInt(DatatypeConstants.HOURS);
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
        public virtual int Minutes
        {
            get
            {
                return GetFieldValueAsInt(DatatypeConstants.MINUTES);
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
        public virtual int Seconds
        {
            get
            {
                return GetFieldValueAsInt(DatatypeConstants.SECONDS);
            }
        }

        /// <summary>
        /// Returns the length of the duration in milliseconds.
        ///
        /// If the seconds field carries more digits than millisecond order,
        /// those will be simply discarded (or in other words, rounded to zero.)
        /// For example, for any Calendar value <c>x</c>,
        /// <pre>
        /// <c>new Duration("PT10.00099S").getTimeInMills(x) == 10000</c>.
        /// <c>new Duration("-PT10.00099S").getTimeInMills(x) == -10000</c>.
        /// </pre>
        ///
        ///
        /// Note that this method uses the <see cref="AddTo"/> method,
        /// which may work incorrectly with <c>Duration</c> objects with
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
        public virtual long GetTimeInMillis(JavaCalendar startInstant)
        {
            JavaCalendar cal = (JavaCalendar) startInstant.Clone();
            AddTo(cal);
            return GetCalendarTimeInMillis(cal)
            - GetCalendarTimeInMillis(startInstant);
        }

        /// <summary>
        /// Returns the length of the duration in milliseconds.
        ///
        /// If the seconds field carries more digits than millisecond order,
        /// those will be simply discarded (or in other words, rounded to zero.)
        /// For example, for any <c>Date</c> value <c>x</c>,
        /// <pre>
        /// <c>new Duration("PT10.00099S").getTimeInMills(x) == 10000</c>.
        /// <c>new Duration("-PT10.00099S").getTimeInMills(x) == -10000</c>.
        /// </pre>
        ///
        ///
        /// Note that this method uses the <see cref="AddTo"/> method,
        /// which may work incorrectly with <c>Duration</c> objects with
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
        public virtual long GetTimeInMillis(JavaDate startInstant)
        {
            JavaCalendar cal = new JavaGregorianCalendar();
            cal.SetTime(startInstant);
            this.AddTo(cal);
            return GetCalendarTimeInMillis(cal) - startInstant.GetTime();
        }

        /// <summary>
        /// Gets the value of a field.
        ///
        /// Fields of a duration object may contain arbitrary large value.
        /// Therefore this method is designed to return a <see cref="Number"/> object.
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
        ///      a non-null non-negative <see cref="Number"/> object that
        ///      represents its value. If it is not present, return null.
        ///      For YEARS, MONTHS, DAYS, HOURS, and MINUTES, this method
        ///      returns a <see cref="BigInteger"/> object. For SECONDS, this
        ///      method returns a <see cref="BigDecimal"/>.
        /// </returns>
        /// <exception cref="NullReferenceException">If the <c>field</c> is <c>null</c>.</exception>
        public abstract object? GetField(DatatypeConstants.Field field);

        /// <summary>Gets the value of a field as an <c>int</c>.</summary>
        /// <param name="field">
        /// one of the six Field constants (YEARS,MONTHS,DAYS,HOURS,
        ///      MINUTES, or SECONDS.)
        /// </param>
        /// <returns>
        /// If the field is present, return its value as an <c>int</c>,
        ///      else return <c>0</c>.
        /// </returns>
        private int GetFieldValueAsInt(DatatypeConstants.Field field)
        {
            object? n = GetField(field);
            if (n != null) {
                return JavaNumber.IntValue(n);
            }
            return 0;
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
        public abstract bool IsSet(DatatypeConstants.Field field);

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
        /// Firstly, we can assume that two <c>Duration</c>s to be added
        /// are both positive without losing generality (i.e.,
        /// <c>(-X)+Y=Y-X</c>, <c>X+(-Y)=X-Y</c>,
        /// <c>(-X)+(-Y)=-(X+Y)</c>)
        ///
        ///
        /// Addition of two positive <c>Duration</c>s are simply defined as
        /// field by field addition where missing fields are treated as 0.
        ///
        /// A field of the resulting <c>Duration</c> will be unset if and
        /// only if respective fields of two input <c>Duration</c>s are unset.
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
        public abstract Duration Add(Duration rhs);

        /// <summary>
        /// Adds this duration to a <see cref="JavaCalendar"/> object.
        ///
        ///
        /// Calls <see cref="JavaCalendar.Add"/> in the
        /// order of YEARS, MONTHS, DAYS, HOURS, MINUTES, SECONDS, and MILLISECONDS
        /// if those fields are present. Because the <see cref="JavaCalendar"/> class
        /// uses int to hold values, there are cases where this method
        /// won't work correctly (for example if values of fields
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
        /// Any fractional parts of this <c>Duration</c> object
        /// beyond milliseconds will be simply ignored. For example, if
        /// this duration is "P1.23456S", then 1 is added to SECONDS,
        /// 234 is added to MILLISECONDS, and the rest will be unused.
        ///
        ///
        ///
        /// Note that because <see cref="JavaCalendar.Add(int,">int)</see> is using
        /// <c>int</c>, <c>Duration</c> with values beyond the
        /// range of <c>int</c> in its fields
        /// will cause overflow/underflow to the given <see cref="JavaCalendar"/>.
        /// <see cref="XMLGregorianCalendar.Add"/> provides the same
        /// basic operation as this method while avoiding
        /// the overflow/underflow issues.
        /// </summary>
        /// <param name="calendar">A calendar object whose value will be modified.</param>
        /// <exception cref="NullReferenceException">if the calendar parameter is null.</exception>
        public abstract void AddTo(JavaCalendar calendar);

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
        public virtual void AddTo(JavaDate date)
        {

            // check data parameter
            if (date == null) {
                throw new NullReferenceException(
                        "Cannot call "
                        + this.GetType().Name
                        + "#addTo(Date date) with date == null."
                );
            }

            JavaCalendar cal = new JavaGregorianCalendar();
            cal.SetTime(date);
            this.AddTo(cal);
            date.SetTime(GetCalendarTimeInMillis(cal));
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
        /// First, we can assume that two <c>Duration</c>s are both positive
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
        /// <param name="rhs"><c>Duration</c> to subtract from this <c>Duration</c>.</param>
        /// <returns>New <c>Duration</c> created from subtracting <c>rhs</c> from this <c>Duration</c>.</returns>
        /// <exception cref="InvalidOperationException">
        /// If two durations cannot be meaningfully subtracted. For
        ///      example, subtracting one day from one month causes
        ///      this exception.
        /// </exception>
        /// <exception cref="NullReferenceException">If the rhs parameter is null.</exception>
        /// <seealso cref="Add"/>
        public virtual Duration Subtract(Duration rhs)
        {
            return Add(rhs.Negate());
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
        public virtual Duration Multiply(int factor)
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
        /// Since the <c>Duration</c> class is immutable, this method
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
        /// <returns>returns a non-null valid <c>Duration</c> object</returns>
        /// <exception cref="InvalidOperationException">
        /// if operation produces fraction in
        /// the months field.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// if the <c>factor</c> parameter is
        /// <c>null</c>.
        /// </exception>
        public abstract Duration Multiply(BigDecimal factor);

        /// <summary>
        /// Returns a new <c>Duration</c> object whose
        /// value is <c>-this</c>.
        ///
        ///
        /// Since the <c>Duration</c> class is immutable, this method
        /// doesn't change the value of this object. It simply computes
        /// a new Duration object and returns it.
        /// </summary>
        /// <returns>always return a non-null valid <c>Duration</c> object.</returns>
        public abstract Duration Negate();

        /// <summary>
        /// Converts the years and months fields into the days field
        /// by using a specific time instant as the reference point.
        ///
        /// For example, duration of one month normalizes to 31 days
        /// given the start time instance "July 8th 2003, 17:40:32".
        ///
        /// Formally, the computation is done as follows:
        /// <ol>
        ///  <li>the given Calendar object is cloned</li>
        ///  <li>the years, months and days fields will be added to the <see cref="JavaCalendar"/> object
        ///      by using the <see cref="JavaCalendar.Add"/> method</li>
        ///  <li>the difference between the two Calendars in computed in milliseconds and converted to days,
        ///     if a remainder occurs due to Daylight Savings Time, it is discarded</li>
        ///  <li>the computed days, along with the hours, minutes and seconds
        ///      fields of this duration object is used to construct a new
        ///      Duration object.</li>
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
        public abstract Duration NormalizeWith(JavaCalendar startTimeInstant);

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
        public abstract int Compare(Duration duration);

        /// <summary>
        /// Checks if this duration object is strictly longer than
        /// another <c>Duration</c> object.
        ///
        /// Duration X is "longer" than Y if and only if X>Y
        /// as defined in the section 3.2.6.2 of the XML Schema 1.0
        /// specification.
        ///
        /// For example, "P1D" (one day) > "PT12H" (12 hours) and
        /// "P2Y" (two years) > "P23M" (23 months).
        /// </summary>
        /// <param name="duration"><c>Duration</c> to test this <c>Duration</c> against.</param>
        /// <exception cref="NotSupportedException">
        /// If the underlying implementation
        ///   cannot reasonably process the request, e.g. W3C XML Schema allows for
        ///   arbitrarily large/small/precise values, the request may be beyond the
        ///   implementations capability.
        /// </exception>
        /// <exception cref="NullReferenceException">If <c>duration</c> is null.</exception>
        /// <returns>
        /// true if the duration represented by this object
        ///      is longer than the given duration. false otherwise.
        /// </returns>
        /// <seealso cref="IsShorterThan"/>
        /// <seealso cref="Compare"/>
        public virtual bool IsLongerThan(Duration duration)
        {
            return Compare(duration) == DatatypeConstants.GREATER;
        }

        /// <summary>
        /// Checks if this duration object is strictly shorter than
        /// another <c>Duration</c> object.
        /// </summary>
        /// <param name="duration"><c>Duration</c> to test this <c>Duration</c> against.</param>
        /// <returns>
        /// <c>true</c> if <c>duration</c> parameter is shorter than this <c>Duration</c>,
        ///   else <c>false</c>.
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// If the underlying implementation
        ///   cannot reasonably process the request, e.g. W3C XML Schema allows for
        ///   arbitrarily large/small/precise values, the request may be beyond the
        ///   implementations capability.
        /// </exception>
        /// <exception cref="NullReferenceException">if <c>duration</c> is null.</exception>
        /// <seealso cref="IsLongerThan"/>
        /// <seealso cref="Compare"/>
        public virtual bool IsShorterThan(Duration duration)
        {
            return Compare(duration) == DatatypeConstants.LESSER;
        }

        /// <summary>
        /// Checks if this duration object has the same duration
        /// as another <c>Duration</c> object.
        ///
        /// For example, "P1D" (1 day) is equal to "PT24H" (24 hours).
        ///
        /// Duration X is equal to Y if and only if time instant
        /// t+X and t+Y are the same for all the test time instants
        /// specified in the section 3.2.6.2 of the XML Schema 1.0
        /// specification.
        ///
        /// Note that there are cases where two <c>Duration</c>s are
        /// "incomparable" to each other, like one month and 30 days.
        /// For example,
        /// <pre>
        /// !new Duration("P1M").isShorterThan(new Duration("P30D"))
        /// !new Duration("P1M").isLongerThan(new Duration("P30D"))
        /// !new Duration("P1M").equals(new Duration("P30D"))
        /// </pre>
        /// </summary>
        /// <param name="duration">A non-null valid <c>Duration</c> object.</param>
        /// <returns>
        /// <c>true</c> if this duration is the same length as
        ///         <c>duration</c>.
        ///      <c>false</c> if <c>duration</c> is not a
        ///         <c>Duration</c> object, is <c>null</c>,
        ///         or its length is different from this duration.
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// If the underlying implementation
        ///   cannot reasonably process the request, e.g. W3C XML Schema allows for
        ///   arbitrarily large/small/precise values, the request may be beyond the
        ///   implementations capability.
        /// </exception>
        /// <seealso cref="Compare"/>
        public override bool Equals(object? duration)
        {
            if (duration == this) {
                return true;
            }
            if (duration is Duration) {
                return Compare((Duration) duration) == DatatypeConstants.EQUAL;
            }
            return false;
        }

        /// <summary>Returns a hash code consistent with the definition of the equals method.</summary>
        /// <seealso cref="object.HashCode"/>
        public abstract override int GetHashCode();

        /// <summary>
        /// Returns a <c>String</c> representation of this <c>Duration</c> <c>Object</c>.
        ///
        /// The result is formatted according to the XML Schema 1.0 specification and can be always parsed back later into the
        /// equivalent <c>Duration</c> <c>Object</c> by <see cref="DatatypeFactory.NewDuration(String">lexicalRepresentation)</see>.
        ///
        /// Formally, the following holds for any <c>Duration</c>
        /// <c>Object</c> x:
        /// <pre>
        /// new Duration(x.toString()).equals(x)
        /// </pre>
        /// </summary>
        /// <returns>A non-<c>null</c> valid <c>String</c> representation of this <c>Duration</c>.</returns>
        public override string ToString()
        {

            StringBuilder buf = new StringBuilder();

            if (Sign < 0) {
                buf.Append('-');
            }
            buf.Append('P');

            BigInteger? years = (BigInteger?) GetField(DatatypeConstants.YEARS);
            if (years != null) {
                buf.Append(years).Append('Y');
            }

            BigInteger? months = (BigInteger?) GetField(DatatypeConstants.MONTHS);
            if (months != null) {
                buf.Append(months).Append('M');
            }

            BigInteger? days = (BigInteger?) GetField(DatatypeConstants.DAYS);
            if (days != null) {
                buf.Append(days).Append('D');
            }

            BigInteger? hours = (BigInteger?) GetField(DatatypeConstants.HOURS);
            BigInteger? minutes = (BigInteger?) GetField(DatatypeConstants.MINUTES);
            BigDecimal? seconds = (BigDecimal?) GetField(DatatypeConstants.SECONDS);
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
        /// Calls the <see cref="JavaCalendar.GetTimeInMillis"/> method.
        /// Prior to JDK1.4, this method was protected and therefore
        /// cannot be invoked directly.
        ///
        /// TODO: In future, this should be replaced by <c>cal.getTimeInMillis()</c>.
        /// </summary>
        /// <param name="cal"><c>Calendar</c> to get time in milliseconds.</param>
        /// <returns>Milliseconds of <c>cal</c>.</returns>
        private static long GetCalendarTimeInMillis(JavaCalendar cal)
        {
            return cal.GetTime().GetTime();
        }
    }
}
