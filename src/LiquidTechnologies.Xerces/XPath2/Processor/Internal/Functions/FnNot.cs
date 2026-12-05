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
 *     Jesper Steen Moller  - bug 262765 - propagate possible errors from xs:boolean
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNot.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// $arg is first reduced to an effective boolean value by applying the
    /// fn:boolean() function. Returns true if the effective boolean value is false,
    /// and false if the effective boolean value is true.
    /// </summary>
    public class FnNot : Function
    {
        /// <summary>Constructor for FnNot.</summary>
        public FnNot() : base(new QName("not"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <returns>Result of evaluation.</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Evaluate(ICollection args)
        {
            // 1 argument only!
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            ResultSequence argument = (ResultSequence) args.ToIterator().Next();

            return Fn_not(argument);
        }

        /// <summary>Not operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <returns>Result of fn:note operation.</returns>
        /// <exception cref="DynamicError"></exception>
        public static ResultSequence Fn_not(ResultSequence arg)
        {
            XSBoolean ret = FnBoolean.Fn_boolean(arg);

            bool answer = false;

            if (ret.Value() == false)
                answer = true;

            return ResultSequenceFactory.Create_new(new XSBoolean(answer));
        }
    }
}
