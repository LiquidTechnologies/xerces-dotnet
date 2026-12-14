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
// (org/apache/xerces/impl/dtd/XMLDTDLoader.java, commit 12a1d295).

using System;
using System.Globalization;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// The DTD loader. The loader knows how to build grammars from XMLInputSources.
    /// It extends the DTD processor in order to do this; it's
    /// a separate class because DTD processors don't need to know how
    /// to talk to the outside world in their role as instance-document
    /// helpers.
    ///
    /// This component requires the following features and properties.  It
    /// know ho to set them if no one else does:from the
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/grammar-pool</li>
    ///  <li>http://apache.org/xml/properties/internal/datatype-validator-factory</li>
    /// </ul>
    /// </summary>
    public class XMLDTDLoader : XMLDTDProcessor, XMLGrammarLoader
    {
        //
        // Constants
        //
        
        // feature identifiers
        /// <summary>Feature identifier: standard uri conformant feature.</summary>
        protected internal static readonly string STANDARD_URI_CONFORMANT_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.STANDARD_URI_CONFORMANT_FEATURE;

        /// <summary>Feature identifier: balance syntax trees.</summary>
        protected internal static readonly string BALANCE_SYNTAX_TREES = Constants.XERCES_FEATURE_PREFIX + Constants.BALANCE_SYNTAX_TREES;

        // recognized features:
        private static readonly string[] LOADER_RECOGNIZED_FEATURES = {
        VALIDATION,
        WARN_ON_DUPLICATE_ATTDEF,
        WARN_ON_UNDECLARED_ELEMDEF,
        NOTIFY_CHAR_REFS,
        STANDARD_URI_CONFORMANT_FEATURE,
        BALANCE_SYNTAX_TREES
    };

        // property identifiers
        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: locale.</summary>
        protected internal static readonly string LOCALE = Constants.XERCES_PROPERTY_PREFIX + Constants.LOCALE_PROPERTY;

        /// <summary>Recognized properties.</summary>
        private static readonly string[] LOADER_RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,       
        ERROR_REPORTER,
        ERROR_HANDLER,
        ENTITY_RESOLVER,
        GRAMMAR_POOL,       
        DTD_VALIDATOR,
        LOCALE
    };

        // enforcing strict uri?
        private bool fStrictURI = false;

        /// <summary>Controls whether the DTD grammar produces balanced syntax trees.</summary>
        private bool fBalanceSyntaxTrees = false;

        /// <summary>Entity resolver .</summary>
        protected internal XMLEntityResolver fEntityResolver;

        // the scanner we use to actually read the DTD
        protected internal XMLDTDScannerImpl fDTDScanner;

        // the entity manager the scanner needs.
        protected internal XMLEntityManager fEntityManager;

        // what's our Locale?
        protected internal new CultureInfo fLocale;

        //
        // Constructors
        //
        /// <summary>Deny default construction; we need a SymtolTable!</summary>
        public XMLDTDLoader() : this(new SymbolTable())
        {
        }

        // <init>()
        public XMLDTDLoader(SymbolTable symbolTable) : this(symbolTable, null)
        {
        }

        // init(SymbolTable)
        public XMLDTDLoader(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null, new XMLEntityManager())
        {
        }

        // init(SymbolTable, XMLGrammarPool)
        internal XMLDTDLoader(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLErrorReporter errorReporter, XMLEntityResolver entityResolver)
        {
            fSymbolTable = symbolTable;
            fGrammarPool = grammarPool;
            if(errorReporter == null) {
                errorReporter = new XMLErrorReporter();
                errorReporter.SetProperty(ERROR_HANDLER, new DefaultErrorHandler());
            }
            fErrorReporter = errorReporter;
            // Add XML message formatter if there isn't one.
            if (fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                XMLMessageFormatter xmft = new XMLMessageFormatter();
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, xmft);
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XMLNS_DOMAIN, xmft);
            }
            fEntityResolver = entityResolver;
            if(fEntityResolver is XMLEntityManager) {
                fEntityManager = (XMLEntityManager)fEntityResolver;
            } else {
                fEntityManager = new XMLEntityManager();
            }
            fEntityManager.SetProperty(Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY, errorReporter);
            fDTDScanner = CreateDTDScanner(fSymbolTable, fErrorReporter, fEntityManager);
            fDTDScanner.DTDHandler = this;
            fDTDScanner.DTDContentModelHandler = this;
            Reset();
        }

        // init(SymbolTable, XMLGrammarPool, XMLErrorReporter, XMLEntityResolver)
        
        // XMLGrammarLoader methods
        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public override string[] RecognizedFeatures
        {
            get
            {
                return (string[])(LOADER_RECOGNIZED_FEATURES.Clone());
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
        public override void SetFeature(string featureId, bool state)
        {
            if (featureId.Equals(VALIDATION, StringComparison.Ordinal)) {
                fValidation = state;
            }
            else if (featureId.Equals(WARN_ON_DUPLICATE_ATTDEF, StringComparison.Ordinal)) {
                fWarnDuplicateAttdef = state;
            }
            else if (featureId.Equals(WARN_ON_UNDECLARED_ELEMDEF, StringComparison.Ordinal)) {
                fWarnOnUndeclaredElemdef = state;
            }
            else if (featureId.Equals(NOTIFY_CHAR_REFS, StringComparison.Ordinal)) {
                fDTDScanner.SetFeature(featureId, state);
            }
            else if (featureId.Equals(STANDARD_URI_CONFORMANT_FEATURE, StringComparison.Ordinal)) {
                fStrictURI = state;
            }
            else if (featureId.Equals(BALANCE_SYNTAX_TREES, StringComparison.Ordinal)) {
                fBalanceSyntaxTrees = state;
            }
            else {
                throw new XMLConfigurationException(XMLConfigurationException.NOT_RECOGNIZED, featureId);
            }
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this component. This method may return null if no properties
        /// are recognized by this component.
        /// </summary>
        public override string[] RecognizedProperties
        {
            get
            {
                return (string[])(LOADER_RECOGNIZED_PROPERTIES.Clone());
            }
        }

        // getRecognizedProperties():String[]
        /// <summary>Returns the state of a property.</summary>
        /// <param name="propertyId">the property identifier</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized</exception>
        public virtual object GetProperty(string propertyId)
        {
            if (propertyId.Equals(SYMBOL_TABLE, StringComparison.Ordinal)) {
                return fSymbolTable;
            }
            else if (propertyId.Equals(ERROR_REPORTER, StringComparison.Ordinal)) {
                return fErrorReporter;
            }
            else if (propertyId.Equals(ERROR_HANDLER, StringComparison.Ordinal)) {
                return fErrorReporter.ErrorHandler;
            }
            else if (propertyId.Equals(ENTITY_RESOLVER, StringComparison.Ordinal)) {
                return fEntityResolver;
            }
            else if (propertyId.Equals(LOCALE, StringComparison.Ordinal)) {
                return Locale;
            }
            else if (propertyId.Equals(GRAMMAR_POOL, StringComparison.Ordinal)) {
                return fGrammarPool;
            }
            else if (propertyId.Equals(DTD_VALIDATOR, StringComparison.Ordinal)) {
                return fValidator;
            }
            throw new XMLConfigurationException(XMLConfigurationException.NOT_RECOGNIZED, propertyId);
        }

        // getProperty(String):  Object
        /// <summary>
        /// Sets the value of a property. This method is called by the component
        /// manager any time after reset when a property changes value.
        ///
        /// <strong>Note:</strong> Components should silently ignore properties
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The value of the property.</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized or cannot be set</exception>
        public override void SetProperty(string propertyId, object value)
        {
            if (propertyId.Equals(SYMBOL_TABLE, StringComparison.Ordinal)) {
                fSymbolTable = (SymbolTable)value;
                fDTDScanner.SetProperty(propertyId, value);
                fEntityManager.SetProperty(propertyId, value);
            }
            else if(propertyId.Equals(ERROR_REPORTER, StringComparison.Ordinal)) {
                fErrorReporter = (XMLErrorReporter)value;
                // Add XML message formatter if there isn't one.
                if (fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                    XMLMessageFormatter xmft = new XMLMessageFormatter();
                    fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, xmft);
                    fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XMLNS_DOMAIN, xmft);
                }
                fDTDScanner.SetProperty(propertyId, value);
                fEntityManager.SetProperty(propertyId, value);
            }
            else if (propertyId.Equals(ERROR_HANDLER, StringComparison.Ordinal)) {
                fErrorReporter.SetProperty(propertyId, value);
            }
            else if (propertyId.Equals(ENTITY_RESOLVER, StringComparison.Ordinal)) {
                fEntityResolver = (XMLEntityResolver)value;
                fEntityManager.SetProperty(propertyId, value);
            }
            else if (propertyId.Equals(LOCALE, StringComparison.Ordinal)) {
                Locale = (CultureInfo) value;
            }
            else if(propertyId.Equals(GRAMMAR_POOL, StringComparison.Ordinal)) {
                fGrammarPool = (XMLGrammarPool)value;
            }
            else {
                throw new XMLConfigurationException(XMLConfigurationException.NOT_RECOGNIZED, propertyId);
            }
        }

        // setProperty(String,Object)
        /// <summary>Returns the state of a feature.</summary>
        /// <param name="featureId">the feature identifier</param>
        /// <exception cref="XMLConfigurationException">when a featureId is not recognized</exception>
        public virtual bool GetFeature(string featureId)
        {
            if (featureId.Equals(VALIDATION, StringComparison.Ordinal)) {
                return fValidation;
            }
            else if (featureId.Equals(WARN_ON_DUPLICATE_ATTDEF, StringComparison.Ordinal)) {
                return fWarnDuplicateAttdef;
            }
            else if (featureId.Equals(WARN_ON_UNDECLARED_ELEMDEF, StringComparison.Ordinal)) {
                return fWarnOnUndeclaredElemdef;
            }
            else if (featureId.Equals(NOTIFY_CHAR_REFS, StringComparison.Ordinal)) {
                return fDTDScanner.GetFeature(featureId);
            }
            else if (featureId.Equals(STANDARD_URI_CONFORMANT_FEATURE, StringComparison.Ordinal)) {
                return fStrictURI;
            }
            else if (featureId.Equals(BALANCE_SYNTAX_TREES, StringComparison.Ordinal)) {
                return fBalanceSyntaxTrees;
            }
            throw new XMLConfigurationException(XMLConfigurationException.NOT_RECOGNIZED, featureId);
        }

        // setLocale(Locale)
        /// <summary>Return the Locale the XMLGrammarLoader is using.</summary>
        public virtual CultureInfo Locale
        {
            get
            {
                return fLocale;
            }
            // <summary>Set the locale to use for messages.</summary>
            // <param name="locale">The locale object to use for localization of messages.</param>
            // <exception cref="XNIException">
            // Thrown if the parser does not support the
            //                         specified locale.
            // </exception>
            set
            {
                fLocale = value;
                fErrorReporter.Locale = value;
            }
        }

        // setErrorHandler(XMLErrorHandler)
        /// <summary>Returns the registered error handler.</summary>
        public virtual XMLErrorHandler ErrorHandler
        {
            get
            {
                return fErrorReporter.ErrorHandler;
            }
            // <summary>Sets the error handler.</summary>
            // <param name="errorHandler">The error handler.</param>
            set
            {
                fErrorReporter.SetProperty(ERROR_HANDLER, value);
            }
        }

        // setEntityResolver(XMLEntityResolver)
        /// <summary>Returns the registered entity resolver.</summary>
        public virtual XMLEntityResolver EntityResolver
        {
            get
            {
                return fEntityResolver;
            }
            // <summary>Sets the entity resolver.</summary>
            // <param name="entityResolver">The new entity resolver.</param>
            set
            {
                fEntityResolver = value;
                fEntityManager.SetProperty(ENTITY_RESOLVER, value);
            }
        }

        // getEntityResolver():  XMLEntityResolver
        /// <summary>
        /// Returns a Grammar object by parsing the contents of the
        /// entity pointed to by source.
        /// </summary>
        /// <param name="source">
        /// the location of the entity which forms
        ///                          the starting point of the grammar to be constructed.
        /// </param>
        /// <exception cref="IOException">
        /// When a problem is encountered reading the entity
        ///          XNIException    When a condition arises (such as a FatalError) that requires parsing
        ///                              of the entity be terminated.
        /// </exception>
        public virtual Grammar LoadGrammar(XMLInputSource source)
        {
            Reset();
            // First chance checking strict URI
            string eid = XMLEntityManager.ExpandSystemId(source.SystemId, source.BaseSystemId, fStrictURI);
            XMLDTDDescription desc = new XMLDTDDescription(source.PublicId, source.SystemId, source.BaseSystemId, eid, null);
            if (!fBalanceSyntaxTrees) {
                fDTDGrammar = new DTDGrammar(fSymbolTable, desc);
            }
            else {
                fDTDGrammar = new BalancedDTDGrammar(fSymbolTable, desc);
            }
            fGrammarBucket = new DTDGrammarBucket();
            fGrammarBucket.Standalone = false;
            fGrammarBucket.ActiveGrammar = fDTDGrammar;
            // no reason to use grammar bucket's "put" method--we
            // know which grammar it is, and we don't know the root name anyway...

            // actually start the parsing!
            try {
                fDTDScanner.SetInputSource(source);
                fDTDScanner.ScanDTDExternalSubset(true);
            } catch (EndOfStreamException) {
                // expected behaviour...
            }
            finally {
                // Close all streams opened by the parser.
                fEntityManager.CloseReaders();
            }
            if(fDTDGrammar != null && fGrammarPool != null) {
                fGrammarPool.CacheGrammars(XMLGrammarDescriptionConstants.XML_DTD, new Grammar[] {fDTDGrammar});
            }
            return fDTDGrammar;
        }

        // loadGrammar(XMLInputSource):  Grammar
        /// <summary>
        /// Parse a DTD internal and/or external subset and insert the content
        /// into the existing DTD grammar owned by the given DTDValidator.
        /// </summary>
        public virtual void LoadGrammarWithContext(XMLDTDValidator validator, string rootName, string publicId, string systemId, string baseSystemId, string internalSubset)
        {
            DTDGrammarBucket grammarBucket = validator.GrammarBucket;
            DTDGrammar activeGrammar = grammarBucket.ActiveGrammar;
            if (activeGrammar != null && !activeGrammar.IsImmutable) {
                fGrammarBucket = grammarBucket;
                fEntityManager.SetScannerVersion(ScannerVersion);
                Reset();
                try {
                    // process internal subset
                    if (internalSubset != null) {
                        // To get the DTD scanner to end at the right place we have to fool
                        // it into thinking that it reached the end of the internal subset
                        // in a real document.
                        StringBuilder buffer = new StringBuilder(internalSubset.Length + 2);
                        buffer.Append(internalSubset).Append("]>");
                        XMLInputSource @is = new XMLInputSource(null, baseSystemId,
                                null, new StringReader(buffer.ToString()), null);
                        fEntityManager.StartDocumentEntity(@is);
                        fDTDScanner.ScanDTDInternalSubset(true, false, systemId != null);
                    }
                    // process external subset
                    if (systemId != null) {
                        XMLDTDDescription desc = new XMLDTDDescription(publicId, systemId, baseSystemId, null, rootName);
                        XMLInputSource source = fEntityManager.ResolveEntity(desc);
                        fDTDScanner.SetInputSource(source);
                        fDTDScanner.ScanDTDExternalSubset(true);
                    }
                }
                catch (EndOfStreamException) {
                    // expected behaviour...
                }
                finally {
                    // Close all streams opened by the parser.
                    fEntityManager.CloseReaders();
                }
            }
        }

        // loadGrammarWithContext(XMLDTDValidator, String, String, String, String, String)
        
        // reset all the components that we rely upon
        protected internal override void Reset()
        {
            base.Reset();
            fDTDScanner.Reset();
            fEntityManager.Reset();
            fErrorReporter.SetDocumentLocator(fEntityManager.EntityScanner);
        }

        protected internal virtual XMLDTDScannerImpl CreateDTDScanner(SymbolTable symbolTable, XMLErrorReporter errorReporter, XMLEntityManager entityManager)
        {
            return new XMLDTDScannerImpl(symbolTable, errorReporter, entityManager);
        }

        // createDTDScanner(SymbolTable, XMLErrorReporter, XMLEntityManager) : XMLDTDScannerImpl
        protected internal virtual short ScannerVersion
        {
            get
            {
                return Constants.XML_VERSION_1_0;
            }
        }

        // getScannerVersion() : short
    }
}
