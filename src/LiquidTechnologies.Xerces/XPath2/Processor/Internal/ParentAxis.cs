/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Moller - bug 275610 - Avoid big time and memory overhead for externals
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ParentAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// the parent axis contains the sequence returned by the dm:parent accessor in,
    /// which returns the parent of the context node, or an empty sequence if the
    /// context node has no parent
    /// </summary>
    public class ParentAxis : ReverseAxis
    {
        /// <summary>returns parent accessors of the context node</summary>
        /// <param name="node">is the node type.</param>
        /// <exception cref="dc">is the Dynamic context.</exception>
        /// <returns>the accessors.</returns>
        public override ResultSequence Iterate(NodeType node, DynamicContext dc)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            Node n = node.Node_value();
            Node parent = n.ParentNode;

            // special case attribute elements...
            // in this case... the parent is the element which owns the attr
            if (n.NodeType == NodeConstants.ATTRIBUTE_NODE) {
                Attr att = (Attr) n;

                parent = att.OwnerElement;
            }

            // if a parent exists... add it
            if (parent != null)
                rs.Add(NodeType.Dom_to_xpath(parent));

            return rs;
        }
    }
}
