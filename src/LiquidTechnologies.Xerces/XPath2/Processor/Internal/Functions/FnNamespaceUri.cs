/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver - bug 262765 - corrected implementation according to spec. 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNamespaceUri.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Returns the namespace URI of the xs:QName of $arg.</summary>
    public class FnNamespaceUri : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnNamespaceUri.</summary>
        public FnNamespaceUri() : base(new QName("namespace-uri"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Namespace_uri(args, Dynamic_context());
        }

        /// <summary>Namespace-Uri operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:namespace-uri operation.</returns>
        public static ResultSequence Namespace_uri(ICollection args, DynamicContext context)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();
            ResultSequence arg1 = null;
            if (cargs.JavaIsEmpty()) {
                if (context.Context_item() == null) {
                    throw DynamicError.ContextUndefined();
                }
                arg1 = ResultSequenceFactory.Create_new();
                arg1.Add(context.Context_item());
            } else {
                // get arg
                arg1 = (ResultSequence) cargs.ToIterator().Next();
            }

            if (arg1.Empty()) {
                rs.Add(new XSAnyURI(""));
                return rs;
            }

            NodeType an = (NodeType) arg1.First();

            QName name = an.Node_name();

            string sname = "";
            if (name != null)
                sname = name.Namespace();

            rs.Add(new XSAnyURI(sname));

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
