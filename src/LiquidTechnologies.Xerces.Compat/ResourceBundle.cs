/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.util.MissingResourceException</c>.
    /// </summary>
    public class MissingResourceException : Exception
    {
        private readonly string className;
        private readonly string key;

        /// <summary>Creates the exception (Java argument order: message, class name, key).</summary>
        public MissingResourceException(string s, string className, string key)
            : base(s)
        {
            this.className = className;
            this.key = key;
        }

        /// <summary>The name of the resource bundle (Java <c>getClassName()</c>).</summary>
        public virtual string ClassName => className;

        /// <summary>The missing key (Java <c>getKey()</c>).</summary>
        public virtual string Key => key;
    }

    /// <summary>
    /// The parts of Java <c>java.util.ResourceBundle</c> used by Xerces. Bundles are
    /// <c>.properties</c> files embedded in an assembly with the bundle name, locale suffix and
    /// extension as their logical name (for example
    /// <c>org.apache.xerces.impl.xpath.regex.message_fr.properties</c>).
    /// Lookup follows Java's candidate list: the requested locale, then the default locale
    /// (<see cref="CultureInfo.CurrentCulture"/>), then the base bundle.
    /// </summary>
    public abstract class ResourceBundle
    {
        private static readonly Dictionary<string, ResourceBundle> cache = new Dictionary<string, ResourceBundle>(StringComparer.Ordinal);
        private static readonly object cacheLock = new object();
        private static readonly ResourceBundle NONE = new PropertyResourceBundle(new Dictionary<string, string>());

        /// <summary>The bundle searched when a key is not found in this one.</summary>
        protected ResourceBundle? parent;

        private string? name;
        private CultureInfo? locale;

        /// <summary>The locale of this bundle (Java <c>getLocale()</c>).</summary>
        public virtual CultureInfo? Locale => locale;

        /// <summary>Gets a bundle for the default locale.</summary>
        public static ResourceBundle GetBundle(string baseName)
        {
            return GetBundle(baseName, CultureInfo.CurrentCulture);
        }

        /// <summary>Gets a bundle (Java <c>ResourceBundle.getBundle(String, Locale)</c>).</summary>
        /// <exception cref="MissingResourceException">No bundle with that name exists.</exception>
        public static ResourceBundle GetBundle(string baseName, CultureInfo locale)
        {
            if (baseName == null || locale == null)
            {
                throw new ArgumentNullException(baseName == null ? nameof(baseName) : nameof(locale));
            }
            ResourceBundle? result = Find(baseName, locale);
            // Java falls back to the default locale, except when the root locale was requested
            if (result == null && locale.Name.Length != 0 && !Equals(locale, CultureInfo.CurrentCulture))
            {
                result = Find(baseName, CultureInfo.CurrentCulture);
            }
            if (result == null)
            {
                result = Load(baseName, CultureInfo.InvariantCulture, null);
            }
            if (result == null)
            {
                throw new MissingResourceException(
                    "Can't find bundle for base name " + baseName + ", locale " + JavaLocaleName(locale),
                    baseName + "_" + JavaLocaleName(locale), "");
            }
            return result;
        }

        /// <summary>Gets a string (Java <c>getString</c>), searching the parent chain.</summary>
        /// <exception cref="MissingResourceException">The key is not in the bundle.</exception>
        public string GetString(string key)
        {
            return (string)GetObject(key);
        }

        /// <summary>Gets an object (Java <c>getObject</c>), searching the parent chain.</summary>
        /// <exception cref="MissingResourceException">The key is not in the bundle.</exception>
        public object GetObject(string key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }
            for (ResourceBundle? b = this; b != null; b = b.parent)
            {
                object? o = b.HandleGetObject(key);
                if (o != null)
                {
                    return o;
                }
            }
            throw new MissingResourceException(
                "Can't find resource for bundle " + GetType().FullName + ", key " + key,
                GetType().FullName, key);
        }

        /// <summary>Whether the key is in this bundle or its parents.</summary>
        public virtual bool ContainsKey(string key)
        {
            for (ResourceBundle? b = this; b != null; b = b.parent)
            {
                if (b.HandleGetObject(key) != null)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The value for a key in this bundle only, or <c>null</c>.</summary>
        protected abstract object? HandleGetObject(string key);

        /// <summary>The keys of this bundle only.</summary>
        protected abstract IEnumerable<string> HandleKeys();

        /// <summary>The keys of this bundle and its parents (Java <c>getKeys()</c>).</summary>
        public virtual IEnumerable<string> GetKeys()
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (ResourceBundle? b = this; b != null; b = b.parent)
            {
                foreach (string k in b.HandleKeys())
                {
                    if (seen.Add(k))
                    {
                        yield return k;
                    }
                }
            }
        }

        /// <summary>Clears the bundle cache (Java <c>clearCache()</c>).</summary>
        public static void ClearCache()
        {
            lock (cacheLock)
            {
                cache.Clear();
            }
        }

        // Most specific existing bundle for the locale's candidates (lang_COUNTRY, lang),
        // chained to the less specific ones and the base bundle. Null when only the base exists.
        private static ResourceBundle? Find(string baseName, CultureInfo locale)
        {
            List<CultureInfo> chain = new List<CultureInfo>();
            for (CultureInfo c = locale; c != null && c.Name.Length != 0; c = c.Parent)
            {
                chain.Add(c);
                if (Equals(c, c.Parent))
                {
                    break;
                }
            }
            ResourceBundle? root = Load(baseName, CultureInfo.InvariantCulture, null);
            ResourceBundle? current = root;
            ResourceBundle? found = null;
            for (int i = chain.Count - 1; i >= 0; i--)
            {
                ResourceBundle? b = Load(baseName, chain[i], current);
                if (b != null)
                {
                    current = b;
                    found = b;
                }
            }
            return found;
        }

        private static ResourceBundle? Load(string baseName, CultureInfo culture, ResourceBundle? parent)
        {
            string suffix = culture.Name.Length == 0 ? "" : "_" + JavaLocaleName(culture);
            string resourceName = baseName + suffix + ".properties";
            lock (cacheLock)
            {
                if (cache.TryGetValue(resourceName, out ResourceBundle cached))
                {
                    return ReferenceEquals(cached, NONE) ? null : cached;
                }
                ResourceBundle? b = null;
                using (Stream? s = OpenResource(resourceName))
                {
                    if (s != null)
                    {
                        b = new PropertyResourceBundle(s);
                        b.parent = parent;
                        b.name = baseName;
                        b.locale = culture;
                    }
                }
                cache[resourceName] = b ?? NONE;
                return b;
            }
        }

        private static Stream? OpenResource(string resourceName)
        {
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (a.IsDynamic)
                {
                    continue;
                }
                Stream s = a.GetManifestResourceStream(resourceName);
                if (s != null)
                {
                    return s;
                }
            }
            return null;
        }

        /// <summary>Java locale string (<c>fr_FR</c>) of a culture.</summary>
        internal static string JavaLocaleName(CultureInfo c)
        {
            return c.Name.Replace('-', '_');
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return name == null ? base.ToString() : name + (locale == null || locale.Name.Length == 0 ? "" : "_" + JavaLocaleName(locale));
        }
    }

    /// <summary>
    /// Java <c>java.util.PropertyResourceBundle</c>: a bundle read from a <c>.properties</c>
    /// stream (UTF-8, falling back to ISO-8859-1 when the bytes are not valid UTF-8, as in Java 9+).
    /// </summary>
    public class PropertyResourceBundle : ResourceBundle
    {
        private readonly Dictionary<string, string> lookup;

        /// <summary>Reads a bundle from a stream.</summary>
        public PropertyResourceBundle(Stream stream)
        {
            lookup = PropertiesParser.Load(stream);
        }

        /// <summary>Reads a bundle from a reader.</summary>
        public PropertyResourceBundle(TextReader reader)
        {
            lookup = PropertiesParser.Load(reader.ReadToEnd());
        }

        internal PropertyResourceBundle(Dictionary<string, string> lookup)
        {
            this.lookup = lookup;
        }

        /// <inheritdoc/>
        protected override object? HandleGetObject(string key)
        {
            return lookup.TryGetValue(key, out string v) ? v : null;
        }

        /// <inheritdoc/>
        protected override IEnumerable<string> HandleKeys()
        {
            return lookup.Keys;
        }
    }

    /// <summary>Parser for the Java <c>.properties</c> format (<c>java.util.Properties.load</c>).</summary>
    public static class PropertiesParser
    {
        /// <summary>Loads properties from a stream (UTF-8, else ISO-8859-1).</summary>
        public static Dictionary<string, string> Load(Stream stream)
        {
            byte[] bytes;
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                bytes = ms.ToArray();
            }
            string text;
            try
            {
                text = new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                text = Encoding.GetEncoding(28591).GetString(bytes);
            }
            if (text.Length > 0 && text[0] == '﻿')
            {
                text = text.Substring(1);
            }
            return Load(text);
        }

        /// <summary>Loads properties from text.</summary>
        /// <exception cref="ArgumentException">A malformed <c>\uXXXX</c> escape.</exception>
        public static Dictionary<string, string> Load(string text)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            int pos = 0;
            int len = text.Length;
            var logical = new StringBuilder();
            while (pos < len)
            {
                // one logical line
                logical.Length = 0;
                bool first = true;
                bool comment = false;
                while (true)
                {
                    int start = pos;
                    while (pos < len && text[pos] != '\n' && text[pos] != '\r')
                    {
                        pos++;
                    }
                    int end = pos;
                    if (pos < len)
                    {
                        pos += (text[pos] == '\r' && pos + 1 < len && text[pos + 1] == '\n') ? 2 : 1;
                    }
                    // leading whitespace is dropped on every natural line of a logical line
                    while (start < end && IsWhite(text[start]))
                    {
                        start++;
                    }
                    if (first)
                    {
                        if (start == end)
                        {
                            break;   // blank line
                        }
                        if (text[start] == '#' || text[start] == '!')
                        {
                            comment = true;
                            break;
                        }
                    }
                    first = false;
                    int backslashes = 0;
                    for (int i = end - 1; i >= start && text[i] == '\\'; i--)
                    {
                        backslashes++;
                    }
                    if ((backslashes & 1) == 1)
                    {
                        logical.Append(text, start, end - start - 1);
                        if (pos >= len)
                        {
                            break;
                        }
                        continue;
                    }
                    logical.Append(text, start, end - start);
                    break;
                }
                if (comment || logical.Length == 0)
                {
                    continue;
                }
                ParseLine(logical.ToString(), result);
            }
            return result;
        }

        private static void ParseLine(string line, Dictionary<string, string> result)
        {
            int n = line.Length;
            int keyEnd = 0;
            bool precedingBackslash = false;
            while (keyEnd < n)
            {
                char c = line[keyEnd];
                if ((c == '=' || c == ':' || IsWhite(c)) && !precedingBackslash)
                {
                    break;
                }
                precedingBackslash = c == '\\' && !precedingBackslash;
                keyEnd++;
            }
            int valueStart = keyEnd;
            while (valueStart < n && IsWhite(line[valueStart]))
            {
                valueStart++;
            }
            if (valueStart < n && (line[valueStart] == '=' || line[valueStart] == ':'))
            {
                valueStart++;
                while (valueStart < n && IsWhite(line[valueStart]))
                {
                    valueStart++;
                }
            }
            string key = Unescape(line, 0, keyEnd);
            string value = Unescape(line, valueStart, n);
            result[key] = value;
        }

        private static string Unescape(string s, int start, int end)
        {
            var sb = new StringBuilder(end - start);
            int i = start;
            while (i < end)
            {
                char c = s[i++];
                if (c != '\\' || i >= end)
                {
                    if (c != '\\')
                    {
                        sb.Append(c);
                    }
                    continue;
                }
                c = s[i++];
                switch (c)
                {
                    case 't':
                        sb.Append('\t');
                        break;
                    case 'n':
                        sb.Append('\n');
                        break;
                    case 'r':
                        sb.Append('\r');
                        break;
                    case 'f':
                        sb.Append('\f');
                        break;
                    case 'u':
                        if (i + 4 > end)
                        {
                            throw new ArgumentException("Malformed \\uxxxx encoding.");
                        }
                        int v = 0;
                        for (int k = 0; k < 4; k++)
                        {
                            int d = HexValue(s[i++]);
                            if (d < 0)
                            {
                                throw new ArgumentException("Malformed \\uxxxx encoding.");
                            }
                            v = (v << 4) | d;
                        }
                        sb.Append((char)v);
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        private static int HexValue(char c)
        {
            if (c >= '0' && c <= '9')
            {
                return c - '0';
            }
            if (c >= 'a' && c <= 'f')
            {
                return c - 'a' + 10;
            }
            if (c >= 'A' && c <= 'F')
            {
                return c - 'A' + 10;
            }
            return -1;
        }

        private static bool IsWhite(char c)
        {
            return c == ' ' || c == '\t' || c == '\f';
        }
    }
}
