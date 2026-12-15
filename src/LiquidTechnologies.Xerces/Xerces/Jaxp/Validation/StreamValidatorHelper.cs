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
// (org/apache/xerces/jaxp/validation/StreamValidatorHelper.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>A validator helper for <c>StreamSource</c>s.</summary>
    internal sealed class StreamValidatorHelper : ValidatorHelper
    {
        // feature identifiers
        /// <summary>Feature identifier: parser settings.</summary>
        private static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        // property identifiers
        /// <summary>Property identifier: entity resolver.</summary>
        private static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        private static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: XML Schema validator.</summary>
        private static readonly string SCHEMA_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        private static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: validation manager.</summary>
        private static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: security manager.</summary>
        private static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        //
        // Data
        //
        /// <summary>SoftReference to parser configuration. *</summary>
        private SoftReference fConfiguration = new SoftReference(null);

        /// <summary>Schema validator. *</summary>
        private readonly XMLSchemaValidatorImpl fSchemaValidator;

        /// <summary>Component manager. *</summary>
        private readonly XMLSchemaValidatorComponentManager fComponentManager;

        /// <summary>The parser maintains a reference to the configuration, so it must be a SoftReference too.</summary>
        private SoftReference fParser = new SoftReference(null);

        /// <summary>Serializer factory. *</summary>
        private SerializerFactory fSerializerFactory;

        public StreamValidatorHelper(XMLSchemaValidatorComponentManager componentManager)
        {
            fComponentManager = componentManager;
            fSchemaValidator = (XMLSchemaValidatorImpl) fComponentManager.GetProperty(SCHEMA_VALIDATOR);
        }

        public void Validate(Source source, Result result)
        {
            if (result is StreamResult || result == null) {
                StreamSource streamSource = (StreamSource) source;
                StreamResult streamResult = (StreamResult) result;
                XMLInputSource input = new XMLInputSource(streamSource.PublicId, streamSource.SystemId, null);
                input.ByteStream = streamSource.InputStream;
                input.CharacterStream = streamSource.Reader;

                // Gets the parser configuration. We'll create and initialize a new one, if we
                // haven't created one before or if the previous one was garbage collected.
                bool newConfig = false;
                XMLParserConfiguration config = (XMLParserConfiguration) fConfiguration.Get();
                if (config == null) {
                    config = Initialize();
                    newConfig = true;
                }
                // If settings have changed on the component manager, refresh the error handler and entity resolver.
                else if (fComponentManager.GetFeature(PARSER_SETTINGS)) {
                    config.SetProperty(ENTITY_RESOLVER, fComponentManager.GetProperty(ENTITY_RESOLVER));
                    config.SetProperty(ERROR_HANDLER, fComponentManager.GetProperty(ERROR_HANDLER));
                    config.SetProperty(SECURITY_MANAGER, fComponentManager.GetProperty(SECURITY_MANAGER));
                }

                // Another source type may have consumed the component manager's settings change.
                string doctypeFeature = XMLSchemaValidatorComponentManager.DISALLOW_DOCTYPE_DECL_FEATURE;
                bool disallowDoctype = fComponentManager.GetFeature(doctypeFeature);
                if (config.GetFeature(doctypeFeature) != disallowDoctype) {
                    config.SetFeature(doctypeFeature, disallowDoctype);
                }

                // prepare for parse
                fComponentManager.Reset();

                if (streamResult != null) {
                    if (fSerializerFactory == null) {
                        fSerializerFactory = SerializerFactory.GetSerializerFactory(Method.XML);
                    }

                    // there doesn't seem to be a way to reset a serializer, so we need to make
                    // a new one each time.
                    Serializer ser;
                    if (streamResult.Writer != null) {
                        ser = fSerializerFactory.MakeSerializer(streamResult.Writer, new OutputFormat());
                    }
                    else if (streamResult.OutputStream != null) {
                        ser = fSerializerFactory.MakeSerializer(streamResult.OutputStream, new OutputFormat());
                    }
                    else if (streamResult.SystemId != null) {
                        string uri = streamResult.SystemId;
                        Stream @out = XMLEntityManager.CreateOutputStream(uri);
                        ser = fSerializerFactory.MakeSerializer(@out, new OutputFormat());
                    }
                    else {
                        throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "StreamResultNotInitialized", null));
                    }

                    // we're using the parser only as an XNI-to-SAX converter,
                    // so that we can use the SAX-based serializer
                    SAXParser parser = (SAXParser) fParser.Get();
                    if (newConfig || parser == null) {
                        parser = new SAXParser(config);
                        fParser = new SoftReference(parser);
                    }
                    else {
                        parser.Reset();
                    }
                    config.DocumentHandler = fSchemaValidator;
                    fSchemaValidator.DocumentHandler = parser;
                    parser.ContentHandler = ser.AsContentHandler();
                }
                else {
                    fSchemaValidator.DocumentHandler = null;
                }

                try {
                    config.Parse(input);
                }
                catch (XMLParseException e) {
                    throw Util.ToSAXParseException(e);
                }
                catch (XNIException e) {
                    throw Util.ToSAXException(e);
                }
                finally {
                    // release the references to the SAXParser and Serializer
                    fSchemaValidator.DocumentHandler = null;
                }

                return;
            }
            throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                    "SourceResultMismatch",
                    new object [] {source.GetType().Name, result.GetType().Name}));
        }

        private XMLParserConfiguration Initialize()
        {
            XML11Configuration config = new XML11Configuration();
            config.SetProperty(ENTITY_RESOLVER, fComponentManager.GetProperty(ENTITY_RESOLVER));
            config.SetProperty(ERROR_HANDLER, fComponentManager.GetProperty(ERROR_HANDLER));
            XMLErrorReporter errorReporter = (XMLErrorReporter) fComponentManager.GetProperty(ERROR_REPORTER);
            config.SetProperty(ERROR_REPORTER, errorReporter);
            // add message formatters
            if (errorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN) == null) {
                XMLMessageFormatter xmft = new XMLMessageFormatter();
                errorReporter.PutMessageFormatter(XMLMessageFormatter.XML_DOMAIN, xmft);
                errorReporter.PutMessageFormatter(XMLMessageFormatter.XMLNS_DOMAIN, xmft);
            }
            config.SetProperty(SYMBOL_TABLE, fComponentManager.GetProperty(SYMBOL_TABLE));
            config.SetProperty(VALIDATION_MANAGER, fComponentManager.GetProperty(VALIDATION_MANAGER));
            config.SetProperty(SECURITY_MANAGER, fComponentManager.GetProperty(SECURITY_MANAGER));
            config.DocumentHandler = fSchemaValidator;
            config.DTDHandler = null;
            config.DTDContentModelHandler = null;
            fConfiguration = new SoftReference(config);
            return config;
        }
    }
}
