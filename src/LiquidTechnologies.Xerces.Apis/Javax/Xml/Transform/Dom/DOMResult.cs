/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: DOMResult.java 569995 2007-08-27 04:31:06Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/dom/DOMResult.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.ResultConstants;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom
{
    /// <summary>
    /// Acts as a holder for a transformation result tree in the form of a Document Object Model (DOM) tree.
    ///
    /// If no output DOM source is set, the transformation will create a Document node as the holder for the result of the transformation,
    /// which may be retrieved with <see cref="Node"/>.
    /// </summary>
    public class DOMResult : Result
    {
        /// <summary>
        /// If <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerFactory.GetFeature"/>
        /// returns <c>true</c> when passed this value as an argument,
        /// the <c>Transformer</c> supports <c>Result</c> output of this type.
        /// </summary>
        public const string FEATURE = "http://javax.xml.transform.dom.DOMResult/feature";

        /// <summary>
        /// Zero-argument default constructor.
        ///
        /// <c>node</c>,
        /// <c>siblingNode</c> and
        /// <c>systemId</c>
        /// will be set to <c>null</c>.
        /// </summary>
        public DOMResult()
        {
            Node = null;
            NextSibling = null;
            SystemId = null;
        }

        /// <summary>
        /// Use a DOM node to create a new output target.
        ///
        /// In practice, the node should be
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Document"/> node,
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DocumentFragment"/> node, or
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Element"/> node.
        /// In other words, a node that accepts children.
        ///
        /// <c>siblingNode</c> and
        /// <c>systemId</c>
        /// will be set to <c>null</c>.
        /// </summary>
        /// <param name="node">The DOM node that will contain the result tree.</param>
        public DOMResult(Node? node)
        {
            Node = node;
            NextSibling = null;
            SystemId = null;
        }

        /// <summary>
        /// Use a DOM node to create a new output target with the specified System ID.
        ///
        /// In practice, the node should be
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Document"/> node,
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DocumentFragment"/> node, or
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Element"/> node.
        /// In other words, a node that accepts children.
        ///
        /// <c>siblingNode</c> will be set to <c>null</c>.
        /// </summary>
        /// <param name="node">The DOM node that will contain the result tree.</param>
        /// <param name="systemId">The system identifier which may be used in association with this node.</param>
        public DOMResult(Node? node, string? systemId)
        {
            Node = node;
            NextSibling = null;
            SystemId = systemId;
        }

        /// <summary>
        /// Use a DOM node to create a new output target specifying the child node where the result nodes should be inserted before.
        ///
        /// In practice, <c>node</c> and <c>nextSibling</c> should be
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Document"/> node,
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DocumentFragment"/> node, or
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Element"/> node.
        /// In other words, a node that accepts children.
        ///
        /// Use <c>nextSibling</c> to specify the child node
        /// where the result nodes should be inserted before.
        /// If <c>nextSibling</c> is not a sibling of <c>node</c>,
        /// then an <c>IllegalArgumentException</c> is thrown.
        /// If <c>node</c> is <c>null</c> and <c>nextSibling</c> is not <c>null</c>,
        /// then an <c>IllegalArgumentException</c> is thrown.
        /// If <c>nextSibling</c> is <c>null</c>,
        /// then the behavior is the same as calling <see cref="DOMResult(Node">node)</see>,
        /// i.e. append the result nodes as the last child of the specified <c>node</c>.
        ///
        /// <c>systemId</c> will be set to <c>null</c>.
        /// </summary>
        /// <param name="node">The DOM node that will contain the result tree.</param>
        /// <param name="nextSibling">The child node where the result nodes should be inserted before.</param>
        /// <exception cref="ArgumentException">If <c>nextSibling</c> is not a sibling of <c>node</c>.</exception>
        /// <exception cref="ArgumentException">If <c>node</c> is <c>null</c> and <c>nextSibling</c> is not <c>null</c>.</exception>
        public DOMResult(Node? node, Node? nextSibling)
        {

            // does the corrent parent/child relationship exist?
            if (nextSibling != null) {
                // cannot be a sibling of a null node
                if (node == null) {
                    throw new ArgumentException("Cannot create a DOMResult when the nextSibling is contained by the \"null\" node.");
                }

                // nextSibling contained by node?
                if ((node.CompareDocumentPosition(nextSibling)&NodeConstants.DOCUMENT_POSITION_CONTAINED_BY)==0) {
                    throw new ArgumentException("Cannot create a DOMResult when the nextSibling is not contained by the node.");
                }
            }

            Node = node;
            NextSibling = nextSibling;
            SystemId = null;
        }

        /// <summary>
        /// Use a DOM node to create a new output target specifying the child node where the result nodes should be inserted before and
        /// the specified System ID.
        ///
        /// In practice, <c>node</c> and <c>nextSibling</c> should be
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Document"/> node,
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DocumentFragment"/> node, or a
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Element"/> node.
        /// In other words, a node that accepts children.
        ///
        /// Use <c>nextSibling</c> to specify the child node
        /// where the result nodes should be inserted before.
        /// If <c>nextSibling</c> is not a sibling of <c>node</c>,
        /// then an <c>IllegalArgumentException</c> is thrown.
        /// If <c>node</c> is <c>null</c> and <c>nextSibling</c> is not <c>null</c>,
        /// then an <c>IllegalArgumentException</c> is thrown.
        /// If <c>nextSibling</c> is <c>null</c>,
        /// then the behavior is the same as calling <see cref="DOMResult(Node">node, String systemId)</see>,
        /// i.e. append the result nodes as the last child of the specified node and use the specified System ID.
        /// </summary>
        /// <param name="node">The DOM node that will contain the result tree.</param>
        /// <param name="nextSibling">The child node where the result nodes should be inserted before.</param>
        /// <param name="systemId">The system identifier which may be used in association with this node.</param>
        /// <exception cref="ArgumentException">If <c>nextSibling</c> is not a sibling of <c>node</c>.</exception>
        /// <exception cref="ArgumentException">If <c>node</c> is <c>null</c> and <c>nextSibling</c> is not <c>null</c>.</exception>
        public DOMResult(Node? node, Node? nextSibling, string? systemId)
        {

            // does the current parent/child relationship exist?
            if (nextSibling != null) {
                // cannot be a sibling of a null node
                if (node == null) {
                    throw new ArgumentException("Cannot create a DOMResult when the nextSibling is contained by the \"null\" node.");
                }

                // nextSibling contained by node?
                if ((node.CompareDocumentPosition(nextSibling)&NodeConstants.DOCUMENT_POSITION_CONTAINED_BY)==0) {
                    throw new ArgumentException("Cannot create a DOMResult when the nextSibling is not contained by the node.");
                }
            }

            Node = node;
            NextSibling = nextSibling;
            SystemId = systemId;
        }

        /// <summary>
        /// Get the node that will contain the result DOM tree.
        ///
        /// If no node was set via
        /// <see cref="DOMResult(Node">node)</see>,
        /// <see cref="DOMResult(Node">node, String systeId)</see>,
        /// <see cref="DOMResult(Node">node, Node nextSibling)</see>,
        /// <see cref="DOMResult(Node">node, Node nextSibling, String systemId)</see> or
        /// <see cref="SetNode(Node">node)</see>,
        /// then the node will be set by the transformation, and may be obtained from this method once the transformation is complete.
        /// Calling this method before the transformation will return <c>null</c>.
        /// </summary>
        /// <returns>The node to which the transformation will be appended.</returns>
        public virtual Node? Node
        {
            get
            {
                return node;
            }
            // <summary>
            // Set the node that will contain the result DOM tree.
            //
            // In practice, the node should be
            // a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Document"/> node,
            // a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DocumentFragment"/> node, or
            // a <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Element"/> node.
            // In other words, a node that accepts children.
            //
            // An <c>IllegalStateException</c> is thrown if <c>nextSibling</c> is not <c>null</c> and
            // <c>node</c> is not a parent of <c>nextSibling</c>.
            // An <c>IllegalStateException</c> is thrown if <c>node</c> is <c>null</c> and
            // <c>nextSibling</c> is not <c>null</c>.
            // </summary>
            // <param name="node">The node to which the transformation will be appended.</param>
            // <exception cref="InvalidOperationException">
            // If <c>nextSibling</c> is not <c>null</c> and
            //   <c>nextSibling</c> is not a child of <c>node</c>.
            // </exception>
            // <exception cref="InvalidOperationException">
            // If <c>node</c> is <c>null</c> and
            //   <c>nextSibling</c> is not <c>null</c>.
            // </exception>
            set
            {
                // does the corrent parent/child relationship exist?
                if (nextSibling != null) {
                    // cannot be a sibling of a null node
                    if (value == null) {
                        throw new InvalidOperationException("Cannot create a DOMResult when the nextSibling is contained by the \"null\" node.");
                    }

                    // nextSibling contained by node?
                    if ((value.CompareDocumentPosition(nextSibling)&NodeConstants.DOCUMENT_POSITION_CONTAINED_BY)==0) {
                        throw new ArgumentException("Cannot create a DOMResult when the nextSibling is not contained by the node.");
                    }
                }

                this.node = value;
            }
        }

        /// <summary>
        /// Get the child node before which the result nodes will be inserted.
        ///
        /// If no node was set via
        /// <see cref="DOMResult(Node">node, Node nextSibling)</see>,
        /// <see cref="DOMResult(Node">node, Node nextSibling, String systemId)</see> or
        /// <see cref="SetNextSibling(Node">nextSibling)</see>,
        /// then <c>null</c> will be returned.
        /// </summary>
        /// <returns>The child node before which the result nodes will be inserted.</returns>
        public virtual Node? NextSibling
        {
            get
            {
                return nextSibling;
            }
            // <summary>
            // Set the child node before which the result nodes will be inserted.
            //
            // Use <c>nextSibling</c> to specify the child node
            // before which the result nodes should be inserted.
            // If <c>nextSibling</c> is not a descendant of <c>node</c>,
            // then an <c>IllegalArgumentException</c> is thrown.
            // If <c>node</c> is <c>null</c> and <c>nextSibling</c> is not <c>null</c>,
            // then an <c>IllegalStateException</c> is thrown.
            // If <c>nextSibling</c> is <c>null</c>,
            // then the behavior is the same as calling <see cref="DOMResult(Node">node)</see>,
            // i.e. append the result nodes as the last child of the specified <c>node</c>.
            // </summary>
            // <param name="nextSibling">The child node before which the result nodes will be inserted.</param>
            // <exception cref="ArgumentException">If <c>nextSibling</c> is not a descendant of <c>node</c>.</exception>
            // <exception cref="InvalidOperationException">If <c>node</c> is <c>null</c> and <c>nextSibling</c> is not <c>null</c>.</exception>
            set
            {

                // does the corrent parent/child relationship exist?
                if (value != null) {
                    // cannot be a sibling of a null node
                    if (node == null) {
                        throw new InvalidOperationException("Cannot create a DOMResult when the nextSibling is contained by the \"null\" node.");
                    }

                    // nextSibling contained by node?
                    if ((node.CompareDocumentPosition(value)&NodeConstants.DOCUMENT_POSITION_CONTAINED_BY)==0) {
                        throw new ArgumentException("Cannot create a DOMResult when the nextSibling is not contained by the node.");
                    }
                }

                this.nextSibling = value;
            }
        }

        /// <summary>
        /// Get the System Identifier.
        ///
        /// If no System ID was set via
        /// <see cref="DOMResult(Node">node, String systemId)</see>,
        /// <see cref="DOMResult(Node">node, Node nextSibling, String systemId)</see> or
        /// <see cref="SetSystemId(String">systemId)</see>,
        /// then <c>null</c> will be returned.
        /// </summary>
        /// <returns>The system identifier.</returns>
        public virtual string? SystemId
        {
            get
            {
                return systemId;
            }
            // <summary>Set the systemId that may be used in association with the node.</summary>
            // <param name="systemId">The system identifier as a URI string.</param>
            set
            {
                this.systemId = value;
            }
        }

        //////////////////////////////////////////////////////////////////////
        // Internal state.
        //////////////////////////////////////////////////////////////////////
        /// <summary>The node to which the transformation will be appended.</summary>
        private Node? node = null;

        /// <summary>The child node before which the result nodes will be inserted.</summary>
        private Node? nextSibling = null;

        /// <summary>The System ID that may be used in association with the node.</summary>
        private string? systemId = null;
    }
}
