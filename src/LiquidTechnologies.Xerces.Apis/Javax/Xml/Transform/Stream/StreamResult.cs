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

// $Id: StreamResult.java 829970 2009-10-26 21:15:29Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/stream/StreamResult.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.ResultConstants;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream
{
    /// <summary>
    /// Acts as an holder for a transformation result,
    /// which may be XML, plain Text, HTML, or some other form of markup.
    /// </summary>
    public class StreamResult : Result
    {
        /// <summary>
        /// If <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerFactory.GetFeature"/>
        /// returns true when passed this value as an argument,
        /// the Transformer supports Result output of this type.
        /// </summary>
        public const string FEATURE = "http://javax.xml.transform.stream.StreamResult/feature";

        /// <summary>Zero-argument default constructor.</summary>
        public StreamResult()
        {
        }

        /// <summary>
        /// Construct a StreamResult from a byte stream.  Normally,
        /// a stream should be used rather than a reader, so that
        /// the transformer may use instructions contained in the
        /// transformation instructions to control the encoding.
        /// </summary>
        /// <param name="outputStream">A valid OutputStream reference.</param>
        public StreamResult(System.IO.Stream? outputStream)
        {
            OutputStream = outputStream;
        }

        /// <summary>
        /// Construct a StreamResult from a character stream.  Normally,
        /// a stream should be used rather than a reader, so that
        /// the transformer may use instructions contained in the
        /// transformation instructions to control the encoding.  However,
        /// there are times when it is useful to write to a character
        /// stream, such as when using a StringWriter.
        /// </summary>
        /// <param name="writer">A valid Writer reference.</param>
        public StreamResult(TextWriter? writer)
        {
            Writer = writer;
        }

        /// <summary>Construct a StreamResult from a URL.</summary>
        /// <param name="systemId">Must be a String that conforms to the URI syntax.</param>
        public StreamResult(string? systemId)
        {
            this.systemId = systemId;
        }

        /// <summary>Construct a StreamResult from a File.</summary>
        /// <param name="f">Must a non-null File reference.</param>
        public StreamResult(FileInfo f)
        {
            SetSystemId(f);
        }

        /// <summary>Get the byte stream that was set with setOutputStream.</summary>
        /// <returns>
        /// The byte stream that was set with setOutputStream, or null
        /// if setOutputStream or the ByteStream constructor was not called.
        /// </returns>
        public virtual System.IO.Stream? OutputStream
        {
            get
            {
                return outputStream;
            }
            // <summary>
            // Set the ByteStream that is to be written to.  Normally,
            // a stream should be used rather than a reader, so that
            // the transformer may use instructions contained in the
            // transformation instructions to control the encoding.
            // </summary>
            // <param name="outputStream">A valid OutputStream reference.</param>
            set
            {
                this.outputStream = value;
            }
        }

        /// <summary>Get the character stream that was set with setWriter.</summary>
        /// <returns>
        /// The character stream that was set with setWriter, or null
        /// if setWriter or the Writer constructor was not called.
        /// </returns>
        public virtual TextWriter? Writer
        {
            get
            {
                return writer;
            }
            // <summary>
            // Set the writer that is to receive the result.  Normally,
            // a stream should be used rather than a writer, so that
            // the transformer may use instructions contained in the
            // transformation instructions to control the encoding.  However,
            // there are times when it is useful to write to a writer,
            // such as when using a StringWriter.
            // </summary>
            // <param name="writer">A valid Writer reference.</param>
            set
            {
                this.writer = value;
            }
        }

        /// <summary>
        /// Set the system ID from a <c>File</c> reference.
        ///
        /// Note the use of <see cref="FileInfo.ToURI"/> and <see cref="FileInfo.ToURL"/>.
        /// <c>toURI()</c> is preferred and used if possible.
        /// To allow JAXP 1.3 to run on J2SE 1.3, <c>toURL()</c>
        /// is used if a <see cref="NoSuchMethodException"/> is thrown by the attempt
        /// to use <c>toURI()</c>.
        /// </summary>
        /// <param name="f">Must a non-null File reference.</param>
        public virtual void SetSystemId(FileInfo f)
        {
            this.systemId = FilePathToURI.Filepath2URI(f.FullName);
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
            // Set the systemID that may be used in association
            // with the byte or character stream, or, if neither is set, use
            // this value as a writeable URI (probably a file name).
            // </summary>
            // <param name="systemId">The system identifier as a URI string.</param>
            set
            {
                this.systemId = value;
            }
        }

        //////////////////////////////////////////////////////////////////////
        // Internal state.
        //////////////////////////////////////////////////////////////////////
        /// <summary>
        /// The systemID that may be used in association
        /// with the byte or character stream, or, if neither is set, use
        /// this value as a writeable URI (probably a file name).
        /// </summary>
        private string? systemId;

        /// <summary>The byte stream that is to be written to.</summary>
        private System.IO.Stream? outputStream;

        /// <summary>The character stream that is to be written to.</summary>
        private TextWriter? writer;
    }
}
