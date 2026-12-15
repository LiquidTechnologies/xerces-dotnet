/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 280972 - fix fn:lang implementation so it matches spec. 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     David Carver (STAR) - bug 262765 - correct invalidType to throw XPTY0004 instead of FORG0006
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnLang.java, xercesj/xpath20 commit be006f92).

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
    /// This function tests whether the language of $node, or the context node if the
    /// second argument is omitted, as specified by xml:lang attributes is the same
    /// as, or is a sublanguage of, the language specified by $testlang. The language
    /// of the argument node, or the context node if the second argument is omitted,
    /// is determined by the value of the xml:lang attribute on the node, or, if the
    /// node has no such attribute, by the value of the xml:lang attribute on the
    /// nearest ancestor of the node that has an xml:lang attribute. If there is no
    /// such ancestor, then the function returns false.
    /// </summary>
    public class FnLang : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnLang.</summary>
        public FnLang() : base(new QName("lang"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Lang(args, Dynamic_context());
        }

        /// <summary>Language operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:lang operation.</returns>
        public static ResultSequence Lang(ICollection args, DynamicContext context)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get arg
            Iterator citer = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) citer.Next();
            ResultSequence arg2 = null;
            if (cargs.Count == 1) {
                if (context.Context_item() == null) {
                    throw DynamicError.ContextUndefined();
                }
                arg2 = ResultSequenceFactory.Create_new();
                arg2.Add(context.Context_item());
            } else {
                arg2 = (ResultSequence) citer.Next();
            }

            string lang = "";

            if (!arg1.Empty()) {
                lang = ((XSString) arg1.First()).Value();
            }


            if (!(arg2.First() is NodeType) ) {
                throw DynamicError.InvalidType();
            }

            NodeType an = (NodeType) arg2.First();

            rs.Add(new XSBoolean(Test_lang(an.Node_value(), lang)));

            return rs;
        }

        /// <summary>Language test operation.</summary>
        /// <param name="node">Node to test.</param>
        /// <param name="lang">Language to test for.</param>
        /// <returns>Boolean result of operation.</returns>
        private static bool Test_lang(Node node, string lang)
        {
            NamedNodeMap attrs = node.Attributes;

            if (attrs != null) {
                for (int i = 0; i < attrs.Length; i++) {
                    Attr attr = (Attr) attrs.Item(i);

                    if (!"xml:lang".Equals(attr.Name, StringComparison.Ordinal))
                        continue;

                    string xmllangValue = attr.Value;
                    int hyphenIndex = xmllangValue.IndexOf('-');

                    if (hyphenIndex > -1) {
                        xmllangValue = xmllangValue.Substring(0, hyphenIndex);
                    }


                    string langLanguage = lang;
                    if (lang.Length > 2) {
                        langLanguage = lang.Substring(0, 2);
                    }

                    return xmllangValue.EqualsIgnoreCase(langLanguage);
                }
            }

            Node parent = node.ParentNode;
            if (parent == null)
                return false;

            return Test_lang(parent, lang);
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();

                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
