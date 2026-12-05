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
// (org/eclipse/wst/xml/xpath2/processor/internal/XPathError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>This error is thrown when there is a problem with an XPath exception.</summary>
    public class XPathError : Exception
    {
        private string _reason;

        /// <summary>Constructor for XPathError</summary>
        /// <param name="reason">Is the reason why the error has been thrown.</param>
        public XPathError(string reason)
        {
            _reason = reason;
        }

        /// <summary>The reason why the error has been thrown.</summary>
        /// <returns>the reason why the error has been throw.</returns>
        public virtual string Reason()
        {
            return _reason;
        }
    }
}
