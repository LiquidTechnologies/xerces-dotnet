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
// (org/eclipse/wst/xml/xpath2/processor/internal/ForwardAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// An axis that only ever contains the context node or nodes that are after the
    /// context node in document order is a forward axis.
    /// </summary>
    public abstract class ForwardAxis : AbstractAxis
    {
        // "default" type is element....
        // remember to override for attribute and namespce axis tho!
        /// <summary>Return the new Element Type</summary>
        /// <returns>The element type.</returns>
        public override NodeType Principal_node_kind()
        {
            return new ElementType();
        }
    }
}
