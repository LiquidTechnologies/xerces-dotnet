/*******************************************************************************
 * Copyright (c) 2005, 2011 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Jesper Steen Moller  - bug 316988 - Removed O(n^2) performance for large results
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/OpIntersect.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Support for Intersect operation.</summary>
    public class OpIntersect : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for OpIntersect.</summary>
        public OpIntersect() : base(new QName("intersect"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            return Op_intersect(args);
        }

        /// <summary>Op-Intersect operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        public static ResultSequence Op_intersect(ICollection args)
        {
            // convert arguments
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            // get arguments
            Iterator iter = cargs.ToIterator();
            ResultSequence one = (ResultSequence) iter.Next();
            ResultSequence two = (ResultSequence) iter.Next();

            HashSet<object> leftSide = new HashSet<object>();
            for (int i = 0; i < one.Size();  ++i) {
                leftSide.Add(one.Get(i));
            }
            TreeSet inBoth = new TreeSet(NodeType.NODE_COMPARATOR);
            for (int j = 0; j < two.Size();  ++j) {
                if (leftSide.Contains(two.Get(j))) {
                    // insert AND sort
                    inBoth.Add(two.Get(j));
                }
            }
            return ResultSequenceUtil.ResultSequenceFromCollection(inBoth);
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();

                SeqType st = new SeqType(SeqType.OCC_STAR);

                _expected_args.Add(st);
                _expected_args.Add(st);
            }
            return _expected_args;
        }
    }
}
