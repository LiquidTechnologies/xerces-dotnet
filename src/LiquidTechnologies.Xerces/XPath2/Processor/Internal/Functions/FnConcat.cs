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
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnConcat.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Sequence concatenation function.
    ///
    ///
    ///
    /// Usage: fn:concat($arg1 as xdt:anyAtomicType?, $arg2 as xdt:anyAtomicType?,
    /// ... ) as xs:string
    ///
    ///
    ///
    /// This class accepts two or more xdt:anyAtomicType arguments and converts them
    /// to xs:string. It then returns the xs:string that is the concatenation of the
    /// values of its arguments after conversion. If any of the arguments is the
    /// empty sequence, the argument is treated as the zero-length string.
    ///
    ///
    ///
    /// The concat() function is specified to allow an arbitrary number of arguments
    /// that are concatenated together.
    ///
    /// </summary>
    public class FnConcat : Function
    {
        /// <summary>Constructor for FnConcat.</summary>
        public FnConcat() : base(new QName("concat"), 2, int.MaxValue)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">is evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the concatenation of the arguments.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Concat(args);
        }

        /// <summary>Concatenate the arguments.</summary>
        /// <param name="args">are concatenated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of the concatenation of the arguments.</returns>
        public static ResultSequence Concat(ICollection args)
        {

            // sanity check
            if (args.Count < 2)
                DynamicError.Throw_type_error();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            string result = "";

            // go through args
            StringBuilder buf = new StringBuilder();
            for (Iterator argi = args.ToIterator(); argi.HasNext();) {
                ResultSequence arg = (ResultSequence) argi.Next();

                int size = arg.Size();

                // sanity check
                if (size > 1)
                    DynamicError.Throw_type_error();

                if (size == 0) {
                    continue;
                }

                AnyType at = arg.First();

                buf.Append(at.String_value());

            }
            result = buf.ToString();

            rs.Add(new XSString(result));

            return rs;
        }
    }
}
