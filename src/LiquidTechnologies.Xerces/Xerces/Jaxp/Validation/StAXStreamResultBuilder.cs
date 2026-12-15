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
// (org/apache/xerces/jaxp/validation/StAXStreamResultBuilder.java, commit 12a1d295).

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
    /// <summary>StAX stream result builder.</summary>
    internal sealed class StAXStreamResultBuilder : StAXDocumentHandler
    {
        //
        // Data
        //
        private XMLStreamWriter fStreamWriter;

        private readonly JAXPNamespaceContextWrapper fNamespaceContext;

        private bool fIgnoreChars;

        private bool fInCDATA;

        private readonly QName fAttrName = new QName();

        public StAXStreamResultBuilder(JAXPNamespaceContextWrapper context)
        {
            fNamespaceContext = context;
        }

        /*
        * StAXDocumentHandler methods
        */
        public void SetStAXResult(StAXResult result)
        {
            fIgnoreChars = false;
            fInCDATA = false;
            fAttrName.Clear();
            fStreamWriter = (result != null) ? result.XMLStreamWriter : null;
        }

        public void StartDocument(XMLStreamReader reader)
        {
            string version = reader.Version;
            string encoding = reader.CharacterEncodingScheme;
            fStreamWriter.WriteStartDocument(encoding != null ? encoding : "UTF-8",
                    version != null ? version : "1.0");
        }

        public void EndDocument(XMLStreamReader reader)
        {
            fStreamWriter.WriteEndDocument();
            fStreamWriter.Flush();
        }

        public void Comment(XMLStreamReader reader)
        {
            fStreamWriter.WriteComment(reader.Text);
        }

        public void ProcessingInstruction(XMLStreamReader reader)
        {
            string data = reader.PIData;
            if (data != null && data.Length > 0) {
                fStreamWriter.WriteProcessingInstruction(reader.PITarget, data);
            }
            else {
                fStreamWriter.WriteProcessingInstruction(reader.PITarget);
            }
        }

        public void EntityReference(XMLStreamReader reader)
        {
            fStreamWriter.WriteEntityRef(reader.LocalName);
        }

        public void StartDocument(StartDocument @event)
        {
            string version = @event.Version;
            string encoding = @event.CharacterEncodingScheme;
            fStreamWriter.WriteStartDocument(encoding != null ? encoding : "UTF-8",
                    version != null ? version : "1.0");
        }

        public void EndDocument(EndDocument @event)
        {
            fStreamWriter.WriteEndDocument();
            fStreamWriter.Flush();
        }

        public void DoctypeDecl(DTD @event)
        {
            fStreamWriter.WriteDTD(@event.DocumentTypeDeclaration);
        }

        public void Characters(Characters @event)
        {
            fStreamWriter.WriteCharacters(@event.Data);
        }

        public void Cdata(Characters @event)
        {
            fStreamWriter.WriteCData(@event.Data);
        }

        public void Comment(Comment @event)
        {
            fStreamWriter.WriteComment(@event.Text);
        }

        public void ProcessingInstruction(ProcessingInstruction @event)
        {
            string data = @event.Data;
            if (data != null && data.Length > 0) {
                fStreamWriter.WriteProcessingInstruction(@event.Target, data);
            }
            else {
                fStreamWriter.WriteProcessingInstruction(@event.Target);
            }
        }

        public void EntityReference(EntityReference @event)
        {
            fStreamWriter.WriteEntityRef(@event.Name);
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
                if (element.prefix.Length > 0) {
                    fStreamWriter.WriteStartElement(element.prefix,
                            element.localpart, element.uri != null ? element.uri : "");
                }
                else if (element.uri != null){
                    fStreamWriter.WriteStartElement(element.uri, element.localpart);
                }
                else {
                    fStreamWriter.WriteStartElement(element.localpart);
                }
                int size = fNamespaceContext.DeclaredPrefixCount;
                LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.NamespaceContext nc = fNamespaceContext.NamespaceContext;
                for (int i = 0; i < size; ++i) {
                    string prefix = fNamespaceContext.GetDeclaredPrefixAt(i);
                    string uri = nc.GetNamespaceURI(prefix);
                    if (prefix.Length == 0) {
                        fStreamWriter.WriteDefaultNamespace(uri != null ? uri : "");
                    }
                    else {
                        fStreamWriter.WriteNamespace(prefix, uri != null ? uri : "");
                    }
                }
                size = attributes.Length;
                for (int i = 0; i < size; ++i) {
                    attributes.GetName(i, fAttrName);
                    if (fAttrName.prefix.Length > 0) {
                        fStreamWriter.WriteAttribute(fAttrName.prefix,
                                fAttrName.uri != null ? fAttrName.uri : "",
                                fAttrName.localpart, attributes.GetValue(i));
                    }
                    else if (fAttrName.uri != null) {
                        fStreamWriter.WriteAttribute(fAttrName.uri,
                                fAttrName.localpart, attributes.GetValue(i));
                    }
                    else {
                        fStreamWriter.WriteAttribute(fAttrName.localpart, attributes.GetValue(i));
                    }
                }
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
                        fStreamWriter.WriteCharacters(text.ch, text.offset, text.length);
                    }
                    else {
                        fStreamWriter.WriteCData(text.ToString());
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
                fStreamWriter.WriteEndElement();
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
    }
}
