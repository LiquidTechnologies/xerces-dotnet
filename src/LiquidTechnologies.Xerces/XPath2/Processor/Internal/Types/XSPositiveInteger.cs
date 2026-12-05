/*******************************************************************************
 * Copyright (c) 2009 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 277632 - Initial API and implementation, of xs:positiveInteger
 *                                 data type.
 *     David Carver (STAR) - bug 262765 - fixed abs value tests.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSPositiveInteger.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSPositiveInteger : XSNonNegativeInteger
    {
        private const string XS_POSITIVE_INTEGER = "xs:positiveInteger";

        /// <summary>Initializes a representation of 1</summary>
        public XSPositiveInteger() : this(new BigInteger(1))
        {
        }

        /// <summary>Initializes a representation of the supplied positiveInteger value</summary>
        /// <param name="x">positiveInteger to be stored</param>
        public XSPositiveInteger(BigInteger x) : base(x)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:positiveInteger" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_POSITIVE_INTEGER;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"positiveInteger" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "positiveInteger";
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable positiveInteger
        /// in the supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which the positiveInteger is to be extracted</param>
        /// <returns>New ResultSequence consisting of the 'positiveInteger' supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            // the function conversion rules apply here too. Get the argument
            // and convert it's string value to a positiveInteger.
            AnyType aat = arg.First();

            try {
                BigInteger bigInt = JavaBigInteger.Parse(aat.String_value());

                // doing the range checking
                // min value is 1
                // max value is INF
                BigInteger min = new BigInteger(1);

                if (bigInt.CompareTo(min) < 0) {
                   // invalid input
                   throw DynamicError.Cant_cast(null);
                }

                rs.Add(new XSPositiveInteger(bigInt));

                return rs;
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }
    }
}
