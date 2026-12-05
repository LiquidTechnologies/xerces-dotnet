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
// (org/eclipse/wst/xml/xpath2/processor/internal/types/CtrType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the CtrType datatype</summary>
    public abstract class CtrType : AnyAtomicType
    {
        // used for constructor functions
        // arg is either empty sequence, or 1 anyatomictype
        /// <summary>Used for constructor function.</summary>
        /// <param name="arg">Either an empty sequence or 1 atomic type</param>
        /// <returns>The resulting ResultSequence</returns>
        public abstract ResultSequence Constructor(ResultSequence arg);

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>String representation of the datatype's name</returns>
        public abstract string Type_name();
    }
}
