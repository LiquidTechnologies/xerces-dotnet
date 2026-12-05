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
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticNameError.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Error caused by static name.</summary>
    public class StaticNameError : StaticError
    {
        public const string NAME_NOT_FOUND = "XPST0008";

        public const string PREFIX_NOT_FOUND = "XPST0081";

        /// <summary>Constructor for static name error</summary>
        /// <param name="code">is the code.</param>
        /// <param name="reason">is the reason for the error.</param>
        public StaticNameError(string code, string reason) : base(code, reason)
        {
        }

        /// <summary>Constructor for static name error</summary>
        /// <param name="reason">is the reason for the error.</param>
        public StaticNameError(string reason) : this(NAME_NOT_FOUND, reason)
        {
        }
    }
}
