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
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnDeepEqual.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// The function assesses whether two sequences are deep-equal to each other. To
    /// be deep-equal, they must contain items that are pairwise deep-equal; and for
    /// two items to be deep-equal, they must either by atomic values that compare
    /// equal, or nodes of the same kind, with the same name, whose children are
    /// deep-equal. This is defined in more detail below. The $collation argument
    /// identifies a collation which is used at all levels of recursion when strings
    /// are compared (but not when names are compared), according to the rules in
    /// 7.3.1 Collations in the specification.
    /// </summary>
    public class FnDeepEqual : AbstractCollationEqualFunction
    {
        /// <summary>Constructor for FnDeepEqual.</summary>
        public FnDeepEqual() : base(new QName("deep-equal"), 2, 3)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Deep_equal(args, Dynamic_context());
        }

        /// <summary>Deep-Equal expression operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="context">Dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:deep-equal operation.</returns>
        public static ResultSequence Deep_equal(ICollection args, DynamicContext context)
        {

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg1 = (ResultSequence) citer.Next();
            ResultSequence arg2 = (ResultSequence) citer.Next();
            ResultSequence arg3 = null;
            string collationURI = context.Default_collation_name();
            if (citer.HasNext()) {
                arg3 = (ResultSequence) citer.Next();
                if (!arg3.Empty()) {
                    collationURI = arg3.First().String_value();
                }
            }

            bool result = Deep_equal(arg1, arg2, context, collationURI);

            return ResultSequenceFactory.Create_new(new XSBoolean(result));
        }

        /// <summary>Deep-Equal boolean operation.</summary>
        /// <param name="one">input1 xpath expression/variable.</param>
        /// <param name="two">input2 xpath expression/variable.</param>
        /// <param name="context">Current dynamic context</param>
        /// <returns>Result of fn:deep-equal operation.</returns>
        public static bool Deep_equal(ResultSequence one, ResultSequence two, DynamicContext context, string collationURI)
        {
            if (one.Empty() && two.Empty())
                return true;

            if (one.Size() != two.Size())
                return false;

            Iterator onei = one.Iterator();
            Iterator twoi = two.Iterator();

            while (onei.HasNext()) {
                AnyType a = (AnyType) onei.Next();
                AnyType b = (AnyType) twoi.Next();

                if (!Deep_equal(a, b, context, collationURI))
                    return false;
            }
            return true;
        }

        /// <summary>Deep-Equal boolean operation for inputs of any type.</summary>
        /// <param name="one">input1 xpath expression/variable.</param>
        /// <param name="two">input2 xpath expression/variable.</param>
        /// <param name="context"></param>
        /// <returns>Result of fn:deep-equal operation.</returns>
        public static bool Deep_equal(AnyType one, AnyType two, DynamicContext context, string collationURI)
        {
            if ((one is AnyAtomicType) && (two is AnyAtomicType))
                return Deep_equal((AnyAtomicType) one, (AnyAtomicType) two, context, collationURI);

            else if (((one is AnyAtomicType) && (two is NodeType))
                    || ((one is NodeType) && (two is AnyAtomicType)))
                return false;
            else if ((one is NodeType) && (two is NodeType))
                return Deep_equal((NodeType) one, (NodeType) two, context);
            else {
                return false;
            }
        }

        /// <summary>Deep-Equal boolean operation for inputs of any atomic type.</summary>
        /// <param name="one">input1 xpath expression/variable.</param>
        /// <param name="two">input2 xpath expression/variable.</param>
        /// <returns>Result of fn:deep-equal operation.</returns>
        public static bool Deep_equal(AnyAtomicType one, AnyAtomicType two, DynamicContext context, string collationURI)
        {
            /*if (!(one instanceof CmpEq))
                return false;
            if (!(two instanceof CmpEq))
                return false; */

            bool isUntypedAtomic = false;
            if (one is XSUntypedAtomic || two is XSUntypedAtomic) {
                isUntypedAtomic = true;
            }

            if (!isUntypedAtomic) {
                if (!(one is CmpEq || two is CmpEq)) {
                    return false;
                }
            }

            try {
                if (IsNumeric(one, two)) {
                    NumericType numeric = (NumericType) one;
                    if (numeric.Eq(two, context)) {
                        return true;
                    } else {
                        XSString value1 = new XSString(one.String_value());
                        if (value1.Eq(two, context)) {
                            return true;
                        }
                    }
                }

                if (!(one is XSUntypedAtomic) && one is CmpEq) {
                    CmpEq a = (CmpEq) one;
                    if (a.Eq(two, context)) {
                        return true;
                    }
                }

                if (NeedsStringComparison(one, two)) {
                    XSString xstr1 = new XSString(one.String_value());
                    XSString xstr2 = new XSString(two.String_value());
                    if (FnCompare.Compare_string(collationURI, xstr1, xstr2,
                            context).Equals(BigInteger.Zero)) {
                        return true;
                    }
                }
                return false;
            } catch (DynamicError) {
                return false; // XXX ???
            }
        }

        /// <summary>Deep-Equal boolean operation for inputs of node type.</summary>
        /// <param name="one">input1 xpath expression/variable.</param>
        /// <param name="two">input2 xpath expression/variable.</param>
        /// <returns>Result of fn:deep-equal operation.</returns>
        public static bool Deep_equal(NodeType one, NodeType two, DynamicContext context)
        {
            Node a = one.Node_value();
            Node b = two.Node_value();

            if (a.IsEqualNode(b)) {
                return true;
            }

            return false;
        }
    }
}
