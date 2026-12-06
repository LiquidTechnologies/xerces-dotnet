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
// (org/apache/xerces/xpointer/XPointerProcessor.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xpointer
{
    /// <summary>
    ///
    /// The XPointerProcessor is responsible for parsing an XPointer
    /// expression and and providing scheme specific resolution of
    /// the document fragment pointed to be the pointer.
    ///
    /// </summary>
    public interface XPointerProcessor
    {
        /// <summary>
        /// Parses an XPointer expression.  It performs scheme specific processing
        /// depending on the pointer parts and sets up a Vector of XPointerParts
        /// in the order (left-to-right) they appear in the XPointer expression.
        /// </summary>
        /// <param name="xpointer">A String representing the xpointer expression.</param>
        /// <exception cref="XNIException">
        /// Thrown if the xpointer string does not conform to
        ///         the XPointer Framework syntax or the syntax of the pointer part does
        ///         not conform to its definition for its scheme.
        /// </exception>
        void ParseXPointer(string xpointer);

        /// <summary>
        /// Evaluates an XML resource with respect to an XPointer expressions
        /// by checking if it's element and attributes parameters match the
        /// criteria specified in the xpointer expression.
        /// </summary>
        /// <param name="element">- The name of the element.</param>
        /// <param name="attributes">- The element attributes.</param>
        /// <param name="augs">- Additional information that may include infoset augmentations</param>
        /// <param name="event">
        /// - An integer indicating
        ///                0 - The start of an element
        ///                1 - The end of an element
        ///                2 - An empty element call
        /// </param>
        /// <returns>true if the element was resolved by the xpointer</returns>
        /// <exception cref="XNIException">Thrown to signal an error</exception>
        bool ResolveXPointer(QName element, XMLAttributes attributes, Augmentations augs, int @event);

        /// <summary>
        /// Returns true if the XPointer expression resolves to the current resource fragment
        /// or Node which is part of the input resource being streamed else returns false.
        /// </summary>
        /// <returns>
        /// True if the xpointer expression matches a node/fragment in the resource
        ///         else returns false.
        /// </returns>
        /// <exception cref="XNIException">Thrown to signal an error</exception>
        bool IsFragmentResolved { get; }

        /// <summary>
        /// Returns true if the XPointer expression resolves any subresource of the
        /// input resource.
        /// </summary>
        /// <returns>
        /// True if the xpointer expression matches a fragment in the resource
        ///         else returns false.
        /// </returns>
        /// <exception cref="XNIException">Thrown to signal an error</exception>
        bool IsXPointerResolved { get; }
    }

    /// <summary>Constants of <see cref="XPointerProcessor"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XPointerProcessorConstants
    {
        // The start element event
        public const int EVENT_ELEMENT_START = 0;

        // The end element event
        public const int EVENT_ELEMENT_END = 1;

        // The empty element event
        public const int EVENT_ELEMENT_EMPTY = 2;
    }
}
