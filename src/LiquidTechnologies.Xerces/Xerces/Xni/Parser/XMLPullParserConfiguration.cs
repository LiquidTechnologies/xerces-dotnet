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
// (org/apache/xerces/xni/parser/XMLPullParserConfiguration.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xni.Parser
{
    /// <summary>
    /// Represents a parser configuration that can be used as the
    /// configuration for a "pull" parser. A pull parser allows the
    /// application to drive the parser instead of having document
    /// information events "pushed" to the registered handlers.
    ///
    /// A pull parser using this type of configuration first calls
    /// the <c>setInputSource</c> method. After the input
    /// source is set, the pull parser repeatedly calls the
    /// <c>parse(boolean):boolean</c> method. This method
    /// returns a value of true if there is more to parse in the
    /// document.
    ///
    /// Calling the <c>parse(XMLInputSource)</c> is equivalent
    /// to setting the input source and calling the
    /// <c>parse(boolean):boolean</c> method with a "complete"
    /// value of <c>true</c>.
    /// </summary>
    public interface XMLPullParserConfiguration : XMLParserConfiguration
    {
        //
        // XMLPullParserConfiguration methods
        //
        
        // parsing
        /// <summary>Sets the input source for the document to parse.</summary>
        /// <param name="inputSource">The document's input source.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown if there is a
        ///                        configuration error when initializing the
        ///                        parser.
        /// </exception>
        /// <exception cref="IOException">Thrown on I/O error.</exception>
        /// <seealso cref="Parse"/>
        void SetInputSource(XMLInputSource inputSource);

        /// <summary>Parses the document in a pull parsing fashion.</summary>
        /// <param name="complete">
        /// True if the pull parser should parse the
        ///                 remaining document completely.
        /// </param>
        /// <returns>True if there is more document to parse.</returns>
        /// <exception cref="XNIException">
        /// Any XNI exception, possibly wrapping
        ///                         another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser, possibly
        ///                         from a byte stream or character stream
        ///                         supplied by the parser.
        /// </exception>
        /// <seealso cref="SetInputSource"/>
        bool Parse(bool complete);

        /// <summary>
        /// If the application decides to terminate parsing before the xml document
        /// is fully parsed, the application should call this method to free any
        /// resource allocated during parsing. For example, close all opened streams.
        /// </summary>
        void Cleanup();
    }
}
