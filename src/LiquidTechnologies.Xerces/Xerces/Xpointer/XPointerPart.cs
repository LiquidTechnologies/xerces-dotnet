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
// (org/apache/xerces/xpointer/XPointerPart.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xpointer
{
    /// <summary>
    ///
    /// Used for scheme specific parsing and evaluation of an XPointer expression.
    /// This interface applies to both ShortHand and SchemeBased XPointer
    /// expressions.
    ///
    /// </summary>
    public interface XPointerPart
    {
        /// <summary>
        /// Provides scheme specific parsing of a XPointer expression i.e.
        /// the PointerPart or ShortHandPointer.
        /// </summary>
        /// <param name="part">A String representing the PointerPart or ShortHandPointer.</param>
        /// <exception cref="XNIException">
        /// Thrown if the PointerPart string does not conform to
        ///         the syntax defined by its scheme.
        /// </exception>
        void ParseXPointer(string part);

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
        /// <exception cref="XNIException">Thrown to signal an error</exception>
        bool ResolveXPointer(QName element, XMLAttributes attributes, Augmentations augs, int @event);

        /// <summary>
        /// Returns true if the XPointer expression resolves to a resource fragment
        /// specified as input else returns false.
        /// </summary>
        /// <returns>
        /// True if the xpointer expression matches a fragment in the resource
        ///         else returns false.
        /// </returns>
        /// <exception cref="XNIException">Thrown to signal an error</exception>
        bool IsFragmentResolved { get; }

        /// <summary>
        /// Returns true if the XPointer expression resolves to a non-element child
        /// of the current resource fragment.
        /// </summary>
        /// <returns>
        /// True if the XPointer expression resolves to a non-element child
        ///         of the current resource fragment.
        /// </returns>
        /// <exception cref="XNIException">Thrown to signal an error</exception>
        bool IsChildFragmentResolved { get; }

        /// <summary>
        /// Returns a String containing the scheme name of the PointerPart
        /// or the name of the ShortHand Pointer.
        /// </summary>
        /// <returns>A String containing the scheme name of the PointerPart.</returns>
        string SchemeName { get; set; }

        /// <summary>Returns a String containing the scheme data of the PointerPart.</summary>
        /// <returns>A String containing the scheme data of the PointerPart.</returns>
        string SchemeData { get; set; }
    }

    /// <summary>Constants of <see cref="XPointerPart"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XPointerPartConstants
    {
        // The start element event
        public const int EVENT_ELEMENT_START = 0;

        // The end element event
        public const int EVENT_ELEMENT_END = 1;

        // The empty element event
        public const int EVENT_ELEMENT_EMPTY = 2;
    }
}
