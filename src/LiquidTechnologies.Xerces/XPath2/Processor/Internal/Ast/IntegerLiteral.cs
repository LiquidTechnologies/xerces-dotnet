/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274805 - improvements to xs:integer data type 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/IntegerLiteral.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// The value of a numeric literal containing no "." anad no e or E character is
    /// an atomic value of type xs:integer
    /// </summary>
    public class IntegerLiteral : NumericLiteral
    {
        private XSInteger _value;

        /// <summary>Constructor for IntegerLiteral</summary>
        /// <param name="i">integer value</param>
        public IntegerLiteral(BigInteger i)
        {
            _value = new XSInteger(i);
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <returns>xs:integer value</returns>
        public virtual XSInteger Value()
        {
            return _value;
        }
    }
}
