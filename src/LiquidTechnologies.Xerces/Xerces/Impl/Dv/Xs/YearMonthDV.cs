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
// (org/apache/xerces/impl/dv/xs/YearMonthDV.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for &lt;gYearMonth&gt; datatype (W3C Schema Datatypes)</summary>
    public class YearMonthDV : AbstractDateTimeDV
    {
        /// <summary>Convert a string to a compiled form</summary>
        /// <param name="content">The lexical representation of gYearMonth</param>
        /// <returns>a valid and normalized gYearMonth object</returns>
        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return Parse(content, context.TypeValidatorHelper.IsXMLSchema11);
            } catch (Exception){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "gYearMonth"});
            }
        }

        /// <summary>Parses, validates and computes normalized version of gYearMonth object</summary>
        /// <param name="str">
        /// The lexical representation of gYearMonth object CCYY-MM
        ///               with possible time zone Z or (-),(+)hh:mm
        /// </param>
        /// <returns>normalized date representation</returns>
        /// <exception cref="SchemaDateTimeException">Invalid lexical representation</exception>
        protected internal virtual DateTimeData Parse(string str, bool isXMLSchema11)
        {
            DateTimeData date = new DateTimeData(str, this);
            int len = str.Length;

            // get date
            int end = GetYearMonth(str, 0, len, date);
            date.day = DAY;
            ParseTimeZone(str, end, len, date);

            //validate and normalize

            ValidateDateTime(date, isXMLSchema11);

            //save unnormalized values
            SaveUnnormalized(date);

            if ( date.utc!=0 && date.utc!='Z' ) {
                Normalize(date);
            }
            date.position = 0;
            return date;
        }

        protected internal override string DateToString(DateTimeData date)
        {
            StringBuilder message = new StringBuilder(25);
            Append(message, date.year, 4);
            message.Append('-');
            Append(message, date.month, 2);
            Append(message, (char)date.utc, 0);
            return message.ToString();
        }

        protected internal override XMLGregorianCalendar GetXMLGregorianCalendar(DateTimeData date)
        {
            return datatypeFactory.NewXMLGregorianCalendar(date.unNormYear, date.unNormMonth, DatatypeConstants.FIELD_UNDEFINED,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    date.HasTimeZone() ? date.timezoneHr * 60 + date.timezoneMin : DatatypeConstants.FIELD_UNDEFINED);
        }
    }
}
