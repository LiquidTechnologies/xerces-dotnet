/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274471 - improvements to normalize-space function (support for arity 0)
 *     David Carver (STAR) - bug 262765 - correct implementation to correctly get context node 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moller  - bug 281938 - handle context and empty sequences correctly
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNormalizeSpace.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Function to normalize whitespace.
    ///
    ///
    ///
    /// Usage: fn:normalize-space($arg as xs:string?) as xs:string
    ///
    ///
    ///
    /// This class returns the value of $arg with whitespace normalized by stripping
    /// leading and trailing whitespace and replacing sequences of one or more than
    /// one whitespace character with a single space, #x20.
    ///
    ///
    ///
    /// The whitespace characters are defined as TAB (#x9), LINE FEED (#xA), CARRIAGE
    /// RETURN (#xD) and SPACE (#x20). If the value of $arg is the empty sequence,
    /// the class returns the zero-length string.
    ///
    /// </summary>
    public class FnNormalizeSpace : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnNormalizeSpace.</summary>
        public FnNormalizeSpace() : base(new QName("normalize-space"), 0, 1)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the space in the arguments being normalized.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Normalize_space(args, Dynamic_context());
        }

        /// <summary>Normalize space in the arguments.</summary>
        /// <param name="args">are used to obtain space from, in order to be normalized.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of normalizing the space in the arguments.</returns>
        public static ResultSequence Normalize_space(ICollection args, DynamicContext d_context)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence arg1 = null;

            if (cargs.JavaIsEmpty()) {
              // support for arity = 0
              arg1 = GetResultSetForArityZero(d_context);
            }
            else {
              arg1 = (ResultSequence) cargs.ToIterator().Next();
            }

            ResultSequence rs = ResultSequenceFactory.Create_new();
            string str = "";
            if (! arg1.Empty()) {
                str = ((XSString) arg1.First()).Value();
            }
            rs.Add(new XSString(Normalize(str)));
            return rs;
        }

        // XXX fix this
        /// <summary>The normalizing process.</summary>
        /// <param name="str">is the string that space will be normalized in.</param>
        /// <returns>The result of the normalizing operation.</returns>
        public static string Normalize(string str)
        {
            StringBuilder sb = new StringBuilder();

            int state = 0; // 0 begin
            // 1 middle
            // 2 end
            // 3 skipping

            for (int i = 0; i < str.Length; i++) {
                char x = str[i];

                bool white = Is_whitespace(x);

                switch (state) {
                // doing the beginning
                case 0:
                    if (white)
                        continue;
                    else {
                        sb.Append(x);
                        state = 1;
                    }
                    break;

                // doing the middle
                case 1:
                    if (white) {
                        state = 3;
                        sb.Append(' ');
                    } else
                        sb.Append(x);
                    break;

                case 3:
                    if (!white) {
                        state = 1;
                        sb.Append(x);
                    }
                    break;

                default:
                    JavaAssert.Assert(false);
                    break; // PORT: Java falls out of the switch
                }
            }

            // now basically we can only have a whitespace at the end...
            string result = sb.ToString();
            int len = result.Length;

            if (len == 0)
                return result;
            if (result[len - 1] == ' ')
                return result.Substring(0, len - 1);

            return result;
        }

        /// <summary>Determine whether a character is whitespace or not.</summary>
        /// <param name="x">is the character this operation will take place on.</param>
        /// <returns>Whether or not the character is whitespace.</returns>
        public static bool Is_whitespace(char x)
        {
            switch (x) {
            case ' ':
            case '\r':
            case '\t':
            case '\n':
                return true;
            default:
                return false;
            }
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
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
