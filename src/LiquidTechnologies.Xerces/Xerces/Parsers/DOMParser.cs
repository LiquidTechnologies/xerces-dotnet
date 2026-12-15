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
// (org/apache/xerces/parsers/DOMParser.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is the main Xerces DOM parser class. It uses the abstract DOM
    /// parser with a document scanner, a dtd scanner, and a validator, as
    /// well as a grammar pool.
    /// </summary>
    public class DOMParser : AbstractDOMParser
    {
        //
        // Constants
        //
        
        // features
        /// <summary>Feature identifier: EntityResolver2.</summary>
        protected internal static readonly string USE_ENTITY_RESOLVER2 = Constants.SAX_FEATURE_PREFIX + Constants.USE_ENTITY_RESOLVER2_FEATURE;

        // properties
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: XML grammar pool.</summary>
        protected internal static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX+Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,
        XMLGRAMMAR_POOL,
    };

        //
        // Data
        //
        
        // features
        /// <summary>Use EntityResolver2.</summary>
        protected internal bool fUseEntityResolver2 = true;

        //
        // Constructors
        //
        /// <summary>Constructs a DOM parser using the specified parser configuration.</summary>
        public DOMParser(XMLParserConfiguration config) : base(config)
        {
        }

        // <init>(XMLParserConfiguration)
        /// <summary>Constructs a DOM parser using the dtd/xml schema parser configuration.</summary>
        public DOMParser() : this(null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a DOM parser using the specified symbol table.</summary>
        public DOMParser(SymbolTable symbolTable) : this(symbolTable, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a DOM parser using the specified symbol table and
        /// grammar pool.
        /// </summary>
        public DOMParser(SymbolTable symbolTable, XMLGrammarPool grammarPool) : base((XMLParserConfiguration)ObjectFactory.CreateObject(
            "org.apache.xerces.xni.parser.XMLParserConfiguration",
            "org.apache.xerces.parsers.XIncludeAwareParserConfiguration"
            ))
        {


            // set properties
            fConfiguration.AddRecognizedProperties(RECOGNIZED_PROPERTIES);
            if (symbolTable != null) {
                fConfiguration.SetProperty(SYMBOL_TABLE, symbolTable);
            }
            if (grammarPool != null) {
                fConfiguration.SetProperty(XMLGRAMMAR_POOL, grammarPool);
            }
        }

        // <init>(SymbolTable,XMLGrammarPool)
        
        //
        // XMLReader methods
        //
        /// <summary>
        /// Parses the input source specified by the given system identifier.
        ///
        /// This method is equivalent to the following:
        /// <pre>
        ///     parse(new InputSource(systemId));
        /// </pre>
        /// </summary>
        /// <param name="systemId">The system identifier (URI).</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">Throws exception on SAX error.</exception>
        /// <exception cref="IOException">Throws exception on i/o error.</exception>
        public virtual void Parse(string systemId)
        {

            // parse document
            XMLInputSource source = new XMLInputSource(null, systemId, null);
            try {
                Parse(source);
            }

            // wrap XNI exceptions as SAX exceptions
            catch (XMLParseException e) {
                Exception ex = e.Exception;
                if (ex == null || ex is CharConversionException) {
                    // must be a parser exception; mine it for locator info and throw
                    // a SAXParseException
                    LocatorImpl locatorImpl = new LocatorImpl();
                    locatorImpl.PublicId = e.PublicId;
                    locatorImpl.SystemId = e.ExpandedSystemId;
                    locatorImpl.LineNumber = e.LineNumber;
                    locatorImpl.ColumnNumber = e.ColumnNumber;
                    throw (ex == null) ?
                            new SAXParseException(e.Message, locatorImpl) :
                            new SAXParseException(e.Message, locatorImpl, ex);
                }
                if (ex is SAXException) {
                    // why did we create an XMLParseException?
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
            catch (XNIException e) {
                e.PrintStackTrace();
                Exception ex = e.Exception;
                if (ex == null) {
                    throw new SAXException(e.Message);
                }
                if (ex is SAXException) {
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
        }

        // parse(String)
        /// <summary>parse</summary>
        /// <param name="inputSource"></param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException"></exception>
        /// <exception cref="IOException"></exception>
        public virtual void Parse(InputSource inputSource)
        {

            // parse document
            try {
                XMLInputSource xmlInputSource =
                    new XMLInputSource(inputSource.PublicId,
                                       inputSource.SystemId,
                                       null);
                xmlInputSource.ByteStream = inputSource.ByteStream;
                xmlInputSource.CharacterStream = inputSource.CharacterStream;
                xmlInputSource.Encoding = inputSource.Encoding;
                Parse(xmlInputSource);
            }

            // wrap XNI exceptions as SAX exceptions
            catch (XMLParseException e) {
                Exception ex = e.Exception;
                if (ex == null || ex is CharConversionException) {
                    // must be a parser exception; mine it for locator info and throw
                    // a SAXParseException
                    LocatorImpl locatorImpl = new LocatorImpl();
                    locatorImpl.PublicId = e.PublicId;
                    locatorImpl.SystemId = e.ExpandedSystemId;
                    locatorImpl.LineNumber = e.LineNumber;
                    locatorImpl.ColumnNumber = e.ColumnNumber;
                    throw (ex == null) ?
                            new SAXParseException(e.Message, locatorImpl) :
                            new SAXParseException(e.Message, locatorImpl, ex);
                }
                if (ex is SAXException) {
                    // why did we create an XMLParseException?
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
            catch (XNIException e) {
                Exception ex = e.Exception;
                if (ex == null) {
                    throw new SAXException(e.Message);
                }
                if (ex is SAXException) {
                    throw (SAXException)ex;
                }
                if (ex is IOException) {
                    throw (IOException)ex;
                }
                throw new SAXException(ex);
            }
        }

        // setEntityResolver(EntityResolver)
        /// <summary>Return the current entity resolver.</summary>
        /// <returns>
        /// The current entity resolver, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetEntityResolver"/>
        public virtual EntityResolver EntityResolver
        {
            get
            {

                EntityResolver entityResolver = null;
                try {
                    XMLEntityResolver xmlEntityResolver =
                        (XMLEntityResolver)fConfiguration.GetProperty(ENTITY_RESOLVER);
                    if (xmlEntityResolver != null) {
                        if (xmlEntityResolver is EntityResolverWrapper) {
                            entityResolver =
                                ((EntityResolverWrapper) xmlEntityResolver).EntityResolver;
                        }
                        else if (xmlEntityResolver is EntityResolver2Wrapper) {
                            entityResolver =
                                ((EntityResolver2Wrapper) xmlEntityResolver).EntityResolver;
                        }
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
                return entityResolver;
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

                try {
                    XMLEntityResolver xer = (XMLEntityResolver) fConfiguration.GetProperty(ENTITY_RESOLVER);
                    if (fUseEntityResolver2 && value is EntityResolver2) {
                        if (xer is EntityResolver2Wrapper) {
                            EntityResolver2Wrapper er2w = (EntityResolver2Wrapper) xer;
                            er2w.EntityResolver = (EntityResolver2) value;
                        }
                        else {
                            fConfiguration.SetProperty(ENTITY_RESOLVER,
                                    new EntityResolver2Wrapper((EntityResolver2) value));
                        }
                    }
                    else {
                        if (xer is EntityResolverWrapper) {
                            EntityResolverWrapper erw = (EntityResolverWrapper) xer;
                            erw.EntityResolver = value;
                        }
                        else {
                            fConfiguration.SetProperty(ENTITY_RESOLVER,
                                    new EntityResolverWrapper(value));
                        }
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
            }
        }

        // setErrorHandler(ErrorHandler)
        /// <summary>Return the current error handler.</summary>
        /// <returns>
        /// The current error handler, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public virtual ErrorHandler ErrorHandler
        {
            get
            {

                ErrorHandler errorHandler = null;
                try {
                    XMLErrorHandler xmlErrorHandler =
                        (XMLErrorHandler)fConfiguration.GetProperty(ERROR_HANDLER);
                    if (xmlErrorHandler != null &&
                        xmlErrorHandler is ErrorHandlerWrapper) {
                        errorHandler = ((ErrorHandlerWrapper)xmlErrorHandler).ErrorHandler;
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
                return errorHandler;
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

                try {
                    XMLErrorHandler xeh = (XMLErrorHandler) fConfiguration.GetProperty(ERROR_HANDLER);
                    if (xeh is ErrorHandlerWrapper) {
                        ErrorHandlerWrapper ehw = (ErrorHandlerWrapper) xeh;
                        ehw.ErrorHandler = value;
                    }
                    else {
                        fConfiguration.SetProperty(ERROR_HANDLER,
                                new ErrorHandlerWrapper(value));
                    }
                }
                catch (XMLConfigurationException) {
                    // do nothing
                }
            }
        }

        // getErrorHandler():ErrorHandler
        /// <summary>
        /// Set the state of any feature in a SAX2 parser.  The parser
        /// might not recognize the feature, and if it does recognize
        /// it, it might not be able to fulfill the request.
        /// </summary>
        /// <param name="featureId">The unique identifier (URI) of the feature.</param>
        /// <param name="state">The requested state of the feature (true or false).</param>
        /// <exception cref="SAXNotRecognizedException">
        /// If the
        ///            requested feature is not known.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the
        ///            requested feature is known, but the requested
        ///            state is not supported.
        /// </exception>
        public virtual void SetFeature(string featureId, bool state)
        {

            try {

                // http://xml.org/sax/features/use-entity-resolver2
                //   controls whether the methods of an object implementing
                //   org.xml.sax.ext.EntityResolver2 will be used by the parser.
                //
                if (featureId.Equals(USE_ENTITY_RESOLVER2, StringComparison.Ordinal)) {
                    if (state != fUseEntityResolver2) {
                        fUseEntityResolver2 = state;
                        // Refresh EntityResolver wrapper.
                        EntityResolver = EntityResolver;
                    }
                    return;
                }

                //
                // Default handling
                //

                fConfiguration.SetFeature(featureId, state);
            }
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

        // setFeature(String,boolean)
        /// <summary>
        /// Query the state of a feature.
        ///
        /// Query the current state of any feature in a SAX2 parser.  The
        /// parser might not recognize the feature.
        /// </summary>
        /// <param name="featureId">
        /// The unique identifier (URI) of the feature
        ///                  being set.
        /// </param>
        /// <returns>The current state of the feature.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the
        ///            requested feature is not known.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the
        ///            requested feature is known but not supported.
        /// </exception>
        public virtual bool GetFeature(string featureId)
        {

            try {

                // http://xml.org/sax/features/use-entity-resolver2
                //   controls whether the methods of an object implementing
                //   org.xml.sax.ext.EntityResolver2 will be used by the parser.
                //
                if (featureId.Equals(USE_ENTITY_RESOLVER2, StringComparison.Ordinal)) {
                    return fUseEntityResolver2;
                }

                //
                // Default handling
                //

                return fConfiguration.GetFeature(featureId);
            }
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

        // getFeature(String):boolean
        /// <summary>
        /// Set the value of any property in a SAX2 parser.  The parser
        /// might not recognize the property, and if it does recognize
        /// it, it might not support the requested value.
        /// </summary>
        /// <param name="propertyId">
        /// The unique identifier (URI) of the property
        ///                   being set.
        /// </param>
        /// <param name="value">The value to which the property is being set.</param>
        /// <exception cref="SAXNotRecognizedException">
        /// If the
        ///            requested property is not known.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the
        ///            requested property is known, but the requested
        ///            value is not supported.
        /// </exception>
        public virtual void SetProperty(string propertyId, object value)
        {

            try {
                fConfiguration.SetProperty(propertyId, value);
            }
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

        // setProperty(String,Object)
        /// <summary>
        /// Query the value of a property.
        ///
        /// Return the current value of a property in a SAX2 parser.
        /// The parser might not recognize the property.
        /// </summary>
        /// <param name="propertyId">
        /// The unique identifier (URI) of the property
        ///                   being set.
        /// </param>
        /// <returns>The current value of the property.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the
        ///            requested property is not known.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the
        ///            requested property is known but not supported.
        /// </exception>
        public virtual object GetProperty(string propertyId)
        {

            if (propertyId.Equals(CURRENT_ELEMENT_NODE, StringComparison.Ordinal)) {
                bool deferred = false;
                try {
                    deferred = GetFeature(DEFER_NODE_EXPANSION);
                }
                catch (XMLConfigurationException){
                    // ignore
                }
                if (deferred) {
                    throw new SAXNotSupportedException(
                            DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "CannotQueryDeferredNode", null));
                }
                return (fCurrentNode!=null &&
                        fCurrentNode.NodeType == NodeConstants.ELEMENT_NODE)? fCurrentNode:null;
            }

             try {
                 return fConfiguration.GetProperty(propertyId);
             }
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

        // getProperty(String):Object
        /// <summary>Returns this parser's XMLParserConfiguration.</summary>
        public virtual XMLParserConfiguration XMLParserConfiguration
        {
            get
            {
                return fConfiguration;
            }
        }

        // getXMLParserConfiguration():XMLParserConfiguration
    }
}
