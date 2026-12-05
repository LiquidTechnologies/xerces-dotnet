/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     David Carver - bug 298535 - Attribute instance of improvements 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/PITest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Processing Instruction support.</summary>
    public class PITest : KindTest
    {
        private string _arg;

        /// <summary>Constructor for PITest.</summary>
        /// <param name="arg">instruction argument.</param>
        public PITest(string arg)
        {
            _arg = arg;
        }

        /// <summary>Default Constructor for PITest.</summary>
        public PITest() : this(null)
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for String arguments.</summary>
        /// <returns>Result of String operation.</returns>
        public virtual string Arg()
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
            // TODO Auto-generated method stub
            return null;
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
                return typeof(PIType);
            }
        }
    }
}
