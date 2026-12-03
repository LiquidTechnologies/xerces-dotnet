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
// (org/apache/xerces/parsers/XMLGrammarPreparser.java, commit d1046958).

using System;
using System.Collections;
using System.Globalization;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    ///  This class provides an easy way for a user to preparse grammars
    /// of various types.  By default, it knows how to preparse external
    /// DTD's and schemas; it provides an easy way for user applications to
    /// register classes that know how to parse additional grammar types.
    /// By default, it does no grammar caching; but it provides ways for
    /// user applications to do so.
    /// </summary>
    public class XMLGrammarPreparser
    {
        //
        // Constants
        //
        
        // feature:  continue-after-fatal-error
        private static readonly string CONTINUE_AFTER_FATAL_ERROR = Constants.XERCES_FEATURE_PREFIX + Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE;

        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: grammar pool .</summary>
        protected internal static readonly string GRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        // the "built-in" grammar loaders
        private static readonly Hashtable KNOWN_LOADERS = new Hashtable();

        static XMLGrammarPreparser()
        {
            KNOWN_LOADERS[XMLGrammarDescriptionConstants.XML_SCHEMA] = "org.apache.xerces.impl.xs.XMLSchemaLoader";
            KNOWN_LOADERS[XMLGrammarDescriptionConstants.XML_DTD] = "org.apache.xerces.impl.dtd.XMLDTDLoader";
        }

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,
        ERROR_REPORTER,
        ERROR_HANDLER,
        ENTITY_RESOLVER,
        GRAMMAR_POOL,
    };

        // Data
        protected internal readonly SymbolTable fSymbolTable;

        protected internal readonly XMLErrorReporter fErrorReporter;

        protected internal XMLEntityResolver fEntityResolver;

        protected internal XMLGrammarPool fGrammarPool;

        protected internal CultureInfo fLocale;

        // Hashtable holding our loaders
        private readonly Hashtable fLoaders;

        // The number of times the configuration has been modified.
        private int fModCount = 1;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLGrammarPreparser() : this(new SymbolTable())
        {
        }

        // <init>()
        /// <summary>Constructs a preparser using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public XMLGrammarPreparser(SymbolTable symbolTable)
        {
            fSymbolTable = symbolTable;

            fLoaders = new Hashtable();
            fErrorReporter = new XMLErrorReporter();
            Locale = CultureInfo.CurrentCulture;
            fEntityResolver = new XMLEntityManager();
            // those are all the basic properties...
        }

        // <init>(SymbolTable)
        
        //
        // Public methods
        //
        
        /*
        * Register a type of grammar to make it preparsable.   If
        * the second parameter is null, the parser will use its  built-in
        * facilities for that grammar type.
        * This should be called by the application immediately
        * after creating this object and before initializing any properties/features.
        * @param type   URI identifying the type of the grammar
        * @param loader an object capable of preparsing that type; null if the ppreparser should use built-in knowledge.
        * @return true if successful; false if no built-in knowledge of
        *       the type or if unable to instantiate the string we know about
        */
        public virtual bool RegisterPreparser(string grammarType, XMLGrammarLoader loader)
        {
            if(loader == null) { // none specified!
                if(KNOWN_LOADERS.ContainsKey(grammarType)) {
                    // got one; just instantiate it...
                    string loaderName = (string)KNOWN_LOADERS[grammarType];
                    try {
                        object cl = ObjectFactory.FindClassLoader();
                        XMLGrammarLoader gl = (XMLGrammarLoader)(ObjectFactory.NewInstance(loaderName, cl, true));
                        fLoaders[grammarType] = new XMLGrammarLoaderContainer(gl);
                    } catch (Exception) {
                        return false;
                    }
                    return true;
                }
                return false;
            }
            // were given one
            fLoaders[grammarType] = new XMLGrammarLoaderContainer(loader);
            return true;
        }

        // registerPreparser(String, XMLGrammarLoader):  boolean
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
        public virtual Grammar PreparseGrammar(string type, XMLInputSource @is)
        {
            if (fLoaders.ContainsKey(type)) {
                XMLGrammarLoaderContainer xglc = (XMLGrammarLoaderContainer) fLoaders[type];
                XMLGrammarLoader gl = xglc.loader;
                if (xglc.modCount != fModCount) {
                    // make sure gl's been set up with all the "basic" properties:
                    gl.SetProperty(SYMBOL_TABLE, fSymbolTable);
                    gl.SetProperty(ENTITY_RESOLVER, fEntityResolver);
                    gl.SetProperty(ERROR_REPORTER, fErrorReporter);
                    // potentially, not all will support this one...
                    if (fGrammarPool != null) {
                        try {
                            gl.SetProperty(GRAMMAR_POOL, fGrammarPool);
                        } catch (Exception) {
                            // too bad...
                        }
                    }
                    xglc.modCount = fModCount;
                }
                return gl.LoadGrammar(@is);
            }
            return null;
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
                return fEntityResolver;
            }
            // <summary>Sets the entity resolver.</summary>
            // <param name="entityResolver">The new entity resolver.</param>
            set
            {
                if (fEntityResolver != value) {
                    // Overflow. We actually need to reset the
                    // modCount on every XMLGrammarLoaderContainer.
                    if (++fModCount < 0) {
                        ClearModCounts();
                    }
                    fEntityResolver = value;
                }
            }
        }

        // setGrammarPool(XMLGrammarPool)
        /// <summary>Returns the registered grammar pool.</summary>
        public virtual XMLGrammarPool GrammarPool
        {
            get
            {
                return fGrammarPool;
            }
            // <summary>Sets the grammar pool.</summary>
            // <param name="grammarPool">The new grammar pool.</param>
            set
            {
                if (fGrammarPool != value) {
                    // Overflow. We actually need to reset the
                    // modCount on every XMLGrammarLoaderContainer.
                    if (++fModCount < 0) {
                        ClearModCounts();
                    }
                    fGrammarPool = value;
                }
            }
        }

        // getGrammarPool():  XMLGrammarPool
        
        // it's possible the application may want access to a certain loader to do
        // some custom work.
        public virtual XMLGrammarLoader GetLoader(string type)
        {
            XMLGrammarLoaderContainer xglc = (XMLGrammarLoaderContainer) fLoaders[type];
            return (xglc != null) ? xglc.loader : null;
        }

        // getLoader(String):  XMLGrammarLoader
        
        // set a feature.  This method tries to set it on all
        // registered loaders; it eats any resulting exceptions.  If
        // an app needs to know if a particular feature is supported
        // by a grammar loader of a particular type, it will have
        // to retrieve that loader and use the loader's setFeature method.
        public virtual void SetFeature(string featureId, bool value)
        {
            Enumeration loaders = fLoaders.Values.ToEnumeration();
            while (loaders.HasMoreElements()) {
                XMLGrammarLoader gl = ((XMLGrammarLoaderContainer)loaders.NextElement()).loader;
                try {
                    gl.SetFeature(featureId, value);
                } catch (Exception) {
                    // eat it up...
                }
            }
            // since our error reporter is a property we set later,
            // make sure features it understands are also set.
            if(featureId.Equals(CONTINUE_AFTER_FATAL_ERROR, StringComparison.Ordinal)) {
                fErrorReporter.SetFeature(CONTINUE_AFTER_FATAL_ERROR, value);
            }
        }

        //setFeature(String, boolean)
        
        // set a property.  This method tries to set it on all
        // registered loaders; it eats any resulting exceptions.  If
        // an app needs to know if a particular property is supported
        // by a grammar loader of a particular type, it will have
        // to retrieve that loader and use the loader's setProperty method.
        // <p> <strong>An application should use the explicit method
        // in this class to set "standard" properties like error handler etc.</strong>
        public virtual void SetProperty(string propId, object value)
        {
            Enumeration loaders = fLoaders.Values.ToEnumeration();
            while (loaders.HasMoreElements()) {
                XMLGrammarLoader gl = ((XMLGrammarLoaderContainer)loaders.NextElement()).loader;
                try {
                    gl.SetProperty(propId, value);
                } catch (Exception) {
                    // eat it up...
                }
            }
        }

        //setProperty(String, Object)
        
        // get status of feature in a particular loader.  This
        // catches no exceptions--including NPE's--so the application had
        // better make sure the loader exists and knows about this feature.
        // @param type type of grammar to look for the feature in.
        // @param featureId the feature string to query.
        // @return the value of the feature.
        public virtual bool GetFeature(string type, string featureId)
        {
            XMLGrammarLoader gl = ((XMLGrammarLoaderContainer)fLoaders[type]).loader;
            return gl.GetFeature(featureId);
        }

        // getFeature (String, String):  boolean
        
        // get status of property in a particular loader.  This
        // catches no exceptions--including NPE's--so the application had
        // better make sure the loader exists and knows about this property.
        // <strong>For standard properties--that will be supported
        // by all loaders--the specific methods should be queried!</strong>
        // @param type type of grammar to look for the property in.
        // @param propertyId the property string to query.
        // @return the value of the property.
        public virtual object GetProperty(string type, string propertyId)
        {
            XMLGrammarLoader gl = ((XMLGrammarLoaderContainer)fLoaders[type]).loader;
            return gl.GetProperty(propertyId);
        }

        // getProperty(String, String):  Object
        /// <summary>
        /// Container for an XMLGrammarLoader. Also holds the modCount
        /// that the XMLGrammarPreparser had the last time it was used.
        /// </summary>
        internal class XMLGrammarLoaderContainer
        {
            public readonly XMLGrammarLoader loader;

            public int modCount = 0;

            public XMLGrammarLoaderContainer(XMLGrammarLoader loader)
            {
                this.loader = loader;
            }
        }

        private void ClearModCounts()
        {
            Enumeration loaders = fLoaders.Values.ToEnumeration();
            while (loaders.HasMoreElements()) {
                XMLGrammarLoaderContainer xglc = (XMLGrammarLoaderContainer) loaders.NextElement();
                xglc.modCount = 0;
            }
            fModCount = 1;
        }
    }
}
