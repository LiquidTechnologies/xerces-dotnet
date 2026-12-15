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
// (org/apache/xerces/impl/xs/traversers/StAXSchemaParser.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xs.Opti;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using Attribute = LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute;
using ProcessingInstruction = LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.ProcessingInstruction;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// StAXSchemaParser reads StAX events, converts them into XNI events
    /// and passes them directly to the SchemaDOMParser.
    /// </summary>
    internal sealed class StAXSchemaParser
    {
        /// <summary>Chunk size (1024).</summary>
        private const int CHUNK_SIZE = (1 << 10);

        /// <summary>Chunk mask (CHUNK_SIZE - 1).</summary>
        private const int CHUNK_MASK = CHUNK_SIZE - 1;

        /// <summary>Array for holding character data. *</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly char[] fCharBuffer;

        /// <summary>Symbol table *</summary>
        private SymbolTable fSymbolTable = new SymbolTable();

        /// <summary>SchemaDOMParser, events will be delegated to SchemaDOMParser to pass</summary>
        private SchemaDOMParser fSchemaDOMParser;

        /// <summary>XML Locator wrapper for SAX. *</summary>
        private readonly StAXLocationWrapper fLocationWrapper = new StAXLocationWrapper();

        /// <summary>The namespace context of this document: stores namespaces in scope</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly JAXPNamespaceContextWrapper fNamespaceContext;

        /// <summary>Fields for start element, end element and characters.</summary>
        private readonly QName fElementQName = new QName();

        private readonly QName fAttributeQName = new QName();

        private readonly XMLAttributesImpl fAttributes = new XMLAttributesImpl();

        private readonly XMLString fTempString = new XMLString();

        private readonly ArrayList fDeclaredPrefixes = new ArrayList();

        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        private int fDepth;

        public StAXSchemaParser()
        {
            fCharBuffer = new char[CHUNK_SIZE];
            fNamespaceContext = new JAXPNamespaceContextWrapper(fSymbolTable);
                    fNamespaceContext.DeclaredPrefixes = fDeclaredPrefixes;
        }

        public void Reset(SchemaDOMParser schemaDOMParser, SymbolTable symbolTable)
        {
            fSchemaDOMParser = schemaDOMParser;
            fSymbolTable = symbolTable;
            fNamespaceContext.SymbolTable = fSymbolTable;
            fNamespaceContext.Reset();
        }

        public Document Document
        {
            get
            {
                return fSchemaDOMParser.Document;
            }
        }

        public void Parse(XMLEventReader input)
        {
            XMLEvent currentEvent = input.Peek();
            if (currentEvent != null) {
                int eventType = currentEvent.EventType;
                if (eventType != XMLStreamConstants.START_DOCUMENT &&
                    eventType != XMLStreamConstants.START_ELEMENT) {
                    throw new XMLStreamException();
                }
                fLocationWrapper.Location = currentEvent.Location;
                fSchemaDOMParser.StartDocument(fLocationWrapper, null, fNamespaceContext, null);
                while (input.HasNext()) {
                    currentEvent = input.NextEvent();
                    eventType = currentEvent.EventType;
                    switch (eventType) {
                    case XMLStreamConstants.START_ELEMENT:
                        ++fDepth;
                        StartElement start = currentEvent.AsStartElement();
                        FillQName(fElementQName, start.Name);
                        fLocationWrapper.Location = start.Location;
                        fNamespaceContext.NamespaceContext = start.NamespaceContext;
                        FillXMLAttributes(start);
                        FillDeclaredPrefixes(start);
                        AddNamespaceDeclarations();
                        fNamespaceContext.PushContext();
                        fSchemaDOMParser.StartElement(fElementQName, fAttributes, null);
                        break;
                    case XMLStreamConstants.END_ELEMENT:
                        EndElement end = currentEvent.AsEndElement();
                        FillQName(fElementQName, end.Name);
                        FillDeclaredPrefixes(end);
                        fLocationWrapper.Location = end.Location;
                        fSchemaDOMParser.EndElement(fElementQName, null);
                        fNamespaceContext.PopContext();
                        --fDepth;
                        if (fDepth <= 0) {
                            goto loop_break;
                        }
                        break;
                    case XMLStreamConstants.CHARACTERS:
                        SendCharactersToSchemaParser(currentEvent.AsCharacters().Data, false);
                        break;
                    case XMLStreamConstants.SPACE:
                        SendCharactersToSchemaParser(currentEvent.AsCharacters().Data, true);
                        break;
                    case XMLStreamConstants.CDATA:
                        fSchemaDOMParser.StartCDATA(null);
                        SendCharactersToSchemaParser(currentEvent.AsCharacters().Data, false);
                        fSchemaDOMParser.EndCDATA(null);
                        break;
                    case XMLStreamConstants.PROCESSING_INSTRUCTION:
                        ProcessingInstruction pi = (ProcessingInstruction)currentEvent;
                        FillProcessingInstruction(pi.Data);
                        fSchemaDOMParser.ProcessingInstruction(pi.Target, fTempString, null);
                        break;
                    case XMLStreamConstants.DTD:
                        /* There shouldn't be a DTD in the schema */
                        break;
                    case XMLStreamConstants.ENTITY_REFERENCE:
                        /* Not needed for schemas */
                        break;
                    case XMLStreamConstants.COMMENT:
                        /* No point in sending comments */
                        break;
                    case XMLStreamConstants.START_DOCUMENT:
                        fDepth++;
                        /* We automatically call startDocument before the loop */
                        break;
                    case XMLStreamConstants.END_DOCUMENT:
                        /* We automatically call endDocument after the loop */
                        break;
                    }
                }
                loop_break: ;
                fLocationWrapper.Location = null;
                fNamespaceContext.NamespaceContext = null;
                fSchemaDOMParser.EndDocument(null);
            }
        }

        public void Parse(XMLStreamReader input)
        {
            if (input.HasNext()) {
                int eventType = input.EventType;
                if (eventType != XMLStreamConstants.START_DOCUMENT &&
                    eventType != XMLStreamConstants.START_ELEMENT) {
                    throw new XMLStreamException();
                }
                fLocationWrapper.Location = input.Location;
                fSchemaDOMParser.StartDocument(fLocationWrapper, null, fNamespaceContext, null);
                bool first = true;
                while (input.HasNext()) {
                    if (!first) {
                        eventType = input.Next();
                    }
                    else {
                        first = false;
                    }
                    switch (eventType) {
                    case XMLStreamConstants.START_ELEMENT:
                        ++fDepth;
                        fLocationWrapper.Location = input.Location;
                        fNamespaceContext.NamespaceContext = input.NamespaceContext;
                        FillQName(fElementQName, input.NamespaceURI,
                            input.LocalName, input.Prefix);
                        FillXMLAttributes(input);
                        FillDeclaredPrefixes(input);
                        AddNamespaceDeclarations();
                        fNamespaceContext.PushContext();
                        fSchemaDOMParser.StartElement(fElementQName, fAttributes, null);
                        break;
                    case XMLStreamConstants.END_ELEMENT:
                        fLocationWrapper.Location = input.Location;
                        fNamespaceContext.NamespaceContext = input.NamespaceContext;
                        FillQName(fElementQName, input.NamespaceURI,
                            input.LocalName, input.Prefix);
                        FillDeclaredPrefixes(input);
                        fSchemaDOMParser.EndElement(fElementQName, null);
                        fNamespaceContext.PopContext();
                        --fDepth;
                        if (fDepth <= 0) {
                            goto loop_break;
                        }
                        break;
                    case XMLStreamConstants.CHARACTERS:
                        fTempString.SetValues(input.TextCharacters,
                            input.TextStart, input.TextLength);
                        fSchemaDOMParser.Characters(fTempString, null);
                        break;
                    case XMLStreamConstants.SPACE:
                        fTempString.SetValues(input.TextCharacters,
                            input.TextStart, input.TextLength);
                        fSchemaDOMParser.IgnorableWhitespace(fTempString, null);
                        break;
                    case XMLStreamConstants.CDATA:
                        fSchemaDOMParser.StartCDATA(null);
                        fTempString.SetValues(input.TextCharacters,
                            input.TextStart, input.TextLength);
                        fSchemaDOMParser.Characters(fTempString, null);
                        fSchemaDOMParser.EndCDATA(null);
                        break;
                    case XMLStreamConstants.PROCESSING_INSTRUCTION:
                        FillProcessingInstruction(input.PIData);
                        fSchemaDOMParser.ProcessingInstruction(input.PITarget, fTempString, null);
                        break;
                    case XMLStreamConstants.DTD:
                        /* There shouldn't be a DTD in the schema */
                        break;
                    case XMLStreamConstants.ENTITY_REFERENCE:
                        /* Not needed for schemas */
                        break;
                    case XMLStreamConstants.COMMENT:
                        /* No point in sending comments */
                        break;
                    case XMLStreamConstants.START_DOCUMENT:
                        ++fDepth;
                        /* We automatically call startDocument before the loop */
                        break;
                    case XMLStreamConstants.END_DOCUMENT:
                        /* We automatically call endDocument after the loop */
                        break;
                    }
                }
                loop_break: ;
                fLocationWrapper.Location = null;
                fNamespaceContext.NamespaceContext = null;
                fSchemaDOMParser.EndDocument(null);
            }
        }

        /// <summary>Send characters to the validator in CHUNK_SIZE character chunks.</summary>
        private void SendCharactersToSchemaParser(string str, bool whitespace)
        {
            if (str != null) {
                int length = str.Length;
                int remainder = length & CHUNK_MASK;
                if (remainder > 0) {
                    str.GetChars(0, remainder, fCharBuffer, 0);
                    fTempString.SetValues(fCharBuffer, 0, remainder);
                    if (whitespace) {
                        fSchemaDOMParser.IgnorableWhitespace(fTempString, null);
                    }
                    else {
                        fSchemaDOMParser.Characters(fTempString, null);
                    }
                }
                int i = remainder;
                while (i < length) {
                    str.GetChars(i, i += CHUNK_SIZE, fCharBuffer, 0);
                    fTempString.SetValues(fCharBuffer, 0, CHUNK_SIZE);
                    if (whitespace) {
                        fSchemaDOMParser.IgnorableWhitespace(fTempString, null);
                    }
                    else {
                        fSchemaDOMParser.Characters(fTempString, null);
                    }
                }
            }
        }

        // processing instructions must be sent all in one chunk
        private void FillProcessingInstruction(string data)
        {
            int dataLength = data.Length;
            char [] charBuffer = fCharBuffer;
            if (charBuffer.Length < dataLength) {
                // toCharArray() creates a newly allocated array, so it's okay
                // to keep a reference to it.
                charBuffer = data.ToCharArray();
            }
            else {
                data.GetChars(0, dataLength, charBuffer, 0);
            }
            fTempString.SetValues(charBuffer, 0, dataLength);
        }

        private void FillXMLAttributes(StartElement @event)
        {
            fAttributes.RemoveAllAttributes();
            Iterator attrs = @event.Attributes;
            while (attrs.HasNext()) {
                Attribute attr = (Attribute) attrs.Next();
                FillQName(fAttributeQName, attr.Name);
                string type = attr.DTDType;
                int idx = fAttributes.Length;
                fAttributes.AddAttributeNS(fAttributeQName,
                        (type != null) ? type : XMLSymbols.fCDATASymbol, attr.Value);
                fAttributes.SetSpecified(idx, attr.IsSpecified);
            }
        }

        private void FillXMLAttributes(XMLStreamReader input)
        {
            fAttributes.RemoveAllAttributes();
            int len = input.AttributeCount;
            for (int i = 0; i < len; ++i) {
                FillQName(fAttributeQName, input.GetAttributeNamespace(i),
                    input.GetAttributeLocalName(i), input.GetAttributePrefix(i));
                string type = input.GetAttributeType(i);
                fAttributes.AddAttributeNS(fAttributeQName,
                        (type != null) ? type : XMLSymbols.fCDATASymbol, input.GetAttributeValue(i));
                fAttributes.SetSpecified(i, input.IsAttributeSpecified(i));
            }
        }

        private void AddNamespaceDeclarations()
        {
            string prefix = null;
            string localpart = null;
            string rawname = null;
            string nsPrefix = null;
            string nsURI = null;

            Iterator iter = fDeclaredPrefixes.ToIterator();
            while (iter.HasNext()) {
                nsPrefix = (string) iter.Next();
                nsURI = fNamespaceContext.GetURI(nsPrefix);
                if (nsPrefix.Length > 0) {
                    prefix = XMLSymbols.PREFIX_XMLNS;
                    localpart = nsPrefix;
                    fStringBuffer.Clear();
                    fStringBuffer.Append(prefix);
                    fStringBuffer.Append(':');
                    fStringBuffer.Append(localpart);
                    rawname = fSymbolTable.AddSymbol(fStringBuffer.ch, fStringBuffer.offset, fStringBuffer.length);
                }
                else {
                    prefix = XMLSymbols.EMPTY_STRING;
                    localpart = XMLSymbols.PREFIX_XMLNS;
                    rawname = XMLSymbols.PREFIX_XMLNS;
                }
                fAttributeQName.SetValues(prefix, localpart, rawname, NamespaceContextConstants.XMLNS_URI);
                fAttributes.AddAttribute(fAttributeQName, XMLSymbols.fCDATASymbol,
                        (nsURI != null) ? nsURI : XMLSymbols.EMPTY_STRING);
            }
        }

        /// <summary>Fills in the list of declared prefixes.</summary>
        private void FillDeclaredPrefixes(StartElement @event)
        {
            FillDeclaredPrefixes(@event.Namespaces);
        }

        /// <summary>Fills in the list of declared prefixes.</summary>
        private void FillDeclaredPrefixes(EndElement @event)
        {
            FillDeclaredPrefixes(@event.Namespaces);
        }

        /// <summary>Fills in the list of declared prefixes.</summary>
        private void FillDeclaredPrefixes(Iterator namespaces)
        {
            fDeclaredPrefixes.Clear();
            while (namespaces.HasNext()) {
                Namespace ns = (Namespace) namespaces.Next();
                string prefix = ns.Prefix;
                fDeclaredPrefixes.Add(prefix != null ? prefix : "");
            }
        }

        /// <summary>Fills in the list of declared prefixes.</summary>
        private void FillDeclaredPrefixes(XMLStreamReader reader)
        {
            fDeclaredPrefixes.Clear();
            int len = reader.NamespaceCount;
            for (int i = 0; i < len; ++i) {
                string prefix = reader.GetNamespacePrefix(i);
                fDeclaredPrefixes.Add(prefix != null ? prefix : "");
            }
        }

        /// <summary>Fills in a QName object.</summary>
        private void FillQName(QName toFill, LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName toCopy)
        {
            FillQName(toFill, toCopy.NamespaceURI, toCopy.LocalPart, toCopy.Prefix);
        }

        /// <summary>Fills in a QName object.</summary>
        internal void FillQName(QName toFill, string uri, string localpart, string prefix)
        {
            uri = (uri != null && uri.Length > 0) ? fSymbolTable.AddSymbol(uri) : null;
            localpart = (localpart != null) ? fSymbolTable.AddSymbol(localpart) : XMLSymbols.EMPTY_STRING;
            prefix = (prefix != null && prefix.Length > 0) ? fSymbolTable.AddSymbol(prefix) : XMLSymbols.EMPTY_STRING;
            string raw = localpart;
            if (prefix != XMLSymbols.EMPTY_STRING) {
                fStringBuffer.Clear();
                fStringBuffer.Append(prefix);
                fStringBuffer.Append(':');
                fStringBuffer.Append(localpart);
                raw = fSymbolTable.AddSymbol(fStringBuffer.ch, fStringBuffer.offset, fStringBuffer.length);
            }
            toFill.SetValues(prefix, localpart, raw, uri);
        }
    }
}
