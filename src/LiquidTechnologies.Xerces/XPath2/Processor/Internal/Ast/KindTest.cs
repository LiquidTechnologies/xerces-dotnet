// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ast/KindTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Ast
{
    /// <summary>Class for KindTest operation.</summary>
    public abstract class KindTest : NodeTest
    {
        public abstract AnyType CreateTestType(ResultSequence rs);

        public abstract QName Name();

        public abstract bool IsWild { get; }

        public abstract Type XDMClassType { get; }
    }
}
