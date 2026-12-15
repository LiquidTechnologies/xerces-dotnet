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
// (org/apache/xerces/stax/events/NamespaceImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class NamespaceImpl : AttributeImpl, Namespace
    {
        private readonly string fPrefix;

        private readonly string fNamespaceURI;

        /// <summary>Constructor for an implementation of <see cref="Namespace"/>.</summary>
        /// <param name="prefix">the prefix</param>
        /// <param name="namespaceURI">the namespaceURI</param>
        /// <param name="location">the <see cref="Location"/></param>
        public NamespaceImpl(string prefix, string namespaceURI, Location location) : base(NAMESPACE, MakeAttributeQName(prefix), namespaceURI, null, true, location)
        {

            fPrefix = (prefix == null) ? XMLConstants.DEFAULT_NS_PREFIX : prefix;
            fNamespaceURI = namespaceURI;
        }

        /// <param name="prefix">The prefix for this namespace.</param>
        /// <returns>A QName for the attribute that declares this namespace.</returns>
        private static QName MakeAttributeQName(string prefix)
        {
            if (prefix == null || prefix.Equals(XMLConstants.DEFAULT_NS_PREFIX, StringComparison.Ordinal)) {
                return new QName(XMLConstants.XMLNS_ATTRIBUTE_NS_URI, XMLConstants.XMLNS_ATTRIBUTE, XMLConstants.DEFAULT_NS_PREFIX);
            }
            return new QName(XMLConstants.XMLNS_ATTRIBUTE_NS_URI, prefix, XMLConstants.XMLNS_ATTRIBUTE);
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Namespace.Prefix"/>
        public string Prefix
        {
            get
            {
                return fPrefix;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Namespace.NamespaceURI"/>
        public string NamespaceURI
        {
            get
            {
                return fNamespaceURI;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Namespace.IsDefaultNamespaceDeclaration"/>
        public bool IsDefaultNamespaceDeclaration
        {
            get
            {
                return fPrefix.Length == 0;
            }
        }
    }
}
