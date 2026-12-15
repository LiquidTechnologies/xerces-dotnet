/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Jesper Moller - bug 275610 - Avoid big time and memory overhead for externals
 *     David Carver  - bug 281186 - implementation of fn:id and fn:idref
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/CommentType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the CommentType datatype</summary>
    public class CommentType : NodeType
    {
        private const string COMMENT = "comment";

        private Comment _value;

        /// <summary>Initialise according to the supplied parameters</summary>
        /// <param name="v">The comment being represented</param>
        public CommentType(Comment v) : base(v)
        {

            _value = v;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"comment" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return COMMENT;
        }

        /// <summary>Retrieves a String representation of the comment being stored</summary>
        /// <returns>String representation of the comment being stored</returns>
        public override string String_value()
        {
            return _value.NodeValue;
        }

        /// <summary>Creates a new ResultSequence consisting of the comment stored</summary>
        /// <returns>New ResultSequence consisting of the comment stored</returns>
        public override ResultSequence Typed_value()
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(new XSString(_value.Data));

            return rs;
        }

        /// <summary>Unsupported method for this node.</summary>
        /// <returns>null</returns>
        public override QName Node_name()
        {
            return null;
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
