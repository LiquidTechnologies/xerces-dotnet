/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.io.OutputStream</c> for subclasses: the single-byte <see cref="Write(int)"/> is
    /// the method to override (as Java's <c>write(int)</c>); the bulk write calls it byte by byte
    /// unless overridden.
    /// </summary>
    public abstract class JavaOutputStream : Stream
    {
        /// <summary>Java <c>write(int)</c>: writes the low 8 bits of <paramref name="b"/>.</summary>
        public abstract void Write(int b);

        /// <inheritdoc/>
        public override void WriteByte(byte value)
        {
            Write((int)value);
        }

        /// <summary>Java <c>OutputStream.write(b, off, len)</c> default: one <see cref="Write(int)"/> per byte.</summary>
        public override void Write(byte[] buffer, int offset, int count)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }
            if (offset < 0 || count < 0 || count > buffer.Length - offset)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
            for (int i = 0; i < count; i++)
            {
                Write((int)buffer[offset + i]);
            }
        }

        /// <inheritdoc/>
        public override bool CanRead => false;

        /// <inheritdoc/>
        public override bool CanSeek => false;

        /// <inheritdoc/>
        public override bool CanWrite => true;

        /// <inheritdoc/>
        public override long Length => throw new NotSupportedException();

        /// <inheritdoc/>
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        /// <summary>Java <c>flush()</c>: does nothing unless overridden.</summary>
        public override void Flush()
        {
        }

        /// <inheritdoc/>
        public override int Read(byte[] buffer, int offset, int count)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public override void SetLength(long value)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Java <c>java.io.FilterOutputStream</c>: forwards to the wrapped stream (<see cref="@out"/>).
    /// As in Java, the bulk write goes through <see cref="JavaOutputStream.Write(int)"/> one byte at
    /// a time, and <see cref="Close"/> flushes, then closes the wrapped stream.
    /// </summary>
    public class JavaFilterOutputStream : JavaOutputStream
    {
        /// <summary>The wrapped stream (Java <c>out</c>).</summary>
        protected Stream @out;

        /// <summary>A filter over the given stream.</summary>
        public JavaFilterOutputStream(Stream @out)
        {
            this.@out = @out;
        }

        /// <inheritdoc/>
        public override void Write(int b)
        {
            @out.WriteByte((byte)b);
        }

        /// <inheritdoc/>
        public override void Flush()
        {
            @out.Flush();
        }

        /// <summary>Java <c>close()</c>: flushes, then closes the wrapped stream.</summary>
        public override void Close()
        {
            try
            {
                Flush();
            }
            finally
            {
                @out.Close();
            }
        }
    }

    /// <summary>
    /// The parts of Java <c>java.io.DataInputStream</c> the samples use: big-endian <see cref="ReadInt"/>.
    /// </summary>
    public class JavaDataInputStream : JavaFilterInputStream
    {
        /// <summary>A data reader over the given stream.</summary>
        public JavaDataInputStream(Stream @in) : base(@in)
        {
        }

        /// <summary>
        /// Java <c>readInt()</c>: four bytes, high byte first. Throws <see cref="EndOfStreamException"/>
        /// (Java <c>EOFException</c>) when the stream ends first.
        /// </summary>
        public int ReadInt()
        {
            int ch1 = @in.ReadByte();
            int ch2 = @in.ReadByte();
            int ch3 = @in.ReadByte();
            int ch4 = @in.ReadByte();
            if ((ch1 | ch2 | ch3 | ch4) < 0)
            {
                throw new EndOfStreamException();
            }
            return (ch1 << 24) + (ch2 << 16) + (ch3 << 8) + ch4;
        }
    }

    /// <summary>
    /// The parts of Java <c>java.io.DataOutputStream</c> the samples use: big-endian <see cref="WriteInt"/>.
    /// </summary>
    public class JavaDataOutputStream : JavaFilterOutputStream
    {
        /// <summary>A data writer over the given stream.</summary>
        public JavaDataOutputStream(Stream @out) : base(@out)
        {
        }

        /// <inheritdoc/>
        public override void Write(byte[] buffer, int offset, int count)
        {
            @out.Write(buffer, offset, count);
        }

        /// <summary>Java <c>writeInt(v)</c>: four bytes, high byte first.</summary>
        public void WriteInt(int v)
        {
            @out.WriteByte((byte)(v >> 24));
            @out.WriteByte((byte)(v >> 16));
            @out.WriteByte((byte)(v >> 8));
            @out.WriteByte((byte)v);
        }
    }
}
