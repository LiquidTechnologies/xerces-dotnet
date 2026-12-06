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
// (org/apache/xerces/xni/parser/XMLParserConfiguration.java, commit 12a1d295).

using System;
using System.Globalization;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xni.Parser
{
    /// <summary>
    /// Represents a parser configuration. The parser configuration maintains
    /// a table of recognized features and properties, assembles components
    /// for the parsing pipeline, and is responsible for initiating parsing
    /// of an XML document.
    ///
    /// By separating the configuration of a parser from the specific parser
    /// instance, applications can create new configurations and re-use the
    /// existing parser components and external API generators (e.g. the
    /// DOMParser and SAXParser).
    ///
    /// The internals of any specific parser configuration instance are hidden.
    /// Therefore, each configuration may implement the parsing mechanism any
    /// way necessary. However, the parser configuration should follow these
    /// guidelines:
    /// <ul>
    ///  <li>
    ///   Call the <c>reset</c> method on each component before parsing.
    ///   This is only required if the configuration is re-using existing
    ///   components that conform to the <c>XMLComponent</c> interface.
    ///   If the configuration uses all custom parts, then it is free to
    ///   implement everything as it sees fit as long as it follows the
    ///   other guidelines.
    ///  </li>
    ///  <li>
    ///   Call the <c>setFeature</c> and <c>setProperty</c> method
    ///   on each component during parsing to propagate features and properties
    ///   that have changed. This is only required if the configuration is
    ///   re-using existing components that conform to the <c>XMLComponent</c>
    ///   interface. If the configuration uses all custom parts, then it is free
    ///   to implement everything as it sees fit as long as it follows the other
    ///   guidelines.
    ///  </li>
    ///  <li>
    ///   Pass the same unique String references for all symbols that are
    ///   propagated to the registered handlers. Symbols include, but may not
    ///   be limited to, the names of elements and attributes (including their
    ///   uri, prefix, and localpart). This is suggested but not an absolute
    ///   must. However, the standard parser components may require access to
    ///   the same symbol table for creation of unique symbol references to be
    ///   propagated in the XNI pipeline.
    ///  </li>
    /// </ul>
    /// </summary>
    public interface XMLParserConfiguration : XMLComponentManager
    {
        //
        // XMLParserConfiguration methods
        //
        
        // parsing
        /// <summary>
        /// Parse an XML document.
        ///
        /// The parser can use this method to instruct this configuration
        /// to begin parsing an XML document from any valid input source
        /// (a character stream, a byte stream, or a URI).
        ///
        /// Parsers may not invoke this method while a parse is in progress.
        /// Once a parse is complete, the parser may then parse another XML
        /// document.
        ///
        /// This method is synchronous: it will not return until parsing
        /// has ended.  If a client application wants to terminate
        /// parsing early, it should throw an exception.
        ///
        /// When this method returns, all characters streams and byte streams
        /// opened by the parser are closed.
        /// </summary>
        /// <param name="inputSource">
        /// The input source for the top-level of the
        ///                    XML document.
        /// </param>
        /// <exception cref="XNIException">
        /// Any XNI exception, possibly wrapping
        ///                         another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser, possibly
        ///                         from a byte stream or character stream
        ///                         supplied by the parser.
        /// </exception>
        void Parse(XMLInputSource inputSource);

        // generic configuration
        /// <summary>
        /// Allows a parser to add parser specific features to be recognized
        /// and managed by the parser configuration.
        /// </summary>
        /// <param name="featureIds">
        /// An array of the additional feature identifiers
        ///                   to be recognized.
        /// </param>
        void AddRecognizedFeatures(string[] featureIds);

        /// <summary>
        /// Sets the state of a feature. This method is called by the parser
        /// and gets propagated to components in this parser configuration.
        /// </summary>
        /// <param name="featureId">the unique identifier of the feature</param>
        /// <param name="state">the requested state of the feature (true or false)</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized and cannot be set</exception>
        void SetFeature(string featureId, bool state);

        /// <summary>Returns the state of a feature.</summary>
        /// <param name="featureId">the feature identifier</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized</exception>
        new bool GetFeature(string featureId);

        /// <summary>
        /// Allows a parser to add parser specific properties to be recognized
        /// and managed by the parser configuration.
        /// </summary>
        /// <param name="propertyIds">
        /// An array of the additional property identifiers
        ///                    to be recognized.
        /// </param>
        void AddRecognizedProperties(string[] propertyIds);

        /// <summary>
        /// Set the state of a property. This method is called by the parser
        /// and gets propagated to components in this parser configuration.
        /// </summary>
        /// <param name="propertyId">the unique identifier of the property</param>
        /// <param name="value">the requested value of the property</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized and cannot be set</exception>
        void SetProperty(string propertyId, object value);

        /// <summary>Returns the value of a property.</summary>
        /// <param name="propertyId">the property identifier</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized</exception>
        new object GetProperty(string propertyId);

        /// <summary>Returns the registered error handler.</summary>
        XMLErrorHandler ErrorHandler { get; set; }

        /// <summary>Returns the registered document handler.</summary>
        /// <returns>the registered document handler</returns>
        XMLDocumentHandler DocumentHandler { get; set; }

        /// <summary>Returns the registered DTD handler.</summary>
        /// <returns>the registered DTD handler</returns>
        XMLDTDHandler DTDHandler { get; set; }

        /// <summary>Returns the registered DTD content model handler.</summary>
        /// <returns>the registered DTD content model handler</returns>
        XMLDTDContentModelHandler DTDContentModelHandler { get; set; }

        /// <summary>Returns the registered entity resolver.</summary>
        /// <returns>the registered entity resolver</returns>
        XMLEntityResolver EntityResolver { get; set; }

        /// <summary>Returns the locale.</summary>
        /// <returns>the locale</returns>
        CultureInfo Locale { get; set; }
    }
}
