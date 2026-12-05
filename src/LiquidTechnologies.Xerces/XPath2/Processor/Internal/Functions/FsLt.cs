// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FsLt.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Class for Less than function.</summary>
    public class FsLt : Function
    {
        /// <summary>Constructor for FsLt.</summary>
        public FsLt() : base(new QName("lt"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            return Fs_lt_value(args, Dynamic_context());
        }

        /// <summary>Operation on the values of the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="context">Dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_lt_value(ICollection args, DynamicContext context)
        {
            return FsEq.Do_cmp_value_op(args, typeof(CmpLt), "lt", context);
        }

        /// <summary>General operation on the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="dc">The dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_lt_general(ICollection args, DynamicContext dc)
        {
            return FsEq.Do_cmp_general_op(args, typeof(FsLt), "fs_lt_value", dc);
        }
    }
}
