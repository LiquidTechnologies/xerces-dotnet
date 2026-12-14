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
// (org/apache/xerces/impl/dv/xs/DayDV.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for <c>Day</c> datatype (W3C Schema datatypes)</summary>
    public class DayDV : AbstractDateTimeDV
    {
        //size without time zone: ---09
        private const int DAY_SIZE = 5;

        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return Parse(content, context.TypeValidatorHelper.IsXMLSchema11);
            } catch (Exception){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "gDay"});
            }
        }

        /// <summary>Parses, validates and computes normalized version of gDay object</summary>
        /// <param name="str">
        /// The lexical representation of gDay object ---DD
        ///               with possible time zone Z or (-),(+)hh:mm
        ///               Pattern: ---(\\d\\d)(Z|(([-+])(\\d\\d)(:(\\d\\d))?
        /// </param>
        /// <returns>normalized date representation</returns>
        /// <exception cref="SchemaDateTimeException">Invalid lexical representation</exception>
        protected internal virtual DateTimeData Parse(string str, bool isXMLSchema11)
        {
             DateTimeData date = new DateTimeData(str, this);
             int len = str.Length;

             if (str[0]!='-' || str[1]!='-' || str[2]!='-') {
                 throw new SchemaDateTimeException ("Error in day parsing");
             }

             //initialize values
             date.year=YEAR;
             date.month=MONTH;

             date.day=ParseInt(str, 3,5);

             if ( DAY_SIZE<len ) {
                 if (!IsNextCharUTCSign(str, DAY_SIZE, len)) {
                     throw new SchemaDateTimeException ("Error in day parsing");
                 }
                 else {
                     GetTimeZone(str, date, DAY_SIZE, len);
                 }
             }

            //validate and normalize
             ValidateDateTime(date, isXMLSchema11);

             //save unnormalized values
             SaveUnnormalized(date);

             if ( date.utc!=0 && date.utc!='Z' ) {
                 Normalize(date);
             }
             date.position = 2;
             return date;
        }

        /// <summary>Converts gDay object representation to String</summary>
        /// <param name="date">gDay object</param>
        /// <returns>lexical representation of gDay: ---DD with an optional time zone sign</returns>
        protected internal override string DateToString(DateTimeData date)
        {
            StringBuilder message = new StringBuilder(6);
            message.Append('-');
            message.Append('-');
            message.Append('-');
            Append(message, date.day, 2);
            Append(message, (char)date.utc, 0);
            return message.ToString();
        }

        protected internal override XMLGregorianCalendar GetXMLGregorianCalendar(DateTimeData date)
        {
            return datatypeFactory.NewXMLGregorianCalendar(DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    date.unNormDay, DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    date.HasTimeZone() ? date.timezoneHr * 60 + date.timezoneMin : DatatypeConstants.FIELD_UNDEFINED);
        }
    }
}
