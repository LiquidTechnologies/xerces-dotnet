/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moller - bug 281159 - fix document loading and resolving URIs 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnDoc.java, xercesj/xpath20 commit be006f92).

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
    /// Retrieves a document using an xs:anyURI supplied as an xs:string. If $uri is
    /// not a valid xs:anyURI, an error is raised [err:FODC0005]. If it is a relative
    /// URI Reference, it is resolved relative to the value of the base URI property
    /// from the static context. The resulting absolute URI Reference is cast to an
    /// xs:string. If the Available documents discussed in Section 2.1.2 Dynamic
    /// ContextXP provides a mapping from this string to a document node, the
    /// function returns that document node. If the Available documents maps the
    /// string to an empty sequence, then the function returns an empty sequence. If
    /// the Available documents provides no mapping for the string, an error is
    /// raised [err:FODC0005].
    /// </summary>
    public class FnDoc : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnDoc.</summary>
        public FnDoc() : base(new QName("doc"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Doc(args, Dynamic_context());
        }

        /// <summary>Doc operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:doc operation.</returns>
        public static ResultSequence Doc(ICollection args, DynamicContext dc)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();

            if (arg1.Empty())
                return ResultSequenceFactory.Create_new();

            string uri = ((XSString) arg1.First()).Value();

            JavaUri resolved = dc.Resolve_uri(uri);
            if (resolved == null)
                throw DynamicError.Invalid_doc(null);

            ResultSequence rs = dc.Get_doc(resolved);
            if (rs == null)
                throw DynamicError.Doc_not_found(null);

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
            }

            return _expected_args;
        }
    }
}
