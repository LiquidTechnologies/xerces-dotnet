// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/UnExpr.java, xercesj/xpath20 commit be006f92).

using System;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Support for Unary expressions.</summary>
    public abstract class UnExpr : Expr
    {
        private Expr _arg;

        /// <summary>Constructor for UnExpr.</summary>
        /// <param name="arg">expression.</param>
        public UnExpr(Expr arg)
        {
            _arg = arg;
        }

        /// <summary>Support for Expression interface.</summary>
        /// <returns>Result of Expr operation.</returns>
        public virtual Expr Arg()
        {
            return _arg;
        }
    }
}
