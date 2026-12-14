/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/NodeIteratorImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// DefaultNodeIterator implements a NodeIterator, which iterates a
    ///  DOM tree in the expected depth first way.
    ///
    ///  The whatToShow and filter functionality is implemented as expected.
    ///
    ///  This class also has method removeNode to enable iterator "fix-up"
    ///  on DOM remove. It is expected that the DOM implementation call removeNode
    ///  right before the actual DOM transformation. If not called by the DOM,
    ///  the client could call it before doing the removal.
    /// </summary>
    public class NodeIteratorImpl : NodeIterator
    {
        //
        // Data
        //
        /// <summary>The DocumentImpl which created this iterator, so it can be detached.</summary>
        private DocumentImpl fDocument;

        /// <summary>The root.</summary>
        private Node fRoot;

        /// <summary>The whatToShow mask.</summary>
        private int fWhatToShow = NodeFilterConstants.SHOW_ALL;

        /// <summary>The NodeFilter reference.</summary>
        private NodeFilter fNodeFilter;

        /// <summary>If detach is called, the fDetach flag is true, otherwise flase.</summary>
        private bool fDetach = false;

        //
        // Iterator state - current node and direction.
        //
        // Note: The current node and direction are sufficient to implement
        // the desired behaviour of the current pointer being _between_
        // two nodes. The fCurrentNode is actually the last node returned,
        // and the
        // direction is whether the pointer is in front or behind this node.
        // (usually akin to whether the node was returned via nextNode())
        // (eg fForward = true) or previousNode() (eg fForward = false).
        // Note also, if removing a Node, the fCurrentNode
        // can be placed on a Node which would not pass filters.
        /// <summary>The last Node returned.</summary>
        private Node fCurrentNode;

        /// <summary>
        /// The direction of the iterator on the fCurrentNode.
        ///  <pre>
        ///  nextNode()  ==      fForward = true;
        ///  previousNode() ==   fForward = false;
        ///  </pre>
        /// </summary>
        private bool fForward = true;

        /// <summary>When TRUE, the children of entites references are returned in the iterator.</summary>
        private bool fEntityReferenceExpansion;

        //
        // Constructor
        //
        /// <summary>Public constructor</summary>
        public NodeIteratorImpl(DocumentImpl document, Node root, int whatToShow, NodeFilter nodeFilter, bool entityReferenceExpansion)
        {
            fDocument = document;
            fRoot = root;
            fCurrentNode = null;
            fWhatToShow = whatToShow;
            fNodeFilter = nodeFilter;
            fEntityReferenceExpansion = entityReferenceExpansion;
        }

        public virtual Node Root
        {
            get
            {
                return fRoot;
            }
        }

        // Implementation Note: Note that the iterator looks at whatToShow
        // and filter values at each call, and therefore one _could_ add
        // setters for these values and alter them while iterating!
        /// <summary>Return the whatToShow value</summary>
        public virtual int WhatToShow
        {
            get
            {
                return fWhatToShow;
            }
        }

        /// <summary>Return the filter</summary>
        public virtual NodeFilter Filter
        {
            get
            {
                return fNodeFilter;
            }
        }

        /// <summary>Return whether children entity references are included in the iterator.</summary>
        public virtual bool ExpandEntityReferences
        {
            get
            {
                return fEntityReferenceExpansion;
            }
        }

        /// <summary>
        /// Return the next Node in the Iterator. The node is the next node in
        ///  depth-first order which also passes the filter, and whatToShow.
        ///  If there is no next node which passes these criteria, then return null.
        /// </summary>
        public virtual Node NextNode()
        {

            if( fDetach) {
                throw new DOMException(
                DOMException.INVALID_STATE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
            }

            // if root is null there is no next node.
            if (fRoot == null) return null;

            Node nextNode = fCurrentNode;
            bool accepted = false; // the next node has not been accepted.

            while (!accepted) {

                // if last direction is not forward, repeat node.
                if (!fForward && nextNode!=null) {
                    //System.out.println("nextNode():!fForward:"+fCurrentNode.getNodeName());
                    nextNode = fCurrentNode;
                } else {
                // else get the next node via depth-first
                    if (!fEntityReferenceExpansion
                        && nextNode != null
                        && nextNode.NodeType == NodeConstants.ENTITY_REFERENCE_NODE) {
                        nextNode = NextNode(nextNode, false);
                    } else {
                        nextNode = NextNode(nextNode, true);
                    }
                }

                fForward = true; //REVIST: should direction be set forward before null check?

                // nothing in the list. return null.
                if (nextNode == null) return null;

                // does node pass the filters and whatToShow?
                accepted = AcceptNode(nextNode);
                if (accepted) {
                    // if so, then the node is the current node.
                    fCurrentNode = nextNode;
                    return fCurrentNode;
                } else
                    goto accepted_loop_continue;

                accepted_loop_continue: ;
            } // while (!accepted) {

            // no nodes, or no accepted nodes.
            return null;
        }

        /// <summary>
        /// Return the previous Node in the Iterator. The node is the next node in
        ///  _backwards_ depth-first order which also passes the filter, and whatToShow.
        /// </summary>
        public virtual Node PreviousNode()
        {

            if( fDetach) {
                throw new DOMException(
                DOMException.INVALID_STATE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_STATE_ERR", null));
            }

            // if the root is null, or the current node is null, return null.
            if (fRoot == null || fCurrentNode == null) return null;

            Node previousNode = fCurrentNode;
            bool accepted = false;

            while (!accepted) {

                if (fForward && previousNode != null) {
                    //repeat last node.
                    previousNode = fCurrentNode;
                } else {
                    // get previous node in backwards depth first order.
                    previousNode = PreviousNode(previousNode);
                }

                // we are going backwards
                fForward = false;

                // if the new previous node is null, we're at head or past the root,
                // so return null.
                if (previousNode == null) return null;

                // check if node passes filters and whatToShow.
                accepted = AcceptNode(previousNode);
                if (accepted) {
                    // if accepted, update the current node, and return it.
                    fCurrentNode = previousNode;
                    return fCurrentNode;
                } else
                    goto accepted_loop_continue;
                accepted_loop_continue: ;
            }
            // there are no nodes?
            return null;
        }

        /// <summary>The node is accepted if it passes the whatToShow and the filter.</summary>
        internal virtual bool AcceptNode(Node node)
        {

            if (fNodeFilter == null) {
                return ( fWhatToShow & (1 << node.NodeType-1)) != 0 ;
            } else {
                return ((fWhatToShow & (1 << node.NodeType-1)) != 0 )
                    && fNodeFilter.AcceptNode(node) == NodeFilterConstants.FILTER_ACCEPT;
            }
        }

        /// <summary>Return node, if matches or any parent if matches.</summary>
        internal virtual Node MatchNodeOrParent(Node node)
        {
            // Additions and removals in the underlying data structure may occur
            // before any iterations, and in this case the reference_node is null.
            if (fCurrentNode == null) return null;

            // check if the removed node is an _ancestor_ of the
            // reference node
            for (Node n = fCurrentNode; n != fRoot; n = n.ParentNode) {
                if (node == n) return n;
            }
            return null;
        }

        /// <summary>
        /// The method nextNode(Node, boolean) returns the next node
        ///  from the actual DOM tree.
        ///
        ///  The boolean visitChildren determines whether to visit the children.
        ///  The result is the nextNode.
        /// </summary>
        internal virtual Node NextNode(Node node, bool visitChildren)
        {

            if (node == null) return fRoot;

            Node result;
            // only check children if we visit children.
            if (visitChildren) {
                //if hasChildren, return 1st child.
                if (node.HasChildNodes()) {
                    result = node.FirstChild;
                    return result;
                }
            }

            if (node == fRoot) { //if Root has no kids
                return null;
            }

            // if hasSibling, return sibling
            result = node.NextSibling;
            if (result != null) return result;


            // return parent's 1st sibling.
            Node parent = node.ParentNode;
            while (parent != null && parent != fRoot) {
                result = parent.NextSibling;
                if (result != null) {
                    return result;
                } else {
                    parent = parent.ParentNode;
                }

            } // while (parent != null && parent != fRoot) {

            // end of list, return null
            return null;
        }

        /// <summary>
        /// The method previousNode(Node) returns the previous node
        ///  from the actual DOM tree.
        /// </summary>
        internal virtual Node PreviousNode(Node node)
        {

            Node result;

            // if we're at the root, return null.
            if (node == fRoot) return null;

            // get sibling
            result = node.PreviousSibling;
            if (result == null) {
                //if 1st sibling, return parent
                result = node.ParentNode;
                return result;
            }

            // if sibling has children, keep getting last child of child.
            if (result.HasChildNodes()
                && !(!fEntityReferenceExpansion
                    && result != null
                    && result.NodeType == NodeConstants.ENTITY_REFERENCE_NODE))

            {
                while (result.HasChildNodes()) {
                    result = result.LastChild;
                }
            }

            return result;
        }

        /// <summary>
        /// Fix-up the iterator on a remove. Called by DOM or otherwise,
        ///  before an actual DOM remove.
        /// </summary>
        public virtual void RemoveNode(Node node)
        {

            // Implementation note: Fix-up means setting the current node properly
            // after a remove.

            if (node == null) return;

            Node deleted = MatchNodeOrParent(node);

            if (deleted == null) return;

            if (fForward) {
                fCurrentNode = PreviousNode(deleted);
            } else
            // if (!fForward)
            {
                Node next = NextNode(deleted, false);
                if (next!=null) {
                    // normal case: there _are_ nodes following this in the iterator.
                    fCurrentNode = next;
                } else {
                    // the last node in the iterator is to be removed,
                    // so we set the current node to be the previous one.
                    fCurrentNode = PreviousNode(deleted);
                    fForward = true;
                }

            }
        }

        public virtual void Detach()
        {
            fDetach = true;
            fDocument.RemoveNodeIterator(this);
        }
    }
}
