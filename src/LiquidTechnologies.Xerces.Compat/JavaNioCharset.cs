/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java's <c>java.nio.charset.Charset</c>, for encoding a string to bytes (the XPath 2.0 engine's
    /// URI functions percent-encode the UTF-8 bytes). As in Java, <see cref="Encode"/> replaces what
    /// cannot be encoded (an unpaired surrogate) with the charset's replacement, <c>?</c>.
    /// </summary>
    public sealed class Charset
    {
        private readonly Encoding encoding;

        private Charset(Encoding encoding)
        {
            this.encoding = encoding;
        }

        /// <summary>Java's <c>Charset.forName</c> (names as <see cref="JavaCharset.ForName"/>).</summary>
        /// <exception cref="ArgumentException">unknown charset (Java's UnsupportedCharsetException).</exception>
        public static Charset ForName(string name)
        {
            Encoding e = (Encoding)JavaCharset.ForName(name).Clone();
            e.EncoderFallback = new EncoderReplacementFallback("?");
            return new Charset(e);
        }

        /// <summary>Java's <c>Charset.encode(String)</c>.</summary>
        public ByteBuffer Encode(string s)
        {
            return new ByteBuffer(encoding.GetBytes(s));
        }
    }

    /// <summary>The read side of Java's <c>java.nio.ByteBuffer</c> as <see cref="Charset.Encode"/> returns it.</summary>
    public sealed class ByteBuffer
    {
        private readonly byte[] bytes;

        internal ByteBuffer(byte[] bytes)
        {
            this.bytes = bytes;
        }

        /// <summary>The number of bytes.</summary>
        public int Limit()
        {
            return bytes.Length;
        }

        /// <summary>The byte at <paramref name="index"/> (signed, as Java's).</summary>
        public sbyte Get(int index)
        {
            if (index < 0 || index >= bytes.Length)
            {
                throw new IndexOutOfRangeException();
            }
            return unchecked((sbyte)bytes[index]);
        }
    }
}
