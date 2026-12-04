// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/OpExcept.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Support for Except operation on node types.</summary>
    public class OpExcept : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for OpExcept.</summary>
        public OpExcept() : base(new QName("except"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            Debug.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            return Op_except(args);
        }

        /// <summary>Op-Except operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        public static ResultSequence Op_except(ICollection args)
        {
            // convert arguments
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            // get arguments
            Iterator iter = cargs.ToIterator();
            ResultSequence one = (ResultSequence) iter.Next();
            ResultSequence two = (ResultSequence) iter.Next();

            TreeSet all = new TreeSet(NodeType.NODE_COMPARATOR);
            for (ListIterator itOne = one.Iterator(); itOne.HasNext(); ) all.Add(itOne.Next());
            for (ListIterator itTwo = two.Iterator(); itTwo.HasNext(); ) all.Remove(itTwo.Next());

            return ResultSequenceUtil.ResultSequenceFromCollection(all);
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();

                SeqType st = new SeqType(SeqType.OCC_STAR);

                _expected_args.Add(st);
                _expected_args.Add(st);
            }
            return _expected_args;
        }
    }
}
