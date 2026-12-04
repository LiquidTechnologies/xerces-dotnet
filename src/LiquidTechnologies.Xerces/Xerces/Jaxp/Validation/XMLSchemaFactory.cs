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
// (org/apache/xerces/jaxp/validation/XMLSchemaFactory.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml;
using LiquidTechnologies.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary><see cref="SchemaFactory"/> for XML Schema.</summary>
    public sealed class XMLSchemaFactory : SchemaFactory
    {
        // feature identifiers
        /// <summary>JAXP Source feature prefix.</summary>
        private static readonly string JAXP_SOURCE_FEATURE_PREFIX = "http://javax.xml.transform";

        /// <summary>Feature identifier: schema full checking.</summary>
        private static readonly string SCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_FULL_CHECKING;

        /// <summary>Feature identifier: use grammar pool only.</summary>
        private static readonly string USE_GRAMMAR_POOL_ONLY = Constants.XERCES_FEATURE_PREFIX + Constants.USE_GRAMMAR_POOL_ONLY_FEATURE;

        // property identifiers
        /// <summary>Property identifier: grammar pool.</summary>
        private static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Property identifier: SecurityManager.</summary>
        private static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        //
        // Data
        //
        /// <summary>The XMLSchemaLoader</summary>
        private readonly XMLSchemaLoader fXMLSchemaLoader = new XMLSchemaLoader();

        /// <summary>User-specified ErrorHandler; can be null.</summary>
        private ErrorHandler fErrorHandler;

        /// <summary>The LSResrouceResolver</summary>
        private LSResourceResolver fLSResourceResolver;

        /// <summary>The DOMEntityResolverWrapper</summary>
        private readonly DOMEntityResolverWrapper fDOMEntityResolverWrapper;

        /// <summary>The ErrorHandlerWrapper</summary>
        private readonly ErrorHandlerWrapper fErrorHandlerWrapper;

        /// <summary>The SecurityManager.</summary>
        private SecurityManager fSecurityManager;

        /// <summary>The container for the real grammar pool.</summary>
        private readonly XMLGrammarPoolWrapper fXMLGrammarPoolWrapper;

        /// <summary>Whether or not to allow new schemas to be added to the grammar pool</summary>
        private bool fUseGrammarPoolOnly;

        public XMLSchemaFactory()
        {
            fErrorHandlerWrapper = new ErrorHandlerWrapper(DraconianErrorHandler.GetInstance());
            fDOMEntityResolverWrapper = new DOMEntityResolverWrapper();
            fXMLGrammarPoolWrapper = new XMLGrammarPoolWrapper();
            fXMLSchemaLoader.SetFeature(SCHEMA_FULL_CHECKING, true);
            fXMLSchemaLoader.SetProperty(XMLGRAMMAR_POOL, fXMLGrammarPoolWrapper);
            fXMLSchemaLoader.EntityResolver = fDOMEntityResolverWrapper;
            fXMLSchemaLoader.ErrorHandler = fErrorHandlerWrapper;
            fUseGrammarPoolOnly = true;
        }

        /// <summary>Is specified schema supported by this <c>SchemaFactory</c>?</summary>
        /// <param name="schemaLanguage">
        /// Specifies the schema language which the returned <c>SchemaFactory</c> will understand.
        ///    <c>schemaLanguage</c> must specify a <a href="#schemaLanguage">valid</a> schema language.
        /// </param>
        /// <returns><c>true</c> if <c>SchemaFactory</c> supports <c>schemaLanguage</c>, else <c>false</c>.</returns>
        /// <exception cref="NullReferenceException">If <c>schemaLanguage</c> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">
        /// If <c>schemaLanguage.length() == 0</c>
        ///   or <c>schemaLanguage</c> does not specify a <a href="#schemaLanguage">valid</a> schema language.
        /// </exception>
        public override bool IsSchemaLanguageSupported(string schemaLanguage)
        {
            if (schemaLanguage == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "SchemaLanguageNull", null));
            }
            if (schemaLanguage.Length == 0) {
                throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "SchemaLanguageLengthZero", null));
            }
            // only W3C XML Schema 1.0 is supported
            return schemaLanguage.Equals(XMLConstants.W3C_XML_SCHEMA_NS_URI, StringComparison.Ordinal) ||
                    schemaLanguage.Equals(Constants.W3C_XML_SCHEMA10_NS_URI, StringComparison.Ordinal);
        }

        public override LSResourceResolver ResourceResolver
        {
            get
            {
                return fLSResourceResolver;
            }
            set
            {
                fLSResourceResolver = value;
                fDOMEntityResolverWrapper.EntityResolver = value;
                fXMLSchemaLoader.EntityResolver = fDOMEntityResolverWrapper;
            }
        }

        public override ErrorHandler ErrorHandler
        {
            get
            {
                return fErrorHandler;
            }
            set
            {
                fErrorHandler = value;
                fErrorHandlerWrapper.ErrorHandler = value != null ? value : DraconianErrorHandler.GetInstance();
                fXMLSchemaLoader.ErrorHandler = fErrorHandlerWrapper;
            }
        }

        public override Schema NewSchema(Source[] schemas)
        {

            // this will let the loader store parsed Grammars into the pool.
            XMLGrammarPoolImplExtension pool = new XMLGrammarPoolImplExtension();
            fXMLGrammarPoolWrapper.GrammarPool = pool;

            XMLInputSource[] xmlInputSources = new XMLInputSource[schemas.Length];
            Stream inputStream;
            TextReader reader;
            for (int i = 0; i < schemas.Length; ++i) {
                Source source = schemas[i];
                if (source is StreamSource) {
                    StreamSource streamSource = (StreamSource) source;
                    string publicId = streamSource.PublicId;
                    string systemId = streamSource.SystemId;
                    inputStream = streamSource.InputStream;
                    reader = streamSource.Reader;
                    XMLInputSource xmlInputSource = new XMLInputSource(publicId, systemId, null);
                    xmlInputSource.ByteStream = inputStream;
                    xmlInputSource.CharacterStream = reader;
                    xmlInputSources[i] = xmlInputSource;
                }
                else if (source is SAXSource) {
                    SAXSource saxSource = (SAXSource) source;
                    InputSource inputSource = saxSource.InputSource;
                    if (inputSource == null) {
                        throw new SAXException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                                "SAXSourceNullInputSource", null));
                    }
                    xmlInputSources[i] = new SAXInputSource(saxSource.XMLReader, inputSource);
                }
                else if (source is DOMSource) {
                    DOMSource domSource = (DOMSource) source;
                    Node node = domSource.Node;
                    string systemID = domSource.SystemId;
                    xmlInputSources[i] = new DOMInputSource(node, systemID);
                }
                else if (source is StAXSource) {
                    StAXSource staxSource = (StAXSource) source;
                    XMLEventReader eventReader = staxSource.XMLEventReader;
                    if (eventReader != null) {
                        xmlInputSources[i] = new StAXInputSource(eventReader);
                    }
                    else {
                        xmlInputSources[i] = new StAXInputSource(staxSource.XMLStreamReader);
                    }
                }
                else if (source == null) {
                    throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "SchemaSourceArrayMemberNull", null));
                }
                else {
                    throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "SchemaFactorySourceUnrecognized",
                            new object [] {source.GetType().Name}));
                }
            }

            try {
                fXMLSchemaLoader.LoadGrammar(xmlInputSources);
            }
            catch (XNIException e) {
                // this should have been reported to users already.
                throw Util.ToSAXException(e);
            }
            catch (IOException e) {
                // this hasn't been reported, so do so now.
                SAXParseException se = new SAXParseException(e.Message,null,e);
                if (fErrorHandler != null) {
                    fErrorHandler.Error(se);
                }
                throw se; // and we must throw it.
            }

            // Clear reference to grammar pool.
            fXMLGrammarPoolWrapper.GrammarPool = null;

            // Select Schema implementation based on grammar count.
            int grammarCount = pool.GrammarCount;
            AbstractXMLSchema schema = null;
            if (fUseGrammarPoolOnly) {
                if (grammarCount > 1) {
                    schema = new XMLSchema(new ReadOnlyGrammarPool(pool));
                }
                else if (grammarCount == 1) {
                    Grammar[] grammars = pool.RetrieveInitialGrammarSet(XMLGrammarDescriptionConstants.XML_SCHEMA);
                    schema = new SimpleXMLSchema(grammars[0]);
                }
                else {
                    schema = new EmptyXMLSchema();
                }
            }
            else {
                schema = new XMLSchema(new ReadOnlyGrammarPool(pool), false);
            }
            PropagateFeatures(schema);
            return schema;
        }

        public override Schema NewSchema()
        {
            /*
             * It would make sense to return an EmptyXMLSchema object here, if
             * fUseGrammarPoolOnly is set to true. However, because the default
             * value of this feature is true, doing so would change the default
             * behaviour of this method. Thus, we return a WeakReferenceXMLSchema
             * regardless of the value of fUseGrammarPoolOnly. -PM
             */

            // Use a Schema that uses the system id as the equality source.
            AbstractXMLSchema schema = new WeakReferenceXMLSchema();
            PropagateFeatures(schema);
            return schema;
        }

        public Schema NewSchema(XMLGrammarPool pool)
        {
            // If the "use-grammar-pool-only" feature is set to true
            // prevent the application's grammar pool from being mutated
            // by wrapping it in a ReadOnlyGrammarPool.
            AbstractXMLSchema schema = (fUseGrammarPoolOnly) ?
                new XMLSchema(new ReadOnlyGrammarPool(pool)) :
                new XMLSchema(pool, false);
            PropagateFeatures(schema);
            return schema;
        }

        public override bool GetFeature(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "FeatureNameNull", null));
            }
            if (name.StartsWith(JAXP_SOURCE_FEATURE_PREFIX, StringComparison.Ordinal)) {
                // Indicates to the caller that this SchemaFactory supports a specific JAXP Source.
                if (name.Equals(StreamSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(SAXSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(DOMSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StAXSource.FEATURE, StringComparison.Ordinal)) {
                    return true;
                }
            }
            if (name.Equals(XMLConstants.FEATURE_SECURE_PROCESSING, StringComparison.Ordinal)) {
                return (fSecurityManager != null);
            }
            else if (name.Equals(USE_GRAMMAR_POOL_ONLY, StringComparison.Ordinal)) {
                return fUseGrammarPoolOnly;
            }
            try {
                return fXMLSchemaLoader.GetFeature(name);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        public override object GetProperty(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "ProperyNameNull", null));
            }
            if (name.Equals(SECURITY_MANAGER, StringComparison.Ordinal)) {
                return fSecurityManager;
            }
            else if (name.Equals(XMLGRAMMAR_POOL, StringComparison.Ordinal)) {
                throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "property-not-supported", new object [] {name}));
            }
            try {
                return fXMLSchemaLoader.GetProperty(name);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetFeature(string name, bool value)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "FeatureNameNull", null));
            }
            if (name.StartsWith(JAXP_SOURCE_FEATURE_PREFIX, StringComparison.Ordinal)) {
                if (name.Equals(StreamSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(SAXSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(DOMSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StAXSource.FEATURE, StringComparison.Ordinal)) {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "feature-read-only", new object [] {name}));
                }
            }
            if (name.Equals(XMLConstants.FEATURE_SECURE_PROCESSING, StringComparison.Ordinal)) {
                fSecurityManager = value ? new SecurityManager() : null;
                fXMLSchemaLoader.SetProperty(SECURITY_MANAGER, fSecurityManager);
                return;
            }
            else if (name.Equals(USE_GRAMMAR_POOL_ONLY, StringComparison.Ordinal)) {
                fUseGrammarPoolOnly = value;
                return;
            }
            try {
                fXMLSchemaLoader.SetFeature(name, value);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetProperty(string name, object @object)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "ProperyNameNull", null));
            }
            if (name.Equals(SECURITY_MANAGER, StringComparison.Ordinal)) {
                fSecurityManager = (SecurityManager) @object;
                fXMLSchemaLoader.SetProperty(SECURITY_MANAGER, fSecurityManager);
                return;
            }
            else if (name.Equals(XMLGRAMMAR_POOL, StringComparison.Ordinal)) {
                throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                        "property-not-supported", new object [] {name}));
            }
            try {
                fXMLSchemaLoader.SetProperty(name, @object);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fXMLSchemaLoader.Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
        }

        private void PropagateFeatures(AbstractXMLSchema schema)
        {
            schema.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, fSecurityManager != null);
            string[] features = fXMLSchemaLoader.RecognizedFeatures;
            for (int i = 0; i < features.Length; ++i) {
                bool state = fXMLSchemaLoader.GetFeature(features[i]);
                schema.SetFeature(features[i], state);
            }
        }

        /// <summary>
        /// Extension of XMLGrammarPoolImpl which exposes the number of
        /// grammars stored in the grammar pool.
        /// </summary>
        internal class XMLGrammarPoolImplExtension : XMLGrammarPoolImpl
        {
            /// <summary>Constructs a grammar pool with a default number of buckets.</summary>
            public XMLGrammarPoolImplExtension() : base()
            {
            }

            /// <summary>Constructs a grammar pool with a specified number of buckets.</summary>
            public XMLGrammarPoolImplExtension(int initialCapacity) : base(initialCapacity)
            {
            }

            /// <summary>Returns the number of grammars contained in this pool.</summary>
            internal virtual int GrammarCount
            {
                get
                {
                    return fGrammarCount;
                }
            }
        }

        // XMLSchemaFactory.XMLGrammarPoolImplExtension
        /// <summary>A grammar pool which wraps another.</summary>
        internal class XMLGrammarPoolWrapper : XMLGrammarPool
        {
            private XMLGrammarPool fGrammarPool;

            /*
            * XMLGrammarPool methods
            */
            public virtual Grammar[] RetrieveInitialGrammarSet(string grammarType)
            {
                return fGrammarPool.RetrieveInitialGrammarSet(grammarType);
            }

            public virtual void CacheGrammars(string grammarType, Grammar[] grammars)
            {
                fGrammarPool.CacheGrammars(grammarType, grammars);
            }

            public virtual Grammar RetrieveGrammar(XMLGrammarDescription desc)
            {
                return fGrammarPool.RetrieveGrammar(desc);
            }

            public virtual void LockPool()
            {
                fGrammarPool.LockPool();
            }

            public virtual void UnlockPool()
            {
                fGrammarPool.UnlockPool();
            }

            public virtual void Clear()
            {
                fGrammarPool.Clear();
            }

            internal virtual XMLGrammarPool GrammarPool
            {
                get
                {
                    return fGrammarPool;
                }
                set
                {
                    fGrammarPool = value;
                }
            }
        }

        // XMLSchemaFactory.XMLGrammarPoolWrapper
    }
}
