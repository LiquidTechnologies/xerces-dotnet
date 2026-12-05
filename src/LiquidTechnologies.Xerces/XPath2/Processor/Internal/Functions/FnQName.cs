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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnQName.java, xercesj/xpath20 commit be006f92).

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
    /// Returns an xs:QName with the namespace URI given in $paramURI. If $paramURI
    /// is the empty string or the empty sequence, it represents "no namespace". The
    /// prefix (or absence of a prefix) in $paramQName is retained in the returned
    /// xs:QName value. The local name in the result is taken from the local part of
    /// $paramQName.
    /// </summary>
    public class FnQName : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnQName.</summary>
        public FnQName() : base(new QName("QName"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Resolve_QName(args, Static_context());
        }

        /// <summary>Resolve the QName of the given arguments.</summary>
        /// <param name="args">Result from teh expressions evaluation.</param>
        /// <param name="sc">Result of static context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the fn:QName operation.</returns>
        public static ResultSequence Resolve_QName(ICollection args, StaticContext sc)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();

            string ns = null;
            if (!arg1.Empty())
                ns = ((XSString) arg1.First()).Value();
            ResultSequence arg2 = (ResultSequence) argiter.Next();
            string name = ((XSString) arg2.First()).Value();

            QName qn = QName.Parse_QName(name);
            if (qn == null)
                throw DynamicError.Lexical_error(null);

            if (ns != null && !"".Equals(ns, StringComparison.Ordinal)) {
               qn.Set_namespace(ns);
            }

            rs.Add(qn);

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new XSString(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
