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
// (org/apache/xerces/jaxp/SchemaValidatorConfiguration.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>Parser configuration for Xerces' XMLSchemaValidator.</summary>
    internal sealed class SchemaValidatorConfiguration : XMLComponentManager
    {
        // feature identifiers
        /// <summary>Feature identifier: schema validation.</summary>
        private static readonly string SCHEMA_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>Feature identifier: validation.</summary>
        private static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: use grammar pool only.</summary>
        private static readonly string USE_GRAMMAR_POOL_ONLY = Constants.XERCES_FEATURE_PREFIX + Constants.USE_GRAMMAR_POOL_ONLY_FEATURE;

        /// <summary>Feature identifier: parser settings.</summary>
        private static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        // property identifiers
        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: validation manager.</summary>
        private static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        private static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        //
        // Data
        //
        /// <summary>Parent component manager. *</summary>
        private readonly XMLComponentManager fParentComponentManager;

        /// <summary>The Schema's grammar pool. *</summary>
        private readonly XMLGrammarPool fGrammarPool;

        /// <summary>
        /// Tracks whether the validator should use components from
        /// the grammar pool to the exclusion of all others.
        /// </summary>
        private readonly bool fUseGrammarPoolOnly;

        /// <summary>Validation manager.</summary>
        private readonly ValidationManager fValidationManager;

        public SchemaValidatorConfiguration(XMLComponentManager parentManager, XSGrammarPoolContainer grammarContainer, ValidationManager validationManager)
        {
            fParentComponentManager = parentManager;
            fGrammarPool = grammarContainer.GrammarPool;
            fUseGrammarPoolOnly = grammarContainer.IsFullyComposed;
            fValidationManager = validationManager;
            // add schema message formatter to error reporter
            try {
                XMLErrorReporter errorReporter = (XMLErrorReporter) fParentComponentManager.GetProperty(ERROR_REPORTER);
                if (errorReporter != null) {
                    errorReporter.PutMessageFormatter(XSMessageFormatter.SCHEMA_DOMAIN, new XSMessageFormatter());
                }
            }
            // Ignore exception.
            catch (XMLConfigurationException) {}
        }

        /// <summary>Returns the state of a feature.</summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>true if the feature is supported</returns>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                   In general, components should
        ///                                   only throw this exception if
        ///                                   it is <strong>really</strong>
        ///                                   a critical error.
        /// </exception>
        public bool GetFeature(string featureId)
        {
            if (PARSER_SETTINGS.Equals(featureId, StringComparison.Ordinal)) {
                return fParentComponentManager.GetFeature(featureId);
            }
            else if (VALIDATION.Equals(featureId, StringComparison.Ordinal) || SCHEMA_VALIDATION.Equals(featureId, StringComparison.Ordinal)) {
                return true;
            }
            else if (USE_GRAMMAR_POOL_ONLY.Equals(featureId, StringComparison.Ordinal)) {
                return fUseGrammarPoolOnly;
            }
            return fParentComponentManager.GetFeature(featureId);
        }

        /// <summary>Returns the value of a property.</summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>the value of the property</returns>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                   In general, components should
        ///                                   only throw this exception if
        ///                                   it is <strong>really</strong>
        ///                                   a critical error.
        /// </exception>
        public object GetProperty(string propertyId)
        {
            if (XMLGRAMMAR_POOL.Equals(propertyId, StringComparison.Ordinal)) {
                return fGrammarPool;
            }
            else if (VALIDATION_MANAGER.Equals(propertyId, StringComparison.Ordinal)) {
                return fValidationManager;
            }
            return fParentComponentManager.GetProperty(propertyId);
        }
    }
}
