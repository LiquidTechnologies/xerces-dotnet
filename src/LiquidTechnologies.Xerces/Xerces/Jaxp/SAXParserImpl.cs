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
// (org/apache/xerces/jaxp/SAXParserImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Jaxp.JAXPConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>
    /// This is the implementation specific class for the
    /// <c>javax.xml.parsers.SAXParser</c>.
    /// </summary>
    public class SAXParserImpl : LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.SAXParser, PSVIProvider
    {
        /// <summary>Feature identifier: namespaces.</summary>
        private static readonly string NAMESPACES_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: namespace prefixes.</summary>
        private static readonly string NAMESPACE_PREFIXES_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACE_PREFIXES_FEATURE;

        /// <summary>Feature identifier: validation.</summary>
        private static readonly string VALIDATION_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: XML Schema validation</summary>
        private static readonly string XMLSCHEMA_VALIDATION_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>Feature identifier: XInclude processing</summary>
        private static readonly string XINCLUDE_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FEATURE;

        /// <summary>Property identifier: security manager.</summary>
        private static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: XML Schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        private readonly JAXPSAXParser xmlReader;

        private string schemaLanguage = null;

        // null means DTD
        private readonly Schema grammar;

        private readonly XMLComponent fSchemaValidator;

        private readonly XMLComponentManager fSchemaValidatorComponentManager;

        private readonly ValidationManager fSchemaValidationManager;

        private readonly UnparsedEntityHandler fUnparsedEntityHandler;

        /// <summary>Initial ErrorHandler</summary>
        private readonly ErrorHandler fInitErrorHandler;

        /// <summary>Initial EntityResolver</summary>
        private readonly EntityResolver fInitEntityResolver;

        /// <summary>Create a SAX parser with the associated features</summary>
        /// <param name="features">Hashtable of SAX features, may be null</param>
        internal SAXParserImpl(SAXParserFactoryImpl spf, IDictionary features) : this(spf, features, false)
        {
        }

        /// <summary>Create a SAX parser with the associated features</summary>
        /// <param name="features">Hashtable of SAX features, may be null</param>
        internal SAXParserImpl(SAXParserFactoryImpl spf, IDictionary features, bool secureProcessing)
        {
            // Instantiate a SAXParser directly and not through SAX so that we use the right ClassLoader
            xmlReader = new JAXPSAXParser(this);

            // JAXP "namespaceAware" == SAX Namespaces feature
            // Note: there is a compatibility problem here with default values:
            // JAXP default is false while SAX 2 default is true!
            xmlReader.SetFeature0(NAMESPACES_FEATURE, spf.IsNamespaceAware);

            // SAX "namespaces" and "namespace-prefixes" features should not
            // both be false.  We make them opposite for backward compatibility
            // since JAXP 1.0 apps may want to receive xmlns* attributes.
            xmlReader.SetFeature0(NAMESPACE_PREFIXES_FEATURE, !spf.IsNamespaceAware);

            // Avoid setting the XInclude processing feature if the value is false.
            // This will keep the configuration from throwing an exception if it
            // does not support XInclude.
            if (spf.IsXIncludeAware) {
                xmlReader.SetFeature0(XINCLUDE_FEATURE, true);
            }

            // If the secure processing feature is on set a security manager.
            if (secureProcessing) {
                xmlReader.SetProperty0(SECURITY_MANAGER, new SecurityManager());
            }

            // Set application's features, followed by validation features.
            SetFeatures(features);

            // If validating, provide a default ErrorHandler that prints
            // validation errors with a warning telling the user to set an
            // ErrorHandler.
            if (spf.IsValidating) {
                fInitErrorHandler = new DefaultValidationErrorHandler();
                xmlReader.ErrorHandler = fInitErrorHandler;
            }
            else {
                fInitErrorHandler = xmlReader.ErrorHandler;
            }
            xmlReader.SetFeature0(VALIDATION_FEATURE, spf.IsValidating);

            // Get the Schema object from the factory
            this.grammar = spf.Schema;
            if (grammar != null) {
                XMLParserConfiguration config = xmlReader.XMLParserConfiguration;
                XMLComponent validatorComponent = null;
                /** For Xerces grammars, use built-in schema validator. **/
                if (grammar is XSGrammarPoolContainer) {
                    string xmlSchemaVersion = ((XSGrammarPoolContainer) grammar).XMLSchemaVersion;
                    validatorComponent = new XMLSchemaValidatorImpl();
                    if ((Constants.W3C_XML_SCHEMA11_NS_URI).Equals(xmlSchemaVersion, StringComparison.Ordinal)) {
                        validatorComponent.SetProperty(XML_SCHEMA_VERSION, Constants.W3C_XML_SCHEMA11_NS_URI);
                    }
                    fSchemaValidationManager = new ValidationManager();
                    fUnparsedEntityHandler = new UnparsedEntityHandler(fSchemaValidationManager);
                    config.DTDHandler = fUnparsedEntityHandler;
                    fUnparsedEntityHandler.DTDHandler = xmlReader;
                    xmlReader.DTDSource = fUnparsedEntityHandler;
                    fSchemaValidatorComponentManager = new SchemaValidatorConfiguration(config,
                            (XSGrammarPoolContainer) grammar, fSchemaValidationManager);
                }
                /** For third party grammars, use the JAXP validator component. **/
                else {
                    validatorComponent = new JAXPValidatorComponent(grammar.NewValidatorHandler());
                    fSchemaValidationManager = null;
                    fUnparsedEntityHandler = null;
                    fSchemaValidatorComponentManager = config;
                }
                config.AddRecognizedFeatures(validatorComponent.RecognizedFeatures);
                config.AddRecognizedProperties(validatorComponent.RecognizedProperties);
                config.DocumentHandler = (XMLDocumentHandler) validatorComponent;
                ((XMLDocumentSource)validatorComponent).DocumentHandler = xmlReader;
                xmlReader.DocumentSource = (XMLDocumentSource) validatorComponent;
                fSchemaValidator = validatorComponent;
            }
            else {
                fSchemaValidationManager = null;
                fUnparsedEntityHandler = null;
                fSchemaValidatorComponentManager = null;
                fSchemaValidator = null;
            }

            // Initial EntityResolver
            fInitEntityResolver = xmlReader.EntityResolver;
        }

        /// <summary>
        /// Set any features of our XMLReader based on any features set on the
        /// SAXParserFactory.
        ///
        /// XXX Does not handle possible conflicts between SAX feature names and
        /// JAXP specific feature names, eg. SAXParserFactory.isValidating()
        /// </summary>
        private void SetFeatures(IDictionary features)
        {
            if (features != null) {
                Iterator entries = features.ToIterator();
                while (entries.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) entries.Next();
                    string feature = (string) entry.Key;
                    bool value = ((bool?) entry.Value).Value;
                    xmlReader.SetFeature0(feature, value);
                }
            }
        }

        public override Parser Parser
        {
            get
            {
                // Xerces2 AbstractSAXParser implements SAX1 Parser
                // assert(xmlReader instanceof Parser);
                return (Parser) xmlReader;
            }
        }

        /// <summary>
        /// Returns the XMLReader that is encapsulated by the implementation of
        /// this class.
        /// </summary>
        public override XMLReader XMLReader
        {
            get
            {
                return xmlReader;
            }
        }

        public override bool IsNamespaceAware
        {
            get
            {
                try {
                    return xmlReader.GetFeature(NAMESPACES_FEATURE);
                }
                catch (SAXException x) {
                    throw new InvalidOperationException(x.Message);
                }
            }
        }

        public override bool IsValidating
        {
            get
            {
                try {
                    return xmlReader.GetFeature(VALIDATION_FEATURE);
                }
                catch (SAXException x) {
                    throw new InvalidOperationException(x.Message);
                }
            }
        }

        /// <summary>Gets the XInclude processing mode for this parser</summary>
        /// <returns>the state of XInclude processing mode</returns>
        public override bool IsXIncludeAware
        {
            get
            {
                try {
                    return xmlReader.GetFeature(XINCLUDE_FEATURE);
                }
                catch (SAXException) {
                    return false;
                }
            }
        }

        /// <summary>
        /// Sets the particular property in the underlying implementation of
        /// org.xml.sax.XMLReader.
        /// </summary>
        public override void SetProperty(string name, object value)
        {
            xmlReader.SetProperty(name, value);
        }

        /// <summary>
        /// returns the particular property requested for in the underlying
        /// implementation of org.xml.sax.XMLReader.
        /// </summary>
        public override object GetProperty(string name)
        {
            return xmlReader.GetProperty(name);
        }

        public override void Parse(InputSource @is, DefaultHandler dh)
        {
            if (@is == null) {
                throw new ArgumentException();
            }
            if (dh != null) {
                xmlReader.ContentHandler = dh;
                xmlReader.EntityResolver = dh;
                xmlReader.ErrorHandler = dh;
                xmlReader.DTDHandler = dh;
                xmlReader.SetDocumentHandler(null);
            }
            xmlReader.Parse(@is);
        }

        public override void Parse(InputSource @is, HandlerBase hb)
        {
            if (@is == null) {
                throw new ArgumentException();
            }
            if (hb != null) {
                xmlReader.SetDocumentHandler(hb);
                xmlReader.EntityResolver = hb;
                xmlReader.ErrorHandler = hb;
                xmlReader.DTDHandler = hb;
                xmlReader.ContentHandler = null;
            }
            xmlReader.Parse(@is);
        }

        public override Schema Schema
        {
            get
            {
                return grammar;
            }
        }

        public override void Reset()
        {
            try {
                /** Restore initial values of features and properties. **/
                xmlReader.RestoreInitState();
            }
            catch (SAXException) {
                // This should never happen. We only store recognized
                // features and properties in the hash maps. For now
                // just ignore it.
            }
            /** Restore various handlers. **/
            xmlReader.ContentHandler = null;
            xmlReader.DTDHandler = null;
            if (xmlReader.ErrorHandler != fInitErrorHandler) {
                xmlReader.ErrorHandler = fInitErrorHandler;
            }
            if (xmlReader.EntityResolver != fInitEntityResolver) {
                xmlReader.EntityResolver = fInitEntityResolver;
            }
        }

        /*
        * PSVIProvider methods
        */
        public virtual ElementPSVI ElementPSVI
        {
            get
            {
                return ((PSVIProvider)xmlReader).ElementPSVI;
            }
        }

        public virtual AttributePSVI GetAttributePSVI(int index)
        {
            return ((PSVIProvider)xmlReader).GetAttributePSVI(index);
        }

        public virtual AttributePSVI GetAttributePSVIByName(string uri, string localname)
        {
            return ((PSVIProvider)xmlReader).GetAttributePSVIByName(uri, localname);
        }

        /// <summary>
        /// Extension of SAXParser. This class tracks changes to
        /// features and properties to allow the parser to be reset to
        /// its initial state.
        /// </summary>
        public class JAXPSAXParser : LiquidTechnologies.Xerces.Parsers.SAXParser
        {
            private readonly Hashtable fInitFeatures = new Hashtable();

            private readonly Hashtable fInitProperties = new Hashtable();

            private readonly SAXParserImpl fSAXParser;

            public JAXPSAXParser() : this(null)
            {
            }

            internal JAXPSAXParser(SAXParserImpl saxParser) : base()
            {

                fSAXParser = saxParser;
            }

            /// <summary>
            /// Override SAXParser's setFeature method to track the initial state
            /// of features. This keeps us from affecting the performance of the
            /// SAXParser when it is created with XMLReaderFactory.
            /// </summary>
            [MethodImpl(MethodImplOptions.Synchronized)]
            public override void SetFeature(string name, bool value)
            {
                if (name == null) {
                    // TODO: Add localized error message.
                    throw new NullReferenceException();
                }
                if (name.Equals(XMLConstants.FEATURE_SECURE_PROCESSING, StringComparison.Ordinal)) {
                    try {
                        SetProperty(SECURITY_MANAGER, value ? new SecurityManager() : null);
                    }
                    catch (SAXNotRecognizedException) {
                        // If the property is not supported
                        // re-throw the exception if the value is true.
                        if (value) {
                            throw;
                        }
                    }
                    catch (SAXNotSupportedException) {
                        // If the property is not supported
                        // re-throw the exception if the value is true.
                        if (value) {
                            throw;
                        }
                    }
                    return;
                }
                if (!fInitFeatures.ContainsKey(name)) {
                    bool current = base.GetFeature(name);
                    fInitFeatures[name] = current ? true : false;
                }
                /** Forward feature to the schema validator if there is one. **/
                if (fSAXParser != null && fSAXParser.fSchemaValidator != null) {
                    SetSchemaValidatorFeature(name, value);
                }
                base.SetFeature(name, value);
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override bool GetFeature(string name)
            {
                if (name == null) {
                    // TODO: Add localized error message.
                    throw new NullReferenceException();
                }
                if (name.Equals(XMLConstants.FEATURE_SECURE_PROCESSING, StringComparison.Ordinal)) {
                    try {
                        return (base.GetProperty(SECURITY_MANAGER) != null);
                    }
                    // If the property is not supported the value must be false.
                    catch (SAXException) {
                        return false;
                    }
                }
                return base.GetFeature(name);
            }

            /// <summary>
            /// Override SAXParser's setProperty method to track the initial state
            /// of properties. This keeps us from affecting the performance of the
            /// SAXParser when it is created with XMLReaderFactory.
            /// </summary>
            [MethodImpl(MethodImplOptions.Synchronized)]
            public override void SetProperty(string name, object value)
            {
                if (name == null) {
                    // TODO: Add localized error message.
                    throw new NullReferenceException();
                }
                if (fSAXParser != null) {
                    // JAXP 1.2 support
                    if (JAXP_SCHEMA_LANGUAGE.Equals(name, StringComparison.Ordinal)) {
                        // The spec says if a schema is given via SAXParserFactory
                        // the JAXP 1.2 properties shouldn't be allowed.
                        if (fSAXParser.grammar != null) {
                            throw new SAXNotSupportedException(
                                    SAXMessageFormatter.FormatMessage(fConfiguration.Locale, "schema-already-specified", new object[] {name}));
                        }
                        if ( W3C_XML_SCHEMA.Equals(value) ) {
                            //None of the properties will take effect till the setValidating(true) has been called
                            if( fSAXParser.IsValidating ) {
                                fSAXParser.schemaLanguage = W3C_XML_SCHEMA;
                                SetFeature(XMLSCHEMA_VALIDATION_FEATURE, true);
                                // this will allow the parser not to emit DTD-related
                                // errors, as the spec demands
                                if (!fInitProperties.ContainsKey(JAXP_SCHEMA_LANGUAGE)) {
                                    fInitProperties[JAXP_SCHEMA_LANGUAGE] = base.GetProperty(JAXP_SCHEMA_LANGUAGE);
                                }
                                base.SetProperty(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
                            }

                        }
                        else if (value == null) {
                            fSAXParser.schemaLanguage = null;
                            SetFeature(XMLSCHEMA_VALIDATION_FEATURE, false);
                        }
                        else {
                            // REVISIT: It would be nice if we could format this message
                            // using a user specified locale as we do in the underlying
                            // XMLReader -- mrglavas
                            throw new SAXNotSupportedException(
                                SAXMessageFormatter.FormatMessage(fConfiguration.Locale, "schema-not-supported", null));
                        }
                        return;
                    }
                    else if (JAXP_SCHEMA_SOURCE.Equals(name, StringComparison.Ordinal)) {
                        // The spec says if a schema is given via SAXParserFactory
                        // the JAXP 1.2 properties shouldn't be allowed.
                        if (fSAXParser.grammar != null) {
                            throw new SAXNotSupportedException(
                                    SAXMessageFormatter.FormatMessage(fConfiguration.Locale, "schema-already-specified", new object[] {name}));
                        }
                        if (fSAXParser.IsValidating) {
                            string val = (string)GetProperty(JAXP_SCHEMA_LANGUAGE);
                            if ( val != null && W3C_XML_SCHEMA.Equals(val, StringComparison.Ordinal) ) {
                                if (!fInitProperties.ContainsKey(JAXP_SCHEMA_SOURCE)) {
                                    fInitProperties[JAXP_SCHEMA_SOURCE] = base.GetProperty(JAXP_SCHEMA_SOURCE);
                                }
                                base.SetProperty(name, value);
                            }
                            else {
                                throw new SAXNotSupportedException(
                                    SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                                    "jaxp-order-not-supported",
                                    new object[] {JAXP_SCHEMA_LANGUAGE, JAXP_SCHEMA_SOURCE}));
                            }
                        }
                        return;
                    }
                }
                if (!fInitProperties.ContainsKey(name)) {
                    fInitProperties[name] = base.GetProperty(name);
                }
                /** Forward property to the schema validator if there is one. **/
                if (fSAXParser != null && fSAXParser.fSchemaValidator != null) {
                    SetSchemaValidatorProperty(name, value);
                }
                base.SetProperty(name, value);
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override object GetProperty(string name)
            {
                if (name == null) {
                    // TODO: Add localized error message.
                    throw new NullReferenceException();
                }
                if (fSAXParser != null && JAXP_SCHEMA_LANGUAGE.Equals(name, StringComparison.Ordinal)) {
                    // JAXP 1.2 support
                    return fSAXParser.schemaLanguage;
                }
                return base.GetProperty(name);
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            internal virtual void RestoreInitState()
            {
                Iterator iter;
                if (!fInitFeatures.JavaIsEmpty()) {
                    iter = fInitFeatures.ToIterator();
                    while (iter.HasNext()) {
                        DictionaryEntry entry = (DictionaryEntry) iter.Next();
                        string name = (string) entry.Key;
                        bool value = ((bool?) entry.Value).Value;
                        base.SetFeature(name, value);
                    }
                    fInitFeatures.Clear();
                }
                if (!fInitProperties.JavaIsEmpty()) {
                    iter = fInitProperties.ToIterator();
                    while (iter.HasNext()) {
                        DictionaryEntry entry = (DictionaryEntry) iter.Next();
                        string name = (string) entry.Key;
                        object value = entry.Value;
                        base.SetProperty(name, value);
                    }
                    fInitProperties.Clear();
                }
            }

            public override void Parse(InputSource inputSource)
            {
                if (fSAXParser != null && fSAXParser.fSchemaValidator != null) {
                    if (fSAXParser.fSchemaValidationManager != null) {
                        fSAXParser.fSchemaValidationManager.Reset();
                        fSAXParser.fUnparsedEntityHandler.Reset();
                    }
                    ResetSchemaValidator();
                }
                base.Parse(inputSource);
            }

            public override void Parse(string systemId)
            {
                if (fSAXParser != null && fSAXParser.fSchemaValidator != null) {
                    if (fSAXParser.fSchemaValidationManager != null) {
                        fSAXParser.fSchemaValidationManager.Reset();
                        fSAXParser.fUnparsedEntityHandler.Reset();
                    }
                    ResetSchemaValidator();
                }
                base.Parse(systemId);
            }

            internal virtual XMLParserConfiguration XMLParserConfiguration
            {
                get
                {
                    return fConfiguration;
                }
            }

            internal virtual void SetFeature0(string name, bool value)
            {
                base.SetFeature(name, value);
            }

            internal virtual bool GetFeature0(string name)
            {
                return base.GetFeature(name);
            }

            internal virtual void SetProperty0(string name, object value)
            {
                base.SetProperty(name, value);
            }

            internal virtual object GetProperty0(string name)
            {
                return base.GetProperty(name);
            }

            private void SetSchemaValidatorFeature(string name, bool value)
            {
                try {
                    fSAXParser.fSchemaValidator.SetFeature(name, value);
                }
                // This should never be thrown from the schema validator.
                catch (XMLConfigurationException e) {
                    string identifier = e.Identifier;
                    if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                        throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                            "feature-not-recognized", new object [] {identifier}));
                    }
                    else {
                        throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                            "feature-not-supported", new object [] {identifier}));
                    }
                }
            }

            private void SetSchemaValidatorProperty(string name, object value)
            {
                try {
                    fSAXParser.fSchemaValidator.SetProperty(name, value);
                }
                // This should never be thrown from the schema validator.
                catch (XMLConfigurationException e) {
                    string identifier = e.Identifier;
                    if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                        throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                            "property-not-recognized", new object [] {identifier}));
                    }
                    else {
                        throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fConfiguration.Locale,
                            "property-not-supported", new object [] {identifier}));
                    }
                }
            }

            private void ResetSchemaValidator()
            {
                try {
                    fSAXParser.fSchemaValidator.Reset(fSAXParser.fSchemaValidatorComponentManager);
                }
                // This should never be thrown from the schema validator.
                catch (XMLConfigurationException e) {
                    throw new SAXException(e);
                }
            }
        }
    }
}
