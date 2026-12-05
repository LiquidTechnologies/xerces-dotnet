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
// (org/apache/xerces/impl/xs/opti/SchemaParsingConfig.java, commit d1046958).

using System;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class SchemaParsingConfig : BasicParserConfiguration, XMLPullParserConfiguration
    {
        //
        // Constants
        //
        protected internal const string XML11_DATATYPE_VALIDATOR_FACTORY = "org.apache.xerces.impl.dv.dtd.XML11DTDDVFactoryImpl";

        // feature identifiers
        /// <summary>Feature identifier: warn on duplicate attribute definition.</summary>
        protected internal static readonly string WARN_ON_DUPLICATE_ATTDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_DUPLICATE_ATTDEF_FEATURE;

        /** Feature identifier: warn on duplicate entity definition. */
        //  protected static final String WARN_ON_DUPLICATE_ENTITYDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_DUPLICATE_ENTITYDEF_FEATURE;
        /// <summary>Feature identifier: warn on undeclared element definition.</summary>
        protected internal static readonly string WARN_ON_UNDECLARED_ELEMDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_UNDECLARED_ELEMDEF_FEATURE;

        /// <summary>Feature identifier: allow Java encodings.</summary>
        protected internal static readonly string ALLOW_JAVA_ENCODINGS = Constants.XERCES_FEATURE_PREFIX + Constants.ALLOW_JAVA_ENCODINGS_FEATURE;

        /// <summary>Feature identifier: continue after fatal error.</summary>
        protected internal static readonly string CONTINUE_AFTER_FATAL_ERROR = Constants.XERCES_FEATURE_PREFIX + Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE;

        /// <summary>Feature identifier: load external DTD.</summary>
        protected internal static readonly string LOAD_EXTERNAL_DTD = Constants.XERCES_FEATURE_PREFIX + Constants.LOAD_EXTERNAL_DTD_FEATURE;

        /// <summary>Feature identifier: notify built-in refereces.</summary>
        protected internal static readonly string NOTIFY_BUILTIN_REFS = Constants.XERCES_FEATURE_PREFIX + Constants.NOTIFY_BUILTIN_REFS_FEATURE;

        /// <summary>Feature identifier: notify character refereces.</summary>
        protected internal static readonly string NOTIFY_CHAR_REFS = Constants.XERCES_FEATURE_PREFIX + Constants.NOTIFY_CHAR_REFS_FEATURE;

        /// <summary>Feature identifier: expose schema normalized value</summary>
        protected internal static readonly string NORMALIZE_DATA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_NORMALIZED_VALUE;

        /// <summary>Feature identifier: send element default value via characters()</summary>
        protected internal static readonly string SCHEMA_ELEMENT_DEFAULT = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_ELEMENT_DEFAULT;

        /// <summary>Feature identifier: generate synthetic annotations.</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        // property identifiers
        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: entity manager.</summary>
        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        /// <summary>Property identifier document scanner:</summary>
        protected internal static readonly string DOCUMENT_SCANNER = Constants.XERCES_PROPERTY_PREFIX + Constants.DOCUMENT_SCANNER_PROPERTY;

        /// <summary>Property identifier: DTD scanner.</summary>
        protected internal static readonly string DTD_SCANNER = Constants.XERCES_PROPERTY_PREFIX + Constants.DTD_SCANNER_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        protected internal static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Property identifier: DTD validator.</summary>
        protected internal static readonly string DTD_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.DTD_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: namespace binder.</summary>
        protected internal static readonly string NAMESPACE_BINDER = Constants.XERCES_PROPERTY_PREFIX + Constants.NAMESPACE_BINDER_PROPERTY;

        /// <summary>Property identifier: datatype validator factory.</summary>
        protected internal static readonly string DATATYPE_VALIDATOR_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_VALIDATOR_FACTORY_PROPERTY;

        protected internal static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: XML Schema validator.</summary>
        protected internal static readonly string SCHEMA_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: locale.</summary>
        protected internal static readonly string LOCALE = Constants.XERCES_PROPERTY_PREFIX + Constants.LOCALE_PROPERTY;

        protected internal static readonly string DATATYPE_XML_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_XML_VERSION_PROPERTY;

        // debugging
        /// <summary>Set to true and recompile to print exception stack trace.</summary>
        private static readonly bool PRINT_EXCEPTION_STACK_TRACE = false;

        //
        // Data
        //
        
        //
        // XML 1.0 components
        //
        /// <summary>The XML 1.0 Datatype validator factory.</summary>
        protected internal readonly DTDDVFactory fDatatypeValidatorFactory;

        /// <summary>The XML 1.0 Document scanner.</summary>
        protected internal readonly XMLNSDocumentScannerImpl fNamespaceScanner;

        /// <summary>The XML 1.0 DTD scanner.</summary>
        protected internal readonly XMLDTDScannerImpl fDTDScanner;

        //
        // XML 1.1 components
        //
        /// <summary>The XML 1.1 Datatype validator factory.</summary>
        protected internal DTDDVFactory fXML11DatatypeFactory = null;

        /// <summary>The XML 1.1 Document scanner.</summary>
        protected internal XML11NSDocumentScannerImpl fXML11NSDocScanner = null;

        /// <summary>The XML 1.1 DTD scanner. *</summary>
        protected internal XML11DTDScannerImpl fXML11DTDScanner = null;

        // common components (non-configurable)
        /// <summary>Current Datatype validator factory.</summary>
        protected internal DTDDVFactory fCurrentDVFactory;

        /// <summary>Current scanner</summary>
        protected internal XMLDocumentScanner fCurrentScanner;

        /// <summary>Current DTD scanner.</summary>
        protected internal XMLDTDScanner fCurrentDTDScanner;

        /// <summary>Grammar pool.</summary>
        protected internal XMLGrammarPool fGrammarPool;

        /// <summary>XML version detector.</summary>
        protected internal readonly XMLVersionDetector fVersionDetector;

        // common components (configurable)
        /// <summary>Error reporter.</summary>
        protected internal readonly XMLErrorReporter fErrorReporter;

        /// <summary>Entity manager.</summary>
        protected internal readonly XMLEntityManager fEntityManager;

        /// <summary>Input Source</summary>
        protected internal XMLInputSource fInputSource;

        protected internal readonly ValidationManager fValidationManager;

        // state
        /// <summary>Locator</summary>
        protected internal XMLLocator fLocator;

        /// <summary>
        /// True if a parse is in progress. This state is needed because
        /// some features/properties cannot be set while parsing (e.g.
        /// validation and namespaces).
        /// </summary>
        protected internal bool fParseInProgress = false;

        /// <summary>
        /// fConfigUpdated is set to true if there has been any change to the configuration settings,
        /// i.e a feature or a property was changed.
        /// </summary>
        protected internal bool fConfigUpdated = false;

        /// <summary>Flag indiciating whether XML11 components have been initialized.</summary>
        private bool f11Initialized = false;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public SchemaParsingConfig() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public SchemaParsingConfig(SymbolTable symbolTable) : this(symbolTable, null, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table and
        /// grammar pool.
        ///
        /// <strong>REVISIT:</strong>
        /// Grammar pool will be updated when the new validation engine is
        /// implemented.
        /// </summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        /// <param name="grammarPool">The grammar pool to use.</param>
        public SchemaParsingConfig(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
        {
        }

        // <init>(SymbolTable,XMLGrammarPool)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table,
        /// grammar pool, and parent settings.
        ///
        /// <strong>REVISIT:</strong>
        /// Grammar pool will be updated when the new validation engine is
        /// implemented.
        /// </summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        /// <param name="grammarPool">The grammar pool to use.</param>
        /// <param name="parentSettings">The parent settings.</param>
        public SchemaParsingConfig(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, parentSettings)
        {


            // add default recognized features
            string[] recognizedFeatures = {
                PARSER_SETTINGS, WARN_ON_DUPLICATE_ATTDEF,   WARN_ON_UNDECLARED_ELEMDEF,
                ALLOW_JAVA_ENCODINGS,       CONTINUE_AFTER_FATAL_ERROR,
                LOAD_EXTERNAL_DTD,          NOTIFY_BUILTIN_REFS,
                NOTIFY_CHAR_REFS, GENERATE_SYNTHETIC_ANNOTATIONS
            };
            AddRecognizedFeatures(recognizedFeatures);
            fFeatures[PARSER_SETTINGS] = true;
            // set state for default features
            fFeatures[WARN_ON_DUPLICATE_ATTDEF] = false;
            //setFeature(WARN_ON_DUPLICATE_ENTITYDEF, false);
            fFeatures[WARN_ON_UNDECLARED_ELEMDEF] = false;
            fFeatures[ALLOW_JAVA_ENCODINGS] = false;
            fFeatures[CONTINUE_AFTER_FATAL_ERROR] = false;
            fFeatures[LOAD_EXTERNAL_DTD] = true;
            fFeatures[NOTIFY_BUILTIN_REFS] = false;
            fFeatures[NOTIFY_CHAR_REFS] = false;
            fFeatures[GENERATE_SYNTHETIC_ANNOTATIONS] = false;

            // add default recognized properties
            string[] recognizedProperties = {
                ERROR_REPORTER,
                ENTITY_MANAGER,
                DOCUMENT_SCANNER,
                DTD_SCANNER,
                DTD_VALIDATOR,
                NAMESPACE_BINDER,
                XMLGRAMMAR_POOL,
                DATATYPE_VALIDATOR_FACTORY,
                VALIDATION_MANAGER,
                GENERATE_SYNTHETIC_ANNOTATIONS,
                LOCALE,
                DATATYPE_XML_VERSION
            };
            AddRecognizedProperties(recognizedProperties);

            fGrammarPool = grammarPool;
            if (fGrammarPool != null) {
                SetProperty(XMLGRAMMAR_POOL, fGrammarPool);
            }

            fEntityManager = new XMLEntityManager();
            fProperties[ENTITY_MANAGER] = fEntityManager;
            AddComponent(fEntityManager);

            fErrorReporter = new XMLErrorReporter();
            fErrorReporter.SetDocumentLocator(fEntityManager.EntityScanner);
            fProperties[ERROR_REPORTER] = fErrorReporter;
            AddComponent(fErrorReporter);

            fNamespaceScanner = new XMLNSDocumentScannerImpl();
            fProperties[DOCUMENT_SCANNER] = fNamespaceScanner;
            AddRecognizedParamsAndSetDefaults(fNamespaceScanner);

            fDTDScanner = new XMLDTDScannerImpl();
            fProperties[DTD_SCANNER] = fDTDScanner;
            AddRecognizedParamsAndSetDefaults(fDTDScanner);

            fDatatypeValidatorFactory = DTDDVFactory.GetInstance();
            fProperties[DATATYPE_VALIDATOR_FACTORY] = fDatatypeValidatorFactory;

            fValidationManager = new ValidationManager();
            fProperties[VALIDATION_MANAGER] = fValidationManager;

            fVersionDetector = new XMLVersionDetector();

            // add message formatters
            if (fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                XMLMessageFormatter xmft = new XMLMessageFormatter();
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, xmft);
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XMLNS_DOMAIN, xmft);
            }

            if (fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                XSMessageFormatter xmft = new XSMessageFormatter();
                fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, xmft);
            }

            // set locale
            try {
                Locale = CultureInfo.CurrentCulture;
            }
            catch (XNIException) {
                // do nothing
                // REVISIT: What is the right thing to do? -Ac
            }
        }

        // <init>(SymbolTable,XMLGrammarPool)
        
        //
        // Public methods
        //
        /// <summary>Returns the state of a feature.</summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>true if the feature is supported</returns>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                   In general, components should
        ///                                   only throw this exception if
        ///                                   it is <strong>really</strong>
        ///                                   a critical error.
        /// </exception>
        public override bool GetFeature(string featureId)
        {
            // make this feature special
            if (featureId.Equals(PARSER_SETTINGS, StringComparison.Ordinal)) {
                return fConfigUpdated;
            }
            return base.GetFeature(featureId);
        }

        // getFeature(String):boolean
        /// <summary>
        /// Set the state of a feature.
        ///
        /// Set the state of any feature in a SAX2 parser.  The parser
        /// might not recognize the feature, and if it does recognize
        /// it, it might not be able to fulfill the request.
        /// </summary>
        /// <param name="featureId">The unique identifier (URI) of the feature.</param>
        /// <param name="state">The requested state of the feature (true or false).</param>
        /// <exception cref="LiquidTechnologies.Xerces.Xni.Parser.XMLConfigurationException">
        /// If the
        ///            requested feature is not known.
        /// </exception>
        public override void SetFeature(string featureId, bool state)
        {

            fConfigUpdated = true;

            // forward to every XML 1.0 component
            fNamespaceScanner.SetFeature(featureId, state);
            fDTDScanner.SetFeature(featureId, state);

            // forward to every XML 1.1 component
            if (f11Initialized) {
                try {
                    fXML11DTDScanner.SetFeature(featureId, state);
                }
                // ignore the exception.
                catch (Exception) {}
                try {
                    fXML11NSDocScanner.SetFeature(featureId, state);
                }
                // ignore the exception
                catch (Exception) {}
            }

            // save state if noone "objects"
            base.SetFeature(featureId, state);
        }

        // setFeature(String,boolean)
        /// <summary>Returns the value of a property.</summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>the value of the property</returns>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                   In general, components should
        ///                                   only throw this exception if
        ///                                   it is <strong>really</strong>
        ///                                   a critical error.
        /// </exception>
        public override object GetProperty(string propertyId)
        {
            if (LOCALE.Equals(propertyId, StringComparison.Ordinal)) {
                return Locale;
            }
            return base.GetProperty(propertyId);
        }

        /// <summary>setProperty</summary>
        /// <param name="propertyId"></param>
        /// <param name="value"></param>
        public override void SetProperty(string propertyId, object value)
        {

            fConfigUpdated = true;
            if (LOCALE.Equals(propertyId, StringComparison.Ordinal)) {
                Locale = (CultureInfo) value;
            }

            // forward to every XML 1.0 component
            fNamespaceScanner.SetProperty(propertyId, value);
            fDTDScanner.SetProperty(propertyId, value);

            // forward to every XML 1.1 component
            if (f11Initialized) {
                try {
                    fXML11DTDScanner.SetProperty(propertyId, value);
                }
                // ignore the exception.
                catch (Exception) {}
                try {
                    fXML11NSDocScanner.SetProperty(propertyId, value);
                }
                // ignore the exception
                catch (Exception) {}
            }

            // store value if noone "objects"
            base.SetProperty(propertyId, value);
        }

        // setProperty(String,Object)
        /// <summary>Set the locale to use for messages.</summary>
        /// <param name="locale">The locale object to use for localization of messages.</param>
        /// <exception cref="XNIException">
        /// Thrown if the parser does not support the
        ///                         specified locale.
        /// </exception>
        // PORT: overrides the setter of the base property Locale.
        public override CultureInfo Locale
        {
            set
            {
                base.Locale = value;
                fErrorReporter.Locale = value;
            }
        }

        // setLocale(Locale)
        
        //
        // XMLPullParserConfiguration methods
        //
        
        // parsing
        /// <summary>Sets the input source for the document to parse.</summary>
        /// <param name="inputSource">The document's input source.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown if there is a
        ///                        configuration error when initializing the
        ///                        parser.
        /// </exception>
        /// <exception cref="IOException">Thrown on I/O error.</exception>
        /// <seealso cref="Parse"/>
        public virtual void SetInputSource(XMLInputSource inputSource)
        {

            // REVISIT: this method used to reset all the components and
            //          construct the pipeline. Now reset() is called
            //          in parse (boolean) just before we parse the document
            //          Should this method still throw exceptions..?

            fInputSource = inputSource;
        }

        // setInputSource(XMLInputSource)
        /// <summary>Parses the document in a pull parsing fashion.</summary>
        /// <param name="complete">
        /// True if the pull parser should parse the
        ///                 remaining document completely.
        /// </param>
        /// <returns>True if there is more document to parse.</returns>
        /// <exception cref="XNIException">
        /// Any XNI exception, possibly wrapping
        ///                         another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser, possibly
        ///                         from a byte stream or character stream
        ///                         supplied by the parser.
        /// </exception>
        /// <seealso cref="SetInputSource"/>
        public virtual bool Parse(bool complete)
        {
            //
            // reset and configure pipeline and set InputSource.
            if (fInputSource != null) {
                try {
                    fValidationManager.Reset();
                    fVersionDetector.Reset(this);
                    Reset();

                    short version = fVersionDetector.DetermineDocVersion(fInputSource);
                    // XML 1.0
                    if (version == Constants.XML_VERSION_1_0) {
                        ConfigurePipeline();
                        ResetXML10();
                    }
                    // XML 1.1
                    else if (version == Constants.XML_VERSION_1_1) {
                        InitXML11Components();
                        ConfigureXML11Pipeline();
                        ResetXML11();
                    }
                    // Unrecoverable error reported during version detection
                    else {
                       return false;
                    }

                    // mark configuration as fixed
                    fConfigUpdated = false;

                    // resets and sets the pipeline.
                    fVersionDetector.StartDocumentParsing((XMLEntityHandler) fCurrentScanner, version);
                    fInputSource = null;
                }
                catch (XNIException ex) {
                    if (PRINT_EXCEPTION_STACK_TRACE)
                        ex.PrintStackTrace();
                    throw;
                }
                catch (IOException ex) {
                    if (PRINT_EXCEPTION_STACK_TRACE)
                        ex.PrintStackTrace();
                    throw;
                }
                catch (Exception ex) {
                    if (PRINT_EXCEPTION_STACK_TRACE)
                        ex.PrintStackTrace();
                    throw;
                }
                // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
            }

            try {
                return fCurrentScanner.ScanDocument(complete);
            }
            catch (XNIException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            }
            catch (IOException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            }
            catch (Exception ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            }
            // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
        }

        // parse(boolean):boolean
        /// <summary>
        /// If the application decides to terminate parsing before the xml document
        /// is fully parsed, the application should call this method to free any
        /// resource allocated during parsing. For example, close all opened streams.
        /// </summary>
        public virtual void Cleanup()
        {
            fEntityManager.CloseReaders();
        }

        //
        // XMLParserConfiguration methods
        //
        /// <summary>Parses the specified input source.</summary>
        /// <param name="source">The input source.</param>
        /// <exception cref="XNIException">Throws exception on XNI error.</exception>
        /// <exception cref="IOException">Throws exception on i/o error.</exception>
        public override void Parse(XMLInputSource source)
        {

            if (fParseInProgress) {
                // REVISIT - need to add new error message
                throw new XNIException("FWK005 parse may not be called while parsing.");
            }
            fParseInProgress = true;

            try {
                SetInputSource(source);
                Parse(true);
            }
            catch (XNIException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            }
            catch (IOException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            }
            catch (Exception ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            }
            // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
            finally {
                fParseInProgress = false;
                // close all streams opened by xerces
                this.Cleanup();
            }
        }

        // parse(InputSource)
        
        //
        // Protected methods
        //
        // PORT: Java widens the overridden member to public; C# keeps the base access.
        protected internal override void Reset()
        {

            // initialize the common components
            base.Reset();
        }

        // reset()
        /// <summary>Configures the XML 1.0 pipeline.</summary>
        protected internal virtual void ConfigurePipeline()
        {

            // set datatype XML version to 1.0
            SetProperty(DATATYPE_XML_VERSION, "1.0");

            if (fCurrentDVFactory != fDatatypeValidatorFactory) {
                fCurrentDVFactory = fDatatypeValidatorFactory;
                // use XML 1.0 datatype library
                SetProperty(DATATYPE_VALIDATOR_FACTORY, fCurrentDVFactory);
            }

            // setup document pipeline
            if (fCurrentScanner != fNamespaceScanner) {
                fCurrentScanner = fNamespaceScanner;
                SetProperty(DOCUMENT_SCANNER, fCurrentScanner);
            }
            fNamespaceScanner.DocumentHandler = fDocumentHandler;
            if (fDocumentHandler != null) {
                fDocumentHandler.DocumentSource = fNamespaceScanner;
            }
            fLastComponent = fNamespaceScanner;

            // setup dtd pipeline
            if (fCurrentDTDScanner != fDTDScanner) {
                fCurrentDTDScanner = fDTDScanner;
                SetProperty(DTD_SCANNER, fCurrentDTDScanner);
            }
            fDTDScanner.DTDHandler = fDTDHandler;
            if (fDTDHandler != null) {
                fDTDHandler.DTDSource = fDTDScanner;
            }
            fDTDScanner.DTDContentModelHandler = fDTDContentModelHandler;
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.DTDContentModelSource = fDTDScanner;
            }
        }

        // configurePipeline()
        /// <summary>Configures the XML 1.1 pipeline.</summary>
        protected internal virtual void ConfigureXML11Pipeline()
        {

            // set datatype XML version to 1.1
            SetProperty(DATATYPE_XML_VERSION, "1.1");

            if (fCurrentDVFactory != fXML11DatatypeFactory) {
                fCurrentDVFactory = fXML11DatatypeFactory;
                // use XML 1.1 datatype library
                SetProperty(DATATYPE_VALIDATOR_FACTORY, fCurrentDVFactory);
            }

            // setup document pipeline
            if (fCurrentScanner != fXML11NSDocScanner) {
                fCurrentScanner = fXML11NSDocScanner;
                SetProperty(DOCUMENT_SCANNER, fCurrentScanner);
            }
            fXML11NSDocScanner.DocumentHandler = fDocumentHandler;
            if (fDocumentHandler != null) {
                fDocumentHandler.DocumentSource = fXML11NSDocScanner;
            }
            fLastComponent = fXML11NSDocScanner;

            // setup dtd pipeline
            if (fCurrentDTDScanner != fXML11DTDScanner) {
                fCurrentDTDScanner = fXML11DTDScanner;
                SetProperty(DTD_SCANNER, fCurrentDTDScanner);
            }
            fXML11DTDScanner.DTDHandler = fDTDHandler;
            if (fDTDHandler != null) {
                fDTDHandler.DTDSource = fXML11DTDScanner;
            }
            fXML11DTDScanner.DTDContentModelHandler = fDTDContentModelHandler;
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.DTDContentModelSource = fXML11DTDScanner;
            }
        }

        // configureXML11Pipeline()
        
        // features and properties
        /// <summary>
        /// Check a feature. If feature is know and supported, this method simply
        /// returns. Otherwise, the appropriate exception is thrown.
        /// </summary>
        /// <param name="featureId">The unique identifier (URI) of the feature.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                   In general, components should
        ///                                   only throw this exception if
        ///                                   it is <strong>really</strong>
        ///                                   a critical error.
        /// </exception>
        protected internal override void CheckFeature(string featureId)
        {

            //
            // Xerces Features
            //

            if (featureId.StartsWith(Constants.XERCES_FEATURE_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = featureId.Length - Constants.XERCES_FEATURE_PREFIX.Length;

                //
                // http://apache.org/xml/features/validation/dynamic
                //   Allows the parser to validate a document only when it
                //   contains a grammar. Validation is turned on/off based
                //   on each document instance, automatically.
                //
                if (suffixLength == Constants.DYNAMIC_VALIDATION_FEATURE.Length &&
                        featureId.EndsWith(Constants.DYNAMIC_VALIDATION_FEATURE, StringComparison.Ordinal)) {
                    return;
                }
                //
                // http://apache.org/xml/features/validation/default-attribute-values
                //
                if (suffixLength == Constants.DEFAULT_ATTRIBUTE_VALUES_FEATURE.Length &&
                        featureId.EndsWith(Constants.DEFAULT_ATTRIBUTE_VALUES_FEATURE, StringComparison.Ordinal)) {
                    // REVISIT
                    short type = XMLConfigurationException.NOT_SUPPORTED;
                    throw new XMLConfigurationException(type, featureId);
                }
                //
                // http://apache.org/xml/features/validation/default-attribute-values
                //
                if (suffixLength == Constants.VALIDATE_CONTENT_MODELS_FEATURE.Length &&
                        featureId.EndsWith(Constants.VALIDATE_CONTENT_MODELS_FEATURE, StringComparison.Ordinal)) {
                    // REVISIT
                    short type = XMLConfigurationException.NOT_SUPPORTED;
                    throw new XMLConfigurationException(type, featureId);
                }
                //
                // http://apache.org/xml/features/validation/nonvalidating/load-dtd-grammar
                //
                if (suffixLength == Constants.LOAD_DTD_GRAMMAR_FEATURE.Length &&
                        featureId.EndsWith(Constants.LOAD_DTD_GRAMMAR_FEATURE, StringComparison.Ordinal)) {
                    return;
                }
                //
                // http://apache.org/xml/features/validation/nonvalidating/load-external-dtd
                //
                if (suffixLength == Constants.LOAD_EXTERNAL_DTD_FEATURE.Length &&
                        featureId.EndsWith(Constants.LOAD_EXTERNAL_DTD_FEATURE, StringComparison.Ordinal)) {
                    return;
                }

                //
                // http://apache.org/xml/features/validation/default-attribute-values
                //
                if (suffixLength == Constants.VALIDATE_DATATYPES_FEATURE.Length &&
                        featureId.EndsWith(Constants.VALIDATE_DATATYPES_FEATURE, StringComparison.Ordinal)) {
                    short type = XMLConfigurationException.NOT_SUPPORTED;
                    throw new XMLConfigurationException(type, featureId);
                }
            }

            //
            // Not recognized
            //

            base.CheckFeature(featureId);
        }

        // checkFeature(String)
        /// <summary>
        /// Check a property. If the property is know and supported, this method
        /// simply returns. Otherwise, the appropriate exception is thrown.
        /// </summary>
        /// <param name="propertyId">
        /// The unique identifier (URI) of the property
        ///                   being set.
        /// </param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                   In general, components should
        ///                                   only throw this exception if
        ///                                   it is <strong>really</strong>
        ///                                   a critical error.
        /// </exception>
        protected internal override void CheckProperty(string propertyId)
        {

            //
            // Xerces Properties
            //

            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.DTD_SCANNER_PROPERTY.Length &&
                        propertyId.EndsWith(Constants.DTD_SCANNER_PROPERTY, StringComparison.Ordinal)) {
                    return;
                }
            }

            if (propertyId.StartsWith(Constants.JAXP_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.JAXP_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.SCHEMA_SOURCE.Length &&
                        propertyId.EndsWith(Constants.SCHEMA_SOURCE, StringComparison.Ordinal)) {
                    return;
                }
            }

            //
            // Not recognized
            //

            base.CheckProperty(propertyId);
        }

        // checkProperty(String)
        /// <summary>
        /// Adds all of the component's recognized features and properties
        /// to the list of default recognized features and properties, and
        /// sets default values on the configuration for features and
        /// properties which were previously absent from the configuration.
        /// </summary>
        /// <param name="component">
        /// The component whose recognized features
        /// and properties will be added to the configuration
        /// </param>
        private void AddRecognizedParamsAndSetDefaults(XMLComponent component)
        {

            // register component's recognized features
            string[] recognizedFeatures = component.RecognizedFeatures;
            AddRecognizedFeatures(recognizedFeatures);

            // register component's recognized properties
            string[] recognizedProperties = component.RecognizedProperties;
            AddRecognizedProperties(recognizedProperties);

            // set default values
            if (recognizedFeatures != null) {
                for (int i = 0; i < recognizedFeatures.Length; ++i) {
                    string featureId = recognizedFeatures[i];
                    bool? state = component.GetFeatureDefault(featureId);
                    if (state != null) {
                        // Do not overwrite values already set on the configuration.
                        if (!fFeatures.ContainsKey(featureId)) {
                            fFeatures[featureId] = state;
                            // For newly added components who recognize this feature
                            // but did not offer a default value, we need to make
                            // sure these components will get an opportunity to read
                            // the value before parsing begins.
                            fConfigUpdated = true;
                        }
                    }
                }
            }
            if (recognizedProperties != null) {
                for (int i = 0; i < recognizedProperties.Length; ++i) {
                    string propertyId = recognizedProperties[i];
                    object value = component.GetPropertyDefault(propertyId);
                    if (value != null) {
                        // Do not overwrite values already set on the configuration.
                        if (!fProperties.ContainsKey(propertyId)) {
                            fProperties[propertyId] = value;
                            // For newly added components who recognize this property
                            // but did not offer a default value, we need to make
                            // sure these components will get an opportunity to read
                            // the value before parsing begins.
                            fConfigUpdated = true;
                        }
                    }
                }
            }
        }

        /// <summary>Reset all XML 1.0 components before parsing</summary>
        protected internal void ResetXML10()
        {
            // Reset XML 1.0 components
            fNamespaceScanner.Reset(this);
            fDTDScanner.Reset(this);
        }

        // resetXML10()
        /// <summary>Reset all XML 1.1 components before parsing</summary>
        protected internal void ResetXML11()
        {
            // Reset XML 1.1 components
            fXML11NSDocScanner.Reset(this);
            fXML11DTDScanner.Reset(this);
        }

        // resetXML11()
        
        //
        // other methods
        //
        public virtual void ResetNodePool()
        {
            // REVISIT: to implement: introduce a node pool to reuse DTM nodes.
            //          reset this pool here.
        }

        private void InitXML11Components()
        {
            if (!f11Initialized) {
                // create datatype factory
                fXML11DatatypeFactory = DTDDVFactory.GetInstance(XML11_DATATYPE_VALIDATOR_FACTORY);

                // setup XML 1.1 DTD pipeline
                fXML11DTDScanner = new XML11DTDScannerImpl();
                AddRecognizedParamsAndSetDefaults(fXML11DTDScanner);

                // setup XML 1.1. document pipeline - namespace aware
                fXML11NSDocScanner = new XML11NSDocumentScannerImpl();
                AddRecognizedParamsAndSetDefaults(fXML11NSDocScanner);

                f11Initialized = true;
            }
        }
    }
}
