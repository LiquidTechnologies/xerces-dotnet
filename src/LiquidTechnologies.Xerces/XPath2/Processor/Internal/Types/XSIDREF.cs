/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver (STAR) bug 228223 - initial API and implementation
 *     Mukul Gandhi - bug 334842 - improving support for the data types Name, NCName, ENTITY, 
 *                                 ID, IDREF and NMTOKEN.
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSIDREF.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSIDREF : XSNCName
    {
        private const string XS_IDREF = "xs:IDREF";

        public XSIDREF(string x) : base(x)
        {
        }

        public XSIDREF() : base()
        {
        }

        public override string String_type()
        {
            return XS_IDREF;
        }

        public override string Type_name()
        {
            return "IDREF";
        }

        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();
            string strValue = aat.String_value();

            if (!IsConstraintSatisfied(strValue)) {
                // invalid input
                DynamicError.Throw_type_error();
            }

            rs.Add(new XSIDREF(strValue));

            return rs;
        }
    }
}
