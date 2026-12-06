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
// (org/apache/xerces/impl/io/UTF8ReaderTest.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Io;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Io
{
    /// <summary>
    /// This program tests the customized UTF-8 reader for the parser,
    /// comparing it with the platform UTF-8 reader.
    /// </summary>
    /// <remarks>
    /// PORT: Java's InputStreamReader(stream, "UTF8") is a StreamReader on UTF-8 here. Bulk reads
    /// return 0 at the end of the input where Java returns -1 (PortingConventions: EOF contract).
    /// </remarks>
    [TestFixture]
    public class UTF8ReaderTest
    {
        [Test]
        public void TestJavaUTF8CharByChar()
        {
            Stream stream = new UTF8Producer();
            TextReader reader = new StreamReader(stream, new UTF8Encoding(false), false);
            TestCharByChar(reader);
            reader.Close();
        }

        [Test]
        public void TestJavaUTF8CharArray()
        {
            const int BLOCK_READ_SIZE = 2048;
            Stream stream = new UTF8Producer();
            TextReader reader = new StreamReader(stream, new UTF8Encoding(false), false);
            TestCharArray(reader, BLOCK_READ_SIZE);
            reader.Close();
        }

        [Test]
        public void TestPendingLowSurrogateAtEndOfStream()
        {
            byte[] bytes = Encoding.UTF8.GetBytes("𩬅");
            using (TextReader reader = new UTF8Reader(new MemoryStream(bytes)))
            {
                char[] buffer = { '!', '!', '!' };
                ClassicAssert.AreEqual(1, reader.Read(buffer, 1, 1));
                ClassicAssert.AreEqual('\uD866', buffer[1]);
                ClassicAssert.AreEqual('!', buffer[0]);
                ClassicAssert.AreEqual('!', buffer[2]);
                ClassicAssert.AreEqual(0, reader.Read(buffer, 1, 0));
                ClassicAssert.AreEqual('\uD866', buffer[1]);
                ClassicAssert.AreEqual(1, reader.Read(buffer, 1, 2));
                ClassicAssert.AreEqual('\uDF05', buffer[1]);
                ClassicAssert.AreEqual('!', buffer[2]);
                ClassicAssert.AreEqual(0, reader.Read(buffer, 1, 2)); // PORT: Java -1
            }
        }

        [Test]
        public void TestConsecutiveSupplementaryCharactersAcrossReads()
        {
            string expected = "𩬅𩬅";
            using (TextReader reader = new UTF8Reader(new MemoryStream(Encoding.UTF8.GetBytes(expected))))
            {
                char[] buffer = new char[1];
                StringBuilder decoded = new StringBuilder();
                for (int i = 0; i < expected.Length; i++)
                {
                    ClassicAssert.AreEqual(1, reader.Read(buffer, 0, buffer.Length));
                    decoded.Append(buffer[0]);
                }
                ClassicAssert.AreEqual(0, reader.Read(buffer, 0, buffer.Length)); // PORT: Java -1
                ClassicAssert.AreEqual(expected, decoded.ToString());
            }
        }

        [Test]
        public void TestCustomUTF8CharByChar()
        {
            Stream stream = new UTF8Producer();
            TextReader reader = new UTF8Reader(stream);
            TestCharByChar(reader);
            reader.Close();
        }

        [Test]
        public void TestCustomUTF8CharArray()
        {
            const int BLOCK_READ_SIZE = 2048;
            Stream stream = new UTF8Producer();
            TextReader reader = new UTF8Reader(stream);
            TestCharArray(reader, BLOCK_READ_SIZE);
            reader.Close();
        }

        [Test]
        public void TestSurrogatesInFrames()
        {
            const int bufferSize = 2048;
            const int lastReadOffset = 1;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bufferSize - 1; i++)
            {
                sb.Append(' ');
            }
            sb.Append('\uD835');
            sb.Append('\uDC37');
            for (int i = 0; i < bufferSize - 2; i++)
            {
                sb.Append(' ');
            }

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            UTF8Reader reader = new UTF8Reader(new MemoryStream(bytes));
            char[] buffer = new char[bufferSize];

            int count = reader.Read(buffer, 0, bufferSize);
            ClassicAssert.AreEqual(bufferSize, count);
            ClassicAssert.AreEqual('\uD835', buffer[bufferSize - 1]);

            count = reader.Read(buffer, lastReadOffset, bufferSize - lastReadOffset);
            ClassicAssert.AreEqual(bufferSize - lastReadOffset, count);
            ClassicAssert.AreEqual('\uDC37', buffer[lastReadOffset]);

            ClassicAssert.AreEqual(0, reader.Read(buffer, lastReadOffset, bufferSize - lastReadOffset)); // PORT: Java -1
        }

        private static void TestCharByChar(TextReader reader)
        {
            for (int i = 0; i < 0x0080; i++)
            {
                ClassicAssert.AreEqual(i, reader.Read(), "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0x0080; i < 0x0800; i++)
            {
                ClassicAssert.AreEqual(i, reader.Read(), "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0x0800; i < 0xD800; i++)
            {
                ClassicAssert.AreEqual(i, reader.Read(), "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0xE000; i < 0x010000; i++)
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

            for (int i = 0; i < 0x0080; i++)
            {
                if (position == count)
                {
                    count = reader.Read(ch, 0, ch.Length);
                    position = 0;
                }
                int c = ch[position++];
                ClassicAssert.AreEqual(i, c, "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0x0080; i < 0x0800; i++)
            {
                if (position == count)
                {
                    count = reader.Read(ch, 0, ch.Length);
                    position = 0;
                }
                int c = ch[position++];
                ClassicAssert.AreEqual(i, c, "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0x0800; i < 0xD800; i++)
            {
                if (position == count)
                {
                    count = reader.Read(ch, 0, ch.Length);
                    position = 0;
                }
                int c = ch[position++];
                ClassicAssert.AreEqual(i, c, "character 0x" + JavaInteger.ToHexString(i) + " mismatch");
            }
            for (int i = 0xE000; i < 0x010000; i++)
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
        /// This classes produces a stream of UTF-8 byte sequences for all
        /// valid Unicode characters.
        /// </summary>
        public class UTF8Producer : JavaInputStream
        {
            //
            // Data
            //

            /// <summary>The current code point.</summary>
            private int fCodePoint;

            /// <summary>The current byte of the current code point.</summary>
            private int fByte;

            //
            // InputStream methods
            //

            /// <summary>Reads the next character.</summary>
            public override int ReadByte()
            {
                // UTF-8:   [0xxx xxxx]
                // Unicode: [0000 0000] [0xxx xxxx]
                if (fCodePoint < 0x0080)
                {
                    int b = fCodePoint;
                    fCodePoint++;
                    fByte = 0;
                    return b;
                }

                // UTF-8:   [110y yyyy] [10xx xxxx]
                // Unicode: [0000 0yyy] [yyxx xxxx]
                if (fCodePoint < 0x0800)
                {
                    switch (fByte)
                    {
                        case 0:
                        {
                            int b = 0x00C0 | ((fCodePoint >> 6) & 0x001F);
                            fByte++;
                            return b;
                        }
                        case 1:
                        {
                            int b = 0x0080 | (fCodePoint & 0x003F);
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

                // UTF-8:   [1110 zzzz] [10yy yyyy] [10xx xxxx]
                // Unicode: [zzzz yyyy] [yyxx xxxx]*
                if (fCodePoint < 0x10000)
                {
                    switch (fByte)
                    {
                        case 0:
                        {
                            int b = 0x00E0 | ((fCodePoint >> 12) & 0x000F);
                            fByte++;
                            return b;
                        }
                        case 1:
                        {
                            int b = 0x0080 | ((fCodePoint >> 6) & 0x003F);
                            fByte++;
                            return b;
                        }
                        case 2:
                        {
                            int b = 0x0080 | (fCodePoint & 0x003F);
                            fCodePoint++;
                            // skip surrogate blocks
                            if (fCodePoint == 0xD800)
                            {
                                fCodePoint = 0xE000;
                            }
                            fByte = 0;
                            return b;
                        }
                        default:
                        {
                            throw new Exception("byte " + fByte + " of 3 byte UTF-8 sequence");
                        }
                    }
                }

                // UTF-8:   [1111 0uuu] [10uu zzzz] [10yy yyyy] [10xx xxxx]*
                // Unicode: [1101 10ww] [wwzz zzyy] (high surrogate)
                //          [1101 11yy] [yyxx xxxx] (low surrogate)
                //          * uuuuu = wwww + 1
                //          [0000 0000] [000u uuuu] [zzzz yyyy] [yyxx xxxx]
                if (fCodePoint < 0x110000)
                {
                    switch (fByte)
                    {
                        case 0:
                        {
                            int uuuuu = (fCodePoint >> 16) & 0x001F;
                            int b = 0x00F0 | (uuuuu >> 2);
                            fByte++;
                            return b;
                        }
                        case 1:
                        {
                            int uuuuu = (fCodePoint >> 16) & 0x001F;
                            int zzzz = (fCodePoint >> 12) & 0x000F;
                            int b = 0x0080 | ((uuuuu << 4) & 0x0030) | zzzz;
                            fByte++;
                            return b;
                        }
                        case 2:
                        {
                            int yyyyyy = (fCodePoint >> 6) & 0x003F;
                            int b = 0x0080 | yyyyyy;
                            fByte++;
                            return b;
                        }
                        case 3:
                        {
                            int xxxxxx = fCodePoint & 0x003F;
                            int b = 0x0080 | xxxxxx;
                            fCodePoint++;
                            fByte = 0;
                            return b;
                        }
                        default:
                        {
                            throw new Exception("byte " + fByte + " of 4 byte UTF-8 sequence");
                        }
                    }
                }

                // done
                return -1;
            }
        }
    }
}
