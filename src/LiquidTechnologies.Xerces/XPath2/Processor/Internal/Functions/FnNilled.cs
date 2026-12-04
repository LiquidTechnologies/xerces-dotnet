// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNilled.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns an xs:boolean indicating whether the argument node is "nilled". If
    /// the argument is not an element node, returns the empty sequence.
    /// </summary>
    public class FnNilled : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnNilled.</summary>
        public FnNilled() : base(new QName("nilled"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Nilled(args);
        }

        /// <summary>Nilled operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:nilled operation.</returns>
        public static ResultSequence Nilled(ICollection args)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());


            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();
            if (arg1.Empty()) {
                return arg1;
            }
            NodeType nt = (NodeType) arg1.First();

            return nt.Nilled();
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
