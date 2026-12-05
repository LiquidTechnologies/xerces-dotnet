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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnStartsWith.java, xercesj/xpath20 commit be006f92).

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
    /// Returns an xs:boolean indicating whether or not the value of $arg1 starts
    /// with a sequence of collation units that provides a minimal match to the
    /// collation units of $arg2 according to the collation that is used.
    /// </summary>
    public class FnStartsWith : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnStartsWith.</summary>
        public FnStartsWith() : base(new QName("starts-with"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Starts_with(args);
        }

        /// <summary>Starts-with operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:starts-with operation.</returns>
        public static ResultSequence Starts_with(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            string str1 = "";
            string str2 = "";
            if (!arg1.Empty())
                str1 = ((XSString) arg1.First()).Value();

            ResultSequence arg2 = (ResultSequence) argiter.Next();
            if (!arg2.Empty())
                str2 = ((XSString) arg2.First()).Value();

            int str1len = str1.Length;
            int str2len = str2.Length;

            if (str1len == 0 && str2len != 0) {
                rs.Add(new XSBoolean(false));
                return rs;
            }
            if (str2len == 0) {
                rs.Add(new XSBoolean(true));
                return rs;
            }

            if (str1.StartsWith(str2, StringComparison.Ordinal))
                rs.Add(new XSBoolean(true));
            else
                rs.Add(new XSBoolean(false));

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
