/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274805 - improvements to xs:integer data type
 *     David Carver (STAR) - bug 277774 - XSDecimal returning wrong values.
 *     David Carver (STAR) - bug 262765 - various numeric formatting fixes and calculations
 *     David Carver (STAR) - bug 282223 - Can't Cast Exponential values to Decimal values.
 *     David Carver (STAR) - bug 262765 - fixed edge case where rounding was occuring when it shouldn't. 
 *     Jesper Steen Moller - bug 262765 - fix type tests
 *     David Carver (STAR) - bug 262765 - fixed abs value tests.
 *     Jesper Steen Moller - bug 281028 - fixed division of zero (no, not by)
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSDecimal.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the Decimal datatype</summary>
    public class XSDecimal : NumericType
    {
        private const string XS_DECIMAL = "xs:decimal";

        private BigDecimal _value;

        private XPathDecimalFormat format = new XPathDecimalFormat("0.####################");

        /// <summary>Initiates a representation of 0.0</summary>
        public XSDecimal() : this(BigDecimal.ValueOf(0))
        {
        }

        /// <summary>Initiates a representation of the supplied number</summary>
        /// <param name="x">Number to be stored</param>
        public XSDecimal(BigDecimal x)
        {
            _value = x;
        }

        public XSDecimal(string x)
        {
            //_value = new BigDecimal(x, MathContext.DECIMAL128);
            _value = new BigDecimal(x);
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:decimal" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_DECIMAL;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"decimal" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "decimal";
        }

        /// <summary>Retrieves a String representation of the Decimal value stored</summary>
        /// <returns>String representation of the Decimal value stored</returns>
        public override string String_value()
        {

            if (Zero()) {
                return "0";
            }

            // strip trailing zeros
            _value = new BigDecimal((_value.ToString()).ReplaceFirst("0*", ""));

            return format.XpathFormat(_value);
        }

        /// <summary>Check if this XSDecimal represents 0</summary>
        /// <returns>True if this XSDecimal represents 0. False otherwise</returns>
        public override bool Zero()
        {
            return (_value.CompareTo(new BigDecimal(0.0)) == 0);
        }

        /// <summary>
        /// Creates a new result sequence consisting of the retrievable decimal
        /// number in the supplied result sequence
        /// </summary>
        /// <param name="arg">The result sequence from which to extract the decimal number.</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>A new result sequence consisting of the decimal number supplied.</returns>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyType aat = arg.First();

            if (aat is XSDuration || aat is CalendarType ||
                aat is XSBase64Binary || aat is XSHexBinary ||
                aat is XSAnyURI) {
                throw DynamicError.InvalidType();
            }

            if (aat.String_value().IndexOf("-INF", StringComparison.Ordinal) != -1) {
                throw DynamicError.Cant_cast(null);
            }

            if (!IsLexicalValue(aat.String_value())) {
                throw DynamicError.InvalidLexicalValue();
            }

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }

            try {
                // XPath doesn't allow for converting Exponents to Decimal values.

                XSDecimal @decimal = CastDecimal(aat);

                rs.Add(@decimal);
                return rs;
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }

        protected internal virtual bool IsLexicalValue(string value)
        {
            if (value.EqualsIgnoreCase("inf")) {
                return false;
            }

            if (value.EqualsIgnoreCase("-inf")) {
                return false;
            }
            return true;
        }

        private bool IsCastable(AnyType aat)
        {
            if (aat is XSBoolean || aat is NumericType) {
                return true;
            }

            if ((aat.String_value().IndexOf("E", StringComparison.Ordinal) != -1) ||
                (aat.String_value().IndexOf("e", StringComparison.Ordinal) != -1)) {
                return false;
            }

            if (aat is XSString || aat is XSUntypedAtomic ||
                aat is NodeType) {
                return true;
            }
            return false;
        }

        private XSDecimal CastDecimal(AnyType aat)
        {
            if (aat is XSBoolean) {
                if (aat.String_value().Equals("true", StringComparison.Ordinal)) {
                    return new XSDecimal(new BigDecimal("1"));
                } else {
                    return new XSDecimal(new BigDecimal("0"));
                }
            }
            return new XSDecimal(aat.String_value());
        }

        /// <summary>Retrieves the actual value of the number stored</summary>
        /// <returns>The actual value of the number stored</returns>
        [Obsolete("Use getValue() instead.")]
        public virtual double Double_value()
        {
            return _value.DoubleValue();
        }

        public virtual BigDecimal Value
        {
            get
            {
                return _value;
            }
        }

        /// <summary>Sets the number stored to that supplied</summary>
        /// <param name="x">Number to be stored</param>
        public virtual void Set_double(double x)
        {
            _value = new BigDecimal(x);
        }

        // comparisons
        /// <summary>Equality comparison between this number and the supplied representation.</summary>
        /// <param name="at">
        /// Representation to be compared with (must currently be of type
        ///            XSDecimal)
        /// </param>
        /// <returns>
        /// True if the 2 representation represent the same number. False
        ///         otherwise
        /// </returns>
        public override bool Eq(AnyType at, DynamicContext context)
        {
            XSDecimal dt = null;
            if (at is XSString) {
               DynamicError.InvalidType();
            }
            else if (!(at is XSDecimal)) {
                ResultSequence rs = ResultSequenceFactory.Create_new(at);

                ResultSequence crs = Constructor(rs);
                if (crs.Empty()) {
                    throw DynamicError.Throw_type_error();
                }

                AnyType cat = crs.First();

                dt = (XSDecimal) cat;
            } else {
                dt = (XSDecimal) at;
            }
            return (_value.CompareTo(dt.Value) == 0);
        }

        /// <summary>Comparison between this number and the supplied representation.</summary>
        /// <param name="arg">
        /// Representation to be compared with (must currently be of type
        ///            XSDecimal)
        /// </param>
        /// <returns>
        /// True if the supplied type represents a number smaller than this
        ///         one stored. False otherwise
        /// </returns>
        public override bool Gt(AnyType arg, DynamicContext context)
        {
            AnyType carg = ConvertArg(arg);

            XSDecimal val = (XSDecimal) Get_single_type(carg, typeof(XSDecimal));
            return (_value.CompareTo(val.Value) == 1);
        }

        protected internal virtual AnyType ConvertArg(AnyType arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new(arg);
            rs = Constructor(rs);
            AnyType carg = rs.First();
            return carg;
        }

        /// <summary>Comparison between this number and the supplied representation.</summary>
        /// <param name="arg">
        /// Representation to be compared with (must currently be of type
        ///            XSDecimal)
        /// </param>
        /// <returns>
        /// True if the supplied type represents a number greater than this
        ///         one stored. False otherwise
        /// </returns>
        public override bool Lt(AnyType arg, DynamicContext context)
        {
            AnyType carg = ConvertArg(arg);
            XSDecimal val = (XSDecimal) Get_single_type(carg, typeof(XSDecimal));
            return (_value.CompareTo(val.Value) == -1);
        }

        // math
        /// <summary>
        /// Mathematical addition operator between this XSDecimal and the supplied
        /// ResultSequence. Due to no numeric type promotion or conversion, the
        /// ResultSequence must be of type XSDecimal.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an addition with</param>
        /// <returns>
        /// A XSDecimal consisting of the result of the mathematical
        ///         addition.
        /// </returns>
        public override ResultSequence Plus(ResultSequence arg)
        {
            // get arg
            ResultSequence carg = ConvertResultSequence(arg);
            AnyType at = Get_single_arg(carg);
            if (!(at is XSDecimal))
                DynamicError.Throw_type_error();
            XSDecimal dt = (XSDecimal) at;

            // own it
            return ResultSequenceFactory.Create_new(new XSDecimal(_value.Add(dt.Value)));
        }

        private ResultSequence ConvertResultSequence(ResultSequence arg)
        {
            ResultSequence carg = arg;
            Iterator it = carg.Iterator();
            while (it.HasNext()) {
                AnyType type = (AnyType) it.Next();
                if (type.String_type().Equals("xs:untypedAtomic", StringComparison.Ordinal) ||
                    type.String_type().Equals("xs:string", StringComparison.Ordinal)) {
                    throw DynamicError.InvalidType();
                }
            }
            carg = Constructor(carg);
            return carg;
        }

        /// <summary>
        /// Mathematical subtraction operator between this XSDecimal and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a subtraction with</param>
        /// <returns>
        /// A XSDecimal consisting of the result of the mathematical
        ///         subtraction.
        /// </returns>
        public override ResultSequence Minus(ResultSequence arg)
        {

            ResultSequence carg = ConvertResultSequence(arg);

            AnyType at = Get_single_arg(carg);
            if (!(at is XSDecimal))
                DynamicError.Throw_type_error();
            XSDecimal dt = (XSDecimal) at;

            return ResultSequenceFactory.Create_new(new XSDecimal(_value.Subtract(dt.Value)));
        }

        /// <summary>
        /// Mathematical multiplication operator between this XSDecimal and the
        /// supplied ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a multiplication with</param>
        /// <returns>
        /// A XSDecimal consisting of the result of the mathematical
        ///         multiplication.
        /// </returns>
        public override ResultSequence Times(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDecimal val = (XSDecimal) Get_single_type(carg, typeof(XSDecimal));
            BigDecimal result = _value.Multiply(val.Value);
            return ResultSequenceFactory.Create_new(new XSDecimal(result));
        }

        /// <summary>
        /// Mathematical division operator between this XSDecimal and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a division with</param>
        /// <returns>
        /// A XSDecimal consisting of the result of the mathematical
        ///         division.
        /// </returns>
        public override ResultSequence Div(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDecimal val = (XSDecimal) Get_single_type(carg, typeof(XSDecimal));
            if (val.Zero()) {
                throw DynamicError.Div_zero(null);
            }
            BigDecimal result = Value.Divide(val.Value, 18, BigDecimal.ROUND_HALF_EVEN);
            return ResultSequenceFactory.Create_new(new XSDecimal(result));
        }

        /// <summary>
        /// Mathematical integer division operator between this XSDecimal and the
        /// supplied ResultSequence. Due to no numeric type promotion or conversion,
        /// the ResultSequence must be of type XSDecimal.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an integer division with</param>
        /// <returns>
        /// A XSInteger consisting of the result of the mathematical integer
        ///         division.
        /// </returns>
        public override ResultSequence Idiv(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDecimal val = (XSDecimal) Get_single_type(carg, typeof(XSDecimal));

            if (val.Zero())
                throw DynamicError.Div_zero(null);
            BigInteger _ivalue = _value.ToBigInteger();
            BigInteger ival =  val.Value.ToBigInteger();
            BigInteger result = _ivalue.Divide(ival);
            return ResultSequenceFactory.Create_new(new
                               XSInteger(result));
        }

        /// <summary>
        /// Mathematical modulus operator between this XSDecimal and the supplied
        /// ResultSequence. Due to no numeric type promotion or conversion, the
        /// ResultSequence must be of type XSDecimal.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a modulus with</param>
        /// <returns>A XSDecimal consisting of the result of the mathematical modulus.</returns>
        public override ResultSequence Mod(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDecimal val = (XSDecimal) Get_single_type(carg, typeof(XSDecimal));

            // BigDecimal result = _value.remainder(val.getValue());
            BigDecimal result = Remainder(_value, val.Value);

            return ResultSequenceFactory.Create_new(new XSDecimal(result));
        }

        public static BigDecimal Remainder(BigDecimal value, BigDecimal divisor)
        {
            // return value.remainder(divisor);

            // appx as of now. JDK 1.4 doesn't support BigDecimal.remainder(..)
            BigDecimal dividend = value.Divide(divisor, BigDecimal.ROUND_DOWN);
            BigDecimal ceilDividend = new BigDecimal(dividend.ToBigInteger());

            return value.Subtract(ceilDividend.Multiply(divisor));
        }

        /// <summary>Negation of the number stored</summary>
        /// <returns>A XSDecimal representing the negation of this XSDecimal</returns>
        public override ResultSequence Unary_minus()
        {
            BigDecimal result = _value.Negate();
            return ResultSequenceFactory.Create_new(new XSDecimal(result));
        }

        // functions
        /// <summary>Absolutes the number stored</summary>
        /// <returns>A XSDecimal representing the absolute value of the number stored</returns>
        public override NumericType Abs()
        {
            return new XSDecimal(_value.Abs());
        }

        /// <summary>Returns the smallest integer greater than the number stored</summary>
        /// <returns>
        /// A XSDecimal representing the smallest integer greater than the
        ///         number stored
        /// </returns>
        public override NumericType Ceiling()
        {
            BigDecimal ceiling = _value.SetScale(0, BigDecimal.ROUND_CEILING);
            return new XSDecimal(ceiling);
        }

        /// <summary>Returns the largest integer smaller than the number stored</summary>
        /// <returns>
        /// A XSDecimal representing the largest integer smaller than the
        ///         number stored
        /// </returns>
        public override NumericType Floor()
        {
            BigDecimal floor = _value.SetScale(0, BigDecimal.ROUND_FLOOR);
            return new XSDecimal(floor);
        }

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A XSDecimal representing the closest long of the number stored.</returns>
        public override NumericType Round()
        {
            BigDecimal round = _value.SetScale(0, BigDecimal.ROUND_UP);
            return new XSDecimal(round);
        }

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A XSDecimal representing the closest long of the number stored.</returns>
        public override NumericType Round_half_to_even()
        {
            return Round_half_to_even(0);
        }

        /// <summary>Returns the closest integer of the number stored with the specified precision.</summary>
        /// <param name="precision">An integer precision</param>
        /// <returns>A XSDecimal representing the closest long of the number stored.</returns>
        public override NumericType Round_half_to_even(int precision)
        {
            BigDecimal round = _value.SetScale(precision, BigDecimal.ROUND_HALF_EVEN);
            return new XSDecimal(round);
        }
    }
}
