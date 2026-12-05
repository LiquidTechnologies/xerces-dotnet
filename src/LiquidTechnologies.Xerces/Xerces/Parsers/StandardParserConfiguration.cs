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
// (org/apache/xerces/parsers/StandardParserConfiguration.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is the "standard" parser configuration. It extends the DTD
    /// configuration with the standard set of parser components.
    /// The standard set of parser components include those needed
    /// to parse and validate with DTD's, and those needed for XML
    /// Schema.
    ///
    /// In addition to the features and properties recognized by the base
    /// parser configuration, this class recognizes these additional
    /// features and properties:
    /// <ul>
    /// <li>Features
    ///  <ul>
    ///  <li>http://apache.org/xml/features/validation/schema</li>
    ///  <li>http://apache.org/xml/features/validation/schema-full-checking</li>
    ///  <li>http://apache.org/xml/features/validation/schema/normalized-value</li>
    ///  <li>http://apache.org/xml/features/validation/schema/element-default</li>
    ///  </ul>
    /// <li>Properties
    ///  <ul>
    ///   <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///   <li>http://apache.org/xml/properties/internal/entity-manager</li>
    ///   <li>http://apache.org/xml/properties/internal/document-scanner</li>
    ///   <li>http://apache.org/xml/properties/internal/dtd-scanner</li>
    ///   <li>http://apache.org/xml/properties/internal/grammar-pool</li>
    ///   <li>http://apache.org/xml/properties/internal/validator/dtd</li>
    ///   <li>http://apache.org/xml/properties/internal/datatype-validator-factory</li>
    ///  </ul>
    /// </ul>
    /// </summary>
    public class StandardParserConfiguration : DTDConfiguration
    {
        //
        // Constants
        //
        
        // feature identifiers
        /// <summary>Feature identifier: expose schema normalized value</summary>
        protected internal static readonly string NORMALIZE_DATA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_NORMALIZED_VALUE;

        /// <summary>Feature identifier: send element default value via characters()</summary>
        protected internal static readonly string SCHEMA_ELEMENT_DEFAULT = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_ELEMENT_DEFAULT;

        /// <summary>Feature identifier: augment PSVI</summary>
        protected internal static readonly string SCHEMA_AUGMENT_PSVI = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_AUGMENT_PSVI;

        /// <summary>feature identifier: XML Schema validation</summary>
        protected internal static readonly string XMLSCHEMA_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>feature identifier: XML Schema validation -- full checking</summary>
        protected internal static readonly string XMLSCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_FULL_CHECKING;

        /// <summary>Feature: generate synthetic annotations</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: validate annotations</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.VALIDATE_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: honour all schemaLocations</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMALOCATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.HONOUR_ALL_SCHEMALOCATIONS_FEATURE;

        /// <summary>Feature identifier: namespace growth</summary>
        protected internal static readonly string NAMESPACE_GROWTH = Constants.XERCES_FEATURE_PREFIX + Constants.NAMESPACE_GROWTH_FEATURE;

        /// <summary>Feature identifier: tolerate duplicates</summary>
        protected internal static readonly string TOLERATE_DUPLICATES = Constants.XERCES_FEATURE_PREFIX + Constants.TOLERATE_DUPLICATES_FEATURE;

        /// <summary>Feature identifier: whether to ignore xsi:type attributes until a global element declaration is encountered</summary>
        protected internal static readonly string IGNORE_XSI_TYPE = Constants.XERCES_FEATURE_PREFIX + Constants.IGNORE_XSI_TYPE_FEATURE;

        /// <summary>Feature identifier: whether to ignore ID/IDREF errors</summary>
        protected internal static readonly string ID_IDREF_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ID_IDREF_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore unparsed entity errors</summary>
        protected internal static readonly string UNPARSED_ENTITY_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.UNPARSED_ENTITY_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore identity constraint errors</summary>
        protected internal static readonly string IDENTITY_CONSTRAINT_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.IDC_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore type alternatives errors</summary>
        protected internal static readonly string TYPE_ALTERNATIVES_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.TYPE_ALTERNATIVES_CHEKING_FEATURE;

        /// <summary>Feature identifier: whether to use full XPath 2.0 support for CTA processing</summary>
        protected internal static readonly string CTA_FULL_XPATH_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.CTA_FULL_XPATH_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to allow comment and PI nodes to be visible during <assert> processing</summary>
        protected internal static readonly string ASSERT_COMMENT_PI_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ASSERT_COMMENT_PI_CHECKING_FEATURE;

        // property identifiers
        /// <summary>Property identifier: XML Schema validator.</summary>
        protected internal static readonly string SCHEMA_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: schema location.</summary>
        protected internal static readonly string SCHEMA_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_LOCATION;

        /// <summary>Property identifier: no namespace schema location.</summary>
        protected internal static readonly string SCHEMA_NONS_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_NONS_LOCATION;

        /// <summary>Property identifier: root type definition.</summary>
        protected internal static readonly string ROOT_TYPE_DEF = Constants.XERCES_PROPERTY_PREFIX + Constants.ROOT_TYPE_DEFINITION_PROPERTY;

        /// <summary>Property identifier: root element declaration.</summary>
        protected internal static readonly string ROOT_ELEMENT_DECL = Constants.XERCES_PROPERTY_PREFIX + Constants.ROOT_ELEMENT_DECLARATION_PROPERTY;

        /// <summary>Property identifier: Schema DV Factory</summary>
        protected internal static readonly string SCHEMA_DV_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_DV_FACTORY_PROPERTY;

        //
        // Data
        //
        
        // components (non-configurable)
        /// <summary>XML Schema Validator.</summary>
        protected internal XMLSchemaValidatorImpl fSchemaValidator;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public StandardParserConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">The symbol table to use.</param>
        public StandardParserConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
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
        public StandardParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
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
        public StandardParserConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {


            // add default recognized features
            string[] recognizedFeatures = {
                NORMALIZE_DATA,
                SCHEMA_ELEMENT_DEFAULT,
                SCHEMA_AUGMENT_PSVI,
                GENERATE_SYNTHETIC_ANNOTATIONS,
                VALIDATE_ANNOTATIONS,
                HONOUR_ALL_SCHEMALOCATIONS,
                NAMESPACE_GROWTH,
                TOLERATE_DUPLICATES,
                // NOTE: These shouldn't really be here but since the XML Schema
                //       validator is constructed dynamically, its recognized
                //       features might not have been set and it would cause a
                //       not-recognized exception to be thrown. -Ac
                XMLSCHEMA_VALIDATION,
                XMLSCHEMA_FULL_CHECKING,
                IGNORE_XSI_TYPE,
                ID_IDREF_CHECKING,
                IDENTITY_CONSTRAINT_CHECKING,
                UNPARSED_ENTITY_CHECKING,
                TYPE_ALTERNATIVES_CHECKING,
                CTA_FULL_XPATH_CHECKING,
                ASSERT_COMMENT_PI_CHECKING,
            };
            AddRecognizedFeatures(recognizedFeatures);

            // set state for default features
            SetFeature(SCHEMA_ELEMENT_DEFAULT, true);
            SetFeature(NORMALIZE_DATA, true);
            SetFeature(SCHEMA_AUGMENT_PSVI, true);
            SetFeature(GENERATE_SYNTHETIC_ANNOTATIONS, false);
            SetFeature(VALIDATE_ANNOTATIONS, false);
            SetFeature(HONOUR_ALL_SCHEMALOCATIONS, false);
            SetFeature(NAMESPACE_GROWTH, false);
            SetFeature(TOLERATE_DUPLICATES, false);

            SetFeature(IGNORE_XSI_TYPE, false);
            SetFeature(ID_IDREF_CHECKING, true);
            SetFeature(IDENTITY_CONSTRAINT_CHECKING, true);
            SetFeature(UNPARSED_ENTITY_CHECKING, true);
            SetFeature(TYPE_ALTERNATIVES_CHECKING, true);
            SetFeature(CTA_FULL_XPATH_CHECKING, false);
            SetFeature(ASSERT_COMMENT_PI_CHECKING, false);

            // add default recognized properties

            string[] recognizedProperties = {
                // NOTE: These shouldn't really be here but since the XML Schema
                //       validator is constructed dynamically, its recognized
                //       properties might not have been set and it would cause a
                //       not-recognized exception to be thrown. -Ac
                SCHEMA_LOCATION,
                SCHEMA_NONS_LOCATION,
                ROOT_TYPE_DEF,
                ROOT_ELEMENT_DECL,
                SCHEMA_DV_FACTORY,
            };

            AddRecognizedProperties(recognizedProperties);
        }

        // <init>(SymbolTable,XMLGrammarPool)
        
        //
        // Public methods
        //
        /// <summary>Configures the pipeline.</summary>
        protected internal override void ConfigurePipeline()
        {
            base.ConfigurePipeline();
            if ( GetFeature(XMLSCHEMA_VALIDATION )) {
                // If schema validator was not in the pipeline insert it.
                if (fSchemaValidator == null) {
                    fSchemaValidator = new XMLSchemaValidatorImpl();

                    // add schema component
                    fProperties[SCHEMA_VALIDATOR] = fSchemaValidator;
                    AddComponent(fSchemaValidator);
                     // add schema message formatter
                    if (fErrorReporter.GetMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN) == null) {
                        XSMessageFormatter xmft = new XSMessageFormatter();
                        fErrorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, xmft);
                    }

                }
                fLastComponent = fSchemaValidator;
                fNamespaceBinder.DocumentHandler = fSchemaValidator;

                fSchemaValidator.DocumentHandler = fDocumentHandler;
                fSchemaValidator.DocumentSource = fNamespaceBinder;
            }
        }

        // configurePipeline()
        
        // features and properties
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
                // http://apache.org/xml/features/validation/schema
                //   Lets the user turn Schema validation support on/off.
                //
                if (suffixLength == Constants.SCHEMA_VALIDATION_FEATURE.Length &&
                    featureId.EndsWith(Constants.SCHEMA_VALIDATION_FEATURE, StringComparison.Ordinal)) {
                    return;
                }
                // activate full schema checking
                if (suffixLength == Constants.SCHEMA_FULL_CHECKING.Length &&
                    featureId.EndsWith(Constants.SCHEMA_FULL_CHECKING, StringComparison.Ordinal)) {
                    return;
                }
                // Feature identifier: expose schema normalized value
                //  http://apache.org/xml/features/validation/schema/normalized-value
                if (suffixLength == Constants.SCHEMA_NORMALIZED_VALUE.Length &&
                    featureId.EndsWith(Constants.SCHEMA_NORMALIZED_VALUE, StringComparison.Ordinal)) {
                    return;
                }
                // Feature identifier: send element default value via characters()
                // http://apache.org/xml/features/validation/schema/element-default
                if (suffixLength == Constants.SCHEMA_ELEMENT_DEFAULT.Length &&
                    featureId.EndsWith(Constants.SCHEMA_ELEMENT_DEFAULT, StringComparison.Ordinal)) {
                    return;
                }
            }

            //
            // Not recognized
            //

            base.CheckFeature(featureId);
        }

        // checkFeature(String)
        /// <summary>
        /// Check a property. If the property is know and supported, this method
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

            //
            // Xerces Properties
            //

            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.SCHEMA_LOCATION.Length &&
                    propertyId.EndsWith(Constants.SCHEMA_LOCATION, StringComparison.Ordinal)) {
                    return;
                }
                if (suffixLength == Constants.SCHEMA_NONS_LOCATION.Length &&
                    propertyId.EndsWith(Constants.SCHEMA_NONS_LOCATION, StringComparison.Ordinal)) {
                    return;
                }
            }

            if (propertyId.StartsWith(Constants.JAXP_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.JAXP_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.SCHEMA_SOURCE.Length &&
                    propertyId.EndsWith(Constants.SCHEMA_SOURCE, StringComparison.Ordinal)) {
                    return;
                }
            }

            //
            // Not recognized
            //

            base.CheckProperty(propertyId);
        }

        // checkProperty(String)
    }
}
