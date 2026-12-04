// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/AddExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// Class for binary operation Add, takes 2 inputs and returns the combined
    /// value.
    /// </summary>
    public class AddExpr : BinExpr
    {
        /// <summary>Constructor for AddExpr</summary>
        /// <param name="l">input1 xpath expression/variable.</param>
        /// <param name="r">input2 xpath expression/variable.</param>
        public AddExpr(Expr l, Expr r) : base(l, r)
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
