/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug274731 - implementation of fn:document-uri function
 *     Jesper Moller- bug 281159 - fix document loading and resolving URIs 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnDocumentUri.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the value of the document-uri property for $arg as defined by the
    /// dm:document-uri accessor function defined in Section 6.1.2 AccessorsDM. If
    /// $arg is the empty sequence, the empty sequence is returned. Returns the empty
    /// sequence if the node is not a document node or if its document-uri property
    /// is a relative URI. Otherwise, returns an absolute URI expressed as an
    /// xs:string.
    /// </summary>
    public class FnDocumentUri : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnDocumentUri.</summary>
        public FnDocumentUri() : base(new QName("document-uri"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Document_uri(args);
        }

        /// <summary>Document-Uri operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:document-uri operation.</returns>
        public static ResultSequence Document_uri(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

            ResultSequence rs = ResultSequenceFactory.Create_new();
            if (arg1.Empty())
              return rs;

            NodeType nt = (NodeType) arg1.First();

            if (!(nt is DocType))
              return rs;

            DocType dt = (DocType) nt;
            string documentURI = dt.Value().DocumentURI;

            if (documentURI != null) {
                XSAnyURI docUri = new XSAnyURI(documentURI);
                rs.Add(docUri);
            }
            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
