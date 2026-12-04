// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/CommentTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for Comment testing.</summary>
    public class CommentTest : KindTest
    {
        /// <summary>Support for Visitor interface.</summary>
        /// <returns>Result of Visitor operation.</returns>
        public override object Accept(XPathVisitor v)
        {
            return v.Visit(this);
        }

        public override AnyType CreateTestType(ResultSequence rs)
        {
            return null;
        }

        public override QName Name()
        {
            return null;
        }

        public override bool IsWild
        {
            get
            {
                return false;
            }
        }

        public override Type XDMClassType
        {
            get
            {
                return typeof(CommentType);
            }
        }
    }
}
