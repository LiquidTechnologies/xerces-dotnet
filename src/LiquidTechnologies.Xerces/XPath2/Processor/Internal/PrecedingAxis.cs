/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi  - bug 353373 - "preceding" & "following" axes behavior is erroneous
 *******************************************************************************/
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
                    result.Concat(desc);
                }

                // add preceding siblings of original context node & their descendants to the result
                rs = psa.Iterate(node, dc);
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    NodeType precedingNodeTmp = (NodeType) i.Next();
                    result.Add(precedingNodeTmp);
                    ResultSequence desc = da.Iterate(precedingNodeTmp, dc);
                    result.Concat(desc);
                }

                // we gotta repeat the story for the parent and add the results
                rs = Iterate(parent, dc);
                rs.Concat(result);
                result = rs;
            }

            return result;
        }
    }
}
