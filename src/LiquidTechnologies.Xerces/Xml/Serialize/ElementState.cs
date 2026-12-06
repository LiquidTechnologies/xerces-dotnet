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
// (org/apache/xml/serialize/ElementState.java, commit 12a1d295).

using System;
using System.Collections;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>Holds the state of the currently serialized element.</summary>
    /// <seealso cref="BaseMarkupSerializer"/>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public class ElementState
    {
        /// <summary>The element's raw tag name (local or prefix:local).</summary>
        public string rawName;

        /// <summary>The element's local tag name.</summary>
        public string localName;

        /// <summary>The element's namespace URI.</summary>
        public string namespaceURI;

        /// <summary>True if element is space preserving.</summary>
        public bool preserveSpace;

        /// <summary>
        /// True if element is empty. Turns false immediately
        /// after serializing the first contents of the element.
        /// </summary>
        public bool empty;

        /// <summary>True if the last serialized node was an element node.</summary>
        public bool afterElement;

        /// <summary>True if the last serialized node was a comment node.</summary>
        public bool afterComment;

        /// <summary>
        /// True if textual content of current element should be
        /// serialized as CDATA section.
        /// </summary>
        public bool doCData;

        /// <summary>
        /// True if textual content of current element should be
        /// serialized as raw characters (unescaped).
        /// </summary>
        public bool unescaped;

        /// <summary>True while inside CData and printing text as CData.</summary>
        public bool inCData;

        /// <summary>Association between namespace prefixes (keys) and URIs (values).</summary>
        public Hashtable prefixes;
    }
}
