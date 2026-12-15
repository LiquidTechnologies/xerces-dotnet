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
// (org/apache/xerces/stax/events/ElementImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    // PORT: Java lets public classes extend this package-private class; C# needs it public.
    public abstract class ElementImpl : XMLEventImpl
    {
        /// <summary>The qualified name of the element that is being closed.</summary>
        private readonly QName fName;

        /// <summary>Namespaces declared in the current scope.</summary>
        private readonly IList fNamespaces;

        /// <summary>Constructor.</summary>
        internal ElementImpl(QName name, bool isStartElement, Iterator namespaces, Location location) : base(isStartElement ? START_ELEMENT : END_ELEMENT, location)
        {

            fName = name;
            if (namespaces != null && namespaces.HasNext()) {
                fNamespaces = new ArrayList();
                do {
                    Namespace ns = (Namespace) namespaces.Next();
                    fNamespaces.Add(ns);
                }
                while (namespaces.HasNext());
            }
            else {
                fNamespaces = JavaCollections.EMPTY_LIST;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartElement.Name"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EndElement.Name"/>
        public QName Name
        {
            get
            {
                return fName;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartElement.Namespaces"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EndElement.Namespaces"/>
        public Iterator Namespaces
        {
            get
            {
                return CreateImmutableIterator(fNamespaces.ToIterator());
            }
        }

        internal static Iterator CreateImmutableIterator(Iterator iter)
        {
            return new NoRemoveIterator(iter);
        }

        private sealed class NoRemoveIterator : Iterator
        {
            private readonly Iterator fWrapped;

            public NoRemoveIterator(Iterator wrapped)
            {
                fWrapped = wrapped;
            }

            /// <seealso cref="Iterator.HasNext"/>
            public bool HasNext()
            {
                return fWrapped.HasNext();
            }

            /// <seealso cref="Iterator.Next"/>
            public object Next()
            {
                return fWrapped.Next();
            }

            /// <seealso cref="Iterator.Remove"/>
            public void Remove()
            {
                throw new NotSupportedException("Attributes iterator is read-only.");
            }
        }
    }
}
