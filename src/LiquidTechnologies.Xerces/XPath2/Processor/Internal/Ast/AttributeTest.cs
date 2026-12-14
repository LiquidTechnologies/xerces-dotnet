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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/AttributeTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class used to match an attribute node by its name and/or type.</summary>
    public class AttributeTest : AttrElemTest
    {
        private AnyType anyType = null;

        /// <summary>
        /// Constructor for AttributeTest. This one takes in 3 inputs, Name, wildcard
        /// test(true/false) and type.
        /// </summary>
        /// <param name="name">QName.</param>
        /// <param name="wild">Wildcard test, True/False.</param>
        /// <param name="type">QName type.</param>
        public AttributeTest(QName name, bool wild, QName type) : base(name, wild, type)
        {
        }

        /// <summary>
        /// Constructor for AttributeTest. This one takes in 2 inputs, Name and
        /// wildcard test(true/false).
        /// </summary>
        /// <param name="name">QName.</param>
        /// <param name="wild">Wildcard test, True/False.</param>
        public AttributeTest(QName name, bool wild) : base(name, wild)
        {
        }

        /// <summary>Default Constructor for AttributeTest.</summary>
        public AttributeTest() : base()
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        public override AnyType CreateTestType(ResultSequence rs)
        {
            if (Name() == null && !Wild()) {
                return new AttrType();
            }

            AnyType at = rs.First();

            if (!(at is NodeType)) {
                return new AttrType();
            }

            return CreateAttrType(at);
        }

        private AnyType CreateAttrType(AnyType at)
        {
            anyType = new AttrType();
            NodeType nodeType = (NodeType) at;
            Node node = nodeType.Node_value();
            if (node == null) {
                return anyType;
            }

            string nodeName = node.LocalName;

            if (Wild()) {
                if (Type() != null) {
                    anyType = CreateAttrForXSDType(node);
                }
            } else if (nodeName.Equals(Name().Local(), StringComparison.Ordinal)) {
                if (Type() != null) {
                    anyType = CreateAttrForXSDType(node);
                } else {
                    anyType = new AttrType((Attr) node);
                }
            }
            return anyType;
        }

        private AnyType CreateAttrForXSDType(Node node)
        {
            Attr attr = (Attr) node;
            if (!(attr is ItemPSVI)) {
                anyType = new AttrType(attr);
            } else {
                AttributePSVI elempsvi = (AttributePSVI) attr;
                XSTypeDefinition typedef = elempsvi.TypeDefinition;
                if (typedef != null) {
                    if (typedef.DerivedFrom(Type().Namespace(), Type().Local(),
                            DerviationTypes)) {
                        anyType = new AttrType(attr);
                    }
                }
            }
            return anyType;
        }

        public override bool IsWild
        {
            get
            {
                return Wild();
            }
        }

        public override Type XDMClassType
        {
            get
            {
                return typeof(AttrType);
            }
        }
    }
}
