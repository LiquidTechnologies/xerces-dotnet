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
// (org/apache/xerces/xni/parser/XMLInputSource.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xni.Parser
{
    /// <summary>
    /// This class represents an input source for an XML document. The
    /// basic properties of an input source are the following:
    /// <ul>
    ///  <li>public identifier</li>
    ///  <li>system identifier</li>
    ///  <li>byte stream or character stream</li>
    ///  <li>
    /// </ul>
    /// </summary>
    public class XMLInputSource
    {
        //
        // Data
        //
        /// <summary>Public identifier.</summary>
        protected internal string fPublicId;

        /// <summary>System identifier.</summary>
        protected internal string fSystemId;

        /// <summary>Base system identifier.</summary>
        protected internal string fBaseSystemId;

        /// <summary>Byte stream.</summary>
        protected internal Stream fByteStream;

        /// <summary>Character stream.</summary>
        protected internal TextReader fCharStream;

        /// <summary>Encoding.</summary>
        protected internal string fEncoding;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs an input source from just the public and system
        /// identifiers, leaving resolution of the entity and opening of
        /// the input stream up to the caller.
        /// </summary>
        /// <param name="publicId">The public identifier, if known.</param>
        /// <param name="systemId">
        /// The system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the base system identifier
        ///                     should be set.
        /// </param>
        /// <param name="baseSystemId">
        /// The base system identifier. This value should
        ///                     always be set to the fully expanded URI of the
        ///                     base system identifier, if possible.
        /// </param>
        public XMLInputSource(string publicId, string systemId, string baseSystemId)
        {
            fPublicId = publicId;
            fSystemId = systemId;
            fBaseSystemId = baseSystemId;
        }

        // <init>(String,String,String)
        /// <summary>
        /// Constructs an input source from a XMLResourceIdentifier
        /// object, leaving resolution of the entity and opening of
        /// the input stream up to the caller.
        /// </summary>
        /// <param name="resourceIdentifier">the XMLResourceIdentifier containing the information</param>
        public XMLInputSource(XMLResourceIdentifier resourceIdentifier)
        {

            fPublicId = resourceIdentifier.PublicId;
            fSystemId = resourceIdentifier.LiteralSystemId;
            fBaseSystemId = resourceIdentifier.BaseSystemId;
        }

        // <init>(XMLResourceIdentifier)
        /// <summary>Constructs an input source from a byte stream.</summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the baseSystemId should be set.
        /// </param>
        /// <param name="baseSystemId">the URI against which the system identifier should be resolved</param>
        /// <param name="byteStream">the byte stream</param>
        /// <param name="encoding">the encoding of the byte stream, if known</param>
        public XMLInputSource(string publicId, string systemId, string baseSystemId, Stream byteStream, string encoding)
        {
            fPublicId = publicId;
            fSystemId = systemId;
            fBaseSystemId = baseSystemId;
            fByteStream = byteStream;
            fEncoding = encoding;
        }

        // <init>(String,String,String,InputStream,String)
        /// <summary>Constructs an input source from a character stream.</summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the baseSystemId should be set.
        /// </param>
        /// <param name="baseSystemId">the URI against which the system identifier should be resolved</param>
        /// <param name="charStream">the character stream</param>
        /// <param name="encoding">
        /// the original encoding of the byte stream
        ///                     used by the reader, if known
        /// </param>
        public XMLInputSource(string publicId, string systemId, string baseSystemId, TextReader charStream, string encoding)
        {
            fPublicId = publicId;
            fSystemId = systemId;
            fBaseSystemId = baseSystemId;
            fCharStream = charStream;
            fEncoding = encoding;
        }

        // setPublicId(String)
        /// <summary>Returns the public identifier.</summary>
        public virtual string PublicId
        {
            get
            {
                return fPublicId;
            }
            // <summary>Sets the public identifier.</summary>
            // <param name="publicId">The new public identifier.</param>
            set
            {
                fPublicId = value;
            }
        }

        // setSystemId(String)
        /// <summary>Returns the system identifier.</summary>
        public virtual string SystemId
        {
            get
            {
                return fSystemId;
            }
            // <summary>Sets the system identifier.</summary>
            // <param name="systemId">The new system identifier.</param>
            set
            {
                fSystemId = value;
            }
        }

        // setBaseSystemId(String)
        /// <summary>Returns the URI against which the system identifier should be resolved.</summary>
        public virtual string BaseSystemId
        {
            get
            {
                return fBaseSystemId;
            }
            // <summary>Sets the URI against which the system identifier should be resolved.</summary>
            // <param name="baseSystemId">the URI against which the system identifier should be resolved</param>
            set
            {
                fBaseSystemId = value;
            }
        }

        // setByteStream(InputSource)
        /// <summary>Returns the byte stream.</summary>
        public virtual Stream ByteStream
        {
            get
            {
                return fByteStream;
            }
            // <summary>
            // Sets the byte stream. If the byte stream is not already opened
            // when this object is instantiated, then the code that opens the
            // stream should also set the byte stream on this object. Also, if
            // the encoding is auto-detected, then the encoding should also be
            // set on this object.
            // </summary>
            // <param name="byteStream">The new byte stream.</param>
            set
            {
                fByteStream = value;
            }
        }

        // setCharacterStream(Reader)
        /// <summary>Returns the character stream.</summary>
        public virtual TextReader CharacterStream
        {
            get
            {
                return fCharStream;
            }
            // <summary>
            // Sets the character stream. If the character stream is not already
            // opened when this object is instantiated, then the code that opens
            // the stream should also set the character stream on this object.
            // Also, the encoding of the byte stream used by the reader should
            // also be set on this object, if known.
            // </summary>
            // <param name="charStream">The new character stream.</param>
            // <seealso cref="SetEncoding"/>
            set
            {
                fCharStream = value;
            }
        }

        // setEncoding(String)
        /// <summary>Returns the encoding of the stream, or null if not known.</summary>
        public virtual string Encoding
        {
            get
            {
                return fEncoding;
            }
            // <summary>Sets the encoding of the stream.</summary>
            // <param name="encoding">The new encoding.</param>
            set
            {
                fEncoding = value;
            }
        }

        // getEncoding():String
    }
}
