// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/InstOfExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// The boolean operator 'instance of' takes the value of its first operand and
    /// matches its type to the SequenceType in its second operand, according to the
    /// rules for SequenceType matching.
    /// </summary>
    public class InstOfExpr : BinExpr
    {
        /// <summary>Constructor for InstOfExpr.</summary>
        /// <param name="l">input xpath expression/variable.</param>
        /// <param name="r">SequenceType to check l against.</param>
        public InstOfExpr(Expr l, SequenceType r) : base(l, r)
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
