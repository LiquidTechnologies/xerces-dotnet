// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticAttrNameError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Error caused by static attribute name.</summary>
    public class StaticAttrNameError : StaticNameError
    {
        /// <summary>Constructor for static attribute name error</summary>
        /// <param name="reason">is the reason for the error.</param>
        public StaticAttrNameError(string reason) : base(reason)
        {
        }
    }
}
