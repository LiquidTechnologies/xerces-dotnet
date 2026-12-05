/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper S Moller - bug 286452 - always return the stable date/time from dynamic context
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnCurrentDateTime.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the xs:dateTime (with timezone) from the dynamic context. (See
    /// Section C.2 Dynamic Context ComponentsXP.) This is a xs:dateTime that is
    /// current at some time during the evaluation of a query or transformation in
    /// which fn:current-dateTime() is executed. This function is stable. The precise
    /// instant during the query or transformation represented by the value of
    /// fn:current-dateTime() is implementation dependent.
    /// </summary>
    public class FnCurrentDateTime : Function
    {
        /// <summary>Constructor for FnCurrentDateTime.</summary>
        public FnCurrentDateTime() : base(new QName("current-dateTime"), 0)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Current_dateTime(args, Dynamic_context());
        }

        /// <summary>Current-Date-Time operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:current-dateTime operation.</returns>
        public static ResultSequence Current_dateTime(ICollection args, DynamicContext dc)
        {
            JavaAssert.Assert(args.Count == 0);

            AnyType res = new XSDateTime(dc.Current_date_time(), dc.Tz());

            return ResultSequenceFactory.Create_new(res);
        }
    }
}
