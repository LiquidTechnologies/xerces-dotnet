// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/VarRef.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// Support for Variable Reference. A QName preceded by a $-sign is a variable
    /// reference.
    /// </summary>
    public class VarRef : PrimaryExpr
    {
        private QName _varname;

        /// <summary>Constructor for VarRef.</summary>
        /// <param name="name">QName.</param>
        public VarRef(QName name)
        {
            _varname = name;
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <summary>Support for QName interface.</summary>
        /// <returns>Result of QName operation.</returns>
        public virtual QName Name()
        {
            return _varname;
        }
    }
}
