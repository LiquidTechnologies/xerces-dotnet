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
// (org/apache/xerces/jaxp/validation/ValidatorImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>Implementation of Validator for W3C XML Schemas.</summary>
    internal sealed class ValidatorImpl : Validator, PSVIProvider
    {
        // feature identifiers
        /// <summary>JAXP Source/Result feature prefix.</summary>
        private static readonly string JAXP_SOURCE_RESULT_FEATURE_PREFIX = "http://javax.xml.transform";

        // property identifiers
        /// <summary>Property identifier: Current element node.</summary>
        private static readonly string CURRENT_ELEMENT_NODE = Constants.XERCES_PROPERTY_PREFIX + Constants.CURRENT_ELEMENT_NODE_PROPERTY;

        /// <summary>Property identifier: xml schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        //
        // Data
        //
        /// <summary>Component manager. *</summary>
        private readonly XMLSchemaValidatorComponentManager fComponentManager;

        /// <summary>SAX validator helper. *</summary>
        private ValidatorHandlerImpl fSAXValidatorHelper;

        /// <summary>DOM validator helper. *</summary>
        private DOMValidatorHelper fDOMValidatorHelper;

        /// <summary>StAX validator helper. *</summary>
        private StAXValidatorHelper fStAXValidatorHelper;

        /// <summary>Stream validator helper. *</summary>
        private StreamValidatorHelper fStreamValidatorHelper;

        /// <summary>Flag for tracking whether features/properties changed since last reset.</summary>
        private bool fConfigurationChanged = false;

        /// <summary>Flag for tracking whether the error handler changed since last reset.</summary>
        private bool fErrorHandlerChanged = false;

        /// <summary>Flag for tracking whether the resource resolver changed since last reset.</summary>
        private bool fResourceResolverChanged = false;

        public ValidatorImpl(XSGrammarPoolContainer grammarContainer)
        {
            fComponentManager = new XMLSchemaValidatorComponentManager(grammarContainer);
            ErrorHandler = null;
            ResourceResolver = null;
        }

        public override void Validate(Source source, Result result)
        {
            if (source is SAXSource) {
                // Hand off to SAX validator helper.
                if (fSAXValidatorHelper == null) {
                    fSAXValidatorHelper = new ValidatorHandlerImpl(fComponentManager);
                }
                fSAXValidatorHelper.Validate(source, result);
            }
            else if (source is DOMSource) {
                // Hand off to DOM validator helper.
                if (fDOMValidatorHelper == null) {
                    fDOMValidatorHelper = new DOMValidatorHelper(fComponentManager);
                }
                fDOMValidatorHelper.Validate(source, result);
            }
            else if (source is StAXSource) {
                // Hand off to StAX validator helper.
                if (fStAXValidatorHelper == null) {
                    fStAXValidatorHelper = new StAXValidatorHelper(fComponentManager);
                }
                fStAXValidatorHelper.Validate(source, result);
            }
            else if (source is StreamSource) {
                // Hand off to stream validator helper.
                if (fStreamValidatorHelper == null) {
                    fStreamValidatorHelper = new StreamValidatorHelper(fComponentManager);
                }
                fStreamValidatorHelper.Validate(source, result);
            }
            // Source parameter cannot be null.
            else if (source == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "SourceParameterNull", null));
            }
            // Source parameter must be a SAXSource, DOMSource or StreamSource
            else {
                throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "SourceNotAccepted", new object [] {source.GetType().Name}));
            }
        }

        public override ErrorHandler ErrorHandler
        {
            get
            {
                return fComponentManager.ErrorHandler;
            }
            set
            {
                fErrorHandlerChanged = (value != null);
                fComponentManager.ErrorHandler = value;
            }
        }

        public override LSResourceResolver ResourceResolver
        {
            get
            {
                return fComponentManager.ResourceResolver;
            }
            set
            {
                fResourceResolverChanged = (value != null);
                fComponentManager.ResourceResolver = value;
            }
        }

        public override bool GetFeature(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "FeatureNameNull", null));
            }
            if (name.StartsWith(JAXP_SOURCE_RESULT_FEATURE_PREFIX, StringComparison.Ordinal)) {
                // Indicates to the caller that this Validator supports a specific JAXP Source or Result.
                if (name.Equals(StreamSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(SAXSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(DOMSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StAXSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StreamResult.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(SAXResult.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(DOMResult.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StAXResult.FEATURE, StringComparison.Ordinal)) {
                    return true;
                }
            }
            try {
                return fComponentManager.GetFeature(name);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetFeature(string name, bool value)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "FeatureNameNull", null));
            }
            if (name.StartsWith(JAXP_SOURCE_RESULT_FEATURE_PREFIX, StringComparison.Ordinal)) {
                if (name.Equals(StreamSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(SAXSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(DOMSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StAXSource.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StreamResult.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(SAXResult.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(DOMResult.FEATURE, StringComparison.Ordinal) ||
                    name.Equals(StAXResult.FEATURE, StringComparison.Ordinal)) {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-read-only", new object [] {name}));
                }
            }
            try {
                fComponentManager.SetFeature(name, value);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "feature-not-supported", new object [] {identifier}));
                }
            }
            fConfigurationChanged = true;
        }

        public override object GetProperty(string name)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "ProperyNameNull", null));
            }
            if (CURRENT_ELEMENT_NODE.Equals(name, StringComparison.Ordinal)) {
                return (fDOMValidatorHelper != null) ?
                        fDOMValidatorHelper.CurrentElement : null;
            }
            try {
                return fComponentManager.GetProperty(name);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
        }

        public override void SetProperty(string name, object @object)
        {
            if (name == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "ProperyNameNull", null));
            }
            if (CURRENT_ELEMENT_NODE.Equals(name, StringComparison.Ordinal) || XML_SCHEMA_VERSION.Equals(name, StringComparison.Ordinal)) {
                throw new SAXNotSupportedException(
                        SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                        "property-read-only", new object [] {name}));
            }
            try {
                fComponentManager.SetProperty(name, @object);
            }
            catch (XMLConfigurationException e) {
                string identifier = e.Identifier;
                if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                    throw new SAXNotRecognizedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-recognized", new object [] {identifier}));
                }
                else {
                    throw new SAXNotSupportedException(
                            SAXMessageFormatter.FormatMessage(fComponentManager.Locale,
                            "property-not-supported", new object [] {identifier}));
                }
            }
            fConfigurationChanged = true;
        }

        public override void Reset()
        {
            // avoid resetting features and properties if the state the validator
            // is currently in, is the same as it will be after reset.
            if (fConfigurationChanged) {
                fComponentManager.RestoreInitialState();
                ErrorHandler = null;
                ResourceResolver = null;
                fConfigurationChanged = false;
                fErrorHandlerChanged = false;
                fResourceResolverChanged = false;
            }
            else {
                if (fErrorHandlerChanged) {
                    ErrorHandler = null;
                    fErrorHandlerChanged = false;
                }
                if (fResourceResolverChanged) {
                    ResourceResolver = null;
                    fResourceResolverChanged = false;
                }
            }
        }

        /*
        * PSVIProvider methods
        */
        public ElementPSVI ElementPSVI
        {
            get
            {
                return (fSAXValidatorHelper != null) ? fSAXValidatorHelper.ElementPSVI : null;
            }
        }

        public AttributePSVI GetAttributePSVI(int index)
        {
            return (fSAXValidatorHelper != null) ? fSAXValidatorHelper.GetAttributePSVI(index) : null;
        }

        public AttributePSVI GetAttributePSVIByName(string uri, string localname)
        {
            return (fSAXValidatorHelper != null) ? fSAXValidatorHelper.GetAttributePSVIByName(uri, localname) : null;
        }
    }
}
