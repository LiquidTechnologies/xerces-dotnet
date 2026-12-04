// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/Evaluator.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>interface to Evaluator</summary>
    public interface Evaluator
    {
        /// <summary>Evaluate the root node.</summary>
        /// <param name="root">is the XPath node.</param>
        /// <exception cref="DynamicError">dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        ResultSequence Evaluate(XPathNode root);
    }
}
