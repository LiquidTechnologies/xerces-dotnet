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
 *     David Carver - bug 277770 - format of XSDouble for zero values incorrect.
 *     Mukul Gandhi - bug 279406 - improvements to negative zero values for xs:double
 *     David Carver (STAR) - bug 262765 - various numeric formatting fixes and calculations
 *     David Carver (STAR) - bug 262765 - fixed rounding errors.      
 *     Jesper Steen Moller - Bug 286062 - Fix idiv error cases and increase precision  
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSDouble.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the Double datatype</summary>
    public class XSDouble : NumericType
    {
        private const string XS_DOUBLE = "xs:double";

        private double? _value;

        private XPathDecimalFormat format = new XPathDecimalFormat(
			"0.################E0");

        /// <summary>Initialises a representation of the supplied number</summary>
        /// <param name="x">Number to be stored</param>
        public XSDouble(double x)
        {
            _value = new double?(x);
        }

        /// <summary>Initializes a representation of 0</summary>
        public XSDouble() : this(0)
        {
        }

        /// <summary>Initialises using a String represented number</summary>
        /// <param name="init">String representation of the number to be stored</param>
        public XSDouble(string init)
        {
            try {
                if (init.Equals("-INF", StringComparison.Ordinal)) {
                    _value = new double?(double.NegativeInfinity);
                } else if (init.Equals("INF", StringComparison.Ordinal)) {
                    _value = new double?(double.PositiveInfinity);
                } else {
                    _value = JavaDouble.Parse(init);
                }
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }

        /// <summary>Creates a new representation of the String represented number</summary>
        /// <param name="i">String representation of the number to be stored</param>
        /// <returns>New XSDouble representing the number supplied</returns>
        public static XSDouble Parse_double(string i)
        {
            try {
                double? d = null;
                if (i.Equals("INF", StringComparison.Ordinal)) {
                    d = new double?(double.PositiveInfinity);
                } else if (i.Equals("-INF", StringComparison.Ordinal)) {
                    d = new double?(double.NegativeInfinity);
                } else {
                    d = JavaDouble.Parse(i);
                }
                return new XSDouble(d.Value);
            } catch (FormatException) {
                return null;
            }
        }

        /// <summary>
        /// Creates a new result sequence consisting of the retrievable double number
        /// in the supplied result sequence
        /// </summary>
        /// <param name="arg">The result sequence from which to extract the double number.</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>A new result sequence consisting of the double number supplied.</returns>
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

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }

            XSDouble d = CastDouble(aat);

            if (d == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(d);
            return rs;
        }

        private bool IsCastable(AnyType aat)
        {
            if (aat is XSString || aat is XSUntypedAtomic ||
                aat is NodeType) {
                return true;
            }
            if (aat is XSBoolean || aat is NumericType) {
                return true;
            }
            return false;
        }

        private XSDouble CastDouble(AnyType aat)
        {
            if (aat is XSBoolean) {
                if (aat.String_value().Equals("true", StringComparison.Ordinal)) {
                    return new XSDouble(1.0E0);
                } else {
                    return new XSDouble(0.0E0);
                }
            }
            return Parse_double(aat.String_value());
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:double" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_DOUBLE;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"double" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "double";
        }

        /// <summary>Retrieves a String representation of the Decimal value stored</summary>
        /// <returns>String representation of the Decimal value stored</returns>
        public override string String_value()
        {
            if (Zero()) {
                return "0";
            }

            if (NegativeZero()) {
                return "-0";
            }

            if (Nan()) {
                return "NaN";
            }

            return format.XpathFormat(_value);
        }

        /// <summary>Check for whether this XSDouble represents NaN</summary>
        /// <returns>True if this XSDouble represents NaN. False otherwise.</returns>
        public virtual bool Nan()
        {
            return double.IsNaN(_value.Value);
        }

        /// <summary>Check for whether this XSDouble represents an infinite number (negative or positive)</summary>
        /// <returns>True if this XSDouble represents infinity. False otherwise.</returns>
        public virtual bool Infinite()
        {
            return double.IsInfinity(_value.Value);
        }

        /// <summary>Check for whether this XSDouble represents 0</summary>
        /// <returns>True if this XSDouble represents 0. False otherwise.</returns>
        public override bool Zero()
        {
            return (JavaDouble.Compare(_value.Value, 0.0E0) == 0);
        }

        /*
        * Check for whether this XSDouble represents -0
        *
        * @return True if this XSDouble represents -0. False otherwise.
        *
        * @since 1.1
        */
        public virtual bool NegativeZero()
        {
            return (JavaDouble.Compare(_value.Value, -0.0E0) == 0);
        }

        /// <summary>Retrieves the actual value of the number stored</summary>
        /// <returns>The actual value of the number stored</returns>
        public virtual double Double_value()
        {
            return _value.Value;
        }

        /// <summary>Equality comparison between this number and the supplied representation.</summary>
        /// <param name="aa">
        /// Representation to be compared with (must currently be of type
        ///            XSDouble)
        /// </param>
        /// <returns>
        /// True if the 2 representations represent the same number. False
        ///         otherwise
        /// </returns>
        public override bool Eq(AnyType aa, DynamicContext context)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new(aa);
            ResultSequence crs = Constructor(rs);

            if (crs.Empty()) {
                throw DynamicError.Throw_type_error();
            }
            AnyType cat = crs.First();

            XSDouble d = (XSDouble) cat;
            if (d.Nan() && Nan()) {
                return false;
            }

            // 0 = -0
            bool isThatValueZero = d.Zero() || d.NegativeZero();
            bool isThisValueZero = Zero() || NegativeZero();
            if (isThatValueZero && isThisValueZero) {
                return true;
            }

            double? thatvalue = new double?(d.Double_value());
            double? thisvalue = new double?(Double_value());

            return thisvalue.Equals(thatvalue);
        }

        /// <summary>Comparison between this number and the supplied representation.</summary>
        /// <param name="arg">
        /// Representation to be compared with (must currently be of type
        ///            XSDouble)
        /// </param>
        /// <returns>
        /// True if the supplied type represents a number smaller than this
        ///         one stored. False otherwise
        /// </returns>
        public override bool Gt(AnyType arg, DynamicContext context)
        {
            AnyType carg = ConvertArg(arg);

            XSDouble val = (XSDouble) Get_single_type(carg, typeof(XSDouble));
            return Double_value() > val.Double_value();
        }

        protected internal virtual AnyType ConvertArg(AnyType arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new(arg);
            rs = Constructor(rs);
            AnyType carg = rs.First();
            return carg;
        }

        /// <summary>
        /// Comparison between this number and the supplied representation. Currently
        /// no numeric type promotion exists so the supplied representation must be
        /// of type XSDouble.
        /// </summary>
        /// <param name="arg">
        /// Representation to be compared with (must currently be of type
        ///            XSDouble)
        /// </param>
        /// <returns>
        /// True if the supplied type represents a number greater than this
        ///         one stored. False otherwise
        /// </returns>
        public override bool Lt(AnyType arg, DynamicContext context)
        {
            AnyType carg = ConvertArg(arg);

            XSDouble val = (XSDouble) Get_single_type(carg, typeof(XSDouble));
            return Double_value() < val.Double_value();
        }

        // math
        /// <summary>
        /// Mathematical addition operator between this XSDouble and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an addition with</param>
        /// <returns>A XSDouble consisting of the result of the mathematical addition.</returns>
        public override ResultSequence Plus(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);
            AnyType at = Get_single_arg(carg);

            if (!(at is XSDouble))
                DynamicError.Throw_type_error();
            XSDouble val = (XSDouble) at;

            return ResultSequenceFactory.Create_new(new XSDouble(Double_value()
                    + val.Double_value()));
        }

        private ResultSequence ConvertResultSequence(ResultSequence arg)
        {
            ResultSequence carg = arg;
            Iterator it = carg.Iterator();
            while (it.HasNext()) {
                AnyType type = (AnyType) it.Next();
                if (type.String_type().Equals("xs:untypedAtomic", StringComparison.Ordinal) ||
                    type.String_type().Equals("xs:string", StringComparison.Ordinal)) {
                    throw DynamicError.Throw_type_error();
                }
            }

            carg = Constructor(carg);
            return carg;
        }

        /// <summary>
        /// Mathematical subtraction operator between this XSDouble and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an subtraction with</param>
        /// <returns>
        /// A XSDouble consisting of the result of the mathematical
        ///         subtraction.
        /// </returns>
        public override ResultSequence Minus(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDouble val = (XSDouble) Get_single_type(carg, typeof(XSDouble));

            return ResultSequenceFactory.Create_new(new XSDouble(Double_value()
                    - val.Double_value()));
        }

        /// <summary>
        /// Mathematical multiplication operator between this XSDouble and the
        /// supplied ResultSequence. Due to no numeric type promotion or conversion,
        /// the ResultSequence must be of type XSDouble.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an multiplication with</param>
        /// <returns>
        /// A XSDouble consisting of the result of the mathematical
        ///         multiplication.
        /// </returns>
        public override ResultSequence Times(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDouble val = (XSDouble) Get_single_type(carg, typeof(XSDouble));
            return ResultSequenceFactory.Create_new(new XSDouble(Double_value()
                    * val.Double_value()));
        }

        /// <summary>
        /// Mathematical division operator between this XSDouble and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an division with</param>
        /// <returns>A XSDouble consisting of the result of the mathematical division.</returns>
        public override ResultSequence Div(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDouble val = (XSDouble) Get_single_type(carg, typeof(XSDouble));
            return ResultSequenceFactory.Create_new(new XSDouble(Double_value()
                    / val.Double_value()));
        }

        /// <summary>
        /// Mathematical integer division operator between this XSDouble and the
        /// supplied ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an integer division with</param>
        /// <returns>
        /// A XSInteger consisting of the result of the mathematical integer
        ///         division.
        /// </returns>
        public override ResultSequence Idiv(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDouble val = (XSDouble) Get_single_type(carg, typeof(XSDouble));

            if (this.Nan() || val.Nan())
                throw DynamicError.Numeric_overflow("Dividend or divisor is NaN");

            if (this.Infinite())
                throw DynamicError.Numeric_overflow("Dividend is infinite");

            if (val.Zero())
                throw DynamicError.Div_zero(null);

            BigDecimal result = new BigDecimal((Double_value() / val.Double_value()));
            return ResultSequenceFactory.Create_new(new XSInteger(result.ToBigInteger()));
        }

        /// <summary>
        /// Mathematical modulus operator between this XSDouble and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a modulus with</param>
        /// <returns>A XSDouble consisting of the result of the mathematical modulus.</returns>
        public override ResultSequence Mod(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSDouble val = (XSDouble) Get_single_type(carg, typeof(XSDouble));
            return ResultSequenceFactory.Create_new(new XSDouble(Double_value()
                    % val.Double_value()));
        }

        /// <summary>Negation of the number stored</summary>
        /// <returns>A XSDouble representing the negation of this XSDecimal</returns>
        public override ResultSequence Unary_minus()
        {
            return ResultSequenceFactory.Create_new(new XSDouble(-1
                    * Double_value()));
        }

        // functions
        /// <summary>Absolutes the number stored</summary>
        /// <returns>A XSDouble representing the absolute value of the number stored</returns>
        public override NumericType Abs()
        {
            return new XSDouble(Math.Abs(Double_value()));
        }

        /// <summary>Returns the smallest integer greater than the number stored</summary>
        /// <returns>
        /// A XSDouble representing the smallest integer greater than the
        ///         number stored
        /// </returns>
        public override NumericType Ceiling()
        {
            return new XSDouble(JavaMath.Ceil(Double_value()));
        }

        /// <summary>Returns the largest integer smaller than the number stored</summary>
        /// <returns>
        /// A XSDouble representing the largest integer smaller than the
        ///         number stored
        /// </returns>
        public override NumericType Floor()
        {
            return new XSDouble(JavaMath.Floor(Double_value()));
        }

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A XSDouble representing the closest long of the number stored.</returns>
        public override NumericType Round()
        {
            BigDecimal value = new BigDecimal(_value.Value);
            BigDecimal round = value.SetScale(0, BigDecimal.ROUND_HALF_UP);
            return new XSDouble(round.DoubleValue());
        }

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A XSDouble representing the closest long of the number stored.</returns>
        public override NumericType Round_half_to_even()
        {

            return Round_half_to_even(0);
        }

        /// <summary>
        /// Returns the closest integer of the number stored with the specified
        /// precision.
        /// </summary>
        /// <param name="precision">An integer precision</param>
        /// <returns>A XSDouble representing the closest long of the number stored.</returns>
        public override NumericType Round_half_to_even(int precision)
        {
            BigDecimal value = new BigDecimal(_value.Value);
            BigDecimal round = value.SetScale(precision, BigDecimal.ROUND_HALF_EVEN);
            return new XSDouble(round.DoubleValue());
        }
    }
}
