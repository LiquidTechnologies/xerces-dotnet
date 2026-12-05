/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/NumericType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the NumericType datatype</summary>
    public abstract class NumericType : CtrType, CmpEq, CmpGt, CmpLt, MathPlus, MathMinus, MathTimes, MathDiv, MathIDiv, MathMod
    {
        // XXX needed for fn:boolean
        /// <summary>Check whether node represnts 0</summary>
        /// <returns>True if node represnts 0. False otherwise</returns>
        public abstract bool Zero();

        /// <summary>
        /// Creates a new ResultSequence representing the negation of the number
        /// stored
        /// </summary>
        /// <returns>New ResultSequence representing the negation of the number stored</returns>
        public abstract ResultSequence Unary_minus();

        // numeric functions
        /// <summary>Absolutes the number stored</summary>
        /// <returns>New NumericType representing the absolute of the number stored</returns>
        public abstract NumericType Abs();

        /// <summary>Returns the smallest integer greater than the number stored</summary>
        /// <returns>
        /// A NumericType representing the smallest integer greater than the
        ///         number stored
        /// </returns>
        public abstract NumericType Ceiling();

        /// <summary>Returns the largest integer smaller than the number stored</summary>
        /// <returns>
        /// A NumericType representing the largest integer smaller than the
        ///         number stored
        /// </returns>
        public abstract NumericType Floor();

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A NumericType representing the closest long of the number stored.</returns>
        public abstract NumericType Round();

        /// <summary>Returns the closest integer of the number stored.</summary>
        /// <returns>A NumericType representing the closest long of the number stored.</returns>
        public abstract NumericType Round_half_to_even();

        public abstract NumericType Round_half_to_even(int precision);

        protected internal virtual AnyType Get_single_arg(ResultSequence rs)
        {
            if (rs.Size() != 1)
                DynamicError.Throw_type_error();

            return rs.First();
        }

        /// <summary>Check whether the supplied node is of the supplied type</summary>
        /// <param name="at">The node being tested</param>
        /// <param name="type">The type expected</param>
        /// <returns>The node being tested</returns>
        /// <exception cref="DynamicError">If node being tested is not of expected type</exception>
        public static AnyType Get_single_type(AnyType at, Type type)
        {

            if (!type.IsInstance(at))
                DynamicError.Throw_type_error();

            return at;
        }

        /// <summary>
        /// Check whether first node in supplied ResultSequence is of the supplied
        /// type
        /// </summary>
        /// <param name="rs">The node being tested</param>
        /// <param name="type">The type expected</param>
        /// <returns>The node being tested</returns>
        /// <exception cref="DynamicError">If node being tested is not of expected type</exception>
        public static AnyType Get_single_type(ResultSequence rs, Type type)
        {
            if (rs.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = rs.First();

            if (!type.IsInstance(at))
                DynamicError.Throw_type_error();

            return at;
        }

        // PORT: MathMod member implemented by subclasses (Java leaves it undeclared).
        public abstract ResultSequence Mod(ResultSequence arg);

        // PORT: MathIDiv member implemented by subclasses (Java leaves it undeclared).
        public abstract ResultSequence Idiv(ResultSequence arg);

        // PORT: MathDiv member implemented by subclasses (Java leaves it undeclared).
        public abstract ResultSequence Div(ResultSequence arg);

        // PORT: MathTimes member implemented by subclasses (Java leaves it undeclared).
        public abstract ResultSequence Times(ResultSequence arg);

        // PORT: MathMinus member implemented by subclasses (Java leaves it undeclared).
        public abstract ResultSequence Minus(ResultSequence arg);

        // PORT: MathPlus member implemented by subclasses (Java leaves it undeclared).
        public abstract ResultSequence Plus(ResultSequence arg);

        // PORT: CmpLt member implemented by subclasses (Java leaves it undeclared).
        public abstract bool Lt(AnyType arg, DynamicContext context);

        // PORT: CmpGt member implemented by subclasses (Java leaves it undeclared).
        public abstract bool Gt(AnyType arg, DynamicContext context);

        // PORT: CmpEq member implemented by subclasses (Java leaves it undeclared).
        public abstract bool Eq(AnyType arg, DynamicContext context);
    }
}
