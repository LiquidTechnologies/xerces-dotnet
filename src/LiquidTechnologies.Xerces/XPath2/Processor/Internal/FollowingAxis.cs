// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/FollowingAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// the following axis contains the context node's following siblings, those
    /// children of the context node's parent that occur after the context node in
    /// document order.
    /// </summary>
    public class FollowingAxis : ForwardAxis
    {
        /// <summary>Return the result of FollowingAxis expression</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        /// <returns>The result of FollowingAxis.</returns>
        public override ResultSequence Iterate(NodeType node, DynamicContext dc)
        {
            ResultSequence result = ResultSequenceFactory.Create_new();

            // get the parent
            NodeType parent = null;
            ParentAxis pa = new ParentAxis();
            ResultSequence rs = pa.Iterate(node, dc);
            if (rs.Size() == 1)
                parent = (NodeType) rs.Get(0);

            DescendantAxis da = new DescendantAxis();

            // get the following siblings & their descendants for this node and add them
            FollowingSiblingAxis fsa = new FollowingSiblingAxis();
            rs = fsa.Iterate(node, dc);
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                NodeType followingSiblingTemp = (NodeType) i.Next();
                result.Add(followingSiblingTemp);
                ResultSequence desc = da.Iterate(followingSiblingTemp, dc);
                string.Concat(result, desc);
            }

            // if we got a parent, we gotta repeat the story for the parent and add the results
            if (parent != null) {
                rs = Iterate(parent, dc);
                string.Concat(result, rs);
            }

            return result;
        }

        /// <summary>Retrieves the context node's attributes.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {
        }
    }
}
