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
// (org/apache/xerces/parsers/NonValidatingConfiguration.java, commit 12a1d295).

using System;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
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
    /// This is the non validating parser configuration. It extends the basic
    /// configuration with the set of following parser components:
    /// Document scanner, DTD scanner, namespace binder, document handler.
    ///
    /// Xerces parser that uses this configuration is <strong>not</strong> <a href="http://www.w3.org/TR/REC-xml#sec-conformance">conformant</a>
    /// non-validating XML processor, since conformant non-validating processor is required
    /// to process "all the declarations they read in the internal DTD subset ... must use the information in those declarations to normalize attribute values,
    /// include the replacement text of internal entities, and supply default attribute values".
    /// </summary>
    public class NonValidatingConfiguration : BasicParserConfiguration, XMLPullParserConfiguration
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

        /// <summary>Feature identifier: expose schema normalized value</summary>
        protected internal static readonly string NORMALIZE_DATA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_NORMALIZED_VALUE;

        /// <summary>Feature identifier: send element default value via characters()</summary>
        protected internal static readonly string SCHEMA_ELEMENT_DEFAULT = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_ELEMENT_DEFAULT;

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

        // debugging
        /// <summary>Set to true and recompile to print exception stack trace.</summary>
        private static readonly bool PRINT_EXCEPTION_STACK_TRACE = false;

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

        protected internal ValidationManager fValidationManager;

        // private data
        /// <summary>Document scanner that does namespace binding.</summary>
        private XMLNSDocumentScannerImpl fNamespaceScanner;

        /// <summary>Default Xerces implementation of scanner</summary>
        private XMLDocumentScannerImpl fNonNSScanner;

        /// <summary>
        /// fConfigUpdated is set to true if there has been any change to the configuration settings,
        /// i.e a feature or a property was changed.
        /// </summary>
        protected internal bool fConfigUpdated = false;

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
        public NonValidatingConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public NonValidatingConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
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
        public NonValidatingConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public NonValidatingConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, parentSettings)
        {


            // add default recognized features
            string[] recognizedFeatures = {
                PARSER_SETTINGS,
                NAMESPACES,
                //WARN_ON_DUPLICATE_ATTDEF,     // from XMLDTDScannerImpl
                //WARN_ON_UNDECLARED_ELEMDEF,   // from XMLDTDScannerImpl
                //ALLOW_JAVA_ENCODINGS,         // from XMLEntityManager
                CONTINUE_AFTER_FATAL_ERROR,
                //LOAD_EXTERNAL_DTD,    // from XMLDTDScannerImpl
                //NOTIFY_BUILTIN_REFS,  // from XMLDocumentFragmentScannerImpl
                //NOTIFY_CHAR_REFS,     // from XMLDocumentFragmentScannerImpl
                //WARN_ON_DUPLICATE_ENTITYDEF   // from XMLEntityManager
            };
            AddRecognizedFeatures(recognizedFeatures);

            // set state for default features
            //setFeature(WARN_ON_DUPLICATE_ATTDEF, false);  // from XMLDTDScannerImpl
            //setFeature(WARN_ON_UNDECLARED_ELEMDEF, false);    // from XMLDTDScannerImpl
            //setFeature(ALLOW_JAVA_ENCODINGS, false);      // from XMLEntityManager
            fFeatures[CONTINUE_AFTER_FATAL_ERROR] = false;
            fFeatures[PARSER_SETTINGS] = true;
            fFeatures[NAMESPACES] = true;
            //setFeature(LOAD_EXTERNAL_DTD, true);      // from XMLDTDScannerImpl
            //setFeature(NOTIFY_BUILTIN_REFS, false);   // from XMLDocumentFragmentScannerImpl
            //setFeature(NOTIFY_CHAR_REFS, false);      // from XMLDocumentFragmentScannerImpl
            //setFeature(WARN_ON_DUPLICATE_ENTITYDEF, false);   // from XMLEntityManager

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
                LOCALE
            };
            AddRecognizedProperties(recognizedProperties);

            fGrammarPool = grammarPool;
            if(fGrammarPool != null){
                fProperties[XMLGRAMMAR_POOL] = fGrammarPool;
            }

            fEntityManager = CreateEntityManager();
            fProperties[ENTITY_MANAGER] = fEntityManager;
            AddComponent(fEntityManager);

            fErrorReporter = CreateErrorReporter();
            fErrorReporter.SetDocumentLocator(fEntityManager.EntityScanner);
            fProperties[ERROR_REPORTER] = fErrorReporter;
            AddComponent(fErrorReporter);

            // this configuration delays creation of the scanner
            // till it is known if namespace processing should be performed

            fDTDScanner = CreateDTDScanner();
            if (fDTDScanner != null) {
                fProperties[DTD_SCANNER] = fDTDScanner;
                if (fDTDScanner is XMLComponent) {
                    AddComponent((XMLComponent)fDTDScanner);
                }
            }

            fDatatypeValidatorFactory = CreateDatatypeValidatorFactory();
            if (fDatatypeValidatorFactory != null) {
                fProperties[DATATYPE_VALIDATOR_FACTORY] = fDatatypeValidatorFactory;
            }
            fValidationManager = CreateValidationManager();

            if (fValidationManager != null) {
                fProperties[VALIDATION_MANAGER] = fValidationManager;
            }
            // add message formatters
            if (fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                XMLMessageFormatter xmft = new XMLMessageFormatter();
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, xmft);
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XMLNS_DOMAIN, xmft);
            }

            fConfigUpdated = false;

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
        public override void SetFeature(string featureId, bool state)
        {
            fConfigUpdated = true;
            base.SetFeature(featureId, state);
        }

        public override object GetProperty(string propertyId)
        {
            if (LOCALE.Equals(propertyId, StringComparison.Ordinal)) {
                return Locale;
            }
            return base.GetProperty(propertyId);
        }

        public override void SetProperty(string propertyId, object value)
        {
            fConfigUpdated = true;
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
        public override bool GetFeature(string featureId)
        {
                // make this feature special
            if (featureId.Equals(PARSER_SETTINGS, StringComparison.Ordinal)){
                return fConfigUpdated;
            }
            return base.GetFeature(featureId);
        }

        // getFeature(String):boolean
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
            // create appropriate scanner
            // and register it as one of the components.
            if (true.Equals(fFeatures[NAMESPACES])) {
                if (fNamespaceScanner == null) {
                    fNamespaceScanner = new XMLNSDocumentScannerImpl();
                    AddComponent((XMLComponent)fNamespaceScanner);
                }
                fProperties[DOCUMENT_SCANNER] = fNamespaceScanner;
                fNamespaceScanner.SetDTDValidator(null);
                fScanner = fNamespaceScanner;
            }
            else {
                if (fNonNSScanner == null) {
                    fNonNSScanner = new XMLDocumentScannerImpl();
                    AddComponent((XMLComponent)fNonNSScanner);
                }
                fProperties[DOCUMENT_SCANNER] = fNonNSScanner;
                fScanner = fNonNSScanner;
            }

            fScanner.DocumentHandler = fDocumentHandler;
            fLastComponent = fScanner;
            // setup dtd pipeline
            if (fDTDScanner != null) {
                    fDTDScanner.DTDHandler = fDTDHandler;
                    fDTDScanner.DTDContentModelHandler = fDTDContentModelHandler;
            }
        }

        // configurePipeline()
        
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
            return null;
        }

        // createDocumentScanner():XMLDocumentScanner
        /// <summary>Create a DTD scanner.</summary>
        protected internal virtual XMLDTDScanner CreateDTDScanner()
        {
            return new XMLDTDScannerImpl();
        }

        // createDTDScanner():XMLDTDScanner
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
