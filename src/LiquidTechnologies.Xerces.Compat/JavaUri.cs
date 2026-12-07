/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// The part of Java's <c>java.net.URI</c> that the XPath 2.0 engine uses (<c>fn:resolve-uri</c>,
    /// <c>fn:doc</c>, <c>fn:collection</c>): parsing with Java's RFC 2396 grammar (including its
    /// acceptance of non-ASCII "other" characters and of an empty authority), <see cref="IsAbsolute"/>,
    /// <see cref="Resolve(JavaUri)"/> with Java's path normalisation, and <see cref="ToString"/>.
    /// Components are kept in their raw (escaped) form. Checked against the JDK by
    /// <c>Compat/JavaUriTest</c> (tools/oracle/JdkOracle.java). Xerces' own
    /// <c>org.apache.xerces.util.URI</c> is a different class (LiquidTechnologies.Xerces.Util.URI).
    /// </summary>
    public sealed class JavaUri
    {
        private const string Unreserved = "-_.!~*'()";
        private const string Reserved = ";/?:@&=+$,";
        private const string PathPunct = ";/:@&=+$,";
        private const string RegistryPunct = "$,;:@&=+";

        private string? scheme;
        private string? schemeSpecificPart; // opaque URIs only
        private string? authority;
        private string? path;               // null for an opaque URI
        private string? query;
        private string? fragment;
        private string? text;

        private JavaUri()
        {
        }

        /// <summary>Java <c>new URI(String)</c>.</summary>
        /// <exception cref="UriFormatException">the string is not a URI (Java <c>URISyntaxException</c>).</exception>
        public JavaUri(string str)
        {
            if (str == null)
            {
                throw new NullReferenceException();
            }
            new Parser(this, str).Parse();
            text = str;
        }

        /// <summary>Java <c>URI.create(String)</c>.</summary>
        /// <exception cref="ArgumentException">the string is not a URI (Java <c>IllegalArgumentException</c>).</exception>
        public static JavaUri Create(string str)
        {
            try
            {
                return new JavaUri(str);
            }
            catch (UriFormatException e)
            {
                throw new ArgumentException(e.Message, e);
            }
        }

        /// <summary>Java <c>isAbsolute()</c>: the URI has a scheme.</summary>
        public bool IsAbsolute()
        {
            return scheme != null;
        }

        /// <summary>Java <c>isOpaque()</c>: absolute, with a scheme-specific part not starting with '/'.</summary>
        public bool IsOpaque()
        {
            return path == null;
        }

        /// <summary>Java <c>getScheme()</c>.</summary>
        public string? GetScheme() => scheme;

        /// <summary>Java <c>getRawAuthority()</c>.</summary>
        public string? GetRawAuthority() => authority;

        /// <summary>Java <c>getRawPath()</c>.</summary>
        public string? GetRawPath() => path;

        /// <summary>Java <c>getRawQuery()</c>.</summary>
        public string? GetRawQuery() => query;

        /// <summary>Java <c>getRawFragment()</c>.</summary>
        public string? GetRawFragment() => fragment;

        /// <summary>Java <c>resolve(String)</c>: <c>resolve(URI.create(str))</c>.</summary>
        /// <exception cref="ArgumentException">the string is not a URI.</exception>
        public JavaUri Resolve(string str)
        {
            return Resolve(Create(str));
        }

        /// <summary>Java <c>resolve(URI)</c> (RFC 2396 section 5.2, as the JDK implements it).</summary>
        public JavaUri Resolve(JavaUri child)
        {
            // an absolute child, or an opaque base: the child itself
            if (child.IsOpaque() || IsOpaque() || child.scheme != null)
            {
                return child;
            }
            // a fragment-only reference: this URI with the child's fragment
            if (child.fragment != null && child.path!.Length == 0 && child.authority == null && child.query == null) // PORT: not opaque, so path is set
            {
                if (fragment != null && child.fragment == fragment)
                {
                    return this;
                }
                return new JavaUri
                {
                    scheme = scheme, authority = authority, path = path, query = query,
                    fragment = child.fragment,
                };
            }
            var ru = new JavaUri { scheme = scheme, query = child.query, fragment = child.fragment };
            if (child.authority == null)
            {
                ru.authority = authority;
                if (child.path!.Length > 0 && child.path[0] == '/')
                {
                    ru.path = child.path;
                }
                else
                {
                    // JDK 19+: an empty base path under an authority resolves as "/" for a non-empty child path (http://a + g ->
                    // http://a/g; older JDKs gave http://ag)
                    string bp = path!.Length == 0 && authority != null && child.path.Length > 0 ? "/" : path;
                    ru.path = Normalize(ResolvePath(bp, child.path));
                }
            }
            else
            {
                ru.authority = child.authority;
                ru.path = child.path;
            }
            return ru;
        }

        /// <summary>Java <c>toString()</c>: the original string, or the components put together.</summary>
        public override string ToString()
        {
            if (text == null)
            {
                var sb = new StringBuilder();
                if (scheme != null)
                {
                    sb.Append(scheme).Append(':');
                }
                if (IsOpaque())
                {
                    sb.Append(schemeSpecificPart);
                }
                else
                {
                    if (authority != null)
                    {
                        sb.Append("//").Append(authority);
                    }
                    sb.Append(path);
                    if (query != null)
                    {
                        sb.Append('?').Append(query);
                    }
                }
                if (fragment != null)
                {
                    sb.Append('#').Append(fragment);
                }
                text = sb.ToString();
            }
            return text;
        }

        /// <summary>Equal string forms (simpler than Java's component-wise equality; the engine does not compare URIs).</summary>
        public override bool Equals(object? obj)
        {
            return obj is JavaUri u && ToString() == u.ToString();
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        /// <summary>The JDK's resolvePath: the base up to its last '/', then the child.</summary>
        private static string ResolvePath(string basePath, string child)
        {
            int i = basePath.LastIndexOf('/');
            if (child.Length == 0)
            {
                return i >= 0 ? basePath.Substring(0, i + 1) : string.Empty;
            }
            return i >= 0 ? basePath.Substring(0, i + 1) + child : child;
        }

        /// <summary>
        /// The JDK's path normalisation: '.' segments are removed, 'segment/..' pairs (segment not
        /// '..') are removed, redundant slashes collapse, a kept segment keeps the slash that
        /// followed it, and a relative result whose first segment has a ':' gains a "./" prefix.
        /// </summary>
        private static string Normalize(string ps)
        {
            if (ps.Length == 0)
            {
                return ps;
            }
            bool absolute = ps[0] == '/';
            var segs = new List<string>();
            var slash = new List<bool>();
            int p = 0;
            int n = ps.Length;
            while (p < n && ps[p] == '/')
            {
                p++;
            }
            while (p < n)
            {
                int q = ps.IndexOf('/', p);
                if (q < 0)
                {
                    segs.Add(ps.Substring(p));
                    slash.Add(false);
                    break;
                }
                segs.Add(ps.Substring(p, q - p));
                slash.Add(true);
                p = q;
                while (p < n && ps[p] == '/')
                {
                    p++;
                }
            }
            var removed = new bool[segs.Count];
            for (int i = 0; i < segs.Count; i++)
            {
                if (segs[i] == ".")
                {
                    removed[i] = true;
                }
                else if (segs[i] == "..")
                {
                    int j = i - 1;
                    while (j >= 0 && removed[j])
                    {
                        j--;
                    }
                    if (j >= 0 && segs[j] != "..")
                    {
                        removed[i] = true;
                        removed[j] = true;
                    }
                }
            }
            var sb = new StringBuilder();
            if (absolute)
            {
                sb.Append('/');
            }
            else
            {
                int f = 0;
                while (f < segs.Count && removed[f])
                {
                    f++;
                }
                if (f > 0 && f < segs.Count && segs[f].IndexOf(':') >= 0)
                {
                    sb.Append("./");
                }
            }
            for (int i = 0; i < segs.Count; i++)
            {
                if (removed[i])
                {
                    continue;
                }
                sb.Append(segs[i]);
                if (slash[i])
                {
                    sb.Append('/');
                }
            }
            return sb.ToString();
        }

        /// <summary>The JDK's RFC 2396 parser (URI.Parser), for the components the port keeps.</summary>
        private sealed class Parser
        {
            private readonly JavaUri uri;
            private readonly string input;

            internal Parser(JavaUri uri, string input)
            {
                this.uri = uri;
                this.input = input;
            }

            internal void Parse()
            {
                int n = input.Length;
                int p = Scan(0, n, "/?#", ":");
                if (p >= 0 && At(p, n, ':'))
                {
                    if (p == 0)
                    {
                        Fail("Expected scheme name", 0);
                    }
                    if (!IsAlpha(input[0]))
                    {
                        Fail("Illegal character in scheme name", 0);
                    }
                    for (int i = 1; i < p; i++)
                    {
                        char c = input[i];
                        if (!IsAlpha(c) && !IsDigit(c) && c != '+' && c != '-' && c != '.')
                        {
                            Fail("Illegal character in scheme name", i);
                        }
                    }
                    uri.scheme = input.Substring(0, p);
                    p++;
                    if (At(p, n, '/'))
                    {
                        p = ParseHierarchical(p, n);
                    }
                    else
                    {
                        int q = Scan(p, n, string.Empty, "#");
                        if (q <= p)
                        {
                            Fail("Expected scheme-specific part", p);
                        }
                        CheckChars(p, q, Uric, "opaque part");
                        uri.schemeSpecificPart = input.Substring(p, q - p);
                        p = q;
                    }
                }
                else
                {
                    p = ParseHierarchical(0, n);
                }
                if (At(p, n, '#'))
                {
                    CheckChars(p + 1, n, Uric, "fragment");
                    uri.fragment = input.Substring(p + 1);
                    p = n;
                }
                if (p < n)
                {
                    Fail("end of URI", p);
                }
            }

            private int ParseHierarchical(int start, int n)
            {
                int p = start;
                if (At(p, n, '/') && At(p + 1, n, '/'))
                {
                    p += 2;
                    int q = Scan(p, n, string.Empty, "/?#");
                    if (q > p)
                    {
                        ParseAuthority(p, q);
                        p = q;
                    }
                    else if (q >= n)
                    {
                        Fail("Expected authority", p);
                    }
                    // the JDK accepts an empty authority before a path, query or fragment
                }
                int e = Scan(p, n, string.Empty, "?#");
                CheckChars(p, e, PathChar, "path");
                uri.path = input.Substring(p, e - p);
                p = e;
                if (At(p, n, '?'))
                {
                    p++;
                    e = Scan(p, n, string.Empty, "#");
                    CheckChars(p, e, Uric, "query");
                    uri.query = input.Substring(p, e - p);
                    p = e;
                }
                return p;
            }

            private void ParseAuthority(int start, int n)
            {
                // a server-based authority may hold an IPv6 literal in brackets; otherwise every
                // character must be a registry-based authority character
                int open = input.IndexOf('[', start, n - start);
                if (open >= 0)
                {
                    int close = input.IndexOf(']', open, n - open);
                    if (close < 0)
                    {
                        Fail("Expected closing bracket for IPv6 address", n);
                    }
                    // address, then an optional scope id after an escaped '%' ("%25eth0")
                    int scope = input.IndexOf('%', open, close - open);
                    for (int i = open + 1; i < (scope >= 0 ? scope : close); i++)
                    {
                        char c = input[i];
                        if (!IsHex(c) && c != ':' && c != '.')
                        {
                            Fail("Malformed IPv6 address", i);
                        }
                    }
                    if (scope >= 0)
                    {
                        CheckChars(scope, close, c => IsAlpha(c) || IsDigit(c), "scope id");
                    }
                    CheckChars(start, open, RegistryChar, "authority");
                    CheckChars(close + 1, n, c => IsDigit(c) || c == ':', "authority");
                }
                else
                {
                    CheckChars(start, n, RegistryChar, "authority");
                }
                uri.authority = input.Substring(start, n - start);
            }

            /// <summary>
            /// The JDK's scan: the index of the first char in [start, end) that is in
            /// <paramref name="stop"/>, or end; -1 if a char in <paramref name="err"/> comes first.
            /// </summary>
            private int Scan(int start, int end, string err, string stop)
            {
                int p = start;
                while (p < end)
                {
                    char c = input[p];
                    if (err.IndexOf(c) >= 0)
                    {
                        return -1;
                    }
                    if (stop.IndexOf(c) >= 0)
                    {
                        break;
                    }
                    p++;
                }
                return p;
            }

            private bool At(int p, int n, char c)
            {
                return p < n && input[p] == c;
            }

            private void CheckChars(int start, int end, Func<char, bool> allowed, string what)
            {
                for (int p = start; p < end; p++)
                {
                    char c = input[p];
                    if (c == '%')
                    {
                        if (p + 2 < end && IsHex(input[p + 1]) && IsHex(input[p + 2]))
                        {
                            p += 2;
                            continue;
                        }
                        Fail("Malformed escape pair", p);
                    }
                    if (!allowed(c))
                    {
                        Fail("Illegal character in " + what, p);
                    }
                }
            }

            private void Fail(string reason, int index)
            {
                throw new UriFormatException(reason + " at index " + index + ": " + input);
            }

            private static bool IsAlpha(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

            private static bool IsDigit(char c) => c >= '0' && c <= '9';

            private static bool IsHex(char c) => IsDigit(c) || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');

            /// <summary>Java's "other" category: non-ASCII, not a control and not a space character.</summary>
            private static bool IsOther(char c) => c > 127 && !char.IsControl(c) && !IsSpaceChar(c);

            private static bool IsSpaceChar(char c)
            {
                switch (char.GetUnicodeCategory(c))
                {
                    case System.Globalization.UnicodeCategory.SpaceSeparator:
                    case System.Globalization.UnicodeCategory.LineSeparator:
                    case System.Globalization.UnicodeCategory.ParagraphSeparator:
                        return true;
                    default:
                        return false;
                }
            }

            private static bool IsUnreserved(char c) => IsAlpha(c) || IsDigit(c) || Unreserved.IndexOf(c) >= 0;

            private static bool Uric(char c) => IsUnreserved(c) || Reserved.IndexOf(c) >= 0 || IsOther(c);

            private static bool PathChar(char c) => IsUnreserved(c) || PathPunct.IndexOf(c) >= 0 || IsOther(c);

            private static bool RegistryChar(char c) => IsUnreserved(c) || RegistryPunct.IndexOf(c) >= 0 || IsOther(c);
        }
    }
}
