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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/QuantifiedExpr.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Quantified expressions.</summary>
    public class QuantifiedExpr : Expr
    {
        /// <summary>Set internal value for SOME.</summary>
        public const int SOME = 0;

        /// <summary>Set internal value for ALL.</summary>
        public const int ALL = 1;

        private ICollection _var_expr_pairs;

        private Expr _return;

        private int _type;

        /// <summary>Constructor for QuantifiedExpr.</summary>
        /// <param name="type">Type (0 for SOME, 1 for ALL).</param>
        /// <param name="varexp">Expressions.</param>
        /// <param name="ret">Returned expression.</param>
        public QuantifiedExpr(int type, ICollection varexp, Expr ret)
        {
            _type = type;
            _var_expr_pairs = varexp;
            _return = ret;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for Integer interface.</summary>
        /// <returns>Result of Int operation.</returns>
        public virtual int Type()
        {
            return _type;
        }

        /// <summary>Support for Iterator inteface.</summary>
        /// <returns>Result of Iterator operation.</returns>
        public virtual Iterator Iterator()
        {
            return _var_expr_pairs.ToIterator();
        }

        /// <summary>Support for Expression interface.</summary>
        /// <returns>Result of Expr operation.</returns>
        public virtual Expr Expr()
        {
            return _return;
        }

        /// <summary>Set next expression.</summary>
        /// <param name="e">Expression.</param>
        public virtual void Set_expr(Expr e)
        {
            _return = e;
        }

        // used for normalization... basically just keep a "simple for"... no
        // pairs... collection will always have 1 element
        /// <summary>Normalization of expression pairs.</summary>
        public virtual void Truncate_pairs()
        {
            bool first = true;

            for (Iterator i = _var_expr_pairs.ToIterator(); i.HasNext();) {
                i.Next();
                if (!first)
                    i.Remove();

                first = false;
            }
        }

        /// <summary>Support for Collection interface.</summary>
        /// <returns>Expression pairs.</returns>
        public virtual ICollection Ve_pairs()
        {
            return _var_expr_pairs;
        }
    }
}
