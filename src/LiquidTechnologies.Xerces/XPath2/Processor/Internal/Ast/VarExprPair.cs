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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/VarExprPair.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Variable Expression Pairs.</summary>
    public class VarExprPair
    {
        private QName _var;

        private Expr _expr;

        /// <summary>Constructor for VarExprPair.</summary>
        /// <param name="var">QName variable.</param>
        /// <param name="expr">Expression.</param>
        public VarExprPair(QName var, Expr expr)
        {
            _var = var;
            _expr = expr;
        }

        /// <summary>Support for QName interface.</summary>
        /// <returns>Result of QName operation.</returns>
        public virtual QName Varname()
        {
            return _var;
        }

        /// <summary>Support for Expression interface.</summary>
        /// <returns>Result of Expr operation.</returns>
        public virtual Expr Expr()
        {
            return _expr;
        }
    }
}
