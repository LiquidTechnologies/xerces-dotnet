/*******************************************************************************
 * Copyright (c) 2005, 2011 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Moller - bug 275610 - Avoid big time and memory overhead for externals
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Jesper Steen Moller  - bug 316988 - Removed O(n^2) performance for large results
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/AttributeAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// The attribute axis contains the attributes of the context node. The axis will
    /// be empty unless the context node is an element.
    /// </summary>
    public class AttributeAxis : ForwardAxis
    {
        /// <summary>Retrieves the context node's attributes.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {

            // only elements have attributes
            if (!(node is ElementType))
                return;

            // get attributes
            ElementType elem = (ElementType) node;
            NamedNodeMap attrs = elem.Value().Attributes;

            // add attributes
            for (int i = 0; i < attrs.Length; i++) {
                Attr attr = (Attr) attrs.Item(i);

                destination.Add(NodeType.Dom_to_xpath(attr));
            }
        }

        /// <summary>Retrieves the node's principle node kind.</summary>
        /// <returns>The type of node.</returns>
        public override NodeType Principal_node_kind()
        {
            return new AttrType();
        }
    }
}
