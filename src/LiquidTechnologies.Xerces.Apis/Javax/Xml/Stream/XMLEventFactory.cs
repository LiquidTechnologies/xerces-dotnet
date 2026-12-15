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

// $Id: XMLEventFactory.java 730320 2008-12-31 06:20:06Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/XMLEventFactory.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream
{
    public abstract class XMLEventFactory
    {
        private const string PROPERTY_NAME = "javax.xml.stream.XMLEventFactory";

        private const string DEFAULT_FACTORY = "org.apache.xerces.stax.XMLEventFactoryImpl";

        protected internal XMLEventFactory()
        {
        }

        public static XMLEventFactory NewInstance()
        {
            try {
                return (XMLEventFactory) FactoryFinder.Find(PROPERTY_NAME, DEFAULT_FACTORY);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        public static XMLEventFactory NewInstance(string factoryId, object? classLoader)
        {
            if (classLoader == null) {
                classLoader = SecuritySupport.GetContextClassLoader();
            }
            try {
                return (XMLEventFactory) FactoryFinder.Find(factoryId, classLoader, DEFAULT_FACTORY);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        public abstract void SetLocation(Location? location);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute CreateAttribute(QName name, string? value);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute CreateAttribute(string localName, string? value);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute CreateAttribute(string? prefix, string? namespaceURI, string localName, string? value);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Namespace CreateNamespace(string? namespaceUri);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Namespace CreateNamespace(string? prefix, string? namespaceUri);

        public abstract StartElement CreateStartElement(QName name, Iterator? attributes, Iterator? namespaces);

        public abstract StartElement CreateStartElement(string? prefix, string? namespaceUri, string localName);

        public abstract StartElement CreateStartElement(string? prefix, string? namespaceUri, string localName, Iterator? attributes, Iterator? namespaces);

        public abstract StartElement CreateStartElement(string? prefix, string? namespaceUri, string localName, Iterator? attributes, Iterator? namespaces, NamespaceContext? context);

        public abstract EndElement CreateEndElement(QName name, Iterator? namespaces);

        public abstract EndElement CreateEndElement(string? prefix, string? namespaceUri, string localName);

        public abstract EndElement CreateEndElement(string? prefix, string? namespaceUri, string localName, Iterator? namespaces);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters CreateCharacters(string content);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters CreateCData(string content);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters CreateSpace(string content);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters CreateIgnorableSpace(string content);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument CreateStartDocument();

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument CreateStartDocument(string? encoding);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument CreateStartDocument(string? encoding, string? version);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument CreateStartDocument(string? encoding, string? version, bool standalone);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EndDocument CreateEndDocument();

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityReference CreateEntityReference(string name, LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityDeclaration? declaration);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Comment CreateComment(string? text);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.ProcessingInstruction CreateProcessingInstruction(string target, string? data);

        public abstract LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.DTD CreateDTD(string dtd);
    }
}
