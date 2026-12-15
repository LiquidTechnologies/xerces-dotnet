/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     David Carver (STAR) - bug 288886 - add unit tests and fix fn:resolve-qname function
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi	- bug 360306 - improvements to "resolve-QName" function and xs:QName type implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnResolveQName.java, xercesj/xpath20 commit be006f92).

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
    /// <summary>
    /// Returns an xs:QName value (that is, an expanded-QName) by taking an xs:string
    /// that has the lexical form of an xs:QName (a string in the form
    /// "prefix:local-name" or "local-name") and resolving it using the in-scope
    /// namespaces for a given element.
    /// </summary>
    public class FnResolveQName : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnResolveQName.</summary>
        public FnResolveQName() : base(new QName("resolve-QName"), 2)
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

        /// <summary>Resolve-QName operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="sc">Result of static context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:resolve-QName operation.</returns>
        public static ResultSequence Resolve_QName(ICollection args, StaticContext sc)
        {

            //Collection cargs = Function.convert_arguments(args, expected_args());
            ICollection cargs = args;

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();

            if (arg1.Empty())
                return rs;

            ResultSequence arg2 = (ResultSequence) argiter.Next();

            //String name = ((XSString) arg1.first()).value();

            string name = (FnData.Atomize(arg1.First())).String_value();

            QName qn = QName.Parse_QName(name);

            if (qn == null)
                throw DynamicError.Lexical_error(null);

            ElementType xselement = (ElementType) arg2.First();
            Element element = (Element) xselement.Node_value();

            if (qn.Prefix() != null) {
                string namespaceURI = element.LookupNamespaceURI(qn.Prefix());
                if (namespaceURI == null) {
                   // a fall back lookup for the namespaceURI
                   namespaceURI = LookupNamespaceURI(element, qn.Prefix());
                }

                if (namespaceURI == null) {
                    throw DynamicError.InvalidPrefix();
                }
                qn.Set_namespace(namespaceURI);
            } else {
                if (qn.Local().Equals(element.LocalName, StringComparison.Ordinal) && element.IsDefaultNamespace(element.NamespaceURI)) {
                    qn.Set_namespace(element.NamespaceURI);
                }
            }


            rs.Add(qn);

            return rs;
        }

        /*
        * Lookup namespaceURI corresponding to a prefix, among the in-scope namespaces of the context element.
        * Does recursive lookup up the document tree hierarchy.
        */
        private static string LookupNamespaceURI(Element element, string prefix)
        {

            string nsUri = null;

            Attr attNode = element.GetAttributeNode(XMLConstants.XMLNS_ATTRIBUTE+":"+prefix);
            if (attNode != null) {
                nsUri = attNode.Value;
            }
            else if (element.ParentNode is Element) {
               LookupNamespaceURI((Element)element.ParentNode, prefix);
            }

            return nsUri;
        }

        // lookupNamespaceURI
        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new XSString(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
                _expected_args
                        .Add(new SeqType(new ElementType(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
