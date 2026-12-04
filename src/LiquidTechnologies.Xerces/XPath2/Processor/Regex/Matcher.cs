/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: replaces the engine's org.eclipse.wst.xml.xpath2.processor.regex.Matcher
// (a copy of JDK 8 java.util.regex.Matcher: Oracle JDK code, not ported) with the same public
// shape over System.Text.RegularExpressions. Regions, transparent/anchoring bounds, hitEnd and
// requireEnd are not provided (the engine does not use them).

using System;
using System.Text;
using NetMatch = System.Text.RegularExpressions.Match;

namespace LiquidTechnologies.XPath2.Processor.Regex
{
    /// <summary>Matches a <see cref="Pattern"/> against a string (Java's <c>Matcher</c>).</summary>
    public sealed class Matcher : MatchResult
    {
        private Pattern parentPattern;
        private string text;
        private NetMatch match;
        private int first = -1;
        private int last;
        private int lastAppendPosition;

        internal Matcher(Pattern parent, string text)
        {
            parentPattern = parent;
            this.text = text ?? throw new NullReferenceException();
            Reset();
        }

        /// <summary>Java <c>pattern()</c>.</summary>
        public Pattern Pattern() => parentPattern;

        /// <summary>Java <c>usePattern(Pattern)</c>: the position is kept, the groups are lost.</summary>
        public Matcher UsePattern(Pattern newPattern)
        {
            parentPattern = newPattern ?? throw new ArgumentException("Pattern cannot be null");
            match = null;
            return this;
        }

        /// <summary>Java <c>reset()</c>.</summary>
        public Matcher Reset()
        {
            first = -1;
            last = 0;
            match = null;
            lastAppendPosition = 0;
            return this;
        }

        /// <summary>Java <c>reset(CharSequence)</c>.</summary>
        public Matcher Reset(string input)
        {
            text = input ?? throw new NullReferenceException();
            return Reset();
        }

        /// <summary>Java <c>toMatchResult()</c>: a snapshot of the current match.</summary>
        public MatchResult ToMatchResult()
        {
            return new Snapshot(match, first, GroupCount(), text);
        }

        /// <summary>Java <c>find()</c>: the next match, after the previous one (one further after an empty match).</summary>
        public bool Find()
        {
            int nextSearchIndex = last;
            if (nextSearchIndex == first)
            {
                nextSearchIndex++;
            }
            if (nextSearchIndex > text.Length)
            {
                match = null;
                return false;
            }
            return Search(nextSearchIndex);
        }

        /// <summary>Java <c>find(int)</c>: resets, then finds from an index.</summary>
        /// <exception cref="ArgumentOutOfRangeException">the index is outside the input (Java IndexOutOfBoundsException).</exception>
        public bool Find(int start)
        {
            if (start < 0 || start > text.Length)
            {
                throw new ArgumentOutOfRangeException("Illegal start index", (Exception)null);
            }
            Reset();
            return Search(start);
        }

        /// <summary>Java <c>matches()</c>: whether the whole input matches.</summary>
        public bool Matches()
        {
            return Set(parentPattern.MatchesRegex.Match(text));
        }

        /// <summary>Java <c>lookingAt()</c>: whether the input starts with a match.</summary>
        public bool LookingAt()
        {
            return Set(parentPattern.LookingAtRegex.Match(text));
        }

        private bool Search(int from)
        {
            return Set(parentPattern.Regex.Match(text, from));
        }

        private bool Set(NetMatch m)
        {
            if (m.Success)
            {
                match = m;
                first = m.Index;
                last = m.Index + m.Length;
                return true;
            }
            match = null;
            first = -1;
            return false;
        }

        /// <summary>Java <c>start()</c>.</summary>
        /// <exception cref="InvalidOperationException">no match (Java IllegalStateException).</exception>
        public int Start()
        {
            CheckMatch();
            return first;
        }

        /// <summary>Java <c>start(int)</c>.</summary>
        public int Start(int group)
        {
            CheckMatch();
            CheckGroup(group);
            var g = match.Groups[group];
            return g.Success ? g.Index : -1;
        }

        /// <summary>Java <c>start(String)</c>.</summary>
        public int Start(string name)
        {
            return Start(GetMatchedGroupIndex(name));
        }

        /// <summary>Java <c>end()</c>.</summary>
        public int End()
        {
            CheckMatch();
            return last;
        }

