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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/UnExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Unary expressions.</summary>
    public abstract class UnExpr : Expr
    {
        private Expr _arg;

        /// <summary>Constructor for UnExpr.</summary>
        /// <param name="arg">expression.</param>
        public UnExpr(Expr arg)
        {
            _arg = arg;
        }

        /// <summary>Support for Expression interface.</summary>
        /// <returns>Result of Expr operation.</returns>
        public virtual Expr Arg()
        {
            return _arg;
        }
    }
}
