// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/XPathParser.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Ast;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>This is an interface class for the XPath parser.</summary>
    public interface XPathParser
    {
        /// <summary>Constructor for the XPath parser interface.</summary>
        /// <param name="xpath">is the input XPath to be parsed.</param>
        /// <exception cref="XPathParserException">XPath parser exception.</exception>
        /// <returns>The parsed XPath.</returns>
        XPath Parse(string xpath);

        /// <summary>Constructor for the XPath parser interface.</summary>
        /// <param name="xpath">is the input XPath to be parsed.</param>
        /// <param name="isRootlessAccess">if 'true' then PsychoPath engine can't parse xpath expressions starting with / or //.</param>
        /// <exception cref="XPathParserException">XPath parser exception.</exception>
        /// <returns>The parsed XPath.</returns>
        XPath Parse(string xpath, bool isRootlessAccess);
    }
}
