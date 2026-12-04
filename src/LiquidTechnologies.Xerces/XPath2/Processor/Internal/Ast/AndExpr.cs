// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/AndExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// Class for binary operation And. The value of an and-expression is determined
    /// by the effective boolean values (EBV's) of its operands.
    /// </summary>
    public class AndExpr : BinExpr
    {
        /// <summary>Constructor for AndExpr.</summary>
        /// <param name="l">input1 xpath expression.</param>
        /// <param name="r">input2 xpath expression.</param>
        public AndExpr(Expr l, Expr r) : base(l, r)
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
