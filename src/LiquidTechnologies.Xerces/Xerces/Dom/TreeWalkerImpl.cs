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
// (org/apache/xerces/dom/TreeWalkerImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>This class implements the TreeWalker interface.</summary>
    public class TreeWalkerImpl : TreeWalker
    {
        //
        // Data
        //
        /// <summary>When TRUE, the children of entites references are returned in the iterator.</summary>
        private bool fEntityReferenceExpansion = false;

        /// <summary>The whatToShow mask.</summary>
        internal int fWhatToShow = NodeFilterConstants.SHOW_ALL;

        /// <summary>The NodeFilter reference.</summary>
        internal NodeFilter fNodeFilter;

        /// <summary>The current Node.</summary>
        internal Node fCurrentNode;

        /// <summary>The root Node.</summary>
        internal Node fRoot;

        /// <summary>Use Node.isSameNode() to check if one node is the same as another.</summary>
        private bool fUseIsSameNode;

        //
        // Implementation Note: No state is kept except the data above
        // (fWhatToShow, fNodeFilter, fCurrentNode, fRoot) such that
        // setters could be created for these data values and the
        // implementation will still work.
        
        
        //
        // Constructor
        //
        /// <summary>Public constructor</summary>
        public TreeWalkerImpl(Node root, int whatToShow, NodeFilter nodeFilter, bool entityReferenceExpansion)
        {
            fCurrentNode = root;
            fRoot = root;
            fUseIsSameNode = UseIsSameNode(root);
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

        /// <summary>Return the whatToShow value</summary>
        public virtual int WhatToShow
        {
            get
            {
                return fWhatToShow;
            }
        }

        public virtual void SetWhatShow(int whatToShow)
        {
            fWhatToShow = whatToShow;
        }

        /// <summary>Return the NodeFilter</summary>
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

        /// <summary>Return the current Node.</summary>
        public virtual Node CurrentNode
        {
            get
            {
                return fCurrentNode;
            }
            // <summary>Return the current Node.</summary>
            set
            {
                if (value == null) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                      throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }

                fCurrentNode = value;
            }
        }

        /// <summary>
        /// Return the parent Node from the current node,
        ///  after applying filter, whatToshow.
        ///  If result is not null, set the current Node.
        /// </summary>
        public virtual Node ParentNode()
        {

            if (fCurrentNode == null) return null;

            Node node = GetParentNode(fCurrentNode);
            if (node !=null) {
                fCurrentNode = node;
            }
            return node;
        }

        /// <summary>
        /// Return the first child Node from the current node,
        ///  after applying filter, whatToshow.
        ///  If result is not null, set the current Node.
        /// </summary>
        public virtual Node FirstChild()
        {

            if (fCurrentNode == null) return null;

            Node node = GetFirstChild(fCurrentNode);
            if (node !=null) {
                fCurrentNode = node;
            }
            return node;
        }

        /// <summary>
        /// Return the last child Node from the current node,
        ///  after applying filter, whatToshow.
        ///  If result is not null, set the current Node.
        /// </summary>
        public virtual Node LastChild()
        {

            if (fCurrentNode == null) return null;

            Node node = GetLastChild(fCurrentNode);
            if (node !=null) {
                fCurrentNode = node;
            }
            return node;
        }

        /// <summary>
        /// Return the previous sibling Node from the current node,
        ///  after applying filter, whatToshow.
        ///  If result is not null, set the current Node.
        /// </summary>
        public virtual Node PreviousSibling()
        {

            if (fCurrentNode == null) return null;

            Node node = GetPreviousSibling(fCurrentNode);
            if (node !=null) {
                fCurrentNode = node;
            }
            return node;
        }

        /// <summary>
        /// Return the next sibling Node from the current node,
        ///  after applying filter, whatToshow.
        ///  If result is not null, set the current Node.
        /// </summary>
        public virtual Node NextSibling()
        {
            if (fCurrentNode == null) return null;

            Node node = GetNextSibling(fCurrentNode);
            if (node !=null) {
                fCurrentNode = node;
            }
            return node;
        }

        /// <summary>
        /// Return the previous Node from the current node,
        ///  after applying filter, whatToshow.
        ///  If result is not null, set the current Node.
        /// </summary>
        public virtual Node PreviousNode()
        {
            Node result;

            if (fCurrentNode == null) return null;

            // get sibling
            result = GetPreviousSibling(fCurrentNode);
            if (result == null) {
                result = GetParentNode(fCurrentNode);
                if (result != null) {
                    fCurrentNode = result;
                    return fCurrentNode;
                }
                return null;
            }

            // get the lastChild of result.
            Node lastChild  = GetLastChild(result);

            Node prev = lastChild ;
            while (lastChild != null) {
              prev = lastChild ;
              lastChild = GetLastChild(prev) ;
            }

            lastChild = prev ;

            // if there is a lastChild which passes filters return it.
            if (lastChild != null) {
                fCurrentNode = lastChild;
                return fCurrentNode;
            }

            // otherwise return the previous sibling.
            if (result != null) {
                fCurrentNode = result;
                return fCurrentNode;
            }

            // otherwise return null.
            return null;
        }

        /// <summary>
        /// Return the next Node from the current node,
        ///  after applying filter, whatToshow.
        ///  If result is not null, set the current Node.
        /// </summary>
        public virtual Node NextNode()
        {

            if (fCurrentNode == null) return null;

            Node result = GetFirstChild(fCurrentNode);

            if (result != null) {
                fCurrentNode = result;
                return result;
            }

            result = GetNextSibling(fCurrentNode);

            if (result != null) {
                fCurrentNode = result;
                return result;
            }

            // return parent's 1st sibling.
            Node parent = GetParentNode(fCurrentNode);
            while (parent != null) {
                result = GetNextSibling(parent);
                if (result != null) {
                    fCurrentNode = result;
                    return result;
                } else {
                    parent = GetParentNode(parent);
                }
            }

            // end , return null
            return null;
        }

        /// <summary>
        /// Internal function.
        ///  Return the parent Node, from the input node
        ///  after applying filter, whatToshow.
        ///  The current node is not consulted or set.
        /// </summary>
        internal virtual Node GetParentNode(Node node)
        {

            if (node == null || IsSameNode(node, fRoot)) return null;

            Node newNode = node.ParentNode;
            if (newNode == null)  return null;

            int accept = AcceptNode(newNode);

            if (accept == NodeFilterConstants.FILTER_ACCEPT)
                return newNode;
            else
            //if (accept == NodeFilter.SKIP_NODE) // and REJECT too.
            {
                return GetParentNode(newNode);
            }
        }

        /// <summary>
        /// Internal function.
        ///  Return the nextSibling Node, from the input node
        ///  after applying filter, whatToshow.
        ///  The current node is not consulted or set.
        /// </summary>
        internal virtual Node GetNextSibling(Node node)
        {
            return GetNextSibling(node, fRoot);
        }

        /// <summary>
        /// Internal function.
        ///  Return the nextSibling Node, from the input node
        ///  after applying filter, whatToshow.
        ///  NEVER TRAVERSES ABOVE THE SPECIFIED ROOT NODE.
        ///  The current node is not consulted or set.
        /// </summary>
        internal virtual Node GetNextSibling(Node node, Node root)
        {

            if (node == null || IsSameNode(node, root)) return null;

            Node newNode = node.NextSibling;
            if (newNode == null) {

                newNode = node.ParentNode;

                if (newNode == null || IsSameNode(newNode, root)) return null;

                int parentAccept = AcceptNode(newNode);

                if (parentAccept==NodeFilterConstants.FILTER_SKIP) {
                    return GetNextSibling(newNode, root);
                }

                return null;
            }

            int accept = AcceptNode(newNode);

            if (accept == NodeFilterConstants.FILTER_ACCEPT)
                return newNode;
            else
            if (accept == NodeFilterConstants.FILTER_SKIP) {
                Node fChild = GetFirstChild(newNode);
                if (fChild == null) {
                    return GetNextSibling(newNode, root);
                }
                return fChild;
            }
            else
            //if (accept == NodeFilter.REJECT_NODE)
            {
                return GetNextSibling(newNode, root);
            }
        }

        // getNextSibling(Node node) {
        /// <summary>
        /// Internal function.
        ///  Return the previous sibling Node, from the input node
        ///  after applying filter, whatToshow.
        ///  The current node is not consulted or set.
        /// </summary>
        internal virtual Node GetPreviousSibling(Node node)
        {
            return GetPreviousSibling(node, fRoot);
        }

        /// <summary>
        /// Internal function.
        ///  Return the previousSibling Node, from the input node
        ///  after applying filter, whatToshow.
        ///  NEVER TRAVERSES ABOVE THE SPECIFIED ROOT NODE.
        ///  The current node is not consulted or set.
        /// </summary>
        internal virtual Node GetPreviousSibling(Node node, Node root)
        {

            if (node == null || IsSameNode(node, root)) return null;

            Node newNode = node.PreviousSibling;
            if (newNode == null) {

                newNode = node.ParentNode;
                if (newNode == null || IsSameNode(newNode, root)) return null;

                int parentAccept = AcceptNode(newNode);

                if (parentAccept==NodeFilterConstants.FILTER_SKIP) {
                    return GetPreviousSibling(newNode, root);
                }

                return null;
            }

            int accept = AcceptNode(newNode);

            if (accept == NodeFilterConstants.FILTER_ACCEPT)
                return newNode;
            else
            if (accept == NodeFilterConstants.FILTER_SKIP) {
                Node fChild =  GetLastChild(newNode);
                if (fChild == null) {
                    return GetPreviousSibling(newNode, root);
                }
                return fChild;
            }
            else
            //if (accept == NodeFilter.REJECT_NODE)
            {
                return GetPreviousSibling(newNode, root);
            }
        }

        // getPreviousSibling(Node node) {
        /// <summary>
        /// Internal function.
        ///  Return the first child Node, from the input node
        ///  after applying filter, whatToshow.
        ///  The current node is not consulted or set.
        /// </summary>
        internal virtual Node GetFirstChild(Node node)
        {
            if (node == null) return null;

            if ( !fEntityReferenceExpansion
                 && node.NodeType == NodeConstants.ENTITY_REFERENCE_NODE)
                return null;
            Node newNode = node.FirstChild;
            if (newNode == null)  return null;
            int accept = AcceptNode(newNode);

            if (accept == NodeFilterConstants.FILTER_ACCEPT)
                return newNode;
            else
            if (accept == NodeFilterConstants.FILTER_SKIP
                && newNode.HasChildNodes())
            {
                Node fChild = GetFirstChild(newNode);

                if (fChild == null) {
                    return GetNextSibling(newNode, node);
                }
                return fChild;
            }
            else
            //if (accept == NodeFilter.REJECT_NODE)
            {
                return GetNextSibling(newNode, node);
            }
        }

        /// <summary>
        /// Internal function.
        ///  Return the last child Node, from the input node
        ///  after applying filter, whatToshow.
        ///  The current node is not consulted or set.
        /// </summary>
        internal virtual Node GetLastChild(Node node)
        {

            if (node == null) return null;

            if ( !fEntityReferenceExpansion
                 && node.NodeType == NodeConstants.ENTITY_REFERENCE_NODE)
                return null;

            Node newNode = node.LastChild;
            if (newNode == null)  return null;

            int accept = AcceptNode(newNode);

            if (accept == NodeFilterConstants.FILTER_ACCEPT)
                return newNode;
            else
            if (accept == NodeFilterConstants.FILTER_SKIP
                && newNode.HasChildNodes())
            {
                Node lChild = GetLastChild(newNode);
                if (lChild == null) {
                    return GetPreviousSibling(newNode, node);
                }
                return lChild;
            }
            else
            //if (accept == NodeFilter.REJECT_NODE)
            {
                return GetPreviousSibling(newNode, node);
            }
        }

        /// <summary>
        /// Internal function.
        ///  The node whatToShow and the filter are combined into one result.
        /// </summary>
        internal virtual short AcceptNode(Node node)
        {
            /***
             7.1.2.4. Filters and whatToShow flags

             Iterator and TreeWalker apply whatToShow flags before applying Filters. If a node is rejected by the
             active whatToShow flags, a Filter will not be called to evaluate that node. When a node is rejected by
             the active whatToShow flags, children of that node will still be considered, and Filters may be called to
             evaluate them.
             ***/

            if (fNodeFilter == null) {
                if ( ( fWhatToShow & (1 << node.NodeType-1)) != 0) {
                    return NodeFilterConstants.FILTER_ACCEPT;
                } else {
                    return NodeFilterConstants.FILTER_SKIP;
                }
            } else {
                if ((fWhatToShow & (1 << node.NodeType-1)) != 0 ) {
                    return fNodeFilter.AcceptNode(node);
                } else {
                    // What to show has failed. See above excerpt from spec.
                    // Equivalent to FILTER_SKIP.
                    return NodeFilterConstants.FILTER_SKIP;
                }
            }
        }

        /// <summary>
        /// Use isSameNode() for testing node identity if the DOM implementation
        /// supports DOM Level 3 core and it isn't the Xerces implementation.
        /// </summary>
        private bool UseIsSameNode(Node node)
        {
            if (node is NodeImpl) {
                return false;
            }
            Document doc = node.NodeType == NodeConstants.DOCUMENT_NODE
                ? (Document) node : node.OwnerDocument;
            return (doc != null && doc.Implementation.HasFeature("Core", "3.0"));
        }

        /// <summary>Returns true if <c>m</c> is the same node <c>n</c>.</summary>
        private bool IsSameNode(Node m, Node n)
        {
            return (fUseIsSameNode) ? m.IsSameNode(n) : m == n;
        }
    }
}
