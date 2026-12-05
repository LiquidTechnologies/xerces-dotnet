/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnReverse.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Sequence reverse function.
    ///
    ///
    ///
    /// Usage: fn:reverse($arg as item()*) as item()*
    ///
    ///
    ///
    /// This class reverses the order of items in a sequence. If $arg is the empty
    /// sequence, the empty sequence is returned.
    ///
    /// </summary>
    public class FnReverse : Function
    {
        /// <summary>Constructor for FnReverse.</summary>
        public FnReverse() : base(new QName("reverse"), 1)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the reversal of the arguments.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Reverse(args);
        }

        /// <summary>Reverse the arguments.</summary>
        /// <param name="args">are reversed.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of the reversal of the arguments.</returns>
        public static ResultSequence Reverse(ICollection args)
        {

            JavaAssert.Assert(args.Count == 1);

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg = (ResultSequence) citer.Next();

            if (arg.Empty())
                return rs;

            // XXX lame
            ListIterator i = arg.Iterator();

            while (i.HasNext())
                i.Next();

            while (i.HasPrevious())
                rs.Add((AnyType) i.Previous());

            return rs;
        }
    }
}
