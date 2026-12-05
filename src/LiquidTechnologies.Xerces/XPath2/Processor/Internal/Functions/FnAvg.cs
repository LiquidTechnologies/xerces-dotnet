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
 *     David Carver - bug 262765 - fix issue with casting items to XSDouble cast
 *                                 needed to cast to Numeric so that evaluations
 *                                 and formatting occur correctly.
 *                               - fix fn:avg casting issues and divide by zero issues.
 *     Jesper Moller - bug 281028 - fix promotion rules for fn:avg
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnAvg.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the average of the values in the input sequence $arg, that is, the
    /// sum of the values divided by the number of values.
    /// </summary>
    public class FnAvg : Function
    {
        /// <summary>Constructor for FnAvg.</summary>
        public FnAvg() : base(new QName("avg"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Avg(args);
        }

        /// <summary>Average value operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:avg operation.</returns>
        public static ResultSequence Avg(ICollection args)
        {

            ResultSequence arg = (ResultSequence)args.ToIterator().Next();

            if (arg.Empty())
                return ResultSequenceFactory.Create_new();

            int elems = 0;

            MathPlus total = null;

            TypePromoter tp = new ScalarTypePromoter();
            tp.ConsiderSequence(arg);

            for (Iterator i = arg.Iterator(); i.HasNext();) {
                ++elems;
                AnyAtomicType conv = tp.Promote((AnyType) i.Next());

                if (conv is XSDouble && ((XSDouble)conv).Nan() || conv is XSFloat && ((XSFloat)conv).Nan()) {
                    return ResultSequenceFactory.Create_new(tp.Promote(new XSFloat(float.NaN)));
                }
                if (total == null) {
                    total = (MathPlus)conv;
                } else {
                    total = (MathPlus)total.Plus(ResultSequenceFactory.Create_new(conv)).First();
                }
            }

            if (!(total is MathDiv))
                DynamicError.Throw_type_error();

            return ((MathDiv)total).Div(ResultSequenceFactory.Create_new(new XSInteger(new BigInteger(elems))));
        }
    }
}
