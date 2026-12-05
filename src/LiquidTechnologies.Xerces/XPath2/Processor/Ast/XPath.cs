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
// (org/eclipse/wst/xml/xpath2/processor/ast/XPath.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Ast
{
    /// <summary>Support for XPath.</summary>
    public class XPath : XPathNode
    {
        private ICollection _exprs;

        /// <summary>Constructor for XPath.</summary>
        /// <param name="exprs">XPath expressions.</param>
        public XPath(ICollection exprs)
        {
            _exprs = exprs;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for Iterator interface.</summary>
        /// <returns>Result of Iterator operation.</returns>
        public virtual Iterator Iterator()
        {
            return _exprs.ToIterator();
        }
    }
}
