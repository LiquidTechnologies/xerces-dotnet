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
// (org/apache/xerces/impl/dv/xs/DateDV.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for <c>date</c> datatype (W3C Schema datatypes)</summary>
    public class DateDV : DateTimeDV
    {
        /// <summary>Number of minutes in an hour.</summary>
        private const int MINUTES_PER_HOUR = 60;

        /// <summary>Number of minutes in a day.</summary>
        private const int MINUTES_PER_DAY = 24 * MINUTES_PER_HOUR;

        /// <summary>Largest recoverable time zone offset in minutes.</summary>
        private const int MAX_TIMEZONE_MINUTES = 12 * MINUTES_PER_HOUR;

        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return Parse(content, context.TypeValidatorHelper.IsXMLSchema11);
            } catch (Exception){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "date"});
            }
        }

        /// <summary>Parses, validates and computes normalized version of dateTime object</summary>
        /// <param name="str">
        /// The lexical representation of dateTime object CCYY-MM-DD
        ///               with possible time zone Z or (-),(+)hh:mm
        /// </param>
        /// <returns>normalized dateTime representation</returns>
        /// <exception cref="SchemaDateTimeException">Invalid lexical representation</exception>
        protected internal override DateTimeData Parse(string str, bool isXMLSchema11)
        {
            DateTimeData date = new DateTimeData(str, this);
            int len = str.Length;

            int end = GetDate(str, 0, len, date);
            ParseTimeZone(str, end, len, date);

            //validate and normalize
            //REVISIT: do we need SchemaDateTimeException?
            ValidateDateTime(date, isXMLSchema11);

            //save unnormalized values
            SaveUnnormalized(date);

            if (date.utc!=0 && date.utc!='Z') {
                Normalize(date);
            }
            return date;
        }

        protected internal override int GetDate(string buffer, int start, int end, DateTimeData date)
        {
            int endDate = base.GetDate(buffer, start, end, date);
            // Date values have no time component. Use noon so normalizing the
            // time zone does not move the date.
            date.hour = 12;
            return endDate;
        }

        protected internal override string DateToString(DateTimeData date)
        {
            StringBuilder message = new StringBuilder(25);
            Append(message, date.year, 4);
            message.Append('-');
            Append(message, date.month, 2);
            message.Append('-');
            Append(message, date.day, 2);
            if (date.HasTimeZone()) {
                int timezone = date.timezoneHr * MINUTES_PER_HOUR + date.timezoneMin;
                if (timezone == 0) {
                    message.Append('Z');
                }
                else {
                    // The recoverable time zone is in the range (-12:00, +12:00].
                    if (timezone <= -MAX_TIMEZONE_MINUTES) {
                        timezone += MINUTES_PER_DAY;
                    }
                    else if (timezone > MAX_TIMEZONE_MINUTES) {
                        timezone -= MINUTES_PER_DAY;
                    }
                    int hours = timezone / MINUTES_PER_HOUR;
                    int minutes = timezone % MINUTES_PER_HOUR;
                    message.Append(timezone < 0 ? '-' : '+');
                    Append(message, Math.Abs(hours), 2);
                    message.Append(':');
                    Append(message, Math.Abs(minutes), 2);
                }
            }
            return message.ToString();
        }

        protected internal override XMLGregorianCalendar GetXMLGregorianCalendar(DateTimeData date)
        {
            return datatypeFactory.NewXMLGregorianCalendar(date.unNormYear, date.unNormMonth,
                    date.unNormDay, DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    date.HasTimeZone() ? (date.timezoneHr * MINUTES_PER_HOUR + date.timezoneMin) : DatatypeConstants.FIELD_UNDEFINED);
        }
    }
}
