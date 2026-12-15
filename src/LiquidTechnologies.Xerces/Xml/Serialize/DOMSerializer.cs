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
// (org/apache/xml/serialize/DOMSerializer.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>Interface for a DOM serializer implementation.</summary>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public interface DOMSerializer
    {
        /// <summary>
        /// Serialized the DOM element. Throws an exception only if
        /// an I/O exception occurred while serializing.
        /// </summary>
        /// <param name="elem">the element to serialize</param>
        /// <exception cref="IOException">an I/O exception occurred while serializing</exception>
        void Serialize(Element elem);

        /// <summary>
        /// Serializes the DOM document. Throws an exception only if
        /// an I/O exception occurred while serializing.
        /// </summary>
        /// <param name="doc">the document to serialize</param>
        /// <exception cref="IOException">an I/O exception occurred while serializing</exception>
        void Serialize(Document doc);

        /// <summary>
        /// Serializes the DOM document fragment. Throws an exception
        /// only if an I/O exception occurred while serializing.
        /// </summary>
        /// <param name="frag">the document fragment to serialize</param>
        /// <exception cref="IOException">an I/O exception occurred while serializing</exception>
        void Serialize(DocumentFragment frag);
    }
}
