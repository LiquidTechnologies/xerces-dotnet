/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moller  - bug 290337 - Revisit use of ICU
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/XPathException.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>This exception is thrown when there is a problem with an XPath exception.</summary>
    public class XPathException : Exception
    {
        private string _reason;

        /// <summary>Constructor for XPathException</summary>
        /// <param name="reason">Is the reason why the exception has been thrown.</param>
        public XPathException(string reason)
        {
            _reason = reason;
        }

        /// <summary>The reason why the exception has been thrown.</summary>
        /// <returns>the reason why the exception has been throw.</returns>
        public virtual string Reason()
        {
            return _reason;
        }

        public override string Message
        {
            get
            {
                return _reason;
            }
        }
    }
}
