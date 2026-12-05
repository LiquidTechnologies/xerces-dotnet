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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/IfExpr.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for IF expressions.</summary>
    public class IfExpr : Expr
    {
        private ICollection _exprs;

        private Expr _then;

        private Expr _else;

        /// <summary>Constructor for IfExpr.</summary>
        /// <param name="exps">Condition expressions.</param>
        /// <param name="t">If true expressions.</param>
        /// <param name="e">If false/else expressions.</param>
        public IfExpr(ICollection exps, Expr t, Expr e)
        {
            _exprs = exps;
            _then = t;
            _else = e;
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

        /// <summary>Support for Expression interface.</summary>
        /// <returns>Result of Expr operation.</returns>
        public virtual Expr Then_clause()
        {
            return _then;
        }

        /// <summary>Support for Expression interface.</summary>
        /// <returns>Result of Expr operation.</returns>
        public virtual Expr Else_clause()
        {
            return _else;
        }
    }
}
