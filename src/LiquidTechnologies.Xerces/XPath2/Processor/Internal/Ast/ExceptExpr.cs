// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/ExceptExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// The except operator takes two node sequences as operands and returns a
    /// sequence containing all the nodes that occur in the first operand but not in
    /// the second operand.
    /// </summary>
    public class ExceptExpr : BinExpr
    {
        /// <summary>Constructor for ExceptExpr.</summary>
        /// <param name="l">input1 xpath expression/variable.</param>
        /// <param name="r">input2 xpath expression/variable.</param>
        public ExceptExpr(Expr l, Expr r) : base(l, r)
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
