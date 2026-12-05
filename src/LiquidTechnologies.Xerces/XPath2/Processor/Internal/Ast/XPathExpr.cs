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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/XPathExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Path expression walks tries to walk the path specified in its argument</summary>
    public class XPathExpr : Expr
    {
        private int _slashes;

        private StepExpr _expr;

        // single linked list
        private XPathExpr _next;

        /// <param name="slashes">is copied to _slashes</param>
        /// <param name="expr">is copied to _expr _next is made null as a result.</param>
        public XPathExpr(int slashes, StepExpr expr)
        {
            _slashes = slashes;
            _expr = expr;
            _next = null;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        // XXX: keep ref to last
        /// <summary>Add to tail of path</summary>
        public virtual void Add_tail(int slashes, StepExpr expr)
        {
            XPathExpr last = this;
            XPathExpr next = _next;

            while (next != null) {
                last = next;
                next = last.Next();
            }

            XPathExpr item = new XPathExpr(slashes, expr);
            last.Set_next(item);
        }

        /// <param name="count">is copied to _slashes</param>
        public virtual void Set_slashes(int count)
        {
            _slashes = count;
        }

        /// <returns>XPath expression _next</returns>
        public virtual XPathExpr Next()
        {
            return _next;
        }

        /// <summary>an XPath expression, n is copied to _next</summary>
        public virtual void Set_next(XPathExpr n)
        {
            _next = n;
        }

        /// <returns>Step expression _expr</returns>
        public virtual StepExpr Expr()
        {
            return _expr;
        }

        /// <returns>int _slashes</returns>
        public virtual int Slashes()
        {
            return _slashes;
        }
    }
}
