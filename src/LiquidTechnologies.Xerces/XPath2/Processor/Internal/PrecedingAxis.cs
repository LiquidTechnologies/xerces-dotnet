// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/PrecedingAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// the preceding axis contains all nodes that are descendants of the root of the
    /// tree in which the context node is found
    /// </summary>
    public class PrecedingAxis : ReverseAxis
    {
        /// <summary>returns preceding nodes of the context node</summary>
        /// <param name="node">is the node type.</param>
        /// <exception cref="dc">is the Dynamic context.</exception>
        /// <returns>the descendants of the context node</returns>
        public override ResultSequence Iterate(NodeType node, DynamicContext dc)
        {
            ResultSequence result = ResultSequenceFactory.Create_new();

            // get the parent
            NodeType parent = null;
            ParentAxis pa = new ParentAxis();
            ResultSequence rs = pa.Iterate(node, dc);
            if (rs.Size() == 1)
                parent = (NodeType) rs.Get(0);

            // get the preceding siblings of this node, and add them
            if (parent != null) {
                PrecedingSiblingAxis psa = new PrecedingSiblingAxis();
                rs = psa.Iterate(parent, dc);

                // for each sibling, get all its descendants
                DescendantAxis da = new DescendantAxis();
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    // add firstly this node to the result
                    NodeType precedingNodeTmp = (NodeType) i.Next();
                    result.Add(precedingNodeTmp);
                    // get descendants of this node, and add them to the result
                    ResultSequence desc = da.Iterate(precedingNodeTmp, dc);
                    string.Concat(result, desc);
                }

                // add preceding siblings of original context node & their descendants to the result
                rs = psa.Iterate(node, dc);
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    NodeType precedingNodeTmp = (NodeType) i.Next();
                    result.Add(precedingNodeTmp);
                    ResultSequence desc = da.Iterate(precedingNodeTmp, dc);
                    string.Concat(result, desc);
                }

                // we gotta repeat the story for the parent and add the results
                rs = Iterate(parent, dc);
                string.Concat(rs, result);
                result = rs;
            }

            return result;
        }
    }
}
