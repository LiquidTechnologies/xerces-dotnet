/*******************************************************************************
 * Copyright (c) 2005, 2011 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moller  - bug 316988 - Removed O(n^2) performance for large results
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/FollowingSiblingAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// The following-sibling axis contains the context node's following siblings,
    /// those children of the context node's parent that occur after the context node
    /// in document order; if the context node is an attribute nodeor namespace node,
    /// the following-sibling axis is empty.
    /// </summary>
    public class FollowingSiblingAxis : ForwardAxis
    {
        /// <summary>Return the result of FollowingSiblingAxis expression</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The result of FollowingSiblingAxis.</returns>
        public override ResultSequence Iterate(NodeType node, DynamicContext dc)
        {
            // XXX check for attribute / namespace node... if so return
            // empty sequence

            // get the parent
            ParentAxis pa = new ParentAxis();
            ResultSequence rs = pa.Iterate(node, dc);

            // XXX: if no parent, out of luck i guess
            if (rs.Size() == 0)
                return rs;

            // get the children of the parent [siblings]
            ChildAxis ca = new ChildAxis();
            NodeType parent = (NodeType) rs.Get(0);
            rs = ca.Iterate(parent, dc);

            // get the following siblings
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                NodeType n = (NodeType) i.Next();

                // if we haven't found the node yet, remove elements
                // [preciding siblings]
                // note: if node is first... its ok... cuz we don't
                // include node...
                i.Remove();

                // check reference of DOM object... should be correct ?!
                // dunno... XXX
                if (n.Node_value() == node.Node_value())
                    break;
            }

            return rs;
        }

        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {
            // Not used, since super.iterate is never called
        }
    }
}
