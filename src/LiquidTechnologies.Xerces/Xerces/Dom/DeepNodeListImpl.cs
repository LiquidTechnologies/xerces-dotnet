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
// (org/apache/xerces/dom/DeepNodeListImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// This class implements the DOM's NodeList behavior for
    /// Element.getElementsByTagName()
    ///
    /// The DOM describes NodeList as follows:
    ///
    ///
    /// 1) It may represent EITHER nodes scattered through a subtree (when
    /// returned by Element.getElementsByTagName), or just the immediate
    /// children (when returned by Node.getChildNodes). The latter is easy,
    /// but the former (which this class addresses) is more challenging.
    ///
    ///
    /// 2) Its behavior is "live" -- that is, it always reflects the
    /// current state of the document tree. To put it another way, the
    /// NodeLists obtained before and after a series of insertions and
    /// deletions are effectively identical (as far as the user is
    /// concerned, the former has been dynamically updated as the changes
    /// have been made).
    ///
    ///
    /// 3) Its API accesses individual nodes via an integer index, with the
    /// listed nodes numbered sequentially in the order that they were
    /// found during a preorder depth-first left-to-right search of the tree.
    /// (Of course in the case of getChildNodes, depth is not involved.) As
    /// nodes are inserted or deleted in the tree, and hence the NodeList,
    /// the numbering of nodes that follow them in the NodeList will
    /// change.
    ///
    ///
    /// It is rather painful to support the latter two in the
    /// getElementsByTagName case. The current solution is for Nodes to
    /// maintain a change count (eventually that may be a Digest instead),
    /// which the NodeList tracks and uses to invalidate itself.
    ///
    ///
    /// Unfortunately, this does _not_ respond efficiently in the case that
    /// the dynamic behavior was supposed to address: scanning a tree while
    /// it is being extended. That requires knowing which subtrees have
    /// changed, which can become an arbitrarily complex problem.
    ///
    ///
    /// We save some work by filling the ArrayList only as we access the
    /// item()s... but I suspect the same users who demanded index-based
    /// access will also start by doing a getLength() to control their loop,
    /// blowing this optimization out of the water.
    ///
    ///
    /// NOTE: Level 2 of the DOM will probably _not_ use NodeList for its
    /// extended search mechanisms, partly for the reasons just discussed.
    ///
    /// </summary>
    public class DeepNodeListImpl : NodeList
    {
        //
        // Data
        //
        protected internal NodeImpl rootNode;

        // Where the search started
        protected internal string tagName;

        // Or "*" to mean all-tags-acceptable
        protected internal int changes = 0;

        protected internal ArrayList nodes;

        // list of Node
        protected internal string nsName;

        protected internal bool enableNS = false;

        //
        // Constructors
        //
        /// <summary>Constructor.</summary>
        public DeepNodeListImpl(NodeImpl rootNode, string tagName)
        {
            this.rootNode = rootNode;
            this.tagName  = tagName;
            nodes = new ArrayList();
        }

        /// <summary>Constructor for Namespace support.</summary>
        public DeepNodeListImpl(NodeImpl rootNode, string nsName, string tagName) : this(rootNode, tagName)
        {

            this.nsName = (nsName != null && nsName.Length != 0) ? nsName : null;
            enableNS = true;
        }

        //
        // NodeList methods
        //
        /// <summary>Returns the length of the node list.</summary>
        public virtual int Length
        {
            get
            {
                // Preload all matching elements. (Stops when we run out of subtree!)
                Item(int.MaxValue);
                return nodes.Count;
            }
        }

        /// <summary>Returns the node at the specified index.</summary>
        public virtual Node Item(int index)
        {
            Node thisNode;

            // Tree changed. Do it all from scratch!
            if (rootNode.Changes() != changes) {
                nodes   = new ArrayList();
                changes = rootNode.Changes();
            }

            // In the cache
            int currentSize = nodes.Count;
            if (index < currentSize) {
                return (Node)nodes[index];
            }
            // Not yet seen
            else {

                // Pick up where we left off (Which may be the beginning)
                if (currentSize == 0) {
                    thisNode = rootNode;
                }
                else {
                    thisNode = (NodeImpl)(nodes[currentSize - 1]);
                }

                // Add nodes up to the one we're looking for
                while (thisNode != null && index >= nodes.Count) {
                    thisNode = NextMatchingElementAfter(thisNode);
                    if (thisNode != null) {
                        nodes.Add(thisNode);
                    }
                }

                // Either what we want, or null (not avail.)
                return thisNode;
            }
        }

        // item(int):Node
        
        //
        // Protected methods (might be overridden by an extending DOM)
        //
        /// <summary>
        /// Iterative tree-walker. When you have a Parent link, there's often no
        /// need to resort to recursion. NOTE THAT only Element nodes are matched
        /// since we're specifically supporting getElementsByTagName().
        /// </summary>
        /// <param name="current">the current node</param>
        /// <returns>@return the next matching node after the current one, or <c>null</c></returns>
        protected internal virtual Node NextMatchingElementAfter(Node current)
        {

            Node next;
            while (current != null) {
                // Look down to first child.
                if (current.HasChildNodes()) {
                    current = (current.FirstChild);
                }

                // Look right to sibling (but not from root!)
                else if (current != rootNode && null != (next = current.NextSibling)) {
                    current = next;
                }

                // Look up and right (but not past root!)
                else {
                    next = null;
                    for (; current != rootNode; // Stop when we return to starting point
                        current = current.ParentNode) {

                        next = current.NextSibling;
                        if (next != null)
                            break;
                    }
                    current = next;
                }

                // Have we found an Element with the right tagName?
                // ("*" matches anything.)
                if (current != rootNode
                    && current != null
                    && current.NodeType ==  NodeConstants.ELEMENT_NODE) {
                if (!enableNS) {
                    if (tagName.Equals("*", StringComparison.Ordinal) ||
                    ((ElementImpl) current).TagName.Equals(tagName, StringComparison.Ordinal))
                    {
                    return current;
                    }
                } else {
                    // DOM2: Namespace logic.
                    if (tagName.Equals("*", StringComparison.Ordinal)) {
                    if (nsName != null && nsName.Equals("*", StringComparison.Ordinal)) {
                        return current;
                    } else {
                        ElementImpl el = (ElementImpl) current;
                        if ((nsName == null
                         && el.NamespaceURI == null)
                        || (nsName != null
                            && nsName.Equals(el.NamespaceURI, StringComparison.Ordinal)))
                        {
                        return current;
                        }
                    }
                    } else {
                    ElementImpl el = (ElementImpl) current;
                    if (el.LocalName != null
                        && el.LocalName.Equals(tagName, StringComparison.Ordinal)) {
                        if (nsName != null && nsName.Equals("*", StringComparison.Ordinal)) {
                        return current;
                        } else {
                        if ((nsName == null
                             && el.NamespaceURI == null)
                            || (nsName != null &&
                            nsName.Equals(el.NamespaceURI, StringComparison.Ordinal)))
                        {
                            return current;
                        }
                        }
                    }
                    }
                }
                }

            // Otherwise continue walking the tree
            }

            // Fell out of tree-walk; no more instances found
            return null;
        }

        // nextMatchingElementAfter(int):Node
    }
}
