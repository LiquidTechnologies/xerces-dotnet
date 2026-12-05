/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274805 - improvements to xs:integer data type. Using Java
 *                      BigInteger class to enhance numerical range to -INF -> +INF.
 *     David Carver (STAR) - bug 262765 - fix comparision to zero.
 *     David Carver (STAR) - bug 282223 - fix casting issues.
 *     Jesper Steen Moller - bug 262765 - fix type tests
 *     Jesper Steen Moller - bug 281028 - Added constructor from string
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSInteger.java, xercesj/xpath20 commit be006f92).

using System;
using System.Globalization;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the Integer datatype</summary>
    public class XSInteger : XSDecimal
    {
        private const string XS_INTEGER = "xs:integer";

        private BigInteger _value;

        /// <summary>Initializes a representation of 0</summary>
        public XSInteger() : this(new BigInteger(0))
        {
        }

        /// <summary>Initializes a representation of the supplied integer</summary>
        /// <param name="x">Integer to be stored</param>
        public XSInteger(BigInteger x) : base(new BigDecimal(x))
        {

            _value = x;
        }

        /// <summary>Initializes a representation of the supplied integer</summary>
        /// <param name="x">Integer to be stored</param>
        public XSInteger(string x) : base(new BigDecimal(x))
        {

            _value = JavaBigInteger.Parse(x);
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:integer" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_INTEGER;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"integer" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "integer";
        }

        /// <summary>Retrieves a String representation of the integer stored</summary>
        /// <returns>String representation of the integer stored</returns>
        public override string String_value()
        {
            return _value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Check whether the integer represented is 0</summary>
        /// <returns>True is the integer represented is 0. False otherwise</returns>
        public override bool Zero()
        {
            return (_value.CompareTo(BigInteger.Zero) == 0);
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable integer in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which the integer is to be extracted</param>
        /// <returns>New ResultSequence consisting of the integer supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            // the function conversion rules apply here too. Get the argument
            // and convert it's string value to an integer.
            AnyType aat = arg.First();

            if (aat is XSDuration || aat is CalendarType ||
                aat is XSBase64Binary || aat is XSHexBinary ||
                aat is XSAnyURI) {
                throw DynamicError.InvalidType();
            }

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }


            try {
                BigInteger bigInt = CastInteger(aat);
                rs.Add(new XSInteger(bigInt));
                return rs;
            } catch (FormatException) {
                throw DynamicError.InvalidLexicalValue();
            }
        }

        private BigInteger CastInteger(AnyType aat)
        {
            if (aat is XSBoolean) {
                if (aat.String_value().Equals("true", StringComparison.Ordinal)) {
                    return BigInteger.One;
                } else {
                    return BigInteger.Zero;
                }
            }

            if (aat is XSDecimal || aat is XSFloat ||
                    aat is XSDouble) {
                    BigDecimal bigDec =  new BigDecimal(aat.String_value());
                    return bigDec.ToBigInteger();
            }

            return JavaBigInteger.Parse(aat.String_value());
        }

        private bool IsCastable(AnyType aat)
        {
            if (aat is XSString || aat is XSUntypedAtomic ||
                aat is NodeType) {
                if (IsLexicalValue(aat.String_value())) {
                    return true;
                } else {
                    return false;
                }
            }
            if (aat is XSBoolean || aat is NumericType) {
                return true;
            }
            return false;
        }

        protected internal override bool IsLexicalValue(string value)
        {

            try {
                JavaBigInteger.Parse(value);
            } catch (FormatException) {
                return false;
            }

            return true;
        }

        /// <summary>Retrieves the actual integer value stored</summary>
        /// <returns>The actual integer value stored</returns>
        public virtual BigInteger Int_value()
        {
            return _value;
        }

        /// <summary>Sets the integer stored to that supplied</summary>
        /// <param name="x">Integer to be stored</param>
        public virtual void Set_int(BigInteger x)
        {
            _value = x;
            Set_double(x.IntValue());
        }

        /// <summary>
        /// Mathematical addition operator between this XSInteger and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform an addition with</param>
        /// <returns>
        /// A XSInteger consisting of the result of the mathematical
        ///         addition.
        /// </returns>
        public override ResultSequence Plus(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);
            AnyType at = Get_single_arg(carg);
            if (!(at is XSInteger))
                DynamicError.Throw_type_error();

            XSInteger val = (XSInteger)at;

            return ResultSequenceFactory.Create_new(new
                                       XSInteger(Int_value().Add(val.Int_value())));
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
        /// Mathematical subtraction operator between this XSInteger and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a subtraction with</param>
        /// <returns>
        /// A XSInteger consisting of the result of the mathematical
        ///         subtraction.
        /// </returns>
        public override ResultSequence Minus(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);
            XSInteger val = (XSInteger) Get_single_type(carg, typeof(XSInteger));

            return ResultSequenceFactory.Create_new(new
                                     XSInteger(Int_value().Subtract(val.Int_value())));
        }

        /// <summary>
        /// Mathematical multiplication operator between this XSInteger and the
        /// supplied ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a multiplication with</param>
        /// <returns>
        /// A XSInteger consisting of the result of the mathematical
        ///         multiplication.
        /// </returns>
        public override ResultSequence Times(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSInteger val = (XSInteger) Get_single_type(carg, typeof(XSInteger));

            return ResultSequenceFactory.Create_new(new
                                     XSInteger(Int_value().Multiply(val.Int_value())));
        }

        /// <summary>
        /// Mathematical modulus operator between this XSInteger and the supplied
        /// ResultSequence.
        /// </summary>
        /// <param name="arg">The ResultSequence to perform a modulus with</param>
        /// <returns>A XSInteger consisting of the result of the mathematical modulus.</returns>
        public override ResultSequence Mod(ResultSequence arg)
        {
            ResultSequence carg = ConvertResultSequence(arg);

            XSInteger val = (XSInteger) Get_single_type(carg, typeof(XSInteger));
            BigInteger result = Int_value().Remainder(val.Int_value());

            return ResultSequenceFactory.Create_new(new XSInteger(result));
        }

        /// <summary>Negates the integer stored</summary>
        /// <returns>New XSInteger representing the negation of the integer stored</returns>
        public override ResultSequence Unary_minus()
        {
            return ResultSequenceFactory
                    .Create_new(new XSInteger(Int_value().Multiply(new BigInteger(-1))));
        }

        /// <summary>Absolutes the integer stored</summary>
        /// <returns>New XSInteger representing the absolute of the integer stored</returns>
        public override NumericType Abs()
        {
            return new XSInteger(Int_value().Abs());
        }

        /*
        * (non-Javadoc)
        * @see org.eclipse.wst.xml.xpath2.processor.internal.types.XSDecimal#gt(org.eclipse.wst.xml.xpath2.processor.internal.types.AnyType)
        */
        public override bool Gt(AnyType arg, DynamicContext context)
        {
            if (!(arg is NumericType)) {
                throw DynamicError.InvalidType();
            }

            AnyType carg = ConvertArg(arg);
            XSInteger val = (XSInteger) Get_single_type(carg, typeof(XSInteger));

            int compareResult = Int_value().CompareTo(val.Int_value());

            return compareResult > 0;
        }

        protected internal override AnyType ConvertArg(AnyType arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new(arg);
            rs = Constructor(rs);
            AnyType carg = rs.First();
            return carg;
        }

        /*
        * (non-Javadoc)
        * @see org.eclipse.wst.xml.xpath2.processor.internal.types.XSDecimal#lt(org.eclipse.wst.xml.xpath2.processor.internal.types.AnyType)
        */
        public override bool Lt(AnyType arg, DynamicContext context)
        {
            if (!(arg is NumericType)) {
                throw DynamicError.InvalidType();
            }

            AnyType carg = ConvertArg(arg);
            XSInteger val = (XSInteger) Get_single_type(carg, typeof(XSInteger));

            int compareResult = Int_value().CompareTo(val.Int_value());

            return compareResult < 0;
        }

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
    }
}
