// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/UnionExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// The union class takes two node sequences as operands and return a sequence
    /// containing all the nodes that occur in either of the operands.
    /// </summary>
    public class UnionExpr : BinExpr
    {
        /// <summary>Constructor for UnionExpr.</summary>
        /// <param name="l">input1 xpath expression/variable.</param>
        /// <param name="r">unput2 xpath expression/variable.</param>
        public UnionExpr(Expr l, Expr r) : base(l, r)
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
