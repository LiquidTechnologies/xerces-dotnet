// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnImplicitTimezone.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Diagnostics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the value of the implicit timezone property from the dynamic context.
    /// Components of the dynamic context are discussed in Section C.2 Dynamic
    /// Context Components
    /// </summary>
    public class FnImplicitTimezone : Function
    {
        /// <summary>Constructor for FnImplicitTimezone.</summary>
        public FnImplicitTimezone() : base(new QName("implicit-timezone"), 0)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Implicit_timezone(args, Dynamic_context());
        }

        /// <summary>Implicit-Timezone operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:implicit-timezone operation.</returns>
        public static ResultSequence Implicit_timezone(ICollection args, DynamicContext dc)
        {
            Debug.Assert(args.Count == 0);

            try {
                AnyType res = (XSDuration) dc.Tz().Clone();

                return ResultSequenceFactory.Create_new(res);
            } catch (NotSupportedException) {
                Debug.Assert(false);
                return null;
            }
        }
    }
}
