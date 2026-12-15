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
// (org/apache/xerces/dom/CoreDocumentImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Events;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// The Document interface represents the entire HTML or XML document.
    /// Conceptually, it is the root of the document tree, and provides the
    /// primary access to the document's data.
    ///
    /// Since elements, text nodes, comments, processing instructions,
    /// etc. cannot exist outside the context of a Document, the Document
    /// interface also contains the factory methods needed to create these
    /// objects. The Node objects created have a ownerDocument attribute
    /// which associates them with the Document within whose context they
    /// were created.
    ///
    ///
    /// The CoreDocumentImpl class only implements the DOM Core. Additional modules
    /// are supported by the more complete DocumentImpl subclass.
    ///
    ///
    /// <b>Note:</b> When any node in the document is serialized, the
    /// entire document is serialized along with it.
    ///
    /// </summary>
    public class CoreDocumentImpl : ParentNode, Document
    {
        //
        // Data
        //
        
        // document information
        /// <summary>Document type.</summary>
        protected internal DocumentTypeImpl docType;

        /// <summary>Document element.</summary>
        protected internal ElementImpl docElement;

        /// <summary>NodeListCache free list</summary>
        internal NodeListCache fFreeNLCache;

        /// <summary>Experimental DOM Level 3 feature: Document encoding</summary>
        protected internal string encoding;

        /// <summary>Experimental DOM Level 3 feature: Document actualEncoding</summary>
        protected internal string actualEncoding;

        /// <summary>Experimental DOM Level 3 feature: Document version</summary>
        protected internal string version;

        /// <summary>Experimental DOM Level 3 feature: Document standalone</summary>
        protected internal bool standalone;

        /// <summary>Experimental DOM Level 3 feature: documentURI</summary>
        protected internal string fDocumentURI;

        /// <summary>Table for user data attached to this document nodes.</summary>
        protected internal JavaWeakHashMap<Node, object> userData;

        // serialized as Hashtable
        /// <summary>Identifiers.</summary>
        protected internal Hashtable identifiers;

        // DOM Level 3: normalizeDocument
        internal DOMNormalizer domNormalizer = null;

        internal DOMConfigurationImpl fConfiguration = null;

        // support of XPath API
        internal object fXPathEvaluator = null;

        /// <summary>Table for quick check of child insertion.</summary>
        private static readonly int[] kidOK;

        /// <summary>
        /// Number of alterations made to this document since its creation.
        /// Serves as a "dirty bit" so that live objects such as NodeList can
        /// recognize when an alteration has been made and discard its cached
        /// state information.
        ///
        /// Any method that alters the tree structure MUST cause or be
        /// accompanied by a call to changed(), to inform it that any outstanding
        /// NodeLists may have to be updated.
        ///
        /// (Required because NodeList is simultaneously "live" and integer-
        /// indexed -- a bad decision in the DOM's design.)
        ///
        /// Note that changes which do not affect the tree's structure -- changing
        /// the node's name, for example -- do _not_ have to call changed().
        ///
        /// Alternative implementation would be to use a cryptographic
        /// Digest value rather than a count. This would have the advantage that
        /// "harmless" changes (those producing equal() trees) would not force
        /// NodeList to resynchronize. Disadvantage is that it's slightly more prone
        /// to "false negatives", though that's the difference between "wildly
        /// unlikely" and "absurdly unlikely". IF we start maintaining digests,
        /// we should consider taking advantage of them.
        ///
        /// Note: This used to be done a node basis, so that we knew what
        /// subtree changed. But since only DeepNodeList really use this today,
        /// the gain appears to be really small compared to the cost of having
        /// an int on every (parent) node plus having to walk up the tree all the
        /// way to the root to mark the branch as changed everytime a node is
        /// changed.
        /// So we now have a single counter global to the document. It means that
        /// some objects may flush their cache more often than necessary, but this
        /// makes nodes smaller and only the document needs to be marked as changed.
        /// </summary>
        protected internal int changes = 0;

        // experimental
        /// <summary>Allow grammar access.</summary>
        protected internal bool allowGrammarAccess;

        /// <summary>Bypass error checking.</summary>
        protected internal bool errorChecking = true;

        //Did version change at any point when the document was created ?
        //this field helps us to optimize when normalizingDocument.
        protected internal bool xmlVersionChanged = false;

        // Document number.   Documents are ordered across the implementation using
        // positive integer values.  Documents are assigned numbers on demand.
        /// <summary>The following are required for compareDocumentPosition</summary>
        private int documentNumber = 0;

        // Node counter and table.  Used to assign numbers to nodes for this
        // document.  Node number values are negative integers.  Nodes are
        // assigned numbers on demand.
        private int nodeCounter = 0;

        private JavaWeakHashMap<Node, object> nodeTable;

        // serialized as Hashtable
        private bool xml11Version = false;

        //by default 1.0
        //
        // Static initialization
        //
        static CoreDocumentImpl()
        {

            kidOK = new int[13];

            kidOK[DOCUMENT_NODE] =
            1 << ELEMENT_NODE | 1 << PROCESSING_INSTRUCTION_NODE |
            1 << COMMENT_NODE | 1 << DOCUMENT_TYPE_NODE;

            kidOK[DOCUMENT_FRAGMENT_NODE] =
            kidOK[ENTITY_NODE] =
            kidOK[ENTITY_REFERENCE_NODE] =
            kidOK[ELEMENT_NODE] =
            1 << ELEMENT_NODE | 1 << PROCESSING_INSTRUCTION_NODE |
            1 << COMMENT_NODE | 1 << TEXT_NODE |
            1 << CDATA_SECTION_NODE | 1 << ENTITY_REFERENCE_NODE ;


            kidOK[ATTRIBUTE_NODE] =
            1 << TEXT_NODE | 1 << ENTITY_REFERENCE_NODE;

            kidOK[DOCUMENT_TYPE_NODE] =
            kidOK[PROCESSING_INSTRUCTION_NODE] =
            kidOK[COMMENT_NODE] =
            kidOK[TEXT_NODE] =
            kidOK[CDATA_SECTION_NODE] =
            kidOK[NOTATION_NODE] =
            0;
        }

        // static
        
        //
        // Constructors
        //
        /// <summary>
        /// NON-DOM: Actually creating a Document is outside the DOM's spec,
        /// since it has to operate in terms of a particular implementation.
        /// </summary>
        public CoreDocumentImpl() : this(false)
        {
        }

        /// <summary>Constructor.</summary>
        public CoreDocumentImpl(bool grammarAccess) : base(null)
        {

            ownerDocument = this;
            allowGrammarAccess = grammarAccess;
        }

        /// <summary>
        /// For DOM2 support.
        /// The createDocument factory method is in DOMImplementation.
        /// </summary>
        public CoreDocumentImpl(DocumentType doctype) : this(doctype, false)
        {
        }

        /// <summary>For DOM2 support.</summary>
        public CoreDocumentImpl(DocumentType doctype, bool grammarAccess) : this(grammarAccess)
        {

            if (doctype != null) {
                DocumentTypeImpl doctypeImpl;
                try {
                    doctypeImpl = (DocumentTypeImpl) doctype;
                } catch (InvalidCastException) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                    throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
                }
                doctypeImpl.ownerDocument = this;
                AppendChild(doctype);
            }
        }

        //
        // Node methods
        //
        
        // even though ownerDocument refers to this in this implementation
        // the DOM Level 2 spec says it must be null, so make it appear so
        /// <summary>Find the Document that this Node belongs to</summary>
        /// <returns>CoreDocumentImpl will always return <c>null</c></returns>
        public sealed override Document OwnerDocument
        {
            get
            {
                return null;
            }
        }

        /// <summary>Returns the node type.</summary>
        /// <returns>CoreDocumentImpl will always return <see cref="Node.DOCUMENT_NODE"/></returns>
        public override short NodeType
        {
            get
            {
                return NodeConstants.DOCUMENT_NODE;
            }
        }

        /// <summary>Returns the node name.</summary>
        /// <returns>CoreDocumentImpl will always return <c>"#document"</c></returns>
        public override string NodeName
        {
            get
            {
                return "#document";
            }
        }

        /// <summary>
        /// Deep-clone a document, including fixing ownerDoc for the cloned
        /// children. Note that this requires bypassing the WRONG_DOCUMENT_ERR
        /// protection. I've chosen to implement it by calling importNode
        /// which is DOM Level 2.
        /// </summary>
        /// <param name="deep">boolean, iff true replicate children</param>
        /// <returns>a clone of this <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Node"/></returns>
        public override Node CloneNode(bool deep)
        {

            CoreDocumentImpl newdoc = new CoreDocumentImpl();
            CallUserDataHandlers(this, newdoc, UserDataHandlerConstants.NODE_CLONED);
            CloneNode(newdoc, deep);

            return newdoc;
        }

        // cloneNode(boolean):Node
        /// <summary>internal method to share code with subclass.</summary>
        /// <param name="newdoc">a new CoreDocumentImpl instance</param>
        /// <param name="deep">boolean, iff true replicate children</param>
        protected internal virtual void CloneNode(CoreDocumentImpl newdoc, bool deep)
        {

            // clone the children by importing them
            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }

            if (deep) {
                // Copy children into new document.
                for (ChildNode kid = firstChild; kid != null;
                kid = kid.nextSibling) {
                    newdoc.AppendChild(newdoc.ImportNode(kid, true, true));
                }
            }

            // experimental
            newdoc.allowGrammarAccess = allowGrammarAccess;
            newdoc.errorChecking = errorChecking;
        }

        // cloneNode(CoreDocumentImpl,boolean):void
        /// <summary>
        /// Since a Document may contain at most one top-level Element child,
        /// and at most one DocumentType declaration, we need to subclass our
        /// add-children methods to implement this constraint.
        /// Since appendChild() is implemented as insertBefore(,null),
        /// altering the latter fixes both.
        ///
        /// While I'm doing so, I've taken advantage of the opportunity to
        /// cache documentElement and docType so we don't have to
        /// search for them.
        ///
        /// REVISIT: According to the spec it is not allowed to alter neither the
        /// document element nor the document type in any way
        /// </summary>
        public override Node InsertBefore(Node newChild, Node refChild)
        {

            // Only one such child permitted
            int type = newChild.NodeType;
            if (errorChecking) {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                if((type == NodeConstants.ELEMENT_NODE && docElement != null) ||
                (type == NodeConstants.DOCUMENT_TYPE_NODE && docType != null)) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null);
                    throw new DOMException(DOMException.HIERARCHY_REQUEST_ERR, msg);
                }
            }
            // Adopt orphan doctypes
            if (newChild.OwnerDocument == null &&
            newChild is DocumentTypeImpl) {
                ((DocumentTypeImpl) newChild).ownerDocument = this;
            }
            base.InsertBefore(newChild,refChild);

            // If insert succeeded, cache the kid appropriately
            if (type == NodeConstants.ELEMENT_NODE) {
                docElement = (ElementImpl)newChild;
            }
            else if (type == NodeConstants.DOCUMENT_TYPE_NODE) {
                docType = (DocumentTypeImpl)newChild;
            }

            return newChild;
        }

        // insertBefore(Node,Node):Node
        /// <summary>
        /// Since insertBefore caches the docElement (and, currently, docType),
        /// removeChild has to know how to undo the cache
        ///
        /// REVISIT: According to the spec it is not allowed to alter neither the
        /// document element nor the document type in any way
        /// </summary>
        public override Node RemoveChild(Node oldChild)
        {

            base.RemoveChild(oldChild);

            // If remove succeeded, un-cache the kid appropriately
            int type = oldChild.NodeType;
            if(type == NodeConstants.ELEMENT_NODE) {
                docElement = null;
            }
            else if (type == NodeConstants.DOCUMENT_TYPE_NODE) {
                docType = null;
            }

            return oldChild;
        }

        // removeChild(Node):Node
        /// <summary>
        /// Since we cache the docElement (and, currently, docType),
        /// replaceChild has to update the cache
        ///
        /// REVISIT: According to the spec it is not allowed to alter neither the
        /// document element nor the document type in any way
        /// </summary>
        public override Node ReplaceChild(Node newChild, Node oldChild)
        {

            // Adopt orphan doctypes
            if (newChild.OwnerDocument == null &&
            newChild is DocumentTypeImpl) {
                ((DocumentTypeImpl) newChild).ownerDocument = this;
            }

            if (errorChecking &&((docType != null &&
                oldChild.NodeType != NodeConstants.DOCUMENT_TYPE_NODE &&
                newChild.NodeType == NodeConstants.DOCUMENT_TYPE_NODE)
                || (docElement != null &&
                oldChild.NodeType != NodeConstants.ELEMENT_NODE &&
                newChild.NodeType == NodeConstants.ELEMENT_NODE))) {

                throw new DOMException(
                    DOMException.HIERARCHY_REQUEST_ERR,
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null));
            }
            base.ReplaceChild(newChild, oldChild);

            int type = oldChild.NodeType;
            if(type == NodeConstants.ELEMENT_NODE) {
                docElement = (ElementImpl)newChild;
            }
            else if (type == NodeConstants.DOCUMENT_TYPE_NODE) {
                docType = (DocumentTypeImpl)newChild;
            }
            return oldChild;
        }

        // replaceChild(Node,Node):Node
        
        /*
        * Get Node text content
        * @since DOM Level 3
        */
        public override string TextContent
        {
            get
            {
                return null;
            }
            set
            {
                // no-op
            }
        }

        public override object GetFeature(string feature, string version)
        {

            bool anyVersion = version == null || version.Length == 0;

            // if a plus sign "+" is prepended to any feature name, implementations
            // are considered in which the specified feature may not be directly
            // castable DOMImplementation.getFeature(feature, version). Without a
            // plus, only features whose interfaces are directly castable are
            // considered.
            if ((feature.EqualsIgnoreCase("+XPath"))
                && (anyVersion || version.Equals("3.0", StringComparison.Ordinal))) {

                // If an XPathEvaluator was created previously
                // return it otherwise create a new one.
                if (fXPathEvaluator != null) {
                    return fXPathEvaluator;
                }

                // PORT: Java loads org.apache.xpath.domapi.XPathEvaluatorImpl (Xalan) by reflection when
                // it is on the class path; there is no .NET implementation, so no evaluator is returned.
                return null;
            }
            return base.GetFeature(feature, version);
        }

        //
        // Document methods
        //
        
        // factory methods
        /// <summary>
        /// Factory method; creates an Attribute having this Document as its
        /// OwnerDoc.
        /// </summary>
        /// <param name="name">
        /// The name of the attribute. Note that the attribute's value is
        /// _not_ established at the factory; remember to set it!
        /// </param>
        /// <exception cref="DOMException">INVALID_NAME_ERR if the attribute name is not acceptable.</exception>
        public virtual Attr CreateAttribute(string name)
        {

            if (errorChecking && !IsXMLName(name,xml11Version)) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "INVALID_CHARACTER_ERR",
                        null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            return new AttrImpl(this, name);
        }

        // createAttribute(String):Attr
        /// <summary>
        /// Factory method; creates a CDATASection having this Document as
        /// its OwnerDoc.
        /// </summary>
        /// <param name="data">The initial contents of the CDATA</param>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR for HTML documents.
        ///         (HTML not yet implemented)
        /// </exception>
        public virtual CDATASection CreateCDATASection(string data)
        {
            return new CDATASectionImpl(this, data);
        }

        /// <summary>Factory method; creates a Comment having this Document as its OwnerDoc.</summary>
        /// <param name="data">the initial contents of the Comment</param>
        public virtual Comment CreateComment(string data)
        {
            return new CommentImpl(this, data);
        }

        /// <summary>
        /// Factory method; creates a DocumentFragment having this Document
        /// as its OwnerDoc.
        /// </summary>
        public virtual DocumentFragment CreateDocumentFragment()
        {
            return new DocumentFragmentImpl(this);
        }

        /// <summary>
        /// Factory method; creates an Element having this Document
        /// as its OwnerDoc.
        /// </summary>
        /// <param name="tagName">
        /// The name of the element type to instantiate. For
        /// XML, this is case-sensitive. For HTML, the tagName parameter may
        /// be provided in any case, but it must be mapped to the canonical
        /// uppercase form by the DOM implementation.
        /// </param>
        /// <exception cref="DOMException">INVALID_NAME_ERR if the tag name is not acceptable</exception>
        public virtual Element CreateElement(string tagName)
        {

            if (errorChecking && !IsXMLName(tagName,xml11Version)) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_CHARACTER_ERR", null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            return new ElementImpl(this, tagName);
        }

        // createElement(String):Element
        /// <summary>
        /// Factory method; creates an EntityReference having this Document
        /// as its OwnerDoc.
        /// </summary>
        /// <param name="name">The name of the Entity we wish to refer to</param>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR for HTML documents, where
        /// nonstandard entities are not permitted. (HTML not yet
        /// implemented.)
        /// </exception>
        public virtual EntityReference CreateEntityReference(string name)
        {

            if (errorChecking && !IsXMLName(name,xml11Version)) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_CHARACTER_ERR", null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            return new EntityReferenceImpl(this, name);
        }

        // createEntityReference(String):EntityReference
        /// <summary>
        /// Factory method; creates a ProcessingInstruction having this Document
        /// as its OwnerDoc.
        /// </summary>
        /// <param name="target">The target "processor channel"</param>
        /// <param name="data">Parameter string to be passed to the target.</param>
        /// <exception cref="DOMException">INVALID_NAME_ERR if the target name is not acceptable.</exception>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR for HTML documents.
        ///          (HTML not yet implemented.)
        /// </exception>
        public virtual ProcessingInstruction CreateProcessingInstruction(string target, string data)
        {

            if (errorChecking && !IsXMLName(target,xml11Version)) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_CHARACTER_ERR", null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            return new ProcessingInstructionImpl(this, target, data);
        }

        // createProcessingInstruction(String,String):ProcessingInstruction
        /// <summary>
        /// Factory method; creates a Text node having this Document as its
        /// OwnerDoc.
        /// </summary>
        /// <param name="data">The initial contents of the Text.</param>
        public virtual Text CreateTextNode(string data)
        {
            return new TextImpl(this, data);
        }

        // other document methods
        /// <summary>
        /// For XML, this provides access to the Document Type Definition.
        /// For HTML documents, and XML documents which don't specify a DTD,
        /// it will be null.
        /// </summary>
        public virtual DocumentType Doctype
        {
            get
            {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return docType;
            }
        }

        /// <summary>
        /// Convenience method, allowing direct access to the child node
        /// which is considered the root of the actual document content. For
        /// HTML, where it is legal to have more than one Element at the top
        /// level of the document, we pick the one with the tagName
        /// "HTML". For XML there should be only one top-level.
        ///
        /// (HTML not yet supported.)
        /// </summary>
        /// <returns>the root document element</returns>
        public virtual Element DocumentElement
        {
            get
            {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return docElement;
            }
        }

        /// <summary>
        /// Return a <em>live</em> collection of all descendent Elements (not just
        /// immediate children) having the specified tag name.
        /// </summary>
        /// <param name="tagname">
        /// The type of Element we want to gather. "*" will be
        /// taken as a wildcard, meaning "all elements in the document."
        /// </param>
        /// <seealso cref="DeepNodeListImpl"/>
        public virtual NodeList GetElementsByTagName(string tagname)
        {
            return new DeepNodeListImpl(this,tagname);
        }

        /// <summary>
        /// Retrieve information describing the abilities of this particular
        /// DOM implementation. Intended to support applications that may be
        /// using DOMs retrieved from several different sources, potentially
        /// with different underlying representations.
        /// </summary>
        public virtual DOMImplementation Implementation
        {
            get
            {
                // Currently implemented as a singleton, since it's hardcoded
                // information anyway.
                return CoreDOMImplementationImpl.GetDOMImplementation();
            }
        }

        /// <summary>Returns true if the DOM implementation performs error checking.</summary>
        /// <returns>true if the DOM implementation performs error checking</returns>
        public virtual bool ErrorChecking
        {
            get
            {
                return errorChecking;
            }
            // <summary>
            // Sets whether the DOM implementation performs error checking
            // upon operations. Turning off error checking only affects
            // the following DOM checks:
            // <ul>
            //   <li>Checking strings to make sure that all characters are legal XML characters
            //   <li>Hierarchy checking such as allowed children, checks for cycles, etc.
            // </ul>
            //
            // Turning off error checking does <em>not</em> turn off the
            // following checks:
            // <ul>
            //   <li>Read only checks
            //   <li>Checks related to DOM events
            // </ul>
            // </summary>
            // <param name="check">set to true to enable error checking</param>
            set
            {
                errorChecking = value;
            }
        }

        /*
        * DOM Level 3 WD - Experimental.
        */
        public virtual bool StrictErrorChecking
        {
            get
            {
                return errorChecking;
            }
            set
            {
                errorChecking = value;
            }
        }

        /// <summary>
        /// DOM Level 3 CR - Experimental. (Was getActualEncoding)
        ///
        /// An attribute specifying the encoding used for this document
        /// at the time of the parsing. This is <c>null</c> when
        /// it is not known, such as when the <c>Document</c> was
        /// created in memory.
        /// </summary>
        /// <returns>the input encoding</returns>
        public virtual string InputEncoding
        {
            get
            {
                return actualEncoding;
            }
            // <summary>
            // DOM Internal
            // (Was a DOM L3 Core WD public interface method setActualEncoding )
            //
            // An attribute specifying the actual encoding of this document. This is
            // <c>null</c> otherwise.
            // This attribute represents the property [character encoding scheme]
            // defined in .
            // </summary>
            // <param name="value">the input encoding</param>
            set
            {
                actualEncoding = value;
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// The encoding of this document (part of XML Declaration)
        /// </summary>
        /// <returns>the encoding of this document</returns>
        public virtual string XmlEncoding
        {
            get
            {
                return encoding;
            }
            // <summary>
            // DOM Internal
            // (Was a DOM L3 Core WD public interface method setXMLEncoding )
            //
            // An attribute specifying, as part of the XML declaration,
            // the encoding of this document. This is null when unspecified.
            // </summary>
            // <param name="value">the encoding of this document</param>
            set
            {
                encoding = value;
            }
        }

        /// <returns>the encoding of this document</returns>
        [Obsolete("This method is internal and only exists for compatibility with older applications. New applications should never call this method. Instead call <see cref=\"XmlEncoding\"/>")]
        public virtual string Encoding
        {
            get
            {
                return XmlEncoding;
            }
            // <param name="value">the encoding of this document</param>
            set
            {
                XmlEncoding = value;
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// The version of this document (part of XML Declaration)
        /// </summary>
        /// <returns>the version of this document, defaults to <strong>1.0</strong></returns>
        public virtual string XmlVersion
        {
            get
            {
                return (version == null)?"1.0":version;
            }
            // <summary>
            // DOM Level 3 CR - Experimental.
            // version - An attribute specifying, as part of the XML declaration,
            // the version number of this document.
            // </summary>
            // <param name="value">
            // the version number of this document
            //              (should be either <strong>1.0</strong> or <strong>1.1</strong>)
            // </param>
            set
            {
                if(value.Equals("1.0", StringComparison.Ordinal) || value.Equals("1.1", StringComparison.Ordinal)){
                    //we need to change the flag value only --
                    // when the version set is different than already set.
                    if(!XmlVersion.Equals(value, StringComparison.Ordinal)){
                        xmlVersionChanged = true ;
                        //change the normalization value back to false
                        IsNormalized = false;
                        version = value;
                    }
                }
                else{
                    //NOT_SUPPORTED_ERR: Raised if the vesion is set to a value that is not supported by
                    //this document
                    //we dont support any other XML version
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);

                }
                if((XmlVersion).Equals("1.1", StringComparison.Ordinal)){
                    xml11Version = true;
                }
                else{
                    xml11Version = false;
                }
            }
        }

        /// <returns>the version of this document, defaults to <strong>1.0</strong></returns>
        [Obsolete("This method is internal and only exists for compatibility with older applications. New applications should never call this method. Instead call <see cref=\"XmlVersion\"/>")]
        public virtual string Version
        {
            get
            {
                return XmlVersion;
            }
            // <param name="value">the version number of this document</param>
            set
            {
                XmlVersion = value;
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// standalone that specifies whether this document is standalone
        /// (part of XML Declaration)
        /// </summary>
        /// <returns>true if this document is standalone</returns>
        public virtual bool XmlStandalone
        {
            get
            {
                return standalone;
            }
            // <summary>
            // DOM Level 3 CR - Experimental.
            //
            // Xml Standalone - An attribute specifying, as part of the XML declaration,
            // whether this document is standalone
            // </summary>
            // <param name="value">set to true to specify that this document is standalone</param>
            // <exception cref="DOMException">
            // NOT_SUPPORTED_ERR: Raised if this document does not
            // support the "XML" feature.
            // </exception>
            set
            {
                standalone = value;
            }
        }

        /// <returns>true if this document is standalone</returns>
        [Obsolete("This method is internal and only exists for compatibility with older applications. New applications should never call this method. Instead call <see cref=\"XmlStandalone\"/>")]
        public virtual bool Standalone
        {
            get
            {
                return XmlStandalone;
            }
            // <param name="value">set to true to specify that this document is standalone</param>
            set
            {
                XmlStandalone = value;
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// The location of the document or <c>null</c> if undefined.
        /// Beware that when the <c>Document</c> supports the feature
        /// "HTML" , the href attribute of the HTML BASE element takes precedence
        /// over this attribute.
        /// </summary>
        public virtual string DocumentURI
        {
            get
            {
                return fDocumentURI;
            }
            // <summary>DOM Level 3 WD - Experimental.</summary>
            set
            {
                fDocumentURI = value;
            }
        }

        /// <summary>
        /// NON-DOM
        /// Used by DOM Level 3 WD <see cref="RenameNode(Node,">String, String)</see>.
        ///
        /// Some DOM implementations do not allow nodes to be renamed and require
        /// creating new elements.
        /// In this case this method should be overwritten.
        ///
        /// </summary>
        /// <param name="newNamespaceURI">the new namespace URI</param>
        /// <param name="newNodeName">the new noe name</param>
        /// <param name="el">a <see cref="ElementImpl"/> to check</param>
        /// <returns>true if the given element can be renamed, false, if it must be replaced</returns>
        protected internal virtual bool CanRenameElements(string newNamespaceURI, string newNodeName, ElementImpl el)
        {
            return true;
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// Renaming node
        /// </summary>
        /// <param name="n">the node to rename</param>
        /// <param name="namespaceURI">the new namespace URI</param>
        /// <param name="name">the new noe name</param>
        /// <returns>the renamed node. This is either the specified node or the new node that was created to replace the specified node.</returns>
        public virtual Node RenameNode(Node n, string namespaceURI, string name)
        {

            if (errorChecking && n.OwnerDocument != this && n != this) {
                string msg = DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
            }
            switch (n.NodeType) {
                case ELEMENT_NODE: {
                    ElementImpl el = (ElementImpl) n;
                    if (el is ElementNSImpl) {
                        if (CanRenameElements(namespaceURI, name, el)) {
                            ((ElementNSImpl) el).Rename(namespaceURI, name);
                            // fire user data NODE_RENAMED event
                            CallUserDataHandlers(el, null, UserDataHandlerConstants.NODE_RENAMED);
                        }
                        else {
                            el = ReplaceRenameElement(el, namespaceURI, name);
                        }
                    }
                    else {
                        if (namespaceURI == null && CanRenameElements(null, name, el)) {
                            el.Rename(name);
                            // fire user data NODE_RENAMED event
                            CallUserDataHandlers(el, null, UserDataHandlerConstants.NODE_RENAMED);
                        }
                        else {
                            el = ReplaceRenameElement(el, namespaceURI, name);
                        }
                    }
                    // fire ElementNameChanged event
                    RenamedElement((Element) n, el);
                    return el;
                }
                case ATTRIBUTE_NODE: {
                    AttrImpl at = (AttrImpl) n;

                    // detach attr from element
                    Element el = at.OwnerElement;
                    if (el != null) {
                        el.RemoveAttributeNode(at);
                    }
                    if (n is AttrNSImpl) {
                        ((AttrNSImpl) at).Rename(namespaceURI, name);
                        // reattach attr to element
                        if (el != null) {
                            el.SetAttributeNodeNS(at);
                        }

                        // fire user data NODE_RENAMED event
                        CallUserDataHandlers(at, null, UserDataHandlerConstants.NODE_RENAMED);
                    }
                    else {
                        if (namespaceURI == null) {
                            at.Rename(name);
                            // reattach attr to element
                            if (el != null) {
                                el.SetAttributeNode(at);
                            }

                            // fire user data NODE_RENAMED event
                            CallUserDataHandlers(at, null, UserDataHandlerConstants.NODE_RENAMED);
                        }
                        else {
                            // we need to create a new object
                            AttrNSImpl nat = (AttrNSImpl) CreateAttributeNS(namespaceURI, name);

                            // register event listeners on new node
                            CopyEventListeners(at, nat);

                            // remove user data from old node
                            Hashtable data = RemoveUserDataTable(at);

                            // move children to new node
                            Node child = at.FirstChild;
                            while (child != null) {
                                at.RemoveChild(child);
                                nat.AppendChild(child);
                                child = at.FirstChild;
                            }

                            // attach user data to new node
                            SetUserDataTable(nat, data);

                            // and fire user data NODE_RENAMED event
                            CallUserDataHandlers(at, nat, UserDataHandlerConstants.NODE_RENAMED);

                            // reattach attr to element
                            if (el != null) {
                                el.SetAttributeNode(nat);
                            }
                            at = nat;
                        }
                    }
                    // fire AttributeNameChanged event
                    RenamedAttrNode((Attr) n, at);

                    return at;
                }
                default: {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
            }
        }

        private ElementImpl ReplaceRenameElement(ElementImpl el, string namespaceURI, string name)
        {

            // we need to create a new object
            ElementNSImpl nel = (ElementNSImpl)CreateElementNS(namespaceURI, name);

            // register event listeners on new node
            CopyEventListeners(el, nel);

            // remove user data from old node
            Hashtable data = userData == null ? null : (Hashtable) userData.Remove(el);

            // remove old node from parent if any
            Node parent = el.ParentNode;
            Node nextSib = el.NextSibling;
            if (parent != null) {
                parent.RemoveChild(el);
            }
            // move children to new node
            Node child = el.FirstChild;
            while (child != null) {
                el.RemoveChild(child);
                nel.AppendChild(child);
                child = el.FirstChild;
            }
            // move specified attributes to new node
            nel.MoveSpecifiedAttributes(el);

            // insert new node where old one was
            if (parent != null) {
                parent.InsertBefore(nel, nextSib);
            }

            // attach user data to the replacement after insertion, then notify its handlers
            if (data != null) {
                Hashtable replacementData = nel.GetUserDataRecord();
                if (replacementData == null) {
                    SetUserDataTable(nel, data);
                } else {
                    // Insertion listeners can attach their own user data.
                    replacementData.PutAll(data);
                }
                CallUserDataHandlers(el, nel, UserDataHandlerConstants.NODE_RENAMED, data);
            }
            return nel;
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental
        ///  Normalize document.
        /// </summary>
        public virtual void NormalizeDocument()
        {
            // No need to normalize if already normalized.
            if (IsNormalized && !IsNormalizeDocRequired) {
                return;
            }
            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }

            if (domNormalizer == null) {
                domNormalizer = new DOMNormalizer();
            }

            if (fConfiguration == null) {
                fConfiguration =  new DOMConfigurationImpl();
            }
            else {
                fConfiguration.Reset();
            }

            domNormalizer.NormalizeDocument(this, fConfiguration);
            IsNormalized = true;
            //set the XMLversion changed value to false -- once we have finished
            //doing normalization
            xmlVersionChanged = false ;
        }

        /// <summary>
        /// DOM Level 3 CR - Experimental
        ///
        /// The configuration used when <see cref="Document.NormalizeDocument"/> is invoked.
        /// </summary>
        public virtual DOMConfiguration DomConfig
        {
            get
            {
                if (fConfiguration == null) {
                    fConfiguration = new DOMConfigurationImpl();
                }
                return fConfiguration;
            }
        }

        /// <summary>
        /// Returns the absolute base URI of this node or null if the implementation
        /// wasn't able to obtain an absolute URI. Note: If the URI is malformed, a
        /// null is returned.
        /// </summary>
        /// <returns>The absolute base URI of this node or null.</returns>
        public override string BaseURI
        {
            get
            {
                if (fDocumentURI != null && fDocumentURI.Length != 0 ) {// attribute value is always empty string
                    try {
                        return new URI(fDocumentURI).ToString();
                    }
                    catch (LiquidTechnologies.Xerces.Util.URI.MalformedURIException){
                        // REVISIT: what should happen in this case?
                        return null;
                    }
                }
                return fDocumentURI;
            }
        }

        //
        // DOM L3 LS
        //
        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// Indicates whether the method load should be synchronous or
        /// asynchronous. When the async attribute is set to <c>true</c>
        /// the load method returns control to the caller before the document has
        /// completed loading. The default value of this property is
        /// <c>false</c>.
        /// Setting the value of this attribute might throw NOT_SUPPORTED_ERR
        /// if the implementation doesn't support the mode the attribute is being
        /// set to. Should the DOM spec define the default value of this
        /// property? What if implementing both async and sync IO is impractical
        /// in some systems?  2001-09-14. default is <c>false</c> but we
        /// need to check with Mozilla and IE.
        /// </summary>
        /// <returns>
        /// true if the <see cref="Load"/> method should be asynchronous, defaults to false. Note that
        /// this implementation will always return false
        /// </returns>
        public virtual bool Async
        {
            get
            {
                return false;
            }
            // <summary>
            // DOM Level 3 WD - Experimental.
            // Indicates whether the method load should be synchronous or
            // asynchronous. When the async attribute is set to <c>true</c>
            // the load method returns control to the caller before the document has
            // completed loading. The default value of this property is
            // <c>false</c>.
            // Setting the value of this attribute might throw NOT_SUPPORTED_ERR
            // if the implementation doesn't support the mode the attribute is being
            // set to. Should the DOM spec define the default value of this
            // property? What if implementing both async and sync IO is impractical
            // in some systems?  2001-09-14. default is <c>false</c> but we
            // need to check with Mozilla and IE.
            // </summary>
            // <param name="async">set to true for <see cref="Load"/> to be asynchronous, defaults to false</param>
            set
            {
                if (value) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// If the document is currently being loaded as a result of the method
        /// <c>load</c> being invoked the loading and parsing is
        /// immediately aborted. The possibly partial result of parsing the
        /// document is discarded and the document is cleared.
        /// </summary>
        public virtual void Abort()
        {
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        ///
        /// Replaces the content of the document with the result of parsing the
        /// given URI. Invoking this method will either block the caller or
        /// return to the caller immediately depending on the value of the async
        /// attribute. Once the document is fully loaded a "load" event (as
        /// defined in [<a href='http://www.w3.org/TR/2003/WD-DOM-Level-3-Events-20030331'>DOM Level 3 Events</a>]
        /// , except that the <c>Event.targetNode</c> will be the document,
        /// not an element) will be dispatched on the document. If an error
        /// occurs, an implementation dependent "error" event will be dispatched
        /// on the document. If this method is called on a document that is
        /// currently loading, the current load is interrupted and the new URI
        /// load is initiated.
        /// When invoking this method the parameters used in the
        /// <c>DOMParser</c> interface are assumed to have their default
        /// values with the exception that the parameters <c>"entities"</c>
        /// , <c>"normalize-characters"</c>,
        /// <c>"check-character-normalization"</c> are set to
        /// <c>"false"</c>.
        /// The result of a call to this method is the same the result of a
        /// call to <c>DOMParser.parseWithContext</c> with an input stream
        /// referencing the URI that was passed to this call, the document as the
        /// context node, and the action <c>ACTION_REPLACE_CHILDREN</c>.
        /// </summary>
        /// <param name="uri">
        /// the URI reference for the XML file to be loaded. If this is
        ///  a relative URI, the base URI used by the implementation is
        ///  implementation dependent.
        /// </param>
        /// <returns>
        /// If async is set to <c>true</c> <c>load</c> returns
        ///   <c>true</c> if the document load was successfully initiated.
        ///   If an error occurred when initiating the document load,
        ///   <c>load</c> returns <c>false</c>.If async is set to
        ///   <c>false</c> <c>load</c> returns <c>true</c> if
        ///   the document was successfully loaded and parsed. If an error
        ///   occurred when either loading or parsing the URI, <c>load</c>
        ///   returns <c>false</c>.
        /// </returns>
        public virtual bool Load(string uri)
        {
            return false;
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// Replace the content of the document with the result of parsing the
        /// input string, this method is always synchronous.
        /// </summary>
        /// <param name="source">A string containing an XML document.</param>
        /// <returns>
        /// <c>true</c> if parsing the input string succeeded
        ///   without errors, otherwise <c>false</c>.
        /// </returns>
        public virtual bool LoadXML(string source)
        {
            return false;
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// Save the document or the given node and all its descendants to a string
        /// (i.e. serialize the document or node).
        /// The parameters used in the <see cref="LSSerializer"/> interface are
        /// assumed to have their default values when invoking this method.
        /// The result of a call to this method is the same the result of a
        /// call to <see cref="LSSerializer.WriteToString"/> with the document as
        /// the node to write.
        /// </summary>
        /// <param name="node">
        /// Specifies what to serialize, if this parameter is
        ///   <c>null</c> the whole document is serialized, if it's
        ///   non-null the given node is serialized.
        /// </param>
        /// <returns>the serialized document or <c>null</c> in case an error occurred</returns>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR: Raised if the node passed in
        /// as the node parameter is from another document.
        /// </exception>
        public virtual string SaveXML(Node node)
        {
            if ( errorChecking && node != null &&
                this != node.OwnerDocument ) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "WRONG_DOCUMENT_ERR", null);
                throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
            }
            DOMImplementationLS domImplLS = (DOMImplementationLS)DOMImplementationImpl.GetDOMImplementation();
            LSSerializer xmlWriter = domImplLS.CreateLSSerializer();
            if (node == null) {
                node = this;
            }
            return xmlWriter.WriteToString(node);
        }

        /// <summary>Returns true if the DOM implementation generates mutation events.</summary>
        internal virtual bool MutationEvents
        {
            get
            {
                // does nothing by default - overridden in subclass
                return false;
            }
            // <summary>
            // Sets whether the DOM implementation generates mutation events
            // upon operations.
            // </summary>
            set
            {
                // does nothing by default - overridden in subclass
            }
        }

        // non-DOM factory methods
        /// <summary>
        /// NON-DOM
        /// Factory method; creates a DocumentType having this Document
        /// as its OwnerDoc. (REC-DOM-Level-1-19981001 left the process of building
        /// DTD information unspecified.)
        /// </summary>
        /// <param name="qualifiedName">the qualified name of the document type</param>
        /// <param name="publicID">the document type public identifier</param>
        /// <param name="systemID">the document type system identifier</param>
        /// <returns>a new DocumentType which belongs to this document with the given qualifiedName, publicID, and systemID</returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR for HTML documents, where
        /// DTDs are not permitted. (HTML not yet implemented.)
        /// </exception>
        public virtual DocumentType CreateDocumentType(string qualifiedName, string publicID, string systemID)
        {

            return new DocumentTypeImpl(this, qualifiedName, publicID, systemID);
        }

        // createDocumentType(String):DocumentType
        /// <summary>
        /// NON-DOM
        /// Factory method; creates an Entity having this Document
        /// as its OwnerDoc. (REC-DOM-Level-1-19981001 left the process of building
        /// DTD information unspecified.)
        /// </summary>
        /// <param name="name">the name of the Entity we wish to provide a value for</param>
        /// <returns>a new Entity which belongs to this document with the given name</returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR for HTML documents, where
        /// nonstandard entities are not permitted. (HTML not yet implemented.)
        /// </exception>
        public virtual Entity CreateEntity(string name)
        {


            if (errorChecking && !IsXMLName(name,xml11Version)) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_CHARACTER_ERR", null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            return new EntityImpl(this, name);
        }

        // createEntity(String):Entity
        /// <summary>
        /// NON-DOM
        /// Factory method; creates a Notation having this Document
        /// as its OwnerDoc. (REC-DOM-Level-1-19981001 left the process of building
        /// DTD information unspecified.)
        /// </summary>
        /// <param name="name">the name of the Notation we wish to describe</param>
        /// <returns>a new notation which belongs to this document with the given name</returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR for HTML documents, where
        /// notations are not permitted. (HTML not yet implemented.)
        /// </exception>
        public virtual Notation CreateNotation(string name)
        {

            if (errorChecking && !IsXMLName(name,xml11Version)) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_CHARACTER_ERR", null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            return new NotationImpl(this, name);
        }

        // createNotation(String):Notation
        /// <summary>
        /// NON-DOM Factory method: creates an element definition. Element
        /// definitions hold default attribute values.
        /// </summary>
        /// <param name="name">the name for the new element definition</param>
        /// <returns>a new element definition which belongs to this document with the given name</returns>
        /// <exception cref="DOMException">INVALID_CHARACTER_ERR if the name is not an acceptable xml name</exception>
        public virtual ElementDefinitionImpl CreateElementDefinition(string name)
        {

            if (errorChecking && !IsXMLName(name,xml11Version)) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_CHARACTER_ERR", null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            return new ElementDefinitionImpl(this, name);
        }

        // createElementDefinition(String):ElementDefinitionImpl
        
        // other non-DOM methods
        /// <summary>NON-DOM: Get the number associated with this document. Used to order documents in the implementation.</summary>
        /// <returns>the node number for this node</returns>
        protected internal override int NodeNumber
        {
            get
            {
                if (documentNumber==0) {

                    CoreDOMImplementationImpl cd = (CoreDOMImplementationImpl)CoreDOMImplementationImpl.GetDOMImplementation();
                    documentNumber = cd.AssignDocumentNumber();
                }
                return documentNumber;
            }
        }

        /// <summary>
        /// NON-DOM: Get a number associated with a node created with respect to this document.
        /// Needed for compareDocumentPosition when nodes are disconnected. This is only used on demand.
        /// </summary>
        /// <param name="node">the Node to check</param>
        /// <returns>number associated with the node</returns>
        protected internal virtual int GetNodeNumber(Node node)
        {

            // Check if the node is already in the hash
            // If so, retrieve the node number
            // If not, assign a number to the node
            // Node numbers are negative, from -1 to -n
            int num;
            if (nodeTable == null) {
                nodeTable = new();
                num = --nodeCounter;
                nodeTable.Put(node, JavaInteger.ValueOf(num));
            }
            else {
                int? n = (int?)nodeTable.Get(node);
                if (n== null) {
                    num = --nodeCounter;
                    nodeTable.Put(node, JavaInteger.ValueOf(num));
                }
                else
                    num = n.Value;
            }
            return num;
        }

        /// <summary>
        /// Copies a node from another document to this document. The new nodes are
        /// created using this document's factory methods and are populated with the
        /// data from the source's accessor methods defined by the DOM interfaces.
        /// Its behavior is otherwise similar to that of cloneNode.
        ///
        /// According to the DOM specifications, document nodes cannot be imported
        /// and a NOT_SUPPORTED_ERR exception is thrown if attempted.
        /// </summary>
        public virtual Node ImportNode(Node source, bool deep)
        {
            return ImportNode(source, deep, false);
        }

        // importNode(Node,boolean):Node
        /// <summary>
        /// Overloaded implementation of DOM's importNode method. This method
        /// provides the core functionality for the public importNode and cloneNode
        /// methods.
        /// </summary>
        private Node ImportNode(Node source, bool deep, bool cloningDoc)
        {
            Node newnode=null;
            Hashtable userData = null;

            // Sigh. This doesn't work; too many nodes have private data that
            // would have to be manually tweaked. May be able to add local
            // shortcuts to each nodetype. Consider ?????
            // if(source instanceof NodeImpl &&
            //  !(source instanceof DocumentImpl))
            // {
            //  // Can't clone DocumentImpl since it invokes us...
            //  newnode=(NodeImpl)source.cloneNode(false);
            //  newnode.ownerDocument=this;
            // }
            // else
            if(source is NodeImpl)
                userData = ((NodeImpl)source).GetUserDataRecord();
            int type = source.NodeType;
            switch (type) {
                case ELEMENT_NODE: {
                    Element newElement;
                    bool domLevel20 = source.OwnerDocument.Implementation.HasFeature("XML", "2.0");
                    // Create element according to namespace support/qualification.
                    if(domLevel20 == false || source.LocalName == null)
                        newElement = CreateElement(source.NodeName);
                    else
                        newElement = CreateElementNS(source.NamespaceURI,
                        source.NodeName);

                    // Copy element's attributes, if any.
                    NamedNodeMap sourceAttrs = source.Attributes;
                    if (sourceAttrs != null) {
                        int length = sourceAttrs.Length;
                        for (int index = 0; index < length; index++) {
                            Attr attr = (Attr)sourceAttrs.Item(index);

                            // NOTE: this methods is used for both importingNode
                            // and cloning the document node. In case of the
                            // clonning default attributes should be copied.
                            // But for importNode defaults should be ignored.
                            if (attr.Specified || cloningDoc) {
                                Attr newAttr = (Attr)ImportNode(attr, true, cloningDoc);

                                // Attach attribute according to namespace
                                // support/qualification.
                                if (domLevel20 == false ||
                                attr.LocalName == null)
                                    newElement.SetAttributeNode(newAttr);
                                else
                                    newElement.SetAttributeNodeNS(newAttr);

                                if (cloningDoc && attr.IsId) {
                                    ((AttrImpl) newAttr).SetType("ID");
                                    newElement.SetIdAttributeNode(newAttr, true);
                                }
                            }
                        }
                    }

                    newnode = newElement;
                    break;
                }

                case ATTRIBUTE_NODE: {

                    if( source.OwnerDocument.Implementation.HasFeature("XML", "2.0") ){
                        if (source.LocalName == null) {
                            newnode = CreateAttribute(source.NodeName);
                        } else {
                            newnode = CreateAttributeNS(source.NamespaceURI,
                            source.NodeName);
                        }
                    }
                    else {
                        newnode = CreateAttribute(source.NodeName);
                    }
                    // if source is an AttrImpl from this very same implementation
                    // avoid creating the child nodes if possible
                    if (source is AttrImpl) {
                        AttrImpl attr = (AttrImpl) source;
                        if (attr.HasStringValue()) {
                            AttrImpl newattr = (AttrImpl) newnode;
                            newattr.Value = attr.Value;
                            deep = false;
                        }
                        else {
                            deep = true;
                        }
                    }
                    else {
                        // According to the DOM spec the kids carry the value.
                        // However, there are non compliant implementations out
                        // there that fail to do so. To avoid ending up with no
                        // value at all, in this case we simply copy the text value
                        // directly.
                        if (source.FirstChild == null) {
                            newnode.NodeValue = source.NodeValue;
                            deep = false;
                        } else {
                            deep = true;
                        }
                    }
                    break;
                }

                case TEXT_NODE: {
                    newnode = CreateTextNode(source.NodeValue);
                    break;
                }

                case CDATA_SECTION_NODE: {
                    newnode = CreateCDATASection(source.NodeValue);
                    break;
                }

                case ENTITY_REFERENCE_NODE: {
                    newnode = CreateEntityReference(source.NodeName);
                    // the subtree is created according to this doc by the method
                    // above, so avoid carrying over original subtree
                    deep = false;
                    break;
                }

                case ENTITY_NODE: {
                    Entity srcentity = (Entity)source;
                    EntityImpl newentity =
                    (EntityImpl)CreateEntity(source.NodeName);
                    newentity.PublicId = srcentity.PublicId;
                    newentity.SystemId = srcentity.SystemId;
                    newentity.NotationName = srcentity.NotationName;
                    // Kids carry additional value,
                    // allow deep import temporarily
                    newentity.IsReadOnly = false;
                    newnode = newentity;
                    break;
                }

                case PROCESSING_INSTRUCTION_NODE: {
                    newnode = CreateProcessingInstruction(source.NodeName,
                    source.NodeValue);
                    break;
                }

                case COMMENT_NODE: {
                    newnode = CreateComment(source.NodeValue);
                    break;
                }

                case DOCUMENT_TYPE_NODE: {
                    // unless this is used as part of cloning a Document
                    // forbid it for the sake of being compliant to the DOM spec
                    if (!cloningDoc) {
                        string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                        throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                    }
                    DocumentType srcdoctype = (DocumentType)source;
                    DocumentTypeImpl newdoctype = (DocumentTypeImpl)
                    CreateDocumentType(srcdoctype.NodeName,
                    srcdoctype.PublicId,
                    srcdoctype.SystemId);
                    newdoctype.InternalSubset = srcdoctype.InternalSubset;
                    // Values are on NamedNodeMaps
                    NamedNodeMap smap = srcdoctype.Entities;
                    NamedNodeMap tmap = newdoctype.Entities;
                    if(smap != null) {
                        for(int i = 0; i < smap.Length; i++) {
                            tmap.SetNamedItem(ImportNode(smap.Item(i), true, true));
                        }
                    }
                    smap = srcdoctype.Notations;
                    tmap = newdoctype.Notations;
                    if (smap != null) {
                        for(int i = 0; i < smap.Length; i++) {
                            tmap.SetNamedItem(ImportNode(smap.Item(i), true, true));
                        }
                    }

                    // NOTE: At this time, the DOM definition of DocumentType
                    // doesn't cover Elements and their Attributes. domimpl's
                    // extentions in that area will not be preserved, even if
                    // copying from domimpl to domimpl. We could special-case
                    // that here. Arguably we should. Consider. ?????
                    newnode = newdoctype;
                    break;
                }

                case DOCUMENT_FRAGMENT_NODE: {
                    newnode = CreateDocumentFragment();
                    // No name, kids carry value
                    break;
                }

                case NOTATION_NODE: {
                    Notation srcnotation = (Notation)source;
                    NotationImpl newnotation =
                    (NotationImpl)CreateNotation(source.NodeName);
                    newnotation.PublicId = srcnotation.PublicId;
                    newnotation.SystemId = srcnotation.SystemId;
                    // Kids carry additional value
                    newnode = newnotation;
                    // No name, no value
                    break;
                }
                case DOCUMENT_NODE : // Can't import document nodes
                default: {           // Unknown node type
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
            }

            if(userData != null)
                CallUserDataHandlers(source, newnode, UserDataHandlerConstants.NODE_IMPORTED,userData);

            // If deep, replicate and attach the kids.
            if (deep) {
                for (Node srckid = source.FirstChild;
                srckid != null;
                srckid = srckid.NextSibling) {
                    newnode.AppendChild(ImportNode(srckid, true, cloningDoc));
                }
            }
            if (newnode.NodeType == NodeConstants.ENTITY_NODE) {
                ((NodeImpl)newnode).SetReadOnly(true, true);
            }
            return newnode;
        }

        // importNode(Node,boolean,boolean):Node
        /// <summary>
        /// DOM Level 3 WD - Experimental
        /// Change the node's ownerDocument, and its subtree, to this Document
        /// </summary>
        /// <param name="source">The node to adopt.</param>
        /// <seealso cref="ImportNode"/>
        public virtual Node AdoptNode(Node source)
        {
            NodeImpl node;
            Hashtable userData = null;
            try {
                node = (NodeImpl) source;
            } catch (InvalidCastException) {
                // source node comes from a different DOMImplementation
                return null;
            }

            // Return null if the source is null

            if (source == null) {
                return null;
            }
            else if (source != null && source.OwnerDocument != null) {

                DOMImplementation thisImpl = this.Implementation;
                DOMImplementation otherImpl = source.OwnerDocument.Implementation;

                // when the source node comes from a different implementation.
                if (thisImpl != otherImpl) {
                    // Adopting from a deferred DOM to a non-deferred DOM
                    if (thisImpl is LiquidTechnologies.Xerces.Dom.DOMImplementationImpl &&
                            otherImpl is LiquidTechnologies.Xerces.Dom.DeferredDOMImplementationImpl) {
                        // traverse the DOM and expand deferred nodes and then allow adoption
                        UndeferChildren(node);
                    }
                    else if ( thisImpl is LiquidTechnologies.Xerces.Dom.DeferredDOMImplementationImpl
                            && otherImpl is LiquidTechnologies.Xerces.Dom.DOMImplementationImpl) {
                        // Adopting from a non-deferred DOM into a deferred DOM, this should be okay
                    }
                    else {
                        // Adopting between two dissimilar DOMs is not allowed
                        return null;
                    }
                }
                // Adopting from a deferred DOM into another deferred DOM
                else if (otherImpl is LiquidTechnologies.Xerces.Dom.DeferredDOMImplementationImpl) {
                    // traverse the DOM and expand deferred nodes and then allow adoption
                    UndeferChildren(node);
                }
            }

            switch (node.NodeType) {
                case ATTRIBUTE_NODE: {
                    AttrImpl attr = (AttrImpl) node;
                    // remove node from wherever it is
                    if( attr.OwnerElement != null){
                        //1. owner element attribute is set to null
                        attr.OwnerElement.RemoveAttributeNode(attr);
                    }
                    //2. specified flag is set to true
                    attr.IsSpecified = true;
                    userData = node.GetUserDataRecord();

                    //3. change ownership
                    attr.SetOwnerDocument(this);
                    if(userData != null )
                        SetUserDataTable(node,userData);
                    break;
                }
                //entity, notation nodes are read only nodes.. so they can't be adopted.
                //runtime will fall through to NOTATION_NODE
                case ENTITY_NODE:
                case NOTATION_NODE:{
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);

                }
                //document, documentype nodes can't be adopted.
                //runtime will fall through to DocumentTypeNode
                case DOCUMENT_NODE:
                case DOCUMENT_TYPE_NODE: {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NOT_SUPPORTED_ERR", null);
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
                case ENTITY_REFERENCE_NODE: {
                    userData = node.GetUserDataRecord();
                    // remove node from wherever it is
                    Node parent = node.ParentNode;
                    if (parent != null) {
                        parent.RemoveChild(source);
                    }
                    // discard its replacement value
                    Node child;
                    while ((child = node.FirstChild) != null) {
                        node.RemoveChild(child);
                    }
                    // change ownership
                    node.SetOwnerDocument(this);
                    if(userData != null)
                        SetUserDataTable(node,userData);
                    // set its new replacement value if any
                    if (docType == null) {
                        break;
                    }
                    NamedNodeMap entities = docType.Entities;
                    Node entityNode = entities.GetNamedItem(node.NodeName);
                    if (entityNode == null) {
                        break;
                    }
                    for (child = entityNode.FirstChild;
                    child != null; child = child.NextSibling) {
                        Node childClone = child.CloneNode(true);
                        node.AppendChild(childClone);
                    }
                    break;
                }
                case ELEMENT_NODE: {
                    userData = node.GetUserDataRecord();
                    // remove node from wherever it is
                    Node parent = node.ParentNode;
                    if (parent != null) {
                        parent.RemoveChild(source);
                    }
                    // change ownership
                    node.SetOwnerDocument(this);
                    if(userData != null)
                        SetUserDataTable(node,userData);
                    // reconcile default attributes
                    ((ElementImpl)node).ReconcileDefaultAttributes();
                    break;
                }
                default: {
                    userData = node.GetUserDataRecord();
                    // remove node from wherever it is
                    Node parent = node.ParentNode;
                    if (parent != null) {
                        parent.RemoveChild(source);
                    }
                    // change ownership
                    node.SetOwnerDocument(this);
                    if(userData != null)
                        SetUserDataTable(node,userData);
                }
                    break; // PORT: Java falls out of the switch
            }

            //DOM L3 Core CR
            //http://www.w3.org/TR/2003/CR-DOM-Level-3-Core-20031107/core.html#UserDataHandler-ADOPTED
            if(userData != null)
                CallUserDataHandlers(source, null, UserDataHandlerConstants.NODE_ADOPTED,userData);

            return node;
        }

        /// <summary>Traverses the DOM Tree and expands deferred nodes and their children.</summary>
        /// <param name="node">the node from which to traverse the DOM</param>
        protected internal virtual void UndeferChildren(Node node)
        {

            Node top = node;

            while (null != node) {

                if (((NodeImpl)node).NeedsSyncData()) {
                    ((NodeImpl)node).SynchronizeData();
                }

                NamedNodeMap attributes = node.Attributes;
                if (attributes != null) {
                    int length = attributes.Length;
                    for (int i = 0; i < length; ++i) {
                        UndeferChildren(attributes.Item(i));
                    }
                }

                Node nextNode = null;
                nextNode = node.FirstChild;

                while (null == nextNode) {

                    if (top.Equals(node))
                        break;

                    nextNode = node.NextSibling;

                    if (null == nextNode) {
                        node = node.ParentNode;

                        if ((null == node) || (top.Equals(node))) {
                            nextNode = null;
                            break;
                        }
                    }
                }

                node = nextNode;
            }
        }

        // identifier maintenence
        /// <summary>
        /// Introduced in DOM Level 2
        /// Returns the Element whose ID is given by elementId. If no such element
        /// exists, returns null. Behavior is not defined if more than one element
        /// has this ID.
        ///
        /// Note: The DOM implementation must have information that says which
        /// attributes are of type ID. Attributes with the name "ID" are not of type
        /// ID unless so defined. Implementations that do not know whether
        /// attributes are of type ID or not are expected to return null.
        /// </summary>
        /// <seealso cref="Identifier"/>
        public virtual Element GetElementById(string elementId)
        {
            return GetIdentifier(elementId);
        }

        /// <summary>Remove all identifiers from the ID table</summary>
        protected internal void ClearIdentifiers()
        {
            if (identifiers != null){
                identifiers.Clear();
            }
        }

        /// <summary>
        /// Registers an identifier name with a specified element node.
        /// If the identifier is already registered, the new element
        /// node replaces the previous node. If the specified element
        /// node is null, removeIdentifier() is called.
        /// </summary>
        /// <param name="idName">the name for the identifier that should be registered</param>
        /// <param name="element">the identifier that should be registered</param>
        /// <seealso cref="Identifier"/>
        /// <seealso cref="RemoveIdentifier"/>
        public virtual void PutIdentifier(string idName, Element element)
        {

            if (element == null) {
                RemoveIdentifier(idName);
                return;
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (identifiers == null) {
                identifiers = new Hashtable();
            }

            identifiers[idName] = element;
        }

        // putIdentifier(String,Element)
        /// <summary>
        /// Returns a previously registered element with the specified
        /// identifier name, or null if no element is registered.
        /// </summary>
        /// <param name="idName">the name for the identifier that should be retrieved</param>
        /// <returns>an element with the specified identifier name, or null</returns>
        /// <seealso cref="PutIdentifier"/>
        /// <seealso cref="RemoveIdentifier"/>
        public virtual Element GetIdentifier(string idName)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (identifiers == null) {
                return null;
            }
            Element elem = (Element) identifiers[idName];
            if (elem != null) {
                // check that the element is in the tree
                Node parent = elem.ParentNode;
                while (parent != null) {
                    if (parent == this) {
                        return elem;
                    }
                    parent = parent.ParentNode;
                }
            }
            return null;
        }

        // getIdentifier(String):Element
        /// <summary>
        /// Removes a previously registered element with the specified
        /// identifier name.
        /// </summary>
        /// <param name="idName">the name for the identifier that should be removed</param>
        /// <seealso cref="PutIdentifier"/>
        /// <seealso cref="Identifier"/>
        public virtual void RemoveIdentifier(string idName)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            if (identifiers == null) {
                return;
            }

            identifiers.Remove(idName);
        }

        // removeIdentifier(String)
        /// <summary>Returns an enumeration registered of identifier names.</summary>
        public virtual Enumeration Identifiers
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }

                if (identifiers == null) {
                    identifiers = new Hashtable();
                }

                return identifiers.Keys.ToEnumeration();
            }
        }

        // getIdentifiers():Enumeration
        
        //
        // DOM2: Namespace methods
        //
        /// <summary>
        /// Introduced in DOM Level 2. 
        /// Creates an element of the given qualified name and namespace URI.
        /// If the given namespaceURI is null or an empty string and the
        /// qualifiedName has a prefix that is "xml", the created element
        /// is bound to the predefined namespace
        /// "http://www.w3.org/XML/1998/namespace" [Namespaces].
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the element to
        ///                     create.
        /// </param>
        /// <param name="qualifiedName">
        /// The qualified name of the element type to
        ///                      instantiate.
        /// </param>
        /// <returns>Element A new Element object with the following attributes:</returns>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified
        /// name contains an invalid character.
        /// </exception>
        /// <exception cref="DOMException">
        /// NAMESPACE_ERR: Raised if the qualifiedName has a
        ///                      prefix that is "xml" and the namespaceURI is
        ///                      neither null nor an empty string nor
        ///                      "http://www.w3.org/XML/1998/namespace", or
        ///                      if the qualifiedName has a prefix different
        ///                      from "xml" and the namespaceURI is null or an
        ///                      empty string.
        /// </exception>
        public virtual Element CreateElementNS(string namespaceURI, string qualifiedName)
        {
            return new ElementNSImpl(this, namespaceURI, qualifiedName);
        }

        /// <summary>
        /// NON-DOM: a factory method used by the Xerces DOM parser
        /// to create an element.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the element to
        ///                     create.
        /// </param>
        /// <param name="qualifiedName">
        /// The qualified name of the element type to
        ///                      instantiate.
        /// </param>
        /// <param name="localpart">The local name of the attribute to instantiate.</param>
        /// <returns>Element A new Element object with the following attributes:</returns>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified
        ///                   name contains an invalid character.
        /// </exception>
        public virtual Element CreateElementNS(string namespaceURI, string qualifiedName, string localpart)
        {
            return new ElementNSImpl(this, namespaceURI, qualifiedName, localpart);
        }

        /// <summary>
        /// Introduced in DOM Level 2. 
        /// Creates an attribute of the given qualified name and namespace URI.
        /// If the given namespaceURI is null or an empty string and the
        /// qualifiedName has a prefix that is "xml", the created element
        /// is bound to the predefined namespace
        /// "http://www.w3.org/XML/1998/namespace" [Namespaces].
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the attribute to
        ///                      create. When it is null or an empty string,
        ///                      this method behaves like createAttribute.
        /// </param>
        /// <param name="qualifiedName">
        /// The qualified name of the attribute to
        ///                      instantiate.
        /// </param>
        /// <returns>Attr         A new Attr object.</returns>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified
        /// name contains an invalid character.
        /// </exception>
        public virtual Attr CreateAttributeNS(string namespaceURI, string qualifiedName)
        {
            return new AttrNSImpl(this, namespaceURI, qualifiedName);
        }

        /// <summary>
        /// NON-DOM: a factory method used by the Xerces DOM parser
        /// to create an element.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the attribute to
        ///                      create. When it is null or an empty string,
        ///                      this method behaves like createAttribute.
        /// </param>
        /// <param name="qualifiedName">
        /// The qualified name of the attribute to
        ///                      instantiate.
        /// </param>
        /// <param name="localpart">The local name of the attribute to instantiate.</param>
        /// <returns>Attr         A new Attr object.</returns>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified
        /// name contains an invalid character.
        /// </exception>
        public virtual Attr CreateAttributeNS(string namespaceURI, string qualifiedName, string localpart)
        {
            return new AttrNSImpl(this, namespaceURI, qualifiedName, localpart);
        }

        /// <summary>
        /// Introduced in DOM Level 2. 
        /// Returns a NodeList of all the Elements with a given local name and
        /// namespace URI in the order in which they would be encountered in a
        /// preorder traversal of the Document tree.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the elements to match
        ///                      on. The special value "*" matches all
        ///                      namespaces. When it is null or an empty
        ///                      string, this method behaves like
        ///                      getElementsByTagName.
        /// </param>
        /// <param name="localName">
        /// The local name of the elements to match on.
        ///                      The special value "*" matches all local names.
        /// </param>
        /// <returns>
        /// NodeList     A new NodeList object containing all the matched
        ///                      Elements.
        /// </returns>
        public virtual NodeList GetElementsByTagNameNS(string namespaceURI, string localName)
        {
            return new DeepNodeListImpl(this, namespaceURI, localName);
        }

        //
        // Object methods
        //
        /// <summary>Clone.</summary>
        public virtual object Clone()
        {
            CoreDocumentImpl newdoc = (CoreDocumentImpl) base.MemberwiseClone();
            newdoc.docType = null;
            newdoc.docElement = null;
            return newdoc;
        }

        //
        // Public static methods
        //
        /// <summary>
        /// Check the string against XML's definition of acceptable names for
        /// elements and attributes and so on using the XMLCharacterProperties
        /// utility class
        /// </summary>
        public static bool IsXMLName(string s, bool xml11Version)
        {

            if (s == null) {
                return false;
            }
            if(!xml11Version)
                return XMLChar.IsValidName(s);
            else
                return XML11Char.IsXML11ValidName(s);
        }

        // isXMLName(String):boolean
        /// <summary>
        /// Checks if the given qualified name is legal with respect
        /// to the version of XML to which this document must conform.
        /// </summary>
        /// <param name="prefix">prefix of qualified name</param>
        /// <param name="local">local part of qualified name</param>
        public static bool IsValidQName(string prefix, string local, bool xml11Version)
        {

            // check that both prefix and local part match NCName
            if (local == null) return false;
            bool validNCName = false;

            if (!xml11Version) {
                validNCName = (prefix == null || XMLChar.IsValidNCName(prefix))
                    && XMLChar.IsValidNCName(local);
            }
            else {
                validNCName = (prefix == null || XML11Char.IsXML11ValidNCName(prefix))
                    && XML11Char.IsXML11ValidNCName(local);
            }

            return validNCName;
        }

        //
        // Protected methods
        //
        /// <summary>
        /// Uses the kidOK lookup table to check whether the proposed
        /// tree structure is legal.
        /// </summary>
        protected internal virtual bool IsKidOK(Node parent, Node child)
        {
            if (allowGrammarAccess &&
            parent.NodeType == NodeConstants.DOCUMENT_TYPE_NODE) {
                return child.NodeType == NodeConstants.ELEMENT_NODE;
            }
            return 0 != (kidOK[parent.NodeType] & 1 << child.NodeType);
        }

        /// <summary>Denotes that this node has changed.</summary>
        protected internal override void Changed()
        {
            changes++;
        }

        /// <summary>Returns the number of changes to this node.</summary>
        protected internal override int Changes()
        {
            return changes;
        }

        //  NodeListCache pool
        /// <summary>Returns a NodeListCache for the given node.</summary>
        internal virtual NodeListCache GetNodeListCache(ParentNode owner)
        {
            if (fFreeNLCache == null) {
                return new NodeListCache(owner);
            }
            NodeListCache c = fFreeNLCache;
            fFreeNLCache = fFreeNLCache.next;
            c.fChild = null;
            c.fChildIndex = -1;
            c.fLength = -1;
            // revoke previous ownership
            if (c.fOwner != null) {
                c.fOwner.fNodeListCache = null;
            }
            c.fOwner = owner;
            // c.next = null; not necessary, except for confused people...
            return c;
        }

        /// <summary>
        /// Puts the given NodeListCache in the free list.
        /// Note: The owner node can keep using it until we reuse it
        /// </summary>
        internal virtual void FreeNodeListCache(NodeListCache c)
        {
            c.next = fFreeNLCache;
            fFreeNLCache = c;
        }

        /// <summary>
        /// Associate an object to a key on this node. The object can later be
        /// retrieved from this node by calling <c>getUserData</c> with the
        /// same key.
        /// </summary>
        /// <param name="n">The node to associate the object to.</param>
        /// <param name="key">The key to associate the object to.</param>
        /// <param name="data">
        /// The object to associate to the given key, or
        ///   <c>null</c> to remove any existing association to that key.
        /// </param>
        /// <param name="handler">
        /// The handler to associate to that key, or
        ///   <c>null</c>.
        /// </param>
        /// <returns>
        /// Returns the <c>DOMObject</c> previously associated to
        ///   the given key on this node, or <c>null</c> if there was none.
        /// </returns>
        public virtual object SetUserData(Node n, string key, object data, UserDataHandler handler)
        {
            if (data == null) {
                if (userData != null) {
                    Hashtable t = (Hashtable) userData.Get(n);
                    if (t != null) {
                        object o = t.JavaRemove(key);
                        if (o != null) {
                            UserDataRecord r = (UserDataRecord) o;
                            return r.fData;
                        }
                    }
                }
                return null;
            }
            else {
                Hashtable t;
                if (userData == null) {
                    userData = new();
                    t = new Hashtable();
                    userData.Put(n, t);
                }
                else {
                    t = (Hashtable) userData.Get(n);
                    if (t == null) {
                        t = new Hashtable();
                        userData.Put(n, t);
                    }
                }
                object o = t.JavaPut(key, new UserDataRecord(this, data, handler));
                if (o != null) {
                    UserDataRecord r = (UserDataRecord) o;
                    return r.fData;
                }
                return null;
            }
        }

        /// <summary>
        /// Retrieves the object associated to a key on a this node. The object
        /// must first have been set to this node by calling
        /// <c>setUserData</c> with the same key.
        /// </summary>
        /// <param name="n">The node the object is associated to.</param>
        /// <param name="key">The key the object is associated to.</param>
        /// <returns>
        /// Returns the <c>DOMObject</c> associated to the given key
        ///   on this node, or <c>null</c> if there was none.
        /// </returns>
        public virtual object GetUserData(Node n, string key)
        {
            if (userData == null) {
                return null;
            }
            Hashtable t = (Hashtable) userData.Get(n);
            if (t == null) {
                return null;
            }
            object o = t[key];
            if (o != null) {
                UserDataRecord r = (UserDataRecord) o;
                return r.fData;
            }
            return null;
        }

        protected internal virtual Hashtable GetUserDataRecord(Node n)
        {
            if (userData == null) {
                return null;
            }
            Hashtable t = (Hashtable) userData.Get(n);
            if (t == null) {
                return null;
            }
            return t;
        }

        /// <summary>Remove user data table for the given node.</summary>
        /// <param name="n">The node this operation applies to.</param>
        /// <returns>The removed table.</returns>
        internal virtual Hashtable RemoveUserDataTable(Node n)
        {
            if (userData == null) {
                return null;
            }
            return (Hashtable) userData.Get(n);
        }

        /// <summary>Set user data table for the given node.</summary>
        /// <param name="n">The node this operation applies to.</param>
        /// <param name="data">The user data table.</param>
        internal virtual void SetUserDataTable(Node n, IDictionary data)
        {
            if (userData == null) {
                userData = new();
            }
            if (data != null) {
                userData.Put(n, data);
            }
        }

        /// <summary>Call user data handlers when a node is deleted (finalized)</summary>
        /// <param name="n">The node this operation applies to.</param>
        /// <param name="c">The copy node or null.</param>
        /// <param name="operation">The operation - import, clone, or delete.</param>
        protected internal virtual void CallUserDataHandlers(Node n, Node c, short operation)
        {
            if (userData == null) {
                return;
            }
            //Hashtable t = (Hashtable) userData.get(n);
            if(n is NodeImpl){
                Hashtable t = ((NodeImpl)n).GetUserDataRecord();
                if (t == null || t.JavaIsEmpty()) {
                    return;
                }
                CallUserDataHandlers(n, c, operation,t);
            }
        }

        /// <summary>Call user data handlers when a node is deleted (finalized)</summary>
        /// <param name="n">The node this operation applies to.</param>
        /// <param name="c">The copy node or null.</param>
        /// <param name="operation">The operation - import, clone, or delete.</param>
        /// <param name="handlers">Data associated with n.</param>
        internal virtual void CallUserDataHandlers(Node n, Node c, short operation, IDictionary userData)
        {
            if (userData == null || userData.JavaIsEmpty()) {
                return;
            }
            Iterator entries = userData.ToIterator();
            while (entries.HasNext()) {
                DictionaryEntry entry = (DictionaryEntry) entries.Next();
                string key = (string) entry.Key;
                UserDataRecord r = (UserDataRecord) entry.Value;
                if (r.fHandler != null) {
                    r.fHandler.Handle(operation, key, r.fData, n, c);
                }
            }
        }

        // Temporarily comment out this method, because
        // 1. It seems that finalizers are not guaranteed to be called, so the
        //    functionality is not implemented.
        // 2. It affects the performance greatly in multi-thread environment.
        // -SG
        /*public void finalize() {
        if (userData == null) {
        return;
        }
        Enumeration nodes = userData.keys();
        while (nodes.hasMoreElements()) {
        Object node = nodes.nextElement();
        Hashtable t = (Hashtable) userData.get(node);
        if (t != null && !t.isEmpty()) {
        Enumeration keys = t.keys();
        while (keys.hasMoreElements()) {
        String key = (String) keys.nextElement();
        UserDataRecord r = (UserDataRecord) t.get(key);
        if (r.fHandler != null) {
        r.fHandler.handle(UserDataHandler.NODE_DELETED,
        key, r.fData, null, null);
        }
        }
        }
        }
        }*/
        /// <summary>
        /// Call user data handlers to let them know the nodes they are related to
        /// are being deleted. The alternative would be to do that on Node but
        /// because the nodes are used as the keys we have a reference to them that
        /// prevents them from being gc'ed until the document is. At the same time,
        /// doing it here has the advantage of avoiding a finalize() method on Node,
        /// which would affect all nodes and not just the ones that have a user
        /// data.
        /// </summary>
        protected internal void CheckNamespaceWF(string qname, int colon1, int colon2)
        {

            if (!errorChecking) {
                return;
            }
            // it is an error for NCName to have more than one ':'
            // check if it is valid QName [Namespace in XML production 6]
            // :camera , nikon:camera:minolta, camera:
            if (colon1 == 0 || colon1 == qname.Length - 1 || colon2 != colon1) {
                string msg =
                DOMMessageFormatter.FormatMessage(
                DOMMessageFormatter.DOM_DOMAIN,
                "NAMESPACE_ERR",
                null);
                throw new DOMException(DOMException.NAMESPACE_ERR, msg);
            }
        }

        protected internal void CheckDOMNSErr(string prefix, string @namespace)
        {
            if (errorChecking) {
                if (@namespace == null) {
                    string msg =
                    DOMMessageFormatter.FormatMessage(
                    DOMMessageFormatter.DOM_DOMAIN,
                    "NAMESPACE_ERR",
                    null);
                    throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                }
                else if (prefix.Equals("xml", StringComparison.Ordinal)
                && !@namespace.Equals(NamespaceContextConstants.XML_URI, StringComparison.Ordinal)) {
                    string msg =
                    DOMMessageFormatter.FormatMessage(
                    DOMMessageFormatter.DOM_DOMAIN,
                    "NAMESPACE_ERR",
                    null);
                    throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                }
                else if (
                prefix.Equals("xmlns", StringComparison.Ordinal)
                && !@namespace.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)
                || (!prefix.Equals("xmlns", StringComparison.Ordinal)
                && @namespace.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal))) {
                    string msg =
                    DOMMessageFormatter.FormatMessage(
                    DOMMessageFormatter.DOM_DOMAIN,
                    "NAMESPACE_ERR",
                    null);
                    throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                }
            }
        }

        /// <summary>
        /// Checks if the given qualified name is legal with respect
        /// to the version of XML to which this document must conform.
        /// </summary>
        /// <param name="prefix">prefix of qualified name</param>
        /// <param name="local">local part of qualified name</param>
        protected internal void CheckQName(string prefix, string local)
        {
            if (!errorChecking) {
                return;
            }

            // check that both prefix and local part match NCName
            bool validNCName = false;
            if (!xml11Version) {
                validNCName = (prefix == null || XMLChar.IsValidNCName(prefix))
                    && XMLChar.IsValidNCName(local);
            }
            else {
                validNCName = (prefix == null || XML11Char.IsXML11ValidNCName(prefix))
                    && XML11Char.IsXML11ValidNCName(local);
            }

            if (!validNCName) {
                // REVISIT: add qname parameter to the message
                string msg =
                DOMMessageFormatter.FormatMessage(
                DOMMessageFormatter.DOM_DOMAIN,
                "INVALID_CHARACTER_ERR",
                null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
        }

        /// <summary>
        /// We could have more xml versions in future , but for now we could
        /// do with this to handle XML 1.0 and 1.1
        /// </summary>
        internal virtual bool IsXML11Version
        {
            get
            {
                return xml11Version;
            }
        }

        internal virtual bool IsNormalizeDocRequired
        {
            get
            {
                // REVISIT: Implement to optimize when normalization
                // is required
                return true;
            }
        }

        //we should be checking the (elements, attribute, entity etc.) names only when
        //version of the document is changed.
        internal virtual bool IsXMLVersionChanged
        {
            get
            {
                return xmlVersionChanged ;
            }
        }

        /// <summary>
        /// NON-DOM: kept for backward compatibility
        /// Store user data related to a given node
        /// This is a place where we could use weak references! Indeed, the node
        /// here won't be GC'ed as long as some user data is attached to it, since
        /// the userData table will have a reference to the node.
        /// </summary>
        protected internal virtual void SetUserData(NodeImpl n, object data)
        {
            SetUserData(n, "XERCES1DOMUSERDATA", data, null);
        }

        /// <summary>
        /// NON-DOM: kept for backward compatibility
        /// Retreive user data related to a given node
        /// </summary>
        protected internal virtual object GetUserData(NodeImpl n)
        {
            return GetUserData(n, "XERCES1DOMUSERDATA");
        }

        // Event related methods overidden in subclass
        protected internal virtual void AddEventListener(NodeImpl node, string type, EventListener listener, bool useCapture)
        {
            // does nothing by default - overidden in subclass
        }

        protected internal virtual void RemoveEventListener(NodeImpl node, string type, EventListener listener, bool useCapture)
        {
            // does nothing by default - overidden in subclass
        }

        protected internal virtual void CopyEventListeners(NodeImpl src, NodeImpl tgt)
        {
            // does nothing by default - overidden in subclass
        }

        protected internal virtual bool DispatchEvent(NodeImpl node, Event @event)
        {
            // does nothing by default - overidden in subclass
            return false;
        }

        // Notification methods overidden in subclasses
        /// <summary>
        /// A method to be called when some text was changed in a text node,
        /// so that live objects can be notified.
        /// </summary>
        internal virtual void ReplacedText(CharacterDataImpl node)
        {
        }

        /// <summary>
        /// A method to be called when some text was deleted from a text node,
        /// so that live objects can be notified.
        /// </summary>
        internal virtual void DeletedText(CharacterDataImpl node, int offset, int count)
        {
        }

        /// <summary>
        /// A method to be called when some text was inserted into a text node,
        /// so that live objects can be notified.
        /// </summary>
        internal virtual void InsertedText(CharacterDataImpl node, int offset, int count)
        {
        }

        /// <summary>A method to be called when a character data node is about to be modified</summary>
        internal virtual void ModifyingCharacterData(NodeImpl node, bool replace)
        {
        }

        /// <summary>A method to be called when a character data node has been modified</summary>
        internal virtual void ModifiedCharacterData(NodeImpl node, string oldvalue, string value, bool replace)
        {
        }

        /// <summary>A method to be called when a node is about to be inserted in the tree.</summary>
        internal virtual void InsertingNode(NodeImpl node, bool replace)
        {
        }

        /// <summary>A method to be called when a node has been inserted in the tree.</summary>
        internal virtual void InsertedNode(NodeImpl node, NodeImpl newInternal, bool replace)
        {
        }

        /// <summary>A method to be called when a node is about to be removed from the tree.</summary>
        internal virtual void RemovingNode(NodeImpl node, NodeImpl oldChild, bool replace)
        {
        }

        /// <summary>A method to be called when a node has been removed from the tree.</summary>
        internal virtual void RemovedNode(NodeImpl node, bool replace)
        {
        }

        /// <summary>A method to be called when a node is about to be replaced in the tree.</summary>
        internal virtual void ReplacingNode(NodeImpl node)
        {
        }

        /// <summary>A method to be called when a node has been replaced in the tree.</summary>
        internal virtual void ReplacedNode(NodeImpl node)
        {
        }

        /// <summary>A method to be called when a character data node is about to be replaced</summary>
        internal virtual void ReplacingData(NodeImpl node)
        {
        }

        /// <summary>method to be called when a character data node has been replaced.</summary>
        internal virtual void ReplacedCharacterData(NodeImpl node, string oldvalue, string value)
        {
        }

        /// <summary>A method to be called when an attribute value has been modified</summary>
        internal virtual void ModifiedAttrValue(AttrImpl attr, string oldvalue)
        {
        }

        /// <summary>A method to be called when an attribute node has been set</summary>
        internal virtual void SetAttrNode(AttrImpl attr, AttrImpl previous)
        {
        }

        /// <summary>A method to be called when an attribute node has been removed</summary>
        internal virtual void RemovedAttrNode(AttrImpl attr, NodeImpl oldOwner, string name)
        {
        }

        /// <summary>A method to be called when an attribute node has been renamed</summary>
        internal virtual void RenamedAttrNode(Attr oldAt, Attr newAt)
        {
        }

        /// <summary>A method to be called when an element has been renamed</summary>
        internal virtual void RenamedElement(Element oldEl, Element newEl)
        {
        }
    }
}
