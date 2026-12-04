// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DOMLoaderException.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Exception caused by DOM loader.</summary>
    public class DOMLoaderException : XPathException
    {
        /// <summary>Constructor for DOM loader exception.</summary>
        /// <param name="reason">is the reason for the exception.</param>
        public DOMLoaderException(string reason) : base(reason)
        {
        }
    }
}
