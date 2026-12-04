// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnExists.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// If the value of $arg is not the empty sequence, the function returns true;
    /// otherwise, the function returns false.
    /// </summary>
    public class FnExists : Function
    {
        /// <summary>Constructor for FnExists.</summary>
        public FnExists() : base(new QName("exists"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Exists(args);
        }

        /// <summary>Exists operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:exists operation.</returns>
        public static ResultSequence Exists(ICollection args)
        {

            Debug.Assert(args.Count == 1);

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg1 = (ResultSequence) citer.Next();

            if (arg1.Empty())
                rs.Add(new XSBoolean(false));
            else
                rs.Add(new XSBoolean(true));

            return rs;
        }
    }
}
