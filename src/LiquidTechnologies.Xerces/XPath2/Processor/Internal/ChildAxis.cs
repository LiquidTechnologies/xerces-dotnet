// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ChildAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>The child axis contains the children of the context node.</summary>
    public class ChildAxis : ForwardAxis
    {
        /// <summary>Retrieves the context node's children.</summary>
        /// <param name="node">is the type of node.</param>
        /// <param name="dc">is the dynamic context.</param>
        protected internal override void Collect(NodeType node, DynamicContext dc, ListIterator destination)
        {
            NodeList nl = null;

            // only document and element nodes have children
            if (node is DocType) {
                nl = ((DocType) node).Value().ChildNodes;
            }
            if (node is ElementType)
                nl = ((ElementType) node).Value().ChildNodes;

            // add the children to the result
            if (nl != null) {
                for (int i = 0; i < nl.Length; i++) {
                    Node dnode = nl.Item(i);
                    NodeType n = null;
                    try {
                        n = NodeType.Dom_to_xpath(dnode);
                    } catch (NullReferenceException) {
                        n = NodeType.Dom_to_xpath(dnode);
                    }

                    destination.Add(n);
                }
            }
        }
    }
}
