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
// (org/apache/xerces/stax/DefaultNamespaceContext.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Stax
{
    /// <summary>
    /// A <c>NamespaceContext</c> which only
    /// contains bindings for the xml and xmlns prefixes.
    /// </summary>
    public sealed class DefaultNamespaceContext : NamespaceContext
    {
        /// <summary>Singleton instance.</summary>
        private static readonly DefaultNamespaceContext DEFAULT_NAMESPACE_CONTEXT_INSTANCE = new DefaultNamespaceContext();

        private DefaultNamespaceContext()
        {
        }

        /// <summary>Returns the one and only instance of this class.</summary>
        public static DefaultNamespaceContext GetInstance()
        {
            return DEFAULT_NAMESPACE_CONTEXT_INSTANCE;
        }

        public string GetNamespaceURI(string prefix)
        {
            if (prefix == null) {
                throw new ArgumentException("Prefix cannot be null.");
            }
            else if (XMLConstants.XML_NS_PREFIX.Equals(prefix, StringComparison.Ordinal)) {
                return XMLConstants.XML_NS_URI;
            }
            else if (XMLConstants.XMLNS_ATTRIBUTE.Equals(prefix, StringComparison.Ordinal)) {
                return XMLConstants.XMLNS_ATTRIBUTE_NS_URI;
            }
            return XMLConstants.NULL_NS_URI;
        }

        // getNamespaceURI(String)
        public string GetPrefix(string namespaceURI)
        {
            if (namespaceURI == null) {
                throw new ArgumentException("Namespace URI cannot be null.");
            }
            else if (XMLConstants.XML_NS_URI.Equals(namespaceURI, StringComparison.Ordinal)) {
                return XMLConstants.XML_NS_PREFIX;
            }
            else if (XMLConstants.XMLNS_ATTRIBUTE_NS_URI.Equals(namespaceURI, StringComparison.Ordinal)) {
                return XMLConstants.XMLNS_ATTRIBUTE;
            }
            return null;
        }

        // getPrefix(String)
        public Iterator GetPrefixes(string namespaceURI)
        {
            if (namespaceURI == null) {
                throw new ArgumentException("Namespace URI cannot be null.");
            }
            else if (XMLConstants.XML_NS_URI.Equals(namespaceURI, StringComparison.Ordinal)) {
                return new SinglePrefixIterator(XMLConstants.XML_NS_PREFIX);
            }
            else if (XMLConstants.XMLNS_ATTRIBUTE_NS_URI.Equals(namespaceURI, StringComparison.Ordinal)) {
                return new SinglePrefixIterator(XMLConstants.XMLNS_ATTRIBUTE);
            }
            return JavaCollections.EMPTY_LIST.ToIterator();
        }

        // getPrefixes(String)

        /// <summary>PORT: Java's two anonymous Iterators returning one fixed prefix.</summary>
        private sealed class SinglePrefixIterator : Iterator
        {
            private readonly string prefix;
            bool more = true;

            internal SinglePrefixIterator(string prefix)
            {
                this.prefix = prefix;
            }

            public bool HasNext() {
                return more;
            }
            public object Next() {
                if (!HasNext()) {
                    throw new InvalidOperationException();
                }
                more = false;
                return prefix;
            }
            public void Remove() {
                throw new NotSupportedException();
            }
        }
    }
}
