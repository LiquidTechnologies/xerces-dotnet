/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274471 - improvements to fn:string function (support for arity 0) 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moller  - bug 281938 - handle context and empty sequences correctly
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnString.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the value of $arg represented as a xs:string. If no argument is
    /// supplied, this function returns the string value of the context item (.).
    /// </summary>
    public class FnString : Function
    {
        /// <summary>Constructor for FnString.</summary>
        public FnString() : base(new QName("string"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return String(args, Dynamic_context());
        }

        /// <summary>String operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:string operation.</returns>
        public static ResultSequence String(ICollection args, DynamicContext d_context)
        {

            JavaAssert.Assert((args.Count == 0 || args.Count == 1));

            ResultSequence arg1 = null;

            if (args.JavaIsEmpty()) {
                // support for arity = 0
                return GetResultSetForArityZero(d_context);
            }
            else {
                arg1 = (ResultSequence) args.ToIterator().Next();
            }

            // sanity check args
            if (arg1.Size() > 1)
                throw new DynamicError(TypeError.Invalid_type(null));

            ResultSequence rs = ResultSequenceFactory.Create_new();
            if (arg1.Empty()) {
                rs.Add(new XSString(""));
            } else {
                AnyType at = arg1.First();
                rs.Add(new XSString(at.String_value()));
            }

            return rs;
        }
    }
}
