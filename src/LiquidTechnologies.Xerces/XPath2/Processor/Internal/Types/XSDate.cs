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
 *     Mukul Gandhi - bug 274792 - improvements to xs:date constructor function.
 *     David Carver - bug 282223 - implementation of xs:duration.
 *                                 fixed casting issue. 
 *     David Carver - bug 280547 - fix dates for comparison 
 *     Jesper Steen Moller  - bug 262765 - fix type tests
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSDate.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>Representation of a date of the form year-month-day and optional timezone</summary>
    public class XSDate : CalendarType, CmpEq, CmpLt, CmpGt, MathMinus, MathPlus
    {
        private const string XS_DATE = "xs:date";

        private JavaCalendar _calendar;

        private bool _timezoned;

        private XSDuration _tz;

        /// <summary>Initializes a new representation of a supplied date</summary>
        /// <param name="cal">The Calendar representation of the date to be stored</param>
        /// <param name="tz">The time zone of the date to be stored.</param>
        public XSDate(JavaCalendar cal, XSDuration tz)
        {
            _calendar = cal;

            _tz = tz;
            if (tz == null)
                _timezoned = false;
            else
                _timezoned = true;
        }

        /// <summary>Initializes a new representation of the current date</summary>
        public XSDate() : this(new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT")), null)
        {
        }

        /// <summary>Retrieves the datatype name</summary>
        /// <returns>"date" which is the dataype name</returns>
        public override string Type_name()
        {
            return "date";
        }

        /// <summary>Creates a copy of this date representation</summary>
        /// <returns>A copy of this date representation</returns>
        public virtual object Clone()
        {
            JavaCalendar c = (JavaCalendar) Calendar().Clone();
            XSDuration t = Tz();

            if (t != null)
                t = (XSDuration) t.Clone();

            return new XSDate(c, t);
        }

        /// <summary>
        /// Parses a String representation of a date (of the form year-month-day or
        /// year-month-day+timezone) and constructs a new XSDate representation of
        /// it.
        /// </summary>
        /// <param name="str">The String representation of the date (and optional timezone)</param>
        /// <returns>The XSDate representation of the supplied date</returns>
        public static XSDate Parse_date(string str)
        {

            string date = "";
            string time = "T00:00:00.0";

            int index = str.JavaIndexOf('+', 1);
            if (index == -1) {
                index = str.JavaIndexOf('-', 1);
                if (index == -1)
                    return null;
                index = str.JavaIndexOf('-', index + 1);
                if (index == -1)
                    return null;
                index = str.JavaIndexOf('-', index + 1);
            }
            if (index == -1)
                index = str.JavaIndexOf('Z', 1);
            if (index != -1) {
                date = str.Substring(0, index);
                // here we go
                date += time;
                date += str.Substring(index, str.Length - index);
            } else {
                date = str + time;
            }

            // sorry again =D
            XSDateTime dt = XSDateTime.ParseDateTime(date);
            if (dt == null)
                return null;

            return new XSDate(dt.Calendar(), dt.Tz());
        }

        /// <summary>
        /// Creates a new result sequence consisting of the retrievable date value in
        /// the supplied result sequence
        /// </summary>
        /// <param name="arg">The result sequence from which to extract the date value.</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>A new result sequence consisting of the date value supplied.</returns>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyType aat = arg.First();

            if (!IsCastable(aat)) {
                throw DynamicError.InvalidType();
            }

            XSDate dt = CastDate(aat);

            if (dt == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(dt);

            return rs;
        }

        private bool IsCastable(AnyType aat)
        {

            // We might be able to cast these.
            if (aat is XSString || aat is XSUntypedAtomic
                    || aat is NodeType) {
                return true;
            }

            if (aat is XSTime) {
                return false;
            }

            if (aat is XSDateTime) {
                return true;

            }

            if (aat is XSDate) {
                return true;
            }

            return false;
        }

        private XSDate CastDate(AnyType aat)
        {
            if (aat is XSDate) {
                XSDate date = (XSDate) aat;
                return new XSDate(date.Calendar(), date.Tz());
            }

            if (aat is XSDateTime) {
                XSDateTime dateTime = (XSDateTime) aat;
                return new XSDate(dateTime.Calendar(), dateTime.Tz());
            }

            return Parse_date(aat.String_value());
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

        /// <summary>Retrieves whether this date has an optional timezone associated with it</summary>
        /// <returns>
        /// True if there is a timezone associated with this date. False
        ///         otherwise.
        /// </returns>
        public virtual bool Timezoned()
        {
            return _timezoned;
        }

        /// <summary>Retrieves a String representation of the date stored</summary>
        /// <returns>String representation of the date stored</returns>
        public override string String_value()
        {
            string ret = "";

            JavaCalendar adjustFortimezone = Calendar();

            if (adjustFortimezone.Get(JavaCalendar.ERA) == JavaGregorianCalendar.BC) {
                ret += "-";
            }

            ret += XSDateTime.Pad_int(adjustFortimezone.Get(JavaCalendar.YEAR), 4);

            ret += "-";
            ret += XSDateTime.Pad_int(Month(), 2);

            ret += "-";
            ret += XSDateTime.Pad_int(adjustFortimezone.Get(JavaCalendar.DAY_OF_MONTH),
                    2);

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
                    tZoneStr += XSDateTime.Pad_int(hrs, 2);
                    tZoneStr += ":";
                    tZoneStr += XSDateTime.Pad_int(min, 2);

                    ret += tZoneStr;
                }
            }

            return ret;
        }

        /// <summary>Retrive the datatype full pathname</summary>
        /// <returns>"xs:date" which is the datatype full pathname</returns>
        public override string String_type()
        {
            return XS_DATE;
        }

        /// <summary>Retrieves the Calendar representation of the date stored</summary>
        /// <returns>Calendar representation of the date stored</returns>
        public virtual JavaCalendar Calendar()
        {
            return _calendar;
        }

        /// <summary>Retrieves the timezone associated with the date stored</summary>
        /// <returns>the timezone associated with the date stored</returns>
        public virtual XSDuration Tz()
        {
            return _tz;
        }

        // comparisons
        /// <summary>
        /// Equality comparison on this and the supplied dates (taking timezones into
        /// account)
        /// </summary>
        /// <param name="arg">XSDate representation of the date to compare to</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// True if the two dates are represent the same exact point in time.
        ///         False otherwise.
        /// </returns>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSDate val = (XSDate) NumericType.Get_single_type(arg, typeof(XSDate));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.Equals(thatcal);
        }

        /// <summary>Comparison on this and the supplied dates (taking timezones into account)</summary>
        /// <param name="arg">XSDate representation of the date to compare to</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// True if in time, this date lies before the date supplied. False
        ///         otherwise.
        /// </returns>
        public virtual bool Lt(AnyType arg, DynamicContext context)
        {
            XSDate val = (XSDate) NumericType.Get_single_type(arg, typeof(XSDate));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.Before(thatcal);
        }

        /// <summary>Comparison on this and the supplied dates (taking timezones into account)</summary>
        /// <param name="arg">XSDate representation of the date to compare to</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// True if in time, this date lies after the date supplied. False
        ///         otherwise.
        /// </returns>
        public virtual bool Gt(AnyType arg, DynamicContext context)
        {
            XSDate val = (XSDate) NumericType.Get_single_type(arg, typeof(XSDate));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.After(thatcal);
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
        /// Mathematical minus operator between this XSDate and a supplied result
        /// sequence (XSDate, XSYearMonthDuration and XSDayTimeDuration are only
        /// valid ones).
        /// </summary>
        /// <param name="arg">
        /// The supplied ResultSequence that is on the right of the minus
        ///            operator. If this is an XSDate, the result will be a
        ///            XSDayTimeDuration of the duration of time between these two
        ///            dates. If arg is an XSYearMonthDuration or an
        ///            XSDayTimeDuration the result will be a XSDate of the result of
        ///            the current date minus the duration of time supplied.
        /// </param>
        /// <returns>
        /// New ResultSequence consisting of the result of the mathematical
        ///         minus operation.
        /// </returns>
        public virtual ResultSequence Minus(ResultSequence arg)
        {
            if (arg.Size() != 1)
                throw DynamicError.Throw_type_error();

            AnyType at = arg.First();

            if (!(at is XSDate) && !(at is XSYearMonthDuration)
                    && !(at is XSDayTimeDuration)) {
                throw DynamicError.Throw_type_error();
            }

            if (at is XSDate) {
                return MinusXSDate(arg);
            }

            if (at is XSYearMonthDuration) {
                return MinusXSYearMonthDuration(at);
            }

            if (at is XSDayTimeDuration) {
                return MinusXSDayTimeDuration(at);
            }

            return null;
        }

        private ResultSequence MinusXSDayTimeDuration(AnyType at)
        {
            XSDuration val = (XSDuration) at;

            try {
                XSDate res = (XSDate) Clone();
                try {
                    XMLGregorianCalendar xmlCal = DatatypeFactory.NewInstance()
                            .NewXMLGregorianCalendar(
                                    (JavaGregorianCalendar) Calendar());
                    Duration dtduration = DatatypeFactory.NewInstance()
                            .NewDuration(val.String_value());
                    xmlCal.Add(dtduration.Negate());
                    res = new XSDate(xmlCal.ToGregorianCalendar(), res.Tz());
                } catch (DatatypeConfigurationException) {

                }
                return ResultSequenceFactory.Create_new(res);
            } catch (NotSupportedException) {

            }
            return null;
        }

        private ResultSequence MinusXSYearMonthDuration(AnyType at)
        {
            XSYearMonthDuration val = (XSYearMonthDuration) at;
            try {
                XSDate res = (XSDate) Clone();

                res.Calendar().Add(JavaCalendar.MONTH, val.MonthValue() * -1);
                return ResultSequenceFactory.Create_new(res);
            } catch (NotSupportedException) {

            }
            return null;
        }

        private ResultSequence MinusXSDate(ResultSequence arg)
        {
            XSDate val = (XSDate) NumericType.Get_single_type(arg, typeof(XSDate));
            Duration dtduration = null;
            try {
                JavaCalendar thisCal = NormalizeCalendar(Calendar(), Tz());
                JavaCalendar thatCal = NormalizeCalendar(val.Calendar(), val.Tz());
                long duration = thisCal.GetTimeInMillis()
                        - thatCal.GetTimeInMillis();
                dtduration = DatatypeFactory.NewInstance().NewDuration(duration);
                return ResultSequenceFactory.Create_new(XSDayTimeDuration
                        .ParseDTDuration(dtduration.ToString()));

            } catch (DatatypeConfigurationException) {

            }
            return null;
        }

        /// <summary>
        /// Mathematical addition operator between this XSDate and a supplied result
        /// sequence (XDTYearMonthDuration and XDTDayTimeDuration are only valid
        /// ones).
        /// </summary>
        /// <param name="arg">
        /// The supplied ResultSequence that is on the right of the minus
        ///            operator. If arg is an XDTYearMonthDuration or an
        ///            XDTDayTimeDuration the result will be a XSDate of the result
        ///            of the current date minus the duration of time supplied.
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

                    XSDate res = (XSDate) Clone();

                    res.Calendar().Add(JavaCalendar.MONTH, val.MonthValue());
                    return ResultSequenceFactory.Create_new(res);
                } else if (at is XSDayTimeDuration) {
                    XSDayTimeDuration val = (XSDayTimeDuration) at;

                    XSDate res = (XSDate) Clone();

                    // We only need to add the Number of days dropping the rest.
                    int days = val.Days();
                    if (val.Negative()) {
                        days *= -1;
                    }
                    res.Calendar().Add(JavaCalendar.DAY_OF_MONTH, days);

                    res.Calendar().Add(JavaCalendar.MILLISECOND,
                            (int) (val.Time_value() * 1000.0));
                    return ResultSequenceFactory.Create_new(res);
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
