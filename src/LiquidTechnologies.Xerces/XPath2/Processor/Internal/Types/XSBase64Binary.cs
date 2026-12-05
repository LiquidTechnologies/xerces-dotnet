/*******************************************************************************
 * Copyright (c) 2009 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 281046 - initial API and implementation 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSBase64Binary.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv.Util;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the base64Binary datatype</summary>
    public class XSBase64Binary : CtrType, CmpEq
    {
        private const string XS_BASE64_BINARY = "xs:base64Binary";

        private string _value;

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">The String to initialise to</param>
        public XSBase64Binary(string x)
        {
            _value = x;
        }

        /// <summary>Initialises to null</summary>
        public XSBase64Binary() : this(null)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:base64Binary" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_BASE64_BINARY;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"base64Binary" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "base64Binary";
        }

        /// <summary>
        /// Retrieves a String representation of the base64Binary stored. This method is
        /// functionally identical to value()
        /// </summary>
        /// <returns>The base64Binary stored</returns>
        public override string String_value()
        {
            return _value;
        }

        /// <summary>
        /// Retrieves a String representation of the base64Binary stored. This method is
        /// functionally identical to string_value()
        /// </summary>
        /// <returns>The base64Binary stored</returns>
        public virtual string Value()
        {
            return _value;
        }

        /// <summary>Creates a new ResultSequence consisting of the base64Binary value</summary>
        /// <param name="arg">The ResultSequence from which to construct base64Binary value</param>
        /// <returns>New ResultSequence representing base64Binary value</returns>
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

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }

            string str_value = aat.String_value();

            sbyte[] decodedValue = Base64.Decode(str_value);

            if (aat is XSHexBinary) {
                decodedValue = HexBin.Decode(str_value);
                decodedValue = Base64.Encode(decodedValue).GetBytes();
            } else {
                decodedValue = str_value.GetBytes();
            }
            if (decodedValue != null) {
              rs.Add(new XSBase64Binary(JavaString.NewString(decodedValue)));
            }
            else {
              // invalid base64 string
              throw DynamicError.Throw_type_error();
            }

            return rs;
        }

        private bool IsCastable(AnyAtomicType aat)
        {
            if (aat is XSString || aat is XSUntypedAtomic) {
                return true;
            }

            if (aat is XSBase64Binary || aat is XSHexBinary) {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Equality comparison between this and the supplied representation which
        /// must be of type base64Binary
        /// </summary>
        /// <param name="arg">The representation to compare with</param>
        /// <returns>True if the two representation are same. False otherwise.</returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            string valToCompare = arg.String_value();

            sbyte[] value1 = Base64.Decode(_value);
            sbyte[] value2 = Base64.Decode(valToCompare);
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
