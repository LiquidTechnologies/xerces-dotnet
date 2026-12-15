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
// (org/apache/xerces/xs/datatypes/XSDateTime.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;

namespace LiquidTechnologies.Xerces.Xs.Datatypes
{
    /// <summary>
    /// Interface to expose the values for all date-time related types. The following
    /// table shows the methods defined for various XML Schema 1.0 built-in types. 'X'
    /// marks whether a particular method is defined for a particular type. Accessing undefined
    /// methods may return unexpected values.
    ///
    /// <table border="1">
    /// <caption>Mappings between XML Schema 1.0 date-time related types and their supported accessors</caption>
    /// <tr>
    /// <td> XML Schema Datatype </td>
    /// <td> getYears() </td>
    /// <td> getMonths() </td>
    /// <td> getDays() </td>
    /// <td> getHours() </td>
    /// <td> getMinutes() </td>
    /// <td> getSeconds() </td>
    /// <td> getTimeZoneHours() </td>
    /// <td> getTimeZoneMinutes() </td>
    /// <td> getXMLGregorianCalendar() </td>
    /// <td> getDuration() </td>
    /// <td> hasTimeZone() </td>
    /// <td> normalize() </td>
    /// <td> isNormalized() </td>
    /// <td> getLexicalValue() </td>
    /// </tr>
    /// <tr>
    /// <td> gYear </td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> gMonth </td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> gDay </td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> gYearMonth </td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> gMonthDay </td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> date </td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> time </td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> datetime </td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// <td>X</td>
    /// </tr>
    /// <tr>
    /// <td> duration </td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>-</td>
    /// <td>X</td>
    /// </tr>
    /// </table>
    /// </summary>
    public interface XSDateTime
    {
        /// <summary>
        /// Returns the years for this <c>xs:dateTime</c> or <c>xs:date</c> (YYYY).
        ///
        /// Note that year may be a negative value. This getter is only used for
        /// <c>xs:dateTime</c> and <c>xs:date</c>
        ///
        /// </summary>
        /// <returns>years - can be negative for date-time related types;</returns>
        int Years { get; }

        /// <summary>
        /// Returns the months for this <c>xs:dateTime</c>, <c>xs:date</c>, or <c>xs:duration</c> (MM).
        ///
        /// This getter is only used for <c>xs:dateTime</c>, <c>xs:date</c>,
        /// and <c>xs:duration</c> types.
        ///
        /// </summary>
        /// <returns>
        /// months - can be negative only for duration types;
        ///                  For duration types, it returns years*12 + months
        /// </returns>
        int Months { get; }

        /// <summary>
        /// Returns the days for this <c>xs:dateTime</c> or <c>xs:date</c>(DD).
        /// This getter is only used for <c>xs:dateTime</c> and <c>xs:date</c> types.
        /// </summary>
        /// <returns>days - cannot be negative;</returns>
        int Days { get; }

        /// <summary>Returns the hours for this <c>xs:dateTime</c> (hh).</summary>
        /// <returns>hours - cannot be negative;</returns>
        int Hours { get; }

        /// <summary>Returns the minutes for this <c>xs:dateTime</c> (mm).</summary>
        /// <returns>minutes - cannot be negative;</returns>
        int Minutes { get; }

        /// <summary>
        /// Returns the seconds for this <c>xs:dateTime</c> (ss).
        ///
        /// Note that <c>xs:duration</c> can have negative values for seconds.
        ///
        /// </summary>
        /// <returns>
        /// seconds - can be negative only for durations;
        ///                   For duration types, it returns days*24*3600 + hours*3600
        ///                                                  + minutes*60 + seconds
        /// </returns>
        double Seconds { get; }

        /// <summary>Returns true when timezone is specified in the original lexical value.</summary>
        /// <returns>boolean (true when timezone is specified in the original lexical value)</returns>
        bool HasTimeZone();

        /// <summary>Returns timezone hours.</summary>
        /// <returns>timezone hours (for GMT-xx:xx this will be negative)</returns>
        int TimeZoneHours { get; }

        /// <summary>Returns timezone minutes.</summary>
        /// <returns>timezone minutes (for GMT-xx:xx this will be negative)</returns>
        int TimeZoneMinutes { get; }

        /// <returns>the original lexical value</returns>
        string LexicalValue { get; }

        /// <returns>
        /// a new date-time related object with normalized values
        ///         (has no effect on objects already normalized)
        /// </returns>
        XSDateTime Normalize();

        /// <summary>
        /// Returns whether a date-time related object is normalized or not.
        /// This is only useful for <c>xs:dateTime</c> that have timezone
        /// </summary>
        /// <returns>
        /// whether a date-time related object is normalized or not
        ///         (value is not useful for types where timezone is not specified)
        /// </returns>
        bool IsNormalized { get; }

        /// <returns>an un-normalized XMLGregorianCalendar (if applicable otherwise null)</returns>
        XMLGregorianCalendar XMLGregorianCalendar { get; }

        /// <summary>Returns the duration if the datatype is a <c>xs:duration</c> otherwise null.</summary>
        /// <returns>a Duration (only if the datatype is a <c>xs:duration</c> otherwise null)</returns>
        Duration Duration { get; }
    }
}
