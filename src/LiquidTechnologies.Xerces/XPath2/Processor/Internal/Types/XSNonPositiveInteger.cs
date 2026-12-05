/*******************************************************************************
 * Copyright (c) 2009 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 277599 - Initial API and implementation, of xs:nonPositiveInteger
 *                                 data type.
 *     David Carver (STAR) - bug 262765 - fixed abs value tests.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSNonPositiveInteger.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSNonPositiveInteger : XSInteger
    {
        private const string XS_NON_POSITIVE_INTEGER = "xs:nonPositiveInteger";

        /// <summary>Initializes a representation of 0</summary>
        public XSNonPositiveInteger() : this(new BigInteger(0))
        {
        }

        /// <summary>Initializes a representation of the supplied nonPositiveInteger value</summary>
        /// <param name="x">nonPositiveInteger to be stored</param>
        public XSNonPositiveInteger(BigInteger x) : base(x)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:nonPositiveInteger" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_NON_POSITIVE_INTEGER;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"nonPositiveInteger" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "nonPositiveInteger";
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable nonPositiveInteger
        /// in the supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which the nonPositiveInteger is to be extracted</param>
        /// <returns>New ResultSequence consisting of the 'nonPositiveInteger' supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            // the function conversion rules apply here too. Get the argument
            // and convert it's string value to a nonPositiveInteger.
            AnyType aat = arg.First();

            try {
                BigInteger bigInt = JavaBigInteger.Parse(aat.String_value());

                // doing the range checking
                // min value is, -INF
                // max value is 0
                BigInteger max = new BigInteger(0L);

                if (bigInt.CompareTo(max) > 0) {
                   // invalid input
                   throw DynamicError.Cant_cast(null);
                }

                rs.Add(new XSNonPositiveInteger(bigInt));

                return rs;
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }
    }
}
