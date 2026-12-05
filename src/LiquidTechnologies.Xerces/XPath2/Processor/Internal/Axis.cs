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
// (org/eclipse/wst/xml/xpath2/processor/internal/Axis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// This is the interface class for an Axis.
    ///
    /// An axis defines the "direction of movement" for a step between a context node
    /// and another node that is reachable via the axis.
    /// </summary>
    public interface Axis
    {
        /// <summary>Get elements and attributes.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The result sequence.</returns>
        ResultSequence Iterate(NodeType node, DynamicContext dc);

        /// <summary>Get the principle kind of node.</summary>
        /// <returns>The principle node kind.</returns>
        NodeType Principal_node_kind();
    }
}
