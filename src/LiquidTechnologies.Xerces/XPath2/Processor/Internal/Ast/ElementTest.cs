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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/ElementTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Element testing.</summary>
    public class ElementTest : AttrElemTest
    {
        private bool _qmark = false;

        private AnyType anyType = null;

        /// <summary>
        /// Constructor for ElementTest. This takes in 4 inputs, Name, wildcard
        /// test(true/false), type and question mark test(true/false).
        /// </summary>
        /// <param name="name">Name of element to test.</param>
        /// <param name="wild">Wildcard test? (true/false).</param>
        /// <param name="type">Type of element to test.</param>
        /// <param name="qmark">Nilled property (true/false).</param>
        public ElementTest(QName name, bool wild, QName type, bool qmark) : base(name, wild, type)
        {

            _qmark = qmark;
        }

        /// <summary>
        /// Constructor for ElementTest. This takes in 3 inputs, Name, wildcard
        /// test(true/false)and type.
        /// </summary>
        /// <param name="name">Name of element to test.</param>
        /// <param name="wild">Wildcard test? (true/false).</param>
        /// <param name="type">Type of element to test.</param>
        public ElementTest(QName name, bool wild, QName type) : base(name, wild, type)
        {
        }

        /// <summary>
        /// Constructor for ElementTest. This takes in 2 inputs, Name, wildcard
        /// test(true/false).
        /// </summary>
        /// <param name="name">Name of element to test.</param>
        /// <param name="wild">Wildcard test? (true/false).</param>
        public ElementTest(QName name, bool wild) : base(name, wild)
        {
        }

        /// <summary>Default Constructor for ElementTest.</summary>
        public ElementTest() : base()
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Set nilled property.</summary>
        /// <returns>Result of operation.</returns>
        public virtual bool Qmark()
        {
            return _qmark;
        }

        public override AnyType CreateTestType(ResultSequence rs)
        {

            if (Name() == null && !Wild()) {
                return new ElementType();
            }

            AnyType at = rs.First();

            if (!(at is NodeType)) {
                return new ElementType();
            }

            return CreateElementType(at);
        }

        private AnyType CreateElementType(AnyType at)
        {
            anyType = new ElementType();
            NodeType nodeType = (NodeType) at;
            Node node = nodeType.Node_value();
            Document doc = null;
            if (node.NodeType == NodeConstants.DOCUMENT_NODE) {
                doc = (Document) node;
            } else {
                doc = nodeType.Node_value().OwnerDocument;
            }

            NodeList nodeList = null;
            if (!Wild()) {
                nodeList = doc.GetElementsByTagNameNS(Name().Namespace(),
                        Name().Local());
            } else {
                nodeList = new SingleItemNodeListImpl(node);
            }

            if (nodeList.Length > 0) {
                anyType = CreateElementForXSDType(nodeList);
            }
            return anyType;
        }

        private AnyType CreateElementForXSDType(NodeList nodeList)
        {
            for (int i = 0; i < nodeList.Length; i++) {
                Element element = (Element) nodeList.Item(i);
                if (Type() == null || !(element is ItemPSVI)) {
                    anyType = new ElementType(element);
                    break;
                } else {
                    ElementPSVI elempsvi = (ElementPSVI) element;
                    XSTypeDefinition typedef = elempsvi.TypeDefinition;
                    if (typedef.DerivedFrom(Type().Namespace(), Type().Local(),
                            DerviationTypes)) {
                        anyType = new ElementType(element);
                        break;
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
                return typeof(ElementType);
            }
        }

        private class SingleItemNodeListImpl : NodeList
        {
            private Node node;

            public SingleItemNodeListImpl(Node node)
            {
                this.node = node;
            }

            public virtual Node Item(int index)
            {
                return node;
            }

            public virtual int Length
            {
                get
                {
                    if (node != null) {
                        return 1;
                    } else {
                        return 0;
                    }
                }
            }
        }
    }
}
