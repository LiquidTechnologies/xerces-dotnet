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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/SingleType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Single types.</summary>
    public class SingleType : XPathNode
    {
        private QName _type;

        private bool _qmark;

        /// <summary>Constructor for SingleType.</summary>
        /// <param name="type">QName type.</param>
        /// <param name="qmark">optional type? (true/false).</param>
        public SingleType(QName type, bool qmark)
        {
            _type = type;
            _qmark = qmark;
        }

        /// <summary>Default Constructor for SingleType.</summary>
        public SingleType(QName type) : this(type, false)
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Set optional type.</summary>
        /// <returns>optional type value.</returns>
        public virtual bool Qmark()
        {
            return _qmark;
        }

        /// <summary>Support for QName interface.</summary>
        /// <returns>Result of QName operation.</returns>
        public virtual QName Type()
        {
            return _type;
        }
    }
}
