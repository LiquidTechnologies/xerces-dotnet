/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: replaces the engine's org.eclipse.wst.xml.xpath2.processor.regex.Pattern
// (a modified copy of JDK 8 java.util.regex.Pattern: Oracle JDK code, not ported) with the same
// public shape over System.Text.RegularExpressions. See PatternTranslator for what is reproduced.

using System;
using System.Collections.Generic;
using System.Text;
using NetRegex = System.Text.RegularExpressions.Regex;
using NetRegexOptions = System.Text.RegularExpressions.RegexOptions;

namespace LiquidTechnologies.XPath2.Processor.Regex
{
    /// <summary>
    /// A compiled regular expression with the syntax of the engine's regex package: Java's
    /// <c>java.util.regex</c> (JDK 8) changed for XPath 2.0 regular expressions:
    /// <list type="number">
    /// <item><see cref="IGNORE_WHITESPACE"/> (Java's COMMENTS) ignores white space in the pattern
    /// but does not start comments at <c>#</c> (XPath flag "x");</item>
    /// <item>the escapes <c>\x \u</c> and other escapes XPath does not allow are errors; <c>.</c>,
    /// <c>\s</c> and <c>\S</c> follow XPath; <c>\i \I \c \C</c> are supported;</item>
    /// <item><c>\p{IsBlockName}</c> is a Unicode block (<c>\p{IsBasicLatin}</c>).</item>
    /// </list>
    /// The pattern is translated to a .NET regular expression; matching is done by .NET.
    /// </summary>
    public sealed class Pattern
    {
        /// <summary>Only '\n' ends a line for '.', '^' and '$'.</summary>
        public const int UNIX_LINES = 0x01;

        /// <summary>Case-insensitive matching of ASCII letters (all letters with <see cref="UNICODE_CASE"/>).</summary>
        public const int CASE_INSENSITIVE = 0x02;

        /// <summary>White space in the pattern is ignored (XPath flag "x").</summary>
        public const int IGNORE_WHITESPACE = 0x04;

        /// <summary>'^' and '$' match at line ends too.</summary>
        public const int MULTILINE = 0x08;

        /// <summary>The pattern is a literal string.</summary>
        public const int LITERAL = 0x10;

        /// <summary>'.' matches any character.</summary>
        public const int DOTALL = 0x20;

        /// <summary>With <see cref="CASE_INSENSITIVE"/>, Unicode case folding.</summary>
        public const int UNICODE_CASE = 0x40;

        /// <summary>Canonical equivalence (accepted, not implemented).</summary>
        public const int CANON_EQ = 0x80;

        /// <summary>Unicode versions of \d, \w and the POSIX classes.</summary>
        public const int UNICODE_CHARACTER_CLASS = 0x100;

        private readonly string pattern;
        private readonly int flags;
        private NetRegex matches;
        private NetRegex lookingAt;

        private Pattern(string regex, int f)
        {
            pattern = regex;
            flags = f;
            PatternTranslator t = PatternTranslator.Translate(regex, f);
            NetPattern = t.NetPattern;
            CapturingGroupCount = t.CapturingGroupCount;
            NamedGroups = t.NamedGroups;
            // Java's StartS: no match starts at the low surrogate of a pair
            Regex = new NetRegex(t.HasSupplementary ? "(?!(?<=[\\uD800-\\uDBFF])[\\uDC00-\\uDFFF])(?:" + NetPattern + ")" : NetPattern,
                                 NetRegexOptions.CultureInvariant);
        }

        /// <summary>The .NET pattern the expression was translated to.</summary>
        internal string NetPattern { get; }

        /// <summary>The .NET regular expression.</summary>
        internal NetRegex Regex { get; }

        /// <summary>The .NET regular expression anchored at both ends (<see cref="Matcher.Matches"/>).</summary>
        internal NetRegex MatchesRegex => matches ?? (matches = new NetRegex("\\A(?:" + NetPattern + ")\\z", NetRegexOptions.CultureInvariant));

