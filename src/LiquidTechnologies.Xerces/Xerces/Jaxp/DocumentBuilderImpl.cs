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
// (org/apache/xerces/jaxp/DocumentBuilderImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Jaxp.JAXPConstants;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>A DocumentBuilder that can be used to create a DOM Document from XML.</summary>
    public class DocumentBuilderImpl : DocumentBuilder
    {
        /// <summary>Feature identifier: namespaces.</summary>
        private static readonly string NAMESPACES_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: include ignorable white space.</summary>
        private static readonly string INCLUDE_IGNORABLE_WHITESPACE = Constants.XERCES_FEATURE_PREFIX + Constants.INCLUDE_IGNORABLE_WHITESPACE;

        /// <summary>Feature identifier: create entiry ref nodes feature.</summary>
        private static readonly string CREATE_ENTITY_REF_NODES_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.CREATE_ENTITY_REF_NODES_FEATURE;

        /// <summary>Feature identifier: include comments feature.</summary>
        private static readonly string INCLUDE_COMMENTS_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.INCLUDE_COMMENTS_FEATURE;

        /// <summary>Feature identifier: create cdata nodes feature.</summary>
        private static readonly string CREATE_CDATA_NODES_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.CREATE_CDATA_NODES_FEATURE;

        /// <summary>Feature identifier: XInclude processing</summary>
        private static readonly string XINCLUDE_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FEATURE;

        /// <summary>feature identifier: XML Schema validation</summary>
        private static readonly string XMLSCHEMA_VALIDATION_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>Feature identifier: validation</summary>
        private static readonly string VALIDATION_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Property identifier: security manager.</summary>
        private static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: XML Schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        private readonly DOMParser domParser;

        private readonly Schema grammar;

        private readonly XMLComponent fSchemaValidator;

        private readonly XMLComponentManager fSchemaValidatorComponentManager;

        private readonly ValidationManager fSchemaValidationManager;

        private readonly UnparsedEntityHandler fUnparsedEntityHandler;

        /// <summary>Initial ErrorHandler</summary>
        private readonly ErrorHandler fInitErrorHandler;

        /// <summary>Initial EntityResolver</summary>
        private readonly EntityResolver fInitEntityResolver;

        internal DocumentBuilderImpl(DocumentBuilderFactoryImpl dbf, IDictionary dbfAttrs, IDictionary features) : this(dbf, dbfAttrs, features, false)
        {
        }

        internal DocumentBuilderImpl(DocumentBuilderFactoryImpl dbf, IDictionary dbfAttrs, IDictionary features, bool secureProcessing)
        {
            domParser = new DOMParser();

            // If validating, provide a default ErrorHandler that prints
            // validation errors with a warning telling the user to set an
            // ErrorHandler
            if (dbf.IsValidating) {
                fInitErrorHandler = new DefaultValidationErrorHandler();
                SetErrorHandler(fInitErrorHandler);
            }
            else {
                fInitErrorHandler = domParser.ErrorHandler;
            }

            domParser.SetFeature(VALIDATION_FEATURE, dbf.IsValidating);

            // "namespaceAware" == SAX Namespaces feature
            domParser.SetFeature(NAMESPACES_FEATURE, dbf.IsNamespaceAware);

            // Set various parameters obtained from DocumentBuilderFactory
            domParser.SetFeature(INCLUDE_IGNORABLE_WHITESPACE,
                    !dbf.IsIgnoringElementContentWhitespace);
            domParser.SetFeature(CREATE_ENTITY_REF_NODES_FEATURE,
                    !dbf.IsExpandEntityReferences);
            domParser.SetFeature(INCLUDE_COMMENTS_FEATURE,
                    !dbf.IsIgnoringComments);
            domParser.SetFeature(CREATE_CDATA_NODES_FEATURE,
                    !dbf.IsCoalescing);

            // Avoid setting the XInclude processing feature if the value is false.
            // This will keep the configuration from throwing an exception if it
            // does not support XInclude.
            if (dbf.IsXIncludeAware) {
                domParser.SetFeature(XINCLUDE_FEATURE, true);
            }

            // If the secure processing feature is on set a security manager.
            if (secureProcessing) {
                domParser.SetProperty(SECURITY_MANAGER, new SecurityManager());
            }

            this.grammar = dbf.Schema;
            if (grammar != null) {
                XMLParserConfiguration config = domParser.XMLParserConfiguration;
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
                    fUnparsedEntityHandler.DTDHandler = domParser;
                    domParser.DTDSource = fUnparsedEntityHandler;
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
                ((XMLDocumentSource)validatorComponent).DocumentHandler = domParser;
                domParser.DocumentSource = (XMLDocumentSource) validatorComponent;
                fSchemaValidator = validatorComponent;
            }
            else {
                fSchemaValidationManager = null;
                fUnparsedEntityHandler = null;
                fSchemaValidatorComponentManager = null;
                fSchemaValidator = null;
            }

            // Set features
            SetFeatures(features);

            // Set attributes
            SetDocumentBuilderFactoryAttributes(dbfAttrs);

            // Initial EntityResolver
            fInitEntityResolver = domParser.EntityResolver;
        }

        private void SetFeatures(IDictionary features)
        {
            if (features != null) {
                Iterator entries = features.ToIterator();
                while (entries.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) entries.Next();
                    string feature = (string) entry.Key;
                    bool value = ((bool?) entry.Value).Value;
                    domParser.SetFeature(feature, value);
                }
            }
        }

        /// <summary>
        /// Set any DocumentBuilderFactory attributes of our underlying DOMParser.
        ///
        ///
        /// Note: code does not handle possible conflicts between DOMParser
        /// attribute names and JAXP specific attribute names,
        /// eg; <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilderFactory.SetValidating"/>
        ///
        /// </summary>
        /// <param name="dbfAttrs">attributes to set on the underlying DOMParser</param>
        private void SetDocumentBuilderFactoryAttributes(IDictionary dbfAttrs)
        {
            if (dbfAttrs == null) {
                // Nothing to do
                return;
            }

            Iterator entries = dbfAttrs.ToIterator();
            while (entries.HasNext()) {
                DictionaryEntry entry = (DictionaryEntry) entries.Next();
                string name = (string) entry.Key;
                object val = entry.Value;
                if (val is bool) {
                    // Assume feature
                    domParser.SetFeature(name, ((bool?)val).Value);
                } else {
                    // Assume property
                    if (JAXP_SCHEMA_LANGUAGE.Equals(name, StringComparison.Ordinal)) {
                        // JAXP 1.2 support
                        //None of the properties will take effect till the setValidating(true) has been called
                        if ( W3C_XML_SCHEMA.Equals(val) ) {
                            if( IsValidating ) {
                                domParser.SetFeature(XMLSCHEMA_VALIDATION_FEATURE, true);
                                // this should allow us not to emit DTD errors, as expected by the
                                // spec when schema validation is enabled
                                domParser.SetProperty(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
                            }
                        }
                    } else if(JAXP_SCHEMA_SOURCE.Equals(name, StringComparison.Ordinal)){
                        if( IsValidating ) {
                            string value=(string)dbfAttrs[JAXP_SCHEMA_LANGUAGE];
                            if(value !=null && W3C_XML_SCHEMA.Equals(value, StringComparison.Ordinal)){
                                domParser.SetProperty(name, val);
                            }else{
                                throw new ArgumentException(
                                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN,
                                    "jaxp-order-not-supported",
                                    new object[] {JAXP_SCHEMA_LANGUAGE, JAXP_SCHEMA_SOURCE}));
                            }
                        }
                    } else {
                        // Let Xerces code handle the property
                        domParser.SetProperty(name, val);
                    }
                }
            }
        }

        /// <summary>
        /// Non-preferred: use the getDOMImplementation() method instead of this
        /// one to get a DOM Level 2 DOMImplementation object and then use DOM
        /// Level 2 methods to create a DOM Document object.
        /// </summary>
        public override Document NewDocument()
        {
            return new LiquidTechnologies.Xerces.Dom.DocumentImpl();
        }

        public override DOMImplementation DOMImplementation
        {
            get
            {
                return DOMImplementationImpl.GetDOMImplementation();
            }
        }

        public override Document Parse(InputSource @is)
        {
            if (@is == null) {
                throw new ArgumentException(
                    DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN,
                    "jaxp-null-input-source", null));
            }
            if (fSchemaValidator != null) {
                if (fSchemaValidationManager != null) {
                    fSchemaValidationManager.Reset();
                    fUnparsedEntityHandler.Reset();
                }
                ResetSchemaValidator();
            }
            domParser.Parse(@is);
            Document doc = domParser.Document;
            domParser.DropDocumentReferences();
            return doc;
        }

        /// <summary>Indicates whether or not this parser is configured to understand namespaces.</summary>
        /// <returns>true if this parser is configured to understand namespaces; false otherwise</returns>
        /// <seealso cref="NAMESPACES_FEATURE"/>
        public override bool IsNamespaceAware
        {
            get
            {
                try {
                    return domParser.GetFeature(NAMESPACES_FEATURE);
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
                    return domParser.GetFeature(VALIDATION_FEATURE);
                }
                catch (SAXException x) {
                    throw new InvalidOperationException(x.Message);
                }
            }
        }

        /// <summary>Gets the XInclude processing mode for this parser.</summary>
        /// <returns>the state of XInclude processing mode</returns>
        /// <seealso cref="XINCLUDE_FEATURE"/>
        public override bool IsXIncludeAware
        {
            get
            {
                try {
                    return domParser.GetFeature(XINCLUDE_FEATURE);
                }
                catch (SAXException) {
                    return false;
                }
            }
        }

        public override void SetEntityResolver(EntityResolver er)
        {
            domParser.EntityResolver = er;
        }

        public override void SetErrorHandler(ErrorHandler eh)
        {
            domParser.ErrorHandler = eh;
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
            /* Restore the initial error handler. */
            if (domParser.ErrorHandler != fInitErrorHandler) {
                domParser.ErrorHandler = fInitErrorHandler;
            }
            /* Restore the initial entity resolver. */
            if (domParser.EntityResolver != fInitEntityResolver) {
                domParser.EntityResolver = fInitEntityResolver;
            }
        }

        // package private
        internal virtual DOMParser DOMParser
        {
            get
            {
                return domParser;
            }
        }

        private void ResetSchemaValidator()
        {
            try {
                fSchemaValidator.Reset(fSchemaValidatorComponentManager);
            }
            // This should never be thrown from the schema validator.
            catch (XMLConfigurationException e) {
                throw new SAXException(e);
            }
        }
    }
}
