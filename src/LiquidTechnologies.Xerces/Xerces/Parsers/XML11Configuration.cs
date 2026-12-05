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
// (org/apache/xerces/parsers/XML11Configuration.java, commit d1046958).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>This class is the configuration used to parse XML 1.0 and XML 1.1 documents.</summary>
    public class XML11Configuration : ParserConfigurationSettings, XMLPullParserConfiguration, XML11Configurable
    {
        //
        // Constants
        //
        protected internal const string XML11_DATATYPE_VALIDATOR_FACTORY = "org.apache.xerces.impl.dv.dtd.XML11DTDDVFactoryImpl";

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

        /// <summary>Feature identifier: augment PSVI</summary>
        protected internal static readonly string SCHEMA_AUGMENT_PSVI = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_AUGMENT_PSVI;

        /// <summary>feature identifier: XML Schema validation</summary>
        protected internal static readonly string XMLSCHEMA_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>feature identifier: XML Schema validation -- full checking</summary>
        protected internal static readonly string XMLSCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_FULL_CHECKING;

        /// <summary>Feature: generate synthetic annotations</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: validate annotations</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.VALIDATE_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: honour all schemaLocations</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMALOCATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.HONOUR_ALL_SCHEMALOCATIONS_FEATURE;

        /// <summary>Feature identifier: namespace growth</summary>
        protected internal static readonly string NAMESPACE_GROWTH = Constants.XERCES_FEATURE_PREFIX + Constants.NAMESPACE_GROWTH_FEATURE;

        /// <summary>Feature identifier: tolerate duplicates</summary>
        protected internal static readonly string TOLERATE_DUPLICATES = Constants.XERCES_FEATURE_PREFIX + Constants.TOLERATE_DUPLICATES_FEATURE;

        /// <summary>Feature identifier: use grammar pool only</summary>
        protected internal static readonly string USE_GRAMMAR_POOL_ONLY = Constants.XERCES_FEATURE_PREFIX + Constants.USE_GRAMMAR_POOL_ONLY_FEATURE;

        // feature identifiers
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: namespaces.</summary>
        protected internal static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: external general entities.</summary>
        protected internal static readonly string EXTERNAL_GENERAL_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_GENERAL_ENTITIES_FEATURE;

        /// <summary>Feature identifier: external parameter entities.</summary>
        protected internal static readonly string EXTERNAL_PARAMETER_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_PARAMETER_ENTITIES_FEATURE;

        /// <summary>Feature identifier: whether to ignore xsi:type attributes until a global element declaration is encountered</summary>
        protected internal static readonly string IGNORE_XSI_TYPE = Constants.XERCES_FEATURE_PREFIX + Constants.IGNORE_XSI_TYPE_FEATURE;

        /// <summary>Feature identifier: whether to ignore ID/IDREF errors</summary>
        protected internal static readonly string ID_IDREF_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ID_IDREF_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore unparsed entity errors</summary>
        protected internal static readonly string UNPARSED_ENTITY_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.UNPARSED_ENTITY_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore identity constraint errors</summary>
        protected internal static readonly string IDENTITY_CONSTRAINT_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.IDC_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore type alternatives errors</summary>
        protected internal static readonly string TYPE_ALTERNATIVES_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.TYPE_ALTERNATIVES_CHEKING_FEATURE;

        /// <summary>Feature identifier: whether to use full XPath 2.0 support for CTA processing</summary>
        protected internal static readonly string CTA_FULL_XPATH_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.CTA_FULL_XPATH_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to allow comment and PI nodes to be visible during <assert> processing</summary>
        protected internal static readonly string ASSERT_COMMENT_PI_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ASSERT_COMMENT_PI_CHECKING_FEATURE;

        // property identifiers
        /// <summary>Property identifier: xml string.</summary>
        protected internal static readonly string XML_STRING = Constants.SAX_PROPERTY_PREFIX + Constants.XML_STRING_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: XML Schema validator.</summary>
        protected internal static readonly string SCHEMA_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: schema location.</summary>
        protected internal static readonly string SCHEMA_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_LOCATION;

        /// <summary>Property identifier: no namespace schema location.</summary>
        protected internal static readonly string SCHEMA_NONS_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_NONS_LOCATION;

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

        /// <summary>Property identifier: root type definition.</summary>
        protected internal static readonly string ROOT_TYPE_DEF = Constants.XERCES_PROPERTY_PREFIX + Constants.ROOT_TYPE_DEFINITION_PROPERTY;

        /// <summary>Property identifier: root element declaration.</summary>
        protected internal static readonly string ROOT_ELEMENT_DECL = Constants.XERCES_PROPERTY_PREFIX + Constants.ROOT_ELEMENT_DECLARATION_PROPERTY;

        /// <summary>Property identifier: Schema DV Factory</summary>
        protected internal static readonly string SCHEMA_DV_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_DV_FACTORY_PROPERTY;

        // debugging
        /// <summary>Set to true and recompile to print exception stack trace.</summary>
        protected internal static readonly bool PRINT_EXCEPTION_STACK_TRACE = false;

        //
        // Data
        //
        protected internal SymbolTable fSymbolTable;

        protected internal XMLInputSource fInputSource;

        protected internal readonly ValidationManager fValidationManager;

        protected internal readonly XMLVersionDetector fVersionDetector;

        protected internal CultureInfo fLocale;

        /// <summary>XML 1.0 Components.</summary>
        /// <seealso cref="XMLComponent"/>
        protected internal readonly ArrayList fComponents;

        /// <summary>XML 1.1. Components.</summary>
        /// <seealso cref="XMLComponent"/>
        protected internal readonly ArrayList fXML11Components;

        /// <summary>An array list of common XMLComponents: XMLEntityManager, XMLErrorReporter, XMLSchemaValidator.</summary>
        /// <seealso cref="XMLEntityManager"/>
        /// <seealso cref="XMLErrorReporter"/>
        /// <seealso cref="XMLSchemaValidator"/>
        protected internal readonly ArrayList fCommonComponents;

        /// <summary>The document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        /// <summary>The DTD handler.</summary>
        protected internal XMLDTDHandler fDTDHandler;

        /// <summary>The DTD content model handler.</summary>
        protected internal XMLDTDContentModelHandler fDTDContentModelHandler;

        /// <summary>Last component in the document pipeline</summary>
        protected internal XMLDocumentSource fLastComponent;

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

        //
        // XML 1.0 components
        //
        /// <summary>The XML 1.0 Datatype validator factory.</summary>
        protected internal readonly DTDDVFactory fDatatypeValidatorFactory;

        /// <summary>The XML 1.0 Document scanner that does namespace binding.</summary>
        protected internal readonly XMLNSDocumentScannerImpl fNamespaceScanner;

        /// <summary>The XML 1.0 Non-namespace implementation of scanner</summary>
        protected internal XMLDocumentScannerImpl fNonNSScanner;

        /// <summary>The XML 1.0 DTD Validator: binds namespaces</summary>
        protected internal readonly XMLDTDValidator fDTDValidator;

        /// <summary>The XML 1.0 DTD Validator that does not bind namespaces</summary>
        protected internal XMLDTDValidator fNonNSDTDValidator;

        /// <summary>The XML 1.0 DTD scanner.</summary>
        protected internal readonly XMLDTDScanner fDTDScanner;

        /// <summary>The XML 1.0 DTD Processor .</summary>
        protected internal readonly XMLDTDProcessor fDTDProcessor;

        //
        // XML 1.1 components
        //
        /// <summary>The XML 1.1 datatype factory. *</summary>
        protected internal DTDDVFactory fXML11DatatypeFactory = null;

        /// <summary>The XML 1.1 document scanner that does namespace binding. *</summary>
        protected internal XML11NSDocumentScannerImpl fXML11NSDocScanner = null;

        /// <summary>The XML 1.1 document scanner that does not do namespace binding. *</summary>
        protected internal XML11DocumentScannerImpl fXML11DocScanner = null;

        /// <summary>The XML 1.1 DTD validator that does namespace binding. *</summary>
        protected internal XML11NSDTDValidator fXML11NSDTDValidator = null;

        /// <summary>The XML 1.1 DTD validator that does not do namespace binding. *</summary>
        protected internal XML11DTDValidator fXML11DTDValidator = null;

        /// <summary>The XML 1.1 DTD scanner. *</summary>
        protected internal XML11DTDScannerImpl fXML11DTDScanner = null;

        /// <summary>The XML 1.1 DTD processor. *</summary>
        protected internal XML11DTDProcessor fXML11DTDProcessor = null;

        //
        // Common components
        //
        /// <summary>Grammar pool.</summary>
        protected internal XMLGrammarPool fGrammarPool;

        /// <summary>Error reporter.</summary>
        protected internal XMLErrorReporter fErrorReporter;

        /// <summary>Entity manager.</summary>
        protected internal XMLEntityManager fEntityManager;

        /// <summary>XML Schema Validator.</summary>
        protected internal XMLSchemaValidatorImpl fSchemaValidator;

        /// <summary>Current scanner</summary>
        protected internal XMLDocumentScanner fCurrentScanner;

        /// <summary>Current Datatype validator factory.</summary>
        protected internal DTDDVFactory fCurrentDVFactory;

        /// <summary>Current DTD scanner.</summary>
        protected internal XMLDTDScanner fCurrentDTDScanner;

        /// <summary>Flag indiciating whether XML11 components have been initialized.</summary>
        private bool f11Initialized = false;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XML11Configuration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public XML11Configuration(SymbolTable symbolTable) : this(symbolTable, null, null)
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
        public XML11Configuration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public XML11Configuration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(parentSettings)
        {


            // create a vector to hold all the components in use
            // XML 1.0 specialized components
            fComponents = new ArrayList();
            // XML 1.1 specialized components
            fXML11Components = new ArrayList();
            // Common components for XML 1.1. and XML 1.0
            fCommonComponents = new ArrayList();

            // create storage for recognized features and properties
            fRecognizedFeatures = new();
            fRecognizedProperties = new();

            // create table for features and properties
            fFeatures = new();
            fProperties = new();

            // add default recognized features
            string[] recognizedFeatures =
            {
                    CONTINUE_AFTER_FATAL_ERROR, LOAD_EXTERNAL_DTD, // from XMLDTDScannerImpl
                    VALIDATION,
                    NAMESPACES,
                    NORMALIZE_DATA, SCHEMA_ELEMENT_DEFAULT, SCHEMA_AUGMENT_PSVI,
                    GENERATE_SYNTHETIC_ANNOTATIONS, VALIDATE_ANNOTATIONS,
                    HONOUR_ALL_SCHEMALOCATIONS, NAMESPACE_GROWTH,
                    TOLERATE_DUPLICATES, IGNORE_XSI_TYPE,
                    ID_IDREF_CHECKING, IDENTITY_CONSTRAINT_CHECKING,
                    UNPARSED_ENTITY_CHECKING, USE_GRAMMAR_POOL_ONLY,
                    TYPE_ALTERNATIVES_CHECKING,
                    CTA_FULL_XPATH_CHECKING,
                    ASSERT_COMMENT_PI_CHECKING,
                    // NOTE: These shouldn't really be here but since the XML Schema
                    //       validator is constructed dynamically, its recognized
                    //       features might not have been set and it would cause a
                    //       not-recognized exception to be thrown. -Ac
                    XMLSCHEMA_VALIDATION, XMLSCHEMA_FULL_CHECKING,
                    EXTERNAL_GENERAL_ENTITIES,
                    EXTERNAL_PARAMETER_ENTITIES,
                    PARSER_SETTINGS,

            };
            AddRecognizedFeatures(recognizedFeatures);
            // set state for default features
            fFeatures[VALIDATION] = false;
            fFeatures[NAMESPACES] = true;
            fFeatures[EXTERNAL_GENERAL_ENTITIES] = true;
            fFeatures[EXTERNAL_PARAMETER_ENTITIES] = true;
            fFeatures[CONTINUE_AFTER_FATAL_ERROR] = false;
            fFeatures[LOAD_EXTERNAL_DTD] = true;
            fFeatures[SCHEMA_ELEMENT_DEFAULT] = true;
            fFeatures[NORMALIZE_DATA] = true;
            fFeatures[SCHEMA_AUGMENT_PSVI] = true;
            fFeatures[GENERATE_SYNTHETIC_ANNOTATIONS] = false;
            fFeatures[VALIDATE_ANNOTATIONS] = false;
            fFeatures[HONOUR_ALL_SCHEMALOCATIONS] = false;
            fFeatures[NAMESPACE_GROWTH] = false;
            fFeatures[TOLERATE_DUPLICATES] = false;
            fFeatures[IGNORE_XSI_TYPE] = false;
            fFeatures[ID_IDREF_CHECKING] = true;
            fFeatures[IDENTITY_CONSTRAINT_CHECKING] = true;
            fFeatures[UNPARSED_ENTITY_CHECKING] = true;
            fFeatures[USE_GRAMMAR_POOL_ONLY] = false;
            fFeatures[PARSER_SETTINGS] = true;
            fFeatures[TYPE_ALTERNATIVES_CHECKING] = true;

            // add default recognized properties
            string[] recognizedProperties =
            {
                    SYMBOL_TABLE,
                    ERROR_HANDLER,
                    ENTITY_RESOLVER,
                    ERROR_REPORTER,
                    ENTITY_MANAGER,
                    DOCUMENT_SCANNER,
                    DTD_SCANNER,
                    DTD_PROCESSOR,
                    DTD_VALIDATOR,
                    DATATYPE_VALIDATOR_FACTORY,
                    VALIDATION_MANAGER,
                    SCHEMA_VALIDATOR,
                    XML_STRING,
                    XMLGRAMMAR_POOL,
                    JAXP_SCHEMA_SOURCE,
                    JAXP_SCHEMA_LANGUAGE,
                    // NOTE: These shouldn't really be here but since the XML Schema
                    //       validator is constructed dynamically, its recognized
                    //       properties might not have been set and it would cause a
                    //       not-recognized exception to be thrown. -Ac
                    SCHEMA_LOCATION,
                    SCHEMA_NONS_LOCATION,
                    LOCALE,
                    ROOT_TYPE_DEF,
                    ROOT_ELEMENT_DECL,
                    SCHEMA_DV_FACTORY,
            };
            AddRecognizedProperties(recognizedProperties);

            if (symbolTable == null) {
                symbolTable = new SymbolTable();
            }
            fSymbolTable = symbolTable;
            fProperties[SYMBOL_TABLE] = fSymbolTable;

            fGrammarPool = grammarPool;
            if (fGrammarPool != null) {
                fProperties[XMLGRAMMAR_POOL] = fGrammarPool;
            }

            fEntityManager = new XMLEntityManager();
            fProperties[ENTITY_MANAGER] = fEntityManager;
            AddCommonComponent(fEntityManager);

            fErrorReporter = new XMLErrorReporter();
            fErrorReporter.SetDocumentLocator(fEntityManager.EntityScanner);
            fProperties[ERROR_REPORTER] = fErrorReporter;
            AddCommonComponent(fErrorReporter);

            fNamespaceScanner = new XMLNSDocumentScannerImpl();
            fProperties[DOCUMENT_SCANNER] = fNamespaceScanner;
            AddComponent((XMLComponent) fNamespaceScanner);

            fDTDScanner = new XMLDTDScannerImpl();
            fProperties[DTD_SCANNER] = fDTDScanner;
            AddComponent((XMLComponent) fDTDScanner);

            fDTDProcessor = new XMLDTDProcessor();
            fProperties[DTD_PROCESSOR] = fDTDProcessor;
            AddComponent(fDTDProcessor);

            fDTDValidator = new XMLNSDTDValidator();
            fProperties[DTD_VALIDATOR] = fDTDValidator;
            AddComponent(fDTDValidator);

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

            // set locale
            try {
                Locale = CultureInfo.CurrentCulture;
            } catch (XNIException) {
                // do nothing
                // REVISIT: What is the right thing to do? -Ac
            }

            fConfigUpdated = false;
        }

        // <init>(SymbolTable,XMLGrammarPool)
        
        //
        // Public methods
        //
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

        // setDocumentHandler(XMLDocumentHandler)
        /// <summary>Returns the registered document handler.</summary>
        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return fDocumentHandler;
            }
            // <summary>
            // Sets the document handler on the last component in the pipeline
            // to receive information about the document.
            // </summary>
            // <param name="documentHandler">The document handler.</param>
            set
            {
                fDocumentHandler = value;
                if (fLastComponent != null) {
                    fLastComponent.DocumentHandler = fDocumentHandler;
                    if (fDocumentHandler !=null){
                        fDocumentHandler.DocumentSource = fLastComponent;
                    }
                }
            }
        }

        // setDTDHandler(XMLDTDHandler)
        /// <summary>Returns the registered DTD handler.</summary>
        public virtual XMLDTDHandler DTDHandler
        {
            get
            {
                return fDTDHandler;
            }
            // <summary>Sets the DTD handler.</summary>
            // <param name="dtdHandler">The DTD handler.</param>
            set
            {
                fDTDHandler = value;
            }
        }

        // setDTDContentModelHandler(XMLDTDContentModelHandler)
        /// <summary>Returns the registered DTD content model handler.</summary>
        public virtual XMLDTDContentModelHandler DTDContentModelHandler
        {
            get
            {
                return fDTDContentModelHandler;
            }
            // <summary>Sets the DTD content model handler.</summary>
            // <param name="handler">The DTD content model handler.</param>
            set
            {
                fDTDContentModelHandler = value;
            }
        }

        // setEntityResolver(XMLEntityResolver)
        /// <summary>Return the current entity resolver.</summary>
        /// <returns>
        /// The current entity resolver, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetEntityResolver"/>
        public virtual XMLEntityResolver EntityResolver
        {
            get
            {
                return (XMLEntityResolver)fProperties[ENTITY_RESOLVER];
            }
            // <summary>
            // Sets the resolver used to resolve external entities. The EntityResolver
            // interface supports resolution of public and system identifiers.
            // </summary>
            // <param name="resolver">
            // The new entity resolver. Passing a null value will
            //                 uninstall the currently installed resolver.
            // </param>
            set
            {
                fProperties[ENTITY_RESOLVER] = value;
            }
        }

        // setErrorHandler(XMLErrorHandler)
        /// <summary>Return the current error handler.</summary>
        /// <returns>
        /// The current error handler, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public virtual XMLErrorHandler ErrorHandler
        {
            get
            {
                // REVISIT: Should this be a property?
                return (XMLErrorHandler)fProperties[ERROR_HANDLER];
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
            // <exception cref="NullReferenceException">
            // If the handler
            //            argument is null.
            // </exception>
            // <seealso cref="ErrorHandler"/>
            set
            {
                fProperties[ERROR_HANDLER] = value;
            }
        }

        // getErrorHandler():XMLErrorHandler
        /// <summary>
        /// If the application decides to terminate parsing before the xml document
        /// is fully parsed, the application should call this method to free any
        /// resource allocated during parsing. For example, close all opened streams.
        /// </summary>
        public virtual void Cleanup()
        {
            fEntityManager.CloseReaders();
        }

        /// <summary>Parses the specified input source.</summary>
        /// <param name="source">The input source.</param>
        /// <exception cref="XNIException">Throws exception on XNI error.</exception>
        /// <exception cref="IOException">Throws exception on i/o error.</exception>
        public virtual void Parse(XMLInputSource source)
        {

            if (fParseInProgress) {
                // REVISIT - need to add new error message
                throw new XNIException("FWK005 parse may not be called while parsing.");
            }
            fParseInProgress = true;

            try {
                SetInputSource(source);
                Parse(true);
            } catch (XNIException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            } catch (IOException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            } catch (Exception ex) {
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
        public virtual bool Parse(bool complete)
        {
            //
            // reset and configure pipeline and set InputSource.
            if (fInputSource != null) {
                try {
                    fValidationManager.Reset();
                    fVersionDetector.Reset(this);
                    ResetCommon();

                    short version = fVersionDetector.DetermineDocVersion(fInputSource);
                    // XML 1.0
                    if (version == Constants.XML_VERSION_1_0) {
                        ConfigurePipeline();
                        Reset();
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
                } catch (XNIException ex) {
                    if (PRINT_EXCEPTION_STACK_TRACE)
                        ex.PrintStackTrace();
                    throw;
                } catch (IOException ex) {
                    if (PRINT_EXCEPTION_STACK_TRACE)
                        ex.PrintStackTrace();
                    throw;
                } catch (Exception ex) {
                    if (PRINT_EXCEPTION_STACK_TRACE)
                        ex.PrintStackTrace();
                    throw;
                }
                // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
            }

            try {
                return fCurrentScanner.ScanDocument(complete);
            } catch (XNIException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            } catch (IOException ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            } catch (Exception ex) {
                if (PRINT_EXCEPTION_STACK_TRACE)
                    ex.PrintStackTrace();
                throw;
            }
            // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
        }

        // parse(boolean):boolean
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
            if (featureId.Equals(PARSER_SETTINGS, StringComparison.Ordinal)){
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
            int count = fComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fComponents[i];
                c.SetFeature(featureId, state);
            }
            // forward it to common components
            count = fCommonComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fCommonComponents[i];
                c.SetFeature(featureId, state);
            }

            // forward to every XML 1.1 component
            count = fXML11Components.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fXML11Components[i];
                try{
                    c.SetFeature(featureId, state);
                }
                catch (Exception){
                    // no op
                }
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
            int count = fComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fComponents[i];
                c.SetProperty(propertyId, value);
            }
            // forward it to every common Component
            count = fCommonComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fCommonComponents[i];
                c.SetProperty(propertyId, value);
            }
            // forward it to every XML 1.1 component
            count = fXML11Components.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fXML11Components[i];
                try{
                    c.SetProperty(propertyId, value);
                }
                catch (Exception){
                    // ignore it
                }
            }

            // store value if noone "objects"
            base.SetProperty(propertyId, value);
        }

        // setProperty(String,Object)
        /// <summary>Returns the locale.</summary>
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

        // getLocale():Locale
        /// <summary>reset all XML 1.0 components before parsing and namespace context</summary>
        protected internal virtual void Reset()
        {
            int count = fComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fComponents[i];
                c.Reset(this);
            }
        }

        // reset()
        /// <summary>reset all common components before parsing</summary>
        protected internal virtual void ResetCommon()
        {
            // reset common components
            int count = fCommonComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fCommonComponents[i];
                c.Reset(this);
            }
        }

        // resetCommon()
        /// <summary>reset all components before parsing and namespace context</summary>
        protected internal virtual void ResetXML11()
        {
            // reset every component
            int count = fXML11Components.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fXML11Components[i];
                c.Reset(this);
            }
        }

        // resetXML11()
        /// <summary>
        /// Configures the XML 1.1 pipeline.
        ///  Note: this method also resets the new XML11 components.
        /// </summary>
        protected internal virtual void ConfigureXML11Pipeline()
        {
            if (fCurrentDVFactory != fXML11DatatypeFactory) {
                fCurrentDVFactory = fXML11DatatypeFactory;
                SetProperty(DATATYPE_VALIDATOR_FACTORY, fCurrentDVFactory);
            }
            if (fCurrentDTDScanner != fXML11DTDScanner) {
                fCurrentDTDScanner = fXML11DTDScanner;
                SetProperty(DTD_SCANNER, fCurrentDTDScanner);
                SetProperty(DTD_PROCESSOR, fXML11DTDProcessor);
            }

            fXML11DTDScanner.DTDHandler = fXML11DTDProcessor;
            fXML11DTDProcessor.DTDSource = fXML11DTDScanner;
            fXML11DTDProcessor.DTDHandler = fDTDHandler;
            if (fDTDHandler != null) {
                fDTDHandler.DTDSource = fXML11DTDProcessor;
            }

            fXML11DTDScanner.DTDContentModelHandler = fXML11DTDProcessor;
            fXML11DTDProcessor.DTDContentModelSource = fXML11DTDScanner;
            fXML11DTDProcessor.DTDContentModelHandler = fDTDContentModelHandler;
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.DTDContentModelSource = fXML11DTDProcessor;
            }

            // setup XML 1.1 document pipeline
            if (true.Equals(fFeatures[NAMESPACES])) {
                if (fCurrentScanner != fXML11NSDocScanner) {
                    fCurrentScanner = fXML11NSDocScanner;
                    SetProperty(DOCUMENT_SCANNER, fXML11NSDocScanner);
                    SetProperty(DTD_VALIDATOR, fXML11NSDTDValidator);
                }

                fXML11NSDocScanner.SetDTDValidator(fXML11NSDTDValidator);
                fXML11NSDocScanner.DocumentHandler = fXML11NSDTDValidator;
                fXML11NSDTDValidator.DocumentSource = fXML11NSDocScanner;
                fXML11NSDTDValidator.DocumentHandler = fDocumentHandler;

                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fXML11NSDTDValidator;
                }
                fLastComponent = fXML11NSDTDValidator;

            } else {
                // create components
                  if (fXML11DocScanner == null) {
                        // non namespace document pipeline
                        fXML11DocScanner = new XML11DocumentScannerImpl();
                        AddXML11Component(fXML11DocScanner);
                        fXML11DTDValidator = new XML11DTDValidator();
                        AddXML11Component(fXML11DTDValidator);
                  }
                if (fCurrentScanner != fXML11DocScanner) {
                    fCurrentScanner = fXML11DocScanner;
                    SetProperty(DOCUMENT_SCANNER, fXML11DocScanner);
                    SetProperty(DTD_VALIDATOR, fXML11DTDValidator);
                }
                fXML11DocScanner.DocumentHandler = fXML11DTDValidator;
                fXML11DTDValidator.DocumentSource = fXML11DocScanner;
                fXML11DTDValidator.DocumentHandler = fDocumentHandler;

                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fXML11DTDValidator;
                }
                fLastComponent = fXML11DTDValidator;
            }

            // setup document pipeline
            if (true.Equals(fFeatures[XMLSCHEMA_VALIDATION])) {
                // If schema validator was not in the pipeline insert it.
                if (fSchemaValidator == null) {
                    fSchemaValidator = new XMLSchemaValidatorImpl();
                    // add schema component
                    SetProperty(SCHEMA_VALIDATOR, fSchemaValidator);
                    AddCommonComponent(fSchemaValidator);
                    fSchemaValidator.Reset(this);
                    // add schema message formatter
                    if (fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                        XSMessageFormatter xmft = new XSMessageFormatter();
                        fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, xmft);
                    }
                }

                fLastComponent.DocumentHandler = fSchemaValidator;
                fSchemaValidator.DocumentSource = fLastComponent;
                fSchemaValidator.DocumentHandler = fDocumentHandler;
                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fSchemaValidator;
                }
                fLastComponent = fSchemaValidator;
            }
        }

        // configureXML11Pipeline()
        /// <summary>Configures the pipeline.</summary>
        protected internal virtual void ConfigurePipeline()
        {
            if (fCurrentDVFactory != fDatatypeValidatorFactory) {
                fCurrentDVFactory = fDatatypeValidatorFactory;
                // use XML 1.0 datatype library
                SetProperty(DATATYPE_VALIDATOR_FACTORY, fCurrentDVFactory);
            }

            // setup DTD pipeline
            if (fCurrentDTDScanner != fDTDScanner) {
                fCurrentDTDScanner = fDTDScanner;
                SetProperty(DTD_SCANNER, fCurrentDTDScanner);
                SetProperty(DTD_PROCESSOR, fDTDProcessor);
            }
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

            // setup document pipeline
            if (true.Equals(fFeatures[NAMESPACES])) {
                if (fCurrentScanner != fNamespaceScanner) {
                    fCurrentScanner = fNamespaceScanner;
                    SetProperty(DOCUMENT_SCANNER, fNamespaceScanner);
                    SetProperty(DTD_VALIDATOR, fDTDValidator);
                }
                fNamespaceScanner.SetDTDValidator(fDTDValidator);
                fNamespaceScanner.DocumentHandler = fDTDValidator;
                fDTDValidator.DocumentSource = fNamespaceScanner;
                fDTDValidator.DocumentHandler = fDocumentHandler;
                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fDTDValidator;
                }
                fLastComponent = fDTDValidator;
            } else {
                // create components
                if (fNonNSScanner == null) {
                    fNonNSScanner = new XMLDocumentScannerImpl();
                    fNonNSDTDValidator = new XMLDTDValidator();
                    // add components
                    AddComponent((XMLComponent) fNonNSScanner);
                    AddComponent((XMLComponent) fNonNSDTDValidator);
                }
                if (fCurrentScanner != fNonNSScanner) {
                    fCurrentScanner = fNonNSScanner;
                    SetProperty(DOCUMENT_SCANNER, fNonNSScanner);
                    SetProperty(DTD_VALIDATOR, fNonNSDTDValidator);
                }

                fNonNSScanner.DocumentHandler = fNonNSDTDValidator;
                fNonNSDTDValidator.DocumentSource = fNonNSScanner;
                fNonNSDTDValidator.DocumentHandler = fDocumentHandler;
                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fNonNSDTDValidator;
                }
                fLastComponent = fNonNSDTDValidator;
            }

            // add XML Schema validator if needed
            if (true.Equals(fFeatures[XMLSCHEMA_VALIDATION])) {
                // If schema validator was not in the pipeline insert it.
                if (fSchemaValidator == null) {
                    fSchemaValidator = new XMLSchemaValidatorImpl();
                    // add schema component
                    SetProperty(SCHEMA_VALIDATOR, fSchemaValidator);
                    AddCommonComponent(fSchemaValidator);
                    fSchemaValidator.Reset(this);
                    // add schema message formatter
                    if (fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                        XSMessageFormatter xmft = new XSMessageFormatter();
                        fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, xmft);
                    }

                }
                fLastComponent.DocumentHandler = fSchemaValidator;
                fSchemaValidator.DocumentSource = fLastComponent;
                fSchemaValidator.DocumentHandler = fDocumentHandler;
                if (fDocumentHandler != null) {
                    fDocumentHandler.DocumentSource = fSchemaValidator;
                }
                fLastComponent = fSchemaValidator;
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

                //
                // http://apache.org/xml/features/validation/schema
                //   Lets the user turn Schema validation support on/off.
                //
                if (suffixLength == Constants.SCHEMA_VALIDATION_FEATURE.Length &&
                    featureId.EndsWith(Constants.SCHEMA_VALIDATION_FEATURE, StringComparison.Ordinal)) {
                    return;
                }
                // activate full schema checking
                if (suffixLength == Constants.SCHEMA_FULL_CHECKING.Length &&
                    featureId.EndsWith(Constants.SCHEMA_FULL_CHECKING, StringComparison.Ordinal)) {
                    return;
                }
                // Feature identifier: expose schema normalized value
                //  http://apache.org/xml/features/validation/schema/normalized-value
                if (suffixLength == Constants.SCHEMA_NORMALIZED_VALUE.Length &&
                    featureId.EndsWith(Constants.SCHEMA_NORMALIZED_VALUE, StringComparison.Ordinal)) {
                    return;
                }
                // Feature identifier: send element default value via characters()
                // http://apache.org/xml/features/validation/schema/element-default
                if (suffixLength == Constants.SCHEMA_ELEMENT_DEFAULT.Length &&
                    featureId.EndsWith(Constants.SCHEMA_ELEMENT_DEFAULT, StringComparison.Ordinal)) {
                    return;
                }

                // special performance feature: only component manager is allowed to set it.
                if (suffixLength == Constants.PARSER_SETTINGS.Length &&
                    featureId.EndsWith(Constants.PARSER_SETTINGS, StringComparison.Ordinal)) {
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
                if (suffixLength == Constants.SCHEMA_LOCATION.Length &&
                    propertyId.EndsWith(Constants.SCHEMA_LOCATION, StringComparison.Ordinal)) {
                    return;
                }
                if (suffixLength == Constants.SCHEMA_NONS_LOCATION.Length &&
                    propertyId.EndsWith(Constants.SCHEMA_NONS_LOCATION, StringComparison.Ordinal)) {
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

            // special cases
            if (propertyId.StartsWith(Constants.SAX_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.SAX_PROPERTY_PREFIX.Length;

                //
                // http://xml.org/sax/properties/xml-string
                // Value type: String
                // Access: read-only
                //   Get the literal string of characters associated with the
                //   current event.  If the parser recognises and supports this
                //   property but is not currently parsing text, it should return
                //   null (this is a good way to check for availability before the
                //   parse begins).
                //
                if (suffixLength == Constants.XML_STRING_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.XML_STRING_PROPERTY, StringComparison.Ordinal)) {
                    // REVISIT - we should probably ask xml-dev for a precise
                    // definition of what this is actually supposed to return, and
                    // in exactly which circumstances.
                    short type = XMLConfigurationException.NOT_SUPPORTED;
                    throw new XMLConfigurationException(type, propertyId);
                }
            }

            //
            // Not recognized
            //

            base.CheckProperty(propertyId);
        }

        // checkProperty(String)
        /// <summary>
        /// Adds a component to the parser configuration. This method will
        /// also add all of the component's recognized features and properties
        /// to the list of default recognized features and properties.
        /// </summary>
        /// <param name="component">The component to add.</param>
        protected internal virtual void AddComponent(XMLComponent component)
        {

            // don't add a component more than once
            if (fComponents.Contains(component)) {
                return;
            }
            fComponents.Add(component);
            AddRecognizedParamsAndSetDefaults(component);
        }

        // addComponent(XMLComponent)
        /// <summary>
        /// Adds common component to the parser configuration. This method will
        /// also add all of the component's recognized features and properties
        /// to the list of default recognized features and properties.
        /// </summary>
        /// <param name="component">The component to add.</param>
        protected internal virtual void AddCommonComponent(XMLComponent component)
        {

            // don't add a component more than once
            if (fCommonComponents.Contains(component)) {
                return;
            }
            fCommonComponents.Add(component);
            AddRecognizedParamsAndSetDefaults(component);
        }

        // addCommonComponent(XMLComponent)
        /// <summary>
        /// Adds an XML 1.1 component to the parser configuration. This method will
        /// also add all of the component's recognized features and properties
        /// to the list of default recognized features and properties.
        /// </summary>
        /// <param name="component">The component to add.</param>
        protected internal virtual void AddXML11Component(XMLComponent component)
        {

            // don't add a component more than once
            if (fXML11Components.Contains(component)) {
                return;
            }
            fXML11Components.Add(component);
            AddRecognizedParamsAndSetDefaults(component);
        }

        // addXML11Component(XMLComponent)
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
        protected internal virtual void AddRecognizedParamsAndSetDefaults(XMLComponent component)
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

        private void InitXML11Components()
        {
            if (!f11Initialized) {

                // create datatype factory
                fXML11DatatypeFactory = DTDDVFactory.GetInstance(XML11_DATATYPE_VALIDATOR_FACTORY);

                // setup XML 1.1 DTD pipeline
                fXML11DTDScanner = new XML11DTDScannerImpl();
                AddXML11Component(fXML11DTDScanner);
                fXML11DTDProcessor = new XML11DTDProcessor();
                AddXML11Component(fXML11DTDProcessor);

                // setup XML 1.1. document pipeline - namespace aware
                fXML11NSDocScanner = new XML11NSDocumentScannerImpl();
                AddXML11Component(fXML11NSDocScanner);
                fXML11NSDTDValidator = new XML11NSDTDValidator();
                AddXML11Component(fXML11NSDTDValidator);

                f11Initialized = true;
            }
        }

        /// <summary>
        /// Returns the state of a feature. This method calls getFeature()
        /// on ParserConfigurationSettings, bypassing getFeature() on this
        /// class.
        /// </summary>
        internal virtual bool GetFeature0(string featureId)
        {
            return base.GetFeature(featureId);
        }
    }
}
