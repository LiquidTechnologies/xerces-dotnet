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
// (org/apache/xerces/jaxp/validation/StAXValidatorHelper.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using Attribute = LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>A validator helper for <c>StAXSource</c>s.</summary>
    internal sealed class StAXValidatorHelper : ValidatorHelper, EntityState
    {
        // property identifiers
        /// <summary>Property identifier: string interning.</summary>
        private const string STRING_INTERNING = "javax.xml.stream.isInterning";

        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: XML Schema validator.</summary>
        private static readonly string SCHEMA_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        private static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: validation manager.</summary>
        private static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: xml schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        //
        // Data
        //
        /// <summary>Error reporter.</summary>
        private readonly XMLErrorReporter fErrorReporter;

        /// <summary>Schema validator. *</summary>
        private readonly XMLSchemaValidatorImpl fSchemaValidator;

        /// <summary>Symbol table *</summary>
        private readonly SymbolTable fSymbolTable;

        /// <summary>Validation manager. *</summary>
        private readonly ValidationManager fValidationManager;

        /// <summary>Component manager. *</summary>
        private readonly XMLSchemaValidatorComponentManager fComponentManager;

        /// <summary>The namespace context of this document: stores namespaces in scope. *</summary>
        private readonly JAXPNamespaceContextWrapper fNamespaceContext;

        /// <summary>XML Locator wrapper for StAX. *</summary>
        private readonly StAXLocationWrapper fStAXLocationWrapper = new StAXLocationWrapper();

        /// <summary>On demand reader of the Location from an XMLStreamReader. *</summary>
        private readonly XMLStreamReaderLocation fXMLStreamReaderLocation = new XMLStreamReaderLocation();

        /// <summary>Map for tracking entity declarations.</summary>
        private Hashtable fEntities = null;

        /// <summary>Flag used to track whether XML names and Namespace URIs have been internalized.</summary>
        private bool fStringsInternalized = false;

        /// <summary>Validator helper for XMLStreamReaders. *</summary>
        private StreamHelper fStreamHelper;

        /// <summary>Validator helper for XMLEventReaders. *</summary>
        private EventHelper fEventHelper;

        /// <summary>StAX document handler. *</summary>
        private StAXDocumentHandler fStAXValidatorHandler;

        /// <summary>StAX stream result builder. *</summary>
        private StAXStreamResultBuilder fStAXStreamResultBuilder;

        /// <summary>StAX event result builder. *</summary>
        private StAXEventResultBuilder fStAXEventResultBuilder;

        /// <summary>Document depth. *</summary>
        private int fDepth = 0;

        /// <summary>Current event. *</summary>
        private XMLEvent fCurrentEvent = null;

        /// <summary>Fields for start element, end element, characters, comments and processing instructions. *</summary>
        internal readonly QName fElementQName = new QName();

        internal readonly QName fAttributeQName = new QName();

        internal readonly XMLAttributesImpl fAttributes = new XMLAttributesImpl();

        internal readonly List<string> fDeclaredPrefixes = new();

        internal readonly XMLString fTempString = new XMLString();

        internal readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        /// <summary>Flag indicating whether the schema version is 1.1.</summary>
        private readonly bool fIsXSD11;

        public StAXValidatorHelper(XMLSchemaValidatorComponentManager componentManager)
        {
            fComponentManager = componentManager;
            fErrorReporter = (XMLErrorReporter) fComponentManager.GetProperty(ERROR_REPORTER);
            fSchemaValidator = (XMLSchemaValidatorImpl) fComponentManager.GetProperty(SCHEMA_VALIDATOR);
            fSymbolTable = (SymbolTable) fComponentManager.GetProperty(SYMBOL_TABLE);
            fValidationManager = (ValidationManager) fComponentManager.GetProperty(VALIDATION_MANAGER);
            fNamespaceContext = new JAXPNamespaceContextWrapper(fSymbolTable);
            fNamespaceContext.DeclaredPrefixes = fDeclaredPrefixes;
            fIsXSD11 = Constants.W3C_XML_SCHEMA11_NS_URI.Equals(fComponentManager.GetProperty(XML_SCHEMA_VERSION));
        }

        /*
        * ValidatorHelper methods
        */
        public void Validate(Source source, Result result)
        {
            if (result is StAXResult || result == null) {
                StAXSource staxSource = (StAXSource) source;
                StAXResult staxResult = (StAXResult) result;
                try {
                    XMLStreamReader streamReader = staxSource.XMLStreamReader;
                    if (streamReader != null) {
                        // Hand off to XMLStreamReader helper.
                        if (fStreamHelper == null) {
                            fStreamHelper = new StreamHelper(this);
                        }
                        fStreamHelper.Validate(streamReader, staxResult);
                    }
                    else {
                        // Hand off to XMLEventReader helper.
                        if (fEventHelper == null) {
                            fEventHelper = new EventHelper(this);
                        }
                        fEventHelper.Validate(staxSource.XMLEventReader, staxResult);
                    }
                }
                catch (XMLStreamException e) {
                    throw new SAXException(e);
                }
                catch (XMLParseException e) {
                    throw Util.ToSAXParseException(e);
                }
                catch (XNIException e) {
                    throw Util.ToSAXException(e);
                }
                finally {
                    // Release references to application objects
                    fCurrentEvent = null;
                    fStAXLocationWrapper.Location = null;
                    fXMLStreamReaderLocation.SetXMLStreamReader(null);
                    if (fStAXValidatorHandler != null) {
                        fStAXValidatorHandler.SetStAXResult(null);
                    }
                }
                return;
            }
            throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                    "SourceResultMismatch",
                    new object [] {source.GetType().Name, result.GetType().Name}));
        }

        /*
        * EntityState methods
        */
        public bool IsEntityDeclared(string name)
        {
            if (fEntities != null) {
                return fEntities.ContainsKey(name);
            }
            return false;
        }

        public bool IsEntityUnparsed(string name)
        {
            if (fEntities != null) {
                EntityDeclaration entityDecl = (EntityDeclaration) fEntities[name];
                // If the entity is associated with a notation then it must be an unparsed entity.
                if (entityDecl != null) {
                    return (entityDecl.NotationName != null);
                }
            }
            return false;
        }

        /*
        * Other methods.
        */
        internal EntityDeclaration GetEntityDeclaration(string name)
        {
            return (fEntities != null) ? (EntityDeclaration) fEntities[name] : null;
        }

        internal XMLEvent CurrentEvent
        {
            get
            {
                return fCurrentEvent;
            }
        }

        /// <summary>Fills in a QName object.</summary>
        internal void FillQName(QName toFill, string uri, string localpart, string prefix)
        {
            if (!fStringsInternalized) {
                uri = (uri != null && uri.Length > 0) ? fSymbolTable.AddSymbol(uri) : null;
                localpart = (localpart != null) ? fSymbolTable.AddSymbol(localpart) : XMLSymbols.EMPTY_STRING;
                prefix = (prefix != null && prefix.Length > 0) ? fSymbolTable.AddSymbol(prefix) : XMLSymbols.EMPTY_STRING;
            }
            else {
                if (uri != null && uri.Length == 0) {
                    uri = null;
                }
                if (localpart == null) {
                    localpart = XMLSymbols.EMPTY_STRING;
                }
                if (prefix == null) {
                    prefix = XMLSymbols.EMPTY_STRING;
                }
            }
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

        /// <summary>Setup for validation. *</summary>
        internal void Setup(Location location, StAXResult result, bool stringsInternalized)
        {
            fDepth = 0;
            fComponentManager.Reset();
            SetupStAXResultHandler(result);
            fValidationManager.SetEntityState(this);
            if (fEntities != null && !fEntities.JavaIsEmpty()) {
                // should only clear this if the last document contained unparsed entities
                fEntities.Clear();
            }
            fStAXLocationWrapper.Location = location;
            fErrorReporter.SetDocumentLocator(fStAXLocationWrapper);
            fStringsInternalized = stringsInternalized;
        }

        /// <summary>Copies entity declarations into a hash map.</summary>
        internal void ProcessEntityDeclarations(IList entityDecls)
        {
            int size = (entityDecls != null) ? entityDecls.Count : 0;
            if (size > 0) {
                if (fEntities == null) {
                    fEntities = new Hashtable();
                }
                for (int i = 0; i < size; ++i) {
                    EntityDeclaration decl = (EntityDeclaration) entityDecls[i];
                    fEntities[decl.Name] = decl;
                }
            }
        }

        /// <summary>Sets up handler for <c>StAXResult</c>.</summary>
        private void SetupStAXResultHandler(StAXResult result)
        {
            // If there's no StAXResult, unset the validator handler
            if (result == null) {
                fStAXValidatorHandler = null;
                fSchemaValidator.DocumentHandler = null;
                return;
            }
            XMLStreamWriter writer = result.XMLStreamWriter;
            if (writer != null) {
                if (fStAXStreamResultBuilder == null) {
                    fStAXStreamResultBuilder = new StAXStreamResultBuilder(fNamespaceContext);
                }
                fStAXValidatorHandler = fStAXStreamResultBuilder;
                fStAXStreamResultBuilder.SetStAXResult(result);
            }
            else {
                if (fStAXEventResultBuilder == null) {
                    fStAXEventResultBuilder = new StAXEventResultBuilder(this, fNamespaceContext);
                }
                fStAXValidatorHandler = fStAXEventResultBuilder;
                fStAXEventResultBuilder.SetStAXResult(result);
            }
            fSchemaValidator.DocumentHandler = fStAXValidatorHandler;
        }

        /// <summary>Helper for <c>XMLStreamReader</c>s.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal sealed class StreamHelper
        {
            private readonly StAXValidatorHelper outer;

            internal StreamHelper(StAXValidatorHelper outer)
            {
                this.outer = outer;
            }

            internal void Validate(XMLStreamReader reader, StAXResult result)
            {
                if (reader.HasNext()) {
                    int eventType = reader.EventType;
                    if (eventType != XMLStreamConstants.START_DOCUMENT &&
                        eventType != XMLStreamConstants.START_ELEMENT) {
                        throw new SAXException(JAXPValidationMessageFormatter.FormatMessage(outer.fComponentManager.Locale,
                                "StAXIllegalInitialState", null));
                    }
                    outer.fXMLStreamReaderLocation.SetXMLStreamReader(reader);
                    object isInterning = false;
                    try {
                        isInterning = reader.GetProperty(STRING_INTERNING);
                    }
                    catch (Exception) {}
                    outer.Setup(outer.fXMLStreamReaderLocation, result, true.Equals(isInterning));
                    outer.fSchemaValidator.StartDocument(outer.fStAXLocationWrapper, null, outer.fNamespaceContext, null);
                    do {
                        switch (eventType) {
                            case XMLStreamConstants.START_ELEMENT:
                                ++outer.fDepth;
                                outer.FillQName(outer.fElementQName, reader.NamespaceURI,
                                        reader.LocalName, reader.Prefix);
                                FillXMLAttributes(reader);
                                FillDeclaredPrefixes(reader);
                                outer.fNamespaceContext.NamespaceContext = reader.NamespaceContext;
                                outer.fSchemaValidator.StartElement(outer.fElementQName, outer.fAttributes, null);
                                break;
                            case XMLStreamConstants.END_ELEMENT:
                                outer.FillQName(outer.fElementQName, reader.NamespaceURI,
                                        reader.LocalName, reader.Prefix);
                                FillDeclaredPrefixes(reader);
                                outer.fNamespaceContext.NamespaceContext = reader.NamespaceContext;
                                outer.fSchemaValidator.EndElement(outer.fElementQName, null);
                                --outer.fDepth;
                                break;
                            case XMLStreamConstants.CHARACTERS:
                            case XMLStreamConstants.SPACE:
                                outer.fTempString.SetValues(reader.TextCharacters,
                                        reader.TextStart, reader.TextLength);
                                outer.fSchemaValidator.Characters(outer.fTempString, null);
                                break;
                            case XMLStreamConstants.CDATA:
                                outer.fSchemaValidator.StartCDATA(null);
                                outer.fTempString.SetValues(reader.TextCharacters,
                                        reader.TextStart, reader.TextLength);
                                outer.fSchemaValidator.Characters(outer.fTempString, null);
                                outer.fSchemaValidator.EndCDATA(null);
                                break;
                            case XMLStreamConstants.START_DOCUMENT:
                                ++outer.fDepth;
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.StartDocument(reader);
                                }
                                break;
                            case XMLStreamConstants.PROCESSING_INSTRUCTION:
                                // The XSD 1.0 validator does nothing with processing instructions so bypass it unless it's 1.1.
                                if (outer.fIsXSD11) {
                                    string data = reader.PIData;
                                    if (data != null) {
                                        outer.fTempString.SetValues(data.ToCharArray(), 0, data.Length);
                                    }
                                    else {
                                        outer.fTempString.SetValues(new char[0], 0, 0);
                                    }
                                    outer.fSchemaValidator.ProcessingInstruction(reader.PITarget, outer.fTempString, null);
                                }
                                // Send the processing instruction event directly to the StAXDocumentHandler.
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.ProcessingInstruction(reader);
                                }
                                break;
                            case XMLStreamConstants.COMMENT:
                                // The XSD 1.0 validator does nothing with comments so bypass it unless it's 1.1.
                                if (outer.fIsXSD11) {
                                    outer.fTempString.SetValues(reader.TextCharacters,
                                            reader.TextStart, reader.TextLength);
                                    outer.fSchemaValidator.Comment(outer.fTempString, null);
                                }
                                // Send the comment event directly to the StAXDocumentHandler.
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.Comment(reader);
                                }
                                break;
                            case XMLStreamConstants.ENTITY_REFERENCE:
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.EntityReference(reader);
                                }
                                break;
                            case XMLStreamConstants.DTD:
                                outer.fComponentManager.CheckDoctype(outer.fStAXLocationWrapper);
                                outer.ProcessEntityDeclarations((IList) reader.GetProperty("javax.xml.stream.entities"));
                                break;
                        }
                        eventType = reader.Next();
                    }
                    while (reader.HasNext() && outer.fDepth > 0);
                    outer.fSchemaValidator.EndDocument(null);
                    if (eventType == XMLStreamConstants.END_DOCUMENT && outer.fStAXValidatorHandler != null) {
                        outer.fStAXValidatorHandler.EndDocument(reader);
                    }
                }
            }

            /// <summary>Fills in the XMLAttributes object.</summary>
            private void FillXMLAttributes(XMLStreamReader reader)
            {
                outer.fAttributes.RemoveAllAttributes();
                int len = reader.AttributeCount;
                for (int i = 0; i < len; ++i) {
                    outer.FillQName(outer.fAttributeQName, reader.GetAttributeNamespace(i),
                            reader.GetAttributeLocalName(i), reader.GetAttributePrefix(i));
                    string type = reader.GetAttributeType(i);
                    outer.fAttributes.AddAttributeNS(outer.fAttributeQName,
                            (type != null) ? type : XMLSymbols.fCDATASymbol, reader.GetAttributeValue(i));
                    outer.fAttributes.SetSpecified(i, reader.IsAttributeSpecified(i));
                }
            }

            /// <summary>Fills in the list of declared prefixes.</summary>
            private void FillDeclaredPrefixes(XMLStreamReader reader)
            {
                outer.fDeclaredPrefixes.Clear();
                int len = reader.NamespaceCount;
                for (int i = 0; i < len; ++i) {
                    string prefix = reader.GetNamespacePrefix(i);
                    outer.fDeclaredPrefixes.Add(prefix != null ? prefix : "");
                }
            }
        }

        /// <summary>Helper for <c>XMLEventReader</c>s.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal sealed class EventHelper
        {
            private readonly StAXValidatorHelper outer;

            //
            // Constants
            //
            /// <summary>Chunk size (1024).</summary>
            private const int CHUNK_SIZE = (1 << 10);

            /// <summary>Chunk mask (CHUNK_SIZE - 1).</summary>
            private const int CHUNK_MASK = CHUNK_SIZE - 1;

            //
            // Data
            //
            /// <summary>Array for holding character data. *</summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private readonly char[] fCharBuffer;

            internal EventHelper(StAXValidatorHelper outer)
            {
                this.outer = outer;
                fCharBuffer = new char[CHUNK_SIZE];
            }

            internal void Validate(XMLEventReader reader, StAXResult result)
            {
                outer.fCurrentEvent = reader.Peek();
                if (outer.fCurrentEvent != null) {
                    int eventType = outer.fCurrentEvent.EventType;
                    if (eventType != XMLStreamConstants.START_DOCUMENT &&
                        eventType != XMLStreamConstants.START_ELEMENT) {
                        throw new SAXException(JAXPValidationMessageFormatter.FormatMessage(outer.fComponentManager.Locale,
                                "StAXIllegalInitialState", null));
                    }
                    outer.Setup(null, result, false);
                    outer.fSchemaValidator.StartDocument(outer.fStAXLocationWrapper, null, outer.fNamespaceContext, null);
                    while (reader.HasNext()) {
                        outer.fCurrentEvent = reader.NextEvent();
                        eventType = outer.fCurrentEvent.EventType;
                        switch (eventType) {
                            case XMLStreamConstants.START_ELEMENT:
                                ++outer.fDepth;
                                StartElement start = outer.fCurrentEvent.AsStartElement();
                                FillQName(outer.fElementQName, start.Name);
                                FillXMLAttributes(start);
                                FillDeclaredPrefixes(start);
                                outer.fNamespaceContext.NamespaceContext = start.NamespaceContext;
                                outer.fStAXLocationWrapper.Location = start.Location;
                                outer.fSchemaValidator.StartElement(outer.fElementQName, outer.fAttributes, null);
                                break;
                            case XMLStreamConstants.END_ELEMENT:
                                EndElement end = outer.fCurrentEvent.AsEndElement();
                                FillQName(outer.fElementQName, end.Name);
                                FillDeclaredPrefixes(end);
                                outer.fStAXLocationWrapper.Location = end.Location;
                                outer.fSchemaValidator.EndElement(outer.fElementQName, null);
                                if (--outer.fDepth <= 0) {
                                    goto loop_break;
                                }
                                break;
                            case XMLStreamConstants.CHARACTERS:
                            case XMLStreamConstants.SPACE:
                                if (outer.fStAXValidatorHandler != null) {
                                    Characters chars = outer.fCurrentEvent.AsCharacters();
                                    outer.fStAXValidatorHandler.SetIgnoringCharacters(true);
                                    SendCharactersToValidator(chars.Data);
                                    outer.fStAXValidatorHandler.SetIgnoringCharacters(false);
                                    outer.fStAXValidatorHandler.Characters(chars);
                                }
                                else {
                                    SendCharactersToValidator(outer.fCurrentEvent.AsCharacters().Data);
                                }
                                break;
                            case XMLStreamConstants.CDATA:
                                if (outer.fStAXValidatorHandler != null) {
                                    Characters chars = outer.fCurrentEvent.AsCharacters();
                                    outer.fStAXValidatorHandler.SetIgnoringCharacters(true);
                                    outer.fSchemaValidator.StartCDATA(null);
                                    SendCharactersToValidator(outer.fCurrentEvent.AsCharacters().Data);
                                    outer.fSchemaValidator.EndCDATA(null);
                                    outer.fStAXValidatorHandler.SetIgnoringCharacters(false);
                                    outer.fStAXValidatorHandler.Cdata(chars);
                                }
                                else {
                                    outer.fSchemaValidator.StartCDATA(null);
                                    SendCharactersToValidator(outer.fCurrentEvent.AsCharacters().Data);
                                    outer.fSchemaValidator.EndCDATA(null);
                                }
                                break;
                            case XMLStreamConstants.START_DOCUMENT:
                                ++outer.fDepth;
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.StartDocument((StartDocument) outer.fCurrentEvent);
                                }
                                break;
                            case XMLStreamConstants.END_DOCUMENT:
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.EndDocument((EndDocument) outer.fCurrentEvent);
                                }
                                break;
                            case XMLStreamConstants.PROCESSING_INSTRUCTION:
                                // The XSD 1.0 validator does nothing with processing instructions so bypass it unless it's 1.1.
                                if (outer.fIsXSD11) {
                                    ProcessingInstruction pi = (ProcessingInstruction) outer.fCurrentEvent;
                                    FillXMLString(outer.fTempString, pi.Data);
                                    outer.fSchemaValidator.ProcessingInstruction(pi.Target, outer.fTempString, null);
                                }
                                // Send the processing instruction event directly to the StAXDocumentHandler.
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.ProcessingInstruction((ProcessingInstruction) outer.fCurrentEvent);
                                }
                                break;
                            case XMLStreamConstants.COMMENT:
                                // The XSD 1.0 validator does nothing with comments so bypass it unless it's 1.1.
                                if (outer.fIsXSD11) {
                                    Comment c = (Comment) outer.fCurrentEvent;
                                    FillXMLString(outer.fTempString, c.Text);
                                    outer.fSchemaValidator.Comment(outer.fTempString, null);
                                }
                                // Send the comment event directly to the StAXDocumentHandler.
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.Comment((Comment) outer.fCurrentEvent);
                                }
                                break;
                            case XMLStreamConstants.ENTITY_REFERENCE:
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.EntityReference((EntityReference) outer.fCurrentEvent);
                                }
                                break;
                            case XMLStreamConstants.DTD:
                                outer.fStAXLocationWrapper.Location = outer.fCurrentEvent.Location;
                                outer.fComponentManager.CheckDoctype(outer.fStAXLocationWrapper);
                                DTD dtd = (DTD) outer.fCurrentEvent;
                                outer.ProcessEntityDeclarations(dtd.Entities);
                                if (outer.fStAXValidatorHandler != null) {
                                    outer.fStAXValidatorHandler.DoctypeDecl(dtd);
                                }
                                break;
                        }
                    }
                    loop_break: ;
                    outer.fSchemaValidator.EndDocument(null);
                }
            }

            /// <summary>Fills in a QName object.</summary>
            private void FillQName(QName toFill, LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName toCopy)
            {
                outer.FillQName(toFill, toCopy.NamespaceURI, toCopy.LocalPart, toCopy.Prefix);
            }

            /// <summary>Fills in the XMLAttributes object.</summary>
            private void FillXMLAttributes(StartElement @event)
            {
                outer.fAttributes.RemoveAllAttributes();
                Iterator attrs = @event.Attributes;
                while (attrs.HasNext()) {
                    Attribute attr = (Attribute) attrs.Next();
                    FillQName(outer.fAttributeQName, attr.Name);
                    string type = attr.DTDType;
                    int idx = outer.fAttributes.Length;
                    outer.fAttributes.AddAttributeNS(outer.fAttributeQName,
                            (type != null) ? type : XMLSymbols.fCDATASymbol, attr.Value);
                    outer.fAttributes.SetSpecified(idx, attr.IsSpecified);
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
                outer.fDeclaredPrefixes.Clear();
                while (namespaces.HasNext()) {
                    Namespace ns = (Namespace) namespaces.Next();
                    string prefix = ns.Prefix;
                    outer.fDeclaredPrefixes.Add(prefix != null ? prefix : "");
                }
            }

            /// <summary>Send characters to the validator in CHUNK_SIZE character chunks.</summary>
            private void SendCharactersToValidator(string str)
            {
                if (str != null) {
                    int length = str.Length;
                    int remainder = length & CHUNK_MASK;
                    if (remainder > 0) {
                        str.GetChars(0, remainder, fCharBuffer, 0);
                        outer.fTempString.SetValues(fCharBuffer, 0, remainder);
                        outer.fSchemaValidator.Characters(outer.fTempString, null);
                    }
                    int i = remainder;
                    while (i < length) {
                        str.GetChars(i, i += CHUNK_SIZE, fCharBuffer, 0);
                        outer.fTempString.SetValues(fCharBuffer, 0, CHUNK_SIZE);
                        outer.fSchemaValidator.Characters(outer.fTempString, null);
                    }
                }
            }

            private void FillXMLString(XMLString toFill, string str)
            {
                int length;
                char[] strArray;
                if (str != null) {
                    length = str.Length;
                    if (length <= fCharBuffer.Length) {
                        str.GetChars(0, length, fCharBuffer, 0);
                        strArray = fCharBuffer;
                    }
                    else {
                        strArray = str.ToCharArray();
                    }
                }
                else {
                    length = 0;
                    strArray = new char[0];
                }
                toFill.SetValues(strArray, 0, length);
            }
        }

        /// <summary>On demand reader of the Location from an XMLStreamReader.</summary>
        internal sealed class XMLStreamReaderLocation : Location
        {
            private XMLStreamReader reader;

            public XMLStreamReaderLocation()
            {
            }

            public int CharacterOffset
            {
                get
                {
                    Location loc = GetLocation();
                    if (loc != null) {
                        return loc.CharacterOffset;
                    }
                    return -1;
                }
            }

            public int ColumnNumber
            {
                get
                {
                    Location loc = GetLocation();
                    if (loc != null) {
                        return loc.ColumnNumber;
                    }
                    return -1;
                }
            }

            public int LineNumber
            {
                get
                {
                    Location loc = GetLocation();
                    if (loc != null) {
                        return loc.LineNumber;
                    }
                    return -1;
                }
            }

            public string PublicId
            {
                get
                {
                    Location loc = GetLocation();
                    if (loc != null) {
                        return loc.PublicId;
                    }
                    return null;
                }
            }

            public string SystemId
            {
                get
                {
                    Location loc = GetLocation();
                    if (loc != null) {
                        return loc.SystemId;
                    }
                    return null;
                }
            }

            public void SetXMLStreamReader(XMLStreamReader reader)
            {
                this.reader = reader;
            }

            private Location GetLocation()
            {
                return reader != null ? reader.Location : null;
            }
        }
    }
}
