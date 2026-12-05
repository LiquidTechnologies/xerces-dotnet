/*******************************************************************************
 * Copyright (c) 2011 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 334478 - implementation of xs:token data type
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSToken.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the xs:token datatype</summary>
    public class XSToken : XSNormalizedString
    {
        private const string XS_TOKEN = "xs:token";

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">The String to initialise to</param>
        public XSToken(string x) : base(x)
        {
        }

        /// <summary>Initialises to null</summary>
        public XSToken() : this(null)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:token" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_TOKEN;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"token" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "token";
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
                rs.Add(new XSToken(srcString));
            }

            return rs;
        }

        /*
        * Does the string in context satisfies constraints of the datatype, xs:token.
        */
        protected internal override bool IsSatisfiesConstraints(string srcString)
        {

            bool isToken = true;

            // satisfies constraints of xs:normalizedString and additionally must satisfy the condition,
            // the string must not have leading or trailing spaces and that have no internal sequences of two or more spaces.
            if (!base.IsSatisfiesConstraints(srcString) || srcString.StartsWith(" ", StringComparison.Ordinal) || srcString.EndsWith(" ", StringComparison.Ordinal) || srcString.IndexOf("  ", StringComparison.Ordinal) != -1) {
                isToken = false;
            }

            return isToken;
        }

        // isSatisfiesConstraints
    }
}
