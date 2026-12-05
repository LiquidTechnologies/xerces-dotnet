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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/SchemaAttrTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Schema Attribute test.</summary>
    public class SchemaAttrTest : KindTest
    {
        private QName _arg;

        /// <summary>Constructor for SchemaAttrTest.</summary>
        /// <param name="arg">QName argument.</param>
        public SchemaAttrTest(QName arg)
        {
            _arg = arg;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for QName interface.</summary>
        /// <returns>Result of QName operation.</returns>
        public virtual QName Arg()
        {
            return _arg;
        }

        public override AnyType CreateTestType(ResultSequence rs)
        {
            // TODO Auto-generated method stub
            return null;
        }

        public override QName Name()
        {
            return _arg;
        }

        public override bool IsWild
        {
            get
            {
                return false;
            }
        }

        public override Type XDMClassType
        {
            get
            {
                // TODO Auto-generated method stub
                return null;
            }
        }
    }
}
