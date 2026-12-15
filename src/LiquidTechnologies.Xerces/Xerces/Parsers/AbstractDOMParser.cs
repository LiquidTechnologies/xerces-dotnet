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
// (org/apache/xerces/parsers/AbstractDOMParser.java, commit 12a1d295).

using System;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is the base class of all DOM parsers. It implements the XNI
    /// callback methods to create the DOM tree. After a successful parse of
    /// an XML document, the DOM Document object can be queried using the
    /// <c>getDocument</c> method. The actual pipeline is defined in
    /// parser configuration.
    /// </summary>
    public class AbstractDOMParser : AbstractXMLDocumentParser
    {
        //
        // Constants
        //
        
        // feature ids
        /// <summary>Feature id: namespace.</summary>
        protected internal static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX+Constants.NAMESPACES_FEATURE;

        /// <summary>Feature id: create entity ref nodes.</summary>
        protected internal static readonly string CREATE_ENTITY_REF_NODES = Constants.XERCES_FEATURE_PREFIX + Constants.CREATE_ENTITY_REF_NODES_FEATURE;

        /// <summary>Feature id: include comments.</summary>
        protected internal static readonly string INCLUDE_COMMENTS_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.INCLUDE_COMMENTS_FEATURE;

        /// <summary>Feature id: create cdata nodes.</summary>
        protected internal static readonly string CREATE_CDATA_NODES_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.CREATE_CDATA_NODES_FEATURE;

        /// <summary>Feature id: include ignorable whitespace.</summary>
        protected internal static readonly string INCLUDE_IGNORABLE_WHITESPACE = Constants.XERCES_FEATURE_PREFIX + Constants.INCLUDE_IGNORABLE_WHITESPACE;

        /// <summary>Feature id: defer node expansion.</summary>
        protected internal static readonly string DEFER_NODE_EXPANSION = Constants.XERCES_FEATURE_PREFIX + Constants.DEFER_NODE_EXPANSION_FEATURE;

        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        NAMESPACES,
        CREATE_ENTITY_REF_NODES,
        INCLUDE_COMMENTS_FEATURE,
        CREATE_CDATA_NODES_FEATURE,
        INCLUDE_IGNORABLE_WHITESPACE,
        DEFER_NODE_EXPANSION
    };

        // property ids
        /// <summary>Property id: document class name.</summary>
        protected internal static readonly string DOCUMENT_CLASS_NAME = Constants.XERCES_PROPERTY_PREFIX + Constants.DOCUMENT_CLASS_NAME_PROPERTY;

        /// <summary>Current element node.</summary>
        protected internal static readonly string CURRENT_ELEMENT_NODE = Constants.XERCES_PROPERTY_PREFIX + Constants.CURRENT_ELEMENT_NODE_PROPERTY;

        // protected static final String GRAMMAR_POOL =
        // Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;
        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        DOCUMENT_CLASS_NAME,
        CURRENT_ELEMENT_NODE,
    };

        // other
        /// <summary>Default document class name.</summary>
        protected internal const string DEFAULT_DOCUMENT_CLASS_NAME = "org.apache.xerces.dom.DocumentImpl";

        /// <summary>Full class name for <see cref="CoreDocumentImpl"/></summary>
        protected internal const string CORE_DOCUMENT_CLASS_NAME = "org.apache.xerces.dom.CoreDocumentImpl";

        /// <summary>Full class name for <see cref="PSVIDocumentImpl"/></summary>
        protected internal const string PSVI_DOCUMENT_CLASS_NAME = "org.apache.xerces.dom.PSVIDocumentImpl";

        /// <summary>If the user stops the process, this exception will be thrown.</summary>
        // PORT: Java class Abort; renamed because abort() (LSParser.abort) is a member of this class.
        internal sealed class AbortException : Exception
        {
            internal static readonly AbortException INSTANCE = new AbortException();

            private AbortException()
            {
            }

            public Exception FillInStackTrace()
            {
                return this;
            }
        }

        // debugging
        private static readonly bool DEBUG_EVENTS = false;

        private static readonly bool DEBUG_BASEURI = false;

        //
        // Data
        //
        /// <summary>DOM L3 error handler</summary>
        protected internal DOMErrorHandlerWrapper fErrorHandler = null;

        /// <summary>True if inside DTD.</summary>
        protected internal new bool fInDTD;

        // features
        /// <summary>Create entity reference nodes.</summary>
        protected internal bool fCreateEntityRefNodes;

        /// <summary>Include ignorable whitespace.</summary>
        protected internal bool fIncludeIgnorableWhitespace;

        /// <summary>Include Comments.</summary>
        protected internal bool fIncludeComments;

        /// <summary>Create cdata nodes.</summary>
        protected internal bool fCreateCDATANodes;

        // dom information
        /// <summary>The document.</summary>
        protected internal Document fDocument;

        /// <summary>The default Xerces document implementation, if used.</summary>
        protected internal CoreDocumentImpl fDocumentImpl;

        /// <summary>Whether to store PSVI information in DOM tree.</summary>
        protected internal bool fStorePSVI;

        /// <summary>The document class name to use.</summary>
        protected internal string fDocumentClassName;

        /// <summary>The document type node.</summary>
        protected internal DocumentType fDocumentType;

        /// <summary>Current node.</summary>
        protected internal Node fCurrentNode;

        /// <summary>Current CDATA section.</summary>
        protected internal CDATASection fCurrentCDATASection;

        /// <summary>Current entity declaration.</summary>
        protected internal EntityImpl fCurrentEntityDecl;

        /// <summary>Deferred entity declaration.</summary>
        protected internal int fDeferredEntityDecl;

        /// <summary>Character buffer</summary>
        protected internal readonly StringBuilder fStringBuffer = new StringBuilder (50);

        // internal subset
        /// <summary>Internal subset buffer.</summary>
        protected internal StringBuilder fInternalSubset;

        // deferred expansion data
        protected internal bool fDeferNodeExpansion;

        protected internal bool fNamespaceAware;

        protected internal DeferredDocumentImpl fDeferredDocumentImpl;

        protected internal int fDocumentIndex;

        protected internal int fDocumentTypeIndex;

        protected internal int fCurrentNodeIndex;

        protected internal int fCurrentCDATASectionIndex;

        // state
        /// <summary>True if inside DTD external subset.</summary>
        protected internal bool fInDTDExternalSubset;

        /// <summary>Root element node.</summary>
        protected internal Node fRoot;

        /// <summary>True if inside CDATA section.</summary>
        protected internal bool fInCDATASection;

        /// <summary>True if saw the first chunk of characters</summary>
        protected internal bool fFirstChunk = false;

        /// <summary>
        /// LSParserFilter: specifies that element with given QNAME and all its children
        /// must be rejected
        /// </summary>
        protected internal bool fFilterReject = false;

        // data
        /// <summary>Base uri stack</summary>
        protected internal readonly JavaStack fBaseURIStack = new JavaStack ();

        /// <summary>LSParserFilter: tracks the element depth within a rejected subtree.</summary>
        protected internal int fRejectedElementDepth = 0;

        /// <summary>LSParserFilter: store depth of skipped elements</summary>
        protected internal JavaStack fSkippedElemStack = null;

        /// <summary>LSParserFilter: true if inside entity reference</summary>
        protected internal bool fInEntityRef = false;

        /// <summary>Attribute QName.</summary>
        private readonly QName fAttrQName = new QName();

        /// <summary>Document locator.</summary>
        private XMLLocator fLocator;

        // handlers
        protected internal LSParserFilter fDOMFilter = null;

        //
        // Constructors
        //
        /// <summary>
        /// Default constructor.
        /// Constructs a DOM parser using default features.
        /// </summary>
        /// <param name="config">a parser configuration from which properties and features can be retrieved</param>
        protected internal AbstractDOMParser(XMLParserConfiguration config) : base(config)
        {




            // add recognized features
            fConfiguration.AddRecognizedFeatures(RECOGNIZED_FEATURES);

            // set default values
            fConfiguration.SetFeature(CREATE_ENTITY_REF_NODES, true);
            fConfiguration.SetFeature(INCLUDE_IGNORABLE_WHITESPACE, true);
            fConfiguration.SetFeature(DEFER_NODE_EXPANSION, true);
            fConfiguration.SetFeature(INCLUDE_COMMENTS_FEATURE, true);
            fConfiguration.SetFeature(CREATE_CDATA_NODES_FEATURE, true);

            // add recognized properties
            fConfiguration.AddRecognizedProperties(RECOGNIZED_PROPERTIES);

            // set default values
            fConfiguration.SetProperty(DOCUMENT_CLASS_NAME,
            DEFAULT_DOCUMENT_CLASS_NAME);
        }

        // <init>(XMLParserConfiguration)
        /// <summary>This method retrieves the name of current document class.</summary>
        /// <returns>the name of current document class</returns>
        protected internal virtual string DocumentClassName
        {
            get
            {
                return fDocumentClassName;
            }
            // <summary>
            // This method allows the programmer to decide which document
            // factory to use when constructing the DOM tree. However, doing
            // so will lose the functionality of the default factory. Also,
            // a document class other than the default will lose the ability
            // to defer node expansion on the DOM tree produced.
            // </summary>
            // <param name="documentClassName">
            // the fully qualified class name of the document factory to
            //                          use when constructing the DOM tree
            // </param>
            // <seealso cref="DocumentClassName"/>
            // <seealso cref="DEFAULT_DOCUMENT_CLASS_NAME"/>
            set
            {

                // normalize class name
                if (value == null) {
                    value = DEFAULT_DOCUMENT_CLASS_NAME;
                }

                if (!value.Equals(DEFAULT_DOCUMENT_CLASS_NAME, StringComparison.Ordinal) &&
                    !value.Equals(PSVI_DOCUMENT_CLASS_NAME, StringComparison.Ordinal)) {
                    // verify that this class exists and is of the right type
                    try {
                        Type _class = ObjectFactory.FindProviderClass(value,
                        ObjectFactory.FindClassLoader(), true);
                        //if (!_class.isAssignableFrom(Document.class)) {
                        if (!typeof(Document).IsAssignableFrom(_class)) {
                            throw new ArgumentException (
                                DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "InvalidDocumentClassName", new object [] {value}));
                        }
                    }
                    catch (TypeLoadException) {
                        throw new ArgumentException (
                            DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "MissingDocumentClassName", new object [] {value}));
                    }
                }

                // set document class name
                fDocumentClassName = value;
                if (!value.Equals(DEFAULT_DOCUMENT_CLASS_NAME, StringComparison.Ordinal)) {
                    fDeferNodeExpansion = false;
                }
            }
        }

        // setDocumentClassName(String)
        
        //
        // Public methods
        //
        /// <summary>Returns the DOM document object.</summary>
        /// <returns>the DOM document object</returns>
        public virtual Document Document
        {
            get
            {
                return fDocument;
            }
        }

        // getDocument():Document
        /// <summary>Drops all references to the last DOM which was built by this parser.</summary>
        public void DropDocumentReferences()
        {
            fDocument = null;
            fDocumentImpl = null;
            fDeferredDocumentImpl = null;
            fDocumentType = null;
            fCurrentNode = null;
            fCurrentCDATASection = null;
            fCurrentEntityDecl = null;
            fRoot = null;
        }

        // dropDocumentReferences()
        
        //
        // XMLDocumentParser methods
        //
        // PORT: Java widens the overridden member to public; C# keeps the base access.
        protected internal override void Reset()
        {
            base.Reset();


            // get feature state
            fCreateEntityRefNodes =
            fConfiguration.GetFeature(CREATE_ENTITY_REF_NODES);

            fIncludeIgnorableWhitespace =
            fConfiguration.GetFeature(INCLUDE_IGNORABLE_WHITESPACE);

            fDeferNodeExpansion =
            fConfiguration.GetFeature(DEFER_NODE_EXPANSION);

            fNamespaceAware = fConfiguration.GetFeature(NAMESPACES);

            fIncludeComments = fConfiguration.GetFeature(INCLUDE_COMMENTS_FEATURE);

            fCreateCDATANodes = fConfiguration.GetFeature(CREATE_CDATA_NODES_FEATURE);

            // get property
            DocumentClassName = (string)
            fConfiguration.GetProperty(DOCUMENT_CLASS_NAME);

            // reset dom information
            fDocument = null;
            fDocumentImpl = null;
            fStorePSVI = false;
            fDocumentType = null;
            fDocumentTypeIndex = -1;
            fDeferredDocumentImpl = null;
            fCurrentNode = null;

            // reset string buffer
            fStringBuffer.Length = 0;

            // reset state information
            fRoot = null;
            fInDTD = false;
            fInDTDExternalSubset = false;
            fInCDATASection = false;
            fFirstChunk = false;
            fCurrentCDATASection = null;
            fCurrentCDATASectionIndex = -1;

            fBaseURIStack.Clear();
        }

        // reset()
        /// <summary>Set the locale to use for messages.</summary>
        /// <param name="locale">The locale object to use for localization of messages.</param>
        public virtual void SetLocale(CultureInfo locale)
        {
            fConfiguration.Locale = locale;
        }

        // setLocale(Locale)
        
        //
        // XMLDocumentHandler methods
        //
        /// <summary>
        /// This method notifies the start of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the general entity</param>
        /// <param name="identifier">the resource identifier</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream. This value
        ///        will be null in those situations where the entity encoding is not auto-detected
        ///        (e.g. internal entities or a document entity that is parsed from a java.io.Reader)
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/>.</exception>
        public override void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>startGeneralEntity ("+name+")");
                if (DEBUG_BASEURI) {
                    Console.Out.WriteLine("   expandedSystemId( **baseURI): "+identifier.ExpandedSystemId);
                    Console.Out.WriteLine("   baseURI:"+ identifier.BaseSystemId);
                }
            }

            // Always create entity reference nodes to be able to recreate
            // entity as a part of doctype
            if (!fDeferNodeExpansion) {
                if (fFilterReject) {
                    return;
                }
                SetCharacterData(true);
                EntityReference er = fDocument.CreateEntityReference(name);
                if (fDocumentImpl != null) {
                    // REVISIT: baseURI/actualEncoding
                    //         remove dependency on our implementation when DOM L3 is REC
                    //

                    EntityReferenceImpl erImpl =(EntityReferenceImpl)er;

                    // set base uri
                    erImpl.SetBaseURI(identifier.ExpandedSystemId);
                    if (fDocumentType != null) {
                        // set actual encoding
                        NamedNodeMap entities = fDocumentType.Entities;
                        fCurrentEntityDecl = (EntityImpl) entities.GetNamedItem(name);
                        if (fCurrentEntityDecl != null) {
                            fCurrentEntityDecl.InputEncoding = encoding;
                        }

                    }
                    // we don't need synchronization now, because entity ref will be
                    // expanded anyway. Synch only needed when user creates entityRef node
                    erImpl.NeedsSyncChildren(false);
                }
                fInEntityRef = true;
                fCurrentNode.AppendChild(er);
                fCurrentNode = er;
            }
            else {

                int er =
                fDeferredDocumentImpl.CreateDeferredEntityReference(name, identifier.ExpandedSystemId);
                if (fDocumentTypeIndex != -1) {
                    // find corresponding Entity decl
                    int node = fDeferredDocumentImpl.GetLastChild(fDocumentTypeIndex, false);
                    while (node != -1) {
                        short nodeType = fDeferredDocumentImpl.GetNodeType(node, false);
                        if (nodeType == NodeConstants.ENTITY_NODE) {
                            string nodeName =
                            fDeferredDocumentImpl.GetNodeName(node, false);
                            if (nodeName.Equals(name, StringComparison.Ordinal)) {
                                fDeferredEntityDecl = node;
                                fDeferredDocumentImpl.SetInputEncoding(node, encoding);
                                break;
                            }
                        }
                        node = fDeferredDocumentImpl.GetRealPrevSibling(node, false);
                    }
                }
                fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, er);
                fCurrentNodeIndex = er;
            }
        }

        // startGeneralEntity(String,XMLResourceIdentifier, Augmentations)
        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startEntity call.
        ///
        /// <strong>Note:</strong> This method will never be called for the
        /// document entity; it is only called for external general entities
        /// referenced in document content.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="version">the XML version, or null if not specified</param>
        /// <param name="encoding">the IANA encoding name of the entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void TextDecl(string version, string encoding, Augmentations augs)
        {
            if (fInDTD){
                return;
            }
            if (!fDeferNodeExpansion) {
                if (fCurrentEntityDecl != null && !fFilterReject) {
                    fCurrentEntityDecl.XmlEncoding = encoding;
                    if (version != null)
                        fCurrentEntityDecl.XmlVersion = version;
                }
            }
            else {
                if (fDeferredEntityDecl !=-1) {
                    fDeferredDocumentImpl.SetEntityInfo(fDeferredEntityDecl, version, encoding);
                }
            }
        }

        // textDecl(String,String)
        /// <summary>A comment.</summary>
        /// <param name="text">the text in the comment</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public override void Comment(XMLString text, Augmentations augs)
        {
            if (fInDTD) {
                if (fInternalSubset != null && !fInDTDExternalSubset) {
                    fInternalSubset.Append("<!--");
                    if (text.length > 0) {
                        fInternalSubset.Append(text.ch, text.offset, text.length);
                    }
                    fInternalSubset.Append("-->");
                }
                return;
            }
            if (!fIncludeComments || fFilterReject) {
                return;
            }
            if (!fDeferNodeExpansion) {
                Comment comment = fDocument.CreateComment(text.ToString());

                SetCharacterData(false);
                fCurrentNode.AppendChild(comment);
                if (fDOMFilter !=null && !fInEntityRef &&
                (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_COMMENT)!= 0) {
                    short code = fDOMFilter.AcceptNode(comment);
                    switch (code) {
                        case LSParserFilterConstants.FILTER_INTERRUPT:{
                            throw AbortException.INSTANCE;
                        }
                        case LSParserFilterConstants.FILTER_REJECT:{
                            // REVISIT: the constant FILTER_REJECT should be changed when new
                            // DOM LS specs gets published

                            // fall through to SKIP since comment has no children.
                        }
                            goto case LSParserFilterConstants.FILTER_SKIP; // PORT: Java falls through
                        case LSParserFilterConstants.FILTER_SKIP: {
                            // REVISIT: the constant FILTER_SKIP should be changed when new
                            // DOM LS specs gets published
                            fCurrentNode.RemoveChild(comment);
                            // make sure we don't loose chars if next event is characters()
                            fFirstChunk = true;
                            return;
                        }

                        default: {
                            // accept node
                        }
                            break; // PORT: Java falls out of the switch
                    }
                }

            }
            else {
                int comment =
                fDeferredDocumentImpl.CreateDeferredComment(text.ToString());
                fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, comment);
            }
        }

        // comment(XMLString)
        /// <summary>
        /// A processing instruction. Processing instructions consist of a
        /// target name and, optionally, text data. The data is only meaningful
        /// to the application.
        ///
        /// Typically, a processing instruction's data will contain a series
        /// of pseudo-attributes. These pseudo-attributes follow the form of
        /// element attributes but are <strong>not</strong> parsed or presented
        /// to the application as anything other than text. The application is
        /// responsible for parsing the data.
        /// </summary>
        /// <param name="target">the target</param>
        /// <param name="data">the data or null if none specified</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {

            if (fInDTD) {
                if (fInternalSubset != null && !fInDTDExternalSubset) {
                    fInternalSubset.Append("<?");
                    fInternalSubset.Append(target);
                    if (data.length > 0) {
                        fInternalSubset.Append(' ').Append(data.ch, data.offset, data.length);
                    }
                    fInternalSubset.Append("?>");
                }
                return;
            }

            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>processingInstruction ("+target+")");
            }
            if (!fDeferNodeExpansion) {
                if (fFilterReject) {
                    return;
                }
                ProcessingInstruction pi =
                fDocument.CreateProcessingInstruction(target, data.ToString());


                SetCharacterData(false);
                fCurrentNode.AppendChild(pi);
                if (fDOMFilter !=null && !fInEntityRef &&
                (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_PROCESSING_INSTRUCTION)!= 0) {
                    short code = fDOMFilter.AcceptNode(pi);
                    switch (code) {
                        case LSParserFilterConstants.FILTER_INTERRUPT:{
                            throw AbortException.INSTANCE;
                        }
                        case LSParserFilterConstants.FILTER_REJECT:{
                            // fall through to SKIP since PI has no children.
                        }
                            goto case LSParserFilterConstants.FILTER_SKIP; // PORT: Java falls through
                        case LSParserFilterConstants.FILTER_SKIP: {
                            fCurrentNode.RemoveChild(pi);
                            // fFirstChunk must be set to true so that data
                            // won't be lost in the case where the child before PI is
                            // a text node and the next event is characters.
                            fFirstChunk = true;
                            return;
                        }
                        default: {
                        }
                            break; // PORT: Java falls out of the switch
                    }
                }
            }
            else {
                int pi = fDeferredDocumentImpl.
                CreateDeferredProcessingInstruction(target, data.ToString());
                fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, pi);
            }
        }

        // processingInstruction(String,XMLString)
        /// <summary>The start of the document.</summary>
        /// <param name="locator">the system identifier of the entity if the entity is external, otherwise null</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream. This value will be
        ///        null in those situations where the entity encoding is not auto-detected (e.g. internal
        ///        entities or a document entity that is parsed from a java.io.Reader)
        /// </param>
        /// <param name="namespaceContext">
        /// the namespace context in effect at the start of this document.
        ///        This object represents the current context. Implementors of this class are
        ///        responsible for copying the namespace bindings from the current context
        ///        (and its parent contexts) if that information is important
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {

            fLocator = locator;
            if (!fDeferNodeExpansion) {
                if (fDocumentClassName.Equals(DEFAULT_DOCUMENT_CLASS_NAME, StringComparison.Ordinal)) {
                    fDocument = new DocumentImpl ();
                    fDocumentImpl = (CoreDocumentImpl)fDocument;
                    // REVISIT: when DOM Level 3 is REC rely on Document.support
                    //          instead of specific class
                    // set DOM error checking off
                    fDocumentImpl.StrictErrorChecking = false;
                    // set actual encoding
                    fDocumentImpl.InputEncoding = encoding;
                    // set documentURI
                    fDocumentImpl.DocumentURI = locator.ExpandedSystemId;
                }
                else if (fDocumentClassName.Equals(PSVI_DOCUMENT_CLASS_NAME, StringComparison.Ordinal)) {
                    fDocument = new PSVIDocumentImpl();
                    fDocumentImpl = (CoreDocumentImpl)fDocument;
                    fStorePSVI = true;
                    // REVISIT: when DOM Level 3 is REC rely on Document.support
                    //          instead of specific class
                    // set DOM error checking off
                    fDocumentImpl.StrictErrorChecking = false;
                    // set actual encoding
                    fDocumentImpl.InputEncoding = encoding;
                    // set documentURI
                    fDocumentImpl.DocumentURI = locator.ExpandedSystemId;
                }
                else {
                    // use specified document class
                    try {
                        object cl = ObjectFactory.FindClassLoader();
                        Type documentClass = ObjectFactory.FindProviderClass(fDocumentClassName,
                            cl, true);
                        fDocument = (Document)JavaClass.NewInstance(documentClass);

                        // if subclass of our own class that's cool too
                        Type defaultDocClass =
                        ObjectFactory.FindProviderClass(CORE_DOCUMENT_CLASS_NAME,
                            cl, true);
                        if (defaultDocClass.IsAssignableFrom(documentClass)) {
                            fDocumentImpl = (CoreDocumentImpl)fDocument;

                            Type psviDocClass = ObjectFactory.FindProviderClass(PSVI_DOCUMENT_CLASS_NAME,
                                cl, true);
                            if (psviDocClass.IsAssignableFrom(documentClass)) {
                                fStorePSVI = true;
                            }

                            // REVISIT: when DOM Level 3 is REC rely on
                            //          Document.support instead of specific class
                            // set DOM error checking off
                            fDocumentImpl.StrictErrorChecking = false;
                            // set actual encoding
                            fDocumentImpl.InputEncoding = encoding;
                            // set documentURI
                            if (locator != null) {
                                fDocumentImpl.DocumentURI = locator.ExpandedSystemId;
                            }
                        }
                    }
                    catch (TypeLoadException) {
                        // won't happen we already checked that earlier
                    }
                    catch (Exception) {
                        throw new Exception (
                            DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "CannotCreateDocumentClass",
                            new object [] {fDocumentClassName}));
                    }
                }
                fCurrentNode = fDocument;
            }
            else {
                fDeferredDocumentImpl = new DeferredDocumentImpl (fNamespaceAware);
                fDocument = fDeferredDocumentImpl;
                fDocumentIndex = fDeferredDocumentImpl.CreateDeferredDocument();
                // REVISIT: strict error checking is not implemented in deferred dom.
                //          Document.support instead of specific class

                // set actual encoding
                fDeferredDocumentImpl.InputEncoding = encoding;
                // set documentURI
                fDeferredDocumentImpl.DocumentURI = locator.ExpandedSystemId;
                fCurrentNodeIndex = fDocumentIndex;

            }
        }

        // startDocument(String,String)
        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">the XML version</param>
        /// <param name="encoding">the IANA encoding name of the document, or null if not specified</param>
        /// <param name="standalone">the standalone value, or null if not specified</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
            if (!fDeferNodeExpansion) {
                // REVISIT: when DOM Level 3 is REC rely on Document.support
                //          instead of specific class
                if (fDocumentImpl != null) {
                    if (version != null)
                        fDocumentImpl.XmlVersion = version;
                    fDocumentImpl.XmlEncoding = encoding;
                    fDocumentImpl.XmlStandalone = "yes".Equals(standalone, StringComparison.Ordinal);
                }
            }
            else {
                if (version != null)
                    fDeferredDocumentImpl.XmlVersion = version;
                fDeferredDocumentImpl.XmlEncoding = encoding;
                fDeferredDocumentImpl.XmlStandalone = "yes".Equals(standalone, StringComparison.Ordinal);
            }
        }

        // xmlDecl(String,String,String)
        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">the name of the root element</param>
        /// <param name="publicId">
        /// the public identifier if an external DTD or null
        ///                    if the external DTD is specified using SYSTEM
        /// </param>
        /// <param name="systemId">the system identifier if an external DTD, null otherwise</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {

            if (!fDeferNodeExpansion) {
                if (fDocumentImpl != null) {
                    fDocumentType = fDocumentImpl.CreateDocumentType(
                    rootElement, publicId, systemId);
                    fCurrentNode.AppendChild(fDocumentType);
                }
            }
            else {
                fDocumentTypeIndex = fDeferredDocumentImpl.
                CreateDeferredDocumentType(rootElement, publicId, systemId);
                fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, fDocumentTypeIndex);
            }
        }

        // doctypeDecl(String,String,String)
        /// <summary>
        /// The start of an element. If the document specifies the start element
        /// by using an empty tag, then the startElement method will immediately
        /// be followed by the endElement method, with no intervening methods.
        /// </summary>
        /// <param name="element">the name of the element</param>
        /// <param name="attributes">the element attributes</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>startElement ("+element.rawname+")");
            }
            if (!fDeferNodeExpansion) {
                if (fFilterReject) {
                    ++fRejectedElementDepth;
                    return;
                }
                Element el = CreateElementNode(element);
                int attrCount = attributes.Length;
                bool seenSchemaDefault = false;
                for (int i = 0; i < attrCount; i++) {
                    attributes.GetName(i, fAttrQName);
                    Attr attr = CreateAttrNode(fAttrQName);

                    string attrValue = attributes.GetValue(i);

                    AttributePSVI attrPSVI =(AttributePSVI) attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_PSVI);
                    if (fStorePSVI && attrPSVI != null){
                        ((PSVIAttrNSImpl) attr).SetPSVI(attrPSVI);
                    }

                    attr.Value = attrValue;
                    bool specified = attributes.IsSpecified(i);
                    // Take special care of schema defaulted attributes. Calling the
                    // non-namespace aware setAttributeNode() method could overwrite
                    // another attribute with the same local name.
                    if (!specified && (seenSchemaDefault || (fAttrQName.uri != null &&
                        fAttrQName.uri != NamespaceContextConstants.XMLNS_URI && fAttrQName.prefix == null))) {
                        el.SetAttributeNodeNS(attr);
                        seenSchemaDefault = true;
                    }
                    else {
                        el.SetAttributeNode(attr);
                    }
                    // NOTE: The specified value MUST be set after you set
                    //       the node value because that turns the "specified"
                    //       flag to "true" which may overwrite a "false"
                    //       value from the attribute list. -Ac
                    if (fDocumentImpl != null) {
                        AttrImpl attrImpl = (AttrImpl) attr;
                        object type = null;
                        bool id = false;

                        // REVISIT: currently it is possible that someone turns off
                        // namespaces and turns on xml schema validation
                        // To avoid classcast exception in AttrImpl check for namespaces
                        // however the correct solution should probably disallow setting
                        // namespaces to false when schema processing is turned on.
                        if (attrPSVI != null && fNamespaceAware) {
                            // XML Schema
                            type = attrPSVI.MemberTypeDefinition;
                            if (type == null) {
                                type = attrPSVI.TypeDefinition;
                                if (type != null) {
                                    id = ((XSSimpleType) type).IsIDType;
                                    attrImpl.SetType(type);
                                }
                            }
                            else {
                                id = ((XSSimpleType) type).IsIDType;
                                attrImpl.SetType(type);
                            }
                        }
                        else {
                            // DTD
                            bool isDeclared = true.Equals(attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_DECLARED));
                            // For DOM Level 3 TypeInfo, the type name must
                            // be null if this attribute has not been declared
                            // in the DTD.
                            if (isDeclared) {
                                type = attributes.GetType(i);
                                id = "ID".Equals(type);
                            }
                            attrImpl.SetType(type);
                        }

                        if (id) {
                            ((ElementImpl) el).SetIdAttributeNode(attr, true);
                        }

                        attrImpl.Specified = specified;
                        // REVISIT: Handle entities in attribute value.
                    }
                }
                SetCharacterData(false);

                if (augs != null) {
                    ElementPSVI elementPSVI = (ElementPSVI)augs.GetItem(Constants.ELEMENT_PSVI);
                    if (elementPSVI != null && fNamespaceAware) {
                        XSTypeDefinition type = elementPSVI.MemberTypeDefinition;
                        if (type == null) {
                            type = elementPSVI.TypeDefinition;
                        }
                        ((ElementNSImpl)el).SetType(type);
                    }
                }


                // filter nodes
                if (fDOMFilter != null && !fInEntityRef) {
                    if (fRoot == null) {
                        // fill value of the root element
                        fRoot = el;
                    } else {
                        short code = fDOMFilter.StartElement(el);
                        switch (code) {
                            case LSParserFilterConstants.FILTER_INTERRUPT :
                                {
                                    throw AbortException.INSTANCE;
                                }
                            case LSParserFilterConstants.FILTER_REJECT :
                                {
                                    fFilterReject = true;
                                    fRejectedElementDepth = 0;
                                    return;
                                }
                            case LSParserFilterConstants.FILTER_SKIP :
                                {
                                    // make sure that if any char data is available
                                    // the fFirstChunk is true, so that if the next event
                                    // is characters(), and the last node is text, we will copy
                                    // the value already in the text node to fStringBuffer
                                    // (not to lose it).
                                    fFirstChunk = true;
                                    fSkippedElemStack.Push(true);
                                    return;
                                }
                            default :
                                {
                                    if (!fSkippedElemStack.JavaIsEmpty()) {
                                        fSkippedElemStack.Push(false);
                                    }
                                }
                                break; // PORT: Java falls out of the switch
                        }
                    }
                }
                fCurrentNode.AppendChild(el);
                fCurrentNode = el;
            }
            else {
                int el = fDeferredDocumentImpl.CreateDeferredElement(fNamespaceAware ?
                        element.uri : null, element.rawname);
                object type = null;
                int attrCount = attributes.Length;
                // Need to loop in reverse order so that the attributes
                // are processed in document order when the DOM is expanded.
                for (int i = attrCount - 1; i >= 0; --i) {

                    // set type information
                    AttributePSVI attrPSVI = (AttributePSVI)attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_PSVI);
                    bool id = false;

                    // REVISIT: currently it is possible that someone turns off
                    // namespaces and turns on xml schema validation
                    // To avoid classcast exception in AttrImpl check for namespaces
                    // however the correct solution should probably disallow setting
                    // namespaces to false when schema processing is turned on.
                    if (attrPSVI != null && fNamespaceAware) {
                        // XML Schema
                        type = attrPSVI.MemberTypeDefinition;
                        if (type == null) {
                            type = attrPSVI.TypeDefinition;
                            if (type != null){
                                id = ((XSSimpleType) type).IsIDType;
                            }
                        }
                        else {
                            id = ((XSSimpleType) type).IsIDType;
                        }
                    }
                    else {
                        // DTD
                        bool isDeclared = true.Equals(attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_DECLARED));
                        // For DOM Level 3 TypeInfo, the type name must
                        // be null if this attribute has not been declared
                        // in the DTD.
                        if (isDeclared) {
                            type = attributes.GetType(i);
                            id = "ID".Equals(type);
                        }
                    }

                    // create attribute
                    fDeferredDocumentImpl.SetDeferredAttribute(
                    el,
                    attributes.GetQName(i),
                    attributes.GetURI(i),
                    attributes.GetValue(i),
                    attributes.IsSpecified(i),
                    id,
                    type);
                }

                fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, el);
                fCurrentNodeIndex = el;
            }
        }

        // startElement(QName,XMLAttributes)
        /// <summary>An empty element.</summary>
        /// <param name="element">the name of the element</param>
        /// <param name="attributes">the element attributes</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            StartElement(element, attributes, augs);
            EndElement(element, augs);
        }

        // emptyElement(QName,XMLAttributes)
        /// <summary>Character content.</summary>
        /// <param name="text">the content</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void Characters(XMLString text, Augmentations augs)
        {

            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>characters(): "+text.ToString());
            }

            if (!fDeferNodeExpansion) {

                if (fFilterReject) {
                    return;
                }
                if (fInCDATASection && fCreateCDATANodes) {
                    if (fCurrentCDATASection == null) {
                        fCurrentCDATASection = fDocument.CreateCDATASection("");
                        fCurrentNode.AppendChild(fCurrentCDATASection);
                        fCurrentNode = fCurrentCDATASection;
                    }
                    if (text.length > 0) {
                        fStringBuffer.Append(text.ch, text.offset, text.length);
                    }
                }
                else if (!fInDTD) {
                    // if type is union (XML Schema) it is possible that we receive
                    // character call with empty data
                    if (text.length == 0) {
                        return;
                    }

                    Node child = fCurrentNode.LastChild;
                    if (child != null && child.NodeType == NodeConstants.TEXT_NODE) {
                        // collect all the data into the string buffer.
                        if (fFirstChunk) {
                            if (fDocumentImpl != null) {
                                fStringBuffer.Append(((TextImpl)child).RemoveData());
                            } else {
                                fStringBuffer.Append(((Text)child).Data);
                                ((Text)child).NodeValue = null;
                            }
                            fFirstChunk = false;
                        }
                        if (text.length > 0) {
                            fStringBuffer.Append(text.ch, text.offset, text.length);
                        }
                    }
                    else {
                        fFirstChunk = true;
                        Text textNode = fDocument.CreateTextNode(text.ToString());
                        fCurrentNode.AppendChild(textNode);
                    }

                }
            }
            else {
                // The Text and CDATASection normalization is taken care of within
                // the DOM in the deferred case.
                if (fInCDATASection && fCreateCDATANodes) {
                    if (fCurrentCDATASectionIndex == -1) {
                        int cs = fDeferredDocumentImpl.
                        CreateDeferredCDATASection(text.ToString());

                        fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, cs);
                        fCurrentCDATASectionIndex = cs;
                        fCurrentNodeIndex = cs;
                    }
                    else {
                        int txt = fDeferredDocumentImpl.
                        CreateDeferredTextNode(text.ToString(), false);
                        fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, txt);
                    }
                } else if (!fInDTD) {
                    // if type is union (XML Schema) it is possible that we receive
                    // character call with empty data
                    if (text.length == 0) {
                        return;
                    }

                    string value = text.ToString();
                    int txt = fDeferredDocumentImpl.
                    CreateDeferredTextNode(value, false);
                    fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, txt);

                }
            }
        }

        // characters(XMLString)
        /// <summary>
        /// Ignorable whitespace. For this method to be called, the document
        /// source must have some way of determining that the text containing
        /// only whitespace characters should be considered ignorable. For
        /// example, the validator can determine if a length of whitespace
        /// characters in the document are ignorable based on the element
        /// content model.
        /// </summary>
        /// <param name="text">the ignorable whitespace</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {

            if (!fIncludeIgnorableWhitespace || fFilterReject) {
                return;
            }
            if (!fDeferNodeExpansion) {
                Node child = fCurrentNode.LastChild;
                if (child != null && child.NodeType == NodeConstants.TEXT_NODE) {
                    Text textNode = (Text)child;
                    textNode.AppendData(text.ToString());
                }
                else {
                    Text textNode = fDocument.CreateTextNode(text.ToString());
                    if (fDocumentImpl != null) {
                        TextImpl textNodeImpl = (TextImpl)textNode;
                        textNodeImpl.IsIgnorableWhitespace = true;
                    }
                    fCurrentNode.AppendChild(textNode);
                }
            }
            else {
                // The Text normalization is taken care of within the DOM in the
                // deferred case.
                int txt = fDeferredDocumentImpl.
                CreateDeferredTextNode(text.ToString(), true);
                fDeferredDocumentImpl.AppendChild(fCurrentNodeIndex, txt);
            }
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The end of an element.</summary>
        /// <param name="element">the name of the element</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndElement(QName element, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>endElement ("+element.rawname+")");
            }
            if (!fDeferNodeExpansion) {

                // REVISIT: Should this happen after we call the filter?
                if (augs != null && fDocumentImpl != null && (fNamespaceAware || fStorePSVI)) {
                    ElementPSVI elementPSVI = (ElementPSVI) augs.GetItem(Constants.ELEMENT_PSVI);
                    if (elementPSVI != null) {
                        // Updating TypeInfo. If the declared type is a union the
                        // [member type definition] will only be available at the
                        // end of an element.
                        if (fNamespaceAware) {
                            XSTypeDefinition type = elementPSVI.MemberTypeDefinition;
                            if (type == null) {
                                type = elementPSVI.TypeDefinition;
                            }
                            ((ElementNSImpl)fCurrentNode).SetType(type);
                        }
                        if (fStorePSVI) {
                            ((PSVIElementNSImpl)fCurrentNode).SetPSVI(elementPSVI);
                        }
                    }
                }

                if (fDOMFilter != null) {
                    if (fFilterReject) {
                        if (fRejectedElementDepth-- == 0) {
                            fFilterReject = false;
                        }
                        return;
                    }
                    if (!fSkippedElemStack.JavaIsEmpty()) {
                        if (true.Equals(fSkippedElemStack.Pop())) {
                            return;
                        }
                    }
                    SetCharacterData(false);
                    if ((fCurrentNode != fRoot) && !fInEntityRef && (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_ELEMENT)!=0) {
                        short code = fDOMFilter.AcceptNode(fCurrentNode);
                        switch (code) {
                            case LSParserFilterConstants.FILTER_INTERRUPT:{
                                throw AbortException.INSTANCE;
                            }
                            case LSParserFilterConstants.FILTER_REJECT:{
                                Node parent = fCurrentNode.ParentNode;
                                parent.RemoveChild(fCurrentNode);
                                fCurrentNode = parent;
                                return;
                            }
                            case LSParserFilterConstants.FILTER_SKIP: {
                                // make sure that if any char data is available
                                // the fFirstChunk is true, so that if the next event
                                // is characters(), and the last node is text, we will copy
                                // the value already in the text node to fStringBuffer
                                // (not to lose it).
                                fFirstChunk = true;

                                // replace children
                                Node parent = fCurrentNode.ParentNode;
                                NodeList ls = fCurrentNode.ChildNodes;
                                int length = ls.Length;

                                for (int i=0;i<length;i++) {
                                    parent.AppendChild(ls.Item(0));
                                }
                                parent.RemoveChild(fCurrentNode);
                                fCurrentNode = parent;

                                return;
                            }

                            default: { }
                                break; // PORT: Java falls out of the switch
                        }
                    }
                    fCurrentNode = fCurrentNode.ParentNode;

                } // end-if DOMFilter
                else {
                    SetCharacterData(false);
                    fCurrentNode = fCurrentNode.ParentNode;
                }

            }
            else {
                if (augs != null) {
                    ElementPSVI elementPSVI = (ElementPSVI) augs.GetItem(Constants.ELEMENT_PSVI);
                    if (elementPSVI != null) {
                        // Setting TypeInfo. If the declared type is a union the
                        // [member type definition] will only be available at the
                        // end of an element.
                        XSTypeDefinition type = elementPSVI.MemberTypeDefinition;
                        if (type == null) {
                            type = elementPSVI.TypeDefinition;
                        }
                        fDeferredDocumentImpl.SetTypeInfo(fCurrentNodeIndex, type);
                    }
                }
                fCurrentNodeIndex =
                    fDeferredDocumentImpl.GetParentNode(fCurrentNodeIndex, false);
            }
        }

        // endElement(QName)
        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartCDATA(Augmentations augs)
        {

            fInCDATASection = true;
            if (!fDeferNodeExpansion) {
                if (fFilterReject) {
                    return;
                }
                if (fCreateCDATANodes) {
                    SetCharacterData(false);
                }
            }
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndCDATA(Augmentations augs)
        {

            fInCDATASection = false;
            if (!fDeferNodeExpansion) {

                if (fFilterReject) {
                    return;
                }

                if (fCurrentCDATASection !=null) {

                    if (fStringBuffer.Length > 0) {
                        fCurrentCDATASection.Data = fStringBuffer.ToString();
                        fStringBuffer.Length = 0;
                    }

                    if (fDOMFilter !=null && !fInEntityRef &&
                    (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_CDATA_SECTION)!= 0) {
                        short code = fDOMFilter.AcceptNode(fCurrentCDATASection);
                        switch (code) {
                            case LSParserFilterConstants.FILTER_INTERRUPT:{
                                throw AbortException.INSTANCE;
                            }
                            case LSParserFilterConstants.FILTER_REJECT:{
                                // fall through to SKIP since CDATA section has no children.
                            }
                                goto case LSParserFilterConstants.FILTER_SKIP; // PORT: Java falls through
                            case LSParserFilterConstants.FILTER_SKIP: {
                                Node parent = fCurrentNode.ParentNode;
                                parent.RemoveChild(fCurrentCDATASection);
                                fCurrentNode = parent;
                                return;
                            }

                            default: {
                                // accept node
                            }
                                break; // PORT: Java falls out of the switch
                        }
                    }

                    fCurrentNode = fCurrentNode.ParentNode;
                    fCurrentCDATASection = null;
                }
            }
            else {
                if (fCurrentCDATASectionIndex !=-1) {
                    fCurrentNodeIndex =
                    fDeferredDocumentImpl.GetParentNode(fCurrentNodeIndex, false);
                    fCurrentCDATASectionIndex = -1;
                }
            }
        }

        // endCDATA()
        /// <summary>The end of the document.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndDocument(Augmentations augs)
        {

            if (!fDeferNodeExpansion) {
                // REVISIT: when DOM Level 3 is REC rely on Document.support
                //          instead of specific class
                // set the actual encoding and set DOM error checking back on
                if (fDocumentImpl != null) {
                    if (fLocator != null) {
                        fDocumentImpl.InputEncoding = fLocator.Encoding;
                    }
                    fDocumentImpl.StrictErrorChecking = true;
                }
                fCurrentNode = null;
            }
            else {
                // set the actual encoding
                if (fLocator != null) {
                    fDeferredDocumentImpl.InputEncoding = fLocator.Encoding;
                }
                fCurrentNodeIndex = -1;
            }
        }

        // endDocument()
        /// <summary>
        /// This method notifies the end of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndGeneralEntity(string name, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>endGeneralEntity: ("+name+")");
            }
            if (!fDeferNodeExpansion) {

                if (fFilterReject) {
                    return;
                }
                SetCharacterData(true);

                if (fDocumentType != null) {
                    // get current entity declaration
                    NamedNodeMap entities = fDocumentType.Entities;
                    fCurrentEntityDecl = (EntityImpl) entities.GetNamedItem(name);
                    if (fCurrentEntityDecl != null) {
                        if (fCurrentEntityDecl != null && fCurrentEntityDecl.FirstChild == null) {
                            fCurrentEntityDecl.SetReadOnly(false, true);
                            Node child = fCurrentNode.FirstChild;
                            while (child != null) {
                                Node copy = child.CloneNode(true);
                                fCurrentEntityDecl.AppendChild(copy);
                                child = child.NextSibling;
                            }
                            fCurrentEntityDecl.SetReadOnly(true, true);

                            //entities.setNamedItem(fCurrentEntityDecl);
                        }
                        fCurrentEntityDecl = null;
                    }

                }
                fInEntityRef = false;
                bool removeEntityRef = false;
                if (fCreateEntityRefNodes) {
                    if (fDocumentImpl != null) {
                        // Make entity ref node read only
                        ((NodeImpl)fCurrentNode).SetReadOnly(true, true);
                    }

                    if (fDOMFilter !=null &&
                    (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_ENTITY_REFERENCE)!= 0) {
                        short code = fDOMFilter.AcceptNode(fCurrentNode);
                        switch (code) {
                            case LSParserFilterConstants.FILTER_INTERRUPT:{
                                throw AbortException.INSTANCE;
                            }
                            case LSParserFilterConstants.FILTER_REJECT:{
                                Node parent = fCurrentNode.ParentNode;
                                parent.RemoveChild(fCurrentNode);
                                fCurrentNode = parent;
                                return;

                            }
                            case LSParserFilterConstants.FILTER_SKIP: {
                                // make sure we don't loose chars if next event is characters()
                                fFirstChunk = true;
                                removeEntityRef = true;
                                break;
                            }

                            default: {
                                fCurrentNode = fCurrentNode.ParentNode;
                            }
                                break; // PORT: Java falls out of the switch
                        }
                    } else {
                        fCurrentNode = fCurrentNode.ParentNode;
                    }
                }

                if (!fCreateEntityRefNodes || removeEntityRef) {
                    // move entity reference children to the list of
                    // siblings of its parent and remove entity reference
                    NodeList children = fCurrentNode.ChildNodes;
                    Node parent = fCurrentNode.ParentNode;
                    int length = children.Length;
                    if (length > 0) {

                        // get previous sibling of the entity reference
                        Node node = fCurrentNode.PreviousSibling;
                        // normalize text nodes
                        Node child = children.Item(0);
                        if (node != null && node.NodeType == NodeConstants.TEXT_NODE &&
                        child.NodeType == NodeConstants.TEXT_NODE) {
                            ((Text)node).AppendData(child.NodeValue);
                            fCurrentNode.RemoveChild(child);

                        } else {
                            node = parent.InsertBefore(child, fCurrentNode);
                            HandleBaseURI(node);
                        }

                        for (int i=1;i <length;i++) {
                            node = parent.InsertBefore(children.Item(0), fCurrentNode);
                            HandleBaseURI(node);
                        }
                    } // length > 0
                    parent.RemoveChild(fCurrentNode);
                    fCurrentNode = parent;
                }
            }
            else {

                if (fDocumentTypeIndex != -1) {
                    // find corresponding Entity decl
                    int node = fDeferredDocumentImpl.GetLastChild(fDocumentTypeIndex, false);
                    while (node != -1) {
                        short nodeType = fDeferredDocumentImpl.GetNodeType(node, false);
                        if (nodeType == NodeConstants.ENTITY_NODE) {
                            string nodeName =
                            fDeferredDocumentImpl.GetNodeName(node, false);
                            if (nodeName.Equals(name, StringComparison.Ordinal)) {
                                fDeferredEntityDecl = node;
                                break;
                            }
                        }
                        node = fDeferredDocumentImpl.GetRealPrevSibling(node, false);
                    }
                }

                if (fDeferredEntityDecl != -1 &&
                fDeferredDocumentImpl.GetLastChild(fDeferredEntityDecl, false) == -1) {
                    // entity definition exists and it does not have any children
                    int prevIndex = -1;
                    int childIndex = fDeferredDocumentImpl.GetLastChild(fCurrentNodeIndex, false);
                    while (childIndex != -1) {
                        int cloneIndex = fDeferredDocumentImpl.CloneNode(childIndex, true);
                        fDeferredDocumentImpl.InsertBefore(fDeferredEntityDecl, cloneIndex, prevIndex);
                        prevIndex = cloneIndex;
                        childIndex = fDeferredDocumentImpl.GetRealPrevSibling(childIndex, false);
                    }
                }
                if (fCreateEntityRefNodes) {
                    fCurrentNodeIndex =
                    fDeferredDocumentImpl.GetParentNode(fCurrentNodeIndex,
                    false);
                } else { //!fCreateEntityRefNodes
                    // move children of entity ref before the entity ref.
                    // remove entity ref.

                    // holds a child of entity ref
                    int childIndex = fDeferredDocumentImpl.GetLastChild(fCurrentNodeIndex, false);
                    int parentIndex =
                    fDeferredDocumentImpl.GetParentNode(fCurrentNodeIndex,
                    false);

                    int prevIndex = fCurrentNodeIndex;
                    int lastChild = childIndex;
                    int sibling = -1;
                    while (childIndex != -1) {
                        HandleBaseURI(childIndex);
                        sibling = fDeferredDocumentImpl.GetRealPrevSibling(childIndex, false);
                        fDeferredDocumentImpl.InsertBefore(parentIndex, childIndex, prevIndex);
                        prevIndex = childIndex;
                        childIndex = sibling;
                    }
                    if(lastChild != -1)
                        fDeferredDocumentImpl.SetAsLastChild(parentIndex, lastChild);
                    else{
                        sibling = fDeferredDocumentImpl.GetRealPrevSibling(prevIndex, false);
                        fDeferredDocumentImpl.SetAsLastChild(parentIndex, sibling);
                    }
                    fCurrentNodeIndex = parentIndex;
                }
                fDeferredEntityDecl = -1;
            }
        }

        // endGeneralEntity(String, Augmentations)
        /// <summary>
        /// Record baseURI information for the Element (by adding xml:base attribute)
        /// or for the ProcessingInstruction (by setting a baseURI field) Non-deferred DOM.
        /// </summary>
        /// <param name="node">the Node on which to set the <c>xml:base</c> attribute, if required</param>
        protected internal void HandleBaseURI(Node node)
        {
            if (fDocumentImpl != null) {
                // REVISIT: remove dependency on our implementation when
                //          DOM L3 becomes REC

                string baseURI = null;
                short nodeType = node.NodeType;

                if (nodeType == NodeConstants.ELEMENT_NODE) {
                    // if an element already has xml:base attribute
                    // do nothing
                    if (fNamespaceAware) {
                        if (((Element)node).GetAttributeNodeNS("http://www.w3.org/XML/1998/namespace","base")!=null) {
                            return;
                        }
                    } else if (((Element)node).GetAttributeNode("xml:base") != null) {
                        return;
                    }
                    // retrieve the baseURI from the entity reference
                    baseURI = ((EntityReferenceImpl)fCurrentNode).BaseURI;
                    if (baseURI !=null && !baseURI.Equals(fDocumentImpl.DocumentURI, StringComparison.Ordinal)) {
                        if (fNamespaceAware) {
                            ((Element)node).SetAttributeNS("http://www.w3.org/XML/1998/namespace", "xml:base", baseURI);
                        } else {
                            ((Element)node).SetAttribute("xml:base", baseURI);
                        }
                    }
                }
                else if (nodeType == NodeConstants.PROCESSING_INSTRUCTION_NODE) {

                    baseURI = ((EntityReferenceImpl)fCurrentNode).BaseURI;
                    if (baseURI !=null && fErrorHandler != null) {
                        DOMErrorImpl error = new DOMErrorImpl ();
                        error.fType = "pi-base-uri-not-preserved";
                        error.fRelatedData = baseURI;
                        error.fSeverity = DOMErrorConstants.SEVERITY_WARNING;
                        fErrorHandler.ErrorHandler.HandleError(error);
                    }
                }
            }
        }

        /// <summary>
        /// Record baseURI information for the Element (by adding xml:base attribute)
        /// or for the ProcessingInstruction (by setting a baseURI field) Deferred DOM.
        /// </summary>
        /// <param name="node">the index of the Node on which to set the <c>xml:base</c> attribute, if required</param>
        protected internal void HandleBaseURI(int node)
        {
            short nodeType = fDeferredDocumentImpl.GetNodeType(node, false);

            if (nodeType == NodeConstants.ELEMENT_NODE) {
                string baseURI = fDeferredDocumentImpl.GetNodeValueString(fCurrentNodeIndex, false);
                if (baseURI == null) {
                    baseURI = fDeferredDocumentImpl.GetDeferredEntityBaseURI(fDeferredEntityDecl);
                }
                if (baseURI !=null && !baseURI.Equals(fDeferredDocumentImpl.DocumentURI, StringComparison.Ordinal)) {
                    fDeferredDocumentImpl.SetDeferredAttribute(node,
                    "xml:base",
                    "http://www.w3.org/XML/1998/namespace",
                    baseURI,
                    true);
                }
            }
            else if (nodeType == NodeConstants.PROCESSING_INSTRUCTION_NODE) {


                // retrieve baseURI from the entity reference
                string baseURI = fDeferredDocumentImpl.GetNodeValueString(fCurrentNodeIndex, false);

                if (baseURI == null) {
                    // try baseURI of the entity declaration
                    baseURI = fDeferredDocumentImpl.GetDeferredEntityBaseURI(fDeferredEntityDecl);
                }

                if (baseURI != null && fErrorHandler != null) {
                    DOMErrorImpl error = new DOMErrorImpl ();
                    error.fType = "pi-base-uri-not-preserved";
                    error.fRelatedData = baseURI;
                    error.fSeverity = DOMErrorConstants.SEVERITY_WARNING;
                    fErrorHandler.ErrorHandler.HandleError(error);
                }
            }
        }

        //
        // XMLDTDHandler methods
        //
        /// <summary>The start of the DTD.</summary>
        /// <param name="locator">
        /// the document locator, or null if the document
        ///                 location cannot be reported during the parsing of
        ///                 the document DTD. However, it is <em>strongly</em>
        ///                 recommended that a locator be supplied that can
        ///                 at least report the base URI of the DTD.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartDTD(XMLLocator locator, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>startDTD");
                if (DEBUG_BASEURI) {
                    Console.Out.WriteLine("   expandedSystemId: "+locator.ExpandedSystemId);
                    Console.Out.WriteLine("   baseURI:"+ locator.BaseSystemId);
                }
            }

            fInDTD = true;
            if (locator != null) {
                fBaseURIStack.Push(locator.BaseSystemId);
            }
            if (fDeferNodeExpansion || fDocumentImpl != null) {
                fInternalSubset = new StringBuilder (1024);
            }
        }

        // startDTD(XMLLocator)
        /// <summary>The end of the DTD.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndDTD(Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>endDTD()");
            }
            fInDTD = false;
            if (!fBaseURIStack.JavaIsEmpty()) {
                fBaseURIStack.Pop();
            }
            string internalSubset = fInternalSubset != null && fInternalSubset.Length > 0
            ? fInternalSubset.ToString() : null;
            if (fDeferNodeExpansion) {
                if (internalSubset != null) {
                    fDeferredDocumentImpl.SetInternalSubset(fDocumentTypeIndex, internalSubset);
                }
            }
            else if (fDocumentImpl != null) {
                if (internalSubset != null) {
                    ((DocumentTypeImpl)fDocumentType).InternalSubset = internalSubset;
                }
            }
        }

        // endDTD()
        /// <summary>The start of a conditional section.</summary>
        /// <param name="type">
        /// the type of the conditional section. This value will either be
        ///             CONDITIONAL_INCLUDE or CONDITIONAL_IGNORE
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDHandler.CONDITIONAL_INCLUDE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDHandler.CONDITIONAL_IGNORE"/>
        public override void StartConditional(short type, Augmentations augs)
        {
        }

        // startConditional(short)
        /// <summary>The end of a conditional section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndConditional(Augmentations augs)
        {
        }

        // endConditional()
        /// <summary>The start of the DTD external subset.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>startExternalSubset");
                if (DEBUG_BASEURI) {
                    Console.Out.WriteLine("   expandedSystemId: "+identifier.ExpandedSystemId);
                    Console.Out.WriteLine("   baseURI:"+ identifier.BaseSystemId);
                }
            }
            fBaseURIStack.Push(identifier.BaseSystemId);
            fInDTDExternalSubset = true;
        }

        // startExternalSubset(Augmentations)
        /// <summary>The end of the DTD external subset.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndExternalSubset(Augmentations augs)
        {
            fInDTDExternalSubset = false;
            fBaseURIStack.Pop();
        }

        // endExternalSubset(Augmentations)
        /// <summary>An internal entity declaration.</summary>
        /// <param name="name">
        /// the name of the entity. Parameter entity names start with '%', whereas
        ///             the name of a general entity is just the entity name.
        /// </param>
        /// <param name="text">the value of the entity</param>
        /// <param name="nonNormalizedText">
        /// The non-normalized value of the entity. This value contains
        ///             the same sequence of characters that was in the internal entity declaration,
        ///             without any entity references expanded.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augs)
        {

            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>internalEntityDecl: "+name);
                if (DEBUG_BASEURI) {
                    Console.Out.WriteLine("   baseURI:"+ (string)fBaseURIStack.Peek());
                }
            }
            // internal subset string
            if (fInternalSubset != null && !fInDTDExternalSubset) {
                fInternalSubset.Append("<!ENTITY ");
                if (name.StartsWith("%", StringComparison.Ordinal)) {
                    fInternalSubset.Append("% ");
                    fInternalSubset.Append(name.Substring(1));
                }
                else {
                    fInternalSubset.Append(name);
                }
                fInternalSubset.Append(' ');
                string value = nonNormalizedText.ToString();
                bool singleQuote = value.IndexOf('\'') == -1;
                fInternalSubset.Append(singleQuote ? '\'' : '"');
                fInternalSubset.Append(value);
                fInternalSubset.Append(singleQuote ? '\'' : '"');
                fInternalSubset.Append(">\n");
            }

            // NOTE: We only know how to create these nodes for the Xerces
            //       DOM implementation because DOM Level 2 does not specify
            //       that functionality. -Ac

            // create full node
            // don't add parameter entities!
            if(name.StartsWith("%", StringComparison.Ordinal))
                return;
            if (fDocumentType != null) {
                NamedNodeMap entities = fDocumentType.Entities;
                EntityImpl entity = (EntityImpl)entities.GetNamedItem(name);
                if (entity == null) {
                    entity = (EntityImpl)fDocumentImpl.CreateEntity(name);
                    entity.SetBaseURI((string)fBaseURIStack.Peek());
                    entities.SetNamedItem(entity);
                }
            }

            // create deferred node
            if (fDocumentTypeIndex != -1) {
                bool found = false;
                int node = fDeferredDocumentImpl.GetLastChild(fDocumentTypeIndex, false);
                while (node != -1) {
                    short nodeType = fDeferredDocumentImpl.GetNodeType(node, false);
                    if (nodeType == NodeConstants.ENTITY_NODE) {
                        string nodeName = fDeferredDocumentImpl.GetNodeName(node, false);
                        if (nodeName.Equals(name, StringComparison.Ordinal)) {
                            found = true;
                            break;
                        }
                    }
                    node = fDeferredDocumentImpl.GetRealPrevSibling(node, false);
                }
                if (!found) {
                    int entityIndex =
                    fDeferredDocumentImpl.CreateDeferredEntity(name, null, null, null, (string)fBaseURIStack.Peek());
                    fDeferredDocumentImpl.AppendChild(fDocumentTypeIndex, entityIndex);
                }
            }
        }

        // internalEntityDecl(String,XMLString,XMLString)
        /// <summary>An external entity declaration.</summary>
        /// <param name="name">
        /// the name of the entity. Parameter entity names start with '%', whereas the
        ///             name of a general entity is just the entity name
        /// </param>
        /// <param name="identifier">an object containing all location information pertinent to this notation</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {


            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>externalEntityDecl: "+name);
                if (DEBUG_BASEURI) {
                    Console.Out.WriteLine("   expandedSystemId:"+ identifier.ExpandedSystemId);
                    Console.Out.WriteLine("   baseURI:"+ identifier.BaseSystemId);
                }
            }
            // internal subset string
            string publicId = identifier.PublicId;
            string literalSystemId = identifier.LiteralSystemId;
            if (fInternalSubset != null && !fInDTDExternalSubset) {
                fInternalSubset.Append("<!ENTITY ");
                if (name.StartsWith("%", StringComparison.Ordinal)) {
                    fInternalSubset.Append("% ");
                    fInternalSubset.Append(name.Substring(1));
                }
                else {
                    fInternalSubset.Append(name);
                }
                fInternalSubset.Append(' ');
                if (publicId != null) {
                    fInternalSubset.Append("PUBLIC '");
                    fInternalSubset.Append(publicId);
                    fInternalSubset.Append("' '");
                }
                else {
                    fInternalSubset.Append("SYSTEM '");
                }
                fInternalSubset.Append(literalSystemId);
                fInternalSubset.Append("'>\n");
            }

            // NOTE: We only know how to create these nodes for the Xerces
            //       DOM implementation because DOM Level 2 does not specify
            //       that functionality. -Ac

            // create full node
            // don't add parameter entities!
            if(name.StartsWith("%", StringComparison.Ordinal))
                return;
            if (fDocumentType != null) {
                NamedNodeMap entities = fDocumentType.Entities;
                EntityImpl entity = (EntityImpl)entities.GetNamedItem(name);
                if (entity == null) {
                    entity = (EntityImpl)fDocumentImpl.CreateEntity(name);
                    entity.PublicId = publicId;
                    entity.SystemId = literalSystemId;
                    entity.SetBaseURI(identifier.BaseSystemId);
                    entities.SetNamedItem(entity);
                }
            }

            // create deferred node
            if (fDocumentTypeIndex != -1) {
                bool found = false;
                int nodeIndex = fDeferredDocumentImpl.GetLastChild(fDocumentTypeIndex, false);
                while (nodeIndex != -1) {
                    short nodeType = fDeferredDocumentImpl.GetNodeType(nodeIndex, false);
                    if (nodeType == NodeConstants.ENTITY_NODE) {
                        string nodeName = fDeferredDocumentImpl.GetNodeName(nodeIndex, false);
                        if (nodeName.Equals(name, StringComparison.Ordinal)) {
                            found = true;
                            break;
                        }
                    }
                    nodeIndex = fDeferredDocumentImpl.GetRealPrevSibling(nodeIndex, false);
                }
                if (!found) {
                    int entityIndex = fDeferredDocumentImpl.CreateDeferredEntity(
                    name, publicId, literalSystemId, null, identifier.BaseSystemId);
                    fDeferredDocumentImpl.AppendChild(fDocumentTypeIndex, entityIndex);
                }
            }
        }

        // externalEntityDecl(String,XMLResourceIdentifier, Augmentations)
        /// <summary>
        /// This method notifies of the start of a parameter entity. The parameter
        /// entity name start with a '%' character.
        /// </summary>
        /// <param name="name">the name of the parameter entity</param>
        /// <param name="identifier">the resource identifier</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal parameter entities).
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>startParameterEntity: "+name);
                if (DEBUG_BASEURI) {
                    Console.Out.WriteLine("   expandedSystemId: "+identifier.ExpandedSystemId);
                    Console.Out.WriteLine("   baseURI:"+ identifier.BaseSystemId);
                }
            }
            if (augs != null && fInternalSubset != null &&
                !fInDTDExternalSubset &&
                true.Equals(augs.GetItem(Constants.ENTITY_SKIPPED))) {
                fInternalSubset.Append(name).Append(";\n");
            }
            fBaseURIStack.Push(identifier.ExpandedSystemId);
        }

        /// <summary>
        /// This method notifies the end of a parameter entity. Parameter entity
        /// names begin with a '%' character.
        /// </summary>
        /// <param name="name">the name of the parameter entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndParameterEntity(string name, Augmentations augs)
        {

            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>endParameterEntity: "+name);
            }
            fBaseURIStack.Pop();
        }

        /// <summary>An unparsed entity declaration.</summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="identifier">an object containing all location information pertinent to this entity</param>
        /// <param name="notation">the name of the notation</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augs)
        {

            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>unparsedEntityDecl: "+name);
                if (DEBUG_BASEURI) {
                    Console.Out.WriteLine("   expandedSystemId:"+ identifier.ExpandedSystemId);
                    Console.Out.WriteLine("   baseURI:"+ identifier.BaseSystemId);
                }
            }
            // internal subset string
            string publicId = identifier.PublicId;
            string literalSystemId = identifier.LiteralSystemId;
            if (fInternalSubset != null && !fInDTDExternalSubset) {
                fInternalSubset.Append("<!ENTITY ");
                fInternalSubset.Append(name);
                fInternalSubset.Append(' ');
                if (publicId != null) {
                    fInternalSubset.Append("PUBLIC '");
                    fInternalSubset.Append(publicId);
                    if (literalSystemId != null) {
                        fInternalSubset.Append("' '");
                        fInternalSubset.Append(literalSystemId);
                    }
                }
                else {
                    fInternalSubset.Append("SYSTEM '");
                    fInternalSubset.Append(literalSystemId);
                }
                fInternalSubset.Append("' NDATA ");
                fInternalSubset.Append(notation);
                fInternalSubset.Append(">\n");
            }

            // NOTE: We only know how to create these nodes for the Xerces
            //       DOM implementation because DOM Level 2 does not specify
            //       that functionality. -Ac

            // create full node
            if (fDocumentType != null) {
                NamedNodeMap entities = fDocumentType.Entities;
                EntityImpl entity = (EntityImpl)entities.GetNamedItem(name);
                if (entity == null) {
                    entity = (EntityImpl)fDocumentImpl.CreateEntity(name);
                    entity.PublicId = publicId;
                    entity.SystemId = literalSystemId;
                    entity.NotationName = notation;
                    entity.SetBaseURI(identifier.BaseSystemId);
                    entities.SetNamedItem(entity);
                }
            }

            // create deferred node
            if (fDocumentTypeIndex != -1) {
                bool found = false;
                int nodeIndex = fDeferredDocumentImpl.GetLastChild(fDocumentTypeIndex, false);
                while (nodeIndex != -1) {
                    short nodeType = fDeferredDocumentImpl.GetNodeType(nodeIndex, false);
                    if (nodeType == NodeConstants.ENTITY_NODE) {
                        string nodeName = fDeferredDocumentImpl.GetNodeName(nodeIndex, false);
                        if (nodeName.Equals(name, StringComparison.Ordinal)) {
                            found = true;
                            break;
                        }
                    }
                    nodeIndex = fDeferredDocumentImpl.GetRealPrevSibling(nodeIndex, false);
                }
                if (!found) {
                    int entityIndex = fDeferredDocumentImpl.CreateDeferredEntity(
                    name, publicId, literalSystemId, notation, identifier.BaseSystemId);
                    fDeferredDocumentImpl.AppendChild(fDocumentTypeIndex, entityIndex);
                }
            }
        }

        // unparsedEntityDecl(String,XMLResourceIdentifier, String, Augmentations)
        /// <summary>A notation declaration.</summary>
        /// <param name="name">the name of the notation</param>
        /// <param name="identifier">an object containing all location information pertinent to this notation</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {

            // internal subset string
            string publicId = identifier.PublicId;
            string literalSystemId = identifier.LiteralSystemId;
            if (fInternalSubset != null && !fInDTDExternalSubset) {
                fInternalSubset.Append("<!NOTATION ");
                fInternalSubset.Append(name);
                if (publicId != null) {
                    fInternalSubset.Append(" PUBLIC '");
                    fInternalSubset.Append(publicId);
                    if (literalSystemId != null) {
                        fInternalSubset.Append("' '");
                        fInternalSubset.Append(literalSystemId);
                    }
                }
                else {
                    fInternalSubset.Append(" SYSTEM '");
                    fInternalSubset.Append(literalSystemId);
                }
                fInternalSubset.Append("'>\n");
            }

            // NOTE: We only know how to create these nodes for the Xerces
            //       DOM implementation because DOM Level 2 does not specify
            //       that functionality. -Ac

            // create full node
            if (fDocumentImpl !=null && fDocumentType != null) {
                NamedNodeMap notations = fDocumentType.Notations;
                if (notations.GetNamedItem(name) == null) {
                    NotationImpl notation = (NotationImpl)fDocumentImpl.CreateNotation(name);
                    notation.PublicId = publicId;
                    notation.SystemId = literalSystemId;
                    notation.SetBaseURI(identifier.BaseSystemId);
                    notations.SetNamedItem(notation);
                }
            }

            // create deferred node
            if (fDocumentTypeIndex != -1) {
                bool found = false;
                int nodeIndex = fDeferredDocumentImpl.GetLastChild(fDocumentTypeIndex, false);
                while (nodeIndex != -1) {
                    short nodeType = fDeferredDocumentImpl.GetNodeType(nodeIndex, false);
                    if (nodeType == NodeConstants.NOTATION_NODE) {
                        string nodeName = fDeferredDocumentImpl.GetNodeName(nodeIndex, false);
                        if (nodeName.Equals(name, StringComparison.Ordinal)) {
                            found = true;
                            break;
                        }
                    }
                    nodeIndex = fDeferredDocumentImpl.GetPrevSibling(nodeIndex, false);
                }
                if (!found) {
                    int notationIndex = fDeferredDocumentImpl.CreateDeferredNotation(
                    name, publicId, literalSystemId, identifier.BaseSystemId);
                    fDeferredDocumentImpl.AppendChild(fDocumentTypeIndex, notationIndex);
                }
            }
        }

        // notationDecl(String,XMLResourceIdentifier, Augmentations)
        /// <summary>Characters within an IGNORE conditional section.</summary>
        /// <param name="text">the ignored text</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void IgnoredCharacters(XMLString text, Augmentations augs)
        {
        }

        // ignoredCharacters(XMLString, Augmentations)
        /// <summary>An element declaration.</summary>
        /// <param name="name">the name of the element</param>
        /// <param name="contentModel">the element content model</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void ElementDecl(string name, string contentModel, Augmentations augs)
        {

            // internal subset string
            if (fInternalSubset != null && !fInDTDExternalSubset) {
                fInternalSubset.Append("<!ELEMENT ");
                fInternalSubset.Append(name);
                fInternalSubset.Append(' ');
                fInternalSubset.Append(contentModel);
                fInternalSubset.Append(">\n");
            }
        }

        // elementDecl(String,String)
        /// <summary>An attribute declaration.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                      is associated with.
        /// </param>
        /// <param name="attributeName">The name of the attribute.</param>
        /// <param name="type">
        /// The attribute type. This value will be one of
        ///                      the following: "CDATA", "ENTITY", "ENTITIES",
        ///                      "ENUMERATION", "ID", "IDREF", "IDREFS",
        ///                      "NMTOKEN", "NMTOKENS", or "NOTATION".
        /// </param>
        /// <param name="enumeration">
        /// If the type has the value "ENUMERATION" or
        ///                      "NOTATION", this array holds the allowed attribute
        ///                      values; otherwise, this array is null.
        /// </param>
        /// <param name="defaultType">
        /// The attribute default type. This value will be
        ///                      one of the following: "#FIXED", "#IMPLIED",
        ///                      "#REQUIRED", or null.
        /// </param>
        /// <param name="defaultValue">
        /// The attribute default value, or null if no
        ///                      default value is specified
        /// </param>
        /// <param name="nonNormalizedDefaultValue">
        /// The attribute default value with no normalization
        ///                      performed, or null if no default value is specified
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augs)
        {

            // internal subset string
            if (fInternalSubset != null && !fInDTDExternalSubset) {
                fInternalSubset.Append("<!ATTLIST ");
                fInternalSubset.Append(elementName);
                fInternalSubset.Append(' ');
                fInternalSubset.Append(attributeName);
                fInternalSubset.Append(' ');
                if (type.Equals("ENUMERATION", StringComparison.Ordinal)) {
                    fInternalSubset.Append('(');
                    for (int i = 0; i < enumeration.Length; i++) {
                        if (i > 0) {
                            fInternalSubset.Append('|');
                        }
                        fInternalSubset.Append(enumeration[i]);
                    }
                    fInternalSubset.Append(')');
                }
                else {
                    fInternalSubset.Append(type);
                }
                if (defaultType != null) {
                    fInternalSubset.Append(' ');
                    fInternalSubset.Append(defaultType);
                }
                if (defaultValue != null) {
                    fInternalSubset.Append(" '");
                    for (int i = 0; i < defaultValue.length; i++) {
                        char c = defaultValue.ch[defaultValue.offset + i];
                        if (c == '\'') {
                            fInternalSubset.Append("&apos;");
                        }
                        else {
                            fInternalSubset.Append(c);
                        }
                    }
                    fInternalSubset.Append('\'');
                }
                fInternalSubset.Append(">\n");
            }
            // REVISIT: This code applies to the support of domx/grammar-access
            // feature in Xerces 1

            // deferred expansion
            if (fDeferredDocumentImpl != null) {

                // get the default value
                if (defaultValue != null) {

                    // get element definition
                    int elementDefIndex  = fDeferredDocumentImpl.LookupElementDefinition(elementName);

                    // create element definition if not already there
                    if (elementDefIndex == -1) {
                        elementDefIndex = fDeferredDocumentImpl.CreateDeferredElementDefinition(elementName);
                        fDeferredDocumentImpl.AppendChild(fDocumentTypeIndex, elementDefIndex);
                    }
                    // add default attribute
                    bool nsEnabled = fNamespaceAware;
                    string namespaceURI = null;
                    if (nsEnabled) {
                        // DOM Level 2 wants all namespace declaration attributes
                        // to be bound to "http://www.w3.org/2000/xmlns/"
                        // So as long as the XML parser doesn't do it, it needs to
                        // done here.
                        if (attributeName.StartsWith("xmlns:", StringComparison.Ordinal) ||
                            attributeName.Equals("xmlns", StringComparison.Ordinal)) {
                            namespaceURI = NamespaceContextConstants.XMLNS_URI;
                        }
                        else if (attributeName.StartsWith("xml:", StringComparison.Ordinal)) {
                            namespaceURI = NamespaceContextConstants.XML_URI;
                        }
                    }
                    int attrIndex = fDeferredDocumentImpl.CreateDeferredAttribute(
                            attributeName, namespaceURI, defaultValue.ToString(), false);
                    if ("ID".Equals(type, StringComparison.Ordinal)) {
                        fDeferredDocumentImpl.SetIdAttribute(attrIndex);
                    }
                    // REVISIT: set ID type correctly
                    fDeferredDocumentImpl.AppendChild(elementDefIndex, attrIndex);
                }

            } // if deferred

            // full expansion
            else if (fDocumentImpl != null) {

                // get the default value
                if (defaultValue != null) {

                    // get element definition node
                    NamedNodeMap elements = ((DocumentTypeImpl)fDocumentType).Elements;
                    ElementDefinitionImpl elementDef = (ElementDefinitionImpl)elements.GetNamedItem(elementName);
                    if (elementDef == null) {
                        elementDef = fDocumentImpl.CreateElementDefinition(elementName);
                        ((DocumentTypeImpl)fDocumentType).Elements.SetNamedItem(elementDef);
                    }

                    // REVISIT: Check for uniqueness of element name? -Ac

                    // create attribute and set properties
                    bool nsEnabled = fNamespaceAware;
                    AttrImpl attr;
                    if (nsEnabled) {
                        string namespaceURI = null;
                        // DOM Level 2 wants all namespace declaration attributes
                        // to be bound to "http://www.w3.org/2000/xmlns/"
                        // So as long as the XML parser doesn't do it, it needs to
                        // done here.
                        if (attributeName.StartsWith("xmlns:", StringComparison.Ordinal) ||
                            attributeName.Equals("xmlns", StringComparison.Ordinal)) {
                            namespaceURI = NamespaceContextConstants.XMLNS_URI;
                        }
                        else if (attributeName.StartsWith("xml:", StringComparison.Ordinal)) {
                            namespaceURI = NamespaceContextConstants.XML_URI;
                        }
                        attr = (AttrImpl)fDocumentImpl.CreateAttributeNS(namespaceURI,
                        attributeName);
                    }
                    else {
                        attr = (AttrImpl)fDocumentImpl.CreateAttribute(attributeName);
                    }
                    attr.Value = defaultValue.ToString();
                    attr.Specified = false;
                    attr.SetIdAttribute("ID".Equals(type, StringComparison.Ordinal));

                    // add default attribute to element definition
                    if (nsEnabled){
                        elementDef.Attributes.SetNamedItemNS(attr);
                    }
                    else {
                        elementDef.Attributes.SetNamedItem(attr);
                    }
                }

            } // if NOT defer-node-expansion
        }

        // attributeDecl(String,String,String,String[],String,XMLString, XMLString, Augmentations)
        /// <summary>The start of an attribute list.</summary>
        /// <param name="elementName">the name of the element that this attribute list is associated with</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartAttlist(string elementName, Augmentations augs)
        {
        }

        // startAttlist(String)
        /// <summary>The end of an attribute list.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error</exception>
        public override void EndAttlist(Augmentations augs)
        {
        }

        // endAttlist()
        
        
        // method to create an element node.
        // subclasses can override this method to create element nodes in other ways.
        protected internal virtual Element CreateElementNode(QName element)
        {
            Element el = null;

            if (fNamespaceAware) {
                // if we are using xerces DOM implementation, call our
                // own constructor to reuse the strings we have here.
                if (fDocumentImpl != null) {
                    el = fDocumentImpl.CreateElementNS(element.uri, element.rawname,
                    element.localpart);
                }
                else {
                    el = fDocument.CreateElementNS(element.uri, element.rawname);
                }
            }
            else {
                el = fDocument.CreateElement(element.rawname);
            }

            return el;
        }

        /// <summary>
        /// Create an attribute node.
        /// subclasses can override this method to create attribute nodes in other ways.
        /// </summary>
        /// <param name="attrQName">qualified name for the attribute</param>
        /// <returns>a new attribute node</returns>
        protected internal virtual Attr CreateAttrNode(QName attrQName)
        {
            Attr attr = null;

            if (fNamespaceAware) {
                if (fDocumentImpl != null) {
                    // if we are using xerces DOM implementation, call our
                    // own constructor to reuse the strings we have here.
                    attr = fDocumentImpl.CreateAttributeNS(attrQName.uri,
                    attrQName.rawname,
                    attrQName.localpart);
                }
                else {
                    attr = fDocument.CreateAttributeNS(attrQName.uri,
                    attrQName.rawname);
                }
            }
            else {
                attr = fDocument.CreateAttribute(attrQName.rawname);
            }

            return attr;
        }

        /// <summary>
        /// When the first <see cref="Characters(XMLString,">Augmentations)</see> call is received, the data is stored in
        /// a new Text node. If right after the first characters() we receive another chunk of data,
        /// the data from the Text node, following the new characters are appended
        /// to the <see cref="FStringBuffer"/> and the text node data is set to empty.
        ///
        /// This function is called when the state is changed and the data must be appended
        /// to the current node.
        ///
        /// <em>Note</em>: if DOMFilter is set, you must make sure that if Node is skipped, or removed
        /// <see cref="FFirstChunk"/> must be set to true, otherwise some data can be lost.
        /// </summary>
        /// <param name="sawChars">sets the value of <see cref="FFirstChunk"/></param>
        protected internal virtual void SetCharacterData(bool sawChars)
        {

            // handle character data
            fFirstChunk = sawChars;


            // if we have data in the buffer we must have created
            // a text node already.

            Node child = fCurrentNode.LastChild;
            if (child != null) {
                if (fStringBuffer.Length > 0) {
                    // REVISIT: should this check be performed?
                    if (child.NodeType == NodeConstants.TEXT_NODE) {
                        if (fDocumentImpl != null) {
                            ((TextImpl)child).ReplaceData(fStringBuffer.ToString());
                        }
                        else {
                            ((Text)child).Data = fStringBuffer.ToString();
                        }
                    }
                    // reset string buffer
                    fStringBuffer.Length = 0;
                }

                if (fDOMFilter !=null && !fInEntityRef) {
                    if ( (child.NodeType == NodeConstants.TEXT_NODE ) &&
                    ((fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_TEXT)!= 0) ) {
                        short code = fDOMFilter.AcceptNode(child);
                        switch (code) {
                            case LSParserFilterConstants.FILTER_INTERRUPT:{
                                throw AbortException.INSTANCE;
                            }
                            case LSParserFilterConstants.FILTER_REJECT:{
                                // fall through to SKIP since Comment has no children.
                            }
                                goto case LSParserFilterConstants.FILTER_SKIP; // PORT: Java falls through
                            case LSParserFilterConstants.FILTER_SKIP: {
                                fCurrentNode.RemoveChild(child);
                                return;
                            }
                            default: {
                                // accept node -- do nothing
                            }
                                break; // PORT: Java falls out of the switch
                        }
                    }
                }   // end-if fDOMFilter !=null

            } // end-if child !=null
        }

        /// <summary>
        /// Called when the user stops the parer.
        /// The default behaviour is to throw an <see cref="Abort"/> exception.
        /// </summary>
        /// <seealso cref="AbortException.INSTANCE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParser.Abort"/>
        public virtual void Abort()
        {
            throw AbortException.INSTANCE;
        }
    }
}
