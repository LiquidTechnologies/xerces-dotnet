/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.io.FilterInputStream</c>: forwards every call to the wrapped stream
    /// (<see cref="@in"/>). The bulk read returns 0 at the end of the stream (Java: -1).
    /// </summary>
    public class JavaFilterInputStream : JavaInputStream
    {
        /// <summary>The wrapped stream (Java <c>in</c>).</summary>
        protected Stream @in;

        /// <summary>A filter over the given stream.</summary>
        public JavaFilterInputStream(Stream @in)
        {
            this.@in = @in;
        }

        /// <inheritdoc/>
        public override int ReadByte()
        {
            return @in.ReadByte();
        }

        /// <inheritdoc/>
        public override int Read(byte[] buffer, int offset, int count)
        {
            return @in.Read(buffer, offset, count);
        }

        /// <inheritdoc/>
        public override long Skip(long n)
        {
            return @in.Skip(n);
        }

        /// <inheritdoc/>
        public override int Available()
        {
            return @in.Available();
        }

        /// <inheritdoc/>
        public override void Mark(int readlimit)
        {
            @in.Mark(readlimit);
        }

        /// <inheritdoc/>
        public override void Reset()
        {
            @in.Reset();
        }

        /// <inheritdoc/>
        public override bool MarkSupported()
        {
            return @in.MarkSupported();
        }

        /// <summary>Java <c>close()</c>: closes the wrapped stream.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                @in.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Java <c>java.io.BufferedInputStream</c>: buffers the wrapped stream and supports
    /// mark/reset whatever the wrapped stream supports, as in Java.
    /// </summary>
    public class JavaBufferedInputStream : JavaFilterInputStream
    {
        private const int DefaultBufferSize = 8192;

        /// <summary>The buffer (Java <c>buf</c>).</summary>
        protected byte[] buf;

        /// <summary>One past the last valid byte in the buffer (Java <c>count</c>).</summary>
        protected int count;

        /// <summary>The next byte to read from the buffer (Java <c>pos</c>).</summary>
        protected int pos;

        /// <summary>The mark position, or -1 (Java <c>markpos</c>).</summary>
        protected int markpos = -1;

        /// <summary>The read limit after which the mark may be dropped (Java <c>marklimit</c>).</summary>
        protected int marklimit;

        /// <summary>A buffered stream with the default buffer size (8192).</summary>
        public JavaBufferedInputStream(Stream @in)
            : this(@in, DefaultBufferSize)
        {
        }

        /// <summary>A buffered stream with the given buffer size.</summary>
        /// <exception cref="ArgumentException">if size is not positive.</exception>
        public JavaBufferedInputStream(Stream @in, int size)
            : base(@in)
        {
            if (size <= 0)
            {
                throw new ArgumentException("Buffer size <= 0");
            }
            buf = new byte[size];
        }

        /// <summary>Refills the buffer, keeping the marked bytes (Java <c>fill()</c>).</summary>
        private void Fill()
        {
            if (markpos < 0)
            {
                pos = 0;
            }
            else if (pos >= buf.Length)
            {
                if (markpos > 0)
                {
                    int sz = pos - markpos;
                    Array.Copy(buf, markpos, buf, 0, sz);
                    pos = sz;
                    markpos = 0;
                }
                else if (buf.Length >= marklimit)
                {
                    markpos = -1;
                    pos = 0;
                }
                else
                {
                    int nsz = Math.Min(pos * 2, marklimit);
                    byte[] nbuf = new byte[nsz];
                    Array.Copy(buf, 0, nbuf, 0, pos);
                    buf = nbuf;
                }
            }
            count = pos;
            int n = @in.Read(buf, pos, buf.Length - pos);
            if (n > 0)
            {
                count = n + pos;
            }
        }

        /// <inheritdoc/>
        public override int ReadByte()
        {
            if (pos >= count)
            {
                Fill();
                if (pos >= count)
                {
                    return -1;
                }
            }
            return buf[pos++];
        }

        /// <summary>Reads up to count bytes; returns 0 at the end of the stream (Java: -1).</summary>
        public override int Read(byte[] buffer, int offset, int count)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }
            if (offset < 0 || count < 0 || count > buffer.Length - offset)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
            if (count == 0)
            {
                return 0;
            }
            int avail = this.count - pos;
            if (avail <= 0)
            {
                // a large read with no mark goes straight to the wrapped stream, as in Java
                if (count >= buf.Length && markpos < 0)
                {
                    return @in.Read(buffer, offset, count);
                }
                Fill();
                avail = this.count - pos;
                if (avail <= 0)
                {
                    return 0;
                }
            }
            int cnt = Math.Min(avail, count);
            Array.Copy(buf, pos, buffer, offset, cnt);
            pos += cnt;
            return cnt;
        }

        /// <inheritdoc/>
        public override long Skip(long n)
        {
            if (n <= 0)
            {
                return 0;
            }
            long avail = count - pos;
            if (avail <= 0)
            {
                if (markpos < 0)
                {
                    return @in.Skip(n);
                }
                Fill();
                avail = count - pos;
                if (avail <= 0)
                {
                    return 0;
                }
            }
            long skipped = Math.Min(avail, n);
            pos += (int)skipped;
            return skipped;
        }

        /// <inheritdoc/>
        public override int Available()
        {
            long n = (long)(count - pos) + @in.Available();
            return n > int.MaxValue ? int.MaxValue : (int)n;
        }

        /// <inheritdoc/>
        public override void Mark(int readlimit)
        {
            marklimit = readlimit;
            markpos = pos;
        }

        /// <inheritdoc/>
        public override void Reset()
        {
            if (markpos < 0)
            {
                throw new IOException("Resetting to invalid mark");
            }
            pos = markpos;
        }

        /// <inheritdoc/>
        public override bool MarkSupported()
        {
            return true;
        }
    }

    /// <summary>
    /// Java <c>java.io.FilterReader</c>: forwards every call to the wrapped reader
    /// (<see cref="@in"/>). The bulk read returns 0 at the end of the input (Java: -1).
    /// </summary>
    public class JavaFilterReader : JavaReader
    {
        /// <summary>The wrapped reader (Java <c>in</c>).</summary>
        protected TextReader @in;

        /// <summary>A filter over the given reader.</summary>
        public JavaFilterReader(TextReader @in)
        {
            this.@in = @in ?? throw new ArgumentNullException(nameof(@in));
        }

        /// <inheritdoc/>
        public override int Read()
        {
            return @in.Read();
        }

        /// <inheritdoc/>
        public override int Read(char[] buffer, int index, int count)
        {
            return @in.Read(buffer, index, count);
        }

        /// <inheritdoc/>
        public override long Skip(long n)
        {
            return @in.Skip(n);
        }

        /// <inheritdoc/>
        public override bool Ready()
        {
            return @in.Ready();
        }

        /// <inheritdoc/>
        public override bool MarkSupported()
        {
            return @in.MarkSupported();
        }

        /// <inheritdoc/>
        public override void Mark(int readAheadLimit)
        {
            @in.Mark(readAheadLimit);
        }

        /// <inheritdoc/>
        public override void Reset()
        {
            @in.Reset();
        }

        /// <summary>Java <c>close()</c>: closes the wrapped reader.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                @in.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
