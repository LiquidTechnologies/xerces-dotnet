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
// (org/apache/xerces/parsers/BasicParserConfiguration.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// A very basic parser configuration. This configuration class can
    /// be used as a base class for custom parser configurations. The
    /// basic parser configuration creates the symbol table (if not
    /// specified at construction time) and manages all of the recognized
    /// features and properties.
    ///
    /// The basic parser configuration does <strong>not</strong> mandate
    /// any particular pipeline configuration or the use of specific
    /// components except for the symbol table. If even this is too much
    /// for a basic parser configuration, the programmer can create a new
    /// configuration class that implements the
    /// <c>XMLParserConfiguration</c> interface.
    ///
    /// Subclasses of the basic parser configuration can add their own
    /// recognized features and properties by calling the
    /// <c>addRecognizedFeature</c> and
    /// <c>addRecognizedProperty</c> methods, respectively.
    ///
    /// The basic parser configuration assumes that the configuration
    /// will be made up of various parser components that implement the
    /// <c>XMLComponent</c> interface. If subclasses of this
    /// configuration create their own components for use in the
    /// parser configuration, then each component should be added to
    /// the list of components by calling the <c>addComponent</c>
    /// method. The basic parser configuration will make sure to call
    /// the <c>reset</c> method of each registered component
    /// before parsing an instance document.
    ///
    /// This class recognizes the following features and properties:
    /// <ul>
    /// <li>Features
    ///  <ul>
    ///   <li>http://xml.org/sax/features/validation</li>
    ///   <li>http://xml.org/sax/features/namespaces</li>
    ///   <li>http://xml.org/sax/features/external-general-entities</li>
    ///   <li>http://xml.org/sax/features/external-parameter-entities</li>
    ///  </ul>
    /// <li>Properties
    ///  <ul>
    ///   <li>http://xml.org/sax/properties/xml-string</li>
    ///   <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///   <li>http://apache.org/xml/properties/internal/error-handler</li>
    ///   <li>http://apache.org/xml/properties/internal/entity-resolver</li>
    ///  </ul>
    /// </ul>
    /// </summary>
    public abstract class BasicParserConfiguration : ParserConfigurationSettings, XMLParserConfiguration
    {
        //
        // Constants
        //
        
        // feature identifiers
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: namespaces.</summary>
        protected internal static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: external general entities.</summary>
        protected internal static readonly string EXTERNAL_GENERAL_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_GENERAL_ENTITIES_FEATURE;

        /// <summary>Feature identifier: external parameter entities.</summary>
        protected internal static readonly string EXTERNAL_PARAMETER_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_PARAMETER_ENTITIES_FEATURE;

        // property identifiers
        /// <summary>Property identifier: xml string.</summary>
        protected internal static readonly string XML_STRING = Constants.SAX_PROPERTY_PREFIX + Constants.XML_STRING_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        //
        // Data
        //
        
        // components (non-configurable)
        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        // data
        /// <summary>Locale.</summary>
        protected internal CultureInfo fLocale;

        /// <summary>Components.</summary>
        /// <seealso cref="XMLComponent"/>
        protected internal ArrayList fComponents;

        // handlers
        /// <summary>The document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        /// <summary>The DTD handler.</summary>
        protected internal XMLDTDHandler fDTDHandler;

        /// <summary>The DTD content model handler.</summary>
        protected internal XMLDTDContentModelHandler fDTDContentModelHandler;

        /// <summary>Last component in the document pipeline</summary>
        protected internal XMLDocumentSource fLastComponent;

        //
        // Constructors
        //
        /// <summary>Default Constructor.</summary>
        protected internal BasicParserConfiguration() : this(null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        protected internal BasicParserConfiguration(SymbolTable symbolTable) : this(symbolTable, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table
        /// and parent settings.
        /// </summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        /// <param name="parentSettings">The parent settings.</param>
        protected internal BasicParserConfiguration(SymbolTable symbolTable, XMLComponentManager parentSettings) : base(parentSettings)
        {


            // create a vector to hold all the components in use
            fComponents = new ArrayList();

            // create storage for recognized features and properties
            fRecognizedFeatures = new ArrayList();
            fRecognizedProperties = new ArrayList();

            // create table for features and properties
            fFeatures = new Hashtable();
            fProperties = new Hashtable();

            // add default recognized features
            string[] recognizedFeatures = {
                PARSER_SETTINGS,
                VALIDATION,
                NAMESPACES,
                EXTERNAL_GENERAL_ENTITIES,
                EXTERNAL_PARAMETER_ENTITIES,
            };
            AddRecognizedFeatures(recognizedFeatures);
            fFeatures[PARSER_SETTINGS] = true;
            // set state for default features
            fFeatures[VALIDATION] = false;
            fFeatures[NAMESPACES] = true;
            fFeatures[EXTERNAL_GENERAL_ENTITIES] = true;
            fFeatures[EXTERNAL_PARAMETER_ENTITIES] = true;

            // add default recognized properties
            string[] recognizedProperties = {
                XML_STRING,
                SYMBOL_TABLE,
                ERROR_HANDLER,
                ENTITY_RESOLVER,
            };
            AddRecognizedProperties(recognizedProperties);

            if (symbolTable == null) {
                symbolTable = new SymbolTable();
            }
            fSymbolTable = symbolTable;
            fProperties[SYMBOL_TABLE] = fSymbolTable;
        }

        // <init>(SymbolTable)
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

            // register component's recognized features
            string[] recognizedFeatures = component.RecognizedFeatures;
            AddRecognizedFeatures(recognizedFeatures);

            // register component's recognized properties
            string[] recognizedProperties = component.RecognizedProperties;
            AddRecognizedProperties(recognizedProperties);

            // set default values
            if (recognizedFeatures != null) {
                for (int i = 0; i < recognizedFeatures.Length; i++) {
                    string featureId = recognizedFeatures[i];
                    bool? state = component.GetFeatureDefault(featureId);
                    if (state != null) {
                        base.SetFeature(featureId, state.Value);
                    }
                }
            }
            if (recognizedProperties != null) {
                for (int i = 0; i < recognizedProperties.Length; i++) {
                    string propertyId = recognizedProperties[i];
                    object value = component.GetPropertyDefault(propertyId);
                    if (value != null) {
                        base.SetProperty(propertyId, value);
                    }
                }
            }
        }

        // addComponent(XMLComponent)
        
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
        ///               XML document.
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
        public abstract void Parse(XMLInputSource inputSource);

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
                // REVISIT: Should this be a property?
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
                // REVISIT: Should this be a property?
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
                // REVISIT: Should this be a property?
                fProperties[ERROR_HANDLER] = value;
            }
        }

        // getErrorHandler():XMLErrorHandler
        /// <summary>
        /// Set the state of a feature.
        ///
        /// Set the state of any feature in a SAX2 parser.  The parser
        /// might not recognize the feature, and if it does recognize
        /// it, it might not be able to fulfill the request.
        ///
        /// </summary>
        /// <param name="featureId">the unique identifier (URI) of the feature</param>
        /// <param name="state">the requested state of the feature (true or false)</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized and cannot be set</exception>
        public override void SetFeature(string featureId, bool state)
        {

            // forward to every component
            int count = fComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fComponents[i];
                c.SetFeature(featureId, state);
            }
            // save state if noone "objects"
            base.SetFeature(featureId, state);
        }

        // setFeature(String,boolean)
        /// <summary>Set the state of a property.</summary>
        /// <param name="propertyId">the unique identifier of the property</param>
        /// <param name="value">the requested value of the property</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized and cannot be set</exception>
        public override void SetProperty(string propertyId, object value)
        {

            // forward to every component
            int count = fComponents.Count;
            for (int i = 0; i < count; i++) {
                XMLComponent c = (XMLComponent) fComponents[i];
                c.SetProperty(propertyId, value);
            }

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
            }
        }

        // getLocale():Locale
        
        //
        // Protected methods
        //
        /// <summary>Reset all components before parsing and namespace context.</summary>
        /// <exception cref="XNIException">any XNI exception but likely to be <c>XMLConfigurationException</c></exception>
        /// <seealso cref="XMLConfigurationException"/>
        protected internal virtual void Reset()
        {

            // reset every component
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
                // special performance feature: no one by component manager is allowed to set it
                //
                if (suffixLength == Constants.PARSER_SETTINGS.Length &&
                    featureId.EndsWith(Constants.PARSER_SETTINGS, StringComparison.Ordinal)) {
                    short type = XMLConfigurationException.NOT_SUPPORTED;
                    throw new XMLConfigurationException(type, featureId);
                }
            }

            base.CheckFeature(featureId);
        }

        // checkFeature(String)
    }
}
