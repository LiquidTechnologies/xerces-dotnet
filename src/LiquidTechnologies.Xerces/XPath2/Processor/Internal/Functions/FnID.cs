/*******************************************************************************
 * Copyright (c) 2009, 2010 Standard for Technology in Automotive Retail, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 * 	   David Carver (STAR) - bug 281168 - initial API and implementation
 *     David Carver  - bug 281186 - implementation of fn:id and fn:idref
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnID.java, xercesj/xpath20 commit be006f92).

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
    /// Returns the sequence of element nodes that have an ID value matching the value of one
    /// or more of the IDREF values supplied in $arg .
    /// </summary>
    public class FnID : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnInsertBefore.</summary>
        public FnID() : base(new QName("id"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Id(args, Dynamic_context());
        }

        /// <summary>Insert-Before operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:insert-before operation.</returns>
        public static ResultSequence Id(ICollection args, DynamicContext context)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            Iterator argIt = cargs.ToIterator();
            ResultSequence idrefRS = (ResultSequence) argIt.Next();
            string[] idrefst = idrefRS.First().String_value().JavaSplit(" ");

            ArrayList idrefs = CreateIDRefs(idrefst);
            ResultSequence nodeArg = null;
            NodeType nodeType = null;
            if (argIt.HasNext()) {
                nodeArg = (ResultSequence) argIt.Next();
                nodeType = (NodeType)nodeArg.First();
            } else {
                if (context.Context_item() == null) {
                    throw DynamicError.ContextUndefined();
                }
                if (!(context.Context_item() is NodeType)) {
                    throw new DynamicError(TypeError.Invalid_type(null));
                }
                nodeType = (NodeType) context.Context_item();
                if (nodeType.Node_value().OwnerDocument == null) {
                    throw DynamicError.ContextUndefined();
                }
            }

            Node node = nodeType.Node_value();
            if (node.OwnerDocument == null) {
                // W3C Test suite seems to want XPDY0002
                throw DynamicError.ContextUndefined();
                //throw DynamicError.noContextDoc();
            }

            if (HasIDREF(idrefs, node)) {
                ElementType element = new ElementType((Element) node);
                rs.Add(element);
            }

            rs = ProcessAttributes(node, idrefs, rs);
            rs = ProcessChildNodes(node, idrefs, rs);

            return rs;
        }

        private static ArrayList CreateIDRefs(string[] idReftokens)
        {
            ArrayList xsidRef = new ArrayList();
            for (int i = 0; i < idReftokens.Length; i++) {
                XSIDREF idref = new XSIDREF(idReftokens[i]);
                xsidRef.Add(idref);
            }
            return xsidRef;
        }

        private static ResultSequence ProcessChildNodes(Node node, IList idrefs, ResultSequence rs)
        {
            if (!node.HasChildNodes()) {
                return rs;
            }

            NodeList nodeList = node.ChildNodes;
            for (int nodecnt = 0; nodecnt < nodeList.Length; nodecnt++) {
                Node childNode = nodeList.Item(nodecnt);
                if (childNode.NodeType == NodeConstants.ELEMENT_NODE && !IsDuplicate(childNode, rs)) {
                    ElementType element = new ElementType((Element)childNode);
                    if (element.IsID) {
                        if (HasIDREF(idrefs, childNode)) {
                            rs.Add(element);
                        }
                    }
                    rs = ProcessAttributes(childNode, idrefs, rs);
                    rs = ProcessChildNodes(childNode, idrefs, rs);
                }
            }

            return rs;
        }

        private static ResultSequence ProcessAttributes(Node node, IList idrefs, ResultSequence rs)
        {
            if (!node.HasAttributes()) {
                return rs;
            }

            NamedNodeMap attributeList = node.Attributes;
            for (int atsub = 0; atsub < attributeList.Length; atsub++) {
                Attr atNode = (Attr) attributeList.Item(atsub);
                NodeType atType = new AttrType(atNode);
                if (atType.IsID) {
                    if (HasIDREF(idrefs, atNode)) {
                        if (!IsDuplicate(node, rs)) {
                            ElementType element = new ElementType((Element)node);
                            rs.Add(element);
                        }
                    }
                }
            }
            return rs;
        }

        private static bool HasIDREF(IList idrefs, Node node)
        {
            for (int i = 0; i < idrefs.Count; i++) {
                XSIDREF idref = (XSIDREF) idrefs[i];
                if (idref.String_value().Equals(node.NodeValue, StringComparison.Ordinal)) {
                    return true;
                }
            }
            return false;
        }

        private static bool IsDuplicate(Node node, ResultSequence rs)
        {
            Iterator it = rs.Iterator();
            while (it.HasNext()) {
                if (it.Next().Equals(node)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new XSString(), SeqType.OCC_STAR);
                _expected_args.Add(arg);
                _expected_args.Add(new SeqType(SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
