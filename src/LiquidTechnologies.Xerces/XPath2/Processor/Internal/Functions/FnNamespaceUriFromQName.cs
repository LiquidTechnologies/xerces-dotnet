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
 *     Mukul Gandhi - bug 361721 - fixes to fn:namespace-uri-from-QName function
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNamespaceUriFromQName.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the namespace URI for $arg as an xs:string. If $arg is the empty
    /// sequence, the empty sequence is returned. If $arg is in no namespace, the
    /// zero-length string is returned.
    /// </summary>
    public class FnNamespaceUriFromQName : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnNamespaceUriFromQName.</summary>
        public FnNamespaceUriFromQName() : base(new QName("namespace-uri-from-QName"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Namespace(args, Dynamic_context());
        }

        /// <summary>Namespace-uri-from-QName operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:namespace-uri-from-QName operation.</returns>
        public static ResultSequence Namespace(ICollection args, DynamicContext d_context)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get arg
            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

            if (arg1.Empty())
                return rs;

            QName qname = (QName) arg1.First();
            if (qname.Namespace() == null) {
               qname = QName.Parse_QName(qname.String_value());
            }

            string ns = qname.Namespace();

            if (ns == null) {
               // attempt to find namespace name of QName value, by looking into the dynamic context
               string prefix = qname.Prefix();
               if (prefix != null && !"".Equals(prefix, StringComparison.Ordinal)) {
                  ns = d_context.Resolve_prefix(prefix);
               }
               else {
                  ns = d_context.Default_namespace();
               }
            }

            if (ns == null) {
               ns = "";
            }

            rs.Add(new XSAnyURI(ns));

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new QName(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
