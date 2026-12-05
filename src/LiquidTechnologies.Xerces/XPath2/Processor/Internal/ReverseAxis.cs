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
// (org/eclipse/wst/xml/xpath2/processor/internal/ReverseAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// An axis that only ever contains the context node or nodes that are before the
    /// context node in document order is a reverse axis.
    /// </summary>
    public abstract class ReverseAxis : Axis
    {
        // should always be element i fink
        /// <returns>new element type</returns>
        public virtual NodeType Principal_node_kind()
        {
            return new ElementType();
        }

        // PORT: Axis member implemented by subclasses (Java leaves it undeclared).
        public abstract ResultSequence Iterate(NodeType node, DynamicContext dc);
    }
}
