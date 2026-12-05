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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnStaticBaseUri.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the value of the base-uri property from the static context. If the
    /// base-uri property is undefined, the empty sequence is returned. Components of
    /// the static context are discussed in Section C.1 Static Context Components in
    /// the specification.
    /// </summary>
    public class FnStaticBaseUri : Function
    {
        /// <summary>Constructor for FnStaticBaseUri.</summary>
        public FnStaticBaseUri() : base(new QName("static-base-uri"), 0)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Static_base_uri(args, Static_context());
        }

        /// <summary>Static-base-Uri operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="sc">Result of static context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:static-base-uri operation.</returns>
        public static ResultSequence Static_base_uri(ICollection args, StaticContext sc)
        {
            JavaAssert.Assert(args.Count == 0);
            JavaAssert.Assert(sc != null);

            // make a copy prolly
            return ResultSequenceFactory.Create_new(sc.Base_uri());
        }
    }
}
