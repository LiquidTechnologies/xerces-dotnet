// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/ast/XPath.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Ast
{
    /// <summary>Support for XPath.</summary>
    public class XPath : XPathNode
    {
        private ICollection _exprs;

        /// <summary>Constructor for XPath.</summary>
        /// <param name="exprs">XPath expressions.</param>
        public XPath(ICollection exprs)
        {
            _exprs = exprs;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for Iterator interface.</summary>
        /// <returns>Result of Iterator operation.</returns>
        public virtual Iterator Iterator()
        {
            return _exprs.ToIterator();
        }
    }
}
