/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java charset lookup (<c>Charset.forName</c>, the encoding argument of <c>InputStreamReader</c>)
    /// over <see cref="Encoding"/>, with the legacy code pages registered as on .NET Framework.
    /// </summary>
    public static class JavaCharset
    {
        static JavaCharset()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        /// <summary>
        /// The encoding for an IANA name or a Java charset name (<c>UTF8</c>, <c>ISO8859_1</c>,
        /// <c>Cp1252</c>, <c>UnicodeBig</c>...). Malformed input decodes to U+FFFD, as with Java's
        /// <c>InputStreamReader</c>.
        /// </summary>
        /// <exception cref="ArgumentException">if .NET does not know the encoding (Java: UnsupportedEncodingException, which the port maps to ArgumentException).</exception>
        public static Encoding ForName(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }
            try
            {
                return Encoding.GetEncoding(DotNetName(name));
            }
            catch (ArgumentException e)
            {
                throw new ArgumentException(name, e);
            }
        }

        /// <summary>
        /// The encoding to write with, as Java's encoder: no byte order mark for UTF-8 or the
        /// explicitly big/little endian UTF-16 names (Java writes one only for <c>UTF-16</c>,
        /// <c>UnicodeBig</c> and <c>UnicodeLittle</c>).
        /// </summary>
        /// <exception cref="ArgumentException">if .NET does not know the encoding (Java: UnsupportedEncodingException, which the port maps to ArgumentException).</exception>
        public static Encoding ForOutput(string name)
        {
            Encoding e = ForName(name);
            switch (name.ToUpperInvariant())
            {
                case "UTF-16BE":
                case "UNICODEBIGUNMARKED":
                    return new UnicodeEncoding(true, false);
                case "UTF-16LE":
                case "UNICODELITTLEUNMARKED":
                    return new UnicodeEncoding(false, false);
                case "UNICODEBIG":
                case "UTF-16":
                    return new UnicodeEncoding(true, true);
                case "UNICODELITTLE":
                    return new UnicodeEncoding(false, true);
            }
            if (e.CodePage == 65001)
            {
                return new UTF8Encoding(false);
            }
            return e;
        }

        /// <summary>The .NET name for a Java charset name; other names are returned unchanged.</summary>
        private static string DotNetName(string name)
        {
            string upper = name.ToUpperInvariant();
            switch (upper)
            {
                case "UTF8":
                    return "utf-8";
                case "ASCII":
                    return "us-ascii";
                case "UNICODEBIG":
                case "UNICODEBIGUNMARKED":
                    return "utf-16BE";
                case "UNICODELITTLE":
                case "UNICODELITTLEUNMARKED":
                    return "utf-16LE";
                case "UNICODE":
                    return "utf-16";
            }
            if (upper.StartsWith("ISO8859_", StringComparison.Ordinal))
            {
                return "iso-8859-" + name.Substring(8);
            }
            if (upper.StartsWith("CP", StringComparison.Ordinal) && int.TryParse(name.Substring(2), out int cp))
            {
                return cp >= 1250 && cp <= 1258 ? "windows-" + cp : "IBM" + name.Substring(2);
            }
            return name;
        }

        /// <summary>Java <c>new InputStreamReader(in, charsetName)</c>: a reader that does not look for a byte order mark.</summary>
        /// <exception cref="ArgumentException">if .NET does not know the encoding (Java: UnsupportedEncodingException, which the port maps to ArgumentException).</exception>
        public static TextReader NewInputStreamReader(Stream input, string charsetName)
        {
            return new StreamReader(input, ForName(charsetName), false);
        }
    }

    /// <summary>
    /// Java <c>java.nio.charset.CharsetEncoder.canEncode(char)</c> for a named charset: whether a
    /// character can be written in the encoding without substitution. A lone surrogate cannot be
    /// encoded, as in Java.
    /// </summary>
    public sealed class JavaCharsetEncoder
    {
        private readonly Encoding encoding;

        private JavaCharsetEncoder(Encoding encoding)
        {
            this.encoding = encoding;
        }

        /// <summary>The encoder for a Java or IANA charset name.</summary>
        /// <exception cref="ArgumentException">if .NET does not know the encoding.</exception>
        public static JavaCharsetEncoder ForName(string name)
        {
            Encoding e = (Encoding)JavaCharset.ForName(name).Clone();
            e.EncoderFallback = EncoderFallback.ExceptionFallback;
            return new JavaCharsetEncoder(e);
        }

        /// <summary>Whether <paramref name="c"/> can be encoded.</summary>
        public bool CanEncode(char c)
        {
            if (char.IsSurrogate(c))
            {
                return false;
            }
            try
            {
                encoding.GetByteCount(new[] { c });
                return true;
            }
            catch (EncoderFallbackException)
            {
                return false;
            }
        }
    }
}
