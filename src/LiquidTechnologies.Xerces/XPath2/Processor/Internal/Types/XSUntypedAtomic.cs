/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver - bug 262765 - corrected implementation of XSUntypedAtomic 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSUntypedAtomic.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>
    /// A representation of the UntypedAtomic datatype which is used to represent
    /// untyped atomic nodes.
    /// </summary>
    public class XSUntypedAtomic : CtrType
    {
        private const string XS_UNTYPED_ATOMIC = "xs:untypedAtomic";

        private string _value;

        public XSUntypedAtomic() : this(null)
        {
        }

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">
        /// The String representation of the value of the untyped atomic
        ///            node
        /// </param>
        public XSUntypedAtomic(string x)
        {
            _value = x;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:untypedAtomic" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_UNTYPED_ATOMIC;
        }

        /// <summary>
        /// Retrieves a String representation of the value of this untyped atomic
        /// node
        /// </summary>
        /// <returns>String representation of the value of this untyped atomic node</returns>
        public override string String_value()
        {
            return _value;
        }

        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();

            rs.Add(new XSUntypedAtomic(aat.String_value()));

            return rs;
        }

        public override string Type_name()
        {
            return "untypedAtomic";
        }
    }
}
