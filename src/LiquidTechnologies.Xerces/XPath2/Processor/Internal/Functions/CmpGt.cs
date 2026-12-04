// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/CmpGt.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Class for compare for greater than operation.</summary>
    public interface CmpGt
    {
        /// <summary>Constructor for CmpGt</summary>
        /// <param name="arg">argument of any type.</param>
        /// <param name="context">TODO</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation, true/false.</returns>
        bool Gt(AnyType arg, DynamicContext context);
    }
}
