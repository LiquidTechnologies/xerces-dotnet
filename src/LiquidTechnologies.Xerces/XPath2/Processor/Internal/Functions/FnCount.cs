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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnCount.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the number of items in the value of $arg. Returns 0 if $arg is the
    /// empty sequence.
    /// </summary>
    public class FnCount : Function
    {
        /// <summary>Constructor for FnCount.</summary>
        public FnCount() : base(new QName("count"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Count(args);
        }

        /// <summary>Count operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:count operation.</returns>
        public static ResultSequence Count(ICollection args)
        {

            JavaAssert.Assert(args.Count == 1);

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg = (ResultSequence) citer.Next();

            return ResultSequenceFactory.Create_new(new XSInteger(new BigInteger(arg.Size())));
        }
    }
}
