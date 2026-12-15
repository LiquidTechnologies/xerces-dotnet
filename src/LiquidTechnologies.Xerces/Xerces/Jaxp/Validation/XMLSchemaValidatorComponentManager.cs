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
// (org/apache/xerces/jaxp/validation/XMLSchemaValidatorComponentManager.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>An implementation of XMLComponentManager for a schema validator.</summary>
    internal sealed class XMLSchemaValidatorComponentManager : ParserConfigurationSettings, XMLComponentManager
    {
        // feature identifiers
        /// <summary>Feature identifier: schema validation.</summary>
        private static readonly string SCHEMA_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>Feature identifier: validation.</summary>
        private static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: use grammar pool only.</summary>
        private static readonly string USE_GRAMMAR_POOL_ONLY = Constants.XERCES_FEATURE_PREFIX + Constants.USE_GRAMMAR_POOL_ONLY_FEATURE;

        /// <summary>Feature identifier: whether to ignore xsi:type attributes until a global element declaration is encountered</summary>
        private static readonly string IGNORE_XSI_TYPE = Constants.XERCES_FEATURE_PREFIX + Constants.IGNORE_XSI_TYPE_FEATURE;

        /// <summary>Feature identifier: whether to ignore ID/IDREF errors</summary>
        private static readonly string ID_IDREF_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ID_IDREF_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore unparsed entity errors</summary>
        private static readonly string UNPARSED_ENTITY_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.UNPARSED_ENTITY_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore identity constraint errors</summary>
        private static readonly string IDENTITY_CONSTRAINT_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.IDC_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore type alternatives errors</summary>
        private static readonly string TYPE_ALTERNATIVES_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.TYPE_ALTERNATIVES_CHEKING_FEATURE;

        /// <summary>Feature identifier: whether to use full XPath 2.0 support for CTA processing</summary>
        private static readonly string CTA_FULL_XPATH_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.CTA_FULL_XPATH_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to allow comment and PI nodes to be visible during <assert> processing</summary>
        private static readonly string ASSERT_COMMENT_PI_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ASSERT_COMMENT_PI_CHECKING_FEATURE;

        /// <summary>Feature identifier: disallow DOCTYPE declaration</summary>
        internal static readonly string DISALLOW_DOCTYPE_DECL_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.DISALLOW_DOCTYPE_DECL_FEATURE;

        /// <summary>Feature identifier: expose schema normalized value</summary>
        private static readonly string NORMALIZE_DATA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_NORMALIZED_VALUE;

        /// <summary>Feature identifier: send element default value via characters()</summary>
        private static readonly string SCHEMA_ELEMENT_DEFAULT = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_ELEMENT_DEFAULT;

        /// <summary>Feature identifier: augment PSVI</summary>
        private static readonly string SCHEMA_AUGMENT_PSVI = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_AUGMENT_PSVI;

        // property identifiers
        /// <summary>Property identifier: entity manager.</summary>
        private static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        private static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        private static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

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

        /// <summary>Property identifier: grammar pool.</summary>
        private static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Property identifier: locale.</summary>
        private static readonly string LOCALE = Constants.XERCES_PROPERTY_PREFIX + Constants.LOCALE_PROPERTY;

        /// <summary>Property identifier: xml schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        //
        // Data
        //
        /// <summary>
        /// fConfigUpdated is set to true if there has been any change to the configuration settings,
        /// i.e a feature or a property was changed.
        /// </summary>
        private bool fConfigUpdated = true;

        /// <summary>
        /// Tracks whether the validator should use components from
        /// the grammar pool to the exclusion of all others.
        /// </summary>
        private bool fUseGrammarPoolOnly;

        /// <summary>Whether the XML Schema is 1.1 or not</summary>
        private readonly string fXSDVersion;

        /// <summary>Lookup map for components required for validation. *</summary>
        private readonly Hashtable fComponents = new Hashtable();

        //
        // Components
        //
        /// <summary>Entity manager.</summary>
        private readonly XMLEntityManager fEntityManager;

        /// <summary>Error reporter.</summary>
        private readonly XMLErrorReporter fErrorReporter;

        /// <summary>Namespace context.</summary>
        private readonly NamespaceContext fNamespaceContext;

        /// <summary>XML Schema validator.</summary>
        private readonly XMLSchemaValidatorImpl fSchemaValidator;

        /// <summary>Validation manager.</summary>
        private readonly ValidationManager fValidationManager;

        //
        // Configuration
        //
        /// <summary>Stores initial feature values for validator reset.</summary>
        private readonly Hashtable fInitFeatures = new Hashtable();

        /// <summary>Stores initial property values for validator reset.</summary>
        private readonly Hashtable fInitProperties = new Hashtable();

        /// <summary>Stores the initial security manager.</summary>
        private readonly SecurityManager fInitSecurityManager;

        //
        // User Objects
        //
        /// <summary>Application's ErrorHandler. *</summary>
        private ErrorHandler fErrorHandler = null;

        /// <summary>Application's LSResourceResolver.</summary>
        private LSResourceResolver fResourceResolver = null;

        /// <summary>Locale chosen by the application.</summary>
        private CultureInfo fLocale = null;

        /// <summary>Constructs a component manager suitable for Xerces' schema validator.</summary>
        public XMLSchemaValidatorComponentManager(XSGrammarPoolContainer grammarContainer)
        {

            // setup components
            fEntityManager = new XMLEntityManager();
            fComponents[ENTITY_MANAGER] = fEntityManager;

            fErrorReporter = new XMLErrorReporter();
            fComponents[ERROR_REPORTER] = fErrorReporter;

            fNamespaceContext = new NamespaceSupport();
            fComponents[NAMESPACE_CONTEXT] = fNamespaceContext;

            fSchemaValidator = new XMLSchemaValidatorImpl();
            fXSDVersion = grammarContainer.XMLSchemaVersion;
            fSchemaValidator.SetProperty(XML_SCHEMA_VERSION, fXSDVersion);
            fComponents[SCHEMA_VALIDATOR] = fSchemaValidator;

            fValidationManager = new ValidationManager();
            fComponents[VALIDATION_MANAGER] = fValidationManager;

            // setup other properties
            fComponents[ENTITY_RESOLVER] = null;
            fComponents[ERROR_HANDLER] = null;
            fComponents[SECURITY_MANAGER] = null;
            fComponents[SYMBOL_TABLE] = new SymbolTable();

            // setup grammar pool
            fComponents[XMLGRAMMAR_POOL] = grammarContainer.GrammarPool;
            fUseGrammarPoolOnly = grammarContainer.IsFullyComposed;

            // add schema message formatter to error reporter
            fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, new XSMessageFormatter());

            // add all recognized features and properties and apply their defaults
            string [] recognizedFeatures = {
                    DISALLOW_DOCTYPE_DECL_FEATURE,
                    NORMALIZE_DATA,
                    SCHEMA_ELEMENT_DEFAULT,
                    SCHEMA_AUGMENT_PSVI
            };
            AddRecognizedFeatures(recognizedFeatures);
            fFeatures[DISALLOW_DOCTYPE_DECL_FEATURE] = false;
            fFeatures[NORMALIZE_DATA] = false;
            fFeatures[SCHEMA_ELEMENT_DEFAULT] = false;
            fFeatures[SCHEMA_AUGMENT_PSVI] = true;

            AddRecognizedParamsAndSetDefaults(fEntityManager, grammarContainer);
            AddRecognizedParamsAndSetDefaults(fErrorReporter, grammarContainer);
            AddRecognizedParamsAndSetDefaults(fSchemaValidator, grammarContainer);

            // if the secure processing feature is set to true, add a security manager to the configuration
            bool? secureProcessing = grammarContainer.GetFeature(XMLConstants.FEATURE_SECURE_PROCESSING);
            if (true.Equals(secureProcessing)) {
                fInitSecurityManager = new SecurityManager();
            }
            else {
                fInitSecurityManager = null;
            }
            fComponents[SECURITY_MANAGER] = fInitSecurityManager;

            /* TODO: are other XMLSchemaValidator default values never set?
             * Initial investigation indicates that they aren't set, but
             * that they all have default values of false, so it works out
             * anyway -PM
             */
            fFeatures[IGNORE_XSI_TYPE] = false;
            fFeatures[ID_IDREF_CHECKING] = true;
            fFeatures[IDENTITY_CONSTRAINT_CHECKING] = true;
            fFeatures[UNPARSED_ENTITY_CHECKING] = true;
            fFeatures[TYPE_ALTERNATIVES_CHECKING] = true;
            fFeatures[CTA_FULL_XPATH_CHECKING] = false;
            fFeatures[ASSERT_COMMENT_PI_CHECKING] = false;
        }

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
            if (PARSER_SETTINGS.Equals(featureId, StringComparison.Ordinal)) {
                return fConfigUpdated;
            }
            else if (VALIDATION.Equals(featureId, StringComparison.Ordinal) || SCHEMA_VALIDATION.Equals(featureId, StringComparison.Ordinal)) {
                return true;
            }
            else if (USE_GRAMMAR_POOL_ONLY.Equals(featureId, StringComparison.Ordinal)) {
                return fUseGrammarPoolOnly;
            }
            else if (XMLConstants.FEATURE_SECURE_PROCESSING.Equals(featureId, StringComparison.Ordinal)) {
                return GetProperty(SECURITY_MANAGER) != null;
            }
            return base.GetFeature(featureId);
        }

        /// <summary>Set the state of a feature.</summary>
        /// <param name="featureId">The unique identifier (URI) of the feature.</param>
        /// <param name="state">The requested state of the feature (true or false).</param>
        /// <exception cref="XMLConfigurationException">If the requested feature is not known.</exception>
        public override void SetFeature(string featureId, bool value)
        {
            if (PARSER_SETTINGS.Equals(featureId, StringComparison.Ordinal)) {
                throw new XMLConfigurationException(XMLConfigurationException.NOT_SUPPORTED, featureId);
            }
            else if (value == false && (VALIDATION.Equals(featureId, StringComparison.Ordinal) || SCHEMA_VALIDATION.Equals(featureId, StringComparison.Ordinal))) {
                throw new XMLConfigurationException(XMLConfigurationException.NOT_SUPPORTED, featureId);
            }
            else if (USE_GRAMMAR_POOL_ONLY.Equals(featureId, StringComparison.Ordinal) && value != fUseGrammarPoolOnly) {
                throw new XMLConfigurationException(XMLConfigurationException.NOT_SUPPORTED, featureId);
            }
            if (XMLConstants.FEATURE_SECURE_PROCESSING.Equals(featureId, StringComparison.Ordinal)) {
                SetProperty(SECURITY_MANAGER, value ? new SecurityManager() : null);
                return;
            }
            fConfigUpdated = true;
            fEntityManager.SetFeature(featureId, value);
            fErrorReporter.SetFeature(featureId, value);
            fSchemaValidator.SetFeature(featureId, value);
            if (!fInitFeatures.ContainsKey(featureId)) {
                bool current = base.GetFeature(featureId);
                fInitFeatures[featureId] = current ? true : false;
            }
            base.SetFeature(featureId, value);
        }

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
            else if (XML_SCHEMA_VERSION.Equals(propertyId, StringComparison.Ordinal)) {
                return fXSDVersion;
            }
            object component = fComponents[propertyId];
            if (component != null) {
                return component;
            }
            else if (fComponents.ContainsKey(propertyId)) {
                return null;
            }
            return base.GetProperty(propertyId);
        }

        /// <summary>Sets the state of a property.</summary>
        /// <param name="propertyId">The unique identifier (URI) of the property.</param>
        /// <param name="value">The requested state of the property.</param>
        /// <exception cref="XMLConfigurationException">If the requested property is not known.</exception>
        public override void SetProperty(string propertyId, object value)
        {
            if ( ENTITY_MANAGER.Equals(propertyId, StringComparison.Ordinal) || ERROR_REPORTER.Equals(propertyId, StringComparison.Ordinal) ||
                 NAMESPACE_CONTEXT.Equals(propertyId, StringComparison.Ordinal) || SCHEMA_VALIDATOR.Equals(propertyId, StringComparison.Ordinal) ||
                 SYMBOL_TABLE.Equals(propertyId, StringComparison.Ordinal) || VALIDATION_MANAGER.Equals(propertyId, StringComparison.Ordinal) ||
                 XMLGRAMMAR_POOL.Equals(propertyId, StringComparison.Ordinal) || XML_SCHEMA_VERSION.Equals(propertyId, StringComparison.Ordinal)) {
                throw new XMLConfigurationException(XMLConfigurationException.NOT_SUPPORTED, propertyId);
            }
            fConfigUpdated = true;
            fEntityManager.SetProperty(propertyId, value);
            fErrorReporter.SetProperty(propertyId, value);
            fSchemaValidator.SetProperty(propertyId, value);
            if (ENTITY_RESOLVER.Equals(propertyId, StringComparison.Ordinal) || ERROR_HANDLER.Equals(propertyId, StringComparison.Ordinal) ||
                    SECURITY_MANAGER.Equals(propertyId, StringComparison.Ordinal)) {
                fComponents[propertyId] = value;
                return;
            }
            else if (LOCALE.Equals(propertyId, StringComparison.Ordinal)) {
                Locale = (CultureInfo) value;
                fComponents[propertyId] = value;
                return;
            }
            if (!fInitProperties.ContainsKey(propertyId)) {
                fInitProperties[propertyId] = base.GetProperty(propertyId);
            }
            base.SetProperty(propertyId, value);
        }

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
        public void AddRecognizedParamsAndSetDefaults(XMLComponent component, XSGrammarPoolContainer grammarContainer)
        {

            // register component's recognized features
            string[] recognizedFeatures = component.RecognizedFeatures;
            AddRecognizedFeatures(recognizedFeatures);

            // register component's recognized properties
            string[] recognizedProperties = component.RecognizedProperties;
            AddRecognizedProperties(recognizedProperties);

            // set default values
            SetFeatureDefaults(component, recognizedFeatures, grammarContainer);
            SetPropertyDefaults(component, recognizedProperties);
        }

        /// <summary>Calls reset on each of the components owned by this component manager. *</summary>
        public void Reset()
        {
            fNamespaceContext.Reset();
            fValidationManager.Reset();
            fEntityManager.Reset(this);
            fErrorReporter.Reset(this);
            fSchemaValidator.Reset(this);
            // Mark configuration as fixed.
            fConfigUpdated = false;
        }

        internal void CheckDoctype(XMLLocator locator)
        {
            if (GetFeature(DISALLOW_DOCTYPE_DECL_FEATURE)) {
                if (fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                    fErrorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, new XMLMessageFormatter());
                }
                string message = fErrorReporter.ReportError(locator, XMLMessageFormatter.XML_DOMAIN,
                        "DoctypeNotAllowed", null, XMLErrorReporter.SEVERITY_FATAL_ERROR);
                throw new XMLParseException(locator, message);
            }
        }

        internal ErrorHandler ErrorHandler
        {
            get
            {
                return fErrorHandler;
            }
            set
            {
                fErrorHandler = value;
                SetProperty(ERROR_HANDLER, (value != null) ? new ErrorHandlerWrapper(value) :
                        new ErrorHandlerWrapper(DraconianErrorHandler.GetInstance()));
            }
        }

        public LSResourceResolver ResourceResolver
        {
            get
            {
                return fResourceResolver;
            }
            internal set
            {
                fResourceResolver = value;
                SetProperty(ENTITY_RESOLVER, new DOMEntityResolverWrapper(value));
            }
        }

        internal CultureInfo Locale
        {
            get
            {
                return fLocale;
            }
            set
            {
                fLocale = value;
                fErrorReporter.Locale = value;
            }
        }

        /// <summary>Cleans out configuration, restoring it to its initial state.</summary>
        internal void RestoreInitialState()
        {
            fConfigUpdated = true;

            // Remove error resolver and error handler
            fComponents[ENTITY_RESOLVER] = null;
            fComponents[ERROR_HANDLER] = null;

            // Restore initial security manager
            fComponents[SECURITY_MANAGER] = fInitSecurityManager;

            // Set the Locale back to null.
            Locale = null;
            fComponents[LOCALE] = null;

            // Reset feature and property values to their initial values
            if (!fInitFeatures.JavaIsEmpty()) {
                Iterator iter = fInitFeatures.ToIterator();
                while (iter.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) iter.Next();
                    string name = (string) entry.Key;
                    bool value = ((bool?) entry.Value).Value;
                    base.SetFeature(name, value);
                }
                fInitFeatures.Clear();
            }
            if (!fInitProperties.JavaIsEmpty()) {
                Iterator iter = fInitProperties.ToIterator();
                while (iter.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) iter.Next();
                    string name = (string) entry.Key;
                    object value = entry.Value;
                    base.SetProperty(name, value);
                }
                fInitProperties.Clear();
            }
        }

        /// <summary>Sets feature defaults for the given component on this configuration.</summary>
        private void SetFeatureDefaults(XMLComponent component, string[] recognizedFeatures, XSGrammarPoolContainer grammarContainer)
        {
            if (recognizedFeatures != null) {
                for (int i = 0; i < recognizedFeatures.Length; ++i) {
                    string featureId = recognizedFeatures[i];
                    bool? state = grammarContainer.GetFeature(featureId);
                    if (state == null) {
                        state = component.GetFeatureDefault(featureId);
                    }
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
        }

        /// <summary>Sets property defaults for the given component on this configuration.</summary>
        private void SetPropertyDefaults(XMLComponent component, string[] recognizedProperties)
        {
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
    }
}
