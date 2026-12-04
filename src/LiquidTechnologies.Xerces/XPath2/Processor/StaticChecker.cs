// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/StaticChecker.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Interface to static checker.</summary>
    public interface StaticChecker
    {
        /// <summary>checks XPathNode</summary>
        /// <exception cref="static">error.</exception>
        /// <param name="root">is an XPath node.</param>
        void Check(XPathNode root);
    }
}
