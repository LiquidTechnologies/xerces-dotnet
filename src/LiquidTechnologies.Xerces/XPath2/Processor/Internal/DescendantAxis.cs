/*******************************************************************************
 * Copyright (c) 2005, 2011 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Jesper Steen Moller  - bug 316988 - Removed O(n^2) performance for large results
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/DescendantAxis.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>The descendant axis contains the descendants of the context node</summary>
    public class DescendantAxis : ChildAxis
    {
        /// <summary>Using the context node retrieve the descendants of this node</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The descendants of the context node.</returns>
        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {
            // get the children
            ArrayList children = new ArrayList();
            base.Collect(node, dc, children.ListIterator());

            // get descendants of all children
            for (Iterator i = children.ToIterator(); i.HasNext();) {
                NodeType n = (NodeType) i.Next();
                destination.Add(n);

                Collect(n, dc, destination);
            }
        }
    }
}
