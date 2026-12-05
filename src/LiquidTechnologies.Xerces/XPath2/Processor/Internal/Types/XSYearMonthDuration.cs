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
 *     Mukul Gandhi - bug 279373 - improvements to multiply operation on xs:yearMonthDuration
 *                                 data type.
 *     David Carver - bug 282223 - implementation of xs:duration data type.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSYearMonthDuration.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the YearMonthDuration datatype</summary>
    public class XSYearMonthDuration : XSDuration, CmpEq, CmpLt, CmpGt, MathPlus, MathMinus, MathTimes, MathDiv
    {
        private const string XS_YEAR_MONTH_DURATION = "xs:yearMonthDuration";

        /// <summary>
        /// Initialises using the supplied parameters. If the number of months
        /// supplied is more than 12, the number of years is adjusted accordingly.
        /// </summary>
        /// <param name="year">Number of years in this duration of time</param>
        /// <param name="month">Number of months in this duration of time</param>
        /// <param name="negative">
        /// True if this duration of time represents a backwards passage
        ///            through time. False otherwise
        /// </param>
        public XSYearMonthDuration(int year, int month, bool negative) : base(year, month, 0, 0, 0, 0, negative)
        {
        }

        /// <summary>Initialises to the given number of months</summary>
        /// <param name="months">Number of months in the duration of time</param>
        public XSYearMonthDuration(int months) : this(0, Math.Abs(months), months < 0)
        {
        }

        /// <summary>Initialises to a duration of no time (0years and 0months)</summary>
        public XSYearMonthDuration() : this(0, 0, false)
        {
        }

        /// <summary>
        /// Creates a new XSYearMonthDuration by parsing the supplied String
        /// represented duration of time
        /// </summary>
        /// <param name="str">String represented duration of time</param>
        /// <returns>
        /// New XSYearMonthDuration representing the duration of time
        ///         supplied
        /// </returns>
        public static XSDuration ParseYMDuration(string str)
        {
            bool negative = false;
            int year = 0;
            int month = 0;

            int state = 0; // 0 beginning
            // 1 year
            // 2 month
            // 3 done
            // 4 expecting P
            // 5 expecting Y or M
            // 6 expecting M or end
            // 7 expecting end

            string digits = "";
            for (int i = 0; i < str.Length; i++) {
                char x = str[i];

                switch (state) {
                // beginning
                case 0:
                    if (x == '-') {
                        negative = true;
                        state = 4;
                    } else if (x == 'P')
                        state = 5;
                    else
                        return null;
                    break;

                case 4:
                    if (x == 'P')
                        state = 5;
                    else
                        return null;
                    break;

                case 5:
                    if ('0' <= x && x <= '9')
                        digits += x;
                    else if (x == 'Y') {
                        if (digits.Length == 0)
                            return null;
                        year = JavaInteger.ParseInt(digits);
                        digits = "";
                        state = 6;
                    } else if (x == 'M') {
                        if (digits.Length == 0)
                            return null;
                        month = JavaInteger.ParseInt(digits);
                        state = 7;
                    } else
                        return null;
                    break;

                case 6:
                    if ('0' <= x && x <= '9')
                        digits += x;
                    else if (x == 'M') {
                        if (digits.Length == 0)
                            return null;
                        month = JavaInteger.ParseInt(digits);
                        state = 7;

                    } else
                        return null;
                    break;

                case 7:
                    return null;

                default:
                    JavaAssert.Assert(false);
                    return null;

                }
            }

            return new XSYearMonthDuration(year, month, negative);
        }

        /// <summary>Retrives the datatype's name</summary>
        /// <returns>"yearMonthDuration" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "yearMonthDuration";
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

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }


            XSDuration ymd = CastYearMonthDuration(aat);

            if (ymd == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(ymd);

            return rs;
        }

        private XSDuration CastYearMonthDuration(AnyAtomicType aat)
        {
            if (aat is XSDuration) {
                XSDuration duration = (XSDuration) aat;
                return new XSYearMonthDuration(duration.Year(), duration.Month(), duration.Negative());
            }

            return ParseYMDuration(aat.String_value());
        }

        /// <summary>
        /// Retrieves whether this duration represents a backward passage through
        /// time
        /// </summary>
        /// <returns>
        /// True if this duration represents a backward passage through time.
        ///         False otherwise
        /// </returns>
        public override bool Negative()
        {
            return _negative;
        }

        /// <summary>Retrieves a String representation of the duration of time stored</summary>
        /// <returns>String representation of the duration of time stored</returns>
        public override string String_value()
        {
            string strval = "";

            if (Negative())
                strval += "-";

            strval += "P";

            int years = Year();
            if (years != 0)
                strval += years + "Y";

            int months = Month();
            if (months == 0) {
                if (years == 0)
                    strval += months + "M";
            } else
                strval += months + "M";

            return strval;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:yearMonthDuration" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_YEAR_MONTH_DURATION;
        }

        /// <summary>Retrieves the duration of time stored as the number of months within it</summary>
        /// <returns>Number of months making up this duration of time</returns>
        public virtual int MonthValue()
        {
            int ret = Year() * 12 + Month();

            if (Negative())
                ret *= -1;

            return ret;
        }

        /// <summary>Equality comparison between this and the supplied duration of time.</summary>
        /// <param name="arg">The duration of time to compare with</param>
        /// <returns>True if they both represent the duration of time. False otherwise</returns>
        /// <exception cref="DynamicError"></exception>
        public override bool Eq(AnyType arg, DynamicContext context)
        {
            if (arg is XSDayTimeDuration) {
                XSDayTimeDuration dayTimeDuration = (XSDayTimeDuration)arg;
                return (MonthValue() == 0 && dayTimeDuration.Value() == 0.0);
            } else if (arg is XSYearMonthDuration) {
                XSYearMonthDuration yearMonthDuration = (XSYearMonthDuration)arg;
                return MonthValue() == yearMonthDuration.MonthValue();
            }
            XSDuration val = (XSDuration) NumericType
                    .Get_single_type(arg, typeof(XSDuration));
            return base.Eq(val, context);
        }

        /// <summary>Comparison between this and the supplied duration of time.</summary>
        /// <param name="arg">The duration of time to compare with</param>
        /// <returns>
        /// True if the supplied time represents a larger duration than that
        ///         stored. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public override bool Lt(AnyType arg, DynamicContext context)
        {
            XSYearMonthDuration val = (XSYearMonthDuration) NumericType
                    .Get_single_type(arg, typeof(XSYearMonthDuration));

            return MonthValue() < val.MonthValue();
        }

        /// <summary>Comparison between this and the supplied duration of time.</summary>
        /// <param name="arg">The duration of time to compare with</param>
        /// <returns>
        /// True if the supplied time represents a smaller duration than that
        ///         stored. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public override bool Gt(AnyType arg, DynamicContext context)
        {
            XSYearMonthDuration val = (XSYearMonthDuration) NumericType
                    .Get_single_type(arg, typeof(XSYearMonthDuration));

            return MonthValue() > val.MonthValue();
        }

        /// <summary>
        /// Mathematical addition between this duration stored and the supplied
        /// duration of time (of type XSYearMonthDuration)
        /// </summary>
        /// <param name="arg">The duration of time to add</param>
        /// <returns>
        /// New XSYearMonthDuration representing the resulting duration
        ///         after the addition
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Plus(ResultSequence arg)
        {
            XSYearMonthDuration val = (XSYearMonthDuration) NumericType
                    .Get_single_type(arg, typeof(XSYearMonthDuration));

            int res = MonthValue() + val.MonthValue();

            return ResultSequenceFactory.Create_new(new XSYearMonthDuration(res));
        }

        /// <summary>
        /// Mathematical subtraction between this duration stored and the supplied
        /// duration of time (of type XSYearMonthDuration)
        /// </summary>
        /// <param name="arg">The duration of time to subtract</param>
        /// <returns>
        /// New XSYearMonthDuration representing the resulting duration
        ///         after the subtraction
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Minus(ResultSequence arg)
        {
            XSYearMonthDuration val = (XSYearMonthDuration) NumericType
                    .Get_single_type(arg, typeof(XSYearMonthDuration));

            int res = MonthValue() - val.MonthValue();

            return ResultSequenceFactory.Create_new(new XSYearMonthDuration(res));
        }

        /// <summary>
        /// Mathematical multiplication between this duration stored and the supplied
        /// duration of time (of type XSYearMonthDuration)
        /// </summary>
        /// <param name="arg">The duration of time to multiply by</param>
        /// <returns>
        /// New XSYearMonthDuration representing the resulting duration
        ///         after the multiplication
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

            if (val.Infinite()) {
                throw DynamicError.OverflowDateTime();
            }

            int res = (int) JavaMath.Round(MonthValue() * val.Double_value());

            return ResultSequenceFactory.Create_new(new XSYearMonthDuration(res));
        }

        /// <summary>
        /// Mathematical division between this duration stored and the supplied
        /// duration of time (of type XSYearMonthDuration)
        /// </summary>
        /// <param name="arg">The duration of time to divide by</param>
        /// <returns>
        /// New XSYearMonthDuration representing the resulting duration
        ///         after the division
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual ResultSequence Div(ResultSequence arg)
        {
            if (arg.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = arg.First();

            if (at is XSDouble) {
                XSDouble dt = (XSDouble) at;

                int ret = 0;

                if (!dt.Zero())
                    ret = (int) JavaMath.Round(MonthValue() / dt.Double_value());

                return ResultSequenceFactory.Create_new(new XSYearMonthDuration(
                        ret));
            } else if (at is XSDecimal) {
                XSDecimal dt = (XSDecimal) at;

                int ret = 0;

                if (!dt.Zero())
                    ret = (int) JavaMath.Round(MonthValue() / dt.Value.DoubleValue());

                return ResultSequenceFactory.Create_new(new XSYearMonthDuration(
                        ret));
            } else if (at is XSYearMonthDuration) {
                XSYearMonthDuration md = (XSYearMonthDuration) at;

                double res = (double) MonthValue() / md.MonthValue();

                return ResultSequenceFactory.Create_new(new XSDecimal(new BigDecimal(res)));
            } else {
                DynamicError.Throw_type_error();
                return null; // unreach
            }
        }
    }
}
