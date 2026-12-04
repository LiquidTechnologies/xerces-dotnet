// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/Axis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// This is the interface class for an Axis.
    ///
    /// An axis defines the "direction of movement" for a step between a context node
    /// and another node that is reachable via the axis.
    /// </summary>
    public interface Axis
    {
        /// <summary>Get elements and attributes.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The result sequence.</returns>
        ResultSequence Iterate(NodeType node, DynamicContext dc);

        /// <summary>Get the principle kind of node.</summary>
        /// <returns>The principle node kind.</returns>
        NodeType Principal_node_kind();
    }
}
