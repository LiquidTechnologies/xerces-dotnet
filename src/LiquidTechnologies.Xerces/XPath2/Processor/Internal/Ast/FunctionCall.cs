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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/FunctionCall.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Function Call support.</summary>
    public class FunctionCall : PrimaryExpr
    {
        private QName _name;

        private ICollection _args;

        /// <summary>Constructor for FunctionCall.</summary>
        /// <param name="name">QName.</param>
        /// <param name="args">Collection of arguments.</param>
        public FunctionCall(QName name, ICollection args)
        {
            _name = name;
            _args = args;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for QName interface.</summary>
        /// <returns>Result of QName operation.</returns>
        public virtual QName Name()
        {
            return _name;
        }

        /// <summary>Support for Iterator interface.</summary>
        /// <returns>Result of Iterator operation.</returns>
        public virtual Iterator Iterator()
        {
            return _args.ToIterator();
        }

        /// <summary>Support for Arity interface.</summary>
        /// <returns>Result of Arity operation.</returns>
        public virtual int Arity()
        {
            return _args.Count;
        }
    }
}
