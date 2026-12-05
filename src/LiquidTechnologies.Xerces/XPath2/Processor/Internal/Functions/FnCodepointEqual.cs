/*******************************************************************************
 * Copyright (c) 2009, 2010 Jesper Steen Moller, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moller - initial API and implementation
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnCodepointEqual.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// String comparison function.
    ///
    ///
    ///
    /// Usage: fn:codepoint-equal($comparand1 as xs:string?,
    ///                           $comparand2 as xs:string?) as xs:boolean?
    ///
    ///
    ///
    /// Returns true or false depending on whether the value of $comparand1 is equal
    /// to the value of $comparand2, according to the Unicode code point collation
    /// (http://www.w3.org/2005/xpath-functions/collation/codepoint).
    ///
    ///
    ///
    /// If either argument is the empty sequence, the result is the empty sequence.
    ///
    /// </summary>
    public class FnCodepointEqual : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor of FnCodepointEqual.</summary>
        public FnCodepointEqual() : base(new QName("codepoint-equal"), 2)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">is evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the comparison of the arguments.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Codepoint_equals(args, Dynamic_context());
        }

        /// <summary>Compare the arguments as codepoints</summary>
        /// <param name="args">are compared.</param>
        /// <param name="dynamicContext">The current dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of the comparison of the arguments.</returns>
        public static ResultSequence Codepoint_equals(ICollection args, DynamicContext dynamicContext)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            XSString xstr1 = arg1.Empty() ? null : (XSString) arg1.First();

            ResultSequence arg2 = (ResultSequence) argiter.Next();
            XSString xstr2 = arg2.Empty() ? null : (XSString) arg2.First();

            // This delegates to FnCompare
            BigInteger? result = FnCompare.Compare_string(DynamicContextConstants.CODEPOINT_COLLATION, xstr1, xstr2, dynamicContext);
            if (result != null) rs.Add(new XSBoolean(BigInteger.Zero.Equals(result)));

            return rs;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new XSString(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
