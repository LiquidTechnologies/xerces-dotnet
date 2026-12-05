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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnStringJoin.java, xercesj/xpath20 commit be006f92).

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
    /// Function to join strings together.
    ///
    ///
    ///
    /// Usage: fn:string-join($arg1 as xs:string*, $arg2 as xs:string) as xs:string
    ///
    ///
    ///
    /// This class returns a xs:string created by concatenating the members of the
    /// $arg1 sequence using $arg2 as a separator. If the value of $arg2 is the
    /// zero-length string, then the members of $arg1 are concatenated without a
    /// separator.
    ///
    ///
    ///
    /// If the value of $arg1 is the empty sequence, the zero-length string is
    /// returned.
    ///
    /// </summary>
    public class FnStringJoin : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnStringJoin</summary>
        public FnStringJoin() : base(new QName("string-join"), 2)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the joining of the arguments.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return String_join(args);
        }

        /// <summary>Join the arguments.</summary>
        /// <param name="args">are joined.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of the arguments being joined together.</returns>
        public static ResultSequence String_join(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            Iterator argi = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argi.Next();
            ResultSequence arg2 = (ResultSequence) argi.Next();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            string result = "";
            string separator = ((XSString) arg2.First()).Value();

            StringBuilder buf = new StringBuilder();
            for (Iterator i = arg1.Iterator(); i.HasNext();) {
                XSString item = (XSString) i.Next();
                buf.Append(item.Value());

                if (i.HasNext())
                    buf.Append(separator);
            }

            result = buf.ToString();
            rs.Add(new XSString(result));

            return rs;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_STAR));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
