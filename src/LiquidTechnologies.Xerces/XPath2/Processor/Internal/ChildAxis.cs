/*******************************************************************************
 * Copyright (c) 2005, 2011 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 262765 - Was not handling xml loaded dynamically in variables. 
 *     Jesper Moller - bug 275610 - Avoid big time and memory overhead for externals
 *     Jesper Steen Moller  - bug 316988 - Removed O(n^2) performance for large results
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ChildAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>The child axis contains the children of the context node.</summary>
    public class ChildAxis : ForwardAxis
    {
        /// <summary>Retrieves the context node's children.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {
            NodeList nl = null;

            // only document and element nodes have children
            if (node is DocType) {
                nl = ((DocType) node).Value().ChildNodes;
            }
            if (node is ElementType)
                nl = ((ElementType) node).Value().ChildNodes;

            // add the children to the result
            if (nl != null) {
                for (int i = 0; i < nl.Length; i++) {
                    Node dnode = nl.Item(i);
                    NodeType n = null;
                    try {
                        n = NodeType.Dom_to_xpath(dnode);
                    } catch (NullReferenceException) {
                        n = NodeType.Dom_to_xpath(dnode);
                    }

                    destination.Add(n);
                }
            }
        }
    }
}
