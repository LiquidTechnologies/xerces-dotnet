/*******************************************************************************
 * Copyright (c) 2009, 2010 Standards for Technology in Automotive Retail and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnResolveURI.java, xercesj/xpath20 commit be006f92).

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
    /// The purpose of this function is to enable a relative URI to be resolved
    /// against an absolute URI. The first form of this function resolves $relative
    /// against the value of the base-uri property from the static context. If the
    /// base-uri property is not initialized in the static context an error is raised
    /// [err:FONS0005].
    ///
    /// If $relative is a relative URI reference, it is resolved against $base, or
    /// the base-uri property from the static context, using an algorithm such as the
    /// ones described in [RFC 2396] or [RFC 3986], and the resulting absolute URI
    /// reference is returned. An error may be raised [err:FORG0009] in the
    /// resolution process. If $relative is an absolute URI reference, it is returned
    /// unchanged. If $relative or $base is not a valid xs:anyURI an error is raised
    /// [err:FORG0002]. If $relative is the empty sequence, the empty sequence is
    /// returned.
    /// </summary>
    public class FnResolveURI : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnBaseUri.</summary>
        public FnResolveURI() : base(new QName("resolve-uri"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return ResolveURI(args, Dynamic_context());
        }

        /// <summary>Resolve-URI operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="d_context">Dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:resolve-uri operation.</returns>
        public static ResultSequence ResolveURI(ICollection args, DynamicContext d_context)
        {
            if (d_context.Base_uri() == null) {
                throw DynamicError.NoBaseURI();
            }

            ICollection cargs = args;
            Iterator argit = cargs.ToIterator();
            ResultSequence relativeRS = (ResultSequence) argit.Next();
            ResultSequence baseUriRS = null;
            if (argit.HasNext()) {
                baseUriRS = (ResultSequence) argit.Next();
            }

            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (relativeRS.Empty()) {
                return rs;
            }

            AnyType relativeURI = relativeRS.First();
            string resolvedURI = null;

            if (baseUriRS == null) {
                resolvedURI = ResolveURI(d_context.Base_uri().String_value(), relativeURI.String_value());
            } else {
                AnyType baseURI = baseUriRS.First();
                resolvedURI = ResolveURI(baseURI.String_value(), relativeURI.String_value());
            }

            rs.Add(new XSAnyURI(resolvedURI));

            return rs;
        }

        private static string ResolveURI(string @base, string relative)
        {
            string resolved = null;
            try {
                JavaUri baseURI = new JavaUri(@base);
                resolved = baseURI.Resolve(relative).ToString();
            } catch (Exception) {
                throw DynamicError.ErrorResolvingURI();
            }
            return resolved;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
