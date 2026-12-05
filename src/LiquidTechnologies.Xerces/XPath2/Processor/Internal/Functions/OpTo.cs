/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274805 - improvements to xs:integer data type 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/OpTo.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Support for To operation.</summary>
    public class OpTo : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for OpTo.</summary>
        public OpTo() : base(new QName("to"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            JavaAssert.Assert(args.Count == 2);

            // Iterator i = args.iterator();

            // return op_to( (ResultSequence) i.next(), (ResultSequence) i.next());
            return Op_to(args);
        }

        /// <summary>Op-To operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        public static ResultSequence Op_to(ICollection args)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            // convert arguments
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            // get arguments
            Iterator iter = cargs.ToIterator();
            ResultSequence r = (ResultSequence) iter.Next();
            int one = ((XSInteger) r.First()).Int_value().IntValue();
            r = (ResultSequence) iter.Next();
            if (r.First() == null) {
                return rs;
            }
            int two = ((XSInteger) r.First()).Int_value().IntValue();

            if (one > two)
                return rs;

            // inclusive first and last
            rs.Add(new XSInteger(new BigInteger(one)));

            if (one == two) {
                return rs;
            }
            /*
             * for(one++; one <= two; one++) { rs.add(new XSInteger(one)); }
             *
             * return rs;
             */
            return new RangeResultSequence(one, two);
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();

                SeqType st = new SeqType(new XSInteger());

                _expected_args.Add(st);
                _expected_args.Add(st);
            }
            return _expected_args;
        }
    }
}
