// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/XPathException.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>This exception is thrown when there is a problem with an XPath exception.</summary>
    public class XPathException : Exception
    {
        private string _reason;

        /// <summary>Constructor for XPathException</summary>
        /// <param name="reason">Is the reason why the exception has been thrown.</param>
        public XPathException(string reason)
        {
            _reason = reason;
        }

        /// <summary>The reason why the exception has been thrown.</summary>
        /// <returns>the reason why the exception has been throw.</returns>
        public virtual string Reason()
        {
            return _reason;
        }

        public override string Message
        {
            get
            {
                return _reason;
            }
        }
    }
}
