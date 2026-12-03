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
// (org/apache/xerces/util/SAXInputSource.java, commit d1046958).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>An <c>XMLInputSource</c> analogue to <c>javax.xml.transform.sax.SAXSource</c>.</summary>
    public sealed class SAXInputSource : XMLInputSource
    {
        private XMLReader fXMLReader;

        private InputSource fInputSource;

        public SAXInputSource() : this(null)
        {
        }

        public SAXInputSource(InputSource inputSource) : this(null, inputSource)
        {
        }

        public SAXInputSource(XMLReader reader, InputSource inputSource) : base(inputSource != null ? inputSource.PublicId : null, inputSource != null ? inputSource.SystemId : null, null)
        {

            if (inputSource != null) {
                ByteStream = inputSource.ByteStream;
                CharacterStream = inputSource.CharacterStream;
                Encoding = inputSource.Encoding;
            }
            fInputSource = inputSource;
            fXMLReader = reader;
        }

        public XMLReader XMLReader
        {
            get
            {
                return fXMLReader;
            }
            set
            {
                fXMLReader = value;
            }
        }

        public InputSource InputSource
        {
            get
            {
                return fInputSource;
            }
            set
            {
                if (value != null) {
                    PublicId = value.PublicId;
                    SystemId = value.SystemId;
                    ByteStream = value.ByteStream;
                    CharacterStream = value.CharacterStream;
                    Encoding = value.Encoding;
                }
                else {
                    PublicId = null;
                    SystemId = null;
                    ByteStream = null;
                    CharacterStream = null;
                    Encoding = null;
                }
                fInputSource = value;
            }
        }

        /// <summary>Sets the public identifier.</summary>
        /// <param name="publicId">The new public identifier.</param>
        public override string PublicId
        {
            get
            {
                return base.PublicId;
            }
            set
            {
                base.PublicId = value;
                if (fInputSource == null) {
                    fInputSource = new InputSource();
                }
                fInputSource.PublicId = value;
            }
        }

        // setPublicId(String)
        /// <summary>Sets the system identifier.</summary>
        /// <param name="systemId">The new system identifier.</param>
        public override string SystemId
        {
            get
            {
                return base.SystemId;
            }
            set
            {
                base.SystemId = value;
                if (fInputSource == null) {
                    fInputSource = new InputSource();
                }
                fInputSource.SystemId = value;
            }
        }

        // setSystemId(String)
        /// <summary>
        /// Sets the byte stream. If the byte stream is not already opened
        /// when this object is instantiated, then the code that opens the
        /// stream should also set the byte stream on this object. Also, if
        /// the encoding is auto-detected, then the encoding should also be
        /// set on this object.
        /// </summary>
        /// <param name="byteStream">The new byte stream.</param>
        public override Stream ByteStream
        {
            get
            {
                return base.ByteStream;
            }
            set
            {
                base.ByteStream = value;
                if (fInputSource == null) {
                    fInputSource = new InputSource();
                }
                fInputSource.ByteStream = value;
            }
        }

        // setByteStream(InputStream)
        /// <summary>
        /// Sets the character stream. If the character stream is not already
        /// opened when this object is instantiated, then the code that opens
        /// the stream should also set the character stream on this object.
        /// Also, the encoding of the byte stream used by the reader should
        /// also be set on this object, if known.
        /// </summary>
        /// <param name="charStream">The new character stream.</param>
        /// <seealso cref="SetEncoding"/>
        public override TextReader CharacterStream
        {
            get
            {
                return base.CharacterStream;
            }
            set
            {
                base.CharacterStream = value;
                if (fInputSource == null) {
                    fInputSource = new InputSource();
                }
                fInputSource.CharacterStream = value;
            }
        }

        // setCharacterStream(Reader)
        /// <summary>Sets the encoding of the stream.</summary>
        /// <param name="encoding">The new encoding.</param>
        public override string Encoding
        {
            get
            {
                return base.Encoding;
            }
            set
            {
                base.Encoding = value;
                if (fInputSource == null) {
                    fInputSource = new InputSource();
                }
                fInputSource.Encoding = value;
            }
        }

        // setEncoding(String)
    }
}
