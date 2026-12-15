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
// (org/apache/xerces/impl/dv/xs/DateTimeDV.java, commit 12a1d295).

using System;
using System.Numerics;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for &lt;dateTime&gt; datatype (W3C Schema Datatypes)</summary>
    public class DateTimeDV : AbstractDateTimeDV
    {
        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return Parse(content, context.TypeValidatorHelper.IsXMLSchema11);
            } catch (Exception){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "dateTime"});
            }
        }

        /// <summary>Parses, validates and computes normalized version of dateTime object</summary>
        /// <param name="str">
        /// The lexical representation of dateTime object CCYY-MM-DDThh:mm:ss.sss
        ///               with possible time zone Z or (-),(+)hh:mm
        /// </param>
        /// <returns>normalized dateTime representation</returns>
        /// <exception cref="SchemaDateTimeException">Invalid lexical representation</exception>
        protected internal virtual DateTimeData Parse(string str, bool isXMLSchema11)
        {
            DateTimeData date = new DateTimeData(str, this);
            int len = str.Length;

            int end = IndexOf(str, 0, len, 'T');

            // both time and date
            int dateEnd = GetDate(str, 0, end, date);
            GetTime(str, end+1, len, date);

            //Check the separator character between Date and Time
            if (dateEnd != end) {
                throw new Exception(str
                        + " is an invalid dateTime dataype value. "
                        + "Invalid character(s) seprating date and time values.");
            }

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

        protected internal override XMLGregorianCalendar GetXMLGregorianCalendar(DateTimeData date)
        {
            return datatypeFactory.NewXMLGregorianCalendar(new BigInteger(date.unNormYear), date.unNormMonth,
                    date.unNormDay, date.unNormHour, date.unNormMinute,
                    (int)date.unNormSecond, date.unNormSecond != 0 ? GetFractionalSecondsAsBigDecimal(date) : null,
                    date.HasTimeZone() ? (date.timezoneHr * 60 + date.timezoneMin) : DatatypeConstants.FIELD_UNDEFINED);
        }
    }
}
