/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 273763 - correct error codes 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/XPathParserException.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>This exception is thrown if there is a problem with the XPath parser.</summary>
    public class XPathParserException : StaticError
    {
        /// <summary>The type of exception.</summary>
        public const string INVALID_XPATH_EXPRESSION = "XPST0003";

        /// <summary>Constructor for XPathParserException.</summary>
        /// <param name="reason">is the reason why the exception has been thrown.</param>
        public XPathParserException(string reason) : base(INVALID_XPATH_EXPRESSION, reason)
        {
        }
    }
}
