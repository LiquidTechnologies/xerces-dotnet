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
// (org/apache/xerces/impl/io/UTF16ReaderTest.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Io
{
    /// <summary>
    /// This program tests the customized UTF-16 reader for the parser,
    /// comparing it with the platform UTF-16 reader.
    /// </summary>
    /// <remarks>
    /// PORT: Java's InputStreamReader(stream, "UnicodeBig"/"UnicodeLittle") is a StreamReader on
    /// UnicodeEncoding here. Bulk reads return 0 at the end of the input where Java returns -1
    /// (PortingConventions: EOF contract).
    /// </remarks>
    [TestFixture]
    public class UTF16ReaderTest
    {
        [Test]
        public void TestUTF16DecoderBigEndian()
        {
            TestUTF16Decoder(true);
        }

        [Test]
        public void TestUTF16DecoderLittleEndian()
        {
            TestUTF16Decoder(false);
        }

        private static void TestUTF16Decoder(bool isBigEndian)
        {
            const int BLOCK_READ_SIZE = 2048;
            Encoding encoding = new UnicodeEncoding(isBigEndian, false);

            // Test platform reference implementation of UTF-16 decoder
            // test character by character
            Stream stream = new UTF16Producer(isBigEndian);
            TextReader reader = new StreamReader(stream, encoding, false);
            TestCharByChar(reader);
            reader.Close();

            // test character array
            stream = new UTF16Producer(isBigEndian);
            reader = new StreamReader(stream, encoding, false);
            TestCharArray(reader, BLOCK_READ_SIZE);
            reader.Close();

            // Test custom implementation of UTF-16 decoder
            // test character by character
            stream = new UTF16Producer(isBigEndian);
            reader = new UTF16Reader(stream, isBigEndian);
            TestCharByChar(reader);
            reader.Close();

            // test character array
            stream = new UTF16Producer(isBigEndian);
            reader = new UTF16Reader(stream, isBigEndian);
            TestCharArray(reader, BLOCK_READ_SIZE);
            reader.Close();
        }

        private static void TestCharByChar(TextReader reader)
        {
            for (int i = 0; i < 0xD800; i++)
            {
                ClassicAssert.AreEqual(i, reader.Read(), "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0xE000; i < 0xFFFE; i++)
            {
                ClassicAssert.AreEqual(i, reader.Read(), "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0x10000; i < 0x110000; i++)
            {
                int uuuuu = (i >> 16) & 0x001F;
                int wwww = uuuuu - 1;
                int zzzz = (i >> 12) & 0x000F;
                int yyyyyy = (i >> 6) & 0x003F;
                int xxxxxx = i & 0x003F;
                int hs = 0xD800 | (wwww << 6) | (zzzz << 2) | (yyyyyy >> 4);
                int ls = 0xDC00 | ((yyyyyy << 6) & 0x03C0) | xxxxxx;
                ClassicAssert.AreEqual(hs, reader.Read(), "high surrogate mismatch");
                ClassicAssert.AreEqual(ls, reader.Read(), "low surrogate mismatch");
            }
            ClassicAssert.AreEqual(-1, reader.Read(), "Expected EOF");
        }

        private static void TestCharArray(TextReader reader, int size)
        {
            char[] ch = new char[size];
            int count = 0;
            int position = 0;

            for (int i = 0; i < 0xD800; i++)
            {
                if (position == count)
                {
                    count = reader.Read(ch, 0, ch.Length);
                    position = 0;
                }
                int c = ch[position++];
                ClassicAssert.AreEqual(i, c, "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0xE000; i < 0xFFFE; i++)
            {
                if (position == count)
                {
                    count = reader.Read(ch, 0, ch.Length);
                    position = 0;
                }
                int c = ch[position++];
                ClassicAssert.AreEqual(i, c, "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0x10000; i < 0x110000; i++)
            {
                int uuuuu = (i >> 16) & 0x001F;
                int wwww = uuuuu - 1;
                int zzzz = (i >> 12) & 0x000F;
                int yyyyyy = (i >> 6) & 0x003F;
                int xxxxxx = i & 0x003F;
                int hs = 0xD800 | (wwww << 6) | (zzzz << 2) | (yyyyyy >> 4);
                int ls = 0xDC00 | ((yyyyyy << 6) & 0x03C0) | xxxxxx;
                if (position == count)
                {
                    count = reader.Read(ch, 0, ch.Length);
                    position = 0;
                }
                int c = ch[position++];
                ClassicAssert.AreEqual(hs, c, "high surrogate mismatch");
                if (position == count)
                {
                    count = reader.Read(ch, 0, ch.Length);
                    position = 0;
                }
                c = ch[position++];
                ClassicAssert.AreEqual(ls, c, "low surrogate mismatch");
            }
            if (position == count)
            {
                count = reader.Read(ch, 0, ch.Length);
                position = 0;
            }
            ClassicAssert.AreEqual(0, count, "Expected EOF"); // PORT: Java -1
        }

        //
        // Classes
        //

        /// <summary>
        /// This classes produces a stream of UTF-16 byte sequences for all
        /// valid Unicode characters.
        /// </summary>
        public class UTF16Producer : JavaInputStream
        {
            //
            // Data
            //

            /// <summary>The current code point.</summary>
            private int fCodePoint;

            /// <summary>The current byte of the current code point.</summary>
            private int fByte;

            /// <summary>Endianness.</summary>
            private readonly bool fIsBigEndian;

            //
            // Constructors
            //

            public UTF16Producer(bool isBigEndian)
            {
                fIsBigEndian = isBigEndian;
            }

            //
            // InputStream methods
            //

            /// <summary>Reads the next character.</summary>
            public override int ReadByte()
            {
                if (fCodePoint < 0xFFFE)
                {
                    // skip surrogate blocks
                    if (fCodePoint == 0xD800)
                    {
                        fCodePoint = 0xE000;
                    }
                    switch (fByte)
                    {
                        case 0:
                        {
                            int b;
                            if (fIsBigEndian)
                            {
                                b = fCodePoint >> 8;
                            }
                            else
                            {
                                b = fCodePoint & 0xff;
                            }
                            fByte++;
                            return b;
                        }
                        case 1:
                        {
                            int b;
                            if (fIsBigEndian)
                            {
                                b = fCodePoint & 0xff;
                            }
                            else
                            {
                                b = fCodePoint >> 8;
                            }
                            fCodePoint++;
                            fByte = 0;
                            return b;
                        }
                        default:
                        {
                            throw new Exception("byte " + fByte + " of 2 byte UTF-8 sequence");
                        }
                    }
                }
                if (fCodePoint == 0xFFFE)
                {
                    fCodePoint = 0x10000;
                }
                if (fCodePoint < 0x110000)
                {
                    switch (fByte)
                    {
                        case 0:
                        {
                            int b;
                            if (fIsBigEndian)
                            {
                                b = XMLChar.HighSurrogate(fCodePoint) >> 8;
                            }
                            else
                            {
                                b = XMLChar.HighSurrogate(fCodePoint) & 0xff;
                            }
                            fByte++;
                            return b;
                        }
                        case 1:
                        {
                            int b;
                            if (fIsBigEndian)
                            {
                                b = XMLChar.HighSurrogate(fCodePoint) & 0xff;
                            }
                            else
                            {
                                b = XMLChar.HighSurrogate(fCodePoint) >> 8;
                            }
                            fByte++;
                            return b;
                        }
                        case 2:
                        {
                            int b;
                            if (fIsBigEndian)
                            {
                                b = XMLChar.LowSurrogate(fCodePoint) >> 8;
                            }
                            else
                            {
                                b = XMLChar.LowSurrogate(fCodePoint) & 0xff;
                            }
                            fByte++;
                            return b;
                        }
                        case 3:
                        {
                            int b;
                            if (fIsBigEndian)
                            {
                                b = XMLChar.LowSurrogate(fCodePoint) & 0xff;
                            }
                            else
                            {
                                b = XMLChar.LowSurrogate(fCodePoint) >> 8;
                            }
                            fCodePoint++;
                            fByte = 0;
                            return b;
                        }
                        default:
                        {
                            throw new Exception("byte " + fByte + " of 2 byte UTF-8 sequence");
                        }
                    }
                }
                return -1;
            }
        }
    }
}
