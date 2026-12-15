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
// (org/apache/xerces/impl/XMLNamespaceBinder.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class performs namespace binding on the startElement and endElement
    /// method calls and passes all other methods through to the registered
    /// document handler. This class can be configured to only pass the
    /// start and end prefix mappings (start/endPrefixMapping).
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    /// </ul>
    /// </summary>
    public class XMLNamespaceBinder : XMLComponent, XMLDocumentFilter
    {
        //
        // Constants
        //
        
        // feature identifiers
        /// <summary>Feature identifier: namespaces.</summary>
        protected internal static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        NAMESPACES,
    };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = {
        null,
    };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,
        ERROR_REPORTER,
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
        null,
    };

        //
        // Data
        //
        
        // features
        /// <summary>Namespaces.</summary>
        protected internal bool fNamespaces;

        // properties
        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>Error reporter.</summary>
        protected internal XMLErrorReporter fErrorReporter;

        // handlers
        /// <summary>Document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        protected internal XMLDocumentSource fDocumentSource;

        // settings
        /// <summary>Only pass start and end prefix mapping events.</summary>
        protected internal bool fOnlyPassPrefixMappingEvents;

        // shared context
        /// <summary>Namespace context.</summary>
        private NamespaceContext fNamespaceContext;

        // temp vars
        /// <summary>Attribute QName.</summary>
        private readonly QName fAttributeQName = new QName();

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLNamespaceBinder()
        {
        }

        // setOnlyPassPrefixMappingEvents(boolean)
        /// <summary>
        /// Returns true if the namespace binder only passes the prefix mapping
        /// events to the registered document handler; false if the namespace
        /// binder passes all document events.
        /// </summary>
        public virtual bool OnlyPassPrefixMappingEvents
        {
            get
            {
                return fOnlyPassPrefixMappingEvents;
            }
            // <summary>
            // Sets whether the namespace binder only passes the prefix mapping
            // events to the registered document handler or passes all document
            // events.
            // </summary>
            // <param name="onlyPassPrefixMappingEvents">
            // True to pass only the prefix
            //                                    mapping events; false to pass
            //                                    all events.
            // </param>
            set
            {
                fOnlyPassPrefixMappingEvents = value;
            }
        }

        // getOnlyPassPrefixMappingEvents():boolean
        
        //
        // XMLComponent methods
        //
        public virtual void Reset(XMLComponentManager componentManager)
        {

            // features
            try {
                fNamespaces = componentManager.GetFeature(NAMESPACES);
            }
            catch (XMLConfigurationException) {
                fNamespaces = true;
            }

            // Xerces properties
            fSymbolTable = (SymbolTable)componentManager.GetProperty(SYMBOL_TABLE);
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);
        }

        // reset(XMLComponentManager)
        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedFeatures
        {
            get
            {
                return (string[])(RECOGNIZED_FEATURES.Clone());
            }
        }

        // getRecognizedFeatures():String[]
        /// <summary>
        /// Sets the state of a feature. This method is called by the component
        /// manager any time after reset when a feature changes state.
        ///
        /// <strong>Note:</strong> Components should silently ignore features
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="state">The state of the feature.</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized or cannot be set</exception>
        public virtual void SetFeature(string featureId, bool state)
        {
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this component. This method may return null if no properties
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedProperties
        {
            get
            {
                return (string[])(RECOGNIZED_PROPERTIES.Clone());
            }
        }

        // getRecognizedProperties():String[]
        /// <summary>Sets the value of a property during parsing.</summary>
        /// <param name="propertyId"></param>
        /// <param name="value"></param>
        public virtual void SetProperty(string propertyId, object value)
        {

            // Xerces properties
            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.SYMBOL_TABLE_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.SYMBOL_TABLE_PROPERTY, StringComparison.Ordinal)) {
                    fSymbolTable = (SymbolTable)value;
                }
                else if (suffixLength == Constants.ERROR_REPORTER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ERROR_REPORTER_PROPERTY, StringComparison.Ordinal)) {
                    fErrorReporter = (XMLErrorReporter)value;
                }
                return;
            }
        }

        // setProperty(String,Object)
        /// <summary>
        /// Returns the default state for a feature, or null if this
        /// component does not want to report a default value for this
        /// feature.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        public virtual bool? GetFeatureDefault(string featureId)
        {
            for (int i = 0; i < RECOGNIZED_FEATURES.Length; i++) {
                if (RECOGNIZED_FEATURES[i].Equals(featureId, StringComparison.Ordinal)) {
                    return FEATURE_DEFAULTS[i];
                }
            }
            return null;
        }

        // getFeatureDefault(String):Boolean
        /// <summary>
        /// Returns the default state for a property, or null if this
        /// component does not want to report a default value for this
        /// property.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        public virtual object GetPropertyDefault(string propertyId)
        {
            for (int i = 0; i < RECOGNIZED_PROPERTIES.Length; i++) {
                if (RECOGNIZED_PROPERTIES[i].Equals(propertyId, StringComparison.Ordinal)) {
                    return PROPERTY_DEFAULTS[i];
                }
            }
            return null;
        }

        // setDocumentHandler(XMLDocumentHandler)
        /// <summary>Returns the document handler</summary>
        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return fDocumentHandler;
            }
            // <summary>Sets the document handler to receive information about the document.</summary>
            set
            {
                fDocumentHandler = value;
            }
        }

        // setDocumentSource
        /// <summary>Returns the document source</summary>
        public virtual XMLDocumentSource DocumentSource
        {
            get
            {
                return fDocumentSource;
            }
            // <summary>Sets the document source</summary>
            set
            {
                fDocumentSource = value;
            }
        }

        // getDocumentSource
        /// <summary>
        /// This method notifies the start of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the general entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/>.</exception>
        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.StartGeneralEntity(name, identifier, encoding, augs);
            }
        }

        // startEntity(String,String,String,String,String)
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
        /// <param name="version">The XML version, or null if not specified.</param>
        /// <param name="encoding">The IANA encoding name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.TextDecl(version, encoding, augs);
            }
        }

        // textDecl(String,String)
        /// <summary>The start of the document.</summary>
        /// <param name="locator">
        /// The system identifier of the entity if the entity
        ///                 is external, null otherwise.
        /// </param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="namespaceContext">
        /// The namespace context in effect at the
        ///                 start of this document.
        ///                 This object represents the current context.
        ///                 Implementors of this class are responsible
        ///                 for copying the namespace bindings from the
        ///                 the current context (and its parent contexts)
        ///                 if that information is important.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            fNamespaceContext = namespaceContext;

            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.StartDocument(locator, encoding, namespaceContext, augs);
            }
        }

        // startDocument(XMLLocator,String)
        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">The XML version.</param>
        /// <param name="encoding">
        /// The IANA encoding name of the document, or null if
        ///                   not specified.
        /// </param>
        /// <param name="standalone">The standalone value, or null if not specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.XmlDecl(version, encoding, standalone, augs);
            }
        }

        // xmlDecl(String,String,String)
        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">The name of the root element.</param>
        /// <param name="publicId">
        /// The public identifier if an external DTD or null
        ///                    if the external DTD is specified using SYSTEM.
        /// </param>
        /// <param name="systemId">
        /// The system identifier if an external DTD, null
        ///                    otherwise.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.DoctypeDecl(rootElement, publicId, systemId, augs);
            }
        }

        // doctypeDecl(String,String,String)
        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.Comment(text, augs);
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
        /// <param name="target">The target.</param>
        /// <param name="data">The data or null if none specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.ProcessingInstruction(target, data, augs);
            }
        }

        // processingInstruction(String,XMLString)
        /// <summary>
        /// Binds the namespaces. This method will handle calling the
        /// document handler to start the prefix mappings.
        ///
        /// <strong>Note:</strong> This method makes use of the
        /// fAttributeQName variable. Any contents of the variable will
        /// be destroyed. Caller should copy the values out of this
        /// temporary variable before calling this method.
        /// </summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            if (fNamespaces) {
                HandleStartElement(element, attributes, augs, false);
            }
            else if (fDocumentHandler != null) {
                fDocumentHandler.StartElement(element, attributes, augs);
            }
        }

        // startElement(QName,XMLAttributes)
        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            if (fNamespaces) {
                HandleStartElement(element, attributes, augs, true);
                HandleEndElement(element, augs, true);
            }
            else if (fDocumentHandler != null) {
                fDocumentHandler.EmptyElement(element, attributes, augs);
            }
        }

        // emptyElement(QName,XMLAttributes)
        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Characters(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.Characters(text, augs);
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
        /// <param name="text">The ignorable whitespace.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.IgnorableWhitespace(text, augs);
            }
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndElement(QName element, Augmentations augs)
        {

            if (fNamespaces) {
                HandleEndElement(element, augs, false);
            }
            else if (fDocumentHandler != null) {
                fDocumentHandler.EndElement(element, augs);
            }
        }

        // endElement(QName)
        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartCDATA(Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.StartCDATA(augs);
            }
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndCDATA(Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.EndCDATA(augs);
            }
        }

        // endCDATA()
        /// <summary>The end of the document.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDocument(Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.EndDocument(augs);
            }
        }

        // endDocument()
        /// <summary>
        /// This method notifies the end of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                fDocumentHandler.EndGeneralEntity(name, augs);
            }
        }

        // endEntity(String)
        
        //
        // Protected methods
        //
        /// <summary>Handles start element.</summary>
        protected internal virtual void HandleStartElement(QName element, XMLAttributes attributes, Augmentations augs, bool isEmpty)
        {

            // add new namespace context
            fNamespaceContext.PushContext();

            if (element.prefix == XMLSymbols.PREFIX_XMLNS) {
                fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                           "ElementXMLNSPrefix",
                                           new object[]{element.rawname},
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
            }

            // search for new namespace bindings
            int length = attributes.Length;
            for (int i = 0; i < length; i++) {
                string localpart = attributes.GetLocalName(i);
                string prefix1 = attributes.GetPrefix(i);
                // when it's of form xmlns="..." or xmlns:prefix1="...",
                // it's a namespace declaration. but prefix1:xmlns="..." isn't.
                if (prefix1 == XMLSymbols.PREFIX_XMLNS ||
                    prefix1 == XMLSymbols.EMPTY_STRING && localpart == XMLSymbols.PREFIX_XMLNS) {

                    // get the internalized value of this attribute
                    string uri = fSymbolTable.AddSymbol(attributes.GetValue(i));

                    // 1. "xmlns" can't be bound to any namespace
                    if (prefix1 == XMLSymbols.PREFIX_XMLNS && localpart == XMLSymbols.PREFIX_XMLNS) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "CantBindXMLNS",
                                                   new object[]{attributes.GetQName(i)},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }

                    // 2. the namespace for "xmlns" can't be bound to any prefix1
                    if (uri == NamespaceContextConstants.XMLNS_URI) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "CantBindXMLNS",
                                                   new object[]{attributes.GetQName(i)},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }

                    // 3. "xml" can't be bound to any other namespace than it's own
                    if (localpart == XMLSymbols.PREFIX_XML) {
                        if (uri != NamespaceContextConstants.XML_URI) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                       "CantBindXML",
                                                       new object[]{attributes.GetQName(i)},
                                                       XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }
                    // 4. the namespace for "xml" can't be bound to any other prefix1
                    else {
                        if (uri ==NamespaceContextConstants.XML_URI) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                       "CantBindXML",
                                                       new object[]{attributes.GetQName(i)},
                                                       XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }

                    prefix1 = localpart != XMLSymbols.PREFIX_XMLNS ? localpart : XMLSymbols.EMPTY_STRING;

                    // http://www.w3.org/TR/1999/REC-xml-names-19990114/#dt-prefix1
                    // We should only report an error if there is a prefix1,
                    // that is, the local part is not "xmlns". -SG
                    // Since this is an error condition in XML 1.0,
                    // and should be relatively uncommon in XML 1.1,
                    // making this test into a method call to reuse code
                    // should be acceptable.  - NG
                    if(PrefixBoundToNullURI(uri, localpart)) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "EmptyPrefixedAttName",
                                                   new object[]{attributes.GetQName(i)},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        continue;
                    }

                    // declare prefix1 in context
                    fNamespaceContext.DeclarePrefix(prefix1, uri.Length != 0 ? uri : null);

                }
            }

            // bind the element
            string prefix = element.prefix != null
                          ? element.prefix : XMLSymbols.EMPTY_STRING;
            element.uri = fNamespaceContext.GetURI(prefix);
            if (element.prefix == null && element.uri != null) {
                element.prefix = XMLSymbols.EMPTY_STRING;
            }
            if (element.prefix != null && element.uri == null) {
                fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                           "ElementPrefixUnbound",
                                           new object[]{element.prefix, element.rawname},
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
            }

            // bind the attributes
            for (int i = 0; i < length; i++) {
                attributes.GetName(i, fAttributeQName);
                string aprefix = fAttributeQName.prefix != null
                               ? fAttributeQName.prefix : XMLSymbols.EMPTY_STRING;
                string arawname = fAttributeQName.rawname;
                if (arawname == XMLSymbols.PREFIX_XMLNS) {
                    fAttributeQName.uri = fNamespaceContext.GetURI(XMLSymbols.PREFIX_XMLNS);
                    attributes.SetName(i, fAttributeQName);
                }
                else if (aprefix != XMLSymbols.EMPTY_STRING) {
                    fAttributeQName.uri = fNamespaceContext.GetURI(aprefix);
                    if (fAttributeQName.uri == null) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "AttributePrefixUnbound",
                                                   new object[]{element.rawname,arawname,aprefix},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }
                    attributes.SetName(i, fAttributeQName);
                }
            }

            // verify that duplicate attributes don't exist
            // Example: <foo xmlns:a='NS' xmlns:b='NS' a:attr='v1' b:attr='v2'/>
            int attrCount = attributes.Length;
            for (int i = 0; i < attrCount - 1; i++) {
                string auri = attributes.GetURI(i);
                if (auri == null || auri == NamespaceContextConstants.XMLNS_URI) {
                    continue;
                }
                string alocalpart = attributes.GetLocalName(i);
                for (int j = i + 1; j < attrCount; j++) {
                    string blocalpart = attributes.GetLocalName(j);
                    string buri = attributes.GetURI(j);
                    if (alocalpart == blocalpart && auri == buri) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "AttributeNSNotUnique",
                                                   new object[]{element.rawname,alocalpart, auri},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }
                }
            }

            // call handler
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                if (isEmpty) {
                    fDocumentHandler.EmptyElement(element, attributes, augs);
                }
                else {
                    fDocumentHandler.StartElement(element, attributes, augs);
                }
            }
        }

        // handleStartElement(QName,XMLAttributes,boolean)
        /// <summary>Handles end element.</summary>
        protected internal virtual void HandleEndElement(QName element, Augmentations augs, bool isEmpty)
        {

            // bind element
            string eprefix = element.prefix != null ? element.prefix : XMLSymbols.EMPTY_STRING;
            element.uri = fNamespaceContext.GetURI(eprefix);
            if (element.uri != null) {
                element.prefix = eprefix;
            }

            // call handlers
            if (fDocumentHandler != null && !fOnlyPassPrefixMappingEvents) {
                if (!isEmpty) {
                    fDocumentHandler.EndElement(element, augs);
                }
            }

            // pop context
            fNamespaceContext.PopContext();
        }

        // handleEndElement(QName,boolean)
        
        // returns true iff the given prefix is bound to "" *and*
        // this is disallowed by the version of XML namespaces in use.
        protected internal virtual bool PrefixBoundToNullURI(string uri, string localpart)
        {
            return (uri == XMLSymbols.EMPTY_STRING && localpart != XMLSymbols.PREFIX_XMLNS);
        }

        // prefixBoundToNullURI(String, String):  boolean
    }
}
