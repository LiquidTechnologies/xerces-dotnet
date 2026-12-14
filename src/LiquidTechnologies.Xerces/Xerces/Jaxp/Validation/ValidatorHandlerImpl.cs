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
// (org/apache/xerces/jaxp/validation/ValidatorHandlerImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>
    /// Implementation of ValidatorHandler for W3C XML Schemas and
    /// also a validator helper for <c>SAXSource</c>s.
    /// </summary>
    internal sealed class ValidatorHandlerImpl : ValidatorHandler, DTDHandler, EntityState, LexicalHandler, PSVIProvider, ValidatorHelper, XMLDocumentHandler
    {
        // feature identifiers
        /// <summary>Feature identifier: namespace prefixes.</summary>
        private static readonly string NAMESPACE_PREFIXES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACE_PREFIXES_FEATURE;

        /// <summary>Feature identifier: string interning.</summary>
        private static readonly string STRING_INTERNING = Constants.SAX_FEATURE_PREFIX + Constants.STRING_INTERNING_FEATURE;

        /// <summary>Feature identifier: strings interned.</summary>
        private static readonly string STRINGS_INTERNED = Constants.XERCES_FEATURE_PREFIX + Constants.STRINGS_INTERNED_FEATURE;

        // property identifiers
        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: lexical handler.</summary>
        private static readonly string LEXICAL_HANDLER = Constants.SAX_PROPERTY_PREFIX + Constants.LEXICAL_HANDLER_PROPERTY;

        /// <summary>Property identifier: namespace context.</summary>
        private static readonly string NAMESPACE_CONTEXT = Constants.XERCES_PROPERTY_PREFIX + Constants.NAMESPACE_CONTEXT_PROPERTY;

        /// <summary>Property identifier: XML Schema validator.</summary>
        private static readonly string SCHEMA_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: security manager.</summary>
        private static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        private static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: validation manager.</summary>
        private static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: xml schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        //
        // Data
        //
        /// <summary>Error reporter.</summary>
        private readonly XMLErrorReporter fErrorReporter;

        /// <summary>The namespace context of this document: stores namespaces in scope</summary>
        private readonly NamespaceContext fNamespaceContext;

        /// <summary>Schema validator. *</summary>
        private readonly XMLSchemaValidatorImpl fSchemaValidator;

        /// <summary>Symbol table *</summary>
        private readonly SymbolTable fSymbolTable;

        /// <summary>Validation manager.</summary>
        private readonly ValidationManager fValidationManager;

        /// <summary>Component manager. *</summary>
        private readonly XMLSchemaValidatorComponentManager fComponentManager;

        /// <summary>XML Locator wrapper for SAX. *</summary>
        private readonly SAXLocatorWrapper fSAXLocatorWrapper = new SAXLocatorWrapper();

        /// <summary>Flag used to track whether the namespace context needs to be pushed.</summary>
        private bool fNeedPushNSContext = true;

        /// <summary>Map for tracking unparsed entities.</summary>
        private Hashtable fUnparsedEntities = null;

        /// <summary>Flag used to track whether XML names and Namespace URIs have been internalized.</summary>
        private bool fStringsInternalized = false;

        /// <summary>Fields for start element, end element, characters, comments and processing instructions. *</summary>
        private readonly QName fElementQName = new QName();

        private readonly QName fAttributeQName = new QName();

        private readonly XMLAttributesImpl fAttributes = new XMLAttributesImpl();

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly AttributesProxy fAttrAdapter;

        private readonly XMLString fTempString = new XMLString();

        /// <summary>Flag indicating whether the schema version is 1.1.</summary>
        private readonly bool fIsXSD11;

        //
        // User Objects
        //
        private ContentHandler fContentHandler = null;

        private LexicalHandler fLexicalHandler = null;

        /*
        * Constructors
        */
        public ValidatorHandlerImpl(XSGrammarPoolContainer grammarContainer) : this(new XMLSchemaValidatorComponentManager(grammarContainer))
        {

            fComponentManager.AddRecognizedFeatures(new string [] {NAMESPACE_PREFIXES});
            fComponentManager.SetFeature(NAMESPACE_PREFIXES, false);
            ErrorHandler = null;
            ResourceResolver = null;
        }

        public ValidatorHandlerImpl(XMLSchemaValidatorComponentManager componentManager)
        {
            fAttrAdapter = new AttributesProxy(fAttributes);
            fTypeInfoProvider = new XMLSchemaTypeInfoProvider(this);
                    fComponentManager = componentManager;
                    fErrorReporter = (XMLErrorReporter) fComponentManager.GetProperty(ERROR_REPORTER);
                    fNamespaceContext = (NamespaceContext) fComponentManager.GetProperty(NAMESPACE_CONTEXT);
                    fSchemaValidator = (XMLSchemaValidatorImpl) fComponentManager.GetProperty(SCHEMA_VALIDATOR);
                    fSymbolTable = (SymbolTable) fComponentManager.GetProperty(SYMBOL_TABLE);
                    fValidationManager = (ValidationManager) fComponentManager.GetProperty(VALIDATION_MANAGER);
                    fIsXSD11 = Constants.W3C_XML_SCHEMA11_NS_URI.Equals(fComponentManager.GetProperty(XML_SCHEMA_VERSION));
        }

        public override ContentHandler ContentHandler
        {
            get
            {
                return fContentHandler;
            }
            set
            {
                fContentHandler = value;
            }
        }

        public override ErrorHandler ErrorHandler
        {
            get
            {
                return fComponentManager.ErrorHandler;
            }
            set
            {
                fComponentManager.ErrorHandler = value;
            }
        }

        public override LSResourceResolver ResourceResolver
        {
            get
            {
                return fComponentManager.ResourceResolver;
            }
            set
            {
                fComponentManager.ResourceResolver = value;
            }
        }

        public override TypeInfoProvider TypeInfoProvider
        {
            get
            {
                return fTypeInfoProvider;
            }
        }

        public override bool GetFeature(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "FeatureNameNull", null));
            }
            if (STRINGS_INTERNED.Equals(name, StringComparison.Ordinal)) {
                return fStringsInternalized;
            }
            try {
                return fComponentManager.GetFeature(name);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetFeature(string name, bool value)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "FeatureNameNull", null));
            }
            if (STRINGS_INTERNED.Equals(name, StringComparison.Ordinal)) {
                fStringsInternalized = value;
                return;
            }
            try {
                fComponentManager.SetFeature(name, value);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        public override object GetProperty(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "ProperyNameNull", null));
            }
            try {
                return fComponentManager.GetProperty(name);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetProperty(string name, object @object)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "ProperyNameNull", null));
            }
            if (XML_SCHEMA_VERSION.Equals(name, StringComparison.Ordinal)) {
                throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "property-read-only", new object [] {name}));
            }
            try {
                fComponentManager.SetProperty(name, @object);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
        }

        /*
        * EntityState methods
        */
        public bool IsEntityDeclared(string name)
        {
            return false;
        }

        public bool IsEntityUnparsed(string name)
        {
            if (fUnparsedEntities != null) {
                return fUnparsedEntities.ContainsKey(name);
            }
            return false;
        }

        /*
        * XMLDocumentHandler methods
        */
        public void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            if (fContentHandler != null) {
                try {
                    fContentHandler.StartDocument();
                }
                catch (SAXException e) {
                    throw new XNIException(e);
                }
            }
        }

        public void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
        }

        public void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
        }

        public void Comment(XMLString text, Augmentations augs)
        {
        }

        public void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
        }

        public void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (fContentHandler != null) {
                try {
                    fTypeInfoProvider.BeginStartElement(augs, attributes);
                    fContentHandler.StartElement((element.uri != null) ? element.uri : XMLSymbols.EMPTY_STRING,
                            element.localpart, element.rawname, fAttrAdapter);
                }
                catch (SAXException e) {
                    throw new XNIException(e);
                }
                finally {
                    fTypeInfoProvider.FinishStartElement();
                }
            }
        }

        public void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            /** Split empty element event. **/
            StartElement(element, attributes, augs);
            EndElement(element, augs);
        }

        public void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
        }

        public void TextDecl(string version, string encoding, Augmentations augs)
        {
        }

        public void EndGeneralEntity(string name, Augmentations augs)
        {
        }

        public void Characters(XMLString text, Augmentations augs)
        {
            if (fContentHandler != null) {
                // if the type is union it is possible that we receive
                // a character call with empty data
                if (text.length == 0) {
                    return;
                }
                try {
                    fContentHandler.Characters(text.ch, text.offset, text.length);
                }
                catch (SAXException e) {
                    throw new XNIException(e);
                }
            }
        }

        public void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            if (fContentHandler != null) {
                try {
                    fContentHandler.IgnorableWhitespace(text.ch, text.offset, text.length);
                }
                catch (SAXException e) {
                    throw new XNIException(e);
                }
            }
        }

        public void EndElement(QName element, Augmentations augs)
        {
            if (fContentHandler != null) {
                try {
                    fTypeInfoProvider.BeginEndElement(augs);
                    fContentHandler.EndElement((element.uri != null) ? element.uri : XMLSymbols.EMPTY_STRING,
                            element.localpart, element.rawname);
                }
                catch (SAXException e) {
                    throw new XNIException(e);
                }
                finally {
                    fTypeInfoProvider.FinishEndElement();
                }
            }
        }

        public void StartCDATA(Augmentations augs)
        {
        }

        public void EndCDATA(Augmentations augs)
        {
        }

        public void EndDocument(Augmentations augs)
        {
            if (fContentHandler != null) {
                try {
                    fContentHandler.EndDocument();
                }
                catch (SAXException e) {
                    throw new XNIException(e);
                }
            }
        }

        public XMLDocumentSource DocumentSource
        {
            get
            {
                return fSchemaValidator;
            }
            set
            {
            }
        }

        /*
        * ContentHandler methods
        */
        public override void SetDocumentLocator(Locator locator)
        {
            fSAXLocatorWrapper.Locator = locator;
            if (fContentHandler != null) {
                fContentHandler.SetDocumentLocator(locator);
            }
        }

        public override void StartDocument()
        {
            fComponentManager.Reset();
            fSchemaValidator.DocumentHandler = this;
            fValidationManager.SetEntityState(this);
            fTypeInfoProvider.FinishStartElement(); // cleans up TypeInfoProvider
            fNeedPushNSContext = true;
            if (fUnparsedEntities != null && !fUnparsedEntities.JavaIsEmpty()) {
                // should only clear this if the last document contained unparsed entities
                fUnparsedEntities.Clear();
            }
            fErrorReporter.SetDocumentLocator(fSAXLocatorWrapper);
            try {
                fSchemaValidator.StartDocument(fSAXLocatorWrapper, fSAXLocatorWrapper.Encoding, fNamespaceContext, null);
            }
            catch (XMLParseException e) {
                throw Util.ToSAXParseException(e);
            }
            catch (XNIException e) {
                throw Util.ToSAXException(e);
            }
        }

        public override void EndDocument()
        {
            fSAXLocatorWrapper.Locator = null;
            try {
                fSchemaValidator.EndDocument(null);
            }
            catch (XMLParseException e) {
                throw Util.ToSAXParseException(e);
            }
            catch (XNIException e) {
                throw Util.ToSAXException(e);
            }
        }

        public override void StartPrefixMapping(string prefix, string uri)
        {
            string prefixSymbol;
            string uriSymbol;
            if (!fStringsInternalized) {
                prefixSymbol = (prefix != null) ? fSymbolTable.AddSymbol(prefix) : XMLSymbols.EMPTY_STRING;
                uriSymbol = (uri != null && uri.Length > 0) ? fSymbolTable.AddSymbol(uri) : null;
            }
            else {
                prefixSymbol = (prefix != null) ? prefix : XMLSymbols.EMPTY_STRING;
                uriSymbol = (uri != null && uri.Length > 0) ? uri : null;
            }
            if (fNeedPushNSContext) {
                fNeedPushNSContext = false;
                fNamespaceContext.PushContext();
            }
            fNamespaceContext.DeclarePrefix(prefixSymbol, uriSymbol);
            if (fContentHandler != null) {
                fContentHandler.StartPrefixMapping(prefix, uri);
            }
        }

        public override void EndPrefixMapping(string prefix)
        {
            if (fContentHandler != null) {
                fContentHandler.EndPrefixMapping(prefix);
            }
        }

        public override void StartElement(string uri, string localName, string qName, Attributes atts)
        {
            if (fNeedPushNSContext) {
                fNamespaceContext.PushContext();
            }
            fNeedPushNSContext = true;

            // Fill element QName
            FillQName(fElementQName, uri, localName, qName);

            // Fill XMLAttributes
            if (atts is Attributes2) {
                FillXMLAttributes2((Attributes2) atts);
            }
            else {
                FillXMLAttributes(atts);
            }

            try {
                fSchemaValidator.StartElement(fElementQName, fAttributes, null);
            }
            catch (XMLParseException e) {
                throw Util.ToSAXParseException(e);
            }
            catch (XNIException e) {
                throw Util.ToSAXException(e);
            }
        }

        public override void EndElement(string uri, string localName, string qName)
        {
            FillQName(fElementQName, uri, localName, qName);
            try {
                fSchemaValidator.EndElement(fElementQName, null);
            }
            catch (XMLParseException e) {
                throw Util.ToSAXParseException(e);
            }
            catch (XNIException e) {
                throw Util.ToSAXException(e);
            }
            finally {
                fNamespaceContext.PopContext();
            }
        }

        public override void Characters(char[] ch, int start, int length)
        {
            try {
                fTempString.SetValues(ch, start, length);
                fSchemaValidator.Characters(fTempString, null);
            }
            catch (XMLParseException e) {
                throw Util.ToSAXParseException(e);
            }
            catch (XNIException e) {
                throw Util.ToSAXException(e);
            }
        }

        public override void IgnorableWhitespace(char[] ch, int start, int length)
        {
            try {
                fTempString.SetValues(ch, start, length);
                fSchemaValidator.IgnorableWhitespace(fTempString, null);
            }
            catch (XMLParseException e) {
                throw Util.ToSAXParseException(e);
            }
            catch (XNIException e) {
                throw Util.ToSAXException(e);
            }
        }

        public override void ProcessingInstruction(string target, string data)
        {
            // The XSD 1.0 validator does nothing with processing instructions so bypass it unless it's 1.1.
            if (fIsXSD11) {
                if (data != null) {
                    fTempString.SetValues(data.ToCharArray(), 0, data.Length);
                }
                else {
                    fTempString.SetValues(new char[0], 0, 0);
                }
                fSchemaValidator.ProcessingInstruction(target, fTempString, null);
            }
            // Send the processing instruction event directly to the application's ContentHandler.
            if (fContentHandler != null) {
                fContentHandler.ProcessingInstruction(target, data);
            }
        }

        public override void SkippedEntity(string name)
        {
            // there seems to be no corresponding method on XMLDocumentFilter.
            // just pass it down to the output, if any.
            if (fContentHandler != null) {
                fContentHandler.SkippedEntity(name);
            }
        }

        /*
        * DTDHandler methods
        */
        public void NotationDecl(string name, string publicId, string systemId)
        {
        }

        public void UnparsedEntityDecl(string name, string publicId, string systemId, string notationName)
        {
            if (fUnparsedEntities == null) {
                fUnparsedEntities = new Hashtable();
            }
            fUnparsedEntities[name] = name;
        }

        /*
        * LexicalHandler methods
        */
        public void Comment(char[] ch, int start, int length)
        {
            // The XSD 1.0 validator does nothing with comments so bypass it unless it's 1.1.
            if (fIsXSD11) {
                fTempString.SetValues(ch, start, length);
                fSchemaValidator.Comment(fTempString, null);
            }
            // Send the comment event directly to the application's LexicalHandler.
            if (fLexicalHandler != null) {
                fLexicalHandler.Comment(ch, start, length);
            }
        }

        public void EndCDATA()
        {
            if (fLexicalHandler != null) {
                fLexicalHandler.EndCDATA();
            }
        }

        public void EndDTD()
        {
            if (fLexicalHandler != null) {
                fLexicalHandler.EndDTD();
            }
        }

        public void EndEntity(string name)
        {
            if (fLexicalHandler != null) {
                fLexicalHandler.EndEntity(name);
            }
        }

        public void StartCDATA()
        {
            if (fLexicalHandler != null) {
                fLexicalHandler.StartCDATA();
            }
        }

        public void StartDTD(string name, string publicId, string systemId)
        {
            if (fLexicalHandler != null) {
                fLexicalHandler.StartDTD(name, publicId, systemId);
            }
        }

        public void StartEntity(string name)
        {
            if (fLexicalHandler != null) {
                fLexicalHandler.StartEntity(name);
            }
        }

        /*
        * ValidatorHelper methods
        */
        public void Validate(Source source, Result result)
        {
            if (result is SAXResult || result == null) {
                SAXSource saxSource = (SAXSource) source;
                SAXResult saxResult = (SAXResult) result;

                LexicalHandler lh = null;
                if (result != null) {
                    ContentHandler ch = saxResult.Handler;
                    lh = saxResult.LexicalHandler;
                    /** If the lexical handler is not set try casting the ContentHandler. **/
                    if (lh == null && ch is LexicalHandler) {
                        lh = (LexicalHandler) ch;
                    }
                    ContentHandler = ch;
                    fLexicalHandler = lh;
                }

                XMLReader suppliedReader = saxSource.XMLReader;
                XMLReader reader = suppliedReader;
                string doctypeFeature = XMLSchemaValidatorComponentManager.DISALLOW_DOCTYPE_DECL_FEATURE;
                bool restoreDoctypeFeature = false;
                bool readerConnected = false;
                Exception failure = null;
                try {
                    if (reader == null) {
                        // create one now
                        SAXParserFactory spf = SAXParserFactory.NewInstance();
                        spf.IsNamespaceAware = true;
                        try {
                            reader = spf.NewSAXParser().XMLReader;
                            // If this is a Xerces SAX parser, set the security manager if there is one
                            if (reader is LiquidTechnologies.Xerces.Parsers.SAXParser) {
                                object securityManager = fComponentManager.GetProperty(SECURITY_MANAGER);
                                if (securityManager != null) {
                                    try {
                                        reader.SetProperty(SECURITY_MANAGER, securityManager);
                                    }
                                    // Ignore the exception if the security manager cannot be set.
                                    catch (SAXException) {}
                                }
                            }
                        }
                        catch (Exception e) {
                            // this is impossible, but better safe than sorry
                            throw new FactoryConfigurationError(e);
                        }
                    }
                    if (fComponentManager.GetFeature(doctypeFeature)
                            && (suppliedReader == null || !suppliedReader.GetFeature(doctypeFeature))) {
                        reader.SetFeature(doctypeFeature, true);
                        restoreDoctypeFeature = suppliedReader != null;
                    }

                    // If XML names and Namespace URIs are already internalized we
                    // can avoid running them through the SymbolTable.
                    try {
                        fStringsInternalized = reader.GetFeature(STRING_INTERNING);
                    }
                    catch (SAXException) {
                        // The feature isn't recognized or getting it is not supported.
                        // In either case, assume that strings are not internalized.
                        fStringsInternalized = false;
                    }

                    ErrorHandler errorHandler = fComponentManager.ErrorHandler;
                    readerConnected = true;
                    reader.ErrorHandler = errorHandler != null ? errorHandler : DraconianErrorHandler.GetInstance();
                    reader.EntityResolver = fResolutionForwarder;
                    fResolutionForwarder.EntityResolver = fComponentManager.ResourceResolver;
                    reader.ContentHandler = this;
                    reader.DTDHandler = this;
                    try {
                        reader.SetProperty(LEXICAL_HANDLER, fIsXSD11 ? this : lh);
                    }
                    // Ignore the exception if the lexical handler cannot be set.
                    catch (SAXException) {}

                    InputSource @is = saxSource.InputSource;
                    reader.Parse(@is);
                }
                catch (Exception e) {
                    failure = e;
                    throw;
                }
                finally {
                    // Release the reference to user's ContentHandler and LexicalHandler ASAP
                    ContentHandler = null;
                    fLexicalHandler = null;
                    // Disconnect the validator and other objects from the XMLReader
                    if (readerConnected) {
                        try {
                            reader.ContentHandler = null;
                            reader.DTDHandler = null;
                            reader.ErrorHandler = null;
                            reader.EntityResolver = null;
                            fResolutionForwarder.EntityResolver = null;
                            reader.SetProperty(LEXICAL_HANDLER, null);
                        }
                        // Ignore the exception if the lexical handler cannot be unset.
                        catch (Exception) {}
                    }
                    if (restoreDoctypeFeature) {
                        try {
                            suppliedReader.SetFeature(doctypeFeature, false);
                        }
                        catch (SAXException e) {
                            if (failure == null) {
                                throw;
                            }
                            failure.AddSuppressed(e);
                        }
                    }
                }
                return;
            }
            throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                    "SourceResultMismatch",
                    new object [] {source.GetType().Name, result.GetType().Name}));
        }

        /*
        * PSVIProvider methods
        */
        public ElementPSVI ElementPSVI
        {
            get
            {
                return fTypeInfoProvider.ElementPSVI;
            }
        }

        public AttributePSVI GetAttributePSVI(int index)
        {
            return fTypeInfoProvider.GetAttributePSVI(index);
        }

        public AttributePSVI GetAttributePSVIByName(string uri, string localname)
        {
            return fTypeInfoProvider.GetAttributePSVIByName(uri, localname);
        }

        //
        //
        // helper methods
        //
        //
        /// <summary>Fills in a QName object.</summary>
        private void FillQName(QName toFill, string uri, string localpart, string raw)
        {
            if (!fStringsInternalized) {
                uri = (uri != null && uri.Length > 0) ? fSymbolTable.AddSymbol(uri) : null;
                localpart = (localpart != null) ? fSymbolTable.AddSymbol(localpart) : XMLSymbols.EMPTY_STRING;
                raw = (raw != null) ? fSymbolTable.AddSymbol(raw) : XMLSymbols.EMPTY_STRING;
            }
            else {
                if (uri != null && uri.Length == 0) {
                    uri = null;
                }
                if (localpart == null) {
                    localpart = XMLSymbols.EMPTY_STRING;
                }
                if (raw == null) {
                    raw = XMLSymbols.EMPTY_STRING;
                }
            }
            string prefix = XMLSymbols.EMPTY_STRING;
            int prefixIdx = raw.IndexOf(':');
            if (prefixIdx != -1) {
                prefix = fSymbolTable.AddSymbol(raw.Substring(0, prefixIdx));
            }
            toFill.SetValues(prefix, localpart, raw, uri);
        }

        /// <summary>Fills in the XMLAttributes object.</summary>
        private void FillXMLAttributes(Attributes att)
        {
            fAttributes.RemoveAllAttributes();
            int len = att.Length;
            for (int i = 0; i < len; ++i) {
                FillXMLAttribute(att, i);
                fAttributes.SetSpecified(i, true);
            }
        }

        /// <summary>Fills in the XMLAttributes object.</summary>
        private void FillXMLAttributes2(Attributes2 att)
        {
            fAttributes.RemoveAllAttributes();
            int len = att.Length;
            for (int i = 0; i < len; ++i) {
                FillXMLAttribute(att, i);
                fAttributes.SetSpecified(i, att.IsSpecified(i));
                if (att.IsDeclared(i)) {
                    fAttributes.GetAugmentations(i).PutItem(Constants.ATTRIBUTE_DECLARED, true);
                }
            }
        }

        /// <summary>Adds an attribute to the XMLAttributes object.</summary>
        private void FillXMLAttribute(Attributes att, int index)
        {
            FillQName(fAttributeQName, att.GetURI(index), att.GetLocalName(index), att.GetQName(index));
            string type = att.GetType(index);
            fAttributes.AddAttributeNS(fAttributeQName, (type != null) ? type : XMLSymbols.fCDATASymbol, att.GetValue(index));
        }

        /// <summary>
        /// <see cref="TypeInfoProvider"/> implementation.
        ///
        /// REVISIT: I'm not sure if this code should belong here.
        /// </summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly XMLSchemaTypeInfoProvider fTypeInfoProvider;

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private class XMLSchemaTypeInfoProvider : TypeInfoProvider
        {
            private readonly ValidatorHandlerImpl outer;

            /// <summary>Element augmentations: contains ElementPSVI. *</summary>
            private Augmentations fElementAugs;

            /// <summary>Attributes: augmentations for each attribute contain AttributePSVI. *</summary>
            private XMLAttributes fAttributes;

            /// <summary>In start element. *</summary>
            private bool fInStartElement = false;

            private bool fInEndElement = false;

            internal XMLSchemaTypeInfoProvider(ValidatorHandlerImpl outer)
            {
                this.outer = outer;
            }

            /// <summary>Initializes the TypeInfoProvider with type information for the current element. *</summary>
            internal virtual void BeginStartElement(Augmentations elementAugs, XMLAttributes attributes)
            {
                fInStartElement = true;
                fElementAugs = elementAugs;
                fAttributes = attributes;
            }

            /// <summary>Cleanup at the end of start element. *</summary>
            internal virtual void FinishStartElement()
            {
                fInStartElement = false;
                fElementAugs = null;
                fAttributes = null;
            }

            /// <summary>Initializes the TypeInfoProvider with type information for the current element. *</summary>
            internal virtual void BeginEndElement(Augmentations elementAugs)
            {
                fInEndElement = true;
                fElementAugs = elementAugs;
            }

            /// <summary>Cleanup at the end of end element. *</summary>
            internal virtual void FinishEndElement()
            {
                fInEndElement = false;
                fElementAugs = null;
            }

            /// <summary>
            /// Throws a <see cref="InvalidOperationException"/> if we are not in
            /// the startElement callback. the JAXP API requires this
            /// for most of the public methods which access attribute
            /// type information.
            /// </summary>
            private void CheckStateAttribute()
            {
                if (!fInStartElement) {
                    throw new InvalidOperationException(JAXPValidationMessageFormatter.FormatMessage(outer.fComponentManager.Locale,
                            "TypeInfoProviderIllegalStateAttribute", null));
                }
            }

            /// <summary>
            /// Throws a <see cref="InvalidOperationException"/> if we are not in
            /// the startElement or endElement callbacks. the JAXP API requires
            /// this for the public methods which access element type information.
            /// </summary>
            private void CheckStateElement()
            {
                if (!fInStartElement && !fInEndElement) {
                    throw new InvalidOperationException(JAXPValidationMessageFormatter.FormatMessage(outer.fComponentManager.Locale,
                            "TypeInfoProviderIllegalStateElement", null));
                }
            }

            public override TypeInfo GetAttributeTypeInfo(int index)
            {
                CheckStateAttribute();
                return GetAttributeType(index);
            }

            private TypeInfo GetAttributeType(int index)
            {
                CheckStateAttribute();
                if (index < 0 || fAttributes.Length <= index) {
                    throw new ArgumentOutOfRangeException(JavaInteger.ToString(index));
                }
                Augmentations augs = fAttributes.GetAugmentations(index);
                if (augs == null) {
                    return null;
                }
                AttributePSVI psvi = (AttributePSVI)augs.GetItem(Constants.ATTRIBUTE_PSVI);
                return GetTypeInfoFromPSVI(psvi);
            }

            public virtual TypeInfo GetAttributeTypeInfo(string attributeUri, string attributeLocalName)
            {
                CheckStateAttribute();
                return GetAttributeTypeInfo(fAttributes.GetIndex(attributeUri,attributeLocalName));
            }

            public virtual TypeInfo GetAttributeTypeInfo(string attributeQName)
            {
                CheckStateAttribute();
                return GetAttributeTypeInfo(fAttributes.GetIndex(attributeQName));
            }

            public override TypeInfo ElementTypeInfo
            {
                get
                {
                    CheckStateElement();
                    if (fElementAugs == null) {
                        return null;
                    }
                    ElementPSVI psvi = (ElementPSVI)fElementAugs.GetItem(Constants.ELEMENT_PSVI);
                    return GetTypeInfoFromPSVI(psvi);
                }
            }

            private TypeInfo GetTypeInfoFromPSVI(ItemPSVI psvi)
            {
                if (psvi == null) {
                    return null;
                }
                // TODO: make sure if this is correct.
                // TODO: since the number of types in a schema is quite limited,
                // TypeInfoImpl should be pooled. Even better, it should be a part
                // of the element decl.
                if (psvi.Validity == ItemPSVIConstants.VALIDITY_VALID) {
                    XSTypeDefinition t1 = psvi.MemberTypeDefinition;
                    if (t1 != null) {
                        return (t1 is TypeInfo) ? (TypeInfo) t1 : null;
                    }
                }
                XSTypeDefinition t = psvi.TypeDefinition;
                // TODO: can t be null?
                if (t != null) {
                    return (t is TypeInfo) ? (TypeInfo) t : null;
                }
                return null;
            }

            public override bool IsIdAttribute(int index)
            {
                CheckStateAttribute();
                XSSimpleType type = (XSSimpleType)GetAttributeType(index);
                if (type == null) {
                    return false;
                }
                return type.IsIDType;
            }

            public override bool IsSpecified(int index)
            {
                CheckStateAttribute();
                return fAttributes.IsSpecified(index);
            }

            /*
            * Other methods
            */
            
            // PSVIProvider support
            internal virtual ElementPSVI ElementPSVI
            {
                get
                {
                    return (fElementAugs != null) ? (ElementPSVI) fElementAugs.GetItem(Constants.ELEMENT_PSVI) : null;
                }
            }

            internal virtual AttributePSVI GetAttributePSVI(int index)
            {
                if (fAttributes != null) {
                    Augmentations augs = fAttributes.GetAugmentations(index);
                    if (augs != null) {
                        return (AttributePSVI) augs.GetItem(Constants.ATTRIBUTE_PSVI);
                    }
                }
                return null;
            }

            internal virtual AttributePSVI GetAttributePSVIByName(string uri, string localname)
            {
                if (fAttributes != null) {
                    Augmentations augs = fAttributes.GetAugmentations(uri, localname);
                    if (augs != null) {
                        return (AttributePSVI) augs.GetItem(Constants.ATTRIBUTE_PSVI);
                    }
                }
                return null;
            }
        }

        /// <summary>SAX adapter for an LSResourceResolver.</summary>
        private readonly ResolutionForwarder fResolutionForwarder = new ResolutionForwarder(null);

        internal sealed class ResolutionForwarder : EntityResolver2
        {
            //
            // Data
            //
            /// <summary>XML 1.0 type constant according to DOM L3 LS REC spec "http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407/"</summary>
            private static readonly string XML_TYPE = "http://www.w3.org/TR/REC-xml";

            /// <summary>The DOM entity resolver.</summary>
            internal LSResourceResolver fEntityResolver;

            //
            // Constructors
            //
            /// <summary>Default constructor.</summary>
            public ResolutionForwarder()
            {
            }

            /// <summary>Wraps the specified DOM entity resolver.</summary>
            public ResolutionForwarder(LSResourceResolver entityResolver)
            {
                EntityResolver = entityResolver;
            }

            // setEntityResolver(LSResourceResolver)
            /// <summary>Returns the DOM entity resolver.</summary>
            public LSResourceResolver EntityResolver
            {
                get
                {
                    return fEntityResolver;
                }
                // <summary>Sets the DOM entity resolver.</summary>
                set
                {
                    fEntityResolver = value;
                }
            }

            // getEntityResolver():LSResourceResolver
            /// <summary>Always returns <c>null</c>. An LSResourceResolver has no corresponding method.</summary>
            public InputSource GetExternalSubset(string name, string baseURI)
            {
                return null;
            }

            /// <summary>
            /// Resolves the given resource and adapts the <c>LSInput</c>
            /// returned into an <c>InputSource</c>.
            /// </summary>
            public InputSource ResolveEntity(string name, string publicId, string baseURI, string systemId)
            {
                if (fEntityResolver != null) {
                    LSInput lsInput = fEntityResolver.ResolveResource(XML_TYPE, null, publicId, systemId, baseURI);
                    if (lsInput != null) {
                        string pubId = lsInput.PublicId;
                        string sysId = lsInput.SystemId;
                        string baseSystemId = lsInput.BaseURI;
                        TextReader charStream = lsInput.CharacterStream;
                        Stream byteStream = lsInput.ByteStream;
                        string data = lsInput.StringData;
                        string encoding = lsInput.Encoding;

                        /**
                         * An LSParser looks at inputs specified in LSInput in
                         * the following order: characterStream, byteStream,
                         * stringData, systemId, publicId. For consistency
                         * with the DOM Level 3 Load and Save Recommendation
                         * use the same lookup order here.
                         */
                        InputSource inputSource = new InputSource();
                        inputSource.PublicId = pubId;
                        inputSource.SystemId = (baseSystemId != null) ? ResolveSystemId(sysId, baseSystemId) : sysId;

                        if (charStream != null) {
                            inputSource.CharacterStream = charStream;
                        }
                        else if (byteStream != null) {
                            inputSource.ByteStream = byteStream;
                        }
                        else if (data != null && data.Length != 0) {
                            inputSource.CharacterStream = new StringReader(data);
                        }
                        inputSource.Encoding = encoding;
                        return inputSource;
                    }
                }
                return null;
            }

            /// <summary>Delegates to EntityResolver2.resolveEntity(String, String, String, String).</summary>
            public InputSource ResolveEntity(string publicId, string systemId)
            {
                return ResolveEntity(null, publicId, null, systemId);
            }

            /// <summary>Resolves a system identifier against a base URI.</summary>
            private string ResolveSystemId(string systemId, string baseURI)
            {
                try {
                    return XMLEntityManager.ExpandSystemId(systemId, baseURI, false);
                }
                // In the event that resolution failed against the
                // base URI, just return the system id as is. There's not
                // much else we can do.
                catch (URI.MalformedURIException) {
                    return systemId;
                }
            }
        }
    }
}
