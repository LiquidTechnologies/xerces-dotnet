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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnTrace.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// The input $value is returned, unchanged, as the result of the function. In
    /// addition, the inputs $value, converted to an xs:string, and $label may be
    /// directed to a trace data set. The location and format of the trace data set
    /// are implementation dependent. The ordering of output from invocations of the
    /// fn:trace() function is implementation dependent.
    /// </summary>
    public class FnTrace : Function
    {
        /// <summary>Constructor for FnTrace.</summary>
        public FnTrace() : base(new QName("trace"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Trace(args);
        }

        /// <summary>Trace operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:trace operation.</returns>
        public static ResultSequence Trace(ICollection args)
        {

            // sanity check args
            if (args.Count != 2)
                DynamicError.Throw_type_error();

            Iterator argsi = args.ToIterator();

            ResultSequence arg1 = (ResultSequence) argsi.Next();
            ResultSequence arg2 = (ResultSequence) argsi.Next();

            if (arg2.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = arg2.First();
            if (!(at is XSString))
                DynamicError.Throw_type_error();

            XSString label = (XSString) at;

            int index = 1;

            for (Iterator i = arg1.Iterator(); i.HasNext(); index++) {
                at = (AnyType) i.Next();

                Console.Out.WriteLine(label.Value() + " [" + index + "] "
                        + at.String_type() + ":" + at.String_value());

            }

            return arg1;
        }
    }
}
