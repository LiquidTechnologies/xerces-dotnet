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
// (org/apache/xerces/dom/DOMInputImpl.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// This Class <c>DOMInputImpl</c> represents a single input source for an XML entity.
    /// This Class allows an application to encapsulate information about
    /// an input source in a single object, which may include a public
    /// identifier, a system identifier, a byte stream (possibly with a specified
    /// encoding), and/or a character stream.
    ///
    /// The exact definitions of a byte stream and a character stream are
    /// binding dependent.
    ///
    /// There are two places that the application will deliver this input
    /// source to the parser: as the argument to the <c>parse</c> method,
    /// or as the return value of the <c>DOMResourceResolver.resolveEntity</c> method.
    ///
    /// The <c>DOMParser</c> will use the <c>LSInput</c>
    /// object to determine how to read XML input. If there is a character stream
    /// available, the parser will read that stream directly; if not, the parser
    /// will use a byte stream, if available; if neither a character stream nor a
    /// byte stream is available, the parser will attempt to open a URI
    /// connection to the resource identified by the system identifier.
    ///
    /// An <c>LSInput</c> object belongs to the application: the
    /// parser shall never modify it in any way (it may modify a copy if
    /// necessary).  Eventhough all attributes in this interface are writable the
    /// DOM implementation is expected to never mutate a LSInput.
    ///
    /// See also the <a href='https://www.w3.org/TR/2001/WD-DOM-Level-3-ASLS-20011025'>Document Object Model (DOM) Level 3 Abstract Schemas and Load
    /// and Save Specification</a>.
    /// </summary>
    public class DOMInputImpl : LSInput
    {
        //
        // Data
        //
        protected internal string fPublicId = null;

        protected internal string fSystemId = null;

        protected internal string fBaseSystemId = null;

        protected internal Stream fByteStream = null;

        protected internal TextReader fCharStream = null;

        protected internal string fData = null;

        protected internal string fEncoding = null;

        protected internal bool fCertifiedText = false;

        /// <summary>Default Constructor, constructs an input source</summary>
        public DOMInputImpl()
        {
        }

        /// <summary>
        /// Constructs an input source from just the public and system
        /// identifiers, leaving resolution of the entity and opening of
        /// the input stream up to the caller.
        /// </summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the base system identifier
        ///                     should be set.
        /// </param>
        /// <param name="baseSystemId">
        /// the base system identifier. This value should
        ///                     always be set to the expanded absolute URI of the
        ///                     system identifier, if possible.
        /// </param>
        public DOMInputImpl(string publicId, string systemId, string baseSystemId)
        {

            fPublicId = publicId;
            fSystemId = systemId;
            fBaseSystemId = baseSystemId;
        }

        // DOMInputImpl(String,String,String)
        /// <summary>Constructs an input source from a byte stream.</summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the base system identifier
        ///                     should be set.
        /// </param>
        /// <param name="baseSystemId">the base system identifier against which the system identifier should be resolved</param>
        /// <param name="byteStream">the byte stream</param>
        /// <param name="encoding">the encoding of the byte stream, if known</param>
        public DOMInputImpl(string publicId, string systemId, string baseSystemId, Stream byteStream, string encoding)
        {

            fPublicId = publicId;
            fSystemId = systemId;
            fBaseSystemId = baseSystemId;
            fByteStream = byteStream;
            fEncoding = encoding;
        }

        // DOMInputImpl(String,String,String,InputStream,String)
        /// <summary>Constructs an input source from a character stream.</summary>
        /// <param name="publicId">the public identifier, if knownt</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the base system identifier
        ///                     should be set.
        /// </param>
        /// <param name="baseSystemId">the base system identifier against which the system identifier should be resolved</param>
        /// <param name="charStream">the character stream</param>
        /// <param name="encoding">
        /// the original encoding of the byte stream
        ///                     used by the reader, if known
        /// </param>
        public DOMInputImpl(string publicId, string systemId, string baseSystemId, TextReader charStream, string encoding)
        {

            fPublicId = publicId;
            fSystemId = systemId;
            fBaseSystemId = baseSystemId;
            fCharStream = charStream;
            fEncoding = encoding;
        }

        // DOMInputImpl(String,String,String,Reader,String)
        /// <summary>Constructs an input source from a String.</summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should always be set, if possible, and can be
        ///                    relative or absolute. If the system identifier is relative, then the base system identifier
        ///                    should be set.
        /// </param>
        /// <param name="baseSystemId">the base system identifier against which the system identifier should be resolved</param>
        /// <param name="data">the String data</param>
        /// <param name="encoding">the original encoding of the byte stream used by the reader, if known</param>
        public DOMInputImpl(string publicId, string systemId, string baseSystemId, string data, string encoding)
        {
                    fPublicId = publicId;
            fSystemId = systemId;
            fBaseSystemId = baseSystemId;
            fData = data;
            fEncoding = encoding;
        }

        // DOMInputImpl(String,String,String,String,String)
        /// <summary>
        /// An attribute of a language-binding dependent type that represents a
        /// stream of bytes.
        /// <br>The parser will ignore this if there is also a character stream
        /// specified, but it will use a byte stream in preference to opening a
        /// URI connection itself.
        /// <br>If the application knows the character encoding of the byte stream,
        /// it should set the encoding property. Setting the encoding in this way
        /// will override any encoding specified in the XML declaration itself.
        /// </summary>
        public virtual Stream ByteStream
        {
            get
            {
                return fByteStream;
            }
            // <summary>
            // An attribute of a language-binding dependent type that represents a
            // stream of bytes.
            // <br>The parser will ignore this if there is also a character stream
            // specified, but it will use a byte stream in preference to opening a
            // URI connection itself.
            // <br>If the application knows the character encoding of the byte stream,
            // it should set the encoding property. Setting the encoding in this way
            // will override any encoding specified in the XML declaration itself.
            // </summary>
            set
            {
                fByteStream = value;
            }
        }

        /// <summary>
        /// An attribute of a language-binding dependent type that represents a
        /// stream of 16-bit units. Application must encode the stream using
        /// UTF-16 (defined in  and Amendment 1 of ).
        /// <br>If a character stream is specified, the parser will ignore any byte
        /// stream and will not attempt to open a URI connection to the system
        /// identifier.
        /// </summary>
        public virtual TextReader CharacterStream
        {
            get
            {
                return fCharStream;
            }
            // <summary>
            // An attribute of a language-binding dependent type that represents a
            // stream of 16-bit units. Application must encode the stream using
            // UTF-16 (defined in  and Amendment 1 of ).
            // <br>If a character stream is specified, the parser will ignore any byte
            // stream and will not attempt to open a URI connection to the system
            // identifier.
            // </summary>
            set
            {
                fCharStream = value;
            }
        }

        /// <summary>
        /// A string attribute that represents a sequence of 16 bit units (utf-16
        /// encoded characters).
        /// <br>If string data is available in the input source, the parser will
        /// ignore the character stream and the byte stream and will not attempt
        /// to open a URI connection to the system identifier.
        /// </summary>
        public virtual string StringData
        {
            get
            {
                return fData;
            }
            // <summary>
            // A string attribute that represents a sequence of 16 bit units (utf-16
            // encoded characters).
            // <br>If string data is available in the input source, the parser will
            // ignore the character stream and the byte stream and will not attempt
            // to open a URI connection to the system identifier.
            // </summary>
            set
            {
                fData = value;
            }
        }

        /// <summary>
        /// The character encoding, if known. The encoding must be a string
        /// acceptable for an XML encoding declaration ( section 4.3.3 "Character
        /// Encoding in Entities").
        /// <br>This attribute has no effect when the application provides a
        /// character stream. For other sources of input, an encoding specified
        /// by means of this attribute will override any encoding specified in
        /// the XML claration or the Text Declaration, or an encoding obtained
        /// from a higher level protocol, such as HTTP .
        /// </summary>
        public virtual string Encoding
        {
            get
            {
                return fEncoding;
            }
            // <summary>
            // The character encoding, if known. The encoding must be a string
            // acceptable for an XML encoding declaration ( section 4.3.3 "Character
            // Encoding in Entities").
            // <br>This attribute has no effect when the application provides a
            // character stream. For other sources of input, an encoding specified
            // by means of this attribute will override any encoding specified in
            // the XML claration or the Text Declaration, or an encoding obtained
            // from a higher level protocol, such as HTTP .
            // </summary>
            set
            {
                fEncoding = value;
            }
        }

        /// <summary>
        /// The public identifier for this input source. The public identifier is
        /// always optional: if the application writer includes one, it will be
        /// provided as part of the location information.
        /// </summary>
        public virtual string PublicId
        {
            get
            {
                return fPublicId;
            }
            // <summary>
            // The public identifier for this input source. The public identifier is
            // always optional: if the application writer includes one, it will be
            // provided as part of the location information.
            // </summary>
            set
            {
                fPublicId = value;
            }
        }

        /// <summary>
        /// The system identifier, a URI reference , for this input source. The
        /// system identifier is optional if there is a byte stream or a
        /// character stream, but it is still useful to provide one, since the
        /// application can use it to resolve relative URIs and can include it in
        /// error messages and warnings (the parser will attempt to fetch the
        /// ressource identifier by the URI reference only if there is no byte
        /// stream or character stream specified).
        /// <br>If the application knows the character encoding of the object
        /// pointed to by the system identifier, it can register the encoding by
        /// setting the encoding attribute.
        /// <br>If the system ID is a relative URI reference (see section 5 in ),
        /// the behavior is implementation dependent.
        /// </summary>
        public virtual string SystemId
        {
            get
            {
                return fSystemId;
            }
            // <summary>
            // The system identifier, a URI reference , for this input source. The
            // system identifier is optional if there is a byte stream or a
            // character stream, but it is still useful to provide one, since the
            // application can use it to resolve relative URIs and can include it in
            // error messages and warnings (the parser will attempt to fetch the
            // ressource identifier by the URI reference only if there is no byte
            // stream or character stream specified).
            // <br>If the application knows the character encoding of the object
            // pointed to by the system identifier, it can register the encoding by
            // setting the encoding attribute.
            // <br>If the system ID is a relative URI reference (see section 5 in ),
            // the behavior is implementation dependent.
            // </summary>
            set
            {
                fSystemId = value;
            }
        }

        /// <summary>
        /// The base URI to be used (see section 5.1.4 in ) for resolving relative
        /// URIs to absolute URIs. If the baseURI is itself a relative URI, the
        /// behavior is implementation dependent.
        /// </summary>
        public virtual string BaseURI
        {
            get
            {
                return fBaseSystemId;
            }
            // <summary>
            // The base URI to be used (see section 5.1.4 in ) for resolving relative
            // URIs to absolute URIs. If the baseURI is itself a relative URI, the
            // behavior is implementation dependent.
            // </summary>
            set
            {
                fBaseSystemId = value;
            }
        }

        /// <summary>
        /// If set to true, assume that the input is certified (see section 2.13
        /// in [<a href='http://www.w3.org/TR/2002/CR-xml11-20021015/'>XML 1.1</a>]) when
        /// parsing [<a href='http://www.w3.org/TR/2002/CR-xml11-20021015/'>XML 1.1</a>].
        /// </summary>
        public virtual bool CertifiedText
        {
            get
            {
                return fCertifiedText;
            }
            // <summary>
            // If set to true, assume that the input is certified (see section 2.13
            // in [<a href='http://www.w3.org/TR/2002/CR-xml11-20021015/'>XML 1.1</a>]) when
            // parsing [<a href='http://www.w3.org/TR/2002/CR-xml11-20021015/'>XML 1.1</a>].
            // </summary>
            set
            {
                fCertifiedText = value;
            }
        }
    }
}
