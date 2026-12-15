/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moller - Documented namespace awareness
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DOMLoader.java, xercesj/xpath20 commit be006f92).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>The DOM loader loads the XML document.</summary>
    public interface DOMLoader
    {
        /// <summary>The DOM loader loads the XML docuemnt</summary>
        /// <param name="in">is the input stream.</param>
        /// <exception cref="DOMLoaderException">DOM loader exception.</exception>
        /// <returns>The loaded document. The document is always loaded as namespace-aware</returns>
        Document Load(Stream @in);

        // XXX: default is false ?! [document it ?]
        /// <summary>Set validating boolean.</summary>
        /// <param name="val">is the validating boolean.</param>
        void Set_validating(bool val);
    }
}
