/*******************************************************************************
 * Copyright (c) 2009, 2010 Standards for Technology in Automotive Retail and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver  - initial API and implementation
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnInScopePrefixes.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Returns the in-scope-prefixes for the element and any of it's ancestors.</summary>
    public class FnInScopePrefixes : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnPrefixFromQName</summary>
        public FnInScopePrefixes() : base(new QName("in-scope-prefixes"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return InScopePrefixes(args, _fl.Dynamic_context());
        }

        /// <summary>Prefix-from-QName operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:prefix-from-QName operation.</returns>
        public static ResultSequence InScopePrefixes(ICollection args, DynamicContext dc)
        {

            //      Collection cargs = Function.convert_arguments(args, expected_args());
                    ICollection cargs = args;

                    ResultSequence rs = ResultSequenceFactory.Create_new();

                    ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

                    if (arg1.Empty())
                      return rs;

                    AnyType anytype = arg1.First();
                    if (!(anytype is ElementType)) {
                        throw new DynamicError(TypeError.Invalid_type(null));
                    }

                    ElementType element = (ElementType) arg1.First();
                    IList prefixList = LookupPrefixes(element);
                    CreatePrefixResultSet(rs, prefixList);
                    return rs;
        }

        private static void CreatePrefixResultSet(ResultSequence rs, IList prefixList)
        {
            for (int i = 0; i < prefixList.Count; i++) {
                string prefix = (string) prefixList[i];
                rs.Add(new XSString(prefix));
            }
        }

        private static IList LookupPrefixes(ElementType element)
        {
            Element domElm = (Element) element.Node_value();

            IList prefixList = new ArrayList();
            Node node = domElm;

            while (node != null && node.NodeType != NodeConstants.DOCUMENT_NODE) {
                NamedNodeMap attrs = node.Attributes;
                for (int i = 0; i < attrs.Length; i++) {
                    Node attr = attrs.Item(i);
                    string prefix = null;
                    if (attr.NamespaceURI != null &&
                        attr.NamespaceURI.Equals(XMLConstants.XMLNS_ATTRIBUTE_NS_URI, StringComparison.Ordinal)) {
                        // Default Namespace
                        if (attr.NodeName.Equals(XMLConstants.XMLNS_ATTRIBUTE, StringComparison.Ordinal)) {
                            prefix = "";
                        } else {
                            // Should we check the namespace in the Dynamic Context and return that???
                            prefix = attr.LocalName;
                        }
                        if (prefix != null) {
                            if (!prefixList.Contains(prefix)) {
                                prefixList.Add(prefix);
                            }
                        }
                    }
                }

                node = node.ParentNode;
            }
            return prefixList;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new ElementType(), SeqType.OCC_PLUS);
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
