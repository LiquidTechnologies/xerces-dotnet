// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnCurrentDate.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns xs:date(fn:current-dateTime()). This is a xs:date (with timezone)
    /// that is current at some time during the evaluation of a query or
    /// transformation in which fn:current-date() is executed. This function is
    /// stable. The precise i instant during the query or transformation represented
    /// by the value of fn:current-date() is implementation dependent.
    /// </summary>
    public class FnCurrentDate : Function
    {
        /// <summary>Constructor for FnCurrentDate.</summary>
        public FnCurrentDate() : base(new QName("current-date"), 0)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Current_date(args, Dynamic_context());
        }

        /// <summary>Current-Date operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:current-date operation.</returns>
        public static ResultSequence Current_date(ICollection args, DynamicContext dc)
        {
            JavaAssert.Assert(args.Count == 0);

            AnyType res = new XSDate(dc.Current_date_time(), dc.Tz());

            return ResultSequenceFactory.Create_new(res);
        }
    }
}
