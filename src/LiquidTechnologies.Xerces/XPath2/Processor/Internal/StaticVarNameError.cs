// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticVarNameError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Static variable name error class.</summary>
    public class StaticVarNameError : StaticNameError
    {
        /// <summary>Constructor.</summary>
        /// <param name="reason">is the reason for the error.</param>
        public StaticVarNameError(string reason) : base(reason)
        {
        }
    }
}
