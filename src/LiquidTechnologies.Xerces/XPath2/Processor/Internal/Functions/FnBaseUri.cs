/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug274725 - implementation of base-uri function
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnBaseUri.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the value of the base-uri property for $arg as defined by the
    /// accessor function dm:base-uri() for that kind of node in Section 5.1 base-uri
    /// Accessor of the specification. If $arg is the empty sequence, the empty
    /// sequence is returned. Document, element and processing-instruction nodes have
    /// a base-uri property which may be empty. The base-uri property of all other
    /// node types is the empty sequence. The value of the base-uri property is
    /// returned if it exists and is not empty. Otherwise, if the node has a parent,
    /// the value of dm:base-uri() applied to its parent is returned, recursively. If
    /// the node does not have a parent, or if the recursive ascent up the ancestor
    /// chain encounters a node whose base-uri property is empty and it does not have
    /// a parent, the empty sequence is returned.
    /// </summary>
    public class FnBaseUri : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnBaseUri.</summary>
        public FnBaseUri() : base(new QName("base-uri"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Base_uri(args, Dynamic_context());
        }

        /// <summary>Base-Uri operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="d_context">Dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:base-uri operation.</returns>
        public static ResultSequence Base_uri(ICollection args, DynamicContext d_context)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = null;

            if (cargs.Count == 0) {
              // support for arity 0
              // get base-uri from the context item.
              AnyType contextItem = d_context.Context_item();
              if (contextItem != null) {
                rs = GetBaseUri(contextItem);
              }
              else {
                throw DynamicError.ContextUndefined();
              }
            }
            else if (cargs.Count == 1) {
              // support for arity 1
              ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();
              AnyType att = arg1.First();

              rs = GetBaseUri(att);
            }
            else {
              // arity other than 0 or 1 is not allowed
              throw DynamicError.Throw_type_error();
            }

            return rs;
        }

        /*
        * Helper function for base-uri support
        */
        public static ResultSequence GetBaseUri(AnyType att)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();
            XSAnyURI baseUri = null;
              // depending on the node type, we get the base-uri for the node.
              // if base-uri property in DOM is null, we set the base-uri as string "null". This
              // avoids null pointer exception while comparing xs:anyURI values.

              if (att is NodeType) {
                  NodeType node = (NodeType) att;
                  Node domNode = node.Node_value();
                  string buri = domNode.BaseURI;
                  if (buri != null) {
                      baseUri = new XSAnyURI(buri);
                  } else {
                      baseUri = new XSAnyURI("null");
                  }
              }

              if (baseUri != null) {
                rs.Add(baseUri);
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
