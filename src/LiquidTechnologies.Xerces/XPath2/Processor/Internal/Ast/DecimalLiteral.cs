// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/DecimalLiteral.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>
    /// The value of a numeric literal containing "." but no e or E character is an
    /// atomic value of type xs:decimal
    /// </summary>
    public class DecimalLiteral : NumericLiteral
    {
        private XSDecimal _value;

        /// <summary>Constructor for DecimalLiteral</summary>
        /// <param name="value">double value</param>
        public DecimalLiteral(BigDecimal value)
        {
            _value = new XSDecimal(value);
        }

        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        /// <returns>xs:decimal value</returns>
        public virtual XSDecimal Value()
        {
            return _value;
        }
    }
}
