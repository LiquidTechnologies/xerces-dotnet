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
 *     Jesper Moller - bug 281028 - fix promotion rules for fn:sum
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnSum.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns a value obtained by adding together the values in $arg. If the
    /// single-argument form of the function is used, then the value returned for an
    /// empty sequence is the xs:integer value 0. If the two-argument form is used,
    /// then the value returned for an empty sequence is the value of the $zero
    /// argument.
    /// </summary>
    public class FnSum : Function
    {
        private static XSInteger ZERO = new XSInteger(BigInteger.Zero);

        /// <summary>Constructor for FnSum.</summary>
        public FnSum() : base(new QName("sum"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            Iterator argIterator = args.ToIterator();
            ResultSequence argSequence = (ResultSequence)argIterator.Next();
            AnyAtomicType zero = ZERO;
            if (argIterator.HasNext()) {
                ResultSequence zeroSequence = (ResultSequence)argIterator.Next();
                if (zeroSequence.Size() != 1)
                    throw new DynamicError(TypeError.Invalid_type(null));
                if (! (zeroSequence.First() is AnyAtomicType))
                    throw new DynamicError(TypeError.Invalid_type(zeroSequence.First().String_value()));
                zero = (AnyAtomicType)zeroSequence.First();
            }
            return Sum(argSequence, zero);
        }

        /// <summary>Sum operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:sum operation.</returns>
        public static ResultSequence Sum(ResultSequence arg, AnyAtomicType zero)
        {


            if (arg.Empty())
                return ResultSequenceFactory.Create_new(zero);

            MathPlus total = null;

            ResultSequence atomizedInputSeq = FnData.Atomize(arg);
            if ((AnyAtomicType)atomizedInputSeq.First() is XSDuration) {
                for (Iterator i = atomizedInputSeq.Iterator(); i.HasNext();) {
                    AnyAtomicType conv = (AnyAtomicType) i.Next();
                    if (total == null) {
                        total = (MathPlus)conv;
                    } else {
                        total = (MathPlus)total.Plus(ResultSequenceFactory.Create_new(conv)).First();
                    }
                }
            }
            else {
                TypePromoter tp = new ScalarTypePromoter();
                tp.ConsiderSequence(arg);

                for (Iterator i = arg.Iterator(); i.HasNext();) {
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
            }

            return ResultSequenceFactory.Create_new((AnyType) total);
        }
    }
}
