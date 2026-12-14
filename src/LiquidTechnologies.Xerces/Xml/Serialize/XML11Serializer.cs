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

// Sep 14, 2000:
//  Fixed problem with namespace handling. Contributed by
//  David Blondeau <blondeau@intalio.com>
// Sep 14, 2000:
//  Fixed serializer to report IO exception directly, instead at
//  the end of document processing.
//  Reported by Patrick Higgins <phiggins@transzap.com>
// Aug 21, 2000:
//  Fixed bug in startDocument not calling prepare.
//  Reported by Mikael Staldal <d96-mst-ingen-reklam@d.kth.se>
// Aug 21, 2000:
//  Added ability to omit DOCTYPE declaration.
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xml/serialize/XML11Serializer.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Implements an XML serializer supporting both DOM and SAX pretty
    /// serializing. For usage instructions see <see cref="Serializer"/>.
    ///
    /// If an output stream is used, the encoding is taken from the
    /// output format (defaults to UTF-8). If a writer is
    /// used, make sure the writer uses the same encoding (if applies)
    /// as specified in the output format.
    ///
    ///
    /// The serializer supports both DOM and SAX. SAX serializing is done by firing
    /// SAX events and using the serializer as a document handler. DOM serializing is done
    /// by calling <see cref="Serialize"/> or by using DOM Level 3
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSSerializer"/> and
    /// serializing with <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSSerializer.Write"/>,
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSSerializer.WriteToString"/>.
    ///
    ///
    /// If an I/O exception occurs while serializing, the serializer
    /// will not throw an exception directly, but only throw it
    /// at the end of serializing (either DOM or SAX's <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.EndDocument"/>.
    ///
    ///
    /// For elements that are not specified as whitespace preserving,
    /// the serializer will potentially break long text lines at space
    /// boundaries, indent lines, and serialize elements on separate
    /// lines. Line terminators will be regarded as spaces, and
    /// spaces at beginning of line will be stripped.
    ///
    /// </summary>
    /// <seealso cref="Serializer"/>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public class XML11Serializer : XMLSerializer
    {
        //
        // constants
        //
        protected internal new static readonly bool DEBUG = false;

        //
        // data
        //
        
        //
        // DOM Level 3 implementation: variables intialized in DOMSerializerImpl
        //
        /// <summary>stores namespaces in scope</summary>
        protected internal new NamespaceSupport fNSBinder;

        /// <summary>stores all namespace bindings on the current element</summary>
        protected internal new NamespaceSupport fLocalNSBinder;

        /// <summary>symbol table for serialization</summary>
        protected internal new SymbolTable fSymbolTable;

        // is node dom level 1 node?
        protected internal bool fDOML1 = false;

        // counter for new prefix names
        protected internal int fNamespaceCounter = 1;

        protected internal new const string PREFIX = "NS";

        /// <summary>
        /// Controls whether namespace fixup should be performed during
        /// the serialization.
        /// NOTE: if this field is set to true the following
        /// fields need to be initialized: fNSBinder, fLocalNSBinder, fSymbolTable,
        /// XMLSymbols.EMPTY_STRING, fXmlSymbol, fXmlnsSymbol, fNamespaceCounter.
        /// </summary>
        protected internal new bool fNamespaces = false;

        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        public XML11Serializer() : base()
        {

            _format.Version = "1.1";
        }

        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        public XML11Serializer(OutputFormat format) : base(format)
        {

            _format.Version = "1.1";
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified writer
        /// using the specified output format. If <c>format</c> is null,
        /// will use a default output format.
        /// </summary>
        /// <param name="writer">the writer to use</param>
        /// <param name="format">the output format to use, <c>null</c> for the default</param>
        public XML11Serializer(TextWriter writer, OutputFormat format) : base(writer, format)
        {

            _format.Version = "1.1";
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified output
        /// stream using the specified output format. If <c>format</c>
        /// is null, will use a default output format.
        /// </summary>
        /// <param name="output">the output stream to use</param>
        /// <param name="format">the output format to use, <c>null</c> for the default</param>
        public XML11Serializer(Stream output, OutputFormat format) : base(output, format != null ? format : new OutputFormat( Method.XML, null, false ))
        {

            _format.Version = "1.1";
        }

        //-----------------------------------------//
        // SAX content handler serializing methods //
        //-----------------------------------------//
        public override void Characters(char[] chars, int start, int length)
        {
            ElementState state;

            try {
                state = Content();

                // Check if text should be print as CDATA section or unescaped
                // based on elements listed in the output format (the element
                // state) or whether we are inside a CDATA section or entity.

                if ( state.inCData || state.doCData ) {
                    int          saveIndent;

                    // Print a CDATA section. The text is not escaped, but ']]>'
                    // appearing in the code must be identified and dealt with.
                    // The contents of a text node is considered space preserving.
                    if ( ! state.inCData ) {
                        _printer.PrintText( "<![CDATA[" );
                        state.inCData = true;
                    }
                    saveIndent = _printer.NextIndent;
                    _printer.NextIndent = 0;
                    char ch;
                    int end = start + length;
                    for ( int index = start; index < end; ++index ) {
                        ch = chars[index];
                        if ( ch == ']' && index + 2 < end &&
                            chars[ index + 1 ] == ']' && chars[ index + 2 ] == '>' ) {
                            _printer.PrintText("]]]]><![CDATA[>");
                            index +=2;
                            continue;
                        }
                        if (!XML11Char.IsXML11Valid(ch)) {
                            // check if it is surrogate
                            if (++index < end) {
                                Surrogates(ch, chars[index], true);
                            }
                            else {
                                FatalError("The character '"+ch+"' is an invalid XML character");
                            }
                            continue;
                        }
                        if ( _encodingInfo.IsPrintable(ch) && XML11Char.IsXML11ValidLiteral(ch)) {
                            _printer.PrintText(ch);
                        }
                        else {
                            // The character is not printable -- split CDATA section
                            _printer.PrintText("]]>&#x");
                            _printer.PrintText(JavaInteger.ToHexString(ch));
                            _printer.PrintText(";<![CDATA[");
                        }
                    }
                    _printer.NextIndent = saveIndent;

                }
                else {

                    int saveIndent;

                    if ( state.preserveSpace ) {
                        // If preserving space then hold of indentation so no
                        // excessive spaces are printed at line breaks, escape
                        // the text content without replacing spaces and print
                        // the text breaking only at line breaks.
                        saveIndent = _printer.NextIndent;
                        _printer.NextIndent = 0;
                        PrintText( chars, start, length, true, state.unescaped );
                        _printer.NextIndent = saveIndent;
                    }
                    else {
                        PrintText( chars, start, length, false, state.unescaped );
                    }
                }
            }
            catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        //
        // overwrite printing functions to make sure serializer prints out valid XML
        //
        protected internal override void PrintEscaped(string source)
        {
            int length = source.Length;
            for ( int i = 0 ; i < length ; ++i ) {
                int ch = source[i];
                if (!XML11Char.IsXML11Valid(ch)) {
                    if (++i <length) {
                        Surrogates(ch, source[i], false);
                    }
                    else {
                        FatalError("The character '"+(char)ch+"' is an invalid XML character");
                    }
                    continue;
                }
                if (ch == '\n' || ch == '\r' || ch == '\t' || ch == 0x0085 || ch == 0x2028) {
                    PrintHex(ch);
                }
                else if (ch == '<') {
                    _printer.PrintText("&lt;");
                }
                else if (ch == '&') {
                    _printer.PrintText("&amp;");
                }
                else if (ch == '"') {
                    _printer.PrintText("&quot;");
                }
                else if ((ch >= ' ' && _encodingInfo.IsPrintable((char) ch))) {
                    _printer.PrintText((char) ch);
                }
                else {
                    PrintHex(ch);
                }
            }
        }

        protected internal sealed override void PrintCDATAText(string text)
        {
            int length = text.Length;
            char ch;

            for (int index = 0; index < length; ++index) {
                ch = text[index];

                if (ch == ']'
                    && index + 2 < length
                    && text[index + 1] == ']'
                    && text[index + 2] == '>') { // check for ']]>'
                    if (fDOMErrorHandler != null){
                        // REVISIT: this means that if DOM Error handler is not registered we don't report any
                        // fatal errors and might serialize not wellformed document
                    if ((features & DOMSerializerImpl.SPLITCDATA) == 0
                        && (features & DOMSerializerImpl.WELLFORMED) == 0) {
                        // issue fatal error
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.SERIALIZER_DOMAIN,
                                "EndingCDATA",
                                null);
                        ModifyDOMError(
                            msg,
                            DOMErrorConstants.SEVERITY_FATAL_ERROR,
                            null, fCurrentNode);
                        bool continueProcess =
                            fDOMErrorHandler.HandleError(fDOMError);
                        if (!continueProcess) {
                            throw new IOException();
                        }
                    } else {
                        // issue warning
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.SERIALIZER_DOMAIN,
                                "SplittingCDATA",
                                null);
                        ModifyDOMError(
                            msg,
                            DOMErrorConstants.SEVERITY_WARNING,
                            null, fCurrentNode);
                        fDOMErrorHandler.HandleError(fDOMError);
                    }
                    }
                    // split CDATA section
                    _printer.PrintText("]]]]><![CDATA[>");
                    index += 2;
                    continue;
                }

                if (!XML11Char.IsXML11Valid(ch)) {
                    // check if it is surrogate
                    if (++index < length) {
                        Surrogates(ch, text[index], true);
                    }
                    else {
                        FatalError("The character '" + ch + "' is an invalid XML character");
                    }
                    continue;
                }
                if (_encodingInfo.IsPrintable(ch)
                    && XML11Char.IsXML11ValidLiteral(ch)) {
                    _printer.PrintText(ch);
                }
                else {
                    // The character is not printable -- split CDATA section
                    _printer.PrintText("]]>&#x");
                    _printer.PrintText(JavaInteger.ToHexString(ch));
                    _printer.PrintText(";<![CDATA[");
                }
            }
        }

        // note that this "int" should, in all cases, be a char.
        // REVISIT:  make it a char...
        protected internal sealed override void PrintXMLChar(int ch)
        {
            if (ch == '\r' || ch == 0x0085 || ch == 0x2028) {
                PrintHex(ch);
            }
            else if ( ch == '<') {
                _printer.PrintText("&lt;");
            }
            else if (ch == '&') {
                _printer.PrintText("&amp;");
            }
            else if (ch == '>'){
                // character sequence "]]>" can't appear in content, therefore
                // we should escape '>'
                _printer.PrintText("&gt;");
            }
            else if ( _encodingInfo.IsPrintable((char)ch) && XML11Char.IsXML11ValidLiteral(ch)) {
                _printer.PrintText((char)ch);
            }
            else {
                PrintHex(ch);
            }
        }

        protected internal sealed override void Surrogates(int high, int low, bool inContent)
        {
            if (XMLChar.IsHighSurrogate(high)) {
                if (!XMLChar.IsLowSurrogate(low)) {
                    //Invalid XML
                    FatalError("The character '"+(char)low+"' is an invalid XML character");
                }
                else {
                    int supplemental = XMLChar.Supplemental((char)high, (char)low);
                    if (!XML11Char.IsXML11Valid(supplemental)) {
                        //Invalid XML
                        FatalError("The character '"+(char)supplemental+"' is an invalid XML character");
                    }
                    else {
                        if (inContent && Content().inCData) {
                            _printer.PrintText("]]>&#x");
                            _printer.PrintText(JavaInteger.ToHexString(supplemental));
                            _printer.PrintText(";<![CDATA[");
                        }
                        else {
                            PrintHex(supplemental);
                        }
                    }
                }
            }
            else {
                FatalError("The character '"+(char)high+"' is an invalid XML character");
            }
        }

        protected internal override void PrintText(string text, bool preserveSpace, bool unescaped)
        {
            int index;
            char ch;
            int length = text.Length;
            if ( preserveSpace ) {
                // Preserving spaces: the text must print exactly as it is,
                // without breaking when spaces appear in the text and without
                // consolidating spaces. If a line terminator is used, a line
                // break will occur.
                for ( index = 0 ; index < length ; ++index ) {
                    ch = text[index];
                    if (!XML11Char.IsXML11Valid(ch)) {
                        // check if it is surrogate
                        if (++index <length) {
                            Surrogates(ch, text[index], true);
                        } else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( unescaped  && XML11Char.IsXML11ValidLiteral(ch)) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintXMLChar( ch );
                    }
                }
            }
            else {
                // Not preserving spaces: print one part at a time, and
                // use spaces between parts to break them into different
                // lines. Spaces at beginning of line will be stripped
                // by printing mechanism. Line terminator is treated
                // no different than other text part.
                for ( index = 0 ; index < length ; ++index ) {
                    ch = text[index];
                    if (!XML11Char.IsXML11Valid(ch)) {
                        // check if it is surrogate
                        if (++index <length) {
                            Surrogates(ch, text[index], true);
                        } else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( unescaped && XML11Char.IsXML11ValidLiteral(ch) ) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintXMLChar( ch );
                    }
                }
            }
        }

        protected internal override void PrintText(char[] chars, int start, int length, bool preserveSpace, bool unescaped)
        {

            if ( preserveSpace ) {
                // Preserving spaces: the text must print exactly as it is,
                // without breaking when spaces appear in the text and without
                // consolidating spaces. If a line terminator is used, a line
                // break will occur.
                while ( length-- > 0 ) {
                    char ch = chars[start++];
                    if (!XML11Char.IsXML11Valid(ch)) {
                        // check if it is surrogate
                        if ( length-- > 0) {
                            Surrogates(ch, chars[start++], true);
                        } else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( unescaped && XML11Char.IsXML11ValidLiteral(ch)) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintXMLChar( ch );
                    }
                }
            }
            else {
                // Not preserving spaces: print one part at a time, and
                // use spaces between parts to break them into different
                // lines. Spaces at beginning of line will be stripped
                // by printing mechanism. Line terminator is treated
                // no different than other text part.
                while ( length-- > 0 ) {
                    char ch = chars[start++];
                    if (!XML11Char.IsXML11Valid(ch)) {
                        // check if it is surrogate
                        if ( length-- > 0) {
                            Surrogates(ch, chars[start++], true);
                        } else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( unescaped && XML11Char.IsXML11ValidLiteral(ch)) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintXMLChar( ch );
                    }
                }
            }
        }

        public override bool Reset()
        {
            base.Reset();
            return true;
        }
    }
}
