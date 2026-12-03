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
// (org/apache/xerces/impl/dv/xs/AbstractDateTimeDV.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Jaxp.Datatype;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>
    /// This is the base class of all date/time datatype validators.
    /// It implements common code for parsing, validating and comparing datatypes.
    /// Classes that extend this class, must implement parse() method.
    ///
    /// REVISIT: There are many instance variables, which would cause problems
    ///          when we support grammar caching. A grammar is possibly used by
    ///          two parser instances at the same time, then the same simple type
    ///          decl object can be used to validate two strings at the same time.
    ///          -SG
    /// </summary>
    public abstract class AbstractDateTimeDV : TypeValidator
    {
        //debugging
        private static readonly bool DEBUG = false;

        //define shared variables for date/time
        
        
        //define constants to be used in assigning default values for
        //all date/time excluding duration
        protected internal const int YEAR = 2000;

        protected internal const int MONTH = 01;

        protected internal const int DAY = 01;

        protected internal static readonly DatatypeFactory datatypeFactory = new DatatypeFactoryImpl();

        public override short AllowedFacets
        {
            get
            {
                return ( XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION |XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE |XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE | XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE  | XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE  );
            }
        }

        //getAllowedFacets()
        
        
        // distinguishes between identity and equality for date/time values
        // ie: two values representing the same "moment in time" but with different
        // remembered timezones are now equal but not identical.
        public override bool IsIdentical(object value1, object value2)
        {
            if (!(value1 is DateTimeData) || !(value2 is DateTimeData)) {
                return false;
            }

            DateTimeData v1 = (DateTimeData)value1;
            DateTimeData v2 = (DateTimeData)value2;

            // original timezones must be the same in addition to date/time values
            // being 'equal'
            if ((v1.timezoneHr == v2.timezoneHr) && (v1.timezoneMin == v2.timezoneMin)) {
                return v1.Equals(v2);
            }

            return false;
        }

        //isIdentical()
        
        // the parameters are in compiled form (from getActualValue)
        public override int Compare(object value1, object value2)
        {
            return CompareDates(((DateTimeData)value1),
                    ((DateTimeData)value2), true);
        }

        //compare()
        /// <summary>
        /// Compare algorithm described in dateDime (3.2.7).
        /// Duration datatype overwrites this method
        /// </summary>
        /// <param name="date1">normalized date representation of the first value</param>
        /// <param name="date2">normalized date representation of the second value</param>
        /// <param name="strict">unused</param>
        /// <returns>less, greater, less_equal, greater_equal, equal</returns>
        protected internal virtual short CompareDates(DateTimeData date1, DateTimeData date2, bool strict)
        {
            if (date1.utc == date2.utc) {
                return CompareOrder(date1, date2);
            }
            short c1, c2;

            DateTimeData tempDate = new DateTimeData(null, this);

            if ( date1.utc=='Z' ) {

                //compare date1<=date1<=(date2 with time zone -14)
                //
                CloneDate(date2, tempDate); //clones date1 value to global temporary storage: fTempDate
                tempDate.timezoneHr=14;
                tempDate.timezoneMin = 0;
                tempDate.utc='+';
                Normalize(tempDate);
                c1 = CompareOrder(date1, tempDate);
                if (c1 == LESS_THAN)
                    return c1;

                //compare date1>=(date2 with time zone +14)
                //
                CloneDate(date2, tempDate); //clones date1 value to global temporary storage: tempDate
                tempDate.timezoneHr = -14;
                tempDate.timezoneMin = 0;
                tempDate.utc='-';
                Normalize(tempDate);
                c2 = CompareOrder(date1, tempDate);
                if (c2 == GREATER_THAN)
                    return c2;

                return INDETERMINATE;
            }
            else if ( date2.utc=='Z' ) {

                //compare (date1 with time zone -14)<=date2
                //
                CloneDate(date1, tempDate); //clones date1 value to global temporary storage: tempDate
                tempDate.timezoneHr = -14;
                tempDate.timezoneMin = 0;
                tempDate.utc='-';
                if (DEBUG) {
                    Console.Out.WriteLine("tempDate=" + DateToString(tempDate));
                }
                Normalize(tempDate);
                c1 = CompareOrder(tempDate, date2);
                if (DEBUG) {
                    Console.Out.WriteLine("date=" + DateToString(date2));
                    Console.Out.WriteLine("tempDate=" + DateToString(tempDate));
                }
                if (c1 == LESS_THAN)
                    return c1;

                //compare (date1 with time zone +14)<=date2
                //
                CloneDate(date1, tempDate); //clones date1 value to global temporary storage: tempDate
                tempDate.timezoneHr = 14;
                tempDate.timezoneMin = 0;
                tempDate.utc='+';
                Normalize(tempDate);
                c2 = CompareOrder(tempDate, date2);
                if (DEBUG) {
                    Console.Out.WriteLine("tempDate=" + DateToString(tempDate));
                }
                if (c2 == GREATER_THAN)
                    return c2;

                return INDETERMINATE;
            }
            return INDETERMINATE;
        }

        /// <summary>Given normalized values, determines order-relation between two date/time objects.</summary>
        /// <param name="date1">date/time object</param>
        /// <param name="date2">date/time object</param>
        /// <returns>0 if date1 and date2 are equal, a value less than 0 if date1 is less than date2, a value greater than 0 if date1 is greater than date2</returns>
        protected internal virtual short CompareOrder(DateTimeData date1, DateTimeData date2)
        {
            if(date1.position < 1) {
                if (date1.year < date2.year)
                    return -1;
                if (date1.year > date2.year)
                    return 1;
            }
            if(date1.position < 2) {
                if (date1.month < date2.month)
                    return -1;
                if (date1.month > date2.month)
                    return 1;
            }
            if (date1.day < date2.day)
                return -1;
            if (date1.day > date2.day)
                return 1;
            if (date1.hour < date2.hour)
                return -1;
            if (date1.hour > date2.hour)
                return 1;
            if (date1.minute < date2.minute)
                return -1;
            if (date1.minute > date2.minute)
                return 1;
            if (date1.second < date2.second)
                return -1;
            if (date1.second > date2.second)
                return 1;
            if (date1.utc < date2.utc)
                return -1;
            if (date1.utc > date2.utc)
                return 1;
            return 0;
        }

        /// <summary>Parses time hh:mm:ss.sss and time zone if any.</summary>
        /// <param name="buffer">a time in the format <c>hh:mm:ss.sss</c></param>
        /// <param name="start">the start position</param>
        /// <param name="end">the end position</param>
        /// <param name="data">the output from parsing the string</param>
        /// <exception cref="Exception">if an error occurs while parsing the string</exception>
        protected internal virtual void GetTime(string buffer, int start, int end, DateTimeData data)
        {

            int stop = start+2;

            //get hours (hh)
            data.hour=ParseInt(buffer, start,stop);

            //get minutes (mm)

            if (buffer[stop++]!=':') {
                throw new Exception("Error in parsing time zone" );
            }
            start = stop;
            stop = stop+2;
            data.minute=ParseInt(buffer, start,stop);

            //get seconds (ss)
            if (buffer[stop++]!=':') {
                throw new Exception("Error in parsing time zone" );
            }

            //find UTC sign if any
            int sign = FindUTCSign(buffer, start, end);

            //get seconds (ms)
            start = stop;
            stop = sign < 0 ? end : sign;
            data.second = ParseSecond(buffer, start, stop);

            //parse UTC time zone (hh:mm)
            if (sign > 0) {
                GetTimeZone(buffer, data, sign, end);
            }
        }

        /// <summary>Parses date CCYY-MM-DD</summary>
        /// <param name="buffer">a date in the format <c>CCYY-MM-DD</c></param>
        /// <param name="start">start position</param>
        /// <param name="end">end position</param>
        /// <param name="date">the output from parsing the string</param>
        /// <exception cref="Exception">if an error occurs while parsing the string</exception>
        protected internal virtual int GetDate(string buffer, int start, int end, DateTimeData date)
        {

            start = GetYearMonth(buffer, start, end, date);

            if (buffer[start++] !='-') {
                throw new Exception("CCYY-MM must be followed by '-' sign");
            }
            int stop = start + 2;
            date.day=ParseInt(buffer, start, stop);
            return stop;
        }

        /// <summary>Parses date CCYY-MM.</summary>
        /// <param name="buffer">a string in which a Year/Month value exists in the format <c>CCYY-MM</c></param>
        /// <param name="start">start position</param>
        /// <param name="end">end position</param>
        /// <param name="date">the output from parsing the string</param>
        /// <exception cref="Exception">if an error occurs while parsing the string</exception>
        protected internal virtual int GetYearMonth(string buffer, int start, int end, DateTimeData date)
        {

            if ( buffer[0]=='-' ) {
                // REVISIT: date starts with preceding '-' sign
                //          do we have to do anything with it?
                //
                start++;
            }
            int i = IndexOf(buffer, start, end, '-');
            if ( i==-1 ) throw new Exception("Year separator is missing or misplaced");
            int length = i-start;
            if (length<4) {
                throw new Exception("Year must have 'CCYY' format");
            }
            else if (length > 4 && buffer[start]=='0'){
                throw new Exception("Leading zeros are required if the year value would otherwise have fewer than four digits; otherwise they are forbidden");
            }
            date.year= ParseIntYear(buffer, i);
            if (buffer[i]!='-') {
                throw new Exception("CCYY must be followed by '-' sign");
            }
            start = ++i;
            i = start +2;
            date.month=ParseInt(buffer, start, i);
            return i; //fStart points right after the MONTH
        }

        /// <summary>
        /// Shared code from Date and YearMonth datatypes.
        /// Finds if time zone sign is present
        /// </summary>
        /// <param name="buffer">a string in which a TimeZone value exists</param>
        /// <param name="start">start position</param>
        /// <param name="end">end position</param>
        /// <param name="date">the output from parsing the string</param>
        /// <exception cref="Exception">if an error occurs while parsing the string</exception>
        protected internal virtual void ParseTimeZone(string buffer, int start, int end, DateTimeData date)
        {

            //fStart points right after the date

            if ( start < end ) {
                if (!IsNextCharUTCSign(buffer, start, end)) {
                    throw new Exception ("Error in month parsing");
                }
                else {
                    GetTimeZone(buffer, date, start, end);
                }
            }
        }

        /// <summary>Parses time zone: 'Z' or {+,-} followed by  hh:mm</summary>
        /// <param name="buffer">a string in which a TimeZone value exists</param>
        /// <param name="data">the output from parsing the string</param>
        /// <param name="sign">the index of the timezone's sign</param>
        /// <param name="end">the index of the timezone's end position</param>
        /// <exception cref="Exception">if an error occurs while parsing the string</exception>
        protected internal virtual void GetTimeZone(string buffer, DateTimeData data, int sign, int end)
        {
            data.utc=buffer[sign];

            if ( buffer[sign] == 'Z' ) {
                if (end>(++sign)) {
                    throw new Exception("Error in parsing time zone");
                }
                return;
            }
            if ( sign<=(end-6) ) {

                int negate = buffer[sign] == '-'?-1:1;
                //parse hr
                int stop = ++sign+2;
                data.timezoneHr = negate*ParseInt(buffer, sign, stop);
                if (buffer[stop++]!=':') {
                    throw new Exception("Error in parsing time zone" );
                }

                //parse min
                data.timezoneMin = negate*ParseInt(buffer, stop, stop+2);

                if ( stop+2!=end ) {
                    throw new Exception("Error in parsing time zone");
                }
                if(data.timezoneHr != 0 || data.timezoneMin != 0)
                    data.normalized = false;
            }
            else {
                throw new Exception("Error in parsing time zone");
            }
            if ( DEBUG ) {
                Console.Out.WriteLine("time[hh]="+data.timezoneHr + " time[mm]=" +data.timezoneMin);
            }
        }

        /// <summary>Computes index of given char within StringBuffer</summary>
        /// <param name="buffer">a string in which to search</param>
        /// <param name="start">start position</param>
        /// <param name="end">end position</param>
        /// <param name="ch">character to look for in StringBuffer</param>
        /// <returns>index of ch within StringBuffer or -1 if not found</returns>
        protected internal virtual int IndexOf(string buffer, int start, int end, char ch)
        {
            for ( int i=start;i<end;i++ ) {
                if ( buffer[i] == ch ) {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Validates given date/time object according to W3C PR Schema
        /// [D.1 ISO 8601 Conventions]
        /// </summary>
        /// <param name="data">the datetime to validate</param>
        protected internal virtual void ValidateDateTime(DateTimeData data)
        {

            //REVISIT: should we throw an exception for not valid dates
            //          or reporting an error message should be sufficient?

            /*
             * XML Schema 1.1 - RQ-123: Allow year 0000 in date related types.
             */
            if (!Constants.SCHEMA_1_1_SUPPORT && data.year==0 ) {
                throw new Exception("The year \"0000\" is an illegal year value");

            }

            if ( data.month<1 || data.month>12 ) {
                throw new Exception("The month must have values 1 to 12");

            }

            //validate days
            if ( data.day>MaxDayInMonthFor(data.year, data.month) || data.day<1 ) {
                throw new Exception("The day must have values 1 to 31");
            }

            //validate hours
            if ( data.hour>23 || data.hour<0 ) {
                if (data.hour == 24 && data.minute == 0 && data.second == 0) {
                    data.hour = 0;
                    if (++data.day > MaxDayInMonthFor(data.year, data.month)) {
                        data.day = 1;
                        if (++data.month > 12) {
                            data.month = 1;
                            if (Constants.SCHEMA_1_1_SUPPORT) {
                                ++data.year;
                            }
                            else if (++data.year == 0) {
                                data.year = 1;
                            }
                        }
                    }
                }
                else {
                    throw new Exception("Hour must have values 0-23, unless 24:00:00");
                }
            }

            //validate
            if ( data.minute>59 || data.minute<0 ) {
                throw new Exception("Minute must have values 0-59");
            }

            //validate
            if ( data.second>=60 || data.second<0 ) {
                throw new Exception("Second must have values 0-59");

            }

            //validate
            if ( data.timezoneHr>14 || data.timezoneHr<-14 ) {
                throw new Exception("Time zone should have range -14:00 to +14:00");
            }
            else {
                if((data.timezoneHr == 14 || data.timezoneHr == -14) && data.timezoneMin != 0)
                    throw new Exception("Time zone should have range -14:00 to +14:00");
                else if(data.timezoneMin > 59 || data.timezoneMin < -59)
                    throw new Exception("Minute must have values 0-59");
            }
        }

        /// <summary>Return index of UTC char: 'Z', '+', '-'</summary>
        /// <param name="buffer">a string in which to search</param>
        /// <param name="start">start position</param>
        /// <param name="end">end position</param>
        /// <returns>index of the UTC character that was found</returns>
        protected internal virtual int FindUTCSign(string buffer, int start, int end)
        {
            int c;
            for ( int i=start;i<end;i++ ) {
                c=buffer[i];
                if ( c == 'Z' || c=='+' || c=='-' ) {
                    return i;
                }

            }
            return -1;
        }

        /// <summary>Returns <c>true</c> if the character at start is 'Z', '+', or '-'.</summary>
        /// <param name="buffer">a string in which to search</param>
        /// <param name="start">start position</param>
        /// <param name="end">end position</param>
        /// <returns>true if the character at start is 'Z', '+', or '-'</returns>
        protected internal bool IsNextCharUTCSign(string buffer, int start, int end)
        {
            if (start < end) {
                char c = buffer[start];
                return (c == 'Z' || c == '+' || c == '-');
            }
            return false;
        }

        /// <summary>Given start and end position, parses string value</summary>
        /// <param name="buffer">string to parse</param>
        /// <param name="start">start position</param>
        /// <param name="end">end position</param>
        /// <returns>return integer representation of characters</returns>
        protected internal virtual int ParseInt(string buffer, int start, int end)
        {
            //REVISIT: more testing on this parsing needs to be done.
            int radix=10;
            int result = 0;
            int digit=0;
            int limit = -int.MaxValue;
            int multmin = limit / radix;
            int i = start;
            do {
                digit = GetDigit(buffer[i]);
                if ( digit < 0 ) throw new FormatException("'" + buffer + "' has wrong format");
                if ( result < multmin ) throw new FormatException("'" + buffer + "' has wrong format");
                result *= radix;
                if ( result < limit + digit ) throw new FormatException("'" + buffer + "' has wrong format");
                result -= digit;

            }while ( ++i < end );
            return -result;
        }

        // parse Year differently to support negative value.
        protected internal virtual int ParseIntYear(string buffer, int end)
        {
            int radix=10;
            int result = 0;
            bool negative = false;
            int i=0;
            int limit;
            int multmin;
            int digit=0;

            if (buffer[0] == '-'){
                negative = true;
                limit = int.MinValue;
                i++;

            }
            else{
                limit = -int.MaxValue;
            }
            multmin = limit / radix;
            while (i < end)
            {
                digit = GetDigit(buffer[i++]);
                if (digit < 0) throw new FormatException("'" + buffer + "' has wrong format");
                if (result < multmin) throw new FormatException("'" + buffer + "' has wrong format");
                result *= radix;
                if (result < limit + digit) throw new FormatException("'" + buffer + "' has wrong format");
                result -= digit;
            }

            if (negative)
            {
                if (i > 1) return result;
                else throw new FormatException("'" + buffer + "' has wrong format");
            }
            return -result;
        }

        /// <summary>If timezone present - normalize dateTime  [E Adding durations to dateTimes]</summary>
        /// <param name="date">CCYY-MM-DDThh:mm:ss+03</param>
        protected internal virtual void Normalize(DateTimeData date)
        {

            // REVISIT: we have common code in addDuration() for durations
            //          should consider reorganizing it.
            //

            //add minutes (from time zone)
            int negate = -1;

            if ( DEBUG ) {
                Console.Out.WriteLine("==>date.minute"+date.minute);
                Console.Out.WriteLine("==>date.timezoneMin" +date.timezoneMin);
            }
            int temp = date.minute + negate * date.timezoneMin;
            int carry = FQuotient(temp, 60);
            date.minute= Mod(temp, 60, carry);

            if ( DEBUG ) {
                Console.Out.WriteLine("==>carry: " + carry);
            }
            //add hours
            temp = date.hour + negate * date.timezoneHr + carry;
            carry = FQuotient(temp, 24);
            date.hour=Mod(temp, 24, carry);
            if ( DEBUG ) {
                Console.Out.WriteLine("==>date.hour"+date.hour);
                Console.Out.WriteLine("==>carry: " + carry);
            }

            date.day=date.day+carry;

            while ( true ) {
                temp=MaxDayInMonthFor(date.year, date.month);
                if (date.day<1) {
                    date.day = date.day + MaxDayInMonthFor(date.year, date.month-1);
                    carry=-1;
                }
                else if ( date.day>temp ) {
                    date.day=date.day-temp;
                    carry=1;
                }
                else {
                    break;
                }
                temp=date.month+carry;
                date.month=Modulo(temp, 1, 13);
                date.year=date.year+FQuotient(temp, 1, 13);
                if(date.year == 0 && !Constants.SCHEMA_1_1_SUPPORT) {
                    date.year = (date.timezoneHr < 0 || date.timezoneMin < 0)?1:-1;
                }
            }
            date.utc='Z';
        }

        /// <param name="date"></param>
        protected internal virtual void SaveUnnormalized(DateTimeData date)
        {
            date.unNormYear = date.year;
            date.unNormMonth = date.month;
            date.unNormDay = date.day;
            date.unNormHour = date.hour;
            date.unNormMinute = date.minute;
            date.unNormSecond = date.second;
        }

        /// <summary>Resets object representation of date/time</summary>
        /// <param name="data">date/time object</param>
        protected internal virtual void ResetDateObj(DateTimeData data)
        {
            data.year = 0;
            data.month = 0;
            data.day = 0;
            data.hour = 0;
            data.minute = 0;
            data.second = 0;
            data.utc = 0;
            data.timezoneHr = 0;
            data.timezoneMin = 0;
        }

        /// <summary>
        /// Given {year,month} computes maximum
        /// number of days for given month
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns>integer containg the number of days in a given month</returns>
        protected internal virtual int MaxDayInMonthFor(int year, int month)
        {
            //validate days
            if ( month==4 || month==6 || month==9 || month==11 ) {
                return 30;
            }
            else if ( month==2 ) {
                if ( IsLeapYear(year) ) {
                    return 29;
                }
                else {
                    return 28;
                }
            }
            else {
                return 31;
            }
        }

        private bool IsLeapYear(int year)
        {

            //REVISIT: should we take care about Julian calendar?
            return((year%4 == 0) && ((year%100 != 0) || (year%400 == 0)));
        }

        //
        // help function described in W3C PR Schema [E Adding durations to dateTimes]
        //
        protected internal virtual int Mod(int a, int b, int quotient)
        {
            //modulo(a, b) = a - fQuotient(a,b)*b
            return (a - quotient*b) ;
        }

        //
        // help function described in W3C PR Schema [E Adding durations to dateTimes]
        //
        protected internal virtual int FQuotient(int a, int b)
        {

            //fQuotient(a, b) = the greatest integer less than or equal to a/b
            return (int)Math.Floor((float)a/b);
        }

        //
        // help function described in W3C PR Schema [E Adding durations to dateTimes]
        //
        protected internal virtual int Modulo(int temp, int low, int high)
        {
            //modulo(a - low, high - low) + low
            int a = temp - low;
            int b = high - low;
            return (Mod(a, b, FQuotient(a, b)) + low) ;
        }

        //
        // help function described in W3C PR Schema [E Adding durations to dateTimes]
        //
        protected internal virtual int FQuotient(int temp, int low, int high)
        {
            //fQuotient(a - low, high - low)

            return FQuotient(temp - low, high - low);
        }

        protected internal virtual string DateToString(DateTimeData date)
        {
            StringBuilder message = new StringBuilder(25);
            Append(message, date.year, 4);
            message.Append('-');
            Append(message, date.month, 2);
            message.Append('-');
            Append(message, date.day, 2);
            message.Append('T');
            Append(message, date.hour, 2);
            message.Append(':');
            Append(message, date.minute, 2);
            message.Append(':');
            Append(message, date.second);
            Append(message, (char)date.utc, 0);
            return message.ToString();
        }

        protected internal void Append(StringBuilder message, int value, int nch)
        {
            if (value == int.MinValue) {
                message.Append(value);
                return;
            }
            if (value < 0) {
                message.Append('-');
                value = -value;
            }
            if (nch == 4) {
                if (value < 10)
                    message.Append("000");
                else if (value < 100)
                    message.Append("00");
                else if (value < 1000)
                    message.Append('0');
                message.Append(value);
            }
            else if (nch == 2) {
                if (value < 10)
                    message.Append('0');
                message.Append(value);
            }
            else {
                if (value != 0)
                    message.Append((char)value);
            }
        }

        protected internal void Append(StringBuilder message, double value)
        {
            if (value < 0) {
                message.Append('-');
                value = -value;
            }
            if (value < 10) {
                message.Append('0');
            }
            Append2(message, value);
        }

        protected internal void Append2(StringBuilder message, double value)
        {
            int intValue = (int) value;
            if (value == intValue) {
                message.Append(intValue);
            }
            else {
                Append3(message, value);
            }
        }

        private void Append3(StringBuilder message, double value)
        {
            string d = JavaString.ValueOf(value);
            int eIndex = d.IndexOf('E');
            if (eIndex == -1) {
                message.Append(d);
                return;
            }
            int exp;
            if (value < 1) {
                // Need to convert from scientific notation of the form
                // n.nnn...E-N (N >= 4) to a normal decimal value.
                try {
                    exp = ParseInt(d, eIndex+2, d.Length);
                }
                // This should never happen.
                // It's only possible if String.valueOf(double) is broken.
                catch (Exception) {
                    message.Append(d);
                    return;
                }
                message.Append("0.");
                for (int i = 1; i < exp; ++i) {
                    message.Append('0');
                }
                // Remove trailing zeros.
                int end = eIndex - 1;
                while (end > 0) {
                    char c = d[end];
                    if (c != '0') {
                        break;
                    }
                    --end;
                }
                // Now append the digits to the end. Skip over the decimal point.
                for (int i = 0; i <= end; ++i) {
                    char c = d[i];
                    if (c != '.') {
                        message.Append(c);
                    }
                }
            }
            else {
                // Need to convert from scientific notation of the form
                // n.nnn...EN (N >= 7) to a normal decimal value.
                try {
                    exp = ParseInt(d, eIndex+1, d.Length);
                }
                // This should never happen.
                // It's only possible if String.valueOf(double) is broken.
                catch (Exception) {
                    message.Append(d);
                    return;
                }
                int integerEnd = exp + 2;
                for (int i = 0; i < eIndex; ++i) {
                    char c = d[i];
                    if (c != '.') {
                        if (i == integerEnd) {
                            message.Append('.');
                        }
                        message.Append(c);
                    }
                }
                // Append trailing zeroes if necessary.
                for (int i = integerEnd - eIndex; i > 0; --i) {
                    message.Append('0');
                }
            }
        }

        protected internal virtual double ParseSecond(string buffer, int start, int end)
        {
            int dot = -1;
            for (int i = start; i < end; i++) {
                char ch = buffer[i];
                if (ch == '.')
                    dot = i;
                else if (ch > '9' || ch < '0')
                    throw new FormatException("'" + buffer + "' has wrong format");
            }
            if (dot == -1) {
                if (start+2 != end)
                    throw new FormatException("'" + buffer + "' has wrong format");
            }
            else if (start+2 != dot || dot+1 == end) {
                throw new FormatException("'" + buffer + "' has wrong format");
            }
            return JavaDouble.Parse(buffer.Substring(start, end - start));
        }

        //
        //Private help functions
        //
        private void CloneDate(DateTimeData finalValue, DateTimeData tempDate)
        {
            tempDate.year = finalValue.year;
            tempDate.month = finalValue.month;
            tempDate.day = finalValue.day;
            tempDate.hour = finalValue.hour;
            tempDate.minute = finalValue.minute;
            tempDate.second = finalValue.second;
            tempDate.utc = finalValue.utc;
            tempDate.timezoneHr = finalValue.timezoneHr;
            tempDate.timezoneMin = finalValue.timezoneMin;
        }

        /// <summary>Represents date time data</summary>
        // PORT: Java uses this internal type in protected internal member signatures; C# needs the same access.
        protected internal sealed class DateTimeData : XSDateTime
        {
            internal int year, month, day, hour, minute, utc;

            internal double second;

            internal int timezoneHr, timezoneMin;

            private string originalValue;

            internal bool normalized = true;

            internal int unNormYear;

            internal int unNormMonth;

            internal int unNormDay;

            internal int unNormHour;

            internal int unNormMinute;

            internal double unNormSecond;

            // used for comparisons - to decide the 'interesting' portions of
            // a date/time based data type.
            internal int position;

            // a pointer to the type that was used go generate this data
            // note that this is not the actual simple type, but one of the
            // statically created XXXDV objects, so this won't cause any GC problem.
            internal readonly AbstractDateTimeDV type;

            private string canonical;

            public DateTimeData(string originalValue, AbstractDateTimeDV type)
            {
                this.originalValue = originalValue;
                this.type = type;
            }

            public DateTimeData(int year, int month, int day, int hour, int minute, double second, int utc, string originalValue, bool normalized, AbstractDateTimeDV type)
            {
                this.year = year;
                this.month = month;
                this.day = day;
                this.hour = hour;
                this.minute = minute;
                this.second = second;
                this.utc = utc;
                this.type = type;
                this.originalValue = originalValue;
            }

            public override bool Equals(object obj)
            {
                if (!(obj is DateTimeData))
                    return false;
                return type.CompareDates(this, (DateTimeData)obj, true)==0;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override string ToString()
            {
                if (canonical == null) {
                    canonical = type.DateToString(this);
                }
                return canonical;
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getYear()
            */
            public int Years
            {
                get
                {
                    if(type is DurationDV)
                        return 0;
                    return normalized?year:unNormYear;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getMonth()
            */
            public int Months
            {
                get
                {
                    if(type is DurationDV) {
                        return year*12 + month;
                    }
                    return normalized?month:unNormMonth;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getDay()
            */
            public int Days
            {
                get
                {
                    if(type is DurationDV)
                        return 0;
                    return normalized?day:unNormDay;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getHour()
            */
            public int Hours
            {
                get
                {
                    if(type is DurationDV)
                        return 0;
                    return normalized?hour:unNormHour;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getMinutes()
            */
            public int Minutes
            {
                get
                {
                    if(type is DurationDV)
                        return 0;
                    return normalized?minute:unNormMinute;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getSeconds()
            */
            public double Seconds
            {
                get
                {
                    if(type is DurationDV) {
                        return day*24*60*60 + hour*60*60 + minute*60 + second;
                    }
                    return normalized?second:unNormSecond;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#hasTimeZone()
            */
            public bool HasTimeZone()
            {
                return utc != 0;
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getTimeZoneHours()
            */
            public int TimeZoneHours
            {
                get
                {
                    return timezoneHr;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getTimeZoneMinutes()
            */
            public int TimeZoneMinutes
            {
                get
                {
                    return timezoneMin;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getLexicalValue()
            */
            public string LexicalValue
            {
                get
                {
                    return originalValue;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#normalize()
            */
            public XSDateTime Normalize()
            {
                if(!normalized) {
                    DateTimeData dt = (DateTimeData)this.Clone();
                    dt.normalized = true;
                    return dt;
                }
                return this;
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#isNormalized()
            */
            public bool IsNormalized
            {
                get
                {
                    return normalized;
                }
            }

            public object Clone()
            {
                DateTimeData dt = new DateTimeData(this.year, this.month, this.day, this.hour,
                            this.minute, this.second, this.utc, this.originalValue, this.normalized, this.type);
                dt.canonical = this.canonical;
                dt.position = position;
                dt.timezoneHr = this.timezoneHr;
                dt.timezoneMin = this.timezoneMin;
                dt.unNormYear = this.unNormYear;
                dt.unNormMonth = this.unNormMonth;
                dt.unNormDay = this.unNormDay;
                dt.unNormHour = this.unNormHour;
                dt.unNormMinute = this.unNormMinute;
                dt.unNormSecond = this.unNormSecond;
                return dt;
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getXMLGregorianCalendar()
            */
            public XMLGregorianCalendar XMLGregorianCalendar
            {
                get
                {
                    return type.GetXMLGregorianCalendar(this);
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.datatypes.XSDateTime#getDuration()
            */
            public Duration Duration
            {
                get
                {
                    return type.GetDuration(this);
                }
            }

            /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }

        protected internal virtual XMLGregorianCalendar GetXMLGregorianCalendar(DateTimeData data)
        {
            return null;
        }

        protected internal virtual Duration GetDuration(DateTimeData data)
        {
            return null;
        }

        protected internal BigDecimal GetFractionalSecondsAsBigDecimal(DateTimeData data)
        {
            StringBuilder buf = new StringBuilder();
            Append3(buf, data.unNormSecond);
            string value = buf.ToString();
            int index = value.IndexOf('.');
            if (index == -1) {
                return null;
            }
            value = value.Substring(index);
            BigDecimal _val = new BigDecimal(value);
            if (_val.CompareTo(BigDecimal.ValueOf(0)) == 0) {
                return null;
            }
            return _val;
        }
    }
}
