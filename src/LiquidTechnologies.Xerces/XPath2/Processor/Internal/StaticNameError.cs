// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticNameError.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Error caused by static name.</summary>
    public class StaticNameError : StaticError
    {
        public const string NAME_NOT_FOUND = "XPST0008";

        public const string PREFIX_NOT_FOUND = "XPST0081";

        /// <summary>Constructor for static name error</summary>
        /// <param name="code">is the code.</param>
        /// <param name="reason">is the reason for the error.</param>
        public StaticNameError(string code, string reason) : base(code, reason)
        {
        }

        /// <summary>Constructor for static name error</summary>
        /// <param name="reason">is the reason for the error.</param>
        public StaticNameError(string reason) : this(NAME_NOT_FOUND, reason)
        {
        }
    }
}
