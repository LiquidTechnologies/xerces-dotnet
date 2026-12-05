/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - improvements to the function implementation
 *     David Carver - bug 282096 - improvements for surrogate handling 
 *     Jesper Steen Moeller - bug 282096 - clean up string storage
 *     Jesper Steen Moeller - bug 280553 - further checks of legal Unicode codepoints.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnCodepointsToString.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Creates an xs:string from a sequence of code points. Returns the zero-length
    /// string if $arg is the empty sequence. If any of the code points in $arg is
    /// not a legal XML character, an error is raised [err:FOCH0001].
    /// </summary>
    public class FnCodepointsToString : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>The maximum value of a Unicode code point.</summary>
        public const int MIN_LEGAL_CODEPOINT = 0x1;

        /// <summary>The maximum value of a Unicode code point.</summary>
        public const int MAX_LEGAL_CODEPOINT = 0x10ffff;

        /// <summary>Constructor for FnCodepointsToString.</summary>
        public FnCodepointsToString() : base(new QName("codepoints-to-string"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Codepoints_to_string(args);
        }

        /// <summary>Codepoints to string operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:codepoints-to-string operation.</returns>
        public static ResultSequence Codepoints_to_string(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();
            if (arg1.Empty()) {
                rs.Add(new XSString(""));
                return rs;
            }

            int[] codePointArray = new int[arg1.Size()];
            int codePointIndex = 0;
            for (Iterator i = arg1.Iterator(); i.HasNext();) {
                XSInteger code = (XSInteger) i.Next();

                int codepoint = code.Int_value().IntValue();
                if (codepoint < MIN_LEGAL_CODEPOINT || codepoint > MAX_LEGAL_CODEPOINT) {
                    throw DynamicError.Unsupported_codepoint("U+" + JavaInteger.ToString(codepoint, 16).ToUpperInvariant());
                }

                codePointArray[codePointIndex] = codepoint;
                codePointIndex++;
            }

            try {
                string str = UTF16.NewString(codePointArray, 0, codePointArray.Length);
                rs.Add(new XSString(str));
            } catch (ArgumentException iae) {
                // This should be duoble checked above, but rather safe than sorry
                throw DynamicError.Unsupported_codepoint(iae.Message);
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
                _expected_args.Add(new SeqType(new XSInteger(), SeqType.OCC_STAR));
            }

            return _expected_args;
        }
    }
}
