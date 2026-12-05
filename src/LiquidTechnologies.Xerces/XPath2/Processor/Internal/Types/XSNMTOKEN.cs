/*******************************************************************************
 * Copyright (c) 2011 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - initial API and implementation
 *     Mukul Gandhi - bug 334842 - improving support for the data types Name, NCName, ENTITY, 
 *                                 ID, IDREF and NMTOKEN. 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSNMTOKEN.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the NMTOKEN datatype</summary>
    public class XSNMTOKEN : XSToken
    {
        private const string XS_NMTOKEN = "xs:NMTOKEN";

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">String to be stored</param>
        public XSNMTOKEN(string x) : base(x)
        {
        }

        /// <summary>Initialises to null</summary>
        public XSNMTOKEN() : this(null)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:NMTOKEN" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_NMTOKEN;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"NMTOKEN" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "NMTOKEN";
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable NMTOKEN within
        /// the supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which to extract the NMTOKEN</param>
        /// <returns>New ResultSequence consisting of the NMTOKEN supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();
            string strValue = aat.String_value();

            if (!XMLChar.IsValidNmtoken(strValue)) {
                // invalid input
                DynamicError.Throw_type_error();
            }

            rs.Add(new XSNMTOKEN(strValue));

            return rs;
        }
    }
}
