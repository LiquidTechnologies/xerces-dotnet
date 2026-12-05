/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/AncestorAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// Returns the ancestors of the context node, this always includes the root
    /// node.
    /// </summary>
    public class AncestorAxis : ParentAxis
    {
        // XXX unify this with descendants axis ?
        /// <summary>Get the ancestors of the context node.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The nodes that are ancestors of the context node.</returns>
        public override ResultSequence Iterate(NodeType node, DynamicContext dc)
        {

            // get the parent
            ResultSequence rs = base.Iterate(node, dc);

            // no parent
            if (rs.Size() == 0)
                return rs;

            NodeType parent = (NodeType) rs.Get(0);

            // get ancestors of parent
            ResultSequence ances = Iterate(parent, dc);

            ances.Concat(rs);

            return ances;
        }
    }
}
