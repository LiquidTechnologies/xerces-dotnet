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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnLowerCase.java, xercesj/xpath20 commit be006f92).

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
    ///
    /// Conversion to lower-case function.
    ///
    ///
    ///
    /// Usage: fn:lower-case($arg as xs:string?) as xs:string
    ///
    ///
    ///
    /// This class returns the value of $arg after translating every character to its
    /// lower-case correspondent. Every character that does not have an lower-case
    /// correspondent is included in the returned value in its original form.
    ///
    ///
    ///
    /// If the value of $arg is the empty sequence, the zero-length string is
    /// returned.
    ///
    /// </summary>
    public class FnLowerCase : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnLowerCase.</summary>
        public FnLowerCase() : base(new QName("lower-case"), 1)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the arguments being converted to lower case.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Lower_case(args);
        }

        /// <summary>Convert arguments to lower case.</summary>
        /// <param name="args">are converted to lower case.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of converting the arguments to lower case.</returns>
        public static ResultSequence Lower_case(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg1.Empty()) {
                rs.Add(new XSString(""));
                return rs;
            }

            string str = ((XSString) arg1.First()).Value();

            rs.Add(new XSString(str.ToJavaLowerCase()));

            return rs;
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
