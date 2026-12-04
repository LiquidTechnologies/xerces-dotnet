// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/Constructor.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Constructor class for functions.</summary>
    public class Constructor : Function
    {
        private CtrType _atomic_type;

        /// <summary>Constructor for Constructor class.</summary>
        /// <param name="aat">input of any atomic type.</param>
        public Constructor(CtrType aat) : base(new QName(aat.Type_name()), 1)
        {


            _atomic_type = aat;
        }

        // XXX IN GENRAL, I THIUNK WE NEED TO PULL SANITY CHECKING OUTSIDE!
        // PLUS I AM NOT ATOMIZING/ETC ETC HERE!!! BAD CODE
        // BUG XXX HACK DEATH
        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            Debug.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            // sanity checks
            ResultSequence arg = (ResultSequence) args.ToIterator().Next();

            if (arg.Size() > 1)
                DynamicError.Throw_type_error();

            // do it
            return _atomic_type.Constructor(arg);
        }
    }
}
