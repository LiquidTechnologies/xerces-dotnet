// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNot.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// $arg is first reduced to an effective boolean value by applying the
    /// fn:boolean() function. Returns true if the effective boolean value is false,
    /// and false if the effective boolean value is true.
    /// </summary>
    public class FnNot : Function
    {
        /// <summary>Constructor for FnNot.</summary>
        public FnNot() : base(new QName("not"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <returns>Result of evaluation.</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Evaluate(ICollection args)
        {
            // 1 argument only!
            Debug.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            ResultSequence argument = (ResultSequence) args.ToIterator().Next();

            return Fn_not(argument);
        }

        /// <summary>Not operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <returns>Result of fn:note operation.</returns>
        /// <exception cref="DynamicError"></exception>
        public static ResultSequence Fn_not(ResultSequence arg)
        {
            XSBoolean ret = FnBoolean.Fn_boolean(arg);

            bool answer = false;

            if (ret.Value() == false)
                answer = true;

            return ResultSequenceFactory.Create_new(new XSBoolean(answer));
        }
    }
}
