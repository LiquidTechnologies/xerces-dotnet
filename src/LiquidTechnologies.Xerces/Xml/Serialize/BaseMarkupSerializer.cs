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
//  Fixed comments to preserve whitespaces and add a line break
//  when indenting. Reported by Gervase Markham <gerv@gerv.net>
// Sep 14, 2000:
//  Fixed serializer to report IO exception directly, instead at
//  the end of document processing.
//  Reported by Patrick Higgins <phiggins@transzap.com>
// Sep 13, 2000:
//   CR in character data will print as &#0D;
// Aug 25, 2000:
//   Fixed processing instruction printing inside element content
//   to not escape content. Reported by Mikael Staldal
//   <d96-mst@d.kth.se>
// Aug 25, 2000:
//   Added ability to omit comments.
//   Contributed by Anupam Bagchi <abagchi@jtcsv.com>
// Aug 26, 2000:
//   Fixed bug in newline handling when preserving spaces.
//   Contributed by Mike Dusseault <mdusseault@home.com>
// Aug 29, 2000:
//   Fixed state.unescaped not being set to false when
//   entering element state.
//   Reported by Lowell Vaughn <lvaughn@agillion.com>
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xml/serialize/BaseMarkupSerializer.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Base class for a serializer supporting both DOM and SAX pretty
    /// serializing of XML/HTML/XHTML documents. Derives classes perform
    /// the method-specific serializing, this class provides the common
    /// serializing mechanisms.
    ///
    /// The serializer must be initialized with the proper writer and
    /// output format before it can be used by calling <see cref="SetOutputCharStream"/>
    /// or <see cref="SetOutputByteStream"/> for the writer and <see cref="SetOutputFormat"/>
    /// for the output format.
    ///
    ///
    /// The serializer can be reused any number of times, but cannot
    /// be used concurrently by two threads.
    ///
    ///
    /// If an output stream is used, the encoding is taken from the
    /// output format (defaults to UTF-8). If a writer is
    /// used, make sure the writer uses the same encoding (if applies)
    /// as specified in the output format.
    ///
    ///
    /// The serializer supports both DOM and SAX. DOM serializing is done
    /// by calling <see cref="Serialize"/> and SAX serializing is done by firing
    /// SAX events and using the serializer as a document handler.
    /// This also applies to derived class.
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
    ///
    /// When indenting, the serializer is capable of detecting seemingly
    /// element content, and serializing these elements indented on separate
    /// lines. An element is serialized indented when it is the first or
    /// last child of an element, or immediate following or preceding
    /// another element.
    ///
    /// </summary>
    /// <seealso cref="Serializer"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSSerializer"/>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public abstract class BaseMarkupSerializer : ContentHandler, DocumentHandler, LexicalHandler, DTDHandler, DeclHandler, DOMSerializer, Serializer
    {
        // DOM L3 implementation
        protected internal short features = unchecked((short)(0xFFFFFFFF));

        protected internal DOMErrorHandler fDOMErrorHandler;

        protected internal readonly DOMErrorImpl fDOMError = new DOMErrorImpl();

        protected internal LSSerializerFilter fDOMFilter;

        protected internal EncodingInfo _encodingInfo;

        /// <summary>
        /// Holds array of all element states that have been entered.
        /// The array is automatically resized. When leaving an element,
        /// it's state is not removed but reused when later returning
        /// to the same nesting level.
        /// </summary>
        private ElementState[] _elementStates;

        /// <summary>
        /// The index of the next state to place in the array,
        /// or one plus the index of the current state. When zero,
        /// we are in no state.
        /// </summary>
        private int _elementStateCount;

        /// <summary>
        /// Vector holding comments and PIs that come before the root
        /// element (even after it), see <see cref="SerializePreRoot"/>.
        /// </summary>
        private ArrayList _preRoot;

        /// <summary>
        /// The number of comments and PIs in <see cref="_preRoot"/> that appear
        /// before the document type declaration. These must be
        /// printed before the doctype, while the remaining ones are printed
        /// after it. A value of -1 means that no doctype was declared.
        /// </summary>
        private int _preRootDoctypeIndex = -1;

        /// <summary>
        /// The index of the first comment or PI in <see cref="_preRoot"/> that has
        /// not been serialized yet.
        /// </summary>
        private int _preRootStart = 0;

        /// <summary>
        /// If the document has been started (header serialized), this
        /// flag is set to true so it's not started twice.
        /// </summary>
        protected internal bool _started;

        /// <summary>
        /// True if the serializer has been prepared. This flag is set
        /// to false when the serializer is reset prior to using it,
        /// and to true after it has been prepared for usage.
        /// </summary>
        private bool _prepared;

        /// <summary>
        /// Association between namespace prefixes (keys) and URIs (values).
        /// Accumulated here prior to starting an element and placing this
        /// list in the element state. Prefixes are used as keys so that
        /// multiple prefixes bound to the same namespace URI are retained.
        /// </summary>
        protected internal Hashtable _prefixes;

        /// <summary>The system identifier of the document type, if known.</summary>
        protected internal string _docTypePublicId;

        /// <summary>The system identifier of the document type, if known.</summary>
        protected internal string _docTypeSystemId;

        /// <summary>True if the document being serialized has a document type.</summary>
        protected internal bool _hasDocumentType;

        /// <summary>
        /// The output format associated with this serializer. This will never
        /// be a null reference. If no format was passed to the constructor,
        /// the default one for this document type will be used. The format
        /// object is never changed by the serializer.
        /// </summary>
        protected internal OutputFormat _format;

        /// <summary>The printer used for printing text parts.</summary>
        protected internal Printer _printer;

        /// <summary>True if indenting printer.</summary>
        protected internal bool _indenting;

        /// <summary>Temporary buffer to store character data</summary>
        protected internal readonly StringBuilder fStrBuffer = new StringBuilder(40);

        /// <summary>The underlying writer.</summary>
        private TextWriter _writer;

        /// <summary>The output stream.</summary>
        private Stream _output;

        /// <summary>Current node that is being processed</summary>
        protected internal Node fCurrentNode = null;

        //--------------------------------//
        // Constructor and initialization //
        //--------------------------------//
        /// <summary>
        /// Protected constructor can only be used by derived class.
        /// Must initialize the serializer before serializing any document,
        /// by calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/> first
        /// </summary>
        /// <param name="format">the output format associated with this serializer</param>
        protected internal BaseMarkupSerializer(OutputFormat format)
        {
            int i;

            _elementStates = new ElementState[ 10 ];
            for ( i = 0 ; i < _elementStates.Length ; ++i )
                _elementStates[ i ] = new ElementState();
            _format = format;
        }

        public virtual DocumentHandler AsDocumentHandler()
        {
            Prepare();
            return this;
        }

        public virtual ContentHandler AsContentHandler()
        {
            Prepare();
            return this;
        }

        public virtual DOMSerializer AsDOMSerializer()
        {
            Prepare();
            return this;
        }

        public virtual void SetOutputByteStream(Stream output)
        {
            if ( output == null ) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN,
                                                               "ArgumentIsNull", new object[]{"output"});
                throw new NullReferenceException(msg);
            }
            _output = output;
            _writer = null;
            Reset();
        }

        public virtual void SetOutputCharStream(TextWriter writer)
        {
            if ( writer == null ) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN,
                                                               "ArgumentIsNull", new object[]{"writer"});
                throw new NullReferenceException(msg);
            }
            _writer = writer;
            _output = null;
            Reset();
        }

        public virtual void SetOutputFormat(OutputFormat format)
        {
            if ( format == null ) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN,
                                                               "ArgumentIsNull", new object[]{"format"});
                throw new NullReferenceException(msg);
            }
            _format = format;
            Reset();
        }

        public virtual bool Reset()
        {
            if ( _elementStateCount > 1 ) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN,
                                                               "ResetInMiddle", null);
                throw new InvalidOperationException(msg);
            }
            _prepared = false;
            fCurrentNode = null;
            fStrBuffer.Length = 0;
            return true;
        }

        protected internal virtual void Cleanup()
        {
            fCurrentNode = null;
        }

        protected internal virtual void Prepare()
        {
            if ( _prepared )
                return;

            if ( _writer == null && _output == null ) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN,
                                                               "NoWriterSupplied", null);
                throw new IOException(msg);
            }
            // If the output stream has been set, use it to construct
            // the writer. It is possible that the serializer has been
            // reused with the same output stream and different encoding.

            _encodingInfo = _format.EncodingInfo;

            if ( _output != null ) {
                _writer = _encodingInfo.GetWriter(_output);
            }

            if ( _format.Indenting ) {
                _indenting = true;
                _printer = new IndentPrinter( _writer, _format );
            } else {
                _indenting = false;
                _printer = new Printer( _writer, _format );
            }

            ElementState state;

            _elementStateCount = 0;
            state = _elementStates[ 0 ];
            state.namespaceURI = null;
            state.localName = null;
            state.rawName = null;
            state.preserveSpace = _format.PreserveSpace;
            state.empty = true;
            state.afterElement = false;
            state.afterComment = false;
            state.doCData = state.inCData = false;
            state.prefixes = null;

            _docTypePublicId = _format.DoctypePublic;
            _docTypeSystemId = _format.DoctypeSystem;
            _hasDocumentType = false;
            _started = false;
            _preRootDoctypeIndex = -1;
            _preRootStart = 0;
            _prepared = true;
        }

        //----------------------------------//
        // DOM document serializing methods //
        //----------------------------------//
        /// <summary>
        /// Serializes the DOM element using the previously specified
        /// writer and output format. Throws an exception only if
        /// an I/O exception occurred while serializing.
        /// </summary>
        /// <param name="elem">the element to serialize</param>
        /// <exception cref="IOException">if an I/O exception occurs while serializing</exception>
        public virtual void Serialize(Element elem)
        {
            Reset();
            Prepare();
            SerializeNode( elem );
            Cleanup();
            _printer.Flush();
            if ( _printer.Exception != null )
                throw _printer.Exception;
        }

        /// <summary>
        /// Serializes the DOM document fragment using the previously specified
        /// writer and output format. Throws an exception only if
        /// an I/O exception occurred while serializing.
        /// </summary>
        /// <param name="frag">the document fragment to serialize</param>
        /// <exception cref="IOException">if an I/O exception occurs while serializing</exception>
        public virtual void Serialize(DocumentFragment frag)
        {
            Reset();
            Prepare();
            SerializeNode( frag );
            ElementState state = ElementState;
            if ( state.inCData ) {
                _printer.PrintText( "]]>" );
                state.inCData = false;
            }
            Cleanup();
            _printer.Flush();
            if ( _printer.Exception != null )
                throw _printer.Exception;
        }

        /// <summary>
        /// Serializes the DOM document using the previously specified
        /// writer and output format. Throws an exception only if
        /// an I/O exception occurred while serializing.
        /// </summary>
        /// <param name="doc">the document to serialize</param>
        /// <exception cref="IOException">if an I/O exception occurs while serializing</exception>
        public virtual void Serialize(Document doc)
        {
            Reset();
            Prepare();
            SerializeNode( doc );
            SerializePreRoot();
            Cleanup();
            _printer.Flush();
            if ( _printer.Exception != null )
                throw _printer.Exception;
        }

        //------------------------------------------//
        // SAX document handler serializing methods //
        //------------------------------------------//
        public virtual void StartDocument()
        {
            try {
                Prepare();
            } catch ( IOException except ) {
                throw new SAXException( except.ToString() );
            }
            // Nothing to do here. All the magic happens in startDocument(String)
        }

        public virtual void Characters(char[] chars, int start, int length)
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
                for ( int index = start ; index < end; ++index ) {
                    ch = chars[index];
                    if ( ch == ']' && index + 2 < end &&
                         chars[ index + 1 ] == ']' && chars[ index + 2 ] == '>' ) {
                        _printer.PrintText("]]]]><![CDATA[>");
                        index +=2;
                        continue;
                    }
                    if (!XMLChar.IsValid(ch)) {
                        // check if it is surrogate
                        if (++index < end) {
                            Surrogates(ch, chars[index], true);
                        }
                        else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( ( ch >= ' ' && _encodingInfo.IsPrintable(ch) && ch != 0x7F ) ||
                        ch == '\n' || ch == '\r' || ch == '\t' ) {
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

            } else {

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
                } else {
                    PrintText( chars, start, length, false, state.unescaped );
                }
            }
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public virtual void IgnorableWhitespace(char[] chars, int start, int length)
        {
            int i;

            try {
            Content();

            // When indenting, ignorable whitespace is indentation. Cancel
            // the indentation to not indent twice.
            if ( _indenting ) {
                _printer.SetThisIndent( 0 );
            }
            for ( i = start ; length-- > 0 ; ++i )
                _printer.PrintText( chars[ i ] );
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public void ProcessingInstruction(string target, string code)
        {
            try {
                ProcessingInstructionIO( target, code );
            } catch ( IOException except ) {
            throw new SAXException( except );
            }
        }

        public virtual void ProcessingInstructionIO(string target, string code)
        {
            int          index;
            ElementState state;

            state = Content();

            // Create the processing instruction textual representation.
            // Make sure we don't have '?>' inside either target or code.
            index = target.IndexOf( "?>" , StringComparison.Ordinal);
            if ( index >= 0 )
                fStrBuffer.Append( "<?" ).Append( target.Substring(0, index) );
            else
                fStrBuffer.Append( "<?" ).Append( target );
            if ( code != null ) {
                fStrBuffer.Append( ' ' );
                index = code.IndexOf( "?>" , StringComparison.Ordinal);
                if ( index >= 0 )
                    fStrBuffer.Append( code.Substring(0, index) );
                else
                    fStrBuffer.Append( code );
            }
            fStrBuffer.Append( "?>" );

            // If before the root element (or after it), do not print
            // the PI directly but place it in the pre-root vector.
            if ( IsDocumentState ) {
                if ( _preRoot == null )
                    _preRoot = new ArrayList();
                _preRoot.Add( fStrBuffer.ToString() );
            } else {
                _printer.Indent();
                PrintText( fStrBuffer.ToString(), true, true );
                _printer.Unindent();
                if ( _indenting )
                state.afterElement = true;
            }

            fStrBuffer.Length = 0;
        }

        public virtual void Comment(char[] chars, int start, int length)
        {
                try {
                Comment( new string( chars, start, length ) );
                } catch ( IOException except ) {
                    throw new SAXException( except );
            }
        }

        public virtual void Comment(string text)
        {
                int          index;
                ElementState state;

                if ( _format.OmitComments )
                    return;

                state  = Content();
                // Create the processing comment textual representation.
                // Make sure we don't have '-->' inside the comment.
                index = text.IndexOf( "-->" , StringComparison.Ordinal);
                if ( index >= 0 )
                    fStrBuffer.Append( "<!--" ).Append( text.Substring(0, index) ).Append( "-->" );
                else
                    fStrBuffer.Append( "<!--" ).Append( text ).Append( "-->" );

                // If before the root element (or after it), do not print
                // the comment directly but place it in the pre-root vector.
                if ( IsDocumentState ) {
                    if ( _preRoot == null )
                        _preRoot = new ArrayList();
                    _preRoot.Add( fStrBuffer.ToString() );
                } else {
                    // Indent this element on a new line if the first
                    // content of the parent element or immediately
                    // following an element.
                    if ( _indenting && ! state.preserveSpace)
                        _printer.BreakLine();
                                _printer.Indent();
                    PrintText( fStrBuffer.ToString(), true, true );
                                _printer.Unindent();
                    if ( _indenting )
                        state.afterElement = true;
                }

                fStrBuffer.Length = 0;
            state.afterComment = true;
            state.afterElement = false;
        }

        /// <summary>Start serializing as CDATA section.</summary>
        public virtual void StartCDATA()
        {
            ElementState.doCData = true;
        }

        /// <summary>End serializing as CDATA section.</summary>
        public virtual void EndCDATA()
        {
            ElementState.doCData = false;
        }

        /// <summary>Start serializing as raw characters.</summary>
        public virtual void StartNonEscaping()
        {
            ElementState.unescaped = true;
        }

        /// <summary>End serializing as raw characters.</summary>
        public virtual void EndNonEscaping()
        {
            ElementState.unescaped = false;
        }

        /// <summary>Start preserving space.</summary>
        public virtual void StartPreserving()
        {
            ElementState.preserveSpace = true;
        }

        /// <summary>End preserving space.</summary>
        public virtual void EndPreserving()
        {
            ElementState.preserveSpace = false;
        }

        /// <summary>
        /// Called at the end of the document to wrap it up.
        /// Will flush the output stream and throw an exception
        /// if any I/O error occurs during serialization.
        /// </summary>
        /// <exception cref="SAXException">if an I/O exception occurs while serializing</exception>
        public virtual void EndDocument()
        {
                try {
                // Print all the elements accumulated outside of
                // the root element.
                SerializePreRoot();
                // Flush the output, this is necessary for fStrBuffered output.
                _printer.Flush();
                } catch ( IOException except ) {
                    throw new SAXException( except );
            }
        }

        public virtual void StartEntity(string name)
        {
            // ???
        }

        public virtual void EndEntity(string name)
        {
            // ???
        }

        public virtual void SetDocumentLocator(Locator locator)
        {
            // Nothing to do
        }

        //-----------------------------------------//
        // SAX content handler serializing methods //
        //-----------------------------------------//
        public virtual void SkippedEntity(string name)
        {
                try {
                EndCDATA();
                Content();
                _printer.PrintText( '&' );
                _printer.PrintText( name );
                _printer.PrintText( ';' );
                } catch ( IOException except ) {
                    throw new SAXException( except );
            }
        }

        public virtual void StartPrefixMapping(string prefix, string uri)
        {
            if ( _prefixes == null )
                _prefixes = new Hashtable();
            _prefixes[prefix == null ? "" : prefix] = uri;
        }

        public virtual void EndPrefixMapping(string prefix)
        {
        }

        //------------------------------------------//
        // SAX DTD/Decl handler serializing methods //
        //------------------------------------------//
        public void StartDTD(string name, string publicId, string systemId)
        {
            try {
            _printer.EnterDTD();
            _docTypePublicId = publicId;
            _docTypeSystemId = systemId;
            _hasDocumentType = true;
            if ( _preRootDoctypeIndex < 0 ) {
                _preRootDoctypeIndex = _preRoot == null ? 0 : _preRoot.Count;
            }
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public virtual void EndDTD()
        {
            // Nothing to do here, all the magic occurs in startDocument(String).
        }

        public virtual void ElementDecl(string name, string model)
        {
            try {
            _printer.EnterDTD();
            _printer.PrintText( "<!ELEMENT " );
            _printer.PrintText( name );
            _printer.PrintText( ' ' );
            _printer.PrintText( model );
            _printer.PrintText( '>' );
            if ( _indenting )
                _printer.BreakLine();
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public virtual void AttributeDecl(string eName, string aName, string type, string valueDefault, string value)
        {
                try {
                _printer.EnterDTD();
                _printer.PrintText( "<!ATTLIST " );
                _printer.PrintText( eName );
                _printer.PrintText( ' ' );
                _printer.PrintText( aName );
                _printer.PrintText( ' ' );
                _printer.PrintText( type );
                if ( valueDefault != null ) {
                    _printer.PrintText( ' ' );
                    _printer.PrintText( valueDefault );
                }
                if ( value != null ) {
                    _printer.PrintText( " \"" );
                    PrintEscaped( value );
                    _printer.PrintText( '"' );
                }
                _printer.PrintText( '>' );
                if ( _indenting )
                    _printer.BreakLine();
                } catch ( IOException except ) {
                    throw new SAXException( except );
            }
        }

        public virtual void InternalEntityDecl(string name, string value)
        {
            try {
            _printer.EnterDTD();
            _printer.PrintText( "<!ENTITY " );
            _printer.PrintText( name );
            _printer.PrintText( " \"" );
            PrintEscaped( value );
            _printer.PrintText( "\">" );
            if ( _indenting )
                _printer.BreakLine();
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public virtual void ExternalEntityDecl(string name, string publicId, string systemId)
        {
            try {
            _printer.EnterDTD();
            UnparsedEntityDecl( name, publicId, systemId, null );
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public virtual void UnparsedEntityDecl(string name, string publicId, string systemId, string notationName)
        {
                try {
                _printer.EnterDTD();
                if ( publicId == null ) {
                    _printer.PrintText( "<!ENTITY " );
                    _printer.PrintText( name );
                    _printer.PrintText( " SYSTEM " );
                    PrintDoctypeURL( systemId );
                } else {
                    _printer.PrintText( "<!ENTITY " );
                    _printer.PrintText( name );
                    _printer.PrintText( " PUBLIC " );
                    PrintDoctypeURL( publicId );
                    _printer.PrintText( ' ' );
                    PrintDoctypeURL( systemId );
                }
                if ( notationName != null ) {
                    _printer.PrintText( " NDATA " );
                    _printer.PrintText( notationName );
                }
                _printer.PrintText( '>' );
                if ( _indenting )
                    _printer.BreakLine();
                } catch ( IOException except ) {
                    throw new SAXException( except );
            }
        }

        public virtual void NotationDecl(string name, string publicId, string systemId)
        {
            try {
            _printer.EnterDTD();
            if ( publicId != null ) {
                _printer.PrintText( "<!NOTATION " );
                _printer.PrintText( name );
                _printer.PrintText( " PUBLIC " );
                PrintDoctypeURL( publicId );
                if ( systemId != null ) {
                    _printer.PrintText( ' ' );
                    PrintDoctypeURL( systemId );
                }
            } else {
                _printer.PrintText( "<!NOTATION " );
                _printer.PrintText( name );
                _printer.PrintText( " SYSTEM " );
                PrintDoctypeURL( systemId );
            }
            _printer.PrintText( '>' );
            if ( _indenting )
                _printer.BreakLine();
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        //------------------------------------------//
        // Generic node serializing methods methods //
        //------------------------------------------//
        /// <summary>
        /// Serialize the DOM node. This method is shared across XML, HTML and XHTML
        /// serializers and the differences are masked out in a separate <see cref="SerializeElement"/>.
        /// </summary>
        /// <param name="node">the node to serialize</param>
        /// <seealso cref="SerializeElement"/>
        /// <exception cref="IOException">if an I/O exception occurs while serializing</exception>
        protected internal virtual void SerializeNode(Node node)
        {
            fCurrentNode = node;

            // Based on the node type call the suitable SAX handler.
            // Only comments entities and documents which are not
            // handled by SAX are serialized directly.
            switch ( node.NodeType ) {
            case NodeConstants.TEXT_NODE : {
                string text;

                text = node.NodeValue;
                if ( text != null ) {
                    if (fDOMFilter !=null &&
                        (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_TEXT)!= 0) {
                        short code = fDOMFilter.AcceptNode(node);
                        switch (code) {
                            case NodeFilterConstants.FILTER_REJECT:
                            case NodeFilterConstants.FILTER_SKIP: {
                                break;
                            }
                            default: {
                                Characters(text);
                            }
                                break; // PORT: Java falls out of the switch
                        }
                    }
                    else if ( !_indenting || ElementState.preserveSpace
                         || (text.Replace('\n',' ').JavaTrim().Length != 0))
                        Characters( text );

                }
                break;
            }

            case NodeConstants.CDATA_SECTION_NODE : {
                string text = node.NodeValue;
                if ((features & DOMSerializerImpl.CDATA) != 0) {
                    if (text != null) {
                        if (fDOMFilter != null
                            && (fDOMFilter.WhatToShow
                                & NodeFilterConstants.SHOW_CDATA_SECTION)
                                != 0) {
                            short code = fDOMFilter.AcceptNode(node);
                            switch (code) {
                                case NodeFilterConstants.FILTER_REJECT :
                                case NodeFilterConstants.FILTER_SKIP :
                                    {
                                        // skip the CDATA node
                                        return;
                                    }
                                default :
                                    {
                                        //fall through..
                                    }
                                    break; // PORT: Java falls out of the switch
                            }
                        }
                        StartCDATA();
                        Characters(text);
                        EndCDATA();
                    }
                } else {
                    // transform into a text node
                    Characters(text);
                }
                break;
            }
            case NodeConstants.COMMENT_NODE : {
                string text;

                if ( ! _format.OmitComments ) {
                    text = node.NodeValue;
                    if ( text != null ) {

                        if (fDOMFilter !=null &&
                              (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_COMMENT)!= 0) {
                              short code = fDOMFilter.AcceptNode(node);
                              switch (code) {
                                  case NodeFilterConstants.FILTER_REJECT:
                                  case NodeFilterConstants.FILTER_SKIP: {
                                      // skip the comment node
                                      return;
                                  }
                                  default: {
                                       // fall through
                                  }
                                      break; // PORT: Java falls out of the switch
                              }
                        }
                        Comment( text );
                    }
                }
                break;
            }

            case NodeConstants.ENTITY_REFERENCE_NODE : {
                Node         child;

                EndCDATA();
                Content();

                if (((features & DOMSerializerImpl.ENTITIES) != 0)
                    || (node.FirstChild == null)) {
                    if (fDOMFilter !=null &&
                          (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_ENTITY_REFERENCE)!= 0) {
                          short code = fDOMFilter.AcceptNode(node);
                          switch (code) {
                            case NodeFilterConstants.FILTER_REJECT:{
                                return; // remove the node
                              }
                              case NodeFilterConstants.FILTER_SKIP: {
                                  child = node.FirstChild;
                                  while ( child != null ) {
                                      SerializeNode( child );
                                      child = child.NextSibling;
                                  }
                                  return;
                              }

                              default: {
                                   // fall through
                              }
                                  break; // PORT: Java falls out of the switch
                          }
                      }
                    CheckUnboundNamespacePrefixedNode(node);

                    _printer.PrintText("&");
                    _printer.PrintText(node.NodeName);
                    _printer.PrintText(";");
                }
                else {
                    child = node.FirstChild;
                    while ( child != null ) {
                        SerializeNode( child );
                        child = child.NextSibling;
                    }
                }

                break;
            }

            case NodeConstants.PROCESSING_INSTRUCTION_NODE : {

                if (fDOMFilter !=null &&
                      (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_PROCESSING_INSTRUCTION)!= 0) {
                      short code = fDOMFilter.AcceptNode(node);
                      switch (code) {
                        case NodeFilterConstants.FILTER_REJECT:
                        case NodeFilterConstants.FILTER_SKIP: {
                              return;  // skip this node
                        }
                        default: { // fall through
                        }
                            break; // PORT: Java falls out of the switch
                      }
                }
                ProcessingInstructionIO( node.NodeName, node.NodeValue );
                break;
            }
            case NodeConstants.ELEMENT_NODE :  {

                if (fDOMFilter !=null &&
                      (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_ELEMENT)!= 0) {
                      short code = fDOMFilter.AcceptNode(node);
                      switch (code) {
                        case NodeFilterConstants.FILTER_REJECT: {
                            return;
                        }
                        case NodeFilterConstants.FILTER_SKIP: {
                            Node child = node.FirstChild;
                            while ( child != null ) {
                                SerializeNode( child );
                                child = child.NextSibling;
                            }
                            return;  // skip this node
                        }

                        default: { // fall through
                        }
                            break; // PORT: Java falls out of the switch
                      }
                }
                SerializeElement( (Element) node );
                break;
            }
            case NodeConstants.DOCUMENT_TYPE_NODE : {
                DocumentType      docType;

                // If there is a document type, use the SAX events to
                // serialize it.
                docType = (DocumentType) node;
                _hasDocumentType = true;
                // DOM Level 2 (or higher)
                // PORT: the DOM Level 1 fallback (catch NoSuchMethodError, reflection) is not ported.
                string @internal;

                _printer.EnterDTD();
                _docTypePublicId = docType.PublicId;
                _docTypeSystemId = docType.SystemId;
                @internal = docType.InternalSubset;
                if ( @internal != null && @internal.Length > 0 )
                    _printer.PrintText( @internal );
                EndDTD();
                if ( _preRootDoctypeIndex < 0 ) {
                    _preRootDoctypeIndex = _preRoot == null ? 0 : _preRoot.Count;
                }
                break;
            }
            case NodeConstants.DOCUMENT_NODE :
                // !! Fall through
            case NodeConstants.DOCUMENT_FRAGMENT_NODE : {
                Node         child;

                // By definition this will happen if the node is a document,
                // document fragment, etc. Just serialize its contents. It will
                // work well for other nodes that we do not know how to serialize.
                child = node.FirstChild;
                while ( child != null ) {
                    SerializeNode( child );
                    child = child.NextSibling;
                }
                break;
            }

            default:
                break;
            }
        }

        /// <summary>
        /// Must be called by a method about to print any type of content.
        /// If the element was just opened, the opening tag is closed and
        /// will be matched to a closing tag. Returns the current element
        /// state with <c>empty</c> and <c>afterElement</c> set to false.
        /// </summary>
        /// <returns>the current element state</returns>
        /// <exception cref="IOException">if an I/O exception occurs while serializing</exception>
        protected internal virtual ElementState Content()
        {
            ElementState state;

            state = ElementState;
            if ( ! IsDocumentState ) {
                // Need to close CData section first
                if ( state.inCData && ! state.doCData ) {
                    _printer.PrintText( "]]>" );
                    state.inCData = false;
                }
                // If this is the first content in the element,
                // change the state to not-empty and close the
                // opening element tag.
                if ( state.empty ) {
                    _printer.PrintText( '>' );
                    state.empty = false;
                }
                // Except for one content type, all of them
                // are not last element. That one content
                // type will take care of itself.
                state.afterElement = false;
                // Except for one content type, all of them
                // are not last comment. That one content
                // type will take care of itself.
                state.afterComment = false;
            }
            return state;
        }

        /// <summary>
        /// Called to print the text contents in the prevailing element format.
        /// Since this method is capable of printing text as CDATA, it is used
        /// for that purpose as well. White space handling is determined by the
        /// current element state. In addition, the output format can dictate
        /// whether the text is printed as CDATA or unescaped.
        /// </summary>
        /// <param name="text">the text to print</param>
        /// <exception cref="IOException">an I/O exception occurred while serializing</exception>
        protected internal virtual void Characters(string text)
        {
            ElementState state;

            state = Content();
            // Check if text should be print as CDATA section or unescaped
            // based on elements listed in the output format (the element
            // state) or whether we are inside a CDATA section or entity.

            if ( state.inCData || state.doCData ) {
                // Print a CDATA section. The text is not escaped, but ']]>'
                // appearing in the code must be identified and dealt with.
                // The contents of a text node is considered space preserving.
                if ( ! state.inCData ) {
                    _printer.PrintText("<![CDATA[");
                    state.inCData = true;
                }
                int saveIndent = _printer.NextIndent;
                _printer.NextIndent = 0;
                PrintCDATAText( text);
                _printer.NextIndent = saveIndent;

            } else {

                int saveIndent;

                if ( state.preserveSpace ) {
                    // If preserving space then hold of indentation so no
                    // excessive spaces are printed at line breaks, escape
                    // the text content without replacing spaces and print
                    // the text breaking only at line breaks.
                    saveIndent = _printer.NextIndent;
                    _printer.NextIndent = 0;
                    PrintText( text, true, state.unescaped );
                    _printer.NextIndent = saveIndent;
                } else {
                    PrintText( text, false, state.unescaped );
                }
            }
        }

        /// <summary>
        /// Returns the suitable entity reference for this character value,
        /// or null if no such entity exists. Calling this method with <c>'&amp;'</c>
        /// will return <c>"&amp;amp;"</c>.
        /// </summary>
        /// <param name="ch">character value</param>
        /// <returns>Character entity name, or null</returns>
        protected internal abstract string GetEntityRef(int ch);

        /// <summary>
        /// Called to serialize the DOM element. The element is serialized based on
        /// the serializer's method (XML, HTML, XHTML).
        /// </summary>
        /// <param name="elem">the element to serialize</param>
        /// <exception cref="IOException">an I/O exception occurred while serializing</exception>
        protected internal abstract void SerializeElement(Element elem);

        /// <summary>
        /// Serializes comments and processing instructions that appear before
        /// the root element and have not been serialized yet. This method is
        /// called when the root element is serialized and when the document
        /// finishes serializing.
        /// </summary>
        /// <exception cref="IOException">if an I/O error occurred while serializing</exception>
        protected internal virtual void SerializePreRoot()
        {
            if ( _preRoot != null ) {
                for ( int i = _preRootStart ; i < _preRoot.Count ; ++i ) {
                    PrintText( (string) _preRoot[i], true, true );
                    if ( _indenting )
                    _printer.BreakLine();
                }
                _preRoot.Clear();
            }
            _preRootStart = 0;
            _preRootDoctypeIndex = -1;
        }

        /// <summary>
        /// Serializes the comments and processing instructions that appear
        /// before the document type declaration. Whether a document type
        /// declaration is serialized is determined by the <see cref="OutputFormat"/>
        /// and by calls to <see cref="StartDTD"/>.
        /// </summary>
        /// <exception cref="IOException">if an I/O error occurred while serializing</exception>
        protected internal virtual void SerializePreRootBeforeDoctype()
        {
            if ( _preRoot != null ) {
                int end = _preRootDoctypeIndex < 0 ? _preRootStart : _preRootDoctypeIndex;
                for ( int i = _preRootStart ; i < end ; ++i ) {
                    PrintText( (string) _preRoot[i], true, true );
                    if ( _indenting )
                    _printer.BreakLine();
                }
                _preRootStart = end;
            }
        }

        //---------------------------------------------//
        // Text pretty printing and formatting methods //
        //---------------------------------------------//
        /// <summary>Prints the CDATA text to the underlying Printer.</summary>
        /// <param name="text">CDATA value to be printed</param>
        /// <exception cref="IOException">if an I/O error occurs</exception>
        protected internal virtual void PrintCDATAText(string text)
        {
            int length = text.Length;
            char ch;

            for ( int index = 0 ; index <  length; ++index ) {
                ch = text[index];
                if (ch == ']'
                    && index + 2 < length
                    && text[index + 1] == ']'
                    && text[index + 2] == '>') { // check for ']]>'
                    if (fDOMErrorHandler != null) {
                        // REVISIT: this means that if DOM Error handler is not registered we don't report any
                        // fatal errors and might serialize not wellformed document
                        if ((features & DOMSerializerImpl.SPLITCDATA) == 0) {
                            string msg = DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.SERIALIZER_DOMAIN,
                                "EndingCDATA",
                                null);
                            if ((features & DOMSerializerImpl.WELLFORMED) != 0) {
                                // issue fatal error
                                ModifyDOMError(msg, DOMErrorConstants.SEVERITY_FATAL_ERROR, "wf-invalid-character", fCurrentNode);
                                fDOMErrorHandler.HandleError(fDOMError);
                                throw new LSException(LSException.SERIALIZE_ERR, msg);
                            }
                            // issue error
                            ModifyDOMError(msg, DOMErrorConstants.SEVERITY_ERROR, "cdata-section-not-splitted", fCurrentNode);
                            if (!fDOMErrorHandler.HandleError(fDOMError)) {
                                throw new LSException(LSException.SERIALIZE_ERR, msg);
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

                if (!XMLChar.IsValid(ch)) {
                    // check if it is surrogate
                    if (++index <length) {
                        Surrogates(ch, text[index], true);
                    }
                    else {
                        FatalError("The character '"+ch+"' is an invalid XML character");
                    }
                    continue;
                }
                if ( ( ch >= ' ' && _encodingInfo.IsPrintable(ch) && ch != 0x7F ) ||
                     ch == '\n' || ch == '\r' || ch == '\t' ) {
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

        protected internal virtual void Surrogates(int high, int low, bool inContent)
        {
            if (XMLChar.IsHighSurrogate(high)) {
                if (!XMLChar.IsLowSurrogate(low)) {
                    //Invalid XML
                    FatalError("The character '"+(char)low+"' is an invalid XML character");
                }
                else {
                    int supplemental = XMLChar.Supplemental((char)high, (char)low);
                    if (!XMLChar.IsValid(supplemental)) {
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
            } else {
                FatalError("The character '"+(char)high+"' is an invalid XML character");
            }
        }

        /// <summary>
        /// Called to print additional text with whitespace handling.
        /// If spaces are preserved, the text is printed as if by calling
        /// <see cref="PrintText"/> with a call to <see cref="Printer.BreakLine"/>
        /// for each new line. If spaces are not preserved, the text is
        /// broken at space boundaries if longer than the line width;
        /// Multiple spaces are printed as such, but spaces at the beginning
        /// of a line are removed.
        /// </summary>
        /// <param name="chars">the text to print</param>
        /// <param name="start">the start offset</param>
        /// <param name="length">the number of characters</param>
        /// <param name="preserveSpace">space preserving flag</param>
        /// <param name="unescaped">print unescaped</param>
        /// <exception cref="IOException">if an I/O exception occurs while printing</exception>
        protected internal virtual void PrintText(char[] chars, int start, int length, bool preserveSpace, bool unescaped)
        {

            if ( preserveSpace ) {
                // Preserving spaces: the text must print exactly as it is,
                // without breaking when spaces appear in the text and without
                // consolidating spaces. If a line terminator is used, a line
                // break will occur.
                while ( length-- > 0 ) {
                    char ch = chars[ start ];
                    ++start;
                    if ( ch == '\n' || ch == '\r' || unescaped ) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintEscaped( ch );
                    }
                }
            } else {
                // Not preserving spaces: print one part at a time, and
                // use spaces between parts to break them into different
                // lines. Spaces at beginning of line will be stripped
                // by printing mechanism. Line terminator is treated
                // no different than other text part.
                while ( length-- > 0 ) {
                    char ch = chars[ start ];
                    ++start;
                    if ( ch == ' ' || ch == '\f' || ch == '\t' || ch == '\n' || ch == '\r' ) {
                        _printer.PrintSpace();
                    }
                    else if ( unescaped ) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintEscaped( ch );
                    }
                }
            }
        }

        /// <summary>Called to print additional text with whitespace handling.</summary>
        /// <param name="text">the text to print</param>
        /// <param name="preserveSpace">space preserving flag</param>
        /// <param name="unescaped">print unescaped</param>
        /// <exception cref="IOException">if an I/O exception occurs while printing</exception>
        protected internal virtual void PrintText(string text, bool preserveSpace, bool unescaped)
        {
            int index;
            char ch;

            if ( preserveSpace ) {
                // Preserving spaces: the text must print exactly as it is,
                // without breaking when spaces appear in the text and without
                // consolidating spaces. If a line terminator is used, a line
                // break will occur.
                for ( index = 0 ; index < text.Length ; ++index ) {
                    ch = text[index];
                    if ( ch == '\n' || ch == '\r' || unescaped )
                        _printer.PrintText( ch );
                    else
                        PrintEscaped( ch );
                }
            } else {
                // Not preserving spaces: print one part at a time, and
                // use spaces between parts to break them into different
                // lines. Spaces at beginning of line will be stripped
                // by printing mechanism. Line terminator is treated
                // no different than other text part.
                for ( index = 0 ; index < text.Length ; ++index ) {
                    ch = text[index];
                    if ( ch == ' ' || ch == '\f' || ch == '\t' || ch == '\n' || ch == '\r' ) {
                        _printer.PrintSpace();
                    }
                    else if ( unescaped ) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintEscaped( ch );
                    }
                }
            }
        }

        /// <summary>
        /// Print a document type public or system identifier URL.
        /// Encapsulates the URL in double quotes, escapes non-printing
        /// characters and print it equivalent to <see cref="PrintText"/>.
        /// </summary>
        /// <param name="url">The document type url to print</param>
        /// <exception cref="IOException">if an I/O exception occurs while printing</exception>
        protected internal virtual void PrintDoctypeURL(string url)
        {
            int                i;

            _printer.PrintText( '"' );
            for( i = 0 ; i < url.Length ; ++i ) {
                if ( url[i] == '"' ||  url[i] < 0x20 || url[i] > 0x7F ) {
                    _printer.PrintText( '%' );
                    _printer.PrintText( JavaInteger.ToHexString( url[i] ) );
                } else
                    _printer.PrintText( url[i] );
            }
            _printer.PrintText( '"' );
        }

        /// <summary>Prints the char value to the underlying Printer</summary>
        /// <param name="ch">character value</param>
        /// <exception cref="IOException">if an I/O error occurs</exception>
        protected internal virtual void PrintEscaped(int ch)
        {
            string charRef;
            // If there is a suitable entity reference for this
            // character, print it. The list of available entity
            // references is almost but not identical between
            // XML and HTML.
            charRef = GetEntityRef( ch );
            if ( charRef != null ) {
                _printer.PrintText( '&' );
                _printer.PrintText( charRef );
                _printer.PrintText( ';' );
            } else if ( ( ch >= ' ' && _encodingInfo.IsPrintable((char)ch) && ch != 0x7F ) ||
                        ch == '\n' || ch == '\r' || ch == '\t' ) {
                // Non-printable characters are below ASCII space but not tab or line
                // terminator, ASCII delete, or above a certain Unicode threshold.
                if (ch < 0x10000) {
                    _printer.PrintText((char)ch );
                } else {
                    _printer.PrintText((char)(((ch-0x10000)>>10)+0xd800));
                    _printer.PrintText((char)(((ch-0x10000)&0x3ff)+0xdc00));
                }
            } else {
                PrintHex(ch);
            }
        }

        /// <summary>Escapes chars</summary>
        internal void PrintHex(int ch)
        {
            _printer.PrintText( "&#x" );
            _printer.PrintText(JavaInteger.ToHexString(ch));
            _printer.PrintText( ';' );
        }

        /// <summary>
        /// Escapes a string so it may be printed as text content or attribute
        /// value. Non-printable characters are escaped using character references.
        /// Where the format specifies a default entity reference, that reference
        /// is used (e.g. <c>&amp;lt;</c>).
        /// </summary>
        /// <param name="source">The string to escape</param>
        /// <exception cref="IOException">if an I/O exception occurs while printing</exception>
        protected internal virtual void PrintEscaped(string source)
        {
            for ( int i = 0 ; i < source.Length ; ++i ) {
                int ch = source[i];
                if ((ch & 0xfc00) == 0xd800 && i+1 < source.Length) {
                    int lowch = source[i+1];
                    if ((lowch & 0xfc00) == 0xdc00) {
                        ch = 0x10000 + ((ch-0xd800)<<10) + lowch-0xdc00;
                        i++;
                    }
                }
                PrintEscaped(ch);
            }
        }

        //--------------------------------//
        // Element state handling methods //
        //--------------------------------//
        /// <summary>Return the state of the current element.</summary>
        /// <returns>Current element state</returns>
        protected internal virtual ElementState ElementState
        {
            get
            {
                return _elementStates[ _elementStateCount ];
            }
        }

        /// <summary>
        /// Enter a new element state for the specified element.
        /// Tag name and space preserving is specified, element
        /// state is initially empty.
        /// </summary>
        /// <param name="namespaceURI">the namespace URI of the <c>ElementState</c></param>
        /// <param name="localName">the local name of the <c>ElementState</c></param>
        /// <param name="rawName">the raw name of the <c>ElementState</c></param>
        /// <param name="preserveSpace">space preserving flag</param>
        /// <returns>the current element state, or <c>null</c></returns>
        protected internal virtual ElementState EnterElementState(string namespaceURI, string localName, string rawName, bool preserveSpace)
        {
            ElementState state;

            if ( _elementStateCount + 1 == _elementStates.Length ) {
                ElementState[] newStates;

                // Need to create a larger array of states. This does not happen
                // often, unless the document is really deep.
                newStates = new ElementState[ _elementStates.Length + 10 ];
                for ( int i = 0 ; i < _elementStates.Length ; ++i )
                    newStates[ i ] = _elementStates[ i ];
                for ( int i = _elementStates.Length ; i < newStates.Length ; ++i )
                    newStates[ i ] = new ElementState();
                _elementStates = newStates;
            }

            ++_elementStateCount;
            state = _elementStates[ _elementStateCount ];
            state.namespaceURI = namespaceURI;
            state.localName = localName;
            state.rawName = rawName;
            state.preserveSpace = preserveSpace;
            state.empty = true;
            state.afterElement = false;
            state.afterComment = false;
            state.doCData = state.inCData = false;
            state.unescaped = false;
            state.prefixes = _prefixes;

            _prefixes = null;
            return state;
        }

        /// <summary>
        /// Leave the current element state and return to the
        /// state of the parent element. If this was the root
        /// element, return to the state of the document.
        /// </summary>
        /// <returns>Previous element state</returns>
        protected internal virtual ElementState LeaveElementState()
        {
            if ( _elementStateCount > 0 ) {
                /*Corrected by David Blondeau (blondeau@intalio.com)*/
                _prefixes = null;
                //_prefixes = _elementStates[ _elementStateCount ].prefixes;
                -- _elementStateCount;
                return _elementStates[ _elementStateCount ];
            }
            string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN, "Internal", null);
            throw new InvalidOperationException(msg);
        }

        /// <summary>
        /// Returns true if in the state of the document.
        /// Returns true before entering any element and after
        /// leaving the root element.
        /// </summary>
        /// <returns>True if in the state of the document</returns>
        protected internal virtual bool IsDocumentState
        {
            get
            {
                return _elementStateCount == 0;
            }
        }

        /// <summary>Clears document state. *</summary>
        internal void ClearDocumentState()
        {
            _elementStateCount = 0;
        }

        /// <summary>
        /// Returns the namespace prefix for the specified URI.
        /// If the URI has been mapped to a prefix, returns the
        /// prefix, otherwise returns null.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI</param>
        /// <returns>The namespace prefix if known, or <c>null</c></returns>
        protected internal virtual string GetPrefix(string namespaceURI)
        {
            string    prefix;

            if ( _prefixes != null ) {
                prefix = GetPrefix( _prefixes, namespaceURI );
                if ( prefix != null )
                    return prefix;
            }
            if ( _elementStateCount == 0 ) {
                return null;
            }
            for ( int i = _elementStateCount ; i > 0 ; --i ) {
                if ( _elementStates[ i ].prefixes != null ) {
                    prefix = GetPrefix( _elementStates[ i ].prefixes, namespaceURI );
                    if ( prefix != null )
                        return prefix;
                }
            }
            return null;
        }

        /// <summary>Returns a nonempty prefix for a namespaced SAX attribute, declaring one if needed.</summary>
        internal string GetAttributePrefix(string namespaceURI)
        {
            if (NamespaceContextConstants.XML_URI.Equals(namespaceURI, StringComparison.Ordinal)) {
                return "xml";
            }

            HashSet<string> seen = new HashSet<string>();
            for (int i = _elementStateCount + 1; i > 0; i--) {
                Hashtable prefixes = i > _elementStateCount ? _prefixes : _elementStates[i].prefixes;
                if (prefixes != null) {
                    Enumeration keys = prefixes.Keys.ToEnumeration();
                    while (keys.HasMoreElements()) {
                        string prefix1 = (string) keys.NextElement();
                        if (!prefix1.JavaIsEmpty() && seen.Add(prefix1) && namespaceURI.Equals(prefixes[prefix1])) {
                            return prefix1;
                        }
                    }
                }
            }

            int index = 1;
            string prefix;
            do {
                prefix = "NS" + index++;
            } while (seen.Contains(prefix));
            StartPrefixMapping(prefix, namespaceURI);
            return prefix;
        }

        /// <summary>Finds a prefix bound to the specified namespace URI.</summary>
        /// <param name="prefixes">association between namespace prefixes (keys) and URIs (values)</param>
        /// <param name="namespaceURI">ahe namespace URI</param>
        /// <returns>the namespace prefix if known, or <c>null</c></returns>
        private string GetPrefix(IDictionary prefixes, string namespaceURI)
        {
            Enumeration keys = prefixes.Keys.ToEnumeration();
            while (keys.HasMoreElements()) {
                string prefix = (string) keys.NextElement();
                if (namespaceURI.Equals(prefixes[prefix])) {
                    return prefix;
                }
            }
            return null;
        }

        /// <summary>The method modifies global DOM error object.</summary>
        /// <param name="message">string describing the error that occurred</param>
        /// <param name="severity">the severity of the error, either <see cref="DOMError.SEVERITY_WARNING"/>, <see cref="DOMError.SEVERITY_ERROR"/>, or <see cref="DOMError.SEVERITY_FATAL_ERROR"/></param>
        /// <param name="type">a string representing the error type or <c>null</c> if not required</param>
        /// <param name="node">the node to use as related data in the <see cref="DOMLocatorImpl"/></param>
        /// <returns>the serializer's DOMError with the new values assigned</returns>
        protected internal virtual DOMError ModifyDOMError(string message, short severity, string type, Node node)
        {
            fDOMError.Reset();
            fDOMError.fMessage = message;
            fDOMError.fType = type;
            fDOMError.fSeverity = severity;
            fDOMError.fLocator = new DOMLocatorImpl(-1, -1, -1, node, null);
            return fDOMError;
        }

        /// <summary>Should be called by subclasses of BaseMarkupSerializer when a fatal problem occurs.</summary>
        /// <param name="message">the text to describe the problem</param>
        /// <exception cref="IOException">if no <see cref="DOMErrorHandler"/> is configured</exception>
        protected internal virtual void FatalError(string message)
        {
            if (fDOMErrorHandler != null) {
                ModifyDOMError(message, DOMErrorConstants.SEVERITY_FATAL_ERROR, null, fCurrentNode);
                fDOMErrorHandler.HandleError(fDOMError);
            }
            else {
                throw new IOException(message);
            }
        }

        /// <summary>
        /// DOM level 3:
        /// Check a node to determine if it contains unbound namespace prefixes.
        /// </summary>
        /// <param name="node">the node to check for unbound namespace prefixes</param>
        /// <exception cref="IOException">thrown on i/o error</exception>
        protected internal virtual void CheckUnboundNamespacePrefixedNode(Node node)
        {
        }

        // PORT: DocumentHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void EndElement(string name);

        // PORT: DocumentHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void StartElement(string name, AttributeList atts);

        // PORT: ContentHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void EndElement(string uri, string localName, string qName);

        // PORT: ContentHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void StartElement(string uri, string localName, string qName, Attributes atts);
    }
}
