/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug274784 - improvements to xs:boolean data type implementation
 *     David Carver - bug 282223 - corrected casting to boolean.
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSBoolean.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of a true or a false value.</summary>
    public class XSBoolean : CtrType, CmpEq, CmpGt, CmpLt
    {
        private const string XS_BOOLEAN = "xs:boolean";

        private bool _value;

        /// <summary>Initiates the new representation to the boolean supplied</summary>
        /// <param name="x">Initializes this datatype to represent this boolean</param>
        public XSBoolean(bool x)
        {
            _value = x;
        }

        /// <summary>Initiates to a default representation of false.</summary>
        public XSBoolean() : this(false)
        {
        }

        /// <summary>Retrieve the full type pathname of this datatype</summary>
        /// <returns>"xs:boolean", the full datatype pathname</returns>
        public override string String_type()
        {
            return XS_BOOLEAN;
        }

        /// <summary>Retrieve the datatype name</summary>
        /// <returns>"boolean", which is the datatype name.</returns>
        public override string Type_name()
        {
            return "boolean";
        }

        /// <summary>Retrieve the String representation of the boolean value stored</summary>
        /// <returns>the String representation of the boolean value stored</returns>
        public override string String_value()
        {
            return _value ? "true" : "false";
        }

        /// <summary>Retrieves the actual boolean value stored</summary>
        /// <returns>the actual boolean value stored</returns>
        public virtual bool Value()
        {
            return _value;
        }

        /// <summary>
        /// Creates a new result sequence consisting of the retrievable boolean value
        /// in the supplied result sequence
        /// </summary>
        /// <param name="arg">The result sequence from which to extract the boolean value.</param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>A new result sequence consisting of the boolean value supplied.</returns>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
              return rs;

            AnyType anyType = arg.First();

            if (anyType is XSDuration || anyType is CalendarType ||
                anyType is XSBase64Binary || anyType is XSHexBinary ||
                anyType is XSAnyURI) {
                throw DynamicError.InvalidType();
            }

            string str_value = anyType.String_value();


            if (!(IsCastable(anyType, str_value))) {
               throw DynamicError.Cant_cast(null);
            }

            bool? b = null;
            if (IsFalse(str_value)) {
              b = false;
            }
            else {
              b = true;
            }

            rs.Add(new XSBoolean(b.Value));

            return rs;
        }

        private bool IsFalse(string str_value)
        {
            return str_value.Equals("0", StringComparison.Ordinal) || str_value.Equals("false", StringComparison.Ordinal) ||
                str_value.Equals("+0", StringComparison.Ordinal) || str_value.Equals("-0", StringComparison.Ordinal) ||
                str_value.Equals("0.0E0", StringComparison.Ordinal) || str_value.Equals("NaN", StringComparison.Ordinal);
        }

        private bool IsCastable(AnyType anyType, string str_value)
        {
            return str_value.Equals("0", StringComparison.Ordinal) || str_value.Equals("1", StringComparison.Ordinal) ||
                 str_value.Equals("true", StringComparison.Ordinal) || str_value.Equals("false", StringComparison.Ordinal) ||
                 anyType is NumericType;
        }

        // comparisons
        /// <summary>
        /// Comparison for equality between the supplied and this boolean
        /// representation. Returns true if both represent same boolean value, false
        /// otherwise
        /// </summary>
        /// <param name="arg">
        /// The XSBoolean representation of the boolean value to compare
        ///            with.
        /// </param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// New XSBoolean representation of true/false result of the equality
        ///         comparison
        /// </returns>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSBoolean barg = (XSBoolean) NumericType.Get_single_type(arg,
                    typeof(XSBoolean));

            return Value() == barg.Value();
        }

        /// <summary>
        /// Comparison between the supplied and this boolean representation. Returns
        /// true if this XSBoolean represents true and that XSBoolean supplied
        /// represents false. Returns false otherwise
        /// </summary>
        /// <param name="arg">
        /// The XSBoolean representation of the boolean value to compare
        ///            with.
        /// </param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// New XSBoolean representation of true/false result of the
        ///         comparison
        /// </returns>
        public virtual bool Gt(AnyType arg, DynamicContext context)
        {
            XSBoolean barg = (XSBoolean) NumericType.Get_single_type(arg,
                    typeof(XSBoolean));

            bool result = false;

            if (Value() && !barg.Value())
                result = true;
            return result;
        }

        /// <summary>
        /// Comparison between the supplied and this boolean representation. Returns
        /// true if this XSBoolean represents false and that XSBoolean supplied
        /// represents true. Returns false otherwise
        /// </summary>
        /// <param name="arg">
        /// The XSBoolean representation of the boolean value to compare
        ///            with.
        /// </param>
        /// <exception cref="DynamicError"></exception>
        /// <returns>
        /// New XSBoolean representation of true/false result of the
        ///         comparison
        /// </returns>
        public virtual bool Lt(AnyType arg, DynamicContext context)
        {
            XSBoolean barg = (XSBoolean) NumericType.Get_single_type(arg,
                    typeof(XSBoolean));

            bool result = false;

            if (!Value() && barg.Value())
                result = true;
            return result;
        }
    }
}
