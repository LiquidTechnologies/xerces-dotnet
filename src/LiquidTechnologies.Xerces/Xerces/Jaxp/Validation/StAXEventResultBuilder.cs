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
// (org/apache/xerces/jaxp/validation/StAXEventResultBuilder.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>StAX event result builder.</summary>
    internal sealed class StAXEventResultBuilder : StAXDocumentHandler
    {
        //
        // Data
        //
        private XMLEventWriter fEventWriter;

        private readonly XMLEventFactory fEventFactory;

        private readonly StAXValidatorHelper fStAXValidatorHelper;

        private readonly JAXPNamespaceContextWrapper fNamespaceContext;

        private bool fIgnoreChars;

        private bool fInCDATA;

        private readonly QName fAttrName = new QName();

        public StAXEventResultBuilder(StAXValidatorHelper helper, JAXPNamespaceContextWrapper context)
        {
            fStAXValidatorHelper = helper;
            fNamespaceContext = context;
            fEventFactory = XMLEventFactory.NewInstance();
        }

        /*
        * StAXDocumentHandler methods
        */
        public void SetStAXResult(StAXResult result)
        {
            fIgnoreChars = false;
            fInCDATA = false;
            fEventWriter = (result != null) ? result.XMLEventWriter : null;
        }

        public void StartDocument(XMLStreamReader reader)
        {
            string version = reader.Version;
            string encoding = reader.CharacterEncodingScheme;
            bool standalone = reader.StandaloneSet();
            fEventWriter.Add(fEventFactory.CreateStartDocument(encoding != null ? encoding : "UTF-8",
                    version != null ? version : "1.0", standalone));
        }

        public void EndDocument(XMLStreamReader reader)
        {
            fEventWriter.Add(fEventFactory.CreateEndDocument());
            fEventWriter.Flush();
        }

        public void Comment(XMLStreamReader reader)
        {
            fEventWriter.Add(fEventFactory.CreateComment(reader.Text));
        }

        public void ProcessingInstruction(XMLStreamReader reader)
        {
            string data = reader.PIData;
            fEventWriter.Add(fEventFactory.CreateProcessingInstruction(reader.PITarget,
                    data != null ? data : ""));
        }

        public void EntityReference(XMLStreamReader reader)
        {
            string name = reader.LocalName;
            fEventWriter.Add(fEventFactory.CreateEntityReference(name,
                    fStAXValidatorHelper.GetEntityDeclaration(name)));
        }

        public void StartDocument(StartDocument @event)
        {
            fEventWriter.Add(@event);
        }

        public void EndDocument(EndDocument @event)
        {
            fEventWriter.Add(@event);
            fEventWriter.Flush();
        }

        public void DoctypeDecl(DTD @event)
        {
            fEventWriter.Add(@event);
        }

        public void Characters(Characters @event)
        {
            fEventWriter.Add(@event);
        }

        public void Cdata(Characters @event)
        {
            fEventWriter.Add(@event);
        }

        public void Comment(Comment @event)
        {
            fEventWriter.Add(@event);
        }

        public void ProcessingInstruction(ProcessingInstruction @event)
        {
            fEventWriter.Add(@event);
        }

        public void EntityReference(EntityReference @event)
        {
            fEventWriter.Add(@event);
        }

        public void SetIgnoringCharacters(bool ignore)
        {
            fIgnoreChars = ignore;
        }

        /*
        * XMLDocumentHandler methods
        */
        public void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
        }

        public void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
        }

        public void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
        }

        public void Comment(XMLString text, Augmentations augs)
        {
        }

        public void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
        }

        public void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            try {
                int length = attributes.Length;
                if (length == 0) {
                    /** Avoid creating a new StartElement event object (if possible). */
                    XMLEvent start = fStAXValidatorHelper.CurrentEvent;
                    if (start != null) {
                        fEventWriter.Add(start);
                        return;
                    }
                }
                fEventWriter.Add(fEventFactory.CreateStartElement(element.prefix,
                        element.uri != null ? element.uri : "", element.localpart,
                        GetAttributeIterator(attributes, length), GetNamespaceIterator(),
                        fNamespaceContext.NamespaceContext));
            }
            catch (XMLStreamException e) {
                throw new XNIException(e);
            }
        }

        public void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            StartElement(element, attributes, augs);
            EndElement(element, augs);
        }

        public void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
        }

        public void TextDecl(string version, string encoding, Augmentations augs)
        {
        }

        public void EndGeneralEntity(string name, Augmentations augs)
        {
        }

        public void Characters(XMLString text, Augmentations augs)
        {
            if (!fIgnoreChars) {
                try {
                    if (!fInCDATA) {
                        fEventWriter.Add(fEventFactory.CreateCharacters(text.ToString()));
                    }
                    else {
                        fEventWriter.Add(fEventFactory.CreateCData(text.ToString()));
                    }
                }
                catch (XMLStreamException e) {
                    throw new XNIException(e);
                }
            }
        }

        public void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            Characters(text, augs);
        }

        public void EndElement(QName element, Augmentations augs)
        {
            try {
                /** Avoid creating a new EndElement event object (if possible). */
                XMLEvent end = fStAXValidatorHelper.CurrentEvent;
                if (end != null) {
                    fEventWriter.Add(end);
                }
                else {
                    fEventWriter.Add(fEventFactory.CreateEndElement(element.prefix,
                        element.uri, element.localpart, GetNamespaceIterator()));
                }
            }
            catch (XMLStreamException e) {
                throw new XNIException(e);
            }
        }

        public void StartCDATA(Augmentations augs)
        {
            fInCDATA = true;
        }

        public void EndCDATA(Augmentations augs)
        {
            fInCDATA = false;
        }

        public void EndDocument(Augmentations augs)
        {
        }

        public XMLDocumentSource DocumentSource
        {
            get
            {
                return null;
            }
            set
            {
            }
        }

        /*
        * Other methods.
        */
        private Iterator GetAttributeIterator(XMLAttributes attributes, int length)
        {
            return (length > 0) ? new AttributeIterator(this, attributes, length) : EMPTY_COLLECTION_ITERATOR;
        }

        private Iterator GetNamespaceIterator()
        {
            int length = fNamespaceContext.DeclaredPrefixCount;
            return (length > 0) ? new NamespaceIterator(this, length) : EMPTY_COLLECTION_ITERATOR;
        }

        /// <summary>An iterator over XMLAttributes which returns Attribute event objects.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal sealed class AttributeIterator : Iterator
        {
            private readonly StAXEventResultBuilder outer;

            internal XMLAttributes fAttributes;

            internal int fIndex;

            internal int fEnd;

            internal AttributeIterator(StAXEventResultBuilder outer, XMLAttributes attributes, int length)
            {
                this.outer = outer;
                fAttributes = attributes;
                fIndex = 0;
                fEnd = length;
            }

            public bool HasNext()
            {
                if (fIndex < fEnd) {
                    return true;
                }
                fAttributes = null;
                return false;
            }

            public object Next()
            {
                if (!HasNext()) {
                    throw new InvalidOperationException();
                }
                fAttributes.GetName(fIndex, outer.fAttrName);
                return outer.fEventFactory.CreateAttribute(outer.fAttrName.prefix,
                        outer.fAttrName.uri != null ? outer.fAttrName.uri : "",
                        outer.fAttrName.localpart, fAttributes.GetValue(fIndex++));
            }

            public void Remove()
            {
                throw new NotSupportedException();
            }
        }

        /// <summary>
        /// An iterator over the current context of a NamespaceContext
        /// which returns Namespace event objects.
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal sealed class NamespaceIterator : Iterator
        {
            private readonly StAXEventResultBuilder outer;

            internal LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.NamespaceContext fNC;

            internal int fIndex;

            internal int fEnd;

            internal NamespaceIterator(StAXEventResultBuilder outer, int length)
            {
                this.outer = outer;
                fNC = outer.fNamespaceContext.NamespaceContext;
                fIndex = 0;
                fEnd = length;
            }

            public bool HasNext()
            {
                if (fIndex < fEnd) {
                    return true;
                }
                fNC = null;
                return false;
            }

            public object Next()
            {
                if (!HasNext()) {
                    throw new InvalidOperationException();
                }
                string prefix = outer.fNamespaceContext.GetDeclaredPrefixAt(fIndex++);
                string uri = fNC.GetNamespaceURI(prefix);
                if (prefix.Length == 0) {
                    return outer.fEventFactory.CreateNamespace(uri != null ? uri : "");
                }
                else {
                    return outer.fEventFactory.CreateNamespace(prefix, uri != null ? uri : "");
                }
            }

            public void Remove()
            {
                throw new NotSupportedException();
            }
        }

        /// <summary>An iterator for an empty collection.</summary>
        private static readonly Iterator EMPTY_COLLECTION_ITERATOR = new EmptyIterator();

        /// <summary>PORT: Java anonymous Iterator over nothing.</summary>
        private sealed class EmptyIterator : Iterator
        {
            public bool HasNext() {
                return false;
            }
            public object Next() {
                throw new InvalidOperationException();
            }
            public void Remove() {
                throw new NotSupportedException();
            }
        }
    }
}
