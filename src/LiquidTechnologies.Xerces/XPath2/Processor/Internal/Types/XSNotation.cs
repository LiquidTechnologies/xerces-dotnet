/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver (STAR) bug 282223 - initial API and implementation
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSNotation.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSNotation : CtrType
    {
        private const string XS_NOTATION = "xs:NOTATION";

        public override string String_type()
        {
            return XS_NOTATION;
        }

        public override string String_value()
        {
            return null;
        }

        public override ResultSequence Constructor(ResultSequence arg)
        {
            if (arg.Empty())
                DynamicError.Throw_type_error();
            throw new DynamicError("XPST0080", "Can't Cast to NOTATION");
        }

        public override string Type_name()
        {
            return "NOTATION";
        }
    }
}
