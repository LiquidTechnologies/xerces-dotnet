/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/AncestorOrSelfAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// The ancestor-or-self axis contains the context node and the ancestors of the
    /// context node, this always includes the root node.
    /// </summary>
    public class AncestorOrSelfAxis : ReverseAxis
    {
        /// <summary>Get ancestor nodes of the context node and the context node itself.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The context node and its ancestors.</returns>
        public override ResultSequence Iterate(NodeType node, DynamicContext dc)
        {
            // get ancestors
            AncestorAxis aa = new AncestorAxis();
            ResultSequence rs = aa.Iterate(node, dc);

            // add self
            rs.Add(node);

            return rs;
        }
    }
}
