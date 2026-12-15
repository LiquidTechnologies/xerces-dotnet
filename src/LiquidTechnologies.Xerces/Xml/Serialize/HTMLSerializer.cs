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
//  Fixed serializer to report IO exception directly, instead at
//  the end of document processing.
//  Reported by Patrick Higgins <phiggins@transzap.com>
// Aug 21, 2000:
//  Fixed bug in startDocument not calling prepare.
//  Reported by Mikael Staldal <d96-mst-ingen-reklam@d.kth.se>
// Aug 21, 2000:
//  Added ability to omit DOCTYPE declaration.
// Sep 1, 2000:
//   If no output format is provided the serializer now defaults
//   to ISO-8859-1 encoding. Reported by Mikael Staldal
//   <d96-mst@d.kth.se>
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xml/serialize/HTMLSerializer.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Implements an HTML/XHTML serializer supporting both DOM and SAX
    /// pretty serializing. HTML/XHTML mode is determined in the
    /// constructor.  For usage instructions see <see cref="Serializer"/>.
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
    /// XHTML is slightly different than HTML:
    ///
    /// <ul>
    /// <li>Element/attribute names are lower case and case matters
    /// <li>Attributes must specify value, even if empty string
    /// <li>Empty elements must have '/' in empty tag
    /// <li>Contents of SCRIPT and STYLE elements serialized as CDATA
    /// </ul>
    /// </summary>
    /// <seealso cref="Serializer"/>
    [Obsolete("This class was deprecated in Xerces 2.6.2. It is recommended that new applications use JAXP's Transformation API for XML (TrAX) for serializing HTML. See the Xerces documentation for more information.")]
    public class HTMLSerializer : BaseMarkupSerializer
    {
        /// <summary>True if serializing in XHTML format.</summary>
        private bool _xhtml;

        /// <summary>The XHTML namespace URI</summary>
        public static readonly string XHTMLNamespace = "http://www.w3.org/1999/xhtml";

        // for users to override XHTMLNamespace if need be.
        private string fUserXHTMLNamespace = null;

        /// <summary>
        /// Constructs a new HTML/XHTML serializer depending on the value of
        /// <c>xhtml</c>. The serializer cannot be used without calling
        /// <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/> first.
        /// </summary>
        /// <param name="xhtml">true if XHTML serializing</param>
        /// <param name="format">the output format to use</param>
        protected internal HTMLSerializer(bool xhtml, OutputFormat format) : base(format)
        {

            _xhtml = xhtml;
        }

        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        public HTMLSerializer() : this(false, new OutputFormat( Method.HTML, "ISO-8859-1", false ))
        {
        }

        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        /// <param name="format">the output format to use, null for the default</param>
        public HTMLSerializer(OutputFormat format) : this(false, format != null ? format : new OutputFormat( Method.HTML, "ISO-8859-1", false ))
        {
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified writer
        /// using the specified output format. If <c>format</c> is null,
        /// will use a default output format.
        /// </summary>
        /// <param name="writer">the writer to use</param>
        /// <param name="format">the output format to use, null for the default</param>
        public HTMLSerializer(TextWriter writer, OutputFormat format) : this(false, format != null ? format : new OutputFormat( Method.HTML, "ISO-8859-1", false ))
        {

            SetOutputCharStream( writer );
        }

        /// <summary>
        /// Constructs a new serializer that writes to the specified output
        /// stream using the specified output format. If <c>format</c>
        /// is null, will use a default output format.
        /// </summary>
        /// <param name="output">the output stream to use</param>
        /// <param name="format">the output format to use, null for the default</param>
        public HTMLSerializer(Stream output, OutputFormat format) : this(false, format != null ? format : new OutputFormat( Method.HTML, "ISO-8859-1", false ))
        {

            SetOutputByteStream( output );
        }

        /// <summary>Sets the output format for this serializer.</summary>
        /// <param name="format">the output format to use, null for the default</param>
        public override void SetOutputFormat(OutputFormat format)
        {
            base.SetOutputFormat( format != null ? format : new OutputFormat( Method.HTML, "ISO-8859-1", false ) );
        }

        // Set  value for alternate XHTML namespace.
        public virtual void SetXHTMLNamespace(string newNamespace)
        {
            fUserXHTMLNamespace = newNamespace;
        }

        // setXHTMLNamespace(String)
        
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
            string       htmlName;
            bool      addNSAttr = false;

            try {
                if ( _printer == null )
                    throw new InvalidOperationException(
                        DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.SERIALIZER_DOMAIN,
                        "NoWriterSupplied", null));

                state = ElementState;
                if ( IsDocumentState ) {
                    // If this is the root element handle it differently.
                    // If the first root element in the document, serialize
                    // the document's DOCTYPE. Space preserving defaults
                    // to that of the output format.
                    if ( ! _started )
                        StartDocument( (localName == null || localName.Length == 0)
                            ? rawName : localName );
                } else {
                    // For any other element, if first in parent, then
                    // close parent's opening tag and use the parnet's
                    // space preserving.
                    if ( state.empty )
                        _printer.PrintText( '>' );
                    // Indent this element on a new line if the first
                    // content of the parent element or immediately
                    // following an element.
                    if ( _indenting && ! state.preserveSpace &&
                         ( state.empty || state.afterElement ) )
                        _printer.BreakLine();
                }
                preserveSpace = state.preserveSpace;

                // Do not change the current element state yet.
                // This only happens in endElement().

                // As per SAX2, the namespace URI is an empty string if the element has no
                // namespace URI, or namespaces is turned off. The check against null protects
                // against broken SAX implementations, so I've left it there. - mrglavas
                bool hasNamespaceURI = (namespaceURI != null && namespaceURI.Length != 0);

                // SAX2: rawName (QName) could be empty string if
                // namespace-prefixes property is false.
                if ( rawName == null || rawName.Length == 0) {
                    rawName = localName;
                    if ( hasNamespaceURI ) {
                        string prefix;
                        prefix = GetPrefix( namespaceURI );
                        if ( prefix != null && prefix.Length != 0 )
                            rawName = prefix + ":" + localName;
                    }
                    addNSAttr = true;
                }
                if ( !hasNamespaceURI )
                    htmlName = rawName;
                else {
                    if ( namespaceURI.Equals( XHTMLNamespace , StringComparison.Ordinal) ||
                            (fUserXHTMLNamespace != null && fUserXHTMLNamespace.Equals(namespaceURI, StringComparison.Ordinal)) )
                        htmlName = localName;
                    else
                        htmlName = null;
                }

                // XHTML: element names are lower case, DOM will be different
                _printer.PrintText( '<' );
                if ( _xhtml )
                    _printer.PrintText( rawName.ToLowerInvariant() );
                else
                    _printer.PrintText( rawName );
                _printer.Indent();

                // For each attribute serialize it's name and value as one part,
                // separated with a space so the element can be broken on
                // multiple lines.
                if ( attrs != null ) {
                    for ( i = 0 ; i < attrs.Length ; ++i ) {
                        _printer.PrintSpace();
                        name = attrs.GetQName( i ).ToLowerInvariant();
                        value = attrs.GetValue( i );
                        if ( _xhtml || hasNamespaceURI ) {
                            // XHTML: print empty string for null values.
                            if ( value == null ) {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"\"" );
                            } else {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                PrintEscaped( value );
                                _printer.PrintText( '"' );
                            }
                        } else {
                            // HTML: Empty values print as attribute name, no value.
                            // HTML: URI attributes will print unescaped
                            if ( value == null ) {
                                value = "";
                            }
                            if ( !_format.PreserveEmptyAttributes && value.Length == 0 )
                                _printer.PrintText( name );
                            else if ( HTMLdtd.IsURI( rawName, name ) ) {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                _printer.PrintText( EscapeURI( value ) );
                                _printer.PrintText( '"' );
                            } else if ( HTMLdtd.IsBoolean( rawName, name ) )
                                _printer.PrintText( name );
                            else {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                PrintEscaped( value );
                                _printer.PrintText( '"' );
                            }
                        }
                    }
                }
                if ( htmlName != null && HTMLdtd.IsPreserveSpace( htmlName ) )
                    preserveSpace = true;

                if ( addNSAttr ) {
                    Iterator entries = _prefixes.ToIterator();
                    while (entries.HasNext()) {
                        _printer.PrintSpace();
                        DictionaryEntry entry = (DictionaryEntry) entries.Next();
                        name = (string) entry.Key;
                        value = (string) entry.Value;
                        if ( name.Length == 0 ) {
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

                // Prevents line breaks inside A/TD

                if ( htmlName != null && ( htmlName.EqualsIgnoreCase( "A" ) ||
                                           htmlName.EqualsIgnoreCase( "TD" ) ) ) {
                    state.empty = false;
                    _printer.PrintText( '>' );
                }

                // Handle SCRIPT and STYLE specifically by changing the
                // state of the current element to CDATA (XHTML) or
                // unescaped (HTML).
                if ( htmlName != null && ( rawName.EqualsIgnoreCase( "SCRIPT" ) ||
                                           rawName.EqualsIgnoreCase( "STYLE" ) ) ) {
                    if ( _xhtml ) {
                        // XHTML: Print contents as CDATA section
                        state.doCData = true;
                    } else {
                        // HTML: Print contents unescaped
                        state.unescaped = true;
                    }
                }
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public override void EndElement(string namespaceURI, string localName, string rawName)
        {
            try {
                EndElementIO( namespaceURI, localName, rawName );
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public virtual void EndElementIO(string namespaceURI, string localName, string rawName)
        {
            ElementState state;
            string       htmlName;

            // Works much like content() with additions for closing
            // an element. Note the different checks for the closed
            // element's state and the parent element's state.
            _printer.Unindent();
            state = ElementState;

            if ( state.namespaceURI == null || state.namespaceURI.Length == 0 )
                htmlName = state.rawName;
            else {
                if ( state.namespaceURI.Equals( XHTMLNamespace , StringComparison.Ordinal) ||
                            (fUserXHTMLNamespace != null && fUserXHTMLNamespace.Equals(state.namespaceURI, StringComparison.Ordinal)) )
                    htmlName = state.localName;
                else
                    htmlName = null;
            }

            if ( _xhtml) {
                if ( state.empty ) {
                    // XHTML: only elements which are declared empty in HTML may
                    // use the self-closing syntax. Other elements need an explicit
                    // end tag so that the output remains valid HTML.
                    if ( htmlName != null && ! HTMLdtd.IsEmptyTag( htmlName ) ) {
                        _printer.PrintText( '>' );
                        _printer.PrintText( "</" );
                        _printer.PrintText( state.rawName.ToLowerInvariant() );
                        _printer.PrintText( '>' );
                    }
                    else
                        _printer.PrintText( " />" );
                } else {
                    // Must leave CData section first
                    if ( state.inCData )
                        _printer.PrintText( "]]>" );
                    // XHTML: element names are lower case, DOM will be different
                    _printer.PrintText( "</" );
                    _printer.PrintText( state.rawName.ToLowerInvariant() );
                    _printer.PrintText( '>' );
                }
            } else {
                if ( state.empty )
                    _printer.PrintText( '>' );
                // This element is not empty and that last content was
                // another element, so print a line break before that
                // last element and this element's closing tag.
                // [keith] Provided this is not an anchor.
                // HTML: some elements do not print closing tag (e.g. LI)
                if ( htmlName == null || ! HTMLdtd.IsOnlyOpening( htmlName ) ) {
                    if ( _indenting && ! state.preserveSpace && state.afterElement )
                        _printer.BreakLine();
                    // Must leave CData section first (Illegal in HTML, but still)
                    if ( state.inCData )
                        _printer.PrintText( "]]>" );
                    _printer.PrintText( "</" );
                    _printer.PrintText( state.rawName );
                    _printer.PrintText( '>' );
                }
            }
            // Leave the element state and update that of the parent
            // (if we're not root) to not empty and after element.
            state = LeaveElementState();
            // Temporary hack to prevent line breaks inside A/TD
            if ( htmlName == null || ( ! htmlName.EqualsIgnoreCase( "A" ) &&
                                       ! htmlName.EqualsIgnoreCase( "TD" ) ) )

                state.afterElement = true;
            state.empty = false;
            if ( IsDocumentState )
                _printer.Flush();
        }

        //------------------------------------------//
        // SAX document handler serializing methods //
        //------------------------------------------//
        public override void Characters(char[] chars, int start, int length)
        {
            ElementState state;

            try {
                // HTML: no CDATA section
                state = Content();
                state.doCData = false;
                base.Characters( chars, start, length );
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public override void StartElement(string tagName, AttributeList attrs)
        {
            int          i;
            bool      preserveSpace;
            ElementState state;
            string       name;
            string       value;

            try {
                if ( _printer == null )
                    throw new InvalidOperationException(
                        DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.SERIALIZER_DOMAIN,
                        "NoWriterSupplied", null));


                state = ElementState;
                if ( IsDocumentState ) {
                    // If this is the root element handle it differently.
                    // If the first root element in the document, serialize
                    // the document's DOCTYPE. Space preserving defaults
                    // to that of the output format.
                    if ( ! _started )
                        StartDocument( tagName );
                } else {
                    // For any other element, if first in parent, then
                    // close parent's opening tag and use the parnet's
                    // space preserving.
                    if ( state.empty )
                        _printer.PrintText( '>' );
                    // Indent this element on a new line if the first
                    // content of the parent element or immediately
                    // following an element.
                    if ( _indenting && ! state.preserveSpace &&
                         ( state.empty || state.afterElement ) )
                        _printer.BreakLine();
                }
                preserveSpace = state.preserveSpace;

                // Do not change the current element state yet.
                // This only happens in endElement().

                // XHTML: element names are lower case, DOM will be different
                _printer.PrintText( '<' );
                if ( _xhtml )
                    _printer.PrintText( tagName.ToLowerInvariant() );
                else
                    _printer.PrintText( tagName );
                _printer.Indent();

                // For each attribute serialize it's name and value as one part,
                // separated with a space so the element can be broken on
                // multiple lines.
                if ( attrs != null ) {
                    for ( i = 0 ; i < attrs.Length ; ++i ) {
                        _printer.PrintSpace();
                        name = attrs.GetName( i ).ToLowerInvariant();
                        value = attrs.GetValue( i );
                        if ( _xhtml ) {
                            // XHTML: print empty string for null values.
                            if ( value == null ) {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"\"" );
                            } else {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                PrintEscaped( value );
                                _printer.PrintText( '"' );
                            }
                        } else {
                            // HTML: Empty values print as attribute name, no value.
                            // HTML: URI attributes will print unescaped
                            if ( value == null ) {
                                value = "";
                            }
                            if ( !_format.PreserveEmptyAttributes && value.Length == 0 )
                                _printer.PrintText( name );
                            else if ( HTMLdtd.IsURI( tagName, name ) ) {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                _printer.PrintText( EscapeURI( value ) );
                                _printer.PrintText( '"' );
                            } else if ( HTMLdtd.IsBoolean( tagName, name ) )
                                _printer.PrintText( name );
                            else {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                PrintEscaped( value );
                                _printer.PrintText( '"' );
                            }
                        }
                    }
                }
                if ( HTMLdtd.IsPreserveSpace( tagName ) )
                    preserveSpace = true;

                // Now it's time to enter a new element state
                // with the tag name and space preserving.
                // We still do not change the curent element state.
                state = EnterElementState( null, null, tagName, preserveSpace );

                // Prevents line breaks inside A/TD
                if ( tagName.EqualsIgnoreCase( "A" ) || tagName.EqualsIgnoreCase( "TD" ) ) {
                    state.empty = false;
                    _printer.PrintText( '>' );
                }

                // Handle SCRIPT and STYLE specifically by changing the
                // state of the current element to CDATA (XHTML) or
                // unescaped (HTML).
                if ( tagName.EqualsIgnoreCase( "SCRIPT" ) ||
                     tagName.EqualsIgnoreCase( "STYLE" ) ) {
                    if ( _xhtml ) {
                        // XHTML: Print contents as CDATA section
                        state.doCData = true;
                    } else {
                        // HTML: Print contents unescaped
                        state.unescaped = true;
                    }
                }
            } catch ( IOException except ) {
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
        /// <param name="rootTagName">unused variable</param>
        /// <exception cref="IOException">if an I/O exception occurs while serializing</exception>
        protected internal virtual void StartDocument(string rootTagName)
        {
            // Not supported in HTML/XHTML, but we still have to switch
            // out of DTD mode.
            _printer.LeaveDTD();
            if ( ! _started ) {
                // If the public and system identifiers were not specified
                // in the output format, use the appropriate ones for HTML
                // or XHTML.
                if ( _docTypePublicId == null && _docTypeSystemId == null ) {
                    if ( _xhtml ) {
                        _docTypePublicId = HTMLdtd.XHTMLPublicId;
                        _docTypeSystemId = HTMLdtd.XHTMLSystemId;
                    } else {
                        _docTypePublicId = HTMLdtd.HTMLPublicId;
                        _docTypeSystemId = HTMLdtd.HTMLSystemId;
                    }
                }

                SerializePreRootBeforeDoctype();

                if ( ! _format.OmitDocumentType ) {
                    // XHTML: If public identifier and system identifier
                    //  specified, print them, else print just system identifier
                    // HTML: If public identifier specified, print it with
                    //  system identifier, if specified.
                    // XHTML requires that all element names are lower case, so the
                    // root on the DOCTYPE must be 'html'. - mrglavas
                    if ( _docTypePublicId != null && ( ! _xhtml || _docTypeSystemId != null )  ) {
                        if (_xhtml) {
                            _printer.PrintText( "<!DOCTYPE html PUBLIC " );
                        }
                        else {
                            _printer.PrintText( "<!DOCTYPE HTML PUBLIC " );
                        }
                        PrintDoctypeURL( _docTypePublicId );
                        if ( _docTypeSystemId != null ) {
                            if ( _indenting ) {
                                _printer.BreakLine();
                                _printer.PrintText( "                      " );
                            } else
                            _printer.PrintText( ' ' );
                            PrintDoctypeURL( _docTypeSystemId );
                        }
                        _printer.PrintText( '>' );
                        _printer.BreakLine();
                    } else if ( _docTypeSystemId != null ) {
                        if (_xhtml) {
                            _printer.PrintText( "<!DOCTYPE html SYSTEM " );
                        }
                        else {
                            _printer.PrintText( "<!DOCTYPE HTML SYSTEM " );
                        }
                        PrintDoctypeURL( _docTypeSystemId );
                        _printer.PrintText( '>' );
                        _printer.BreakLine();
                    }
                }
            }

            _started = true;
            // Always serialize these, even if not the first root element.
            SerializePreRoot();
        }

        /// <summary>
        /// Called to serialize a DOM element. Equivalent to calling <see cref="StartElement"/>, <see cref="EndElement"/> and serializing everything
        /// in between, but better optimized.
        /// </summary>
        /// <param name="elem">the element to serialize</param>
        /// <exception cref="IOException">an I/O exception occurred while serializing</exception>
        protected internal override void SerializeElement(Element elem)
        {
            Attr         attr;
            NamedNodeMap attrMap;
            int          i;
            Node         child;
            ElementState state;
            bool      preserveSpace;
            string       name;
            string       value;
            string       tagName;

            tagName = elem.TagName;
            state = ElementState;
            if ( IsDocumentState ) {
                // If this is the root element handle it differently.
                // If the first root element in the document, serialize
                // the document's DOCTYPE. Space preserving defaults
                // to that of the output format.
                if ( ! _started )
                    StartDocument( tagName );
            } else {
                // For any other element, if first in parent, then
                // close parent's opening tag and use the parnet's
                // space preserving.
                if ( state.empty )
                    _printer.PrintText( '>' );
                // Indent this element on a new line if the first
                // content of the parent element or immediately
                // following an element.
                if ( _indenting && ! state.preserveSpace &&
                     ( state.empty || state.afterElement ) )
                    _printer.BreakLine();
            }
            preserveSpace = state.preserveSpace;

            // Do not change the current element state yet.
            // This only happens in endElement().

            // XHTML: element names are lower case, DOM will be different
            _printer.PrintText( '<' );
            if ( _xhtml )
                _printer.PrintText( tagName.ToLowerInvariant() );
            else
                _printer.PrintText( tagName );
            _printer.Indent();

            // Lookup the element's attribute, but only print specified
            // attributes. (Unspecified attributes are derived from the DTD.
            // For each attribute print it's name and value as one part,
            // separated with a space so the element can be broken on
            // multiple lines.
            attrMap = elem.Attributes;
            if ( attrMap != null ) {
                for ( i = 0 ; i < attrMap.Length ; ++i ) {
                    attr = (Attr) attrMap.Item( i );
                    name = attr.Name.ToLowerInvariant();
                    value = attr.Value;
                    if ( attr.Specified ) {
                        _printer.PrintSpace();
                        if ( _xhtml ) {
                            // XHTML: print empty string for null values.
                            if ( value == null ) {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"\"" );
                            } else {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                PrintEscaped( value );
                                _printer.PrintText( '"' );
                            }
                        } else {
                            // HTML: Empty values print as attribute name, no value.
                            // HTML: URI attributes will print unescaped
                            if ( value == null ) {
                                value = "";
                            }
                            if ( !_format.PreserveEmptyAttributes && value.Length == 0 )
                                _printer.PrintText( name );
                            else if ( HTMLdtd.IsURI( tagName, name ) ) {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                _printer.PrintText( EscapeURI( value ) );
                                _printer.PrintText( '"' );
                            } else if ( HTMLdtd.IsBoolean( tagName, name ) )
                                _printer.PrintText( name );
                            else {
                                _printer.PrintText( name );
                                _printer.PrintText( "=\"" );
                                PrintEscaped( value );
                                _printer.PrintText( '"' );
                            }
                        }
                    }
                }
            }
            if ( HTMLdtd.IsPreserveSpace( tagName ) )
                preserveSpace = true;

            // If element has children, or if element is not an empty tag,
            // serialize an opening tag.
            if ( elem.HasChildNodes() || ! HTMLdtd.IsEmptyTag( tagName ) ) {
                // Enter an element state, and serialize the children
                // one by one. Finally, end the element.
                state = EnterElementState( null, null, tagName, preserveSpace );

                // Prevents line breaks inside A/TD
                if ( tagName.EqualsIgnoreCase( "A" ) || tagName.EqualsIgnoreCase( "TD" ) ) {
                    state.empty = false;
                    _printer.PrintText( '>' );
                }

                // Handle SCRIPT and STYLE specifically by changing the
                // state of the current element to CDATA (XHTML) or
                // unescaped (HTML).
                if ( tagName.EqualsIgnoreCase( "SCRIPT" ) ||
                     tagName.EqualsIgnoreCase( "STYLE" ) ) {
                    if ( _xhtml ) {
                        // XHTML: Print contents as CDATA section
                        state.doCData = true;
                    } else {
                        // HTML: Print contents unescaped
                        state.unescaped = true;
                    }
                }
                child = elem.FirstChild;
                while ( child != null ) {
                    SerializeNode( child );
                    child = child.NextSibling;
                }
                EndElementIO( null, null, tagName );
            } else {
                _printer.Unindent();
                // XHTML: Close empty tag with ' />' so it's XML and HTML compatible.
                // HTML: Empty tags are defined as such in DTD no in document.
                if ( _xhtml )
                    _printer.PrintText( " />" );
                else
                    _printer.PrintText( '>' );
                // After element but parent element is no longer empty.
                state.afterElement = true;
                state.empty = false;
                if ( IsDocumentState )
                    _printer.Flush();
            }
        }

        protected internal override void Characters(string text)
        {
            // HTML: no CDATA section
            Content();
            base.Characters( text );
        }

        protected internal override string GetEntityRef(int ch)
        {
            return HTMLdtd.FromChar( ch );
        }

        protected internal virtual string EscapeURI(string uri)
        {
            int index;

            // XXX  Apparently Netscape doesn't like if we escape the URI
            //      using %nn, so we leave it as is, just remove any quotes.
            index = uri.IndexOf( "\"" , StringComparison.Ordinal);
            if ( index >= 0 ) {
                return uri.Substring(0, index);
            }
            return uri;
        }
    }
}
