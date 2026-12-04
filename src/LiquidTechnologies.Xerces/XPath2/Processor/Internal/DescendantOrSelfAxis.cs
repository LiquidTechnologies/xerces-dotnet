// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/DescendantOrSelfAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// The descendant-or-self axis contains the context node and the descendants of
    /// the context node.
    /// </summary>
    public class DescendantOrSelfAxis : ForwardAxis
    {
        /// <summary>
        /// Retrieve the the descendants of the context node and the context node
        /// itself.
        /// </summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {

            destination.Add(node);
            DescendantAxis da = new DescendantAxis();
            da.Collect(node, dc, destination);
        }
    }
}
