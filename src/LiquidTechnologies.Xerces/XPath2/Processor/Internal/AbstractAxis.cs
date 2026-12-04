// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/AbstractAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    public abstract class AbstractAxis : Axis
    {
        public virtual ResultSequence Iterate(NodeType node, DynamicContext dc)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();
            Collect(node, dc, rs.Iterator());

            return rs;
        }

        protected internal abstract void Collect(NodeType node, DynamicContext dc, ListIterator destination);

        // PORT: Axis member implemented by subclasses (Java leaves it undeclared).
        public abstract NodeType Principal_node_kind();
    }
}
