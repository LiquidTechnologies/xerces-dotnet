/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Jesper Moller- bug 275610 - Avoid big time and memory overhead for externals
 *     David Carver  - bug 281186 - implementation of fn:id and fn:idref
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/TextType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the TextType datatype</summary>
    public class TextType : NodeType
    {
        private const string TEXT = "text";

        private Text _value;

        /// <summary>Initialises using the supplied parameters</summary>
        /// <param name="v">The value of the TextType node</param>
        public TextType(Text v) : base(v)
        {

            _value = v;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"text" which is the datatype's name</returns>
        public override string String_type()
        {
            return TEXT;
        }

        /// <summary>Retrieves a String representation of the actual value stored</summary>
        /// <returns>String representation of the actual value stored</returns>
        public override string String_value()
        {
            return _value.NodeValue;
        }

        /// <summary>Creates a new ResultSequence consisting of the Text value stored</summary>
        /// <returns>New ResultSequence consisting of the Text value stored</returns>
        public override ResultSequence Typed_value()
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(new XSUntypedAtomic(_value.Data));

            return rs;
        }

        /// <summary>Unsupported method for this nodetype.</summary>
        /// <returns>null (no user defined name for this node gets defined)</returns>
        public override QName Node_name()
        {
            return null;
        }

        /// <summary>Will always return false;</summary>
        public override bool IsID
        {
            get
            {

                return false;
            }
        }

        public override bool IsIDREF
        {
            get
            {
                return false;
            }
        }
    }
}
