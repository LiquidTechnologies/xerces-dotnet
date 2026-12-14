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
// (org/apache/xml/serialize/XMLSerializer.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using NamespaceSupport = LiquidTechnologies.Xerces.Util.NamespaceSupport;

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
    public class XMLSerializer : BaseMarkupSerializer
    {
        //
        // constants
        //
        protected internal static readonly bool DEBUG = false;

        //
        // data
        //
        
        //
        // DOM Level 3 implementation: variables intialized in DOMSerializerImpl
        //
        /// <summary>stores namespaces in scope</summary>
        protected internal NamespaceSupport fNSBinder;

        /// <summary>stores all namespace bindings on the current element</summary>
        protected internal NamespaceSupport fLocalNSBinder;

        /// <summary>symbol table for serialization</summary>
        protected internal SymbolTable fSymbolTable;

        protected internal const string PREFIX = "NS";

        /// <summary>
        /// Controls whether namespace fixup should be performed during
        /// the serialization.
        /// NOTE: if this field is set to true the following
        /// fields need to be initialized: fNSBinder, fLocalNSBinder, fSymbolTable,
        /// XMLSymbols.EMPTY_STRING, fXmlSymbol, fXmlnsSymbol
        /// </summary>
        protected internal bool fNamespaces = false;

        /// <summary>Controls whether namespace prefixes will be printed out during serialization</summary>
        protected internal bool fNamespacePrefixes = true;

        private bool fPreserveSpace;

        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        public XMLSerializer() : base(new OutputFormat( Method.XML, null, false ))
        {
        }

        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        /// <param name="format">the output format to use, null for the default</param>
        public XMLSerializer(OutputFormat format) : base(format != null ? format : new OutputFormat( Method.XML, null, false ))
        {

            _format.Method = Method.XML;
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified writer
        /// using the specified output format. If <c>format</c> is null,
        /// will use a default output format.
        /// </summary>
        /// <param name="writer">the writer to use</param>
        /// <param name="format">the output format to use, null for the default</param>
        public XMLSerializer(TextWriter writer, OutputFormat format) : base(format != null ? format : new OutputFormat( Method.XML, null, false ))
        {

            _format.Method = Method.XML;
            SetOutputCharStream( writer );
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified output
        /// stream using the specified output format. If <c>format</c>
        /// is null, will use a default output format.
        /// </summary>
        /// <param name="output">the output stream to use</param>
        /// <param name="format">the output format to use, null for the default</param>
        public XMLSerializer(Stream output, OutputFormat format) : base(format != null ? format : new OutputFormat( Method.XML, null, false ))
        {

            _format.Method = Method.XML;
            SetOutputByteStream( output );
        }

        /// <summary>Sets the output format for this serializer.</summary>
        /// <param name="format">the output format to use, null for the default</param>
        public override void SetOutputFormat(OutputFormat format)
        {
            base.SetOutputFormat( format != null ? format : new OutputFormat( Method.XML, null, false ) );
        }

        /// <summary>This method turns on namespace fixup algorithm during DOM serialization.</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSSerializer"/>
        /// <param name="namespaces">set to true to enable namespace fixup algorithm</param>
        public virtual void SetNamespaces(bool namespaces)
        {
            fNamespaces = namespaces;
            if (fNSBinder == null) {
                fNSBinder = new NamespaceSupport();
                fLocalNSBinder = new NamespaceSupport();
                fSymbolTable = new SymbolTable();
            }
        }

        //-----------------------------------------//
        // SAX content handler serializing methods //
        //-----------------------------------------//
        public override void StartElement(string namespaceURI, string localName, string rawName, Attributes attrs)
        {
            int          i;
            bool      preserveSpace;
            ElementState state;
            string       name;
            string       value;

            if (DEBUG) {
                Console.Out.WriteLine("==>startElement("+namespaceURI+","+localName+
                                   ","+rawName+")");
            }

            try {
                if (_printer == null) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN, "NoWriterSupplied", null);
                    throw new InvalidOperationException(msg);
                }

                state = ElementState;
                if (IsDocumentState) {
                    // If this is the root element handle it differently.
                    // If the first root element in the document, serialize
                    // the document's DOCTYPE. Space preserving defaults
                    // to that of the output format.
                    if (! _started)
                        StartDocument( ( localName == null || localName.Length == 0 ) ? rawName : localName );
                } else {
                    // For any other element, if first in parent, then
                    // close parent's opening tag and use the parnet's
                    // space preserving.
                    if (state.empty)
                        _printer.PrintText( '>' );
                    // Must leave CData section first
                    if (state.inCData) {
                        _printer.PrintText( "]]>" );
                        state.inCData = false;
                    }
                    // Indent this element on a new line if the first
                    // content of the parent element or immediately
                    // following an element or a comment
                    if (_indenting && ! state.preserveSpace &&
                        ( state.empty || state.afterElement || state.afterComment))
                        _printer.BreakLine();
                }
                preserveSpace = state.preserveSpace;

                //We remove the namespaces from the attributes list so that they will
                //be in _prefixes
                attrs = ExtractNamespaces(attrs);

                // Do not change the current element state yet.
                // This only happens in endElement().
                if (rawName == null || rawName.Length == 0) {
                    if (localName == null) {
                        string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN, "NoName", null);
                        throw new SAXException(msg);
                    }
                    if (namespaceURI != null && ! namespaceURI.Equals( "" , StringComparison.Ordinal)) {
                        string prefix;
                        prefix = GetPrefix( namespaceURI );
                        if (prefix != null && prefix.Length > 0) {
                            rawName = prefix + ":" + localName;
                        }
                        else {
                            rawName = localName;
                        }
                    }
                    else {
                        rawName = localName;
                    }
                }

                _printer.PrintText( '<' );
                _printer.PrintText( rawName );
                _printer.Indent();

                // For each attribute print it's name and value as one part,
                // separated with a space so the element can be broken on
                // multiple lines.
                if (attrs != null) {
                    for (i = 0 ; i < attrs.Length ; ++i) {
                        _printer.PrintSpace();

                        name = attrs.GetQName( i );
                        if (name != null && name.Length == 0) {
                            name = attrs.GetLocalName( i );
                            string attrURI = attrs.GetURI( i );
                            if (attrURI != null && attrURI.Length != 0)
                                name = GetAttributePrefix(attrURI) + ":" + name;
                        }

                        value = attrs.GetValue( i );
                        if (value == null)
                            value = "";
                        _printer.PrintText( name );
                        _printer.PrintText( "=\"" );
                        PrintEscaped( value );
                        _printer.PrintText( '"' );

                        // If the attribute xml:space exists, determine whether
                        // to preserve spaces in this and child nodes based on
                        // its value.
                        if (name.Equals( "xml:space" , StringComparison.Ordinal)) {
                            if (value.Equals( "preserve" , StringComparison.Ordinal))
                                preserveSpace = true;
                            else
                                preserveSpace = _format.PreserveSpace;
                        }
                    }
                }

                if (_prefixes != null) {
                    Iterator entries = _prefixes.ToIterator();
                    while (entries.HasNext()) {
                        _printer.PrintSpace();
                        DictionaryEntry entry = (DictionaryEntry) entries.Next();
                        name = (string) entry.Key;
                        value = (string) entry.Value;
                        if (name.Length == 0) {
                            _printer.PrintText( "xmlns=\"" );
                            PrintEscaped( value );
                            _printer.PrintText( '"' );
                        }
                        else {
                            _printer.PrintText( "xmlns:" );
                            _printer.PrintText( name );
                            _printer.PrintText( "=\"" );
                            PrintEscaped( value );
                            _printer.PrintText( '"' );
                        }
                    }
                }

                // Now it's time to enter a new element state
                // with the tag name and space preserving.
                // We still do not change the curent element state.
                state = EnterElementState( namespaceURI, localName, rawName, preserveSpace );
                name = ( localName == null || localName.Length == 0 ) ? rawName : namespaceURI + "^" + localName;
                state.doCData = _format.IsCDataElement( name );
                state.unescaped = _format.IsNonEscapingElement( name );
            } catch (IOException except) {
                throw new SAXException( except );
            }
        }

        public override void EndElement(string namespaceURI, string localName, string rawName)
        {
            try {
                EndElementIO( namespaceURI, localName, rawName );
            } catch (IOException except) {
                throw new SAXException( except );
            }
        }

        public virtual void EndElementIO(string namespaceURI, string localName, string rawName)
        {
            ElementState state;
            if (DEBUG) {
                Console.Out.WriteLine("==>endElement: " +rawName);
            }
            // Works much like content() with additions for closing
            // an element. Note the different checks for the closed
            // element's state and the parent element's state.
            _printer.Unindent();
            state = ElementState;
            if (state.empty) {
                _printer.PrintText( "/>" );
            } else {
                // Must leave CData section first
                if (state.inCData)
                    _printer.PrintText( "]]>" );
                // This element is not empty and that last content was
                // another element, so print a line break before that
                // last element and this element's closing tag.
                if (_indenting && ! state.preserveSpace && (state.afterElement || state.afterComment))
                    _printer.BreakLine();
                _printer.PrintText( "</" );
                _printer.PrintText( state.rawName );
                _printer.PrintText( '>' );
            }
            // Leave the element state and update that of the parent
            // (if we're not root) to not empty and after element.
            state = LeaveElementState();
            state.afterElement = true;
            state.afterComment = false;
            state.empty = false;
            if (IsDocumentState)
                _printer.Flush();
        }

        //------------------------------------------//
        // SAX document handler serializing methods //
        //------------------------------------------//
        public override void StartElement(string tagName, AttributeList attrs)
        {
            int          i;
            bool      preserveSpace;
            ElementState state;
            string       name;
            string       value;


            if (DEBUG) {
                Console.Out.WriteLine("==>startElement("+tagName+")");
            }

            try {
                if (_printer == null) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.SERIALIZER_DOMAIN, "NoWriterSupplied", null);
                    throw new InvalidOperationException(msg);
                }

                state = ElementState;
                if (IsDocumentState) {
                    // If this is the root element handle it differently.
                    // If the first root element in the document, serialize
                    // the document's DOCTYPE. Space preserving defaults
                    // to that of the output format.
                    if (! _started)
                        StartDocument( tagName );
                } else {
                    // For any other element, if first in parent, then
                    // close parent's opening tag and use the parnet's
                    // space preserving.
                    if (state.empty)
                        _printer.PrintText( '>' );
                    // Must leave CData section first
                    if (state.inCData) {
                        _printer.PrintText( "]]>" );
                        state.inCData = false;
                    }
                    // Indent this element on a new line if the first
                    // content of the parent element or immediately
                    // following an element.
                    if (_indenting && ! state.preserveSpace &&
                        ( state.empty || state.afterElement || state.afterComment))
                        _printer.BreakLine();
                }
                preserveSpace = state.preserveSpace;

                // Do not change the current element state yet.
                // This only happens in endElement().

                _printer.PrintText( '<' );
                _printer.PrintText( tagName );
                _printer.Indent();

                // For each attribute print it's name and value as one part,
                // separated with a space so the element can be broken on
                // multiple lines.
                if (attrs != null) {
                    for (i = 0 ; i < attrs.Length ; ++i) {
                        _printer.PrintSpace();
                        name = attrs.GetName( i );
                        value = attrs.GetValue( i );
                        if (value != null) {
                            _printer.PrintText( name );
                            _printer.PrintText( "=\"" );
                            PrintEscaped( value );
                            _printer.PrintText( '"' );
                        }

                        // If the attribute xml:space exists, determine whether
                        // to preserve spaces in this and child nodes based on
                        // its value.
                        if (name.Equals( "xml:space" , StringComparison.Ordinal)) {
                            if (value.Equals( "preserve" , StringComparison.Ordinal))
                                preserveSpace = true;
                            else
                                preserveSpace = _format.PreserveSpace;
                        }
                    }
                }
                // Now it's time to enter a new element state
                // with the tag name and space preserving.
                // We still do not change the curent element state.
                state = EnterElementState( null, null, tagName, preserveSpace );
                state.doCData = _format.IsCDataElement( tagName );
                state.unescaped = _format.IsNonEscapingElement( tagName );
            } catch (IOException except) {
                throw new SAXException( except );
            }
        }

        public override void EndElement(string tagName)
        {
            EndElement( null, null, tagName );
        }

        //------------------------------------------//
        // Generic node serializing methods methods //
        //------------------------------------------//
        /// <summary>
        /// Called to serialize the document's DOCTYPE by the root element.
        /// The document type declaration must name the root element,
        /// but the root element is only known when that element is serialized,
        /// and not at the start of the document.
        ///
        /// This method will check if it has not been called before (<see cref="_started"/>),
        /// will serialize the document type declaration, and will serialize all
        /// pre-root comments and PIs that were accumulated in the document
        /// (see <see cref="SerializePreRoot"/>). Pre-root will be serialized even if
        /// this is not the first root element of the document.
        ///
        /// </summary>
        /// <param name="rootTagName">the tag name of the root tag</param>
        /// <exception cref="IOException">if an I/O exception occurs while serializing</exception>
        protected internal virtual void StartDocument(string rootTagName)
        {
            int    i;
            string dtd;

            dtd = _printer.LeaveDTD();
            if (! _started) {

                if (! _format.OmitXMLDeclaration) {
                    StringBuilder    buffer;

                    // Serialize the document declaration appreaing at the head
                    // of very XML document (unless asked not to).
                    buffer = new StringBuilder( "<?xml version=\"" );
                    if (_format.Version != null)
                        buffer.Append( _format.Version );
                    else
                        buffer.Append( "1.0" );
                    buffer.Append( '"' );
                    string format_encoding =  _format.Encoding;
                    if (format_encoding != null) {
                        buffer.Append( " encoding=\"" );
                        buffer.Append( format_encoding );
                        buffer.Append( '"' );
                    }
                    if (_format.Standalone && _docTypeSystemId == null &&
                        _docTypePublicId == null)
                        buffer.Append( " standalone=\"yes\"" );
                    buffer.Append( "?>" );
                    _printer.PrintText( buffer );
                    _printer.BreakLine();
                }

                SerializePreRootBeforeDoctype();

                if (! _format.OmitDocumentType) {
                    if (_docTypeSystemId != null) {
                        // System identifier must be specified to print DOCTYPE.
                        // If public identifier is specified print 'PUBLIC
                        // <public> <system>', if not, print 'SYSTEM <system>'.
                        _printer.PrintText( "<!DOCTYPE " );
                        _printer.PrintText( rootTagName );
                        if (_docTypePublicId != null) {
                            _printer.PrintText( " PUBLIC " );
                            PrintDoctypeURL( _docTypePublicId );
                            if (_indenting) {
                                _printer.BreakLine();
                                for (i = 0 ; i < 18 + rootTagName.Length ; ++i)
                                    _printer.PrintText( " " );
                            } else
                                _printer.PrintText( " " );
                            PrintDoctypeURL( _docTypeSystemId );
                        } else {
                            _printer.PrintText( " SYSTEM " );
                            PrintDoctypeURL( _docTypeSystemId );
                        }

                        // If we accumulated any DTD contents while printing.
                        // this would be the place to print it.
                        if (dtd != null && dtd.Length > 0) {
                            _printer.PrintText( " [" );
                            PrintText( dtd, true, true );
                            _printer.PrintText( ']' );
                        }

                        _printer.PrintText( ">" );
                        _printer.BreakLine();
                    } else if (_hasDocumentType || (dtd != null && dtd.Length > 0)) {
                        _printer.PrintText( "<!DOCTYPE " );
                        _printer.PrintText( rootTagName );
                        if (dtd != null && dtd.Length > 0) {
                            _printer.PrintText( " [" );
                            PrintText( dtd, true, true );
                            _printer.PrintText( "]" );
                        }
                        _printer.PrintText( ">" );
                        _printer.BreakLine();
                    }
                }
            }
            _started = true;
            // Always serialize these, even if not te first root element.
            SerializePreRoot();
        }

        /// <summary>
        /// Called to serialize a DOM element. Equivalent to calling <see cref="StartElement"/>, <see cref="EndElement"/> and serializing everything
        /// in between, but better optimized.
        /// </summary>
        /// <param name="elem">the element to serialize</param>
        /// <exception cref="IOException">if an I/O error occurred while serializing</exception>
        protected internal override void SerializeElement(Element elem)
        {
            Attr         attr;
            NamedNodeMap attrMap;
            int          i;
            Node         child;
            ElementState state;
            string       name;
            string       value;
            string       tagName;

            string prefix, localUri;
            string uri;
            if (fNamespaces) {
                // local binder stores namespace declaration
                // that has been printed out during namespace fixup of
                // the current element
                fLocalNSBinder.Reset();

                // add new namespace context
                fNSBinder.PushContext();
            }

            if (DEBUG) {
                Console.Out.WriteLine("==>startElement: " +elem.NodeName +" ns="+elem.NamespaceURI);
            }
            tagName = elem.TagName;
            state = ElementState;
            if (IsDocumentState) {
                // If this is the root element handle it differently.
                // If the first root element in the document, serialize
                // the document's DOCTYPE. Space preserving defaults
                // to that of the output format.

                if (! _started) {
                    StartDocument( tagName);
                }
            } else {
                // For any other element, if first in parent, then
                // close parent's opening tag and use the parent's
                // space preserving.
                if (state.empty)
                    _printer.PrintText( '>' );
                // Must leave CData section first
                if (state.inCData) {
                    _printer.PrintText( "]]>" );
                    state.inCData = false;
                }
                // Indent this element on a new line if the first
                // content of the parent element or immediately
                // following an element.
                if (_indenting && ! state.preserveSpace &&
                    ( state.empty || state.afterElement || state.afterComment))
                    _printer.BreakLine();
            }

            // Do not change the current element state yet.
            // This only happens in endElement().
            fPreserveSpace = state.preserveSpace;


            int length = 0;
            attrMap = null;
            // retrieve attributes
            if (elem.HasAttributes()) {
                attrMap = elem.Attributes;
                length = attrMap.Length;
            }

            if (!fNamespaces) { // no namespace fixup should be performed

                // serialize element name
                _printer.PrintText( '<' );
                _printer.PrintText( tagName );
                _printer.Indent();

                // For each attribute print it's name and value as one part,
                // separated with a space so the element can be broken on
                // multiple lines.
                for ( i = 0 ; i < length ; ++i ) {
                    attr = (Attr) attrMap.Item( i );
                    name = attr.Name;
                    value = attr.Value;
                    if ( value == null )
                        value = "";
                    PrintAttribute(name, value, attr.Specified, attr);
                }
            } else { // do namespace fixup

                // REVISIT: some optimization could probably be done to avoid traversing
                //          attributes twice.
                //

                // ---------------------------------------
                // record all valid namespace declarations
                // before attempting to fix element's namespace
                // ---------------------------------------

                for (i = 0;i < length;i++) {

                    attr = (Attr) attrMap.Item( i );
                    uri = attr.NamespaceURI;
                    // check if attribute is a namespace decl
                    if (uri != null && uri.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)) {

                        value = attr.NodeValue;
                        if (value == null) {
                            value=XMLSymbols.EMPTY_STRING;
                        }

                        if (value.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)) {
                            if (fDOMErrorHandler != null) {
                                string msg = DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.XML_DOMAIN,"CantBindXMLNS",null );
                                ModifyDOMError(msg,  DOMErrorConstants.SEVERITY_ERROR, null, attr);
                                bool continueProcess = fDOMErrorHandler.HandleError(fDOMError);
                                if (!continueProcess) {
                                    // stop the namespace fixup and validation
                                    throw new Exception(
                                        DOMMessageFormatter.FormatMessage(
                                        DOMMessageFormatter.SERIALIZER_DOMAIN,
                                        "SerializationStopped", null));
                                }
                            }
                        } else {
                            prefix = attr.Prefix;
                            prefix = (prefix == null ||
                                      prefix.Length == 0) ? XMLSymbols.EMPTY_STRING :fSymbolTable.AddSymbol(prefix);
                            string localpart = fSymbolTable.AddSymbol( attr.LocalName);
                            if (prefix == XMLSymbols.PREFIX_XMLNS) { //xmlns:prefix
                                value = fSymbolTable.AddSymbol(value);
                                // record valid decl
                                if (value.Length != 0) {
                                    fNSBinder.DeclarePrefix(localpart, value);
                                } else {
                                    // REVISIT: issue error on invalid declarations
                                    //          xmlns:foo = ""
                                }
                                continue;
                            }
                            // xmlns --- empty prefix is always bound ("" or some string)
                            value = fSymbolTable.AddSymbol(value);
                            fNSBinder.DeclarePrefix(XMLSymbols.EMPTY_STRING, value);
                            continue;
                        }  // end-else: valid declaration
                    } // end-if: namespace declaration
                }  // end-for

                //-----------------------
                // get element uri/prefix
                //-----------------------
                uri = elem.NamespaceURI;
                prefix = elem.Prefix;

                //----------------------
                // output element name
                //----------------------
                // REVISIT: this could be removed if we always convert empty string to null
                //          for the namespaces.
                if ((uri !=null && prefix !=null ) && uri.Length == 0 && prefix.Length!=0) {
                    // uri is an empty string and element has some prefix
                    // the namespace alg later will fix up the namespace attributes
                    // remove element prefix
                    prefix = null;
                    _printer.PrintText( '<' );
                    _printer.PrintText( elem.LocalName );
                    _printer.Indent();
                } else {
                    _printer.PrintText( '<' );
                    _printer.PrintText( tagName );
                    _printer.Indent();
                }


                // ---------------------------------------------------------
                // Fix up namespaces for element: per DOM L3
                // Need to consider the following cases:
                //
                // case 1: <foo:elem xmlns:ns1="myURI" xmlns="default"/>
                // Assume "foo", "ns1" are declared on the parent. We should not miss
                // redeclaration for both "ns1" and default namespace. To solve this
                // we add a local binder that stores declaration only for current element.
                // This way we avoid outputing duplicate declarations for the same element
                // as well as we are not omitting redeclarations.
                //
                // case 2: <elem xmlns="" xmlns="default"/>
                // We need to bind default namespace to empty string, to be able to
                // omit duplicate declarations for the same element
                //
                // case 3: <xsl:stylesheet xmlns:xsl="http://xsl">
                // We create another element body bound to the "http://xsl" namespace
                // as well as namespace attribute rebounding xsl to another namespace.
                // <xsl:body xmlns:xsl="http://another">
                // Need to make sure that the new namespace decl value is changed to
                // "http://xsl"
                //
                // ---------------------------------------------------------
                // check if prefix/namespace is correct for current element
                // ---------------------------------------------------------


                if (uri != null) {  // Element has a namespace
                    uri = fSymbolTable.AddSymbol(uri);
                    prefix = (prefix == null ||
                              prefix.Length == 0) ? XMLSymbols.EMPTY_STRING :fSymbolTable.AddSymbol(prefix);
                    if (fNSBinder.GetURI(prefix) == uri) {
                        // The xmlns:prefix=namespace or xmlns="default" was declared at parent.
                        // The binder always stores mapping of empty prefix to "".
                        // (NOTE: local binder does not store this kind of binding!)
                        // Thus the case where element was declared with uri="" (with or without a prefix)
                        // will be covered here.

                    } else {
                        // the prefix is either undeclared
                        // or
                        // conflict: the prefix is bound to another URI
                        if (fNamespacePrefixes) {
                            PrintNamespaceAttr(prefix, uri);
                        }
                        fLocalNSBinder.DeclarePrefix(prefix, uri);
                        fNSBinder.DeclarePrefix(prefix, uri);
                    }
                } else { // Element has no namespace
                    if (elem.LocalName == null) {
                        //  DOM Level 1 node!
                        if (fDOMErrorHandler != null) {
                            string msg = DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN, "NullLocalElementName",
                                new object[]{elem.NodeName});
                            ModifyDOMError(msg,DOMErrorConstants.SEVERITY_ERROR, null, elem);
                            bool continueProcess = fDOMErrorHandler.HandleError(fDOMError);
                            // REVISIT: should we terminate upon request?
                            if (!continueProcess) {
                               throw new Exception(
                                   DOMMessageFormatter.FormatMessage(
                                   DOMMessageFormatter.SERIALIZER_DOMAIN,
                                   "SerializationStopped", null));
                            }
                        }
                    } else { // uri=null and no colon (DOM L2 node)
                        uri = fNSBinder.GetURI(XMLSymbols.EMPTY_STRING);

                        if (uri !=null && uri.Length > 0) {
                            // there is a default namespace decl that is bound to
                            // non-zero length uri, output xmlns=""
                            if (fNamespacePrefixes) {
                                PrintNamespaceAttr(XMLSymbols.EMPTY_STRING, XMLSymbols.EMPTY_STRING);
                            }
                            fLocalNSBinder.DeclarePrefix(XMLSymbols.EMPTY_STRING, XMLSymbols.EMPTY_STRING);
                            fNSBinder.DeclarePrefix(XMLSymbols.EMPTY_STRING, XMLSymbols.EMPTY_STRING);
                        }
                    }
                }


                // -----------------------------------------
                // Fix up namespaces for attributes: per DOM L3
                // check if prefix/namespace is correct the attributes
                // -----------------------------------------

                for (i = 0; i < length; i++) {

                    attr = (Attr) attrMap.Item( i );
                    value = attr.Value;
                    name = attr.NodeName;

                    uri = attr.NamespaceURI;

                    // Fix attribute that was declared with a prefix and namespace=""
                    if (uri !=null && uri.Length == 0) {
                        uri=null;
                        // we must remove prefix for this attribute
                        name=attr.LocalName;
                    }

                    if (DEBUG) {
                        Console.Out.WriteLine("==>process attribute: "+attr.NodeName);
                    }
                    // make sure that value is never null.
                    if (value == null) {
                        value=XMLSymbols.EMPTY_STRING;
                    }

                    if (uri != null) {  // attribute has namespace !=null
                        prefix = attr.Prefix;
                        prefix = prefix == null ? XMLSymbols.EMPTY_STRING :fSymbolTable.AddSymbol(prefix);
                        string localpart = fSymbolTable.AddSymbol( attr.LocalName);



                        // ---------------------------------------------------
                        // print namespace declarations namespace declarations
                        // ---------------------------------------------------
                        if (uri != null && uri.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)) {
                            // check if we need to output this declaration
                            prefix = attr.Prefix;
                            prefix = (prefix == null ||
                                      prefix.Length == 0) ? XMLSymbols.EMPTY_STRING : fSymbolTable.AddSymbol(prefix);
                            localpart = fSymbolTable.AddSymbol( attr.LocalName);
                            if (prefix == XMLSymbols.PREFIX_XMLNS) { //xmlns:prefix
                                localUri = fLocalNSBinder.GetURI(localpart);  // local prefix mapping
                                value = fSymbolTable.AddSymbol(value);
                                if (value.Length != 0 ) {
                                    if (localUri == null) {
                                        // declaration was not printed while fixing element namespace binding

                                        // If the DOM Level 3 namespace-prefixes feature is set to false
                                        // do not print xmlns attributes
                                        if (fNamespacePrefixes) {
                                            PrintNamespaceAttr(localpart, value);
                                        }

                                        // case 4: <elem xmlns:xx="foo" xx:attr=""/>
                                        // where attribute is bound to "bar".
                                        // If the xmlns:xx is output here first, later we should not
                                        // redeclare "xx" prefix. Instead we would pick up different prefix
                                        // for the attribute.
                                        // final: <elem xmlns:xx="foo" NS1:attr="" xmlns:NS1="bar"/>
                                        fLocalNSBinder.DeclarePrefix(localpart, value);
                                    }
                                } else {
                                    // REVISIT: issue error on invalid declarations
                                    //          xmlns:foo = ""
                                }
                                continue;
                            }
                            // xmlns --- empty prefix is always bound ("" or some string)
                            uri = fNSBinder.GetURI(XMLSymbols.EMPTY_STRING);
                            localUri= fLocalNSBinder.GetURI(XMLSymbols.EMPTY_STRING);
                            value = fSymbolTable.AddSymbol(value);
                            if (localUri == null ) {
                                // declaration was not printed while fixing element namespace binding
                                if (fNamespacePrefixes) {
                                    PrintNamespaceAttr(XMLSymbols.EMPTY_STRING, value);
                                }
                                // case 4 does not apply here since attributes can't use
                                // default namespace
                            }
                            continue;

                        }
                        uri = fSymbolTable.AddSymbol(uri);

                        // find if for this prefix a URI was already declared
                        string declaredURI =  fNSBinder.GetURI(prefix);

                        if (prefix == XMLSymbols.EMPTY_STRING || declaredURI != uri) {
                            // attribute has no prefix (default namespace decl does not apply to attributes)
                            // OR
                            // attribute prefix is not declared
                            // OR
                            // conflict: attr URI does not match the prefix in scope

                            name  = attr.NodeName;
                            // Find if any prefix for attributes namespace URI is available
                            // in the scope
                            string declaredPrefix = fNSBinder.GetPrefix(uri);

                            if (declaredPrefix !=null && declaredPrefix !=XMLSymbols.EMPTY_STRING) {
                                // use the prefix that was found
                                prefix = declaredPrefix;
                                name=prefix+":"+localpart;
                            } else {
                                if (DEBUG) {
                                    Console.Out.WriteLine("==> cound not find prefix for the attribute: " +prefix);
                                }

                                if (prefix != XMLSymbols.EMPTY_STRING && fLocalNSBinder.GetURI(prefix) == null) {
                                    // the current prefix is not null and it has no in scope declaration

                                    // use this prefix
                                } else {
                                    // find a prefix following the pattern "NS" +index (starting at 1)
                                    // make sure this prefix is not declared in the current scope.
                                    int counter = 1;
                                    prefix = fSymbolTable.AddSymbol(PREFIX + counter++);
                                    while (fLocalNSBinder.GetURI(prefix)!=null) {
                                        prefix = fSymbolTable.AddSymbol(PREFIX +counter++);
                                    }
                                    name=prefix+":"+localpart;
                                }
                                // add declaration for the new prefix
                                if (fNamespacePrefixes) {
                                    PrintNamespaceAttr(prefix, uri);
                                }
                                value = fSymbolTable.AddSymbol(value);
                                fLocalNSBinder.DeclarePrefix(prefix, value);
                                fNSBinder.DeclarePrefix(prefix, uri);
                            }

                            // change prefix for this attribute
                        }

                        PrintAttribute(name, (value==null)?XMLSymbols.EMPTY_STRING:value, attr.Specified, attr);
                    } else { // attribute uri == null
                        if (attr.LocalName == null) {
                            if (fDOMErrorHandler != null) {
                                string msg = DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.DOM_DOMAIN,
                                    "NullLocalAttrName", new object[]{attr.NodeName});
                                ModifyDOMError(msg, DOMErrorConstants.SEVERITY_ERROR, null, attr);
                                bool continueProcess = fDOMErrorHandler.HandleError(fDOMError);
                                if (!continueProcess) {
                                    // stop the namespace fixup and validation
                                    throw new Exception(
                                       DOMMessageFormatter.FormatMessage(
                                       DOMMessageFormatter.SERIALIZER_DOMAIN,
                                       "SerializationStopped", null));
                                }
                            }
                            PrintAttribute(name, value, attr.Specified, attr);
                        } else { // uri=null and no colon

                            // no fix up is needed: default namespace decl does not
                            // apply to attributes
                            PrintAttribute(name, value, attr.Specified, attr);
                        }
                    }
                } // end loop for attributes

            }// end namespace fixup algorithm


            // If element has children, then serialize them, otherwise
            // serialize en empty tag.
            if (elem.HasChildNodes()) {
                // Enter an element state, and serialize the children
                // one by one. Finally, end the element.
                state = EnterElementState( null, null, tagName, fPreserveSpace );
                state.doCData = _format.IsCDataElement( tagName );
                state.unescaped = _format.IsNonEscapingElement( tagName );
                child = elem.FirstChild;
                while (child != null) {
                    SerializeNode( child );
                    child = child.NextSibling;
                }
                if (fNamespaces) {
                    fNSBinder.PopContext();
                }
                EndElementIO( null, null, tagName );
            } else {
                if (DEBUG) {
                    Console.Out.WriteLine("==>endElement: " +elem.NodeName);
                }
                if (fNamespaces) {
                    fNSBinder.PopContext();
                }
                _printer.Unindent();
                _printer.PrintText( "/>" );
                // After element but parent element is no longer empty.
                state.afterElement = true;
                state.afterComment = false;
                state.empty = false;
                if (IsDocumentState)
                    _printer.Flush();
            }
        }

        /// <summary>
        /// Serializes a namespace attribute with the given prefix and value for URI.
        /// In case prefix is empty will serialize default namespace declaration.
        /// </summary>
        /// <param name="prefix">the namespace prefix. If empty the default namespace declaration will be used</param>
        /// <param name="uri">the namespace uri value</param>
        /// <exception cref="IOException">will be thrown if the attribute cannot be printed</exception>
        private void PrintNamespaceAttr(string prefix, string uri)
        {
            _printer.PrintSpace();
            if (prefix == XMLSymbols.EMPTY_STRING) {
                if (DEBUG) {
                    Console.Out.WriteLine("=>add xmlns=\""+uri+"\" declaration");
                }
                _printer.PrintText( XMLSymbols.PREFIX_XMLNS );
            } else {
                if (DEBUG) {
                    Console.Out.WriteLine("=>add xmlns:"+prefix+"=\""+uri+"\" declaration");
                }
                _printer.PrintText( "xmlns:"+prefix );
            }
            _printer.PrintText( "=\"" );
            PrintEscaped( uri );
            _printer.PrintText( '"' );
        }

        /// <summary>
        /// Prints attribute.
        /// NOTE: xml:space attribute modifies output format
        /// </summary>
        /// <param name="name">the attribute name</param>
        /// <param name="value">the attribute value</param>
        /// <param name="isSpecified">true if this attribute was explicitly given a value</param>
        /// <exception cref="IOException">will be thrown if the attribute cannot be printed</exception>
        private void PrintAttribute(string name, string value, bool isSpecified, Attr attr)
        {

            if (isSpecified || (features & DOMSerializerImpl.DISCARDDEFAULT) == 0) {
                if (fDOMFilter !=null &&
                    (fDOMFilter.WhatToShow & NodeFilterConstants.SHOW_ATTRIBUTE)!= 0) {
                    short code = fDOMFilter.AcceptNode(attr);
                    switch (code) {
                        case NodeFilterConstants.FILTER_REJECT:
                        case NodeFilterConstants.FILTER_SKIP: {
                            return;
                        }
                        default: {
                            // fall through
                        }
                            break; // PORT: Java falls out of the switch
                    }
                }
                _printer.PrintSpace();
                _printer.PrintText( name );
                _printer.PrintText( "=\"" );
                PrintEscaped( value );
                _printer.PrintText( '"' );
            }

            // If the attribute xml:space exists, determine whether
            // to preserve spaces in this and child nodes based on
            // its value.
            if (name.Equals( "xml:space" , StringComparison.Ordinal)) {
                if (value.Equals( "preserve" , StringComparison.Ordinal))
                    fPreserveSpace = true;
                else
                    fPreserveSpace = _format.PreserveSpace;
            }
        }

        protected internal override string GetEntityRef(int ch)
        {
            // Encode special XML characters into the equivalent character references.
            // These five are defined by default for all XML documents.
            switch (ch) {
            case '<':
                return "lt";
            case '>':
                return "gt";
            case '"':
                return "quot";
            case '\'':
                return "apos";
            case '&':
                return "amp";
            }
            return null;
        }

        /// <summary>Retrieve and remove the namespaces declarations from the list of attributes.</summary>
        private Attributes ExtractNamespaces(Attributes attrs)
        {
            AttributesImpl attrsOnly;
            string         rawName;
            int            i;
            int            length;

            if (attrs == null) {
                return null;
            }
            length = attrs.Length;
            attrsOnly = new AttributesImpl( attrs );

            for (i = length - 1 ; i >= 0 ; --i) {
                rawName = attrsOnly.GetQName( i );

                //We have to exclude the namespaces declarations from the attributes
                //Append only when the feature http://xml.org/sax/features/namespace-prefixes"
                //is TRUE
                if (rawName.StartsWith( "xmlns" , StringComparison.Ordinal)) {
                    if (rawName.Length == 5) {
                        StartPrefixMapping( "", attrs.GetValue( i ) );
                        attrsOnly.RemoveAttribute( i );
                    } else if (rawName[5] == ':') {
                        StartPrefixMapping(rawName.Substring(6), attrs.GetValue(i));
                        attrsOnly.RemoveAttribute( i );
                    }
                }
            }
            return attrsOnly;
        }

        //
        // Printing attribute value
        //
        protected internal override void PrintEscaped(string source)
        {
            int length = source.Length;
            for (int i = 0; i < length; ++i) {
                int ch = source[i];
                if (!XMLChar.IsValid(ch)) {
                    if (++i < length) {
                        Surrogates(ch, source[i], false);
                    } else {
                        FatalError("The character '" + (char) ch + "' is an invalid XML character");
                    }
                    continue;
                }
                // escape NL, CR, TAB
                if (ch == '\n' || ch == '\r' || ch == '\t') {
                    PrintHex(ch);
                } else if (ch == '<') {
                    _printer.PrintText("&lt;");
                } else if (ch == '&') {
                    _printer.PrintText("&amp;");
                } else if (ch == '"') {
                    _printer.PrintText("&quot;");
                } else if ((ch >= ' ' && _encodingInfo.IsPrintable((char) ch))) {
                    _printer.PrintText((char) ch);
                } else {
                    PrintHex(ch);
                }
            }
        }

        /// <summary>print text data</summary>
        protected internal virtual void PrintXMLChar(int ch)
        {
            if (ch == '\r') {
                PrintHex(ch);
            } else if ( ch == '<') {
                _printer.PrintText("&lt;");
            } else if (ch == '&') {
                _printer.PrintText("&amp;");
            } else if (ch == '>'){
                // character sequence "]]>" can't appear in content, therefore
                // we should escape '>'
                _printer.PrintText("&gt;");
            } else if ( ch == '\n' ||  ch == '\t' ||
                        ( ch >= ' ' && _encodingInfo.IsPrintable((char)ch))) {
                _printer.PrintText((char)ch);
            } else {
                PrintHex(ch);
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
                    if (!XMLChar.IsValid(ch)) {
                        // check if it is surrogate
                        if (++index <length) {
                            Surrogates(ch, text[index], true);
                        } else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( unescaped ) {
                        _printer.PrintText( ch );
                    } else
                        PrintXMLChar( ch );
                }
            } else {
                // Not preserving spaces: print one part at a time, and
                // use spaces between parts to break them into different
                // lines. Spaces at beginning of line will be stripped
                // by printing mechanism. Line terminator is treated
                // no different than other text part.
                for ( index = 0 ; index < length ; ++index ) {
                    ch = text[index];
                    if (!XMLChar.IsValid(ch)) {
                        // check if it is surrogate
                        if (++index <length) {
                            Surrogates(ch, text[index], true);
                        } else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }

                    if ( unescaped )
                        _printer.PrintText( ch );
                    else
                        PrintXMLChar( ch);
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
                    if (!XMLChar.IsValid(ch)) {
                        // check if it is surrogate
                        if ( length-- > 0 ) {
                            Surrogates(ch, chars[start++], true);
                        }
                        else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( unescaped ) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintXMLChar( ch );
                    }
                }
            } else {
                // Not preserving spaces: print one part at a time, and
                // use spaces between parts to break them into different
                // lines. Spaces at beginning of line will be stripped
                // by printing mechanism. Line terminator is treated
                // no different than other text part.
                while ( length-- > 0 ) {
                    char ch = chars[start++];
                    if (!XMLChar.IsValid(ch)) {
                        // check if it is surrogate
                        if ( length-- > 0 ) {
                            Surrogates(ch, chars[start++], true);
                        }
                        else {
                            FatalError("The character '"+ch+"' is an invalid XML character");
                        }
                        continue;
                    }
                    if ( unescaped ) {
                        _printer.PrintText( ch );
                    }
                    else {
                        PrintXMLChar( ch );
                    }
                }
            }
        }

        /// <summary>
        /// DOM Level 3:
        /// Check a node to determine if it contains unbound namespace prefixes.
        /// </summary>
        /// <param name="node">the node to check for unbound namespace prefixes</param>
        protected internal override void CheckUnboundNamespacePrefixedNode(Node node)
        {

            if (fNamespaces) {

                if (DEBUG) {
                    Console.Out.WriteLine("==>serializeNode("+node.NodeName+") [Entity Reference - Namespaces on]");
                    Console.Out.WriteLine("==>Declared Prefix Count: " + fNSBinder.DeclaredPrefixCount);
                    Console.Out.WriteLine("==>Node Name: " + node.NodeName);
                    Console.Out.WriteLine("==>First Child Node Name: " + node.FirstChild.NodeName);
                    Console.Out.WriteLine("==>First Child Node Prefix: " + node.FirstChild.Prefix);
                    Console.Out.WriteLine("==>First Child Node NamespaceURI: " + node.FirstChild.NamespaceURI);
                }


                Node child, next;
                for (child = node.FirstChild; child != null; child = next) {
                    next = child.NextSibling;
                    if (DEBUG) {
                        Console.Out.WriteLine("==>serializeNode("+child.NodeName+") [Child Node]");
                        Console.Out.WriteLine("==>serializeNode("+child.Prefix+") [Child Node Prefix]");
                    }

                    //If a NamespaceURI is not declared for the current
                    //node's prefix, raise a fatal error.
                    string prefix = child.Prefix;
                    prefix = (prefix == null ||
                            prefix.Length == 0) ? XMLSymbols.EMPTY_STRING : fSymbolTable.AddSymbol(prefix);
                    if (fNSBinder.GetURI(prefix) == null && prefix != null) {
                        FatalError("The replacement text of the entity node '"
                                    + node.NodeName
                                    + "' contains an element node '"
                                    + child.NodeName
                                    + "' with an undeclared prefix '"
                                    + prefix + "'.");
                    }

                    if (child.NodeType == NodeConstants.ELEMENT_NODE) {

                        NamedNodeMap attrs = child.Attributes;

                        for (int i = 0; i< attrs.Length; i++ ) {

                            string attrPrefix = attrs.Item(i).Prefix;
                            attrPrefix = (attrPrefix == null ||
                                    attrPrefix.Length == 0) ? XMLSymbols.EMPTY_STRING : fSymbolTable.AddSymbol(attrPrefix);
                            if (fNSBinder.GetURI(attrPrefix) == null && attrPrefix != null) {
                                FatalError("The replacement text of the entity node '"
                                            + node.NodeName
                                            + "' contains an element node '"
                                            + child.NodeName
                                            + "' with an attribute '"
                                            + attrs.Item(i).NodeName
                                            + "' an undeclared prefix '"
                                            + attrPrefix + "'.");
                            }

                        }

                    }

                    if (child.HasChildNodes()) {
                        CheckUnboundNamespacePrefixedNode(child);
                    }
                }
            }
        }

        public override bool Reset()
        {
            base.Reset();
            if (fNSBinder != null){
                fNSBinder.Reset();
                // during serialization always have a mapping to empty string
                // so we assume there is a declaration.
                fNSBinder.DeclarePrefix(XMLSymbols.EMPTY_STRING, XMLSymbols.EMPTY_STRING);
            }
            return true;
        }
    }
}
