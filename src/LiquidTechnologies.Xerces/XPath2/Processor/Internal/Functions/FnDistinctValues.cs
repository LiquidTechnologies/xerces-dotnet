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
 *     David Carver (STAR) - bug 262765 - fixed distinct-values comparison logic.
 *                           There is probably an easier way to do the comparison.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 339025 - fixes to fn:distinct-values function. ability to find distinct values on node items.
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnDistinctValues.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the sequence that results from removing from $arg all but one of a
    /// set of values that are eq to one other. Values that cannot be compared, i.e.
    /// the eq operator is not defined for their types, are considered to be
    /// distinct. Values of type xdt:untypedAtomic are compared as if they were of
    /// type xs:string. The order in which the sequence of values is returned is
    /// implementation dependent.
    /// </summary>
    public class FnDistinctValues : AbstractCollationEqualFunction
    {
        /// <summary>Constructor for FnDistinctValues.</summary>
        public FnDistinctValues() : base(new QName("distinct-values"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Distinct_values(args, Dynamic_context());
        }

        /// <summary>Distinct-values operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:distinct-values operation.</returns>
        public static ResultSequence Distinct_values(ICollection args, DynamicContext context)
        {

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg1 = (ResultSequence) citer.Next();
            ResultSequence arg2 = ResultSequenceFactory.Create_new();
            if (citer.HasNext()) {
                arg2 = (ResultSequence) citer.Next();
            }

            string collationURI = context.Default_collation_name();
            if (!arg2.Empty()) {
                XSString collation = (XSString) arg2.First();
                collationURI = collation.String_value();
            }

            for (Iterator iter = arg1.Iterator(); iter.HasNext();) {
                AnyAtomicType atomizedItem = (AnyAtomicType) FnData.Atomize((AnyType) iter.Next());
                if (!Contains(rs, atomizedItem, context, collationURI))
                    rs.Add(atomizedItem);
            }

            return rs;
        }

        /// <summary>Support for Contains interface.</summary>
        /// <param name="rs">input1 expression sequence.</param>
        /// <param name="item">input2 expression of any atomic type.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        protected internal static bool Contains(ResultSequence rs, AnyAtomicType item, DynamicContext context, string collationURI)
        {
            /*if (!(item instanceof CmpEq))
                return false; */

            return HasValue(rs, item, context, collationURI);
        }
    }
}
