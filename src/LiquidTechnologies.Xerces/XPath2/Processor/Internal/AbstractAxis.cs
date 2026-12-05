/*******************************************************************************
 * Copyright (c) 2011 Jesper Steen Moller, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moller - initial API and implementation from the PsychoPath XPath 2.0 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/AbstractAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    public abstract class AbstractAxis : Axis
    {
        public virtual ResultSequence Iterate(NodeType node, DynamicContext dc)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();
            Collect(node, dc, rs.Iterator());

            return rs;
        }

        protected internal abstract void Collect(NodeType node, DynamicContext dc, ListIterator destination);

        // PORT: Axis member implemented by subclasses (Java leaves it undeclared).
        public abstract NodeType Principal_node_kind();
    }
}
