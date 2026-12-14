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
// (org/apache/xerces/stax/events/StartElementImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Stax;
using Attribute = LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class StartElementImpl : ElementImpl, StartElement
    {
        private static readonly Comparator QNAME_COMPARATOR = new QNameComparator();

        /// <summary>PORT: Java anonymous Comparator ordering QNames by their string form.</summary>
        private sealed class QNameComparator : Comparator
        {
            public int Compare(object o1, object o2) {
                if (o1.Equals(o2)) {
                    return 0;
                }
                QName name1 = (QName) o1;
                QName name2 = (QName) o2;
                return name1.ToString().CompareToOrdinal(name2.ToString());
            }
        }

        private readonly IDictionary fAttributes;

        private readonly NamespaceContext fNamespaceContext;

        /// <summary>Constructor for an implementation of <see cref="StartElement"/>.</summary>
        /// <param name="name">the qualified name</param>
        /// <param name="attributes">the element's attributes</param>
        /// <param name="namespaces">the element's namespaces</param>
        /// <param name="namespaceContext">the element's <see cref="NamespaceContext"/></param>
        /// <param name="location">the element's <see cref="Location"/></param>
        public StartElementImpl(QName name, Iterator attributes, Iterator namespaces, NamespaceContext namespaceContext, Location location) : base(name, true, namespaces, location)
        {

            if (attributes != null && attributes.HasNext()) {
                fAttributes = new SortedList(JavaCollections.ToComparer(QNAME_COMPARATOR)); // PORT: raw TreeMap(Comparator)
                do {
                    Attribute attr = (Attribute) attributes.Next();
                    fAttributes[attr.Name] = attr;
                }
                while (attributes.HasNext());
            }
            else {
                fAttributes = JavaCollections.EMPTY_MAP;
            }
            fNamespaceContext = (namespaceContext != null) ? namespaceContext : DefaultNamespaceContext.GetInstance();
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartElement.Attributes"/>
        public Iterator Attributes
        {
            get
            {
                return CreateImmutableIterator(fAttributes.Values.ToIterator());
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartElement.GetAttributeByName"/>
        public Attribute GetAttributeByName(QName name)
        {
            return (Attribute) fAttributes[name];
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartElement.NamespaceContext"/>
        public NamespaceContext NamespaceContext
        {
            get
            {
                return fNamespaceContext;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartElement.NamespaceURI"/>
        public string GetNamespaceURI(string prefix)
        {
            return fNamespaceContext.GetNamespaceURI(prefix);
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                // Write start tag.
                writer.Write('<');
                QName name = Name;
                string prefix = name.Prefix;
                if (prefix != null && prefix.Length > 0) {
                    writer.Write(prefix);
                    writer.Write(':');
                }
                writer.Write(name.LocalPart);
                // Write namespace declarations.
                Iterator nsIter = Namespaces;
                while (nsIter.HasNext()) {
                    Namespace ns = (Namespace) nsIter.Next();
                    writer.Write(' ');
                    ns.WriteAsEncodedUnicode(writer);
                }
                // Write attributes
                Iterator attrIter = Attributes;
                while (attrIter.HasNext()) {
                    Attribute attr = (Attribute) attrIter.Next();
                    writer.Write(' ');
                    attr.WriteAsEncodedUnicode(writer);
                }
                writer.Write('>');
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
