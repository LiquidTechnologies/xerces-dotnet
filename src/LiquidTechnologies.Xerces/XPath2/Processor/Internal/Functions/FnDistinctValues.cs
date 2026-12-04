// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnDistinctValues.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the sequence that results from removing from $arg all but one of a
    /// set of values that are eq to one other. Values that cannot be compared, i.e.
    /// the eq operator is not defined for their types, are considered to be
    /// distinct. Values of type xdt:untypedAtomic are compared as if they were of
    /// type xs:string. The order in which the sequence of values is returned is
    /// implementation dependent.
    /// </summary>
    public class FnDistinctValues : AbstractCollationEqualFunction
    {
        /// <summary>Constructor for FnDistinctValues.</summary>
        public FnDistinctValues() : base(new QName("distinct-values"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Distinct_values(args, Dynamic_context());
        }

        /// <summary>Distinct-values operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:distinct-values operation.</returns>
        public static ResultSequence Distinct_values(ICollection args, DynamicContext context)
        {

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();
            ResultSequence arg1 = (ResultSequence) citer.Next();
            ResultSequence arg2 = ResultSequenceFactory.Create_new();
            if (citer.HasNext()) {
                arg2 = (ResultSequence) citer.Next();
            }

            string collationURI = context.Default_collation_name();
            if (!arg2.Empty()) {
                XSString collation = (XSString) arg2.First();
                collationURI = collation.String_value();
            }

            for (Iterator iter = arg1.Iterator(); iter.HasNext();) {
                AnyAtomicType atomizedItem = (AnyAtomicType) FnData.Atomize((AnyType) iter.Next());
                if (!Contains(rs, atomizedItem, context, collationURI))
                    rs.Add(atomizedItem);
            }

            return rs;
        }

        /// <summary>Support for Contains interface.</summary>
        /// <param name="rs">input1 expression sequence.</param>
        /// <param name="item">input2 expression of any atomic type.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        protected internal static bool Contains(ResultSequence rs, AnyAtomicType item, DynamicContext context, string collationURI)
        {
            /*if (!(item instanceof CmpEq))
                return false; */

            return HasValue(rs, item, context, collationURI);
        }
    }
}
