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
// (org/apache/xerces/impl/io/UTF8Reader.java, commit 12a1d295).

using System;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Io
{
    /// <summary>A UTF-8 reader.</summary>
    public sealed class UTF8Reader : JavaReader
    {
        //
        // Constants
        //
        /// <summary>Default byte buffer size (2048).</summary>
        public const int DEFAULT_BUFFER_SIZE = 2048;

        // debugging
        /// <summary>Debug read.</summary>
        private static readonly bool DEBUG_READ = false;

        //
        // Data
        //
        /// <summary>Input stream.</summary>
        internal readonly Stream fInputStream;

        /// <summary>Byte buffer.</summary>
        internal readonly byte[] fBuffer;

        /// <summary>Offset into buffer.</summary>
        internal int fOffset;

        /// <summary>Surrogate character.</summary>
        private int fSurrogate = -1;

        // message formatter; used to produce localized
        // exception messages
        private readonly MessageFormatter fFormatter;

        //Locale to use for messages
        private readonly CultureInfo fLocale;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs a UTF-8 reader from the specified input stream
        /// using the default buffer size.  Primarily for testing.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        public UTF8Reader(Stream inputStream) : this(inputStream, DEFAULT_BUFFER_SIZE, new XMLMessageFormatter(), CultureInfo.CurrentCulture)
        {
        }

        // <init>(InputStream, MessageFormatter)
        /// <summary>
        /// Constructs a UTF-8 reader from the specified input stream
        /// using the default buffer size and the given MessageFormatter.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="messageFormatter">given MessageFormatter</param>
        /// <param name="locale">Locale to use for messages</param>
        public UTF8Reader(Stream inputStream, MessageFormatter messageFormatter, CultureInfo locale) : this(inputStream, DEFAULT_BUFFER_SIZE, messageFormatter, locale)
        {
        }

        // <init>(InputStream, MessageFormatter, Locale)
        /// <summary>
        /// Constructs a UTF-8 reader from the specified input stream,
        /// buffer size and MessageFormatter.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="size">The initial buffer size.</param>
        /// <param name="messageFormatter">the formatter for localizing/formatting errors.</param>
        /// <param name="locale">the Locale to use for messages</param>
        public UTF8Reader(Stream inputStream, int size, MessageFormatter messageFormatter, CultureInfo locale) : this(inputStream, new byte[size], messageFormatter, locale)
        {
        }

        // <init>(InputStream, int, MessageFormatter, Locale)
        /// <summary>
        /// Constructs a UTF-8 reader from the specified input stream,
        /// buffer and MessageFormatter.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="buffer">The byte buffer.</param>
        /// <param name="messageFormatter">the formatter for localizing/formatting errors.</param>
        /// <param name="locale">the Locale to use for messages</param>
        public UTF8Reader(Stream inputStream, byte[] buffer, MessageFormatter messageFormatter, CultureInfo locale)
        {
            fInputStream = inputStream;
            fBuffer = buffer;
            fFormatter = messageFormatter;
            fLocale = locale;
        }

        // <init>(InputStream, byte[], MessageFormatter, Locale)
        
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
        /// The character read, as an integer in the range 0 to 16383
        ///             (<c>0x00-0xffff</c>), or -1 if the end of the stream has
        ///             been reached
        /// </returns>
        /// <exception cref="IOException">If an I/O error occurs</exception>
        public override int Read()
        {

            // decode character
            int c = fSurrogate;
            if (fSurrogate == -1) {
                // NOTE: We use the index into the buffer if there are remaining
                //       bytes from the last block read. -Ac
                int index = 0;

                // get first byte
                int b0 = index == fOffset
                       ? fInputStream.ReadByte() : fBuffer[index++] & 0x00FF;
                if (b0 == -1) {
                    return -1;
                }

                // UTF-8:   [0xxx xxxx]
                // Unicode: [0000 0000] [0xxx xxxx]
                if (b0 < 0x80) {
                    c = (char)b0;
                }

                // UTF-8:   [110y yyyy] [10xx xxxx]
                // Unicode: [0000 0yyy] [yyxx xxxx]
                else if ((b0 & 0xE0) == 0xC0 && (b0 & 0x1E) != 0) {
                    int b1 = index == fOffset
                           ? fInputStream.ReadByte() : fBuffer[index++] & 0x00FF;
                    if (b1 == -1) {
                        ExpectedByte(2, 2);
                    }
                    if ((b1 & 0xC0) != 0x80) {
                        InvalidByte(2, 2, b1);
                    }
                    c = ((b0 << 6) & 0x07C0) | (b1 & 0x003F);
                }

                // UTF-8:   [1110 zzzz] [10yy yyyy] [10xx xxxx]
                // Unicode: [zzzz yyyy] [yyxx xxxx]
                else if ((b0 & 0xF0) == 0xE0) {
                    int b1 = index == fOffset
                           ? fInputStream.ReadByte() : fBuffer[index++] & 0x00FF;
                    if (b1 == -1) {
                        ExpectedByte(2, 3);
                    }
                    if ((b1 & 0xC0) != 0x80
                        || (b0 == 0xED && b1 >= 0xA0)
                        || ((b0 & 0x0F) == 0 && (b1 & 0x20) == 0)) {
                        InvalidByte(2, 3, b1);
                    }
                    int b2 = index == fOffset
                           ? fInputStream.ReadByte() : fBuffer[index++] & 0x00FF;
                    if (b2 == -1) {
                        ExpectedByte(3, 3);
                    }
                    if ((b2 & 0xC0) != 0x80) {
                        InvalidByte(3, 3, b2);
                    }
                    c = ((b0 << 12) & 0xF000) | ((b1 << 6) & 0x0FC0) |
                        (b2 & 0x003F);
                }

                // UTF-8:   [1111 0uuu] [10uu zzzz] [10yy yyyy] [10xx xxxx]*
                // Unicode: [1101 10ww] [wwzz zzyy] (high surrogate)
                //          [1101 11yy] [yyxx xxxx] (low surrogate)
                //          * uuuuu = wwww + 1
                else if ((b0 & 0xF8) == 0xF0) {
                    int b1 = index == fOffset
                           ? fInputStream.ReadByte() : fBuffer[index++] & 0x00FF;
                    if (b1 == -1) {
                        ExpectedByte(2, 4);
                    }
                    if ((b1 & 0xC0) != 0x80
                        || ((b1 & 0x30) == 0 && (b0 & 0x07) == 0)) {
                        InvalidByte(2, 3, b1);
                    }
                    int b2 = index == fOffset
                           ? fInputStream.ReadByte() : fBuffer[index++] & 0x00FF;
                    if (b2 == -1) {
                        ExpectedByte(3, 4);
                    }
                    if ((b2 & 0xC0) != 0x80) {
                        InvalidByte(3, 3, b2);
                    }
                    int b3 = index == fOffset
                           ? fInputStream.ReadByte() : fBuffer[index++] & 0x00FF;
                    if (b3 == -1) {
                        ExpectedByte(4, 4);
                    }
                    if ((b3 & 0xC0) != 0x80) {
                        InvalidByte(4, 4, b3);
                    }
                    int uuuuu = ((b0 << 2) & 0x001C) | ((b1 >> 4) & 0x0003);
                    if (uuuuu > 0x10) {
                        InvalidSurrogate(uuuuu);
                    }
                    int wwww = uuuuu - 1;
                    int hs = 0xD800 |
                             ((wwww << 6) & 0x03C0) | ((b1 << 2) & 0x003C) |
                             ((b2 >> 4) & 0x0003);
                    int ls = 0xDC00 | ((b2 << 6) & 0x03C0) | (b3 & 0x003F);
                    c = hs;
                    fSurrogate = ls;
                }

                // error
                else {
                    InvalidByte(1, 1, b0);
                }
            }

            // use surrogate
            else {
                fSurrogate = -1;
            }

            // return character
            if (DEBUG_READ) {
                Console.Out.WriteLine("read(): 0x"+JavaInteger.ToHexString(c));
            }
            return c;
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
            if (length == 0) {
                return 0;
            }

            // read bytes
            int @out = offset;
            int surrogateOffset = 0;
            int count = 0;
            if (fOffset == 0) {
                // adjust length to read
                if (length > fBuffer.Length) {
                    length = fBuffer.Length;
                }

                // handle surrogate
                if (fSurrogate != -1) {
                    ch[@out++] = (char)fSurrogate;
                    fSurrogate = -1;
                    surrogateOffset++;
                    length--;
                    if (length == 0) {
                        return 1;
                    }
                }

                // perform read operation
                count = fInputStream.Read(fBuffer, 0, length);
                if (count <= 0) { // PORT: .NET read returns 0 at end of input (Java: -1)
                    return surrogateOffset;
                }
                count += @out - offset;
            }

            // skip read; last character was in error
            // NOTE: Having an offset value other than zero means that there was
            //       an error in the last character read. In this case, we have
            //       skipped the read so we don't consume any bytes past the
            //       error. By signalling the error on the next block read we
            //       allow the method to return the most valid characters that
            //       it can on the previous block read. -Ac
            else {
                count = fOffset;
                fOffset = 0;
            }

            // convert bytes to characters
            int total = count - surrogateOffset;
            int end = offset + length + surrogateOffset;
            int @in;
            byte byte1;
            // PORT: Java compares the signed byte with 0 ('byte1 >= byte0'); the buffer is unsigned here.
            for (@in = 0; @in < total; @in++) {
                byte1 = fBuffer[@in];
                if (byte1 < 0x80) {
                    ch[@out++] = (char)byte1;
                }
                else   {
                    break;
                }
            }
            for ( ; @in < total; @in++) {
                byte1 = fBuffer[@in];

                // UTF-8:   [0xxx xxxx]
                // Unicode: [0000 0000] [0xxx xxxx]
                if (byte1 < 0x80) {
                    ch[@out++] = (char)byte1;
                    continue;
                }

                // UTF-8:   [110y yyyy] [10xx xxxx]
                // Unicode: [0000 0yyy] [yyxx xxxx]
                int b0 = byte1 & 0x0FF;
                if ((b0 & 0xE0) == 0xC0 && (b0 & 0x1E) != 0) {
                    int b1 = -1;
                    if (++@in < total) {
                        b1 = fBuffer[@in] & 0x00FF;
                    }
                    else {
                        b1 = fInputStream.ReadByte();
                        if (b1 == -1) {
                            if (@out > offset) {
                                fBuffer[0] = (byte)b0;
                                fOffset = 1;
                                return @out - offset;
                            }
                            ExpectedByte(2, 2);
                        }
                        count++;
                    }
                    if ((b1 & 0xC0) != 0x80) {
                        if (@out > offset) {
                            fBuffer[0] = (byte)b0;
                            fBuffer[1] = (byte)b1;
                            fOffset = 2;
                            return @out - offset;
                        }
                        InvalidByte(2, 2, b1);
                    }
                    int c = ((b0 << 6) & 0x07C0) | (b1 & 0x003F);
                    ch[@out++] = (char)c;
                    count -= 1;
                    continue;
                }

                // UTF-8:   [1110 zzzz] [10yy yyyy] [10xx xxxx]
                // Unicode: [zzzz yyyy] [yyxx xxxx]
                if ((b0 & 0xF0) == 0xE0) {
                    int b1 = -1;
                    if (++@in < total) {
                        b1 = fBuffer[@in] & 0x00FF;
                    }
                    else {
                        b1 = fInputStream.ReadByte();
                        if (b1 == -1) {
                            if (@out > offset) {
                                fBuffer[0] = (byte)b0;
                                fOffset = 1;
                                return @out - offset;
                            }
                            ExpectedByte(2, 3);
                        }
                        count++;
                    }
                    if ((b1 & 0xC0) != 0x80
                        || (b0 == 0xED && b1 >= 0xA0)
                        || ((b0 & 0x0F) == 0 && (b1 & 0x20) == 0)) {
                        if (@out > offset) {
                            fBuffer[0] = (byte)b0;
                            fBuffer[1] = (byte)b1;
                            fOffset = 2;
                            return @out - offset;
                        }
                        InvalidByte(2, 3, b1);
                    }
                    int b2 = -1;
                    if (++@in < total) {
                        b2 = fBuffer[@in] & 0x00FF;
                    }
                    else {
                        b2 = fInputStream.ReadByte();
                        if (b2 == -1) {
                            if (@out > offset) {
                                fBuffer[0] = (byte)b0;
                                fBuffer[1] = (byte)b1;
                                fOffset = 2;
                                return @out - offset;
                            }
                            ExpectedByte(3, 3);
                        }
                        count++;
                    }
                    if ((b2 & 0xC0) != 0x80) {
                        if (@out > offset) {
                            fBuffer[0] = (byte)b0;
                            fBuffer[1] = (byte)b1;
                            fBuffer[2] = (byte)b2;
                            fOffset = 3;
                            return @out - offset;
                        }
                        InvalidByte(3, 3, b2);
                    }
                    int c = ((b0 << 12) & 0xF000) | ((b1 << 6) & 0x0FC0) |
                            (b2 & 0x003F);
                    ch[@out++] = (char)c;
                    count -= 2;
                    continue;
                }

                // UTF-8:   [1111 0uuu] [10uu zzzz] [10yy yyyy] [10xx xxxx]*
                // Unicode: [1101 10ww] [wwzz zzyy] (high surrogate)
                //          [1101 11yy] [yyxx xxxx] (low surrogate)
                //          * uuuuu = wwww + 1
                if ((b0 & 0xF8) == 0xF0) {
                    int b1 = -1;
                    if (++@in < total) {
                        b1 = fBuffer[@in] & 0x00FF;
                    }
                    else {
                        b1 = fInputStream.ReadByte();
                        if (b1 == -1) {
                            if (@out > offset) {
                                fBuffer[0] = (byte)b0;
                                fOffset = 1;
                                return @out - offset;
                            }
                            ExpectedByte(2, 4);
                        }
                        count++;
                    }
                    if ((b1 & 0xC0) != 0x80
                        || ((b1 & 0x30) == 0 && (b0 & 0x07) == 0)) {
                        if (@out > offset) {
                            fBuffer[0] = (byte)b0;
                            fBuffer[1] = (byte)b1;
                            fOffset = 2;
                            return @out - offset;
                        }
                        InvalidByte(2, 4, b1);
                    }
                    int b2 = -1;
                    if (++@in < total) {
                        b2 = fBuffer[@in] & 0x00FF;
                    }
                    else {
                        b2 = fInputStream.ReadByte();
                        if (b2 == -1) {
                            if (@out > offset) {
                                fBuffer[0] = (byte)b0;
                                fBuffer[1] = (byte)b1;
                                fOffset = 2;
                                return @out - offset;
                            }
                            ExpectedByte(3, 4);
                        }
                        count++;
                    }
                    if ((b2 & 0xC0) != 0x80) {
                        if (@out > offset) {
                            fBuffer[0] = (byte)b0;
                            fBuffer[1] = (byte)b1;
                            fBuffer[2] = (byte)b2;
                            fOffset = 3;
                            return @out - offset;
                        }
                        InvalidByte(3, 4, b2);
                    }
                    int b3 = -1;
                    if (++@in < total) {
                        b3 = fBuffer[@in] & 0x00FF;
                    }
                    else {
                        b3 = fInputStream.ReadByte();
                        if (b3 == -1) {
                            if (@out > offset) {
                                fBuffer[0] = (byte)b0;
                                fBuffer[1] = (byte)b1;
                                fBuffer[2] = (byte)b2;
                                fOffset = 3;
                                return @out - offset;
                            }
                            ExpectedByte(4, 4);
                        }
                        count++;
                    }
                    if ((b3 & 0xC0) != 0x80) {
                        if (@out > offset) {
                            fBuffer[0] = (byte)b0;
                            fBuffer[1] = (byte)b1;
                            fBuffer[2] = (byte)b2;
                            fBuffer[3] = (byte)b3;
                            fOffset = 4;
                            return @out - offset;
                        }
                        InvalidByte(4, 4, b2);
                    }

                    // decode bytes into surrogate characters
                    int uuuuu = ((b0 << 2) & 0x001C) | ((b1 >> 4) & 0x0003);
                    if (uuuuu > 0x10) {
                        InvalidSurrogate(uuuuu);
                    }
                    int wwww = uuuuu - 1;
                    int zzzz = b1 & 0x000F;
                    int yyyyyy = b2 & 0x003F;
                    int xxxxxx = b3 & 0x003F;
                    int hs = 0xD800 | ((wwww << 6) & 0x03C0) | (zzzz << 2) | (yyyyyy >> 4);
                    int ls = 0xDC00 | ((yyyyyy << 6) & 0x03C0) | xxxxxx;

                    // set characters
                    ch[@out++] = (char)hs;
                    count -= 2;
                    if (@out < end) {
                        ch[@out++] = (char)ls;
                    }
                    // reached the end of the char buffer; save low surrogate for the next read
                    else {
                        fSurrogate = ls;
                        --count;
                    }
                    continue;
                }

                // error
                if (@out > offset) {
                    fBuffer[0] = (byte)b0;
                    fOffset = 1;
                    return @out - offset;
                }
                InvalidByte(1, 1, b0);
            }

            // return number of characters converted
            if (DEBUG_READ) {
                Console.Out.WriteLine("read(char[],"+offset+','+length+"): count="+count);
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

            long remaining = n;
            char[] ch = new char[fBuffer.Length];
            do {
                int length = ch.Length < remaining ? ch.Length : (int)remaining;
                int count = Read(ch, 0, length);
                if (count > 0) {
                    remaining -= count;
                }
                else {
                    break;
                }
            } while (remaining > 0);

            long skipped = n - remaining;
            return skipped;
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
            throw new IOException(fFormatter.FormatMessage(fLocale, "OperationNotSupported", new object[]{"mark()", "UTF-8"}));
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
            fOffset = 0;
            fSurrogate = -1;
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
        /// <summary>Throws an exception for expected byte.</summary>
        private void ExpectedByte(int position, int count)
        {

            throw new MalformedByteSequenceException(fFormatter,
                fLocale,
                XMLMessageFormatter.XML_DOMAIN,
                "ExpectedByte",
                new object[] {JavaInteger.ToString(position), JavaInteger.ToString(count)});
        }

        // expectedByte(int,int)
        /// <summary>Throws an exception for invalid byte.</summary>
        private void InvalidByte(int position, int count, int c)
        {

            throw new MalformedByteSequenceException(fFormatter,
                fLocale,
                XMLMessageFormatter.XML_DOMAIN,
                "InvalidByte",
                new object [] {JavaInteger.ToString(position), JavaInteger.ToString(count)});
        }

        // invalidByte(int,int,int)
        /// <summary>Throws an exception for invalid surrogate bits.</summary>
        private void InvalidSurrogate(int uuuuu)
        {

            throw new MalformedByteSequenceException(fFormatter,
                fLocale,
                XMLMessageFormatter.XML_DOMAIN,
                "InvalidHighSurrogate",
                new object[] {JavaInteger.ToHexString(uuuuu)});
        }

        // invalidSurrogate(int)
    }
}
