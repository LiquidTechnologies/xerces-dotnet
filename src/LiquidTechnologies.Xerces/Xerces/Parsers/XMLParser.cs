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
// (org/apache/xerces/parsers/XMLParser.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// Base class of all XML-related parsers.
    ///
    /// In addition to the features and properties recognized by the parser
    /// configuration, this parser recognizes these additional features and
    /// properties:
    /// <ul>
    /// <li>Properties
    ///  <ul>
    ///   <li>http://apache.org/xml/properties/internal/error-handler</li>
    ///   <li>http://apache.org/xml/properties/internal/entity-resolver</li>
    ///  </ul>
    /// </ul>
    /// </summary>
    public abstract class XMLParser
    {
        //
        // Constants
        //
        
        // properties
        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        ENTITY_RESOLVER,
        ERROR_HANDLER,
    };

        //
        // Data
        //
        /// <summary>The parser configuration.</summary>
        protected internal readonly XMLParserConfiguration fConfiguration;

        //
        // Constructors
        //
        /// <summary>Default Constructor.</summary>
        /// <param name="config">the parser configuration from which properties and features can be retrieved</param>
        protected internal XMLParser(XMLParserConfiguration config)
        {

            // save configuration
            fConfiguration = config;

            // add default recognized properties
            fConfiguration.AddRecognizedProperties(RECOGNIZED_PROPERTIES);
        }

        // <init>(XMLParserConfiguration)
        
        //
        // Public methods
        //
        /// <summary>Parse an XML document.</summary>
        /// <param name="inputSource">the input source for the top-level of the XML document</param>
        /// <exception cref="XNIException">any XNI exception, possibly wrapping another exception</exception>
        /// <exception cref="IOException">if an IO error occurs while parsing the input source</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.Parser.XMLParseException"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.Parser.XMLConfigurationException"/>
        public virtual void Parse(XMLInputSource inputSource)
        {

            Reset();
            fConfiguration.Parse(inputSource);
        }

        // parse(XMLInputSource)
        
        //
        // Protected methods
        //
        /// <summary>Reset all components before parsing.</summary>
        /// <exception cref="XNIException">
        /// any XNI exception but likely to be <c>XMLConfigurationException</c> if
        /// resetting requires access to properties and features held within the <c>XMLParserConfiguration</c>
        /// </exception>
        /// <seealso cref="XMLParserConfiguration"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.Parser.XMLConfigurationException"/>
        protected internal virtual void Reset()
        {
        }

        // reset()
    }
}
