/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Moller - bug 280555 - Add pluggable collation support
 *     David Carver (STAR) - bug 262765 - fixed promotion issue
 *     Jesper Moller - bug 281028 - fix promotion rules for fn:max
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnMax.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Selects an item from the input sequence $arg whose value is greater than or
    /// equal to the value of every other item in the input sequence. If there are
    /// two or more such items, then the specific item whose value is returned is
    /// implementation dependent.
    /// </summary>
    public class FnMax : Function
    {
        /// <summary>Constructor for FnMax.</summary>
        public FnMax() : base(new QName("max"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Max(args, Dynamic_context());
        }

        /// <summary>Max operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="context">Relevant dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:max operation.</returns>
        public static ResultSequence Max(ICollection args, DynamicContext context)
        {

            ResultSequence arg = Get_arg(args, typeof(CmpGt));
            if (arg.Empty())
                return ResultSequenceFactory.Create_new();

            CmpGt max = null;
            TypePromoter tp = new ComparableTypePromoter();
            tp.ConsiderSequence(arg);

            for (Iterator iter = arg.Iterator(); iter.HasNext();) {
                AnyAtomicType conv = ConvertInputItem(tp, (AnyType) iter.Next());

                if (conv is XSDouble && ((XSDouble)conv).Nan() || conv is XSFloat && ((XSFloat)conv).Nan()) {
                    return ResultSequenceFactory.Create_new(tp.Promote(new XSFloat(float.NaN)));
                }
                if (max == null || ((CmpGt)conv).Gt((AnyType)max, context)) {
                    max = (CmpGt)conv;
                }
            }
            return ResultSequenceFactory.Create_new((AnyType) max);
        }

        /// <summary>Obtain arguments.</summary>
        /// <param name="args">input expressions.</param>
        /// <param name="op">input class.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        public static ResultSequence Get_arg(ICollection args, Type op)
        {
            JavaAssert.Assert(args.Count == 1);

            ResultSequence arg = (ResultSequence) args.ToIterator().Next();

            return arg;
        }
    }
}
