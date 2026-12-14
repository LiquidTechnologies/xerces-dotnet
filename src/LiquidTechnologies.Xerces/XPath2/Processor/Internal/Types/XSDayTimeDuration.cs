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
 *     Mukul Gandhi - bug 279377 - improvements to multiplication and division operations
 *                                 on xs:dayTimeDuration.
 *     David Carver - bug 282223 - implementation of xs:duration
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSDayTimeDuration.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the DayTimeDuration datatype</summary>
    public class XSDayTimeDuration : XSDuration, CmpEq, CmpLt, CmpGt, MathPlus, MathMinus, MathTimes, MathDiv
    {
        private const string XS_DAY_TIME_DURATION = "xs:dayTimeDuration";

        /// <summary>
        /// Initialises to the supplied parameters. If more than 24 hours is
        /// supplied, the number of days is adjusted acordingly. The same occurs for
        /// minutes and seconds
        /// </summary>
        /// <param name="days">Number of days in this duration of time</param>
        /// <param name="hours">Number of hours in this duration of time</param>
        /// <param name="minutes">Number of minutes in this duration of time</param>
        /// <param name="seconds">Number of seconds in this duration of time</param>
        /// <param name="negative">
        /// True if this duration of time represents a backwards passage
        ///            through time. False otherwise
        /// </param>
        public XSDayTimeDuration(int days, int hours, int minutes, double seconds, bool negative) : base(0, 0, days, hours, minutes, seconds, negative)
        {
        }

        /// <summary>Initialises to the given number of seconds</summary>
        /// <param name="secs">Number of seconds in the duration of time</param>
        public XSDayTimeDuration(double secs) : base(0, 0, 0, 0, 0, Math.Abs(secs), secs < 0)
        {
        }

        /// <summary>Initialises to a duration of no time (0days, 0hours, 0minutes, 0seconds)</summary>
        public XSDayTimeDuration() : base(0, 0, 0, 0, 0, 0.0, false)
        {
        }

        /// <summary>Creates a copy of this representation of a time duration</summary>
        /// <returns>New XSDayTimeDuration representing the duration of time stored</returns>
        /// <exception cref="NotSupportedException"></exception>
        public override object Clone()
        {
            return new XSDayTimeDuration(Days(), Hours(), Minutes(), Seconds(),
                    Negative());
        }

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

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }

            XSDuration dtd = CastDayTimeDuration(aat);

            if (dtd == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(dtd);

            return rs;
        }

        private XSDuration CastDayTimeDuration(AnyAtomicType aat)
        {
            if (aat is XSDuration) {
                XSDuration duration = (XSDuration) aat;
                return new XSDayTimeDuration(duration.Days(), duration.Hours(), duration.Minutes(), duration.Seconds(), duration.Negative());
            }

            return ParseDTDuration(aat.String_value());
        }

        /// <summary>
        /// Creates a new XSDayTimeDuration by parsing the supplied String
        /// represented duration of time
        /// </summary>
        /// <param name="str">String represented duration of time</param>
        /// <returns>New XSDayTimeDuration representing the duration of time supplied</returns>
        public new static XSDuration ParseDTDuration(string str)
        {
            bool negative = false;
            int days = 0;
            int hours = 0;
            int minutes = 0;
            double seconds = 0;

            // string following the P
            string pstr = null;
            string tstr = null;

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
                // get the days
                int index = pstr.IndexOf('D');
                bool did_something = false;

                // no D... must have T
                if (index == -1) {
                    if (pstr.StartsWith("T", StringComparison.Ordinal)) {
                        tstr = pstr.Substring(1, pstr.Length - 1);
                    } else
                        return null;
                } else {
                    string digit = pstr.Substring(0, index);
                    days = JavaInteger.ParseInt(digit);
                    tstr = pstr.Substring(index + 1, pstr.Length - (index + 1));

                    if (tstr.StartsWith("T", StringComparison.Ordinal)) {
                        tstr = tstr.Substring(1, tstr.Length - 1);
                    } else {
                        if (tstr.Length > 0)
                            return null;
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
                if (did_something) {
                    // make sure we parsed it all
                    if (tstr.Length != 0)
                        return null;
                } else {
                    return null;
                }

            } catch (FormatException) {
                return null;
            }

            return new XSDayTimeDuration(days, hours, minutes, seconds, negative);
        }

        /// <summary>Retrives the datatype's name</summary>
        /// <returns>"dayTimeDuration" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "dayTimeDuration";
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:dayTimeDuration" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_DAY_TIME_DURATION;
        }

        /// <summary>
        /// Mathematical addition between this duration stored and the supplied
        /// duration of time (of type XSDayTimeDuration)
        /// </summary>
        /// <param name="arg">The duration of time to add</param>
        /// <returns>
        /// New XSDayTimeDuration representing the resulting duration after
        ///         the addition
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Plus(ResultSequence arg)
        {
            XSDuration val = (XSDuration) NumericType
                    .Get_single_type(arg, typeof(XSDayTimeDuration));

            double res = Value() + val.Value();

            return ResultSequenceFactory.Create_new(new XSDayTimeDuration(res));
        }

        /// <summary>
        /// Mathematical subtraction between this duration stored and the supplied
        /// duration of time (of type XSDayTimeDuration)
        /// </summary>
        /// <param name="arg">The duration of time to subtract</param>
        /// <returns>
        /// New XSDayTimeDuration representing the resulting duration after
        ///         the subtraction
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Minus(ResultSequence arg)
        {
            XSDuration val = (XSDuration) NumericType
                    .Get_single_type(arg, typeof(XSDayTimeDuration));

            double res = Value() - val.Value();

            return ResultSequenceFactory.Create_new(new XSDayTimeDuration(res));
        }

        /// <summary>
        /// Mathematical multiplication between this duration stored and the supplied
        /// duration of time (of type XSDayTimeDuration)
        /// </summary>
        /// <param name="arg">The duration of time to multiply by</param>
        /// <returns>
        /// New XSDayTimeDuration representing the resulting duration after
        ///         the multiplication
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Times(ResultSequence arg)
        {
            ResultSequence convertedRS = arg;

            if (arg.Size() == 1) {
                AnyType argValue = arg.First();
                if (argValue is XSDecimal) {
                    convertedRS = ResultSequenceFactory.Create_new(new XSDouble(argValue.String_value()));
                }
            }

            XSDouble val = (XSDouble) NumericType.Get_single_type(convertedRS,
                                                      typeof(XSDouble));
            if (val.Nan()) {
                throw DynamicError.Nan();
            }

            double res = Value() * val.Double_value();

            return ResultSequenceFactory.Create_new(new XSDayTimeDuration(res));
        }

        /// <summary>
        /// Mathematical division between this duration stored and the supplied
        /// duration of time (of type XSDayTimeDuration)
        /// </summary>
        /// <param name="arg">The duration of time to divide by</param>
        /// <returns>
        /// New XSDayTimeDuration representing the resulting duration after
        ///         the division
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Div(ResultSequence arg)
        {
                    if (arg.Size() != 1)
                        DynamicError.Throw_type_error();

                    AnyType at = arg.First();

                    if (at is XSDouble) {
                        XSDouble dt = (XSDouble) at;
                        double retval = 0;

                        if (dt.Nan()) {
                            throw DynamicError.Nan();
                        }

                        if (!dt.Zero()) {
                            BigDecimal ret = new BigDecimal(0);

                            if (dt.Infinite()) {
                                retval = Value() / dt.Double_value();
                            } else {
                                ret = new BigDecimal(Value());
                                ret = ret.Divide(new BigDecimal(dt.Double_value()), 18, BigDecimal.ROUND_HALF_EVEN);
                                retval = ret.DoubleValue();
                            }
                        } else {
                            throw DynamicError.OverflowUnderflow();
                        }
            //              ret = value() / dt.double_value();


                        return ResultSequenceFactory
                                .Create_new(new XSDayTimeDuration(retval));
                    } else if (at is XSDecimal) {
                        XSDecimal dt = (XSDecimal) at;

                        BigDecimal ret = new BigDecimal(0);

                        if (!dt.Zero()) {
                            ret = new BigDecimal(Value());
                            ret = ret.Divide(dt.Value, 18, BigDecimal.ROUND_HALF_EVEN);
                        } else {
                            throw DynamicError.OverflowUnderflow();
                        }

                        return ResultSequenceFactory.Create_new(new XSDayTimeDuration(
                                ret.IntValue()));
                    } else if (at is XSDayTimeDuration) {
                        XSDuration md = (XSDuration) at;

                        BigDecimal res = null;
                        try {
                            Duration thisDuration  = DatatypeFactory.NewInstance().NewDuration(String_value());
                            Duration mdduration = DatatypeFactory.NewInstance().NewDuration(md.String_value());
                            double thistime = thisDuration.GetTimeInMillis(JavaCalendar.GetInstance());
                            double thattime = mdduration.GetTimeInMillis(JavaCalendar.GetInstance());
                            res = new BigDecimal(thistime);
                            BigDecimal l = new BigDecimal(thattime);
                            res = res.Divide(l, 18, BigDecimal.ROUND_HALF_EVEN);
                        } catch (DatatypeConfigurationException) {

                        }

            //          double res = value() / md.value();

                        return ResultSequenceFactory.Create_new(new XSDecimal(res));
                    } else {
                        DynamicError.Throw_type_error();
                        return null; // unreach
                    }
        }
    }
}
