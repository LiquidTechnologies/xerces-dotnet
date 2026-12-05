/*******************************************************************************
 * Copyright (c) 2009 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 281054 - initial API and implementation
 *     David Carver (STAR) - bug 228223 - fixed casting issue.  Needed to encode the value. 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSHexBinary.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv.Util;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the xs:hexBinary datatype</summary>
    public class XSHexBinary : CtrType, CmpEq
    {
        private const string XS_HEX_BINARY = "xs:hexBinary";

        private string _value;

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">The String to initialise to</param>
        public XSHexBinary(string x)
        {
            _value = x;
        }

        /// <summary>Initialises to null</summary>
        public XSHexBinary() : this(null)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:hexBinary" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_HEX_BINARY;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"hexBinary" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "hexBinary";
        }

        /// <summary>
        /// Retrieves a String representation of the base64Binary stored. This method is
        /// functionally identical to value()
        /// </summary>
        /// <returns>The hexBinary stored</returns>
        public override string String_value()
        {
            return _value.ToUpperInvariant();
        }

        /// <summary>
        /// Retrieves a String representation of the hexBinary stored. This method is
        /// functionally identical to string_value()
        /// </summary>
        /// <returns>The hexBinary stored</returns>
        public virtual string Value()
        {
            return _value;
        }

        /// <summary>Creates a new ResultSequence consisting of the hexBinary value</summary>
        /// <param name="arg">The ResultSequence from which to construct hexBinary value</param>
        /// <returns>New ResultSequence representing hexBinary value</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();
            if (aat is NumericType || aat is XSDuration ||
                aat is CalendarType || aat is XSBoolean ||
                aat is XSAnyURI) {
                throw DynamicError.InvalidType();
            }

            string str_value = aat.String_value();

            if (!(aat is XSHexBinary ||
                      aat is XSString ||
                      aat is XSUntypedAtomic ||
                      aat is XSBase64Binary)) {
                    throw DynamicError.Cant_cast(null);
                }

            if (aat is XSUntypedAtomic || aat is XSString) {
                string[] nonHexValues = null;
                try {
                    nonHexValues = str_value.JavaSplit("[0-9a-fA-F]");
                } catch (Exception) {
                    throw DynamicError.Throw_type_error();
                }

                string[] binValues = null;
                try {
                    binValues = str_value.JavaSplit("[0-1]");
                } catch (Exception) {
                    throw DynamicError.Throw_type_error();
                }

                if (nonHexValues.Length > 0 || binValues.Length == 0) {
                    throw DynamicError.InvalidForCastConstructor();
                }
            }


            sbyte[] decodedValue = null;

            if (aat is XSBase64Binary) {
                decodedValue = Base64.Decode(str_value);
                decodedValue = HexBin.Encode(decodedValue).GetBytes();
            } else {
                decodedValue = str_value.GetBytes();
            }

            if (decodedValue != null) {
              rs.Add(new XSHexBinary(JavaString.NewString(decodedValue)));
            }
            else {
              // invalid hexBinary string
              throw DynamicError.Throw_type_error();
            }

            return rs;
        }

        /// <summary>
        /// Equality comparison between this and the supplied representation which
        /// must be of type hexBinary
        /// </summary>
        /// <param name="arg">The representation to compare with</param>
        /// <returns>True if the two representation are same. False otherwise.</returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            string valToCompare = arg.String_value();

            sbyte[] value1 = HexBin.Decode(_value);
            sbyte[] value2 = HexBin.Decode(valToCompare);
            if (value2 == null) {
              return false;
            }

            int len = value1.Length;
            if (len != value2.Length) {
              return false;
            }

            for (int i = 0; i < len; i++) {
              if (value1[i] != value2[i]) {
                return false;
              }
            }

            return true;
        }
    }
}
