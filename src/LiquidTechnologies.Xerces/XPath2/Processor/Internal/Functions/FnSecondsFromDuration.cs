/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 273760 - wrong namespace for functions and data types
 *     David Carver - bug 277774 - XSDecimal returning wrong values.
 *     David Carver - bug 282223 - implementation of xs:duration
 *     David Carver (STAR) - bug 262765 - fixed xs:duration expected argument. 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnSecondsFromDuration.java, xercesj/xpath20 commit be006f92).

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
    /// Returns an xs:decimal representing the seconds component in the canonical
    /// lexical representation of the value of $arg. The result may be negative. If
    /// $arg is the empty sequence, returns the empty sequence.
    /// </summary>
    public class FnSecondsFromDuration : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnSecondsFromDuration.</summary>
        public FnSecondsFromDuration() : base(new QName("seconds-from-duration"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Seconds_from_duration(args);
        }

        /// <summary>Seconds-from-Duration operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:seconds-from-duration operation.</returns>
        public static ResultSequence Seconds_from_duration(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg1.Empty()) {
                return rs;
            }

            XSDuration dtd = (XSDuration) arg1.First();

            double res = dtd.Seconds();

            if (dtd.Negative())
                res *= -1;

            rs.Add(new XSDecimal(new BigDecimal(res)));

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSDuration(),
                        SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
