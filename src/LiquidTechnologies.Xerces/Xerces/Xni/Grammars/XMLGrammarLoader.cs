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
// (org/apache/xerces/xni/grammars/XMLGrammarLoader.java, commit 12a1d295).

using System;
using System.Globalization;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Xni.Grammars
{
    /// <summary>
    /// The intention of this interface is to provide a generic means
    /// by which Grammar objects may be created without parsing instance
    /// documents.  Implementations of this interface will know how to load
    /// specific types of grammars (e.g., DTD's or schemas); a wrapper
    /// will be provided for user applications to interact with these implementations.
    /// </summary>
    public interface XMLGrammarLoader
    {
        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this XMLGrammarLoader.  This method may return null if no features
        /// are recognized.
        /// </summary>
        string[] RecognizedFeatures { get; }

        /// <summary>Returns the state of a feature.</summary>
        /// <param name="featureId">the feature identifier</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized</exception>
        bool GetFeature(string featureId);

        /// <summary>Sets the state of a feature.</summary>
        /// <param name="featureId">the feature identifier</param>
        /// <param name="state">the state of the feature</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized and cannot be set</exception>
        void SetFeature(string featureId, bool state);

        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this XMLGrammarLoader.  This method may return null if no properties
        /// are recognized.
        /// </summary>
        string[] RecognizedProperties { get; }

        /// <summary>Returns the state of a property.</summary>
        /// <param name="propertyId">the property identifier</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized</exception>
        object GetProperty(string propertyId);

        /// <summary>Sets the state of a property.</summary>
        /// <param name="propertyId">the property identifier</param>
        /// <param name="state">the state of the property</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized and cannot be set</exception>
        void SetProperty(string propertyId, object state);

        /// <summary>Return the Locale the XMLGrammarLoader is using.</summary>
        CultureInfo Locale { get; set; }

        /// <summary>Returns the registered error handler.</summary>
        XMLErrorHandler ErrorHandler { get; set; }

        /// <summary>Returns the registered entity resolver.</summary>
        XMLEntityResolver EntityResolver { get; set; }

        /// <summary>
        /// Returns a Grammar object by parsing the contents of the
        /// entity pointed to by source.
        /// </summary>
        /// <param name="source">
        /// the location of the entity which forms
        ///                          the starting point of the grammar to be constructed.
        /// </param>
        /// <exception cref="IOException">
        /// When a problem is encountered reading the entity
        ///          XNIException    When a condition arises (such as a FatalError) that requires parsing
        ///                              of the entity be terminated.
        /// </exception>
        Grammar LoadGrammar(XMLInputSource source);
    }
}
