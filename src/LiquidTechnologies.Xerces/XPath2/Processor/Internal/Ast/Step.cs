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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/Step.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Step operations.</summary>
    public abstract class Step : XPathNode
    {
        private NodeTest _node_test;

        /// <summary>Constructor for Step.</summary>
        /// <param name="node_test">Nodes for operation.</param>
        public Step(NodeTest node_test)
        {
            _node_test = node_test;
        }

        /// <summary>Support for NodeTest interface.</summary>
        /// <returns>Result of NodeTest operation.</returns>
        public virtual NodeTest Node_test()
        {
            return _node_test;
        }
    }
}
