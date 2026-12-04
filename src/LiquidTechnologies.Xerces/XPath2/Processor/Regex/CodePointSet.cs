/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: part of the regex rewrite over System.Text.RegularExpressions (the engine's
// regex package is Oracle JDK code and is not ported). Not converted from Java.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.XPath2.Processor.Regex
{
    /// <summary>
    /// An immutable set of Unicode code points (0 to 0x10FFFF) held as sorted, disjoint, inclusive
    /// ranges, and its translation to a .NET regex fragment that matches one code point of the set
    /// with Java's code point semantics (a surrogate pair is one character; a lone surrogate matches
    /// only where it is unpaired).
    /// </summary>
    internal sealed class CodePointSet
    {
        internal const int MaxCodePoint = 0x10FFFF;

        internal static readonly CodePointSet Empty = new CodePointSet(new int[0]);
        internal static readonly CodePointSet All = new CodePointSet(new[] { 0, MaxCodePoint });

        private static readonly Dictionary<string, CodePointSet> Cache = new Dictionary<string, CodePointSet>();
        private static sbyte[] categories;

        /// <summary>first0, last0, first1, last1, ... (sorted, disjoint, not adjacent).</summary>
        private readonly int[] ranges;

        private CodePointSet(int[] ranges)
        {
            this.ranges = ranges;
        }

        internal bool IsEmpty => ranges.Length == 0;

        internal static CodePointSet Single(int c) => new CodePointSet(new[] { c, c });

        internal static CodePointSet Range(int first, int last) => new CodePointSet(new[] { first, last });

        /// <summary>A set from unsorted, possibly overlapping (first, last) pairs.</summary>
        internal static CodePointSet FromPairs(IList<int> pairs)
        {
            var list = new List<KeyValuePair<int, int>>();
            for (int i = 0; i < pairs.Count; i += 2)
            {
                if (pairs[i] <= pairs[i + 1])
                {
                    list.Add(new KeyValuePair<int, int>(pairs[i], pairs[i + 1]));
                }
            }
            list.Sort((a, b) => a.Key.CompareTo(b.Key));
            var r = new List<int>();
            foreach (var p in list)
            {
                if (r.Count > 0 && p.Key <= r[r.Count - 1] + 1)
                {
                    if (p.Value > r[r.Count - 1])
                    {
                        r[r.Count - 1] = p.Value;
                    }
                }
                else
                {
                    r.Add(p.Key);
                    r.Add(p.Value);
                }
            }
            return new CodePointSet(r.ToArray());
        }

        /// <summary>Every code point satisfying a predicate (scans all code points; callers cache).</summary>
        internal static CodePointSet FromPredicate(Func<int, bool> predicate)
        {
            var r = new List<int>();
            int start = -1;
            for (int c = 0; c <= MaxCodePoint + 1; c++)
            {
                bool inSet = c <= MaxCodePoint && predicate(c);
                if (inSet && start < 0)
                {
                    start = c;
                }
                else if (!inSet && start >= 0)
                {
                    r.Add(start);
                    r.Add(c - 1);
                    start = -1;
                }
            }
            return new CodePointSet(r.ToArray());
        }

        internal bool Contains(int c)
        {
            int lo = 0;
            int hi = ranges.Length / 2 - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                if (c < ranges[2 * mid])
                {
                    hi = mid - 1;
                }
                else if (c > ranges[2 * mid + 1])
                {
                    lo = mid + 1;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        internal CodePointSet Union(CodePointSet other)
        {
            var pairs = new List<int>(ranges);
            pairs.AddRange(other.ranges);
            return FromPairs(pairs);
        }

        internal CodePointSet Complement()
        {
            var r = new List<int>();
            int next = 0;
            for (int i = 0; i < ranges.Length; i += 2)
            {
                if (ranges[i] > next)
                {
                    r.Add(next);
                    r.Add(ranges[i] - 1);
                }
                next = ranges[i + 1] + 1;
            }
            if (next <= MaxCodePoint)
            {
                r.Add(next);
                r.Add(MaxCodePoint);
            }
            return new CodePointSet(r.ToArray());
        }

        internal CodePointSet Intersect(CodePointSet other)
        {
            return Complement().Union(other.Complement()).Complement();
        }

        internal CodePointSet Difference(CodePointSet other)
        {
            return Intersect(other.Complement());
        }

        /// <summary>Adds the other ASCII case of every ASCII letter in the set (Java CASE_INSENSITIVE without UNICODE_CASE).</summary>
        internal CodePointSet WithAsciiCase()
        {
            var pairs = new List<int>(ranges);
            for (int c = 'A'; c <= 'Z'; c++)
            {
                if (Contains(c) || Contains(c + 32))
                {
                    pairs.Add(c);
                    pairs.Add(c);
                    pairs.Add(c + 32);
                    pairs.Add(c + 32);
                }
            }
            return FromPairs(pairs);
        }

        // ------------------------------------------------------------------
        // Named sets
        // ------------------------------------------------------------------

        /// <summary>A cached set, computed on first use.</summary>
        internal static CodePointSet Named(string key, Func<CodePointSet> create)
        {
            lock (Cache)
            {
                if (!Cache.TryGetValue(key, out CodePointSet set))
                {
                    Cache[key] = set = create();
                }
                return set;
            }
        }

        /// <summary>Code points whose general category is one of <paramref name="cats"/>.</summary>
        internal static CodePointSet Category(string key, params UnicodeCategory[] cats)
        {
            return Named("gc:" + key, () =>
            {
                sbyte[] table = Categories();
                var wanted = new bool[32];
                foreach (UnicodeCategory c in cats)
                {
                    wanted[(int)c] = true;
                }
                return FromPredicate(c => wanted[table[c]]);
            });
        }

        /// <summary>The general category of every code point (.NET's Unicode data).</summary>
        private static sbyte[] Categories()
        {
            lock (Cache)
            {
                if (categories == null)
                {
                    var t = new sbyte[MaxCodePoint + 1];
                    for (int c = 0; c <= MaxCodePoint; c++)
                    {
                        if (c < 0x10000)
                        {
                            t[c] = (sbyte)CharUnicodeInfo.GetUnicodeCategory((char)c);
                        }
                        else
                        {
                            t[c] = (sbyte)CharUnicodeInfo.GetUnicodeCategory(char.ConvertFromUtf32(c), 0);
                        }
                    }
                    categories = t;
                }
                return categories;
            }
        }

        /// <summary>XML 1.1 NameStartChar (the engine's \i).</summary>
        internal static CodePointSet XmlNameStart => Named("xml11:start", () => FromPredicate(XML11Char.IsXML11NameStart));

        /// <summary>XML 1.1 NameChar (the engine's \c).</summary>
        internal static CodePointSet XmlName => Named("xml11:name", () => FromPredicate(XML11Char.IsXML11Name));

        // ------------------------------------------------------------------
        // .NET regex output
        // ------------------------------------------------------------------

        /// <summary>A .NET regex fragment matching one code point of this set; usable before a quantifier.</summary>
        internal string ToRegex()
        {
            var alternatives = new List<string>();
            // supplementary code points: high surrogate followed by a low surrogate range
            var bmp = new List<int>();
            for (int i = 0; i < ranges.Length; i += 2)
            {
                int lo = ranges[i];
                int hi = ranges[i + 1];
                if (lo <= 0xFFFF)
                {
                    bmp.Add(lo);
                    bmp.Add(Math.Min(hi, 0xFFFF));
                }
                if (hi >= 0x10000)
                {
                    AddSupplementary(Math.Max(lo, 0x10000), hi, alternatives);
                }
            }
            // BMP code points, keeping surrogates apart. A high surrogate only matches where unpaired
            // (Java reads a pair as one code point); a low surrogate is only reached between the
            // halves of a pair where Java's find() starts there (see PatternTranslator.HasSupplementary)
            // or in a look-behind, and Java matches it alone then.
            var plain = new StringBuilder();
            var high = new StringBuilder();
            var low = new StringBuilder();
            for (int i = 0; i < bmp.Count; i += 2)
            {
                AddClipped(plain, bmp[i], bmp[i + 1], 0, 0xD7FF);
                AddClipped(high, bmp[i], bmp[i + 1], 0xD800, 0xDBFF);
                AddClipped(low, bmp[i], bmp[i + 1], 0xDC00, 0xDFFF);
                AddClipped(plain, bmp[i], bmp[i + 1], 0xE000, 0xFFFF);
            }
            if (high.Length > 0)
            {
                alternatives.Add("[" + high + "](?![\\uDC00-\\uDFFF])");
            }
            if (low.Length > 0)
            {
                alternatives.Add("[" + low + "]");
            }
            if (plain.Length > 0)
            {
                alternatives.Add("[" + plain + "]");
            }
            if (alternatives.Count == 0)
            {
                return "(?!)";
            }
            if (alternatives.Count == 1 && alternatives[0][0] == '[' && alternatives[0][alternatives[0].Length - 1] == ']')
            {
                return alternatives[0];
            }
            return "(?:" + string.Join("|", alternatives) + ")";
        }

        private static void AddSupplementary(int lo, int hi, List<string> alternatives)
        {
            int hLo = 0xD800 + ((lo - 0x10000) >> 10);
            int hHi = 0xD800 + ((hi - 0x10000) >> 10);
            int lLo = 0xDC00 + ((lo - 0x10000) & 0x3FF);
            int lHi = 0xDC00 + ((hi - 0x10000) & 0x3FF);
            if (hLo == hHi)
            {
                alternatives.Add(Unit(hLo) + "[" + RangeText(lLo, lHi) + "]");
                return;
            }
            alternatives.Add(Unit(hLo) + "[" + RangeText(lLo, 0xDFFF) + "]");
            if (hLo + 1 <= hHi - 1)
            {
                alternatives.Add("[" + RangeText(hLo + 1, hHi - 1) + "][\\uDC00-\\uDFFF]");
            }
            alternatives.Add(Unit(hHi) + "[" + RangeText(0xDC00, lHi) + "]");
        }

        private static void AddClipped(StringBuilder sb, int lo, int hi, int min, int max)
        {
            lo = Math.Max(lo, min);
            hi = Math.Min(hi, max);
            if (lo <= hi)
            {
                sb.Append(RangeText(lo, hi));
            }
        }

        private static string RangeText(int lo, int hi)
        {
            return lo == hi ? Unit(lo) : Unit(lo) + "-" + Unit(hi);
        }

        /// <summary>A UTF-16 code unit as a .NET regex escape.</summary>
        internal static string Unit(int c)
        {
            return "\\u" + c.ToString("X4", CultureInfo.InvariantCulture);
        }
    }
}