        /// <summary>Java <c>end(int)</c>.</summary>
        public int End(int group)
        {
            CheckMatch();
            CheckGroup(group);
            var g = match.Groups[group];
            return g.Success ? g.Index + g.Length : -1;
        }

        /// <summary>Java <c>end(String)</c>.</summary>
        public int End(string name)
        {
            return End(GetMatchedGroupIndex(name));
        }

        /// <summary>Java <c>group()</c>.</summary>
        public string Group()
        {
            return Group(0);
        }

        /// <summary>Java <c>group(int)</c>: <c>null</c> if the group did not take part in the match.</summary>
        public string Group(int group)
        {
            if (first < 0)
            {
                throw new InvalidOperationException("No match found");
            }
            CheckGroup(group);
            var g = match.Groups[group];
            return g.Success ? g.Value : null;
        }

        /// <summary>Java <c>group(String)</c>.</summary>
        public string Group(string name)
        {
            return Group(GetMatchedGroupIndex(name));
        }

        /// <summary>Java <c>groupCount()</c>.</summary>
        public int GroupCount()
        {
            return parentPattern.CapturingGroupCount - 1;
        }

        /// <summary>Java <c>quoteReplacement(String)</c>.</summary>
        public static string QuoteReplacement(string s)
        {
            if (s.IndexOf('\\') == -1 && s.IndexOf('$') == -1)
            {
                return s;
            }
            var sb = new StringBuilder();
            foreach (char c in s)
            {
                if (c == '\\' || c == '$')
                {
                    sb.Append('\\');
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Java <c>appendReplacement(StringBuffer, String)</c>: the text since the last append, then the
        /// replacement with <c>$n</c>, <c>${name}</c> and <c>\x</c> processed.
        /// </summary>
        /// <exception cref="ArgumentException">a malformed replacement (Java IllegalArgumentException).</exception>
        /// <exception cref="ArgumentOutOfRangeException">a group that does not exist (Java IndexOutOfBoundsException).</exception>
        public Matcher AppendReplacement(StringBuilder sb, string replacement)
        {
            if (first < 0)
            {
                throw new InvalidOperationException("No match available");
            }
            int cursor = 0;
            var result = new StringBuilder();
            while (cursor < replacement.Length)
            {
                char nextChar = replacement[cursor];
                if (nextChar == '\\')
                {
                    cursor++;
                    if (cursor == replacement.Length)
                    {
                        throw new ArgumentException("character to be escaped is missing");
                    }
                    nextChar = replacement[cursor];
                    result.Append(nextChar);
                    cursor++;
                }
                else if (nextChar == '$')
                {
                    cursor++;
                    if (cursor == replacement.Length)
                    {
                        throw new ArgumentException("Illegal group reference: group index is missing");
                    }
                    nextChar = replacement[cursor];
                    int refNum;
                    if (nextChar == '{')
                    {
                        cursor++;
                        var gsb = new StringBuilder();
                        while (cursor < replacement.Length)
                        {
                            nextChar = replacement[cursor];
                            if ((nextChar >= 'a' && nextChar <= 'z') || (nextChar >= 'A' && nextChar <= 'Z')
                                || (nextChar >= '0' && nextChar <= '9'))
                            {
                                gsb.Append(nextChar);
                                cursor++;
                            }
                            else
                            {
                                break;
                            }
                        }
                        if (gsb.Length == 0)
                        {
                            throw new ArgumentException("named capturing group has 0 length name");
                        }
                        if (nextChar != '}')
                        {
                            throw new ArgumentException("named capturing group is missing trailing '}'");
                        }
                        string gname = gsb.ToString();
                        if (gname[0] >= '0' && gname[0] <= '9')
                        {
                            throw new ArgumentException("capturing group name {" + gname + "} starts with digit character");
                        }
                        if (!parentPattern.NamedGroups.TryGetValue(gname, out refNum))
                        {
                            throw new ArgumentException("No group with name {" + gname + "}");
                        }
                        cursor++;
                    }
                    else
                    {
                        refNum = nextChar - '0';
                        if (refNum < 0 || refNum > 9)
                        {
                            throw new ArgumentException("Illegal group reference");
                        }
                        cursor++;
                        while (cursor < replacement.Length)
                        {
                            int nextDigit = replacement[cursor] - '0';
                            if (nextDigit < 0 || nextDigit > 9)
                            {
                                break;
                            }
                            int newRefNum = refNum * 10 + nextDigit;
                            if (GroupCount() < newRefNum)
                            {
                                break;
                            }
                            refNum = newRefNum;
                            cursor++;
                        }
                    }
                    if (Start(refNum) != -1 && End(refNum) != -1)
                    {
                        result.Append(text, Start(refNum), End(refNum) - Start(refNum));
                    }
                }
                else
                {
                    result.Append(nextChar);
                    cursor++;
                }
            }
            sb.Append(text, lastAppendPosition, first - lastAppendPosition);
            sb.Append(result);
            lastAppendPosition = last;
            return this;
        }

        /// <summary>Java <c>appendTail(StringBuffer)</c>.</summary>
        public StringBuilder AppendTail(StringBuilder sb)
        {
            sb.Append(text, lastAppendPosition, text.Length - lastAppendPosition);
            return sb;
        }

        /// <summary>Java <c>replaceAll(String)</c>: every match replaced; the replacement is only read if there is a match.</summary>
        public string ReplaceAll(string replacement)
        {
            Reset();
            bool result = Find();
            if (result)
            {
                var sb = new StringBuilder();
                do
                {
                    AppendReplacement(sb, replacement);
                    result = Find();
                }
                while (result);
                AppendTail(sb);
                return sb.ToString();
            }
            return text;
        }

        /// <summary>Java <c>replaceFirst(String)</c>.</summary>
        public string ReplaceFirst(string replacement)
        {
            if (replacement == null)
            {
                throw new NullReferenceException("replacement");
            }
            Reset();
            if (!Find())
            {
                return text;
            }
            var sb = new StringBuilder();
            AppendReplacement(sb, replacement);
            AppendTail(sb);
            return sb.ToString();
        }

        /// <summary>Java <c>regionStart()</c>: always 0 (regions are not supported).</summary>
        public int RegionStart() => 0;

        /// <summary>Java <c>regionEnd()</c>: always the input length (regions are not supported).</summary>
        public int RegionEnd() => text.Length;

        /// <summary>Java <c>toString()</c>, with the engine's class name.</summary>
        public override string ToString()
        {
            return "org.eclipse.wst.xml.xpath2.regex.Matcher[pattern=" + parentPattern + " region=" + RegionStart()
                   + "," + RegionEnd() + " lastmatch=" + (first >= 0 && Group() != null ? Group() : string.Empty) + "]";
        }

        private void CheckMatch()
        {
            if (first < 0)
            {
                throw new InvalidOperationException("No match available");
            }
        }

        private void CheckGroup(int group)
        {
            if (group < 0 || group > GroupCount())
            {
                throw new ArgumentOutOfRangeException("No group " + group, (Exception)null);
            }
        }

        private int GetMatchedGroupIndex(string name)
        {
            if (name == null)
            {
                throw new NullReferenceException("Group name");
            }
            if (first < 0)
            {
                throw new InvalidOperationException("No match found");
            }
            if (!parentPattern.NamedGroups.TryGetValue(name, out int index))
            {
                throw new ArgumentException("No group with name <" + name + ">");
            }
            return index;
        }

        /// <summary>The result of toMatchResult.</summary>
        private sealed class Snapshot : MatchResult
        {
            private readonly NetMatch match;
            private readonly int first;
            private readonly int groupCount;
            private readonly string text;

            internal Snapshot(NetMatch match, int first, int groupCount, string text)
            {
                this.match = match;
                this.first = first;
                this.groupCount = groupCount;
                this.text = text;
            }

            public int Start()
            {
                Check(0);
                return first;
            }

            public int Start(int group)
            {
                Check(group);
                var g = match.Groups[group];
                return g.Success ? g.Index : -1;
            }

            public int End()
            {
                Check(0);
                return match.Index + match.Length;
            }

            public int End(int group)
            {
                Check(group);
                var g = match.Groups[group];
                return g.Success ? g.Index + g.Length : -1;
            }

            public string Group() => Group(0);

            public string Group(int group)
            {
                Check(group);
                var g = match.Groups[group];
                return g.Success ? text.Substring(g.Index, g.Length) : null;
            }

            public int GroupCount() => groupCount;

            private void Check(int group)
            {
                if (first < 0)
                {
                    throw new InvalidOperationException("No match available");
                }
                if (group < 0 || group > groupCount)
                {
                    throw new ArgumentOutOfRangeException("No group " + group, (Exception)null);
                }
            }
        }
    }
}
