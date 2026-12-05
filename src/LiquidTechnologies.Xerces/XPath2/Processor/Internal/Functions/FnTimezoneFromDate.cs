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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnTimezoneFromDate.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the timezone component of $arg if any. If $arg has a timezone
    /// component, then the result is an xdt:dayTimeDuration that indicates deviation
    /// from UTC; its value may range from +14:00 to -14:00 hours, both inclusive.
    /// Otherwise, the result is the empty sequence. If $arg is the empty sequence,
    /// returns the empty sequence.
    /// </summary>
    public class FnTimezoneFromDate : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnTimezoneFromDate.</summary>
        public FnTimezoneFromDate() : base(new QName("timezone-from-date"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Timezone_from_date(args);
        }

        /// <summary>Timezone-from-Date operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:timezone-from-date operation.</returns>
        public static ResultSequence Timezone_from_date(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg1.Empty()) {
                return rs;
            }

            XSDate dt = (XSDate) arg1.First();

            if (dt.Timezoned()) {
                rs.Add(dt.Tz());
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
                _expected_args.Add(new SeqType(new XSDate(), SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
