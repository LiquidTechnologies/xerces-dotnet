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
// (org/apache/xerces/parsers/AbstractSAXParser.java, commit 12a1d295).

using System;
using System.Globalization;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is the base class of all SAX parsers. It implements both the
    /// SAX1 and SAX2 parser functionality, while the actual pipeline is
    /// defined in the parser configuration.
    /// </summary>
    public abstract class AbstractSAXParser : AbstractXMLDocumentParser, PSVIProvider, Parser, XMLReader
    {
        //
        // Constants
        //
        
        // features
        /// <summary>Feature identifier: namespaces.</summary>
        protected internal static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature id: string interning.</summary>
        protected internal static readonly string STRING_INTERNING = Constants.SAX_FEATURE_PREFIX + Constants.STRING_INTERNING_FEATURE;

        // this is not meant to be a recognized feature, but we need it here to use
        // if it is already a recognized feature for the pipeline
        /// <summary>Feature identifier: allow notation and unparsed entity events to be sent out of order.</summary>
        protected internal static readonly string ALLOW_UE_AND_NOTATION_EVENTS = Constants.SAX_FEATURE_PREFIX + Constants.ALLOW_DTD_EVENTS_AFTER_ENDDTD_FEATURE;

        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        NAMESPACES,
        STRING_INTERNING,
    };

        // properties
        /// <summary>Property id: lexical handler.</summary>
        protected internal static readonly string LEXICAL_HANDLER = Constants.SAX_PROPERTY_PREFIX + Constants.LEXICAL_HANDLER_PROPERTY;

        /// <summary>Property id: declaration handler.</summary>
        protected internal static readonly string DECLARATION_HANDLER = Constants.SAX_PROPERTY_PREFIX + Constants.DECLARATION_HANDLER_PROPERTY;

        /// <summary>Property id: DOM node.</summary>
        protected internal static readonly string DOM_NODE = Constants.SAX_PROPERTY_PREFIX + Constants.DOM_NODE_PROPERTY;

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        LEXICAL_HANDLER,
        DECLARATION_HANDLER,
        DOM_NODE,
    };

        //
        // Data
        //
        
        // features
        /// <summary>Namespaces.</summary>
        protected internal bool fNamespaces;

        /// <summary>Namespace prefixes.</summary>
        protected internal bool fNamespacePrefixes = false;

        /// <summary>Lexical handler parameter entities.</summary>
        protected internal bool fLexicalHandlerParameterEntities = true;

        /// <summary>Standalone document declaration.</summary>
        protected internal bool fStandalone;

        /// <summary>Resolve DTD URIs.</summary>
        protected internal bool fResolveDTDURIs = true;

        /// <summary>Use EntityResolver2.</summary>
        protected internal bool fUseEntityResolver2 = true;

        /// <summary>
        /// XMLNS URIs: Namespace declarations in the
        /// http://www.w3.org/2000/xmlns/ namespace.
        /// </summary>
        protected internal bool fXMLNSURIs = false;

        // parser handlers
        /// <summary>Content handler.</summary>
        protected internal ContentHandler fContentHandler;

        /// <summary>Document handler.</summary>
        protected internal DocumentHandler fDocumentHandler;

        /// <summary>Namespace context</summary>
        protected internal NamespaceContext fNamespaceContext;

        /// <summary>DTD handler.</summary>
        protected internal LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DTDHandler fDTDHandler;

        /// <summary>Decl handler.</summary>
        protected internal DeclHandler fDeclHandler;

        /// <summary>Lexical handler.</summary>
        protected internal LexicalHandler fLexicalHandler;

        protected internal readonly QName fQName = new QName();

        // state
        /// <summary>
        /// True if a parse is in progress. This state is needed because
        /// some features/properties cannot be set while parsing (e.g.
        /// validation and namespaces).
        /// </summary>
        protected internal bool fParseInProgress = false;

        // track the version of the document being parsed
        protected internal string fVersion;

        // temp vars
        private readonly AttributesProxy fAttributesProxy = new AttributesProxy();

        private Augmentations fAugmentations = null;

        // allows us to keep track of whether an attribute has
        // been declared twice, so that we can avoid exposing the
        // second declaration to any registered DeclHandler
        protected internal SymbolHash fDeclaredAttrs = null;

        //
        // Constructors
        //
        /// <summary>Constructs a SAX parser using the default properties and features.</summary>
        /// <param name="config">a parser configuration from which properties and features can be retrieved</param>
        protected internal AbstractSAXParser(XMLParserConfiguration config) : base(config)
        {


            config.AddRecognizedFeatures(RECOGNIZED_FEATURES);
            config.AddRecognizedProperties(RECOGNIZED_PROPERTIES);

            try {
                config.SetFeature(ALLOW_UE_AND_NOTATION_EVENTS, false);
            }
            catch (XMLConfigurationException) {
                // it wasn't a recognized feature, so we don't worry about it
            }
        }

        // <init>(XMLParserConfiguration)
        
        //
        // XMLDocumentHandler methods
        //
        /// <summary>The start of the document.</summary>
        /// <param name="locator">
        /// the document locator, or null if the document location cannot be
        ///                reported during the parsing of this document. However, it is
        ///                <em>strongly</em> recommended that a locator be supplied that
        ///                can at least report the system identifier of the document.
        /// </param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream.
        ///                 This value will be null in those situations where the entity
        ///                 encoding is not auto-detected (e.g. internal entities or a
        ///                 document entity that is parsed from a java.io.Reader).
        /// </param>
        /// <param name="namespaceContext">
        /// the namespace context in effect at the start of this
        ///                document. This object represents the current context. Implementors
        ///                of this class are responsible for copying the namespace bindings
        ///                from the current context (and its parent contexts) if that
        ///                information is important.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {

            fNamespaceContext = namespaceContext;

            try {
                // SAX1
                if (fDocumentHandler != null) {
                    if (locator != null) {
                        fDocumentHandler.SetDocumentLocator(new LocatorProxy(locator));
                    }
                    // The application may have set the DocumentHandler to null
                    // within setDocumentLocator() so we need to check again.
                    if (fDocumentHandler != null) {
                        fDocumentHandler.StartDocument();
                    }
                }

                // SAX2
                if (fContentHandler != null) {
                    if (locator != null) {
                        fContentHandler.SetDocumentLocator(new LocatorProxy(locator));
                    }
                    // The application may have set the ContentHandler to null
                    // within setDocumentLocator() so we need to check again.
                    if (fContentHandler != null) {
                        fContentHandler.StartDocument();
                    }
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // startDocument(locator,encoding,augs)
        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">the XML version</param>
        /// <param name="encoding">the IANA encoding name of the document, or null</param>
        /// <param name="standalone">the standalone value, or null</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
            // the version need only be set once; if
            // document's XML 1.0|1.1, that's how it'll stay
            fVersion = version;
            fStandalone = "yes".Equals(standalone, StringComparison.Ordinal);
        }

        // xmlDecl(String,String,String)
        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">the name of the root element</param>
        /// <param name="publicId">
        /// the public identifier if an external DTD or null if the
        ///                 external DTD is specified using SYSTEM
        /// </param>
        /// <param name="systemId">the system identifier if an external DTD, otherwise null</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
            fInDTD = true;

            try {
                // SAX2 extension
                if (fLexicalHandler != null) {
                    fLexicalHandler.StartDTD(rootElement, publicId, systemId);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }

            // is there a DeclHandler?
            if (fDeclHandler != null) {
                fDeclaredAttrs = new SymbolHash(25);
            }
        }

        // doctypeDecl(String,String,String)
        /// <summary>
        /// This method notifies of the start of an entity. The DTD has the
        /// pseudo-name of "[dtd]" parameter entity names start with '%'; and
        /// general entity names are just the entity name.
        ///
        /// <strong>Note:</strong> Since the document is an entity, the handler
        /// will be notified of the start of the document entity by calling the
        /// startEntity method with the entity name "[xml]" <em>before</em> calling
        /// the startDocument method. When exposing entity boundaries through the
        /// SAX API, the document entity is never reported, however.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="identifier">the resource identifier</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream.
        ///                 This value will be null in those situations where the entity
        ///                 encoding is not auto-detected (e.g. internal parameter entities).
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            try {
                // Only report startEntity if this entity was actually read.
                if (augs != null && true.Equals(augs.GetItem(Constants.ENTITY_SKIPPED))) {
                    // report skipped entity to content handler
                    if (fContentHandler != null) {
                        fContentHandler.SkippedEntity(name);
                    }
                }
                else {
                    // SAX2 extension
                    if (fLexicalHandler != null) {
                        fLexicalHandler.StartEntity(name);
                    }
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // startGeneralEntity(String,String,String,String,String)
        /// <summary>
        /// This method notifies the end of an entity. The DTD has the pseudo-name
        /// of "[dtd]" parameter entity names start with '%'; and general entity
        /// names are just the entity name.
        ///
        /// <strong>Note:</strong> Since the document is an entity, the handler
        /// will be notified of the end of the document entity by calling the
        /// endEntity method with the entity name "[xml]" <em>after</em> calling
        /// the endDocument method. When exposing entity boundaries through the
        /// SAX API, the document entity is never reported, however.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndGeneralEntity(string name, Augmentations augs)
        {

            try {
                // Only report endEntity if this entity was actually read.
                if (augs == null || !true.Equals(augs.GetItem(Constants.ENTITY_SKIPPED))) {
                    // SAX2 extension
                    if (fLexicalHandler != null) {
                        fLexicalHandler.EndEntity(name);
                    }
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // endEntity(String)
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

            try {
                // SAX1
                if (fDocumentHandler != null) {
                    // REVISIT: should we support schema-normalized-value for SAX1 events
                    //
                    fAttributesProxy.SetAttributes(attributes);
                    fDocumentHandler.StartElement(element.rawname, fAttributesProxy);
                }

                // SAX2
                if (fContentHandler != null) {

                    if (fNamespaces) {
                        // send prefix mapping events
                        StartNamespaceMapping();

                        // REVISIT: It should not be necessary to iterate over the attribute
                        // list when the set of [namespace attributes] is empty for this
                        // element. This should be computable from the NamespaceContext, but
                        // since we currently don't report the mappings for the xml prefix
                        // we cannot use the declared prefix count for the current context
                        // to skip this section. -- mrglavas
                        int len = attributes.Length;
                        if (!fNamespacePrefixes) {
                            for (int i = len - 1; i >= 0; --i) {
                                attributes.GetName(i, fQName);
                                if ((fQName.prefix == XMLSymbols.PREFIX_XMLNS) ||
                                   (fQName.rawname == XMLSymbols.PREFIX_XMLNS)) {
                                    // remove namespace declaration attributes
                                    attributes.RemoveAttributeAt(i);
                                }
                            }
                        }
                        else if (!fXMLNSURIs) {
                            for (int i = len - 1; i >= 0; --i) {
                                attributes.GetName(i, fQName);
                                if ((fQName.prefix == XMLSymbols.PREFIX_XMLNS) ||
                                   (fQName.rawname == XMLSymbols.PREFIX_XMLNS)) {
                                    // localpart should be empty string as per SAX documentation:
                                    // http://www.saxproject.org/?selected=namespaces
                                    fQName.prefix = "";
                                    fQName.uri = "";
                                    fQName.localpart = "";
                                    attributes.SetName(i, fQName);
                                }
                            }
                        }
                    }

                    fAugmentations = augs;

                    string uri = element.uri != null ? element.uri : "";
                    string localpart = fNamespaces ? element.localpart : "";
                    fAttributesProxy.SetAttributes(attributes);
                    fContentHandler.StartElement(uri, localpart, element.rawname,
                                                 fAttributesProxy);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // startElement(QName,XMLAttributes)
        /// <summary>Character content.</summary>
        /// <param name="text">the content</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void Characters(XMLString text, Augmentations augs)
        {

            // if type is union (XML Schema) it is possible that we receive
            // character call with empty data
            if (text.length == 0) {
                return;
            }


            try {
                // SAX1
                if (fDocumentHandler != null) {
                    // REVISIT: should we support schema-normalized-value for SAX1 events
                    //
                    fDocumentHandler.Characters(text.ch, text.offset, text.length);
                }

                // SAX2
                if (fContentHandler != null) {
                    fContentHandler.Characters(text.ch, text.offset, text.length);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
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

            try {
                // SAX1
                if (fDocumentHandler != null) {
                    fDocumentHandler.IgnorableWhitespace(text.ch, text.offset, text.length);
                }

                // SAX2
                if (fContentHandler != null) {
                    fContentHandler.IgnorableWhitespace(text.ch, text.offset, text.length);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The end of an element.</summary>
        /// <param name="element">the name of the element</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndElement(QName element, Augmentations augs)
        {
            try {
                // SAX1
                if (fDocumentHandler != null) {
                    fDocumentHandler.EndElement(element.rawname);
                }

                // SAX2
                if (fContentHandler != null) {
                    fAugmentations = augs;
                    string uri = element.uri != null ? element.uri : "";
                    string localpart = fNamespaces ? element.localpart : "";
                    fContentHandler.EndElement(uri, localpart,
                                               element.rawname);
                    if (fNamespaces) {
                        EndNamespaceMapping();
                    }
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // endElement(QName)
        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartCDATA(Augmentations augs)
        {

            try {
                // SAX2 extension
                if (fLexicalHandler != null) {
                    fLexicalHandler.StartCDATA();
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndCDATA(Augmentations augs)
        {

            try {
                // SAX2 extension
                if (fLexicalHandler != null) {
                    fLexicalHandler.EndCDATA();
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // endCDATA()
        /// <summary>A comment.</summary>
        /// <param name="text">the text in the comment</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by application to signal an error</exception>
        public override void Comment(XMLString text, Augmentations augs)
        {

            try {
                // SAX2 extension
                if (fLexicalHandler != null) {
                    fLexicalHandler.Comment(text.ch, 0, text.length);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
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

            //
            // REVISIT - I keep running into SAX apps that expect
            //   null data to be an empty string, which is contrary
            //   to the comment for this method in the SAX API.
            //

            try {
                // SAX1
                if (fDocumentHandler != null) {
                    fDocumentHandler.ProcessingInstruction(target,
                                                           data.ToString());
                }

                // SAX2
                if (fContentHandler != null) {
                    fContentHandler.ProcessingInstruction(target, data.ToString());
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // processingInstruction(String,XMLString)
        /// <summary>The end of the document.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndDocument(Augmentations augs)
        {

            try {
                // SAX1
                if (fDocumentHandler != null) {
                    fDocumentHandler.EndDocument();
                }

                // SAX2
                if (fContentHandler != null) {
                    fContentHandler.EndDocument();
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // endDocument()
        
        //
        // XMLDTDHandler methods
        //
        /// <summary>The start of the DTD external subset.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augs)
        {
            StartParameterEntity("[dtd]", null, null, augs);
        }

        /// <summary>The end of the DTD external subset.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndExternalSubset(Augmentations augs)
        {
            EndParameterEntity("[dtd]", augs);
        }

        /// <summary>
        /// This method notifies of the start of parameter entity. The DTD has the
        /// pseudo-name of "[dtd]" parameter entity names start with '%'; and
        /// general entity names are just the entity name.
        ///
        /// <strong>Note:</strong> Since the document is an entity, the handler
        /// will be notified of the start of the document entity by calling the
        /// startEntity method with the entity name "[xml]" <em>before</em> calling
        /// the startDocument method. When exposing entity boundaries through the
        /// SAX API, the document entity is never reported, however.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the parameter entity</param>
        /// <param name="identifier">the resource identifier</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream.
        ///                 This value will be null in those situations where the entity
        ///                 encoding is not auto-detected (e.g. internal parameter entities).
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            try {
                // Only report startEntity if this entity was actually read.
                if (augs != null && true.Equals(augs.GetItem(Constants.ENTITY_SKIPPED))) {
                    // report skipped entity to content handler
                    if (fContentHandler != null) {
                        fContentHandler.SkippedEntity(name);
                    }
                }
                else {
                    // SAX2 extension
                    if (fLexicalHandler != null && fLexicalHandlerParameterEntities) {
                        fLexicalHandler.StartEntity(name);
                    }
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // startParameterEntity(String,identifier,String,Augmentation)
        /// <summary>
        /// This method notifies the end of an entity. The DTD has the pseudo-name
        /// of "[dtd]" parameter entity names start with '%'; and general entity
        /// names are just the entity name.
        ///
        /// <strong>Note:</strong> Since the document is an entity, the handler
        /// will be notified of the end of the document entity by calling the
        /// endEntity method with the entity name "[xml]" <em>after</em> calling
        /// the endDocument method. When exposing entity boundaries through the
        /// SAX API, the document entity is never reported, however.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the parameter entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndParameterEntity(string name, Augmentations augs)
        {

            try {
                // Only report endEntity if this entity was actually read.
                if (augs == null || !true.Equals(augs.GetItem(Constants.ENTITY_SKIPPED))) {
                    // SAX2 extension
                    if (fLexicalHandler != null && fLexicalHandlerParameterEntities) {
                        fLexicalHandler.EndEntity(name);
                    }
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // endEntity(String)
        /// <summary>An element declaration.</summary>
        /// <param name="name">the name of the element</param>
        /// <param name="contentModel">the element content model</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void ElementDecl(string name, string contentModel, Augmentations augs)
        {

            try {
                // SAX2 extension
                if (fDeclHandler != null) {
                    fDeclHandler.ElementDecl(name, contentModel);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // elementDecl(String,String, Augmentations)
        /// <summary>An attribute declaration.</summary>
        /// <param name="elementName">the name of the element that this attribute is associated with</param>
        /// <param name="attributeName">the name of the attribute</param>
        /// <param name="type">
        /// the attribute type. This value will be one of the following:
        ///             "CDATA", "ENTITY", "ENTITIES", "ENUMERATION", "ID", "IDREF",
        ///             "IDREFS", "NMTOKEN", "NMTOKENS", or "NOTATION".
        /// </param>
        /// <param name="enumeration">
        /// if the type has the value "ENUMERATION" or "NOTATION",
        ///                    this array holds the allowed attribute values, otherwise null
        /// </param>
        /// <param name="defaultType">
        /// the attribute default type. This value will be one of the following:
        ///                    "#FIXED", "#IMPLIED", "#REQUIRED", or null.
        /// </param>
        /// <param name="defaultValue">the attribute default value, or null if no default value is specified</param>
        /// <param name="nonNormalizedDefaultValue">
        /// the attribute default value with no normalization
        ///                                  performed, or null if no default value is specified.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augs)
        {

            try {
                // SAX2 extension
                if (fDeclHandler != null) {
                    // used as a key to detect duplicate attribute definitions.
                    string elemAttr = new StringBuilder(elementName).Append('<').Append(attributeName).ToString();
                    if(fDeclaredAttrs.Get(elemAttr) != null) {
                        // we aren't permitted to return duplicate attribute definitions
                        return;
                    }
                    fDeclaredAttrs.Put(elemAttr, true);
                    if (type.Equals("NOTATION", StringComparison.Ordinal) ||
                        type.Equals("ENUMERATION", StringComparison.Ordinal)) {

                        StringBuilder str = new StringBuilder();
                        if (type.Equals("NOTATION", StringComparison.Ordinal)) {
                          str.Append(type);
                          str.Append(" (");
                        }
                        else {
                          str.Append('(');
                        }
                        for (int i = 0; i < enumeration.Length; i++) {
                            str.Append(enumeration[i]);
                            if (i < enumeration.Length - 1) {
                                str.Append('|');
                            }
                        }
                        str.Append(')');
                        type = str.ToString();
                    }
                    string value = (defaultValue==null) ? null : defaultValue.ToString();
                    fDeclHandler.AttributeDecl(elementName, attributeName,
                                               type, defaultType, value);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // attributeDecl(String,String,String,String[],String,XMLString, XMLString, Augmentations)
        /// <summary>An internal entity declaration.</summary>
        /// <param name="name">
        /// the name of the entity. Parameter entity names start with '%',
        ///             whereas the name of a general entity is just the entity name.
        /// </param>
        /// <param name="text">the value of the entity</param>
        /// <param name="nonNormalizedText">
        /// the non-normalized value of the entity. This value
        ///        contains the same sequence of characters that was in the internal
        ///        entity declaration, without any entity references expanded.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augs)
        {

            try {
                // SAX2 extensions
                if (fDeclHandler != null) {
                    fDeclHandler.InternalEntityDecl(name, text.ToString());
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // internalEntityDecl(String,XMLString,XMLString)
        /// <summary>An external entity declaration.</summary>
        /// <param name="name">
        /// the name of the entity. Parameter entity names start with '%',
        ///             whereas the name of a general entity is just the entity name.
        /// </param>
        /// <param name="identifier">an object containing all location information pertinent to this entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {
            try {
                // SAX2 extension
                if (fDeclHandler != null) {
                    string publicId = identifier.PublicId;
                    string systemId = fResolveDTDURIs ?
                        identifier.ExpandedSystemId : identifier.LiteralSystemId;
                    fDeclHandler.ExternalEntityDecl(name, publicId, systemId);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // externalEntityDecl(String,,XMLResourceIdentifier, Augmentations)
        /// <summary>An unparsed entity declaration.</summary>
        /// <param name="name">the name of the notation</param>
        /// <param name="identifier">an object containing all location information pertinent to this notation</param>
        /// <param name="notation">the name of the notation</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augs)
        {
            try {
                // SAX2 extension
                if (fDTDHandler != null) {
                    string publicId = identifier.PublicId;
                    string systemId = fResolveDTDURIs ?
                        identifier.ExpandedSystemId : identifier.LiteralSystemId;
                    fDTDHandler.UnparsedEntityDecl(name, publicId, systemId, notation);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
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
            try {
                // SAX1 and SAX2
                if (fDTDHandler != null) {
                    string publicId = identifier.PublicId;
                    string systemId = fResolveDTDURIs ?
                        identifier.ExpandedSystemId : identifier.LiteralSystemId;
                    fDTDHandler.NotationDecl(name, publicId, systemId);
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
        }

        // notationDecl(String,XMLResourceIdentifier, Augmentations)
        /// <summary>The end of the DTD.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndDTD(Augmentations augs)
        {
            fInDTD = false;

            try {
                // SAX2 extension
                if (fLexicalHandler != null) {
                    fLexicalHandler.EndDTD();
                }
            }
            catch (SAXException e) {
                throw new XNIException(e);
            }
            if(fDeclaredAttrs != null) {
                // help out the GC
                fDeclaredAttrs.Clear();
            }
        }

        // endDTD()
        
        //
        // Parser and XMLReader methods
        //
        /// <summary>
        /// Parses the input source specified by the given system identifier.
        ///
        /// This method is equivalent to the following:
        /// <pre>
        ///     parse(new InputSource(systemId));
        /// </pre>
        /// </summary>
        /// <param name="systemId">the system identifier (URI)</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">any SAX exception, possibly wrapping another exception</exception>
        /// <exception cref="IOException">if an IO error occurs while parsing the input source</exception>
        public virtual void Parse(string systemId)
        {

            // parse document
            XMLInputSource source = new XMLInputSource(null, systemId, null);
            try {
                Parse(source);
            }

            // wrap XNI exceptions as SAX exceptions
            catch (XMLParseException e) {
                Exception ex = e.Exception;
                if (ex == null || ex is CharConversionException) {
                    // must be a parser exception; mine it for locator info
                    // and throw a SAXParseException
                    Locator2Impl locatorImpl = new Locator2Impl();
                    // since XMLParseExceptions know nothing about encoding,
                    // we cannot return anything meaningful in this context.
                    // We *could* consult the LocatorProxy, but the
                    // application can do this itself if it wishes to possibly
                    // be mislead.
                    locatorImpl.XMLVersion = fVersion;
                    locatorImpl.PublicId = e.PublicId;
                    locatorImpl.SystemId = e.ExpandedSystemId;
                    locatorImpl.LineNumber = e.LineNumber;
                    locatorImpl.ColumnNumber = e.ColumnNumber;
                    throw (ex == null) ?
                            new SAXParseException(e.Message, locatorImpl) :
                            new SAXParseException(e.Message, locatorImpl, ex);
                }
                if (ex is SAXException) {
                    // why did we create an XMLParseException?
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
            catch (XNIException e) {
                Exception ex = e.Exception;
                if (ex == null) {
                    throw new SAXException(e.Message);
                }
                if (ex is SAXException) {
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
        }

        // parse(String)
        /// <summary>Parse an XML document.</summary>
        /// <param name="inputSource">the input source for the top-level of the XML document</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">any SAX exception, possibly wrapping another exception</exception>
        /// <exception cref="IOException">if an IO error occurs while parsing the input source</exception>
        public virtual void Parse(InputSource inputSource)
        {

            // parse document
            try {
                XMLInputSource xmlInputSource =
                    new XMLInputSource(inputSource.PublicId,
                                       inputSource.SystemId,
                                       null);
                xmlInputSource.ByteStream = inputSource.ByteStream;
                xmlInputSource.CharacterStream = inputSource.CharacterStream;
                xmlInputSource.Encoding = inputSource.Encoding;
                Parse(xmlInputSource);
            }

            // wrap XNI exceptions as SAX exceptions
            catch (XMLParseException e) {
                Exception ex = e.Exception;
                if (ex == null || ex is CharConversionException) {
                    // must be a parser exception; mine it for locator info
                    // and throw a SAXParseException
                    Locator2Impl locatorImpl = new Locator2Impl();
                    // since XMLParseExceptions know nothing about encoding,
                    // we cannot return anything meaningful in this context.
                    // We *could* consult the LocatorProxy, but the
                    // application can do this itself if it wishes to possibly
                    // be mislead.
                    locatorImpl.XMLVersion = fVersion;
                    locatorImpl.PublicId = e.PublicId;
                    locatorImpl.SystemId = e.ExpandedSystemId;
                    locatorImpl.LineNumber = e.LineNumber;
                    locatorImpl.ColumnNumber = e.ColumnNumber;
                    throw (ex == null) ?
                            new SAXParseException(e.Message, locatorImpl) :
                            new SAXParseException(e.Message, locatorImpl, ex);
                }
                if (ex is SAXException) {
                    // why did we create an XMLParseException?
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
            catch (XNIException e) {
                Exception ex = e.Exception;
                if (ex == null) {
                    throw new SAXException(e.Message);
                }
                if (ex is SAXException) {
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
        }

        // setEntityResolver(EntityResolver)
        /// <summary>Return the current entity resolver.</summary>
        /// <returns>the current entity resolver, or null if none has been registered</returns>
        /// <seealso cref="SetEntityResolver"/>
        public virtual EntityResolver EntityResolver
        {
            get
            {

                EntityResolver entityResolver = null;
                try {
                    XMLEntityResolver xmlEntityResolver =
                        (XMLEntityResolver)fConfiguration.GetProperty(ENTITY_RESOLVER);
                    if (xmlEntityResolver != null) {
                        if (xmlEntityResolver is EntityResolverWrapper) {
                            entityResolver =
                                ((EntityResolverWrapper) xmlEntityResolver).EntityResolver;
                        }
                        else if (xmlEntityResolver is EntityResolver2Wrapper) {
                            entityResolver =
                                ((EntityResolver2Wrapper) xmlEntityResolver).EntityResolver;
                        }
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
                return entityResolver;
            }
            // <summary>
            // Sets the resolver used to resolve external entities. The EntityResolver
            // interface supports resolution of public and system identifiers.
            // </summary>
            // <param name="resolver">
            // the new entity resolver. Passing a null value will
            //                 uninstall the currently installed resolver
            // </param>
            set
            {

                try {
                    XMLEntityResolver xer = (XMLEntityResolver) fConfiguration.GetProperty(ENTITY_RESOLVER);
                    if (fUseEntityResolver2 && value is EntityResolver2) {
                        if (xer is EntityResolver2Wrapper) {
                            EntityResolver2Wrapper er2w = (EntityResolver2Wrapper) xer;
                            er2w.EntityResolver = (EntityResolver2) value;
                        }
                        else {
                            fConfiguration.SetProperty(ENTITY_RESOLVER,
                                    new EntityResolver2Wrapper((EntityResolver2) value));
                        }
                    }
                    else {
                        if (xer is EntityResolverWrapper) {
                            EntityResolverWrapper erw = (EntityResolverWrapper) xer;
                            erw.EntityResolver = value;
                        }
                        else {
                            fConfiguration.SetProperty(ENTITY_RESOLVER,
                                    new EntityResolverWrapper(value));
                        }
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
            }
        }

        // setErrorHandler(ErrorHandler)
        /// <summary>Return the current error handler.</summary>
        /// <returns>the current error handler, or null if none has been registered</returns>
        /// <seealso cref="SetErrorHandler"/>
        public virtual ErrorHandler ErrorHandler
        {
            get
            {

                ErrorHandler errorHandler = null;
                try {
                    XMLErrorHandler xmlErrorHandler =
                        (XMLErrorHandler)fConfiguration.GetProperty(ERROR_HANDLER);
                    if (xmlErrorHandler != null &&
                        xmlErrorHandler is ErrorHandlerWrapper) {
                        errorHandler = ((ErrorHandlerWrapper)xmlErrorHandler).ErrorHandler;
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
                return errorHandler;
            }
            // <summary>
            // Allow an application to register an error event handler.
            //
            // If the application does not register an error handler, all
            // error events reported by the SAX parser will be silently
            // ignored; however, normal processing may not continue.  It is
            // highly recommended that all SAX applications implement an
            // error handler to avoid unexpected bugs.
            //
            // Applications may register a new or different handler in the
            // middle of a parse, and the SAX parser must begin using the new
            // handler immediately.
            // </summary>
            // <param name="errorHandler">The error handler.</param>
            // <seealso cref="ErrorHandler"/>
            set
            {

                try {
                    XMLErrorHandler xeh = (XMLErrorHandler) fConfiguration.GetProperty(ERROR_HANDLER);
                    if (xeh is ErrorHandlerWrapper) {
                        ErrorHandlerWrapper ehw = (ErrorHandlerWrapper) xeh;
                        ehw.ErrorHandler = value;
                    }
                    else {
                        fConfiguration.SetProperty(ERROR_HANDLER,
                                new ErrorHandlerWrapper(value));
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
            }
        }

        // getErrorHandler():ErrorHandler
        /// <summary>Set the locale to use for messages.</summary>
        /// <param name="locale">The locale object to use for localization of messages</param>
        /// <exception cref="SAXException">if the parser does not support the specified locale</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.SetLocale"/>
        // PORT: SAX1 Parser declares these setters as methods; they set the XMLReader properties.
        void Parser.SetEntityResolver(EntityResolver resolver)
        {
            EntityResolver = resolver;
        }

        void Parser.SetDTDHandler(DTDHandler handler)
        {
            DTDHandler = handler;
        }

        void Parser.SetErrorHandler(ErrorHandler handler)
        {
            ErrorHandler = handler;
        }

        public virtual void SetLocale(CultureInfo locale)
        {
            //REVISIT:this methods is not part of SAX2 interfaces, we should throw exception
            //if any application uses SAX2 and sets locale also. -nb
            fConfiguration.Locale = locale;
        }

        // setDTDHandler(DTDHandler)
        
        //
        // Parser methods
        //
        /// <summary>
        /// Allow an application to register a document event handler.
        ///
        /// If the application does not register a document handler, all
        /// document events reported by the SAX parser will be silently
        /// ignored (this is the default behaviour implemented by
        /// HandlerBase).
        ///
        /// Applications may register a new or different handler in the
        /// middle of a parse, and the SAX parser must begin using the new
        /// handler immediately.
        /// </summary>
        /// <param name="documentHandler">the document handler</param>
        public virtual void SetDocumentHandler(DocumentHandler documentHandler)
        {
            fDocumentHandler = documentHandler;
        }

        // setContentHandler(ContentHandler)
        /// <summary>Return the current content handler.</summary>
        /// <returns>the current content handler, or null if none has been registered</returns>
        /// <seealso cref="SetContentHandler"/>
        public virtual ContentHandler ContentHandler
        {
            get
            {
                return fContentHandler;
            }
            // <summary>
            // Allow an application to register a content event handler.
            //
            // If the application does not register a content handler, all
            // content events reported by the SAX parser will be silently
            // ignored.
            //
            // Applications may register a new or different handler in the
            // middle of a parse, and the SAX parser must begin using the new
            // handler immediately.
            // </summary>
            // <param name="contentHandler">the content handler</param>
            // <seealso cref="ContentHandler"/>
            set
            {
                fContentHandler = value;
            }
        }

        // getContentHandler():ContentHandler
        /// <summary>Return the current DTD handler.</summary>
        /// <returns>the current DTD handler, or null if none has been registered</returns>
        /// <seealso cref="SetDTDHandler"/>
        public virtual DTDHandler DTDHandler
        {
            get
            {
                return fDTDHandler;
            }
            // <summary>
            // Allow an application to register a DTD event handler.
            //
            // If the application does not register a DTD handler, all DTD
            // events reported by the SAX parser will be silently ignored.
            //
            // Applications may register a new or different handler in the
            // middle of a parse, and the SAX parser must begin using the new
            // handler immediately.
            // </summary>
            // <param name="dtdHandler">the DTD handler</param>
            // <seealso cref="DTDHandler"/>
            set
            {
                fDTDHandler = value;
            }
        }

        // getDTDHandler():DTDHandler
        /// <summary>
        /// Set the state of any feature in a SAX2 parser.  The parser
        /// might not recognize the feature, and if it does recognize
        /// it, it might not be able to fulfill the request.
        /// </summary>
        /// <param name="featureId">the unique identifier (URI) of the feature</param>
        /// <param name="state">the requested state of the feature (true or false)</param>
        /// <exception cref="SAXNotRecognizedException">if the requested feature is not known</exception>
        /// <exception cref="SAXNotSupportedException">
        /// if the requested feature is known,
        ///                                  but the requested state is not supported
        /// </exception>
        public virtual void SetFeature(string featureId, bool state)
        {

            try {
                //
                // SAX2 Features
                //

                if (featureId.StartsWith(Constants.SAX_FEATURE_PREFIX, StringComparison.Ordinal)) {
                    int suffixLength = featureId.Length - Constants.SAX_FEATURE_PREFIX.Length;

                    // http://xml.org/sax/features/namespaces
                    if (suffixLength == Constants.NAMESPACES_FEATURE.Length &&
                        featureId.EndsWith(Constants.NAMESPACES_FEATURE, StringComparison.Ordinal)) {
                        fConfiguration.SetFeature(featureId, state);
                        fNamespaces = state;
                        return;
                    }

                    // http://xml.org/sax/features/namespace-prefixes
                    //   controls the reporting of raw prefixed names and Namespace
                    //   declarations (xmlns* attributes): when this feature is false
                    //   (the default), raw prefixed names may optionally be reported,
                    //   and xmlns* attributes must not be reported.
                    //
                    if (suffixLength == Constants.NAMESPACE_PREFIXES_FEATURE.Length &&
                        featureId.EndsWith(Constants.NAMESPACE_PREFIXES_FEATURE, StringComparison.Ordinal)) {
                        fNamespacePrefixes = state;
                        return;
                    }

                    // http://xml.org/sax/features/string-interning
                    //   controls the use of java.lang.String#intern() for strings
                    //   passed to SAX handlers.
                    //
                    if (suffixLength == Constants.STRING_INTERNING_FEATURE.Length &&
                        featureId.EndsWith(Constants.STRING_INTERNING_FEATURE, StringComparison.Ordinal)) {
                        if (!state) {
                            throw new SAXNotSupportedException(
                                SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                                "false-not-supported", new object [] {featureId}));
                        }
                        return;
                    }

                    // http://xml.org/sax/features/lexical-handler/parameter-entities
                    //   controls whether the beginning and end of parameter entities
                    //   will be reported to the LexicalHandler.
                    //
                    if (suffixLength == Constants.LEXICAL_HANDLER_PARAMETER_ENTITIES_FEATURE.Length &&
                        featureId.EndsWith(Constants.LEXICAL_HANDLER_PARAMETER_ENTITIES_FEATURE, StringComparison.Ordinal)) {
                        fLexicalHandlerParameterEntities = state;
                        return;
                    }

                    // http://xml.org/sax/features/resolve-dtd-uris
                    //   controls whether system identifiers will be absolutized relative to
                    //   their base URIs before reporting.
                    //
                    if (suffixLength == Constants.RESOLVE_DTD_URIS_FEATURE.Length &&
                        featureId.EndsWith(Constants.RESOLVE_DTD_URIS_FEATURE, StringComparison.Ordinal)) {
                        fResolveDTDURIs = state;
                        return;
                    }

                    // http://xml.org/sax/features/unicode-normalization-checking
                    //   controls whether Unicode normalization checking is performed
                    //   as per Appendix B of the XML 1.1 specification
                    //
                    if (suffixLength == Constants.UNICODE_NORMALIZATION_CHECKING_FEATURE.Length &&
                        featureId.EndsWith(Constants.UNICODE_NORMALIZATION_CHECKING_FEATURE, StringComparison.Ordinal)) {
                        // REVISIT: Allow this feature to be set once Unicode normalization
                        // checking is supported -- mrglavas.
                        if (state) {
                            throw new SAXNotSupportedException(
                                SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                                "true-not-supported", new object [] {featureId}));
                        }
                        return;
                    }

                    // http://xml.org/sax/features/xmlns-uris
                    //   controls whether the parser reports that namespace declaration
                    //   attributes as being in the namespace: http://www.w3.org/2000/xmlns/
                    //
                    if (suffixLength == Constants.XMLNS_URIS_FEATURE.Length &&
                        featureId.EndsWith(Constants.XMLNS_URIS_FEATURE, StringComparison.Ordinal)) {
                        fXMLNSURIs = state;
                        return;
                    }

                    // http://xml.org/sax/features/use-entity-resolver2
                    //   controls whether the methods of an object implementing
                    //   org.xml.sax.ext.EntityResolver2 will be used by the parser.
                    //
                    if (suffixLength == Constants.USE_ENTITY_RESOLVER2_FEATURE.Length &&
                        featureId.EndsWith(Constants.USE_ENTITY_RESOLVER2_FEATURE, StringComparison.Ordinal)) {
                        if (state != fUseEntityResolver2) {
                            fUseEntityResolver2 = state;
                            // Refresh EntityResolver wrapper.
                            EntityResolver = EntityResolver;
                        }
                        return;
                    }

                    //
                    // Read only features.
                    //

                    // http://xml.org/sax/features/is-standalone
                    //   reports whether the document specified a standalone document declaration.
                    // http://xml.org/sax/features/use-attributes2
                    //   reports whether Attributes objects passed to startElement also implement
                    //   the org.xml.sax.ext.Attributes2 interface.
                    // http://xml.org/sax/features/use-locator2
                    //   reports whether Locator objects passed to setDocumentLocator also implement
                    //   the org.xml.sax.ext.Locator2 interface.
                    // http://xml.org/sax/features/xml-1.1
                    //   reports whether the parser supports both XML 1.1 and XML 1.0.
                    if ((suffixLength == Constants.IS_STANDALONE_FEATURE.Length &&
                        featureId.EndsWith(Constants.IS_STANDALONE_FEATURE, StringComparison.Ordinal)) ||
                        (suffixLength == Constants.USE_ATTRIBUTES2_FEATURE.Length &&
                        featureId.EndsWith(Constants.USE_ATTRIBUTES2_FEATURE, StringComparison.Ordinal)) ||
                        (suffixLength == Constants.USE_LOCATOR2_FEATURE.Length &&
                        featureId.EndsWith(Constants.USE_LOCATOR2_FEATURE, StringComparison.Ordinal)) ||
                        (suffixLength == Constants.XML_11_FEATURE.Length &&
                        featureId.EndsWith(Constants.XML_11_FEATURE, StringComparison.Ordinal))) {
                        throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                            "feature-read-only", new object [] {featureId}));
                    }


                    //
                    // Drop through and perform default processing
                    //
                }

                //
                // Xerces Features
                //

                /*
                else if (featureId.startsWith(XERCES_FEATURES_PREFIX)) {
                    String feature = featureId.substring(XERCES_FEATURES_PREFIX.length());
                    //
                    // Drop through and perform default processing
                    //
                }
                */

                //
                // Default handling
                //

                fConfiguration.SetFeature(featureId, state);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Query the state of a feature.
        ///
        /// Query the current state of any feature in a SAX2 parser.  The
        /// parser might not recognize the feature.
        /// </summary>
        /// <param name="featureId">the unique identifier (URI) of the feature being set</param>
        /// <returns>the current state of the feature</returns>
        /// <exception cref="SAXNotRecognizedException">if the requested feature is not known</exception>
        /// <exception cref="SAXNotSupportedException">if the requested feature is known but not supported</exception>
        public virtual bool GetFeature(string featureId)
        {

            try {
                //
                // SAX2 Features
                //

                if (featureId.StartsWith(Constants.SAX_FEATURE_PREFIX, StringComparison.Ordinal)) {
                    int suffixLength = featureId.Length - Constants.SAX_FEATURE_PREFIX.Length;

                    // http://xml.org/sax/features/namespace-prefixes
                    //   controls the reporting of raw prefixed names and Namespace
                    //   declarations (xmlns* attributes): when this feature is false
                    //   (the default), raw prefixed names may optionally be reported,
                    //   and xmlns* attributes must not be reported.
                    //
                    if (suffixLength == Constants.NAMESPACE_PREFIXES_FEATURE.Length &&
                        featureId.EndsWith(Constants.NAMESPACE_PREFIXES_FEATURE, StringComparison.Ordinal)) {
                        return fNamespacePrefixes;
                    }
                    // http://xml.org/sax/features/string-interning
                    //   controls the use of java.lang.String#intern() for strings
                    //   passed to SAX handlers.
                    //
                    if (suffixLength == Constants.STRING_INTERNING_FEATURE.Length &&
                        featureId.EndsWith(Constants.STRING_INTERNING_FEATURE, StringComparison.Ordinal)) {
                        return true;
                    }

                    // http://xml.org/sax/features/is-standalone
                    //   reports whether the document specified a standalone document declaration.
                    //
                    if (suffixLength == Constants.IS_STANDALONE_FEATURE.Length &&
                        featureId.EndsWith(Constants.IS_STANDALONE_FEATURE, StringComparison.Ordinal)) {
                        return fStandalone;
                    }

                    // http://xml.org/sax/features/xml-1.1
                    //   reports whether the parser supports both XML 1.1 and XML 1.0.
                    //
                    if (suffixLength == Constants.XML_11_FEATURE.Length &&
                        featureId.EndsWith(Constants.XML_11_FEATURE, StringComparison.Ordinal)) {
                        return (fConfiguration is XML11Configurable);
                    }

                    // http://xml.org/sax/features/lexical-handler/parameter-entities
                    //   controls whether the beginning and end of parameter entities
                    //   will be reported to the LexicalHandler.
                    //
                    if (suffixLength == Constants.LEXICAL_HANDLER_PARAMETER_ENTITIES_FEATURE.Length &&
                        featureId.EndsWith(Constants.LEXICAL_HANDLER_PARAMETER_ENTITIES_FEATURE, StringComparison.Ordinal)) {
                        return fLexicalHandlerParameterEntities;
                    }

                    // http://xml.org/sax/features/resolve-dtd-uris
                    //   controls whether system identifiers will be absolutized relative to
                    //   their base URIs before reporting.
                    if (suffixLength == Constants.RESOLVE_DTD_URIS_FEATURE.Length &&
                        featureId.EndsWith(Constants.RESOLVE_DTD_URIS_FEATURE, StringComparison.Ordinal)) {
                        return fResolveDTDURIs;
                    }

                    // http://xml.org/sax/features/xmlns-uris
                    //   controls whether the parser reports that namespace declaration
                    //   attributes as being in the namespace: http://www.w3.org/2000/xmlns/
                    //
                    if (suffixLength == Constants.XMLNS_URIS_FEATURE.Length &&
                        featureId.EndsWith(Constants.XMLNS_URIS_FEATURE, StringComparison.Ordinal)) {
                        return fXMLNSURIs;
                    }

                    // http://xml.org/sax/features/unicode-normalization-checking
                    //   controls whether Unicode normalization checking is performed
                    //   as per Appendix B of the XML 1.1 specification
                    //
                    if (suffixLength == Constants.UNICODE_NORMALIZATION_CHECKING_FEATURE.Length &&
                        featureId.EndsWith(Constants.UNICODE_NORMALIZATION_CHECKING_FEATURE, StringComparison.Ordinal)) {
                        // REVISIT: Allow this feature to be set once Unicode normalization
                        // checking is supported -- mrglavas.
                        return false;
                    }

                    // http://xml.org/sax/features/use-entity-resolver2
                    //   controls whether the methods of an object implementing
                    //   org.xml.sax.ext.EntityResolver2 will be used by the parser.
                    //
                    if (suffixLength == Constants.USE_ENTITY_RESOLVER2_FEATURE.Length &&
                        featureId.EndsWith(Constants.USE_ENTITY_RESOLVER2_FEATURE, StringComparison.Ordinal)) {
                        return fUseEntityResolver2;
                    }

                    // http://xml.org/sax/features/use-attributes2
                    //   reports whether Attributes objects passed to startElement also implement
                    //   the org.xml.sax.ext.Attributes2 interface.
                    // http://xml.org/sax/features/use-locator2
                    //   reports whether Locator objects passed to setDocumentLocator also implement
                    //   the org.xml.sax.ext.Locator2 interface.
                    //
                    if ((suffixLength == Constants.USE_ATTRIBUTES2_FEATURE.Length &&
                        featureId.EndsWith(Constants.USE_ATTRIBUTES2_FEATURE, StringComparison.Ordinal)) ||
                        (suffixLength == Constants.USE_LOCATOR2_FEATURE.Length &&
                        featureId.EndsWith(Constants.USE_LOCATOR2_FEATURE, StringComparison.Ordinal))) {
                        return true;
                    }


                    //
                    // Drop through and perform default processing
                    //
                }

                //
                // Xerces Features
                //

                /*
                else if (featureId.startsWith(XERCES_FEATURES_PREFIX)) {
                    //
                    // Drop through and perform default processing
                    //
                }
                */

                return fConfiguration.GetFeature(featureId);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        // getFeature(String):boolean
        /// <summary>
        /// Set the value of any property in a SAX2 parser.  The parser
        /// might not recognize the property, and if it does recognize
        /// it, it might not support the requested value.
        /// </summary>
        /// <param name="propertyId">the unique identifier (URI) of the property being set</param>
        /// <param name="value">the value to which the property is being set</param>
        /// <exception cref="SAXNotRecognizedException">if the requested property is not known</exception>
        /// <exception cref="SAXNotSupportedException">
        /// if the requested property is known,
        ///                                  but the requested value is not supported
        /// </exception>
        public virtual void SetProperty(string propertyId, object value)
        {

            try {
                //
                // SAX2 core properties
                //

                if (propertyId.StartsWith(Constants.SAX_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                    int suffixLength = propertyId.Length - Constants.SAX_PROPERTY_PREFIX.Length;

                    //
                    // http://xml.org/sax/properties/lexical-handler
                    // Value type: org.xml.sax.ext.LexicalHandler
                    // Access: read/write, pre-parse only
                    //   Set the lexical event handler.
                    //
                    if (suffixLength == Constants.LEXICAL_HANDLER_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.LEXICAL_HANDLER_PROPERTY, StringComparison.Ordinal)) {
                        try {
                            LexicalHandler = (LexicalHandler)value;
                        }
                        catch (InvalidCastException) {
                            throw new SAXNotSupportedException(
                                SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                                "incompatible-class", new object [] {propertyId, "org.xml.sax.ext.LexicalHandler"}));
                        }
                        return;
                    }
                    //
                    // http://xml.org/sax/properties/declaration-handler
                    // Value type: org.xml.sax.ext.DeclHandler
                    // Access: read/write, pre-parse only
                    //   Set the DTD declaration event handler.
                    //
                    if (suffixLength == Constants.DECLARATION_HANDLER_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.DECLARATION_HANDLER_PROPERTY, StringComparison.Ordinal)) {
                        try {
                            DeclHandler = (DeclHandler)value;
                        }
                        catch (InvalidCastException) {
                            throw new SAXNotSupportedException(
                                SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                                "incompatible-class", new object [] {propertyId, "org.xml.sax.ext.DeclHandler"}));
                        }
                        return;
                    }
                    //
                    // http://xml.org/sax/properties/dom-node
                    // Value type: DOM Node
                    // Access: read-only
                    //   Get the DOM node currently being visited, if the SAX parser is
                    //   iterating over a DOM tree.  If the parser recognises and
                    //   supports this property but is not currently visiting a DOM
                    //   node, it should return null (this is a good way to check for
                    //   availability before the parse begins).
                    // http://xml.org/sax/properties/document-xml-version
                    // Value type: java.lang.String
                    // Access: read-only
                    //   The literal string describing the actual XML version of the document.
                    //
                    if ((suffixLength == Constants.DOM_NODE_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.DOM_NODE_PROPERTY, StringComparison.Ordinal)) ||
                        (suffixLength == Constants.DOCUMENT_XML_VERSION_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.DOCUMENT_XML_VERSION_PROPERTY, StringComparison.Ordinal))) {
                        throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                            "property-read-only", new object [] {propertyId}));
                    }
                    //
                    // Drop through and perform default processing
                    //
                }

                //
                // Xerces Properties
                //

                /*
                else if (propertyId.startsWith(XERCES_PROPERTIES_PREFIX)) {
                    //
                    // Drop through and perform default processing
                    //
                }
                */

                //
                // Perform default processing
                //

                fConfiguration.SetProperty(propertyId, value);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "property-not-supported", new object [] {identifier}));
                }
            }
        }

        // setProperty(String,Object)
        /// <summary>
        /// Query the value of a property.
        ///
        /// Return the current value of a property in a SAX2 parser.
        /// The parser might not recognize the property.
        /// </summary>
        /// <param name="propertyId">the unique identifier (URI) of the property being set</param>
        /// <returns>the current value of the property</returns>
        /// <exception cref="SAXNotRecognizedException">if the requested property is not known</exception>
        /// <exception cref="SAXNotSupportedException">if the requested property is known but not supported</exception>
        public virtual object GetProperty(string propertyId)
        {

            try {
                //
                // SAX2 core properties
                //

                if (propertyId.StartsWith(Constants.SAX_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                    int suffixLength = propertyId.Length - Constants.SAX_PROPERTY_PREFIX.Length;

                    //
                    // http://xml.org/sax/properties/document-xml-version
                    // Value type: java.lang.String
                    // Access: read-only
                    //   The literal string describing the actual XML version of the document.
                    //
                    if (suffixLength == Constants.DOCUMENT_XML_VERSION_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.DOCUMENT_XML_VERSION_PROPERTY, StringComparison.Ordinal)) {
                        return fVersion;
                    }

                    //
                    // http://xml.org/sax/properties/lexical-handler
                    // Value type: org.xml.sax.ext.LexicalHandler
                    // Access: read/write, pre-parse only
                    //   Set the lexical event handler.
                    //
                    if (suffixLength == Constants.LEXICAL_HANDLER_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.LEXICAL_HANDLER_PROPERTY, StringComparison.Ordinal)) {
                        return LexicalHandler;
                    }
                    //
                    // http://xml.org/sax/properties/declaration-handler
                    // Value type: org.xml.sax.ext.DeclHandler
                    // Access: read/write, pre-parse only
                    //   Set the DTD declaration event handler.
                    //
                    if (suffixLength == Constants.DECLARATION_HANDLER_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.DECLARATION_HANDLER_PROPERTY, StringComparison.Ordinal)) {
                        return DeclHandler;
                    }

                    //
                    // http://xml.org/sax/properties/dom-node
                    // Value type: DOM Node
                    // Access: read-only
                    //   Get the DOM node currently being visited, if the SAX parser is
                    //   iterating over a DOM tree.  If the parser recognises and
                    //   supports this property but is not currently visiting a DOM
                    //   node, it should return null (this is a good way to check for
                    //   availability before the parse begins).
                    //
                    if (suffixLength == Constants.DOM_NODE_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.DOM_NODE_PROPERTY, StringComparison.Ordinal)) {
                        // we are not iterating a DOM tree
                        throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                            "dom-node-read-not-supported", null));
                    }

                    //
                    // Drop through and perform default processing
                    //
                }

                //
                // Xerces properties
                //

                /*
                else if (propertyId.startsWith(XERCES_PROPERTIES_PREFIX)) {
                    //
                    // Drop through and perform default processing
                    //
                }
                */

                //
                // Perform default processing
                //

                return fConfiguration.GetProperty(propertyId);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "property-not-supported", new object [] {identifier}));
                }
            }
        }

        // setDeclHandler(DeclHandler)
        /// <summary>Returns the DTD declaration event handler.</summary>
        /// <returns>the DTD declaration handler</returns>
        /// <exception cref="SAXNotRecognizedException">not thrown by the abstract SAX parser</exception>
        /// <exception cref="SAXNotSupportedException">not thrown by the abstract SAX parser</exception>
        /// <seealso cref="SetDeclHandler"/>
        protected internal virtual DeclHandler DeclHandler
        {
            get
            {
                return fDeclHandler;
            }
            // <summary>
            // Set the DTD declaration event handler.
            //
            // This method is the equivalent to the property:
            // <pre>
            // http://xml.org/sax/properties/declaration-handler
            // </pre>
            // </summary>
            // <param name="handler">The new handler.</param>
            // <exception cref="SAXNotRecognizedException">not thrown by the abstract SAX parser</exception>
            // <exception cref="SAXNotSupportedException">if parse in progress</exception>
            // <seealso cref="DeclHandler"/>
            // <seealso cref="SetProperty"/>
            set
            {

                if (fParseInProgress) {
                    throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "property-not-parsing-supported",
                        new object [] {"http://xml.org/sax/properties/declaration-handler"}));
                }
                fDeclHandler = value;
            }
        }

        // setLexicalHandler(LexicalHandler)
        /// <summary>Returns the lexical handler.</summary>
        /// <seealso cref="SetLexicalHandler"/>
        /// <returns>the lexical handler</returns>
        /// <exception cref="SAXNotRecognizedException">not thrown by the abstract SAX parser</exception>
        /// <exception cref="SAXNotSupportedException">not thrown by the abstract SAX parser</exception>
        protected internal virtual LexicalHandler LexicalHandler
        {
            get
            {
                return fLexicalHandler;
            }
            // <summary>
            // Set the lexical event handler.
            //
            // This method is the equivalent to the property:
            // <pre>
            // http://xml.org/sax/properties/lexical-handler
            // </pre>
            // </summary>
            // <param name="handler">lexical event handler</param>
            // <exception cref="SAXNotRecognizedException">not thrown by the abstract SAX parser</exception>
            // <exception cref="SAXNotSupportedException">if parse in progress</exception>
            // <seealso cref="LexicalHandler"/>
            // <seealso cref="SetProperty"/>
            set
            {

                if (fParseInProgress) {
                    throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                        "property-not-parsing-supported",
                        new object [] {"http://xml.org/sax/properties/lexical-handler"}));
                }
                fLexicalHandler = value;
            }
        }

        // getLexicalHandler():LexicalHandler
        /// <summary>Send startPrefixMapping events.</summary>
        /// <exception cref="SAXException">if an error occurs</exception>
        protected internal void StartNamespaceMapping()
        {
            int count = fNamespaceContext.DeclaredPrefixCount;
            if (count > 0) {
                string prefix = null;
                string uri = null;
                for (int i = 0; i < count; i++) {
                    prefix = fNamespaceContext.GetDeclaredPrefixAt(i);
                    uri = fNamespaceContext.GetURI(prefix);
                    fContentHandler.StartPrefixMapping(prefix,
                        (uri == null) ? "" : uri);
                }
            }
        }

        /// <summary>Send endPrefixMapping events.</summary>
        /// <exception cref="SAXException">if an error occurs</exception>
        protected internal void EndNamespaceMapping()
        {
            int count = fNamespaceContext.DeclaredPrefixCount;
            if (count > 0) {
                for (int i = 0; i < count; i++) {
                    fContentHandler.EndPrefixMapping(fNamespaceContext.GetDeclaredPrefixAt(i));
                }
            }
        }

        //
        // XMLDocumentParser methods
        //
        // PORT: Java widens the overridden member to public; C# keeps the base access.
        protected internal override void Reset()
        {
            base.Reset();

            // reset state
            fInDTD = false;
            fVersion = "1.0";
            fStandalone = false;

            // features
            fNamespaces = fConfiguration.GetFeature(NAMESPACES);
            fAugmentations = null;
            fDeclaredAttrs = null;
        }

        // reset()
        
        //
        // Classes
        //
        protected internal sealed class LocatorProxy : Locator2
        {
            //
            // Data
            //
            /// <summary>XML locator.</summary>
            internal XMLLocator fLocator;

            //
            // Constructors
            //
            /// <summary>Constructs an XML locator proxy.</summary>
            /// <param name="locator">an XML locator</param>
            public LocatorProxy(XMLLocator locator)
            {
                fLocator = locator;
            }

            //
            // Locator methods
            //
            /// <summary>Public identifier.</summary>
            public string PublicId
            {
                get
                {
                    return fLocator.PublicId;
                }
            }

            /// <summary>System identifier.</summary>
            public string SystemId
            {
                get
                {
                    return fLocator.ExpandedSystemId;
                }
            }

            /// <summary>Line number.</summary>
            public int LineNumber
            {
                get
                {
                    return fLocator.LineNumber;
                }
            }

            /// <summary>Column number.</summary>
            public int ColumnNumber
            {
                get
                {
                    return fLocator.ColumnNumber;
                }
            }

            // Locator2 methods
            public string XMLVersion
            {
                get
                {
                    return fLocator.XMLVersion;
                }
            }

            public string Encoding
            {
                get
                {
                    return fLocator.Encoding;
                }
            }
        }

        // class LocatorProxy
        protected internal sealed class AttributesProxy : AttributeList, Attributes2
        {
            //
            // Data
            //
            /// <summary>XML attributes.</summary>
            internal XMLAttributes fAttributes;

            //
            // Public methods
            //
            /// <summary>Sets the XML attributes.</summary>
            /// <param name="attributes">the XML attributes</param>
            public void SetAttributes(XMLAttributes attributes)
            {
                fAttributes = attributes;
            }

            // setAttributes(XMLAttributes)
            public int Length
            {
                get
                {
                    return fAttributes.Length;
                }
            }

            public string GetName(int i)
            {
                return fAttributes.GetQName(i);
            }

            public string GetQName(int index)
            {
                return fAttributes.GetQName(index);
            }

            public string GetURI(int index)
            {
                // REVISIT: this hides the fact that internally we use
                //          null instead of empty string
                //          SAX requires URI to be a string or an empty string
                string uri= fAttributes.GetURI(index);
                return uri != null ? uri : "";
            }

            public string GetLocalName(int index)
            {
                return fAttributes.GetLocalName(index);
            }

            public string GetType(int i)
            {
                return fAttributes.GetType(i);
            }

            public string GetType(string name)
            {
                return fAttributes.GetType(name);
            }

            public string GetType(string uri, string localName)
            {
                return uri.Length == 0 ? fAttributes.GetType(null, localName) :
                                           fAttributes.GetType(uri, localName);
            }

            public string GetValue(int i)
            {
                return fAttributes.GetValue(i);
            }

            public string GetValue(string name)
            {
                return fAttributes.GetValue(name);
            }

            public string GetValue(string uri, string localName)
            {
                return uri.Length == 0 ? fAttributes.GetValue(null, localName) :
                                           fAttributes.GetValue(uri, localName);
            }

            public int GetIndex(string qName)
            {
                return fAttributes.GetIndex(qName);
            }

            public int GetIndex(string uri, string localPart)
            {
                return uri.Length == 0 ? fAttributes.GetIndex(null, localPart) :
                                           fAttributes.GetIndex(uri, localPart);
            }

            // Attributes2 methods
            // REVISIT: Localize exception messages. -- mrglavas
            public bool IsDeclared(int index)
            {
                if (index < 0 || index >= fAttributes.Length) {
                    throw new IndexOutOfRangeException("Array index out of range: " + index);
                }
                return true.Equals(
                    fAttributes.GetAugmentations(index).GetItem(
                    Constants.ATTRIBUTE_DECLARED));
            }

            public bool IsDeclared(string qName)
            {
                int index = GetIndex(qName);
                if (index == -1) {
                    throw new ArgumentException(qName);
                }
                return true.Equals(
                    fAttributes.GetAugmentations(index).GetItem(
                    Constants.ATTRIBUTE_DECLARED));
            }

            public bool IsDeclared(string uri, string localName)
            {
                int index = GetIndex(uri, localName);
                if (index == -1) {
                    throw new ArgumentException(localName);
                }
                return true.Equals(
                    fAttributes.GetAugmentations(index).GetItem(
                    Constants.ATTRIBUTE_DECLARED));
            }

            public bool IsSpecified(int index)
            {
                if (index < 0 || index >= fAttributes.Length) {
                    throw new IndexOutOfRangeException("Array index out of range: " + index);
                }
                return fAttributes.IsSpecified(index);
            }

            public bool IsSpecified(string qName)
            {
                int index = GetIndex(qName);
                if (index == -1) {
                    throw new ArgumentException(qName);
                }
                return fAttributes.IsSpecified(index);
            }

            public bool IsSpecified(string uri, string localName)
            {
                int index = GetIndex(uri, localName);
                if (index == -1) {
                    throw new ArgumentException(localName);
                }
                return fAttributes.IsSpecified(index);
            }
        }

        // class AttributesProxy
        
        
        // PSVIProvider methods
        public virtual ElementPSVI ElementPSVI
        {
            get
            {
                return (fAugmentations != null)?(ElementPSVI)fAugmentations.GetItem(Constants.ELEMENT_PSVI):null;
            }
        }

        public virtual AttributePSVI GetAttributePSVI(int index)
        {
            return (AttributePSVI)fAttributesProxy.fAttributes.GetAugmentations(index).GetItem(Constants.ATTRIBUTE_PSVI);
        }

        public virtual AttributePSVI GetAttributePSVIByName(string uri, string localname)
        {
            return (AttributePSVI)fAttributesProxy.fAttributes.GetAugmentations(uri, localname).GetItem(Constants.ATTRIBUTE_PSVI);
        }
    }
}
