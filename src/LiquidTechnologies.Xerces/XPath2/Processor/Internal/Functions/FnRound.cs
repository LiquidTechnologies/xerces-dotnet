// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnRound.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the number with no fractional part that is closest to the argument.
    /// If there are two such numbers, then the one that is closest to positive
    /// infinity is returned. More formally, fn:round(x) produces the same result as
    /// fn:floor(x+0.5). If type of $arg is one of the four numeric types xs:float,
    /// xs:double, xs:decimal or xs:integer the type of the return is the same as the
    /// type of $arg. If the type of $arg is a type derived from one of the numeric
    /// types, the type of the return is the base numeric type.
    /// </summary>
    public class FnRound : Function
    {
        /// <summary>Constructor for FnRound.</summary>
        public FnRound() : base(new QName("round"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            // 1 argument only!
            Debug.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            ResultSequence argument = (ResultSequence) args.ToIterator().Next();

            return Fn_round(argument);
        }

        /// <summary>Round operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:round operation.</returns>
        public static ResultSequence Fn_round(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            // sanity chex
            NumericType nt = FnAbs.Get_single_numeric_arg(arg);

            // empty arg
            if (nt == null)
                return rs;

            rs.Add(nt.Round());
            return rs;
        }
    }
}
