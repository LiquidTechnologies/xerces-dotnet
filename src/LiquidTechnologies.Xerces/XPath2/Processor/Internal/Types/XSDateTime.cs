/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 273760 - wrong namespace for functions and data types
 *     Mukul Gandhi - improved string_value() implementation (motivated by bug, 281822)
 *     David Carver - bug 282223 - implementation of xs:duration.
 *                  - bug 262765 - additional tweak to convert 24:00:00 to 00:00:00
 *     David Carver - bug 280547 - fix dates for comparison 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 380326 - result of addition of xs:dateTime and xs:dayTimeDuration values is erroneous sometimes
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSDateTime.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of a date and time (and optional timezone)</summary>
    public class XSDateTime : CalendarType, CmpEq, CmpLt, CmpGt, MathMinus, MathPlus
    {
        private const string XS_DATE_TIME = "xs:dateTime";

        private JavaCalendar _calendar;

        private bool _timezoned;

        private XSDuration _tz;

        private int ADD_OPN = 0;

        private int SUBTRACT_OPN = 1;

        /// <summary>Initiates a new representation of a supplied date and time</summary>
        /// <param name="cal">The Calendar representation of the date and time to be stored</param>
        /// <param name="tz">The timezone of the date to be stored.</param>
        public XSDateTime(JavaCalendar cal, XSDuration tz)
        {
            _calendar = cal;

            _tz = tz;

            if (tz == null)
                _timezoned = false;
            else
                _timezoned = true;
        }

        public XSDateTime(JavaCalendar cal)
        {
            _calendar = cal;

            if (_tz == null)
                _timezoned = false;
            else
                _timezoned = true;
        }

        /// <summary>Creates a copy of this date and time representation</summary>
        /// <returns>A copy of this date and time representation</returns>
        public virtual object Clone()
        {
            JavaCalendar c = (JavaCalendar) Calendar().Clone();
            XSDuration t = Tz();

            if (t != null)
                t = (XSDuration) t.Clone();

            return new XSDateTime(c, t);
        }

        /// <summary>Inititates a new representation of the current date and time</summary>
        public XSDateTime() : this(new JavaGregorianCalendar(), null)
        {
        }

        /// <summary>Retrieves the datatype name</summary>
        /// <returns>"dateTime" which is the dataype name</returns>
        public override string Type_name()
        {
            return "dateTime";
        }

        /// <summary>Check to see if a character is numeric</summary>
        /// <param name="x">Character to be tested</param>
        /// <returns>True if the character is numeric. False otherwise.</returns>
        public static bool Is_digit(char x)
        {
            if ('0' <= x && x <= '9')
                return true;
            return false;
        }

        /// <summary>
        /// Parses a String representation of a date and time and retrieves the year,
        /// month and day from it
        /// </summary>
        /// <param name="str">The String representation of the date (and optional timezone)</param>
        /// <returns>
        /// Integer array of size 3. Element 1 is the year, element 2 is the
        ///         month and element 3 is the day
        /// </returns>
        public static int[] Parse_date(string str)
        {
            int state = 0; // 0 expect year or minus
            // 1 getting year
            // 2 getting month
            // 3 getting day

            int[] ret = new int[3];

            for (int i = 0; i < ret.Length; i++)
                ret[i] = 0;

            string token = "";
            for (int i = 0; i < str.Length; i++) {
                char x = str[i];

                switch (state) {
                case 0:
                    if (Is_digit(x)) {
                        token += x;
                    } else if (x == '-') {
                        token += x;
                    } else
                        return null;
                    state = 1;
                    break;

                case 1:
                    // we got the year in theory...
                    if (x == '-') {

                        // check out the unsigned year
                        string uy = token;
                        if (uy.StartsWith("-", StringComparison.Ordinal))
                            uy = uy.Substring(1, uy.Length - 1);
                        int uyl = uy.Length;

                        if (uyl < 4)
                            return null;

                        if (uyl == 4) {
                            if (uy.CompareToOrdinal("0000") == 0)
                               return null;

                        } else if (uy[0] == '0')
                            return null;

                        // semms good to me
                        ret[0] = JavaInteger.ParseInt(token);
                        token = "";
                        state = 2;
                    } else if (Is_digit(x))
                        token += x;
                    else
                        return null;
                    break;

                case 2:
                    // we got the month
                    if (x == '-') {
                        if (token.Length != 2)
                            return null;

                        ret[1] = JavaInteger.ParseInt(token);
                        token = "";
                        state = 3;
                    } else if (Is_digit(x))
                        token += x;
                    else
                        return null;
                    break;

                case 3:
                    // getting day
                    if (Is_digit(x))
                        token += x;
                    else
                        return null;
                    break;

                default:
                    JavaAssert.Assert(false);
                    return ret;
                }
            }
            if (state != 3)
                return null;

            // got the day
            if (token.Length != 2)
                return null;

            ret[2] = JavaInteger.ParseInt(token);

            return ret;
        }

        // return
        // hour
        // minute
        // seconds
        /// <summary>
        /// Parses a String representation of a date and time and retrieves the hour,
        /// minute and seconds from it
        /// </summary>
        /// <param name="str">The String representation of the date (and optional timezone)</param>
        /// <returns>
        /// Integer array of size 3. Element 1 is the hour, element 2 is the
        ///         minute and element 3 is the seconds
        /// </returns>
        public static double[] Parse_time(string str)
        {
            int state = 0; // 0 getting minute
            // 1 getting hour
            // 2 getting seconds [the whole part]
            // 3 getting fraction of seconds

            double[] ret = new double[3];

            string token = "";

            for (int i = 0; i < str.Length; i++) {
                char x = str[i];

                switch (state) {
                case 0:
                case 1:
                    // got minute / hour
                    if (x == ':') {
                        if (token.Length != 2)
                            return null;
                        ret[state] = JavaInteger.ParseInt(token);
                        state++;
                        token = "";
                    } else if (Is_digit(x))
                        token += x;
                    else
                        return null;
                    break;

                case 2:
                    if (Is_digit(x)) {
                        token += x;
                        if (token.Length > 2)
                            return null;
                    } else if (x == '.') {
                        token += x;
                        state = 3;
                    } else
                        return null;
                    break;

                case 3:
                    if (Is_digit(x))
                        token += x;
                    else
                        return null;
                    break;

                default:
                    JavaAssert.Assert(false);
                    return null;
                }
            }
            if (!(state == 3 || state == 2))
                return null;

            // get seconds
            // this is whole + dot + nothing else
            if (token.Length == 3)
                return null;

            ret[2] = JavaDouble.Parse(token);

            if (ret[0] == 24.0) {
                ret[0] = 00.0;
            }

            // XXX sanity check args...
            return ret;
        }

        // returns
        // positive/negative
        // hour
        // minute
        /// <summary>
        /// Parses a String representation of a date and time and retrieves the
        /// timezone from it
        /// </summary>
        /// <param name="str">The String representation of the date (and optional timezone)</param>
        /// <returns>
        /// Integer array of size 3. Element 1 represents whether the
        ///         timezone is ahead or behind GMT, element 2 is the hour
        ///         displacement and element 3 is the minute displacement.
        /// </returns>
        public static int[] Parse_timezone(string str)
        {
            int[] ret = new int[3];

            for (int i = 0; i < ret.Length; i++)
                ret[i] = 0;
            ret[0] = 1;

            if (str.Equals("Z", StringComparison.Ordinal)) {
                return ret;
            }

            // get initial plus/minus
            if (str.StartsWith("+", StringComparison.Ordinal))
                ret[0] = 1;
            else if (str.StartsWith("-", StringComparison.Ordinal))
                ret[0] = -1;
            else
                return null;

            str = str.Substring(1, str.Length - 1);

            if (str.Length != (2 + 1 + 2))
                return null;

            try {
                ret[1] = JavaInteger.ParseInt(str.Substring(0, 2));
                ret[2] = JavaInteger.ParseInt(str.Substring(3, 5 - 3));

                // According to schema spec, timezone is limited to
                // this... [well.. almost...]
                if (ret[1] > 14)
                    return null;
                if (ret[2] > 59)
                    return null;

                return ret;
            } catch (FormatException) {
                return null;
            }
        }

        /// <summary>Attempts to set a particular field in the Calendar</summary>
        /// <param name="cal">The Calendar object to set the field in</param>
        /// <param name="item">The field to set</param>
        /// <param name="val">The value to set the field to</param>
        /// <returns>
        /// True if successfully set. False otherwise (due to out of bounds
        ///         for that field)
        /// </returns>
        private static bool Set_item(JavaCalendar cal, int item, int val)
        {
            int min = cal.GetActualMinimum(item);

            if (val < min)
                return false;

            int max = cal.GetActualMaximum(item);

            if (val > max)
                return false;

            cal.Set(item, val);
            return true;
        }

        /// <summary>
        /// Parses a String representation of a date and time and constructs a new
        /// XSDateTime object using that information
        /// </summary>
        /// <param name="str">The String representation of the date (and optional timezone)</param>
        /// <returns>
        /// The XSDateTime representation of the date and time (and optional
        ///         timezone)
        /// </returns>
        public static XSDateTime ParseDateTime(string str)
        {
            // oh no... not again

            // ok its three things:
            // date T time timezone

            int index = str.IndexOf('T');
            if (index == -1)
                return null;

            // split date and rest...
            string date = str.Substring(0, index);
            string time = str.Substring(index + 1, str.Length - (index + 1));
            string timezone = null;

            // check for timezone
            index = time.IndexOf('+');
            if (index == -1)
                index = time.IndexOf('-');
            if (index == -1)
                index = time.IndexOf('Z');
            if (index != -1) {
                timezone = time.Substring(index, time.Length - index);
                time = time.Substring(0, index);
            }

            // get date
            int[] d= Parse_date(date);
            if (d == null)
                return null;

            // SANITY CHEX
            JavaTimeZone UTC = JavaTimeZone.GetTimeZone("UTC");
            JavaGregorianCalendar cal = new JavaGregorianCalendar(UTC);

            // year
            int year = d[0];
            if (year < 0) {
                year *= -1;
                cal.Set(JavaCalendar.ERA, JavaGregorianCalendar.BC);
            } else {
                cal.Set(JavaCalendar.ERA, JavaGregorianCalendar.AD);
            }

            // this is a nice bug....
            // if say the current day is 29...
            // then if we set the month to feb for example, and 29 doesn't
            // exist in that year, then the date screws up.
            cal.Set(JavaCalendar.DAY_OF_MONTH, 2);
            cal.Set(JavaCalendar.MONTH, 2);

            if (!Set_item(cal, JavaCalendar.YEAR, year))
                return null;

            if (!Set_item(cal, JavaCalendar.MONTH, d[1] - 1))
                return null;

            if (!Set_item(cal, JavaCalendar.DAY_OF_MONTH, d[2]))
                return null;

            // get time
            double[] t= Parse_time(time);
            if (t == null)
                return null;

            if (!Set_item(cal, JavaCalendar.HOUR_OF_DAY, (int) t[0]))
                return null;

            if (!Set_item(cal, JavaCalendar.MINUTE, (int) t[1]))
                return null;

            if (!Set_item(cal, JavaCalendar.SECOND, (int) t[2]))
                return null;

            double ms = t[2] - ((int) t[2]);
            ms *= 1000;
            if (!Set_item(cal, JavaCalendar.MILLISECOND, (int) ms))
                return null;

            // get timezone
            int[] tz= null;
            XSDuration tzd = null;
            if (timezone != null) {
                tz = Parse_timezone(timezone);

                if (tz == null)
                    return null;

                tzd = new XSDayTimeDuration(0, tz[1], tz[2], 0.0, tz[0] < 0);

            }

            return new XSDateTime(cal, tzd);
        }

        /// <summary>
        /// Creates a new result sequence consisting of the retrievable date and time
        /// value in the supplied result sequence
        /// </summary>
        /// <param name="arg">
        /// The result sequence from which to extract the date and time
        ///            value.
        /// </param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// A new result sequence consisting of the date and time value
        ///         supplied.
        /// </returns>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyType aatAnyType = arg.First();
            AnyAtomicType aat = null;
            if (aatAnyType is NodeType) {
               aat =  (AnyAtomicType)((NodeType)aatAnyType).Typed_value().First();
            }
            else {
               aat = (AnyAtomicType)aatAnyType;
            }

            if (aat is NumericType || aat is XSDuration
                    || aat is XSTime || IsGDataType(aat)
                    || aat is XSBoolean || aat is XSBase64Binary
                    || aat is XSHexBinary || aat is XSAnyURI) {
                throw DynamicError.InvalidType();
            }

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }

            CalendarType dt = CastDateTime(aat);

            if (dt == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(dt);

            return rs;
        }

        private bool IsCastable(AnyAtomicType aat)
        {
            if (aat is XSString || aat is XSUntypedAtomic) {
                return true;
            }

            if (aat is XSTime) {
                return false;
            }

            if (aat is XSDate || aat is XSDateTime) {
                return true;
            }

            return false;
        }

        private CalendarType CastDateTime(AnyAtomicType aat)
        {
            if (aat is XSDate) {
                XSDate date = (XSDate) aat;
                return new XSDateTime(date.Calendar(), date.Tz());
            }

            if (aat is XSDateTime) {
                XSDateTime dateTime = (XSDateTime) aat;
                return new XSDateTime(dateTime.Calendar(), dateTime.Tz());
            }

            return ParseDateTime(aat.String_value());
        }

        /// <summary>Retrieve the year from the date stored</summary>
        /// <returns>the year value of the date stored</returns>
        public virtual int Year()
        {
            int y = _calendar.Get(JavaCalendar.YEAR);
            if (_calendar.Get(JavaCalendar.ERA) == JavaGregorianCalendar.BC)
                y *= -1;

            return y;
        }

        /// <summary>Retrieve the month from the date stored</summary>
        /// <returns>the month value of the date stored</returns>
        public virtual int Month()
        {
            return _calendar.Get(JavaCalendar.MONTH) + 1;
        }

        /// <summary>Retrieve the day from the date stored</summary>
        /// <returns>the day value of the date stored</returns>
        public virtual int Day()
        {
            return _calendar.Get(JavaCalendar.DAY_OF_MONTH);
        }

        /// <summary>Retrieve the hour from the date stored</summary>
        /// <returns>the hour value of the date stored</returns>
        public virtual int Hour()
        {
            return _calendar.Get(JavaCalendar.HOUR_OF_DAY);
        }

        /// <summary>Retrieve the minute from the date stored</summary>
        /// <returns>the minute value of the date stored</returns>
        public virtual int Minute()
        {
            return _calendar.Get(JavaCalendar.MINUTE);
        }

        /// <summary>Retrieve the seconds from the date stored</summary>
        /// <returns>the seconds value of the date stored</returns>
        public virtual double Second()
        {
            double s = _calendar.Get(JavaCalendar.SECOND);

            double ms = _calendar.Get(JavaCalendar.MILLISECOND);

            ms /= 1000;

            s += ms;
            return s;
        }

        public virtual bool Timezoned()
        {
            return _timezoned;
        }

        /// <summary>
        /// Pads the supplied number to the supplied number of digits by adding 0's
        /// in front of it
        /// </summary>
        /// <param name="num">Number that si to be padded (if neccessay)</param>
        /// <param name="len">Desired length after padding</param>
        /// <returns>String representation of the padded integer</returns>
        public static string Pad_int(int num, int len)
        {
            string ret = "";
            string snum = "" + num;

            int pad = len - snum.Length;

            // sort out the negative
            if (num < 0) {
                ret += "-";
                snum = snum.Substring(1, snum.Length - 1);
                pad++;
            }

            StringBuilder buf = new StringBuilder(ret);
            for (int i = 0; i < pad; i++) {
                buf.Append("0");
            }
            buf.Append(snum);
            ret = buf.ToString();
            return ret;
        }

        /// <summary>Retrieves a String representation of the date and time stored</summary>
        /// <returns>String representation of the date and time stored</returns>
        public override string String_value()
        {
            string ret = "";

            JavaCalendar adjustFortimezone = Calendar();

            if (adjustFortimezone.Get(JavaCalendar.ERA) == JavaGregorianCalendar.BC) {
                ret += "-";
            }

            ret += Pad_int(adjustFortimezone.Get(JavaCalendar.YEAR), 4);

            ret += "-";
            ret += Pad_int(Month(), 2);

            ret += "-";
            ret += Pad_int(adjustFortimezone.Get(JavaCalendar.DAY_OF_MONTH), 2);

            // time
            ret += "T";

            ret += Pad_int(adjustFortimezone.Get(JavaCalendar.HOUR_OF_DAY), 2);

            ret += ":";
            ret += Pad_int(adjustFortimezone.Get(JavaCalendar.MINUTE), 2);

            ret += ":";
            int isecond = (int) Second();
            double sec = Second();

            if ((sec - (isecond)) == 0.0)
                ret += Pad_int(isecond, 2);
            else {
                if (sec < 10.0)
                    ret += "0" + JavaDouble.ToString(sec);
                else
                    ret += JavaDouble.ToString(sec);
            }

            if (Timezoned()) {
                int hrs = _tz.Hours();
                int min = _tz.Minutes();
                double secs = _tz.Seconds();
                if (hrs == 0 && min == 0 && secs == 0) {
                    ret += "Z";
                } else {
                    string tZoneStr = "";
                    if (_tz.Negative()) {
                        tZoneStr += "-";
                    } else {
                        tZoneStr += "+";
                    }
                    tZoneStr += Pad_int(hrs, 2);
                    tZoneStr += ":";
                    tZoneStr += Pad_int(min, 2);

                    ret += tZoneStr;
                }
            }

            return ret;
        }

        /// <summary>Retrive the datatype full pathname</summary>
        /// <returns>"xs:dateTime" which is the datatype full pathname</returns>
        public override string String_type()
        {
            return XS_DATE_TIME;
        }

        /// <summary>Retrieves the Calendar representation of the date stored</summary>
        /// <returns>Calendar representation of the date stored</returns>
        public virtual JavaCalendar Calendar()
        {
            return _calendar;
        }

        // comparisons
        /// <summary>
        /// Equality comparison on this and the supplied dates and times (taking
        /// timezones into account)
        /// </summary>
        /// <param name="arg">XSDateTime representation of the date to compare to</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// True if the two dates and times are represent the same exact
        ///         point in time. False otherwise.
        /// </returns>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSDateTime val = (XSDateTime) NumericType.Get_single_type(arg,
                    typeof(XSDateTime));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.Equals(thatcal);
        }

        /// <summary>
        /// Comparison on this and the supplied dates and times (taking timezones
        /// into account)
        /// </summary>
        /// <param name="arg">XSDateTime representation of the date to compare to</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// True if in time, this date and time lies before the date and time
        ///         supplied. False otherwise.
        /// </returns>
        public virtual bool Lt(AnyType arg, DynamicContext context)
        {
            XSDateTime val = (XSDateTime) NumericType.Get_single_type(arg,
                    typeof(XSDateTime));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.Before(thatcal);
        }

        /// <summary>
        /// Comparison on this and the supplied dates and times (taking timezones
        /// into account)
        /// </summary>
        /// <param name="arg">XSDateTime representation of the date to compare to</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// True if in time, this date and time lies after the date and time
        ///         supplied. False otherwise.
        /// </returns>
        public virtual bool Gt(AnyType arg, DynamicContext context)
        {
            XSDateTime val = (XSDateTime) NumericType.Get_single_type(arg,
                    typeof(XSDateTime));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.After(thatcal);
        }

        /// <summary>Retrieves the timezone associated with the date stored</summary>
        /// <returns>the timezone associated with the date stored</returns>
        public virtual XSDuration Tz()
        {
            return _tz;
        }

        // XXX this is incorrect [epoch]
        /// <summary>
        /// Currently unsupported method. Retrieves the date in milliseconds since
        /// the begining of epoch
        /// </summary>
        /// <returns>Number of milliseconds since the begining of the epoch</returns>
        public virtual double Value()
        {
            return Calendar().GetTimeInMillis() / 1000.0;
        }

        // math
        /// <summary>
        /// Mathematical minus operator between this XSDateTime and a supplied result
        /// sequence (XSDateTime, XDTYearMonthDuration and XDTDayTimeDuration are
        /// only valid ones).
        /// </summary>
        /// <param name="arg">
        /// The supplied ResultSequence that is on the right of the minus
        ///            operator. If this is an XSDateTime, the result will be a
        ///            XDTDayTimeDuration of the duration of time between these two
        ///            dates. If arg is an XDTYearMonthDuration or an
        ///            XDTDayTimeDuration the result will be a XSDateTime of the
        ///            result of the current date minus the duration of time
        ///            supplied.
        /// </param>
        /// <returns>
        /// New ResultSequence consisting of the result of the mathematical
        ///         minus operation.
        /// </returns>
        public virtual ResultSequence Minus(ResultSequence arg)
        {
            if (arg.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = arg.First();

            if (!(at is XSDateTime) && !(at is XSYearMonthDuration)
                    && !(at is XSDayTimeDuration)) {
                DynamicError.Throw_type_error();
            }

            if (at is XSDateTime) {
                return MinusXSDateTime(arg);
            }

            if (at is XSYearMonthDuration) {
                return MinusXSYearMonthDuration(at);
            }

            if (at is XSDayTimeDuration) {
                return AddOrSubtractXSDayTimeDuration(at, SUBTRACT_OPN);
            }

            return null; // unreach
        }

        private ResultSequence MinusXSDateTime(ResultSequence arg)
        {
            XSDateTime val = (XSDateTime) NumericType.Get_single_type(arg,
                    typeof(XSDateTime));

            Duration dtduration = null;
            try {
                JavaCalendar thisCal = NormalizeCalendar(Calendar(), Tz());
                JavaCalendar thatCal = NormalizeCalendar(val.Calendar(), val.Tz());
                long duration = thisCal.GetTimeInMillis()
                        - thatCal.GetTimeInMillis();
                dtduration = DatatypeFactory.NewInstance()
                        .NewDuration(duration);
                return ResultSequenceFactory.Create_new(XSDayTimeDuration
                        .ParseDTDuration(dtduration.ToString()));
            } catch (DatatypeConfigurationException) {

            }
            return null;
        }

        private ResultSequence AddOrSubtractXSDayTimeDuration(AnyType at, int arithmeticMode)
        {
            XSDuration val = (XSDuration) at;

            XSDateTime res = null;

            try {
                res = (XSDateTime) Clone();

                string secondStr = JavaDouble.ToString(Second());
                int second = JavaInteger.ParseInt(secondStr.Substring(0, secondStr.IndexOf('.')));
                BigDecimal fractionalSecond = new BigDecimal(secondStr.Substring(secondStr.IndexOf('.')));
                XMLGregorianCalendar xmlCal = DatatypeFactory.NewInstance().NewXMLGregorianCalendar(new BigInteger(Year()), Month(), Day(), Hour(), Minute(), second, fractionalSecond, 0);
                if (Timezoned()) {
                    int timezoneOffset = Tz().Hours() * 60 + Tz().Minutes();
                    if (Tz().Negative()) {
                        timezoneOffset = -1 * timezoneOffset;
                    }
                    xmlCal.Timezone = timezoneOffset;
                }
                else {
                    xmlCal.Timezone = DatatypeConstants.FIELD_UNDEFINED;
                }
                Duration dtDuration = DatatypeFactory.NewInstance().NewDurationDayTime(val.String_value());
                if (arithmeticMode == SUBTRACT_OPN) {
                   xmlCal.Add(dtDuration.Negate());
                }
                else {
                   xmlCal.Add(dtDuration);
                }
                if (xmlCal.Year <= 0) {
                    // the year "0000" is not allowed by XSD. therefore adjust the year value.
                    xmlCal.Year = xmlCal.Year - 1;
                }
                res = XSDateTime.ParseDateTime(xmlCal.ToString());
            } catch (DatatypeConfigurationException) {
               // NO-OP
            } catch (NotSupportedException) {
               // NO-OP
            }

            return ResultSequenceFactory.Create_new(res);
        }

        private ResultSequence MinusXSYearMonthDuration(AnyType at)
        {
            XSYearMonthDuration val = (XSYearMonthDuration) at;

            try {
                XSDateTime res = (XSDateTime) Clone();

                res.Calendar().Add(JavaCalendar.MONTH, val.MonthValue() * -1);
                return ResultSequenceFactory.Create_new(res);
            } catch (NotSupportedException) {

            }
            return null;
        }

        /// <summary>
        /// Mathematical addition operator between this XSDateTime and a supplied
        /// result sequence (XDTYearMonthDuration and XDTDayTimeDuration are only
        /// valid ones).
        /// </summary>
        /// <param name="arg">
        /// The supplied ResultSequence that is on the right of the minus
        ///            operator. If arg is an XDTYearMonthDuration or an
        ///            XDTDayTimeDuration the result will be a XSDateTime of the
        ///            result of the current date minus the duration of time
        ///            supplied.
        /// </param>
        /// <returns>
        /// New ResultSequence consisting of the result of the mathematical
        ///         minus operation.
        /// </returns>
        public virtual ResultSequence Plus(ResultSequence arg)
        {
            if (arg.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = arg.First();

            try {
                if (at is XSYearMonthDuration) {
                    XSYearMonthDuration val = (XSYearMonthDuration) at;

                    XSDateTime res = (XSDateTime) Clone();

                    res.Calendar().Add(JavaCalendar.MONTH, val.MonthValue());
                    return ResultSequenceFactory.Create_new(res);
                } else if (at is XSDayTimeDuration) {
                    return AddOrSubtractXSDayTimeDuration(at, ADD_OPN);
                } else {
                    DynamicError.Throw_type_error();
                    return null; // unreach
                }
            } catch (NotSupportedException) {
                JavaAssert.Assert(false);
                return null;
            }
        }
    }
}
