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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/AttrElemTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Xs;
using XSConstants = LiquidTechnologies.Xerces.Xs.XSConstants;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Common base class for Attribute and Element tests.</summary>
    public abstract class AttrElemTest : KindTest
    {
        private QName _name;

        private QName _type;

        // may be null
        private bool _wild;

        // use wild qname ?
        /// <summary>
        /// Constructor for Attribute and Element tests. This takes in 3 inputs,
        /// Name, wildcard test(true/false) and type.
        /// </summary>
        /// <param name="name">QName.</param>
        /// <param name="wild">Wildcard test? True/False.</param>
        /// <param name="type">QName type.</param>
        public AttrElemTest(QName name, bool wild, QName type)
        {
            _name = name;
            _wild = wild;
            _type = type;
        }

        /// <summary>
        /// Constructor for Attribute and Element tests. This takes in 2 inputs, Name
        /// and wildcard test(true/false).
        /// </summary>
        /// <param name="name">QName.</param>
        /// <param name="wild">Wildcard test? True/False.</param>
        public AttrElemTest(QName name, bool wild) : this(name, wild, null)
        {
        }

        /// <summary>
        /// Default Constructor for Attribute and Element tests. This takes in no
        /// inputs.
        /// </summary>
        public AttrElemTest() : this(null, false)
        {
        }

        /// <summary>Support for wildcard test.</summary>
        /// <returns>Result of wildcard test.</returns>
        public virtual bool Wild()
        {
            return _wild;
        }

        /// <summary>Support for name test.</summary>
        /// <returns>Result of name test.</returns>
        public override QName Name()
        {
            return _name;
        }

        /// <summary>Support for type test.</summary>
        /// <returns>Result of type test.</returns>
        public virtual QName Type()
        {
            return _type;
        }

        protected internal virtual short DerviationTypes
        {
            get
            {
                return XSConstants.DERIVATION_LIST | XSConstants.DERIVATION_EXTENSION
                        | XSConstants.DERIVATION_RESTRICTION
                        | XSConstants.DERIVATION_SUBSTITUTION;
            }
        }
    }
}
