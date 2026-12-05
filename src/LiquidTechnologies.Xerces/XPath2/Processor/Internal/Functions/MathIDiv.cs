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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/MathIDiv.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Support for Mathematical Integer Division.</summary>
    public interface MathIDiv
    {
        /// <summary>Integer Division operation.</summary>
        /// <param name="arg">input argument.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        ResultSequence Idiv(ResultSequence arg);
    }
}
