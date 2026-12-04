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
// (socket/io/WrappedOutputStream.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Socket.Io
{
    /// <summary>
    /// This output stream works in conjunction with the WrappedInputStream
    /// to introduce a protocol for sending arbitrary length data in a
    /// uniform way. This output stream allows variable length data to be
    /// inserted into an existing output stream so that it can be read by
    /// an input stream without reading too many bytes (in case of buffering
    /// by the input stream).
    ///
    /// This output stream is used like any normal output stream. The protocol
    /// is introduced by the WrappedOutputStream and does not need to be known
    /// by the user of this class. However, for those that are interested, the
    /// method is described below.
    ///
    /// The output stream writes the requested bytes as packets of binary
    /// information. The packet consists of a header and payload. The header
    /// is two bytes of a single unsigned short (written in network order)
    /// that specifies the length of bytes in the payload. A header value of
    /// 0 indicates that the stream is "closed".
    ///
    /// <strong>Note:</strong> For this wrapped output stream to be used,
    /// the application <strong>must</strong> call <c>close()</c>
    /// to end the output.
    /// </summary>
    /// <seealso cref="WrappedInputStream"/>
    public class WrappedOutputStream : JavaFilterOutputStream
    {
        //
        // Constants
        //
        /// <summary>Default buffer size (1024).</summary>
        public const int DEFAULT_BUFFER_SIZE = 1024;

        //
        // Data
        //
        /// <summary>Buffer.</summary>
        protected internal byte[] fBuffer;

        /// <summary>Buffer position.</summary>
        protected internal int fPosition;

        /// <summary>
        /// Data output stream. This stream is used to output the block sizes
        /// into the data stream that are read by the WrappedInputStream.
        ///
        /// <strong>Note:</strong> The data output stream is only used for
        /// writing the byte count for performance reasons. We avoid the
        /// method indirection for writing the byte data.
        /// </summary>
        protected internal JavaDataOutputStream fDataOutputStream;

        //
        // Constructors
        //
        /// <summary>Constructs a wrapper for the given output stream.</summary>
        public WrappedOutputStream(Stream stream) : this(stream, DEFAULT_BUFFER_SIZE)
        {
        }

        // <init>(OutputStream)
        /// <summary>
        /// Constructs a wrapper for the given output stream with the
        /// given buffer size.
        /// </summary>
        public WrappedOutputStream(Stream stream, int bufferSize) : base(stream)
        {

            fBuffer = new byte[bufferSize];
            fDataOutputStream = new JavaDataOutputStream(stream);
        }

        // <init>(OutputStream)
        
        //
        // OutputStream methods
        //
        /// <summary>
        /// Writes a single byte to the output.
        ///
        /// <strong>Note:</strong> Single bytes written to the output stream
        /// will be buffered
        /// </summary>
        public override void Write(int b)
        {
            fBuffer[fPosition++] = (byte)b;
            if (fPosition == fBuffer.Length) {
                fPosition = 0;
                fDataOutputStream.WriteInt(fBuffer.Length);
                base.@out.Write(fBuffer, 0, fBuffer.Length);
            }
        }

        // write(int)
        /// <summary>Writes an array of bytes to the output.</summary>
        public override void Write(byte[] b, int offset, int length)
        {

            // flush existing buffer
            if (fPosition > 0) {
                Flush0();
            }

            // write header followed by actual bytes
            fDataOutputStream.WriteInt(length);
            base.@out.Write(b, offset, length);
        }

        // write(byte[])
        /// <summary>
        /// Flushes the output buffer, writing all bytes currently in
        /// the buffer to the output.
        /// </summary>
        public override void Flush()
        {
            Flush0();
            base.@out.Flush();
        }

        // flush()
        /// <summary>
        /// Closes the output stream. This method <strong>must</strong> be
        /// called when done writing all data to the output stream.
        ///
        /// <strong>Note:</strong> This method does <em>not</em> close the
        /// actual output stream, only makes the input stream see the stream
        /// closed. Do not write bytes after closing the output stream.
        /// </summary>
        public override void Close()
        {
            Flush0();
            fDataOutputStream.WriteInt(0);
            base.@out.Flush();
        }

        // close()
        
        //
        // Protected methods
        //
        /// <summary>
        /// Flushes the output buffer, writing all bytes currently in
        /// the buffer to the output. This method does not call the
        /// flush() method of the output stream; it merely writes the
        /// remaining bytes in the buffer.
        /// </summary>
        public virtual void Flush0()
        {
            int length = fPosition;
            fPosition = 0;
            if (length > 0) {
                fDataOutputStream.WriteInt(length);
                base.@out.Write(fBuffer, 0, length);
            }
        }

        // flush0()
    }
}
