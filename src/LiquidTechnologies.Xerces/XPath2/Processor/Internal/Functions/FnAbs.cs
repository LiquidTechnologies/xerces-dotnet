/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnAbs.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the absolute value of $arg. If $arg is negative returns -$arg
    /// otherwise returns $arg. If type of $arg is one of the four numeric types
    /// xs:float, xs:double, xs:decimal or xs:integer the type of the return is the
    /// same as the type of $arg. If the type of $arg is a type derived from one of
    /// the numeric types, the type of the return is the base numeric type. For
    /// xs:float and xs:double arguments, if the argument is positive zero (+0) or
    /// negative zero (-0), then positive zero (+0) is returned. If the argument is
    /// positive or negative infinity, positive infinity is returned.
    /// </summary>
    public class FnAbs : Function
    {
        /// <summary>Constructor for FnAbs.</summary>
        public FnAbs() : base(new QName("abs"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            // 1 argument only!
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            ResultSequence argument = (ResultSequence) args.ToIterator().Next();

            return Fn_abs(argument);
        }

        /// <summary>Absolute value operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:abs operation.</returns>
        public static ResultSequence Fn_abs(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            // sanity chex
            NumericType nt = Get_single_numeric_arg(arg);

            // empty arg
            if (nt == null)
                return rs;

            if (nt is XSDouble) {
                XSDouble dat = (XSDouble) nt;
                if (dat.Zero() || dat.NegativeZero()) {
                    rs.Add(new XSDouble("0"));
                    return rs;
                }
                if (dat.Infinite()) {
                    rs.Add(new XSDouble(double.PositiveInfinity));
                    return rs;
                }
            }

            if (nt is XSFloat) {
                XSFloat dat = (XSFloat) nt;
                if (dat.Zero() || dat.NegativeZero()) {
                    rs.Add(new XSFloat((new float?(0)).Value));
                    return rs;
                }
                if (dat.Infinite()) {
                    rs.Add(new XSFloat(float.PositiveInfinity));
                    return rs;
                }
            }


            rs.Add(nt.Abs());
            return rs;
        }

        /// <summary>Obtain numeric value from expression.</summary>
        /// <param name="arg">input expression.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Resulting numeric type from the operation.</returns>
        public static NumericType Get_single_numeric_arg(ResultSequence arg)
        {
            int size = arg.Size();
            if (size > 1)
                DynamicError.Throw_type_error();

            if (size == 0)
                return null;

            AnyType at = arg.First();

            NumericType numericTypeResult = null;

            if (at is NumericType) {
                numericTypeResult = (NumericType) at;
            }
            else {
                AnyType atomizedArg = FnData.Atomize(at);
                if (!(atomizedArg is NumericType)) {
                    throw DynamicError.InvalidType();
                }
                else {
                    numericTypeResult = (NumericType) atomizedArg;
                }
            }

            return numericTypeResult;
        }
    }
}
