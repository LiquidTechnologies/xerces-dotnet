/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 273760 - wrong namespace for functions and data types
 *     Mukul Gandhi - bug 274952 - implementation of xs:long data type
 *     Mukul Gandhi - bug 275105 - implementation of xs:int data type
 *     Mukul Gandhi - bug 277599 - implementation of xs:nonPositiveInteger data type
 *     Mukul Gandhi - bug 277602 - implementation of xs:negativeInteger data type
 *     Mukul Gandhi - bug 277608 - implementation of xs:short data type
 *     Mukul Gandhi - bug 277609 - implementation of xs:nonNegativeInteger data type
 *     Mukul Gandhi - bug 277629 - implementation of xs:unsignedLong data type
 *     Mukul Gandhi - bug 277632 - implementation of xs:positiveInteger data type
 *     Mukul Gandhi - bug 277639 - implementation of xs:byte data type
 *     Mukul Gandhi - bug 277642 - implementation of xs:unsignedInt data type
 *     Mukul Gandhi - bug 277645 - implementation of xs:unsighedShort data type
 *     Mukul Gandhi - bug 277650 - implementation of xs:unsignedByte data type
 *     Mukul Gandhi - bug 281046 - implementation of xs:base64Binary data type
 *     David Carver - bug 282223 - implementation of xs:duration data type.
 *     David Carver - bug 262765 - implementation of xs:untypedAtomic data type.
 *     Jesper Moller - bug 297707 - Missing the empty-sequence() type
 *     Mukul Gandhi - bug 309585 - implementation of xs:normalizedString data type
 *     Mukul Gandhi - bug 334478 - implementation of xs:token data type
 *     Mukul Gandhi - bug 334842 - improving support for the data types Name, NCName, ENTITY, 
 *                                 ID, IDREF and NMTOKEN. 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/function/XSCtrLibrary.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Functions
{
    /// <summary>XML Schema control library support.</summary>
    public class XSCtrLibrary : ConstructorFL
    {
        /// <summary>Path to w3.org XML Schema specification.</summary>
        public static readonly string XML_SCHEMA_NS = "http://www.w3.org/2001/XMLSchema";

        /// <summary>Constructor for XSCtrLibrary.</summary>
        public XSCtrLibrary() : base(XML_SCHEMA_NS)
        {


            // add types here
            Add_type(new XSString());
            Add_type(new XSNormalizedString());
            Add_type(new XSToken());
            Add_type(new XSName());
            Add_type(new XSNCName());
            Add_type(new XSNMTOKEN());
            Add_type(new XSBoolean());
            Add_type(new XSUntypedAtomic());
            Add_type(new XSNotation());

            Add_abstract_type("anyAtomicType", new AnyAtomicTypeStandIn());

            // numeric
            Add_type(new XSDecimal());
            Add_type(new XSFloat());
            Add_type(new XSDouble());
            Add_type(new XSInteger());
            Add_type(new XSLong());
            Add_type(new XSInt());
            Add_type(new XSNonPositiveInteger());
            Add_type(new XSNegativeInteger());
            Add_type(new XSShort());
            Add_type(new XSNonNegativeInteger());
            Add_type(new XSUnsignedLong());
            Add_type(new XSPositiveInteger());
            Add_type(new XSByte());
            Add_type(new XSUnsignedInt());
            Add_type(new XSUnsignedShort());
            Add_type(new XSUnsignedByte());

            // date
            Add_type(new XSDateTime());
            Add_type(new XSDate());
            Add_type(new XSTime());
            Add_type(new XSGYearMonth());
            Add_type(new XSGYear());
            Add_type(new XSGMonthDay());
            Add_type(new XSGMonth());
            Add_type(new XSGDay());

            Add_type(new QName());
            Add_type(new XSAnyURI());
            Add_type(new XSYearMonthDuration());
            Add_type(new XSDayTimeDuration());
            Add_type(new XSDuration());
            Add_type(new XSEntity());
            Add_type(new XSID());
            Add_type(new XSIDREF());

            Add_type(new XSBase64Binary());
            Add_type(new XSHexBinary());
        }

        // PORT: Java anonymous AnyAtomicType in the constructor (the abstract xs:anyAtomicType entry).
        private sealed class AnyAtomicTypeStandIn : AnyAtomicType
        {
            public override string String_type()
            {
                return null;
            }

            public override string String_value()
            {
                return null;
            }
        }
    }
}
