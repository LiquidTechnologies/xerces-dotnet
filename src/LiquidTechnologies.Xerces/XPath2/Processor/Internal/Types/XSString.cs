/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - improved comparison of xs:string with other XDM types
 *  Jesper S Moller - bug 286061   correct handling of quoted string 
 *  Jesper S Moller - bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSString.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the String datatype</summary>
    public class XSString : CtrType, CmpEq, CmpGt, CmpLt
    {
        private const string XS_STRING = "xs:string";

        private string _value;

        /// <summary>Initialises using the supplied String</summary>
        /// <param name="x">The String to initialise to</param>
        public XSString(string x)
        {
            _value = x;
        }

        /// <summary>Initialises to null</summary>
        public XSString() : this(null)
        {
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:string" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_STRING;
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"string" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "string";
        }

        /// <summary>
        /// Retrieves a String representation of the string stored. This method is
        /// functionally identical to value()
        /// </summary>
        /// <returns>The String stored</returns>
        public override string String_value()
        {
            return _value;
        }

        /// <summary>
        /// Retrieves a String representation of the string stored. This method is
        /// functionally identical to string_value()
        /// </summary>
        /// <returns>The String stored</returns>
        public virtual string Value()
        {
            return String_value();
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

            //AnyAtomicType aat = (AnyAtomicType) arg.first();
            AnyType aat = arg.First();

            rs.Add(new XSString(aat.String_value()));

            return rs;
        }

        // comparisons
        
        // 666 indicates death [compare returned empty seq]
        private int Do_compare(AnyType arg, DynamicContext dc)
        {

            // XXX: This can't happen, I guess
            if (arg == null) return 666;

            XSString comparand = arg is XSString ? (XSString)arg : new XSString(arg.String_value());

            BigInteger? result = FnCompare.Compare_string(dc.Default_collation_name(), this, comparand, dc);

            return result.Value.IntValue();
        }

        /// <summary>
        /// Equality comparison between this and the supplied representation which
        /// must be of type String
        /// </summary>
        /// <param name="arg">The representation to compare with</param>
        /// <returns>
        /// True if the two representation are of the same String. False
        ///         otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            if (arg is XSDecimal) {
                DynamicError.InvalidType();
            }
            int cmp = Do_compare(arg, context);

            // XXX im not sure what to do here!!! because eq has to return
            // something i fink....
            if (cmp == 666)
                JavaAssert.Assert(false);

            return cmp == 0;
        }

        /// <summary>
        /// Comparison between this and the supplied representation which must be of
        /// type String
        /// </summary>
        /// <param name="arg">The representation to compare with</param>
        /// <returns>
        /// True if this String is lexographically greater than that
        ///         supplied. False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Gt(AnyType arg, DynamicContext context)
        {
            int cmp = Do_compare(arg, context);

            JavaAssert.Assert(cmp != 666);

            return cmp > 0;
        }

        /// <summary>
        /// Comparison between this and the supplied representation which must be of
        /// type String
        /// </summary>
        /// <param name="arg">The representation to compare with</param>
        /// <returns>
        /// True if this String is lexographically less than that supplied.
        ///         False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Lt(AnyType arg, DynamicContext context)
        {
            int cmp = Do_compare(arg, context);

            JavaAssert.Assert(cmp != 666);

            return cmp < 0;
        }
    }
}
