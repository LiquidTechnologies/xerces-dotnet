// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/SelfAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Create a result sequence that contains the context node</summary>
    public class SelfAxis : ForwardAxis
    {
        /// <summary>create new rs and add the context node to it</summary>
        /// <param name="node">is the node type</param>
        /// <param name="dc">is the dynamic context</param>
        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {

            destination.Add(node);
        }
    }
}
