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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnLast.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns an xs:integer indicating the number of items in the sequence of items
    /// currently being processed. If the context item is undefined, an error is
    /// raised [err:FONC0001].
    /// </summary>
    public class FnLast : Function
    {
        /// <summary>Constructor for FnLast.</summary>
        public FnLast() : base(new QName("last"), 0)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Last(args, Dynamic_context());
        }

        /// <summary>Last operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:last operation.</returns>
        public static ResultSequence Last(ICollection args, DynamicContext dc)
        {
            JavaAssert.Assert(args.Count == 0);

            if (dc.Focus() == null || dc.Context_item() == null) {
                throw DynamicError.ContextUndefined();
            }

            int last = dc.Last();

            JavaAssert.Assert(last != 0);

            return ResultSequenceFactory.Create_new(new XSInteger(new BigInteger(last)));
        }
    }
}