        /// <summary>The .NET regular expression anchored at the start (<see cref="Matcher.LookingAt"/>).</summary>
        internal NetRegex LookingAtRegex => lookingAt ?? (lookingAt = new NetRegex("\\A(?:" + NetPattern + ")", NetRegexOptions.CultureInvariant));

        /// <summary>The number of capturing groups plus one.</summary>
        internal int CapturingGroupCount { get; }

        /// <summary>Named capturing groups and their numbers.</summary>
        internal IDictionary<string, int> NamedGroups { get; }

        /// <summary>Java <c>compile(String)</c>.</summary>
        /// <exception cref="PatternSyntaxException">the expression is not valid.</exception>
        public static Pattern Compile(string regex)
        {
            return new Pattern(regex, 0);
        }

        /// <summary>Java <c>compile(String, int)</c>.</summary>
        /// <exception cref="PatternSyntaxException">the expression is not valid.</exception>
        public static Pattern Compile(string regex, int flags)
        {
            return new Pattern(regex, flags);
        }

        /// <summary>Java <c>pattern()</c> (the source expression; a member cannot be named Pattern here).</summary>
        public string GetPattern() => pattern;

        /// <summary>Java <c>toString()</c>: the source expression.</summary>
        public override string ToString() => pattern;

        /// <summary>Java <c>flags()</c>.</summary>
        public int Flags() => flags;

        /// <summary>Java <c>matcher(CharSequence)</c>.</summary>
        public Matcher Matcher(string input)
        {
            return new Matcher(this, input);
        }

        /// <summary>Java <c>matches(String, CharSequence)</c>: whether the whole input matches.</summary>
        public static bool Matches(string regex, string input)
        {
            return Compile(regex).Matcher(input).Matches();
        }

        /// <summary>Java <c>split(CharSequence)</c>.</summary>
        public string[] Split(string input)
        {
            return Split(input, 0);
        }

        /// <summary>Java <c>split(CharSequence, int)</c> (JDK 8: no empty leading string for a zero-width match at the start).</summary>
        public string[] Split(string input, int limit)
        {
            int index = 0;
            bool matchLimited = limit > 0;
            var matchList = new List<string>();
            Matcher m = Matcher(input);
            while (m.Find())
            {
                if (!matchLimited || matchList.Count < limit - 1)
                {
                    if (index == 0 && index == m.Start() && m.Start() == m.End())
                    {
                        continue;
                    }
                    matchList.Add(input.Substring(index, m.Start() - index));
                    index = m.End();
                }
                else if (matchList.Count == limit - 1)
                {
                    matchList.Add(input.Substring(index));
                    index = m.End();
                }
            }
            if (index == 0)
            {
                return new[] { input };
            }
            if (!matchLimited || matchList.Count < limit)
            {
                matchList.Add(input.Substring(index));
            }
            int resultSize = matchList.Count;
            if (limit == 0)
            {
                while (resultSize > 0 && matchList[resultSize - 1].Length == 0)
                {
                    resultSize--;
                }
            }
            return matchList.GetRange(0, resultSize).ToArray();
        }

        /// <summary>Java <c>quote(String)</c>: a pattern that matches the string literally.</summary>
        public static string Quote(string s)
        {
            int slashEIndex = s.IndexOf("\\E", StringComparison.Ordinal);
            if (slashEIndex == -1)
            {
                return "\\Q" + s + "\\E";
            }
            var sb = new StringBuilder(s.Length * 2);
            sb.Append("\\Q");
            int current = 0;
            while ((slashEIndex = s.IndexOf("\\E", current, StringComparison.Ordinal)) != -1)
            {
                sb.Append(s, current, slashEIndex - current);
                current = slashEIndex + 2;
                sb.Append("\\E\\\\E\\Q");
            }
            sb.Append(s, current, s.Length - current);
            sb.Append("\\E");
            return sb.ToString();
        }
    }
}
