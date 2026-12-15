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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnCollection.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Summary: This function takes an xs:string as argument and returns a sequence
    /// of nodes obtained by interpreting $arg as an xs:anyURI and resolving it
    /// according to the mapping specified in Available collections described in
    /// Section C.2 Dynamic Context Components. If Available collections provides a
    /// mapping from this string to a sequence of nodes, the function returns that
    /// sequence. If Available collections maps the string to an empty sequence,
    /// then the function returns an empty sequence. If Available collections
    /// provides no mapping for the string, an error is raised [err:FODC0004]. If
    /// $arg is not specified, the function returns the sequence of the nodes in the
    /// default collection in the dynamic context. See Section C.2 Dynamic Context
    /// ComponentsXP. If the value of the default collection is undefined an error
    /// is raised [err:FODC0002].
    ///
    /// If the $arg is a relative xs:anyURI, it is resolved against the value of the
    /// base-URI property from the static context. If $arg is not a valid xs:anyURI,
    /// an error is raised [err:FODC0004].
    ///
    /// If $arg is the empty sequence, the function behaves as if it had been called
    /// without an argument. See above.
    ///
    /// By default, this function is ·stable·. This means that repeated calls on the
    /// function with the same argument will return the same result. However, for
    /// performance reasons, implementations may provide a user option to evaluate
    /// the function without a guarantee of stability. The manner in which any such
    /// option is provided is ·implementation-defined·. If the user has not selected
    /// such an option, a call to this function must either return a stable result or
    /// must raise an error: [err:FODC0003].
    /// </summary>
    public class FnCollection : Function
    {
        private static ICollection _expected_args = null;

        public static readonly string DEFAULT_COLLECTION_URI = "http://www.w3.org/2005/xpath-functions/collection/default";

        /// <summary>Constructor for FnDoc.</summary>
        public FnCollection() : base(new QName("collection"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Collection(args, Dynamic_context());
        }

        /// <summary>Doc operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:doc operation.</returns>
        public static ResultSequence Collection(ICollection args, DynamicContext dc)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = null;
            ResultSequence rs = ResultSequenceFactory.Create_new();
            if (argiter.HasNext()) {
                arg1 = (ResultSequence) argiter.Next();
            } else {
                return GetCollection(DEFAULT_COLLECTION_URI, dc);
            }


            if (arg1.Empty())
                return ResultSequenceFactory.Create_new();

            string uri = ((XSString) arg1.First()).Value();


            try {
                new JavaUri(uri);
            } catch (UriFormatException) {
                throw DynamicError.Doc_not_found(null);
            }

            if (uri.IndexOf(":", StringComparison.Ordinal) < 0) {
                throw DynamicError.InvalidCollectionArgument();
            }


            JavaUri resolved = dc.Resolve_uri(uri);
            if (resolved == null)
                throw DynamicError.Invalid_doc(null);

            rs = GetCollection(uri, dc);
            if (rs.Empty())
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

        private static ResultSequence GetCollection(string uri, DynamicContext dc)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();
            IDictionary collectionMap = dc.Get_collections();
            if (collectionMap != null) {
                IList docList = (IList)collectionMap[uri];
                for (int i = 0; i < docList.Count; i++) {
                    Document doc = (Document)docList[i];
                    rs.Add(new DocType(doc));
                }
            }
            return rs;
        }
    }
}
