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
// (org/apache/xerces/dom/TextImpl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Text nodes hold the non-markup, non-Entity content of
    /// an Element or Attribute.
    ///
    /// When a document is first made available to the DOM, there is only
    /// one Text object for each block of adjacent plain-text. Users (ie,
    /// applications) may create multiple adjacent Texts during editing --
    /// see <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Element.Normalize"/> for discussion.
    ///
    ///
    /// Note that CDATASection is a subclass of Text. This is conceptually
    /// valid, since they're really just two different ways of quoting
    /// characters when they're written out as part of an XML stream.
    ///
    /// </summary>
    public class TextImpl : CharacterDataImpl, CharacterData, Text
    {
        //
        // Constructors
        //
        /// <summary>Default constructor</summary>
        public TextImpl()
        {
        }

        /// <summary>Factory constructor.</summary>
        public TextImpl(CoreDocumentImpl ownerDoc, string data) : base(ownerDoc, data)
        {
        }

        /// <summary>NON-DOM: resets node and sets specified values for the current node</summary>
        /// <param name="ownerDoc"></param>
        /// <param name="data"></param>
        public virtual void SetValues(CoreDocumentImpl ownerDoc, string data)
        {

            flags=0;
            nextSibling = null;
            previousSibling=null;
            SetOwnerDocument(ownerDoc);
            base.data = data;
        }

        //
        // Node methods
        //
        /// <summary>
        /// A short integer indicating what type of node this is. The named
        /// constants for this value are defined in the org.w3c.dom.Node interface.
        /// </summary>
        public override short NodeType
        {
            get
            {
                return NodeConstants.TEXT_NODE;
            }
        }

        /// <summary>Returns the node name.</summary>
        public override string NodeName
        {
            get
            {
                return "#text";
            }
        }

        // setIgnorableWhitespace(boolean)
        /// <summary>
        /// DOM L3 Core CR - Experimental
        ///
        /// Returns whether this text node contains
        /// element content whitespace, often abusively called "ignorable whitespace".
        /// The text node is determined to contain whitespace in element content
        /// during the load of the document or if validation occurs while using
        /// <c>Document.normalizeDocument()</c>.
        ///
        /// </summary>
        /// <returns>true if this text node contains element content whitespace</returns>
        public virtual bool IsElementContentWhitespace
        {
            get
            {
                // REVISIT: is this implemenation correct?
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return InternalIsIgnorableWhitespace();
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// Returns all text of <c>Text</c> nodes logically-adjacent text
        /// nodes to this node, concatenated in document order.
        /// </summary>
        public virtual string WholeText
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }

                StringBuilder buffer = new StringBuilder();
                if (data != null && data.Length != 0) {
                    buffer.Append(data);
                }

                // concatenate text of logically adjacent text nodes to the left of this node in the tree
                GetWholeTextBackward(this.PreviousSibling, buffer, this.ParentNode);
                string temp = buffer.ToString();

                // clear buffer
                buffer.Length = 0;

                // concatenate text of logically adjacent text nodes to the right of this node in the tree
                GetWholeTextForward(this.NextSibling, buffer, this.ParentNode);

                return temp + buffer.ToString();
            }
        }

        /// <summary>
        /// internal method taking a StringBuffer in parameter and inserts the
        /// text content at the start of the buffer.
        /// </summary>
        /// <param name="buf">the buffer which text content will be inserted into</param>
        protected internal virtual void InsertTextContent(StringBuilder buf)
        {
            string content = NodeValue;
            if (content != null) {
                buf.Insert(0, content);
            }
        }

        /// <summary>
        /// Concatenates the text of all logically-adjacent text nodes to the
        /// right of this node
        /// </summary>
        /// <param name="node"></param>
        /// <param name="buffer"></param>
        /// <param name="parent"></param>
        /// <returns>
        /// true - if execution was stopped because the type of node
        ///         other than EntityRef, Text, CDATA is encountered, otherwise
        ///         return false
        /// </returns>
        private bool GetWholeTextForward(Node node, StringBuilder buffer, Node parent)
        {
            // boolean to indicate whether node is a child of an entity reference
            bool inEntRef = false;

            if (parent!=null) {
                inEntRef = parent.NodeType==NodeConstants.ENTITY_REFERENCE_NODE;
            }

            while (node != null) {
                short type = node.NodeType;
                if (type == NodeConstants.ENTITY_REFERENCE_NODE) {
                    if (GetWholeTextForward(node.FirstChild, buffer, node)){
                        return true;
                    }
                }
                else if (type == NodeConstants.TEXT_NODE ||
                         type == NodeConstants.CDATA_SECTION_NODE) {
                    ((NodeImpl)node).GetTextContent(buffer);
                }
                else {
                    return true;
                }

                node = node.NextSibling;
            }

            // if the parent node is an entity reference node, must
            // check nodes to the right of the parent entity reference node for logically adjacent
            // text nodes
            if (inEntRef) {
                GetWholeTextForward(parent.NextSibling, buffer, parent.ParentNode);
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Concatenates the text of all logically-adjacent text nodes to the left of
        /// the node
        /// </summary>
        /// <param name="node"></param>
        /// <param name="buffer"></param>
        /// <param name="parent"></param>
        /// <returns>
        /// true - if execution was stopped because the type of node
        ///         other than EntityRef, Text, CDATA is encountered, otherwise
        ///         return false
        /// </returns>
        private bool GetWholeTextBackward(Node node, StringBuilder buffer, Node parent)
        {

            // boolean to indicate whether node is a child of an entity reference
            bool inEntRef = false;
            if (parent!=null) {
                inEntRef = parent.NodeType==NodeConstants.ENTITY_REFERENCE_NODE;
            }

            while (node != null) {
                short type = node.NodeType;
                if (type == NodeConstants.ENTITY_REFERENCE_NODE) {
                    if (GetWholeTextBackward(node.LastChild, buffer, node)){
                        return true;
                    }
                }
                else if (type == NodeConstants.TEXT_NODE ||
                         type == NodeConstants.CDATA_SECTION_NODE) {
                    ((TextImpl)node).InsertTextContent(buffer);
                }
                else {
                    return true;
                }

                node = node.PreviousSibling;
            }

            // if the parent node is an entity reference node, must
            // check nodes to the left of the parent entity reference node for logically adjacent
            // text nodes
            if (inEntRef) {
                GetWholeTextBackward(parent.PreviousSibling, buffer, parent.ParentNode);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Replaces the text of the current node and all logically-adjacent text
        /// nodes with the specified text. All logically-adjacent text nodes are
        /// removed including the current node unless it was the recipient of the
        /// replacement text.
        /// </summary>
        /// <param name="content">The content of the replacing Text node.</param>
        /// <returns>text - The Text node created with the specified content.</returns>
        public virtual Text ReplaceWholeText(string content)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            //if the content is null
            Node parent = this.ParentNode;
            if (content == null || content.Length == 0) {
                // remove current node
                if (parent != null) { // check if node in the tree
                    parent.RemoveChild(this);
                }
                return null;
            }

            // make sure we can make the replacement
            if (OwnerDocumentImpl().errorChecking) {
                if (!CanModifyPrev(this)) {
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR,
                            DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.DOM_DOMAIN,
                                    "NO_MODIFICATION_ALLOWED_ERR", null));
                }

                // make sure we can make the replacement
                if (!CanModifyNext(this)) {
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR,
                            DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.DOM_DOMAIN,
                                    "NO_MODIFICATION_ALLOWED_ERR", null));
                }
            }

            //replace the text node
            Text currentNode = null;
            if (IsReadOnly) {
                Text newNode = this.OwnerDocumentImpl().CreateTextNode(content);
                if (parent != null) { // check if node in the tree
                    parent.InsertBefore(newNode, this);
                    parent.RemoveChild(this);
                    currentNode = newNode;
                } else {
                    return newNode;
                }
            } else {
                this.Data = content;
                currentNode = this;
            }

            //check logically-adjacent text nodes
            Node prev = currentNode.PreviousSibling;
            while (prev != null) {
                //If the logically-adjacent next node can be removed
                //remove it. A logically adjacent node can be removed if
                //it is a Text or CDATASection node or an EntityReference with
                //Text and CDATA only children.
                if ((prev.NodeType == NodeConstants.TEXT_NODE)
                        || (prev.NodeType == NodeConstants.CDATA_SECTION_NODE)
                        || (prev.NodeType == NodeConstants.ENTITY_REFERENCE_NODE && HasTextOnlyChildren(prev))) {
                    parent.RemoveChild(prev);
                    prev = currentNode;
                } else {
                    break;
                }
                prev = prev.PreviousSibling;
            }

            //check logically-adjacent text nodes
            Node next = currentNode.NextSibling;
            while (next != null) {
                //If the logically-adjacent next node can be removed
                //remove it. A logically adjacent node can be removed if
                //it is a Text or CDATASection node or an EntityReference with
                //Text and CDATA only children.
                if ((next.NodeType == NodeConstants.TEXT_NODE)
                        || (next.NodeType == NodeConstants.CDATA_SECTION_NODE)
                        || (next.NodeType == NodeConstants.ENTITY_REFERENCE_NODE && HasTextOnlyChildren(next))) {
                    parent.RemoveChild(next);
                    next = currentNode;
                } else {
                    break;
                }
                next = next.NextSibling;
            }

            return currentNode;
        }

        /// <summary>
        /// If any EntityReference to be removed has descendants that are not
        /// EntityReference, Text, or CDATASection nodes, the replaceWholeText method
        /// must fail before performing any modification of the document, raising a
        /// DOMException with the code NO_MODIFICATION_ALLOWED_ERR. Traverse previous
        /// siblings of the node to be replaced. If a previous sibling is an
        /// EntityReference node, get it's last child. If the last child was a Text
        /// or CDATASection node and its previous siblings are neither a replaceable
        /// EntityReference or Text or CDATASection nodes, return false. IF the last
        /// child was neither Text nor CDATASection nor a replaceable EntityReference
        /// Node, then return true. If the last child was a Text or CDATASection node
        /// any its previous sibling was not or was an EntityReference that did not
        /// contain only Text or CDATASection nodes, return false. Check this
        /// recursively for EntityReference nodes.
        /// </summary>
        /// <param name="node"></param>
        /// <returns>
        /// true - can replace text false - can't replace exception must be
        ///         raised
        /// </returns>
        private bool CanModifyPrev(Node node)
        {
            bool textLastChild = false;

            Node prev = node.PreviousSibling;

            while (prev != null) {

                short type = prev.NodeType;

                if (type == NodeConstants.ENTITY_REFERENCE_NODE) {
                    //If the previous sibling was entityreference
                    //check if its content is replaceable
                    Node lastChild = prev.LastChild;

                    //if the entity reference has no children
                    //return false
                    if (lastChild == null) {
                        return false;
                    }

                    //The replacement text of the entity reference should
                    //be either only text,cadatsections or replaceable entity
                    //reference nodes or the last child should be neither of these
                    while (lastChild != null) {
                        short lType = lastChild.NodeType;

                        if (lType == NodeConstants.TEXT_NODE
                                || lType == NodeConstants.CDATA_SECTION_NODE) {
                            textLastChild = true;
                        } else if (lType == NodeConstants.ENTITY_REFERENCE_NODE) {
                            if (!CanModifyPrev(lastChild)) {
                                return false;
                            } else {
                                //If the EntityReference child contains
                                //only text, or non-text or ends with a
                                //non-text node.
                                textLastChild = true;
                            }
                        } else {
                            //If the last child was replaceable and others are not
                            //Text or CDataSection or replaceable EntityRef nodes
                            //return false.
                            if (textLastChild) {
                                return false;
                            } else {
                                return true;
                            }
                        }
                        lastChild = lastChild.PreviousSibling;
                    }
                } else if (type == NodeConstants.TEXT_NODE
                        || type == NodeConstants.CDATA_SECTION_NODE) {
                    //If the previous sibling was text or cdatasection move to next
                } else {
                    //If the previous sibling was anything but text or
                    //cdatasection or an entity reference, stop search and
                    //return true
                    return true;
                }

                prev = prev.PreviousSibling;
            }

            return true;
        }

        /// <summary>
        /// If any EntityReference to be removed has descendants that are not
        /// EntityReference, Text, or CDATASection nodes, the replaceWholeText method
        /// must fail before performing any modification of the document, raising a
        /// DOMException with the code NO_MODIFICATION_ALLOWED_ERR. Traverse previous
        /// siblings of the node to be replaced. If a previous sibling is an
        /// EntityReference node, get it's last child. If the first child was a Text
        /// or CDATASection node and its next siblings are neither a replaceable
        /// EntityReference or Text or CDATASection nodes, return false. IF the first
        /// child was neither Text nor CDATASection nor a replaceable EntityReference
        /// Node, then return true. If the first child was a Text or CDATASection
        /// node any its next sibling was not or was an EntityReference that did not
        /// contain only Text or CDATASection nodes, return false. Check this
        /// recursively for EntityReference nodes.
        /// </summary>
        /// <param name="node"></param>
        /// <returns>
        /// true - can replace text false - can't replace exception must be
        ///         raised
        /// </returns>
        private bool CanModifyNext(Node node)
        {
            bool textFirstChild = false;

            Node next = node.NextSibling;
            while (next != null) {

                short type = next.NodeType;

                if (type == NodeConstants.ENTITY_REFERENCE_NODE) {
                    //If the previous sibling was entityreference
                    //check if its content is replaceable
                    Node firstChild = next.FirstChild;

                    //if the entity reference has no children
                    //return false
                    if (firstChild == null) {
                        return false;
                    }

                    //The replacement text of the entity reference should
                    //be either only text,cadatsections or replaceable entity
                    //reference nodes or the last child should be neither of these
                    while (firstChild != null) {
                        short lType = firstChild.NodeType;

                        if (lType == NodeConstants.TEXT_NODE
                                || lType == NodeConstants.CDATA_SECTION_NODE) {
                            textFirstChild = true;
                        } else if (lType == NodeConstants.ENTITY_REFERENCE_NODE) {
                            if (!CanModifyNext(firstChild)) {
                                return false;
                            } else {
                                //If the EntityReference child contains
                                //only text, or non-text or ends with a
                                //non-text node.
                                textFirstChild = true;
                            }
                        } else {
                            //If the first child was replaceable text and next
                            //children are not, then return false
                            if (textFirstChild) {
                                return false;
                            } else {
                                return true;
                            }
                        }
                        firstChild = firstChild.NextSibling;
                    }
                } else if (type == NodeConstants.TEXT_NODE
                        || type == NodeConstants.CDATA_SECTION_NODE) {
                    //If the previous sibling was text or cdatasection move to next
                } else {
                    //If the next sibling was anything but text or
                    //cdatasection or an entity reference, stop search and
                    //return true
                    return true;
                }

                next = next.NextSibling;
            }

            return true;
        }

        /// <summary>Check if an EntityReference node has Text Only child nodes</summary>
        /// <param name="node"></param>
        /// <returns>true - Contains text only children</returns>
        private bool HasTextOnlyChildren(Node node)
        {

            Node child = node;

            if (child == null) {
                return false;
            }

            child = child.FirstChild;
            while (child != null) {
                int type = child.NodeType;

                if (type == NodeConstants.ENTITY_REFERENCE_NODE) {
                    return HasTextOnlyChildren(child);
                }
                else if (type != NodeConstants.TEXT_NODE
                        && type != NodeConstants.CDATA_SECTION_NODE
                        && type != NodeConstants.ENTITY_REFERENCE_NODE) {
                    return false;
                }
                child = child.NextSibling;
            }
            return true;
        }

        /// <summary>NON-DOM: Returns whether this Text is ignorable whitespace.</summary>
        public new virtual bool IsIgnorableWhitespace
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return InternalIsIgnorableWhitespace();
            }
            // <summary>NON-DOM: Set whether this Text is ignorable whitespace.</summary>
            set
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                IsIgnorableWhitespace(value);
            }
        }

        // isIgnorableWhitespace():boolean
        
        
        //
        // Text methods
        //
        /// <summary>
        /// Break a text node into two sibling nodes. (Note that if the current node
        /// has no parent, they won't wind up as "siblings" -- they'll both be orphans.)
        /// </summary>
        /// <param name="offset">
        /// the offset at which to split. If offset is at the end of the
        ///            available data, the second node will be empty.
        /// </param>
        /// <returns>
        /// a reference to the new node (containing data after the offset
        ///         point). The original node will contain data up to that point.
        /// </returns>
        /// <exception cref="DOMException">INDEX_SIZE_ERR if offset is &lt;0 or &gt;length.</exception>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if node is read-only.</exception>
        public virtual Text SplitText(int offset)
        {

            if (IsReadOnly) {
                throw new DOMException(
                DOMException.NO_MODIFICATION_ALLOWED_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null));
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (offset < 0 || offset > data.Length ) {
                throw new DOMException(DOMException.INDEX_SIZE_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null));
            }

            // split text into two separate nodes
            Text newText =
                OwnerDocument.CreateTextNode(data.Substring(offset));
            NodeValue = data.Substring(0, offset);

            // insert new text node
            Node parentNode = ParentNode;
            if (parentNode != null) {
                parentNode.InsertBefore(newText, nextSibling);
            }

            return newText;
        }

        // splitText(int):Text
        /// <summary>NON-DOM (used by DOMParser): Reset data for the node.</summary>
        /// <param name="value">the new value for the data</param>
        public virtual void ReplaceData(string value)
        {
            data = value;
        }

        /// <summary>
        /// NON-DOM (used by DOMParser: Sets data to empty string.
        /// Returns the value the data was previously set to.
        /// </summary>
        /// <returns>the value the data was previously set to</returns>
        public virtual string RemoveData()
        {
            string olddata=data;
            data = "";
            return olddata;
        }
    }
}
