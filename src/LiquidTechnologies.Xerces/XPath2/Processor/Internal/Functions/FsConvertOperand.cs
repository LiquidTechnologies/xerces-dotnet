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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FsConvertOperand.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Function to convert a sequence of items to a sequence of atomic values.</summary>
    public class FsConvertOperand : Function
    {
        public FsConvertOperand() : base(new QName("convert-operand"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Convert_operand(args);
        }

        /// <summary>Convert-Operand operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fs: operation.</returns>
        public static ResultSequence Convert_operand(ICollection args)
        {

            JavaAssert.Assert(args.Count == 2);

            Iterator iter = args.ToIterator();

            ResultSequence actual = (ResultSequence) iter.Next();
            ResultSequence expected = (ResultSequence) iter.Next();

            if (expected.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = expected.First();

            if (!(at is AnyAtomicType))
                DynamicError.Throw_type_error();

            AnyAtomicType exp_aat = (AnyAtomicType) at;

            ResultSequence result = ResultSequenceFactory.Create_new();

            // 1
            if (actual.Empty())
                return result;

            // convert sequence
            for (Iterator i = actual.Iterator(); i.HasNext();) {
                AnyType item = (AnyType) i.Next();

                // 2
                if (item is XSUntypedAtomic) {
                    // a
                    if (exp_aat is XSUntypedAtomic)
                        result.Add(new XSString(item.String_value()));
                    // b
                    else if (exp_aat is NumericType)
                        result.Add(new XSDouble(item.String_value()));
                    // c
                    else {
                        JavaAssert.Assert(exp_aat is CtrType);

                        CtrType cons = (CtrType) exp_aat;

                        ResultSequence tmp = ResultSequenceFactory
                                .Create_new(new XSString(item.String_value()));

                        ResultSequence converted = cons.Constructor(tmp);
                        result.Concat(converted);

                        tmp.Release();
                    }
                }
                // 4
                else
                    result.Add(item);

            }

            return result;
        }
    }
}
