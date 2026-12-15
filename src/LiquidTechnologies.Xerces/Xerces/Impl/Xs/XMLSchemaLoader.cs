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
// (org/apache/xerces/impl/xs/XMLSchemaLoader.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Impl.Xs.Traversers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;
using MalformedURIException = LiquidTechnologies.Xerces.Util.URI.MalformedURIException;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// This class implements xni.grammars.XMLGrammarLoader.
    /// It also serves as implementation of xs.XSLoader interface and DOMConfiguration interface.
    ///
    /// This class is designed to interact either with a proxy for a user application
    /// which wants to preparse schemas, or with our own Schema validator.
    /// It is hoped that none of these "external" classes will therefore need to communicate directly
    /// with XSDHandler in future.
    /// This class only knows how to make XSDHandler do its thing.
    /// The caller must ensure that all its properties (schemaLocation, JAXPSchemaSource
    /// etc.) have been properly set.
    /// </summary>
    public class XMLSchemaLoader : XMLGrammarLoader, XMLComponent, XSElementDeclHelper, XSLoader, DOMConfiguration
    {
        // Feature identifiers:
        /// <summary>Feature identifier: schema full checking</summary>
        protected internal static readonly string SCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_FULL_CHECKING;

        /// <summary>Feature identifier: continue after fatal error.</summary>
        protected internal static readonly string CONTINUE_AFTER_FATAL_ERROR = Constants.XERCES_FEATURE_PREFIX + Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE;

        /// <summary>Feature identifier: allow java encodings to be recognized when parsing schema docs.</summary>
        protected internal static readonly string ALLOW_JAVA_ENCODINGS = Constants.XERCES_FEATURE_PREFIX + Constants.ALLOW_JAVA_ENCODINGS_FEATURE;

        /// <summary>Feature identifier: standard uri conformant feature.</summary>
        protected internal static readonly string STANDARD_URI_CONFORMANT_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.STANDARD_URI_CONFORMANT_FEATURE;

        /// <summary>Feature identifier: validate annotations.</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.VALIDATE_ANNOTATIONS_FEATURE;

        /// <summary>Feature: disallow doctype</summary>
        protected internal static readonly string DISALLOW_DOCTYPE = Constants.XERCES_FEATURE_PREFIX + Constants.DISALLOW_DOCTYPE_DECL_FEATURE;

        /// <summary>Feature: generate synthetic annotations</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: honour all schemaLocations</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMALOCATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.HONOUR_ALL_SCHEMALOCATIONS_FEATURE;

        protected internal static readonly string AUGMENT_PSVI = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_AUGMENT_PSVI;

        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        /// <summary>Feature identifier: namespace growth</summary>
        protected internal static readonly string NAMESPACE_GROWTH = Constants.XERCES_FEATURE_PREFIX + Constants.NAMESPACE_GROWTH_FEATURE;

        /// <summary>Feature identifier: tolerate duplicates</summary>
        protected internal static readonly string TOLERATE_DUPLICATES = Constants.XERCES_FEATURE_PREFIX + Constants.TOLERATE_DUPLICATES_FEATURE;

        /// <summary>Feature identifier: full XPath 2.0 support for CTA</summary>
        protected internal static readonly string CTA_FULL_XPATH = Constants.XERCES_FEATURE_PREFIX + Constants.CTA_FULL_XPATH_CHECKING_FEATURE;

        /// <summary>Feature identifier: comment and PI nodes for <assert></summary>
        protected internal static readonly string ASSERT_COMMENT_PI = Constants.XERCES_FEATURE_PREFIX + Constants.ASSERT_COMMENT_PI_CHECKING_FEATURE;

        /// <summary>Property identifier: Schema DV Factory</summary>
        protected internal static readonly string SCHEMA_DV_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_DV_FACTORY_PROPERTY;

        // recognized features:
        private static readonly string[] RECOGNIZED_FEATURES = {
        SCHEMA_FULL_CHECKING,
        AUGMENT_PSVI,
        CONTINUE_AFTER_FATAL_ERROR,
        ALLOW_JAVA_ENCODINGS,
        STANDARD_URI_CONFORMANT_FEATURE, 
        DISALLOW_DOCTYPE,
        GENERATE_SYNTHETIC_ANNOTATIONS,
        VALIDATE_ANNOTATIONS,
        HONOUR_ALL_SCHEMALOCATIONS,
        NAMESPACE_GROWTH,
        TOLERATE_DUPLICATES,
        CTA_FULL_XPATH,
        ASSERT_COMMENT_PI,
    };

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        public static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        public static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        public static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        public static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Property identifier: schema location.</summary>
        protected internal static readonly string SCHEMA_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_LOCATION;

        /// <summary>Property identifier: no namespace schema location.</summary>
        protected internal static readonly string SCHEMA_NONS_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_NONS_LOCATION;

        /// <summary>Property identifier: JAXP schema source.</summary>
        protected internal static readonly string JAXP_SCHEMA_SOURCE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE;

        protected internal static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: locale.</summary>
        protected internal static readonly string LOCALE = Constants.XERCES_PROPERTY_PREFIX + Constants.LOCALE_PROPERTY;

        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        protected internal static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        protected internal static readonly string DATATYPE_XML_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_XML_VERSION_PROPERTY;

        // recognized properties
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        ENTITY_MANAGER,
        SYMBOL_TABLE,
        ERROR_REPORTER,
        ERROR_HANDLER,
        ENTITY_RESOLVER,
        XMLGRAMMAR_POOL,
        SCHEMA_LOCATION,
        SCHEMA_NONS_LOCATION,
        JAXP_SCHEMA_SOURCE,
        SECURITY_MANAGER,
        LOCALE,
        SCHEMA_DV_FACTORY,
        XML_SCHEMA_VERSION,
        DATATYPE_XML_VERSION
    };

        private const string EXTENDED_SCHEMA_FACTORY_CLASS = "org.apache.xerces.impl.dv.xs.ExtendedSchemaDVFactoryImpl";

        private const string SCHEMA11_FACTORY_CLASS = "org.apache.xerces.impl.dv.xs.Schema11DVFactoryImpl";

        // Data
        
        // features and properties
        private readonly ParserConfigurationSettings fLoaderConfig = new ParserConfigurationSettings();

        private XMLErrorReporter fErrorReporter = new XMLErrorReporter();

        private XMLEntityManager fEntityManager = null;

        private XMLEntityResolver fUserEntityResolver = null;

        private XMLGrammarPool fGrammarPool = null;

        private string fExternalSchemas = null;

        private string fExternalNoNSSchema = null;

        // JAXP property: schema source
        private object fJAXPSource = null;

        // is Schema Full Checking enabled
        private bool fIsCheckedFully = false;

        // boolean that tells whether we've tested the JAXP property.
        private bool fJAXPProcessed = false;

        // if features/properties has not been changed, the value of this attribute is "false"
        private bool fSettingsChanged = true;

        // xml schema parsing
        private XSDHandler fSchemaHandler;

        private XSGrammarBucket fGrammarBucket;

        private XSDeclarationPool fDeclPool = null;

        private SubstitutionGroupHandler fSubGroupHandler;

        private CMBuilder fCMBuilder;

        private XSDDescription fXSDDescription = new XSDDescription();

        private SchemaDVFactory fDefaultSchemaDVFactory;

        private JavaWeakHashMap<object, Grammar> fJAXPCache;

        private CultureInfo fLocale = CultureInfo.CurrentCulture;

        // XSLoader attributes
        private DOMStringList fRecognizedParameters = null;

        /// <summary>DOM L3 error handler</summary>
        private DOMErrorHandlerWrapper fErrorHandler = null;

        /// <summary>DOM L3 resource resolver</summary>
        private DOMEntityResolverWrapper fResourceResolver = null;

        /// <summary>XML Schema 1.1 flag</summary>
        private short fSchemaVersion = Constants.SCHEMA_VERSION_1_0;

        /// <summary>XML Schema Constraints checker</summary>
        private XSConstraints fXSConstraints = XSConstraints.XS_1_0_CONSTRAINTS;

        // default constructor.  Create objects we absolutely need:
        public XMLSchemaLoader() : this(new SymbolTable(), null, new XMLEntityManager(), null, null, null)
        {
        }

        public XMLSchemaLoader(SymbolTable symbolTable) : this(symbolTable, null, new XMLEntityManager(), null, null, null)
        {
        }

        /// <summary>
        /// This constractor is used by the XMLSchemaValidator. Additional properties, i.e. XMLEntityManager,
        /// will be passed during reset(XMLComponentManager).
        /// </summary>
        /// <param name="errorReporter"></param>
        /// <param name="grammarBucket"></param>
        /// <param name="sHandler"></param>
        /// <param name="builder"></param>
        internal XMLSchemaLoader(XMLErrorReporter errorReporter, XSGrammarBucket grammarBucket, SubstitutionGroupHandler sHandler, CMBuilder builder) : this(null, errorReporter, null, grammarBucket, sHandler, builder)
        {
        }

        internal XMLSchemaLoader(SymbolTable symbolTable, XMLErrorReporter errorReporter, XMLEntityManager entityResolver, XSGrammarBucket grammarBucket, SubstitutionGroupHandler sHandler, CMBuilder builder)
        {

            // store properties and features in configuration
            fLoaderConfig.AddRecognizedFeatures(RECOGNIZED_FEATURES);
            fLoaderConfig.AddRecognizedProperties(RECOGNIZED_PROPERTIES);
            if (symbolTable != null){
                fLoaderConfig.SetProperty(SYMBOL_TABLE, symbolTable);
            }

            if(errorReporter == null) {
                errorReporter = new XMLErrorReporter ();
                errorReporter.Locale = fLocale;
                errorReporter.SetProperty(ERROR_HANDLER, new DefaultErrorHandler());

            }
            fErrorReporter = errorReporter;
            // make sure error reporter knows about schemas...
            if(fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, new XSMessageFormatter());
            }
            fLoaderConfig.SetProperty(ERROR_REPORTER, fErrorReporter);
            fEntityManager = entityResolver;
            // entity manager is null if XMLSchemaValidator creates the loader
            if (fEntityManager != null){
                fLoaderConfig.SetProperty(ENTITY_MANAGER, fEntityManager);
            }

            // by default augment PSVI (i.e. don't use declaration pool)
            fLoaderConfig.SetFeature(AUGMENT_PSVI, true);

            if(grammarBucket == null ) {
                grammarBucket = new XSGrammarBucket();
            }
            fGrammarBucket = grammarBucket;
            if (sHandler == null) {
                sHandler = new SubstitutionGroupHandler(this);
            }
            fSubGroupHandler = sHandler;

            //get an instance of the CMNodeFactory */
            CMNodeFactory nodeFactory = new CMNodeFactory() ;

            if(builder == null) {
                builder = new CMBuilder(nodeFactory);
            }
            fCMBuilder = builder;
            fSchemaHandler = new XSDHandler(fGrammarBucket, fSchemaVersion, fXSConstraints);
            fJAXPCache = new();

            fSettingsChanged = true;
        }

        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this XMLGrammarLoader.  This method may return null if no features
        /// are recognized.
        /// </summary>
        public virtual string[] RecognizedFeatures
        {
            get
            {
                return (string[])(RECOGNIZED_FEATURES.Clone());
            }
        }

        // getRecognizedFeatures():  String[]
        /// <summary>Returns the state of a feature.</summary>
        /// <param name="featureId">the feature identifier</param>
        /// <exception cref="XMLConfigurationException">when a featureId is not recognized</exception>
        public virtual bool GetFeature(string featureId)
        {
            return fLoaderConfig.GetFeature(featureId);
        }

        // getFeature (String):  boolean
        /// <summary>Sets the state of a feature.</summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="state">The state of the feature.</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized or cannot be set</exception>
        public virtual void SetFeature(string featureId, bool state)
        {
            fSettingsChanged = true;
            if(featureId.Equals(CONTINUE_AFTER_FATAL_ERROR, StringComparison.Ordinal)) {
                fErrorReporter.SetFeature(CONTINUE_AFTER_FATAL_ERROR, state);
            }
            else if(featureId.Equals(GENERATE_SYNTHETIC_ANNOTATIONS, StringComparison.Ordinal)) {
                fSchemaHandler.SetGenerateSyntheticAnnotations(state);
            }
            fLoaderConfig.SetFeature(featureId, state);
        }

        // setFeature(String, boolean)
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this XMLGrammarLoader.  This method may return null if no properties
        /// are recognized.
        /// </summary>
        public virtual string[] RecognizedProperties
        {
            get
            {
                return (string[])(RECOGNIZED_PROPERTIES.Clone());
            }
        }

        // getRecognizedProperties():  String[]
        /// <summary>Returns the state of a property.</summary>
        /// <param name="propertyId">the property identifier</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized</exception>
        public virtual object GetProperty(string propertyId)
        {
            return fLoaderConfig.GetProperty(propertyId);
        }

        // getProperty(String):  Object
        /// <summary>Sets the state of a property.</summary>
        /// <param name="propertyId">the property identifier</param>
        /// <param name="state">the state of the property</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized or cannot be set</exception>
        public virtual void SetProperty(string propertyId, object state)
        {
            fSettingsChanged = true;
            fLoaderConfig.SetProperty(propertyId, state);
            if(propertyId.Equals( JAXP_SCHEMA_SOURCE, StringComparison.Ordinal)) {
                fJAXPSource = state;
                fJAXPProcessed = false;
            }
            else if(propertyId.Equals( XMLGRAMMAR_POOL, StringComparison.Ordinal)) {
                fGrammarPool = (XMLGrammarPool)state;
            }
            else if (propertyId.Equals(SCHEMA_LOCATION, StringComparison.Ordinal)){
                fExternalSchemas = (string)state;
            }
            else if (propertyId.Equals(SCHEMA_NONS_LOCATION, StringComparison.Ordinal)){
                fExternalNoNSSchema = (string) state;
            }
            else if (propertyId.Equals(LOCALE, StringComparison.Ordinal)) {
                Locale = (CultureInfo) state;
            }
            else if (propertyId.Equals(ENTITY_RESOLVER, StringComparison.Ordinal)){
                fEntityManager.SetProperty(ENTITY_RESOLVER, state);
            }
            else if (propertyId.Equals(ERROR_REPORTER, StringComparison.Ordinal)){
                fErrorReporter = (XMLErrorReporter)state;
                if (fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                    fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, new XSMessageFormatter());
                }
            }
            else if (propertyId.Equals(XML_SCHEMA_VERSION, StringComparison.Ordinal)) {
                SetSchemaVersion((string)state);
            }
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
                return fUserEntityResolver;
            }
            // <summary>Sets the entity resolver.</summary>
            // <param name="entityResolver">The new entity resolver.</param>
            set
            {
                fUserEntityResolver = value;
                fLoaderConfig.SetProperty(ENTITY_RESOLVER, value);
                fEntityManager.SetProperty(ENTITY_RESOLVER, value);
            }
        }

        // getEntityResolver():  XMLEntityResolver
        /// <summary>Sets the XML Schema Version</summary>
        private void SetSchemaVersion(string version)
        {
            if (version.Equals(Constants.W3C_XML_SCHEMA10_NS_URI, StringComparison.Ordinal)) {
                fSchemaVersion = Constants.SCHEMA_VERSION_1_0;
                fXSConstraints = XSConstraints.XS_1_0_CONSTRAINTS;
            }
            else if (version.Equals(Constants.W3C_XML_SCHEMA11_NS_URI, StringComparison.Ordinal)) {
                fSchemaVersion = Constants.SCHEMA_VERSION_1_1;
                fXSConstraints = XSConstraints.XS_1_1_CONSTRAINTS;
            }
            else {
                fSchemaVersion = Constants.SCHEMA_VERSION_1_0_EXTENDED;
                fXSConstraints = XSConstraints.XS_1_0_CONSTRAINTS_EXTENDED;
            }
            fSchemaHandler.SetSchemaVersionInfo(fSchemaVersion, fXSConstraints);
            fCMBuilder.SetSchemaVersion(fSchemaVersion);
        }

        /// <summary>Return XML Schema 1.1 support flag</summary>
        internal virtual short SchemaVersion
        {
            get
            {
                return fSchemaVersion;
            }
        }

        /// <summary>Return XML Schema Constraints</summary>
        internal virtual XSConstraints XSConstraints
        {
            get
            {
                return fXSConstraints;
            }
        }

        /// <summary>
        /// Returns a Grammar object by parsing the contents of the
        /// entities pointed to by sources.
        /// </summary>
        /// <param name="source">
        /// the locations of the entity which forms
        ///                      the staring point of the grammars to be constructed
        /// </param>
        /// <exception cref="IOException">when a problem is encounted reading the entity</exception>
        /// <exception cref="XNIException">
        /// when a condition arises (such as a FatalError) that requires parsing
        ///                          of the entity be terminated
        /// </exception>
        public virtual void LoadGrammar(XMLInputSource[] source)
        {
            int numSource = source.Length;
            for (int i = 0; i < numSource; ++i) {
                LoadGrammar(source[i]);
            }
        }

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

            // REVISIT: this method should have a namespace parameter specified by
            // user. In this case we can easily detect if a schema asked to be loaded
            // is already in the local cache.

            Reset(fLoaderConfig);
            fSettingsChanged = false;
            XSDDescription desc = new XSDDescription();
            desc.fContextType = XSDDescription.CONTEXT_PREPARSE;
            desc.BaseSystemId = source.BaseSystemId;
            desc.LiteralSystemId = source.SystemId;
            // none of the other fields make sense for preparsing
            Dictionary<string, LocationArray> locationPairs = new();
            // Process external schema location properties.
            // We don't call tokenizeSchemaLocationStr here, because we also want
            // to check whether the values are valid URI.
            ProcessExternalHints(fExternalSchemas, fExternalNoNSSchema,
                    locationPairs, fErrorReporter);
            SchemaGrammar grammar = LoadSchema(desc, source, locationPairs);

            if(grammar != null && fGrammarPool != null) {
                fGrammarPool.CacheGrammars(XMLGrammarDescriptionConstants.XML_SCHEMA, fGrammarBucket.Grammars);
                // NOTE: we only need to verify full checking in case the schema was not provided via JAXP
                // since full checking already verified for all JAXP schemas
                if(fIsCheckedFully && fJAXPCache.Get(grammar) != grammar) {
                    fXSConstraints.FullSchemaChecking(fGrammarBucket, fSubGroupHandler, fCMBuilder, fErrorReporter);
                }
            }
            return grammar;
        }

        // loadGrammar(XMLInputSource):  Grammar
        /// <summary>
        /// This method is called either from XMLGrammarLoader.loadGrammar or from XMLSchemaValidator.
        /// Note: in either case, the EntityManager (or EntityResolvers) are not going to be invoked
        /// to resolve the location of the schema in XSDDescription.
        /// </summary>
        /// <param name="desc">the XSD description</param>
        /// <param name="source">the XML input source</param>
        /// <param name="locationPairs">a Hashtable of <c>Hashtable&lt;String, LocationArray></c></param>
        /// <returns>An XML Schema grammar</returns>
        /// <exception cref="IOException"></exception>
        /// <exception cref="XNIException"></exception>
        /// <seealso cref="LocationArray"/>
        internal virtual SchemaGrammar LoadSchema(XSDDescription desc, XMLInputSource source, IDictionary locationPairs)
        {

            // this should only be done once per invocation of this object;
            // unless application alters JAXPSource in the meantime.
            if(!fJAXPProcessed) {
                ProcessJAXPSchemaSource((System.Collections.Generic.Dictionary<string, LiquidTechnologies.Xerces.Impl.Xs.XMLSchemaLoader.LocationArray>) locationPairs);
            }
            SchemaGrammar grammar = fSchemaHandler.ParseSchema(source, desc, locationPairs);

            return grammar;
        }

        // loadSchema(XSDDescription, XMLInputSource, Hashtable):  SchemaGrammar
        /// <summary>
        /// This method tries to resolve location of the given schema.
        /// The loader stores the namespace/location pairs in a hashtable (use "" as the
        /// namespace of absent namespace). When resolving an entity, loader first tries
        /// to find in the hashtable whether there is a value for that namespace,
        /// if so, pass that location value to the user-defined entity resolver.
        /// </summary>
        /// <param name="desc">the XSD description</param>
        /// <param name="locationPairs">a Hashtable of <c>Hashtable&lt;String, LocationArray></c></param>
        /// <param name="entityResolver"></param>
        /// <returns>the XMLInputSource</returns>
        /// <exception cref="IOException"></exception>
        /// <seealso cref="LocationArray"/>
        public static XMLInputSource ResolveDocument(XSDDescription desc, IDictionary locationPairs, XMLEntityResolver entityResolver)
        {
            string loc = null;
            // we consider the schema location properties for import
            if (desc.ContextType == XSDDescription.CONTEXT_IMPORT ||
                    desc.FromInstance()) {
                // use empty string as the key for absent namespace
                string @namespace = desc.TargetNamespace;
                string ns = @namespace == null ? XMLSymbols.EMPTY_STRING : @namespace;
                // get the location hint for that namespace
                LocationArray tempLA = (LocationArray)locationPairs[ns];
                if(tempLA != null)
                    loc = tempLA.FirstLocation;
            }

            // if it's not import, or if the target namespace is not set
            // in the schema location properties, use location hint
            if (loc == null) {
                string[] hints = desc.LocationHints;
                if (hints != null && hints.Length > 0)
                    loc = hints[0];
            }

            string expandedLoc = XMLEntityManager.ExpandSystemId(loc, desc.BaseSystemId, false);
            desc.LiteralSystemId = loc;
            desc.ExpandedSystemId = expandedLoc;
            return entityResolver.ResolveEntity(desc);
        }

        /// <summary>Adds external schema locations to the location pairs.</summary>
        /// <param name="sl"></param>
        /// <param name="nsl"></param>
        /// <param name="locations">a Hashtable of String to LocationArray</param>
        /// <param name="er">an XML error reporter</param>
        public static void ProcessExternalHints(string sl, string nsl, IDictionary locations, XMLErrorReporter er)
        {
            if (sl != null) {
                try {
                    // get the attribute decl for xsi:schemaLocation
                    // because external schema location property has the same syntax
                    // as xsi:schemaLocation
                    XSAttributeDecl attrDecl = SchemaGrammar.SG_XSI.GetGlobalAttributeDecl(SchemaSymbols.XSI_SCHEMALOCATION);
                    // validation the string value to get the list of URI's
                    attrDecl.fType.Validate(sl, null, null);
                    if (!TokenizeSchemaLocationStr(sl, locations, null)) {
                        // report warning (odd number of items)
                        er.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                                "SchemaLocation",
                                new object[]{sl},
                                XMLErrorReporter.SEVERITY_WARNING);
                    }
                }
                catch (InvalidDatatypeValueException ex) {
                    // report warning (not list of URI's)
                    er.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                            ex.Key, ex.Args,
                            XMLErrorReporter.SEVERITY_WARNING);
                }
            }

            if (nsl != null) {
                try {
                    // similarly for no ns schema location property
                    XSAttributeDecl attrDecl = SchemaGrammar.SG_XSI.GetGlobalAttributeDecl(SchemaSymbols.XSI_NONAMESPACESCHEMALOCATION);
                    attrDecl.fType.Validate(nsl, null, null);
                    LocationArray la = ((LocationArray)locations[XMLSymbols.EMPTY_STRING]);
                    if(la == null) {
                        la = new LocationArray();
                        locations[XMLSymbols.EMPTY_STRING] = la;
                    }
                    la.AddLocation(nsl);
                }
                catch (InvalidDatatypeValueException ex) {
                    // report warning (not a URI)
                    er.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                            ex.Key, ex.Args,
                            XMLErrorReporter.SEVERITY_WARNING);
                }
            }
        }

        // this method takes a SchemaLocation string.
        // If an error is encountered, false is returned;
        // otherwise, true is returned.  In either case, locations
        // is augmented to include as many tokens as possible.
        // @param schemaStr     The schemaLocation string to tokenize
        // @param locations     Hashtable mapping namespaces to LocationArray objects holding lists of locaitons
        // @return true if no problems; false if string could not be tokenized
        public static bool TokenizeSchemaLocationStr(string schemaStr, IDictionary locations, string @base)
        {
            if (schemaStr!= null) {
                StringTokenizer t = new StringTokenizer(schemaStr, " \n\t\r");
                string @namespace, location;
                while (t.HasMoreTokens()) {
                    @namespace = t.NextToken();
                    if (!t.HasMoreTokens()) {
                        return false; // error!
                    }
                    location = t.NextToken();
                    LocationArray la = ((LocationArray)locations[@namespace]);
                    if(la == null) {
                        la = new LocationArray();
                        locations[@namespace] = la;
                    }
                    if (@base != null) {
                        try {
                            location = XMLEntityManager.ExpandSystemId(location, @base, false);
                        } catch (MalformedURIException) {
                        }
                    }
                    la.AddLocation(location);
                }
            }
            return true;
        }

        // tokenizeSchemaLocation(String, Hashtable):  boolean
        /// <summary>
        /// Translate the various JAXP SchemaSource property types to XNI
        /// XMLInputSource.  Valid types are: String, org.xml.sax.InputSource,
        /// InputStream, File, or Object[] of any of previous types.
        /// REVISIT:  the JAXP 1.2 spec is less than clear as to whether this property
        /// should be available to imported schemas.  I have assumed
        /// that it should.  - NG
        /// Note: all JAXP schema files will be checked for full-schema validity if the feature was set up
        /// </summary>
        private void ProcessJAXPSchemaSource(Dictionary<string, LocationArray> locationPairs)
        {
            fJAXPProcessed = true;
            if (fJAXPSource == null) {
                return;
            }

            Type componentType = fJAXPSource.GetType().GetElementType();
            XMLInputSource xis = null;
            string sid = null;
            if (componentType == null) {
                // Not an array
                if (fJAXPSource is Stream ||
                        fJAXPSource is InputSource) {
                    SchemaGrammar g1 = (SchemaGrammar)fJAXPCache.Get(fJAXPSource);
                    if (g1 != null) {
                        fGrammarBucket.PutGrammar(g1);
                        return;
                    }
                }
                fXSDDescription.Reset();
                xis = XsdToXMLInputSource(fJAXPSource);
                sid = xis.SystemId;
                fXSDDescription.fContextType = XSDDescription.CONTEXT_PREPARSE;
                if (sid != null) {
                    fXSDDescription.BaseSystemId = xis.BaseSystemId;
                    fXSDDescription.LiteralSystemId = sid;
                    fXSDDescription.ExpandedSystemId = sid;
                    fXSDDescription.fLocationHints = new string[]{sid};
                }
                SchemaGrammar g = LoadSchema(fXSDDescription, xis, locationPairs);
                // it is possible that we won't be able to resolve JAXP schema-source location
                if (g != null) {
                    if (fJAXPSource is Stream ||
                            fJAXPSource is InputSource) {
                        fJAXPCache.Put(fJAXPSource, g);
                        if (fIsCheckedFully) {
                            fXSConstraints.FullSchemaChecking(fGrammarBucket, fSubGroupHandler, fCMBuilder, fErrorReporter);
                        }
                    }
                    fGrammarBucket.PutGrammar(g);
                }
                return;
            }
            else if ( (componentType != typeof(object)) &&
                    (componentType != typeof(string)) &&
                    (componentType != typeof(FileInfo)) &&
                    (componentType != typeof(Stream)) &&
                    (componentType != typeof(InputSource)) &&
                    !typeof(FileInfo).IsAssignableFrom(componentType) &&
                    !typeof(Stream).IsAssignableFrom(componentType) &&
                    !typeof(InputSource).IsAssignableFrom(componentType) &&
                    !componentType.IsInterface
            ) {
                // Not an Object[], String[], File[], InputStream[], InputSource[]
                MessageFormatter mf = fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN);
                throw new XMLConfigurationException(
                        XMLConfigurationException.NOT_SUPPORTED,
                        mf.FormatMessage(fErrorReporter.Locale, "jaxp12-schema-source-type.2",
                        new object [] {componentType.Name}));
            }

            // JAXP spec. allow []s of type String, File, InputStream,
            // InputSource also, apart from [] of type Object.
            object[] objArr = (object[]) fJAXPSource;
            // make local vector for storing target namespaces of schemasources specified in object arrays.
            List<string> jaxpSchemaSourceNamespaces = new();

            for (int i = 0; i < objArr.Length; i++) {
                if (objArr[i] is Stream ||
                        objArr[i] is InputSource) {
                    SchemaGrammar g = (SchemaGrammar)fJAXPCache.Get(objArr[i]);
                    if (g != null) {
                        fGrammarBucket.PutGrammar(g);
                        continue;
                    }
                }
                fXSDDescription.Reset();
                xis = XsdToXMLInputSource(objArr[i]);
                sid = xis.SystemId;
                fXSDDescription.fContextType = XSDDescription.CONTEXT_PREPARSE;
                if (sid != null) {
                    fXSDDescription.BaseSystemId = xis.BaseSystemId;
                    fXSDDescription.LiteralSystemId = sid;
                    fXSDDescription.ExpandedSystemId = sid;
                    fXSDDescription.fLocationHints = new string[]{sid};
                }
                string targetNamespace = null ;
                // load schema
                SchemaGrammar grammar = fSchemaHandler.ParseSchema(xis,fXSDDescription, locationPairs);

                if (fIsCheckedFully) {
                    fXSConstraints.FullSchemaChecking(fGrammarBucket, fSubGroupHandler, fCMBuilder, fErrorReporter);
                }
                if (grammar != null) {
                    targetNamespace = grammar.TargetNamespace;
                    if (jaxpSchemaSourceNamespaces.Contains(targetNamespace)) {
                        // when an array of objects is passed it is illegal to have two schemas that share same namespace.
                        MessageFormatter mf = fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN);
                        throw new ArgumentException(mf.FormatMessage(fErrorReporter.Locale,
                                "jaxp12-schema-source-ns", null));
                    }
                    else {
                        jaxpSchemaSourceNamespaces.Add(targetNamespace) ;
                    }
                    if (objArr[i] is Stream ||
                            objArr[i] is InputSource) {
                        fJAXPCache.Put(objArr[i], grammar);
                    }
                    fGrammarBucket.PutGrammar(grammar);
                }
                else {
                    //REVISIT: What should be the acutal behavior if grammar can't be loaded as specified in schema source?
                }
            }
        }

        //processJAXPSchemaSource
        private XMLInputSource XsdToXMLInputSource(object val)
        {
            if (val is string) {
                // String value is treated as a URI that is passed through the
                // EntityResolver
                string loc = (string) val;
                fXSDDescription.Reset();
                fXSDDescription.SetValues(null, loc, null, null);
                XMLInputSource xis = null;
                try {
                    xis = fEntityManager.ResolveEntity(fXSDDescription);
                }
                catch (IOException) {
                    fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                            "schema_reference.4",
                            new object[] { loc }, XMLErrorReporter.SEVERITY_ERROR);
                }
                if (xis == null) {
                    // REVISIT: can this happen?
                    // Treat value as a URI and pass in as systemId
                    return new XMLInputSource(null, loc, null);
                }
                return xis;
            }
            else if (val is InputSource) {
                return SaxToXMLInputSource((InputSource) val);
            }
            else if (val is Stream) {
                return new XMLInputSource(null, null, null,
                        (Stream) val, null);
            }
            else if (val is FileInfo) {
                FileInfo file = (FileInfo) val;
                string escapedURI = FilePathToURI.Filepath2URI(file.FullName);
                Stream @is = null;
                try {
                    @is = new JavaBufferedInputStream(file.OpenRead()); // PORT: Java FileInputStream
                }
                catch (FileNotFoundException) {
                    fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                            "schema_reference.4", new object[] { file.ToString() },
                            XMLErrorReporter.SEVERITY_ERROR);
                }
                return new XMLInputSource(null, escapedURI, null, @is, null);
            }
            MessageFormatter mf = fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN);
            throw new XMLConfigurationException(
                    XMLConfigurationException.NOT_SUPPORTED,
                    mf.FormatMessage(fErrorReporter.Locale, "jaxp12-schema-source-type.1",
                    new object [] {val != null ? val.GetType().Name : "null"}));
        }

        //Convert a SAX InputSource to an equivalent XNI XMLInputSource
        private static XMLInputSource SaxToXMLInputSource(InputSource sis)
        {
            string publicId = sis.PublicId;
            string systemId = sis.SystemId;

            TextReader charStream = sis.CharacterStream;
            if (charStream != null) {
                return new XMLInputSource(publicId, systemId, null, charStream,
                        null);
            }

            Stream byteStream = sis.ByteStream;
            if (byteStream != null) {
                return new XMLInputSource(publicId, systemId, null, byteStream,
                        sis.Encoding);
            }

            return new XMLInputSource(publicId, systemId, null);
        }

        /*
        * For internal use only.
        * todo: This class being package-private is not ideal as it should be accessible to XSDHandler
        */
        public sealed class LocationArray // PORT: public in C#: a wider member signature uses it (Java: narrower access).
        {
            internal int length;

            internal string[] locations = new string[2];

            public void Resize(int oldLength, int newLength)
            {
                string [] temp = new string[newLength] ;
                Array.Copy(locations, 0, temp, 0, Math.Min(oldLength, newLength));
                locations = temp ;
                length = Math.Min(oldLength, newLength);
            }

            public void AddLocation(string location)
            {
                if(length >= locations.Length ){
                    Resize(length, Math.Max(1, length*2));
                }
                locations[length++] = location;
            }

            //setLocation()
            public string[] GetLocationArray()
            {
                if(length < locations.Length ){
                    Resize(locations.Length, length);
                }
                return locations;
            }

            //getLocationArray()
            public string FirstLocation
            {
                get
                {
                    return length > 0 ? locations[0] : null;
                }
            }

            public int Length
            {
                get
                {
                    return length ;
                }
            }
        }

        //locationArray
        
        /* (non-Javadoc)
        * @see org.apache.xerces.xni.parser.XMLComponent#getFeatureDefault(java.lang.String)
        */
        public virtual bool? GetFeatureDefault(string featureId)
        {
            if (featureId.Equals(AUGMENT_PSVI, StringComparison.Ordinal)){
                return true;
            }
            return null;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.parser.XMLComponent#getPropertyDefault(java.lang.String)
        */
        public virtual object GetPropertyDefault(string propertyId)
        {
            // TODO Auto-generated method stub
            return null;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.parser.XMLComponent#reset(org.apache.xerces.xni.parser.XMLComponentManager)
        */
        public virtual void Reset(XMLComponentManager componentManager)
        {

            fGrammarBucket.Reset();

            fSubGroupHandler.Reset();

            if (!fSettingsChanged || !ParserSettingsUpdated(componentManager)) {
                // need to reprocess JAXP schema sources
                fJAXPProcessed = false;
                // reinitialize grammar bucket
                InitGrammarBucket();
                if (fDeclPool != null) {
                    fDeclPool.Reset();
                }
                return;
            }

            // get registered entity manager to be able to resolve JAXP schema-source property:
            // Note: in case XMLSchemaValidator has created the loader,
            // the entity manager property is null
            fEntityManager = (XMLEntityManager)componentManager.GetProperty(ENTITY_MANAGER);

            // get the error reporter
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);

            // Determine schema dv factory to use
            SchemaDVFactory dvFactory = null;
            try {
                dvFactory = (SchemaDVFactory)componentManager.GetProperty(SCHEMA_DV_FACTORY);
            } catch (XMLConfigurationException) {
            }
            if (dvFactory == null) {
                if (fDefaultSchemaDVFactory == null) {
                    fDefaultSchemaDVFactory = GetSchemaDVFactory(fSchemaVersion);
                }
                dvFactory = fDefaultSchemaDVFactory;
            }
            fSchemaHandler.SetDVFactory(dvFactory);

            // get schema location properties
            try {
                fExternalSchemas = (string) componentManager.GetProperty(SCHEMA_LOCATION);
                fExternalNoNSSchema =
                    (string) componentManager.GetProperty(SCHEMA_NONS_LOCATION);
            } catch (XMLConfigurationException) {
                fExternalSchemas = null;
                fExternalNoNSSchema = null;
            }
            // get JAXP sources if available
            try {
                fJAXPSource = componentManager.GetProperty(JAXP_SCHEMA_SOURCE);
                fJAXPProcessed = false;

            } catch (XMLConfigurationException) {
                fJAXPSource = null;
                fJAXPProcessed = false;
            }

            // clear grammars, and put the one for schema namespace there
            try {
                fGrammarPool = (XMLGrammarPool) componentManager.GetProperty(XMLGRAMMAR_POOL);
            } catch (XMLConfigurationException) {
                fGrammarPool = null;
            }
            InitGrammarBucket();

            bool psvi = true;
            try {
                psvi = componentManager.GetFeature(AUGMENT_PSVI);
            } catch (XMLConfigurationException) {
                psvi = false;
            }

            // Only use the decl pool when there is no chance that the schema
            // components will be exposed or cached.
            // TODO: when someone calls loadGrammar(XMLInputSource), the schema is
            // always exposed even without the use of a grammar pool.
            // Disabling the "decl pool" feature for now until we understand when
            // it can be safely used.
            if (!psvi && fGrammarPool == null && false) {
                if (fDeclPool != null) {
                    fDeclPool.Reset();
                }
                else {
                    fDeclPool = new XSDeclarationPool();
                }
                fCMBuilder.SetDeclPool(fDeclPool);
                fSchemaHandler.SetDeclPool(fDeclPool);
                if (dvFactory is BaseSchemaDVFactory) {
                    fDeclPool.SetDVFactory((BaseSchemaDVFactory)dvFactory);
                    ((BaseSchemaDVFactory)dvFactory).SetDeclPool(fDeclPool);
                }
            } else {
                fCMBuilder.SetDeclPool(null);
                fSchemaHandler.SetDeclPool(null);
                if (dvFactory is BaseSchemaDVFactory) {
                    ((BaseSchemaDVFactory)dvFactory).SetDeclPool(null);
                }
            }

            // get continue-after-fatal-error feature
            try {
                bool fatalError = componentManager.GetFeature(CONTINUE_AFTER_FATAL_ERROR);
                fErrorReporter.SetFeature(CONTINUE_AFTER_FATAL_ERROR, fatalError);
            } catch (XMLConfigurationException) {
            }
            // set full validation to false
            try {
                fIsCheckedFully = componentManager.GetFeature(SCHEMA_FULL_CHECKING);
            }
            catch (XMLConfigurationException){
                fIsCheckedFully = false;
            }
            // get generate-synthetic-annotations feature
            try {
                fSchemaHandler.SetGenerateSyntheticAnnotations(componentManager.GetFeature(GENERATE_SYNTHETIC_ANNOTATIONS));
            }
            catch (XMLConfigurationException) {
                fSchemaHandler.SetGenerateSyntheticAnnotations(false);
            }
            fSchemaHandler.Reset(componentManager);
        }

        private SchemaDVFactory GetSchemaDVFactory(short schemaVersion)
        {
            if (schemaVersion != Constants.SCHEMA_VERSION_1_0) {
                if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    return SchemaDVFactory.GetInstance(SCHEMA11_FACTORY_CLASS);
                }
                else {
                    return  SchemaDVFactory.GetInstance(EXTENDED_SCHEMA_FACTORY_CLASS);
                }
            }

            return SchemaDVFactory.GetInstance();
        }

        private bool ParserSettingsUpdated(XMLComponentManager componentManager)
        {
            // If the component manager is the loader config don't bother querying it since it doesn't
            // recognize the PARSER_SETTINGS feature. Prevents an XMLConfigurationException from being
            // thrown.
            if (componentManager != fLoaderConfig) {
                try {
                    return componentManager.GetFeature(PARSER_SETTINGS);
                }
                catch (XMLConfigurationException) {}
            }
            return true;
        }

        private void InitGrammarBucket()
        {
            if(fGrammarPool != null) {
                Grammar [] initialGrammars = fGrammarPool.RetrieveInitialGrammarSet(XMLGrammarDescriptionConstants.XML_SCHEMA);
                int length = (initialGrammars != null) ? initialGrammars.Length : 0;
                for (int i = 0; i < length; ++i) {
                    // put this grammar into the bucket, along with grammars
                    // imported by it (directly or indirectly)
                    if (!fGrammarBucket.PutGrammar((SchemaGrammar)(initialGrammars[i]), true)) {
                        // REVISIT: a conflict between new grammar(s) and grammars
                        // in the bucket. What to do? A warning? An exception?
                        fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                                "GrammarConflict", null,
                                XMLErrorReporter.SEVERITY_WARNING);
                    }
                }
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSLoader#getConfig()
        */
        public virtual DOMConfiguration Config
        {
            get
            {
                return this;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSLoader#load(org.w3c.dom.ls.LSInput)
        */
        public virtual XSModel Load(LSInput @is)
        {
            try {
                Grammar g = LoadGrammar(Dom2xmlInputSource(@is));
                return ((XSGrammar) g).ToXSModel();
            } catch (Exception e) {
                ReportDOMFatalError(e);
                return null;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSLoader#loadInputList(org.apache.xerces.xs.LSInputList)
        */
        public virtual XSModel LoadInputList(LSInputList @is)
        {
            int length = @is.Length;
            SchemaGrammar[] gs = new SchemaGrammar[length];
            for (int i = 0; i < length; i++) {
                try {
                    gs[i] = (SchemaGrammar) LoadGrammar(Dom2xmlInputSource(@is.Item(i)));
                } catch (Exception e) {
                    ReportDOMFatalError(e);
                    return null;
                }
            }
            return new XSModelImpl(gs);
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSLoader#loadURI(java.lang.String)
        */
        public virtual XSModel LoadURI(string uri)
        {
            try {
                Grammar g = LoadGrammar(new XMLInputSource(null, uri, null));
                return ((XSGrammar)g).ToXSModel();
            }
            catch (Exception e){
                ReportDOMFatalError(e);
                return null;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSLoader#loadURIList(org.apache.xerces.xs.StringList)
        */
        public virtual XSModel LoadURIList(StringList uriList)
        {
            int length = uriList.Length;
            SchemaGrammar[] gs = new SchemaGrammar[length];
            for (int i = 0; i < length; i++) {
                try {
                    gs[i] =
                        (SchemaGrammar) LoadGrammar(new XMLInputSource(null, uriList.Item(i), null));
                } catch (Exception e) {
                    ReportDOMFatalError(e);
                    return null;
                }
            }
            return new XSModelImpl(gs);
        }

        internal virtual void ReportDOMFatalError(Exception e)
        {
            if (fErrorHandler != null) {
                DOMErrorImpl error = new DOMErrorImpl();
                error.fException = e;
                error.fMessage = e.Message;
                error.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
                fErrorHandler.ErrorHandler.HandleError(error);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#canSetParameter(java.lang.String, java.lang.Object)
        */
        public virtual bool CanSetParameter(string name, object value)
        {
            if(value is bool){
                if (name.Equals(Constants.DOM_VALIDATE, StringComparison.Ordinal) ||
                    name.Equals(SCHEMA_FULL_CHECKING, StringComparison.Ordinal) ||
                    name.Equals(VALIDATE_ANNOTATIONS, StringComparison.Ordinal) ||
                    name.Equals(CONTINUE_AFTER_FATAL_ERROR, StringComparison.Ordinal) ||
                    name.Equals(ALLOW_JAVA_ENCODINGS, StringComparison.Ordinal) ||
                    name.Equals(STANDARD_URI_CONFORMANT_FEATURE, StringComparison.Ordinal) ||
                    name.Equals(GENERATE_SYNTHETIC_ANNOTATIONS, StringComparison.Ordinal) ||
                    name.Equals(HONOUR_ALL_SCHEMALOCATIONS, StringComparison.Ordinal) ||
                    name.Equals(NAMESPACE_GROWTH, StringComparison.Ordinal) ||
                    name.Equals(TOLERATE_DUPLICATES, StringComparison.Ordinal)) {
                    return true;

                }
                return false;
            }
            if (name.Equals(Constants.DOM_ERROR_HANDLER, StringComparison.Ordinal) ||
                name.Equals(Constants.DOM_RESOURCE_RESOLVER, StringComparison.Ordinal) ||
                name.Equals(SYMBOL_TABLE, StringComparison.Ordinal) ||
                name.Equals(ERROR_REPORTER, StringComparison.Ordinal) ||
                name.Equals(ERROR_HANDLER, StringComparison.Ordinal) ||
                name.Equals(ENTITY_RESOLVER, StringComparison.Ordinal) ||
                name.Equals(XMLGRAMMAR_POOL, StringComparison.Ordinal) ||
                name.Equals(SCHEMA_LOCATION, StringComparison.Ordinal) ||
                name.Equals(SCHEMA_NONS_LOCATION, StringComparison.Ordinal) ||
                name.Equals(JAXP_SCHEMA_SOURCE, StringComparison.Ordinal) ||
                name.Equals(SCHEMA_DV_FACTORY, StringComparison.Ordinal)) {
                return true;
            }
            return false;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#getParameter(java.lang.String)
        */
        public virtual object GetParameter(string name)
        {

            if (name.Equals(Constants.DOM_ERROR_HANDLER, StringComparison.Ordinal)){
                return (fErrorHandler != null) ? fErrorHandler.ErrorHandler : null;
            }
            else if (name.Equals(Constants.DOM_RESOURCE_RESOLVER, StringComparison.Ordinal)) {
                return (fResourceResolver != null) ? fResourceResolver.EntityResolver : null;
            }

            try {
                bool feature = GetFeature(name);
                return (feature) ? true : false;
            } catch (Exception) {
                object property;
                try {
                    property = GetProperty(name);
                    return property;
                } catch (Exception) {
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "FEATURE_NOT_SUPPORTED",
                                new object[] { name });
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#getParameterNames()
        */
        public virtual DOMStringList ParameterNames
        {
            get
            {
                if (fRecognizedParameters == null){
                    List<string> v = new();
                    v.Add(Constants.DOM_VALIDATE);
                    v.Add(Constants.DOM_ERROR_HANDLER);
                    v.Add(Constants.DOM_RESOURCE_RESOLVER);
                    v.Add(SYMBOL_TABLE);
                    v.Add(ERROR_REPORTER);
                    v.Add(ERROR_HANDLER);
                    v.Add(ENTITY_RESOLVER);
                    v.Add(XMLGRAMMAR_POOL);
                    v.Add(SCHEMA_LOCATION);
                    v.Add(SCHEMA_NONS_LOCATION);
                    v.Add(JAXP_SCHEMA_SOURCE);
                    v.Add(SCHEMA_FULL_CHECKING);
                    v.Add(CONTINUE_AFTER_FATAL_ERROR);
                    v.Add(ALLOW_JAVA_ENCODINGS);
                    v.Add(STANDARD_URI_CONFORMANT_FEATURE);
                    v.Add(VALIDATE_ANNOTATIONS);
                    v.Add(GENERATE_SYNTHETIC_ANNOTATIONS);
                    v.Add(HONOUR_ALL_SCHEMALOCATIONS);
                    v.Add(NAMESPACE_GROWTH);
                    v.Add(TOLERATE_DUPLICATES);
                    fRecognizedParameters = new DOMStringListImpl(v);
                }
                return fRecognizedParameters;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#setParameter(java.lang.String, java.lang.Object)
        */
        public virtual void SetParameter(string name, object value)
        {
            if (value is bool) {
                bool state = ((bool?) value).Value;
                if (name.Equals("validate", StringComparison.Ordinal) && state) {
                    return;
                }
                try {
                    SetFeature(name, state);
                } catch (Exception) {
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "FEATURE_NOT_SUPPORTED",
                                new object[] { name });
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
                return;
            }
            if (name.Equals(Constants.DOM_ERROR_HANDLER, StringComparison.Ordinal)) {
                if (value is DOMErrorHandler) {
                    try {
                        fErrorHandler = new DOMErrorHandlerWrapper((DOMErrorHandler) value);
                        ErrorHandler = fErrorHandler;
                    } catch (XMLConfigurationException) {
                    }
                } else {
                    // REVISIT: type mismatch
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "FEATURE_NOT_SUPPORTED",
                                new object[] { name });
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
                return;

            }
            if (name.Equals(Constants.DOM_RESOURCE_RESOLVER, StringComparison.Ordinal)) {
                if (value is LSResourceResolver) {
                    try {
                        fResourceResolver = new DOMEntityResolverWrapper((LSResourceResolver) value);
                        EntityResolver = fResourceResolver;
                    }
                    catch (XMLConfigurationException) {}
                } else {
                    // REVISIT: type mismatch
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "FEATURE_NOT_SUPPORTED",
                                new object[] { name });
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
                return;
            }

            try {
                SetProperty(name, value);
            } catch (Exception) {

                string msg =
                    DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "FEATURE_NOT_SUPPORTED",
                            new object[] { name });
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);

            }
        }

        internal virtual XMLInputSource Dom2xmlInputSource(LSInput @is)
        {
            // need to wrap the LSInput with an XMLInputSource
            XMLInputSource xis = null;

            /**
             * An LSParser looks at inputs specified in LSInput in
             * the following order: characterStream, byteStream,
             * stringData, systemId, publicId. For consistency
             * have the same behaviour for XSLoader.
             */

            // check whether there is a Reader
            // according to DOM, we need to treat such reader as "UTF-16".
            if (@is.CharacterStream != null) {
                xis = new XMLInputSource(@is.PublicId, @is.SystemId,
                        @is.BaseURI, @is.CharacterStream,
                "UTF-16");
            }
            // check whether there is an InputStream
            else if (@is.ByteStream != null) {
                xis = new XMLInputSource(@is.PublicId, @is.SystemId,
                        @is.BaseURI, @is.ByteStream,
                        @is.Encoding);
            }
            // if there is a string data, use a StringReader
            // according to DOM, we need to treat such data as "UTF-16".
            else if (@is.StringData != null && @is.StringData.Length != 0) {
                xis = new XMLInputSource(@is.PublicId, @is.SystemId,
                        @is.BaseURI, new StringReader(@is.StringData),
                "UTF-16");
            }
            // otherwise, just use the public/system/base Ids
            else {
                xis = new XMLInputSource(@is.PublicId, @is.SystemId,
                        @is.BaseURI);
            }

            return xis;
        }

        // Implements XSElementDeclHelper interface
        public virtual XSElementDecl GetGlobalElementDecl(QName element)
        {
            SchemaGrammar sGrammar = fGrammarBucket.GetGrammar(element.uri);
            if (sGrammar != null) {
                return sGrammar.GetGlobalElementDecl(element.localpart);
            }
            return null;
        }
    }
}
