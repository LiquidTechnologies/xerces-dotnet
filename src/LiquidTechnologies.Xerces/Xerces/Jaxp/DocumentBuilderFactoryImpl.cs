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
// (org/apache/xerces/jaxp/DocumentBuilderFactoryImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>An implementation of DocumentBuilderFactory.</summary>
    public class DocumentBuilderFactoryImpl : DocumentBuilderFactory
    {
        /// <summary>Feature identifier: namespaces.</summary>
        private static readonly string NAMESPACES_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: validation</summary>
        private static readonly string VALIDATION_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: XInclude processing</summary>
        private static readonly string XINCLUDE_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FEATURE;

        /// <summary>Feature identifier: include ignorable white space.</summary>
        private static readonly string INCLUDE_IGNORABLE_WHITESPACE = Constants.XERCES_FEATURE_PREFIX + Constants.INCLUDE_IGNORABLE_WHITESPACE;

        /// <summary>Feature identifier: create entiry ref nodes feature.</summary>
        private static readonly string CREATE_ENTITY_REF_NODES_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.CREATE_ENTITY_REF_NODES_FEATURE;

        /// <summary>Feature identifier: include comments feature.</summary>
        private static readonly string INCLUDE_COMMENTS_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.INCLUDE_COMMENTS_FEATURE;

        /// <summary>Feature identifier: create cdata nodes feature.</summary>
        private static readonly string CREATE_CDATA_NODES_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.CREATE_CDATA_NODES_FEATURE;

        /// <summary>These are DocumentBuilderFactory attributes not DOM attributes</summary>
        private Hashtable attributes;

        private Hashtable features;

        private Schema grammar;

        private bool isXIncludeAware;

        /// <summary>State of the secure processing feature, initially <c>false</c></summary>
        private bool fSecureProcess = false;

        /// <summary>
        /// Creates a new instance of a <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilder"/>
        /// using the currently configured parameters.
        /// </summary>
        public override DocumentBuilder NewDocumentBuilder()
        {
            /** Check that if a Schema has been specified that neither of the schema properties have been set. */
            if (grammar != null && attributes != null) {
                if (attributes.ContainsKey(JAXPConstants.JAXP_SCHEMA_LANGUAGE)) {
                    throw new ParserConfigurationException(
                            SAXMessageFormatter.FormatMessage(null,
                            "schema-already-specified", new object[] {JAXPConstants.JAXP_SCHEMA_LANGUAGE}));
                }
                else if (attributes.ContainsKey(JAXPConstants.JAXP_SCHEMA_SOURCE)) {
                    throw new ParserConfigurationException(
                            SAXMessageFormatter.FormatMessage(null,
                            "schema-already-specified", new object[] {JAXPConstants.JAXP_SCHEMA_SOURCE}));
                }
            }

            try {
                return new DocumentBuilderImpl(this, attributes, features, fSecureProcess);
            } catch (SAXException se) {
                // Handles both SAXNotSupportedException, SAXNotRecognizedException
                throw new ParserConfigurationException(se.Message);
            }
        }

        /// <summary>
        /// Allows the user to set specific attributes on the underlying
        /// implementation.
        /// </summary>
        /// <param name="name">name of attribute</param>
        /// <param name="value">null means to remove attribute</param>
        public override void SetAttribute(string name, object value)
        {
            // This handles removal of attributes
            if (value == null) {
                if (attributes != null) {
                    attributes.Remove(name);
                }
                // Unrecognized attributes do not cause an exception
                return;
            }

            // This is ugly.  We have to collect the attributes and then
            // later create a DocumentBuilderImpl to verify the attributes.

            // Create Hashtable if none existed before
            if (attributes == null) {
                attributes = new Hashtable();
            }

            attributes[name] = value;

            // Test the attribute name by possibly throwing an exception
            try {
                new DocumentBuilderImpl(this, attributes, features);
            } catch (Exception e) {
                attributes.Remove(name);
                throw new ArgumentException(e.Message);
            }
        }

        /// <summary>Allows the user to retrieve specific attributes on the underlying implementation.</summary>
        /// <param name="name">the name of attribute</param>
        /// <returns>the requested attribute</returns>
        /// <exception cref="ArgumentException">if no property or feature is found for the provided name</exception>
        public override object GetAttribute(string name)
        {
            // See if it's in the attributes Hashtable
            if (attributes != null) {
                object val = attributes[name];
                if (val != null) {
                    return val;
                }
            }

            DOMParser domParser = null;
            try {
                // We create a dummy DocumentBuilderImpl in case the attribute
                // name is not one that is in the attributes hashtable.
                domParser =
                    new DocumentBuilderImpl(this, attributes, features).DOMParser;
                return domParser.GetProperty(name);
            } catch (SAXException se1) {
                // assert(name is not recognized or not supported), try feature
                try {
                    bool result = domParser.GetFeature(name);
                    // Must have been a feature
                    return result ? true : false;
                } catch (SAXException) {
                    // Not a property or a feature
                    throw new ArgumentException(se1.Message);
                }
            }
        }

        public override Schema Schema
        {
            get
            {
                return grammar;
            }
            set
            {
                this.grammar = value;
            }
        }

        public override bool IsXIncludeAware
        {
            get
            {
                return this.isXIncludeAware;
            }
            set
            {
                this.isXIncludeAware = value;
            }
        }

        public override bool GetFeature(string name)
        {
            if (name.Equals(XMLConstants.FEATURE_SECURE_PROCESSING, StringComparison.Ordinal)) {
                return fSecureProcess;
            }
            else if (name.Equals(NAMESPACES_FEATURE, StringComparison.Ordinal)) {
                return IsNamespaceAware;
            }
            else if (name.Equals(VALIDATION_FEATURE, StringComparison.Ordinal)) {
                return IsValidating;
            }
            else if (name.Equals(XINCLUDE_FEATURE, StringComparison.Ordinal)) {
                return IsXIncludeAware;
            }
            else if (name.Equals(INCLUDE_IGNORABLE_WHITESPACE, StringComparison.Ordinal)) {
                return !IsIgnoringElementContentWhitespace;
            }
            else if (name.Equals(CREATE_ENTITY_REF_NODES_FEATURE, StringComparison.Ordinal)) {
                return !IsExpandEntityReferences;
            }
            else if (name.Equals(INCLUDE_COMMENTS_FEATURE, StringComparison.Ordinal)) {
                return !IsIgnoringComments;
            }
            else if (name.Equals(CREATE_CDATA_NODES_FEATURE, StringComparison.Ordinal)) {
                return !IsCoalescing;
            }
            // See if it's in the features Hashtable
            if (features != null) {
                object val = features[name];
                if (val != null) {
                    return ((bool?) val).Value;
                }
            }
            try {
                DOMParser domParser = new DocumentBuilderImpl(this, attributes, features).DOMParser;
                return domParser.GetFeature(name);
            }
            catch (SAXException e) {
                throw new ParserConfigurationException(e.Message);
            }
        }

        public override void SetFeature(string name, bool value)
        {
            // If this is the secure processing feature, save it then return.
            if (name.Equals(XMLConstants.FEATURE_SECURE_PROCESSING, StringComparison.Ordinal)) {
                fSecureProcess = value;
                return;
            }
            // Keep built-in settings in sync with the feature values.
            else if (name.Equals(NAMESPACES_FEATURE, StringComparison.Ordinal)) {
                IsNamespaceAware = value;
                return;
            }
            else if (name.Equals(VALIDATION_FEATURE, StringComparison.Ordinal)) {
                IsValidating = value;
                return;
            }
            else if (name.Equals(XINCLUDE_FEATURE, StringComparison.Ordinal)) {
                IsXIncludeAware = value;
                return;
            }
            else if (name.Equals(INCLUDE_IGNORABLE_WHITESPACE, StringComparison.Ordinal)) {
                IsIgnoringElementContentWhitespace = !value;
                return;
            }
            else if (name.Equals(CREATE_ENTITY_REF_NODES_FEATURE, StringComparison.Ordinal)) {
                IsExpandEntityReferences = !value;
                return;
            }
            else if (name.Equals(INCLUDE_COMMENTS_FEATURE, StringComparison.Ordinal)) {
                IsIgnoringComments = !value;
                return;
            }
            else if (name.Equals(CREATE_CDATA_NODES_FEATURE, StringComparison.Ordinal)) {
                IsCoalescing = !value;
                return;
            }

            if (features == null) {
                features = new Hashtable();
            }
            features[name] = value ? true : false;
            // Test the feature by possibly throwing SAX exceptions
            try {
                new DocumentBuilderImpl(this, attributes, features);
            }
            catch (SAXNotSupportedException e) {
                features.Remove(name);
                throw new ParserConfigurationException(e.Message);
            }
            catch (SAXNotRecognizedException e) {
                features.Remove(name);
                throw new ParserConfigurationException(e.Message);
            }
        }
    }
}
