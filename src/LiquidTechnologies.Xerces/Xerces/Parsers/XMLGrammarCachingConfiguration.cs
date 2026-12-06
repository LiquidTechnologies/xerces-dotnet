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
// (org/apache/xerces/parsers/XMLGrammarCachingConfiguration.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This configuration provides a generic way of using
    /// Xerces's grammar caching facilities.  It extends the
    /// XIncludeAwareParserConfiguration and thus may validate documents
    /// according to XML schemas or DTD's.  It also allows the user to
    /// preparse a grammar, and to lock the grammar pool
    /// implementation such that no more grammars will be added.
    ///  Using the org.apache.xerces.xni.parser property, an
    /// application may instantiate a Xerces SAX or DOM parser with
    /// this configuration.  When invoked in this manner, the default
    /// behaviour will be elicited; to use this configuration's
    /// specific facilities, the user will need to reference it
    /// directly.
    ///
    /// In addition to the features and properties recognized by the base
    /// parser configuration, this class recognizes these additional
    /// features and properties:
    /// </summary>
    public class XMLGrammarCachingConfiguration : XIncludeAwareParserConfiguration
    {
        //
        // Constants
        //
        
        // a larg(ish) prime to use for a symbol table to be shared
        // among
        // potentially man parsers.  Start one as close to 2K (20
        // times larger than normal) and see what happens...
        public const int BIG_PRIME = 2039;

        // the static symbol table to be shared amongst parsers
        protected internal static readonly SynchronizedSymbolTable fStaticSymbolTable = new SynchronizedSymbolTable(BIG_PRIME);

        // the Grammar Pool to be shared similarly, wrapped for thread-safety
        protected internal static readonly XMLGrammarPool fStaticGrammarPool = new CachingParserPool.SynchronizedGrammarPool(new XMLGrammarPoolImpl());

        // schema full checking constant
        protected internal static readonly string SCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX+Constants.SCHEMA_FULL_CHECKING;

        // Data
        
        // variables needed for caching schema grammars.
        protected internal XMLSchemaLoader fSchemaLoader;

        // the DTD grammar loader
        protected internal XMLDTDLoader fDTDLoader;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLGrammarCachingConfiguration() : this(fStaticSymbolTable, fStaticGrammarPool, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public XMLGrammarCachingConfiguration(SymbolTable symbolTable) : this(symbolTable, fStaticGrammarPool, null)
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
        public XMLGrammarCachingConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public XMLGrammarCachingConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {


            // REVISIT:  may need to add some features/properties
            // specific to this configuration at some point...

            // add default recognized features
            // set state for default features
            // add default recognized properties
            // create and register missing components
            fSchemaLoader = new XMLSchemaLoader(fSymbolTable);
            fSchemaLoader.SetProperty(XMLGRAMMAR_POOL, fGrammarPool);

            // and set up the DTD loader too:
            fDTDLoader = new XMLDTDLoader(fSymbolTable, fGrammarPool);
        }

        // <init>(SymbolTable,XMLGrammarPool, XMLComponentManager)
        
        //
        // Public methods
        //
        
        /*
        * lock the XMLGrammarPoolImpl object so that it does not
        * accept any more grammars from the validators.
        */
        public virtual void LockGrammarPool()
        {
            fGrammarPool.LockPool();
        }

        // lockGrammarPool()
        
        /*
        * clear the XMLGrammarPoolImpl object so that it does not
        * contain any more grammars.
        */
        public virtual void ClearGrammarPool()
        {
            fGrammarPool.Clear();
        }

        // clearGrammarPool()
        
        /*
        * unlock the XMLGrammarPoolImpl object so that it
        * accepts more grammars from the validators.
        */
        public virtual void UnlockGrammarPool()
        {
            fGrammarPool.UnlockPool();
        }

        // unlockGrammarPool()
        /// <summary>
        /// Parse a grammar from a location identified by an URI.
        /// This method also adds this grammar to the XMLGrammarPool
        /// </summary>
        /// <param name="type">The type of the grammar to be constructed</param>
        /// <param name="uri">
        /// The location of the grammar to be constructed.
        /// <strong>The parser will not expand this URI or make it
        /// available to the EntityResolver</strong>
        /// </param>
        /// <returns>The newly created <c>Grammar</c>.</returns>
        /// <exception cref="XNIException">
        /// thrown on an error in grammar
        /// construction
        /// </exception>
        /// <exception cref="IOException">
        /// thrown if an error is encountered
        /// in reading the file
        /// </exception>
        public virtual Grammar ParseGrammar(string type, string uri)
        {
            XMLInputSource source = new XMLInputSource(null, uri, null);
            return ParseGrammar(type, source);
        }

        /// <summary>
        /// Parse a grammar from a location identified by an
        /// XMLInputSource.
        /// This method also adds this grammar to the XMLGrammarPool
        /// </summary>
        /// <param name="type">The type of the grammar to be constructed</param>
        /// <param name="is">
        /// The XMLInputSource containing this grammar's
        /// information
        /// <strong>If a URI is included in the systemId field, the parser will not expand this URI or make it
        /// available to the EntityResolver</strong>
        /// </param>
        /// <returns>The newly created <c>Grammar</c>.</returns>
        /// <exception cref="XNIException">
        /// thrown on an error in grammar
        /// construction
        /// </exception>
        /// <exception cref="IOException">
        /// thrown if an error is encountered
        /// in reading the file
        /// </exception>
        public virtual Grammar ParseGrammar(string type, XMLInputSource @is)
        {
            if(type.Equals(XMLGrammarDescriptionConstants.XML_SCHEMA, StringComparison.Ordinal)) {
                // by default, make all XMLGrammarPoolImpl's schema grammars available to fSchemaHandler
                return ParseXMLSchema(@is);
            } else if(type.Equals(XMLGrammarDescriptionConstants.XML_DTD, StringComparison.Ordinal)) {
                return ParseDTD(@is);
            }
            // don't know this grammar...
            return null;
        }

        // parseGrammar(String, XMLInputSource):  Grammar
        
        //
        // Protected methods
        //
        
        // features and properties
        /// <summary>
        /// Check a feature. If feature is known and supported, this method simply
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

            base.CheckFeature(featureId);
        }

        // checkFeature(String)
        /// <summary>
        /// Check a property. If the property is known and supported, this method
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
            base.CheckProperty(propertyId);
        }

        // checkProperty(String)
        
        // package-protected methods
        
        /* This method parses an XML Schema document.
        * It requires a GrammarBucket parameter so that DOMASBuilder can
        * extract the info it needs.
        * Therefore, bucket must not be null!
        */
        internal virtual SchemaGrammar ParseXMLSchema(XMLInputSource @is)
        {
            XMLEntityResolver resolver = EntityResolver;
            if(resolver != null) {
                fSchemaLoader.EntityResolver = resolver;
            }
            if (fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, new XSMessageFormatter());
            }
            fSchemaLoader.SetProperty(ERROR_REPORTER, fErrorReporter);

            string propPrefix = Constants.XERCES_PROPERTY_PREFIX;
            string propName = propPrefix + Constants.SCHEMA_LOCATION;
            fSchemaLoader.SetProperty(propName, GetProperty(propName));
            propName = propPrefix + Constants.SCHEMA_NONS_LOCATION;
            fSchemaLoader.SetProperty(propName, GetProperty(propName));
            propName = Constants.JAXP_PROPERTY_PREFIX+Constants.SCHEMA_SOURCE;
            fSchemaLoader.SetProperty(propName, GetProperty(propName));
            fSchemaLoader.SetFeature(SCHEMA_FULL_CHECKING, GetFeature(SCHEMA_FULL_CHECKING));

            // Should check whether the grammar with this namespace is already in
            // the grammar resolver. But since we don't know the target namespace
            // of the document here, we leave such check to XSDHandler
            SchemaGrammar grammar = (SchemaGrammar)fSchemaLoader.LoadGrammar(@is);
            // by default, hand it off to the grammar pool
            if (grammar != null) {
                fGrammarPool.CacheGrammars(XMLGrammarDescriptionConstants.XML_SCHEMA,
                                          new Grammar[]{grammar});
            }

            return grammar;
        }

        // parseXMLSchema(XMLInputSource) :  SchemaGrammar
        
        /* This method parses an external DTD entity.
        */
        internal virtual DTDGrammar ParseDTD(XMLInputSource @is)
        {
            XMLEntityResolver resolver = EntityResolver;
            if(resolver != null) {
                fDTDLoader.EntityResolver = resolver;
            }
            fDTDLoader.SetProperty(ERROR_REPORTER, fErrorReporter);

            // Should check whether the grammar with this namespace is already in
            // the grammar resolver. But since we don't know the target namespace
            // of the document here, we leave such check to the application...
            DTDGrammar grammar = (DTDGrammar)fDTDLoader.LoadGrammar(@is);
            // by default, hand it off to the grammar pool
            if (grammar != null) {
                fGrammarPool.CacheGrammars(XMLGrammarDescriptionConstants.XML_DTD,
                                          new Grammar[]{grammar});
            }

            return grammar;
        }

        // parseXMLDTD(XMLInputSource) :  DTDGrammar
    }
}
