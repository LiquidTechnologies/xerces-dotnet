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
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticNsNameError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Static namespace name error class.</summary>
    public class StaticNsNameError : StaticNameError
    {
        public StaticNsNameError(string reason) : base(PREFIX_NOT_FOUND, reason)
        {
        }

        /// <summary>Constructor.</summary>
        /// <param name="pref">is the unknown prefix.</param>
        /// <returns>the error.</returns>
        public static StaticNsNameError Unknown_prefix(string pref)
        {
            string error = "Unknown prefix";

            if (pref != null)
                error += ": " + pref;
            error += ".";

            return new StaticNsNameError(error);
        }
    }
}
