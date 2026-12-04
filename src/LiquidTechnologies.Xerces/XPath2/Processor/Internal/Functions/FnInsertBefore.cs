// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnInsertBefore.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns a new sequence constructed from the value of $target with the value
    /// of $inserts inserted at the position specified by the value of $position.
    /// (The value of $target is not affected by the sequence construction.)
    /// </summary>
    public class FnInsertBefore : Function
    {
        /// <summary>Constructor for FnInsertBefore.</summary>
        public FnInsertBefore() : base(new QName("insert-before"), 3)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Insert_before(args);
        }

        /// <summary>Insert-Before operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:insert-before operation.</returns>
        public static ResultSequence Insert_before(ICollection args)
        {

            Debug.Assert(args.Count == 3);

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence target = (ResultSequence) citer.Next();
            ResultSequence arg2 = (ResultSequence) citer.Next();
            ResultSequence inserts = (ResultSequence) citer.Next();

            // sanity chex
            if (arg2.Size() != 1)
                DynamicError.Throw_type_error();

            AnyType at = arg2.First();
            if (!(at is XSInteger))
                DynamicError.Throw_type_error();

            // XXX cloning!
            if (target.Empty())
                return inserts;
            if (inserts.Empty())
                return target;

            int position = ((XSInteger) at).Int_value().IntValue();

            if (position < 1)
                position = 1;
            int target_size = target.Size();

            if (position > target_size)
                position = target_size + 1;

            int curpos = 1;

            for (Iterator i = target.Iterator(); i.HasNext();) {
                at = (AnyType) i.Next();

                if (curpos == position)
                    string.Concat(rs, inserts);

                rs.Add(at);

                curpos++;
            }
            if (curpos == position)
                string.Concat(rs, inserts);

            return rs;
        }
    }
}
