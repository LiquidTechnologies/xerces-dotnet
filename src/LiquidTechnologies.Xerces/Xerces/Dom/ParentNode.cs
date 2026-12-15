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
// (org/apache/xerces/dom/ParentNode.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// ParentNode inherits from ChildNode and adds the capability of having child
    /// nodes. Not every node in the DOM can have children, so only nodes that can
    /// should inherit from this class and pay the price for it.
    ///
    /// ParentNode, just like NodeImpl, also implements NodeList, so it can
    /// return itself in response to the getChildNodes() query. This eliminiates
    /// the need for a separate ChildNodeList object. Note that this is an
    /// IMPLEMENTATION DETAIL; applications should _never_ assume that
    /// this identity exists. On the other hand, subclasses may need to override
    /// this, in case of conflicting names. This is the case for the classes
    /// HTMLSelectElementImpl and HTMLFormElementImpl of the HTML DOM.
    ///
    ///
    /// While we have a direct reference to the first child, the last child is
    /// stored as the previous sibling of the first child. First child nodes are
    /// marked as being so, and getNextSibling hides this fact.
    ///
    /// Note: Not all parent nodes actually need to also be a child. At some
    /// point we used to have ParentNode inheriting from NodeImpl and another class
    /// called ChildAndParentNode that inherited from ChildNode. But due to the lack
    /// of multiple inheritance a lot of code had to be duplicated which led to a
    /// maintenance nightmare. At the same time only a few nodes (Document,
    /// DocumentFragment, Entity, and Attribute) cannot be a child so the gain in
    /// memory wasn't really worth it. The only type for which this would be the
    /// case is Attribute, but we deal with there in another special way, so this is
    /// not applicable.
    ///
    ///
    /// This class doesn't directly support mutation events, however, it notifies
    /// the document when mutations are performed so that the document class do so.
    ///
    ///
    /// <b>WARNING</b>: Some of the code here is partially duplicated in
    /// AttrImpl, be careful to keep these two classes in sync!
    ///
    /// </summary>
    public abstract class ParentNode : ChildNode
    {
        /// <summary>Owner document.</summary>
        protected internal CoreDocumentImpl ownerDocument;

        /// <summary>First child.</summary>
        protected internal ChildNode firstChild = null;

        // transients
        /// <summary>NodeList cache</summary>
        protected internal NodeListCache fNodeListCache = null;

        //
        // Constructors
        //
        /// <summary>
        /// No public constructor; only subclasses of ParentNode should be
        /// instantiated, and those normally via a Document's factory methods
        /// </summary>
        protected internal ParentNode(CoreDocumentImpl ownerDocument) : base(ownerDocument)
        {

            this.ownerDocument = ownerDocument;
        }

        /// <summary>Constructor for serialization.</summary>
        public ParentNode()
        {
        }

        //
        // NodeList methods
        //
        /// <summary>
        /// Returns a duplicate of a given node. You can consider this a
        /// generic "copy constructor" for nodes. The newly returned object should
        /// be completely independent of the source object's subtree, so changes
        /// in one after the clone has been made will not affect the other.
        ///
        /// Example: Cloning a Text node will copy both the node and the text it
        /// contains.
        ///
        /// Example: Cloning something that has children -- Element or Attr, for
        /// example -- will _not_ clone those children unless a "deep clone"
        /// has been requested. A shallow clone of an Attr node will yield an
        /// empty Attr of the same name.
        ///
        /// NOTE: Clones will always be read/write, even if the node being cloned
        /// is read-only, to permit applications using only the DOM API to obtain
        /// editable copies of locked portions of the tree.
        /// </summary>
        public override Node CloneNode(bool deep)
        {

            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }
            ParentNode newnode = (ParentNode) base.CloneNode(deep);

            // set owner document
            newnode.ownerDocument = ownerDocument;

            // Need to break the association w/ original kids
            newnode.firstChild      = null;

            // invalidate cache for children NodeList
            newnode.fNodeListCache = null;

            // Then, if deep, clone the kids too.
            if (deep) {
                for (ChildNode child = firstChild;
                     child != null;
                     child = child.nextSibling) {
                    newnode.AppendChild(child.CloneNode(true));
                }
            }

            return newnode;
        }

        // cloneNode(boolean):Node
        /// <summary>
        /// Find the Document that this Node belongs to (the document in
        /// whose context the Node was created). The Node may or may not
        /// currently be part of that Document's actual contents.
        /// </summary>
        public override Document OwnerDocument
        {
            get
            {
                return ownerDocument;
            }
        }

        /// <summary>
        /// same as above but returns internal type and this one is not overridden
        /// by CoreDocumentImpl to return null
        /// </summary>
        internal override CoreDocumentImpl OwnerDocumentImpl()
        {
            return ownerDocument;
        }

        /// <summary>
        /// NON-DOM
        /// set the ownerDocument of this node and its children
        /// </summary>
        protected internal override void SetOwnerDocument(CoreDocumentImpl doc)
        {
            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }
            base.SetOwnerDocument(doc);
            ownerDocument = doc;
            for (ChildNode child = firstChild;
            child != null; child = child.nextSibling) {
                child.SetOwnerDocument(doc);
            }
        }

        /// <summary>
        /// Test whether this node has any children. Convenience shorthand
        /// for (Node.getFirstChild()!=null)
        /// </summary>
        public override bool HasChildNodes()
        {
            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }
            return firstChild != null;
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
        public override NodeList ChildNodes
        {
            get
            {

                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return this;
            }
        }

        // getChildNodes():NodeList
        /// <summary>The first child of this Node, or null if none.</summary>
        public override Node FirstChild
        {
            get
            {

                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return firstChild;
            }
        }

        // getFirstChild():Node
        /// <summary>The last child of this Node, or null if none.</summary>
        public override Node LastChild
        {
            get
            {

                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return LastChildImpl();
            }
        }

        // getLastChild():Node
        internal ChildNode LastChildImpl()
        {
            // last child is stored as the previous sibling of first child
            return firstChild != null ? firstChild.previousSibling : null;
        }

        internal void LastChildImpl(ChildNode node)
        {
            // store lastChild as previous sibling of first child
            if (firstChild != null) {
                firstChild.previousSibling = node;
            }
        }

        /// <summary>
        /// Move one or more node(s) to our list of children. Note that this
        /// implicitly removes them from their previous parent.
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
        public override Node InsertBefore(Node newChild, Node refChild)
        {
            // Tail-call; optimizer should be able to do good things with.
            return InternalInsertBefore(newChild, refChild, false);
        }

        // insertBefore(Node,Node):Node
        /// <summary>
        /// NON-DOM INTERNAL: Within DOM actions,we sometimes need to be able
        /// to control which mutation events are spawned. This version of the
        /// insertBefore operation allows us to do so. It is not intended
        /// for use by application programs.
        /// </summary>
        internal virtual Node InternalInsertBefore(Node newChild, Node refChild, bool replace)
        {

            bool errorChecking = ownerDocument.errorChecking;

            if (newChild.NodeType == NodeConstants.DOCUMENT_FRAGMENT_NODE) {
                // SLOW BUT SAFE: We could insert the whole subtree without
                // juggling so many next/previous pointers. (Wipe out the
                // parent's child-list, patch the parent pointers, set the
                // ends of the list.) But we know some subclasses have special-
                // case behavior they add to insertBefore(), so we don't risk it.
                // This approch also takes fewer bytecodes.

                // NOTE: If one of the children is not a legal child of this
                // node, throw HIERARCHY_REQUEST_ERR before _any_ of the children
                // have been transferred. (Alternative behaviors would be to
                // reparent up to the first failure point or reparent all those
                // which are acceptable to the target node, neither of which is
                // as robust. PR-DOM-0818 isn't entirely clear on which it
                // recommends?????

                // No need to check kids for right-document; if they weren't,
                // they wouldn't be kids of that DocFrag.
                if (errorChecking) {
                    for (Node kid = newChild.FirstChild; // Prescan
                         kid != null; kid = kid.NextSibling) {

                        if (!ownerDocument.IsKidOK(this, kid)) {
                            throw new DOMException(
                                  DOMException.HIERARCHY_REQUEST_ERR,
                                  DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null));
                        }
                    }
                }

                while (newChild.HasChildNodes()) {
                    InsertBefore(newChild.FirstChild, refChild);
                }
                return newChild;
            }

            if (newChild == refChild) {
                // stupid case that must be handled as a no-op triggering events...
                refChild = refChild.NextSibling;
                RemoveChild(newChild);
                InsertBefore(newChild, refChild);
                return newChild;
            }

            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }

            if (errorChecking) {
                if (IsReadOnly) {
                    throw new DOMException(
                                  DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                  DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null));
                }
                if (newChild.OwnerDocument != ownerDocument && newChild != ownerDocument) {
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR,
                                DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null));
                }
                if (!ownerDocument.IsKidOK(this, newChild)) {
                    throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR,
                                DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null));
                }
                // refChild must be a child of this node (or null)
                if (refChild != null && refChild.ParentNode != this) {
                    throw new DOMException(DOMException.NOT_FOUND_ERR,
                                DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null));
                }

                // Prevent cycles in the tree
                // newChild cannot be ancestor of this Node,
                // and actually cannot be this
                bool treeSafe = true;
                for (NodeImpl a = this; treeSafe && a != null; a = a.ParentNodeImpl())
                {
                    treeSafe = newChild != a;
                }
                if(!treeSafe) {
                    throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR,
                                DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null));
                }
            }

            // notify document
            ownerDocument.InsertingNode(this, replace);

            // Convert to internal type, to avoid repeated casting
            ChildNode newInternal = (ChildNode)newChild;

            Node oldparent = newInternal.ParentNodeImpl();
            if (oldparent != null) {
                oldparent.RemoveChild(newInternal);
            }

            // Convert to internal type, to avoid repeated casting
            ChildNode refInternal = (ChildNode)refChild;

            // Attach up
            newInternal.ownerNode = this;
            newInternal.IsOwned = true;

            // Attach before and after
            // Note: firstChild.previousSibling == lastChild!!
            if (firstChild == null) {
                // this our first and only child
                firstChild = newInternal;
                newInternal.IsFirstChild = true;
                newInternal.previousSibling = newInternal;
            }
            else {
                if (refInternal == null) {
                    // this is an append
                    ChildNode lastChild = firstChild.previousSibling;
                    lastChild.nextSibling = newInternal;
                    newInternal.previousSibling = lastChild;
                    firstChild.previousSibling = newInternal;
                }
                else {
                    // this is an insert
                    if (refChild == firstChild) {
                        // at the head of the list
                        firstChild.IsFirstChild = false;
                        newInternal.nextSibling = firstChild;
                        newInternal.previousSibling = firstChild.previousSibling;
                        firstChild.previousSibling = newInternal;
                        firstChild = newInternal;
                        newInternal.IsFirstChild = true;
                    }
                    else {
                        // somewhere in the middle
                        ChildNode prev = refInternal.previousSibling;
                        newInternal.nextSibling = refInternal;
                        prev.nextSibling = newInternal;
                        refInternal.previousSibling = newInternal;
                        newInternal.previousSibling = prev;
                    }
                }
            }

            Changed();

            // update cached length if we have any
            if (fNodeListCache != null) {
                if (fNodeListCache.fLength != -1) {
                    fNodeListCache.fLength++;
                }
                if (fNodeListCache.fChildIndex != -1) {
                    // if we happen to insert just before the cached node, update
                    // the cache to the new node to match the cached index
                    if (fNodeListCache.fChild == refInternal) {
                        fNodeListCache.fChild = newInternal;
                    } else {
                        // otherwise just invalidate the cache
                        fNodeListCache.fChildIndex = -1;
                    }
                }
            }

            // notify document
            ownerDocument.InsertedNode(this, newInternal, replace);

            CheckNormalizationAfterInsert(newInternal);

            return newChild;
        }

        // internalInsertBefore(Node,Node,boolean):Node
        /// <summary>
        /// Remove a child from this Node. The removed child's subtree
        /// remains intact so it may be re-inserted elsewhere.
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
        public override Node RemoveChild(Node oldChild)
        {
            // Tail-call, should be optimizable
            return InternalRemoveChild(oldChild, false);
        }

        // removeChild(Node) :Node
        /// <summary>
        /// NON-DOM INTERNAL: Within DOM actions,we sometimes need to be able
        /// to control which mutation events are spawned. This version of the
        /// removeChild operation allows us to do so. It is not intended
        /// for use by application programs.
        /// </summary>
        internal virtual Node InternalRemoveChild(Node oldChild, bool replace)
        {

            CoreDocumentImpl ownerDocument = OwnerDocumentImpl();
            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    throw new DOMException(
                                DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null));
                }
                if (oldChild != null && oldChild.ParentNode != this) {
                    throw new DOMException(DOMException.NOT_FOUND_ERR,
                                DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null));
                }
            }

            ChildNode oldInternal = (ChildNode) oldChild;

            // notify document
            ownerDocument.RemovingNode(this, oldInternal, replace);

            // Save previous sibling for normalization checking.
            ChildNode oldPreviousSibling = oldInternal.PreviousSiblingImpl();

            // update cached length if we have any
            if (fNodeListCache != null) {
                if (fNodeListCache.fLength != -1) {
                    fNodeListCache.fLength--;
                }
                if (fNodeListCache.fChildIndex != -1) {
                    // if the removed node is the cached node
                    // move the cache to its (soon former) previous sibling
                    if (fNodeListCache.fChild == oldInternal) {
                        fNodeListCache.fChildIndex--;
                        fNodeListCache.fChild = oldPreviousSibling;
                    } else {
                        // otherwise just invalidate the cache
                        fNodeListCache.fChildIndex = -1;
                    }
                }
            }

            // Patch linked list around oldChild
            // Note: lastChild == firstChild.previousSibling
            if (oldInternal == firstChild) {
                // removing first child
                oldInternal.IsFirstChild = false;
                firstChild = oldInternal.nextSibling;
                if (firstChild != null) {
                    firstChild.IsFirstChild = true;
                    firstChild.previousSibling = oldInternal.previousSibling;
                }
            } else {
                ChildNode prev = oldInternal.previousSibling;
                ChildNode next = oldInternal.nextSibling;
                prev.nextSibling = next;
                if (next == null) {
                    // removing last child
                    firstChild.previousSibling = prev;
                } else {
                    // removing some other child in the middle
                    next.previousSibling = prev;
                }
            }

            // Remove oldInternal's references to tree
            oldInternal.ownerNode       = ownerDocument;
            oldInternal.IsOwned = false;
            oldInternal.nextSibling     = null;
            oldInternal.previousSibling = null;

            Changed();

            // notify document
            ownerDocument.RemovedNode(this, replace);

            CheckNormalizationAfterRemove(oldPreviousSibling);

            return oldInternal;
        }

        // internalRemoveChild(Node,boolean):Node
        /// <summary>
        /// Make newChild occupy the location that oldChild used to
        /// have. Note that newChild will first be removed from its previous
        /// parent, if any. Equivalent to inserting newChild before oldChild,
        /// then removing oldChild.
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
        public override Node ReplaceChild(Node newChild, Node oldChild)
        {
            // If Mutation Events are being generated, this operation might
            // throw aggregate events twice when modifying an Attr -- once
            // on insertion and once on removal. DOM Level 2 does not specify
            // this as either desirable or undesirable, but hints that
            // aggregations should be issued only once per user request.

            // notify document
            ownerDocument.ReplacingNode(this);

            InternalInsertBefore(newChild, oldChild, true);
            if (newChild != oldChild) {
                InternalRemoveChild(oldChild, true);
            }

            // notify document
            ownerDocument.ReplacedNode(this);

            return oldChild;
        }

        /*
        * Get Node text content
        * @since DOM Level 3
        */
        public override string TextContent
        {
            get
            {
                Node child = FirstChild;
                if (child != null) {
                    Node next = child.NextSibling;
                    if (next == null) {
                        return HasTextContent(child) ? ((NodeImpl) child).TextContent : "";
                    }
                    StringBuilder buf = new StringBuilder();
                    GetTextContent(buf);
                    return buf.ToString();
                }
                return "";
            }
            set
            {
                // get rid of any existing children
                Node child;
                while ((child = FirstChild) != null) {
                    RemoveChild(child);
                }
                // create a Text node to hold the given content
                if (value != null && value.Length != 0){
                    AppendChild(OwnerDocumentImpl().CreateTextNode(value));
                }
            }
        }

        // internal method taking a StringBuffer in parameter
        internal override void GetTextContent(StringBuilder buf)
        {
            Node child = FirstChild;
            while (child != null) {
                if (HasTextContent(child)) {
                    ((NodeImpl) child).GetTextContent(buf);
                }
                child = child.NextSibling;
            }
        }

        // internal method returning whether to take the given node's text content
        internal bool HasTextContent(Node child)
        {
            return child.NodeType != NodeConstants.COMMENT_NODE &&
                child.NodeType != NodeConstants.PROCESSING_INSTRUCTION_NODE &&
                (child.NodeType != NodeConstants.TEXT_NODE ||
                 ((TextImpl) child).IsIgnorableWhitespace == false);
        }

        //
        // NodeList methods
        //
        /// <summary>
        /// Count the immediate children of this node.  Use to implement
        /// NodeList.getLength().
        /// </summary>
        /// <returns>int</returns>
        private int NodeListGetLength()
        {

            if (fNodeListCache == null) {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                // get rid of trivial cases
                if (firstChild == null) {
                    return 0;
                }
                if (firstChild == LastChildImpl()) {
                    return 1;
                }
                // otherwise request a cache object
                fNodeListCache = ownerDocument.GetNodeListCache(this);
            }
            if (fNodeListCache.fLength == -1) { // is the cached length invalid ?
                int l;
                ChildNode n;
                // start from the cached node if we have one
                if (fNodeListCache.fChildIndex != -1 &&
                    fNodeListCache.fChild != null) {
                    l = fNodeListCache.fChildIndex;
                    n = fNodeListCache.fChild;
                } else {
                    n = firstChild;
                    l = 0;
                }
                while (n != null) {
                    l++;
                    n = n.nextSibling;
                }
                fNodeListCache.fLength = l;
            }

            return fNodeListCache.fLength;
        }

        // nodeListGetLength():int
        /// <summary>NodeList method: Count the immediate children of this node</summary>
        /// <returns>int</returns>
        public override int Length
        {
            get
            {
                return NodeListGetLength();
            }
        }

        /// <summary>
        /// Return the Nth immediate child of this node, or null if the index is
        /// out of bounds.  Use to implement NodeList.item().
        /// </summary>
        /// <param name="index">int</param>
        private Node NodeListItem(int index)
        {

            if (fNodeListCache == null) {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                // get rid of trivial case
                if (firstChild == LastChildImpl()) {
                    return index == 0 ? firstChild : null;
                }
                // otherwise request a cache object
                fNodeListCache = ownerDocument.GetNodeListCache(this);
            }
            int i = fNodeListCache.fChildIndex;
            ChildNode n = fNodeListCache.fChild;
            bool firstAccess = true;
            // short way
            if (i != -1 && n != null) {
                firstAccess = false;
                if (i < index) {
                    while (i < index && n != null) {
                        i++;
                        n = n.nextSibling;
                    }
                }
                else if (i > index) {
                    while (i > index && n != null) {
                        i--;
                        n = n.PreviousSiblingImpl();
                    }
                }
            }
            else {
                // long way
                if (index < 0) {
                    return null;
                }
                n = firstChild;
                for (i = 0; i < index && n != null; i++) {
                    n = n.nextSibling;
                }
            }

            // release cache if reaching last child or first child
            if (!firstAccess && (n == firstChild || n == LastChildImpl())) {
                fNodeListCache.fChildIndex = -1;
                fNodeListCache.fChild = null;
                ownerDocument.FreeNodeListCache(fNodeListCache);
                // we can keep using the cache until it is actually reused
                // fNodeListCache will be nulled by the pool (document) if that
                // happens.
                // fNodeListCache = null;
            }
            else {
                // otherwise update it
                fNodeListCache.fChildIndex = i;
                fNodeListCache.fChild = n;
            }
            return n;
        }

        // nodeListItem(int):Node
        /// <summary>
        /// NodeList method: Return the Nth immediate child of this node, or
        /// null if the index is out of bounds.
        /// </summary>
        /// <returns>org.w3c.dom.Node</returns>
        /// <param name="index">int</param>
        public override Node Item(int index)
        {
            return NodeListItem(index);
        }

        // item(int):Node
        /// <summary>
        /// Create a NodeList to access children that is use by subclass elements
        /// that have methods named getLength() or item(int).  ChildAndParentNode
        /// optimizes getChildNodes() by implementing NodeList itself.  However if
        /// a subclass Element implements methods with the same name as the NodeList
        /// methods, they will override the actually methods in this class.
        ///
        /// To use this method, the subclass should implement getChildNodes() and
        /// have it call this method.  The resulting NodeList instance maybe
        /// shared and cached in a transient field, but the cached value must be
        /// cleared if the node is cloned.
        /// </summary>
        protected internal NodeList ChildNodesUnoptimized
        {
            get
            {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return new UnoptimizedNodeList(this);
            }
        }

        // getChildNodesUnoptimized():NodeList

        /// <summary>PORT: Java anonymous NodeList returned by getChildNodesUnoptimized().</summary>
        private sealed class UnoptimizedNodeList : NodeList
        {
            private readonly ParentNode outer;

            internal UnoptimizedNodeList(ParentNode outer)
            {
                this.outer = outer;
            }

            /// <seealso cref="NodeList.Length"/>
            public int Length
            {
                get { return outer.NodeListGetLength(); }
            }

            /// <seealso cref="NodeList.Item(int)"/>
            public Node Item(int index)
            {
                return outer.NodeListItem(index);
            }
        }
        
        //
        // DOM2: methods, getters, setters
        //
        /// <summary>
        /// Override default behavior to call normalize() on this Node's
        /// children. It is up to implementors or Node to override normalize()
        /// to take action.
        /// </summary>
        public override void Normalize()
        {
            // No need to normalize if already normalized.
            if (IsNormalized) {
                return;
            }
            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }
            ChildNode kid;
            for (kid = firstChild; kid != null; kid = kid.nextSibling) {
                kid.Normalize();
            }
            IsNormalized = true;
        }

        /// <summary>
        /// DOM Level 3 WD- Experimental.
        /// Override inherited behavior from NodeImpl to support deep equal.
        /// </summary>
        public override bool IsEqualNode(Node arg)
        {
            if (!base.IsEqualNode(arg)) {
                return false;
            }
            // there are many ways to do this test, and there isn't any way
            // better than another. Performance may vary greatly depending on
            // the implementations involved. This one should work fine for us.
            Node child1 = FirstChild;
            Node child2 = arg.FirstChild;
            while (child1 != null && child2 != null) {
                if (!child1.IsEqualNode(child2)) {
                    return false;
                }
                child1 = child1.NextSibling;
                child2 = child2.NextSibling;
            }
            if (child1 != child2) {
                return false;
            }
            return true;
        }

        /// <summary>
        /// This method implementation is added, to support use
        /// cases like use of XPath 3.1 function fn:deep-equal.
        /// </summary>
        public override bool IsEqualNodeWithQName(Node arg, string collationUri)
        {
            if (!base.IsEqualNodeWithQName(arg, collationUri)) {
                return false;
            }

            // there are many ways to do this test, and there isn't any way
            // better than another. Performance may vary greatly depending on
            // the implementations involved. This one should work fine for us.
            Node child1 = FirstChild;
            Node child2 = arg.FirstChild;

            while (child1 != null && child2 != null) {
                if ((child1 is NodeImpl) && (child2 is NodeImpl)) {
                    if (!((NodeImpl)child1).IsEqualNodeWithQName((NodeImpl)
                                                                         child2, collationUri)) {
                       return false;
                    }
                }
                else if (!child1.IsEqualNode(child2)) {
                    return false;
                }
                child1 = child1.NextSibling;
                child2 = child2.NextSibling;
            }

            if (child1 != child2) {
                return false;
            }

            return true;
        }

        //
        // Public methods
        //
        /// <summary>
        /// Override default behavior so that if deep is true, children are also
        /// toggled.
        /// </summary>
        /// <seealso cref="Node"/>
        /// <param name="readOnly">true to make read-only, false to permit editing</param>
        /// <param name="deep">
        /// if true, children are also toggled. Note that this will
        /// not change the state of an EntityReference or its children,
        ///  which are always read-only
        /// </param>
        public override void SetReadOnly(bool readOnly, bool deep)
        {

            base.SetReadOnly(readOnly, deep);

            if (deep) {

                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }

                // Recursively set kids
                for (ChildNode mykid = firstChild;
                     mykid != null;
                     mykid = mykid.nextSibling) {
                    if (mykid.NodeType != NodeConstants.ENTITY_REFERENCE_NODE) {
                        mykid.SetReadOnly(readOnly,true);
                    }
                }
            }
        }

        // setReadOnly(boolean,boolean)
        
        //
        // Protected methods
        //
        /// <summary>
        /// Override this method in subclass to hook in efficient
        /// internal data structure.
        /// </summary>
        protected internal virtual void SynchronizeChildren()
        {
            // By default just change the flag to avoid calling this method again
            NeedsSyncChildren(false);
        }

        /// <summary>
        /// Checks the normalized state of this node after inserting a child.
        /// If the inserted child causes this node to be unnormalized, then this
        /// node is flagged accordingly.
        /// The conditions for changing the normalized state are:
        /// <ul>
        /// <li>The inserted child is a text node and one of its adjacent siblings
        /// is also a text node.
        /// <li>The inserted child is is itself unnormalized.
        /// </ul>
        /// </summary>
        /// <param name="insertedChild">the child node that was inserted into this node</param>
        /// <exception cref="NullReferenceException">if the inserted child is <c>null</c></exception>
        internal virtual void CheckNormalizationAfterInsert(ChildNode insertedChild)
        {
            // See if insertion caused this node to be unnormalized.
            if (insertedChild.NodeType == NodeConstants.TEXT_NODE) {
                ChildNode prev = insertedChild.PreviousSiblingImpl();
                ChildNode next = insertedChild.nextSibling;
                // If an adjacent sibling of the new child is a text node,
                // flag this node as unnormalized.
                if ((prev != null && prev.NodeType == NodeConstants.TEXT_NODE) ||
                    (next != null && next.NodeType == NodeConstants.TEXT_NODE)) {
                    IsNormalized = false;
                }
            }
            else {
                // If the new child is not normalized,
                // then this node is inherently not normalized.
                if (!insertedChild.IsNormalized) {
                    IsNormalized = false;
                }
            }
        }

        // checkNormalizationAfterInsert(ChildNode)
        /// <summary>
        /// Checks the normalized of this node after removing a child.
        /// If the removed child causes this node to be unnormalized, then this
        /// node is flagged accordingly.
        /// The conditions for changing the normalized state are:
        /// <ul>
        /// <li>The removed child had two adjacent siblings that were text nodes.
        /// </ul>
        /// </summary>
        /// <param name="previousSibling">
        /// the previous sibling of the removed child, or
        /// <c>null</c>
        /// </param>
        internal virtual void CheckNormalizationAfterRemove(ChildNode previousSibling)
        {
            // See if removal caused this node to be unnormalized.
            // If the adjacent siblings of the removed child were both text nodes,
            // flag this node as unnormalized.
            if (previousSibling != null &&
                previousSibling.NodeType == NodeConstants.TEXT_NODE) {

                ChildNode next = previousSibling.nextSibling;
                if (next != null && next.NodeType == NodeConstants.TEXT_NODE) {
                    IsNormalized = false;
                }
            }
        }

        // readObject(ObjectInputStream)
        
        /*
        * a class to store some user data along with its handler
        */
        [Serializable]
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal class UserDataRecord
        {
            private readonly ParentNode outer;

            internal object fData;

            internal UserDataHandler fHandler;

            internal UserDataRecord(ParentNode outer, object data, UserDataHandler handler)
            {
                this.outer = outer;
                fData = data;
                fHandler = handler;
            }
        }
    }
}
