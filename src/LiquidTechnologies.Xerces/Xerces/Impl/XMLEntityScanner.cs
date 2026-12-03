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
// (org/apache/xerces/impl/XMLEntityScanner.java, commit d1046958).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>Implements the entity scanner methods.</summary>
    public class XMLEntityScanner : XMLLocator
    {
        // constants
        private static readonly bool DEBUG_ENCODINGS = false;

        private static readonly bool DEBUG_BUFFER = false;

        /// <summary>To signal the end of the document entity, this exception will be thrown.</summary>
        // PORT: Java uses an anonymous EOFException with a no-op fillInStackTrace() (it is thrown
        // for every document end); .NET exceptions cannot opt out of stack traces.
        private static readonly EndOfStreamException END_OF_DOCUMENT_ENTITY = new EndOfStreamException();

        //
        // Data
        //
        private XMLEntityManager fEntityManager = null;

        protected internal XMLEntityManager.ScannedEntity fCurrentEntity = null;

        protected internal SymbolTable fSymbolTable = null;

        protected internal int fBufferSize = XMLEntityManager.DEFAULT_BUFFER_SIZE;

        /// <summary>
        /// Error reporter. This property identifier is:
        /// http://apache.org/xml/properties/internal/error-reporter
        /// </summary>
        protected internal XMLErrorReporter fErrorReporter;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLEntityScanner()
        {
        }

        // <init>()
        
        //
        // XMLEntityScanner methods
        //
        /// <summary>
        /// Returns the base URL of the currently scanned
        /// entity, or null if none is available.
        /// </summary>
        public string BaseSystemId
        {
            get
            {
                return (fCurrentEntity != null && fCurrentEntity.entityLocation != null) ? fCurrentEntity.entityLocation.ExpandedSystemId : null;
            }
        }

        // setXMLVersion(String)
        /// <summary>Returns true if the current entity being scanned is external.</summary>
        public bool IsExternal
        {
            get
            {
                return fCurrentEntity.IsExternal;
            }
        }

        // isExternal():boolean
        /// <summary>
        /// Returns the next character on the input.
        ///
        /// <strong>Note:</strong> The character is <em>not</em> consumed.
        /// </summary>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        public virtual int PeekChar()
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(peekChar: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // peek at character
            int c = fCurrentEntity.ch[fCurrentEntity.position];

            // return peeked character
            if (DEBUG_BUFFER) {
                Console.Out.Write(")peekChar: ");
                XMLEntityManager.Print(fCurrentEntity);
                if (fCurrentEntity.IsExternal) {
                    Console.Out.WriteLine(" -> '"+(c!='\r'?(char)c:'\n')+"'");
                }
                else {
                    Console.Out.WriteLine(" -> '"+(char)c+"'");
                }
            }
            if (fCurrentEntity.IsExternal) {
                return c != '\r' ? c : '\n';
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
        public virtual int ScanChar()
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanChar: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan character
            int c = fCurrentEntity.ch[fCurrentEntity.position++];
            bool external = false;
            if (c == '\n' ||
                (c == '\r' && (external = fCurrentEntity.IsExternal))) {
                fCurrentEntity.lineNumber++;
                fCurrentEntity.columnNumber = 1;
                if (fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = (char)c;
                    Load(1, false);
                }
                if (c == '\r' && external) {
                    if (fCurrentEntity.position < fCurrentEntity.count) {
                        if (fCurrentEntity.ch[fCurrentEntity.position++] != '\n') {
                            fCurrentEntity.position--;
                        }
                    }
                    c = '\n';
                }
            }

            // return character that was scanned
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanChar: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> '"+(char)c+"'");
            }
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
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsName"/>
        public virtual string ScanNmtoken()
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanNmtoken: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan nmtoken
            int offset = fCurrentEntity.position;
            while (XMLChar.IsName(fCurrentEntity.ch[fCurrentEntity.position])) {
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
                    offset = 0;
                    if (Load(length9, false)) {
                        break;
                    }
                }
            }
            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length;

            // return nmtoken
            string symbol = null;
            if (length > 0) {
                symbol = fSymbolTable.AddSymbol(fCurrentEntity.ch, offset, length);
            }
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanNmtoken: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> "+JavaString.ValueOf(symbol));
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
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsName"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsNameStart"/>
        public virtual string ScanName()
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanName: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan name
            int offset = fCurrentEntity.position;
            if (XMLChar.IsNameStart(fCurrentEntity.ch[offset])) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = fCurrentEntity.ch[offset];
                    offset = 0;
                    if (Load(1, false)) {
                        fCurrentEntity.columnNumber++;
                        string symbol2 = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 1);
                        if (DEBUG_BUFFER) {
                            Console.Out.Write(")scanName: ");
                            XMLEntityManager.Print(fCurrentEntity);
                            Console.Out.WriteLine(" -> "+JavaString.ValueOf(symbol2));
                        }
                        return symbol2;
                    }
                }
                while (XMLChar.IsName(fCurrentEntity.ch[fCurrentEntity.position])) {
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
                        offset = 0;
                        if (Load(length8, false)) {
                            break;
                        }
                    }
                }
            }
            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length;

            // return name
            string symbol = null;
            if (length > 0) {
                symbol = fSymbolTable.AddSymbol(fCurrentEntity.ch, offset, length);
            }
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanName: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> "+JavaString.ValueOf(symbol));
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
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsNCName"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsNCNameStart"/>
        public virtual string ScanNCName()
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanNCName: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan name
            int offset = fCurrentEntity.position;
            if (XMLChar.IsNCNameStart(fCurrentEntity.ch[offset])) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = fCurrentEntity.ch[offset];
                    offset = 0;
                    if (Load(1, false)) {
                        fCurrentEntity.columnNumber++;
                        string symbol1 = fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 1);
                        if (DEBUG_BUFFER) {
                            Console.Out.Write(")scanNCName: ");
                            XMLEntityManager.Print(fCurrentEntity);
                            Console.Out.WriteLine(" -> "+JavaString.ValueOf(symbol1));
                        }
                        return symbol1;
                    }
                }
                while (XMLChar.IsNCName(fCurrentEntity.ch[fCurrentEntity.position])) {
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
                        offset = 0;
                        if (Load(length7, false)) {
                            break;
                        }
                    }
                }
            }
            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length;

            // return name
            string symbol = null;
            if (length > 0) {
                symbol = fSymbolTable.AddSymbol(fCurrentEntity.ch, offset, length);
            }
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanNCName: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> "+JavaString.ValueOf(symbol));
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
        /// true if a qualified name appeared immediately on
        ///         the input and was scanned, false otherwise
        /// </returns>
        /// <exception cref="IOException">Thrown if i/o error occurs</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.SymbolTable"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsName"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsNameStart"/>
        public virtual bool ScanQName(QName qname)
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanQName, "+qname+": ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // scan qualified name
            int offset = fCurrentEntity.position;
            if (XMLChar.IsNCNameStart(fCurrentEntity.ch[offset])) {
                if (++fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = fCurrentEntity.ch[offset];
                    offset = 0;
                    if (Load(1, false)) {
                        fCurrentEntity.columnNumber++;
                        string name =
                            fSymbolTable.AddSymbol(fCurrentEntity.ch, 0, 1);
                        qname.SetValues(null, name, name, null);
                        if (DEBUG_BUFFER) {
                            Console.Out.Write(")scanQName, "+qname+": ");
                            XMLEntityManager.Print(fCurrentEntity);
                            Console.Out.WriteLine(" -> true");
                        }
                        return true;
                    }
                }
                int index = -1;
                while (XMLChar.IsName(fCurrentEntity.ch[fCurrentEntity.position])) {
                    char c = fCurrentEntity.ch[fCurrentEntity.position];

                    if (c == ':') {
                        if (index != -1) {
                            break;
                        }
                        index = fCurrentEntity.position;
                    }
                    if (++fCurrentEntity.position == fCurrentEntity.count) {
                        int length6 = fCurrentEntity.position - offset;
                        if (length6 == fCurrentEntity.ch.Length) {
                            // bad luck we have to resize our buffer
                            ResizeBuffer(offset, length6);
                        }
                        else {
                            Array.Copy(fCurrentEntity.ch, offset,
                                             fCurrentEntity.ch, 0, length6);
                        }
                        if (index != -1) {
                            index = index - offset;
                        }
                        offset = 0;
                        if (Load(length6, false)) {
                            break;
                        }
                    }
                }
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
                        if (!XMLChar.IsNCNameStart(fCurrentEntity.ch[startLocal])){
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                     "IllegalQName",
                                                      null,
                                                      XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                        localpart = fSymbolTable.AddSymbol(fCurrentEntity.ch,
                                                           startLocal, len);

                    }
                    else {
                        localpart = rawname;
                    }
                    qname.SetValues(prefix, localpart, rawname, null);
                    if (DEBUG_BUFFER) {
                        Console.Out.Write(")scanQName, "+qname+": ");
                        XMLEntityManager.Print(fCurrentEntity);
                        Console.Out.WriteLine(" -> true");
                    }
                    return true;
                }
            }

            // no qualified name found
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanQName, "+qname+": ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> false");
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
        public virtual int ScanContent(XMLString content)
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanContent: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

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
            if (c == '\n' || (c == '\r' && external)) {
                if (DEBUG_BUFFER) {
                    Console.Out.Write("[newline, "+offset+", "+fCurrentEntity.position+": ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine();
                }
                do {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    if (c == '\r' && external) {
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
                        if (fCurrentEntity.ch[fCurrentEntity.position] == '\n') {
                            fCurrentEntity.position++;
                            offset++;
                        }
                        /*** NEWLINE NORMALIZATION ***/
                        else {
                            newlines++;
                        }
                    }
                    else if (c == '\n') {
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
                    if (DEBUG_BUFFER) {
                        Console.Out.Write("]newline, "+offset+", "+fCurrentEntity.position+": ");
                        XMLEntityManager.Print(fCurrentEntity);
                        Console.Out.WriteLine();
                    }
                    return -1;
                }
                if (DEBUG_BUFFER) {
                    Console.Out.Write("]newline, "+offset+", "+fCurrentEntity.position+": ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine();
                }
            }

            // inner loop, scanning for content
            while (fCurrentEntity.position < fCurrentEntity.count) {
                c = fCurrentEntity.ch[fCurrentEntity.position++];
                if (!XMLChar.IsContent(c)) {
                    fCurrentEntity.position--;
                    break;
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
                if (c == '\r' && external) {
                    c = '\n';
                }
            }
            else {
                c = -1;
            }
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanContent: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> '"+(char)c+"'");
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
        public virtual int ScanLiteral(int quote, XMLString content)
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanLiteral, '"+(char)quote+"': ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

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
            if (c == '\n' || (c == '\r' && external)) {
                if (DEBUG_BUFFER) {
                    Console.Out.Write("[newline, "+offset+", "+fCurrentEntity.position+": ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine();
                }
                do {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    if (c == '\r' && external) {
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
                        if (fCurrentEntity.ch[fCurrentEntity.position] == '\n') {
                            fCurrentEntity.position++;
                            offset++;
                        }
                        /*** NEWLINE NORMALIZATION ***/
                        else {
                            newlines++;
                        }
                        /***/
                    }
                    else if (c == '\n') {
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
                int length4 = fCurrentEntity.position - offset;
                if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                    content.SetValues(fCurrentEntity.ch, offset, length4);
                    if (DEBUG_BUFFER) {
                        Console.Out.Write("]newline, "+offset+", "+fCurrentEntity.position+": ");
                        XMLEntityManager.Print(fCurrentEntity);
                        Console.Out.WriteLine();
                    }
                    return -1;
                }
                if (DEBUG_BUFFER) {
                    Console.Out.Write("]newline, "+offset+", "+fCurrentEntity.position+": ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine();
                }
            }

            // scan literal value
            while (fCurrentEntity.position < fCurrentEntity.count) {
                c = fCurrentEntity.ch[fCurrentEntity.position++];
                if ((c == quote &&
                     (!fCurrentEntity.literal || external))
                    || c == '%' || !(XMLChar.IsContent(c) || c == '\r' && !external)) {
                    fCurrentEntity.position--;
                    break;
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
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanLiteral, '"+(char)quote+"': ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> '"+(char)c+"'");
            }
            return c;
        }

        // scanLiteral(int,XMLString):int
        /// <summary>
        /// Scans a range of character data up to the specified delimiter,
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
        public virtual bool ScanData(string delimiter, XMLStringBuffer buffer)
        {

            // REVISIT: This method does not need to use a string buffer.
            //          The change would avoid the array copies and increase
            //          performance. -Ac
            //
            //          Currently, this method is called for scanning CDATA
            //          sections, comments,  and processing instruction data.
            //          So if this code is updated to NOT buffer, the scanning
            //          code for comments and processing instructions will
            //          need to be updated to do its own buffering. The code
            //          for CDATA sections is safe as-is. -Ac

            bool found = false;
            int delimLen = delimiter.Length;
            char charAt0 = delimiter[0];
            bool external = fCurrentEntity.IsExternal;
            if (DEBUG_BUFFER) {
                Console.Out.Write("(scanData: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed

            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            bool bNextEntity = false;

            while ((fCurrentEntity.position > fCurrentEntity.count - delimLen)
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

            if (fCurrentEntity.position > fCurrentEntity.count - delimLen) {
                // something must be wrong with the input:  e.g., file ends in an unterminated comment
                int length3 = fCurrentEntity.count - fCurrentEntity.position;
                buffer.Append(fCurrentEntity.ch, fCurrentEntity.position, length3);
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
            if (c == '\n' || (c == '\r' && external)) {
                if (DEBUG_BUFFER) {
                    Console.Out.Write("[newline, "+offset+", "+fCurrentEntity.position+": ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine();
                }
                do {
                    c = fCurrentEntity.ch[fCurrentEntity.position++];
                    if (c == '\r' && external) {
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
                        if (fCurrentEntity.ch[fCurrentEntity.position] == '\n') {
                            fCurrentEntity.position++;
                            offset++;
                        }
                        /*** NEWLINE NORMALIZATION ***/
                        else {
                            newlines++;
                        }
                    }
                    else if (c == '\n') {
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
                int length2 = fCurrentEntity.position - offset;
                if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                    buffer.Append(fCurrentEntity.ch, offset, length2);
                    if (DEBUG_BUFFER) {
                        Console.Out.Write("]newline, "+offset+", "+fCurrentEntity.position+": ");
                        XMLEntityManager.Print(fCurrentEntity);
                        Console.Out.WriteLine();
                    }
                    return true;
                }
                if (DEBUG_BUFFER) {
                    Console.Out.Write("]newline, "+offset+", "+fCurrentEntity.position+": ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine();
                }
            }

            // iterate over buffer looking for delimiter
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
                        found = true;
                        break;
                    }
                }
                else if (c == '\n' || (external && c == '\r')) {
                    fCurrentEntity.position--;
                    break;
                }
                else if (XMLChar.IsInvalid(c)) {
                    fCurrentEntity.position--;
                    int length1 = fCurrentEntity.position - offset;
                    fCurrentEntity.columnNumber += length1 - newlines;
                    buffer.Append(fCurrentEntity.ch, offset, length1);
                    return true;
                }
            }
            OUTER_break: ;
            int length = fCurrentEntity.position - offset;
            fCurrentEntity.columnNumber += length - newlines;
            if (found) {
                length -= delimLen;
            }
            buffer.Append(fCurrentEntity.ch, offset, length);

            // return true if string was skipped
            if (DEBUG_BUFFER) {
                Console.Out.Write(")scanData: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> " + !found);
            }
            return !found;
        }

        // scanData(String,XMLString):boolean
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
        public virtual bool SkipChar(int c)
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(skipChar, '"+(char)c+"': ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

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
                if (DEBUG_BUFFER) {
                    Console.Out.Write(")skipChar, '"+(char)c+"': ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine(" -> true");
                }
                return true;
            }
            else if (c == '\n' && cc == '\r' && fCurrentEntity.IsExternal) {
                // handle newlines
                if (fCurrentEntity.position == fCurrentEntity.count) {
                    fCurrentEntity.ch[0] = (char)cc;
                    Load(1, false);
                }
                fCurrentEntity.position++;
                if (fCurrentEntity.ch[fCurrentEntity.position] == '\n') {
                    fCurrentEntity.position++;
                }
                fCurrentEntity.lineNumber++;
                fCurrentEntity.columnNumber = 1;
                if (DEBUG_BUFFER) {
                    Console.Out.Write(")skipChar, '"+(char)c+"': ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine(" -> true");
                }
                return true;
            }

            // character was not skipped
            if (DEBUG_BUFFER) {
                Console.Out.Write(")skipChar, '"+(char)c+"': ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> false");
            }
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
        public virtual bool SkipSpaces()
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(skipSpaces: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // skip spaces
            int c = fCurrentEntity.ch[fCurrentEntity.position];
            if (XMLChar.IsSpace(c)) {
                bool external = fCurrentEntity.IsExternal;
                do {
                    bool entityChanged = false;
                    // handle newlines
                    if (c == '\n' || (external && c == '\r')) {
                        fCurrentEntity.lineNumber++;
                        fCurrentEntity.columnNumber = 1;
                        if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                            fCurrentEntity.ch[0] = (char)c;
                            entityChanged = Load(1, true);
                            if (!entityChanged) {
                                // the load change the position to be 1,
                                // need to restore it when entity not changed
                                fCurrentEntity.position = 0;
                                fCurrentEntity.startPosition = 0;
                            }
                        }
                        if (c == '\r' && external) {
                            // REVISIT: Does this need to be updated to fix the
                            //          #x0D ^#x0A newline normalization problem? -Ac
                            if (fCurrentEntity.ch[++fCurrentEntity.position] != '\n') {
                                fCurrentEntity.position--;
                            }
                        }
                        /*** NEWLINE NORMALIZATION ***
                        else {
                            if (fCurrentEntity.ch[fCurrentEntity.position + 1] == '\r'
                                && external) {
                                fCurrentEntity.position++;
                            }
                        }
                        /***/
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
                if (DEBUG_BUFFER) {
                    Console.Out.Write(")skipSpaces: ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine(" -> true");
                }
                return true;
            }

            // no spaces were found
            if (DEBUG_BUFFER) {
                Console.Out.Write(")skipSpaces: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> false");
            }
            return false;
        }

        // skipSpaces():boolean
        /// <summary>
        /// Skips space characters appearing immediately on the input that would
        /// match non-terminal S (0x09, 0x0A, 0x0D, 0x20) before end of line
        /// normalization is performed. This is useful when scanning structures
        /// such as the XMLDecl and TextDecl that can only contain US-ASCII
        /// characters.
        ///
        /// <strong>Note:</strong> The characters are consumed only if they would
        /// match non-terminal S before end of line normalization is performed.
        /// </summary>
        /// <returns>Returns true if at least one space character was skipped.</returns>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="EndOfStreamException">Thrown on end of file.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Util.XMLChar.IsSpace"/>
        public bool SkipDeclSpaces()
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(skipDeclSpaces: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            // load more characters, if needed
            if (fCurrentEntity.position == fCurrentEntity.count) {
                Load(0, true);
            }

            // skip spaces
            int c = fCurrentEntity.ch[fCurrentEntity.position];
            if (XMLChar.IsSpace(c)) {
                bool external = fCurrentEntity.IsExternal;
                do {
                    bool entityChanged = false;
                    // handle newlines
                    if (c == '\n' || (external && c == '\r')) {
                        fCurrentEntity.lineNumber++;
                        fCurrentEntity.columnNumber = 1;
                        if (fCurrentEntity.position == fCurrentEntity.count - 1) {
                            fCurrentEntity.ch[0] = (char)c;
                            entityChanged = Load(1, true);
                            if (!entityChanged) {
                                // the load change the position to be 1,
                                // need to restore it when entity not changed
                                fCurrentEntity.position = 0;
                                fCurrentEntity.startPosition = 0;
                            }
                        }
                        if (c == '\r' && external) {
                            // REVISIT: Does this need to be updated to fix the
                            //          #x0D ^#x0A newline normalization problem? -Ac
                            if (fCurrentEntity.ch[++fCurrentEntity.position] != '\n') {
                                fCurrentEntity.position--;
                            }
                        }
                        /*** NEWLINE NORMALIZATION ***
                        else {
                            if (fCurrentEntity.ch[fCurrentEntity.position + 1] == '\r'
                                && external) {
                                fCurrentEntity.position++;
                            }
                        }
                        /***/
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
                if (DEBUG_BUFFER) {
                    Console.Out.Write(")skipDeclSpaces: ");
                    XMLEntityManager.Print(fCurrentEntity);
                    Console.Out.WriteLine(" -> true");
                }
                return true;
            }

            // no spaces were found
            if (DEBUG_BUFFER) {
                Console.Out.Write(")skipDeclSpaces: ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> false");
            }
            return false;
        }

        // skipDeclSpaces():boolean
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
        public virtual bool SkipString(string s)
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(skipString, \""+s+"\": ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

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
                    if (DEBUG_BUFFER) {
                        Console.Out.Write(")skipString, \""+s+"\": ");
                        XMLEntityManager.Print(fCurrentEntity);
                        Console.Out.WriteLine(" -> false");
                    }
                    return false;
                }
                if (i < length - 1 && fCurrentEntity.position == fCurrentEntity.count) {
                    Array.Copy(fCurrentEntity.ch, fCurrentEntity.count - i - 1, fCurrentEntity.ch, 0, i + 1);
                    // REVISIT: Can a string to be skipped cross an
                    //          entity boundary? -Ac
                    if (Load(i + 1, false)) {
                        fCurrentEntity.startPosition -= i + 1;
                        fCurrentEntity.position -= i + 1;
                        if (DEBUG_BUFFER) {
                            Console.Out.Write(")skipString, \""+s+"\": ");
                            XMLEntityManager.Print(fCurrentEntity);
                            Console.Out.WriteLine(" -> false");
                        }
                        return false;
                    }
                }
            }
            if (DEBUG_BUFFER) {
                Console.Out.Write(")skipString, \""+s+"\": ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine(" -> true");
            }
            fCurrentEntity.columnNumber += length;
            return true;
        }

        // skipString(String):boolean
        
        //
        // Locator methods
        //
        /// <summary>
        /// Return the public identifier for the current document event.
        ///
        /// The return value is the public identifier of the document
        /// entity or of the external parsed entity in which the markup
        /// triggering the event appears.
        /// </summary>
        /// <returns>
        /// A string containing the public identifier, or
        ///         null if none is available.
        /// </returns>
        public string PublicId
        {
            get
            {
                return (fCurrentEntity != null && fCurrentEntity.entityLocation != null) ? fCurrentEntity.entityLocation.PublicId : null;
            }
        }

        // getPublicId():String
        /// <summary>
        /// Return the expanded system identifier for the current document event.
        ///
        /// The return value is the expanded system identifier of the document
        /// entity or of the external parsed entity in which the markup
        /// triggering the event appears.
        ///
        /// If the system identifier is a URL, the parser must resolve it
        /// fully before passing it to the application.
        /// </summary>
        /// <returns>
        /// A string containing the expanded system identifier, or null
        ///         if none is available.
        /// </returns>
        public string ExpandedSystemId
        {
            get
            {
                if (fCurrentEntity != null) {
                    if (fCurrentEntity.entityLocation != null &&
                            fCurrentEntity.entityLocation.ExpandedSystemId != null ) {
                        return fCurrentEntity.entityLocation.ExpandedSystemId;
                    }
                    else {
                        // get the current entity to return something appropriate:
                        return fCurrentEntity.ExpandedSystemId;
                    }
                }
                return null;
            }
        }

        // getExpandedSystemId():String
        /// <summary>
        /// Return the literal system identifier for the current document event.
        ///
        /// The return value is the literal system identifier of the document
        /// entity or of the external parsed entity in which the markup
        /// triggering the event appears.
        ///
        /// </summary>
        /// <returns>a string containing the literal system identifier, or null if none is available</returns>
        public string LiteralSystemId
        {
            get
            {
                if (fCurrentEntity != null) {
                    if (fCurrentEntity.entityLocation != null &&
                            fCurrentEntity.entityLocation.LiteralSystemId != null ) {
                        return fCurrentEntity.entityLocation.LiteralSystemId;
                    }
                    else {
                        // get the current entity to do it:
                        return fCurrentEntity.LiteralSystemId;
                    }
                }
                return null;
            }
        }

        // getLiteralSystemId():String
        /// <summary>
        /// Returns the line number where the current document event ends.
        ///
        /// <strong>Warning:</strong> The return value from the method
        /// is intended only as an approximation for the sake of error
        /// reporting; it is not intended to provide sufficient information
        /// to edit the character content of the original XML document.
        ///
        /// The return value is an approximation of the line number
        /// in the document entity or external parsed entity where the
        /// markup triggering the event appears.
        ///
        /// If possible, the line position of the first character after the
        /// text associated with the document event should be provided.
        /// The first line in the document is line 1.
        /// </summary>
        /// <returns>The line number, or -1 if none is available.</returns>
        public int LineNumber
        {
            get
            {
                if (fCurrentEntity != null) {
                    if (fCurrentEntity.IsExternal) {
                        return fCurrentEntity.lineNumber;
                    }
                    else {
                        // ask the current entity to return something appropriate:
                        return fCurrentEntity.LineNumber;
                    }
                }

                return -1;
            }
        }

        // getLineNumber():int
        /// <summary>
        /// Returns the column number where the current document event ends.
        ///
        /// <strong>Warning:</strong> The return value from the method
        /// is intended only as an approximation for the sake of error
        /// reporting; it is not intended to provide sufficient information
        /// to edit the character content of the original XML document.
        ///
        /// The return value is an approximation of the column number
        /// in the document entity or external parsed entity where the
        /// markup triggering the event appears.
        ///
        /// If possible, the line position of the first character after the
        /// text associated with the document event should be provided.
        /// The first column in each line is column 1.
        /// </summary>
        /// <returns>The column number, or -1 if none is available.</returns>
        public int ColumnNumber
        {
            get
            {
                if (fCurrentEntity != null) {
                    if (fCurrentEntity.IsExternal) {
                        return fCurrentEntity.columnNumber;
                    }
                    else {
                        // ask current entity to find appropriate column number
                        return fCurrentEntity.ColumnNumber;
                    }
                }

                return -1;
            }
        }

        // getColumnNumber():int
        /// <summary>
        /// Returns the character offset where the current document event ends.
        ///
        /// <strong>Warning:</strong> The return value from the method
        /// is intended only as an approximation for the sake of error
        /// reporting; it is not intended to provide sufficient information
        /// to edit the character content of the original XML document.
        ///
        /// The return value is an approximation of the character offset
        /// in the document entity or external parsed entity where the
        /// markup triggering the event appears.
        ///
        /// If possible, the character offset of the first character after the
        /// text associated with the document event should be provided.
        /// </summary>
        /// <returns>The character offset, or -1 if none is available.</returns>
        public int CharacterOffset
        {
            get
            {
                if (fCurrentEntity != null) {
                    if (fCurrentEntity.IsExternal) {
                        return fCurrentEntity.baseCharOffset + (fCurrentEntity.position - fCurrentEntity.startPosition);
                    }
                    else {
                        // ask current entity to find appropriate character offset
                        return fCurrentEntity.CharacterOffset;
                    }
                }

                return -1;
            }
        }

        // getCharacterOffset():int
        /// <summary>
        /// Returns the encoding of the current entity.
        /// Note that, for a given entity, this value can only be
        /// considered final once the encoding declaration has been read (or once it
        /// has been determined that there is no such declaration) since, no encoding
        /// having been specified on the XMLInputSource, the parser
        /// will make an initial "guess" which could be in error.
        /// </summary>
        public string Encoding
        {
            get
            {
                if (fCurrentEntity != null) {
                    if (fCurrentEntity.IsExternal) {
                        return fCurrentEntity.encoding;
                    }
                    else {
                        // ask current entity to find appropriate encoding
                        return fCurrentEntity.Encoding;
                    }
                }
                return null;
            }
            // <summary>
            // Sets the encoding of the scanner. This method is used by the
            // scanners if the XMLDecl or TextDecl line contains an encoding
            // pseudo-attribute.
            //
            // <strong>Note:</strong> The underlying character reader on the
            // current entity will be changed to accomodate the new encoding.
            // However, the new encoding is ignored if the current reader was
            // not constructed from an input stream (e.g. an external entity
            // that is resolved directly to the appropriate java.io.Reader
            // object).
            // </summary>
            // <param name="encoding">The IANA encoding name of the new encoding.</param>
            // <exception cref="IOException">Thrown if the new encoding is not supported.</exception>
            // <seealso cref="LiquidTechnologies.Xerces.Util.EncodingMap"/>
            set
            {

                if (DEBUG_ENCODINGS) {
                    Console.Out.WriteLine("$$$ setEncoding: "+value);
                }

                if (fCurrentEntity.stream != null) {
                    // if the encoding is the same, don't change the reader and
                    // re-use the original reader used by the OneCharReader
                    // NOTE: Besides saving an object, this overcomes deficiencies
                    //       in the UTF-16 reader supplied with the standard Java
                    //       distribution (up to and including 1.3). The UTF-16
                    //       decoder buffers 8K blocks even when only asked to read
                    //       a single char! -Ac
                    if (fCurrentEntity.encoding == null ||
                        !fCurrentEntity.encoding.Equals(value, StringComparison.Ordinal)) {
                        // UTF-16 is a bit of a special case.  If the encoding is UTF-16,
                        // and we know the endian-ness, we shouldn't change readers.
                        // If it's ISO-10646-UCS-(2|4), then we'll have to deduce
                        // the endian-ness from the encoding we presently have.
                        if(fCurrentEntity.encoding != null && fCurrentEntity.encoding.StartsWith("UTF-16", StringComparison.Ordinal)) {
                            string ENCODING = value.ToUpperInvariant();
                            if(ENCODING.Equals("UTF-16", StringComparison.Ordinal)) return;
                            if(ENCODING.Equals("ISO-10646-UCS-4", StringComparison.Ordinal)) {
                                if(fCurrentEntity.encoding.Equals("UTF-16BE", StringComparison.Ordinal)) {
                                    fCurrentEntity.reader = new UCSReader(fCurrentEntity.stream, UCSReader.UCS4BE);
                                } else {
                                    fCurrentEntity.reader = new UCSReader(fCurrentEntity.stream, UCSReader.UCS4LE);
                                }
                                return;
                            }
                            if(ENCODING.Equals("ISO-10646-UCS-2", StringComparison.Ordinal)) {
                                if(fCurrentEntity.encoding.Equals("UTF-16BE", StringComparison.Ordinal)) {
                                    fCurrentEntity.reader = new UCSReader(fCurrentEntity.stream, UCSReader.UCS2BE);
                                } else {
                                    fCurrentEntity.reader = new UCSReader(fCurrentEntity.stream, UCSReader.UCS2LE);
                                }
                                return;
                            }
                        }
                        // wrap a new reader around the input stream, changing
                        // the encoding
                        if (DEBUG_ENCODINGS) {
                            Console.Out.WriteLine("$$$ creating new reader from stream: "+
                                            fCurrentEntity.stream);
                        }
                        //fCurrentEntity.stream.reset();
                        fCurrentEntity.SetReader(fCurrentEntity.stream, value, null);
                        fCurrentEntity.encoding = value;
                    } else {
                        if (DEBUG_ENCODINGS)
                            Console.Out.WriteLine("$$$ reusing old reader on stream");
                    }
                }
            }
        }

        // getEncoding():String
        /// <summary>
        /// Returns the XML version of the current entity. This will normally be the
        /// value from the XML or text declaration or defaulted by the parser. Note that
        /// that this value may be different than the version of the processing rules
        /// applied to the current entity. For instance, an XML 1.1 document may refer to
        /// XML 1.0 entities. In such a case the rules of XML 1.1 are applied to the entire
        /// document. Also note that, for a given entity, this value can only be considered
        /// final once the XML or text declaration has been read or once it has been
        /// determined that there is no such declaration.
        /// </summary>
        public string XMLVersion
        {
            get
            {
                if (fCurrentEntity != null) {
                    if (fCurrentEntity.IsExternal) {
                        return fCurrentEntity.xmlVersion;
                    }
                    else {
                        // ask current entity to find the appropriate XML version
                        return fCurrentEntity.XMLVersion;
                    }
                }
                return null;
            }
            // <summary>
            // Sets the XML version. This method is used by the
            // scanners to report the value of the version pseudo-attribute
            // in an XML or text declaration.
            // </summary>
            // <param name="xmlVersion">the XML version of the current entity</param>
            set
            {
                fCurrentEntity.xmlVersion = value;
            }
        }

        // getXMLVersion():String
        
        // allow entity manager to tell us what the current entityis:
        public void SetCurrentEntity(XMLEntityManager.ScannedEntity ent)
        {
            fCurrentEntity = ent;
        }

        // set buffer size:
        public void SetBufferSize(int size)
        {
            // REVISIT: Buffer size passed to entity scanner
            // was not being kept in sync with the actual size
            // of the buffers in each scanned entity. If any
            // of the buffers were actually resized, it was possible
            // that the parser would throw an ArrayIndexOutOfBoundsException
            // for documents which contained names which are longer than
            // the current buffer size. Conceivably the buffer size passed
            // to entity scanner could be used to determine a minimum size
            // for resizing, if doubling its size is smaller than this
            // minimum. -- mrglavas
            fBufferSize = size;
        }

        // reset what little state we have...
        public void Reset(SymbolTable symbolTable, XMLEntityManager entityManager, XMLErrorReporter reporter)
        {
            fCurrentEntity = null;
            fSymbolTable = symbolTable;
            fEntityManager = entityManager;
            fErrorReporter = reporter;
        }

        //
        // Private methods
        //
        /// <summary>Loads a chunk of text.</summary>
        /// <param name="offset">
        /// The offset into the character buffer to
        ///                     read the next batch of characters.
        /// </param>
        /// <param name="changeEntity">
        /// True if the load should change entities
        ///                     at the end of the entity, otherwise leave
        ///                     the current entity in place and the entity
        ///                     boundary will be signaled by the return
        ///                     value.
        /// </param>
        /// <returns>
        /// Returns true if the entity changed as a result of this
        ///          load operation.
        /// </returns>
        internal bool Load(int offset, bool changeEntity)
        {
            if (DEBUG_BUFFER) {
                Console.Out.Write("(load, "+offset+": ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            fCurrentEntity.baseCharOffset += (fCurrentEntity.position - fCurrentEntity.startPosition);
            // read characters
            int length = fCurrentEntity.ch.Length - offset;
            if (!fCurrentEntity.mayReadChunks && length > XMLEntityManager.DEFAULT_XMLDECL_BUFFER_SIZE) {
                length = XMLEntityManager.DEFAULT_XMLDECL_BUFFER_SIZE;
            }
            if (DEBUG_BUFFER) Console.Out.WriteLine("  length to try to read: "+length);
            int count = fCurrentEntity.reader.Read(fCurrentEntity.ch, offset, length);
            if (DEBUG_BUFFER) Console.Out.WriteLine("  length actually read:  "+count);

            // reset count and position
            bool entityChanged = false;
            if (count > 0 || length == 0) { // PORT: .NET read returns 0 at end of input (Java: -1)
                if (count != 0) {
                    fCurrentEntity.count = count + offset;
                    fCurrentEntity.position = offset;
                    fCurrentEntity.startPosition = offset;
                }
            }

            // end of this entity
            else {
                fCurrentEntity.count = offset;
                fCurrentEntity.position = offset;
                fCurrentEntity.startPosition = offset;
                entityChanged = true;
                if (changeEntity) {
                    fEntityManager.EndEntity();
                    if (fCurrentEntity == null) {
                        throw END_OF_DOCUMENT_ENTITY;
                    }
                    // handle the trailing edges
                    if (fCurrentEntity.position == fCurrentEntity.count) {
                        Load(0, true);
                    }
                }
            }
            if (DEBUG_BUFFER) {
                Console.Out.Write(")load, "+offset+": ");
                XMLEntityManager.Print(fCurrentEntity);
                Console.Out.WriteLine();
            }

            return entityChanged;
        }

        // load(int, boolean):boolean
        /// <summary>
        /// This method is invoked to increase the size of the current entity's
        /// buffer if an XML name being scanned is too large to fit within
        /// the buffer at its current size.
        /// </summary>
        internal void ResizeBuffer(int offset, int length)
        {
            char[] tmp = new char[fCurrentEntity.ch.Length << 1];
            Array.Copy(fCurrentEntity.ch, offset,
                             tmp, 0, length);
            fCurrentEntity.ch = tmp;
        }

        // resizeBuffer(int, int)
    }
}
