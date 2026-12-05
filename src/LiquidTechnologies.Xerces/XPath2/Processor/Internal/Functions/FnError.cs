/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 28149 - add remaining fn:error functionality
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnError.java, xercesj/xpath20 commit be006f92).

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
    /// The fn:error function causes the evaluation of the outermost XQuery or
    /// transformation to stop. While this function never returns a value, an error,
    /// if it occurs, is returned to the external processing environment as an
    /// xs:anyURI or an xs:QName. The error xs:anyURI is derived from the error
    /// xs:QName. An error xs:QName with namespace URI NS and local part LP will be
    /// returned as the xs:anyURI NS#LP. The method by which the xs:anyURI or
    /// xs:QName is returned to the external processing environment is implementation
    /// dependent.
    /// </summary>
    public class FnError : Function
    {
        private static ArrayList _expected_args;

        private static ArrayList _expected_args1;

        // XXX overloaded...
        /// <summary>Constructor for FnError.</summary>
        public FnError() : base(new QName("error"), 0, 3)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            // Differentiate depending on whether there is one (required) argument or whatever.
            ICollection cargs = Function.Convert_arguments(args, args.Count == 1 ? Expected_args1() : Expected_args());

            QName code = null;
            ResultSequence items = null;
            string description = null;

            // Iterate over the args
            Iterator it = cargs.ToIterator();
            if (it.HasNext()) {
                ResultSequence rsQName = (ResultSequence)it.Next();
                // for arity 2 and 3, the code is not mandatory, as in fn:code((), "description). Handle this:
                if (! rsQName.Empty()) code = (QName)rsQName.First();
            }
            // Next arg (if present) is the description
            if (it.HasNext()) {
                ResultSequence rsDescription = (ResultSequence)it.Next();
                description = ((XSString)rsDescription.First()).Value();
            }
            // Final arg (if present) is the list of items
            if (it.HasNext()) {
                items = (ResultSequence)it.Next();
            }

            // Handle the code if missing
            if (code == null) code = new QName("err", "FOER0000", "http://www.w3.org/2005/xqt-errors");

            return Error(code, description, items);
        }

        /// <summary>Error operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:error operation.</returns>
        public static ResultSequence Error(QName error, string description, ResultSequence items)
        {

            throw DynamicError.User_error(error.Namespace(), error.Local(), description);
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new QName(), SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
                _expected_args.Add(new SeqType(typeof(AnyType), SeqType.OCC_STAR));
            }

            return _expected_args;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args1()
        {
            if (_expected_args1 == null) {
                _expected_args1 = new ArrayList();
                _expected_args1.Add(new SeqType(new QName(), SeqType.OCC_NONE));
            }

            return _expected_args1;
        }
    }
}
