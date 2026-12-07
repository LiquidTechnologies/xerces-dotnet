/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.util.Properties</c>: a string table loaded from the Java properties file format
    /// (parsed by <see cref="PropertiesParser"/>).
    /// </summary>
    public class JavaProperties : Hashtable
    {
        /// <summary>Java <c>getProperty(key)</c>: the value, or null.</summary>
        public virtual string? GetProperty(string key)
        {
            return this[key] as string;
        }

        /// <summary>Java <c>getProperty(key, defaultValue)</c>.</summary>
        public virtual string GetProperty(string key, string defaultValue)
        {
            return GetProperty(key) ?? defaultValue;
        }

        /// <summary>Java <c>setProperty(key, value)</c>: returns the previous value, or null.</summary>
        public virtual object? SetProperty(string key, string value)
        {
            object? old = this[key];
            this[key] = value;
            return old;
        }

        /// <summary>Java <c>load(InputStream)</c>: the stream is ISO-8859-1, as in Java.</summary>
        /// <exception cref="ArgumentException">A malformed <c>\uXXXX</c> escape.</exception>
        public virtual void Load(Stream inStream)
        {
            if (inStream == null)
            {
                throw new ArgumentNullException(nameof(inStream));
            }
            using (var ms = new MemoryStream())
            {
                inStream.CopyTo(ms);
                Put(PropertiesParser.Load(Encoding.GetEncoding(28591).GetString(ms.ToArray())));
            }
        }

        /// <summary>Java <c>load(Reader)</c>.</summary>
        /// <exception cref="ArgumentException">A malformed <c>\uXXXX</c> escape.</exception>
        public virtual void Load(TextReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }
            Put(PropertiesParser.Load(reader.ReadToEnd()));
        }

        private void Put(Dictionary<string, string> entries)
        {
            foreach (KeyValuePair<string, string> e in entries)
            {
                this[e.Key] = e.Value;
            }
        }
    }
}
