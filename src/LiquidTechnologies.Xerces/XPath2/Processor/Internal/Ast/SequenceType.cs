/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moller  - bug 312191 - instance of test fails with partial matches
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/SequenceType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Sequence type.</summary>
    public class SequenceType : XPathNode
    {
        /// <summary>Set internal value for EMPTY.</summary>
        public const int EMPTY = 0;

        /// <summary>Set internal value for NONE.</summary>
        public const int NONE = 1;

        /// <summary>Set internal value for QUESTION.</summary>
        public const int QUESTION = 2;

        /// <summary>Set internal value for STAR.</summary>
        public const int STAR = 3;

        /// <summary>Set internal value for PLUS.</summary>
        public const int PLUS = 4;

        private int _occ;

        private ItemType _it;

        /// <summary>Constructor for SequenceType.</summary>
        /// <param name="occ">Occurence.</param>
        /// <param name="it">Item type.</param>
        public SequenceType(int occ, ItemType it)
        {
            _occ = occ;
            _it = it;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Get occurence of item.</summary>
        /// <returns>Result from Int operation.</returns>
        public virtual int Occurrence()
        {
            return _occ;
        }

        /// <summary>Support for ItemType interface.</summary>
        /// <returns>Result of ItemType operation.</returns>
        public virtual ItemType Item_type()
        {
            return _it;
        }

        public virtual bool IsLengthValid(int length)
        {
            switch (Occurrence()) {
            case EMPTY: return length == 0;
            case NONE: return length == 1;
            case QUESTION: return length <= 1;
            case STAR: return true;
            case PLUS: return length >= 1;
            default:
                JavaAssert.Assert(false);
                return false;
            }
        }
    }
}
