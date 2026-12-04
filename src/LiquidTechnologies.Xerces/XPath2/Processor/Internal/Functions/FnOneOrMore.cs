// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnOneOrMore.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns $arg if it contains one or more items. Otherwise, raises an error
    /// [err:FORG0004]. The type of the result depends on the type of $arg.
    /// </summary>
    public class FnOneOrMore : Function
    {
        /// <summary>Constructor for FnOneOrMore.</summary>
        public FnOneOrMore() : base(new QName("one-or-more"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return One_or_more(args);
        }

        /// <summary>One-or-More operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:one-or-more operation.</returns>
        public static ResultSequence One_or_more(ICollection args)
        {

            Debug.Assert(args.Count == 1);

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg = (ResultSequence) citer.Next();

            if (arg.Empty())
                throw DynamicError.Empty_seq(null);

            return arg;
        }
    }
}
