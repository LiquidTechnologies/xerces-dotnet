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
 *     Mukul Gandhi - bug 279406 - improvements to negative zero values for xs:float
 *     David Carver - bug 262765 - fixed rounding errors.
 *     David Carver - bug 282223 - fixed casting errors.
 *     Jesper Steen Moller - Bug 286062 - Fix idiv error cases and increase precision  
 *     Jesper Steen Moller - bug 281028 - Added constructor from string
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSFloat.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the Float datatype</summary>
    public class XSFloat : NumericType
    {
        private const string XS_FLOAT = "xs:float";

        private float? _value;

        private XPathDecimalFormat format = new XPathDecimalFormat("0.#######E0");

        /// <summary>Initiates a representation of the supplied number</summary>
        /// <param name="x">The number to be stored</param>
        public XSFloat(float x)
        {
            _value = new float?(x);
        }

        /// <summary>Initiates a representation of 0</summary>
        public XSFloat() : this(0)
        {
        }

        /// <summary>Initialises using a String represented number</summary>
        /// <param name="init">String representation of the number to be stored</param>
        public XSFloat(string init)
        {
            try {
                if (init.Equals("-INF", StringComparison.Ordinal)) {
                    _value = new float?(float.NegativeInfinity);
                } else if (init.Equals("INF", StringComparison.Ordinal)) {
                    _value = new float?(float.PositiveInfinity);
                } else {
                    _value = JavaFloat.Parse(init);
                }
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:float" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_FLOAT;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"float" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "float";
        }

        /// <summary>Retrieves a String representation of the stored number</summary>
        /// <returns>String representation of the stored number</returns>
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

        /// <summary>Check for whether this datatype represents NaN</summary>
        /// <returns>True is this datatype represents NaN. False otherwise</returns>
        public virtual bool Nan()
        {
            return float.IsNaN(_value.Value);
        }

        /// <summary>Check for whether this datatype represents negative or positive infinity</summary>
        /// <returns>True is this datatype represents infinity. False otherwise</returns>
        public virtual bool Infinite()
        {
            return float.IsInfinity(_value.Value);
        }

        /// <summary>Check for whether this datatype represents 0</summary>
        /// <returns>True if this datatype represents 0. False otherwise</returns>
        public override bool Zero()
        {
            return (JavaFloat.Compare(_value.Value, 0) == 0);
        }

        /*
        * Check for whether this XSFloat represents -0
        *
        * @return True if this XSFloat represents -0. False otherwise.
        * @since 1.1
        */
        public virtual bool NegativeZero()
        {
            return (JavaFloat.Compare(_value.Value, -0.0f) == 0);
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the retrievable float in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which to extract the float</param>
        /// <returns>New ResultSequence consisting of the float supplied</returns>
        /// <exception cref="DynamicError"></exception>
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

            if (!(aat.String_type().Equals("xs:string", StringComparison.Ordinal) || aat is NodeType ||
                aat.String_type().Equals("xs:untypedAtomic", StringComparison.Ordinal) ||
                aat.String_type().Equals("xs:boolean", StringComparison.Ordinal) ||
                aat is NumericType)) {
                throw DynamicError.Cant_cast(null);
            }


            try {
                float? f = null;
                if (aat.String_value().Equals("INF", StringComparison.Ordinal)) {
                    f = new float?(float.PositiveInfinity);
                } else if (aat.String_value().Equals("-INF", StringComparison.Ordinal)) {
                    f = new float?(float.NegativeInfinity);
                } else if (aat is XSBoolean) {
                    if (aat.String_value().Equals("true", StringComparison.Ordinal)) {
                        f = JavaFloat.Parse("1.0E0");
                    } else {
                        f = JavaFloat.Parse("0.0E0");
                    }
                } else {
                    f = JavaFloat.Parse(aat.String_value());
                }
                rs.Add(new XSFloat(f.Value));
                return rs;
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }

        /// <summary>Retrieves the actual float value stored</summary>
        /// <returns>The actual float value stored</returns>
        public virtual float Float_value()
        {
            return _value.Value;
        }

        /// <summary>Equality comparison between this number and the supplied representation.</summary>
        /// <param name="aa">The datatype to compare with</param>
        /// <returns>
        /// True if the two representations are of the same number. False
        ///         otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public override bool Eq(AnyType aa, DynamicContext context)
        {
            AnyType carg = ConvertArg(aa);
            if (!(carg is XSFloat))
                DynamicError.Throw_type_error();

            XSFloat f = (XSFloat) carg;
            if (Nan() && f.Nan()) {
                return false;
            }

            // 0 = -0
            bool isThatValueZero = f.Zero() || f.NegativeZero();
            bool isThisValueZero = Zero() || NegativeZero();
            if (isThatValueZero && isThisValueZero) {
               return true;
            }

            float? thatvalue = new float?(f.Float_value());
            float? thisvalue = new float?(Float_value());

            return thisvalue.Equals(thatvalue);
        }

        /// <summary>Comparison between this number and the supplied representation.</summary>
        /// <param name="arg">The datatype to compare with</param>
        /// <returns>
        /// True if the supplied representation is a smaller number than the
        ///         one stored. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public override bool Gt(AnyType arg, DynamicContext context)
        {
            AnyType carg = ConvertArg(arg);
            XSFloat val = (XSFloat) Get_single_type(carg, typeof(XSFloat));
            return Float_value() > val.Float_value();
        }

        /// <summary>Comparison between this number and the supplied representation.</summary>
        /// <param name="arg">The datatype to compare with</param>
        /// <returns>
        /// True if the supplied representation is a greater number than the
        ///         one stored. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public override bool Lt(AnyType arg, DynamicContext context)
        {
            AnyType carg = ConvertArg(arg);
            XSFloat val = (XSFloat) Get_single_type(carg, typeof(XSFloat));
            return Float_value() < val.Float_value();
        }

        /// <summary>
        /// Mathematical addition operator between this XSFloat and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an addition with</param>
        /// <returns>A XSFloat consisting of the result of the mathematical addition.</returns>
        public override ResultSequence Plus(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);
            AnyType at = Get_single_arg(carg);
            if (!(at is XSFloat))
                DynamicError.Throw_type_error();
            XSFloat val = (XSFloat) at;

            return ResultSequenceFactory.Create_new(new XSFloat(Float_value()
                    + val.Float_value()));
        }

        /// <summary>
        /// Mathematical subtraction operator between this XSFloat and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a subtraction with</param>
        /// <returns>
        /// A XSFloat consisting of the result of the mathematical
        ///         subtraction.
        /// </returns>
        public override ResultSequence Minus(ResultSequence arg)
        {
            ResultSequence carg = Constructor(arg);
            AnyType at = Get_single_arg(carg);
            if (!(at is XSFloat))
                DynamicError.Throw_type_error();
            XSFloat val = (XSFloat) at;

            return ResultSequenceFactory.Create_new(new XSFloat(Float_value()
                    - val.Float_value()));
        }

        /// <summary>
        /// Mathematical multiplication operator between this XSFloat and the
        /// supplied ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a multiplication with</param>
        /// <returns>
        /// A XSFloat consisting of the result of the mathematical
        ///         multiplication.
        /// </returns>
        public override ResultSequence Times(ResultSequence arg)
        {
            ResultSequence carg = Constructor(arg);
            XSFloat val = (XSFloat) Get_single_type(carg, typeof(XSFloat));
            return ResultSequenceFactory.Create_new(new XSFloat(Float_value()
                    * val.Float_value()));
        }

        /// <summary>
        /// Mathematical division operator between this XSFloat and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a division with</param>
        /// <returns>A XSFloat consisting of the result of the mathematical division.</returns>
        public override ResultSequence Div(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);
            XSFloat val = (XSFloat) Get_single_type(carg, typeof(XSFloat));
            return ResultSequenceFactory.Create_new(new XSFloat(Float_value()
                    / val.Float_value()));
        }

        /// <summary>
        /// Mathematical integer division operator between this XSFloat and the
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
            XSFloat val = (XSFloat) Get_single_type(carg, typeof(XSFloat));

            if (this.Nan() || val.Nan())
                throw DynamicError.Numeric_overflow("Dividend or divisor is NaN");

            if (this.Infinite())
                throw DynamicError.Numeric_overflow("Dividend is infinite");

            if (val.Zero())
                throw DynamicError.Div_zero(null);

            BigDecimal result = BigDecimal.ValueOf(((double)(Float_value() /
                                                     val.Float_value())).ToJavaLong());
            return ResultSequenceFactory.Create_new(new XSInteger(result.ToBigInteger()));
        }

        /// <summary>
        /// Mathematical modulus operator between this XSFloat and the supplied
        /// ResultSequence. Due to no numeric type promotion or conversion, the
        /// ResultSequence must be of type XSFloat.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a modulus with</param>
        /// <returns>A XSFloat consisting of the result of the mathematical modulus.</returns>
        public override ResultSequence Mod(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);
            XSFloat val = (XSFloat) Get_single_type(carg, typeof(XSFloat));
            return ResultSequenceFactory.Create_new(new XSFloat(Float_value()
                    % val.Float_value()));
        }

        /// <summary>Negates the number stored</summary>
        /// <returns>A XSFloat representing the negation of the number stored</returns>
        public override ResultSequence Unary_minus()
        {
            return ResultSequenceFactory
                    .Create_new(new XSFloat(-1 * Float_value()));
        }

        /// <summary>Absolutes the number stored</summary>
        /// <returns>A XSFloat representing the absolute value of the number stored</returns>
        public override NumericType Abs()
        {
            return new XSFloat(Math.Abs(Float_value()));
        }

        /// <summary>Returns the smallest integer greater than the number stored</summary>
        /// <returns>
        /// A XSFloat representing the smallest integer greater than the
        ///         number stored
        /// </returns>
        public override NumericType Ceiling()
        {
            return new XSFloat((float) JavaMath.Ceil(Float_value()));
        }

        /// <summary>Returns the largest integer smaller than the number stored</summary>
        /// <returns>
        /// A XSFloat representing the largest integer smaller than the
        ///         number stored
        /// </returns>
        public override NumericType Floor()
        {
            return new XSFloat((float) JavaMath.Floor(Float_value()));
        }

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A XSFloat representing the closest long of the number stored.</returns>
        public override NumericType Round()
        {
            BigDecimal value = new BigDecimal(Float_value());
            BigDecimal round = value.SetScale(0, BigDecimal.ROUND_HALF_UP);
            return new XSFloat(round.FloatValue());
        }

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A XSFloat representing the closest long of the number stored.</returns>
        public override NumericType Round_half_to_even()
        {
            return Round_half_to_even(0);
        }

        /// <summary>Returns the closest integer of the number stored with the specified precision.</summary>
        /// <param name="precision">An integer precision</param>
        /// <returns>A XSFloat representing the closest long of the number stored.</returns>
        public override NumericType Round_half_to_even(int precision)
        {
            BigDecimal value = new BigDecimal(_value.Value);
            BigDecimal round = value.SetScale(precision, BigDecimal.ROUND_HALF_EVEN);
            return new XSFloat(round.FloatValue());
        }

        protected internal virtual AnyType ConvertArg(AnyType arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new(arg);
            rs = Constructor(rs);
            AnyType carg = rs.First();
            return carg;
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
    }
}
