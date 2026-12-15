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
// (org/apache/xerces/dom/DOMConfigurationImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>Xerces implementation of DOMConfiguration that maintains a table of recognized parameters.</summary>
    public class DOMConfigurationImpl : ParserConfigurationSettings, XMLParserConfiguration, DOMConfiguration
    {
        //
        // Constants
        //
        protected internal const string XML11_DATATYPE_VALIDATOR_FACTORY = "org.apache.xerces.impl.dv.dtd.XML11DTDDVFactoryImpl";

        // feature identifiers
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string XERCES_VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: namespaces.</summary>
        protected internal static readonly string XERCES_NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        protected internal static readonly string SCHEMA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        protected internal static readonly string SCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_FULL_CHECKING;

        protected internal static readonly string DYNAMIC_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.DYNAMIC_VALIDATION_FEATURE;

        protected internal static readonly string NORMALIZE_DATA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_NORMALIZED_VALUE;

        /// <summary>Feature identifier: send element default value via characters()</summary>
        protected internal static readonly string SCHEMA_ELEMENT_DEFAULT = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_ELEMENT_DEFAULT;

        /// <summary>sending psvi in the pipeline</summary>
        protected internal static readonly string SEND_PSVI = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_AUGMENT_PSVI;

        /// <summary>Feature: generate synthetic annotations</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: validate annotations</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.VALIDATE_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: honour all schemaLocations</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMALOCATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.HONOUR_ALL_SCHEMALOCATIONS_FEATURE;

        /// <summary>Feature identifier: use grammar pool only</summary>
        protected internal static readonly string USE_GRAMMAR_POOL_ONLY = Constants.XERCES_FEATURE_PREFIX + Constants.USE_GRAMMAR_POOL_ONLY_FEATURE;

        /// <summary>Feature identifier: load external DTD.</summary>
        protected internal static readonly string DISALLOW_DOCTYPE_DECL_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.DISALLOW_DOCTYPE_DECL_FEATURE;

        /// <summary>Feature identifier: balance syntax trees.</summary>
        protected internal static readonly string BALANCE_SYNTAX_TREES = Constants.XERCES_FEATURE_PREFIX + Constants.BALANCE_SYNTAX_TREES;

        /// <summary>Feature identifier: warn on duplicate attribute definition.</summary>
        protected internal static readonly string WARN_ON_DUPLICATE_ATTDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_DUPLICATE_ATTDEF_FEATURE;

        /// <summary>Feature identifier: namespace growth</summary>
        protected internal static readonly string NAMESPACE_GROWTH = Constants.XERCES_FEATURE_PREFIX + Constants.NAMESPACE_GROWTH_FEATURE;

        protected internal static readonly string TOLERATE_DUPLICATES = Constants.XERCES_FEATURE_PREFIX + Constants.TOLERATE_DUPLICATES_FEATURE;

        // property identifiers
        /// <summary>Property identifier: entity manager.</summary>
        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: xml string.</summary>
        protected internal static readonly string XML_STRING = Constants.SAX_PROPERTY_PREFIX + Constants.XML_STRING_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property id: Grammar pool.</summary>
        protected internal static readonly string GRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>property identifier: security manager.</summary>
        protected internal static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: JAXP schema language / DOM schema-type.</summary>
        protected internal static readonly string JAXP_SCHEMA_LANGUAGE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE;

        /// <summary>Property identifier: JAXP schema source/ DOM schema-location.</summary>
        protected internal static readonly string JAXP_SCHEMA_SOURCE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE;

        /// <summary>Property identifier: DTD validator.</summary>
        protected internal static readonly string DTD_VALIDATOR_PROPERTY = Constants.XERCES_PROPERTY_PREFIX + Constants.DTD_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: datatype validator factory.</summary>
        protected internal static readonly string DTD_VALIDATOR_FACTORY_PROPERTY = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_VALIDATOR_FACTORY_PROPERTY;

        protected internal static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: schema location.</summary>
        protected internal static readonly string SCHEMA_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_LOCATION;

        /// <summary>Property identifier: no namespace schema location.</summary>
        protected internal static readonly string SCHEMA_NONS_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_NONS_LOCATION;

        /// <summary>Property identifier: Schema DV Factory</summary>
        protected internal static readonly string SCHEMA_DV_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_DV_FACTORY_PROPERTY;

        //
        // Data
        //
        internal XMLDocumentHandler fDocumentHandler;

        /// <summary>Normalization features</summary>
        protected internal short features = 0;

        protected internal const short NAMESPACES = 0x1<<0;

        protected internal const short DTNORMALIZATION = 0x1<<1;

        protected internal const short ENTITIES = 0x1<<2;

        protected internal const short CDATA = 0x1<<3;

        protected internal const short SPLITCDATA = 0x1<<4;

        protected internal const short COMMENTS = 0x1<<5;

        protected internal const short VALIDATE = 0x1<<6;

        protected internal const short PSVI = 0x1<<7;

        protected internal const short WELLFORMED = 0x1<<8;

        protected internal const short NSDECL = 0x1<<9;

        protected internal const short INFOSET_TRUE_PARAMS = NAMESPACES | COMMENTS | WELLFORMED | NSDECL;

        protected internal const short INFOSET_FALSE_PARAMS = ENTITIES | DTNORMALIZATION | CDATA;

        protected internal const short INFOSET_MASK = INFOSET_TRUE_PARAMS | INFOSET_FALSE_PARAMS;

        // components
        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>Components.</summary>
        /// <seealso cref="XMLComponent"/>
        protected internal ArrayList fComponents;

        protected internal ValidationManager fValidationManager;

        /// <summary>Locale.</summary>
        protected internal CultureInfo fLocale;

        /// <summary>Error reporter</summary>
        protected internal XMLErrorReporter fErrorReporter;

        protected internal readonly DOMErrorHandlerWrapper fErrorHandlerWrapper = new DOMErrorHandlerWrapper();

        /// <summary>Current Datatype validator factory.</summary>
        protected internal DTDDVFactory fCurrentDVFactory;

        /// <summary>The XML 1.0 Datatype validator factory.</summary>
        protected internal DTDDVFactory fDatatypeValidatorFactory;

        /// <summary>The XML 1.1 Datatype validator factory. *</summary>
        protected internal DTDDVFactory fXML11DatatypeFactory;

        // private data
        private string fSchemaLocation = null;

        private DOMStringList fRecognizedParameters;

        //
        // Constructors
        //
        /// <summary>Default Constructor.</summary>
        protected internal DOMConfigurationImpl() : this(null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        protected internal DOMConfigurationImpl(SymbolTable symbolTable) : this(symbolTable, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table
        /// and parent settings.
        /// </summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        /// <param name="parentSettings">The parent settings.</param>
        protected internal DOMConfigurationImpl(SymbolTable symbolTable, XMLComponentManager parentSettings) : base(parentSettings)
        {


            // create storage for recognized features and properties
            fRecognizedFeatures = new ArrayList();
            fRecognizedProperties = new ArrayList();

            // create table for features and properties
            fFeatures = new Hashtable();
            fProperties = new Hashtable();

            // add default recognized features
            string[] recognizedFeatures = {
                XERCES_VALIDATION,
                XERCES_NAMESPACES,
                SCHEMA,
                SCHEMA_FULL_CHECKING,
                DYNAMIC_VALIDATION,
                NORMALIZE_DATA,
                SCHEMA_ELEMENT_DEFAULT,
                SEND_PSVI,
                GENERATE_SYNTHETIC_ANNOTATIONS,
                VALIDATE_ANNOTATIONS,
                HONOUR_ALL_SCHEMALOCATIONS,
                USE_GRAMMAR_POOL_ONLY,
                DISALLOW_DOCTYPE_DECL_FEATURE,
                BALANCE_SYNTAX_TREES,
                WARN_ON_DUPLICATE_ATTDEF,
                PARSER_SETTINGS,
                NAMESPACE_GROWTH,
                TOLERATE_DUPLICATES
            };
            AddRecognizedFeatures(recognizedFeatures);

            // set state for default features
            SetFeature(XERCES_VALIDATION, false);
            SetFeature(SCHEMA, false);
            SetFeature(SCHEMA_FULL_CHECKING, false);
            SetFeature(DYNAMIC_VALIDATION, false);
            SetFeature(NORMALIZE_DATA, false);
            SetFeature(SCHEMA_ELEMENT_DEFAULT, false);
            SetFeature(XERCES_NAMESPACES, true);
            SetFeature(SEND_PSVI, true);
            SetFeature(GENERATE_SYNTHETIC_ANNOTATIONS, false);
            SetFeature(VALIDATE_ANNOTATIONS, false);
            SetFeature(HONOUR_ALL_SCHEMALOCATIONS, false);
            SetFeature(USE_GRAMMAR_POOL_ONLY, false);
            SetFeature(DISALLOW_DOCTYPE_DECL_FEATURE, false);
            SetFeature(BALANCE_SYNTAX_TREES, false);
            SetFeature(WARN_ON_DUPLICATE_ATTDEF, false);
            SetFeature(PARSER_SETTINGS, true);
            SetFeature(NAMESPACE_GROWTH, false);
            SetFeature(TOLERATE_DUPLICATES, false);

            // add default recognized properties
            string[] recognizedProperties = {
                XML_STRING,
                SYMBOL_TABLE,
                ERROR_HANDLER,
                ENTITY_RESOLVER,
                ERROR_REPORTER,
                ENTITY_MANAGER,
                VALIDATION_MANAGER,
                GRAMMAR_POOL,
                SECURITY_MANAGER,
                JAXP_SCHEMA_SOURCE,
                JAXP_SCHEMA_LANGUAGE,
                SCHEMA_LOCATION,
                SCHEMA_NONS_LOCATION,
                DTD_VALIDATOR_PROPERTY,
                DTD_VALIDATOR_FACTORY_PROPERTY,
                SCHEMA_DV_FACTORY
            };
            AddRecognizedProperties(recognizedProperties);

            // set default values for normalization features
            features |= NAMESPACES;
            features |= ENTITIES;
            features |= COMMENTS;
            features |= CDATA;
            features |= SPLITCDATA;
            features |= WELLFORMED;
            features |= NSDECL;

            if (symbolTable == null) {
                symbolTable = new SymbolTable();
            }
            fSymbolTable = symbolTable;

            fComponents = new ArrayList();

            SetProperty(SYMBOL_TABLE, fSymbolTable);
            fErrorReporter = new XMLErrorReporter();
            SetProperty(ERROR_REPORTER, fErrorReporter);
            AddComponent(fErrorReporter);

            fDatatypeValidatorFactory = DTDDVFactory.GetInstance();
            fXML11DatatypeFactory = DTDDVFactory.GetInstance(XML11_DATATYPE_VALIDATOR_FACTORY);
            fCurrentDVFactory = fDatatypeValidatorFactory;
            SetProperty(DTD_VALIDATOR_FACTORY_PROPERTY, fCurrentDVFactory);

            XMLEntityManager manager =  new XMLEntityManager();
            SetProperty(ENTITY_MANAGER, manager);
            AddComponent(manager);

            fValidationManager = CreateValidationManager();
            SetProperty(VALIDATION_MANAGER, fValidationManager);


            // add message formatters
            if (fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                XMLMessageFormatter xmft = new XMLMessageFormatter();
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, xmft);
                fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XMLNS_DOMAIN, xmft);
            }

            // REVISIT: try to include XML Schema formatter.
            //          This is a hack to allow DTD configuration to be build.
            //
            if (fErrorReporter.GetMessageFormatter("http://www.w3.org/TR/xml-schema-1") == null) {
                MessageFormatter xmft = null;
                try {
                   xmft = (MessageFormatter)(
                        ObjectFactory.NewInstance("org.apache.xerces.impl.xs.XSMessageFormatter",
                        ObjectFactory.FindClassLoader(), true));
                } catch (Exception){
                }

                 if (xmft !=  null) {
                     fErrorReporter.PutMessageFormatter("http://www.w3.org/TR/xml-schema-1", xmft);
                 }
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

        // <init>(SymbolTable)
        
        
        //
        // XMLParserConfiguration methods
        //
        /// <summary>
        /// Parse an XML document.
        ///
        /// The parser can use this method to instruct this configuration
        /// to begin parsing an XML document from any valid input source
        /// (a character stream, a byte stream, or a URI).
        ///
        /// Parsers may not invoke this method while a parse is in progress.
        /// Once a parse is complete, the parser may then parse another XML
        /// document.
        ///
        /// This method is synchronous: it will not return until parsing
        /// has ended.  If a client application wants to terminate
        /// parsing early, it should throw an exception.
        /// </summary>
        /// <param name="inputSource">
        /// The input source for the top-level of the
        ///                    XML document.
        /// </param>
        /// <exception cref="XNIException">
        /// Any XNI exception, possibly wrapping
        ///                         another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser, possibly
        ///                         from a byte stream or character stream
        ///                         supplied by the parser.
        /// </exception>
        public virtual void Parse(XMLInputSource inputSource)
        {
            // no-op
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
            }
        }

        // setDTDHandler(XMLDTDHandler)
        /// <summary>Returns the registered DTD handler.</summary>
        public virtual XMLDTDHandler DTDHandler
        {
            get
            {
                return null;
            }
            // <summary>Sets the DTD handler.</summary>
            // <param name="dtdHandler">The DTD handler.</param>
            set
            {
                //no-op
            }
        }

        // setDTDContentModelHandler(XMLDTDContentModelHandler)
        /// <summary>Returns the registered DTD content model handler.</summary>
        public virtual XMLDTDContentModelHandler DTDContentModelHandler
        {
            get
            {
                return null;
            }
            // <summary>Sets the DTD content model handler.</summary>
            // <param name="handler">The DTD content model handler.</param>
            set
            {
                //no-op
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
                if (value != null) {
                    fProperties[ERROR_HANDLER] = value;
                }
            }
        }

        // getErrorHandler():XMLErrorHandler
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
            if (featureId.Equals(PARSER_SETTINGS, StringComparison.Ordinal)) {
                return true;
            }
            return base.GetFeature(featureId);
        }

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

            // save state if noone "objects"
            base.SetFeature(featureId, state);
        }

        // setFeature(String,boolean)
        /// <summary>setProperty</summary>
        /// <param name="propertyId"></param>
        /// <param name="value"></param>
        public override void SetProperty(string propertyId, object value)
        {

            // store value if noone "objects"
            base.SetProperty(propertyId, value);
        }

        // setLocale(Locale)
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
        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// setParameter
        /// </summary>
        public virtual void SetParameter(string name, object value)
        {
            bool found = true;

            // REVISIT: Recognizes DOM L3 default features only.
            //          Does not yet recognize Xerces features.
            if(value is bool){
                bool state = ((bool?)value).Value;

                if (name.EqualsIgnoreCase(Constants.DOM_COMMENTS)) {
                    features = (short) (state ? features | COMMENTS : features & ~COMMENTS);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)) {
                    SetFeature(NORMALIZE_DATA, state);
                    features =
                        (short) (state ? features | DTNORMALIZATION : features & ~DTNORMALIZATION);
                    if (state) {
                        features = (short) (features | VALIDATE);
                    }
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)) {
                    features = (short) (state ? features | NAMESPACES : features & ~NAMESPACES);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)) {
                    features = (short) (state ? features | CDATA : features & ~CDATA);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_ENTITIES)) {
                    features = (short) (state ? features | ENTITIES : features & ~ENTITIES);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_SPLIT_CDATA)) {
                    features = (short) (state ? features | SPLITCDATA : features & ~SPLITCDATA);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_VALIDATE)) {
                    features = (short) (state ? features | VALIDATE : features & ~VALIDATE);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)) {
                    features = (short) (state ? features | WELLFORMED : features & ~WELLFORMED );
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)) {
                    features = (short) (state ? features | NSDECL : features & ~NSDECL);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_INFOSET)) {
                    // Setting to false has no effect.
                    if (state) {
                        features = (short) (features | INFOSET_TRUE_PARAMS);
                        features = (short) (features & ~INFOSET_FALSE_PARAMS);
                        SetFeature(NORMALIZE_DATA, false);
                    }
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)
                        || name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)
                        || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                        || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION)
                        ) {
                    if (state) { // true is not supported
                        throw NewFeatureNotSupportedError(name);
                    }
                }
                else if ( name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)) {
                    if (!state) { // false is not supported
                        throw NewFeatureNotSupportedError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(SEND_PSVI) ){
                    // REVISIT: turning augmentation of PSVI is not support,
                    // because in this case we won't be able to retrieve element
                    // default value.
                    if (!state) { // false is not supported
                        throw NewFeatureNotSupportedError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_PSVI)){
                      features = (short) (state ? features | PSVI : features & ~PSVI);
                }
                else {
                    found = false;
                    /*
                    String msg =
                        DOMMessageFormatter.formatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "FEATURE_NOT_FOUND",
                            new Object[] { name });
                    throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
                    */
                }

            }

            if (!found || !(value is bool))  { // set properties
                found = true;

                if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                    if (value is DOMErrorHandler || value == null) {
                        fErrorHandlerWrapper.ErrorHandler = (DOMErrorHandler)value;
                        ErrorHandler = fErrorHandlerWrapper;
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)) {
                    if (value is LSResourceResolver || value == null) {
                        try {
                            EntityResolver = new DOMEntityResolverWrapper((LSResourceResolver) value);
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)) {
                    if (value is string || value == null) {
                        try {
                            if (value == null) {
                                fSchemaLocation = null;
                                SetProperty(
                                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE,
                                    null);
                            }
                            else {
                                fSchemaLocation = (string) value;
                                // map DOM schema-location to JAXP schemaSource property
                                // tokenize location string
                                StringTokenizer t = new StringTokenizer(fSchemaLocation, " \n\t\r");
                                if (t.HasMoreTokens()) {
                                    List<string> locations = new();
                                    locations.Add(t.NextToken());
                                    while (t.HasMoreTokens()) {
                                        locations.Add(t.NextToken());
                                    }
                                    SetProperty(
                                        Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE,
                                        locations.ToArray());
                                }
                                else {
                                    SetProperty(
                                        Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE,
                                        new string [] {(string) value});
                                }
                            }
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)) {
                    if (value is string || value == null) {
                        try {
                            if (value == null) {
                                SetProperty(
                                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE,
                                    null);
                            }
                            else if (value.Equals(Constants.NS_XMLSCHEMA)) {
                                // REVISIT: when add support to DTD validation
                                SetProperty(
                                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE,
                                    Constants.NS_XMLSCHEMA);
                            }
                            else if (value.Equals(Constants.NS_DTD)) {
                                // Added support for revalidation against DTDs
                                SetProperty(Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE,
                                        Constants.NS_DTD);
                            }
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(ENTITY_RESOLVER)) {
                    if (value is XMLEntityResolver || value == null) {
                        try {
                            EntityResolver = (XMLEntityResolver) value;
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(SYMBOL_TABLE)) {
                    // Xerces Symbol Table
                    if (value is SymbolTable){
                        SetProperty(SYMBOL_TABLE, value);
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(GRAMMAR_POOL)) {
                    if (value is XMLGrammarPool || value == null) {
                        SetProperty(GRAMMAR_POOL, value);
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else if (name.EqualsIgnoreCase(SECURITY_MANAGER)) {
                    if (value is LiquidTechnologies.Xerces.Util.SecurityManager || value == null) {
                        SetProperty(SECURITY_MANAGER, value);
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }
                }
                else {
                    // REVISIT: check if this is a boolean parameter -- type mismatch should be thrown.
                    //parameter is not recognized
                    throw NewFeatureNotFoundError(name);
                }
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// getParameter
        /// </summary>
        public virtual object GetParameter(string name)
        {

            // REVISIT: Recognizes DOM L3 default features only.
            //          Does not yet recognize Xerces features.

            if (name.EqualsIgnoreCase(Constants.DOM_COMMENTS)) {
                return ((features & COMMENTS) != 0) ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)) {
                return (features & NAMESPACES) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)) {
                // REVISIT: datatype-normalization only takes effect if validation is on
                return (features & DTNORMALIZATION) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)) {
                return (features & CDATA) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ENTITIES)) {
                return (features & ENTITIES) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_SPLIT_CDATA)) {
                return (features & SPLITCDATA) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_VALIDATE)) {
                return (features & VALIDATE) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)) {
                return (features & WELLFORMED) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)) {
                return (features & NSDECL) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_INFOSET)) {
                return (features & INFOSET_MASK) == INFOSET_TRUE_PARAMS ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)
                    || name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)
                    || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                    || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION)
                    ) {
                return false;
            }
            else if (name.EqualsIgnoreCase(SEND_PSVI)) {
                return true;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_PSVI)) {
                return (features & PSVI) != 0 ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)) {
                return true;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                return fErrorHandlerWrapper.ErrorHandler;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)) {
                XMLEntityResolver entityResolver = EntityResolver;
                if (entityResolver != null && entityResolver is DOMEntityResolverWrapper) {
                    return ((DOMEntityResolverWrapper) entityResolver).EntityResolver;
                }
                return null;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)) {
                return GetProperty(Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE);
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)) {
                return fSchemaLocation;
            }
            else if (name.EqualsIgnoreCase(ENTITY_RESOLVER)) {
                return EntityResolver;
            }
            else if (name.EqualsIgnoreCase(SYMBOL_TABLE)) {
                return GetProperty(SYMBOL_TABLE);
            }
            else if (name.EqualsIgnoreCase(GRAMMAR_POOL)) {
                return GetProperty(GRAMMAR_POOL);
            }
            else if (name.EqualsIgnoreCase(SECURITY_MANAGER)) {
                return GetProperty(SECURITY_MANAGER);
            }
            else {
                throw NewFeatureNotFoundError(name);
            }
        }

        /// <summary>
        /// DOM Level 3 WD - Experimental.
        /// Check if setting a parameter to a specific value is supported.
        /// </summary>
        /// <param name="name">The name of the parameter to check.</param>
        /// <param name="value">An object. if null, the returned value is true.</param>
        /// <returns>
        /// true if the parameter could be successfully set to the
        /// specified value, or false if the parameter is not recognized or
        /// the requested value is not supported. This does not change the
        /// current value of the parameter itself.
        /// </returns>
        public virtual bool CanSetParameter(string name, object value)
        {

            if (value == null){
                //if null, the returned value is true.
                //REVISIT: I dont like this --- even for unrecognized parameter it would
                //return 'true'. I think it should return false in that case.
                // Application will be surprised to find that setParameter throws not
                //recognized exception when canSetParameter returns 'true' Then what is the use
                //of having canSetParameter ??? - nb.
                return true ;
            }
            if( value is bool ){
                //features whose parameter value can be set either 'true' or 'false'
                // or they accept any boolean value -- so we just need to check that
                // its a boolean value..
                if (name.EqualsIgnoreCase(Constants.DOM_COMMENTS)
                    || name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)
                    || name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)
                    || name.EqualsIgnoreCase(Constants.DOM_ENTITIES)
                    || name.EqualsIgnoreCase(Constants.DOM_SPLIT_CDATA)
                    || name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)
                    || name.EqualsIgnoreCase(Constants.DOM_VALIDATE)
                    || name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)
                    || name.EqualsIgnoreCase(Constants.DOM_INFOSET)
                    || name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)
                    ) {
                    return true;
                }//features whose parameter value can not be set to 'true'
                else if (
                    name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)
                        || name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)
                        || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                        || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION)
                        ) {
                        return (value.Equals(true)) ? false : true;
                }//features whose parameter value can not be set to 'false'
                else if( name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)
                        || name.EqualsIgnoreCase(SEND_PSVI)
                        ) {
                        return (value.Equals(true)) ? true : false;
                }// if name is not among the above listed above -- its not recognized. return false
                else {
                    return false ;
                }
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                return (value is DOMErrorHandler) ? true : false ;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)) {
                return (value is LSResourceResolver) ? true : false ;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)) {
                return (value is string) ? true : false ;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)) {
                // REVISIT: should null value be supported?
                // as of now we are only supporting W3C XML Schema and DTD.
                return ((value is string) &&
                        (value.Equals(Constants.NS_XMLSCHEMA) || value.Equals(Constants.NS_DTD))) ? true : false;
            }
            else if (name.EqualsIgnoreCase(ENTITY_RESOLVER)) {
                return (value is XMLEntityResolver) ? true : false;
            }
            else if (name.EqualsIgnoreCase(SYMBOL_TABLE)) {
                // Xerces Symbol Table
                return (value is SymbolTable) ? true : false;
            }
            else if (name.EqualsIgnoreCase(GRAMMAR_POOL)) {
                return (value is XMLGrammarPool) ? true : false;
            }
            else if (name.EqualsIgnoreCase(SECURITY_MANAGER)) {
                return (value is LiquidTechnologies.Xerces.Util.SecurityManager) ? true : false;
            }
            else {
                //false if the parameter is not recognized or the requested value is not supported.
                return false ;
            }
        }

        //canSetParameter
        /// <summary>
        /// DOM Level 3 CR - Experimental.
        ///
        ///  The list of the parameters supported by this
        /// <c>DOMConfiguration</c> object and for which at least one value
        /// can be set by the application. Note that this list can also contain
        /// parameter names defined outside this specification.
        /// </summary>
        public virtual DOMStringList ParameterNames
        {
            get
            {
                if (fRecognizedParameters == null){
                    List<string> parameters = new();

                    //Add DOM recognized parameters
                    //REVISIT: Would have been nice to have a list of
                    //recognized paramters.
                    parameters.Add(Constants.DOM_COMMENTS);
                    parameters.Add(Constants.DOM_DATATYPE_NORMALIZATION);
                    parameters.Add(Constants.DOM_CDATA_SECTIONS);
                    parameters.Add(Constants.DOM_ENTITIES);
                    parameters.Add(Constants.DOM_SPLIT_CDATA);
                    parameters.Add(Constants.DOM_NAMESPACES);
                    parameters.Add(Constants.DOM_VALIDATE);

                    parameters.Add(Constants.DOM_INFOSET);
                    parameters.Add(Constants.DOM_NORMALIZE_CHARACTERS);
                    parameters.Add(Constants.DOM_CANONICAL_FORM);
                    parameters.Add(Constants.DOM_VALIDATE_IF_SCHEMA);
                    parameters.Add(Constants.DOM_CHECK_CHAR_NORMALIZATION);
                    parameters.Add(Constants.DOM_WELLFORMED);

                    parameters.Add(Constants.DOM_NAMESPACE_DECLARATIONS);
                    parameters.Add(Constants.DOM_ELEMENT_CONTENT_WHITESPACE);

                    parameters.Add(Constants.DOM_ERROR_HANDLER);
                    parameters.Add(Constants.DOM_SCHEMA_TYPE);
                    parameters.Add(Constants.DOM_SCHEMA_LOCATION);
                    parameters.Add(Constants.DOM_RESOURCE_RESOLVER);

                    //Add recognized xerces features and properties
                    parameters.Add(ENTITY_RESOLVER);
                    parameters.Add(GRAMMAR_POOL);
                    parameters.Add(SECURITY_MANAGER);
                    parameters.Add(SYMBOL_TABLE);
                    parameters.Add(SEND_PSVI);

                    fRecognizedParameters = new DOMStringListImpl(parameters);
                }

                return fRecognizedParameters;
            }
        }

        //getParameterNames
        
        //
        // Protected methods
        //
        /// <summary>reset all components before parsing</summary>
        protected internal virtual void Reset()
        {

            if (fValidationManager != null)
                fValidationManager.Reset();

            int count = fComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fComponents[i];
                c.Reset(this);
            }
        }

        // reset()
        /// <summary>
        /// Check a property. If the property is known and supported, this method
        /// simply returns. Otherwise, the appropriate exception is thrown.
        /// </summary>
        /// <param name="propertyId">
        /// The unique identifier (URI) of the property
        ///                   being set.
        /// </param>
        /// <exception cref="LiquidTechnologies.Xerces.Xni.Parser.XMLConfigurationException">
        /// If the
        ///            requested feature is not known or supported.
        /// </exception>
        protected internal override void CheckProperty(string propertyId)
        {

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

            // check property
            base.CheckProperty(propertyId);
        }

        // checkProperty(String)
        protected internal virtual void AddComponent(XMLComponent component)
        {

            // don't add a component more than once
            if (fComponents.Contains(component)) {
                return;
            }
            fComponents.Add(component);

            // register component's recognized features
            string[] recognizedFeatures = component.RecognizedFeatures;
            AddRecognizedFeatures(recognizedFeatures);

            // register component's recognized properties
            string[] recognizedProperties = component.RecognizedProperties;
            AddRecognizedProperties(recognizedProperties);
        }

        // addComponent(XMLComponent)
        protected internal virtual ValidationManager CreateValidationManager()
        {
            return new ValidationManager();
        }

        protected internal void SetDTDValidatorFactory(string version)
        {
            if ("1.1".Equals(version, StringComparison.Ordinal)) {
                if (fCurrentDVFactory != fXML11DatatypeFactory) {
                    fCurrentDVFactory = fXML11DatatypeFactory;
                    SetProperty(DTD_VALIDATOR_FACTORY_PROPERTY, fCurrentDVFactory);
                }
            }
            else if (fCurrentDVFactory != fDatatypeValidatorFactory) {
                fCurrentDVFactory = fDatatypeValidatorFactory;
                SetProperty(DTD_VALIDATOR_FACTORY_PROPERTY, fCurrentDVFactory);
            }
        }

        private static DOMException NewFeatureNotSupportedError(string name)
        {
            string msg =
                DOMMessageFormatter.FormatMessage(
                    DOMMessageFormatter.DOM_DOMAIN,
                    "FEATURE_NOT_SUPPORTED",
                    new object[] { name });
            return new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
        }

        private static DOMException NewFeatureNotFoundError(string name)
        {
            string msg =
                DOMMessageFormatter.FormatMessage(
                    DOMMessageFormatter.DOM_DOMAIN,
                    "FEATURE_NOT_FOUND",
                    new object[] { name });
            return new DOMException(DOMException.NOT_FOUND_ERR, msg);
        }

        private static DOMException NewTypeMismatchError(string name)
        {
            string msg =
                DOMMessageFormatter.FormatMessage(
                    DOMMessageFormatter.DOM_DOMAIN,
                    "TYPE_MISMATCH_ERR",
                    new object[] { name });
            return new DOMException(DOMException.TYPE_MISMATCH_ERR, msg);
        }
    }
}
