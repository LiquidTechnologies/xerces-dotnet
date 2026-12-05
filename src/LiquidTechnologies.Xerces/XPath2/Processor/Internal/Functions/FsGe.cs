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
 *     Jesper Steen Mooller - bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FsGe.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Class for the Greater than or equal to function.</summary>
    public class FsGe : Function
    {
        /// <summary>Constructor for FsGe.</summary>
        public FsGe() : base(new QName("ge"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            return Fs_ge_value(args, Dynamic_context());
        }

        /// <summary>Greater than or equal to operation on the values of the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="dc"></param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_ge_value(ICollection args, DynamicContext dc)
        {
            ResultSequence greater = FsGt.Fs_gt_value(args, dc);

            if (((XSBoolean) greater.First()).Value())
                return greater;

            ResultSequence equal = FsEq.Fs_eq_value(args, dc);

            if (((XSBoolean) equal.First()).Value())
                return equal;

            return ResultSequenceFactory.Create_new(new XSBoolean(false));
        }

        /// <summary>General greater than or equal to operation.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="dc">The dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_ge_general(ICollection args, DynamicContext dc)
        {
            return FsEq.Do_cmp_general_op(args, typeof(FsGe), "fs_ge_value", dc);
        }
    }
}
