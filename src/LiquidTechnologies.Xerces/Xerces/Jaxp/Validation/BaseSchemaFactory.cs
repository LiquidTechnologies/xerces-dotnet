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
// (org/apache/xerces/jaxp/validation/BaseSchemaFactory.java, commit 12a1d295).

using System;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>
    /// Class <c>AbstractSchemaFactory</c> serves as the base class for all
    /// other <c>SchemaFactory</c>s. It holds the common data and provides
    /// a unified way to initialize these data.
    ///
    /// <see cref="SchemaFactory"/> for XML Schema.
    /// </summary>
    // PORT: Java lets public classes extend this package-private class; C# needs it public.
    public abstract class BaseSchemaFactory : SchemaFactory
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

        /// <summary>Property identifier: XML Schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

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

        /// <summary>Whether the XML Schema is 1.1 or not</summary>
        private readonly string fXSDVersion;

        internal BaseSchemaFactory(string xsdVersion)
        {
            fErrorHandlerWrapper = new ErrorHandlerWrapper(DraconianErrorHandler.GetInstance());
            fDOMEntityResolverWrapper = new DOMEntityResolverWrapper();
            fXMLGrammarPoolWrapper = new XMLGrammarPoolWrapper();
            fXMLSchemaLoader.SetFeature(SCHEMA_FULL_CHECKING, true);
            fXMLSchemaLoader.SetProperty(XMLGRAMMAR_POOL, fXMLGrammarPoolWrapper);
            fXMLSchemaLoader.SetProperty(XML_SCHEMA_VERSION, xsdVersion);
            fXMLSchemaLoader.EntityResolver = fDOMEntityResolverWrapper;
            fXMLSchemaLoader.ErrorHandler = fErrorHandlerWrapper;
            fXSDVersion = xsdVersion;
            fUseGrammarPoolOnly = true;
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
                        throw new SAXException(JAXPValidationMessageFormatter.FormatMessage(Locale,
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
                    throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(Locale,
                            "SchemaSourceArrayMemberNull", null));
                }
                else {
                    throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(Locale,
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
                    schema = new XMLSchema(new ReadOnlyGrammarPool(pool), fXSDVersion);
                }
                else if (grammarCount == 1) {
                    Grammar[] grammars = pool.RetrieveInitialGrammarSet(XMLGrammarDescriptionConstants.XML_SCHEMA);
                    schema = new SimpleXMLSchema(grammars[0], fXSDVersion);
                }
                else {
                    schema = new EmptyXMLSchema(fXSDVersion);
                }
            }
            else {
                schema = new XMLSchema(new ReadOnlyGrammarPool(pool), false, fXSDVersion);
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
            AbstractXMLSchema schema = new WeakReferenceXMLSchema(fXSDVersion);
            PropagateFeatures(schema);
            return schema;
        }

        public virtual Schema NewSchema(XMLGrammarPool pool)
        {
            // If the "use-grammar-pool-only" feature is set to true
            // prevent the application's grammar pool from being mutated
            // by wrapping it in a ReadOnlyGrammarPool.
            AbstractXMLSchema schema = (fUseGrammarPoolOnly) ?
                new XMLSchema(new ReadOnlyGrammarPool(pool), fXSDVersion) :
                new XMLSchema(pool, false, fXSDVersion);
            PropagateFeatures(schema);
            return schema;
        }

        public override bool GetFeature(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(Locale,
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
                            SAXMessageFormatter.FormatMessage(Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        public override object GetProperty(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(Locale,
                        "ProperyNameNull", null));
            }
            if (name.Equals(SECURITY_MANAGER, StringComparison.Ordinal)) {
                return fSecurityManager;
            }
            else if (name.Equals(XMLGRAMMAR_POOL, StringComparison.Ordinal)) {
                throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(Locale,
                        "property-not-supported", new object [] {name}));
            }
            else if (name.Equals(XML_SCHEMA_VERSION, StringComparison.Ordinal)) {
                return fXSDVersion;
            }
            try {
                return fXMLSchemaLoader.GetProperty(name);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetFeature(string name, bool value)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(Locale,
                        "FeatureNameNull", null));
            }
            if (name.StartsWith(JAXP_SOURCE_FEATURE_PREFIX, StringComparison.Ordinal)) {
                if (name.Equals(StreamSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(SAXSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(DOMSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StAXSource.FEATURE, StringComparison.Ordinal)) {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(Locale,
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
                            SAXMessageFormatter.FormatMessage(Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetProperty(string name, object @object)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(Locale,
                        "ProperyNameNull", null));
            }
            if (name.Equals(SECURITY_MANAGER, StringComparison.Ordinal)) {
                fSecurityManager = (SecurityManager) @object;
                fXMLSchemaLoader.SetProperty(SECURITY_MANAGER, fSecurityManager);
                return;
            }
            else if (name.Equals(XMLGRAMMAR_POOL, StringComparison.Ordinal)) {
                throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(Locale,
                        "property-not-supported", new object [] {name}));
            }
            else if (name.Equals(XML_SCHEMA_VERSION, StringComparison.Ordinal)) {
                throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(Locale,
                        "property-read-only", new object [] {name}));
            }
            try {
                fXMLSchemaLoader.SetProperty(name, @object);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
        }

        protected internal virtual CultureInfo Locale
        {
            get
            {
                return fXMLSchemaLoader.Locale;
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
