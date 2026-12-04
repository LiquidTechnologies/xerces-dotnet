// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticElemNameError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Error caused by static element name.</summary>
    public class StaticElemNameError : StaticNameError
    {
        /// <summary>Constructor for static element name error</summary>
        /// <param name="reason">is the reason for the error.</param>
        public StaticElemNameError(string reason) : base(reason)
        {
        }
    }
}
