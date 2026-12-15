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


// Aug 21, 2000:
//  Added ability to omit DOCTYPE declaration.
//  Reported by Lars Martin <lars@smb-tec.com>
// Aug 25, 2000:
//  Added ability to omit comments.
//  Contributed by Anupam Bagchi <abagchi@jtcsv.com>
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xml/serialize/OutputFormat.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Html;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Specifies an output format to control the serializer. Based on the
    /// XSLT specification for output format, plus additional parameters.
    /// Used to select the suitable serializer and determine how the
    /// document should be formatted on output.
    ///
    /// The two interesting constructors are:
    ///
    /// <ul>
    /// <li><see cref="OutputFormat"/> creates a format
    ///  for the specified method (XML, HTML, Text, etc), encoding and indentation
    /// <li><see cref="OutputFormat"/> creates a format
    ///  compatible with the document type (XML, HTML, Text, etc), encoding and
    ///  indentation
    /// </ul>
    /// </summary>
    /// <seealso cref="Serializer"/>
    /// <seealso cref="Method"/>
    /// <seealso cref="LineSeparator"/>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML and HTML. See the Xerces documentation for more information.")]
    public class OutputFormat
    {
        [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML and HTML. See the Xerces documentation for more information.")]
        public class DTD
        {
            /// <summary>Public identifier for HTML 4.01 (Strict) document type.</summary>
            public const string HTMLPublicId = "-//W3C//DTD HTML 4.01//EN";

            /// <summary>System identifier for HTML 4.01 (Strict) document type.</summary>
            public static readonly string HTMLSystemId = "http://www.w3.org/TR/html4/strict.dtd";

            /// <summary>Public identifier for XHTML 1.0 (Strict) document type.</summary>
            public const string XHTMLPublicId = "-//W3C//DTD XHTML 1.0 Strict//EN";

            /// <summary>System identifier for XHTML 1.0 (Strict) document type.</summary>
            public static readonly string XHTMLSystemId = "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd";
        }

        [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML and HTML. See the Xerces documentation for more information.")]
        public class Defaults
        {
            /// <summary>
            /// If indentation is turned on, the default identation
            /// level is 4.
            /// </summary>
            /// <seealso cref="SetIndenting"/>
            public const int Indent = 4;

            /// <summary>The default encoding for Web documents it UTF-8.</summary>
            /// <seealso cref="Encoding"/>
            public const string Encoding = "UTF-8";

            /// <summary>
            /// The default line width at which to break long lines
            /// when indenting. This is set to 72.
            /// </summary>
            public const int LineWidth = 72;
        }

        /// <summary>
        /// Holds the output method specified for this document,
        /// or <c>null</c> if no method was specified.
        /// </summary>
        private string _method;

        /// <summary>Specifies the version of the output method.</summary>
        private string _version;

        /// <summary>
        /// The indentation level, or zero if no indentation
        /// was requested.
        /// </summary>
        private int _indent = 0;

        /// <summary>
        /// The encoding to use, if an input stream is used.
        /// The default is always UTF-8.
        /// </summary>
        private string _encoding = Defaults.Encoding;

        /// <summary>The EncodingInfo instance for _encoding.</summary>
        private EncodingInfo _encodingInfo = null;

        // whether java names for encodings are permitted
        private bool _allowJavaNames = false;

        /// <summary>The specified media type or null.</summary>
        private string _mediaType;

        /// <summary>The specified document type system identifier, or null.</summary>
        private string _doctypeSystem;

        /// <summary>The specified document type public identifier, or null.</summary>
        private string _doctypePublic;

        /// <summary>True if the XML declaration should be omitted.</summary>
        private bool _omitXmlDeclaration = false;

        /// <summary>True if the DOCTYPE declaration should be omitted.</summary>
        private bool _omitDoctype = false;

        /// <summary>True if comments should be omitted.</summary>
        private bool _omitComments = false;

        /// <summary>True if the document type should be marked as standalone.</summary>
        private bool _standalone = false;

        /// <summary>
        /// List of element tag names whose text node children must
        /// be output as CDATA.
        /// </summary>
        private string[] _cdataElements;

        /// <summary>
        /// List of element tag names whose text node children must
        /// be output unescaped.
        /// </summary>
        private string[] _nonEscapingElements;

        /// <summary>The selected line separator.</summary>
        private string _lineSeparator = global::LiquidTechnologies.Xml.Serialize.LineSeparator.Web;

        /// <summary>The line width at which to wrap long lines when indenting.</summary>
        private int _lineWidth = Defaults.LineWidth;

        /// <summary>
        /// True if spaces should be preserved in elements that do not
        /// specify otherwise, or specify the default behavior.
        /// </summary>
        private bool _preserve = false;

        /// <summary>
        /// If true, an empty string valued attribute is output as "". If false and
        /// and we are using the HTMLSerializer, then only the attribute name is
        /// serialized. Defaults to false for backwards compatibility.
        /// </summary>
        private bool _preserveEmptyAttributes = false;

        /// <summary>Constructs a new output format with the default values.</summary>
        public OutputFormat()
        {
        }

        /// <summary>
        /// Constructs a new output format with the default values for
        /// the specified method and encoding. If <c>indent</c>
        /// is true, the document will be pretty printed with the default
        /// indentation level and default line wrapping.
        /// </summary>
        /// <param name="method">the specified output method</param>
        /// <param name="encoding">the specified encoding</param>
        /// <param name="indenting">true for pretty printing</param>
        /// <seealso cref="SetEncoding"/>
        /// <seealso cref="SetIndenting"/>
        /// <seealso cref="SetMethod"/>
        public OutputFormat(string method, string encoding, bool indenting)
        {
            Method = method;
            Encoding = encoding;
            Indenting = indenting;
        }

        /// <summary>
        /// Constructs a new output format with the proper method,
        /// document type identifiers and media type for the specified
        /// document.
        /// </summary>
        /// <param name="doc">the document to output</param>
        /// <seealso cref="WhichMethod"/>
        public OutputFormat(Document doc)
        {
            Method = WhichMethod( doc );
            SetDoctype( WhichDoctypePublic( doc ), WhichDoctypeSystem( doc ) );
            MediaType = WhichMediaType( Method );
        }

        /// <summary>
        /// Constructs a new output format with the proper method,
        /// document type identifiers and media type for the specified
        /// document, and with the specified encoding. If <c>indent</c>
        /// is true, the document will be pretty printed with the default
        /// indentation level and default line wrapping.
        /// </summary>
        /// <param name="doc">the document to output</param>
        /// <param name="encoding">the specified encoding</param>
        /// <param name="indenting">true for pretty printing</param>
        /// <seealso cref="SetEncoding"/>
        /// <seealso cref="SetIndenting"/>
        /// <seealso cref="WhichMethod"/>
        public OutputFormat(Document doc, string encoding, bool indenting) : this(doc)
        {

            Encoding = encoding;
            Indenting = indenting;
        }

        /// <summary>
        /// Returns the method specified for this output format.
        /// Typically the method will be <c>xml</c>, <c>html</c>
        /// or <c>text</c>, but it might be other values.
        /// If no method was specified, null will be returned
        /// and the most suitable method will be determined for
        /// the document by calling <see cref="WhichMethod"/>.
        /// </summary>
        /// <returns>The specified output method, or null</returns>
        public virtual string Method
        {
            get
            {
                return _method;
            }
            // <summary>Sets the method for this output format.</summary>
            // <seealso cref="Method"/>
            // <param name="method">the output method, or null</param>
            set
            {
                _method = value;
            }
        }

        /// <summary>
        /// Returns the version for this output method.
        /// If no version was specified, will return null
        /// and the default version number will be used.
        /// If the serializer does not support that particular
        /// version, it should default to a supported version.
        /// </summary>
        /// <returns>The specified method version, or null</returns>
        public virtual string Version
        {
            get
            {
                return _version;
            }
            // <summary>
            // Sets the version for this output method.
            // For XML the value would be "1.0", for HTML
            // it would be "4.0".
            // </summary>
            // <seealso cref="Version"/>
            // <param name="version">the output method version, or null</param>
            set
            {
                _version = value;
            }
        }

        /// <summary>
        /// Returns the indentation specified. If no indentation
        /// was specified, zero is returned and the document
        /// should not be indented.
        /// </summary>
        /// <returns>The indentation or zero</returns>
        /// <seealso cref="SetIndenting"/>
        public virtual int Indent
        {
            get
            {
                return _indent;
            }
            // <summary>
            // Sets the indentation. The document will not be
            // indented if the indentation is set to zero.
            // Calling <see cref="SetIndenting"/> will reset this
            // value to zero (off) or the default (on).
            // </summary>
            // <param name="indent">the indentation, or zero</param>
            set
            {
                if ( value < 0 )
                    _indent = 0;
                else
                    _indent = value;
            }
        }

        /// <summary>Returns true if indentation was specified.</summary>
        /// <returns>true if indentation was specified</returns>
        public virtual bool Indenting
        {
            get
            {
                return ( _indent > 0 );
            }
            // <summary>
            // Sets the indentation on and off. When set on, the default
            // indentation level and default line wrapping is used
            // (see <see cref="Defaults.Indent"/> and <see cref="Defaults.LineWidth"/>).
            // To specify a different indentation level or line wrapping,
            // use <see cref="SetIndent"/> and <see cref="SetLineWidth"/>.
            // </summary>
            // <param name="on">set to true for indentation to be used</param>
            set
            {
                if ( value ) {
                    _indent = Defaults.Indent;
                    _lineWidth = Defaults.LineWidth;
                } else {
                    _indent = 0;
                    _lineWidth = 0;
                }
            }
        }

        /// <summary>
        /// Returns the specified encoding. If no encoding was
        /// specified, the default is always "UTF-8".
        /// </summary>
        /// <returns>The encoding</returns>
        public virtual string Encoding
        {
            get
            {
                return _encoding;
            }
            // <summary>
            // Sets the encoding for this output method. If no
            // encoding was specified, the default is always "UTF-8".
            // Make sure the encoding is compatible with the one
            // used by the <see cref="TextWriter"/>.
            // </summary>
            // <seealso cref="Encoding"/>
            // <param name="encoding">the encoding, or null</param>
            set
            {
                _encoding = value;
                _encodingInfo = null;
            }
        }

        /// <summary>
        /// Sets the encoding for this output method with an <c>EncodingInfo</c> instance.
        /// Note that <c>EncodingInfo</c> is now deprecated. Use the setter that takes a string value.
        /// </summary>
        /// <seealso cref="SetEncoding"/>
        /// <param name="encInfo">an <c>EncodingInfo</c> instance for this output method</param>
        public virtual void SetEncoding(EncodingInfo encInfo)
        {
            _encoding = encInfo.IANAName;
            _encodingInfo = encInfo;
        }

        /// <summary>Returns an <c>EncodingInfo</c> instance for the encoding.</summary>
        /// <seealso cref="SetEncoding"/>
        /// <returns>the encoding as an <c>EncodingInfo</c> instance</returns>
        /// <exception cref="ArgumentException">if the specified encoding is not supported</exception>
        public virtual EncodingInfo EncodingInfo
        {
            get
            {
                if (_encodingInfo == null)
                    _encodingInfo = Encodings.GetEncodingInfo(_encoding, _allowJavaNames);
                return _encodingInfo;
            }
        }

        /// <summary>Sets whether Java encoding names are permitted.</summary>
        /// <param name="allow">set to true to permit Java encoding names</param>
        public virtual void SetAllowJavaNames(bool allow)
        {
            _allowJavaNames = allow;
        }

        /// <summary>Returns whether Java encoding names are permitted.</summary>
        /// <returns>whether Java encoding names are permitted</returns>
        public virtual bool SetAllowJavaNames()
        {
            return _allowJavaNames;
        }

        /// <summary>
        /// Returns the specified media type, or null.
        /// To determine the media type based on the
        /// document type, use <see cref="WhichMediaType"/>.
        /// </summary>
        /// <returns>the specified media type, or null</returns>
        public virtual string MediaType
        {
            get
            {
                return _mediaType;
            }
            // <summary>Sets the media type.</summary>
            // <seealso cref="MediaType"/>
            // <param name="mediaType">the specified media type</param>
            set
            {
                _mediaType = value;
            }
        }

        /// <summary>
        /// Sets the document type public and system identifiers.
        /// Required only if the DOM Document or SAX events do not
        /// specify the document type, and one must be present in
        /// the serialized document. Any document type specified
        /// by the DOM Document or SAX events will override these
        /// values.
        /// </summary>
        /// <param name="publicId">The public identifier, or null</param>
        /// <param name="systemId">The system identifier, or null</param>
        public virtual void SetDoctype(string publicId, string systemId)
        {
            _doctypePublic = publicId;
            _doctypeSystem = systemId;
        }

        /// <summary>Returns the specified document type public identifier, or null.</summary>
        /// <returns>the specified document type public identifier, or null</returns>
        public virtual string DoctypePublic
        {
            get
            {
                return _doctypePublic;
            }
        }

        /// <summary>Returns the specified document type system identifier, or null.</summary>
        /// <returns>the specified document type system identifier, or null</returns>
        public virtual string DoctypeSystem
        {
            get
            {
                return _doctypeSystem;
            }
        }

        /// <summary>
        /// Returns true if comments should be omitted.
        /// The default is false.
        /// </summary>
        /// <returns>true if comments should be omitted (default is false)</returns>
        public virtual bool OmitComments
        {
            get
            {
                return _omitComments;
            }
            // <summary>Sets comment omitting on and off.</summary>
            // <param name="omit">True if comments should be omitted</param>
            set
            {
                _omitComments = value;
            }
        }

        /// <summary>Returns true if the DOCTYPE declaration should be omitted. The default is false.</summary>
        /// <returns>true if the DOCTYPE declaration should be omitted (default is false)</returns>
        public virtual bool OmitDocumentType
        {
            get
            {
                return _omitDoctype;
            }
            // <summary>Sets DOCTYPE declaration omitting on and off.</summary>
            // <param name="omit">true if DOCTYPE declaration should be omitted</param>
            set
            {
                _omitDoctype = value;
            }
        }

        /// <summary>Returns true if the XML document declaration should be omitted. The default is false.</summary>
        /// <returns>true if the XML document declaration should be omitted (default is false)</returns>
        public virtual bool OmitXMLDeclaration
        {
            get
            {
                return _omitXmlDeclaration;
            }
            // <summary>Sets XML declaration omitting on and off.</summary>
            // <param name="omit">true if XML declaration should be omitted</param>
            set
            {
                _omitXmlDeclaration = value;
            }
        }

        /// <summary>
        /// Returns true if the document type is standalone.
        /// The default is false.
        /// </summary>
        /// <returns>true if the document type is standalone (default is false)</returns>
        public virtual bool Standalone
        {
            get
            {
                return _standalone;
            }
            // <summary>
            // Sets document DTD standalone. The public and system
            // identifiers must be null for the document to be
            // serialized as standalone.
            // </summary>
            // <param name="standalone">true if document DTD is standalone</param>
            set
            {
                _standalone = value;
            }
        }

        /// <summary>
        /// Returns an array of all the elements whose text node children
        /// should be output as CDATA, or null if no such elements were
        /// specified.
        /// </summary>
        /// <returns>an array of all the elements whose text node children should be output as CDATA, or null</returns>
        public virtual string[] CDataElements
        {
            get
            {
                return _cdataElements;
            }
            // <summary>
            // Sets the list of elements for which text node children
            // should be output as CDATA.
            // </summary>
            // <param name="cdataElements">List of CDATA element tag names</param>
            set
            {
                _cdataElements = value;
            }
        }

        /// <summary>
        /// Returns true if the text node children of the given elements
        /// should be output as CDATA.
        /// </summary>
        /// <param name="tagName">The element's tag name</param>
        /// <returns>True if should serialize as CDATA</returns>
        public virtual bool IsCDataElement(string tagName)
        {
            int i;

            if ( _cdataElements == null )
                return false;
            for ( i = 0 ; i < _cdataElements.Length ; ++i )
                if ( _cdataElements[ i ].Equals( tagName , StringComparison.Ordinal) )
                    return true;
            return false;
        }

        /// <summary>
        /// Returns an array of all the elements whose text node children
        /// should be output unescaped (no character references), or null
        /// if no such elements were specified.
        /// </summary>
        /// <returns>
        /// an array of all the elements whose text node children
        /// should be output unescaped (no character references), or null
        /// </returns>
        public virtual string[] NonEscapingElements
        {
            get
            {
                return _nonEscapingElements;
            }
            // <summary>
            // Sets the elements for which text node children should be output
            // unescaped (no character references).
            // </summary>
            // <param name="nonEscapingElements">unescaped element tag names</param>
            set
            {
                _nonEscapingElements = value;
            }
        }

        /// <summary>
        /// Returns true if the text node children of the given elements
        /// should be output unescaped.
        /// </summary>
        /// <param name="tagName">The element's tag name</param>
        /// <returns>true if should serialize unescaped</returns>
        public virtual bool IsNonEscapingElement(string tagName)
        {
            int i;

            if ( _nonEscapingElements == null ) {
                return false;
            }
            for ( i = 0 ; i < _nonEscapingElements.Length ; ++i )
                if ( _nonEscapingElements[ i ].Equals( tagName , StringComparison.Ordinal) )
                    return true;
            return false;
        }

        /// <summary>
        /// Returns a specific line separator to use. The default is the
        /// Web line separator (<c>\n</c>). A string is returned to
        /// support double codes (CR + LF).
        /// </summary>
        /// <returns>the line separator</returns>
        public virtual string LineSeparator
        {
            get
            {
                return _lineSeparator;
            }
            // <summary>
            // Sets the line separator. The default is the Web line separator
            // (<c>\n</c>). The machine's line separator can be obtained
            // from the system property <c>line.separator</c>, but is only
            // useful if the document is edited on machines of the same type.
            // For general documents, use the Web line separator.
            // </summary>
            // <param name="lineSeparator">The line separator</param>
            set
            {
                if ( value == null )
                    _lineSeparator =  global::LiquidTechnologies.Xml.Serialize.LineSeparator.Web;
                else
                    _lineSeparator = value;
            }
        }

        /// <summary>
        /// Returns true if the default behavior for this format is to
        /// preserve spaces. All elements that do not specify otherwise
        /// or specify the default behavior will be formatted based on
        /// this rule. All elements that specify space preserving will
        /// always preserve space.
        /// </summary>
        /// <returns>true if the default behavior for this format is to preserve spaces</returns>
        public virtual bool PreserveSpace
        {
            get
            {
                return _preserve;
            }
            // <summary>
            // Sets space preserving as the default behavior. The default is
            // space stripping and all elements that do not specify otherwise
            // or use the default value will not preserve spaces.
            // </summary>
            // <param name="preserve">True if spaces should be preserved</param>
            set
            {
                _preserve = value;
            }
        }

        /// <summary>
        /// Return the line width for breaking up long lines.
        /// When indenting, and only when indenting, long lines will be
        /// broken at space boundaries based on this line width.
        /// No line wrapping occurs if this value is zero.
        /// </summary>
        /// <returns>the line width for breaking up long lines</returns>
        public virtual int LineWidth
        {
            get
            {
                return _lineWidth;
            }
            // <summary>
            // Sets the line width. If zero then no line wrapping will
            // occur. Calling <see cref="SetIndenting"/> will reset this
            // value to zero (off) or the default (on).
            // </summary>
            // <param name="lineWidth">The line width to use, zero for default</param>
            // <seealso cref="LineWidth"/>
            // <seealso cref="SetIndenting"/>
            set
            {
                if ( value <= 0 )
                    _lineWidth = 0;
                else
                    _lineWidth = value;
            }
        }

        /// <summary>
        /// Returns the preserveEmptyAttribute flag. If flag is false, then'
        /// attributes with empty string values are output as the attribute
        /// name only (in HTML mode).
        /// </summary>
        /// <returns>preserve the preserve flag</returns>
        public virtual bool PreserveEmptyAttributes
        {
            get
            {
                return _preserveEmptyAttributes;
            }
            // <summary>
            // Sets the preserveEmptyAttribute flag. If flag is false, then'
            // attributes with empty string values are output as the attribute
            // name only (in HTML mode).
            // </summary>
            // <param name="preserve">the preserve flag</param>
            set
            {
                _preserveEmptyAttributes = value;
            }
        }

        /// <summary>
        /// Returns the last printable character based on the selected
        /// encoding. Control characters and non-printable characters
        /// are always printed as character references.
        /// </summary>
        /// <returns>the last printable character based on the encoding</returns>
        public virtual char LastPrintable
        {
            get
            {
                if ( Encoding != null &&
                     ( Encoding.EqualsIgnoreCase( "ASCII" ) ) ) {
                    return unchecked((char)(0xFF));
                }
                return unchecked((char)(0xFFFF));
            }
        }

        /// <summary>
        /// Determine the output method for the specified document.
        /// If the document is an instance of <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Html.HTMLDocument"/>
        /// then the method is said to be <c>html</c>. If the root
        /// element is 'html' and all text nodes preceding the root
        /// element are all whitespace, then the method is said to be
        /// <c>html</c>. Otherwise, the method is <c>xml</c>.
        /// </summary>
        /// <param name="doc">The document to check</param>
        /// <returns>The suitable method</returns>
        public static string WhichMethod(Document doc)
        {
            Node    node;
            string  value;
            int     i;

            // If document is derived from HTMLDocument then the default
            // method is html.
            if ( doc is HTMLDocument )
                return global::LiquidTechnologies.Xml.Serialize.Method.HTML;

            // Lookup the root element and the text nodes preceding it.
            // If root element is html and all text nodes contain whitespace
            // only, the method is html.

            // FIXME (SM) should we care about namespaces here?

            node = doc.FirstChild;
            while (node != null) {
                // If the root element is html, the method is html.
                if ( node.NodeType == NodeConstants.ELEMENT_NODE ) {
                    if ( node.NodeName.EqualsIgnoreCase( "html" ) ) {
                        return global::LiquidTechnologies.Xml.Serialize.Method.HTML;
                    } else if ( node.NodeName.EqualsIgnoreCase( "root" ) ) {
                        return global::LiquidTechnologies.Xml.Serialize.Method.FOP;
                    } else {
                        return global::LiquidTechnologies.Xml.Serialize.Method.XML;
                    }
                } else if ( node.NodeType == NodeConstants.TEXT_NODE ) {
                    // If a text node preceding the root element contains
                    // only whitespace, this might be html, otherwise it's
                    // definitely xml.
                    value = node.NodeValue;
                    for ( i = 0 ; i < value.Length ; ++i )
                        if ( value[i] != 0x20 && value[i] != 0x0A &&
                             value[i] != 0x09 && value[i] != 0x0D )
                            return global::LiquidTechnologies.Xml.Serialize.Method.XML;
                }
                node = node.NextSibling;
            }
            // Anything else, the method is xml.
            return global::LiquidTechnologies.Xml.Serialize.Method.XML;
        }

        /// <summary>
        /// Returns the document type public identifier
        /// specified for this document, or null.
        /// </summary>
        /// <returns>the document type public identifier specified for this document, or null</returns>
        public static string WhichDoctypePublic(Document doc)
        {
            DocumentType doctype;

               /*  DOM Level 2 was introduced into the code base*/
               doctype = doc.Doctype;
               if ( doctype != null ) {
               // Note on catch: DOM Level 1 does not specify this method
               // and the code will throw a NoSuchMethodError
               try {
               return doctype.PublicId;
               } catch (Exception) {  }
               }

            if ( doc is HTMLDocument )
                return DTD.XHTMLPublicId;
            return null;
        }

        /// <summary>
        /// Returns the document type system identifier
        /// specified for this document, or null.
        /// </summary>
        /// <param name="doc">the document to check</param>
        /// <returns>the document type system identifier specified for this document, or null</returns>
        public static string WhichDoctypeSystem(Document doc)
        {
            DocumentType doctype;

            /* DOM Level 2 was introduced into the code base*/
               doctype = doc.Doctype;
               if ( doctype != null ) {
               // Note on catch: DOM Level 1 does not specify this method
               // and the code will throw a NoSuchMethodError
               try {
               return doctype.SystemId;
               } catch (Exception) { }
               }

            if ( doc is HTMLDocument )
                return DTD.XHTMLSystemId;
            return null;
        }

        /// <summary>
        /// Returns the media format for a document
        /// output with the specified method.
        ///
        /// Supported methods are:
        /// <ul>
        ///     <li>xml</li>
        ///     <li>html</li>
        ///     <li>xhtml</li>
        ///     <li>test</li>
        ///     <li>fop</li>
        /// </ul>
        /// </summary>
        /// <param name="method">for which a media type is required</param>
        /// <returns>the media format for a document, or null</returns>
        public static string WhichMediaType(string method)
        {
            if ( method.EqualsIgnoreCase( global::LiquidTechnologies.Xml.Serialize.Method.XML ) )
                return "text/xml";
            if ( method.EqualsIgnoreCase( global::LiquidTechnologies.Xml.Serialize.Method.HTML ) )
                return "text/html";
            if ( method.EqualsIgnoreCase( global::LiquidTechnologies.Xml.Serialize.Method.XHTML ) )
                return "text/html";
            if ( method.EqualsIgnoreCase( global::LiquidTechnologies.Xml.Serialize.Method.TEXT ) )
                return "text/plain";
            if ( method.EqualsIgnoreCase( global::LiquidTechnologies.Xml.Serialize.Method.FOP ) )
                return "application/pdf";
            return null;
        }
    }
}
