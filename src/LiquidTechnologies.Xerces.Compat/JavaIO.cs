/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Base class for ports of Java <c>java.io.InputStream</c> subclasses. It is a read-only,
    /// non-seekable <see cref="Stream"/> that adds the Java members .NET streams lack, with Java's
    /// default behaviour. Subclasses override <see cref="Stream.ReadByte"/> (Java <c>read()</c>)
    /// and <see cref="Stream.Read(byte[], int, int)"/>, which returns 0 at the end of the stream
    /// (Java: -1).
    /// </summary>
    public abstract class JavaInputStream : Stream
    {
        /// <summary>Java <c>skip(n)</c>: reads and discards up to n bytes; returns the number skipped.</summary>
        public virtual long Skip(long n)
        {
            return JavaStreams.SkipByReading(this, n);
        }

        /// <summary>Java <c>available()</c>: an estimate of the bytes readable without blocking (0 by default).</summary>
        public virtual int Available()
        {
            return 0;
        }

        /// <summary>Java <c>mark(readlimit)</c>: does nothing unless overridden.</summary>
        public virtual void Mark(int readlimit)
        {
        }

        /// <summary>Java <c>reset()</c>: throws unless overridden.</summary>
        public virtual void Reset()
        {
            throw new IOException("mark/reset not supported");
        }

        /// <summary>Java <c>markSupported()</c>: false unless overridden.</summary>
        public virtual bool MarkSupported()
        {
            return false;
        }

        /// <inheritdoc/>
        public abstract override int ReadByte();

        /// <summary>
        /// Java <c>InputStream.read(b, off, len)</c> default: reads byte by byte with <see cref="ReadByte"/>
        /// until <paramref name="count"/> bytes or the end of the stream. Returns 0 at the end of the
        /// stream (Java: -1). An <see cref="IOException"/> after the first byte ends the read, as in Java.
        /// </summary>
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
            int c = ReadByte();
            if (c == -1)
            {
                return 0;
            }
            buffer[offset] = (byte)c;
            int i = 1;
            try
            {
                for (; i < count; i++)
                {
                    c = ReadByte();
                    if (c == -1)
                    {
                        break;
                    }
                    buffer[offset + i] = (byte)c;
                }
            }
            catch (IOException)
            {
                // Java InputStream.read(byte[], int, int) returns the bytes read before the failure
            }
            return i;
        }

        /// <inheritdoc/>
        public override bool CanRead => true;

        /// <inheritdoc/>
        public override bool CanSeek => false;

        /// <inheritdoc/>
        public override bool CanWrite => false;

        /// <inheritdoc/>
        public override long Length => throw new NotSupportedException();

        /// <inheritdoc/>
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public override void Flush()
        {
        }

        /// <inheritdoc/>
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        /// <inheritdoc/>
        public override void SetLength(long value) => throw new NotSupportedException();

        /// <inheritdoc/>
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    /// <summary>
    /// Base class for ports of Java <c>java.io.Reader</c> subclasses: a <see cref="TextReader"/>
    /// with the Java members .NET readers lack, with Java's default behaviour. Subclasses override
    /// <see cref="TextReader.Read()"/> and <see cref="TextReader.Read(char[], int, int)"/>, which
    /// returns 0 at the end of the input (Java: -1).
    /// </summary>
    public abstract class JavaReader : TextReader
    {
        /// <summary>Java <c>read()</c>: one character via the bulk read, or -1 at the end of the input.</summary>
        public override int Read()
        {
            char[] c = new char[1];
            return Read(c, 0, 1) <= 0 ? -1 : c[0];
        }

        /// <summary>Java <c>read(cbuf, off, len)</c>; returns 0 at the end of the input (Java: -1).</summary>
        public abstract override int Read(char[] buffer, int index, int count);

        /// <summary>Java <c>skip(n)</c>: reads and discards up to n characters; returns the number skipped.</summary>
        public virtual long Skip(long n)
        {
            return JavaStreams.SkipByReading(this, n);
        }

        /// <summary>Java <c>ready()</c>: false unless overridden.</summary>
        public virtual bool Ready()
        {
            return false;
        }

        /// <summary>Java <c>markSupported()</c>: false unless overridden.</summary>
        public virtual bool MarkSupported()
        {
            return false;
        }

        /// <summary>Java <c>mark(readAheadLimit)</c>: throws unless overridden.</summary>
        public virtual void Mark(int readAheadLimit)
        {
            throw new IOException("mark() not supported");
        }

        /// <summary>Java <c>reset()</c>: throws unless overridden.</summary>
        public virtual void Reset()
        {
            throw new IOException("reset() not supported");
        }
    }

    /// <summary>
    /// The Java <c>InputStream</c>/<c>Reader</c> members on any .NET <see cref="Stream"/> or
    /// <see cref="TextReader"/>. Ported Java streams (<see cref="JavaInputStream"/>,
    /// <see cref="JavaReader"/>) use their own implementations; other .NET streams get Java's
    /// defaults, except that a seekable stream supports mark/reset through its position (like
    /// Java's <c>ByteArrayInputStream</c>).
    /// </summary>
    public static class JavaStreams
    {
        private sealed class MarkBox
        {
            internal long Position;
        }

        private static readonly ConditionalWeakTable<Stream, MarkBox> Marks = new ConditionalWeakTable<Stream, MarkBox>();

        /// <summary>Java <c>InputStream.skip(n)</c>.</summary>
        public static long Skip(this Stream s, long n)
        {
            if (s is JavaInputStream j)
            {
                return j.Skip(n);
            }
            if (n <= 0)
            {
                return 0;
            }
            if (s.CanSeek)
            {
                long left = Math.Max(0, s.Length - s.Position);
                long k = Math.Min(n, left);
                s.Position += k;
                return k;
            }
            return SkipByReading(s, n);
        }

        /// <summary>Java <c>InputStream.available()</c>.</summary>
        public static int Available(this Stream s)
        {
            if (s is JavaInputStream j)
            {
                return j.Available();
            }
            if (s.CanSeek)
            {
                return (int)Math.Min(int.MaxValue, Math.Max(0, s.Length - s.Position));
            }
            return 0;
        }

        /// <summary>Java <c>InputStream.markSupported()</c>.</summary>
        public static bool MarkSupported(this Stream s)
        {
            if (s is JavaInputStream j)
            {
                return j.MarkSupported();
            }
            return s.CanSeek;
        }

        /// <summary>Java <c>InputStream.mark(readlimit)</c>.</summary>
        public static void Mark(this Stream s, int readlimit)
        {
            if (s is JavaInputStream j)
            {
                j.Mark(readlimit);
                return;
            }
            if (s.CanSeek)
            {
                Marks.GetOrCreateValue(s).Position = s.Position;
            }
        }

        /// <summary>Java <c>InputStream.reset()</c>.</summary>
        public static void Reset(this Stream s)
        {
            if (s is JavaInputStream j)
            {
                j.Reset();
                return;
            }
            if (!s.CanSeek)
            {
                throw new IOException("mark/reset not supported");
            }
            s.Position = Marks.TryGetValue(s, out MarkBox box) ? box.Position : 0;
        }

        /// <summary>Java <c>Reader.skip(n)</c>.</summary>
        public static long Skip(this TextReader r, long n)
        {
            if (r is JavaReader j)
            {
                return j.Skip(n);
            }
            if (n < 0)
            {
                throw new ArgumentException("skip value is negative");
            }
            return SkipByReading(r, n);
        }

        /// <summary>Java <c>Reader.ready()</c>.</summary>
        public static bool Ready(this TextReader r)
        {
            if (r is JavaReader j)
            {
                return j.Ready();
            }
            return r.Peek() >= 0;
        }

        /// <summary>Java <c>Reader.markSupported()</c>.</summary>
        public static bool MarkSupported(this TextReader r)
        {
            return r is JavaReader j && j.MarkSupported();
        }

        /// <summary>Java <c>Reader.mark(readAheadLimit)</c>.</summary>
        public static void Mark(this TextReader r, int readAheadLimit)
        {
            if (r is JavaReader j)
            {
                j.Mark(readAheadLimit);
                return;
            }
            throw new IOException("mark() not supported");
        }

        /// <summary>Java <c>Reader.reset()</c>.</summary>
        public static void Reset(this TextReader r)
        {
            if (r is JavaReader j)
            {
                j.Reset();
                return;
            }
            throw new IOException("reset() not supported");
        }

        internal static long SkipByReading(Stream s, long n)
        {
            if (n <= 0)
            {
                return 0;
            }
            byte[] buf = new byte[(int)Math.Min(2048, n)];
            long left = n;
            while (left > 0)
            {
                int k = s.Read(buf, 0, (int)Math.Min(buf.Length, left));
                if (k <= 0)
                {
                    break;
                }
                left -= k;
            }
            return n - left;
        }

        internal static long SkipByReading(TextReader r, long n)
        {
            if (n <= 0)
            {
                return 0;
            }
            char[] buf = new char[(int)Math.Min(8192, n)];
            long left = n;
            while (left > 0)
            {
                int k = r.Read(buf, 0, (int)Math.Min(buf.Length, left));
                if (k <= 0)
                {
                    break;
                }
                left -= k;
            }
            return n - left;
        }
    }
}
