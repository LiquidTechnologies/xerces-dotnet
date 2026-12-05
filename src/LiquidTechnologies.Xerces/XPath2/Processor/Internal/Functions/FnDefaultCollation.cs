/*******************************************************************************
 * Copyright (c) 2009, 2010 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver (STAR) - initial API and implementation
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moeller - bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnDefaultCollation.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Summary: Returns the value of the default collation property from the static
    /// context. Components of the static context are discussed in Section C.1 Static
    /// Context Components.
    ///
    ///
    ///
    /// Note:
    ///
    ///
    ///
    /// The default collation property can never be undefined. If it is not
    /// explicitly defined, a system defined default can be invoked. If this is not
    /// provided, the Unicode code point collation
    /// (http://www.w3.org/2005/xpath-functions/collation/codepoint) is used.
    ///
    /// </summary>
    public class FnDefaultCollation : Function
    {
        public FnDefaultCollation() : base(new QName("default-collation"), 0)
        {
        }

        public override ResultSequence Evaluate(ICollection args)
        {
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());
            ResultSequence rs = ResultSequenceFactory.Create_new();
            rs.Add(new XSString(Dynamic_context().Default_collation_name()));
            return rs;
        }
    }
}
