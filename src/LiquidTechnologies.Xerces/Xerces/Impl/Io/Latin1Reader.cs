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
// (org/apache/xerces/impl/io/Latin1Reader.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Io
{
    /// <summary>Reader for the ISO-8859-1 encoding.</summary>
    public sealed class Latin1Reader : JavaReader
    {
        //
        // Constants
        //
        /// <summary>Default byte buffer size (2048).</summary>
        public const int DEFAULT_BUFFER_SIZE = 2048;

        //
        // Data
        //
        /// <summary>Input stream.</summary>
        internal readonly Stream fInputStream;

        /// <summary>Byte buffer.</summary>
        internal readonly byte[] fBuffer;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs an ISO-8859-1 reader from the specified input stream
        /// using the default buffer size.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        public Latin1Reader(Stream inputStream) : this(inputStream, DEFAULT_BUFFER_SIZE)
        {
        }

        // <init>(InputStream)
        /// <summary>
        /// Constructs an ISO-8859-1 reader from the specified input stream
        /// and buffer size.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="size">The initial buffer size.</param>
        public Latin1Reader(Stream inputStream, int size) : this(inputStream, new byte[size])
        {
        }

        // <init>(InputStream, int)
        /// <summary>Constructs an ISO-8859-1 reader from the specified input stream and buffer.</summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="buffer">The byte buffer.</param>
        public Latin1Reader(Stream inputStream, byte[] buffer)
        {
            fInputStream = inputStream;
            fBuffer = buffer;
        }

        // <init>(InputStream, byte[])
        
        //
        // Reader methods
        //
        /// <summary>
        /// Read a single character. This method will block until a character is
        /// available, an I/O error occurs, or the end of the stream is reached.
        ///
        ///  Subclasses that intend to support efficient single-character input
        /// should override this method.
        /// </summary>
        /// <returns>
        /// The character read, as an integer in the range 0 to 255
        ///             (<c>0x00-0xff</c>), or -1 if the end of the stream has
        ///             been reached
        /// </returns>
        /// <exception cref="IOException">If an I/O error occurs</exception>
        public override int Read()
        {
            return fInputStream.ReadByte();
        }

        // read():int
        /// <summary>
        /// Read characters into a portion of an array.  This method will block
        /// until some input is available, an I/O error occurs, or the end of the
        /// stream is reached.
        /// </summary>
        /// <param name="ch">Destination buffer</param>
        /// <param name="offset">Offset at which to start storing characters</param>
        /// <param name="length">Maximum number of characters to read</param>
        /// <returns>
        /// The number of characters read, or -1 if the end of the
        ///             stream has been reached
        /// </returns>
        /// <exception cref="IOException">If an I/O error occurs</exception>
        public override int Read(char[] ch, int offset, int length)
        {
            if (length > fBuffer.Length) {
                length = fBuffer.Length;
            }
            int count = fInputStream.Read(fBuffer, 0, length);
            for (int i = 0; i < count; ++i) {
                ch[offset + i] = (char) (fBuffer[i] & 0xff);
            }
            return count;
        }

        // read(char[],int,int)
        /// <summary>
        /// Skip characters.  This method will block until some characters are
        /// available, an I/O error occurs, or the end of the stream is reached.
        /// </summary>
        /// <param name="n">The number of characters to skip</param>
        /// <returns>The number of characters actually skipped</returns>
        /// <exception cref="IOException">If an I/O error occurs</exception>
        public override long Skip(long n)
        {
            return fInputStream.Skip(n);
        }

        // skip(long):long
        /// <summary>Tell whether this stream is ready to be read.</summary>
        /// <returns>
        /// True if the next read() is guaranteed not to block for input,
        /// false otherwise.  Note that returning false does not guarantee that the
        /// next read will block.
        /// </returns>
        /// <exception cref="IOException">If an I/O error occurs</exception>
        public override bool Ready()
        {
            return false;
        }

        // ready()
        /// <summary>Tell whether this stream supports the mark() operation.</summary>
        public override bool MarkSupported()
        {
            return fInputStream.MarkSupported();
        }

        // markSupported()
        /// <summary>
        /// Mark the present position in the stream.  Subsequent calls to reset()
        /// will attempt to reposition the stream to this point.  Not all
        /// character-input streams support the mark() operation.
        /// </summary>
        /// <param name="readAheadLimit">
        /// Limit on the number of characters that may be
        ///                         read while still preserving the mark.  After
        ///                         reading this many characters, attempting to
        ///                         reset the stream may fail.
        /// </param>
        /// <exception cref="IOException">
        /// If the stream does not support mark(),
        ///                          or if some other I/O error occurs
        /// </exception>
        public override void Mark(int readAheadLimit)
        {
            fInputStream.Mark(readAheadLimit);
        }

        // mark(int)
        /// <summary>
        /// Reset the stream.  If the stream has been marked, then attempt to
        /// reposition it at the mark.  If the stream has not been marked, then
        /// attempt to reset it in some way appropriate to the particular stream,
        /// for example by repositioning it to its starting point.  Not all
        /// character-input streams support the reset() operation, and some support
        /// reset() without supporting mark().
        /// </summary>
        /// <exception cref="IOException">
        /// If the stream has not been marked,
        ///                          or if the mark has been invalidated,
        ///                          or if the stream does not support reset(),
        ///                          or if some other I/O error occurs
        /// </exception>
        public override void Reset()
        {
            fInputStream.Reset();
        }

        // reset()
        /// <summary>
        /// Close the stream.  Once a stream has been closed, further read(),
        /// ready(), mark(), or reset() invocations will throw an IOException.
        /// Closing a previously-closed stream, however, has no effect.
        /// </summary>
        /// <exception cref="IOException">If an I/O error occurs</exception>
        public override void Close()
        {
            fInputStream.Close();
        }

        // close()
    }
}
