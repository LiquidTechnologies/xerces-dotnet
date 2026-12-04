// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/XPathError.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>This error is thrown when there is a problem with an XPath exception.</summary>
    public class XPathError : Exception
    {
        private string _reason;

        /// <summary>Constructor for XPathError</summary>
        /// <param name="reason">Is the reason why the error has been thrown.</param>
        public XPathError(string reason)
        {
            _reason = reason;
        }

        /// <summary>The reason why the error has been thrown.</summary>
        /// <returns>the reason why the error has been throw.</returns>
        public virtual string Reason()
        {
            return _reason;
        }
    }
}
