// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnExactlyOne.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns $arg if it contains exactly one item. Otherwise, raises an error
    /// [err:FORG0005]. The type of the result depends on the type of $arg.
    /// </summary>
    public class FnExactlyOne : Function
    {
        /// <summary>Constructor for FnExactlyOne.</summary>
        public FnExactlyOne() : base(new QName("exactly-one"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Exactly_one(args);
        }

        /// <summary>Exactly-one operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:exactly-one operation.</returns>
        public static ResultSequence Exactly_one(ICollection args)
        {

            Debug.Assert(args.Count == 1);

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg = (ResultSequence) citer.Next();

            if (arg.Size() != 1)
                throw DynamicError.Not_one(null);

            return arg;
        }
    }
}
