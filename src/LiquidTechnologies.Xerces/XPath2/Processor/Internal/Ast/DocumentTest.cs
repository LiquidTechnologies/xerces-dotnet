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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/DocumentTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Document testing.</summary>
    public class DocumentTest : KindTest
    {
        /// <summary>Set internal value for NONE.</summary>
        public const int NONE = 0;

        /// <summary>Set internal value for ELEMENT.</summary>
        public const int ELEMENT = 1;

        /// <summary>Set internal value for SCHEMA_ELEMENT.</summary>
        public const int SCHEMA_ELEMENT = 2;

        // XXX: polymorphism
        private int _type;

        private AttrElemTest _etest;

        private SchemaElemTest _schema_etest;

        /// <summary>Constructor for DocumentTest.</summary>
        /// <param name="type">Type of element to test.</param>
        /// <param name="arg">xpath object to test.</param>
        public DocumentTest(int type, object arg)
        {
            _etest = null;
            _schema_etest = null;

            _type = type;
            switch (_type) {
            case ELEMENT:
                _etest = (AttrElemTest) arg;
                break;
            case SCHEMA_ELEMENT:
                _schema_etest = (SchemaElemTest) arg;
                break;
            }
        }

        /// <summary>Default Constructor for DocumentTest.</summary>
        public DocumentTest() : this(NONE, null)
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Get test type.</summary>
        /// <returns>Type of test.</returns>
        public virtual int Type()
        {
            return _type;
        }

        /// <summary>Element test.</summary>
        /// <returns>Element test.</returns>
        public virtual AttrElemTest Elem_test()
        {
            return _etest;
        }

        /// <summary>Schema element test.</summary>
        /// <returns>Schema element test.</returns>
        public virtual SchemaElemTest Schema_elem_test()
        {
            return _schema_etest;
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
                return typeof(DocType);
            }
        }
    }
}
