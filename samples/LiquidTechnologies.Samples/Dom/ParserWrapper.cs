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
// (dom/ParserWrapper.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>Encapsulates a DOM parser.</summary>
    public interface ParserWrapper
    {
        //
        // ParserWrapper methods
        //
        /// <summary>Parses the specified URI and returns the document.</summary>
        Document Parse(string uri);

        /// <summary>
        /// Set the state of a feature.
        ///
        /// Set the state of any feature in a SAX2 parser.  The parser
        /// might not recognize the feature, and if it does recognize
        /// it, it might not be able to fulfill the request.
        /// </summary>
        /// <param name="featureId">The unique identifier (URI) of the feature.</param>
        /// <param name="state">The requested state of the feature (true or false).</param>
        /// <exception cref="LiquidTechnologies.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the
        ///            requested feature is not known.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// If the
        ///            requested feature is known, but the requested
        ///            state is not supported.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Apis.Org.Xml.Sax.SAXException">
        /// If there is any other
        ///            problem fulfilling the request.
        /// </exception>
        void SetFeature(string featureId, bool state);

        /// <summary>Returns the document information.</summary>
        // PORT: a method, as the property DocumentInfo would collide with the nested interface
        DocumentInfo GetDocumentInfo();

        //
        // Interfaces
        //
        /// <summary>
        /// This interface is here to query information about the document
        /// implementation returned by the <c>ParserWrapper#parse</c>
        /// method.
        /// </summary>
        public interface DocumentInfo
        {
            //
            // DocumentInfo methods
            //
            /// <summary>Returns true if the specified text node is ignorable whitespace.</summary>
            bool IsIgnorableWhitespace(Text text);
        }

        // interface DocumentInfo
    }
}
