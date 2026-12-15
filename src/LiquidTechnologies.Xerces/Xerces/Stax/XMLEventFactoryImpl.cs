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
// (org/apache/xerces/stax/XMLEventFactoryImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Stax.Events;
using Attribute = LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute;

namespace LiquidTechnologies.Xerces.Stax
{
    /// <summary>Implementation of XMLEventFactory.</summary>
    public sealed class XMLEventFactoryImpl : XMLEventFactory
    {
        private Location fLocation;

        public XMLEventFactoryImpl()
        {
        }

        public override void SetLocation(Location location)
        {
            fLocation = location;
        }

        public override Attribute CreateAttribute(string prefix, string namespaceURI, string localName, string value)
        {
            return CreateAttribute(new QName(namespaceURI, localName, prefix), value);
        }

        public override Attribute CreateAttribute(string localName, string value)
        {
            return CreateAttribute(new QName(localName), value);
        }

        public override Attribute CreateAttribute(QName name, string value)
        {
            return new AttributeImpl(name, value, "CDATA", true, fLocation);
        }

        public override Namespace CreateNamespace(string namespaceURI)
        {
            return CreateNamespace(XMLConstants.DEFAULT_NS_PREFIX, namespaceURI);
        }

        public override Namespace CreateNamespace(string prefix, string namespaceUri)
        {
            return new NamespaceImpl(prefix, namespaceUri, fLocation);
        }

        public override StartElement CreateStartElement(QName name, Iterator attributes, Iterator namespaces)
        {
            return CreateStartElement(name, attributes, namespaces, null);
        }

        public override StartElement CreateStartElement(string prefix, string namespaceUri, string localName)
        {
            return CreateStartElement(new QName(namespaceUri, localName, prefix), null, null);
        }

        public override StartElement CreateStartElement(string prefix, string namespaceUri, string localName, Iterator attributes, Iterator namespaces)
        {
            return CreateStartElement(new QName(namespaceUri, localName, prefix), attributes, namespaces);
        }

        public override StartElement CreateStartElement(string prefix, string namespaceUri, string localName, Iterator attributes, Iterator namespaces, NamespaceContext context)
        {
            return CreateStartElement(new QName(namespaceUri, localName, prefix), attributes, namespaces, context);
        }

        private StartElement CreateStartElement(QName name, Iterator attributes, Iterator namespaces, NamespaceContext context)
        {
            return new StartElementImpl(name, attributes, namespaces, context, fLocation);
        }

        public override EndElement CreateEndElement(QName name, Iterator namespaces)
        {
            return new EndElementImpl(name, namespaces, fLocation);
        }

        public override EndElement CreateEndElement(string prefix, string namespaceUri, string localName)
        {
            return CreateEndElement(new QName(namespaceUri, localName, prefix), null);
        }

        public override EndElement CreateEndElement(string prefix, string namespaceUri, string localName, Iterator namespaces)
        {
            return CreateEndElement(new QName(namespaceUri, localName, prefix), namespaces);
        }

        public override Characters CreateCharacters(string content)
        {
            return new CharactersImpl(content, XMLStreamConstants.CHARACTERS, fLocation);
        }

        public override Characters CreateCData(string content)
        {
            return new CharactersImpl(content, XMLStreamConstants.CDATA, fLocation);
        }

        public override Characters CreateSpace(string content)
        {
            return CreateCharacters(content);
        }

        public override Characters CreateIgnorableSpace(string content)
        {
            return new CharactersImpl(content, XMLStreamConstants.SPACE, fLocation);
        }

        public override StartDocument CreateStartDocument()
        {
            return CreateStartDocument(null, null);
        }

        public override StartDocument CreateStartDocument(string encoding, string version, bool standalone)
        {
            return new StartDocumentImpl(encoding, encoding != null, standalone, true, version, fLocation);
        }

        public override StartDocument CreateStartDocument(string encoding, string version)
        {
            return new StartDocumentImpl(encoding, encoding != null, false, false, version, fLocation);
        }

        public override StartDocument CreateStartDocument(string encoding)
        {
            return CreateStartDocument(encoding, null);
        }

        public override EndDocument CreateEndDocument()
        {
            return new EndDocumentImpl(fLocation);
        }

        public override EntityReference CreateEntityReference(string name, EntityDeclaration declaration)
        {
            return new EntityReferenceImpl(name, declaration, fLocation);
        }

        public override Comment CreateComment(string text)
        {
            return new CommentImpl(text, fLocation);
        }

        public override ProcessingInstruction CreateProcessingInstruction(string target, string data)
        {
            return new ProcessingInstructionImpl(target, data, fLocation);
        }

        public override DTD CreateDTD(string dtd)
        {
            return new DTDImpl(dtd, fLocation);
        }
    }
}
