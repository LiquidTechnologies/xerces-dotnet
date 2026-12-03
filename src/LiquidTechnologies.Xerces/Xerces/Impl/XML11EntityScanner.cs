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
// (org/apache/xerces/impl/XML11EntityScanner.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// Implements the entity scanner methods in
    /// the context of XML 1.1.
    /// </summary>
    public class XML11EntityScanner : XMLEntityScanner
    {
        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XML11EntityScanner() : base()
        {
        }

        // <init>()
        
        //
        // XMLEntityScanner methods
        //
        /// <summary>
        /// Returns the next character on the input.
        ///
        /// <strong>Note:</strong> The character is <em>not</em> consumed.
        /// </summary>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public override int PeekChar()
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // peek at character
            int c = fCurrentEntity.ch[fCurrentEntity.position];

            // return peeked character
            if (fCurrentEntity.IsExternal) {
                return (c != '\r' && c != 0x85 && c != 0x2028) ? c : '\n';
            }
            else {
                return c;
            }
        }

        // peekChar():int
        /// <summary>
        /// Returns the next character on the input.
        ///
        /// <strong>Note:</strong> The character is consumed.
        /// </summary>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public override int ScanChar()
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan character
            int c = fCurrentEntity.ch[fCurrentEntity.position++];
            bool external = false;
            if (c == '\n' ||
                ((c == '\r' || c == 0x85 || c == 0x2028) && (external = fCurrentEntity.IsExternal))) {
                fCurrentEntity.lineNumber++;
                fCurrentEntity.columnNumber = 1;
                if (fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = (char)c;
                    Load(1, false);
                }
                if (c == '\r' && external) {
                    if (fCurrentEntity.position < fCurrentEntity.count) {
                        int cc = fCurrentEntity.ch[fCurrentEntity.position++];
                        if (cc != '\n' && cc != 0x85) {
                            fCurrentEntity.position--;
                        }
                    }
                }
                c = '\n';
            }

            // return character that was scanned
            fCurrentEntity.columnNumber++;
            return c;
        }

        // scanChar():int
        /// <summary>
        /// Returns a string matching the NMTOKEN production appearing immediately
        /// on the input as a symbol, or null if NMTOKEN Name string is present.
        ///
        /// <strong>Note:</strong> The NMTOKEN characters are consumed.
        ///
        /// <strong>Note:</strong> The string returned must be a symbol. The
        /// SymbolTable can be used for this purpose.
        /// </summary>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.SymbolTable"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11Name"/>
        public override string ScanNmtoken()
        {
            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan nmtoken
            int offset = fCurrentEntity.position;

            do {
                char ch = fCurrentEntity.ch[fCurrentEntity.position];
                if (XML11Char.IsXML11Name(ch)) {
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length18 = fCurrentEntity.position - offset;
                        if (length18 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length18);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length18);
                        }
                        offset = 0;
                        if (Load(length18, false)) {
                            break;
                        }
                    }
                }
                else if (XML11Char.IsXML11NameHighSurrogate(ch)) {
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length17 = fCurrentEntity.position - offset;
                        if (length17 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length17);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length17);
                        }
                        offset = 0;
                        if (Load(length17, false)) {
                            --fCurrentEntity.startPosition;
                            --fCurrentEntity.position;
                            break;
                        }
                    }
                    char ch2 = fCurrentEntity.ch[fCurrentEntity.position];
                    if ( !XMLChar.IsLowSurrogate(ch2) ||
                         !XML11Char.IsXML11Name(XMLChar.Supplemental(ch, ch2)) ) {
                        --fCurrentEntity.position;
                        break;
                    }
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length16 = fCurrentEntity.position - offset;
                        if (length16 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length16);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length16);
                        }
                        offset = 0;
                        if (Load(length16, false)) {
                            break;
                        }
                    }
                }
                else {
                    break;
                }
            }
            while (true);

            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length;

            // return nmtoken
            string symbol = null;
            if (length > 0) {
                symbol = fSymbolTable.AddSymbol(fCurrentEntity.ch, offset, length);
            }
            return symbol;
        }

        // scanNmtoken():String
        /// <summary>
        /// Returns a string matching the Name production appearing immediately
        /// on the input as a symbol, or null if no Name string is present.
        ///
        /// <strong>Note:</strong> The Name characters are consumed.
        ///
        /// <strong>Note:</strong> The string returned must be a symbol. The
        /// SymbolTable can be used for this purpose.
        /// </summary>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.SymbolTable"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11Name"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11NameStart"/>
        public override string ScanName()
        {
            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan name
            int offset = fCurrentEntity.position;
            char ch = fCurrentEntity.ch[offset];

            if (XML11Char.IsXML11NameStart(ch)) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    offset = 0;
                    if (Load(1, false)) {
                        fCurrentEntity.columnNumber++;
                        string symbol4 = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 1);
                        return symbol4;
                    }
                }
            }
            else if (XML11Char.IsXML11NameHighSurrogate(ch)) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    offset = 0;
                    if (Load(1, false)) {
                        --fCurrentEntity.position;
                        --fCurrentEntity.startPosition;
                        return null;
                    }
                }
                char ch2 = fCurrentEntity.ch[fCurrentEntity.position];
                if ( !XMLChar.IsLowSurrogate(ch2) ||
                     !XML11Char.IsXML11NameStart(XMLChar.Supplemental(ch, ch2)) ) {
                    --fCurrentEntity.position;
                    return null;
                }
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    fCurrentEntity.ch[1] = ch2;
                    offset = 0;
                    if (Load(2, false)) {
                        fCurrentEntity.columnNumber += 2;
                        string symbol3 = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 2);
                        return symbol3;
                    }
                }
            }
            else {
                return null;
            }

            do {
                ch = fCurrentEntity.ch[fCurrentEntity.position];
                if (XML11Char.IsXML11Name(ch)) {
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length15 = fCurrentEntity.position - offset;
                        if (length15 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length15);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length15);
                        }
                        offset = 0;
                        if (Load(length15, false)) {
                            break;
                        }
                    }
                }
                else if (XML11Char.IsXML11NameHighSurrogate(ch)) {
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length14 = fCurrentEntity.position - offset;
                        if (length14 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length14);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length14);
                        }
                        offset = 0;
                        if (Load(length14, false)) {
                            --fCurrentEntity.position;
                            --fCurrentEntity.startPosition;
                            break;
                        }
                    }
                    char ch2 = fCurrentEntity.ch[fCurrentEntity.position];
                    if ( !XMLChar.IsLowSurrogate(ch2) ||
                         !XML11Char.IsXML11Name(XMLChar.Supplemental(ch, ch2)) ) {
                        --fCurrentEntity.position;
                        break;
                    }
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length13 = fCurrentEntity.position - offset;
                        if (length13 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length13);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length13);
                        }
                        offset = 0;
                        if (Load(length13, false)) {
                            break;
                        }
                    }
                }
                else {
                    break;
                }
            }
            while (true);

            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length;

            // return name
            string symbol = null;
            if (length > 0) {
                symbol = fSymbolTable.AddSymbol(fCurrentEntity.ch, offset, length);
            }
            return symbol;
        }

        // scanName():String
        /// <summary>
        /// Returns a string matching the NCName production appearing immediately
        /// on the input as a symbol, or null if no NCName string is present.
        ///
        /// <strong>Note:</strong> The NCName characters are consumed.
        ///
        /// <strong>Note:</strong> The string returned must be a symbol. The
        /// SymbolTable can be used for this purpose.
        /// </summary>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.SymbolTable"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11NCName"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11NCNameStart"/>
        public override string ScanNCName()
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan name
            int offset = fCurrentEntity.position;
            char ch = fCurrentEntity.ch[offset];

            if (XML11Char.IsXML11NCNameStart(ch)) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    offset = 0;
                    if (Load(1, false)) {
                        fCurrentEntity.columnNumber++;
                        string symbol2 = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 1);
                        return symbol2;
                    }
                }
            }
            else if (XML11Char.IsXML11NameHighSurrogate(ch)) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    offset = 0;
                    if (Load(1, false)) {
                        --fCurrentEntity.position;
                        --fCurrentEntity.startPosition;
                        return null;
                    }
                }
                char ch2 = fCurrentEntity.ch[fCurrentEntity.position];
                if ( !XMLChar.IsLowSurrogate(ch2) ||
                     !XML11Char.IsXML11NCNameStart(XMLChar.Supplemental(ch, ch2)) ) {
                    --fCurrentEntity.position;
                    return null;
                }
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    fCurrentEntity.ch[1] = ch2;
                    offset = 0;
                    if (Load(2, false)) {
                        fCurrentEntity.columnNumber += 2;
                        string symbol1 = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 2);
                        return symbol1;
                    }
                }
            }
            else {
                return null;
            }

            do {
                ch = fCurrentEntity.ch[fCurrentEntity.position];
                if (XML11Char.IsXML11NCName(ch)) {
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length12 = fCurrentEntity.position - offset;
                        if (length12 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length12);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length12);
                        }
                        offset = 0;
                        if (Load(length12, false)) {
                            break;
                        }
                    }
                }
                else if (XML11Char.IsXML11NameHighSurrogate(ch)) {
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length11 = fCurrentEntity.position - offset;
                        if (length11 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length11);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length11);
                        }
                        offset = 0;
                        if (Load(length11, false)) {
                            --fCurrentEntity.startPosition;
                            --fCurrentEntity.position;
                            break;
                        }
                    }
                    char ch2 = fCurrentEntity.ch[fCurrentEntity.position];
                    if ( !XMLChar.IsLowSurrogate(ch2) ||
                         !XML11Char.IsXML11NCName(XMLChar.Supplemental(ch, ch2)) ) {
                        --fCurrentEntity.position;
                        break;
                    }
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length10 = fCurrentEntity.position - offset;
                        if (length10 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length10);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length10);
                        }
                        offset = 0;
                        if (Load(length10, false)) {
                            break;
                        }
                    }
                }
                else {
                    break;
                }
            }
            while (true);

            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length;

            // return name
            string symbol = null;
            if (length > 0) {
                symbol = fSymbolTable.AddSymbol(fCurrentEntity.ch, offset, length);
            }
            return symbol;
        }

        // scanNCName():String
        /// <summary>
        /// Scans a qualified name from the input, setting the fields of the
        /// QName structure appropriately.
        ///
        /// <strong>Note:</strong> The qualified name characters are consumed.
        ///
        ///
        /// <strong>Note:</strong> The strings used to set the values of the
        /// QName structure must be symbols. The SymbolTable can be used for
        /// this purpose.
        ///
        /// </summary>
        /// <param name="qname">the qualified name structure to fill</param>
        /// <returns>
        /// Returns true if a qualified name appeared immediately on
        ///         the input and was scanned, false otherwise
        /// </returns>
        /// <exception cref="IOException">Thrown if i/o error occurs</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.SymbolTable"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11Name"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11NameStart"/>
        public override bool ScanQName(QName qname)
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan qualified name
            int offset = fCurrentEntity.position;
            char ch = fCurrentEntity.ch[offset];

            if (XML11Char.IsXML11NCNameStart(ch)) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    offset = 0;
                    if (Load(1, false)) {
                        fCurrentEntity.columnNumber++;
                        string name = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 1);
                        qname.SetValues(null, name, name, null);
                        return true;
                    }
                }
            }
            else if (XML11Char.IsXML11NameHighSurrogate(ch)) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    offset = 0;
                    if (Load(1, false)) {
                        --fCurrentEntity.startPosition;
                        --fCurrentEntity.position;
                        return false;
                    }
                }
                char ch2 = fCurrentEntity.ch[fCurrentEntity.position];
                if ( !XMLChar.IsLowSurrogate(ch2) ||
                     !XML11Char.IsXML11NCNameStart(XMLChar.Supplemental(ch, ch2)) ) {
                    --fCurrentEntity.position;
                    return false;
                }
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = ch;
                    fCurrentEntity.ch[1] = ch2;
                    offset = 0;
                    if (Load(2, false)) {
                        fCurrentEntity.columnNumber += 2;
                        string name = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 2);
                        qname.SetValues(null, name, name, null);
                        return true;
                    }
                }
            }
            else {
                return false;
            }

            int index = -1;
            bool sawIncompleteSurrogatePair = false;
            do {
                ch = fCurrentEntity.ch[fCurrentEntity.position];
                if (XML11Char.IsXML11Name(ch)) {
                    if (ch == ':') {
                        if (index != -1) {
                            break;
                        }
                        index = fCurrentEntity.position;
                    }
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length9 = fCurrentEntity.position - offset;
                        if (length9 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length9);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length9);
                        }
                        if (index != -1) {
                            index = index - offset;
                        }
                        offset = 0;
                        if (Load(length9, false)) {
                            break;
                        }
                    }
                }
                else if (XML11Char.IsXML11NameHighSurrogate(ch)) {
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length8 = fCurrentEntity.position - offset;
                        if (length8 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length8);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length8);
                        }
                        if (index != -1) {
                            index = index - offset;
                        }
                        offset = 0;
                        if (Load(length8, false)) {
                            sawIncompleteSurrogatePair = true;
                            --fCurrentEntity.startPosition;
                            --fCurrentEntity.position;
                            break;
                        }
                    }
                    char ch2 = fCurrentEntity.ch[fCurrentEntity.position];
                    if ( !XMLChar.IsLowSurrogate(ch2) ||
                         !XML11Char.IsXML11Name(XMLChar.Supplemental(ch, ch2)) ) {
                        sawIncompleteSurrogatePair = true;
                        --fCurrentEntity.position;
                        break;
                    }
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length7 = fCurrentEntity.position - offset;
                        if (length7 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length7);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length7);
                        }
                        if (index != -1) {
                            index = index - offset;
                        }
                        offset = 0;
                        if (Load(length7, false)) {
                            break;
                        }
                    }
                }
                else {
                    break;
                }
            }
            while (true);

            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length;

            if (length > 0) {
                string prefix = null;
                string localpart = null;
                string rawname = fSymbolTable.AddSymbol(fCurrentEntity.ch,
                                                        offset, length);
                if (index != -1) {
                    int prefixLength = index - offset;
                    prefix = fSymbolTable.AddSymbol(fCurrentEntity.ch,
                                                        offset, prefixLength);
                    int len = length - prefixLength - 1;
                    int startLocal = index +1;
                    if (!XML11Char.IsXML11NCNameStart(fCurrentEntity.ch[startLocal]) &&
                        (!XML11Char.IsXML11NameHighSurrogate(fCurrentEntity.ch[startLocal]) ||
                        sawIncompleteSurrogatePair)){
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "IllegalQName",
                                                   null,
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }
                    localpart = fSymbolTable.AddSymbol(fCurrentEntity.ch,
                                                       index + 1, len);

                }
                else {
                    localpart = rawname;
                }
                qname.SetValues(prefix, localpart, rawname, null);
                return true;
            }
            return false;
        }

        // scanQName(QName):boolean
        /// <summary>
        /// Scans a range of parsed character data, setting the fields of the
        /// XMLString structure, appropriately.
        ///
        /// <strong>Note:</strong> The characters are consumed.
        ///
        /// <strong>Note:</strong> This method does not guarantee to return
        /// the longest run of parsed character data. This method may return
        /// before markup due to reaching the end of the input buffer or any
        /// other reason.
        ///
        /// <strong>Note:</strong> The fields contained in the XMLString
        /// structure are not guaranteed to remain valid upon subsequent calls
        /// to the entity scanner. Therefore, the caller is responsible for
        /// immediately using the returned character data or making a copy of
        /// the character data.
        /// </summary>
        /// <param name="content">The content structure to fill.</param>
        /// <returns>
        /// Returns the next character on the input, if known. This
        ///         value may be -1 but this does <em>note</em> designate
        ///         end of file.
        /// </returns>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public override int ScanContent(XMLString content)
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }
            else if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                fCurrentEntity.ch[0] = fCurrentEntity.ch[fCurrentEntity.count - 1];
                Load(1, false);
                fCurrentEntity.position = 0;
                fCurrentEntity.startPosition = 0;
            }

            // normalize newlines
            int offset = fCurrentEntity.position;
            int c = fCurrentEntity.ch[offset];
            int newlines = 0;
            bool external = fCurrentEntity.IsExternal;
            if (c == '\n' || ((c == '\r' || c == 0x85 || c == 0x2028) && external)) {
                do {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    if ((c == '\r' ) && external) {
                        newlines++;
                        fCurrentEntity.lineNumber++;
                        fCurrentEntity.columnNumber = 1;
                        if (fCurrentEntity.position == fCurrentEntity.count) {
                            offset = 0;
                            fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
                            fCurrentEntity.position = newlines;
                            fCurrentEntity.startPosition = newlines;
                            if (Load(newlines, false)) {
                                break;
                            }
                        }
                        int cc = fCurrentEntity.ch[fCurrentEntity.position];
                        if (cc == '\n' || cc == 0x85) {
                            fCurrentEntity.position++;
                            offset++;
                        }
                        /*** NEWLINE NORMALIZATION ***/
                        else {
                            newlines++;
                        }
                    }
                    else if (c == '\n' || ((c == 0x85 || c == 0x2028) && external)) {
                        newlines++;
                        fCurrentEntity.lineNumber++;
                        fCurrentEntity.columnNumber = 1;
                        if (fCurrentEntity.position == fCurrentEntity.count) {
                            offset = 0;
                            fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
                            fCurrentEntity.position = newlines;
                            fCurrentEntity.startPosition = newlines;
                            if (Load(newlines, false)) {
                                break;
                            }
                        }
                    }
                    else {
                        fCurrentEntity.position--;
                        break;
                    }
                } while (fCurrentEntity.position < fCurrentEntity.count - 1);
                for (int i = offset; i < fCurrentEntity.position; i++) {
                    fCurrentEntity.ch[i] = '\n';
                }
                int length6 = fCurrentEntity.position - offset;
                if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                    content.SetValues(fCurrentEntity.ch, offset, length6);
                    return -1;
                }
            }

            // inner loop, scanning for content
            if (external) {
                while (fCurrentEntity.position < fCurrentEntity.count) {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    if (!XML11Char.IsXML11Content(c) || c == 0x85 || c == 0x2028) {
                        fCurrentEntity.position--;
                        break;
                    }
                }
            }
            else {
                while (fCurrentEntity.position < fCurrentEntity.count) {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    // In internal entities control characters are allowed to appear unescaped.
                    if (!XML11Char.IsXML11InternalEntityContent(c)) {
                        fCurrentEntity.position--;
                        break;
                    }
                }
            }
            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length - newlines;
            content.SetValues(fCurrentEntity.ch, offset, length);

            // return next character
            if (fCurrentEntity.position != fCurrentEntity.count) {
                c = fCurrentEntity.ch[fCurrentEntity.position];
                // REVISIT: Does this need to be updated to fix the
                //          #x0D ^#x0A newline normalization problem? -Ac
                if ((c == '\r' || c == 0x85 || c == 0x2028) && external) {
                    c = '\n';
                }
            }
            else {
                c = -1;
            }
            return c;
        }

        // scanContent(XMLString):int
        /// <summary>
        /// Scans a range of attribute value data, setting the fields of the
        /// XMLString structure, appropriately.
        ///
        /// <strong>Note:</strong> The characters are consumed.
        ///
        /// <strong>Note:</strong> This method does not guarantee to return
        /// the longest run of attribute value data. This method may return
        /// before the quote character due to reaching the end of the input
        /// buffer or any other reason.
        ///
        /// <strong>Note:</strong> The fields contained in the XMLString
        /// structure are not guaranteed to remain valid upon subsequent calls
        /// to the entity scanner. Therefore, the caller is responsible for
        /// immediately using the returned character data or making a copy of
        /// the character data.
        /// </summary>
        /// <param name="quote">
        /// The quote character that signifies the end of the
        ///                attribute value data.
        /// </param>
        /// <param name="content">The content structure to fill.</param>
        /// <returns>
        /// Returns the next character on the input, if known. This
        ///         value may be -1 but this does <em>note</em> designate
        ///         end of file.
        /// </returns>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public override int ScanLiteral(int quote, XMLString content)
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }
            else if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                fCurrentEntity.ch[0] = fCurrentEntity.ch[fCurrentEntity.count - 1];
                Load(1, false);
                fCurrentEntity.startPosition = 0;
                fCurrentEntity.position = 0;
            }

            // normalize newlines
            int offset = fCurrentEntity.position;
            int c = fCurrentEntity.ch[offset];
            int newlines = 0;
            bool external = fCurrentEntity.IsExternal;
            if (c == '\n' || ((c == '\r' || c == 0x85 || c == 0x2028) && external)) {
                do {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    if ((c == '\r' ) && external) {
                        newlines++;
                        fCurrentEntity.lineNumber++;
                        fCurrentEntity.columnNumber = 1;
                        if (fCurrentEntity.position == fCurrentEntity.count) {
                            offset = 0;
                            fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
                            fCurrentEntity.position = newlines;
                            fCurrentEntity.startPosition = newlines;
                            if (Load(newlines, false)) {
                                break;
                            }
                        }
                        int cc = fCurrentEntity.ch[fCurrentEntity.position];
                        if (cc == '\n' || cc == 0x85) {
                            fCurrentEntity.position++;
                            offset++;
                        }
                        /*** NEWLINE NORMALIZATION ***/
                        else {
                            newlines++;
                        }
                    }
                    else if (c == '\n' || ((c == 0x85 || c == 0x2028) && external)) {
                        newlines++;
                        fCurrentEntity.lineNumber++;
                        fCurrentEntity.columnNumber = 1;
                        if (fCurrentEntity.position == fCurrentEntity.count) {
                            offset = 0;
                            fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
                            fCurrentEntity.position = newlines;
                            fCurrentEntity.startPosition = newlines;
                            if (Load(newlines, false)) {
                                break;
                            }
                        }
                    }
                    else {
                        fCurrentEntity.position--;
                        break;
                    }
                } while (fCurrentEntity.position < fCurrentEntity.count - 1);
                for (int i = offset; i < fCurrentEntity.position; i++) {
                    fCurrentEntity.ch[i] = '\n';
                }
                int length5 = fCurrentEntity.position - offset;
                if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                    content.SetValues(fCurrentEntity.ch, offset, length5);
                    return -1;
                }
            }

            // scan literal value
            if (external) {
                while (fCurrentEntity.position < fCurrentEntity.count) {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    if (c == quote || c == '%' || !XML11Char.IsXML11Content(c)
                        || c == 0x85 || c == 0x2028) {
                        fCurrentEntity.position--;
                        break;
                    }
                }
            }
            else {
                while (fCurrentEntity.position < fCurrentEntity.count) {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    // In internal entities control characters are allowed to appear unescaped.
                    if ((c == quote && !fCurrentEntity.literal)
                        || c == '%' || !(XML11Char.IsXML11InternalEntityContent(c) || c == '\r' )) {
                        fCurrentEntity.position--;
                        break;
                    }
                }
            }
            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length - newlines;
            content.SetValues(fCurrentEntity.ch, offset, length);

            // return next character
            if (fCurrentEntity.position != fCurrentEntity.count) {
                c = fCurrentEntity.ch[fCurrentEntity.position];
                // NOTE: We don't want to accidentally signal the
                //       end of the literal if we're expanding an
                //       entity appearing in the literal. -Ac
                if (c == quote && fCurrentEntity.literal) {
                    c = -1;
                }
            }
            else {
                c = -1;
            }
            return c;
        }

        // scanLiteral(int,XMLString):int
        /// <summary>
        /// Scans a range of character data up to the specicied delimiter,
        /// setting the fields of the XMLString structure, appropriately.
        ///
        /// <strong>Note:</strong> The characters are consumed.
        ///
        /// <strong>Note:</strong> This assumes that the internal buffer is
        /// at least the same size, or bigger, than the length of the delimiter
        /// and that the delimiter contains at least one character.
        ///
        /// <strong>Note:</strong> This method does not guarantee to return
        /// the longest run of character data. This method may return before
        /// the delimiter due to reaching the end of the input buffer or any
        /// other reason.
        ///
        /// <strong>Note:</strong> The fields contained in the XMLString
        /// structure are not guaranteed to remain valid upon subsequent calls
        /// to the entity scanner. Therefore, the caller is responsible for
        /// immediately using the returned character data or making a copy of
        /// the character data.
        /// </summary>
        /// <param name="delimiter">
        /// The string that signifies the end of the character
        ///                  data to be scanned.
        /// </param>
        /// <param name="buffer">The XMLStringBuffer to fill.</param>
        /// <returns>Returns true if there is more data to scan, false otherwise.</returns>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public override bool ScanData(string delimiter, XMLStringBuffer buffer)
        {

            bool done = false;
            int delimLen = delimiter.Length;
            char charAt0 = delimiter[0];
            bool external = fCurrentEntity.IsExternal;
            do {
                // load more characters, if needed
                if (fCurrentEntity.position == fCurrentEntity.count) {
                    Load(0, true);
                }

                bool bNextEntity = false;

                while ((fCurrentEntity.position >= fCurrentEntity.count - delimLen)
                    && (!bNextEntity))
                {
                  Array.Copy(fCurrentEntity.ch,
                                   fCurrentEntity.position,
                                   fCurrentEntity.ch,
                                   0,
                                   fCurrentEntity.count - fCurrentEntity.position);

                  bNextEntity = Load(fCurrentEntity.count - fCurrentEntity.position, false);
                  fCurrentEntity.position = 0;
                  fCurrentEntity.startPosition = 0;
                }

                if (fCurrentEntity.position >= fCurrentEntity.count - delimLen) {
                    // something must be wrong with the input:  e.g., file ends  an unterminated comment
                    int length4 = fCurrentEntity.count - fCurrentEntity.position;
                    buffer.Append(fCurrentEntity.ch, fCurrentEntity.position, length4);
                    fCurrentEntity.columnNumber += fCurrentEntity.count;
                    fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
                    fCurrentEntity.position = fCurrentEntity.count;
                    fCurrentEntity.startPosition = fCurrentEntity.count;
                    Load(0,true);
                    return false;
                }

                // normalize newlines
                int offset = fCurrentEntity.position;
                int c = fCurrentEntity.ch[offset];
                int newlines = 0;
                if (c == '\n' || ((c == '\r' || c == 0x85 || c == 0x2028) && external)) {
                    do {
                        c = fCurrentEntity.ch[fCurrentEntity.position++];
                        if ((c == '\r' ) && external) {
                            newlines++;
                            fCurrentEntity.lineNumber++;
                            fCurrentEntity.columnNumber = 1;
                            if (fCurrentEntity.position == fCurrentEntity.count) {
                                offset = 0;
                                fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
                                fCurrentEntity.position = newlines;
                                fCurrentEntity.startPosition = newlines;
                                if (Load(newlines, false)) {
                                    break;
                                }
                            }
                            int cc = fCurrentEntity.ch[fCurrentEntity.position];
                            if (cc == '\n' || cc == 0x85) {
                                fCurrentEntity.position++;
                                offset++;
                            }
                            /*** NEWLINE NORMALIZATION ***/
                            else {
                                newlines++;
                            }
                        }
                        else if (c == '\n' || ((c == 0x85 || c == 0x2028) && external)) {
                            newlines++;
                            fCurrentEntity.lineNumber++;
                            fCurrentEntity.columnNumber = 1;
                            if (fCurrentEntity.position == fCurrentEntity.count) {
                                offset = 0;
                                fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
                                fCurrentEntity.position = newlines;
                                fCurrentEntity.startPosition = newlines;
                                fCurrentEntity.count = newlines;
                                if (Load(newlines, false)) {
                                    break;
                                }
                            }
                        }
                        else {
                            fCurrentEntity.position--;
                            break;
                        }
                    } while (fCurrentEntity.position < fCurrentEntity.count - 1);
                    for (int i = offset; i < fCurrentEntity.position; i++) {
                        fCurrentEntity.ch[i] = '\n';
                    }
                    int length3 = fCurrentEntity.position - offset;
                    if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                        buffer.Append(fCurrentEntity.ch, offset, length3);
                        return true;
                    }
                }

                // iterate over buffer looking for delimiter
                if (external) {
                    while (fCurrentEntity.position < fCurrentEntity.count) {
                        c = fCurrentEntity.ch[fCurrentEntity.position++];
                        if (c == charAt0) {
                            // looks like we just hit the delimiter
                            int delimOffset = fCurrentEntity.position - 1;
                            for (int i = 1; i < delimLen; i++) {
                                if (fCurrentEntity.position == fCurrentEntity.count) {
                                    fCurrentEntity.position -= i;
                                    goto OUTER_break;
                                }
                                c = fCurrentEntity.ch[fCurrentEntity.position++];
                                if (delimiter[i] != c) {
                                    fCurrentEntity.position--;
                                    break;
                                }
                             }
                             if (fCurrentEntity.position == delimOffset + delimLen) {
                                done = true;
                                break;
                             }
                        }
                        else if (c == '\n' || c == '\r' || c == 0x85 || c == 0x2028) {
                            fCurrentEntity.position--;
                            break;
                        }
                        // In external entities control characters cannot appear
                        // as literals so do not skip over them.
                        else if (!XML11Char.IsXML11ValidLiteral(c)) {
                            fCurrentEntity.position--;
                            int length2 = fCurrentEntity.position - offset;
                            fCurrentEntity.columnNumber += length2 - newlines;
                            buffer.Append(fCurrentEntity.ch, offset, length2);
                            return true;
                        }
                    }
                    OUTER_break: ;
                }
                else {
                    while (fCurrentEntity.position < fCurrentEntity.count) {
                        c = fCurrentEntity.ch[fCurrentEntity.position++];
                        if (c == charAt0) {
                            // looks like we just hit the delimiter
                            int delimOffset = fCurrentEntity.position - 1;
                            for (int i = 1; i < delimLen; i++) {
                                if (fCurrentEntity.position == fCurrentEntity.count) {
                                    fCurrentEntity.position -= i;
                                    goto OUTER_break;
                                }
                                c = fCurrentEntity.ch[fCurrentEntity.position++];
                                if (delimiter[i] != c) {
                                    fCurrentEntity.position--;
                                    break;
                                }
                            }
                            if (fCurrentEntity.position == delimOffset + delimLen) {
                                done = true;
                                break;
                            }
                        }
                        else if (c == '\n') {
                            fCurrentEntity.position--;
                            break;
                        }
                        // Control characters are allowed to appear as literals
                        // in internal entities.
                        else if (!XML11Char.IsXML11Valid(c)) {
                            fCurrentEntity.position--;
                            int length1 = fCurrentEntity.position - offset;
                            fCurrentEntity.columnNumber += length1 - newlines;
                            buffer.Append(fCurrentEntity.ch, offset, length1);
                            return true;
                        }
                    }
                    OUTER_break: ;
                }
                int length = fCurrentEntity.position - offset;
                fCurrentEntity.columnNumber += length - newlines;
                if (done) {
                    length -= delimLen;
                }
                buffer.Append(fCurrentEntity.ch, offset, length);

                // return true if string was skipped
            } while (!done);
            return !done;
        }

        // scanData(String,XMLString)
        /// <summary>
        /// Skips a character appearing immediately on the input.
        ///
        /// <strong>Note:</strong> The character is consumed only if it matches
        /// the specified character.
        /// </summary>
        /// <param name="c">The character to skip.</param>
        /// <returns>Returns true if the character was skipped.</returns>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public override bool SkipChar(int c)
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // skip character
            int cc = fCurrentEntity.ch[fCurrentEntity.position];
            if (cc == c) {
                fCurrentEntity.position++;
                if (c == '\n') {
                    fCurrentEntity.lineNumber++;
                    fCurrentEntity.columnNumber = 1;
                }
                else {
                    fCurrentEntity.columnNumber++;
                }
                return true;
            }
            else if (c == '\n' && ((cc == 0x2028 || cc == 0x85) && fCurrentEntity.IsExternal)) {
                fCurrentEntity.position++;
                fCurrentEntity.lineNumber++;
                fCurrentEntity.columnNumber = 1;
                return true;
            }
            else if (c == '\n' && (cc == '\r' ) && fCurrentEntity.IsExternal) {
                // handle newlines
                if (fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = (char)cc;
                    Load(1, false);
                }
                int ccc = fCurrentEntity.ch[++fCurrentEntity.position];
                if (ccc == '\n' || ccc == 0x85) {
                    fCurrentEntity.position++;
                }
                fCurrentEntity.lineNumber++;
                fCurrentEntity.columnNumber = 1;
                return true;
            }

            // character was not skipped
            return false;
        }

        // skipChar(int):boolean
        /// <summary>
        /// Skips space characters appearing immediately on the input.
        ///
        /// <strong>Note:</strong> The characters are consumed only if they are
        /// space characters.
        /// </summary>
        /// <returns>Returns true if at least one space character was skipped.</returns>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsSpace"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XML11Char.IsXML11Space"/>
        public override bool SkipSpaces()
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // skip spaces
            int c = fCurrentEntity.ch[fCurrentEntity.position];

            // External --  Match: S + 0x85 + 0x2028, and perform end of line normalization
            if (fCurrentEntity.IsExternal) {
                if (XML11Char.IsXML11Space(c)) {
                    do {
                        bool entityChanged = false;
                        // handle newlines
                        if (c == '\n' || c == '\r' || c == 0x85 || c == 0x2028) {
                            fCurrentEntity.lineNumber++;
                            fCurrentEntity.columnNumber = 1;
                            if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                                fCurrentEntity.ch[0] = (char)c;
                                entityChanged = Load(1, true);
                                if (!entityChanged) {
                                    // the load change the position to be 1,
                                    // need to restore it when entity not changed
                                    fCurrentEntity.startPosition = 0;
                                    fCurrentEntity.position = 0;
                                }
                            }
                            if (c == '\r') {
                                // REVISIT: Does this need to be updated to fix the
                                //          #x0D ^#x0A newline normalization problem? -Ac
                                int cc = fCurrentEntity.ch[++fCurrentEntity.position];
                                if (cc != '\n' && cc != 0x85 ) {
                                    fCurrentEntity.position--;
                                }
                            }
                        }
                        else {
                            fCurrentEntity.columnNumber++;
                        }
                        // load more characters, if needed
                        if (!entityChanged)
                            fCurrentEntity.position++;
                        if (fCurrentEntity.position == fCurrentEntity.count) {
                            Load(0, true);
                        }
                    } while (XML11Char.IsXML11Space(c = fCurrentEntity.ch[fCurrentEntity.position]));
                    return true;
                }
            }
            // Internal -- Match: S (only)
            else if (XMLChar.IsSpace(c)) {
                do {
                    bool entityChanged = false;
                    // handle newlines
                    if (c == '\n') {
                        fCurrentEntity.lineNumber++;
                        fCurrentEntity.columnNumber = 1;
                        if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                            fCurrentEntity.ch[0] = (char)c;
                            entityChanged = Load(1, true);
                            if (!entityChanged) {
                                // the load change the position to be 1,
                                // need to restore it when entity not changed
                                fCurrentEntity.startPosition = 0;
                                fCurrentEntity.position = 0;
                            }
                        }
                    }
                    else {
                        fCurrentEntity.columnNumber++;
                    }
                    // load more characters, if needed
                    if (!entityChanged)
                        fCurrentEntity.position++;
                    if (fCurrentEntity.position == fCurrentEntity.count) {
                        Load(0, true);
                    }
                } while (XMLChar.IsSpace(c = fCurrentEntity.ch[fCurrentEntity.position]));
                return true;
            }

            // no spaces were found
            return false;
        }

        // skipSpaces():boolean
        /// <summary>
        /// Skips the specified string appearing immediately on the input.
        ///
        /// <strong>Note:</strong> The characters are consumed only if they are
        /// space characters.
        /// </summary>
        /// <param name="s">The string to skip.</param>
        /// <returns>Returns true if the string was skipped.</returns>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public override bool SkipString(string s)
        {

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // skip string
            int length = s.Length;
            for (int i = 0; i < length; i++) {
                char c = fCurrentEntity.ch[fCurrentEntity.position++];
                if (c != s[i]) {
                    fCurrentEntity.position -= i + 1;
                    return false;
                }
                if (i < length - 1 && fCurrentEntity.position == fCurrentEntity.count) {
                    Array.Copy(fCurrentEntity.ch, fCurrentEntity.count - i - 1, fCurrentEntity.ch, 0, i + 1);
                    // REVISIT: Can a string to be skipped cross an
                    //          entity boundary? -Ac
                    if (Load(i + 1, false)) {
                        fCurrentEntity.startPosition -= i + 1;
                        fCurrentEntity.position -= i + 1;
                        return false;
                    }
                }
            }
            fCurrentEntity.columnNumber += length;
            return true;
        }

        // skipString(String):boolean
    }
}
