// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/XPathNode.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for a XPathNode object.</summary>
    public abstract class XPathNode
    {
        /// <summary>Support for Visitor interface.</summary>
        public abstract object Accept(XPathVisitor v);
    }
}
