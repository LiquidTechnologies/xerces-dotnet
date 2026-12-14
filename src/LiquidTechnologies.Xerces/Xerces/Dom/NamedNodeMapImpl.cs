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
// (org/apache/xerces/dom/NamedNodeMapImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// NamedNodeMaps represent collections of Nodes that can be accessed
    /// by name. Entity and Notation nodes are stored in NamedNodeMaps
    /// attached to the DocumentType. Attributes are placed in a NamedNodeMap
    /// attached to the elem they're related too. However, because attributes
    /// require more work, such as firing mutation events, they are stored in
    /// a subclass of NamedNodeMapImpl.
    ///
    /// Only one Node may be stored per name; attempting to
    /// store another will replace the previous value.
    ///
    ///
    /// NOTE: The "primary" storage key is taken from the NodeName attribute of the
    /// node. The "secondary" storage key is the namespaceURI and localName, when
    /// accessed by DOM level 2 nodes. All nodes, even DOM Level 2 nodes are stored
    /// in a single ArrayList sorted by the primary "nodename" key.
    ///
    ///
    /// NOTE: item()'s integer index does _not_ imply that the named nodes
    /// must be stored in an array; that's only an access method. Note too
    /// that these indices are "live"; if someone changes the map's
    /// contents, the indices associated with nodes may change.
    ///
    /// </summary>
    [Serializable]
    public class NamedNodeMapImpl : NamedNodeMap
    {
        //
        // Data
        //
        protected internal short flags;

        protected internal const short READONLY = 0x1<<0;

        protected internal const short CHANGED = 0x1<<1;

        protected internal const short HASDEFAULTS = 0x1<<2;

        /// <summary>Nodes as a <c>List&lt;Node></c></summary>
        protected internal List<Node> nodes;

        protected internal NodeImpl ownerNode;

        // the node this map belongs to
        
        //
        // Constructors
        //
        /// <summary>Constructs a named node map.</summary>
        protected internal NamedNodeMapImpl(NodeImpl ownerNode)
        {
            this.ownerNode = ownerNode;
        }

        //
        // NamedNodeMap methods
        //
        /// <summary>
        /// Report how many nodes are currently stored in this NamedNodeMap.
        /// Caveat: This is a count rather than an index, so the
        /// highest-numbered node at any time can be accessed via
        /// item(getLength()-1).
        /// </summary>
        public virtual int Length
        {
            get
            {
                return (nodes != null) ? nodes.Count : 0;
            }
        }

        /// <summary>Retrieve an item from the map by 0-based index.</summary>
        /// <param name="index">
        /// Which item to retrieve. Note that indices are just an
        /// enumeration of the current contents; they aren't guaranteed to be
        /// stable, nor do they imply any promises about the order of the
        /// NamedNodeMap's contents. In other words, DO NOT assume either that
        /// index(i) will always refer to the same entry, or that there is any
        /// stable ordering of entries... and be prepared for double-reporting
        /// or skips as insertion and deletion occur.
        /// </param>
        /// <returns>
        /// the node which currenly has the specified index, or null if index
        /// is greater than or equal to getLength().
        /// </returns>
        public virtual Node Item(int index)
        {
            return (nodes != null && index < nodes.Count) ?
                        (Node)(nodes[index]) : null;
        }

        /// <summary>Retrieve a node by name.</summary>
        /// <param name="name">Name of a node to look up.</param>
        /// <returns>
        /// the Node (of unspecified sub-class) stored with that name, or
        /// null if no value has been assigned to that name.
        /// </returns>
        public virtual Node GetNamedItem(string name)
        {

            int i = FindNamePoint(name,0);
            return (i < 0) ? null : (Node)(nodes[i]);
        }

        // getNamedItem(String):Node
        /// <summary>
        /// Introduced in DOM Level 2. 
        /// Retrieves a node specified by local name and namespace URI.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the node to retrieve.
        ///                      When it is null or an empty string, this
        ///                      method behaves like getNamedItem.
        /// </param>
        /// <param name="localName">The local name of the node to retrieve.</param>
        /// <returns>
        /// Node         A Node (of any type) with the specified name, or null if the specified
        ///                      name did not identify any node in the map.
        /// </returns>
        public virtual Node GetNamedItemNS(string namespaceURI, string localName)
        {

            int i = FindNamePoint(namespaceURI, localName);
            return (i < 0) ? null : (Node)(nodes[i]);
        }

        // getNamedItemNS(String,String):Node
        /// <summary>
        /// Adds a node using its nodeName attribute.
        /// As the nodeName attribute is used to derive the name which the node must be
        /// stored under, multiple nodes of certain types (those that have a "special" string
        /// value) cannot be stored as the names would clash. This is seen as preferable to
        /// allowing nodes to be aliased.
        /// </summary>
        /// <param name="arg">
        /// A node to store in a named node map. The node will later be
        ///      accessible using the value of the namespaceURI and localName
        ///      attribute of the node. If a node with those namespace URI and
        ///      local name is already present in the map, it is replaced by the new
        ///      one.
        /// </param>
        /// <returns>the replaced Node, if the new Node replaces an existing one, otherwise null</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DOMException">the exception description</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NamedNodeMap.SetNamedItem"/>
        public virtual Node SetNamedItem(Node arg)
        {

            CoreDocumentImpl ownerDocument = ownerNode.OwnerDocumentImpl();
            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }
                if (arg.OwnerDocument != ownerDocument) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
            }

            int i = FindNamePoint(arg.NodeName,0);
            NodeImpl previous = null;
            if (i >= 0) {
                previous = (NodeImpl) nodes[i];
                nodes[i] = arg;
            } else {
                i = -1 - i; // Insert point (may be end of list)
                if (null == nodes) {
                    nodes = new List<Node>(5);
                }
                nodes.Insert(i, arg);
            }
            return previous;
        }

        // setNamedItem(Node):Node
        /// <summary>Adds a node using its namespaceURI and localName.</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NamedNodeMap.SetNamedItem"/>
        /// <returns>
        /// If the new Node replaces an existing node the replaced Node is returned,
        ///      otherwise null is returned.
        /// </returns>
        /// <param name="arg">
        /// A node to store in a named node map. The node will later be
        ///      accessible using the value of the namespaceURI and localName
        ///      attribute of the node. If a node with those namespace URI and
        ///      local name is already present in the map, it is replaced by the new
        ///      one.
        /// </param>
        public virtual Node SetNamedItemNS(Node arg)
        {

            CoreDocumentImpl ownerDocument = ownerNode.OwnerDocumentImpl();
            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }

                if(arg.OwnerDocument != ownerDocument) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
            }

            int i = FindNamePoint(arg.NamespaceURI, arg.LocalName);
            Node previous = null;
            if (i >= 0) {
                previous = (NodeImpl) nodes[i];
                nodes[i] = arg;
            } else {
                // If we can't find by namespaceURI, localName, then we find by
                // nodeName so we know where to insert.
                i = FindNamePoint(arg.NodeName,0);
                if (i >= 0) {
                    previous = (NodeImpl) nodes[i];
                    nodes.Insert(i, arg);
                } else {
                    i = -1 - i; // Insert point (may be end of list)
                    if (null == nodes) {
                        nodes = new List<Node>(5);
                    }
                    nodes.Insert(i, arg);
                }
            }
            return previous;
        }

        // setNamedItemNS(Node):Node
        /// <summary>Removes a node specified by name.</summary>
        /// <param name="name">the name of a node to remove</param>
        /// <returns>the node removed from the map if a node with such a name exists</returns>
        /// <exception cref="DOMException">NOT_FOUND_ERR: if the node isn't found</exception>
        public virtual Node RemoveNamedItem(string name)
        {

            if (IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw
                    new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR,
                    msg);
            }
            int i = FindNamePoint(name,0);
            if (i < 0) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }

            NodeImpl n = (NodeImpl)nodes[i];
            nodes.RemoveAt(i);

            return n;
        }

        // removeNamedItem(String):Node
        /// <summary>
        /// Introduced in DOM Level 2.
        /// Removes a node specified by local name and namespace URI.
        /// </summary>
        /// <param name="namespaceURI">
        /// the namespace URI of the node to remove.
        ///                      When it is null or an empty string, this
        ///                      method behaves like removeNamedItem.
        /// </param>
        /// <param name="name">the local name of the node to remove</param>
        /// <returns>Node the node removed from the map if a node with such a local name and namespace URI exists</returns>
        /// <exception cref="DOMException">NOT_FOUND_ERR: if there is no node named name in the map</exception>
        public virtual Node RemoveNamedItemNS(string namespaceURI, string name)
        {

            if (IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw
                    new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR,
                    msg);
            }
            int i = FindNamePoint(namespaceURI, name);
            if (i < 0) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }

            NodeImpl n = (NodeImpl)nodes[i];
            nodes.RemoveAt(i);

            return n;
        }

        // removeNamedItem(String):Node
        
        //
        // Public methods
        //
        /// <summary>
        /// Cloning a NamedNodeMap is a DEEP OPERATION; it always clones
        /// all the nodes contained in the map.
        /// </summary>
        /// <param name="ownerNode">the owner node that this node's children will be cloned to</param>
        /// <returns>a collection of Nodes containing this node's children</returns>
        public virtual NamedNodeMapImpl CloneMap(NodeImpl ownerNode)
        {
            NamedNodeMapImpl newmap = new NamedNodeMapImpl(ownerNode);
            newmap.CloneContent(this);
            return newmap;
        }

        /// <summary>Override parent's method to set the ownerNode correctly.</summary>
        /// <param name="srcmap">a NamedNodeMap whose nodes will be cloned into this NamedNodeMap's instance</param>
        protected internal virtual void CloneContent(NamedNodeMapImpl srcmap)
        {
            List<Node> srcnodes = srcmap.nodes;
            if (srcnodes != null) {
                int size = srcnodes.Count;
                if (size != 0) {
                    if (nodes == null) {
                        nodes = new List<Node>(size);
                    }
                    else {
                        nodes.Clear();
                    }
                    for (int i = 0; i < size; ++i) {
                        NodeImpl n = (NodeImpl) srcmap.nodes[i];
                        NodeImpl clone = (NodeImpl) n.CloneNode(true);
                        clone.IsSpecified = n.IsSpecified;
                        nodes.Add(clone);
                    }
                }
            }
        }

        // cloneMap():NamedNodeMapImpl
        
        //
        // Package methods
        //
        /// <summary>
        /// Internal subroutine to allow read-only Nodes to make their contained
        /// NamedNodeMaps readonly too. I expect that in fact the shallow
        /// version of this operation will never be
        /// </summary>
        /// <param name="readOnly">boolean true to make read-only, false to permit editing.</param>
        /// <param name="deep">
        /// boolean true to pass this request along to the contained
        /// nodes, false to only toggle the NamedNodeMap itself. I expect that
        /// the shallow version of this operation will never be used, but I want
        /// to design it in now, while I'm thinking about it.
        /// </param>
        internal virtual void SetReadOnly(bool readOnly, bool deep)
        {
            IsReadOnly = readOnly;
            if (deep && nodes != null) {
                for (int i = nodes.Count - 1; i >= 0; i--) {
                    ((NodeImpl) nodes[i]).SetReadOnly(readOnly,deep);
                }
            }
        }

        // setReadOnly(boolean,boolean)
        /// <summary>Internal subroutine returns this NodeNameMap's (shallow) readOnly value.</summary>
        internal virtual bool ReadOnly
        {
            get
            {
                return IsReadOnly;
            }
        }

        // getReadOnly()
        
        
        //
        // Protected methods
        //
        /// <summary>
        /// NON-DOM
        /// set the ownerDocument of this node, and the attributes it contains
        /// </summary>
        protected internal virtual void SetOwnerDocument(CoreDocumentImpl doc)
        {
            if (nodes != null) {
                int size = nodes.Count;
                for (int i = 0; i < size; ++i) {
                    ((NodeImpl)Item(i)).SetOwnerDocument(doc);
                }
            }
        }

        internal bool IsReadOnly
        {
            get
            {
                return (flags & READONLY) != 0;
            }
            set
            {
                flags = (short) (value ? flags | READONLY : flags & ~READONLY);
            }
        }

        internal bool Changed()
        {
            return (flags & CHANGED) != 0;
        }

        internal void Changed(bool value)
        {
            flags = (short) (value ? flags | CHANGED : flags & ~CHANGED);
        }

        internal bool HasDefaults()
        {
            return (flags & HASDEFAULTS) != 0;
        }

        internal void HasDefaults(bool value)
        {
            flags = (short) (value ? flags | HASDEFAULTS : flags & ~HASDEFAULTS);
        }

        //
        // Private methods
        //
        /// <summary>
        /// Subroutine: Locate the named item, or the point at which said item
        /// should be added.
        /// </summary>
        /// <param name="name">name of a node to look up</param>
        /// <param name="start">the index at which to start searching the nodes in this instance</param>
        /// <returns>
        /// If positive or zero, the index of the found item.
        /// If negative, index of the appropriate point at which to insert
        /// the item, encoded as -1-index and hence re-convertible by subtracting
        /// it from -1. (Encoding because I don't want to recompare the strings
        /// but don't want to burn bytes on a datatype to hold a flagged value.)
        /// </returns>
        protected internal virtual int FindNamePoint(string name, int start)
        {

            // Binary search
            int i = 0;
            if (nodes != null) {
                int first = start;
                int last  = nodes.Count - 1;

                while (first <= last) {
                    i = (first + last) / 2;
                    int test = name.CompareToOrdinal(((Node)(nodes[i])).NodeName);
                    if (test == 0) {
                        return i; // Name found
                    }
                    else if (test < 0) {
                        last = i - 1;
                    }
                    else {
                        first = i + 1;
                    }
                }

                if (first > i) {
                    i = first;
                }
            }

            return -1 - i; // not-found has to be encoded.
        }

        // findNamePoint(String):int
        /// <summary>This findNamePoint is for DOM Level 2 Namespaces.</summary>
        /// <param name="namespaceURI">yhe namespace URI of the node to look up</param>
        /// <param name="name">name of a node to look up</param>
        /// <returns>the index of the found item</returns>
        protected internal virtual int FindNamePoint(string namespaceURI, string name)
        {

            if (nodes == null) return -1;
            if (name == null) return -1;

            // This is a linear search through the same nodes ArrayList.
            // The ArrayList is sorted on the DOM Level 1 nodename.
            // The DOM Level 2 NS keys are namespaceURI and Localname,
            // so we must linear search thru it.
            // In addition, to get this to work with nodes without any namespace
            // (namespaceURI and localNames are both null) we then use the nodeName
            // as a secondary key.
            int size = nodes.Count;
            for (int i = 0; i < size; ++i) {
                NodeImpl a = (NodeImpl)nodes[i];
                string aNamespaceURI = a.NamespaceURI;
                string aLocalName = a.LocalName;
                if (namespaceURI == null) {
                  if (aNamespaceURI == null
                      &&
                      (name.Equals(aLocalName, StringComparison.Ordinal)
                       ||
                       (aLocalName == null && name.Equals(a.NodeName, StringComparison.Ordinal))))
                    return i;
                } else {
                  if (namespaceURI.Equals(aNamespaceURI, StringComparison.Ordinal)
                      &&
                      name.Equals(aLocalName, StringComparison.Ordinal))
                    return i;
                }
            }
            return -1;
        }

        // compare 2 nodes in the map.  If a precedes b, return true, otherwise
        // return false
        protected internal virtual bool Precedes(Node a, Node b)
        {

            if (nodes != null) {
                int size = nodes.Count;
                for (int i = 0; i < size; ++i) {
                    Node n = (Node)nodes[i];
                    if (n==a) return true;
                    if (n==b) return false;
                }
            }
            return false;
        }

        /// <summary>NON-DOM: Remove attribute at specified index</summary>
        protected internal virtual void RemoveItem(int index)
        {
            if (nodes != null && index < nodes.Count){
                nodes.RemoveAt(index);
            }
        }

        protected internal virtual object GetItem(int index)
        {
            if (nodes != null) {
                return nodes[index];
            }
            return null;
        }

        /// <summary>Add item.</summary>
        /// <param name="arg">a Node to be added</param>
        /// <returns>the index at which the node has been added</returns>
        protected internal virtual int AddItem(Node arg)
        {
            int i = FindNamePoint(arg.NamespaceURI, arg.LocalName);
            if (i >= 0) {
                nodes[i] = arg;
            }
            else {
                // If we can't find by namespaceURI, localName, then we find by
                // nodeName so we know where to insert.
                i = FindNamePoint(arg.NodeName,0);
                if (i >= 0) {
                    nodes.Insert(i, arg);
                }
                else {
                    i = -1 - i; // Insert point (may be end of list)
                    if (null == nodes) {
                        nodes = new List<Node>(5);
                    }
                    nodes.Insert(i, arg);
                }
            }
            return i;
        }

        /// <summary>NON-DOM: copy content of this map into the specified ArrayList</summary>
        /// <param name="list">a list of <see cref="Node"/> to copy information into, or null to create a new list</param>
        /// <returns>A copy of this node named map</returns>
        protected internal virtual IList CloneMap(IList list)
        {
            if (list == null) {
                list = new List<Node>(5);
            }
            list.Clear();
            if (nodes != null) {
                int size = nodes.Count;
                for (int i = 0; i < size; ++i) {
                    list.Add(nodes[i]);
                }
            }
            return list;
        }

        protected internal virtual int GetNamedItemIndex(string namespaceURI, string localName)
        {
            return FindNamePoint(namespaceURI, localName);
        }

        /// <summary>NON-DOM remove all elements from this map</summary>
        public virtual void RemoveAll()
        {
            if (nodes != null) {
                nodes.Clear();
            }
        }
    }
}
