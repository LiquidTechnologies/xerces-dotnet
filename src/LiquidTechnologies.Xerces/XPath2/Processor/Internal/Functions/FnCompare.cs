/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moeller - bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnCompare.java, xercesj/xpath20 commit be006f92).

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
    /// <summary>
    ///
    /// String comparison function.
    ///
    ///
    ///
    /// Usage: fn:compare($comparand1 as xs:string?, $comparand2 as xs:string?) as
    /// xs:integer?
    ///
    ///
    ///
    /// This class returns -1, 0, or 1, depending on whether the value of $comparand1
    /// is respectively less than, equal to, or greater than the value of
    /// $comparand2.
    ///
    ///
    ///
    /// If the value of $comparand2 begins with a string that is equal to the value
    /// of $comparand1 (according to the collation that is used) and has additional
    /// code points following that beginning string, then the result is -1. If the
    /// value of $comparand1 begins with a string that is equal to the value of
    /// $comparand2 and has additional code points following that beginning string,
    /// then the result is 1.
    ///
    ///
    ///
    /// If either argument is the empty sequence, the result is the empty sequence.
    ///
    /// </summary>
    public class FnCompare : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor of FnCompare.</summary>
        public FnCompare() : base(new QName("compare"), 2, 3)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">is evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the comparison of the arguments.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Compare(args, Dynamic_context());
        }

        /// <summary>Compare the arguments.</summary>
        /// <param name="args">are compared (optional 3rd argument is the collation)</param>
        /// <param name="dynamicContext">Current dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of the comparison of the arguments.</returns>
        public static ResultSequence Compare(ICollection args, DynamicContext dynamicContext)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            ResultSequence arg2 = (ResultSequence) argiter.Next();

            string collationUri = dynamicContext.Default_collation_name();
            if (argiter.HasNext()) {
                ResultSequence collArg = (ResultSequence) argiter.Next();
                collationUri = collArg.First().String_value();
            }

            XSString xstr1 = arg1.Empty() ? null : (XSString) arg1.First();
            XSString xstr2 = arg2.Empty() ? null : (XSString) arg2.First();

            BigInteger? result = Compare_string(collationUri, xstr1, xstr2, dynamicContext);
            if (result != null) {
                return ResultSequenceFactory.Create_new(new XSInteger(result.Value));
            } else {
                return ResultSequenceFactory.Create_new();
            }
        }

        // PORT: BigInteger? - Java returns null when either string is missing
        public static BigInteger? Compare_string(string collationUri, XSString xstr1, XSString xstr2, DynamicContext dynamicContext)
        {
            Comparator collator = dynamicContext.Get_collation(collationUri);
            if (collator == null) throw DynamicError.Unsupported_collation(collationUri);

            if (xstr1 == null || xstr2 == null) return null;

            int ret = collator.Compare(xstr1.Value(), xstr2.Value());

            if (ret == 0)
                return BigInteger.Zero;
            else if (ret < 0)
                return new BigInteger(-1);
            else
                return BigInteger.One;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new XSString(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
                _expected_args.Add(arg);
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
