/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 276134 - improvements to schema aware primitive type support
 *                                 for attribute/element nodes 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 393904 - improvements to computing typed value of element nodes
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnData.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// fn:data takes a sequence of items and returns a sequence of atomic values.
    /// The result of fn:data is the sequence of atomic values produced by applying
    /// the following rules to each item in $arg: - If the item is an atomic value,
    /// it is returned. - If the item is a node, fn:data() returns the typed value of
    /// the node as defined by the accessor function dm:typed-value in Section 5.6
    /// typed-value Accessor in the specification.
    /// </summary>
    public class FnData : Function
    {
        /// <summary>Constructor for FnData.</summary>
        public FnData() : base(new QName("data"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            // 1 argument only!
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            ResultSequence argument = (ResultSequence) args.ToIterator().Next();

            return Atomize(argument);
        }

        /// <summary>Atomize a ResultSequnce argument expression.</summary>
        /// <param name="arg">input expression.</param>
        /// <returns>Result of operation.</returns>
        public static ResultSequence Atomize(ResultSequence arg)
        {

            ResultSequence rs = ResultSequenceFactory.Create_new();

            for (Iterator i = arg.Iterator(); i.HasNext();) {
                AnyType at = (AnyType) i.Next();

                if (at is AnyAtomicType) {
                    rs.Add(at);
                }
                else if (at is NodeType) {
                    NodeType nt = (NodeType) at;
                    rs.Concat(nt.Typed_value());
                } else {
                    JavaAssert.Assert(false);
                }
            }

            return rs;
        }

        /// <summary>Atomize a ResultSequnce argument expression.</summary>
        /// <param name="arg">input expression.</param>
        public static void Fast_atomize(ResultSequence arg)
        {
            for (ListIterator i = arg.Iterator(); i.HasNext();) {
                AnyType at = (AnyType) i.Next();

                if (at is AnyAtomicType) {
                    continue;
                }

                // XXX prolly wrong!
                else if (at is NodeType) {
                    NodeType nt = (NodeType) at;

                    i.Set(nt.Typed_value().First());
                } else
                    JavaAssert.Assert(false);
            }
        }

        /// <summary>Atomize argument expression of any type.</summary>
        /// <param name="arg">input expression.</param>
        /// <returns>Result of operation.</returns>
        public static AnyType Atomize(AnyType arg)
        {
            if (arg is AnyAtomicType)
                return arg;
            else if (arg is NodeType) {
                NodeType nt = (NodeType) arg;

                return nt.Typed_value().First();
            } else {
                JavaAssert.Assert(false);
                return null;
            }
        }
    }
}
