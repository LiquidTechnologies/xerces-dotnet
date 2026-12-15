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
// (org/apache/xerces/dom/AttributeMap.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// AttributeMap inherits from NamedNodeMapImpl and extends it to deal with the
    /// specifics of storing attributes. These are:
    /// <ul>
    ///  <li>managing ownership of attribute nodes
    ///  <li>managing default attributes
    ///  <li>firing mutation events
    /// </ul>
    ///
    /// This class doesn't directly support mutation events, however, it notifies
    /// the document when mutations are performed so that the document class do so.
    /// </summary>
    public class AttributeMap : NamedNodeMapImpl
    {
        //
        // Constructors
        //
        /// <summary>Constructs a named node map.</summary>
        protected internal AttributeMap(ElementImpl ownerNode, NamedNodeMapImpl defaults) : base(ownerNode)
        {

            if (defaults != null) {
                // initialize map with the defaults
                CloneContent(defaults);
                if (nodes != null) {
                    HasDefaults(true);
                }
            }
        }

        public override Node SetNamedItem(Node arg)
        {

            bool errCheck = ownerNode.OwnerDocumentImpl().errorChecking;
            if (errCheck) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }
                if (arg.OwnerDocument != ownerNode.OwnerDocumentImpl()) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
                if (arg.NodeType != NodeConstants.ATTRIBUTE_NODE) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null);
                    throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR, msg);
                }
            }
            AttrImpl argn = (AttrImpl)arg;

            if (argn.IsOwned){
                if (errCheck && argn.OwnerElement != ownerNode) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INUSE_ATTRIBUTE_ERR", null);
                    throw new DOMException(DOMException.INUSE_ATTRIBUTE_ERR, msg);
                }
                // replacing an Attribute with itself does nothing
                return arg;
            }


            // set owner
            argn.ownerNode = ownerNode;
            argn.IsOwned = true;

            int i = FindNamePoint(argn.NodeName,0);
            AttrImpl previous = null;
            if (i >= 0) {
                previous = (AttrImpl) nodes[i];
                nodes[i] = arg;
                previous.ownerNode = ownerNode.OwnerDocumentImpl();
                previous.IsOwned = false;
                // make sure it won't be mistaken with defaults in case it's reused
                previous.IsSpecified = true;
            } else {
                i = -1 - i; // Insert point (may be end of list)
                if (null == nodes) {
                    nodes = new List<Node>(5);
                }
                nodes.Insert(i, arg);
            }

            // notify document
            ownerNode.OwnerDocumentImpl().SetAttrNode(argn, previous);

            // If the new attribute is not normalized,
            // the owning element is inherently not normalized.
            if (!argn.IsNormalized) {
                ownerNode.IsNormalized = false;
            }
            return previous;
        }

        // setNamedItem(Node):Node
        /// <summary>Adds an attribute using its namespaceURI and localName.</summary>
        /// <returns>the replaced Node, if the new Node replaces an existing one, otherwise null</returns>
        /// <param name="arg">a node to store in a named node map</param>
        /// <exception cref="DOMException">
        /// <see cref="DOMException.NO_MODIFICATION_ALLOWED_ERR"/>,
        /// <see cref="DOMException.WRONG_DOCUMENT_ERR"/>, <see cref="DOMException.HIERARCHY_REQUEST_ERR"/>, or
        /// <see cref="DOMException.INUSE_ATTRIBUTE_ERR"/>
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NamedNodeMap.SetNamedItem"/>
        public override Node SetNamedItemNS(Node arg)
        {

            bool errCheck = ownerNode.OwnerDocumentImpl().errorChecking;
            if (errCheck) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }
                if(arg.OwnerDocument != ownerNode.OwnerDocumentImpl()) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
                if (arg.NodeType != NodeConstants.ATTRIBUTE_NODE) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null);
                    throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR, msg);
                }
            }
            AttrImpl argn = (AttrImpl)arg;

            if (argn.IsOwned){
                if (errCheck && argn.OwnerElement != ownerNode) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INUSE_ATTRIBUTE_ERR", null);
                    throw new DOMException(DOMException.INUSE_ATTRIBUTE_ERR, msg);
                }
                // replacing an Attribute with itself does nothing
                return arg;
            }

            // set owner
            argn.ownerNode = ownerNode;
            argn.IsOwned = true;

            int i = FindNamePoint(argn.NamespaceURI, argn.LocalName);
            AttrImpl previous = null;
            if (i >= 0) {
                previous = (AttrImpl) nodes[i];
                nodes[i] = arg;
                previous.ownerNode = ownerNode.OwnerDocumentImpl();
                previous.IsOwned = false;
                // make sure it won't be mistaken with defaults in case it's reused
                previous.IsSpecified = true;
            } else {
                // If we can't find by namespaceURI, localName, then we find by
                // nodeName so we know where to insert.
                i = FindNamePoint(arg.NodeName,0);
                if (i >=0) {
                    previous = (AttrImpl) nodes[i];
                    nodes.Insert(i, arg);
                } else {
                    i = -1 - i; // Insert point (may be end of list)
                    if (null == nodes) {
                        nodes = new List<Node>(5);
                    }
                    nodes.Insert(i, arg);
                }
            }
            //      changed(true);

            // notify document
            ownerNode.OwnerDocumentImpl().SetAttrNode(argn, previous);

            // If the new attribute is not normalized,
            // the owning element is inherently not normalized.
            if (!argn.IsNormalized) {
                ownerNode.IsNormalized = false;
            }
            return previous;
        }

        // setNamedItemNS(Node):Node
        /// <summary>Removes an attribute specified by name.</summary>
        /// <param name="name">
        /// the name of a node to remove. If the
        ///      removed attribute is known to have a default value, an
        ///      attribute immediately appears containing the default value
        ///      as well as the corresponding namespace URI, local name,
        ///      and prefix when applicable.
        /// </param>
        /// <returns>the node removed from the map if a node with such a name exists</returns>
        /// <exception cref="DOMException">NOT_FOUND_ERR: if the node isn't found</exception>
        public override Node RemoveNamedItem(string name)
        {
            return InternalRemoveNamedItem(name, true);
        }

        /// <summary>
        /// Same as removeNamedItem except that it simply returns null if the
        /// specified name is not found.
        /// </summary>
        /// <param name="name">
        /// the name of a node to remove. If the
        ///      removed attribute is known to have a default value, an
        ///      attribute immediately appears containing the default value
        ///      as well as the corresponding namespace URI, local name,
        ///      and prefix when applicable.
        /// </param>
        /// <returns>the node removed from the map if a node with such a name exists</returns>
        internal virtual Node SafeRemoveNamedItem(string name)
        {
            return InternalRemoveNamedItem(name, false);
        }

        /// <summary>
        /// NON-DOM: Remove the node object.
        ///
        /// NOTE: Specifically removes THIS NODE -- not the node with this
        /// name, nor the node with these contents. If node does not belong to
        /// this named node map, we throw a DOMException.
        /// </summary>
        /// <param name="item">the node to remove</param>
        /// <param name="addDefault">true -- magically add default attribute</param>
        /// <returns>the removed node</returns>
        /// <exception cref="DOMException">NOT_FOUND_ERR if the node isn't found</exception>
        protected internal virtual Node RemoveItem(Node item, bool addDefault)
        {

            int index = -1;
            if (nodes != null) {
                int size = nodes.Count;
                for (int i = 0; i < size; ++i) {
                    if (nodes[i] == item) {
                        index = i;
                        break;
                    }
                }
            }
            if (index < 0) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }

            return Remove((AttrImpl)item, index, addDefault);
        }

        /// <summary>
        /// Internal removeNamedItem method allowing to specify whether an exception
        /// must be thrown if the specified name is not found.
        /// </summary>
        protected internal Node InternalRemoveNamedItem(string name, bool raiseEx)
        {
            if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }
            int i = FindNamePoint(name,0);
            if (i < 0) {
                if (raiseEx) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                } else {
                    return null;
                }
            }

            return Remove((AttrImpl)nodes[i], i, true);
        }

        // internalRemoveNamedItem(String,boolean):Node
        private Node Remove(AttrImpl attr, int index, bool addDefault)
        {

            CoreDocumentImpl ownerDocument = ownerNode.OwnerDocumentImpl();
            string name = attr.NodeName;
            if (attr.IsIdAttribute) {
                ownerDocument.RemoveIdentifier(attr.Value);
            }

            if (HasDefaults() && addDefault) {
                // If there's a default, add it instead
                NamedNodeMapImpl defaults =
                    ((ElementImpl) ownerNode).DefaultAttributes;

                Node d;
                if (defaults != null &&
                    (d = defaults.GetNamedItem(name)) != null &&
                    FindNamePoint(name, index+1) < 0) {
                        NodeImpl clone = (NodeImpl)d.CloneNode(true);
                        if (d.LocalName !=null){
                                // we must rely on the name to find a default attribute
                                // ("test:attr"), but while copying it from the DOCTYPE
                                // we should not loose namespace URI that was assigned
                                // to the attribute in the instance document.
                                ((AttrNSImpl)clone).namespaceURI = attr.NamespaceURI;
                        }
                        clone.ownerNode = ownerNode;
                        clone.IsOwned = true;
                        clone.IsSpecified = false;

                        nodes[index] = clone;
                        if (attr.IsIdAttribute) {
                            ownerDocument.PutIdentifier(clone.NodeValue,
                                                    (ElementImpl)ownerNode);
                        }
                } else {
                    nodes.RemoveAt(index);
                }
            } else {
                nodes.RemoveAt(index);
            }

            //        changed(true);

            // remove reference to owner
            attr.ownerNode = ownerDocument;
            attr.IsOwned = false;

            // make sure it won't be mistaken with defaults in case it's
            // reused
            attr.IsSpecified = true;
            attr.IsIdAttribute = false;

            // notify document
            ownerDocument.RemovedAttrNode(attr, ownerNode, name);

            return attr;
        }

        public override Node RemoveNamedItemNS(string namespaceURI, string name)
        {
            return InternalRemoveNamedItemNS(namespaceURI, name, true);
        }

        /// <summary>
        /// Same as removeNamedItem except that it simply returns null if the
        /// specified local name and namespace URI is not found.
        /// </summary>
        internal virtual Node SafeRemoveNamedItemNS(string namespaceURI, string name)
        {
            return InternalRemoveNamedItemNS(namespaceURI, name, false);
        }

        /// <summary>
        /// Internal removeNamedItemNS method allowing to specify whether an
        /// exception must be thrown if the specified local name and namespace URI
        /// is not found.
        /// </summary>
        /// <param name="namespaceURI">the namespace URI of a node to remove</param>
        /// <param name="name">the name of a node to remove</param>
        /// <param name="raiseEx">set to true for <see cref="DOMException.NOT_FOUND_ERR"/> to be thrown node isn't found, otherwise null is returned</param>
        /// <returns>an AttrImpl of the node being removed, or null</returns>
        protected internal Node InternalRemoveNamedItemNS(string namespaceURI, string name, bool raiseEx)
        {

            CoreDocumentImpl ownerDocument = ownerNode.OwnerDocumentImpl();
            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }
            int i = FindNamePoint(namespaceURI, name);
            if (i < 0) {
                if (raiseEx) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                } else {
                    return null;
                }
            }

            AttrImpl n = (AttrImpl)nodes[i];

            if (n.IsIdAttribute) {
                ownerDocument.RemoveIdentifier(n.Value);
            }
            // If there's a default, add it instead
            string nodeName = n.NodeName;
            if (HasDefaults()) {
                NamedNodeMapImpl defaults = ((ElementImpl) ownerNode).DefaultAttributes;
                Node d;
                if (defaults != null
                        && (d = defaults.GetNamedItem(nodeName)) != null)
                {
                    int j = FindNamePoint(nodeName,0);
                    if (j>=0 && FindNamePoint(nodeName, j+1) < 0) {
                        NodeImpl clone = (NodeImpl)d.CloneNode(true);
                        clone.ownerNode = ownerNode;
                        if (d.LocalName != null) {
                            // we must rely on the name to find a default attribute
                            // ("test:attr"), but while copying it from the DOCTYPE
                            // we should not loose namespace URI that was assigned
                            // to the attribute in the instance document.
                            ((AttrNSImpl)clone).namespaceURI = namespaceURI;
                        }
                        clone.IsOwned = true;
                        clone.IsSpecified = false;
                        nodes[i] = clone;
                        if (clone.IsIdAttribute) {
                            ownerDocument.PutIdentifier(clone.NodeValue,
                                    (ElementImpl)ownerNode);
                        }
                    } else {
                        nodes.RemoveAt(i);
                    }
                } else {
                    nodes.RemoveAt(i);
                }
            } else {
                nodes.RemoveAt(i);
            }

            //        changed(true);

            // remove reference to owner
            n.ownerNode = ownerDocument;
            n.IsOwned = false;
            // make sure it won't be mistaken with defaults in case it's
            // reused
            n.IsSpecified = true;
            // update id table if needed
            n.IsIdAttribute = false;

            // notify document
            ownerDocument.RemovedAttrNode(n, ownerNode, name);

            return n;
        }

        // internalRemoveNamedItemNS(String,String,boolean):Node
        
        //
        // Public methods
        //
        public override NamedNodeMapImpl CloneMap(NodeImpl ownerNode)
        {
            AttributeMap newmap =
                new AttributeMap((ElementImpl) ownerNode, null);
            newmap.HasDefaults(HasDefaults());
            newmap.CloneContent(this);
            return newmap;
        }

        // cloneMap():AttributeMap
        protected internal override void CloneContent(NamedNodeMapImpl srcmap)
        {
            List<Node> srcnodes = srcmap.nodes;
            if (srcnodes != null) {
                int size = srcnodes.Count;
                if (size != 0) {
                    if (nodes == null) {
                        nodes = new(size);
                    }
                    else {
                        nodes.Clear();
                    }
                    for (int i = 0; i < size; ++i) {
                        NodeImpl n = (NodeImpl) srcnodes[i];
                        NodeImpl clone = (NodeImpl) n.CloneNode(true);
                        clone.IsSpecified = n.IsSpecified;
                        nodes.Add(clone);
                        clone.ownerNode = ownerNode;
                        clone.IsOwned = true;
                    }
                }
            }
        }

        // cloneContent():AttributeMap
        /// <summary>Move specified attributes from the given map to this one</summary>
        internal virtual void MoveSpecifiedAttributes(AttributeMap srcmap)
        {
            int nsize = (srcmap.nodes != null) ? srcmap.nodes.Count : 0;
            for (int i = nsize - 1; i >= 0; i--) {
                AttrImpl attr = (AttrImpl) srcmap.nodes[i];
                if (attr.IsSpecified) {
                    srcmap.Remove(attr, i, false);
                    if (attr.LocalName != null) {
                        SetNamedItem(attr);
                    }
                    else {
                        SetNamedItemNS(attr);
                    }
                }
            }
        }

        // moveSpecifiedAttributes(AttributeMap):void
        /// <summary>Get this AttributeMap in sync with the given "defaults" map.</summary>
        /// <param name="defaults">The default attributes map to sync with.</param>
        protected internal virtual void ReconcileDefaults(NamedNodeMapImpl defaults)
        {

            // remove any existing default
            int nsize = (nodes != null) ? nodes.Count : 0;
            for (int i = nsize - 1; i >= 0; --i) {
                AttrImpl attr = (AttrImpl) nodes[i];
                if (!attr.IsSpecified) {
                    Remove(attr, i, false);
                }
            }
            // add the new defaults
            if (defaults == null) {
                return;
            }
            if (nodes == null || nodes.Count == 0) {
                CloneContent(defaults);
            }
            else {
                int dsize = defaults.nodes.Count;
                for (int n = 0; n < dsize; ++n) {
                    AttrImpl d = (AttrImpl) defaults.nodes[n];
                    int i = FindNamePoint(d.NodeName, 0);
                    if (i < 0) {
                        i = -1 - i;
                        NodeImpl clone = (NodeImpl) d.CloneNode(true);
                        clone.ownerNode = ownerNode;
                        clone.IsOwned = true;
                        clone.IsSpecified = false;
                        nodes.Insert(i, clone);
                    }
                }
            }
        }

        // reconcileDefaults()
        protected internal sealed override int AddItem(Node arg)
        {

            AttrImpl argn = (AttrImpl) arg;

            // set owner
            argn.ownerNode = ownerNode;
            argn.IsOwned = true;

            int i = FindNamePoint(argn.NamespaceURI, argn.LocalName);
            if (i >= 0) {
                nodes[i] = arg;
            }
            else {
                // If we can't find by namespaceURI, localName, then we find by
                // nodeName so we know where to insert.
                i = FindNamePoint(argn.NodeName,0);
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

            // notify document
            ownerNode.OwnerDocumentImpl().SetAttrNode(argn, null);
            return i;
        }
    }
}
