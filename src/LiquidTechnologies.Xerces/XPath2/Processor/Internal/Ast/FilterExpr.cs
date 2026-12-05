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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/FilterExpr.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// A filter expression consists simply of a primary expression followed by zero
    /// or more predicates. The result of the filter expression consists of all the
    /// items returned by the primary expression for which all the predicates are
    /// true. If no predicates are specified, the result is simply the result of the
    /// primary expression. This result may contain nodes, atomic values, or any
    /// combination of these. The ordering of the items returned by a filter
    /// expression is the same as their order in the result of the primary
    /// expression. Context positions are assigned to items based on their ordinal
    /// position in the result sequence. The first context position is 1.
    /// </summary>
    public class FilterExpr : StepExpr
    {
        private PrimaryExpr _pexpr;

        private ICollection _exprs;

        /// <summary>Constructor of FilterExpr.</summary>
        /// <param name="pexpr">is copied to _pexpr.</param>
        /// <param name="exprs">is copied to _exprs.</param>
        public FilterExpr(PrimaryExpr pexpr, ICollection exprs)
        {
            _pexpr = pexpr;
            _exprs = exprs;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Get the primary expression.</summary>
        /// <returns>The primary expression.</returns>
        public virtual PrimaryExpr Primary()
        {
            return _pexpr;
        }

        /// <summary>Get the next predicate.</summary>
        /// <returns>The next predicate.</returns>
        public virtual Iterator Iterator()
        {
            return _exprs.ToIterator();
        }

        /// <summary>Set a new primary expression.</summary>
        /// <param name="e">is set as the new primary expression.</param>
        public virtual void Set_primary(PrimaryExpr e)
        {
            _pexpr = e;
        }

        /// <summary>Count the number of predicates.</summary>
        /// <returns>The size of the collection of predicates.</returns>
        public virtual int Predicate_count()
        {
            return _exprs.Count;
        }
    }
}
