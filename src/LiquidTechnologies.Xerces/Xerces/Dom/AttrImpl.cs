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
// (org/apache/xerces/dom/AttrImpl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Attribute represents an XML-style attribute of an
    /// Element. Typically, the allowable values are controlled by its
    /// declaration in the Document Type Definition (DTD) governing this
    /// kind of document.
    ///
    /// If the attribute has not been explicitly assigned a value, but has
    /// been declared in the DTD, it will exist and have that default. Only
    /// if neither the document nor the DTD specifies a value will the
    /// Attribute really be considered absent and have no value; in that
    /// case, querying the attribute will return null.
    ///
    ///
    /// Attributes may have multiple children that contain their data. (XML
    /// allows attributes to contain entity references, and tokenized
    /// attribute types such as NMTOKENS may have a child for each token.)
    /// For convenience, the Attribute object's getValue() method returns
    /// the string version of the attribute's value.
    ///
    ///
    /// Attributes are not children of the Elements they belong to, in the
    /// usual sense, and have no valid Parent reference. However, the spec
    /// says they _do_ belong to a specific Element, and an INUSE exception
    /// is to be thrown if the user attempts to explicitly share them
    /// between elements.
    ///
    ///
    /// Note that Elements do not permit attributes to appear to be shared
    /// (see the INUSE exception), so this object's mutability is
    /// officially not an issue.
    ///
    ///
    /// Note: The ownerNode attribute is used to store the Element the Attr
    /// node is associated with. Attr nodes do not have parent nodes.
    /// Besides, the getOwnerElement() method can be used to get the element node
    /// this attribute is associated with.
    ///
    ///
    /// AttrImpl does not support Namespaces. AttrNSImpl, which inherits from
    /// it, does.
    ///
    /// AttrImpl used to inherit from ParentNode. It now directly inherits from
    /// NodeImpl and provide its own implementation of the ParentNode's behavior.
    /// The reason is that we now try and avoid to always create a Text node to
    /// hold the value of an attribute. The DOM spec requires it, so we still have
    /// to do it in case getFirstChild() is called for instance. The reason
    /// attribute values are stored as a list of nodes is so that they can carry
    /// more than a simple string. They can also contain EntityReference nodes.
    /// However, most of the times people only have a single string that they only
    /// set and get through Element.set/getAttribute or Attr.set/getValue. In this
    /// new version, the Attr node has a value pointer which can either be the
    /// String directly or a pointer to the first ChildNode. A flag tells which one
    /// it currently is. Note that while we try to stick with the direct String as
    /// much as possible once we've switched to a node there is no going back. This
    /// is because we have no way to know whether the application keeps referring to
    /// the node we once returned.
    ///
    /// The gain in memory varies on the density of attributes in the document.
    /// But in the tests I've run I've seen up to 12% of memory gain. And the good
    /// thing is that it also leads to a slight gain in speed because we allocate
    /// fewer objects! I mean, that's until we have to actually create the node...
    ///
    ///
    /// To avoid too much duplicated code, I got rid of ParentNode and renamed
    /// ChildAndParentNode, which I never really liked, to ParentNode for
    /// simplicity, this doesn't make much of a difference in memory usage because
    /// there are only very few objects that are only a Parent. This is only true
    /// now because AttrImpl now inherits directly from NodeImpl and has its own
    /// implementation of the ParentNode's node behavior. So there is still some
    /// duplicated code there.
    ///
    ///
    /// This class doesn't directly support mutation events, however, it notifies
    /// the document when mutations are performed so that the document class do so.
    ///
    ///
    /// <b>WARNING</b>: Some of the code here is partially duplicated in
    /// ParentNode, be careful to keep these two classes in sync!
    ///
    /// </summary>
    /// <seealso cref="AttrNSImpl"/>
    public class AttrImpl : NodeImpl, Attr, TypeInfo
    {
        /// <summary>DTD namespace. *</summary>
        internal static readonly string DTD_URI = "http://www.w3.org/TR/REC-xml";

        //
        // Data
        //
        /// <summary>This can either be a String or the first child node.</summary>
        protected internal object value = null;

        /// <summary>Attribute name.</summary>
        protected internal string name;

        // REVISIT: we are losing the type information in DOM during serialization
        /// <summary>Type information</summary>
        internal object type;

        //
        // Constructors
        //
        /// <summary>
        /// Attribute has no public constructor. Please use the factory
        /// method in the Document class.
        /// </summary>
        protected internal AttrImpl(CoreDocumentImpl ownerDocument, string name) : base(ownerDocument)
        {

            this.name = name;
            /** False for default attributes. */
            IsSpecified = true;
            HasStringValue(true);
        }

        // for AttrNSImpl
        protected internal AttrImpl()
        {
        }

        // Support for DOM Level 3 renameNode method.
        // Note: This only deals with part of the pb. It is expected to be
        // called after the Attr has been detached for one thing.
        // CoreDocumentImpl does all the work.
        internal virtual void Rename(string name)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            this.name = name;
        }

        // create a real text node as child if we don't have one yet
        protected internal virtual void MakeChildNode()
        {
            if (HasStringValue()) {
                if (value != null) {
                    TextImpl text =
                        (TextImpl) OwnerDocumentImpl().CreateTextNode((string) value);
                    value = text;
                    text.IsFirstChild = true;
                    text.previousSibling = text;
                    text.ownerNode = this;
                    text.IsOwned = true;
                }
                HasStringValue(false);
            }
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
            if (!HasStringValue()) {
                for (ChildNode child = (ChildNode) value;
                    child != null; child = child.nextSibling) {
                    child.SetOwnerDocument(doc);
                }
            }
        }

        /// <summary>NON-DOM: set the type of this attribute to be ID type.</summary>
        /// <param name="id"></param>
        public virtual void SetIdAttribute(bool id)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            IsIdAttribute = id;
        }

        /// <summary>DOM Level 3: isId</summary>
        public virtual bool IsId
        {
            get
            {
                // REVISIT: should an attribute that is not in the tree return
                // isID true?
                return IsIdAttribute;
            }
        }

        //
        // Node methods
        //
        public override Node CloneNode(bool deep)
        {

            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }
            AttrImpl clone = (AttrImpl) base.CloneNode(deep);

            // take care of case where there are kids
            if (!clone.HasStringValue()) {

                // Need to break the association w/ original kids
                clone.value = null;

                // Cloning an Attribute always clones its children,
                // since they represent its value, no matter whether this
                // is a deep clone or not
                for (Node child = (Node) value; child != null;
                     child = child.NextSibling) {
                     clone.AppendChild(child.CloneNode(true));
                }
            }
            clone.IsSpecified = true;
            return clone;
        }

        /// <summary>
        /// A short integer indicating what type of node this is. The named
        /// constants for this value are defined in the org.w3c.dom.Node interface.
        /// </summary>
        public override short NodeType
        {
            get
            {
                return NodeConstants.ATTRIBUTE_NODE;
            }
        }

        /// <summary>Returns the attribute name</summary>
        public override string NodeName
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return name;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo.TypeName"/>
        public virtual string TypeName
        {
            get
            {
                return (string)type;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo.TypeNamespace"/>
        public virtual string TypeNamespace
        {
            get
            {
                if (type != null) {
                    return DTD_URI;
                }
                return null;
            }
        }

        /// <summary>Method getSchemaTypeInfo.</summary>
        /// <returns>TypeInfo</returns>
        public virtual TypeInfo SchemaTypeInfo
        {
            get
            {
                return this;
            }
        }

        /// <summary>
        /// In Attribute objects, NodeValue is considered a synonym for
        /// Value.
        /// </summary>
        /// <seealso cref="Value"/>
        public override string NodeValue
        {
            get
            {
                return Value;
            }
            // <summary>
            // Implicit in the rerouting of getNodeValue to getValue is the
            // need to redefine setNodeValue, for symmetry's sake.  Note that
            // since we're explicitly providing a value, Specified should be set
            // true.... even if that value equals the default.
            // </summary>
            set
            {
                Value = value;
            }
        }

        //
        // Attr methods
        //
        /// <summary>
        /// In Attributes, NodeName is considered a synonym for the
        /// attribute's Name
        /// </summary>
        public virtual string Name
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return name;
            }
        }

        // setValue(String)
        /// <summary>
        /// The "string value" of an Attribute is its text representation,
        /// which in turn is a concatenation of the string values of its children.
        /// </summary>
        public virtual string Value
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                if (this.value == null) {
                    return "";
                }
                if (HasStringValue()) {
                    return (string) this.value;
                }

                ChildNode firstChild = ((ChildNode) this.value);

                string data = null;
                if (firstChild.NodeType == NodeConstants.ENTITY_REFERENCE_NODE){
                        data = ((EntityReferenceImpl)firstChild).EntityRefValue;
                }
                else {
                        data =  firstChild.NodeValue;
                }

                ChildNode node = firstChild.nextSibling;

                if (node == null || data == null)  return (data == null)?"":data;

                StringBuilder value = new StringBuilder(data);
                while (node != null) {
                    if (node.NodeType  == NodeConstants.ENTITY_REFERENCE_NODE){
                        data = ((EntityReferenceImpl)node).EntityRefValue;
                        if (data == null) return "";
                        value.Append(data);
                    }
                    else {
                        value.Append(node.NodeValue);
                    }
                    node = node.nextSibling;
                }
                return value.ToString();
            }
            // <summary>
            // The DOM doesn't clearly define what setValue(null) means. I've taken it
            // as "remove all children", which from outside should appear
            // similar to setting it to the empty string.
            // </summary>
            set
            {

                CoreDocumentImpl ownerDocument = OwnerDocumentImpl();

                if (ownerDocument.errorChecking && IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }

                Element ownerElement = OwnerElement;
                string oldvalue = "";
                TextImpl textNode = null;

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                if (this.value != null) {
                    if (ownerDocument.MutationEvents) {
                        // Can no longer just discard the kids; they may have
                        // event listeners waiting for them to disconnect.
                        if (HasStringValue()) {
                            oldvalue = (string) this.value;
                            // create an actual text node as our child so
                            // that we can use it in the event
                            textNode = (TextImpl) ownerDocument.CreateTextNode((string) this.value);
                            this.value = textNode;
                            textNode.IsFirstChild = true;
                            textNode.previousSibling = textNode;
                            textNode.ownerNode = this;
                            textNode.IsOwned = true;
                            HasStringValue(false);
                            InternalRemoveChild(textNode, true);
                        }
                        else {
                            oldvalue = Value;
                            while (this.value != null) {
                                InternalRemoveChild((Node) this.value, true);
                            }
                        }
                    }
                    else {
                        if (HasStringValue()) {
                            oldvalue = (string) this.value;
                        }
                        else {
                            // simply discard children if any
                            oldvalue = Value;
                            // remove ref from first child to last child
                            ChildNode firstChild = (ChildNode) this.value;
                            firstChild.previousSibling = null;
                            firstChild.IsFirstChild = false;
                            firstChild.ownerNode = ownerDocument;
                        }
                        // then remove ref to current value
                        this.value = null;
                        NeedsSyncChildren(false);
                    }
                    if (IsIdAttribute && ownerElement != null) {
                        ownerDocument.RemoveIdentifier(oldvalue);
                    }
                }

                // Create and add the new one, generating only non-aggregate events
                // (There are no listeners on the new Text, but there may be
                // capture/bubble listeners on the Attr.
                // Note that aggregate events are NOT dispatched here,
                // since we need to combine the remove and insert.
                IsSpecified = true;
                if (ownerDocument.MutationEvents) {
                    // if there are any event handlers create a real node or
                    // reuse the one we synthesized for the remove notifications
                    // if it exists.
                    if (textNode == null) {
                        textNode = (TextImpl) ownerDocument.CreateTextNode(value);
                    }
                    else {
                        textNode.data = value;
                    }
                    InternalInsertBefore(textNode, null, true);
                    HasStringValue(false);
                    // notify document
                    ownerDocument.ModifiedAttrValue(this, oldvalue);
                } else {
                    // directly store the string
                    this.value = value;
                    HasStringValue(true);
                    if ("name".Equals(name, StringComparison.Ordinal)) {
                        Changed();
                    }
                }
                if (IsIdAttribute && ownerElement != null) {
                    ownerDocument.PutIdentifier(value, ownerElement);
                }
            }
        }

        // getValue():String
        /// <summary>
        /// The "specified" flag is true if and only if this attribute's
        /// value was explicitly specified in the original document. Note that
        /// the implementation, not the user, is in charge of this
        /// property. If the user asserts an Attribute value (even if it ends
        /// up having the same value as the default), it is considered a
        /// specified attribute. If you really want to revert to the default,
        /// delete the attribute from the Element, and the Implementation will
        /// re-assert the default (if any) in its place, with the appropriate
        /// specified=false setting.
        /// </summary>
        public virtual bool Specified
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return IsSpecified;
            }
            // <summary>NON-DOM, for use by parser</summary>
            set
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                IsSpecified = value;
            }
        }

        // getSpecified():boolean
        
        //
        // Attr2 methods
        //
        /// <summary>
        /// Returns the element node that this attribute is associated with,
        /// or null if the attribute has not been added to an element.
        /// </summary>
        /// <seealso cref="OwnerElement"/>
        [Obsolete("Previous working draft of DOM Level 2. New method is <see cref=\"OwnerElement\"/>")]
        public virtual Element Element
        {
            get
            {
                // if we have an owner, ownerNode is our ownerElement, otherwise it's
                // our ownerDocument and we don't have an ownerElement
                return (Element) (IsOwned ? ownerNode : null);
            }
        }

        /// <summary>
        /// Returns the element node that this attribute is associated with,
        /// or null if the attribute has not been added to an element.
        /// </summary>
        public virtual Element OwnerElement
        {
            get
            {
                // if we have an owner, ownerNode is our ownerElement, otherwise it's
                // our ownerDocument and we don't have an ownerElement
                return (Element) (IsOwned ? ownerNode : null);
            }
        }

        public override void Normalize()
        {

            // No need to normalize if already normalized or
            // if value is kept as a String.
            if (IsNormalized || HasStringValue())
                return;

            Node kid, next;
            ChildNode firstChild = (ChildNode)value;
            for (kid = firstChild; kid != null; kid = next) {
                next = kid.NextSibling;

                // If kid is a text node, we need to check for one of two
                // conditions:
                //   1) There is an adjacent text node
                //   2) There is no adjacent text node, but kid is
                //      an empty text node.
                if ( kid.NodeType == NodeConstants.TEXT_NODE )
                {
                    // If an adjacent text node, merge it with kid
                    if ( next!=null && next.NodeType == NodeConstants.TEXT_NODE )
                    {
                        ((Text)kid).AppendData(next.NodeValue);
                        RemoveChild( next );
                        next = kid; // Don't advance; there might be another.
                    }
                    else
                    {
                        // If kid is empty, remove it
                        if ( kid.NodeValue == null || kid.NodeValue.Length == 0 ) {
                            RemoveChild( kid );
                        }
                    }
                }
            }

            IsNormalized = true;
        }

        // setSpecified(boolean)
        /// <summary>NON-DOM: used by the parser</summary>
        /// <param name="type"></param>
        public virtual void SetType(object type)
        {
            this.type = type;
        }

        //
        // Object methods
        //
        /// <summary>NON-DOM method for debugging convenience</summary>
        public override string ToString()
        {
            return Name + "=" + "\"" + Value + "\"";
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
            return value != null;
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
                // JKESS: KNOWN ISSUE HERE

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
                MakeChildNode();
                return (Node) value;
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
            MakeChildNode();
            return value != null ? ((ChildNode) value).previousSibling : null;
        }

        internal void LastChildImpl(ChildNode node)
        {
            // store lastChild as previous sibling of first child
            if (value != null) {
                ((ChildNode) value).previousSibling = node;
            }
        }

        /// <summary>
        /// Move one or more node(s) to our list of children. Note that this
        /// implicitly removes them from their previous parent.
        /// </summary>
        /// <param name="newChild">
        /// the Node to be moved to our subtree. As a
        /// convenience feature, inserting a DocumentNode will instead insert
        /// all its children.
        /// </param>
        /// <param name="refChild">
        /// current child which newChild should be placed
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

            CoreDocumentImpl ownerDocument = OwnerDocumentImpl();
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
                            string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null);
                            throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR, msg);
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
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }
                if (newChild.OwnerDocument != ownerDocument) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
                if (!ownerDocument.IsKidOK(this, newChild)) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null);
                    throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR, msg);
                }
                // refChild must be a child of this node (or null)
                if (refChild != null && refChild.ParentNode != this) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                }

                // Prevent cycles in the tree
                // newChild cannot be ancestor of this Node,
                // and actually cannot be this
                bool treeSafe = true;
                for (NodeImpl a = this; treeSafe && a != null; a = a.ParentNodeImpl())
                {
                    treeSafe = newChild != a;
                }
                if (!treeSafe) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null);
                    throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR, msg);
                }
            }

            MakeChildNode(); // make sure we have a node and not a string

            // notify document
            ownerDocument.InsertingNode(this, replace);

            // Convert to internal type, to avoid repeated casting
            ChildNode newInternal = (ChildNode)newChild;

            Node oldparent = newInternal.ParentNodeImpl();
            if (oldparent != null) {
                oldparent.RemoveChild(newInternal);
            }

            // Convert to internal type, to avoid repeated casting
            ChildNode refInternal = (ChildNode) refChild;

            // Attach up
            newInternal.ownerNode = this;
            newInternal.IsOwned = true;

            // Attach before and after
            // Note: firstChild.previousSibling == lastChild!!
            ChildNode firstChild = (ChildNode) value;
            if (firstChild == null) {
                // this our first and only child
                value = newInternal; // firstchild = newInternal;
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
                        value = newInternal; // firstChild = newInternal;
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

            // notify document
            ownerDocument.InsertedNode(this, newInternal, replace);

            CheckNormalizationAfterInsert(newInternal);

            return newChild;
        }

        // internalInsertBefore(Node,Node,int):Node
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
            if (HasStringValue()) {
                // we don't have any child per say so it can't be one of them!
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }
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
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }
                if (oldChild != null && oldChild.ParentNode != this) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                }
            }

            ChildNode oldInternal = (ChildNode) oldChild;

            // notify document
            ownerDocument.RemovingNode(this, oldInternal, replace);

            // Patch linked list around oldChild
            // Note: lastChild == firstChild.previousSibling
            if (oldInternal == value) { // oldInternal == firstChild
                // removing first child
                oldInternal.IsFirstChild = false;
                // next line is: firstChild = oldInternal.nextSibling
                value = oldInternal.nextSibling;
                ChildNode firstChild = (ChildNode) value;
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
                    ChildNode firstChild = (ChildNode) value;
                    firstChild.previousSibling = prev;
                } else {
                    // removing some other child in the middle
                    next.previousSibling = prev;
                }
            }

            // Save previous sibling for normalization checking.
            ChildNode oldPreviousSibling = oldInternal.PreviousSiblingImpl();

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

        // internalRemoveChild(Node,int):Node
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

            MakeChildNode();

            // If Mutation Events are being generated, this operation might
            // throw aggregate events twice when modifying an Attr -- once
            // on insertion and once on removal. DOM Level 2 does not specify
            // this as either desirable or undesirable, but hints that
            // aggregations should be issued only once per user request.

            // notify document
            CoreDocumentImpl ownerDocument = OwnerDocumentImpl();
            ownerDocument.ReplacingNode(this);

            InternalInsertBefore(newChild, oldChild, true);
            if (newChild != oldChild) {
                InternalRemoveChild(oldChild, true);
            }

            // notify document
            ownerDocument.ReplacedNode(this);

            return oldChild;
        }

        //
        // NodeList methods
        //
        /// <summary>NodeList method: Count the immediate children of this node</summary>
        /// <returns>int</returns>
        public override int Length
        {
            get
            {

                if (HasStringValue()) {
                    return 1;
                }
                ChildNode node = (ChildNode) value;
                int length = 0;
                for (; node != null; node = node.nextSibling) {
                    length++;
                }
                return length;
            }
        }

        // getLength():int
        /// <summary>
        /// NodeList method: Return the Nth immediate child of this node, or
        /// null if the index is out of bounds.
        /// </summary>
        /// <returns>org.w3c.dom.Node</returns>
        /// <param name="index">int</param>
        public override Node Item(int index)
        {

            if (HasStringValue()) {
                if (index != 0 || value == null) {
                    return null;
                }
                else {
                    MakeChildNode();
                    return (Node) value;
                }
            }
            if (index < 0) {
                return null;
            }
            ChildNode node = (ChildNode) value;
            for (int i = 0; i < index && node != null; i++) {
                node = node.nextSibling;
            }
            return node;
        }

        // item(int):Node
        
        //
        // DOM3
        //
        /// <summary>
        /// DOM Level 3 WD- Experimental.
        /// Override inherited behavior from ParentNode to support deep equal.
        /// isEqualNode is always deep on Attr nodes.
        /// </summary>
        public override bool IsEqualNode(Node arg)
        {
            return base.IsEqualNode(arg);
        }

        /// <summary>
        /// Introduced in DOM Level 3. 
        /// Checks if a type is derived from another by restriction. See:
        /// http://www.w3.org/TR/DOM-Level-3-Core/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="typeNamespaceArg">The namespace of the ancestor type declaration</param>
        /// <param name="typeNameArg">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">The derivation method</param>
        /// <returns>
        /// boolean True if the type is derived by restriction for the
        ///         reference type
        /// </returns>
        public virtual bool IsDerivedFrom(string typeNamespaceArg, string typeNameArg, int derivationMethod)
        {

            return false;
        }

        //
        // Public methods
        //
        /// <summary>
        /// Override default behavior so that if deep is true, children are also
        /// toggled.
        /// </summary>
        /// <seealso cref="Node"/>
        public override void SetReadOnly(bool readOnly, bool deep)
        {

            base.SetReadOnly(readOnly, deep);

            if (deep) {

                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }

                if (HasStringValue()) {
                    if (!readOnly) {
                        return;
                    }
                    // Materialize the text so a deep lock applies to it immediately.
                    MakeChildNode();
                }
                // Recursively set kids
                for (ChildNode mykid = (ChildNode) value;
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
    }
}
