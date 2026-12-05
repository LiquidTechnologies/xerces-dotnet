/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Moller - bug 280555 - Add pluggable collation support
 *     David Carver (STAR) - bug 262765 - fixed collation and comparison issues.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnIndexOf.java, xercesj/xpath20 commit be006f92).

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
    /// Returns a sequence of positive integers giving the positions within the
    /// sequence $seqParam of items that are equal to $srchParam.
    /// </summary>
    public class FnIndexOf : AbstractCollationEqualFunction
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnIndexOf.</summary>
        public FnIndexOf() : base(new QName("index-of"), 2, 3)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Index_of(args, Dynamic_context());
        }

        /// <summary>Obtain a comparable type.</summary>
        /// <param name="at">expression of any type.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        private static CmpEq Get_comparable(AnyType at)
        {
            if (at is NodeType) {
                XSString nodeString = new XSString(at.String_value());
                return nodeString;
            }

            if (!(at is AnyAtomicType))
                DynamicError.Throw_type_error();

            if (!(at is CmpEq))
                throw DynamicError.Not_cmp(null);

            return (CmpEq) at;
        }

        /// <summary>Index-Of operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="dynamicContext"></param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:index-of operation.</returns>
        public static ResultSequence Index_of(ICollection args, DynamicContext dynamicContext)
        {
            Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg1 = (ResultSequence) citer.Next();
            ResultSequence arg2 = (ResultSequence) citer.Next();

            if (arg1.Empty()) {
                return rs;
            }

            // sanity chex
            if (arg2.Size() != 1)
                DynamicError.Throw_type_error();

            string collationUri = dynamicContext.Default_collation_name();
            if (citer.HasNext()) {
                ResultSequence arg3 = (ResultSequence) citer.Next();
                if (!arg3.Empty()) {
                    XSString collation = (XSString) arg3.First();
                    collationUri = collation.String_value();
                }
            }

            AnyAtomicType at = (AnyAtomicType)arg2.First();

            Get_comparable(at);

            int index = 1;
            arg1 = FnData.Atomize(arg1);
            for (Iterator i = arg1.Iterator(); i.HasNext();) {
                AnyType cmptype = (AnyType) i.Next();
                if (cmptype is XSUntypedAtomic) {
                    cmptype = new XSString(cmptype.String_value());
                }
                Get_comparable(cmptype);

                if (!(at is CmpEq))
                    continue;

                if (IsBoolean(cmptype, at)) {
                    XSBoolean boolat = (XSBoolean) cmptype;
                    if (boolat.Eq(at, dynamicContext)) {
                       rs.Add(new XSInteger(new BigInteger(index)));
                    }
                } else if (IsNumeric(cmptype, at)) {
                    NumericType numericat = (NumericType) at;
                    if (numericat.Eq(cmptype, dynamicContext)) {
                        rs.Add(new XSInteger(new BigInteger(index)));
                    }
                } else if (IsDuration(cmptype, at)) {
                    XSDuration durat = (XSDuration) at;
                    if (durat.Eq(cmptype, dynamicContext)) {
                        rs.Add(new XSInteger(new BigInteger(index)));
                    }
                }
                else if (at is QName && cmptype is QName) {
                    QName qname = (QName)at;
                    if (qname.Eq(cmptype, dynamicContext)) {
                        rs.Add(new XSInteger(new BigInteger(index)));
                    }
                }
                else if (NeedsStringComparison(cmptype, at)) {
                    XSString xstr1 = new XSString(cmptype.String_value());
                    XSString itemStr = new XSString(at.String_value());
                    if (FnCompare.Compare_string(collationUri, xstr1, itemStr, dynamicContext).Equals(BigInteger.Zero)) {
                        rs.Add(new XSInteger(new BigInteger(index)));
                    }
                }

                index++;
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
                SeqType arg = new SeqType(typeof(AnyType), SeqType.OCC_STAR);
                _expected_args.Add(arg);
                _expected_args.Add(new SeqType(typeof(AnyAtomicType), SeqType.OCC_NONE));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
