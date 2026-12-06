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
// (org/apache/xerces/impl/XML11DocumentScannerImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class is responsible for scanning XML document structure
    /// and content. The scanner acts as the source for the document
    /// information which is communicated to the document handler.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces</li>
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
    public class XML11DocumentScannerImpl : XMLDocumentScannerImpl
    {
        /// <summary>String.</summary>
        private readonly XMLString fString = new XMLString();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        private readonly XMLStringBuffer fStringBuffer2 = new XMLStringBuffer();

        private readonly XMLStringBuffer fStringBuffer3 = new XMLStringBuffer();

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XML11DocumentScannerImpl() : base()
        {
        }

        // <init>()
        
        //
        // overridden methods
        //
        
        // XMLDocumentFragmentImpl methods
        /// <summary>Scans element content.</summary>
        /// <returns>Returns the next character on the stream.</returns>
        protected internal override int ScanContent()
        {

            XMLString content = fString;
            int c = fEntityScanner.ScanContent(content);
            if (c == '\r' || c == 0x85 || c == 0x2028) {
                // happens when there is the character reference &#13;
                // but scanContent doesn't do entity expansions...
                // is this *really* necessary???  - NG
                fEntityScanner.ScanChar();
                fStringBuffer.Clear();
                fStringBuffer.Append(fString);
                fStringBuffer.Append((char)c);
                content = fStringBuffer;
                c = -1;
            }
            if (fDocumentHandler != null && content.length > 0) {
                fDocumentHandler.Characters(content, null);
            }

            if (c == ']' && fString.length == 0) {
                fStringBuffer.Clear();
                fStringBuffer.Append((char)fEntityScanner.ScanChar());
                // remember where we are in case we get an endEntity before we
                // could flush the buffer out - this happens when we're parsing an
                // entity which ends with a ]
                fInScanContent = true;
                //
                // We work on a single character basis to handle cases such as:
                // ']]]>' which we might otherwise miss.
                //
                if (fEntityScanner.SkipChar(']')) {
                    fStringBuffer.Append(']');
                    while (fEntityScanner.SkipChar(']')) {
                        fStringBuffer.Append(']');
                    }
                    if (fEntityScanner.SkipChar('>')) {
                        ReportFatalError("CDEndInContent", null);
                    }
                }
                if (fDocumentHandler != null && fStringBuffer.length != 0) {
                    fDocumentHandler.Characters(fStringBuffer, null);
                }
                fInScanContent = false;
                c = -1;
            }
            return c;
        }

        // scanContent():int
        /// <summary>
        /// Scans an attribute value and normalizes whitespace converting all
        /// whitespace characters to space characters.
        /// <pre>
        /// <c>[10] AttValue ::= '"' ([^&lt;&amp;"] | Reference)* '"' | "'" ([^&lt;&amp;'] | Reference)* "'"</c>
        /// </pre>
        /// <strong>Note:</strong> This method uses fStringBuffer2, anything in it at the time
        /// of calling is lost.
        /// </summary>
        /// <param name="value">the XMLString to fill in with the value</param>
        /// <param name="nonNormalizedValue">the XMLString to fill in with the non-normalized value</param>
        /// <param name="atName">the name of the attribute being parsed (for error msgs)</param>
        /// <param name="checkEntities">
        /// true if undeclared entities should be reported as VC violation,
        ///                      false if undeclared entities should be reported as WFC violation.
        /// </param>
        /// <param name="eleName">the name of element to which this attribute belongs</param>
        /// <returns>true if the non-normalized and normalized value are the same</returns>
        protected internal override bool ScanAttributeValue(XMLString value, XMLString nonNormalizedValue, string atName, bool checkEntities, string eleName)
        {
            // quote
            int quote = fEntityScanner.PeekChar();
            if (quote != '\'' && quote != '"') {
                ReportFatalError("OpenQuoteExpected", new object[]{eleName,atName});
            }

            fEntityScanner.ScanChar();
            int entityDepth = fEntityDepth;

            int c = fEntityScanner.ScanLiteral(quote, value);
            if (DEBUG_ATTR_NORMALIZATION) {
                Console.Out.WriteLine("** scanLiteral -> \""
                                   + value.ToString() + "\"");
            }

            int fromIndex = 0;
            if (c == quote && (fromIndex = IsUnchangedByNormalization(value)) == -1) {
                /** Both the non-normalized and normalized attribute values are equal. **/
                nonNormalizedValue.SetValues(value);
                int cquote1 = fEntityScanner.ScanChar();
                if (cquote1 != quote) {
                    ReportFatalError("CloseQuoteExpected", new object[]{eleName,atName});
                }
                return true;
            }
            fStringBuffer2.Clear();
            fStringBuffer2.Append(value);
            NormalizeWhitespace(value, fromIndex);
            if (DEBUG_ATTR_NORMALIZATION) {
                Console.Out.WriteLine("** normalizeWhitespace -> \""
                                   + value.ToString() + "\"");
            }
            if (c != quote) {
                fScanningAttribute = true;
                fStringBuffer.Clear();
                do {
                    fStringBuffer.Append(value);
                    if (DEBUG_ATTR_NORMALIZATION) {
                        Console.Out.WriteLine("** value2: \""
                                           + fStringBuffer.ToString() + "\"");
                    }
                    if (c == '&') {
                        fEntityScanner.SkipChar('&');
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append('&');
                        }
                        if (fEntityScanner.SkipChar('#')) {
                            if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append('#');
                            }
                            int ch = ScanCharReferenceValue(fStringBuffer, fStringBuffer2);
                            if (ch != -1) {
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value3: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                        }
                        else {
                            string entityName = fEntityScanner.ScanName();
                            if (entityName == null) {
                                ReportFatalError("NameRequiredInReference", null);
                            }
                            else if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append(entityName);
                            }
                            if (!fEntityScanner.SkipChar(';')) {
                                ReportFatalError("SemicolonRequiredInReference",
                                                 new object []{entityName});
                            }
                            else if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append(';');
                            }
                            if (entityName == fAmpSymbol) {
                                fStringBuffer.Append('&');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value5: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fAposSymbol) {
                                fStringBuffer.Append('\'');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value7: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fLtSymbol) {
                                fStringBuffer.Append('<');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value9: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fGtSymbol) {
                                fStringBuffer.Append('>');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** valueB: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fQuotSymbol) {
                                fStringBuffer.Append('"');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** valueD: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else {
                                if (fEntityManager.IsExternalEntity(entityName)) {
                                    ReportFatalError("ReferenceToExternalEntity",
                                                     new object[] { entityName });
                                }
                                else {
                                    if (!fEntityManager.IsDeclaredEntity(entityName)) {
                                        //WFC & VC: Entity Declared
                                        if (checkEntities) {
                                            if (fValidation) {
                                                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                                           "EntityNotDeclared",
                                                                           new object[]{entityName},
                                                                           XMLErrorReporter.SEVERITY_ERROR);
                                            }
                                        }
                                        else {
                                            ReportFatalError("EntityNotDeclared",
                                                             new object[]{entityName});
                                        }
                                    }
                                    fEntityManager.StartEntity(entityName, true);
                                }
                            }
                        }
                    }
                    else if (c == '<') {
                        ReportFatalError("LessthanInAttValue",
                                         new object[] { eleName, atName });
                        fEntityScanner.ScanChar();
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append((char)c);
                        }
                    }
                    else if (c == '%' || c == ']') {
                        fEntityScanner.ScanChar();
                        fStringBuffer.Append((char)c);
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append((char)c);
                        }
                        if (DEBUG_ATTR_NORMALIZATION) {
                            Console.Out.WriteLine("** valueF: \""
                                               + fStringBuffer.ToString() + "\"");
                        }
                    }
                    // note that none of these characters should ever get through
                    // XML11EntityScanner.  Not sure why
                    // this check was originally necessary.  - NG
                    else if (c == '\n' || c == '\r' || c == 0x85 || c == 0x2028) {
                        fEntityScanner.ScanChar();
                        fStringBuffer.Append(' ');
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append('\n');
                        }
                    }
                    else if (c != -1 && XMLChar.IsHighSurrogate(c)) {
                        fStringBuffer3.Clear();
                        if (ScanSurrogates(fStringBuffer3)) {
                            fStringBuffer.Append(fStringBuffer3);
                            if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append(fStringBuffer3);
                            }
                            if (DEBUG_ATTR_NORMALIZATION) {
                                Console.Out.WriteLine("** valueI: \""
                                                   + fStringBuffer.ToString()
                                                   + "\"");
                            }
                        }
                    }
                    else if (c != -1 && IsInvalidLiteral(c)) {
                        ReportFatalError("InvalidCharInAttValue",
                                         new object[] {eleName, atName, JavaInteger.ToString(c, 16)});
                        fEntityScanner.ScanChar();
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append((char)c);
                        }
                    }
                    c = fEntityScanner.ScanLiteral(quote, value);
                    if (entityDepth == fEntityDepth) {
                        fStringBuffer2.Append(value);
                    }
                    NormalizeWhitespace(value);
                } while (c != quote || entityDepth != fEntityDepth);
                fStringBuffer.Append(value);
                if (DEBUG_ATTR_NORMALIZATION) {
                    Console.Out.WriteLine("** valueN: \""
                                       + fStringBuffer.ToString() + "\"");
                }
                value.SetValues(fStringBuffer);
                fScanningAttribute = false;
            }
            nonNormalizedValue.SetValues(fStringBuffer2);

            // quote
            int cquote = fEntityScanner.ScanChar();
            if (cquote != quote) {
                ReportFatalError("CloseQuoteExpected", new object[]{eleName,atName});
            }
            return nonNormalizedValue.Equals(value.ch, value.offset, value.length);
        }

        // scanAttributeValue()
        
        //
        // XMLScanner methods
        //
        // NOTE:  this is a carbon copy of the code in XML11DTDScannerImpl;
        // we need to override these methods in both places.
        // this needs to be refactored!!!  - NG
        /// <summary>
        /// Scans public ID literal.
        ///
        /// [12] PubidLiteral ::= '"' PubidChar* '"' | "'" (PubidChar - "'")* "'"
        /// [13] PubidChar::= #x20 | #xD | #xA | [a-zA-Z0-9] | [-'()+,./:=?;!*#@$_%]
        ///
        /// The returned string is normalized according to the following rule,
        /// from http://www.w3.org/TR/REC-xml#dt-pubid:
        ///
        /// Before a match is attempted, all strings of white space in the public
        /// identifier must be normalized to single space characters (#x20), and
        /// leading and trailing white space must be removed.
        /// </summary>
        /// <param name="literal">The string to fill in with the public ID literal.</param>
        /// <returns>
        /// True on success.
        ///
        /// <strong>Note:</strong> This method uses fStringBuffer, anything in it at
        /// the time of calling is lost.
        /// </returns>
        protected internal override bool ScanPubidLiteral(XMLString literal)
        {
            int quote = fEntityScanner.ScanChar();
            if (quote != '\'' && quote != '"') {
                ReportFatalError("QuoteRequiredInPublicID", null);
                return false;
            }

            fStringBuffer.Clear();
            // skip leading whitespace
            bool skipSpace = true;
            bool dataok = true;
            while (true) {
                int c = fEntityScanner.ScanChar();
                // REVISIT:  none of these except \n and 0x20 should make it past the entity scanner
                if (c == ' ' || c == '\n' || c == '\r' || c == 0x85 || c == 0x2028) {
                    if (!skipSpace) {
                        // take the first whitespace as a space and skip the others
                        fStringBuffer.Append(' ');
                        skipSpace = true;
                    }
                }
                else if (c == quote) {
                    if (skipSpace) {
                        // if we finished on a space let's trim it
                        fStringBuffer.length--;
                    }
                    literal.SetValues(fStringBuffer);
                    break;
                }
                else if (XMLChar.IsPubid(c)) {
                    fStringBuffer.Append((char)c);
                    skipSpace = false;
                }
                else if (c == -1) {
                    ReportFatalError("PublicIDUnterminated", null);
                    return false;
                }
                else {
                    dataok = false;
                    ReportFatalError("InvalidCharInPublicID",
                                     new object[]{JavaInteger.ToHexString(c)});
                }
            }
            return dataok;
        }

        /// <summary>
        /// Normalize whitespace in an XMLString converting all whitespace
        /// characters to space characters.
        /// </summary>
        protected internal override void NormalizeWhitespace(XMLString value)
        {
             int end = value.offset + value.length;
             for (int i = value.offset; i < end; ++i) {
                int c = value.ch[i];
                if (XMLChar.IsSpace(c)) {
                    value.ch[i] = ' ';
                }
            }
        }

        /// <summary>
        /// Normalize whitespace in an XMLString converting all whitespace
        /// characters to space characters.
        /// </summary>
        protected internal override void NormalizeWhitespace(XMLString value, int fromIndex)
        {
            int end = value.offset + value.length;
            for (int i = value.offset + fromIndex; i < end; ++i) {
                int c = value.ch[i];
                if (XMLChar.IsSpace(c)) {
                    value.ch[i] = ' ';
                }
            }
        }

        /// <summary>Checks whether this string would be unchanged by normalization.</summary>
        /// <returns>
        /// -1 if the value would be unchanged by normalization,
        /// otherwise the index of the first whitespace character which
        /// would be transformed.
        /// </returns>
        protected internal override int IsUnchangedByNormalization(XMLString value)
        {
            int end = value.offset + value.length;
            for (int i = value.offset; i < end; ++i) {
                int c = value.ch[i];
                if (XMLChar.IsSpace(c)) {
                    return i - value.offset;
                }
            }
            return -1;
        }

        // returns true if the given character is not
        // valid with respect to the version of
        // XML understood by this scanner.
        protected internal override bool IsInvalid(int value)
        {
            return (XML11Char.IsXML11Invalid(value));
        }

        // isInvalid(int):  boolean
        
        // returns true if the given character is not
        // valid or may not be used outside a character reference
        // with respect to the version of XML understood by this scanner.
        protected internal override bool IsInvalidLiteral(int value)
        {
            return (!XML11Char.IsXML11ValidLiteral(value));
        }

        // isInvalidLiteral(int):  boolean
        
        // returns true if the given character is
        // a valid nameChar with respect to the version of
        // XML understood by this scanner.
        protected internal override bool IsValidNameChar(int value)
        {
            return (XML11Char.IsXML11Name(value));
        }

        // isValidNameChar(int):  boolean
        
        // returns true if the given character is
        // a valid nameStartChar with respect to the version of
        // XML understood by this scanner.
        protected internal override bool IsValidNameStartChar(int value)
        {
            return (XML11Char.IsXML11NameStart(value));
        }

        // isValidNameStartChar(int):  boolean
        
        // returns true if the given character is
        // a valid NCName character with respect to the version of
        // XML understood by this scanner.
        protected internal override bool IsValidNCName(int value)
        {
            return (XML11Char.IsXML11NCName(value));
        }

        // isValidNCName(int):  boolean
        
        // returns true if the given character is
        // a valid high surrogate for a nameStartChar
        // with respect to the version of XML understood
        // by this scanner.
        protected internal override bool IsValidNameStartHighSurrogate(int value)
        {
            return XML11Char.IsXML11NameHighSurrogate(value);
        }

        // isValidNameStartHighSurrogate(int):  boolean
        protected internal override bool VersionSupported(string version)
        {
            return (version.Equals("1.1", StringComparison.Ordinal) || version.Equals("1.0", StringComparison.Ordinal));
        }

        // versionSupported(String):  boolean
        
        // returns the error message key for unsupported
        // versions of XML with respect to the version of
        // XML understood by this scanner.
        protected internal override string VersionNotSupportedKey
        {
            get
            {
                return "VersionNotSupported11";
            }
        }

        // getVersionNotSupportedKey: String
    }
}
