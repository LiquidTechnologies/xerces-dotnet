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
// (org/apache/xerces/xni/parser/XMLDTDScanner.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xni.Parser
{
    /// <summary>
    /// This interface defines a generic DTD scanner. This interface
    /// allows a scanner to be used interchangably in existing parser
    /// configurations.
    ///
    /// If the parser configuration uses a DTD scanner that implements
    /// this interface, components should be able to query the scanner
    /// instance from the component manager using the following property
    /// identifier:
    /// <blockquote>
    ///  "http://apache.org/xml/properties/internal/dtd-scanner"
    /// </blockquote>
    /// </summary>
    public interface XMLDTDScanner : XMLDTDSource, XMLDTDContentModelSource
    {
        //
        // XMLDTDScanner methods
        //
        /// <summary>Sets the input source.</summary>
        /// <param name="inputSource">The input source or null.</param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        void SetInputSource(XMLInputSource inputSource);

        /// <summary>Scans the internal subset of the document.</summary>
        /// <param name="complete">
        /// True if the scanner should scan the document
        ///                 completely, pushing all events to the registered
        ///                 document handler. A value of false indicates that
        ///                 that the scanner should only scan the next portion
        ///                 of the document and return. A scanner instance is
        ///                 permitted to completely scan a document if it does
        ///                 not support this "pull" scanning model.
        /// </param>
        /// <param name="standalone">
        /// True if the document was specified as standalone.
        ///                   This value is important for verifying certain
        ///                   well-formedness constraints.
        /// </param>
        /// <param name="hasExternalSubset">
        /// True if the document has an external DTD.
        ///                          This allows the scanner to properly notify
        ///                          the handler of the end of the DTD in the
        ///                          absence of an external subset.
        /// </param>
        /// <returns>True if there is more to scan, false otherwise.</returns>
        bool ScanDTDInternalSubset(bool complete, bool standalone, bool hasExternalSubset);

        /// <summary>Scans the external subset of the document.</summary>
        /// <param name="complete">
        /// True if the scanner should scan the document
        ///                 completely, pushing all events to the registered
        ///                 document handler. A value of false indicates that
        ///                 that the scanner should only scan the next portion
        ///                 of the document and return. A scanner instance is
        ///                 permitted to completely scan a document if it does
        ///                 not support this "pull" scanning model.
        /// </param>
        /// <returns>True if there is more to scan, false otherwise.</returns>
        bool ScanDTDExternalSubset(bool complete);
    }
}
