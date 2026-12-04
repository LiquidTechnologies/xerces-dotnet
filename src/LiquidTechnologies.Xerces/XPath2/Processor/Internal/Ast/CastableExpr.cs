// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/CastableExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// A class that tests whether a given value is castable into a given type. This
    /// can be used to select an appropriate type for processing a given value.
    /// </summary>
    public class CastableExpr : BinExpr
    {
        /// <summary>Constructor of CastableExpr</summary>
        /// <param name="l">input xpath expression/variable.</param>
        /// <param name="r">SingleType to check l against.</param>
        public CastableExpr(Expr l, SingleType r) : base(l, r)
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }
    }
}
