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
// (org/apache/xerces/dom/ElementImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Util;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Elements represent most of the "markup" and structure of the
    /// document.  They contain both the data for the element itself
    /// (element name and attributes), and any contained nodes, including
    /// document text (as children).
    ///
    /// Elements may have Attributes associated with them; the API for this is
    /// defined in Node, but the function is implemented here. In general, XML
    /// applications should retrive Attributes as Nodes, since they may contain
    /// entity references and hence be a fairly complex sub-tree. HTML users will
    /// be dealing with simple string values, and convenience methods are provided
    /// to work in terms of Strings.
    ///
    ///
    /// ElementImpl does not support Namespaces. ElementNSImpl, which inherits from
    /// it, does.
    ///
    /// </summary>
    /// <seealso cref="ElementNSImpl"/>
    public class ElementImpl : ParentNode, Element, ElementTraversal, TypeInfo, NodeEqualityWithQname
    {
        //
        // Data
        //
        /// <summary>Element name.</summary>
        protected internal string name;

        /// <summary>Attributes.</summary>
        protected internal AttributeMap attributes;

        //
        // Constructors
        //
        /// <summary>Factory constructor.</summary>
        public ElementImpl(CoreDocumentImpl ownerDoc, string name) : base(ownerDoc)
        {

            this.name = name;
            NeedsSyncData(true);    // synchronizeData will initialize attributes
        }

        // for ElementNSImpl
        protected internal ElementImpl()
        {
        }

        // Support for DOM Level 3 renameNode method.
        // Note: This only deals with part of the pb. CoreDocumentImpl
        // does all the work.
        internal virtual void Rename(string name)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (ownerDocument.errorChecking) {
                int colon1 = name.IndexOf(':');
                if(colon1 != -1){
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "NAMESPACE_ERR",
                                null);
                    throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                }
                if (!CoreDocumentImpl.IsXMLName(name, ownerDocument.IsXML11Version)) {
                    string msg = DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "INVALID_CHARACTER_ERR", null);
                    throw new DOMException(DOMException.INVALID_CHARACTER_ERR,
                            msg);
                }
            }
            this.name = name;
            ReconcileDefaultAttributes();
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
                return NodeConstants.ELEMENT_NODE;
            }
        }

        /// <summary>Returns the element name</summary>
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

        /// <summary>
        /// Retrieve all the Attributes as a set. Note that this API is inherited
        /// from Node rather than specified on Element; in fact only Elements will
        /// ever have Attributes, but they want to allow folks to "blindly" operate
        /// on the tree as a set of Nodes.
        /// </summary>
        public override NamedNodeMap Attributes
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                if (attributes == null) {
                    attributes = new AttributeMap(this, null);
                    if (IsReadOnly) {
                        attributes.SetReadOnly(true, true);
                    }
                }
                return attributes;
            }
        }

        // getAttributes():NamedNodeMap
        /// <summary>
        /// Return a duplicate copy of this Element. Note that its children
        /// will not be copied unless the "deep" flag is true, but Attributes
        /// are <i>always</i> replicated.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Node.CloneNode"/>
        public override Node CloneNode(bool deep)
        {

            ElementImpl newnode = (ElementImpl) base.CloneNode(deep);
            // Replicate NamedNodeMap rather than sharing it.
            if (attributes != null) {
                newnode.attributes = (AttributeMap) attributes.CloneMap(newnode);
            }
            return newnode;
        }

        // cloneNode(boolean):Node
        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// Retrieve baseURI
        /// </summary>
        public override string BaseURI
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                // Absolute base URI is computed according to
                // XML Base (http://www.w3.org/TR/xmlbase/#granularity)
                // 1. The base URI specified by an xml:base attribute on the element,
                // if one exists
                if (attributes != null) {
                    Attr attrNode = XMLBaseAttribute;
                    if (attrNode != null) {
                        string uri =  attrNode.NodeValue;
                        if (uri.Length != 0) {// attribute value is always empty string
                            try {
                                URI _uri = new URI(uri, true);
                                // If the URI is already absolute return it; otherwise it's relative and we need to resolve it.
                                if (_uri.IsAbsoluteURI) {
                                    return _uri.ToString();
                                }

                                // Make any parentURI into a URI object to use with the URI(URI, String) constructor
                                string parentBaseURI = (this.ownerNode != null) ? this.ownerNode.BaseURI : null;
                                if (parentBaseURI != null) {
                                    try {
                                        URI _parentBaseURI = new URI(parentBaseURI);
                                        _uri.Absolutize(_parentBaseURI);
                                        return _uri.ToString();
                                    }
                                    catch (LiquidTechnologies.Xerces.Util.URI.MalformedURIException) {
                                        // This should never happen: parent should have checked the URI and returned null if invalid.
                                        return null;
                                    }
                                }
                                // REVISIT: what should happen in this case?
                                return null;
                            }
                            catch (LiquidTechnologies.Xerces.Util.URI.MalformedURIException) {
                                return null;
                            }
                        }
                    }
                }

                // 2.the base URI of the element's parent element within the
                // document or external entity, if one exists
                // 3. the base URI of the document entity or external entity
                // containing the element

                // ownerNode serves as a parent or as document
                return (this.ownerNode != null) ? this.ownerNode.BaseURI : null;
            }
        }

        //getBaseURI
        /// <summary>
        /// NON-DOM
        /// Returns the xml:base attribute.
        /// </summary>
        protected internal virtual Attr XMLBaseAttribute
        {
            get
            {
                return (Attr) attributes.GetNamedItem("xml:base");
            }
        }

        // getXMLBaseAttribute():Attr
        /// <summary>
        /// NON-DOM
        /// set the ownerDocument of this node, its children, and its attributes
        /// </summary>
        protected internal override void SetOwnerDocument(CoreDocumentImpl doc)
        {
            base.SetOwnerDocument(doc);
            if (attributes != null) {
                attributes.SetOwnerDocument(doc);
            }
        }

        //
        // Element methods
        //
        /// <summary>
        /// Look up a single Attribute by name. Returns the Attribute's
        /// string value, or an empty string (NOT null!) to indicate that the
        /// name did not map to a currently defined attribute.
        ///
        /// Note: Attributes may contain complex node trees. This method
        /// returns the "flattened" string obtained from Attribute.getValue().
        /// If you need the structure information, see getAttributeNode().
        ///
        /// </summary>
        /// <param name="name">the name of the attribute to retrieve</param>
        /// <returns>the attribute value or an empty string</returns>
        public virtual string GetAttribute(string name)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (attributes == null) {
                return "";
            }
            Attr attr = (Attr)(attributes.GetNamedItem(name));
            return (attr == null) ? "" : attr.Value;
        }

        // getAttribute(String):String
        /// <summary>
        /// Look up a single Attribute by name. Returns the Attribute Node,
        /// so its complete child tree is available. This could be important in
        /// XML, where the string rendering may not be sufficient information.
        ///
        /// If no matching attribute is available, returns null.
        ///
        /// </summary>
        /// <param name="name">the name of the attribute to retrieve</param>
        /// <returns>the attribute node or <c>null</c></returns>
        public virtual Attr GetAttributeNode(string name)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (attributes == null) {
                return null;
            }
            return (Attr)attributes.GetNamedItem(name);
        }

        // getAttributeNode(String):Attr
        /// <summary>
        /// Returns a NodeList of all descendent nodes (children,
        /// grandchildren, and so on) which are Elements and which have the
        /// specified tag name.
        ///
        /// Note: NodeList is a "live" view of the DOM. Its contents will
        /// change as the DOM changes, and alterations made to the NodeList
        /// will be reflected in the DOM.
        ///
        /// </summary>
        /// <param name="tagname">
        /// the type of element to gather. To obtain a list of
        /// all elements no matter what their names, use the wild-card tag
        /// name "*"
        /// </param>
        /// <seealso cref="DeepNodeListImpl"/>
        public virtual NodeList GetElementsByTagName(string tagname)
        {
            return new DeepNodeListImpl(this,tagname);
        }

        /// <summary>
        /// Returns the name of the Element. Note that Element.nodeName() is
        /// defined to also return the tag name.
        ///
        /// This is case-preserving in XML. HTML should uppercasify it on the
        /// way in.
        ///
        /// </summary>
        public virtual string TagName
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return name;
            }
        }

        /// <summary>
        /// In "normal form" (as read from a source file), there will never be two
        /// Text children in succession. But DOM users may create successive Text
        /// nodes in the course of manipulating the document. Normalize walks the
        /// sub-tree and merges adjacent Texts, as if the DOM had been written out
        /// and read back in again. This simplifies implementation of higher-level
        /// functions that may want to assume that the document is in standard form.
        ///
        /// To normalize a Document, normalize its top-level Element child.
        ///
        ///
        /// As of PR-DOM-Level-1-19980818, CDATA -- despite being a subclass of
        /// Text -- is considered "markup" and will _not_ be merged either with
        /// normal Text or with other CDATASections.
        ///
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
            ChildNode kid, next;
            for (kid = firstChild; kid != null; kid = next) {
                next = kid.nextSibling;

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

                // Otherwise it might be an Element, which is handled recursively
                else if (kid.NodeType == NodeConstants.ELEMENT_NODE) {
                    kid.Normalize();
                }
            }

            // We must also normalize all of the attributes
            if ( attributes!=null )
            {
                for( int i=0; i<attributes.Length; ++i )
                {
                    Node attr = attributes.Item(i);
                    attr.Normalize();
                }
            }

            // changed() will have occurred when the removeChild() was done,
            // so does not have to be reissued.

            IsNormalized = true;
        }

        // normalize()
        /// <summary>
        /// Remove the named attribute from this Element. If the removed
        /// Attribute has a default value, it is immediately replaced thereby.
        ///
        /// The default logic is actually implemented in NamedNodeMapImpl.
        /// PR-DOM-Level-1-19980818 doesn't fully address the DTD, so some
        /// of this behavior is likely to change in future versions. ?????
        ///
        ///
        /// Note that this call "succeeds" even if no attribute by this name
        /// existed -- unlike removeAttributeNode, which will throw a not-found
        /// exception in that case.
        ///
        /// </summary>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if the node is readonly.</exception>
        public virtual void RemoveAttribute(string name)
        {

            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (attributes == null) {
                return;
            }

            attributes.SafeRemoveNamedItem(name);
        }

        // removeAttribute(String)
        /// <summary>
        /// Remove the specified attribute/value pair. If the removed
        /// Attribute has a default value, it is immediately replaced.
        ///
        /// NOTE: Specifically removes THIS NODE -- not the node with this
        /// name, nor the node with these contents. If the specific Attribute
        /// object passed in is not stored in this Element, we throw a
        /// DOMException.  If you really want to remove an attribute by name,
        /// use removeAttribute().
        ///
        /// </summary>
        /// <returns>the Attribute object that was removed</returns>
        /// <exception cref="DOMException">NOT_FOUND_ERR if oldattr is not an attribute of this Element</exception>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if the node is readonly</exception>
        public virtual Attr RemoveAttributeNode(Attr oldAttr)
        {

            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (attributes == null) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }
            return (Attr) attributes.RemoveItem(oldAttr, true);
        }

        // removeAttributeNode(Attr):Attr
        /// <summary>
        /// Add a new name/value pair, or replace the value of the existing
        /// attribute having that name.
        ///
        /// Note: this method supports only the simplest kind of Attribute,
        /// one whose value is a string contained in a single Text node.
        /// If you want to assert a more complex value (which XML permits,
        /// though HTML doesn't), see setAttributeNode().
        ///
        ///
        /// The attribute is created with specified=true, meaning it's an
        /// explicit value rather than inherited from the DTD as a default.
        /// Again, setAttributeNode can be used to achieve other results.
        ///
        /// </summary>
        /// <exception cref="DOMException">
        /// INVALID_NAME_ERR if the name is not acceptable
        /// (Attribute factory will do that test for us.)
        /// </exception>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if the node is readonly</exception>
        public virtual void SetAttribute(string name, string value)
        {

            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "NO_MODIFICATION_ALLOWED_ERR",
                        null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            Attr newAttr = GetAttributeNode(name);
            if (newAttr == null) {
                newAttr = OwnerDocument.CreateAttribute(name);

                if (attributes == null) {
                    attributes = new AttributeMap(this, null);
                }

                newAttr.NodeValue = value;
                attributes.SetNamedItem(newAttr);
            }
            else {
                newAttr.NodeValue = value;
            }
        }

        // setAttribute(String,String)
        /// <summary>
        /// Add a new attribute/value pair, or replace the value of the
        /// existing attribute with that name.
        ///
        /// This method allows you to add an Attribute that has already been
        /// constructed, and hence avoids the limitations of the simple
        /// setAttribute() call. It can handle attribute values that have
        /// arbitrarily complex tree structure -- in particular, those which
        /// had entity references mixed into their text.
        ///
        /// </summary>
        /// <exception cref="DOMException">
        /// INUSE_ATTRIBUTE_ERR if the Attribute object
        /// has already been assigned to another Element
        /// </exception>
        public virtual Attr SetAttributeNode(Attr newAttr)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(
                                         DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                         msg);
                }

                if (newAttr.OwnerDocument != ownerDocument) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
            }

            if (attributes == null) {
                attributes = new AttributeMap(this, null);
            }
            // This will throw INUSE if necessary
            return (Attr) attributes.SetNamedItem(newAttr);
        }

        // setAttributeNode(Attr):Attr
        
        //
        // DOM2: Namespace methods
        //
        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Retrieves an attribute value by local name and namespace URI.
        ///
        /// </summary>
        /// <param name="namespaceURI">the namespace URI of the attribute to retrieve</param>
        /// <param name="localName">the local name of the attribute to retrieve</param>
        /// <returns>
        /// String      the Attr value as a string, or an empty string if
        ///                     that attribute does not have a specified or default value
        /// </returns>
        public virtual string GetAttributeNS(string namespaceURI, string localName)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (attributes == null) {
                return "";
            }

            Attr attr = (Attr)(attributes.GetNamedItemNS(namespaceURI, localName));
            return (attr == null) ? "" : attr.Value;
        }

        // getAttributeNS(String,String):String
        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        ///  Adds a new attribute.
        ///  If the given namespaceURI is null or an empty string and the
        ///  qualifiedName has a prefix that is "xml", the new attribute is bound to
        ///  the predefined namespace "http://www.w3.org/XML/1998/namespace"
        ///  [Namespaces].  If an attribute with the same local name and namespace
        ///  URI is already present on the element, its prefix is changed to be the
        ///  prefix part of the qualifiedName, and its value is changed to be the
        ///  value parameter. This value is a simple string, it is not parsed as it
        ///  is being set. So any markup (such as syntax to be recognized as an
        ///  entity reference) is treated as literal text, and needs to be
        ///  appropriately escaped by the implementation when it is written out. In
        ///  order to assign an attribute value that contains entity references, the
        ///  user must create an Attr node plus any Text and EntityReference nodes,
        ///  build the appropriate subtree, and use setAttributeNodeNS or
        ///  setAttributeNode to assign it as the value of an attribute.
        ///
        /// </summary>
        /// <param name="namespaceURI">the namespace URI of the attribute to create or alter</param>
        /// <param name="qualifiedName">the qualified name of the attribute to create or alter</param>
        /// <param name="value">the value to set in string form</param>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified
        ///                          name contains an invalid character
        /// </exception>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if this
        ///                          node is readonly
        /// </exception>
        /// <exception cref="DOMException">
        /// NAMESPACE_ERR: Raised if the qualifiedName
        ///                          has a prefix that is "xml" and the namespaceURI
        ///                          is neither null nor an empty string nor
        ///                          "http://www.w3.org/XML/1998/namespace", or if
        ///                          the qualifiedName has a prefix that is "xmlns"
        ///                          but the namespaceURI is neither null nor an
        ///                          empty string, or if if the qualifiedName has a
        ///                          prefix different from "xml" and "xmlns" and the
        ///                          namespaceURI is null or an empty string
        /// </exception>
        public virtual void SetAttributeNS(string namespaceURI, string qualifiedName, string value)
        {
            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "NO_MODIFICATION_ALLOWED_ERR",
                        null);
                throw new DOMException(
                    DOMException.NO_MODIFICATION_ALLOWED_ERR,
                    msg);
            }
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            int index = qualifiedName.IndexOf(':');
            string prefix, localName;
            if (index < 0) {
                prefix = null;
                localName = qualifiedName;
            }
            else {
                prefix = qualifiedName.Substring(0, index);
                localName = qualifiedName.Substring(index + 1);
            }
            Attr newAttr = GetAttributeNodeNS(namespaceURI, localName);
            if (newAttr == null) {
                // REVISIT: this is not efficient, we are creating twice the same
                //          strings for prefix and localName.
                newAttr = OwnerDocument.CreateAttributeNS(
                        namespaceURI,
                        qualifiedName);
                if (attributes == null) {
                    attributes = new AttributeMap(this, null);
                }
                newAttr.NodeValue = value;
                attributes.SetNamedItemNS(newAttr);
            }
            else {
                if (newAttr is AttrNSImpl){
                    // change prefix and value
                    ((AttrNSImpl)newAttr).name= (prefix!=null)?(prefix+":"+localName):localName;
                }
                else {
                    // This case may happen if user calls:
                    //      elem.setAttribute("name", "value");
                    //      elem.setAttributeNS(null, "name", "value");
                    // This case is not defined by the DOM spec, we choose
                    // to create a new attribute in this case and remove an old one from the tree
                    // note this might cause events to be propagated or user data to be lost
                    newAttr = ((CoreDocumentImpl)OwnerDocument).CreateAttributeNS(namespaceURI, qualifiedName, localName);
                    attributes.SetNamedItemNS(newAttr);
                }

                newAttr.NodeValue = value;
            }
        }

        // setAttributeNS(String,String,String)
        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Removes an attribute by local name and namespace URI. If the removed
        /// attribute has a default value it is immediately replaced.
        /// The replacing attribute has the same namespace URI and local name,
        /// as well as the original prefix.
        ///
        /// </summary>
        /// <param name="namespaceURI">the namespace URI of the attribute to remove</param>
        /// <param name="localName">the local name of the attribute to remove</param>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly</exception>
        public virtual void RemoveAttributeNS(string namespaceURI, string localName)
        {

            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (attributes == null) {
                return;
            }

            attributes.SafeRemoveNamedItemNS(namespaceURI, localName);
        }

        // removeAttributeNS(String,String)
        /// <summary>Retrieves an Attr node by local name and namespace URI.</summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the attribute to
        ///                      retrieve.
        /// </param>
        /// <param name="localName">The local name of the attribute to retrieve.</param>
        /// <returns>
        /// Attr         The Attr node with the specified attribute
        ///                      local name and namespace
        ///                      URI or null if there is no such attribute.
        /// </returns>
        public virtual Attr GetAttributeNodeNS(string namespaceURI, string localName)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (attributes == null) {
                return null;
            }
            return (Attr)attributes.GetNamedItemNS(namespaceURI, localName);
        }

        // getAttributeNodeNS(String,String):Attr
        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Adds a new attribute. If an attribute with that local name and
        /// namespace URI is already present in the element, it is replaced
        /// by the new one.
        ///
        /// </summary>
        /// <param name="newAttr">
        /// The Attr node to add to the attribute list. When
        ///                  the Node has no namespaceURI, this method behaves
        ///                  like setAttributeNode.
        /// </param>
        /// <returns>
        /// Attr     If the newAttr attribute replaces an existing attribute
        ///                  with the same local name and namespace URI, the *
        ///                  previously existing Attr node is returned, otherwise
        ///                  null is returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR: Raised if newAttr
        ///                  was created from a different document than the one that
        ///                  created the element.
        /// </exception>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if
        ///                  this node is readonly.
        /// </exception>
        /// <exception cref="DOMException">
        /// INUSE_ATTRIBUTE_ERR: Raised if newAttr is
        ///                  already an attribute of another Element object. The
        ///                  DOM user must explicitly clone Attr nodes to re-use
        ///                  them in other elements.
        /// </exception>
        public virtual Attr SetAttributeNodeNS(Attr newAttr)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(
                                         DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                         msg);
                }
                if (newAttr.OwnerDocument != ownerDocument) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
            }

            if (attributes == null) {
                attributes = new AttributeMap(this, null);
            }
            // This will throw INUSE if necessary
            return (Attr) attributes.SetNamedItemNS(newAttr);
        }

        // setAttributeNodeNS(Attr):Attr
        /// <summary>NON-DOM: sets attribute node for this element</summary>
        protected internal virtual int SetXercesAttributeNode(Attr attr)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (attributes == null) {
                attributes = new AttributeMap(this, null);
            }
            return attributes.AddItem(attr);
        }

        /// <summary>NON-DOM: get inded of an attribute</summary>
        protected internal virtual int GetXercesAttribute(string namespaceURI, string localName)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (attributes == null) {
                return -1;
            }
            return attributes.GetNamedItemIndex(namespaceURI, localName);
        }

        /// <summary>Introduced in DOM Level 2.</summary>
        public override bool HasAttributes()
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            return (attributes != null && attributes.Length != 0);
        }

        /// <summary>Introduced in DOM Level 2.</summary>
        public virtual bool HasAttribute(string name)
        {
            return GetAttributeNode(name) != null;
        }

        /// <summary>Introduced in DOM Level 2.</summary>
        public virtual bool HasAttributeNS(string namespaceURI, string localName)
        {
            return GetAttributeNodeNS(namespaceURI, localName) != null;
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Returns a NodeList of all the Elements with a given local name and
        /// namespace URI in the order in which they would be encountered in a
        /// preorder traversal of the Document tree, starting from this node.
        ///
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the elements to match
        ///                     on. The special value "*" matches all
        ///                     namespaces. When it is null or an empty
        ///                     string, this method behaves like
        ///                     getElementsByTagName.
        /// </param>
        /// <param name="localName">
        /// The local name of the elements to match on.
        ///                     The special value "*" matches all local names.
        /// </param>
        /// <returns>
        /// NodeList    A new NodeList object containing all the matched
        ///                     Elements.
        /// </returns>
        public virtual NodeList GetElementsByTagNameNS(string namespaceURI, string localName)
        {
            return new DeepNodeListImpl(this, namespaceURI, localName);
        }

        /// <summary>
        /// DOM Level 3 WD- Experimental.
        /// Override inherited behavior from NodeImpl and ParentNode to check on
        /// attributes
        /// </summary>
        public override bool IsEqualNode(Node arg)
        {
            if (!base.IsEqualNode(arg)) {
                return false;
            }
            bool hasAttrs = HasAttributes();
            if (hasAttrs != ((Element) arg).HasAttributes()) {
                return false;
            }
            if (hasAttrs) {
                NamedNodeMap map1 = Attributes;
                NamedNodeMap map2 = ((Element) arg).Attributes;
                int len = map1.Length;
                if (len != map2.Length) {
                    return false;
                }
                for (int i = 0; i < len; i++) {
                    Node n1 = map1.Item(i);
                    if (n1.LocalName == null) { // DOM Level 1 Node
                        Node n2 = map2.GetNamedItem(n1.NodeName);
                        if (n2 == null || !((NodeImpl) n1).IsEqualNode(n2)) {
                            return false;
                        }
                    }
                    else {
                        Node n2 = map2.GetNamedItemNS(n1.NamespaceURI,
                                                      n1.LocalName);
                        if (n2 == null || !((NodeImpl) n1).IsEqualNode(n2)) {
                            return false;
                        }
                    }
                }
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

            bool hasAttrs = HasAttributes();
            if (hasAttrs != ((Element) arg).HasAttributes()) {
                return false;
            }

            if (hasAttrs) {
                NamedNodeMap map1 = Attributes;
                NamedNodeMap map2 = ((Element) arg).Attributes;

                int len = map1.Length;
                if (len != map2.Length) {
                    return false;
                }

                bool isNsDeclEqual = false;

                for (int i = 0; i < len; i++) {
                    Node n1 = map1.Item(i);
                    if (n1.LocalName == null) { // DOM Level 1 Node
                        Node n2 = map2.GetNamedItem(n1.NodeName);
                        if (n2 == null || !((NodeImpl) n1).IsEqualNode(n2)) {
                            return false;
                        }
                    }
                    else {
                        string nodeName1 = n1.NodeName;

                        if ((XMLConstants.XMLNS_ATTRIBUTE.Equals(nodeName1, StringComparison.Ordinal) ||
                                                              nodeName1.StartsWith(XMLConstants.XMLNS_ATTRIBUTE + ":", StringComparison.Ordinal)) &&
                                                              XMLConstants.XMLNS_ATTRIBUTE_NS_URI.Equals(n1.NamespaceURI, StringComparison.Ordinal)) {
                            // This is an XML namespace declaration within the first element.
                            // We check whether, there's a logically equal XML namespace
                            // declaration present within the second element.

                            // For two XML namespace declarations to be logically equal,
                            // the only requirement is to have their namespace uri's
                            // as equal.

                            // Few examples of logically equal XML namespace declarations
                            // are following:
                            // (xmlns="http://a", xmlns="http://a"),
                            // (xmlns="http://a", xmlns:a1="http://a"),
                            // (xmlns:a1="http://a", xmlns="http://a"),
                            // (xmlns:a1="http://a", xmlns:b1="http://a")

                            string nsDeclUri = n1.NodeValue;
                            int len2 = map2.Length;
                            for (int idx = 0; idx < len2; idx++) {
                               Node attrNode2 = map2.Item(idx);
                               string nodeName2 = attrNode2.NodeName;
                               string nsDeclUri2 = attrNode2.NodeValue;
                               string nsUri2 = attrNode2.NamespaceURI;
                               if (XMLConstants.XMLNS_ATTRIBUTE_NS_URI.Equals(nsUri2, StringComparison.Ordinal) &&
                                                             (XMLConstants.XMLNS_ATTRIBUTE.Equals(nodeName2, StringComparison.Ordinal) ||
                                                                   nodeName2.StartsWith(XMLConstants.XMLNS_ATTRIBUTE + ":", StringComparison.Ordinal)) &&
                                                                   nsDeclUri.Equals(nsDeclUri2, StringComparison.Ordinal)) {
                                   isNsDeclEqual = true;
                                   break;
                               }
                            }

                            if (isNsDeclEqual) {
                               continue;
                            }
                        }

                        Node n2 = map2.GetNamedItemNS(n1.NamespaceURI,
                                                      n1.LocalName);
                        if (n2 == null || !((NodeImpl) n1).IsEqualNodeWithQName(n2, collationUri)) {
                           return false;
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>DOM Level 3: register the given attribute node as an ID attribute</summary>
        public virtual void SetIdAttributeNode(Attr at, bool makeId)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(
                                         DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                         msg);
                }

                if (at.OwnerElement != this) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                }
            }
            ((AttrImpl) at).IsIdAttribute = makeId;
            if (!makeId) {
                ownerDocument.RemoveIdentifier(at.Value);
            }
            else {
                ownerDocument.PutIdentifier(at.Value, this);
            }
        }

        /// <summary>DOM Level 3: register the given attribute node as an ID attribute</summary>
        public virtual void SetIdAttribute(string name, bool makeId)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            Attr at = GetAttributeNode(name);

            if( at == null){
                string msg = DOMMessageFormatter.FormatMessage(
                                        DOMMessageFormatter.DOM_DOMAIN,
                                        "NOT_FOUND_ERR", null);
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }

            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(
                                         DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                         msg);
                }

                if (at.OwnerElement != this) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                }
            }

            ((AttrImpl) at).IsIdAttribute = makeId;
            if (!makeId) {
                ownerDocument.RemoveIdentifier(at.Value);
            }
            else {
                ownerDocument.PutIdentifier(at.Value, this);
            }
        }

        /// <summary>DOM Level 3: register the given attribute node as an ID attribute</summary>
        public virtual void SetIdAttributeNS(string namespaceURI, string localName, bool makeId)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            Attr at = GetAttributeNodeNS(namespaceURI, localName);

            if( at == null){
                string msg = DOMMessageFormatter.FormatMessage(
                                        DOMMessageFormatter.DOM_DOMAIN,
                                        "NOT_FOUND_ERR", null);
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }

            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(
                                         DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                         msg);
                }

                if (at.OwnerElement != this) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_FOUND_ERR", null);
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                }
            }
            ((AttrImpl) at).IsIdAttribute = makeId;
            if (!makeId) {
                ownerDocument.RemoveIdentifier(at.Value);
            }
            else {
                ownerDocument.PutIdentifier(at.Value, this);
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo.TypeName"/>
        public virtual string TypeName
        {
            get
            {
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo.TypeNamespace"/>
        public virtual string TypeNamespace
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Introduced in DOM Level 3.
        ///
        /// Checks if a type is derived from another by restriction. See:
        /// <a href="http://www.w3.org/TR/DOM-Level-3-Core/core.html#TypeInfo-isDerivedFrom">http://www.w3.org/TR/DOM-Level-3-Core/core.html#TypeInfo-isDerivedFrom</a>
        ///
        /// </summary>
        /// <param name="typeNamespaceArg">The namespace of the ancestor type declaration</param>
        /// <param name="typeNameArg">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">The derivation method</param>
        /// <returns>boolean True if the type is derived by restriction for the reference type</returns>
        public virtual bool IsDerivedFrom(string typeNamespaceArg, string typeNameArg, int derivationMethod)
        {

            return false;
        }

        /// <summary>Method getSchemaTypeInfo.</summary>
        /// <returns>TypeInfo</returns>
        public virtual TypeInfo SchemaTypeInfo
        {
            get
            {
                if(NeedsSyncData()) {
                    SynchronizeData();
                }
                return this;
            }
        }

        //
        // Public methods
        //
        /// <summary>NON-DOM: Subclassed to flip the attributes' readonly switch as well.</summary>
        /// <seealso cref="NodeImpl.SetReadOnly"/>
        public override void SetReadOnly(bool readOnly, bool deep)
        {
            base.SetReadOnly(readOnly,deep);
            if (attributes != null) {
                attributes.SetReadOnly(readOnly,true);
            }
        }

        //
        // Protected methods
        //
        /// <summary>Synchronizes the data (name and value) for fast nodes.</summary>
        protected internal override void SynchronizeData()
        {

            // no need to sync in the future
            NeedsSyncData(false);

            // we don't want to generate any event for this so turn them off
            bool orig = ownerDocument.MutationEvents;
            ownerDocument.MutationEvents = false;

            // attributes
            SetupDefaultAttributes();

            // set mutation events flag back to its original value
            ownerDocument.MutationEvents = orig;
        }

        // synchronizeData()
        
        // support for DOM Level 3 renameNode method
        // @param el The element from which to take the attributes
        internal virtual void MoveSpecifiedAttributes(ElementImpl el)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (el.HasAttributes()) {
                if (attributes == null) {
                    attributes = new AttributeMap(this, null);
                }
                attributes.MoveSpecifiedAttributes(el.attributes);
            }
        }

        /// <summary>Setup the default attributes.</summary>
        protected internal virtual void SetupDefaultAttributes()
        {
            NamedNodeMapImpl defaults = DefaultAttributes;
            if (defaults != null) {
                attributes = new AttributeMap(this, defaults);
            }
        }

        /// <summary>Reconcile default attributes.</summary>
        protected internal virtual void ReconcileDefaultAttributes()
        {
            if (attributes != null) {
                NamedNodeMapImpl defaults = DefaultAttributes;
                attributes.ReconcileDefaults(defaults);
            }
        }

        /// <summary>Get the default attributes.</summary>
        protected internal virtual NamedNodeMapImpl DefaultAttributes
        {
            get
            {

                DocumentTypeImpl doctype =
                    (DocumentTypeImpl) ownerDocument.Doctype;
                if (doctype == null) {
                    return null;
                }
                ElementDefinitionImpl eldef =
                    (ElementDefinitionImpl)doctype.Elements
                                                       .GetNamedItem(NodeName);
                if (eldef == null) {
                    return null;
                }
                return (NamedNodeMapImpl) eldef.Attributes;
            }
        }

        // getDefaultAttributes()
        
        //
        // ElementTraversal methods
        //
        public int ChildElementCount
        {
            get
            {
                int count = 0;
                Element child = FirstElementChild;
                while (child != null) {
                    ++count;
                    child = ((ElementImpl) child).NextElementSibling;
                }
                return count;
            }
        }

        // getChildElementCount():int
        public Element FirstElementChild
        {
            get
            {
                Node n = FirstChild;
                while (n != null) {
                    switch (n.NodeType) {
                        case NodeConstants.ELEMENT_NODE:
                            return (Element) n;
                        case NodeConstants.ENTITY_REFERENCE_NODE:
                            Element e = GetFirstElementChild(n);
                            if (e != null) {
                                return e;
                            }
                            break;
                    }
                    n = n.NextSibling;
                }
                return null;
            }
        }

        // getFirstElementChild():Element
        public Element LastElementChild
        {
            get
            {
                Node n = LastChild;
                while (n != null) {
                    switch (n.NodeType) {
                        case NodeConstants.ELEMENT_NODE:
                            return (Element) n;
                        case NodeConstants.ENTITY_REFERENCE_NODE:
                            Element e = GetLastElementChild(n);
                            if (e != null) {
                                return e;
                            }
                            break;
                    }
                    n = n.PreviousSibling;
                }
                return null;
            }
        }

        // getLastElementChild():Element
        public Element NextElementSibling
        {
            get
            {
                Node n = GetNextLogicalSibling(this);
                while (n != null) {
                    switch (n.NodeType) {
                        case NodeConstants.ELEMENT_NODE:
                            return (Element) n;
                        case NodeConstants.ENTITY_REFERENCE_NODE:
                            Element e = GetFirstElementChild(n);
                            if (e != null) {
                                return e;
                            }
                            break;
                    }
                    n = GetNextLogicalSibling(n);
                }
                return null;
            }
        }

        // getNextElementSibling():Element
        public Element PreviousElementSibling
        {
            get
            {
                Node n = GetPreviousLogicalSibling(this);
                while (n != null) {
                    switch (n.NodeType) {
                        case NodeConstants.ELEMENT_NODE:
                            return (Element) n;
                        case NodeConstants.ENTITY_REFERENCE_NODE:
                            Element e = GetLastElementChild(n);
                            if (e != null) {
                                return e;
                            }
                            break;
                    }
                    n = GetPreviousLogicalSibling(n);
                }
                return null;
            }
        }

        // getPreviousElementSibling():Element
        
        // Returns the first element node found from a
        // non-recursive in order traversal of the given node.
        private Element GetFirstElementChild(Node n)
        {
            Node top = n;
            while (n != null) {
                if (n.NodeType == NodeConstants.ELEMENT_NODE) {
                    return (Element) n;
                }
                Node next = n.FirstChild;
                while (next == null) {
                    if (top == n) {
                        break;
                    }
                    next = n.NextSibling;
                    if (next == null) {
                        n = n.ParentNode;
                        if (n == null || top == n) {
                            return null;
                        }
                    }
                }
                n = next;
            }
            return null;
        }

        // getFirstElementChild(Node):Element
        
        // Returns the first element node found from a
        // non-recursive reverse order traversal of the given node.
        private Element GetLastElementChild(Node n)
        {
            Node top = n;
            while (n != null) {
                if (n.NodeType == NodeConstants.ELEMENT_NODE) {
                    return (Element) n;
                }
                Node next = n.LastChild;
                while (next == null) {
                    if (top == n) {
                        break;
                    }
                    next = n.PreviousSibling;
                    if (next == null) {
                        n = n.ParentNode;
                        if (n == null || top == n) {
                            return null;
                        }
                    }
                }
                n = next;
            }
            return null;
        }

        // getLastElementChild(Node):Element
        
        // Returns the next logical sibling with respect to the given node.
        private Node GetNextLogicalSibling(Node n)
        {
            Node next = n.NextSibling;
            // If "n" has no following sibling and its parent is an entity reference node we
            // need to continue the search through the following siblings of the entity
            // reference as these are logically siblings of the given node.
            if (next == null) {
                Node parent = n.ParentNode;
                while (parent != null && parent.NodeType == NodeConstants.ENTITY_REFERENCE_NODE) {
                    next = parent.NextSibling;
                    if (next != null) {
                        break;
                    }
                    parent = parent.ParentNode;
                }
            }
            return next;
        }

        // getNextLogicalSibling(Node):Node
        
        // Returns the previous logical sibling with respect to the given node.
        private Node GetPreviousLogicalSibling(Node n)
        {
            Node prev = n.PreviousSibling;
            // If "n" has no previous sibling and its parent is an entity reference node we
            // need to continue the search through the previous siblings of the entity
            // reference as these are logically siblings of the given node.
            if (prev == null) {
                Node parent = n.ParentNode;
                while (parent != null && parent.NodeType == NodeConstants.ENTITY_REFERENCE_NODE) {
                    prev = parent.PreviousSibling;
                    if (prev != null) {
                        break;
                    }
                    parent = parent.ParentNode;
                }
            }
            return prev;
        }

        // getPreviousLogicalSibling(Node):Node
    }
}
