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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/ReverseStep.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Reverse stepping support for Step operations.</summary>
    public class ReverseStep : Step
    {
        /// <summary>Set internal value for PARENT.</summary>
        public const int PARENT = 0;

        /// <summary>Set internal value for ANCESTOR.</summary>
        public const int ANCESTOR = 1;

        /// <summary>Set internal value for PRECEDING_SIBLING.</summary>
        public const int PRECEDING_SIBLING = 2;

        /// <summary>Set internal value for PRECEDING.</summary>
        public const int PRECEDING = 3;

        /// <summary>Set internal value for ANCESTOR_OR_SELF.</summary>
        public const int ANCESTOR_OR_SELF = 4;

        /// <summary>Set internal value for DOTDOT.</summary>
        public const int DOTDOT = 5;

        private int _axis;

        private ReverseAxis _iterator;

        private void Update_iterator()
        {
            switch (_axis) {
            case PARENT:
                _iterator = new ParentAxis();
                break;
            case ANCESTOR:
                _iterator = new AncestorAxis();
                break;

            case PRECEDING_SIBLING:
                _iterator = new PrecedingSiblingAxis();
                break;

            case PRECEDING:
                _iterator = new PrecedingAxis();
                break;

            case ANCESTOR_OR_SELF:
                _iterator = new AncestorOrSelfAxis();
                break;

            case DOTDOT:
                _iterator = null;
                break;

            default:
                JavaAssert.Assert(false);
                break; // PORT: Java falls out of the switch
            }
        }

        /// <summary>Constructor for ReverseStep.</summary>
        /// <param name="axis">Axis number.</param>
        /// <param name="node_test">Node test.</param>
        public ReverseStep(int axis, NodeTest node_test) : base(node_test)
        {


            _axis = axis;
            Update_iterator();
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for Axis interface.</summary>
        /// <returns>Result of Axis operation.</returns>
        public virtual int Axis()
        {
            return _axis;
        }

        /// <summary>Support for Iterator interface.</summary>
        /// <returns>Result of Iterator operation.</returns>
        public virtual ReverseAxis Iterator()
        {
            return _iterator;
        }
    }
}
