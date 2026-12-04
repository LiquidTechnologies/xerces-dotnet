// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/AncestorAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// Returns the ancestors of the context node, this always includes the root
    /// node.
    /// </summary>
    public class AncestorAxis : ParentAxis
    {
        // XXX unify this with descendants axis ?
        /// <summary>Get the ancestors of the context node.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The nodes that are ancestors of the context node.</returns>
        public override ResultSequence Iterate(NodeType node, DynamicContext dc)
        {

            // get the parent
            ResultSequence rs = base.Iterate(node, dc);

            // no parent
            if (rs.Size() == 0)
                return rs;

            NodeType parent = (NodeType) rs.Get(0);

            // get ancestors of parent
            ResultSequence ances = Iterate(parent, dc);

            string.Concat(ances, rs);

            return ances;
        }
    }
}
