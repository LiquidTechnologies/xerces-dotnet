/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver - STAR - bug 262765 - Fixed arguments for Name function. 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Mukul Gandhi - bug 301539 - fixed "context undefined" bug in case of zero
 *                                 arity.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnName.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the name of a node, as an xs:string that is either the zero-length
    /// string, or has the lexical form of an xs:QName.
    /// </summary>
    public class FnName : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnName.</summary>
        public FnName() : base(new QName("name"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Name(args, Dynamic_context());
        }

        /// <summary>Name operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="context">Dynamic context.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:name operation.</returns>
        public static ResultSequence Name(ICollection args, DynamicContext context)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get arg
            ResultSequence arg1 = null;

            if (cargs.JavaIsEmpty()) {
                if (context.Context_item() == null)
                    throw DynamicError.ContextUndefined();
                else {
                    arg1 = ResultSequenceFactory.Create_new();
                    arg1.Add(context.Context_item());
                }
            } else {
                arg1 = (ResultSequence) cargs.ToIterator().Next();
            }

            if (arg1.Empty()) {
               rs.Add(new XSString(""));
               return rs;
            }

            NodeType an = (NodeType) arg1.First();

            QName name = an.Node_name();

            string sname = "";
            if (name != null)
              sname = name.String_value();

            rs.Add(new XSString(sname));

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(SeqType.OCC_QMARK);
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
