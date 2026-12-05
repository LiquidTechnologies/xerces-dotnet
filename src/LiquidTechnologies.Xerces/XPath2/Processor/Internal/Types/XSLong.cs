/*******************************************************************************
 * Copyright (c) 2009 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 274952 - Initial API and implementation, of xs:long data 
 *                                 type.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSLong.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSLong : XSInteger
    {
        private const string XS_LONG = "xs:long";

        /// <summary>Initializes a representation of 0</summary>
        public XSLong() : this(new BigInteger(0))
        {
        }

        /// <summary>Initializes a representation of the supplied long value</summary>
        /// <param name="x">Long to be stored</param>
        public XSLong(BigInteger x) : base(x)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:long" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_LONG;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"long" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "long";
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable long in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which the long is to be extracted</param>
        /// <returns>New ResultSequence consisting of the 'long' supplied</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            // the function conversion rules apply here too. Get the argument
            // and convert it's string value to a long.
            AnyType aat = arg.First();

            try {
                BigInteger bigInt = JavaBigInteger.Parse(aat.String_value());

                // doing the range checking
                BigInteger min = new BigInteger(-9223372036854775808L);
                BigInteger max = new BigInteger(9223372036854775807L);

                if (bigInt.CompareTo(min) < 0 || bigInt.CompareTo(max) > 0) {
                   // invalid input
                   DynamicError.Throw_type_error();
                }

                rs.Add(new XSLong(bigInt));

                return rs;
            } catch (FormatException) {
                throw DynamicError.Cant_cast(null);
            }
        }
    }
}
