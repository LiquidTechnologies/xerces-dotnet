/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: part of the regex rewrite over System.Text.RegularExpressions (the engine's
// regex package is Oracle JDK code and is not ported). Not converted from Java: it re-implements
// the syntax that package accepts (java.util.regex of JDK 8 with the XPath 2.0 changes listed on
// Pattern) and translates it to a .NET pattern.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LiquidTechnologies.XPath2.Processor.Regex
{
    /// <summary>
    /// Parses a pattern with the rules of the engine's regex package and writes the equivalent .NET
    /// pattern. What it reproduces:
    /// <list type="bullet">
    /// <item>acceptance and error messages of the Java parser (including <c>\Q...\E</c>, inline flags,
    /// counted closures, possessive quantifiers, look-behind length checks);</item>
    /// <item>JDK 8 character classes: union of nested classes, <c>&amp;&amp;</c> intersection, negation
    /// applied range by range, one shared set of Latin-1 bits per class;</item>
    /// <item>the XPath changes: <c>.</c> excludes only CR and LF, <c>\s</c> is the four XML white space
    /// characters, <c>\i \I \c \C</c> are XML 1.1 name classes, <c>\p{IsName}</c> is a Unicode
    /// block, the escapes <c>\0 \a \e \f \u \v \x</c> are errors, flag <see cref="Pattern.IGNORE_WHITESPACE"/>
    /// ignores white space but not <c>#</c> comments;</item>
    /// <item>Java semantics where .NET differs: case-insensitive matching folds ASCII letters only
    /// (unless <see cref="Pattern.UNICODE_CASE"/>), <c>\d \w</c> are ASCII, <c>^</c> in multiline
    /// mode does not match at the end of the input, a surrogate pair is one character, capturing
    /// groups (named ones too) are numbered left to right.</item>
    /// </list>
    /// Not reproduced: <see cref="Pattern.CANON_EQ"/> (ignored) and the <c>java*</c> character
    /// properties other than those with a general-category equivalent.
    /// </summary>
    internal sealed class PatternTranslator
    {
        private const int MaxReps = 0x7FFFFFFF;
        private const char RefStart = '\uE000';
        private const char RefEnd = '\uE001';

        private readonly string pattern;
        private int flags;
        private int[] temp;
        private int patternLength;
        private int cursor;
        private int capturingGroupCount = 1;
        private bool hasSupplementary;
        private readonly Dictionary<string, int> namedGroups = new Dictionary<string, int>();

        // the second result of Escape: what a meta escape matches
        private Frag root;
        private CodePointSet rootSet;

        private PatternTranslator(string pattern, int flags)
        {
            this.pattern = pattern;
            this.flags = flags;
        }

        /// <summary>The .NET pattern.</summary>
        internal string NetPattern { get; private set; }

        /// <summary>
        /// Java's hasSupplementary: the pattern has a supplementary character or a complemented
        /// category or block, so find() never starts a match between the halves of a surrogate pair
        /// (Java's StartS; otherwise Start advances one char at a time).
        /// </summary>
        internal bool HasSupplementary => hasSupplementary;

        /// <summary>Java's capturingGroupCount: the number of capturing groups plus one.</summary>
        internal int CapturingGroupCount => capturingGroupCount;

        /// <summary>Named groups and their numbers.</summary>
        internal IDictionary<string, int> NamedGroups => namedGroups;

        /// <exception cref="PatternSyntaxException">the pattern is not valid.</exception>
        internal static PatternTranslator Translate(string pattern, int flags)
        {
            var t = new PatternTranslator(pattern, flags);
            t.Compile();
            return t;
        }

        // ------------------------------------------------------------------
        // Fragments of the output
        // ------------------------------------------------------------------

        /// <summary>A piece of .NET pattern.</summary>
        private sealed class Frag
        {
            internal string Text;

            /// <summary>Java's node chain for this piece, as far as study() sees it (look-behind lengths).</summary>
            internal List<SNode> Nodes;

            /// <summary>What a quantifier applies to: an atom, a group (Body) or a zero-length group node.</summary>
            internal GroupKind Kind;

            /// <summary>The body of a group (Kind Group).</summary>
            internal List<SNode> Body;

            /// <summary>Can take a quantifier as it is (one escape, class or group).</summary>
            internal bool Unit;

            internal Frag(string text, bool unit, params SNode[] nodes)
            {
                Text = text;
                Unit = unit;
                Nodes = new List<SNode>(nodes);
            }

            internal string AsUnit() => Unit ? Text : "(?:" + Text + ")";
        }

        private static Frag SetFrag(CodePointSet set) => new Frag(set.ToRegex(), true, SFixed.One);

        private static Frag Assertion(string text) => new Frag(text, false);

        private bool Has(int f) => (flags & f) != 0;

        // ------------------------------------------------------------------
        // Driver
        // ------------------------------------------------------------------

        private void Compile()
        {
            if (Has(Pattern.UNICODE_CHARACTER_CLASS))
            {
                flags |= Pattern.UNICODE_CASE;
            }
            var cps = new List<int>();
            for (int i = 0; i < pattern.Length; i++)
            {
                if (char.IsHighSurrogate(pattern[i]) && i + 1 < pattern.Length && char.IsLowSurrogate(pattern[i + 1]))
                {
                    cps.Add(char.ConvertToUtf32(pattern[i], pattern[i + 1]));
                    hasSupplementary = true;
                    i++;
                }
                else
                {
                    cps.Add(pattern[i]);
                }
            }
            patternLength = cps.Count;
            temp = new int[patternLength + 4];
            cps.CopyTo(temp);

            string text;
            if (Has(Pattern.LITERAL))
            {
                var sb = new StringBuilder();
                for (int i = 0; i < patternLength; i++)
                {
                    sb.Append(Literal(temp[i]).Text);
                }
                text = sb.ToString();
            }
            else
            {
                RemoveQEQuoting();
                Frag f = Expr();
                if (patternLength != cursor)
                {
                    if (Peek() == ')')
                    {
                        throw Error("Unmatched closing ')'");
                    }
                    throw Error("Unexpected internal error");
                }
                text = f.Text;
            }
            NetPattern = ResolveReferences(text);
        }

        /// <summary>Back references to groups that do not exist never match (Java); .NET would reject them.</summary>
        private string ResolveReferences(string text)
        {
            if (text.IndexOf(RefStart) < 0)
            {
                return text;
            }
            var sb = new StringBuilder();
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c != RefStart)
                {
                    sb.Append(c);
                    i++;
                    continue;
                }
                int e = text.IndexOf(RefEnd, i);
                string spec = text.Substring(i + 1, e - i - 1);
                bool ci = spec[0] == 'i';
                int n = int.Parse(spec.Substring(1), CultureInfo.InvariantCulture);
                if (n >= capturingGroupCount)
                {
                    sb.Append("(?!)");
                }
                else
                {
                    sb.Append(ci ? "(?i:\\" + n + ")" : "(?:\\" + n + ")");
                }
                i = e + 1;
            }
            return sb.ToString();
        }

        /// <summary>Java's RemoveQEQuoting: \Q...\E becomes escaped characters.</summary>
        private void RemoveQEQuoting()
        {
            int pLen = patternLength;
            int i = 0;
            while (i < pLen - 1)
            {
                if (temp[i] != '\\')
                {
                    i += 1;
                }
                else if (temp[i + 1] != 'Q')
                {
                    i += 2;
                }
                else
                {
                    break;
                }
            }
            if (i >= pLen - 1)
            {
                return;
            }
            var output = new List<int>();
            for (int k = 0; k < i; k++)
            {
                output.Add(temp[k]);
            }
            i += 2;
            bool inQuote = true;
            bool beginQuote = true;
            while (i < pLen)
            {
                int c = temp[i++];
                if (c > 127 || IsAsciiAlpha(c))
                {
                    output.Add(c);
                }
                else if (IsAsciiDigit(c))
                {
                    if (beginQuote)
                    {
                        // Java writes \x3 before a digit that starts a quote (so it cannot extend an
                        // escape before \Q); the engine rejects \x, so such a pattern is an error.
                        output.Add('\\');
                        output.Add('x');
                        output.Add('3');
                    }
                    output.Add(c);
                }
                else if (c != '\\')
                {
                    if (inQuote)
                    {
                        output.Add('\\');
                    }
                    output.Add(c);
                }
                else if (inQuote)
                {
                    if (temp[i] == 'E')
                    {
                        i++;
                        inQuote = false;
                    }
                    else
                    {
                        output.Add('\\');
                        output.Add('\\');
                    }
                }
                else
                {
                    if (temp[i] == 'Q')
                    {
                        i++;
                        inQuote = true;
                        beginQuote = true;
                        continue;
                    }
                    output.Add(c);
                    if (i != pLen)
                    {
                        output.Add(temp[i++]);
                    }
                }
                beginQuote = false;
            }
            patternLength = output.Count;
            temp = new int[patternLength + 4];
            output.CopyTo(temp);
        }

        // ------------------------------------------------------------------
        // Cursor (Java's peek/read/next/skip, with IGNORE_WHITESPACE)
        // ------------------------------------------------------------------

        private static bool IsSpace(int ch) => ch == ' ' || (ch >= 0x09 && ch <= 0x0D);

        private int Peek()
        {
            int ch = temp[cursor];
            if (Has(Pattern.IGNORE_WHITESPACE))
            {
                ch = PeekPastWhitespace(ch);
            }
            return ch;
        }

        private int Read()
        {
            int ch = temp[cursor++];
            if (Has(Pattern.IGNORE_WHITESPACE))
            {
                ch = ParsePastWhitespace(ch);
            }
            return ch;
        }

        private int Next()
        {
            int ch = temp[++cursor];
            if (Has(Pattern.IGNORE_WHITESPACE))
            {
                ch = PeekPastWhitespace(ch);
            }
            return ch;
        }

        private int NextEscaped() => temp[++cursor];

        private int PeekPastWhitespace(int ch)
        {
            while (IsSpace(ch))
            {
                ch = temp[++cursor];
            }
            return ch;
        }

        private int ParsePastWhitespace(int ch)
        {
            while (IsSpace(ch))
            {
                ch = temp[cursor++];
            }
            return ch;
        }

        private void Unread() => cursor--;

        private int Skip()
        {
            int i = cursor;
            int ch = temp[i + 1];
            cursor = i + 2;
            return ch;
        }

        private void Mark(int c) => temp[patternLength] = c;

        private void Accept(int ch, string s)
        {
            int testChar = temp[cursor++];
            if (Has(Pattern.IGNORE_WHITESPACE))
            {
                testChar = ParsePastWhitespace(testChar);
            }
            if (ch != testChar)
            {
                throw Error(s);
            }
        }

        private PatternSyntaxException Error(string s) => new PatternSyntaxException(s, pattern, cursor - 1);

        // ------------------------------------------------------------------
        // Expressions
        // ------------------------------------------------------------------

        private Frag Expr()
        {
            var alternatives = new List<string>();
            var nodes = new List<List<SNode>>();
            for (;;)
            {
                Frag f = Sequence();
                alternatives.Add(f.Text);
                nodes.Add(f.Nodes);
                if (Peek() != '|')
                {
                    break;
                }
                Next();
            }
            if (alternatives.Count == 1)
            {
                return new Frag(alternatives[0], false) { Nodes = nodes[0] };
            }
            return new Frag(string.Join("|", alternatives), false, new SBranch(nodes));
        }

        private Frag Sequence()
        {
            var sb = new StringBuilder();
            var nodes = new List<SNode>();
            for (;;)
            {
                int ch = Peek();
                Frag node;
                bool loop = true;
                switch (ch)
                {
                    case '(':
                        node = Group0();
                        if (node == null)
                        {
                            continue;
                        }
                        sb.Append(node.AsUnit());
                        nodes.AddRange(node.Nodes);
                        continue;
                    case '[':
                        node = SetFrag(Clazz(true).Eval());
                        break;
                    case '\\':
                        ch = NextEscaped();
                        if (ch == 'p' || ch == 'P')
                        {
                            bool oneLetter = true;
                            bool comp = ch == 'P';
                            ch = Next();
                            if (ch != '{')
                            {
                                Unread();
                            }
                            else
                            {
                                oneLetter = false;
                            }
                            node = SetFrag(Family(oneLetter, comp));
                        }
                        else
                        {
                            Unread();
                            node = Atom();
                        }
                        break;
                    case '^':
                        Next();
                        if (Has(Pattern.MULTILINE))
                        {
                            node = Has(Pattern.UNIX_LINES)
                                ? Assertion("(?:\\A|(?<=\\n))(?!\\z)")
                                : Assertion("(?:\\A|(?<=[\\n\\r\\u0085\\u2028\\u2029]))(?!(?<=\\r)\\n)(?!\\z)");
                        }
                        else
                        {
                            node = Assertion("\\A");
                        }
                        break;
                    case '$':
                        Next();
                        node = Dollar(Has(Pattern.MULTILINE));
                        break;
                    case '.':
                        Next();
                        node = SetFrag(Has(Pattern.DOTALL) ? CodePointSet.All : XPathDot);
                        break;
                    case '|':
                    case ')':
                        loop = false;
                        node = null;
                        break;
                    case ']':
                    case '}':
                        node = Atom();
                        break;
                    case '?':
                    case '*':
                    case '+':
                        Next();
                        throw Error("Dangling meta character '" + (char)ch + "'");
                    case 0:
                        if (cursor >= patternLength)
                        {
                            loop = false;
                            node = null;
                            break;
                        }
                        node = Atom();
                        break;
                    default:
                        node = Atom();
                        break;
                }
                if (!loop)
                {
                    break;
                }
                node = Closure(node);
                sb.Append(node.AsUnit());
                nodes.AddRange(node.Nodes);
            }
            return new Frag(sb.ToString(), false) { Nodes = nodes };
        }

        private Frag Dollar(bool multiline)
        {
            if (Has(Pattern.UNIX_LINES))
            {
                return Assertion(multiline ? "(?=\\n|\\z)" : "(?=\\n?\\z)");
            }
            return Assertion(multiline
                ? "(?=[\\n\\r\\u0085\\u2028\\u2029]|\\z)(?!(?<=\\r)\\n)"
                : "(?=(?:\\r\\n|[\\n\\r\\u0085\\u2028\\u2029])?\\z)(?!(?<=\\r)\\n)");
        }

        /// <summary>One literal character or one escape (Java's atom produces a slice; a quantifier applies to its last character, as here).</summary>
        private Frag Atom()
        {
            int ch = Peek();
            switch (ch)
            {
                case '*':
                case '+':
                case '?':
                case '{':
                case '$':
                case '.':
                case '^':
                case '(':
                case '[':
                case '|':
                case ')':
                    return new Frag("(?:)", true); // an empty slice (before a counted closure: "{2}")
                case '\\':
                    ch = NextEscaped();
                    if (ch == 'p' || ch == 'P')
                    {
                        bool comp = ch == 'P';
                        bool oneLetter = true;
                        ch = Next();
                        if (ch != '{')
                        {
                            Unread();
                        }
                        else
                        {
                            oneLetter = false;
                        }
                        return SetFrag(Family(oneLetter, comp));
                    }
                    Unread();
                    ch = Escape(false, true);
                    if (ch >= 0)
                    {
                        return Literal(ch);
                    }
                    return root;
                case 0:
                    if (cursor >= patternLength)
                    {
                        return new Frag("(?:)", true);
                    }
                    Next();
                    return Literal(0);
                default:
                    Next();
                    return Literal(ch);
            }
        }

        /// <summary>A literal character, with Java's case folding.</summary>
        private Frag Literal(int c)
        {
            if (Has(Pattern.CASE_INSENSITIVE))
            {
                if (Has(Pattern.UNICODE_CASE))
                {
                    return SetFrag(UnicodeCaseSet(c));
                }
                if (IsAsciiAlpha(c))
                {
                    int lower = c | 0x20;
                    return new Frag("[" + CodePointSet.Unit(lower - 32) + CodePointSet.Unit(lower) + "]", true, SFixed.One);
                }
            }
            if (c >= 0xD800 && c <= 0xDFFF)
            {
                return SetFrag(CodePointSet.Single(c)); // a lone surrogate matches only where unpaired
            }
            if (c <= 0xFFFF)
            {
                return new Frag(CodePointSet.Unit(c), true, SFixed.One);
            }
            string pair = char.ConvertFromUtf32(c);
            return new Frag("(?:" + CodePointSet.Unit(pair[0]) + CodePointSet.Unit(pair[1]) + ")", true, SFixed.One);
        }

        /// <summary>A character and its simple case mappings (Java's UNICODE_CASE, approximately).</summary>
        private static CodePointSet UnicodeCaseSet(int c)
        {
            if (c > 0xFFFF)
            {
                return CodePointSet.Single(c);
            }
            char ch = (char)c;
            return CodePointSet.FromPairs(new int[]
            {
                c, c, char.ToUpperInvariant(ch), char.ToUpperInvariant(ch),
                char.ToLowerInvariant(ch), char.ToLowerInvariant(ch),
                char.ToLowerInvariant(char.ToUpperInvariant(ch)), char.ToLowerInvariant(char.ToUpperInvariant(ch)),
            });
        }

        private Frag Ref(int refNum)
        {
            for (;;)
            {
                int ch = Peek();
                if (ch < '0' || ch > '9')
                {
                    break;
                }
                int newRefNum = refNum * 10 + (ch - '0');
                if (capturingGroupCount - 1 < newRefNum)
                {
                    break;
                }
                refNum = newRefNum;
                Read();
            }
            string spec = (Has(Pattern.CASE_INSENSITIVE) ? "i" : "c") + refNum.ToString(CultureInfo.InvariantCulture);
            return new Frag(RefStart + spec + RefEnd, true, new SRef());
        }

        /// <summary>
        /// Java's escape(): the character an escape stands for, or -1 with <see cref="root"/> (and,
        /// for a character class escape, <see cref="rootSet"/>) set.
        /// </summary>
        private int Escape(bool inclass, bool create)
        {
            int ch = Skip();
            rootSet = null;
            switch (ch)
            {
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    if (inclass)
                    {
                        break;
                    }
                    if (create)
                    {
                        root = Ref(ch - '0');
                    }
                    return -1;
                case 'A':
                    if (inclass)
                    {
                        break;
                    }
                    root = Assertion("\\A");
                    return -1;
                case 'B':
                    if (inclass)
                    {
                        break;
                    }
                    root = Bound(false);
                    return -1;
                case 'C':
                    return SetRoot(CodePointSet.XmlName.Complement());
                case 'D':
                    return SetRoot(Digit.Complement());
                case 'G':
                    if (inclass)
                    {
                        break;
                    }
                    root = Assertion("\\G");
                    return -1;
                case 'H':
                    return SetRoot(HorizWS.Complement());
                case 'I':
                    return SetRoot(CodePointSet.XmlNameStart.Complement());
                case 'R':
                    if (inclass)
                    {
                        break;
                    }
                    root = new Frag("(?>\\r\\n|[\\n\\u000B\\u000C\\r\\u0085\\u2028\\u2029])", true, new SFixed(1, 2));
                    return -1;
                case 'S':
                    return SetRoot(XPathWhitespace.Complement());
                case 'V':
                    return SetRoot(VertWS.Complement());
                case 'W':
                    return SetRoot(Word.Complement());
                case 'Z':
                    if (inclass)
                    {
                        break;
                    }
                    root = Dollar(false);
                    return -1;
                case 'b':
                    if (inclass)
                    {
                        break;
                    }
                    root = Bound(true);
                    return -1;
                case 'c':
                    return SetRoot(CodePointSet.XmlName);
                case 'd':
                    return SetRoot(Digit);
                case 'h':
                    return SetRoot(HorizWS);
                case 'i':
                    return SetRoot(CodePointSet.XmlNameStart);
                case 'k':
                    if (inclass)
                    {
                        break;
                    }
                    if (Read() != '<')
                    {
                        throw Error("\\k is not followed by '<' for named capturing group");
                    }
                    string name = GroupName(Read());
                    if (!namedGroups.ContainsKey(name))
                    {
                        throw Error("(named capturing group <" + name + "> does not exit");
                    }
                    if (create)
                    {
                        root = Ref(namedGroups[name]);
                    }
                    return -1;
                case 'n':
                    return '\n';
                case 'r':
                    return '\r';
                case 's':
                    return SetRoot(XPathWhitespace);
                case 't':
                    return '\t';
                case 'w':
                    return SetRoot(Word);
                case 'z':
                    if (inclass)
                    {
                        break;
                    }
                    root = Assertion("\\z");
                    return -1;
                case '0':
                case 'E':
                case 'F':
                case 'J':
                case 'K':
                case 'L':
                case 'M':
                case 'N':
                case 'O':
                case 'P':
                case 'Q':
                case 'T':
                case 'U':
                case 'X':
                case 'Y':
                case 'a':
                case 'e':
                case 'f':
                case 'g':
                case 'j':
                case 'l':
                case 'm':
                case 'o':
                case 'p':
                case 'q':
                case 'u':
                case 'v':
                case 'x':
                case 'y':
                    break;
                default:
                    return ch;
            }
            throw Error("Illegal/unsupported escape sequence");
        }

        private int SetRoot(CodePointSet set)
        {
            rootSet = set;
            root = SetFrag(set);
            return -1;
        }

        private Frag Bound(bool both)
        {
            string w = BoundWord.ToRegex();
            return Assertion(both
                ? "(?:(?<=" + w + ")(?!" + w + ")|(?<!" + w + ")(?=" + w + "))"
                : "(?:(?<=" + w + ")(?=" + w + ")|(?<!" + w + ")(?!" + w + "))");
        }

        private string GroupName(int ch)
        {
            var sb = new StringBuilder();
            sb.Append(char.ConvertFromUtf32(ch));
            while (IsAsciiAlpha(ch = Read()) || IsAsciiDigit(ch))
            {
                sb.Append((char)ch);
            }
            if (sb.Length == 0)
            {
                throw Error("named capturing group has 0 length name");
            }
            if (ch != '>')
            {
                throw Error("named capturing group is missing trailing '>'");
            }
            return sb.ToString();
        }

        /// <summary>Java's group0(): a group with its quantifier, or <c>null</c> for an inline flag group.</summary>
        private Frag Group0()
        {
            int save = flags;
            Frag body;
            string open;
            bool zeroWidth = false;
            bool atomic = false;
            int ch = Next();
            if (ch == '?')
            {
                ch = Skip();
                switch (ch)
                {
                    case ':':
                        open = "(?:";
                        body = Expr();
                        break;
                    case '=':
                    case '!':
                        open = ch == '=' ? "(?=" : "(?!";
                        body = Expr();
                        zeroWidth = true;
                        break;
                    case '>':
                        open = "(?>";
                        body = Expr();
                        atomic = true;
                        break;
                    case '<':
                        ch = Read();
                        if (IsAsciiAlpha(ch))
                        {
                            string name = GroupName(ch);
                            if (namedGroups.ContainsKey(name))
                            {
                                throw Error("Named capturing group <" + name + "> is already defined");
                            }
                            namedGroups[name] = capturingGroupCount++;
                            open = "(";
                            body = Expr();
                            break;
                        }
                        body = Expr();
                        var info = new TreeInfo();
                        Study(body.Nodes, 0, info);
                        if (!info.MaxValid)
                        {
                            throw Error("Look-behind group does not have an obvious maximum length");
                        }
                        if (ch == '=')
                        {
                            open = "(?<=";
                        }
                        else if (ch == '!')
                        {
                            open = "(?<!";
                        }
                        else
                        {
                            throw Error("Unknown look-behind group");
                        }
                        zeroWidth = true;
                        break;
                    case '$':
                    case '@':
                        throw Error("Unknown group type");
                    default:
                        Unread();
                        AddFlag();
                        ch = Read();
                        if (ch == ')')
                        {
                            return null;
                        }
                        if (ch != ':')
                        {
                            throw Error("Unknown inline modifier");
                        }
                        open = "(?:";
                        body = Expr();
                        break;
                }
            }
            else
            {
                capturingGroupCount++;
                open = "(";
                body = Expr();
            }
            Accept(')', "Unclosed group");
            flags = save;
            var group = new Frag(open + body.Text + ")", true);
            if (zeroWidth)
            {
                group.Kind = GroupKind.ZeroLength; // Pos, Neg, Behind, NotBehind: study() sees nothing
            }
            else if (atomic)
            {
                group.Kind = GroupKind.ZeroLength; // Ques(head, INDEPENDENT)
                group.Nodes.Add(new SQues(body.Nodes, true));
            }
            else
            {
                group.Kind = GroupKind.Group;
                group.Body = body.Nodes;
                group.Nodes.AddRange(body.Nodes);
            }
            return Closure(group);
        }

        private void AddFlag()
        {
            int ch = Peek();
            for (;;)
            {
                switch (ch)
                {
                    case 'i':
                        flags |= Pattern.CASE_INSENSITIVE;
                        break;
                    case 'm':
                        flags |= Pattern.MULTILINE;
                        break;
                    case 's':
                        flags |= Pattern.DOTALL;
                        break;
                    case 'd':
                        flags |= Pattern.UNIX_LINES;
                        break;
                    case 'u':
                        flags |= Pattern.UNICODE_CASE;
                        break;
                    case 'c':
                        flags |= Pattern.CANON_EQ;
                        break;
                    case 'x':
                        flags |= Pattern.IGNORE_WHITESPACE;
                        break;
                    case 'U':
                        flags |= Pattern.UNICODE_CHARACTER_CLASS | Pattern.UNICODE_CASE;
                        break;
                    case '-':
                        Next();
                        SubFlag();
                        return;
                    default:
                        return;
                }
                ch = Next();
            }
        }

        private void SubFlag()
        {
            int ch = Peek();
            for (;;)
            {
                switch (ch)
                {
                    case 'i':
                        flags &= ~Pattern.CASE_INSENSITIVE;
                        break;
                    case 'm':
                        flags &= ~Pattern.MULTILINE;
                        break;
                    case 's':
                        flags &= ~Pattern.DOTALL;
                        break;
                    case 'd':
                        flags &= ~Pattern.UNIX_LINES;
                        break;
                    case 'u':
                        flags &= ~Pattern.UNICODE_CASE;
                        break;
                    case 'c':
                        flags &= ~Pattern.CANON_EQ;
                        break;
                    case 'x':
                        flags &= ~Pattern.IGNORE_WHITESPACE;
                        break;
                    case 'U':
                        flags &= ~(Pattern.UNICODE_CHARACTER_CLASS | Pattern.UNICODE_CASE);
                        return;
                    default:
                        return;
                }
                ch = Next();
            }
        }

        /// <summary>Java's closure(): an optional quantifier after <paramref name="prev"/>.</summary>
        private Frag Closure(Frag prev)
        {
            int ch = Peek();
            string q;
            int min;
            int max;
            switch (ch)
            {
                case '?':
                    ch = Next();
                    q = "?";
                    min = -1;
                    max = 1;
                    break;
                case '*':
                    ch = Next();
                    q = "*";
                    min = 0;
                    max = MaxReps;
                    break;
                case '+':
                    ch = Next();
                    q = "+";
                    min = 1;
                    max = MaxReps;
                    break;
                case '{':
                    ch = temp[cursor + 1];
                    if (!IsAsciiDigit(ch))
                    {
                        throw Error("Illegal repetition");
                    }
                    Skip();
                    int cmin = 0;
                    do
                    {
                        cmin = unchecked(cmin * 10 + (ch - '0'));
                    }
                    while (IsAsciiDigit(ch = Read()));
                    int cmax = cmin;
                    if (ch == ',')
                    {
                        ch = Read();
                        cmax = MaxReps;
                        if (ch != '}')
                        {
                            cmax = 0;
                            while (IsAsciiDigit(ch))
                            {
                                cmax = unchecked(cmax * 10 + (ch - '0'));
                                ch = Read();
                            }
                        }
                    }
                    if (ch != '}')
                    {
                        throw Error("Unclosed counted closure");
                    }
                    if ((cmin | cmax | unchecked(cmax - cmin)) < 0)
                    {
                        throw Error("Illegal repetition range");
                    }
                    q = cmax == cmin ? "{" + cmin + "}" : cmax == MaxReps ? "{" + cmin + ",}" : "{" + cmin + "," + cmax + "}";
                    ch = Peek();
                    min = cmin;
                    max = cmax;
                    break;
                default:
                    return prev;
            }
            if (ch == '?')
            {
                Next();
                return new Frag(prev.AsUnit() + q + "?", false, QuantifiedNode(prev, min, max, false));
            }
            if (ch == '+')
            {
                Next();
                return new Frag("(?>" + prev.AsUnit() + q + ")", true, QuantifiedNode(prev, min, max, true));
            }
            return new Frag(prev.AsUnit() + q, false, QuantifiedNode(prev, min, max, false));
        }

        /// <summary>
        /// The node Java's closure() and group0() make for a quantified atom or group (min -1: "?").
        /// </summary>
        private static SNode QuantifiedNode(Frag prev, int min, int max, bool possessive)
        {
            bool ques = min < 0;
            if (prev.Kind != GroupKind.Group)
            {
                // closure() on an atom, or on a zero length group node (head == tail in group0)
                return ques ? (SNode)new SQues(prev.Nodes, false) : new SCurly(prev.Nodes, min, max);
            }
            if (ques)
            {
                return possessive ? (SNode)new SQues(prev.Body, false) : new SBranch(new List<List<SNode>> { prev.Body, new List<SNode>() });
            }
            if (possessive || Study(prev.Body, 0, new TreeInfo()))
            {
                return new SCurly(prev.Body, min, max); // Curly or GroupCurly
            }
            return new SLoop(); // Prolog and Loop
        }

        // ------------------------------------------------------------------
        // Java's TreeInfo/study(): the minimum and maximum length of a node chain, as int arithmetic
        // that may overflow, so a look-behind is accepted or rejected exactly as Java does
        // ------------------------------------------------------------------

        private enum GroupKind
        {
            Atom,
            Group,
            ZeroLength,
        }

        private sealed class TreeInfo
        {
            internal int MinLength;
            internal int MaxLength;
            internal bool MaxValid = true;
            internal bool Deterministic = true;

            internal void Reset()
            {
                MinLength = 0;
                MaxLength = 0;
                MaxValid = true;
                Deterministic = true;
            }
        }

        private abstract class SNode
        {
        }

        /// <summary>CharProperty, Slice (per code point), LineEnding.</summary>
        private sealed class SFixed : SNode
        {
            internal static readonly SFixed One = new SFixed(1, 1);
            internal readonly int Min;
            internal readonly int Max;

            internal SFixed(int min, int max)
            {
                Min = min;
                Max = max;
            }
        }

        /// <summary>BackRef, CIBackRef.</summary>
        private sealed class SRef : SNode
        {
        }

        /// <summary>Curly, GroupCurly.</summary>
        private sealed class SCurly : SNode
        {
            internal readonly List<SNode> Atom;
            internal readonly int Cmin;
            internal readonly int Cmax;

            internal SCurly(List<SNode> atom, int cmin, int cmax)
            {
                Atom = atom;
                Cmin = cmin;
                Cmax = cmax;
            }
        }

        /// <summary>Ques (independent: the (?&gt;X) group).</summary>
        private sealed class SQues : SNode
        {
            internal readonly List<SNode> Atom;
            internal readonly bool Independent;

            internal SQues(List<SNode> atom, bool independent)
            {
                Atom = atom;
                Independent = independent;
            }
        }

        /// <summary>Branch: alternatives, then what follows it.</summary>
        private sealed class SBranch : SNode
        {
            internal readonly List<List<SNode>> Atoms;

            internal SBranch(List<List<SNode>> atoms)
            {
                Atoms = atoms;
            }
        }

        /// <summary>Prolog/Loop/LazyLoop.</summary>
        private sealed class SLoop : SNode
        {
        }

        /// <summary>study() of the chain <paramref name="nodes"/> from <paramref name="from"/>; returns as Java's does.</summary>
        private static bool Study(List<SNode> nodes, int from, TreeInfo info)
        {
            unchecked
            {
                for (int i = from; i < nodes.Count; i++)
                {
                    switch (nodes[i])
                    {
                        case SFixed f:
                            info.MinLength += f.Min;
                            info.MaxLength += f.Max;
                            break;
                        case SRef _:
                            info.MaxValid = false;
                            break;
                        case SCurly c:
                        {
                            int minL = info.MinLength;
                            int maxL = info.MaxLength;
                            bool maxV = info.MaxValid;
                            bool detm = info.Deterministic;
                            info.Reset();
                            Study(c.Atom, 0, info);
                            int t = info.MinLength * c.Cmin + minL;
                            if (t < minL)
                            {
                                t = 0xFFFFFFF;
                            }
                            info.MinLength = t;
                            if (maxV & info.MaxValid)
                            {
                                t = info.MaxLength * c.Cmax + maxL;
                                info.MaxLength = t;
                                if (t < maxL)
                                {
                                    info.MaxValid = false;
                                }
                            }
                            else
                            {
                                info.MaxValid = false;
                            }
                            info.Deterministic = info.Deterministic && c.Cmin == c.Cmax && detm;
                            break;
                        }
                        case SQues q:
                            if (q.Independent)
                            {
                                Study(q.Atom, 0, info);
                            }
                            else
                            {
                                int minL = info.MinLength;
                                Study(q.Atom, 0, info);
                                info.MinLength = minL;
                                info.Deterministic = false;
                            }
                            break;
                        case SBranch b:
                        {
                            int minL = info.MinLength;
                            int maxL = info.MaxLength;
                            bool maxV = info.MaxValid;
                            int minL2 = int.MaxValue;
                            int maxL2 = -1;
                            foreach (List<SNode> atom in b.Atoms)
                            {
                                info.Reset();
                                Study(atom, 0, info);
                                minL2 = Math.Min(minL2, info.MinLength);
                                maxL2 = Math.Max(maxL2, info.MaxLength);
                                maxV &= info.MaxValid;
                            }
                            minL += minL2;
                            maxL += maxL2;
                            info.Reset();
                            Study(nodes, i + 1, info);
                            info.MinLength += minL;
                            info.MaxLength += maxL;
                            info.MaxValid &= maxV;
                            info.Deterministic = false;
                            return false;
                        }
                        case SLoop _:
                            info.MaxValid = false;
                            info.Deterministic = false;
                            return false;
                    }
                }
                return info.Deterministic;
            }
        }

        // ------------------------------------------------------------------
        // Character classes (JDK 8 semantics, evaluated lazily as Java's CharProperty tree is)
        // ------------------------------------------------------------------

        private abstract class CharExpr
        {
            internal abstract CodePointSet Eval();
        }

        private sealed class Leaf : CharExpr
        {
            private readonly CodePointSet set;

            internal Leaf(CodePointSet set)
            {
                this.set = set;
            }

            internal override CodePointSet Eval() => set;
        }

        /// <summary>Java's BitClass: Latin-1 characters of one class, added to as the class is parsed.</summary>
        private sealed class Bits : CharExpr
        {
            private readonly bool[] bits = new bool[256];

            internal Bits Add(int c, int flags)
            {
                if ((flags & Pattern.CASE_INSENSITIVE) != 0)
                {
                    if (c < 128)
                    {
                        bits[ToAsciiUpper(c)] = true;
                        bits[ToAsciiLower(c)] = true;
                    }
                    else if ((flags & Pattern.UNICODE_CASE) != 0)
                    {
                        int lc = char.ToLowerInvariant((char)c);
                        int uc = char.ToUpperInvariant((char)c);
                        if (lc < 256)
                        {
                            bits[lc] = true;
                        }
                        if (uc < 256)
                        {
                            bits[uc] = true;
                        }
                    }
                }
                bits[c] = true;
                return this;
            }

            internal override CodePointSet Eval()
            {
                var pairs = new List<int>();
                for (int c = 0; c < 256; c++)
                {
                    if (bits[c])
                    {
                        pairs.Add(c);
                        pairs.Add(c);
                    }
                }
                return CodePointSet.FromPairs(pairs);
            }
        }

        private sealed class Op : CharExpr
        {
            private readonly char op;
            private readonly CharExpr a;
            private readonly CharExpr b;

            internal Op(char op, CharExpr a, CharExpr b)
            {
                this.op = op;
                this.a = a;
                this.b = b;
            }

            internal override CodePointSet Eval()
            {
                switch (op)
                {
                    case '|':
                        return a.Eval().Union(b.Eval());
                    case '&':
                        return a.Eval().Intersect(b.Eval());
                    case '-':
                        return a.Eval().Difference(b.Eval());
                    default:
                        return a.Eval().Complement();
                }
            }
        }

        private static CharExpr Union(CharExpr a, CharExpr b) => new Op('|', a, b);

        private static CharExpr Intersection(CharExpr a, CharExpr b) => new Op('&', a, b);

        private static CharExpr SetDifference(CharExpr a, CharExpr b) => new Op('-', a, b);

        private static CharExpr Complement(CharExpr a) => new Op('^', a, null);

        /// <summary>Java's clazz(): a character class; consumes the ']' if <paramref name="consume"/>.</summary>
        private CharExpr Clazz(bool consume)
        {
            CharExpr prev = null;
            CharExpr node = null;
            var bits = new Bits();
            bool include = true;
            bool firstInClass = true;
            int ch = Next();
            for (;;)
            {
                switch (ch)
                {
                    case '^':
                        if (firstInClass)
                        {
                            if (temp[cursor - 1] != '[')
                            {
                                break;
                            }
                            ch = Next();
                            include = !include;
                            continue;
                        }
                        break;
                    case '[':
                        firstInClass = false;
                        node = Clazz(true);
                        prev = prev == null ? node : Union(prev, node);
                        ch = Peek();
                        continue;
                    case '&':
                        firstInClass = false;
                        ch = Next();
                        if (ch == '&')
                        {
                            ch = Next();
                            CharExpr rightNode = null;
                            while (ch != ']' && ch != '&')
                            {
                                if (ch == '[')
                                {
                                    rightNode = rightNode == null ? Clazz(true) : Union(rightNode, Clazz(true));
                                }
                                else
                                {
                                    Unread();
                                    rightNode = Clazz(false);
                                }
                                ch = Peek();
                            }
                            if (rightNode != null)
                            {
                                node = rightNode;
                            }
                            if (prev == null)
                            {
                                if (rightNode == null)
                                {
                                    throw Error("Bad class syntax");
                                }
                                prev = rightNode;
                            }
                            else
                            {
                                // with no right side, node is the class's previous node (as in Java)
                                prev = Intersection(prev, node ?? new Leaf(CodePointSet.Empty));
                            }
                        }
                        else
                        {
                            Unread();
                            break;
                        }
                        continue;
                    case 0:
                        firstInClass = false;
                        if (cursor >= patternLength)
                        {
                            throw Error("Unclosed character class");
                        }
                        break;
                    case ']':
                        firstInClass = false;
                        if (prev != null)
                        {
                            if (consume)
                            {
                                Next();
                            }
                            return prev;
                        }
                        break;
                    default:
                        firstInClass = false;
                        break;
                }
                node = Range(bits);
                if (include)
                {
                    if (prev == null)
                    {
                        prev = node;
                    }
                    else if (!ReferenceEquals(prev, node))
                    {
                        prev = Union(prev, node);
                    }
                }
                else
                {
                    if (prev == null)
                    {
                        prev = Complement(node);
                    }
                    else if (!ReferenceEquals(prev, node))
                    {
                        prev = SetDifference(prev, node);
                    }
                }
                ch = Peek();
            }
        }

        private CharExpr BitsOrSingle(Bits bits, int ch)
        {
            if (ch < 256 && !(Has(Pattern.CASE_INSENSITIVE) && Has(Pattern.UNICODE_CASE)
                              && (ch == 0xff || ch == 0xb5 || ch == 0x49 || ch == 0x69 || ch == 0x53 || ch == 0x73
                                  || ch == 0x4b || ch == 0x6b || ch == 0xc5 || ch == 0xe5)))
            {
                return bits.Add(ch, flags);
            }
            return new Leaf(SingleSet(ch));
        }

        /// <summary>Java's newSingle as a set.</summary>
        private CodePointSet SingleSet(int ch)
        {
            if (Has(Pattern.CASE_INSENSITIVE))
            {
                if (Has(Pattern.UNICODE_CASE))
                {
                    return UnicodeCaseSet(ch);
                }
                if (IsAsciiAlpha(ch))
                {
                    return CodePointSet.FromPairs(new[] { ToAsciiLower(ch), ToAsciiLower(ch), ToAsciiUpper(ch), ToAsciiUpper(ch) });
                }
            }
            return CodePointSet.Single(ch);
        }

        /// <summary>Java's range(): one character, a range, an escape or a property inside a class.</summary>
        private CharExpr Range(Bits bits)
        {
            int ch = Peek();
            if (ch == '\\')
            {
                ch = NextEscaped();
                if (ch == 'p' || ch == 'P')
                {
                    bool comp = ch == 'P';
                    bool oneLetter = true;
                    ch = Next();
                    if (ch != '{')
                    {
                        Unread();
                    }
                    else
                    {
                        oneLetter = false;
                    }
                    return new Leaf(Family(oneLetter, comp));
                }
                Unread();
                ch = Escape(true, true);
                if (ch == -1)
                {
                    return new Leaf(rootSet);
                }
            }
            else
            {
                Next();
            }
            if (ch >= 0)
            {
                if (Peek() == '-')
                {
                    int endRange = temp[cursor + 1];
                    if (endRange == '[')
                    {
                        return BitsOrSingle(bits, ch);
                    }
                    if (endRange != ']')
                    {
                        Next();
                        int m = Peek();
                        if (m == '\\')
                        {
                            m = Escape(true, false);
                        }
                        else
                        {
                            Next();
                        }
                        if (m < ch)
                        {
                            throw Error("Illegal character range");
                        }
                        CodePointSet r = CodePointSet.Range(ch, m);
                        if (Has(Pattern.CASE_INSENSITIVE))
                        {
                            r = Has(Pattern.UNICODE_CASE) ? UnicodeCaseRange(ch, m) : r.WithAsciiCase();
                        }
                        return new Leaf(r);
                    }
                }
                return BitsOrSingle(bits, ch);
            }
            throw Error("Unexpected character '" + (char)ch + "'");
        }

        private static CodePointSet UnicodeCaseRange(int lo, int hi)
        {
            var pairs = new List<int> { lo, hi };
            for (int c = lo; c <= hi && c <= 0xFFFF; c++)
            {
                int u = char.ToUpperInvariant((char)c);
                int l = char.ToLowerInvariant((char)c);
                pairs.Add(u);
                pairs.Add(u);
                pairs.Add(l);
                pairs.Add(l);
            }
            return CodePointSet.FromPairs(pairs);
        }

        /// <summary>Java's family(): \pX, \p{Name}, \PX, \P{Name}.</summary>
        private CodePointSet Family(bool singleLetter, bool maybeComplement)
        {
            Next();
            string name;
            if (singleLetter)
            {
                int c = temp[cursor];
                name = c > 0xFFFF ? char.ConvertFromUtf32(c) : ((char)c).ToString();
                Read();
            }
            else
            {
                int i = cursor;
                Mark('}');
                while (Read() != '}')
                {
                }
                Mark(0);
                int j = cursor;
                if (j > patternLength)
                {
                    throw Error("Unclosed character family");
                }
                if (i + 1 >= j)
                {
                    throw Error("Empty character family");
                }
                var sb = new StringBuilder();
                for (int k = i; k < j - 1; k++)
                {
                    sb.Append(char.ConvertFromUtf32(temp[k]));
                }
                name = sb.ToString();
            }
            CodePointSet node;
            bool categoryOrBlock;
            if (name.StartsWith("Is", StringComparison.Ordinal))
            {
                node = UnicodeBlocks.ForName(name.Substring(2));
                if (node == null)
                {
                    throw Error("Unknown character block name {" + name.Substring(2) + "}");
                }
                categoryOrBlock = true;
            }
            else
            {
                node = Property(name);
                if (node == null)
                {
                    throw Error("Unknown character property name {" + name + "}");
                }
                categoryOrBlock = name.Length <= 2 && name != "L1"; // the general category names
            }
            if (maybeComplement)
            {
                if (categoryOrBlock)
                {
                    hasSupplementary = true;
                }
                return node.Complement();
            }
            return node;
        }

        /// <summary>Java's CharPropertyNames (general categories and the POSIX/ASCII classes).</summary>
        private static CodePointSet Property(string name)
        {
            switch (name)
            {
                case "Cn": return CodePointSet.Category(name, UnicodeCategory.OtherNotAssigned);
                case "Lu": return CodePointSet.Category(name, UnicodeCategory.UppercaseLetter);
                case "Ll": return CodePointSet.Category(name, UnicodeCategory.LowercaseLetter);
                case "Lt": return CodePointSet.Category(name, UnicodeCategory.TitlecaseLetter);
                case "Lm": return CodePointSet.Category(name, UnicodeCategory.ModifierLetter);
                case "Lo": return CodePointSet.Category(name, UnicodeCategory.OtherLetter);
                case "Mn": return CodePointSet.Category(name, UnicodeCategory.NonSpacingMark);
                case "Me": return CodePointSet.Category(name, UnicodeCategory.EnclosingMark);
                case "Mc": return CodePointSet.Category(name, UnicodeCategory.SpacingCombiningMark);
                case "Nd": return CodePointSet.Category(name, UnicodeCategory.DecimalDigitNumber);
                case "Nl": return CodePointSet.Category(name, UnicodeCategory.LetterNumber);
                case "No": return CodePointSet.Category(name, UnicodeCategory.OtherNumber);
                case "Zs": return CodePointSet.Category(name, UnicodeCategory.SpaceSeparator);
                case "Zl": return CodePointSet.Category(name, UnicodeCategory.LineSeparator);
                case "Zp": return CodePointSet.Category(name, UnicodeCategory.ParagraphSeparator);
                case "Cc": return CodePointSet.Category(name, UnicodeCategory.Control);
                case "Cf": return CodePointSet.Category(name, UnicodeCategory.Format);
                case "Co": return CodePointSet.Category(name, UnicodeCategory.PrivateUse);
                case "Cs": return CodePointSet.Category(name, UnicodeCategory.Surrogate);
                case "Pd": return CodePointSet.Category(name, UnicodeCategory.DashPunctuation);
                case "Ps": return CodePointSet.Category(name, UnicodeCategory.OpenPunctuation);
                case "Pe": return CodePointSet.Category(name, UnicodeCategory.ClosePunctuation);
                case "Pc": return CodePointSet.Category(name, UnicodeCategory.ConnectorPunctuation);
                case "Po": return CodePointSet.Category(name, UnicodeCategory.OtherPunctuation);
                case "Sm": return CodePointSet.Category(name, UnicodeCategory.MathSymbol);
                case "Sc": return CodePointSet.Category(name, UnicodeCategory.CurrencySymbol);
                case "Sk": return CodePointSet.Category(name, UnicodeCategory.ModifierSymbol);
                case "So": return CodePointSet.Category(name, UnicodeCategory.OtherSymbol);
                case "Pi": return CodePointSet.Category(name, UnicodeCategory.InitialQuotePunctuation);
                case "Pf": return CodePointSet.Category(name, UnicodeCategory.FinalQuotePunctuation);
                case "L":
                    return CodePointSet.Category(name, UnicodeCategory.UppercaseLetter, UnicodeCategory.LowercaseLetter,
                                                 UnicodeCategory.TitlecaseLetter, UnicodeCategory.ModifierLetter,
                                                 UnicodeCategory.OtherLetter);
                case "M":
                    return CodePointSet.Category(name, UnicodeCategory.NonSpacingMark, UnicodeCategory.EnclosingMark,
                                                 UnicodeCategory.SpacingCombiningMark);
                case "N":
                    return CodePointSet.Category(name, UnicodeCategory.DecimalDigitNumber, UnicodeCategory.LetterNumber,
                                                 UnicodeCategory.OtherNumber);
                case "Z":
                    return CodePointSet.Category(name, UnicodeCategory.SpaceSeparator, UnicodeCategory.LineSeparator,
                                                 UnicodeCategory.ParagraphSeparator);
                case "C": // as in JDK 8: without Cn
                    return CodePointSet.Category(name, UnicodeCategory.Control, UnicodeCategory.Format,
                                                 UnicodeCategory.PrivateUse, UnicodeCategory.Surrogate);
                case "P":
                    return CodePointSet.Category(name, UnicodeCategory.DashPunctuation, UnicodeCategory.OpenPunctuation,
                                                 UnicodeCategory.ClosePunctuation, UnicodeCategory.ConnectorPunctuation,
                                                 UnicodeCategory.OtherPunctuation, UnicodeCategory.InitialQuotePunctuation,
                                                 UnicodeCategory.FinalQuotePunctuation);
                case "S":
                    return CodePointSet.Category(name, UnicodeCategory.MathSymbol, UnicodeCategory.CurrencySymbol,
                                                 UnicodeCategory.ModifierSymbol, UnicodeCategory.OtherSymbol);
                case "LC":
                    return CodePointSet.Category(name, UnicodeCategory.UppercaseLetter, UnicodeCategory.LowercaseLetter,
                                                 UnicodeCategory.TitlecaseLetter);
                case "LD":
                    return CodePointSet.Category(name, UnicodeCategory.UppercaseLetter, UnicodeCategory.LowercaseLetter,
                                                 UnicodeCategory.TitlecaseLetter, UnicodeCategory.ModifierLetter,
                                                 UnicodeCategory.OtherLetter, UnicodeCategory.DecimalDigitNumber);
                case "L1": return CodePointSet.Range(0x00, 0xFF);
                case "all": return CodePointSet.All;
                case "ASCII": return CodePointSet.Range(0x00, 0x7F);
                case "Alnum": return CodePointSet.FromPairs(new int[] { '0', '9', 'A', 'Z', 'a', 'z' });
                case "Alpha": return CodePointSet.FromPairs(new int[] { 'A', 'Z', 'a', 'z' });
                case "Blank": return CodePointSet.FromPairs(new int[] { ' ', ' ', '\t', '\t' });
                case "Cntrl": return CodePointSet.FromPairs(new int[] { 0x00, 0x1F, 0x7F, 0x7F });
                case "Digit": return CodePointSet.Range('0', '9');
                case "Graph": return CodePointSet.Range(0x21, 0x7E);
                case "Lower": return CodePointSet.Range('a', 'z');
                case "Print": return CodePointSet.Range(0x20, 0x7E);
                case "Punct": return CodePointSet.FromPairs(new int[] { 0x21, 0x2F, 0x3A, 0x40, 0x5B, 0x60, 0x7B, 0x7E });
                case "Space": return CodePointSet.FromPairs(new int[] { 0x09, 0x0D, 0x20, 0x20 });
                case "Upper": return CodePointSet.Range('A', 'Z');
                case "XDigit": return CodePointSet.FromPairs(new int[] { '0', '9', 'A', 'F', 'a', 'f' });
                case "javaLowerCase": return Property("Ll");
                case "javaUpperCase": return Property("Lu");
                case "javaTitleCase": return Property("Lt");
                case "javaDigit": return Property("Nd");
                case "javaDefined": return Property("Cn").Complement();
                case "javaLetter": return Property("L");
                case "javaLetterOrDigit": return Property("L").Union(Property("Nd"));
                case "javaSpaceChar": return Property("Z");
                case "javaISOControl": return CodePointSet.FromPairs(new int[] { 0x00, 0x1F, 0x7F, 0x9F });
                case "javaWhitespace":
                    return Property("Z").Difference(CodePointSet.FromPairs(new int[] { 0xA0, 0xA0, 0x2007, 0x2007, 0x202F, 0x202F }))
                        .Union(CodePointSet.FromPairs(new int[] { 0x09, 0x0D, 0x1C, 0x1F }));
                default:
                    return null;
            }
        }

        // ------------------------------------------------------------------
        // Fixed sets
        // ------------------------------------------------------------------

        private CodePointSet Digit => Has(Pattern.UNICODE_CHARACTER_CLASS) ? Property("Nd") : CodePointSet.Range('0', '9');

        private CodePointSet Word => Has(Pattern.UNICODE_CHARACTER_CLASS)
            ? CodePointSet.Named("uword", () => Property("L").Union(Property("Mn")).Union(Property("Mc")).Union(Property("Me"))
                                                    .Union(Property("Nd")).Union(Property("Pc")).Union(Property("Nl")))
            : CodePointSet.FromPairs(new int[] { '0', '9', 'A', 'Z', '_', '_', 'a', 'z' });

        /// <summary>Java's Bound: Character.isLetterOrDigit or '_'.</summary>
        private static CodePointSet BoundWord =>
            CodePointSet.Named("bound", () => Property("L").Union(Property("Nd")).Union(CodePointSet.Single('_')));

        private static readonly CodePointSet XPathDot = CodePointSet.FromPairs(new int[] { '\n', '\n', '\r', '\r' }).Complement();

        private static readonly CodePointSet XPathWhitespace =
            CodePointSet.FromPairs(new int[] { ' ', ' ', '\t', '\t', '\n', '\n', '\r', '\r' });

        private static readonly CodePointSet HorizWS = CodePointSet.FromPairs(new int[]
        {
            0x09, 0x09, 0x20, 0x20, 0xA0, 0xA0, 0x1680, 0x1680, 0x180E, 0x180E, 0x2000, 0x200A, 0x202F, 0x202F,
            0x205F, 0x205F, 0x3000, 0x3000,
        });

        private static readonly CodePointSet VertWS = CodePointSet.FromPairs(new int[]
        {
            0x0A, 0x0D, 0x85, 0x85, 0x2028, 0x2029,
        });

        private static bool IsAsciiAlpha(int c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

        private static bool IsAsciiDigit(int c) => c >= '0' && c <= '9';

        private static int ToAsciiUpper(int c) => c >= 'a' && c <= 'z' ? c - 32 : c;

        private static int ToAsciiLower(int c) => c >= 'A' && c <= 'Z' ? c + 32 : c;
    }
}
