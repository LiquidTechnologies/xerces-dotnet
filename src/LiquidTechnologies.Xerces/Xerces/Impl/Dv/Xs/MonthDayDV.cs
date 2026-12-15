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
// (org/apache/xerces/impl/dv/xs/MonthDayDV.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for &lt;gMonthDay&gt; datatype (W3C Schema Datatypes)</summary>
    public class MonthDayDV : AbstractDateTimeDV
    {
        //size without time zone: --MM-DD
        private const int MONTHDAY_SIZE = 7;

        /// <summary>Convert a string to a compiled form</summary>
        /// <param name="content">The lexical representation of gMonthDay</param>
        /// <returns>a valid and normalized gMonthDay object</returns>
        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return Parse(content, context.TypeValidatorHelper.IsXMLSchema11);
            } catch (Exception){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "gMonthDay"});
            }
        }

        /// <summary>Parses, validates and computes normalized version of gMonthDay object</summary>
        /// <param name="str">
        /// The lexical representation of gMonthDay object --MM-DD
        ///               with possible time zone Z or (-),(+)hh:mm
        /// </param>
        /// <returns>normalized date representation</returns>
        /// <exception cref="SchemaDateTimeException">Invalid lexical representation</exception>
        protected internal virtual DateTimeData Parse(string str, bool isXMLSchema11)
        {
            DateTimeData date = new DateTimeData(str, this);
            int len = str.Length;

            //initialize
            date.year=YEAR;

            if (str[0]!='-' || str[1]!='-') {
                throw new SchemaDateTimeException("Invalid format for gMonthDay: "+str);
            }
            date.month=ParseInt(str, 2, 4);
            int start=4;

            if (str[start++]!='-') {
                throw new SchemaDateTimeException("Invalid format for gMonthDay: " + str);
            }

            date.day=ParseInt(str, start, start+2);

            if ( MONTHDAY_SIZE<len ) {
                if (!IsNextCharUTCSign(str, MONTHDAY_SIZE, len)) {
                    throw new SchemaDateTimeException ("Error in month parsing:" +str);
                }
                else {
                    GetTimeZone(str, date, MONTHDAY_SIZE, len);
                }
            }
            //validate and normalize

            ValidateDateTime(date, isXMLSchema11);

            //save unnormalized values
            SaveUnnormalized(date);

            if ( date.utc!=0 && date.utc!='Z' ) {
                Normalize(date);
            }
            date.position = 1;
            return date;
        }

        /// <summary>Converts gMonthDay object representation to String</summary>
        /// <param name="date">gmonthDay object</param>
        /// <returns>lexical representation of month: --MM-DD with an optional time zone sign</returns>
        protected internal override string DateToString(DateTimeData date)
        {
            StringBuilder message = new StringBuilder(8);
            message.Append('-');
            message.Append('-');
            Append(message, date.month, 2);
            message.Append('-');
            Append(message, date.day, 2);
            Append(message, (char)date.utc, 0);
            return message.ToString();
        }

        protected internal override XMLGregorianCalendar GetXMLGregorianCalendar(DateTimeData date)
        {
            return datatypeFactory.NewXMLGregorianCalendar(DatatypeConstants.FIELD_UNDEFINED, date.unNormMonth, date.unNormDay,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    date.HasTimeZone() ? date.timezoneHr * 60 + date.timezoneMin : DatatypeConstants.FIELD_UNDEFINED);
        }
    }
}
