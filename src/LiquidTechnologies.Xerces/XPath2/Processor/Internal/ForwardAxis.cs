// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/ForwardAxis.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// An axis that only ever contains the context node or nodes that are after the
    /// context node in document order is a forward axis.
    /// </summary>
    public abstract class ForwardAxis : AbstractAxis
    {
        // "default" type is element....
        // remember to override for attribute and namespce axis tho!
        /// <summary>Return the new Element Type</summary>
        /// <returns>The element type.</returns>
        public override NodeType Principal_node_kind()
        {
            return new ElementType();
        }
    }
}
