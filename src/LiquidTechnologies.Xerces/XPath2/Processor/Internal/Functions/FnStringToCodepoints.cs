/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 280554 - improvements to the function implementation
 *     David Carver - bug 282096 - improvements for surrogate handling  
 *     Jesper Steen Moeller - bug 282096 - clean up string storage and fix surrogate handling
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnStringToCodepoints.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the sequence of code points that constitute an xs:string. If $arg is
    /// a zero-length string or the empty sequence, the empty sequence is returned.
    /// </summary>
    public class FnStringToCodepoints : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnStringToCodepoints.</summary>
        public FnStringToCodepoints() : base(new QName("string-to-codepoints"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return String_to_codepoints(args);
        }

        /// <summary>Base-Uri operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:base-uri operation.</returns>
        public static ResultSequence String_to_codepoints(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();
            if (arg1.Empty())
               return rs;

            XSString xstr = (XSString) arg1.First();

            CodePointIterator cpi = new StringCodePointIterator(xstr.Value());

            for (int codePoint = cpi.Current(); codePoint != CodePointIteratorConstants.DONE; codePoint = cpi.Next()) {
                rs.Add(new XSInteger(new BigInteger(codePoint)));
            }

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
