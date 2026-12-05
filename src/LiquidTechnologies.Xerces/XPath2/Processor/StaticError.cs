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
// (org/eclipse/wst/xml/xpath2/processor/StaticError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Base class for all static errors as defined by the XPath 2.0 specification</summary>
    public class StaticError : XPathException
    {
        // errorcode specified in http://www.w3.org/2004/10/xqt-errors i fink
        private string _code;

        /// <summary>Constructor for a generic static error</summary>
        /// <param name="code">The error code as specified in XPath 2.0</param>
        /// <param name="err">Humar readable error message</param>
        public StaticError(string code, string err) : base(err)
        {

            _code = code;
        }

        /// <returns>error code which represents the error</returns>
        public virtual string Code()
        {
            return _code;
        }
    }
}
