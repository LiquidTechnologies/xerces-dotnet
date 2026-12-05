/*******************************************************************************
 * Copyright (c) 2009 Jesper Moller, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Moller - initial API and implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/CollationProvider.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Service provider interface for looking up collations from within the dynamic context.</summary>
    public interface CollationProvider
    {
        /// <summary>
        /// Gets the named collator. W3C does not define collation names (yet?) so we are constrained to using an
        /// implementation-defined naming scheme.
        /// </summary>
        /// <param name="name">A URI designating the collation to use</param>
        /// <returns>The collation to use, or null if no such collation exists by this provider</returns>
        Comparator Get_collation(string name);
    }
}
