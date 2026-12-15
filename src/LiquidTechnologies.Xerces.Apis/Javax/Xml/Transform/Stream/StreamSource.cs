/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: StreamSource.java 829971 2009-10-26 21:15:39Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/stream/StreamSource.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream
{
    /// <summary>
    /// Acts as an holder for a transformation Source in the form
    /// of a stream of XML markup.
    ///
    /// <em>Note:</em> Due to their internal use of either a <see cref="TextReader"/> or <see cref="Stream"/> instance,
    /// <c>StreamSource</c> instances may only be used once.
    /// </summary>
    public class StreamSource : Source
    {
        /// <summary>
        /// If <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerFactory.GetFeature"/>
        /// returns true when passed this value as an argument,
        /// the Transformer supports Source input of this type.
        /// </summary>
        public const string FEATURE = "http://javax.xml.transform.stream.StreamSource/feature";

        /// <summary>
        /// Zero-argument default constructor.  If this constructor is used, and
        /// no Stream source is set using
        /// <see cref="SetInputStream(java.io.InputStream">inputStream)</see> or
        /// <see cref="SetReader(java.io.Reader">reader)</see>, then the
        /// <c>Transformer</c> will
        /// create an empty source <see cref="Stream"/> using
        /// <see cref="Stream.InputStream">new InputStream()</see>.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer.Transform"/>
        public StreamSource()
        {
        }

        /// <summary>
        /// Construct a StreamSource from a byte stream.  Normally,
        /// a stream should be used rather than a reader, so
        /// the XML parser can resolve character encoding specified
        /// by the XML declaration.
        ///
        /// If this constructor is used to process a stylesheet, normally
        /// setSystemId should also be called, so that relative URI references
        /// can be resolved.
        /// </summary>
        /// <param name="inputStream">A valid InputStream reference to an XML stream.</param>
        public StreamSource(System.IO.Stream? inputStream)
        {
            InputStream = inputStream;
        }

        /// <summary>
        /// Construct a StreamSource from a byte stream.  Normally,
        /// a stream should be used rather than a reader, so that
        /// the XML parser can resolve character encoding specified
        /// by the XML declaration.
        ///
        /// This constructor allows the systemID to be set in addition
        /// to the input stream, which allows relative URIs
        /// to be processed.
        /// </summary>
        /// <param name="inputStream">A valid InputStream reference to an XML stream.</param>
        /// <param name="systemId">Must be a String that conforms to the URI syntax.</param>
        public StreamSource(System.IO.Stream? inputStream, string? systemId)
        {
            InputStream = inputStream;
            SystemId = systemId;
        }

        /// <summary>
        /// Construct a StreamSource from a character reader.  Normally,
        /// a stream should be used rather than a reader, so that
        /// the XML parser can resolve character encoding specified
        /// by the XML declaration.  However, in many cases the encoding
        /// of the input stream is already resolved, as in the case of
        /// reading XML from a StringReader.
        /// </summary>
        /// <param name="reader">A valid Reader reference to an XML character stream.</param>
        public StreamSource(TextReader? reader)
        {
            Reader = reader;
        }

        /// <summary>
        /// Construct a StreamSource from a character reader.  Normally,
        /// a stream should be used rather than a reader, so that
        /// the XML parser may resolve character encoding specified
        /// by the XML declaration.  However, in many cases the encoding
        /// of the input stream is already resolved, as in the case of
        /// reading XML from a StringReader.
        /// </summary>
        /// <param name="reader">A valid Reader reference to an XML character stream.</param>
        /// <param name="systemId">Must be a String that conforms to the URI syntax.</param>
        public StreamSource(TextReader? reader, string? systemId)
        {
            Reader = reader;
            SystemId = systemId;
        }

        /// <summary>Construct a StreamSource from a URL.</summary>
        /// <param name="systemId">Must be a String that conforms to the URI syntax.</param>
        public StreamSource(string? systemId)
        {
            this.systemId = systemId;
        }

        /// <summary>Construct a StreamSource from a File.</summary>
        /// <param name="f">Must a non-null File reference.</param>
        public StreamSource(FileInfo f)
        {
            SetSystemId(f);
        }

        /// <summary>Get the byte stream that was set with setByteStream.</summary>
        /// <returns>
        /// The byte stream that was set with setByteStream, or null
        /// if setByteStream or the ByteStream constructor was not called.
        /// </returns>
        public virtual System.IO.Stream? InputStream
        {
            get
            {
                return inputStream;
            }
            // <summary>
            // Set the byte stream to be used as input.  Normally,
            // a stream should be used rather than a reader, so that
            // the XML parser can resolve character encoding specified
            // by the XML declaration.
            //
            // If this Source object is used to process a stylesheet, normally
            // setSystemId should also be called, so that relative URL references
            // can be resolved.
            // </summary>
            // <param name="inputStream">A valid InputStream reference to an XML stream.</param>
            set
            {
                this.inputStream = value;
            }
        }

        /// <summary>Get the character stream that was set with setReader.</summary>
        /// <returns>
        /// The character stream that was set with setReader, or null
        /// if setReader or the Reader constructor was not called.
        /// </returns>
        public virtual TextReader? Reader
        {
            get
            {
                return reader;
            }
            // <summary>
            // Set the input to be a character reader.  Normally,
            // a stream should be used rather than a reader, so that
            // the XML parser can resolve character encoding specified
            // by the XML declaration.  However, in many cases the encoding
            // of the input stream is already resolved, as in the case of
            // reading XML from a StringReader.
            // </summary>
            // <param name="reader">A valid Reader reference to an XML CharacterStream.</param>
            set
            {
                this.reader = value;
            }
        }

        /// <summary>Get the public identifier that was set with setPublicId.</summary>
        /// <returns>
        /// The public identifier that was set with setPublicId, or null
        /// if setPublicId was not called.
        /// </returns>
        public virtual string? PublicId
        {
            get
            {
                return publicId;
            }
            // <summary>
            // Set the public identifier for this Source.
            //
            // The public identifier is always optional: if the application
            // writer includes one, it will be provided as part of the
            // location information.
            // </summary>
            // <param name="publicId">The public identifier as a string.</param>
            set
            {
                this.publicId = value;
            }
        }

        /// <summary>Get the system identifier that was set with setSystemId.</summary>
        /// <returns>
        /// The system identifier that was set with setSystemId, or null
        /// if setSystemId was not called.
        /// </returns>
        public virtual string? SystemId
        {
            get
            {
                return systemId;
            }
            // <summary>
            // Set the system identifier for this Source.
            //
            // The system identifier is optional if there is a byte stream
            // or a character stream, but it is still useful to provide one,
            // since the application can use it to resolve relative URIs
            // and can include it in error messages and warnings (the parser
            // will attempt to open a connection to the URI only if
            // there is no byte stream or character stream specified).
            // </summary>
            // <param name="systemId">The system identifier as a URL string.</param>
            set
            {
                this.systemId = value;
            }
        }

        /// <summary>Set the system ID from a File reference.</summary>
        /// <param name="f">Must a non-null File reference.</param>
        public virtual void SetSystemId(FileInfo f)
        {
            this.systemId = FilePathToURI.Filepath2URI(f.FullName);
        }

        //////////////////////////////////////////////////////////////////////
        // Internal state.
        //////////////////////////////////////////////////////////////////////
        /// <summary>The public identifier for this input source, or null.</summary>
        private string? publicId;

        /// <summary>The system identifier as a URL string, or null.</summary>
        private string? systemId;

        /// <summary>The byte stream for this Source, or null.</summary>
        private System.IO.Stream? inputStream;

        /// <summary>The character stream for this Source, or null.</summary>
        private TextReader? reader;
    }
}
