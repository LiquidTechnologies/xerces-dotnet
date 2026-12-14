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
// (org/apache/xerces/impl/dv/xs/MonthDV.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Validator for &lt;gMonth&gt; datatype (W3C Schema Datatypes)</summary>
    public class MonthDV : AbstractDateTimeDV
    {
        /// <summary>Convert a string to a compiled form</summary>
        /// <param name="content">The lexical representation of gMonth</param>
        /// <returns>a valid and normalized gMonth object</returns>
        public override object GetActualValue(string content, ValidationContext context)
        {
            try{
                return Parse(content, context.TypeValidatorHelper.IsXMLSchema11);
            } catch (Exception){
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "gMonth"});
            }
        }

        /// <summary>Parses, validates and computes normalized version of gMonth object</summary>
        /// <param name="str">
        /// The lexical representation of gMonth object --MM
        ///               with possible time zone Z or (-),(+)hh:mm
        /// </param>
        /// <returns>normalized date representation</returns>
        /// <exception cref="SchemaDateTimeException">Invalid lexical representation</exception>
        protected internal virtual DateTimeData Parse(string str, bool isXMLSchema11)
        {
            DateTimeData date = new DateTimeData(str, this);
            int len = str.Length;

            //set constants
            date.year=YEAR;
            date.day=DAY;
            if (str[0]!='-' || str[1]!='-') {
                throw new SchemaDateTimeException("Invalid format for gMonth: "+str);
            }
            int stop = 4;
            date.month=ParseInt(str,2,stop);

            // REVISIT: allow both --MM and --MM-- now.
            // need to remove the following 4 lines to disallow --MM--
            // when the errata is offically in the rec.
            if (str.Length >= stop+2 &&
                str[stop] == '-' && str[stop+1] == '-') {
                stop += 2;
            }
            if (stop < len) {
                if (!IsNextCharUTCSign(str, stop, len)) {
                    throw new SchemaDateTimeException ("Error in month parsing: "+str);
                }
                else {
                    GetTimeZone(str, date, stop, len);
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

        /**
        * Overwrite compare algorithm to optimize month comparison
        *
        * REVISIT: this one is lack of the third parameter: boolean strict, so it
        *          doesn't override the method in the base. But maybe this method
        *          is not correctly implemented, and I did encounter errors when
        *          trying to add the extra parameter. I'm leaving it as is. -SG
        *
        * @param date1
        * @param date2
        * @return less, greater, equal, indeterminate
        */
        /*protected  short compareDates(DateTimeData date1, DateTimeData date2) {
        
        if ( date1.utc==date2.utc ) {
        return (short)((date1.month>=date2.month)?(date1.month>date2.month)?1:0:-1);
        }
        
        if ( date1.utc=='Z' || date2.utc=='Z' ) {
        
        if ( date1.month==date2.month ) {
        //--05--Z and --05--
        return INDETERMINATE;
        }
        if ( (date1.month+1 == date2.month || date1.month-1 == date2.month) ) {
        //--05--Z and (--04-- or --05--)
        //REVISIT: should this case be less than or equal?
        //         maxExclusive should fail but what about maxInclusive
        //
        return INDETERMINATE;
        }
        }
        
        if ( date1.month<date2.month ) {
        return -1;
        }
        else {
        return 1;
        }
        
        }*/
        /// <summary>Converts month object representation to String</summary>
        /// <param name="date">month object</param>
        /// <returns>lexical representation of month: --MM with an optional time zone sign</returns>
        protected internal override string DateToString(DateTimeData date)
        {
            StringBuilder message = new StringBuilder(5);
            message.Append('-');
            message.Append('-');
            Append(message, date.month, 2);
            Append(message, (char)date.utc, 0);
            return message.ToString();
        }

        protected internal override XMLGregorianCalendar GetXMLGregorianCalendar(DateTimeData date)
        {
            return datatypeFactory.NewXMLGregorianCalendar(DatatypeConstants.FIELD_UNDEFINED, date.unNormMonth,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    DatatypeConstants.FIELD_UNDEFINED, DatatypeConstants.FIELD_UNDEFINED,
                    date.HasTimeZone() ? date.timezoneHr * 60 + date.timezoneMin : DatatypeConstants.FIELD_UNDEFINED);
        }
    }
}
