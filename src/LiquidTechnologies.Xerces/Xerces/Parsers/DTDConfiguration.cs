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
// (org/apache/xerces/parsers/DTDConfiguration.java, commit d1046958).

using System;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is the DTD-only parser configuration.  It extends the basic
    /// configuration with a standard set of parser components appropriate
    /// to DTD-centric validation. Since
    /// the Xerces2 reference implementation document and DTD scanner
    /// implementations are capable of acting as pull parsers, this
    /// configuration implements the
    /// <c>XMLPullParserConfiguration</c> interface.
    ///
    /// In addition to the features and properties recognized by the base
    /// parser configuration, this class recognizes these additional
    /// features and properties:
    /// <ul>
    /// <li>Features
    ///  <ul>
    ///   <li>http://apache.org/xml/features/validation/warn-on-duplicate-attdef</li>
    ///   <li>http://apache.org/xml/features/validation/warn-on-undeclared-elemdef</li>
    ///   <li>http://apache.org/xml/features/allow-java-encodings</li>
    ///   <li>http://apache.org/xml/features/continue-after-fatal-error</li>
    ///   <li>http://apache.org/xml/features/load-external-dtd</li>
    ///  </ul>
    /// <li>Properties
    ///  <ul>
    ///   <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///   <li>http://apache.org/xml/properties/internal/entity-manager</li>
    ///   <li>http://apache.org/xml/properties/internal/document-scanner</li>
    ///   <li>http://apache.org/xml/properties/internal/dtd-scanner</li>
    ///   <li>http://apache.org/xml/properties/internal/grammar-pool</li>
    ///   <li>http://apache.org/xml/properties/internal/validator/dtd</li>
    ///   <li>http://apache.org/xml/properties/internal/datatype-validator-factory</li>
    ///  </ul>
    /// </ul>
    /// </summary>
    public class DTDConfiguration : BasicParserConfiguration, XMLPullParserConfiguration
    {
        //
        // Constants
        //
        
        // feature identifiers
        /// <summary>Feature identifier: warn on duplicate attribute definition.</summary>
        protected internal static readonly string WARN_ON_DUPLICATE_ATTDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_DUPLICATE_ATTDEF_FEATURE;

        /// <summary>Feature identifier: warn on duplicate entity definition.</summary>
        protected internal static readonly string WARN_ON_DUPLICATE_ENTITYDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_DUPLICATE_ENTITYDEF_FEATURE;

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

        /// <summary>Property identifier: DTD loader.</summary>
        protected internal static readonly string DTD_PROCESSOR = Constants.XERCES_PROPERTY_PREFIX + Constants.DTD_PROCESSOR_PROPERTY;

        /// <summary>Property identifier: DTD validator.</summary>
        protected internal static readonly string DTD_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.DTD_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: namespace binder.</summary>
        protected internal static readonly string NAMESPACE_BINDER = Constants.XERCES_PROPERTY_PREFIX + Constants.NAMESPACE_BINDER_PROPERTY;

        /// <summary>Property identifier: datatype validator factory.</summary>
        protected internal static readonly string DATATYPE_VALIDATOR_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_VALIDATOR_FACTORY_PROPERTY;

        protected internal static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: JAXP schema language / DOM schema-type.</summary>
        protected internal static readonly string JAXP_SCHEMA_LANGUAGE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE;

        /// <summary>Property identifier: JAXP schema source/ DOM schema-location.</summary>
        protected internal static readonly string JAXP_SCHEMA_SOURCE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE;

        /// <summary>Property identifier: locale.</summary>
        protected internal static readonly string LOCALE = Constants.XERCES_PROPERTY_PREFIX + Constants.LOCALE_PROPERTY;

        // debugging
        /// <summary>Set to true and recompile to print exception stack trace.</summary>
        protected internal static readonly bool PRINT_EXCEPTION_STACK_TRACE = false;

        //
        // Data
        //
        
        // components (non-configurable)
        /// <summary>Grammar pool.</summary>
        protected internal XMLGrammarPool fGrammarPool;

        /// <summary>Datatype validator factory.</summary>
        protected internal DTDDVFactory fDatatypeValidatorFactory;

        // components (configurable)
        /// <summary>Error reporter.</summary>
        protected internal XMLErrorReporter fErrorReporter;

        /// <summary>Entity manager.</summary>
        protected internal XMLEntityManager fEntityManager;

        /// <summary>Document scanner.</summary>
        protected internal XMLDocumentScanner fScanner;

        /// <summary>Input Source</summary>
        protected internal XMLInputSource fInputSource;

        /// <summary>DTD scanner.</summary>
        protected internal XMLDTDScanner fDTDScanner;

        /// <summary>DTD Processor .</summary>
        protected internal XMLDTDProcessor fDTDProcessor;

        /// <summary>DTD Validator.</summary>
        protected internal XMLDTDValidator fDTDValidator;

        /// <summary>Namespace binder.</summary>
        protected internal XMLNamespaceBinder fNamespaceBinder;

        protected internal ValidationManager fValidationManager;

        // state
        /// <summary>Locator</summary>
        protected internal XMLLocator fLocator;

        /// <summary>
        /// True if a parse is in progress. This state is needed because
        /// some features/properties cannot be set while parsing (e.g.
        /// validation and namespaces).
        /// </summary>
        protected internal bool fParseInProgress = false;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DTDConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public DTDConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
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
        public DTDConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public DTDConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, parentSettings)
        {


            // add default recognized features
            string[] recognizedFeatures = {
                //WARN_ON_DUPLICATE_ATTDEF,     // from XMLDTDScannerImpl
                //WARN_ON_UNDECLARED_ELEMDEF,   // from XMLDTDScannerImpl
                //ALLOW_JAVA_ENCODINGS,         // from XMLEntityManager
                CONTINUE_AFTER_FATAL_ERROR,
                LOAD_EXTERNAL_DTD,    // from XMLDTDScannerImpl
                //NOTIFY_BUILTIN_REFS,  // from XMLDocumentFragmentScannerImpl
                //NOTIFY_CHAR_REFS,     // from XMLDocumentFragmentScannerImpl
                //WARN_ON_DUPLICATE_ENTITYDEF,  // from XMLEntityManager
            };
            AddRecognizedFeatures(recognizedFeatures);

            // set state for default features
            //setFeature(WARN_ON_DUPLICATE_ATTDEF, false);  // from XMLDTDScannerImpl
            //setFeature(WARN_ON_UNDECLARED_ELEMDEF, false);  // from XMLDTDScannerImpl
            //setFeature(ALLOW_JAVA_ENCODINGS, false);      // from XMLEntityManager
            SetFeature(CONTINUE_AFTER_FATAL_ERROR, false);
            SetFeature(LOAD_EXTERNAL_DTD, true);      // from XMLDTDScannerImpl
            //setFeature(NOTIFY_BUILTIN_REFS, false);   // from XMLDocumentFragmentScannerImpl
            //setFeature(NOTIFY_CHAR_REFS, false);      // from XMLDocumentFragmentScannerImpl
            //setFeature(WARN_ON_DUPLICATE_ENTITYDEF, false);   // from XMLEntityManager

            // add default recognized properties
            string[] recognizedProperties = {
                ERROR_REPORTER,
                ENTITY_MANAGER,
                DOCUMENT_SCANNER,
                DTD_SCANNER,
                DTD_PROCESSOR,
                DTD_VALIDATOR,
                NAMESPACE_BINDER,
                XMLGRAMMAR_POOL,
                DATATYPE_VALIDATOR_FACTORY,
                VALIDATION_MANAGER,
                JAXP_SCHEMA_SOURCE,
                JAXP_SCHEMA_LANGUAGE,
                LOCALE
            };
            AddRecognizedProperties(recognizedProperties);

            fGrammarPool = grammarPool;
            if(fGrammarPool != null){
                SetProperty(XMLGRAMMAR_POOL, fGrammarPool);
            }

            fEntityManager = CreateEntityManager();
            SetProperty(ENTITY_MANAGER, fEntityManager);
            AddComponent(fEntityManager);

            fErrorReporter = CreateErrorReporter();
            fErrorReporter.SetDocumentLocator(fEntityManager.EntityScanner);
            SetProperty(ERROR_REPORTER, fErrorReporter);
            AddComponent(fErrorReporter);

            fScanner = CreateDocumentScanner();
            SetProperty(DOCUMENT_SCANNER, fScanner);
            if (fScanner is XMLComponent) {
                AddComponent((XMLComponent)fScanner);
            }

            fDTDScanner = CreateDTDScanner();
            if (fDTDScanner != null) {
                SetProperty(DTD_SCANNER, fDTDScanner);
                if (fDTDScanner is XMLComponent) {
                    AddComponent((XMLComponent)fDTDScanner);
                }
            }

            fDTDProcessor = CreateDTDProcessor();
            if (fDTDProcessor != null) {
                SetProperty(DTD_PROCESSOR, fDTDProcessor);
                AddComponent(fDTDProcessor);
            }

            fDTDValidator = CreateDTDValidator();
            if (fDTDValidator != null) {
                SetProperty(DTD_VALIDATOR, fDTDValidator);
                AddComponent(fDTDValidator);
            }

            fNamespaceBinder = CreateNamespaceBinder();
            if (fNamespaceBinder != null) {
                SetProperty(NAMESPACE_BINDER, fNamespaceBinder);
                AddComponent(fNamespaceBinder);
            }

            fDatatypeValidatorFactory = CreateDatatypeValidatorFactory();
            if (fDatatypeValidatorFactory != null) {
                SetProperty(DATATYPE_VALIDATOR_FACTORY,
                            fDatatypeValidatorFactory);
            }
            fValidationManager = CreateValidationManager();

            if (fValidationManager != null) {
                SetProperty(VALIDATION_MANAGER, fValidationManager);
            }
            // add message formatters
            if (fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                XMLMessageFormatter xmft = new XMLMessageFormatter();
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, xmft);
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XMLNS_DOMAIN, xmft);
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
        public override object GetProperty(string propertyId)
        {
            if (LOCALE.Equals(propertyId, StringComparison.Ordinal)) {
                return Locale;
            }
            return base.GetProperty(propertyId);
        }

        public override void SetProperty(string propertyId, object value)
        {
            if (LOCALE.Equals(propertyId, StringComparison.Ordinal)) {
                Locale = (CultureInfo) value;
            }
            base.SetProperty(propertyId, value);
        }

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
            if (fInputSource !=null) {
                try {
                    // resets and sets the pipeline.
                    Reset();
                    fScanner.SetInputSource(fInputSource);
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
                return fScanner.ScanDocument(complete);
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
        protected internal override void Reset()
        {

            if (fValidationManager != null)
                fValidationManager.Reset();
            // configure the pipeline and initialize the components
            ConfigurePipeline();
            base.Reset();
        }

        // reset()
        /// <summary>Configures the pipeline.</summary>
        protected internal virtual void ConfigurePipeline()
        {

            // REVISIT: This should be better designed. In other words, we
            //          need to figure out what is the best way for people to
            //          re-use *most* of the standard configuration but do
            //          things common things such as remove a component (e.g.
            //          the validator), insert a new component (e.g. XInclude),
            //          etc... -Ac

            // setup document pipeline
            if (fDTDValidator != null) {
                fScanner.DocumentHandler = fDTDValidator;
                if (true.Equals(fFeatures[NAMESPACES])) {

                    // filters
                    fDTDValidator.DocumentHandler = fNamespaceBinder;
                    fDTDValidator.DocumentSource = fScanner;
                    fNamespaceBinder.DocumentHandler = fDocumentHandler;
                    fNamespaceBinder.DocumentSource = fDTDValidator;
                    fLastComponent = fNamespaceBinder;
                }
                else {
                    fDTDValidator.DocumentHandler = fDocumentHandler;
                    fDTDValidator.DocumentSource = fScanner;
                    fLastComponent = fDTDValidator;
                }
            }
            else {
                if (true.Equals(fFeatures[NAMESPACES])) {
                    fScanner.DocumentHandler = fNamespaceBinder;
                    fNamespaceBinder.DocumentHandler = fDocumentHandler;
                    fNamespaceBinder.DocumentSource = fScanner;
                    fLastComponent = fNamespaceBinder;
                }
                else {
                    fScanner.DocumentHandler = fDocumentHandler;
                    fLastComponent = fScanner;
                }
            }

            ConfigureDTDPipeline();
        }

        // configurePipeline()
        protected internal virtual void ConfigureDTDPipeline()
        {

            // setup dtd pipeline
            if (fDTDScanner != null) {
                fProperties[DTD_SCANNER] = fDTDScanner;
                if (fDTDProcessor != null) {
                    fProperties[DTD_PROCESSOR] = fDTDProcessor;
                    fDTDScanner.DTDHandler = fDTDProcessor;
                    fDTDProcessor.DTDSource = fDTDScanner;
                    fDTDProcessor.DTDHandler = fDTDHandler;
                    if (fDTDHandler != null) {
                        fDTDHandler.DTDSource = fDTDProcessor;
                    }

                    fDTDScanner.DTDContentModelHandler = fDTDProcessor;
                    fDTDProcessor.DTDContentModelSource = fDTDScanner;
                    fDTDProcessor.DTDContentModelHandler = fDTDContentModelHandler;
                    if (fDTDContentModelHandler != null) {
                        fDTDContentModelHandler.DTDContentModelSource = fDTDProcessor;
                    }
                }
                else {
                    fDTDScanner.DTDHandler = fDTDHandler;
                    if (fDTDHandler != null) {
                        fDTDHandler.DTDSource = fDTDScanner;
                    }
                    fDTDScanner.DTDContentModelHandler = fDTDContentModelHandler;
                    if (fDTDContentModelHandler != null) {
                        fDTDContentModelHandler.DTDContentModelSource = fDTDScanner;
                    }
                }
            }
        }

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

            //
            // Not recognized
            //

            base.CheckProperty(propertyId);
        }

        // checkProperty(String)
        
        // factory methods
        /// <summary>Creates an entity manager.</summary>
        protected internal virtual XMLEntityManager CreateEntityManager()
        {
            return new XMLEntityManager();
        }

        // createEntityManager():XMLEntityManager
        /// <summary>Creates an error reporter.</summary>
        protected internal virtual XMLErrorReporter CreateErrorReporter()
        {
            return new XMLErrorReporter();
        }

        // createErrorReporter():XMLErrorReporter
        /// <summary>Create a document scanner.</summary>
        protected internal virtual XMLDocumentScanner CreateDocumentScanner()
        {
            return new XMLDocumentScannerImpl();
        }

        // createDocumentScanner():XMLDocumentScanner
        /// <summary>Create a DTD scanner.</summary>
        protected internal virtual XMLDTDScanner CreateDTDScanner()
        {
            return new XMLDTDScannerImpl();
        }

        // createDTDScanner():XMLDTDScanner
        /// <summary>Create a DTD loader .</summary>
        protected internal virtual XMLDTDProcessor CreateDTDProcessor()
        {
            return new XMLDTDProcessor();
        }

        // createDTDProcessor():XMLDTDProcessor
        /// <summary>Create a DTD validator.</summary>
        protected internal virtual XMLDTDValidator CreateDTDValidator()
        {
            return new XMLDTDValidator();
        }

        // createDTDValidator():XMLDTDValidator
        /// <summary>Create a namespace binder.</summary>
        protected internal virtual XMLNamespaceBinder CreateNamespaceBinder()
        {
            return new XMLNamespaceBinder();
        }

        // createNamespaceBinder():XMLNamespaceBinder
        /// <summary>Create a datatype validator factory.</summary>
        protected internal virtual DTDDVFactory CreateDatatypeValidatorFactory()
        {
            return DTDDVFactory.GetInstance();
        }

        // createDatatypeValidatorFactory():DatatypeValidatorFactory
        protected internal virtual ValidationManager CreateValidationManager()
        {
            return new ValidationManager();
        }
    }
}
