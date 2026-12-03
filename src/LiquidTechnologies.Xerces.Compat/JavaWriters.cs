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
    /// Java <c>java.io.PrintWriter</c> and <c>OutputStreamWriter</c> constructors. Both map to
    /// <see cref="TextWriter"/>, which already has the print methods, so a <c>PrintWriter</c> around a
    /// writer is the writer itself and one around a stream is a <see cref="StreamWriter"/>.
    /// </summary>
    public static class JavaWriters
    {
        /// <summary>Java <c>new PrintWriter(Writer)</c>: the writer itself.</summary>
        public static TextWriter PrintWriter(TextWriter writer)
        {
            return writer ?? throw new NullReferenceException();
        }

        /// <summary>Java <c>new PrintWriter(Writer, autoFlush)</c>.</summary>
        public static TextWriter PrintWriter(TextWriter writer, bool autoFlush)
        {
            if (autoFlush && writer is StreamWriter sw)
            {
                sw.AutoFlush = true;
            }
            return PrintWriter(writer);
        }

        /// <summary>Java <c>new PrintWriter(OutputStream)</c>: a writer in UTF-8 (Java: the platform encoding).</summary>
        public static TextWriter PrintWriter(Stream stream)
        {
            return OutputStreamWriter(stream);
        }

        /// <summary>Java <c>new PrintWriter(OutputStream, autoFlush)</c>.</summary>
        public static TextWriter PrintWriter(Stream stream, bool autoFlush)
        {
            StreamWriter writer = (StreamWriter)OutputStreamWriter(stream);
            writer.AutoFlush = autoFlush;
            return writer;
        }

        /// <summary>Java <c>new OutputStreamWriter(OutputStream)</c>: UTF-8 without a byte order mark (Java: the platform encoding).</summary>
        public static TextWriter OutputStreamWriter(Stream stream)
        {
            return new StreamWriter(stream, new UTF8Encoding(false));
        }

        /// <summary>Java <c>new OutputStreamWriter(OutputStream, charsetName)</c>.</summary>
        /// <exception cref="ArgumentException">if .NET does not know the encoding (Java: UnsupportedEncodingException).</exception>
        public static TextWriter OutputStreamWriter(Stream stream, string charsetName)
        {
            return new StreamWriter(stream, JavaCharset.ForOutput(charsetName));
        }
    }

    /// <summary>
    /// Java <c>java.lang.Runtime</c> memory figures, approximated from the managed heap: total is the
    /// process working set, free is the part of it the managed heap does not use.
    /// </summary>
    public sealed class JavaRuntime
    {
        private static readonly JavaRuntime Instance = new JavaRuntime();

        private JavaRuntime()
        {
        }

        /// <summary>Java <c>Runtime.getRuntime()</c>.</summary>
        public static JavaRuntime GetRuntime()
        {
            return Instance;
        }

        /// <summary>Java <c>totalMemory()</c>.</summary>
        public long TotalMemory()
        {
            return Environment.WorkingSet;
        }

        /// <summary>Java <c>freeMemory()</c>.</summary>
        public long FreeMemory()
        {
            return Math.Max(0, Environment.WorkingSet - GC.GetTotalMemory(false));
        }

        /// <summary>Java <c>gc()</c>.</summary>
        public void Gc()
        {
            GC.Collect();
        }
    }
}
