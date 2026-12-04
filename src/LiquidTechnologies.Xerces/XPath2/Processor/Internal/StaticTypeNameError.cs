// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticTypeNameError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Static type name error class.</summary>
    public class StaticTypeNameError : StaticNameError
    {
        public const string TYPE_NOT_FOUND = "XPST0051";

        /// <summary>Constructor.</summary>
        /// <param name="reason">is the reason for the error.</param>
        public StaticTypeNameError(string reason) : base(TYPE_NOT_FOUND, reason)
        {
        }
    }
}
