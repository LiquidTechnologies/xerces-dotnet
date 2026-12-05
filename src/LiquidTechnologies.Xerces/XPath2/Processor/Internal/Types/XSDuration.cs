/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 282223 - Implemented XSDuration type for castable checking.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSDuration.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>
    /// A representation of the xs:duration data type. Other duration implementations
    /// should inherit from this implementation.
    /// </summary>
    public class XSDuration : CtrType, CmpEq, CmpLt, CmpGt
    {
        private const string XS_DURATION = "xs:duration";

        protected internal int _year;

        protected internal int _month;

        protected internal int _days;

        protected internal int _hours;

        protected internal int _minutes;

        protected internal double _seconds;

        protected internal bool _negative;

        /// <summary>
        /// Initializes to the supplied parameters. If more than 24 hours is
        /// supplied, the number of days is adjusted accordingly. The same occurs for
        /// minutes and seconds
        /// </summary>
        /// <param name="years">Number of years in this duration of time.</param>
        /// <param name="months">Number of months in this duration of time.</param>
        /// <param name="days">Number of days in this duration of time</param>
        /// <param name="hours">Number of hours in this duration of time</param>
        /// <param name="minutes">Number of minutes in this duration of time</param>
        /// <param name="seconds">Number of seconds in this duration of time</param>
        /// <param name="negative">
        /// True if this duration of time represents a backwards passage
        ///            through time. False otherwise
        /// </param>
        public XSDuration(int years, int months, int days, int hours, int minutes, double seconds, bool negative)
        {
            _year = years;
            _month = months;
            _days = days;
            _hours = hours;
            _minutes = minutes;
            _seconds = seconds;
            _negative = negative;

            if (_month >= 12) {
                _year += _month / 12;
                _month = _month % 12;
            }

            if (_seconds >= 60) {
                int isec = _seconds.ToJavaInt();
                double rem = _seconds - (isec);

                _minutes += isec / 60;
                _seconds = isec % 60;
                _seconds += rem;
            }
            if (_minutes >= 60) {
                _hours += _minutes / 60;
                _minutes = _minutes % 60;
            }
            if (_hours >= 24) {
                _days += _hours / 24;
                _hours = _hours % 24;
            }
        }

        /// <summary>Initialises to the given number of seconds</summary>
        /// <param name="secs">Number of seconds in the duration of time</param>
        public XSDuration(double secs) : this(0, 0, 0, 0, 0, Math.Abs(secs), secs < 0)
        {
        }

        /// <summary>Initialises to a duration of no time (0days, 0hours, 0minutes, 0seconds)</summary>
        public XSDuration() : this(0, 0, 0, 0, 0, 0.0, false)
        {
        }

        public override string Type_name()
        {
            return "duration";
        }

        public override string String_type()
        {
            return XS_DURATION;
        }

        /// <summary>Retrieves a String representation of the duration stored</summary>
        /// <returns>String representation of the duration stored</returns>
        public override string String_value()
        {
            string ret = "";
            bool did_something = false;
            string tret = "";

            if (Negative() && !(Days() == 0 && Hours() == 0 && Seconds() == 0))
                ret += "-";

            ret += "P";

            int years = Year();
            if (years != 0)
                ret += years + "Y";

            int months = Month();
            if (months != 0) {
                ret += months + "M";
            }

            if (Days() != 0) {
                ret += Days() + "D";
                did_something = true;
            }

            // do the "time" bit
            int hours = Hours();
            int minutes = Minutes();
            double seconds = Seconds();

            if (hours != 0) {
                tret += hours + "H";
                did_something = true;
            }
            if (minutes != 0) {
                tret += minutes + "M";
                did_something = true;
            }
            if (seconds != 0) {
                string doubStr = JavaDouble.ToString(seconds);
                if (doubStr.EndsWith(".0", StringComparison.Ordinal)) {
                    // string value of x.0 seconds is xS. e.g, 7.0S is converted to
                    // 7S.
                    tret += doubStr.Substring(0, doubStr.IndexOf(".0", StringComparison.Ordinal)) + "S";
                } else {
                    tret += doubStr + "S";
                }
                did_something = true;
            } else if (!did_something) {
                    tret += "0S";
            }

            if ((Year() == 0 && Month() == 0) || (hours > 0 || minutes > 0 || seconds > 0)) {
                if (tret.Length > 0) {
                    ret += "T" + tret;
                }
            }

            return ret;
        }

        /// <summary>Retrieves the number of days within the duration of time stored</summary>
        /// <returns>Number of days within the duration of time stored</returns>
        public virtual int Days()
        {
            return _days;
        }

        /// <summary>
        /// Retrieves the number of minutes (max 60) within the duration of time
        /// stored
        /// </summary>
        /// <returns>Number of minutes within the duration of time stored</returns>
        public virtual int Minutes()
        {
            return _minutes;
        }

        /// <summary>Retrieves the number of hours (max 24) within the duration of time stored</summary>
        /// <returns>Number of hours within the duration of time stored</returns>
        public virtual int Hours()
        {
            return _hours;
        }

        /// <summary>
        /// Retrieves the number of seconds (max 60) within the duration of time
        /// stored
        /// </summary>
        /// <returns>Number of seconds within the duration of time stored</returns>
        public virtual double Seconds()
        {
            return _seconds;
        }

        /// <summary>Equality comparison between this and the supplied duration of time.</summary>
        /// <param name="arg">The duration of time to compare with</param>
        /// <returns>True if they both represent the duration of time. False otherwise</returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSDuration val = (XSDuration) NumericType.Get_single_type(arg,
                    typeof(XSDuration));

            return Value() == val.Value();
        }

        /// <summary>Comparison between this and the supplied duration of time.</summary>
        /// <param name="arg">The duration of time to compare with</param>
        /// <returns>
        /// True if the supplied time represents a larger duration than that
        ///         stored. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Lt(AnyType arg, DynamicContext context)
        {
            XSDuration val = (XSDuration) NumericType.Get_single_type(arg,
                    typeof(XSDayTimeDuration));

            return Value() < val.Value();
        }

        /// <summary>Comparison between this and the supplied duration of time.</summary>
        /// <param name="arg">The duration of time to compare with</param>
        /// <returns>
        /// True if the supplied time represents a smaller duration than that
        ///         stored. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Gt(AnyType arg, DynamicContext context)
        {
            XSDuration val = (XSDuration) NumericType.Get_single_type(arg,
                    typeof(XSDayTimeDuration));

            return Value() > val.Value();
        }

        /// <summary>
        /// Retrieves whether this duration represents a backward passage through
        /// time
        /// </summary>
        /// <returns>
        /// True if this duration represents a backward passage through time.
        ///         False otherwise
        /// </returns>
        public virtual bool Negative()
        {
            return _negative;
        }

        /// <summary>Retrieves the duration of time stored as the number of seconds within it</summary>
        /// <returns>Number of seconds making up this duration of time</returns>
        public virtual double Value()
        {
            double ret = Days() * 24 * 60 * 60;

            ret += Hours() * 60 * 60;
            ret += Minutes() * 60;
            ret += Seconds();

            if (Negative())
                ret *= -1;



            return ret;
        }

        public virtual double Time_value()
        {
            double ret = 0;
            ret += Hours() * 60 * 60;
            ret += Minutes() * 60;
            ret += Seconds();

            if (Negative())
                ret *= -1;
            return ret;
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable time duration
        /// from the supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which to extract</param>
        /// <returns>New ResultSequence consisting of the time duration extracted</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();

            if (aat is NumericType || aat is CalendarType ||
                aat is XSBoolean || aat is XSBase64Binary ||
                aat is XSHexBinary || aat is XSAnyURI) {
                throw DynamicError.InvalidType();
            }

            if (!(IsCastable(aat))) {
                throw DynamicError.Cant_cast(null);
            }

            XSDuration duration = CastDuration(aat);

            if (duration == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(duration);

            return rs;
        }

        private XSDuration CastDuration(AnyAtomicType aat)
        {
            if (aat is XSDuration) {
                XSDuration duration = (XSDuration) aat;
                return new XSDuration(duration.Year(), duration.Month(), duration.Days(), duration.Hours(), duration.Minutes(), duration.Seconds(), duration.Negative());
            }

            return ParseDTDuration(aat.String_value());
        }

        /// <summary>
        /// Creates a new XSDayTimeDuration by parsing the supplied String
        /// represented duration of time
        /// </summary>
        /// <param name="str">String represented duration of time</param>
        /// <returns>New XSDayTimeDuration representing the duration of time supplied</returns>
        public static XSDuration ParseDTDuration(string str)
        {
            bool negative = false;
            int years = 0;
            int months = 0;
            int days = 0;
            int hours = 0;
            int minutes = 0;
            double seconds = 0;

            // string following the P
            string pstr = "";
            string tstr = "";

            // get the negative and pstr
            if (str.StartsWith("-P", StringComparison.Ordinal)) {
                negative = true;
                pstr = str.Substring(2, str.Length - 2);
            } else if (str.StartsWith("P", StringComparison.Ordinal)) {
                negative = false;
                pstr = str.Substring(1, str.Length - 1);
            } else
                return null;

            try {
                int index = pstr.IndexOf('Y');
                bool did_something = false;

                if (index != -1) {
                    string digit = pstr.Substring(0, index);
                    years = JavaInteger.ParseInt(digit);
                    pstr = pstr.Substring(index + 1, pstr.Length - (index + 1));
                    did_something = true;
                }

                index = pstr.IndexOf('M');
                if (index != -1) {
                    string digit = pstr.Substring(0, index);
                    months = JavaInteger.ParseInt(digit);
                    pstr = pstr.Substring(index + 1, pstr.Length - (index + 1));
                    did_something = true;
                }

                // get the days
                index = pstr.IndexOf('D');

                if (index == -1) {
                    if (pstr.StartsWith("T", StringComparison.Ordinal)) {
                        tstr = pstr.Substring(1, pstr.Length - 1);
                    }
                } else {
                    string digit = pstr.Substring(0, index);
                    days = JavaInteger.ParseInt(digit);
                    tstr = pstr.Substring(index + 1, pstr.Length - (index + 1));

                    if (tstr.StartsWith("T", StringComparison.Ordinal)) {
                        tstr = tstr.Substring(1, tstr.Length - 1);
                    } else {
                        tstr = "";
                        did_something = true;
                    }
                }

                // do the T str

                // hour
                index = tstr.IndexOf('H');
                if (index != -1) {
                    string digit = tstr.Substring(0, index);
                    hours = JavaInteger.ParseInt(digit);
                    tstr = tstr.Substring(index + 1, tstr.Length - (index + 1));
                    did_something = true;
                }
                // minute
                index = tstr.IndexOf('M');
                if (index != -1) {
                    string digit = tstr.Substring(0, index);
                    minutes = JavaInteger.ParseInt(digit);
                    tstr = tstr.Substring(index + 1, tstr.Length - (index + 1));
                    did_something = true;
                }
                // seconds
                index = tstr.IndexOf('S');
                if (index != -1) {
                    string digit = tstr.Substring(0, index);
                    seconds = JavaDouble.Parse(digit);
                    tstr = tstr.Substring(index + 1, tstr.Length - (index + 1));
                    did_something = true;
                }
                if (!did_something) {
                    return null;
                }

            } catch (FormatException) {
                return null;
            }

            return new XSDuration(years, months, days, hours, minutes, seconds,
                    negative);
        }

        public virtual object Clone()
        {
            return new XSDuration(Year(), Month(), Days(), Hours(), Minutes(),
                    Seconds(), Negative());
        }

        /// <summary>Retrieves the number of years within the duration of time stored</summary>
        /// <returns>Number of years within the duration of time stored</returns>
        public virtual int Year()
        {
            return _year;
        }

        /// <summary>Retrieves the number of months within the duration of time stored</summary>
        /// <returns>Number of months within the duration of time stored</returns>
        public virtual int Month()
        {
            return _month;
        }

        protected internal virtual bool IsCastable(AnyAtomicType aat)
        {
            string value = aat.String_value(); // get this once so we don't recreate everytime.
            string type = aat.String_type();
            if (type.Equals("xs:string", StringComparison.Ordinal) || type.Equals("xs:untypedAtomic", StringComparison.Ordinal)) {
                if (IsDurationValue(value)) {
                    return true;  // We might be able to cast this.
                }
            }

            // We can cast from ourself or derivations of ourselves.
            if (aat is XSDuration) {
                return true;
            }

            return false;
        }

        private bool IsDurationValue(string value)
        {
            return value.StartsWith("P", StringComparison.Ordinal) || value.StartsWith("-P", StringComparison.Ordinal);
        }
    }
}
