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
// (org/apache/xerces/jaxp/SAXParserFactoryImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Impl;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>
    /// This is the implementation specific class for the
    /// <c>javax.xml.parsers.SAXParserFactory</c>. This is the platform
    /// default implementation for the platform.
    /// </summary>
    public class SAXParserFactoryImpl : SAXParserFactory
    {
        /// <summary>Feature identifier: namespaces.</summary>
        private static readonly string NAMESPACES_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: validation.</summary>
        private static readonly string VALIDATION_FEATURE = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: XInclude processing</summary>
        private static readonly string XINCLUDE_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FEATURE;

        private Hashtable features;

        private Schema grammar;

        private bool isXIncludeAware;

        /// <summary>State of the secure processing feature, initially <c>false</c></summary>
        private bool fSecureProcess = false;

        /// <summary>
        /// Creates a new instance of <c>SAXParser</c> using the currently
        /// configured factory parameters.
        /// </summary>
        /// <returns>javax.xml.parsers.SAXParser</returns>
        public override SAXParser NewSAXParser()
        {

            SAXParser saxParserImpl;
            try {
                saxParserImpl = new SAXParserImpl(this, features, fSecureProcess);
            }
            catch (SAXException se) {
                // Translate to ParserConfigurationException
                throw new ParserConfigurationException(se.Message);
            }
            return saxParserImpl;
        }

        /// <summary>Common code for translating exceptions</summary>
        private SAXParserImpl NewSAXParserImpl()
        {

            SAXParserImpl saxParserImpl;
            try {
                saxParserImpl = new SAXParserImpl(this, features);
            } catch (SAXNotSupportedException) {
                throw;
            } catch (SAXNotRecognizedException) {
                throw;
            } catch (SAXException se) {
                throw new ParserConfigurationException(se.Message);
            }
            return saxParserImpl;
        }

        /// <summary>
        /// Sets the particular feature in the underlying implementation of
        /// org.xml.sax.XMLReader.
        /// </summary>
        public override void SetFeature(string name, bool value)
        {
            if (name == null) {
                throw new NullReferenceException();
            }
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

            // XXX This is ugly.  We have to collect the features and then
            // later create an XMLReader to verify the features.
            if (features == null) {
                features = new Hashtable();
            }
            features[name] = value ? true : false;

            // Test the feature by possibly throwing SAX exceptions
            try {
                NewSAXParserImpl();
            }
            catch (SAXNotSupportedException) {
                features.Remove(name);
                throw;
            }
            catch (SAXNotRecognizedException) {
                features.Remove(name);
                throw;
            }
        }

        /// <summary>
        /// returns the particular property requested for in the underlying
        /// implementation of org.xml.sax.XMLReader.
        /// </summary>
        public override bool GetFeature(string name)
        {
            if (name == null) {
                throw new NullReferenceException();
            }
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
            // Check for valid name by creating a dummy XMLReader to get
            // feature value
            return NewSAXParserImpl().XMLReader.GetFeature(name);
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
    }
}
