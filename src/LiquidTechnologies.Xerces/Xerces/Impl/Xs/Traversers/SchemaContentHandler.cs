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
// (org/apache/xerces/impl/xs/traversers/SchemaContentHandler.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xs.Opti;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using NamespaceSupport = LiquidTechnologies.Xerces.Util.NamespaceSupport;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// SchemaContentHandler converts SAX events into XNI
    /// and passes them directly to the SchemaDOMParser.
    /// </summary>
    internal sealed class SchemaContentHandler : ContentHandler
    {
        /// <summary>Symbol table *</summary>
        private SymbolTable fSymbolTable;

        /// <summary>SchemaDOMParser, events will be delegated to SchemaDOMParser to pass</summary>
        private SchemaDOMParser fSchemaDOMParser;

        /// <summary>XML Locator wrapper for SAX. *</summary>
        private readonly SAXLocatorWrapper fSAXLocatorWrapper = new SAXLocatorWrapper();

        /// <summary>The namespace context of this document: stores namespaces in scope</summary>
        private NamespaceSupport fNamespaceContext = new NamespaceSupport();

        /// <summary>Indicate if push NamespaceContest is needed</summary>
        private bool fNeedPushNSContext;

        /// <summary>Flag used to track whether namespace declarations are reported as attributes.</summary>
        private bool fNamespacePrefixes = false;

        /// <summary>Flag used to track whether XML names and Namespace URIs have been internalized.</summary>
        private bool fStringsInternalized = false;

        /// <summary>Fields for start element, end element and characters.</summary>
        private readonly QName fElementQName = new QName();

        private readonly QName fAttributeQName = new QName();

        private readonly XMLAttributesImpl fAttributes = new XMLAttributesImpl();

        private readonly XMLString fTempString = new XMLString();

        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        /// <summary>Constructs an SchemaContentHandler.</summary>
        public SchemaContentHandler()
        {
        }

        /*
        * @see org.xml.sax.ContentHandler#setDocumentLocator(org.xml.sax.Locator)
        */
        public Document Document
        {
            get
            {
                return fSchemaDOMParser.Document;
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#setDocumentLocator(org.xml.sax.Locator)
        */
        public void SetDocumentLocator(Locator locator)
        {
            fSAXLocatorWrapper.Locator = locator;
        }

        /*
        * @see org.xml.sax.ContentHandler#startDocument()
        */
        public void StartDocument()
        {
            fNeedPushNSContext = true;
            fNamespaceContext.Reset();
            try {
                fSchemaDOMParser.StartDocument(fSAXLocatorWrapper, null, fNamespaceContext, null);
            }
            catch (XMLParseException e) {
                ConvertToSAXParseException(e);
            }
            catch (XNIException e) {
                ConvertToSAXException(e);
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#endDocument()
        */
        public void EndDocument()
        {
            fSAXLocatorWrapper.Locator = null;
            try {
                fSchemaDOMParser.EndDocument(null);
            }
            catch (XMLParseException e) {
                ConvertToSAXParseException(e);
            }
            catch (XNIException e) {
                ConvertToSAXException(e);
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#startPrefixMapping(java.lang.String, java.lang.String)
        */
        public void StartPrefixMapping(string prefix, string uri)
        {
            if (fNeedPushNSContext) {
                fNeedPushNSContext = false;
                fNamespaceContext.PushContext();
            }
            if (!fStringsInternalized) {
                prefix = (prefix != null) ? fSymbolTable.AddSymbol(prefix) : XMLSymbols.EMPTY_STRING;
                uri = (uri != null && uri.Length > 0) ? fSymbolTable.AddSymbol(uri) : null;
            }
            else {
                if (prefix == null) {
                    prefix = XMLSymbols.EMPTY_STRING;
                }
                if (uri != null && uri.Length == 0) {
                    uri = null;
                }
            }
            fNamespaceContext.DeclarePrefix(prefix, uri);
        }

        /*
        * @see org.xml.sax.ContentHandler#endPrefixMapping(java.lang.String)
        */
        public void EndPrefixMapping(string prefix)
        {
            // do nothing
        }

        /*
        * @see org.xml.sax.ContentHandler#startElement(java.lang.String, java.lang.String, java.lang.String, org.xml.sax.Attributes)
        */
        public void StartElement(string uri, string localName, string qName, Attributes atts)
        {
            if (fNeedPushNSContext) {
                fNamespaceContext.PushContext();
            }
            fNeedPushNSContext = true;

            // Fill element QName and XMLAttributes
            FillQName(fElementQName, uri, localName, qName);
            FillXMLAttributes(atts);

            // Add namespace declarations if necessary
            if (!fNamespacePrefixes) {
                int prefixCount = fNamespaceContext.DeclaredPrefixCount;
                if (prefixCount > 0) {
                    AddNamespaceDeclarations(prefixCount);
                }
            }

            try {
                fSchemaDOMParser.StartElement(fElementQName, fAttributes, null);
            }
            catch (XMLParseException e) {
                ConvertToSAXParseException(e);
            }
            catch (XNIException e) {
                ConvertToSAXException(e);
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#endElement(java.lang.String, java.lang.String, java.lang.String)
        */
        public void EndElement(string uri, string localName, string qName)
        {
            FillQName(fElementQName, uri, localName, qName);
            try {
                fSchemaDOMParser.EndElement(fElementQName, null);
            }
            catch (XMLParseException e) {
                ConvertToSAXParseException(e);
            }
            catch (XNIException e) {
                ConvertToSAXException(e);
            }
            finally {
                fNamespaceContext.PopContext();
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#characters(char[], int, int)
        */
        public void Characters(char[] ch, int start, int length)
        {
            try {
                fTempString.SetValues(ch, start, length);
                fSchemaDOMParser.Characters(fTempString, null);
            }
            catch (XMLParseException e) {
                ConvertToSAXParseException(e);
            }
            catch (XNIException e) {
                ConvertToSAXException(e);
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#ignorableWhitespace(char[], int, int)
        */
        public void IgnorableWhitespace(char[] ch, int start, int length)
        {
            try {
                fTempString.SetValues(ch, start, length);
                fSchemaDOMParser.IgnorableWhitespace(fTempString, null);
            }
            catch (XMLParseException e) {
                ConvertToSAXParseException(e);
            }
            catch (XNIException e) {
                ConvertToSAXException(e);
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#processingInstruction(java.lang.String, java.lang.String)
        */
        public void ProcessingInstruction(string target, string data)
        {
            try {
                fTempString.SetValues(data.ToCharArray(), 0, data.Length);
                fSchemaDOMParser.ProcessingInstruction(target, fTempString, null);
            }
            catch (XMLParseException e) {
                ConvertToSAXParseException(e);
            }
            catch (XNIException e) {
                ConvertToSAXException(e);
            }
        }

        /*
        * @see org.xml.sax.ContentHandler#skippedEntity(java.lang.String)
        */
        public void SkippedEntity(string arg)
        {
            // do-nothing
        }

        /*
        * Other methods
        */
        private void FillQName(QName toFill, string uri, string localpart, string rawname)
        {
            if (!fStringsInternalized) {
                uri = (uri != null && uri.Length > 0) ? fSymbolTable.AddSymbol(uri) : null;
                localpart = (localpart != null) ? fSymbolTable.AddSymbol(localpart) : XMLSymbols.EMPTY_STRING;
                rawname = (rawname != null) ? fSymbolTable.AddSymbol(rawname) : XMLSymbols.EMPTY_STRING;
            }
            else {
                if (uri != null && uri.Length == 0) {
                    uri = null;
                }
                if (localpart == null) {
                    localpart = XMLSymbols.EMPTY_STRING;
                }
                if (rawname == null) {
                    rawname = XMLSymbols.EMPTY_STRING;
                }
            }
            string prefix = XMLSymbols.EMPTY_STRING;
            int prefixIdx = rawname.IndexOf(':');
            if (prefixIdx != -1) {
                prefix = fSymbolTable.AddSymbol(rawname.Substring(0, prefixIdx));
                // local part may be an empty string if this is a namespace declaration
                if (localpart == XMLSymbols.EMPTY_STRING) {
                    localpart = fSymbolTable.AddSymbol(rawname.Substring(prefixIdx + 1));
                }
            }
            // local part may be an empty string if this is a namespace declaration
            else if (localpart == XMLSymbols.EMPTY_STRING) {
                localpart = rawname;
            }
            toFill.SetValues(prefix, localpart, rawname, uri);
        }

        private void FillXMLAttributes(Attributes atts)
        {
            fAttributes.RemoveAllAttributes();
            int attrCount = atts.Length;
            for (int i = 0; i < attrCount; ++i) {
                FillQName(fAttributeQName, atts.GetURI(i), atts.GetLocalName(i), atts.GetQName(i));
                string type = atts.GetType(i);
                fAttributes.AddAttributeNS(fAttributeQName, (type != null) ? type : XMLSymbols.fCDATASymbol, atts.GetValue(i));
                fAttributes.SetSpecified(i, true);
            }
        }

        private void AddNamespaceDeclarations(int prefixCount)
        {
            string prefix = null;
            string localpart = null;
            string rawname = null;
            string nsPrefix = null;
            string nsURI = null;
            for (int i = 0; i < prefixCount; ++i) {
                nsPrefix = fNamespaceContext.GetDeclaredPrefixAt(i);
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

        public void Reset(SchemaDOMParser schemaDOMParser, SymbolTable symbolTable, bool namespacePrefixes, bool stringsInternalized)
        {
            fSchemaDOMParser = schemaDOMParser;
            fSymbolTable = symbolTable;
            fNamespacePrefixes = namespacePrefixes;
            fStringsInternalized = stringsInternalized;
        }

        /*
        * Static methods
        */
        internal static void ConvertToSAXParseException(XMLParseException e)
        {
            Exception ex = e.Exception;
            if (ex == null) {
                // must be a parser exception; mine it for locator info and throw
                // a SAXParseException
                LocatorImpl locatorImpl = new LocatorImpl();
                locatorImpl.PublicId = e.PublicId;
                locatorImpl.SystemId = e.ExpandedSystemId;
                locatorImpl.LineNumber = e.LineNumber;
                locatorImpl.ColumnNumber = e.ColumnNumber;
                throw new SAXParseException(e.Message, locatorImpl);
            }
            if (ex is SAXException) {
                // why did we create an XMLParseException?
                throw (SAXException) ex;
            }
            throw new SAXException(ex);
        }

        internal static void ConvertToSAXException(XNIException e)
        {
            Exception ex = e.Exception;
            if (ex == null) {
                throw new SAXException(e.Message);
            }
            if (ex is SAXException) {
                throw (SAXException) ex;
            }
            throw new SAXException(ex);
        }
    }
}
