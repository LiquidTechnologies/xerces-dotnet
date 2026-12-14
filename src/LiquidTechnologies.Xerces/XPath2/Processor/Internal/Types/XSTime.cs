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
 *     David Carver - bug 282223 - implementation of xs:duration data type.
 *                                 correction of casting to time. 
 *     David Carver - bug 280547 - fix dates for comparison 
 *     Jesper Steen Moller - bug 262765 - fix type tests
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSTime.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the Time datatype</summary>
    public class XSTime : CalendarType, CmpEq, CmpLt, CmpGt, MathMinus, MathPlus
    {
        private const string XS_TIME = "xs:time";

        private JavaCalendar _calendar;

        private bool _timezoned;

        private XSDuration _tz;

        /// <summary>Initialises to the supplied time and timezone</summary>
        /// <param name="cal">Calendar representation of the time to be stored</param>
        /// <param name="tz">The timezone (possibly null) associated with this time</param>
        public XSTime(JavaCalendar cal, XSDuration tz)
        {
            _calendar = cal;

            _tz = tz;
            if (tz == null)
                _timezoned = false;
            else
                _timezoned = true;
        }

        /// <summary>Initialises to the current time</summary>
        public XSTime() : this(new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT")), null)
        {
        }

        /// <summary>Creates a new copy of the time (and timezone) stored</summary>
        /// <returns>New XSTime representing the copy of the time and timezone</returns>
        /// <exception cref="NotSupportedException"></exception>
        public virtual object Clone()
        {
            JavaCalendar c = (JavaCalendar) Calendar().Clone();
            XSDuration t = Tz();

            if (t != null)
                t = (XSDuration) t.Clone();

            return new XSTime(c, t);
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"time" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "time";
        }

        /// <summary>Creates a new XSTime representing the String represented supplied time</summary>
        /// <param name="str">String represented time and timezone to be stored</param>
        /// <returns>New XSTime representing the supplied time</returns>
        public static CalendarType Parse_time(string str)
        {

            string startdate = "1983-11-29T";

            XSDateTime dt = XSDateTime.ParseDateTime(startdate + str);
            if (dt == null)
                return null;

            return new XSTime(dt.Calendar(), dt.Tz());
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable time from the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which to extract the time</param>
        /// <returns>New ResultSequence consisting of the supplied time</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();
            if (!IsCastable(aat)) {
                throw DynamicError.InvalidType();
            }


            CalendarType t = CastTime(aat);

            if (t == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(t);

            return rs;
        }

        private bool IsCastable(AnyAtomicType aat)
        {
            if (aat is XSString || aat is XSUntypedAtomic) {
                return true;
            }

            if (aat is XSDateTime) {
                return true;
            }

            if (aat is XSTime) {
                return true;
            }
            return false;
        }

        private CalendarType CastTime(AnyAtomicType aat)
        {
            if (aat is XSTime) {
                XSTime time = (XSTime) aat;
                return new XSTime(time.Calendar(), time.Tz());
            }
            if (aat is XSDateTime) {
                XSDateTime dateTime = (XSDateTime) aat;
                return new XSTime(dateTime.Calendar(), dateTime.Tz());
            }

            return Parse_time(aat.String_value());
        }

        /// <summary>Retrieves the hour stored as an integer</summary>
        /// <returns>The hour stored</returns>
        public virtual int Hour()
        {
            return _calendar.Get(JavaCalendar.HOUR_OF_DAY);
        }

        /// <summary>Retrieves the minute stored as an integer</summary>
        /// <returns>The minute stored</returns>
        public virtual int Minute()
        {
            return _calendar.Get(JavaCalendar.MINUTE);
        }

        /// <summary>Retrieves the seconds stored as an integer</summary>
        /// <returns>The second stored</returns>
        public virtual double Second()
        {
            double s = _calendar.Get(JavaCalendar.SECOND);

            double ms = _calendar.Get(JavaCalendar.MILLISECOND);

            ms /= 1000;

            s += ms;
            return s;
        }

        /// <summary>Check for whether the time stored has a timezone associated with it</summary>
        /// <returns>True if the time has a timezone associated. False otherwise</returns>
        public virtual bool Timezoned()
        {
            return _timezoned;
        }

        /// <summary>Retrieves a String representation of the time stored</summary>
        /// <returns>String representation of the time stored</returns>
        public override string String_value()
        {
            string ret = "";

            JavaCalendar adjustFortimezone = Calendar();
            ret += XSDateTime.Pad_int(adjustFortimezone.Get(JavaCalendar.HOUR_OF_DAY), 2);

            ret += ":";
            ret += XSDateTime.Pad_int(adjustFortimezone.Get(JavaCalendar.MINUTE), 2);


            ret += ":";
            int isecond = (int) Second();
            double sec = Second();

            if ((sec - (isecond)) == 0.0)
                ret += XSDateTime.Pad_int(isecond, 2);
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
                }
                else {
                  string tZoneStr = "";
                  if (_tz.Negative()) {
                    tZoneStr += "-";
                  }
                  else {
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

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:time" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_TIME;
        }

        /// <summary>Retrieves a Calendar representation of time stored</summary>
        /// <returns>Calendar representation of the time stored</returns>
        public virtual JavaCalendar Calendar()
        {
            return _calendar;
        }

        /// <summary>
        /// Retrieves the timezone associated with the time stored as a duration of
        /// time
        /// </summary>
        /// <returns>
        /// The duration of time between the time stored and the actual time
        ///         after the timezone is taken into account
        /// </returns>
        public virtual XSDuration Tz()
        {
            return _tz;
        }

        /// <summary>Retrieves the time in milliseconds since the epoch</summary>
        /// <returns>time stored in milliseconds since the epoch</returns>
        public virtual double Value()
        {
            return Calendar().GetTimeInMillis() / 1000.0;
        }

        /// <summary>Equality comparison between this and the supplied XSTime representation</summary>
        /// <param name="arg">The XSTime to compare with</param>
        /// <returns>True if both XSTime's represent the same time. False otherwise</returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSTime val = (XSTime) NumericType.Get_single_type(arg, typeof(XSTime));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.Equals(thatcal);
        }

        /// <summary>Comparison between this and the supplied XSTime representation</summary>
        /// <param name="arg">The XSTime to compare with</param>
        /// <returns>
        /// True if the supplied time represnts a point in time after that
        ///         represented by the time stored. False otherwise
        /// </returns>
        public virtual bool Lt(AnyType arg, DynamicContext context)
        {
            XSTime val = (XSTime) NumericType.Get_single_type(arg, typeof(XSTime));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());
            return thiscal.Before(thatcal);
        }

        /// <summary>Comparison between this and the supplied XSTime representation</summary>
        /// <param name="arg">The XSTime to compare with</param>
        /// <returns>
        /// True if the supplied time represnts a point in time before that
        ///         represented by the time stored. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Gt(AnyType arg, DynamicContext context)
        {
            XSTime val = (XSTime) NumericType.Get_single_type(arg, typeof(XSTime));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.After(thatcal);
        }

        /// <summary>
        /// Mathematical subtraction between this time stored and the supplied
        /// representation. This supplied representation must be of either type
        /// XSTime (in which case the result is the duration of time between these
        /// two times) or a XSDayTimeDuration (in which case the result is the time
        /// when this duration is subtracted from the time stored).
        /// </summary>
        /// <param name="arg">
        /// The representation to subtract (either XSTim or
        ///            XDTDayTimeDuration)
        /// </param>
        /// <returns>A ResultSequence representing the result of the subtraction</returns>
        public virtual ResultSequence Minus(ResultSequence arg)
        {
            if (arg.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = arg.First();

            if (!(at is XSTime) && !(at is XSDayTimeDuration)) {
                throw DynamicError.Throw_type_error();
            }

            if (at is XSTime) {
                return MinusXSTimeDuration(at);
            }

            if (at is XSDayTimeDuration) {
                return MinusXSDayTimeDuration(at);
            }
            return null; // unreach
        }

        private ResultSequence MinusXSDayTimeDuration(AnyType at)
        {
            XSDuration val = (XSDuration) at;

            XSTime res = null;
            try {
                res = (XSTime) Clone();
            } catch (NotSupportedException) {
                return null;
            }

            try {
                XMLGregorianCalendar xmlCal = DatatypeFactory.NewInstance().NewXMLGregorianCalendar((JavaGregorianCalendar)Calendar());
                Duration dtduration = DatatypeFactory.NewInstance().NewDuration(val.String_value());
                xmlCal.Add(dtduration.Negate());
                res = new XSTime(xmlCal.ToGregorianCalendar(), res.Tz());
            } catch (DatatypeConfigurationException) {

            }

            return ResultSequenceFactory.Create_new(res);
        }

        private ResultSequence MinusXSTimeDuration(AnyType at)
        {
            XSTime val = (XSTime) at;
            Duration dtduration = null;
            try {
                JavaCalendar thisCal = NormalizeCalendar(Calendar(), Tz());
                JavaCalendar thatCal = NormalizeCalendar(val.Calendar(), val.Tz());
                long duration = thisCal.GetTimeInMillis() - thatCal.GetTimeInMillis();
                dtduration = DatatypeFactory.NewInstance().NewDuration(duration);
                return ResultSequenceFactory.Create_new(XSDayTimeDuration.ParseDTDuration(dtduration.ToString()));
            } catch (DatatypeConfigurationException) {
                return null;
            }
        }

        /// <summary>
        /// Mathematical addition between this time stored and the supplied time
        /// duration.
        /// </summary>
        /// <param name="arg">
        /// A XDTDayTimeDuration representation of the duration of time to
        ///            add
        /// </param>
        /// <returns>A XSTime representing the result of this addition.</returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Plus(ResultSequence arg)
        {
            XSDuration val = (XSDuration) NumericType
                    .Get_single_type(arg, typeof(XSDayTimeDuration));

            try {
                double ms = val.Time_value() * 1000.0;

                XSTime res = (XSTime) Clone();

                res.Calendar().Add(JavaCalendar.MILLISECOND, (int) ms);

                return ResultSequenceFactory.Create_new(res);
            } catch (NotSupportedException) {
                JavaAssert.Assert(false);
                return null;
            }
        }
    }
}
