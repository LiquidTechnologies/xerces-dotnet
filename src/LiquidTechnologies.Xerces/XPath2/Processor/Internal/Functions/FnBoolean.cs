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
 *     Jesper Steen Moller  - bug 262765 - use correct 'effective boolean value'
 *     David Carver (STAR) - bug 262765 - fix checking of data types.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnBoolean.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Computes the effective boolean value of the sequence $arg. If $arg is the
    /// empty sequence, returns false. If $arg contains a single atomic value, then
    /// the function returns false if $arg is: - The singleton xs:boolean value
    /// false. - The singleton value "" (zero-length string) of type xs:string or
    /// xdt:untypedAtomic. - A singleton numeric value that is numerically equal to
    /// zero. - The singleton xs:float or xs:double value NaN. In all other cases,
    /// returns true.
    /// </summary>
    public class FnBoolean : Function
    {
        /// <summary>Constructor for FnBoolean.</summary>
        public FnBoolean() : base(new QName("boolean"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            // 1 argument only!
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            ResultSequence argument = (ResultSequence) args.ToIterator().Next();

            return ResultSequenceFactory.Create_new(Fn_boolean(argument));
        }

        private static readonly XSBoolean TRUE = new XSBoolean(true);

        private static readonly XSBoolean FALSE = new XSBoolean(false);

        /// <summary>Boolean operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <returns>Result of fn:boolean operation.</returns>
        /// <exception cref="DynamicError"></exception>
        public static XSBoolean Fn_boolean(ResultSequence arg)
        {
            if (arg.Empty())
                return FALSE;

            AnyType at = arg.First();

            if (at is CalendarType) {
                throw DynamicError.Throw_type_error();
            }


            if (at is NodeType)
                return TRUE;

            if (arg.Size() > 1)
                throw DynamicError.Throw_type_error();

            // XXX ??
            if (!(at is AnyAtomicType))
                return TRUE;

            // ok we got 1 single atomic type element

            if (at is XSBoolean) {
                if (!((XSBoolean) at).Value())
                    return FALSE;
            }

            if ((at is XSString) || (at is XSUntypedAtomic)) {
                if (at.String_value().Equals("", StringComparison.Ordinal))
                    return FALSE;
            }

            if (at is NumericType) {
                if (((NumericType) at).Zero())
                    return FALSE;
            }

            if ((at is XSFloat) && (((XSFloat) at).Nan()))
                return FALSE;

            if ((at is XSDouble) && (((XSDouble) at).Nan()))
                return FALSE;


            return TRUE;
        }
    }
}
