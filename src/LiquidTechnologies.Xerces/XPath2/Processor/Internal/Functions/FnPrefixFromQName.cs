/*******************************************************************************
 * Copyright (c) 2009, 2010 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - initial API and implementation
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnPrefixFromQName.java, xercesj/xpath20 commit be006f92).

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
    /// Returns an xs:NCName representing the prefix for $arg. If $arg is the empty
    /// sequence, or $arg has no prefix, an empty sequence is returned.
    /// </summary>
    public class FnPrefixFromQName : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnPrefixFromQName</summary>
        public FnPrefixFromQName() : base(new QName("prefix-from-QName"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Prefix(args, _fl.Dynamic_context());
        }

        /// <summary>Prefix-from-QName operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:prefix-from-QName operation.</returns>
        public static ResultSequence Prefix(ICollection args, DynamicContext dc)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get arg
            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

            if (arg1.Empty())
              return rs;

            QName qname = (QName) arg1.First();

            string prefix = qname.Prefix();


            if (prefix != null) {
                if (dc.Prefix_exists(prefix)) {
                      rs.Add(new XSNCName(prefix));
                } else {
                    throw DynamicError.InvalidPrefix();
                }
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
                SeqType arg = new SeqType(new QName(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
