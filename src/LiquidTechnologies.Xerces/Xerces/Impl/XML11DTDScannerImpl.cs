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
// (org/apache/xerces/impl/XML11DTDScannerImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class is responsible for scanning the declarations found
    /// in the internal and external subsets of a DTD in an XML document.
    /// The scanner acts as the sources for the DTD information which is
    /// communicated to the DTD handlers.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-char-refs</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-manager</li>
    /// </ul>
    /// </summary>
    public class XML11DTDScannerImpl : XMLDTDScannerImpl
    {
        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XML11DTDScannerImpl() : base()
        {
        }

        // <init>()
        /// <summary>Constructor for he use of non-XMLComponentManagers.</summary>
        public XML11DTDScannerImpl(SymbolTable symbolTable, XMLErrorReporter errorReporter, XMLEntityManager entityManager) : base(symbolTable, errorReporter, entityManager)
        {
        }

        //
        // XMLDTDScanner methods
        //
        
        //
        // XMLScanner methods
        //
        // NOTE:  this is a carbon copy of the code in XML11DocumentScannerImpl;
        // we need to override these methods in both places.  Ah for
        // multiple inheritance...
        // This needs to be refactored!!!  - NG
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
                // REVISIT:  it could really only be \n or 0x20; all else is normalized, no?  - neilg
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
            return (!XML11Char.IsXML11Valid(value));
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
        
        // note that, according to 4.3.4 of the XML 1.1 spec, XML 1.1
        // documents may invoke 1.0 entities; thus either version decl (or none!)
        // is allowed to appear in this context
        protected internal override bool VersionSupported(string version)
        {
            return version.Equals("1.1", StringComparison.Ordinal) || version.Equals("1.0", StringComparison.Ordinal);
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
