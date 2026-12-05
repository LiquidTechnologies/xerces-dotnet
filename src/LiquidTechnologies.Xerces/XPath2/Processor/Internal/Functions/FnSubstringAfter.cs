/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver - bug 282096 - improvements for surrogate handling  
 *     Jesper Steen Moeller - bug 282096 - clean up string storage
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnSubstringAfter.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the substring of the value of $arg1 that follows in the value of
    /// $arg1 the first occurrence of a sequence of collation units that provides a
    /// minimal match to the collation units of $arg2 according to the collation that
    /// is used.
    /// </summary>
    public class FnSubstringAfter : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnSubstringAfter.</summary>
        public FnSubstringAfter() : base(new QName("substring-after"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Substring_after(args);
        }

        /// <summary>Substring-After operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:substring-after operation.</returns>
        public static ResultSequence Substring_after(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            string str1 = "";
            string str2 = "";
            if (!arg1.Empty()) {
                str1 = ((XSString) arg1.First()).Value();
            }

            ResultSequence arg2 = (ResultSequence) argiter.Next();
            if (!arg2.Empty()) {
                str2 = ((XSString) arg2.First()).Value();
            }

            int str1len = str1.Length;
            int str2len = str2.Length;

            if (str2len == 0) {
                rs.Add(new XSString(str1));
                return rs;
            }

            int index = str1.IndexOf(str2, StringComparison.Ordinal);
            if (index == -1) {
                rs.Add(new XSString(""));
                return rs;
            }

            string result = "";

            if ((index + str2len) < str1len) {
                index += str2len;
                result = str1.Substring(index, str1len - index);
            }

            rs.Add(new XSString(result));

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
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
