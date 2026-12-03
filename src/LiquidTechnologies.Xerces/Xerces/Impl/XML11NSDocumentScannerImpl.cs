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
// (org/apache/xerces/impl/XML11NSDocumentScannerImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// The scanner acts as the source for the document
    /// information which is communicated to the document handler.
    ///
    /// This class scans an XML document, checks if document has a DTD, and if
    /// DTD is not found the scanner will remove the DTD Validator from the pipeline and perform
    /// namespace binding.
    ///
    /// Note: This scanner should only be used when the namespace processing is on!
    ///
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces {true} -- if the value of this
    ///      feature is set to false this scanner must not be used.</li>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://apache.org/xml/features/nonvalidating/load-external-dtd</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-char-refs</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-builtin-refs</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-manager</li>
    ///  <li>http://apache.org/xml/properties/internal/dtd-scanner</li>
    /// </ul>
    /// </summary>
    public class XML11NSDocumentScannerImpl : XML11DocumentScannerImpl
    {
        /// <summary>
        /// If is true, the dtd validator is no longer in the pipeline
        /// and the scanner should bind namespaces
        /// </summary>
        protected internal bool fBindNamespaces;

        /// <summary>
        /// If validating parser, make sure we report an error in the
        ///  scanner if DTD grammar is missing.
        /// </summary>
        protected internal bool fPerformValidation;

        // private data
        //
        /// <summary>DTD validator</summary>
        private XMLDTDValidatorFilter fDTDValidator;

        /// <summary>
        /// Saw spaces after element name or between attributes.
        ///
        ///
        /// This is reserved for the case where scanning of a start element spans
        /// several methods, as is the case when scanning the start of a root element
        /// where a DTD external subset may be read after scanning the element name.
        ///
        /// </summary>
        private bool fSawSpace;

        /// <summary>
        /// The scanner is responsible for removing DTD validator
        /// from the pipeline if it is not needed.
        /// </summary>
        /// <param name="validator">the DTD validator from the pipeline</param>
        public virtual void SetDTDValidator(XMLDTDValidatorFilter validator)
        {
            fDTDValidator = validator;
        }

        /// <summary>
        /// Scans a start element. This method will handle the binding of
        /// namespace information and notifying the handler of the start
        /// of the element.
        /// <pre>
        /// [44] EmptyElemTag ::= '&lt;' Name (S Attribute)* S? '/>'
        /// [40] STag ::= '&lt;' Name (S Attribute)* S? '>'
        /// </pre>
        /// <strong>Note:</strong> This method assumes that the leading
        /// '&lt;' character has been consumed.
        ///
        /// <strong>Note:</strong> This method uses the fElementQName and
        /// fAttributes variables. The contents of these variables will be
        /// destroyed. The caller should copy important information out of
        /// these variables before calling this method.
        ///
        /// </summary>
        /// <returns>true if element is empty. (i.e. It matches production [44])</returns>
        protected internal override bool ScanStartElement()
        {
            if (DEBUG_CONTENT_SCANNING)
                Console.Out.WriteLine(">>> scanStartElementNS()");

            // Note: namespace processing is on by default
            fEntityScanner.ScanQName(fElementQName);
            // REVISIT - [Q] Why do we need this local variable? -- mrglavas
            string rawname = fElementQName.rawname;
            if (fBindNamespaces) {
                fNamespaceContext.PushContext();
                if (fScannerState == SCANNER_STATE_ROOT_ELEMENT) {
                    if (fPerformValidation) {
                        fErrorReporter.ReportError(
                            XMLMessageFormatter.XML_DOMAIN,
                            "MSG_GRAMMAR_NOT_FOUND",
                            new object[] { rawname },
                            XMLErrorReporter.SEVERITY_ERROR);

                        if (fDoctypeName == null
                            || !fDoctypeName.Equals(rawname, StringComparison.Ordinal)) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XML_DOMAIN,
                                "RootElementTypeMustMatchDoctypedecl",
                                new object[] { fDoctypeName, rawname },
                                XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                }
            }

            // push element stack
            fCurrentElement = fElementStack.PushElement(fElementQName);

            // attributes
            bool empty = false;
            fAttributes.RemoveAllAttributes();
            do {
                // spaces
                bool sawSpace = fEntityScanner.SkipSpaces();

                // end tag?
                int c = fEntityScanner.PeekChar();
                if (c == '>') {
                    fEntityScanner.ScanChar();
                    break;
                } else if (c == '/') {
                    fEntityScanner.ScanChar();
                    if (!fEntityScanner.SkipChar('>')) {
                        ReportFatalError(
                            "ElementUnterminated",
                            new object[] { rawname });
                    }
                    empty = true;
                    break;
                } else if (!IsValidNameStartChar(c) || !sawSpace) {
                    // Second chance. Check if this character is a high
                    // surrogate of a valid name start character.
                    if (!IsValidNameStartHighSurrogate(c) || !sawSpace) {
                        ReportFatalError(
                            "ElementUnterminated",
                            new object[] { rawname });
                    }
                }

                // attributes
                ScanAttribute(fAttributes);

            } while (true);

            if (fBindNamespaces) {
                // REVISIT: is it required? forbit xmlns prefix for element
                if (fElementQName.prefix == XMLSymbols.PREFIX_XMLNS) {
                    fErrorReporter.ReportError(
                        XMLMessageFormatter.XMLNS_DOMAIN,
                        "ElementXMLNSPrefix",
                        new object[] { fElementQName.rawname },
                        XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }

                // bind the element
                string prefix =
                    fElementQName.prefix != null
                        ? fElementQName.prefix
                        : XMLSymbols.EMPTY_STRING;
                // assign uri to the element
                fElementQName.uri = fNamespaceContext.GetURI(prefix);
                // make sure that object in the element stack is updated as well
                fCurrentElement.uri = fElementQName.uri;

                if (fElementQName.prefix == null && fElementQName.uri != null) {
                    fElementQName.prefix = XMLSymbols.EMPTY_STRING;
                    // making sure that the object in the element stack is updated too.
                    fCurrentElement.prefix = XMLSymbols.EMPTY_STRING;
                }
                if (fElementQName.prefix != null && fElementQName.uri == null) {
                    fErrorReporter.ReportError(
                        XMLMessageFormatter.XMLNS_DOMAIN,
                        "ElementPrefixUnbound",
                        new object[] {
                            fElementQName.prefix,
                            fElementQName.rawname },
                        XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }

                // bind attributes (xmlns are already bound bellow)
                int length = fAttributes.Length;
                for (int i = 0; i < length; i++) {
                    fAttributes.GetName(i, fAttributeQName);

                    string aprefix =
                        fAttributeQName.prefix != null
                            ? fAttributeQName.prefix
                            : XMLSymbols.EMPTY_STRING;
                    string uri = fNamespaceContext.GetURI(aprefix);
                    // REVISIT: try removing the first "if" and see if it is faster.
                    //
                    if (fAttributeQName.uri != null
                        && fAttributeQName.uri == uri) {
                        continue;
                    }
                    if (aprefix != XMLSymbols.EMPTY_STRING) {
                        fAttributeQName.uri = uri;
                        if (uri == null) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "AttributePrefixUnbound",
                                new object[] {
                                    fElementQName.rawname,
                                    fAttributeQName.rawname,
                                    aprefix },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                        fAttributes.SetURI(i, uri);
                    }
                }

                if (length > 1) {
                    QName name = fAttributes.CheckDuplicatesNS();
                    if (name != null) {
                        if (name.uri != null) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "AttributeNSNotUnique",
                                new object[] {
                                    fElementQName.rawname,
                                    name.localpart,
                                    name.uri },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        } else {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "AttributeNotUnique",
                                new object[] {
                                    fElementQName.rawname,
                                    name.rawname },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }
                }
            }

            // call handler
            if (fDocumentHandler != null) {
                if (empty) {

                    //decrease the markup depth..
                    fMarkupDepth--;

                    // check that this element was opened in the same entity
                    if (fMarkupDepth < fEntityStack[fEntityDepth - 1]) {
                        ReportFatalError(
                            "ElementEntityMismatch",
                            new object[] { fCurrentElement.rawname });
                    }

                    fDocumentHandler.EmptyElement(fElementQName, fAttributes, null);

                    if (fBindNamespaces) {
                        fNamespaceContext.PopContext();
                    }
                    //pop the element off the stack..
                    fElementStack.PopElement(fElementQName);
                } else {
                    fDocumentHandler.StartElement(fElementQName, fAttributes, null);
                }
            }

            if (DEBUG_CONTENT_SCANNING)
                Console.Out.WriteLine("<<< scanStartElement(): " + empty);
            return empty;
        }

        // scanStartElement():boolean
        /// <summary>Scans the name of an element in a start or empty tag.</summary>
        /// <seealso cref="ScanStartElement"/>
        protected internal override void ScanStartElementName()
        {
            // Note: namespace processing is on by default
            fEntityScanner.ScanQName(fElementQName);
            // Must skip spaces here because the DTD scanner
            // would consume them at the end of the external subset.
            fSawSpace = fEntityScanner.SkipSpaces();
        }

        // scanStartElementName()
        /// <summary>Scans the remainder of a start or empty tag after the element name.</summary>
        /// <seealso cref="ScanStartElement"/>
        /// <returns>true if element is empty</returns>
        protected internal override bool ScanStartElementAfterName()
        {

            // REVISIT - [Q] Why do we need this local variable? -- mrglavas
            string rawname = fElementQName.rawname;
            if (fBindNamespaces) {
                fNamespaceContext.PushContext();
                if (fScannerState == SCANNER_STATE_ROOT_ELEMENT) {
                    if (fPerformValidation) {
                        fErrorReporter.ReportError(
                            XMLMessageFormatter.XML_DOMAIN,
                            "MSG_GRAMMAR_NOT_FOUND",
                            new object[] { rawname },
                            XMLErrorReporter.SEVERITY_ERROR);

                        if (fDoctypeName == null
                            || !fDoctypeName.Equals(rawname, StringComparison.Ordinal)) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XML_DOMAIN,
                                "RootElementTypeMustMatchDoctypedecl",
                                new object[] { fDoctypeName, rawname },
                                XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                }
            }

            // push element stack
            fCurrentElement = fElementStack.PushElement(fElementQName);

            // attributes
            bool empty = false;
            fAttributes.RemoveAllAttributes();
            do {

                // end tag?
                int c = fEntityScanner.PeekChar();
                if (c == '>') {
                    fEntityScanner.ScanChar();
                    break;
                } else if (c == '/') {
                    fEntityScanner.ScanChar();
                    if (!fEntityScanner.SkipChar('>')) {
                        ReportFatalError(
                            "ElementUnterminated",
                            new object[] { rawname });
                    }
                    empty = true;
                    break;
                } else if (!IsValidNameStartChar(c) || !fSawSpace) {
                    // Second chance. Check if this character is a high
                    // surrogate of a valid name start character.
                    if (!IsValidNameStartHighSurrogate(c) || !fSawSpace) {
                        ReportFatalError(
                            "ElementUnterminated",
                            new object[] { rawname });
                    }
                }

                // attributes
                ScanAttribute(fAttributes);

                // spaces
                fSawSpace = fEntityScanner.SkipSpaces();

            } while (true);

            if (fBindNamespaces) {
                // REVISIT: is it required? forbit xmlns prefix for element
                if (fElementQName.prefix == XMLSymbols.PREFIX_XMLNS) {
                    fErrorReporter.ReportError(
                        XMLMessageFormatter.XMLNS_DOMAIN,
                        "ElementXMLNSPrefix",
                        new object[] { fElementQName.rawname },
                        XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }

                // bind the element
                string prefix =
                    fElementQName.prefix != null
                        ? fElementQName.prefix
                        : XMLSymbols.EMPTY_STRING;
                // assign uri to the element
                fElementQName.uri = fNamespaceContext.GetURI(prefix);
                // make sure that object in the element stack is updated as well
                fCurrentElement.uri = fElementQName.uri;

                if (fElementQName.prefix == null && fElementQName.uri != null) {
                    fElementQName.prefix = XMLSymbols.EMPTY_STRING;
                    // making sure that the object in the element stack is updated too.
                    fCurrentElement.prefix = XMLSymbols.EMPTY_STRING;
                }
                if (fElementQName.prefix != null && fElementQName.uri == null) {
                    fErrorReporter.ReportError(
                        XMLMessageFormatter.XMLNS_DOMAIN,
                        "ElementPrefixUnbound",
                        new object[] {
                            fElementQName.prefix,
                            fElementQName.rawname },
                        XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }

                // bind attributes (xmlns are already bound bellow)
                int length = fAttributes.Length;
                for (int i = 0; i < length; i++) {
                    fAttributes.GetName(i, fAttributeQName);

                    string aprefix =
                        fAttributeQName.prefix != null
                            ? fAttributeQName.prefix
                            : XMLSymbols.EMPTY_STRING;
                    string uri = fNamespaceContext.GetURI(aprefix);
                    // REVISIT: try removing the first "if" and see if it is faster.
                    //
                    if (fAttributeQName.uri != null
                        && fAttributeQName.uri == uri) {
                        continue;
                    }
                    if (aprefix != XMLSymbols.EMPTY_STRING) {
                        fAttributeQName.uri = uri;
                        if (uri == null) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "AttributePrefixUnbound",
                                new object[] {
                                    fElementQName.rawname,
                                    fAttributeQName.rawname,
                                    aprefix },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                        fAttributes.SetURI(i, uri);
                    }
                }

                if (length > 1) {
                    QName name = fAttributes.CheckDuplicatesNS();
                    if (name != null) {
                        if (name.uri != null) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "AttributeNSNotUnique",
                                new object[] {
                                    fElementQName.rawname,
                                    name.localpart,
                                    name.uri },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        } else {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "AttributeNotUnique",
                                new object[] {
                                    fElementQName.rawname,
                                    name.rawname },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }
                }
            }

            // call handler
            if (fDocumentHandler != null) {
                if (empty) {

                    //decrease the markup depth..
                    fMarkupDepth--;

                    // check that this element was opened in the same entity
                    if (fMarkupDepth < fEntityStack[fEntityDepth - 1]) {
                        ReportFatalError(
                            "ElementEntityMismatch",
                            new object[] { fCurrentElement.rawname });
                    }

                    fDocumentHandler.EmptyElement(fElementQName, fAttributes, null);

                    if (fBindNamespaces) {
                        fNamespaceContext.PopContext();
                    }
                    //pop the element off the stack..
                    fElementStack.PopElement(fElementQName);
                } else {
                    fDocumentHandler.StartElement(fElementQName, fAttributes, null);
                }
            }

            if (DEBUG_CONTENT_SCANNING)
                Console.Out.WriteLine("<<< scanStartElementAfterName(): " + empty);
            return empty;
        }

        // scanStartElementAfterName()
        /// <summary>
        /// Scans an attribute.
        /// <pre>
        /// [41] Attribute ::= Name Eq AttValue
        /// </pre>
        /// <strong>Note:</strong> This method assumes that the next
        /// character on the stream is the first character of the attribute
        /// name.
        ///
        /// <strong>Note:</strong> This method uses the fAttributeQName and
        /// fQName variables. The contents of these variables will be
        /// destroyed.
        ///
        /// </summary>
        /// <param name="attributes">the attributes list for the scanned attribute</param>
        protected internal virtual void ScanAttribute(XMLAttributesImpl attributes)
        {
            if (DEBUG_CONTENT_SCANNING)
                Console.Out.WriteLine(">>> scanAttribute()");

            // name
            fEntityScanner.ScanQName(fAttributeQName);

            // equals
            fEntityScanner.SkipSpaces();
            if (!fEntityScanner.SkipChar('=')) {
                ReportFatalError(
                    "EqRequiredInAttribute",
                    new object[] {
                        fCurrentElement.rawname,
                        fAttributeQName.rawname });
            }
            fEntityScanner.SkipSpaces();

            // content
            int attrIndex;

            if (fBindNamespaces) {
                attrIndex = attributes.Length;
                attributes.AddAttributeNS(
                    fAttributeQName,
                    XMLSymbols.fCDATASymbol,
                    null);
            } else {
                int oldLen = attributes.Length;
                attrIndex =
                    attributes.AddAttribute(
                        fAttributeQName,
                        XMLSymbols.fCDATASymbol,
                        null);

                // WFC: Unique Att Spec
                if (oldLen == attributes.Length) {
                    ReportFatalError(
                        "AttributeNotUnique",
                        new object[] {
                            fCurrentElement.rawname,
                            fAttributeQName.rawname });
                }
            }

            // Scan attribute value and return true if the non-normalized and normalized value are the same
            bool isSameNormalizedAttr = ScanAttributeValue(this.fTempString, fTempString2,
                    fAttributeQName.rawname, fIsEntityDeclaredVC, fCurrentElement.rawname);

            string value = fTempString.ToString();
            attributes.SetValue(attrIndex, value);
            // If the non-normalized and normalized value are the same, avoid creating a new string.
            if (!isSameNormalizedAttr) {
                attributes.SetNonNormalizedValue(attrIndex, fTempString2.ToString());
            }
            attributes.SetSpecified(attrIndex, true);

            // record namespace declarations if any.
            if (fBindNamespaces) {

                string localpart = fAttributeQName.localpart;
                string prefix =
                    fAttributeQName.prefix != null
                        ? fAttributeQName.prefix
                        : XMLSymbols.EMPTY_STRING;
                // when it's of form xmlns="..." or xmlns:prefix="...",
                // it's a namespace declaration. but prefix:xmlns="..." isn't.
                if (prefix == XMLSymbols.PREFIX_XMLNS
                    || prefix == XMLSymbols.EMPTY_STRING
                    && localpart == XMLSymbols.PREFIX_XMLNS) {

                    // get the internalized value of this attribute
                    string uri = fSymbolTable.AddSymbol(value);

                    // 1. "xmlns" can't be bound to any namespace
                    if (prefix == XMLSymbols.PREFIX_XMLNS
                        && localpart == XMLSymbols.PREFIX_XMLNS) {
                        fErrorReporter.ReportError(
                            XMLMessageFormatter.XMLNS_DOMAIN,
                            "CantBindXMLNS",
                            new object[] { fAttributeQName },
                            XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }

                    // 2. the namespace for "xmlns" can't be bound to any prefix
                    if (uri == NamespaceContextConstants.XMLNS_URI) {
                        fErrorReporter.ReportError(
                            XMLMessageFormatter.XMLNS_DOMAIN,
                            "CantBindXMLNS",
                            new object[] { fAttributeQName },
                            XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }

                    // 3. "xml" can't be bound to any other namespace than it's own
                    if (localpart == XMLSymbols.PREFIX_XML) {
                        if (uri != NamespaceContextConstants.XML_URI) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "CantBindXML",
                                new object[] { fAttributeQName },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }
                    // 4. the namespace for "xml" can't be bound to any other prefix
                    else {
                        if (uri == NamespaceContextConstants.XML_URI) {
                            fErrorReporter.ReportError(
                                XMLMessageFormatter.XMLNS_DOMAIN,
                                "CantBindXML",
                                new object[] { fAttributeQName },
                                XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }

                    prefix =
                        localpart != XMLSymbols.PREFIX_XMLNS
                            ? localpart
                            : XMLSymbols.EMPTY_STRING;

                    // Declare prefix in context. Removing the association between a prefix and a
                    // namespace name is permitted in XML 1.1, so if the uri value is the empty string,
                    // the prefix is being unbound. -- mrglavas
                    fNamespaceContext.DeclarePrefix(
                        prefix,
                        uri.Length != 0 ? uri : null);
                    // bind namespace attribute to a namespace
                    attributes.SetURI(
                        attrIndex,
                        fNamespaceContext.GetURI(XMLSymbols.PREFIX_XMLNS));

                } else {
                    // attempt to bind attribute
                    if (fAttributeQName.prefix != null) {
                        attributes.SetURI(
                            attrIndex,
                            fNamespaceContext.GetURI(fAttributeQName.prefix));
                    }
                }
            }

            if (DEBUG_CONTENT_SCANNING)
                Console.Out.WriteLine("<<< scanAttribute()");
        }

        // scanAttribute(XMLAttributes)
        /// <summary>
        /// Scans an end element.
        /// <pre>
        /// [42] ETag ::= '&lt;/' Name S? '>'
        /// </pre>
        /// <strong>Note:</strong> This method uses the fElementQName variable.
        /// The contents of this variable will be destroyed. The caller should
        /// copy the needed information out of this variable before calling
        /// this method.
        /// </summary>
        /// <returns>the element depth</returns>
        protected internal override int ScanEndElement()
        {
            if (DEBUG_CONTENT_SCANNING)
                Console.Out.WriteLine(">>> scanEndElement()");

            // pop context
            fElementStack.PopElement(fElementQName);

            // Take advantage of the fact that next string _should_ be "fElementQName.rawName",
            //In scanners most of the time is consumed on checks done for XML characters, we can
            // optimize on it and avoid the checks done for endElement,
            //we will also avoid symbol table lookup - neeraj.bajaj@sun.com

            // this should work both for namespace processing true or false...

            //REVISIT: if the string is not the same as expected.. we need to do better error handling..
            //We can skip this for now... In any case if the string doesn't match -- document is not well formed.
            if (!fEntityScanner.SkipString(fElementQName.rawname)) {
                ReportFatalError(
                    "ETagRequired",
                    new object[] { fElementQName.rawname });
            }

            // end
            fEntityScanner.SkipSpaces();
            if (!fEntityScanner.SkipChar('>')) {
                ReportFatalError(
                    "ETagUnterminated",
                    new object[] { fElementQName.rawname });
            }
            fMarkupDepth--;

            //we have increased the depth for two markup "<" characters
            fMarkupDepth--;

            // check that this element was opened in the same entity
            if (fMarkupDepth < fEntityStack[fEntityDepth - 1]) {
                ReportFatalError(
                    "ElementEntityMismatch",
                    new object[] { fCurrentElement.rawname });
            }

            // call handler
            if (fDocumentHandler != null) {

                fDocumentHandler.EndElement(fElementQName, null);
                if (fBindNamespaces) {
                    fNamespaceContext.PopContext();
                }

            }

            return fMarkupDepth;
        }

        // scanEndElement():int
        public override void Reset(XMLComponentManager componentManager)
        {

            base.Reset(componentManager);
            fPerformValidation = false;
            fBindNamespaces = false;
        }

        /// <summary>Creates a content dispatcher.</summary>
        protected internal override Dispatcher CreateContentDispatcher()
        {
            return new NS11ContentDispatcher(this);
        }

        // createContentDispatcher():Dispatcher
        /// <summary>Dispatcher to handle content scanning.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class NS11ContentDispatcher : ContentDispatcher
        {
            private readonly XML11NSDocumentScannerImpl outer;

            internal NS11ContentDispatcher(XML11NSDocumentScannerImpl outer) : base(outer)
            {
                this.outer = outer;
            }

            /// <summary>
            /// Scan for root element hook. This method is a hook for
            /// subclasses to add code that handles scanning for the root
            /// element. This method will also attempt to remove DTD validator
            /// from the pipeline, if there is no DTD grammar. If DTD validator
            /// is no longer in the pipeline bind namespaces in the scanner.
            /// </summary>
            /// <returns>
            /// True if the caller should stop and return true which
            ///          allows the scanner to switch to a new scanning
            ///          dispatcher. A return value of false indicates that
            ///          the content dispatcher should continue as normal.
            /// </returns>
            protected internal override bool ScanRootElementHook()
            {

                if (outer.fExternalSubsetResolver != null && !outer.fSeenDoctypeDecl
                    && !outer.fDisallowDoctype && (outer.fValidation || outer.fLoadExternalDTD)) {
                    outer.ScanStartElementName();
                    ResolveExternalSubsetAndRead();
                    ReconfigurePipeline();
                    if (outer.ScanStartElementAfterName()) {
                        outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                        outer.SetDispatcher(outer.fTrailingMiscDispatcher);
                        return true;
                    }
                }
                else {
                    ReconfigurePipeline();
                    if (outer.ScanStartElement()) {
                        outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                        outer.SetDispatcher(outer.fTrailingMiscDispatcher);
                        return true;
                    }
                }
                return false;
            }

            // scanRootElementHook():boolean
            /// <summary>
            /// Re-configures pipeline by removing the DTD validator
            /// if no DTD grammar exists. If no validator exists in the
            /// pipeline or there is no DTD grammar, namespace binding
            /// is performed by the scanner in the enclosing class.
            /// </summary>
            private void ReconfigurePipeline()
            {
                if (outer.fDTDValidator == null) {
                    outer.fBindNamespaces = true;
                }
                else if (!outer.fDTDValidator.HasGrammar()) {
                    outer.fBindNamespaces = true;
                    outer.fPerformValidation = outer.fDTDValidator.Validate();
                    // re-configure pipeline
                    XMLDocumentSource source = outer.fDTDValidator.DocumentSource;
                    XMLDocumentHandler handler = outer.fDTDValidator.DocumentHandler;
                    source.DocumentHandler = handler;
                    if (handler != null)
                        handler.DocumentSource = source;
                    outer.fDTDValidator.DocumentSource = null;
                    outer.fDTDValidator.DocumentHandler = null;
                }
            }

            // reconfigurePipeline()
        }
    }
}
