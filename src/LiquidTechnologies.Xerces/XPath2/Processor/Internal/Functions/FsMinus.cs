// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FsMinus.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Class for Minus function.</summary>
    public class FsMinus : Function
    {
        /// <summary>Constructor for FsMinus.</summary>
        public FsMinus() : base(new QName("minus"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            Debug.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            return Fs_minus(args);
        }

        /// <summary>General operation on the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_minus(ICollection args)
        {
            return FsPlus.Do_math_op(args, typeof(MathMinus), "minus");
        }

        /// <summary>Unary operation on the values of the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_minus_unary(ICollection args)
        {
            // make sure we got only one arg
            if (args.Count != 1)
                DynamicError.Throw_type_error();
            ResultSequence arg = (ResultSequence) args.ToIterator().Next();

            // make sure we got only one numeric atom
            if (arg.Size() != 1)
                DynamicError.Throw_type_error();
            AnyType at = arg.First();
            if (!(at is NumericType))
                DynamicError.Throw_type_error();

            NumericType nt = (NumericType) at;

            return nt.Unary_minus();
        }
    }
}
