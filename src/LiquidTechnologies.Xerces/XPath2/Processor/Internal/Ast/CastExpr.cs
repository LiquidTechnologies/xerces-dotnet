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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/CastExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// A class that creates a new value of a specific type based on an existing
    /// value. A cast expression takes two operands: an input expression and a target
    /// type. The type of the input expression is called the input type. The target
    /// type must be a named atomic type, represented by a QName, optionally followed
    /// by the occurrence indicator ? if an empty sequence is permitted. If the
    /// target type has no namespace prefix, it is considered to be in the default
    /// element/type namespace.
    /// </summary>
    public class CastExpr : BinExpr
    {
        /// <summary>Constructor for CastExpr.</summary>
        /// <param name="l">input xpath expression/variable.</param>
        /// <param name="r">SingleType to cast l to.</param>
        public CastExpr(Expr l, SingleType r) : base(l, r)
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }
    }
}
