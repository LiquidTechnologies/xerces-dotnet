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
// (org/apache/xerces/impl/io/UTF16Reader.java, commit d1046958).

using System;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Io
{
    /// <summary>A UTF-16 reader. Can also be used for UCS-2 (i.e. ISO-10646-UCS-2).</summary>
    public sealed class UTF16Reader : JavaReader
    {
        //
        // Constants
        //
        /// <summary>Default byte buffer size (4096).</summary>
        public const int DEFAULT_BUFFER_SIZE = 4096;

        //
        // Data
        //
        /// <summary>Input stream.</summary>
        internal readonly Stream fInputStream;

        /// <summary>Byte buffer.</summary>
        internal readonly byte[] fBuffer;

        /// <summary>Endianness.</summary>
        internal readonly bool fIsBigEndian;

        // message formatter; used to produce localized exception messages
        private readonly MessageFormatter fFormatter;

        // Locale to use for messages
        private readonly CultureInfo fLocale;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs a UTF-16 reader from the specified input stream
        /// using the default buffer size. Primarily for testing.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="isBigEndian">The byte order.</param>
        public UTF16Reader(Stream inputStream, bool isBigEndian) : this(inputStream, DEFAULT_BUFFER_SIZE, isBigEndian, new XMLMessageFormatter(), CultureInfo.CurrentCulture)
        {
        }

        // <init>(InputStream, boolean)
        /// <summary>
        /// Constructs a UTF-16 reader from the specified input stream
        /// using the default buffer size and the given MessageFormatter.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="isBigEndian">The byte order.</param>
        public UTF16Reader(Stream inputStream, bool isBigEndian, MessageFormatter messageFormatter, CultureInfo locale) : this(inputStream, DEFAULT_BUFFER_SIZE, isBigEndian, messageFormatter, locale)
        {
        }

        // <init>(InputStream, boolean, MessageFormatter, Locale)
        /// <summary>
        /// Constructs a UTF-16 reader from the specified input stream
        /// and buffer size and given MessageFormatter.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="size">The initial buffer size.</param>
        /// <param name="isBigEndian">The byte order.</param>
        /// <param name="messageFormatter">Given MessageFormatter</param>
        /// <param name="locale">Locale to use for messages</param>
        public UTF16Reader(Stream inputStream, int size, bool isBigEndian, MessageFormatter messageFormatter, CultureInfo locale) : this(inputStream, new byte[size], isBigEndian, messageFormatter, locale)
        {
        }

        // <init>(InputStream, int, boolean, MessageFormatter, Locale)
        /// <summary>
        /// Constructs a UTF-16 reader from the specified input stream,
        /// buffer and MessageFormatter.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="buffer">The byte buffer.</param>
        /// <param name="isBigEndian">The byte order.</param>
        /// <param name="messageFormatter">Given MessageFormatter</param>
        /// <param name="locale">Locale to use for messages</param>
        public UTF16Reader(Stream inputStream, byte[] buffer, bool isBigEndian, MessageFormatter messageFormatter, CultureInfo locale)
        {
            fInputStream = inputStream;
            fBuffer = buffer;
            fIsBigEndian = isBigEndian;
            fFormatter = messageFormatter;
            fLocale = locale;
        }

        // <init>(InputStream, byte[], boolean, MessageFormatter, Locale)
        
        //
        // Reader methods
        //
        /// <summary>
        /// Read a single character.  This method will block until a character is
        /// available, an I/O error occurs, or the end of the stream is reached.
        ///
        ///  Subclasses that intend to support efficient single-character input
        /// should override this method.
        /// </summary>
        /// <returns>
        /// The character read, as an integer in the range 0 to 65535
        ///             (<c>0x00-0xffff</c>), or -1 if the end of the stream has
        ///             been reached
        /// </returns>
        /// <exception cref="IOException">If an I/O error occurs</exception>
        public override int Read()
        {
            int b0 = fInputStream.ReadByte();
            if (b0 == -1) {
                return -1;
            }
            int b1 = fInputStream.ReadByte();
            if (b1 == -1) {
                ExpectedTwoBytes();
            }
            // UTF-16BE
            if (fIsBigEndian) {
                return (b0 << 8) | b1;
            }
            // UTF-16LE
            return (b1 << 8) | b0;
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
            int byteLength = length << 1;
            if (byteLength > fBuffer.Length) {
                byteLength = fBuffer.Length;
            }
            int byteCount = fInputStream.Read(fBuffer, 0, byteLength);
            if (byteCount <= 0) { // PORT: .NET read returns 0 at end of input (Java: -1)
                return 0;
            }
            // If an odd number of bytes were read, we still need to read one more.
            if ((byteCount & 1) != 0) {
                int b = fInputStream.ReadByte();
                if (b == -1) {
                    ExpectedTwoBytes();
                }
                fBuffer[byteCount++] = (byte) b;
            }
            int charCount = byteCount >> 1;
            if (fIsBigEndian) {
                ProcessBE(ch, offset, charCount);
            }
            else {
                ProcessLE(ch, offset, charCount);
            }
            return charCount;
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
            long bytesSkipped = fInputStream.Skip(n << 1);
            if ((bytesSkipped & 1) != 0) {
                int b = fInputStream.ReadByte();
                if (b == -1) {
                    ExpectedTwoBytes();
                }
                ++bytesSkipped;
            }
            return bytesSkipped >> 1;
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
            return false;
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
            throw new IOException(fFormatter.FormatMessage(fLocale, "OperationNotSupported", new object[]{"mark()", "UTF-16"}));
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
        
        //
        // Private methods
        //
        /// <summary>Decodes UTF-16BE *</summary>
        private void ProcessBE(char[] ch, int offset, int count)
        {
            int curPos = 0;
            for (int i = 0; i < count; ++i) {
                int b0 = fBuffer[curPos++] & 0xff;
                int b1 = fBuffer[curPos++] & 0xff;
                ch[offset++] = (char) ((b0 << 8) | b1);
            }
        }

        // processBE(char[],int,int)
        /// <summary>Decodes UTF-16LE *</summary>
        private void ProcessLE(char[] ch, int offset, int count)
        {
            int curPos = 0;
            for (int i = 0; i < count; ++i) {
                int b0 = fBuffer[curPos++] & 0xff;
                int b1 = fBuffer[curPos++] & 0xff;
                ch[offset++] = (char) ((b1 << 8) | b0);
            }
        }

        // processLE(char[],int,int)
        /// <summary>Throws an exception for expected byte.</summary>
        private void ExpectedTwoBytes()
        {
            throw new MalformedByteSequenceException(fFormatter,
                fLocale,
                XMLMessageFormatter.XML_DOMAIN,
                "ExpectedByte",
                new object[] {"2", "2"});
        }

        // expectedTwoBytes()
    }
}
