/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver - STAR - bug 262765 - clean up fn:root according to spec. 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moeller - bug 281159 - tak extra care to find the root 
 *     Jesper Steen Moller - bug 275610 - Avoid big time and memory overhead for externals
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi - bug 362446 - providing API to have non document node as root node of an XDM tree
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnRoot.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the root of the tree to which $arg belongs. This will usually, but
    /// not necessarily, be a document node.
    /// </summary>
    public class FnRoot : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnRoot.</summary>
        public FnRoot() : base(new QName("root"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {

            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            //ResultSequence argument = (ResultSequence) args.iterator().next();

            return Fn_root(args, Dynamic_context());
        }

        /// <summary>Root operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:root operation.</returns>
        public static ResultSequence Fn_root(ICollection args, DynamicContext dc)
        {

                    ICollection cargs = Function.Convert_arguments(args, Expected_args());

                    ResultSequence rs = ResultSequenceFactory.Create_new();

                    // sanity check arg
            //      if (cargs.isEmpty())
            //          return rs;

                    if (cargs.Count > 1)
                        throw new DynamicError(TypeError.Invalid_type(null));

                    ResultSequence arg = null;
                    if (cargs.JavaIsEmpty()) {
                        arg = ResultSequenceFactory.Create_new();
                        if (dc.Context_item() == null) {
                            throw DynamicError.ContextUndefined();
                        }
                        arg.Add(dc.Context_item());
                    } else {
                        arg = (ResultSequence) cargs.ToIterator().Next();
                    }

                    if (arg.Empty()) {
                        return rs;
                    }

                    AnyType aa = arg.First();

                    if (!(aa is NodeType))
                        throw new DynamicError(TypeError.Invalid_type(null));

                    Node root = null;

                    if (dc.RootNode != null) {
                        // REVISIT...
                        root = dc.RootNode;
                    }
                    else {
                        NodeType nt = (NodeType) aa;
                        // ok we got a sane argument... own it.
                        root = nt.Node_value();
                        while (root != null && ! (root is Document)) {
                            Node newroot = root.ParentNode;
                            if (newroot == null && root is Attr) {
                                newroot = ((Attr)root).OwnerElement;
                            }
                            // found it
                            if (newroot == null)
                                break;
                            root = newroot;
                        }
                    }

                    rs.Add(NodeType.Dom_to_xpath(root));

                    return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(SeqType.OCC_QMARK);
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
