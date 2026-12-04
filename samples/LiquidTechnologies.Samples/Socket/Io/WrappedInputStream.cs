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
// (socket/io/WrappedInputStream.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Socket.Io
{
    /// <summary>
    /// This input stream works in conjunction with the WrappedOutputStream
    /// to introduce a protocol for reading arbitrary length data in a
    /// uniform way.
    ///
    /// <strong>Note:</strong> See the javadoc for WrappedOutputStream for
    /// more information.
    /// </summary>
    /// <seealso cref="WrappedOutputStream"/>
    public class WrappedInputStream : JavaFilterInputStream
    {
        //
        // Data
        //
        /// <summary>Bytes left on input stream for current packet.</summary>
        protected internal int fPacketCount;

        /// <summary>
        /// Data input stream. This stream is used to input the block sizes
        /// from the data stream that are written by the WrappedOutputStream.
        ///
        /// <strong>Note:</strong> The data input stream is only used for
        /// reading the byte count for performance reasons. We avoid the
        /// method indirection for reading the byte data.
        /// </summary>
        protected internal JavaDataInputStream fDataInputStream;

        /// <summary>To mark that the stream is "closed".</summary>
        protected internal bool fClosed;

        //
        // Constructors
        //
        /// <summary>Constructs a wrapper for the given an input stream.</summary>
        public WrappedInputStream(Stream stream) : base(stream)
        {

            fDataInputStream = new JavaDataInputStream(stream);
        }

        // <init>(InputStream)
        
        //
        // InputStream methods
        //
        /// <summary>Reads a single byte.</summary>
        public override int ReadByte()
        {

            // ignore, if already closed
            if (fClosed) {
                return -1;
            }

            // read packet header
            if (fPacketCount == 0) {
                fPacketCount = fDataInputStream.ReadInt() & 0x7FFFFFFF;
                if (fPacketCount == 0) {
                    fClosed = true;
                    return -1;
                }
            }

            // read a byte from the packet
            fPacketCount--;
            return base.@in.ReadByte();
        }

        // read():int
        /// <summary>Reads a block of bytes and returns the total number of bytes read.</summary>
        public override int Read(byte[] b, int offset, int length)
        {

            // ignore, if already closed
            if (fClosed) {
                return 0; // PORT: .NET signals end of input with 0 (Java: -1)
            }

            // read packet header
            if (fPacketCount == 0) {
                fPacketCount = fDataInputStream.ReadInt() & 0x7FFFFFFF;
                if (fPacketCount == 0) {
                    fClosed = true;
                    return 0; // PORT: .NET signals end of input with 0 (Java: -1)
                }
            }

            // read bytes from packet
            if (length > fPacketCount) {
                length = fPacketCount;
            }
            int count = base.@in.Read(b, offset, length);
            if (count == 0 && length != 0) { // PORT: .NET read returns 0 at end of input (Java: -1)
                // NOTE: This condition should not happen. The end of
                //       the stream should always be designated by a
                //       byte count header of 0. -Ac
                fClosed = true;
                return 0; // PORT: .NET signals end of input with 0 (Java: -1)
            }
            fPacketCount -= count;

            // return total bytes read
            return count;
        }

        // read(byte[],int,int):int
        /// <summary>Skips the specified number of bytes from the input stream.</summary>
        public override long Skip(long n)
        {
            if (!fClosed) {
                // NOTE: This should be rewritten to be more efficient. -Ac
                for (long i = 0; i < n; i++) {
                    int b = ReadByte();
                    if (b == -1) {
                        return i + 1;
                    }
                }
                return n;
            }
            return 0;
        }

        // skip(long):long
        /// <summary>
        /// Closes the input stream. This method will search for the end of
        /// the wrapped input, positioning the stream at after the end packet.
        ///
        /// <strong>Note:</strong> This method does not close the underlying
        /// input stream.
        /// </summary>
        public override void Close()
        {
            if (!fClosed) {
                fClosed = true;
                do {
                    base.@in.Skip(fPacketCount);
                    fPacketCount = fDataInputStream.ReadInt() & 0x7FFFFFFF;
                } while (fPacketCount > 0);
            }
        }

        // close()
    }
}
