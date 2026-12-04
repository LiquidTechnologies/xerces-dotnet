// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/OrExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Or operation.</summary>
    public class OrExpr : BinExpr
    {
        /// <summary>Constructor for OrExpr.</summary>
        /// <param name="l">left expression.</param>
        /// <param name="r">right expression.</param>
        public OrExpr(Expr l, Expr r) : base(l, r)
        {
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Resulf of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }
    }
}
