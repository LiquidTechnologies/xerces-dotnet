// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/CupError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Error caused by CUP Parser.</summary>
    public class CupError : XPathError
    {
        /// <summary>Constructor for CUP error.</summary>
        /// <param name="reason">is the reason for the error.</param>
        public CupError(string reason) : base(reason)
        {
        }
    }
}
