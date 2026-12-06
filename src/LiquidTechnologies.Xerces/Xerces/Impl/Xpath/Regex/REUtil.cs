/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/impl/xpath/regex/REUtil.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    public sealed class REUtil
    {
        private REUtil()
        {
        }

        internal static int ComposeFromSurrogates(int high, int low)
        {
            return 0x10000 + ((high-0xd800)<<10) + low-0xdc00;
        }

        internal static bool IsLowSurrogate(int ch)
        {
            return (ch & 0xfc00) == 0xdc00;
        }

        internal static bool IsHighSurrogate(int ch)
        {
            return (ch & 0xfc00) == 0xd800;
        }

        internal static string DecomposeToSurrogates(int ch)
        {
            char[] chs = new char[2];
            ch -= 0x10000;
            chs[0] = (char)((ch>>10)+0xd800);
            chs[1] = (char)((ch&0x3ff)+0xdc00);
            return new string(chs);
        }

        internal static string Substring(CharacterIterator iterator, int begin, int end)
        {
            char[] src = new char[end-begin];
            for (int i = 0;  i < src.Length;  i ++)
                src[i] = iterator.SetIndex(i+begin);
            return new string(src);
        }

        // ================================================================
        internal static int GetOptionValue(int ch)
        {
            int ret = 0;
            switch (ch) {
              case 'i':
                ret = RegularExpression.IGNORE_CASE;
                break;
              case 'm':
                ret = RegularExpression.MULTIPLE_LINES;
                break;
              case 's':
                ret = RegularExpression.SINGLE_LINE;
                break;
              case 'x':
                ret = RegularExpression.EXTENDED_COMMENT;
                break;
              case 'u':
                ret = RegularExpression.USE_UNICODE_CATEGORY;
                break;
              case 'w':
                ret = RegularExpression.UNICODE_WORD_BOUNDARY;
                break;
              case 'F':
                ret = RegularExpression.PROHIBIT_FIXED_STRING_OPTIMIZATION;
                break;
              case 'H':
                ret = RegularExpression.PROHIBIT_HEAD_CHARACTER_OPTIMIZATION;
                break;
              case 'X':
                ret = RegularExpression.XMLSCHEMA_MODE;
                break;
              case ',':
                ret = RegularExpression.SPECIAL_COMMA;
                break;
              case 'b':
                ret = RegularExpression.ALLOW_UNRECOGNIZED_BLOCK_NAME;
                break;
              case 'h':
                ret = RegularExpression.HYPHEN_IN_SCHEMA_11;
                  goto default; // PORT: Java falls through
              default:
                  break; // PORT: Java falls out of the switch
            }
            return ret;
        }

        /// <summary>Parses the regular expression options.</summary>
        /// <param name="opts">a string of regular expression options consisting of "i" "m" "s" "u" "w" "," "X" or null</param>
        /// <returns>an int equivalent the regular expression options</returns>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        internal static int ParseOptions(string opts)
        {
            if (opts == null)  return 0;
            int options = 0;
            for (int i = 0;  i < opts.Length;  i ++) {
                int v = GetOptionValue(opts[i]);
                if (v == 0)
                    throw new ParseException("Unknown Option: "+opts.Substring(i), -1);
                options |= v;
            }
            return options;
        }

        /// <summary>Creates a string representation of regular expression options from an int.</summary>
        /// <param name="options">an int value representation of regular expression options</param>
        /// <returns>a string representation of regular expression options</returns>
        internal static string CreateOptionString(int options)
        {
            StringBuilder sb = new StringBuilder(9);
            if ((options & RegularExpression.PROHIBIT_FIXED_STRING_OPTIMIZATION) != 0)
                sb.Append((char)'F');
            if ((options & RegularExpression.PROHIBIT_HEAD_CHARACTER_OPTIMIZATION) != 0)
                sb.Append((char)'H');
            if ((options & RegularExpression.XMLSCHEMA_MODE) != 0)
                sb.Append((char)'X');
            if ((options & RegularExpression.IGNORE_CASE) != 0)
                sb.Append((char)'i');
            if ((options & RegularExpression.MULTIPLE_LINES) != 0)
                sb.Append((char)'m');
            if ((options & RegularExpression.SINGLE_LINE) != 0)
                sb.Append((char)'s');
            if ((options & RegularExpression.USE_UNICODE_CATEGORY) != 0)
                sb.Append((char)'u');
            if ((options & RegularExpression.UNICODE_WORD_BOUNDARY) != 0)
                sb.Append((char)'w');
            if ((options & RegularExpression.EXTENDED_COMMENT) != 0)
                sb.Append((char)'x');
            if ((options & RegularExpression.SPECIAL_COMMA) != 0)
                sb.Append((char)',');
            return sb.ToString().Intern();
        }

        // ================================================================
        internal static string StripExtendedComment(string regex)
        {
            int len = regex.Length;
            StringBuilder buffer = new StringBuilder(len);
            int offset = 0;
            int charClass = 0;
            while (offset < len) {
                int ch = regex[offset++];
                                                    // Skips a white space.
                if (ch == '\t' || ch == '\n' || ch == '\f' || ch == '\r' || ch == ' ') {
                    // if we are inside a character class, we keep the white space
                    if (charClass > 0) {
                        buffer.Append((char)ch);
                    }
                    continue;
                }

                if (ch == '#') {                    // Skips chracters between '#' and a line end.
                    while (offset < len) {
                        ch = regex[offset++];
                        if (ch == '\r' || ch == '\n')
                            break;
                    }
                    continue;
                }

                int next;                           // Strips an escaped white space.
                if (ch == '\\' && offset < len) {
                    if ((next = regex[offset]) == '#'
                        || next == '\t' || next == '\n' || next == '\f'
                        || next == '\r' || next == ' ') {
                        buffer.Append((char)next);
                        offset ++;
                    } else {                        // Other escaped character.
                        buffer.Append((char)'\\');
                        buffer.Append((char)next);
                        offset ++;
                    }
                }
                else if (ch == '[') {
                    charClass++;
                    buffer.Append((char)ch);
                    if (offset < len) {
                        next = regex[offset];
                        if (next == '[' || next ==']') {
                            buffer.Append((char)next);
                            offset ++;
                        }
                        else if (next == '^' && offset + 1 < len) {
                            next = regex[offset + 1];
                            if (next == '[' || next ==']') {
                                buffer.Append((char)'^');
                                buffer.Append((char)next);
                                offset += 2;
                            }
                        }
                    }
                }
                else {
                    if (charClass > 0 && ch == ']') {
                        --charClass;
                    }
                    buffer.Append((char)ch);
                }
            }
            return buffer.ToString();
        }

        // ================================================================
        /// <summary>
        /// Sample entry.
        /// Usage: <samp>org.apache.xerces.utils.regex.REUtil &lt;regex&gt; &lt;string&gt;</samp>
        /// </summary>
        public static void Main(string[] argv)
        {
            string pattern = null;
            try {
                string options = "";
                string target = null;
                if( argv.Length == 0 ) {
                    Console.Out.WriteLine( "Error:Usage: java REUtil -i|-m|-s|-u|-w|-X regularExpression String" );
                    Environment.Exit( 0 );
                }
                for (int i = 0;  i < argv.Length;  i ++) {
                    if (argv[i].Length == 0 || argv[i][0] != '-') {
                        if (pattern == null)
                            pattern = argv[i];
                        else if (target == null)
                            target = argv[i];
                        else
                            Console.Error.WriteLine("Unnecessary: "+argv[i]);
                    } else if (argv[i].Equals("-i", StringComparison.Ordinal)) {
                        options += "i";
                    } else if (argv[i].Equals("-m", StringComparison.Ordinal)) {
                        options += "m";
                    } else if (argv[i].Equals("-s", StringComparison.Ordinal)) {
                        options += "s";
                    } else if (argv[i].Equals("-u", StringComparison.Ordinal)) {
                        options += "u";
                    } else if (argv[i].Equals("-w", StringComparison.Ordinal)) {
                        options += "w";
                    } else if (argv[i].Equals("-X", StringComparison.Ordinal)) {
                        options += "X";
                    } else {
                        Console.Error.WriteLine("Unknown option: "+argv[i]);
                    }
                }
                RegularExpression reg = new RegularExpression(pattern, options);
                Console.Out.WriteLine("RegularExpression: "+reg);
                Match match = new Match();
                reg.Matches(target, match);
                for (int i = 0;  i < match.NumberOfGroups;  i ++) {
                    if (i == 0 )  Console.Out.Write("Matched range for the whole pattern: ");
                    else Console.Out.Write("["+i+"]: ");
                    if (match.GetBeginning(i) < 0)
                        Console.Out.WriteLine("-1");
                    else {
                        Console.Out.Write(match.GetBeginning(i)+", "+match.GetEnd(i)+", ");
                        Console.Out.WriteLine("\""+match.GetCapturedText(i)+"\"");
                    }
                }
            } catch (ParseException pe) {
                if (pattern == null) {
                    pe.PrintStackTrace();
                } else {
                    Console.Error.WriteLine("org.apache.xerces.utils.regex.ParseException: "+pe.Message);
                    string indent = "        ";
                    Console.Error.WriteLine(indent+pattern);
                    int loc = pe.Location;
                    if (loc >= 0) {
                        Console.Error.Write(indent);
                        for (int i = 0;  i < loc;  i ++)  Console.Error.Write("-");
                        Console.Error.WriteLine("^");
                    }
                }
            } catch (Exception e) {
                e.PrintStackTrace();
            }
        }

        internal const int CACHESIZE = 20;

        internal static readonly RegularExpression[] regexCache = new RegularExpression[CACHESIZE];

        /// <summary>
        /// Creates a RegularExpression instance.
        /// This method caches created instances.
        /// </summary>
        /// <seealso cref="RegularExpression.RegularExpression"/>
        public static RegularExpression CreateRegex(string pattern, string options)
        {
            RegularExpression re = null;
            int intOptions = REUtil.ParseOptions(options);
            lock (REUtil.regexCache) {
                int i;
                for (i = 0;  i < REUtil.CACHESIZE;  i ++) {
                    RegularExpression cached = REUtil.regexCache[i];
                    if (cached == null) {
                        i = -1;
                        break;
                    }
                    if (cached.Equals(pattern, intOptions)) {
                        re = cached;
                        break;
                    }
                }
                if (re != null) {
                    if (i != 0) {
                        Array.Copy(REUtil.regexCache, 0, REUtil.regexCache, 1, i);
                        REUtil.regexCache[0] = re;
                    }
                } else {
                    re = new RegularExpression(pattern, options);
                    Array.Copy(REUtil.regexCache, 0, REUtil.regexCache, 1, REUtil.CACHESIZE-1);
                    REUtil.regexCache[0] = re;
                }
            }
            return re;
        }

        /// <seealso cref="RegularExpression.Matches"/>
        public static bool Matches(string regex, string target)
        {
            return REUtil.CreateRegex(regex, null).Matches(target);
        }

        /// <seealso cref="RegularExpression.Matches"/>
        public static bool Matches(string regex, string options, string target)
        {
            return REUtil.CreateRegex(regex, options).Matches(target);
        }

        // ================================================================
        public static string QuoteMeta(string literal)
        {
            int len = literal.Length;
            StringBuilder buffer = null;
            for (int i = 0;  i < len;  i ++) {
                int ch = literal[i];
                if (".*+?{[()|\\^$".IndexOf((char) ch) >= 0) {
                    if (buffer == null) {
                        buffer = new StringBuilder(i+(len-i)*2);
                        if (i > 0)  buffer.Append(literal.Substring(0, i));
                    }
                    buffer.Append((char)'\\');
                    buffer.Append((char)ch);
                } else if (buffer != null)
                    buffer.Append((char)ch);
            }
            return buffer != null ? buffer.ToString() : literal;
        }

        // ================================================================
        internal static void DumpString(string v)
        {
            for (int i = 0;  i < v.Length;  i ++) {
                Console.Out.Write(JavaInteger.ToHexString(v[i]));
                Console.Out.Write(" ");
            }
            Console.Out.WriteLine();
        }

        internal static void SetupRange(Token range, string src)
        {
            int len = src.Length;
            for (int i = 0;  i < len;  i += 2)
                range.AddRange(src[i], src[i+1]);
        }

        internal static void SetupRange(Token range, int[] src)
        {
            int len = src.Length;
            for (int i = 0;  i < len;  i += 2)
                range.AddRange(src[i], src[i+1]);
        }
    }
}
