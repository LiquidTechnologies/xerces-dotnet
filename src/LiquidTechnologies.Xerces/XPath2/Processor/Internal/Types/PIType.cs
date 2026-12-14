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
// (org/eclipse/wst/xml/xpath2/processor/internal/types/PIType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the ProcessingInstruction datatype</summary>
    public class PIType : NodeType
    {
        private const string PROCESSING_INSTRUCTION = "processing instruction";

        private ProcessingInstruction _value;

        /// <summary>Initialises according to the supplied parameters</summary>
        /// <param name="v">The processing instruction this node represents</param>
        /// <param name="doc_order">The document order</param>
        public PIType(ProcessingInstruction v) : base(v)
        {

            _value = v;
        }

        /// <summary>Retrieves the actual processing instruction this node represents</summary>
        /// <returns>Actual processing instruction this node represents</returns>
        public virtual ProcessingInstruction Value()
        {
            return _value;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"processing-instruction" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return PROCESSING_INSTRUCTION;
        }

        /// <summary>
        /// Retrieves a String representation of the actual processing instruction
        /// stored
        /// </summary>
        /// <returns>String representation of the actual processing instruction stored</returns>
        public override string String_value()
        {
            return _value.Data;
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the processing instruction
        /// stored
        /// </summary>
        /// <returns>
        /// New ResultSequence consisting of the processing instruction
        ///         stored
        /// </returns>
        public override ResultSequence Typed_value()
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(new XSString(String_value()));

            return rs;
        }

        /// <summary>Constructs the node's name</summary>
        /// <returns>A QName representation of the node's name</returns>
        public override QName Node_name()
        {
            QName name = new QName(null, _value.Target);

            name.Set_namespace(null);

            return name;
        }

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
