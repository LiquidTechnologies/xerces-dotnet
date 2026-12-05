/*******************************************************************************
 * Copyright (c) 2010 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 309585 - implementation of xs:normalizedString data type
 *     Mukul Gandhi - bug 334478 - refactoring code to cater to xs:token data type
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSNormalizedString.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the xs:normalizedString datatype</summary>
    public class XSNormalizedString : XSString
    {
        private const string XS_NORMALIZEDSTRING = "xs:normalizedString";

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">The String to initialise to</param>
        public XSNormalizedString(string x) : base(x)
        {
        }

        /// <summary>Initialises to null</summary>
        public XSNormalizedString() : this(null)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:normalizedString" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_NORMALIZEDSTRING;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"normalizedString" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "normalizedString";
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable String in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which to extract the String</param>
        /// <returns>New ResultSequence consisting of the supplied String</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
               return rs;

            AnyType aat = arg.First();

            string srcString = aat.String_value();
            if (!IsSatisfiesConstraints(srcString)) {
                // invalid input
                DynamicError.Throw_type_error();
            }
            else {
                rs.Add(new XSNormalizedString(srcString));
            }

            return rs;
        }

        /*
        * Does the string in context satisfies constraints of the datatype, xs:normalizedString.
        */
        protected internal virtual bool IsSatisfiesConstraints(string srcString)
        {

            bool isNormalizedStr = true;

            // the xs:normalizedString value cannot contain, 'carriage return', 'line feed' and 'tab' characters.
            if ((srcString.IndexOf("\r", StringComparison.Ordinal) != -1) || (srcString.IndexOf("\n", StringComparison.Ordinal) != -1) || (srcString.IndexOf("\t", StringComparison.Ordinal) != -1)) {
                // invalid input
                isNormalizedStr = false;
            }

            return isNormalizedStr;
        }

        // isSatisfiesConstraints
    }
}
