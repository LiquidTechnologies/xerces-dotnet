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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnRoundHalfToEven.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// The value returned is the nearest (that is, numerically closest) numeric to
    /// $arg that is a multiple of ten to the power of minus $precision. If two such
    /// values are equally near (e.g. if the fractional part in $arg is exactly
    /// .500...), returns the one whose least significant digit is even. If type of
    /// $arg is one of the four numeric types xs:float, xs:double, xs:decimal or
    /// xs:integer the type of the return is the same as the type of $arg. If the
    /// type of $arg is a type derived from one of the numeric types, the type of the
    /// return is the base numeric type.
    /// </summary>
    public class FnRoundHalfToEven : Function
    {
        /// <summary>Constructor for FnRoundHalfToEven.</summary>
        public FnRoundHalfToEven() : base(new QName("round-half-to-even"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            ResultSequence argument = (ResultSequence) args.ToIterator().Next();
            if (args.Count == 2) {
                return Fn_round_half_to_even(args);
            }

            return Fn_round_half_to_even(argument);
        }

        /// <summary>Round-Half-to-Even operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:round-half-to-even operation.</returns>
        public static ResultSequence Fn_round_half_to_even(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            NumericType nt = FnAbs.Get_single_numeric_arg(arg);

            // empty arg
            if (nt == null)
                return rs;

            rs.Add(nt.Round_half_to_even());
            return rs;
        }

        public static ResultSequence Fn_round_half_to_even(ICollection args)
        {

            if (args.Count > 2 || args.Count <= 1) {
                throw new DynamicError(TypeError.Invalid_type(null));
            }

            Iterator argIt = args.ToIterator();
            ResultSequence rsArg1 =  (ResultSequence) argIt.Next();
            ResultSequence rsPrecision = (ResultSequence) argIt.Next();

            NumericType nt = (NumericType) rsArg1.First();
            NumericType ntPrecision = (NumericType) rsPrecision.First();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(nt.Round_half_to_even(JavaInteger.ParseInt(ntPrecision.String_value())));
            return rs;
        }
    }
}
