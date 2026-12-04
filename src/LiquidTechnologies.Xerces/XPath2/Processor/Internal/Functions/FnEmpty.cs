// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnEmpty.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// If the value of $arg is the empty sequence, the function returns true;
    /// otherwise, the function returns false.
    /// </summary>
    public class FnEmpty : Function
    {
        /// <summary>Constructor for FnEmpty.</summary>
        public FnEmpty() : base(new QName("empty"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Empty(args);
        }

        /// <summary>Empty operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:empty operation.</returns>
        public static ResultSequence Empty(ICollection args)
        {

            Debug.Assert(args.Count == 1);

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg1 = (ResultSequence) citer.Next();

            if (arg1.Empty())
                rs.Add(new XSBoolean(true));
            else
                rs.Add(new XSBoolean(false));

            return rs;
        }
    }
}
