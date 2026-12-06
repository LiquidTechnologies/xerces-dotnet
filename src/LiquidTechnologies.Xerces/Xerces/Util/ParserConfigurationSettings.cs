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
// (org/apache/xerces/util/ParserConfigurationSettings.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This class implements the basic operations for managing parser
    /// configuration features and properties. This utility class can
    /// be used as a base class for parser configurations or separately
    /// to encapsulate a number of parser settings as a component
    /// manager.
    ///
    /// This class can be constructed with a "parent" settings object
    /// (in the form of an <c>XMLComponentManager</c>) that allows
    /// parser configuration settings to be "chained" together.
    /// </summary>
    public class ParserConfigurationSettings : XMLComponentManager
    {
        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        //
        // Data
        //
        
        // data
        /// <summary>Recognized properties as a list of Strings.</summary>
        protected internal ArrayList fRecognizedProperties;

        /// <summary>Properties as a map of Strings to Objects.</summary>
        protected internal Hashtable fProperties;

        /// <summary>Recognized features as a list of strings.</summary>
        protected internal ArrayList fRecognizedFeatures;

        /// <summary>Features as a map of Strings to Boolean values.</summary>
        protected internal Hashtable fFeatures;

        /// <summary>Parent parser configuration settings.</summary>
        protected internal XMLComponentManager fParentSettings;

        //
        // Constructors
        //
        /// <summary>Default Constructor.</summary>
        public ParserConfigurationSettings() : this(null)
        {
        }

        // <init>()
        /// <summary>
        /// Constructs a parser configuration settings object with a
        /// parent settings object.
        /// </summary>
        public ParserConfigurationSettings(XMLComponentManager parent)
        {

            // create storage for recognized features and properties
            fRecognizedFeatures = new ArrayList();
            fRecognizedProperties = new ArrayList();

            // create table for features and properties
            fFeatures = new Hashtable();
            fProperties = new Hashtable();

            // save parent
            fParentSettings = parent;
        }

        // <init>(XMLComponentManager)
        
        //
        // XMLParserConfiguration methods
        //
        /// <summary>
        /// Allows a parser to add parser specific features to be recognized
        /// and managed by the parser configuration.
        /// </summary>
        /// <param name="featureIds">
        /// An array of the additional feature identifiers
        ///                   to be recognized.
        /// </param>
        public virtual void AddRecognizedFeatures(string[] featureIds)
        {

            // add recognized features
            int featureIdsCount = featureIds != null ? featureIds.Length : 0;
            for (int i = 0; i < featureIdsCount; i++) {
                string featureId = featureIds[i];
                if (!fRecognizedFeatures.Contains(featureId)) {
                    fRecognizedFeatures.Add(featureId);
                }
            }
        }

        // addRecognizedFeatures(String[])
        /// <summary>
        /// Set the state of a feature.
        ///
        /// Set the state of any feature in a SAX2 parser.  The parser
        /// might not recognize the feature, and if it does recognize
        /// it, it might not be able to fulfill the request.
        ///
        /// </summary>
        /// <param name="featureId">the unique identifier (URI) of the feature</param>
        /// <param name="state">the requested state of the feature (true or false)</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized and cannot be set</exception>
        public virtual void SetFeature(string featureId, bool state)
        {

            // check and store
            CheckFeature(featureId);

            fFeatures[featureId] = state ? true : false;
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Allows a parser to add parser specific properties to be recognized
        /// and managed by the parser configuration.
        /// </summary>
        /// <param name="propertyIds">
        /// An array of the additional property identifiers
        ///                    to be recognized.
        /// </param>
        public virtual void AddRecognizedProperties(string[] propertyIds)
        {

            // add recognizedProperties
            int propertyIdsCount = propertyIds != null ? propertyIds.Length : 0;
            for (int i = 0; i < propertyIdsCount; i++) {
                string propertyId = propertyIds[i];
                if (!fRecognizedProperties.Contains(propertyId)) {
                    fRecognizedProperties.Add(propertyId);
                }
            }
        }

        // addRecognizedProperties(String[])
        /// <summary>Set the state of a property.</summary>
        /// <param name="propertyId">the unique identifier of the property</param>
        /// <param name="value">the requested value of the property</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized and cannot be set</exception>
        public virtual void SetProperty(string propertyId, object value)
        {

            // check and store
            CheckProperty(propertyId);
            fProperties[propertyId] = value;
        }

        // setProperty(String,Object)
        
        //
        // XMLComponentManager methods
        //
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
        public virtual bool GetFeature(string featureId)
        {

            bool? state = (bool?) fFeatures[featureId];

            if (state == null) {
                CheckFeature(featureId);
                return false;
            }
            return state.Value;
        }

        // getFeature(String):boolean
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
        public virtual object GetProperty(string propertyId)
        {

            object propertyValue = fProperties[propertyId];

            if (propertyValue == null) {
                CheckProperty(propertyId);
            }

            return propertyValue;
        }

        // getProperty(String):Object
        
        //
        // Protected methods
        //
        /// <summary>
        /// Check a feature. If feature is known and supported, this method simply
        /// returns. Otherwise, the appropriate exception is thrown.
        /// </summary>
        /// <param name="featureId">The unique identifier (URI) of the feature.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Xni.Parser.XMLConfigurationException">
        /// If the
        ///            requested feature is not known.
        /// </exception>
        protected internal virtual void CheckFeature(string featureId)
        {

            // check feature
            if (!fRecognizedFeatures.Contains(featureId)) {
                if (fParentSettings != null) {
                    fParentSettings.GetFeature(featureId);
                }
                else {
                    short type = XMLConfigurationException.NOT_RECOGNIZED;
                    throw new XMLConfigurationException(type, featureId);
                }
            }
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
        /// <exception cref="LiquidTechnologies.Xerces.Xni.Parser.XMLConfigurationException">
        /// If the
        ///            requested feature is not known.
        /// </exception>
        protected internal virtual void CheckProperty(string propertyId)
        {

            // check property
            if (!fRecognizedProperties.Contains(propertyId)) {
                if (fParentSettings != null) {
                    fParentSettings.GetProperty(propertyId);
                }
                else {
                    short type = XMLConfigurationException.NOT_RECOGNIZED;
                    throw new XMLConfigurationException(type, propertyId);
                }
            }
        }

        // checkProperty(String)
    }
}
