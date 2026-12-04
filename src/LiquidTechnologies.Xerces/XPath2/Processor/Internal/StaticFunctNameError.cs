// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/StaticFunctNameError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Error caused by static function name.</summary>
    public class StaticFunctNameError : StaticNameError
    {
        public const string FUNCTION_NOT_FOUND = "XPST0017";

        /// <summary>Constructor for static function name error</summary>
        /// <param name="reason">is the reason for the error.</param>
        public StaticFunctNameError(string reason) : base(FUNCTION_NOT_FOUND, reason)
        {
        }
    }
}
