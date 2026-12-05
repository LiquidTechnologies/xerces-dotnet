/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/ItemType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Item node type.</summary>
    public class ItemType : XPathNode
    {
        /// <summary>Set internal value for ITEM.</summary>
        public const int ITEM = 0;

        /// <summary>Set internal value for QNAME.</summary>
        public const int QNAME = 1;

        /// <summary>Set internal value for KINDTEST.</summary>
        public const int KINDTEST = 2;

        private int _type;

        private QName _qname;

        private KindTest _ktest;

        // XXX: polymorphism
        /// <summary>Constructor for ItemType.</summary>
        /// <param name="type">Type.</param>
        /// <param name="value">Object value.</param>
        public ItemType(int type, object value)
        {
            _qname = null;
            _ktest = null;

            _type = type;

            switch (type) {
            case QNAME:
                _qname = (QName) value;
                break;
            case KINDTEST:
                _ktest = (KindTest) value;
                break;
            }
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for Type interface.</summary>
        /// <returns>Result of Type operation.</returns>
        public virtual int Type()
        {
            return _type;
        }

        /// <summary>Support for QName interface.</summary>
        /// <returns>Result of QName operation.</returns>
        public virtual QName Qname()
        {
            return _qname;
        }

        /// <summary>Support KindTest interface.</summary>
        /// <returns>Result of KindTest operation.</returns>
        public virtual KindTest Kind_test()
        {
            return _ktest;
        }
    }
}
