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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/StringLiteral.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// The value of a string literal is an atomic value whose type is xs:string and
    /// whose value is the string denoted by the characters between the delimiting
    /// apostrophes or quotation marks. If the literal is delimited by apostrophes,
    /// two adjacent apostrophes within the literal are interpreted as a single
    /// apostrophe. Similarly, if the literal is delimited by quotation marks, two
    /// adjacent quotation marks within the literal are interpreted as one quotation
    /// mark
    /// </summary>
    public class StringLiteral : Literal
    {
        private XSString _value;

        /// <summary>Constructor for StringLiteral</summary>
        /// <param name="value">string value</param>
        public StringLiteral(string value)
        {
            _value = new XSString(value);
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <returns>string value</returns>
        public virtual string String()
        {
            return _value.Value();
        }

        /// <returns>xs:string value</returns>
        public virtual XSString Value()
        {
            return _value;
        }
    }
}
