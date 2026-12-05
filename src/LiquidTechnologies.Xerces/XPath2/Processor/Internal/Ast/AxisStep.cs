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
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/AxisStep.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// Class for AxisStep, this generates a sequence of zero or more nodes. These
    /// nodes are always returned in Document Order. This can be Forward Step or
    /// Reverse Step.
    /// </summary>
    public class AxisStep : StepExpr
    {
        private Step _step;

        private ICollection _exprs;

        /// <summary>Constructor for AxisStep.</summary>
        /// <param name="step">Defines forward/reverse step.</param>
        /// <param name="exprs">Collection of xpath expressions.</param>
        public AxisStep(Step step, ICollection exprs)
        {
            _step = step;
            _exprs = exprs;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Advances to next step.</summary>
        /// <returns>Previous step.</returns>
        public virtual Step Step()
        {
            return _step;
        }

        /// <summary>Set the step direction.</summary>
        public virtual void Set_step(Step s)
        {
            _step = s;
        }

        /// <summary>Interator.</summary>
        /// <returns>Iterated expressions.</returns>
        public virtual Iterator Iterator()
        {
            return _exprs.ToIterator();
        }

        /// <summary>Determines size of expressions.</summary>
        /// <returns>Size of expressions.</returns>
        public virtual int Predicate_count()
        {
            return _exprs.Count;
        }
    }
}
