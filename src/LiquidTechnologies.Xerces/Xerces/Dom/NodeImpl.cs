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
// (org/apache/xerces/dom/NodeImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// NodeImpl provides the basic structure of a DOM tree. It is never used
    /// directly, but instead is subclassed to add type and data
    /// information, and additional methods, appropriate to each node of
    /// the tree. Only its subclasses should be instantiated -- and those,
    /// with the exception of Document itself, only through a specific
    /// Document's factory methods.
    ///
    /// The Node interface provides shared behaviors such as siblings and
    /// children, both for consistency and so that the most common tree
    /// operations may be performed without constantly having to downcast
    /// to specific node types. When there is no obvious mapping for one of
    /// these queries, it will respond with null.
    /// Note that the default behavior is that children are forbidden. To
    /// permit them, the subclass ParentNode overrides several methods.
    ///
    ///
    /// NodeImpl also implements NodeList, so it can return itself in
    /// response to the <see cref="ChildNodes"/> query. This eliminates the need
    /// for a separate ChildNodeList object. Note that this is an
    /// IMPLEMENTATION DETAIL; applications should <em>never</em> assume that
    /// this identity exists.
    ///
    ///
    /// All nodes in a single document must originate
    /// in that document. (Note that this is much tighter than "must be
    /// same implementation") Nodes are all aware of their ownerDocument,
    /// and attempts to mismatch will throw WRONG_DOCUMENT_ERR.
    ///
    ///
    /// However, to save memory not all nodes always have a direct reference
    /// to their ownerDocument. When a node is owned by another node it relies
    /// on its owner to store its ownerDocument. Parent nodes always store it
    /// though, so there is never more than one level of indirection.
    /// And when a node doesn't have an owner, ownerNode refers to its
    /// ownerDocument.
    ///
    ///
    /// This class doesn't directly support mutation events, however, it still
    /// implements the EventTarget interface and forward all related calls to the
    /// document so that the document class do so.
    ///
    /// </summary>
    [Serializable]
    public abstract class NodeImpl : Node, NodeList, EventTarget, NodeEqualityWithQname
    {
        //
        // Constants
        //
        
        
        // TreePosition Constants.
        // Taken from DOM L3 Node interface.
        /// <summary>The node precedes the reference node.</summary>
        public const short TREE_POSITION_PRECEDING = 0x01;

        /// <summary>The node follows the reference node.</summary>
        public const short TREE_POSITION_FOLLOWING = 0x02;

        /// <summary>The node is an ancestor of the reference node.</summary>
        public const short TREE_POSITION_ANCESTOR = 0x04;

        /// <summary>The node is a descendant of the reference node.</summary>
        public const short TREE_POSITION_DESCENDANT = 0x08;

        /// <summary>
        /// The two nodes have an equivalent position. This is the case of two
        /// attributes that have the same <c>ownerElement</c>, and two
        /// nodes that are the same.
        /// </summary>
        public const short TREE_POSITION_EQUIVALENT = 0x10;

        /// <summary>
        /// The two nodes are the same. Two nodes that are the same have an
        /// equivalent position, though the reverse may not be true.
        /// </summary>
        public const short TREE_POSITION_SAME_NODE = 0x20;

        /// <summary>
        /// The two nodes are disconnected, they do not have any common ancestor.
        /// This is the case of two nodes that are not in the same document.
        /// </summary>
        public const short TREE_POSITION_DISCONNECTED = 0x00;

        // DocumentPosition
        public const short DOCUMENT_POSITION_DISCONNECTED = 0x01;

        public const short DOCUMENT_POSITION_PRECEDING = 0x02;

        public const short DOCUMENT_POSITION_FOLLOWING = 0x04;

        public const short DOCUMENT_POSITION_CONTAINS = 0x08;

        public const short DOCUMENT_POSITION_IS_CONTAINED = 0x10;

        public const short DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC = 0x20;

        // public
        /// <summary>Element definition node type.</summary>
        public const short ELEMENT_DEFINITION_NODE = 21;

        //
        // Data
        //
        
        // links
        protected internal NodeImpl ownerNode;

        // typically the parent but not always!
        
        // data
        protected internal short flags;

        protected internal const short READONLY = 0x1<<0;

        protected internal const short SYNCDATA = 0x1<<1;

        protected internal const short SYNCCHILDREN = 0x1<<2;

        protected internal const short OWNED = 0x1<<3;

        protected internal const short FIRSTCHILD = 0x1<<4;

        protected internal const short SPECIFIED = 0x1<<5;

        protected internal const short IGNORABLEWS = 0x1<<6;

        protected internal const short HASSTRING = 0x1<<7;

        protected internal const short NORMALIZED = 0x1<<8;

        protected internal const short ID = 0x1<<9;

        //
        // Constructors
        //
        /// <summary>
        /// No public constructor; only subclasses of Node should be
        /// instantiated, and those normally via a Document's factory methods
        ///
        /// Every Node knows what Document it belongs to.
        /// </summary>
        protected internal NodeImpl(CoreDocumentImpl ownerDocument)
        {
            // as long as we do not have any owner, ownerNode is our ownerDocument
            ownerNode = ownerDocument;
        }

        // <init>(CoreDocumentImpl)
        /// <summary>Constructor for serialization.</summary>
        public NodeImpl()
        {
        }

        //
        // Node methods
        //
        /// <summary>
        /// A short integer indicating what type of node this is. The named
        /// constants for this value are defined in the org.w3c.dom.Node interface.
        /// </summary>
        public abstract short NodeType { get; }

        /// <summary>the name of this node.</summary>
        public abstract string NodeName { get; }

        /// <summary>Returns the node value.</summary>
        /// <returns>this implementation will always return <c>null</c></returns>
        /// <exception cref="DOMException">DOMSTRING_SIZE_ERR is not thrown by this implementation</exception>
        public virtual string NodeValue
        {
            get
            {
                return null;            // overridden in some subclasses
            }
            // <summary>Sets the node value.</summary>
            // <param name="x">will not be used by this class but can be used in subclasses</param>
            // <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR may be thrown by subclasses</exception>
            set
            {
                // Default behavior is to do nothing, overridden in some subclasses
            }
        }

        /// <summary>
        /// Adds a child node to the end of the list of children for this node.
        /// Convenience shorthand for <c>insertBefore(newChild, null)</c>.
        ///
        ///
        /// By default, we do not accept any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <param name="newChild">a new child node</param>
        /// <returns>newChild, in its new state (relocated, or emptied in the case of DocumentNode)</returns>
        /// <exception cref="DOMException">HIERARCHY_REQUEST_ERR if newChild is of a type that shouldn't be a child of this node</exception>
        /// <exception cref="DOMException">WRONG_DOCUMENT_ERR if newChild has a different owner document than we do</exception>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if this node is read-only</exception>
        /// <seealso cref="InsertBefore"/>
        /// <seealso cref="ParentNode"/>
        public virtual Node AppendChild(Node newChild)
        {
            return InsertBefore(newChild, null);
        }

        /// <summary>
        /// Returns a duplicate of a given node. You can consider this a
        /// generic "copy constructor" for nodes. The newly returned object should
        /// be completely independent of the source object's subtree, so changes
        /// in one after the clone has been made will not affect the other.
        ///
        /// Note: since we never have any children deep is meaningless here,
        /// ParentNode overrides this behavior.
        ///
        ///
        /// Example: Cloning a Text node will copy both the node and the text it
        /// contains.
        ///
        ///
        /// Example: Cloning something that has children -- Element or Attr, for
        /// example -- will _not_ clone those children unless a "deep clone"
        /// has been requested. A shallow clone of an Attr node will yield an
        /// empty Attr of the same name.
        ///
        ///
        /// NOTE: Clones will always be read/write, even if the node being cloned
        /// is read-only, to permit applications using only the DOM API to obtain
        /// editable copies of locked portions of the tree.
        ///
        /// </summary>
        /// <param name="deep">
        /// if true, recursively clone the subtree under the specified
        ///    node; if false, clone only the node itself (and its attributes, if it is an Element)
        /// </param>
        /// <returns>a duplicate of a given node</returns>
        /// <seealso cref="ParentNode"/>
        public virtual Node CloneNode(bool deep)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }

            NodeImpl newnode;
            try {
                newnode = (NodeImpl)MemberwiseClone();
            }
            catch (NotSupportedException e) {
                // if we get here we have an error in our program we may as well
                // be vocal about it, so that people can take appropriate action.
                throw new Exception("**Internal Error**" + e);
            }

            // Need to break the association w/ original kids
            newnode.ownerNode      = OwnerDocumentImpl();
            newnode.IsOwned = false;

            // By default, we make all clones readwrite,
            // this is overridden in readonly subclasses
            newnode.IsReadOnly = false;

            OwnerDocumentImpl().CallUserDataHandlers(this, newnode,
                                                 UserDataHandlerConstants.NODE_CLONED);

            return newnode;
        }

        // cloneNode(boolean):Node
        /// <summary>
        /// Find the Document that this Node belongs to (the document in
        /// whose context the Node was created). The Node may or may not
        /// currently be part of that Document's actual contents.
        /// </summary>
        /// <returns>the Document that this Node belongs to</returns>
        /// <seealso cref="Document"/>
        public virtual Document OwnerDocument
        {
            get
            {
                // if we have an owner simply forward the request
                // otherwise ownerNode is our ownerDocument
                if (IsOwned) {
                    return ownerNode.OwnerDocumentImpl();
                } else {
                    return (Document) ownerNode;
                }
            }
        }

        /// <summary>
        /// same as above but returns internal type and this one is not overridden
        /// by CoreDocumentImpl to return null
        /// </summary>
        internal virtual CoreDocumentImpl OwnerDocumentImpl()
        {
            // if we have an owner simply forward the request
            // otherwise ownerNode is our ownerDocument
            if (IsOwned) {
                return ownerNode.OwnerDocumentImpl();
            } else {
                return (CoreDocumentImpl) ownerNode;
            }
        }

        /// <summary>
        /// NON-DOM
        /// set the ownerDocument of this node
        /// </summary>
        protected internal virtual void SetOwnerDocument(CoreDocumentImpl doc)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            // if we have an owner we rely on it to have it right
            // otherwise ownerNode is our ownerDocument
            if (!IsOwned) {
                ownerNode = doc;
            }
        }

        /// <summary>Returns the node number.</summary>
        /// <returns>the node number for this node</returns>
        protected internal virtual int NodeNumber
        {
            get
            {
                int nodeNumber;
                CoreDocumentImpl cd = (CoreDocumentImpl)(this.OwnerDocument);
                nodeNumber = cd.GetNodeNumber(this);
                return nodeNumber;
            }
        }

        /// <summary>
        /// Obtain the DOM-tree parent of this node, or null if it is not
        /// currently active in the DOM tree (perhaps because it has just been
        /// created or removed). Note that Document, DocumentFragment, and
        /// Attribute will never have parents.
        /// </summary>
        /// <returns>the DOM-tree parent of this node, or null</returns>
        /// <seealso cref="Node"/>
        public virtual Node ParentNode
        {
            get
            {
                return null;            // overridden by ChildNode
            }
        }

        /*
        * same as above but returns internal type
        */
        internal virtual NodeImpl ParentNodeImpl()
        {
            return null;
        }

        /// <summary>The next child of this node's parent, or null if none.</summary>
        /// <returns>the next child of this node's parent, or null</returns>
        public virtual Node NextSibling
        {
            get
            {
                return null;            // default behavior, overridden in ChildNode
            }
        }

        /// <summary>The previous child of this node's parent, or null if none.</summary>
        /// <returns>the previous child of this node's parent, or null</returns>
        /// <seealso cref="Node"/>
        public virtual Node PreviousSibling
        {
            get
            {
                return null;            // default behavior, overridden in ChildNode
            }
        }

        internal virtual ChildNode PreviousSiblingImpl()
        {
            return null;            // default behavior, overridden in ChildNode
        }

        /// <summary>
        /// Return the collection of attributes associated with this node,
        /// or null if none. At this writing, Element is the only type of node
        /// which will ever have attributes.
        /// </summary>
        /// <returns>the collection of attributes associated with this node, or null</returns>
        /// <seealso cref="ElementImpl"/>
        public virtual NamedNodeMap Attributes
        {
            get
            {
                return null; // overridden in ElementImpl
            }
        }

        /// <summary>Returns whether this node (if it is an element) has any attributes.</summary>
        /// <returns>true if this node has any attributes, otherwise false</returns>
        /// <seealso cref="ElementImpl"/>
        public virtual bool HasAttributes()
        {
            return false;           // overridden in ElementImpl
        }

        /// <summary>
        /// Test whether this node has any children. Convenience shorthand
        /// for (<c>Node.getFirstChild() != null</c>)
        ///
        /// By default, we do not have any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <returns>true if this node has children, otherwise false</returns>
        /// <seealso cref="ParentNode"/>
        public virtual bool HasChildNodes()
        {
            return false;
        }

        /// <summary>
        /// Obtain a NodeList enumerating all children of this node. If there
        /// are none, an (initially) empty NodeList is returned.
        ///
        /// NodeLists are "live"; as children are added/removed the NodeList
        /// will immediately reflect those changes. Also, the NodeList refers
        /// to the actual nodes, so changes to those nodes made via the DOM tree
        /// will be reflected in the NodeList and vice versa.
        ///
        /// In this implementation, Nodes implement the NodeList interface and
        /// provide their own getChildNodes() support. Other DOMs may solve this
        /// differently.
        /// </summary>
        /// <returns>a NodeList enumerating all children of this node</returns>
        public virtual NodeList ChildNodes
        {
            get
            {
                return this;
            }
        }

        /// <summary>
        /// The first child of this Node, or null if none.
        ///
        /// By default, we do not have any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <returns>the first child of this Node, or null</returns>
        /// <seealso cref="ParentNode"/>
        public virtual Node FirstChild
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// The last child of this Node, or null if none.
        ///
        /// By default, we do not have any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <returns>the last child of this Node, or null</returns>
        /// <seealso cref="ParentNode"/>
        public virtual Node LastChild
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Move one or more node(s) to our list of children. Note that this
        /// implicitly removes them from their previous parent.
        ///
        /// By default, we do not accept any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <param name="newChild">
        /// The Node to be moved to our subtree. As a
        /// convenience feature, inserting a DocumentNode will instead insert
        /// all its children.
        /// </param>
        /// <param name="refChild">
        /// Current child which newChild should be placed
        /// immediately before. If refChild is null, the insertion occurs
        /// after all existing Nodes, like appendChild().
        /// </param>
        /// <returns>
        /// newChild, in its new state (relocated, or emptied in the case of
        /// DocumentNode.)
        /// </returns>
        /// <exception cref="DOMException">
        /// HIERARCHY_REQUEST_ERR if newChild is of a
        /// type that shouldn't be a child of this node, or if newChild is an
        /// ancestor of this node.
        /// </exception>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR if newChild has a
        /// different owner document than we do.
        /// </exception>
        /// <exception cref="DOMException">
        /// NOT_FOUND_ERR if refChild is not a child of
        /// this node.
        /// </exception>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR if this node is
        /// read-only.
        /// </exception>
        /// <seealso cref="ParentNode"/>
        public virtual Node InsertBefore(Node newChild, Node refChild)
        {
            throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR,
                      DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN,
                         "HIERARCHY_REQUEST_ERR", null));
        }

        /// <summary>
        /// Remove a child from this Node. The removed child's subtree
        /// remains intact so it may be re-inserted elsewhere.
        ///
        /// By default, we do not have any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <returns>oldChild, in its new state (removed).</returns>
        /// <exception cref="DOMException">
        /// NOT_FOUND_ERR if oldChild is not a child of
        /// this node.
        /// </exception>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR if this node is
        /// read-only.
        /// </exception>
        /// <seealso cref="ParentNode"/>
        public virtual Node RemoveChild(Node oldChild)
        {
            throw new DOMException(DOMException.NOT_FOUND_ERR,
                      DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN,
                         "NOT_FOUND_ERR", null));
        }

        /// <summary>
        /// Make newChild occupy the location that oldChild used to
        /// have. Note that newChild will first be removed from its previous
        /// parent, if any. Equivalent to inserting newChild before oldChild,
        /// then removing oldChild.
        ///
        /// By default, we do not have any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <returns>oldChild, in its new state (removed).</returns>
        /// <exception cref="DOMException">
        /// HIERARCHY_REQUEST_ERR if newChild is of a
        /// type that shouldn't be a child of this node, or if newChild is
        /// one of our ancestors.
        /// </exception>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR if newChild has a
        /// different owner document than we do.
        /// </exception>
        /// <exception cref="DOMException">
        /// NOT_FOUND_ERR if oldChild is not a child of
        /// this node.
        /// </exception>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR if this node is
        /// read-only.
        /// </exception>
        /// <seealso cref="ParentNode"/>
        public virtual Node ReplaceChild(Node newChild, Node oldChild)
        {
            throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR,
                      DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN,
                         "HIERARCHY_REQUEST_ERR", null));
        }

        //
        // NodeList methods
        //
        /// <summary>
        /// NodeList method: Count the immediate children of this node
        ///
        /// By default, we do not have any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <returns>the number of children this node has</returns>
        /// <seealso cref="ParentNode"/>
        public virtual int Length
        {
            get
            {
                return 0;
            }
        }

        /// <summary>
        /// NodeList method: Return the Nth immediate child of this node, or
        /// null if the index is out of bounds.
        ///
        /// By default, we do not have any children, ParentNode overrides this.
        ///
        /// </summary>
        /// <param name="index">an index for a specific child node</param>
        /// <returns>a child node based on the supplied index, or null</returns>
        /// <seealso cref="ParentNode"/>
        public virtual Node Item(int index)
        {
            return null;
        }

        //
        // DOM2: methods, getters, setters
        //
        /// <summary>
        /// Puts all <c>Text</c> nodes in the full depth of the sub-tree
        /// underneath this <c>Node</c>, including attribute nodes, into a
        /// "normal" form where only markup (e.g., tags, comments, processing
        /// instructions, CDATA sections, and entity references) separates
        /// <c>Text</c> nodes, i.e., there are no adjacent <c>Text</c>
        /// nodes.  This can be used to ensure that the DOM view of a document is
        /// the same as if it were saved and re-loaded, and is useful when
        /// operations (such as XPointer lookups) that depend on a particular
        /// document tree structure are to be used.In cases where the document
        /// contains <c>CDATASections</c>, the normalize operation alone may
        /// not be sufficient, since XPointers do not differentiate between
        /// <c>Text</c> nodes and <c>CDATASection</c> nodes.
        ///
        /// Note that this implementation simply calls normalize() on this Node's
        /// children. It is up to implementors or Node to override normalize()
        /// to take action.
        ///
        /// </summary>
        public virtual void Normalize()
        {
            /* By default, we do not have any children, ParentNode overrides this behavior */
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        /// Tests whether the DOM implementation implements a specific feature and
        /// that feature is supported by this node.
        /// </summary>
        /// <param name="feature">
        /// The package name of the feature to test. This is the same
        /// name as what can be passed to the method hasFeature on
        /// DOMImplementation.
        /// </param>
        /// <param name="version">
        /// This is the version number of the package name to
        /// test. In Level 2, version 1, this is the string "2.0". If the version is
        /// not specified, supporting any version of the feature will cause the
        /// method to return true.
        /// </param>
        /// <returns>true if this node defines a subtree within which the specified feature is supported, otherwise false</returns>
        public virtual bool IsSupported(string feature, string version)
        {
            return OwnerDocumentImpl().Implementation.HasFeature(feature,
                                                                  version);
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// The namespace URI of this node, or null if it is unspecified. When this
        /// node is of any type other than <see cref="Node.ELEMENT_NODE"/> and <see cref="Node.ELEMENT_NODE"/>, this is
        /// always null and setting it has no effect.
        ///
        ///
        /// This is not a computed value that is the result of a namespace lookup
        /// based on an examination of the namespace declarations in scope. It is
        /// merely the namespace URI given at creation time.
        ///
        ///
        /// For nodes created with a DOM Level 1 method, such as createElement
        /// from the Document interface, this is null.
        ///
        /// </summary>
        /// <seealso cref="AttrNSImpl"/>
        /// <seealso cref="ElementNSImpl"/>
        public virtual string NamespaceURI
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// The namespace prefix of this node, or null if it is unspecified. When
        /// this node is of any type other than <see cref="Node.ELEMENT_NODE"/> and <see cref="Node.ELEMENT_NODE"/> this
        /// is always null and setting it has no effect.
        ///
        ///
        /// For nodes created with a DOM Level 1 method, such as createElement
        /// from the Document interface, this is null.
        ///
        /// </summary>
        /// <seealso cref="AttrNSImpl"/>
        /// <seealso cref="ElementNSImpl"/>
        public virtual string Prefix
        {
            get
            {
                return null;
            }
            // <summary>
            // Introduced in DOM Level 2.
            //
            // The namespace prefix of this node, or null if it is unspecified. When
            // this node is of any type other than <see cref="Node.ELEMENT_NODE"/> and <see cref="Node.ELEMENT_NODE"/>
            // this is always null and setting it has no effect.
            //
            //
            // For nodes created with a DOM Level 1 method, such as createElement from
            // the Document interface, this is null.
            //
            //
            // Note that setting this attribute changes the nodeName attribute, which
            // holds the qualified name, as well as the tagName and name attributes of
            // the Element and Attr interfaces, when applicable.
            //
            // </summary>
            // <exception cref="DOMException">
            // INVALID_CHARACTER_ERR Raised if the specified
            //  prefix contains an invalid character.
            // </exception>
            // <seealso cref="AttrNSImpl"/>
            // <seealso cref="ElementNSImpl"/>
            set
            {
                throw new DOMException(DOMException.NAMESPACE_ERR,
                          DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN,
                             "NAMESPACE_ERR", null));
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Returns the local part of the qualified name of this node.
        /// For nodes created with a DOM Level 1 method, such as createElement
        /// from the Document interface, and for nodes of any type other than
        /// <see cref="Node.ELEMENT_NODE"/> and <see cref="Node.ATTRIBUTE_NODE"/> this is
        /// the same as the nodeName attribute.
        ///
        /// </summary>
        /// <seealso cref="AttrNSImpl"/>
        /// <seealso cref="ElementNSImpl"/>
        /// <seealso cref="Node.ELEMENT_NODE"/>
        /// <seealso cref="Node.ATTRIBUTE_NODE"/>
        public virtual string LocalName
        {
            get
            {
                return null;
            }
        }

        //
        // EventTarget support
        //
        public virtual void AddEventListener(string type, EventListener listener, bool useCapture)
        {
            // simply forward to Document
            OwnerDocumentImpl().AddEventListener(this, type, listener, useCapture);
        }

        public virtual void RemoveEventListener(string type, EventListener listener, bool useCapture)
        {
            // simply forward to Document
            OwnerDocumentImpl().RemoveEventListener(this, type, listener, useCapture);
        }

        public virtual bool DispatchEvent(Event @event)
        {
            // simply forward to Document
            return OwnerDocumentImpl().DispatchEvent(this, @event);
        }

        //
        // Public DOM Level 3 methods
        //
        /// <summary>
        /// The absolute base URI of this node or <c>null</c> if undefined.
        /// This value is computed according to . However, when the
        /// <c>Document</c> supports the feature "HTML", the base URI is
        /// computed using first the value of the href attribute of the HTML BASE
        /// element if any, and the value of the <c>documentURI</c>
        /// attribute from the <c>Document</c> interface otherwise.
        /// When the node is an <c>Element</c>, a <c>Document</c>
        /// or a a <c>ProcessingInstruction</c>, this attribute represents
        /// the properties [base URI] defined in. When the node is a
        /// <c>Notation</c>, an <c>Entity</c>, or an
        /// <c>EntityReference</c>, this attribute represents the
        /// properties [declaration base URI] in the . How will this be affected
        /// by resolution of relative namespace URIs issue? It's not. Should this
        /// only be on Document, Element, ProcessingInstruction, Entity, and
        /// Notation nodes, according to the infoset? If not, what is it equal to
        /// on other nodes? Null? An empty string? I think it should be the
        /// parent's. No. Should this be read-only and computed or and actual
        /// read-write attribute?Read-only and computed (F2F 19 Jun 2000 and
        /// teleconference 30 May 2001). If the base HTML element is not yet
        /// attached to a document, does the insert change the Document.baseURI?
        /// Yes. (F2F 26 Sep 2001)
        /// </summary>
        /// <returns>the absolute base URI of this node or null</returns>
        public virtual string BaseURI
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Compares a node with this node with regard to their position in the
        /// tree and according to the document order. This order can be extended
        /// by module that define additional types of nodes.
        /// </summary>
        /// <param name="other">the node to compare against this node</param>
        /// <returns>how the given node is positioned relatively to this node</returns>
        [Obsolete("Deprecated.")]
        public virtual short CompareTreePosition(Node other)
        {
            // Questions of clarification for this method - to be answered by the
            // DOM WG.   Current assumptions listed - LM
            //
            // 1. How do ENTITY nodes compare?
            //    Current assumption: TREE_POSITION_DISCONNECTED, as ENTITY nodes
            //    aren't really 'in the tree'
            //
            // 2. How do NOTATION nodes compare?
            //    Current assumption: TREE_POSITION_DISCONNECTED, as NOTATION nodes
            //    aren't really 'in the tree'
            //
            // 3. Are TREE_POSITION_ANCESTOR and TREE_POSITION_DESCENDANT
            //    only relevant for nodes that are "part of the document tree"?
            //     <outer>
            //         <inner  myattr="true"/>
            //     </outer>
            //    Is the element node "outer" considered an ancestor of "myattr"?
            //    Current assumption: No.
            //
            // 4. How do children of ATTRIBUTE nodes compare (with eachother, or
            //    with children of other attribute nodes with the same element)
            //    Current assumption: Children of ATTRIBUTE nodes are treated as if
            //    they they are the attribute node itself, unless the 2 nodes
            //    are both children of the same attribute.
            //
            // 5. How does an ENTITY_REFERENCE node compare with it's children?
            //    Given the DOM, it should precede its children as an ancestor.
            //    Given "document order",  does it represent the same position?
            //    Current assumption: An ENTITY_REFERENCE node is an ancestor of its
            //    children.
            //
            // 6. How do children of a DocumentFragment compare?
            //    Current assumption: If both nodes are part of the same document
            //    fragment, there are compared as if they were part of a document.


            // If the nodes are the same...
            if (this==other)
              return (TREE_POSITION_SAME_NODE | TREE_POSITION_EQUIVALENT);

            // If either node is of type ENTITY or NOTATION, compare as disconnected
            short thisType = this.NodeType;
            short otherType = other.NodeType;

            // If either node is of type ENTITY or NOTATION, compare as disconnected
            if (thisType == NodeConstants.ENTITY_NODE ||
                thisType == NodeConstants.NOTATION_NODE ||
                otherType == NodeConstants.ENTITY_NODE ||
                otherType == NodeConstants.NOTATION_NODE ) {
              return TREE_POSITION_DISCONNECTED;
            }

            // Find the ancestor of each node, and the distance each node is from
            // its ancestor.
            // During this traversal, look for ancestor/descendant relationships
            // between the 2 nodes in question.
            // We do this now, so that we get this info correct for attribute nodes
            // and their children.

            Node node;
            Node thisAncestor = this;
            Node otherAncestor = other;
            int thisDepth=0;
            int otherDepth=0;
            for (node=this; node != null; node = node.ParentNode) {
                thisDepth +=1;
                if (node == other)
                  // The other node is an ancestor of this one.
                  return (TREE_POSITION_ANCESTOR | TREE_POSITION_PRECEDING);
                thisAncestor = node;
            }

            for (node=other; node!=null; node=node.ParentNode) {
                otherDepth +=1;
                if (node == this)
                  // The other node is a descendant of the reference node.
                  return (TREE_POSITION_DESCENDANT | TREE_POSITION_FOLLOWING);
                otherAncestor = node;
            }


            Node thisNode = this;
            Node otherNode = other;

            int thisAncestorType = thisAncestor.NodeType;
            int otherAncestorType = otherAncestor.NodeType;

            // if the ancestor is an attribute, get owning element.
            // we are now interested in the owner to determine position.

            if (thisAncestorType == NodeConstants.ATTRIBUTE_NODE)  {
               thisNode = ((AttrImpl)thisAncestor).OwnerElement;
            }
            if (otherAncestorType == NodeConstants.ATTRIBUTE_NODE) {
               otherNode = ((AttrImpl)otherAncestor).OwnerElement;
            }

            // Before proceeding, we should check if both ancestor nodes turned
            // out to be attributes for the same element
            if (thisAncestorType == NodeConstants.ATTRIBUTE_NODE &&
                otherAncestorType == NodeConstants.ATTRIBUTE_NODE &&
                thisNode==otherNode)
                return TREE_POSITION_EQUIVALENT;

            // Now, find the ancestor of the owning element, if the original
            // ancestor was an attribute

            // Note:  the following 2 loops are quite close to the ones above.
            // May want to common them up.  LM.
            if (thisAncestorType == NodeConstants.ATTRIBUTE_NODE) {
                thisDepth=0;
                for (node=thisNode; node != null; node=node.ParentNode) {
                    thisDepth +=1;
                    if (node == otherNode)
                      // The other node is an ancestor of the owning element
                      {
                      return TREE_POSITION_PRECEDING;
                      }
                    thisAncestor = node;
                }
            }

            // Now, find the ancestor of the owning element, if the original
            // ancestor was an attribute
            if (otherAncestorType == NodeConstants.ATTRIBUTE_NODE) {
                otherDepth=0;
                for (node=otherNode; node != null; node=node.ParentNode) {
                    otherDepth +=1;
                    if (node == thisNode)
                      // The other node is a descendant of the reference
                      // node's element
                      return TREE_POSITION_FOLLOWING;
                    otherAncestor = node;
                }
            }

            // thisAncestor and otherAncestor must be the same at this point,
            // otherwise, we are not in the same tree or document fragment
            if (thisAncestor != otherAncestor)
              return TREE_POSITION_DISCONNECTED;


            // Go up the parent chain of the deeper node, until we find a node
            // with the same depth as the shallower node

            if (thisDepth > otherDepth) {
              for (int i=0; i<thisDepth - otherDepth; i++)
                thisNode = thisNode.ParentNode;
              // Check if the node we have reached is in fact "otherNode". This can
              // happen in the case of attributes.  In this case, otherNode
              // "precedes" this.
              if (thisNode == otherNode)
                return TREE_POSITION_PRECEDING;
            }

            else {
              for (int i=0; i<otherDepth - thisDepth; i++)
                otherNode = otherNode.ParentNode;
              // Check if the node we have reached is in fact "thisNode".  This can
              // happen in the case of attributes.  In this case, otherNode
              // "follows" this.
              if (otherNode == thisNode)
                return TREE_POSITION_FOLLOWING;
            }

            // We now have nodes at the same depth in the tree.  Find a common
            // ancestor.
            Node thisNodeP, otherNodeP;
            for (thisNodeP=thisNode.ParentNode,
                      otherNodeP=otherNode.ParentNode;
                 thisNodeP!=otherNodeP;) {
                 thisNode = thisNodeP;
                 otherNode = otherNodeP;
                 thisNodeP = thisNodeP.ParentNode;
                 otherNodeP = otherNodeP.ParentNode;
            }

            // At this point, thisNode and otherNode are direct children of
            // the common ancestor.
            // See whether thisNode or otherNode is the leftmost

            for (Node current=thisNodeP.FirstChild;
                      current!=null;
                      current=current.NextSibling) {
                   if (current==otherNode) {
                     return TREE_POSITION_PRECEDING;
                   }
                   else if (current==thisNode) {
                     return TREE_POSITION_FOLLOWING;
                   }
            }
            // REVISIT:  shouldn't get here.   Should probably throw an
            // exception
            return 0;
        }

        /// <summary>Compares a node with this node with regard to their position in the document.</summary>
        /// <param name="other">the node to compare against this node</param>
        /// <returns>a bit-combination representing thr position of the given node, relative to this node</returns>
        /// <seealso cref="DOCUMENT_POSITION_DISCONNECTED"/>
        /// <seealso cref="DOCUMENT_POSITION_PRECEDING"/>
        /// <seealso cref="DOCUMENT_POSITION_FOLLOWING"/>
        /// <seealso cref="DOCUMENT_POSITION_CONTAINS"/>
        /// <seealso cref="DOCUMENT_POSITION_IS_CONTAINED"/>
        /// <seealso cref="DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC"/>
        public virtual short CompareDocumentPosition(Node other)
        {

                    // If the nodes are the same, no flags should be set
                    if (this==other)
                      return 0;

                    // check if other is from a different implementation
                    if (other != null && !(other is NodeImpl)) {
                        // other comes from a different implementation
                        string msg = DOMMessageFormatter.FormatMessage(
                           DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                        throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                    }

                    Document thisOwnerDoc, otherOwnerDoc;
                    // get the respective Document owners.
                    if (this.NodeType == NodeConstants.DOCUMENT_NODE)
                      thisOwnerDoc = (Document)this;
                    else
                      thisOwnerDoc = this.OwnerDocument;
                    if (other.NodeType == NodeConstants.DOCUMENT_NODE)
                      otherOwnerDoc = (Document)other;
                    else
                      otherOwnerDoc = other.OwnerDocument;

                    // If from different documents, we know they are disconnected.
                    // and have an implementation dependent order
                    if (thisOwnerDoc != otherOwnerDoc &&
                        thisOwnerDoc !=null &&
                        otherOwnerDoc !=null)
             {
                      int otherDocNum = ((CoreDocumentImpl)otherOwnerDoc).NodeNumber;
                      int thisDocNum = ((CoreDocumentImpl)thisOwnerDoc).NodeNumber;
                      if (otherDocNum > thisDocNum)
                        return DOCUMENT_POSITION_DISCONNECTED |
                               DOCUMENT_POSITION_FOLLOWING |
                               DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC;
                      else
                        return DOCUMENT_POSITION_DISCONNECTED |
                               DOCUMENT_POSITION_PRECEDING |
                               DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC;

                    }

                    // Find the ancestor of each node, and the distance each node is from
                    // its ancestor.
                    // During this traversal, look for ancestor/descendant relationships
                    // between the 2 nodes in question.
                    // We do this now, so that we get this info correct for attribute nodes
                    // and their children.

                    Node node;
                    Node thisAncestor = this;
                    Node otherAncestor = other;

                    int thisDepth=0;
                    int otherDepth=0;
                    for (node=this; node != null; node = node.ParentNode) {
                        thisDepth +=1;
                        if (node == other)
                          // The other node is an ancestor of this one.
                          return (DOCUMENT_POSITION_CONTAINS |
                                  DOCUMENT_POSITION_PRECEDING);
                        thisAncestor = node;
                    }

                    for (node=other; node!=null; node=node.ParentNode) {
                        otherDepth +=1;
                        if (node == this)
                          // The other node is a descendant of the reference node.
                          return (DOCUMENT_POSITION_IS_CONTAINED |
                                  DOCUMENT_POSITION_FOLLOWING);
                        otherAncestor = node;
                    }



                    int thisAncestorType = thisAncestor.NodeType;
                    int otherAncestorType = otherAncestor.NodeType;
                    Node thisNode = this;
                    Node otherNode = other;

                    // Special casing for ENTITY, NOTATION, DOCTYPE and ATTRIBUTES
                    // LM:  should rewrite this.
                    switch (thisAncestorType) {
                      case NodeConstants.NOTATION_NODE:
                      case NodeConstants.ENTITY_NODE: {
                        DocumentType container = thisOwnerDoc.Doctype;
                        if (container == otherAncestor) return
                               (DOCUMENT_POSITION_CONTAINS | DOCUMENT_POSITION_PRECEDING);
                        switch (otherAncestorType) {
                          case NodeConstants.NOTATION_NODE:
                          case NodeConstants.ENTITY_NODE:  {
                            if (thisAncestorType != otherAncestorType)
                             // the nodes are of different types
                             return ((thisAncestorType>otherAncestorType) ?
                                DOCUMENT_POSITION_PRECEDING:DOCUMENT_POSITION_FOLLOWING);
                            else {
                             // the nodes are of the same type.  Find order.
                             if (thisAncestorType == NodeConstants.NOTATION_NODE)

                                 if (((NamedNodeMapImpl)container.Notations).Precedes(otherAncestor,thisAncestor))
                                   return (DOCUMENT_POSITION_PRECEDING |
                                           DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC);
                                 else
                                   return (DOCUMENT_POSITION_FOLLOWING |
                                           DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC);
                             else
                                 if (((NamedNodeMapImpl)container.Entities).Precedes(otherAncestor,thisAncestor))
                                   return (DOCUMENT_POSITION_PRECEDING |
                                           DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC);
                                 else
                                   return (DOCUMENT_POSITION_FOLLOWING |
                                           DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC);
                            }
                          }
                        }
                        thisNode = thisAncestor = thisOwnerDoc;
                        break;
                      }
                      case NodeConstants.DOCUMENT_TYPE_NODE: {
                        if (otherNode == thisOwnerDoc)
                          return (DOCUMENT_POSITION_PRECEDING |
                                  DOCUMENT_POSITION_CONTAINS);
                        else if (thisOwnerDoc!=null && thisOwnerDoc==otherOwnerDoc)
                          return (DOCUMENT_POSITION_FOLLOWING);
                        break;
                      }
                      case NodeConstants.ATTRIBUTE_NODE: {
                        thisNode = ((AttrImpl)thisAncestor).OwnerElement;
                        if (otherAncestorType==NodeConstants.ATTRIBUTE_NODE) {
                          otherNode = ((AttrImpl)otherAncestor).OwnerElement;
                          if (otherNode == thisNode) {
                            if (((NamedNodeMapImpl)thisNode.Attributes).Precedes(other,this))
                              return (DOCUMENT_POSITION_PRECEDING |
                                      DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC);
                            else
                              return (DOCUMENT_POSITION_FOLLOWING |
                                      DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC);
                          }
                        }

                        // Now, find the ancestor of the element
                        thisDepth=0;
                        for (node=thisNode; node != null; node=node.ParentNode) {
                            thisDepth +=1;
                            if (node == otherNode)
                              {
                              // The other node is an ancestor of the owning element
                              return (DOCUMENT_POSITION_CONTAINS |
                                      DOCUMENT_POSITION_PRECEDING);
                              }
                            thisAncestor = node;
                        }
                      }
                          break; // PORT: Java falls out of the switch
                    }
                    switch (otherAncestorType) {
                      case NodeConstants.NOTATION_NODE:
                      case NodeConstants.ENTITY_NODE: {
                      DocumentType container = thisOwnerDoc.Doctype;
                        if (container == this) return (DOCUMENT_POSITION_IS_CONTAINED |
                                                      DOCUMENT_POSITION_FOLLOWING);
                        otherNode = otherAncestor = thisOwnerDoc;
                        break;
                      }
                      case NodeConstants.DOCUMENT_TYPE_NODE: {
                        if (thisNode == otherOwnerDoc)
                          return (DOCUMENT_POSITION_FOLLOWING |
                                  DOCUMENT_POSITION_IS_CONTAINED);
                        else if (otherOwnerDoc!=null && thisOwnerDoc==otherOwnerDoc)
                          return (DOCUMENT_POSITION_PRECEDING);
                        break;
                      }
                      case NodeConstants.ATTRIBUTE_NODE: {
                        otherDepth=0;
                        otherNode = ((AttrImpl)otherAncestor).OwnerElement;
                        for (node=otherNode; node != null; node=node.ParentNode) {
                            otherDepth +=1;
                            if (node == thisNode)
                              // The other node is a descendant of the reference
                              // node's element
                              return DOCUMENT_POSITION_FOLLOWING |
                                     DOCUMENT_POSITION_IS_CONTAINED;
                            otherAncestor = node;
                        }

                      }
                          break; // PORT: Java falls out of the switch
                    }

                    // thisAncestor and otherAncestor must be the same at this point,
                    // otherwise, the original nodes are disconnected
                    if (thisAncestor != otherAncestor) {
                      int thisAncestorNum, otherAncestorNum;
                      thisAncestorNum = ((NodeImpl)thisAncestor).NodeNumber;
                      otherAncestorNum = ((NodeImpl)otherAncestor).NodeNumber;

                      if (thisAncestorNum > otherAncestorNum)
                        return DOCUMENT_POSITION_DISCONNECTED |
                               DOCUMENT_POSITION_FOLLOWING |
                               DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC;
                      else
                        return DOCUMENT_POSITION_DISCONNECTED |
                               DOCUMENT_POSITION_PRECEDING |
                               DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC;
                    }


                    // Go up the parent chain of the deeper node, until we find a node
                    // with the same depth as the shallower node

                    if (thisDepth > otherDepth) {
                      for (int i=0; i<thisDepth - otherDepth; i++)
                        thisNode = thisNode.ParentNode;
                      // Check if the node we have reached is in fact "otherNode". This can
                      // happen in the case of attributes.  In this case, otherNode
                      // "precedes" this.
                      if (thisNode == otherNode)
            {
                        return DOCUMENT_POSITION_PRECEDING;
                      }
                    }

                    else {
                      for (int i=0; i<otherDepth - thisDepth; i++)
                        otherNode = otherNode.ParentNode;
                      // Check if the node we have reached is in fact "thisNode".  This can
                      // happen in the case of attributes.  In this case, otherNode
                      // "follows" this.
                      if (otherNode == thisNode)
                        return DOCUMENT_POSITION_FOLLOWING;
                    }

                    // We now have nodes at the same depth in the tree.  Find a common
                    // ancestor.
                    Node thisNodeP, otherNodeP;
                    for (thisNodeP=thisNode.ParentNode,
                              otherNodeP=otherNode.ParentNode;
                         thisNodeP!=otherNodeP;) {
                         thisNode = thisNodeP;
                         otherNode = otherNodeP;
                         thisNodeP = thisNodeP.ParentNode;
                         otherNodeP = otherNodeP.ParentNode;
                    }

                    // At this point, thisNode and otherNode are direct children of
                    // the common ancestor.
                    // See whether thisNode or otherNode is the leftmost

                    for (Node current=thisNodeP.FirstChild;
                              current!=null;
                              current=current.NextSibling) {
                           if (current==otherNode) {
                             return DOCUMENT_POSITION_PRECEDING;
                           }
                           else if (current==thisNode) {
                             return DOCUMENT_POSITION_FOLLOWING;
                           }
                    }
                    // REVISIT:  shouldn't get here.   Should probably throw an
                    // exception
                    return 0;
        }

        /// <summary>
        /// This attribute returns the text content of this node and its descendants.
        /// When it is defined to be null, setting it has no effect. When set, any possible
        /// children this node may have are removed and replaced by a single <c>Text</c>
        /// node containing the string this attribute is set to. On getting, no serialization
        /// is performed, the returned string does not contain any markup. No whitespace
        /// normalization is performed, the returned string does not contain the element
        /// content whitespaces. Similarly, on setting, no parsing is performed either.
        /// The input string is taken as pure textual content.
        /// The string returned is made of the text content of this node
        /// depending on its type, as defined below:
        ///
        /// <table border='1'>
        /// <tr>
        ///   <th>Node type</th>
        ///   <th>Content</th>
        /// </tr>
        /// <tr>
        ///   <td style="vertical-align: top;" rowspan='1' colspan='1'><see cref="Node.ELEMENT_NODE"/>, <see cref="Node.ENTITY_NODE"/>,
        ///   <see cref="Node.ENTITY_REFERENCE_NODE"/>, <see cref="Node.DOCUMENT_FRAGMENT_NODE"/></td>
        ///   <td style="vertical-align: top;" rowspan='1' colspan='1'>concatenation of the <c>textContent</c>
        ///   attribute value of every child node, excluding <see cref="Node.COMMENT_NODE"/> and <see cref="Node.PROCESSING_INSTRUCTION_NODE"/> nodes</td>
        /// </tr>
        /// <tr>
        ///   <td style="vertical-align: top;" rowspan='1' colspan='1'><see cref="Node.ELEMENT_NODE"/>, <see cref="Node.TEXT_NODE"/>,
        ///   <see cref="Node.CDATA_SECTION_NODE"/>, <see cref="Node.COMMENT_NODE"/>, <see cref="Node.PROCESSING_INSTRUCTION_NODE"/></td>
        ///   <td style="vertical-align: top;" rowspan='1' colspan='1'><c>nodeValue</c></td>
        /// </tr>
        /// <tr>
        ///   <td style="vertical-align: top;" rowspan='1' colspan='1'><see cref="Node.DOCUMENT_NODE"/>,
        ///   <see cref="Node.DOCUMENT_TYPE_NODE"/>, <see cref="Node.NOTATION_NODE"/></td>
        ///   <td style="vertical-align: top;" rowspan='1' colspan='1'>null</td>
        /// </tr>
        /// </table>
        /// </summary>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised when the node is readonly</exception>
        /// <exception cref="DOMException">
        /// DOMSTRING_SIZE_ERR: Raised when it would return more characters than fit
        ///                      in a <c>DOMString</c> variable on the implementation platform
        /// </exception>
        public virtual string TextContent
        {
            get
            {
                return NodeValue;  // overridden in some subclasses
            }
            // <summary>
            // This attribute returns the text content of this node and its
            // descendants. When it is defined to be null, setting it has no effect.
            // When set, any possible children this node may have are removed and
            // replaced by a single <c>Text</c> node containing the string
            // this attribute is set to. On getting, no serialization is performed,
            // the returned string does not contain any markup. No whitespace
            // normalization is performed, the returned string does not contain the
            // element content whitespaces . Similarly, on setting, no parsing is
            // performed either, the input string is taken as pure textual content.
            // The string returned is made of the text content of this node
            // depending on its type, as defined below:
            //
            // <table border='1'>
            // <tr>
            //   <th>Node type</th>
            //   <th>Content</th>
            // </tr>
            // <tr>
            //   <td style="vertical-align: top;" rowspan='1' colspan='1'><see cref="Node.ELEMENT_NODE"/>, <see cref="Node.ENTITY_NODE"/>,
            //   <see cref="Node.ENTITY_REFERENCE_NODE"/>, <see cref="Node.DOCUMENT_FRAGMENT_NODE"/></td>
            //   <td style="vertical-align: top;" rowspan='1' colspan='1'>concatenation of the <c>textContent</c>
            //   attribute value of every child node, excluding <see cref="Node.COMMENT_NODE"/> and <see cref="Node.PROCESSING_INSTRUCTION_NODE"/> nodes</td>
            // </tr>
            // <tr>
            //   <td style="vertical-align: top;" rowspan='1' colspan='1'><see cref="Node.ELEMENT_NODE"/>, <see cref="Node.TEXT_NODE"/>,
            //   <see cref="Node.CDATA_SECTION_NODE"/>, <see cref="Node.COMMENT_NODE"/>, <see cref="Node.PROCESSING_INSTRUCTION_NODE"/></td>
            //   <td style="vertical-align: top;" rowspan='1' colspan='1'><c>nodeValue</c></td>
            // </tr>
            // <tr>
            //   <td style="vertical-align: top;" rowspan='1' colspan='1'><see cref="Node.DOCUMENT_NODE"/>,
            //   <see cref="Node.DOCUMENT_TYPE_NODE"/>, <see cref="Node.NOTATION_NODE"/></td>
            //   <td style="vertical-align: top;" rowspan='1' colspan='1'>null</td>
            // </tr>
            // </table>
            // </summary>
            // <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised when the node is readonly</exception>
            // <exception cref="DOMException">
            // DOMSTRING_SIZE_ERR: Raised when it would return more characters than fit
            //                      in a <c>DOMString</c> variable on the implementation platform
            // </exception>
            set
            {
                NodeValue = value;
            }
        }

        // internal method taking a StringBuffer in parameter
        internal virtual void GetTextContent(StringBuilder buf)
        {
            string content = NodeValue;
            if (content != null) {
                buf.Append(content);
            }
        }

        /// <summary>
        /// Returns whether this node is the same node as the given one.
        /// <br>This method provides a way to determine whether two
        /// <c>Node</c> references returned by the implementation reference
        /// the same object. When two <c>Node</c> references are references
        /// to the same object, even if through a proxy, the references may be
        /// used completely interchangeably, such that all attributes have the
        /// same values and calling the same DOM method on either reference
        /// always has exactly the same effect.
        /// </summary>
        /// <param name="other">the node to test against</param>
        /// <returns>true if the nodes are the same, otherwise false</returns>
        public virtual bool IsSameNode(Node other)
        {
            // we do not use any wrapper so the answer is obvious
            return this == other;
        }

        /// <summary>
        /// DOM Level 3: Experimental
        ///
        /// This method checks if the specified <c>namespaceURI</c> is the
        /// default namespace or not.
        ///
        /// </summary>
        /// <param name="namespaceURI">the namespace URI to look for</param>
        /// <returns>true if the specified <c>namespaceURI</c> is the default namespace, otherwise false</returns>
        public virtual bool IsDefaultNamespace(string namespaceURI)
        {
            // REVISIT: remove casts when DOM L3 becomes REC.
            short type = this.NodeType;
            switch (type) {
            case NodeConstants.ELEMENT_NODE: {
                string @namespace = this.NamespaceURI;
                string prefix = this.Prefix;

                // REVISIT: is it possible that prefix is empty string?
                if (prefix == null || prefix.Length == 0) {
                    if (namespaceURI == null) {
                        return (@namespace == namespaceURI);
                    }
                    return namespaceURI.Equals(@namespace, StringComparison.Ordinal);
                }
                if (this.HasAttributes()) {
                    ElementImpl elem = (ElementImpl)this;
                    NodeImpl attr = (NodeImpl)elem.GetAttributeNodeNS("http://www.w3.org/2000/xmlns/", "xmlns");
                    if (attr != null) {
                        string value = attr.NodeValue;
                        if (namespaceURI == null) {
                            return (@namespace == value);
                        }
                        return namespaceURI.Equals(value, StringComparison.Ordinal);
                    }
                }

                NodeImpl ancestor = (NodeImpl)GetElementAncestor(this);
                if (ancestor != null) {
                    return ancestor.IsDefaultNamespace(namespaceURI);
                }
                return false;
            }
            case NodeConstants.DOCUMENT_NODE:{
                    Element docElement = ((Document)this).DocumentElement;
                    if (docElement != null) {
                        return docElement.IsDefaultNamespace(namespaceURI);
                    }
                    return false;
                }

            case NodeConstants.ENTITY_NODE :
            case NodeConstants.NOTATION_NODE:
            case NodeConstants.DOCUMENT_FRAGMENT_NODE:
            case NodeConstants.DOCUMENT_TYPE_NODE:
                // type is unknown
                return false;
            case NodeConstants.ATTRIBUTE_NODE:{
                    if (this.ownerNode.NodeType == NodeConstants.ELEMENT_NODE) {
                        return ownerNode.IsDefaultNamespace(namespaceURI);

                    }
                    return false;
                }
            default:{
                    NodeImpl ancestor = (NodeImpl)GetElementAncestor(this);
                    if (ancestor != null) {
                        return ancestor.IsDefaultNamespace(namespaceURI);
                    }
                    return false;
                }

            }
        }

        /// <summary>
        /// DOM Level 3 - Experimental:
        /// Look up the prefix associated to the given namespace URI, starting from this node.
        /// </summary>
        /// <param name="namespaceURI">a namespace URI or null</param>
        /// <returns>the prefix for the namespace's prefix or null</returns>
        public virtual string LookupPrefix(string namespaceURI)
        {
            // REVISIT: When Namespaces 1.1 comes out this may not be true
            // Prefix can't be bound to null namespace
            if (namespaceURI == null) {
                return null;
            }

            short type = this.NodeType;

            switch (type) {
            case NodeConstants.ELEMENT_NODE: {
                    _ = this.NamespaceURI; // to flip out children
                    return LookupNamespacePrefix(namespaceURI, (ElementImpl)this);
                }
            case NodeConstants.DOCUMENT_NODE:{
                    Element docElement = ((Document)this).DocumentElement;
                    if (docElement != null) {
                        return docElement.LookupPrefix(namespaceURI);
                    }
                    return null;
                }

            case NodeConstants.ENTITY_NODE :
            case NodeConstants.NOTATION_NODE:
            case NodeConstants.DOCUMENT_FRAGMENT_NODE:
            case NodeConstants.DOCUMENT_TYPE_NODE:
                // type is unknown
                return null;
            case NodeConstants.ATTRIBUTE_NODE:{
                    if (this.ownerNode.NodeType == NodeConstants.ELEMENT_NODE) {
                        return ownerNode.LookupPrefix(namespaceURI);

                    }
                    return null;
                }
            default:{
                    NodeImpl ancestor = (NodeImpl)GetElementAncestor(this);
                    if (ancestor != null) {
                        return ancestor.LookupPrefix(namespaceURI);
                    }
                    return null;
                }

            }
        }

        /// <summary>
        /// DOM Level 3 - Experimental:
        /// Look up the namespace URI associated to the given prefix, starting from this node.
        /// Use lookupNamespaceURI(null) to look up the default namespace.
        /// </summary>
        /// <param name="specifiedPrefix">the specified prefix or null</param>
        /// <returns>the URI for the namespace</returns>
        public virtual string LookupNamespaceURI(string specifiedPrefix)
        {
            short type = this.NodeType;
            switch (type) {
            case NodeConstants.ELEMENT_NODE : {

                    string @namespace = this.NamespaceURI;
                    string prefix = this.Prefix;
                    if (@namespace !=null) {
                        // REVISIT: is it possible that prefix is empty string?
                        if (specifiedPrefix== null && prefix==specifiedPrefix) {
                            // looking for default namespace
                            return @namespace;
                        } else if (prefix != null && prefix.Equals(specifiedPrefix, StringComparison.Ordinal)) {
                            // non default namespace
                            return @namespace;
                        }
                    }
                    if (this.HasAttributes()) {
                        NamedNodeMap map = this.Attributes;
                        int length = map.Length;
                        for (int i=0;i<length;i++) {
                            Node attr = map.Item(i);
                            @namespace = attr.NamespaceURI;
                            if (@namespace !=null && @namespace.Equals("http://www.w3.org/2000/xmlns/", StringComparison.Ordinal)) {
                                string attrPrefix = attr.Prefix;
                                string value = attr.NodeValue;
                                // at this point we are dealing with DOM Level 2 nodes only
                                if (specifiedPrefix == null &&
                                    attr.NodeName.Equals("xmlns", StringComparison.Ordinal)) {
                                    // default namespace
                                    return value.Length > 0 ? value : null;
                                } else if (attrPrefix !=null &&
                                           attrPrefix.Equals("xmlns", StringComparison.Ordinal) &&
                                           attr.LocalName.Equals(specifiedPrefix, StringComparison.Ordinal)) {
                                    // non default namespace
                                    return value.Length > 0 ? value : null;
                                }
                            }
                        }
                    }
                    NodeImpl ancestor = (NodeImpl)GetElementAncestor(this);
                    if (ancestor != null) {
                        return ancestor.LookupNamespaceURI(specifiedPrefix);
                    }

                    return null;


                }
            case NodeConstants.DOCUMENT_NODE : {
                    Element docElement = ((Document)this).DocumentElement;
                    if (docElement != null) {
                        return docElement.LookupNamespaceURI(specifiedPrefix);
                    }
                    return null;
                }
            case NodeConstants.ENTITY_NODE :
            case NodeConstants.NOTATION_NODE:
            case NodeConstants.DOCUMENT_FRAGMENT_NODE:
            case NodeConstants.DOCUMENT_TYPE_NODE:
                // type is unknown
                return null;
            case NodeConstants.ATTRIBUTE_NODE:{
                    if (this.ownerNode.NodeType == NodeConstants.ELEMENT_NODE) {
                        return ownerNode.LookupNamespaceURI(specifiedPrefix);

                    }
                    return null;
                }
            default:{
                    NodeImpl ancestor = (NodeImpl)GetElementAncestor(this);
                    if (ancestor != null) {
                        return ancestor.LookupNamespaceURI(specifiedPrefix);
                    }
                    return null;
                }

            }
        }

        internal virtual Node GetElementAncestor(Node currentNode)
        {
            Node parent = currentNode.ParentNode;
            while (parent != null) {
                short type = parent.NodeType;
                if (type == NodeConstants.ELEMENT_NODE) {
                    return parent;
                }
                parent = parent.ParentNode;
            }
            return null;
        }

        internal virtual string LookupNamespacePrefix(string namespaceURI, ElementImpl el)
        {
            string @namespace = this.NamespaceURI;
            // REVISIT: if no prefix is available is it null or empty string, or
            //          could be both?
            string prefix = this.Prefix;

            if (@namespace!=null && @namespace.Equals(namespaceURI, StringComparison.Ordinal)) {
                if (prefix != null) {
                    string foundNamespace =  el.LookupNamespaceURI(prefix);
                    if (foundNamespace !=null && foundNamespace.Equals(namespaceURI, StringComparison.Ordinal)) {
                        return prefix;
                    }

                }
            }
            if (this.HasAttributes()) {
                NamedNodeMap map = this.Attributes;
                int length = map.Length;
                for (int i=0;i<length;i++) {
                    Node attr = map.Item(i);
                    @namespace = attr.NamespaceURI;
                    if (@namespace !=null && @namespace.Equals("http://www.w3.org/2000/xmlns/", StringComparison.Ordinal)) {
                        string attrPrefix = attr.Prefix;
                        string value = attr.NodeValue;
                        // DOM Level 2 nodes
                        if (((attr.NodeName.Equals("xmlns", StringComparison.Ordinal)) ||
                             (attrPrefix !=null && attrPrefix.Equals("xmlns", StringComparison.Ordinal)) &&
                             value.Equals(namespaceURI, StringComparison.Ordinal))) {

                            string localname= attr.LocalName;
                            string foundNamespace = el.LookupNamespaceURI(localname);
                            if (foundNamespace !=null && foundNamespace.Equals(namespaceURI, StringComparison.Ordinal)) {
                                return localname;
                            }
                        }


                    }
                }
            }
            NodeImpl ancestor = (NodeImpl)GetElementAncestor(this);

            if (ancestor != null) {
                return ancestor.LookupNamespacePrefix(namespaceURI, el);
            }
            return null;
        }

        /// <summary>
        /// Tests whether two nodes are equal.
        /// This method tests for equality of nodes, not sameness (i.e.,
        /// whether the two nodes are references to the same object) which can be
        /// tested with <c>Node.isSameNode</c>. All nodes that are the same
        /// will also be equal, though the reverse may not be true.
        /// Two nodes are equal if and only if the following conditions are
        /// satisfied: The two nodes are of the same type.The following string
        /// attributes are equal: <c>nodeName</c>, <c>localName</c>,
        /// <c>namespaceURI</c>, <c>prefix</c>, <c>nodeValue</c>
        /// , <c>baseURI</c>. This is: they are both <c>null</c>, or
        /// they have the same length and are character for character identical.
        /// The <c>attributes</c> <c>NamedNodeMaps</c> are equal.
        /// This is: they are both <c>null</c>, or they have the same
        /// length and for each node that exists in one map there is a node that
        /// exists in the other map and is equal, although not necessarily at the
        /// same index.The <c>childNodes</c> <c>NodeLists</c> are
        /// equal. This is: they are both <c>null</c>, or they have the
        /// same length and contain equal nodes at the same index. This is true
        /// for <c>Attr</c> nodes as for any other type of node. Note that
        /// normalization can affect equality; to avoid this, nodes should be
        /// normalized before being compared.
        /// For two <c>DocumentType</c> nodes to be equal, the following
        /// conditions must also be satisfied: The following string attributes
        /// are equal: <c>publicId</c>, <c>systemId</c>,
        /// <c>internalSubset</c>. The <c>entities</c>
        /// <c>NamedNodeMaps</c> are equal.The <c>notations</c>
        /// <c>NamedNodeMaps</c> are equal.
        /// On the other hand, the following do not affect equality: the
        /// <c>ownerDocument</c> attribute, the <c>specified</c>
        /// attribute for <c>Attr</c> nodes, the
        /// <c>isWhitespaceInElementContent</c> attribute for
        /// <c>Text</c> nodes, as well as any user data or event listeners
        /// registered on the nodes.
        /// </summary>
        /// <param name="arg">the node to compare equality with</param>
        /// <returns>true if the nodes, and possibly subtrees, are equal, otherwise false</returns>
        public virtual bool IsEqualNode(Node arg)
        {
            if (arg == this) {
                return true;
            }
            if (arg.NodeType != NodeType) {
                return false;
            }
            // in theory nodeName can't be null but better be careful
            // who knows what other implementations may be doing?...
            if (NodeName == null) {
                if (arg.NodeName != null) {
                    return false;
                }
            }
            else if (!NodeName.Equals(arg.NodeName, StringComparison.Ordinal)) {
                return false;
            }

            if (LocalName == null) {
                if (arg.LocalName != null) {
                    return false;
                }
            }
            else if (!LocalName.Equals(arg.LocalName, StringComparison.Ordinal)) {
                return false;
            }

            if (NamespaceURI == null) {
                if (arg.NamespaceURI != null) {
                    return false;
                }
            }
            else if (!NamespaceURI.Equals(arg.NamespaceURI, StringComparison.Ordinal)) {
                return false;
            }

            if (Prefix == null) {
                if (arg.Prefix != null) {
                    return false;
                }
            }
            else if (!Prefix.Equals(arg.Prefix, StringComparison.Ordinal)) {
                return false;
            }

            if (NodeValue == null) {
                if (arg.NodeValue != null) {
                    return false;
                }
            }
            else if (!NodeValue.Equals(arg.NodeValue, StringComparison.Ordinal)) {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Tests whether two nodes are equal.
        ///
        /// This method implementation is added, to support use cases like use
        /// of XPath 3.1 function <c>fn:deep-equal</c>.
        ///
        /// This method tests for equality of nodes, not sameness (i.e.,
        /// whether the two nodes are references to the same object) which can be
        /// tested with <c>Node.isSameNode</c>. All nodes that are the same
        /// will also be equal, though the reverse may not be true.
        /// Two nodes are equal if and only if the following conditions are
        /// satisfied: The two nodes are of the same type. The following string
        /// attributes are equal: <c>localName</c>, <c>namespaceURI</c>,
        /// <c>nodeValue</c>, <c>baseURI</c>. This is: they are both
        /// <c>null</c>, or they have the same length and are character
        /// for character identical.
        /// The <c>attributes</c> <c>NamedNodeMaps</c> are equal.
        /// This is: they are both <c>null</c>, or they have the same
        /// length and for each node that exists in one map there is a node that
        /// exists in the other map and is equal, although not necessarily at the
        /// same index. The <c>childNodes</c> <c>NodeLists</c> are
        /// equal. This is: they are both <c>null</c>, or they have the
        /// same length and contain equal nodes at the same index. This is true
        /// for <c>Attr</c> nodes as for any other type of node. Note that
        /// normalization can affect equality; to avoid this, nodes should be
        /// normalized before being compared.
        /// For two <c>DocumentType</c> nodes to be equal, the following
        /// conditions must also be satisfied: The following string attributes
        /// are equal: <c>publicId</c>, <c>systemId</c>,
        /// <c>internalSubset</c>. The <c>entities</c>
        /// <c>NamedNodeMaps</c> are equal. The <c>notations</c>
        /// <c>NamedNodeMaps</c> are equal.
        /// On the other hand, the following do not affect equality: the
        /// <c>ownerDocument</c> attribute, the <c>specified</c>
        /// attribute for <c>Attr</c> nodes, the
        /// <c>isWhitespaceInElementContent</c> attribute for
        /// <c>Text</c> nodes, as well as any user data or event listeners
        /// registered on the nodes.
        /// </summary>
        /// <param name="arg">The node to compare equality with</param>
        /// <param name="collationUri">a collation uri</param>
        /// <returns>true if the nodes, and possibly subtrees, are equal, otherwise false</returns>
        public virtual bool IsEqualNodeWithQName(Node arg, string collationUri)
        {
            if (arg == this) {
                return true;
            }
            if (arg.NodeType != NodeType) {
                return false;
            }

            if (LocalName == null) {
                if (arg.LocalName != null) {
                    return false;
                }
            }
            else if (!LocalName.Equals(arg.LocalName, StringComparison.Ordinal)) {
                return false;
            }

            if (NamespaceURI == null) {
                if (arg.NamespaceURI != null) {
                    return false;
                }
            }
            else if (!NamespaceURI.Equals(arg.NamespaceURI, StringComparison.Ordinal)) {
                return false;
            }

            if (NodeValue == null) {
                if (arg.NodeValue != null) {
                    return false;
                }
            }
            else if (arg.NodeValue != null) {
               string nodeValue1 = NodeValue;
               string nodeValue2 = arg.NodeValue;
               if (collationUri != null) {
                   string defaultCollation = XPathCollationSupport.UNICODE_CODEPOINT_COLLATION_URI;
                   XPathCollationSupport xPathCollationSupport = new XPathCollationSupport(defaultCollation);

                   int comparisonResult;
                   try {
                       comparisonResult = xPathCollationSupport.CompareStringsUsingCollation(
                                                                        nodeValue1, nodeValue2, collationUri);
                       if (comparisonResult != 0) {
                          return false;
                       }
                   }
                   catch (TransformerException) {
                      // may be, we should handle this exception differently. REVISIT
                      return false;
                   }
               }
               else if (!nodeValue1.Equals(nodeValue2, StringComparison.Ordinal)) {
                   return false;
               }
            }

            return true;
        }

        /// <summary>Get Feature.</summary>
        /// <param name="feature">the package name of the feature to test</param>
        /// <param name="version">the version number of the package name to test</param>
        /// <returns>this node if the feature is supported, otherwise null</returns>
        public virtual object GetFeature(string feature, string version)
        {
            // we don't have any alternate node, either this node does the job
            // or we don't have anything that does
            return IsSupported(feature, version) ? this : null;
        }

        /// <summary>
        /// Associate an object to a key on this node. The object can later be
        /// retrieved from this node by calling <c>getUserData</c> with the
        /// same key.
        /// </summary>
        /// <param name="key">the key to associate the object to</param>
        /// <param name="data">the object to associate to the given key, or null to remove any existing association to that key</param>
        /// <param name="handler">the handler to associate to that key, or null</param>
        /// <returns>the <c>DOMObject</c> previously associated to the given key on this node, or null</returns>
        public virtual object SetUserData(string key, object data, UserDataHandler handler)
        {
            return OwnerDocumentImpl().SetUserData(this, key, data, handler);
        }

        /// <summary>
        /// Retrieves the object associated to a key on this node. The object must first have
        /// been set to this node by calling <c>setUserData</c> with the same key.
        /// </summary>
        /// <param name="key">the key the object is associated to</param>
        /// <returns>the <c>DOMObject</c> associated to the given key on this node, or null</returns>
        public virtual object GetUserData(string key)
        {
            return OwnerDocumentImpl().GetUserData(this, key);
        }

        protected internal virtual Hashtable GetUserDataRecord()
        {
            return OwnerDocumentImpl().GetUserDataRecord(this);
        }

        //
        // Public methods
        //
        /// <summary>
        /// NON-DOM: PR-DOM-Level-1-19980818 mentions readonly nodes in conjunction
        /// with Entities, but provides no API to support this.
        ///
        /// Most DOM users should not touch this method. Its anticipated use
        /// is during construction of EntityReferences, where it will be used to
        /// lock the contents replicated from Entity so they can't be casually
        /// altered. It <em>could</em> be published as a DOM extension, if desired.
        ///
        ///
        /// Note: since we never have any children deep is meaningless here,
        /// ParentNode overrides this behavior.
        ///
        /// </summary>
        /// <seealso cref="ParentNode"/>
        /// <param name="readOnly">True or false as desired.</param>
        /// <param name="deep">
        /// If true, children are also toggled. Note that this will
        /// not change the state of an EntityReference or its children,
        ///  which are always read-only.
        /// </param>
        public virtual void SetReadOnly(bool readOnly, bool deep)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            IsReadOnly = readOnly;
        }

        // setReadOnly(boolean,boolean)
        /// <summary>
        /// NON-DOM: Returns true if this node is read-only. This is a
        /// shallow check.
        /// </summary>
        /// <returns>true if this node is read-only</returns>
        public virtual bool ReadOnly
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return IsReadOnly;
            }
        }

        /// <summary>
        /// NON-DOM:
        /// Returns the user data associated to this node.
        /// </summary>
        public virtual object UserData
        {
            get
            {
                return OwnerDocumentImpl().GetUserData(this);
            }
            // <summary>
            // NON-DOM: As an alternative to subclassing the DOM, this implementation
            // has been extended with the ability to attach an object to each node.
            // (If you need multiple objects, you can attach a collection such as a
            // vector or hashtable, then attach your application information to that.)
            // <b>Important Note:</b> You are responsible for removing references
            // to your data on nodes that are no longer used. Failure to do so will
            // prevent the nodes, your data is attached to, to be garbage collected
            // until the whole document is.
            // </summary>
            // <param name="data">the object to store or null to remove any existing reference</param>
            set
            {
                OwnerDocumentImpl().SetUserData(this, value);
            }
        }

        //
        // Protected methods
        //
        /// <summary>Denotes that this node has changed.</summary>
        protected internal virtual void Changed()
        {
            // we do not actually store this information on every node, we only
            // have a global indicator on the Document. Doing otherwise cost us too
            // much for little gain.
            OwnerDocumentImpl().Changed();
        }

        /// <summary>Returns the number of changes to this node.</summary>
        protected internal virtual int Changes()
        {
            // we do not actually store this information on every node, we only
            // have a global indicator on the Document. Doing otherwise cost us too
            // much for little gain.
            return OwnerDocumentImpl().Changes();
        }

        /// <summary>
        /// Override this method in subclass to hook in efficient
        /// internal data structure.
        /// </summary>
        protected internal virtual void SynchronizeData()
        {
            // By default, just change the flag to avoid calling this method again
            NeedsSyncData(false);
        }

        /// <summary>
        /// For non-child nodes, the node which "points" to this node.
        /// For example, the owning element for an attribute.
        /// </summary>
        /// <returns>the node which "points" to this node</returns>
        protected internal virtual Node Container
        {
            get
            {
                return null;
            }
        }

        /*
        * Flags setters and getters
        */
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

        internal bool NeedsSyncData()
        {
            return (flags & SYNCDATA) != 0;
        }

        internal void NeedsSyncData(bool value)
        {
            flags = (short) (value ? flags | SYNCDATA : flags & ~SYNCDATA);
        }

        internal bool NeedsSyncChildren()
        {
            return (flags & SYNCCHILDREN) != 0;
        }

        public void NeedsSyncChildren(bool value)
        {
            flags = (short) (value ? flags | SYNCCHILDREN : flags & ~SYNCCHILDREN);
        }

        internal bool IsOwned
        {
            get
            {
                return (flags & OWNED) != 0;
            }
            set
            {
                flags = (short) (value ? flags | OWNED : flags & ~OWNED);
            }
        }

        internal bool IsFirstChild
        {
            get
            {
                return (flags & FIRSTCHILD) != 0;
            }
            set
            {
                flags = (short) (value ? flags | FIRSTCHILD : flags & ~FIRSTCHILD);
            }
        }

        internal bool IsSpecified
        {
            get
            {
                return (flags & SPECIFIED) != 0;
            }
            set
            {
                flags = (short) (value ? flags | SPECIFIED : flags & ~SPECIFIED);
            }
        }

        // inconsistent name to avoid clash with public method on TextImpl
        internal bool InternalIsIgnorableWhitespace()
        {
            return (flags & IGNORABLEWS) != 0;
        }

        internal void IsIgnorableWhitespace(bool value)
        {
            flags = (short) (value ? flags | IGNORABLEWS : flags & ~IGNORABLEWS);
        }

        internal bool HasStringValue()
        {
            return (flags & HASSTRING) != 0;
        }

        internal void HasStringValue(bool value)
        {
            flags = (short) (value ? flags | HASSTRING : flags & ~HASSTRING);
        }

        internal bool IsNormalized
        {
            get
            {
                return (flags & NORMALIZED) != 0;
            }
            set
            {
                // See if flag should propagate to parent.
                if (!value && IsNormalized && ownerNode != null) {
                    ownerNode.IsNormalized = false;
                }
                flags = (short) (value ?  flags | NORMALIZED : flags & ~NORMALIZED);
            }
        }

        internal bool IsIdAttribute
        {
            get
            {
                return (flags & ID) != 0;
            }
            set
            {
                flags = (short) (value ? flags | ID : flags & ~ID);
            }
        }

        //
        // Object methods
        //
        /// <summary>NON-DOM method for debugging convenience.</summary>
        /// <returns>a string representation of the <c>Node</c> instance containing the name and value of the node</returns>
        public override string ToString()
        {
            return "["+NodeName+": "+LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(NodeValue)+"]";
        }

        // writeObject(ObjectOutputStream)
    }
}
