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
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnRemove.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns a new sequence constructed from the value of $target with the item at
    /// the position specified by the value of $position removed. If $position is
    /// less than 1 or greater than the number of items in $target, $target is
    /// returned. Otherwise, the value returned by the function consists of all items
    /// of $target whose index is less than $position, followed by all items of
    /// $target whose index is greater than $position. If $target is the empty
    /// sequence, the empty sequence is returned.
    /// </summary>
    public class FnRemove : Function
    {
        /// <summary>Constructor for FnRemove.</summary>
        public FnRemove() : base(new QName("remove"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Remove(args);
        }

        /// <summary>Remove operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:remove operation.</returns>
        public static ResultSequence Remove(ICollection args)
        {

            JavaAssert.Assert(args.Count == 2);

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence target = (ResultSequence) citer.Next();
            ResultSequence arg2 = (ResultSequence) citer.Next();

            // sanity chex
            if (arg2.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = arg2.First();
            if (!(at is XSInteger))
                DynamicError.Throw_type_error();

            int position = ((XSInteger) at).Int_value().IntValue();

            if (position < 1)
                return target;

            if (position > target.Size())
                return target;

            if (target.Empty())
                return rs;

            int curpos = 1;

            for (Iterator i = target.Iterator(); i.HasNext();) {
                at = (AnyType) i.Next();

                if (curpos != position)
                    rs.Add(at);

                curpos++;
            }

            return rs;
        }
    }
}
