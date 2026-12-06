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
// (org/apache/xerces/impl/xpath/regex/Token.java, commit 12a1d295).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    /// <summary>This class represents a node in parse tree.</summary>
    [Serializable]
    internal class Token
    {
        internal static readonly bool COUNTTOKENS = true;

        internal static int tokens = 0;

        internal const int CHAR = 0;

        // Literal char
        internal const int DOT = 11;

        // .
        internal const int CONCAT = 1;

        // XY
        internal const int UNION = 2;

        // X|Y|Z
        internal const int CLOSURE = 3;

        // X*
        internal const int RANGE = 4;

        // [a-zA-Z] etc.
        internal const int NRANGE = 5;

        // [^a-zA-Z] etc.
        internal const int PAREN = 6;

        // (X) or (?:X)
        internal const int EMPTY = 7;

        //
        internal const int ANCHOR = 8;

        // ^ $ \b \B \< \> \A \Z \z
        internal const int NONGREEDYCLOSURE = 9;

        // *? +?
        internal const int STRING = 10;

        // strings
        internal const int BACKREFERENCE = 12;

        // back references
        internal const int LOOKAHEAD = 20;

        // (?=...)
        internal const int NEGATIVELOOKAHEAD = 21;

        // (?!...)
        internal const int LOOKBEHIND = 22;

        // (?<=...)
        internal const int NEGATIVELOOKBEHIND = 23;

        // (?<!...)
        internal const int INDEPENDENT = 24;

        // (?>...)
        internal const int MODIFIERGROUP = 25;

        // (?ims-ims:...)
        internal const int CONDITION = 26;

        // (?(...)yes|no)
        internal const int UTF16_MAX = 0x10ffff;

        internal readonly int type;

        internal static RangeToken token_all;

        internal static Token token_dot;

        internal static Token token_0to9;

        internal static Token token_wordchars;

        internal static Token token_not_0to9;

        internal static Token token_not_wordchars;

        internal static Token token_spaces;

        internal static Token token_not_spaces;

        internal static Token token_empty;

        internal static Token token_linebeginning;

        internal static Token token_linebeginning2;

        internal static Token token_lineend;

        internal static Token token_stringbeginning;

        internal static Token token_stringend;

        internal static Token token_stringend2;

        internal static Token token_wordedge;

        internal static Token token_not_wordedge;

        internal static Token token_wordbeginning;

        internal static Token token_wordend;

        static Token()
        {
            token_all = Token.CreateRange();
            token_all.AddRange(0, UTF16_MAX);

            Token.token_empty = new Token(Token.EMPTY);

            Token.token_linebeginning = Token.CreateAnchor('^');
            Token.token_linebeginning2 = Token.CreateAnchor('@');
            Token.token_lineend = Token.CreateAnchor('$');
            Token.token_stringbeginning = Token.CreateAnchor('A');
            Token.token_stringend = Token.CreateAnchor('z');
            Token.token_stringend2 = Token.CreateAnchor('Z');
            Token.token_wordedge = Token.CreateAnchor('b');
            Token.token_not_wordedge = Token.CreateAnchor('B');
            Token.token_wordbeginning = Token.CreateAnchor('<');
            Token.token_wordend = Token.CreateAnchor('>');

            Token.token_dot = new Token(Token.DOT);

            Token.token_0to9 = Token.CreateRange();
            Token.token_0to9.AddRange('0', '9');
            Token.token_wordchars = Token.CreateRange();
            Token.token_wordchars.AddRange('0', '9');
            Token.token_wordchars.AddRange('A', 'Z');
            Token.token_wordchars.AddRange('_', '_');
            Token.token_wordchars.AddRange('a', 'z');
            Token.token_spaces = Token.CreateRange();
            Token.token_spaces.AddRange('\t', '\t');
            Token.token_spaces.AddRange('\n', '\n');
            Token.token_spaces.AddRange('\f', '\f');
            Token.token_spaces.AddRange('\r', '\r');
            Token.token_spaces.AddRange(' ', ' ');

            Token.token_not_0to9 = Token.ComplementRanges(Token.token_0to9);
            Token.token_not_wordchars = Token.ComplementRanges(Token.token_wordchars);
            Token.token_not_spaces = Token.ComplementRanges(Token.token_spaces);
        }

        internal static Token.ParenToken CreateLook(int type, Token child)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.ParenToken(type, child, 0);
        }

        internal static Token.ParenToken CreateParen(Token child, int pnumber)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.ParenToken(Token.PAREN, child, pnumber);
        }

        internal static Token.ClosureToken CreateClosure(Token tok)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.ClosureToken(Token.CLOSURE, tok);
        }

        internal static Token.ClosureToken CreateNGClosure(Token tok)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.ClosureToken(Token.NONGREEDYCLOSURE, tok);
        }

        internal static Token.ConcatToken CreateConcat(Token tok1, Token tok2)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.ConcatToken(tok1, tok2);
        }

        internal static Token.UnionToken CreateConcat()
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.UnionToken(Token.CONCAT); // *** It is not a bug.
        }

        internal static Token.UnionToken CreateUnion()
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.UnionToken(Token.UNION);
        }

        internal static Token CreateEmpty()
        {
            return Token.token_empty;
        }

        internal static RangeToken CreateRange()
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new RangeToken(Token.RANGE);
        }

        internal static RangeToken CreateNRange()
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new RangeToken(Token.NRANGE);
        }

        internal static Token.CharToken CreateChar(int ch)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.CharToken(Token.CHAR, ch);
        }

        private static Token.CharToken CreateAnchor(int ch)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.CharToken(Token.ANCHOR, ch);
        }

        internal static Token.StringToken CreateBackReference(int refno)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.StringToken(Token.BACKREFERENCE, null, refno);
        }

        internal static Token.StringToken CreateString(string str)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.StringToken(Token.STRING, str, 0);
        }

        internal static Token.ModifierToken CreateModifierGroup(Token child, int add, int mask)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.ModifierToken(child, add, mask);
        }

        internal static Token.ConditionToken CreateCondition(int refno, Token condition, Token yespat, Token nopat)
        {
            if (COUNTTOKENS)  Token.tokens ++;
            return new Token.ConditionToken(refno, condition, yespat, nopat);
        }

        protected internal Token(int type)
        {
            this.type = type;
        }

        /// <summary>A number of children.</summary>
        internal virtual int Size()
        {
            return 0;
        }

        internal virtual Token GetChild(int index)
        {
            return null;
        }

        internal virtual void AddChild(Token tok)
        {
            throw new Exception("Not supported.");
        }

        // for RANGE or NRANGE
        protected internal virtual void AddRange(int start, int end)
        {
            throw new Exception("Not supported.");
        }

        protected internal virtual void SortRanges()
        {
            throw new Exception("Not supported.");
        }

        protected internal virtual void CompactRanges()
        {
            throw new Exception("Not supported.");
        }

        protected internal virtual void MergeRanges(Token tok)
        {
            throw new Exception("Not supported.");
        }

        protected internal virtual void SubtractRanges(Token tok)
        {
            throw new Exception("Not supported.");
        }

        protected internal virtual void IntersectRanges(Token tok)
        {
            throw new Exception("Not supported.");
        }

        internal static Token ComplementRanges(Token tok)
        {
            return RangeToken.ComplementRanges(tok);
        }

        internal virtual int Min
        {
            get
            {
                // for CLOSURE
                return -1;
            }
            set
            {
                // for CLOSURE
            }
        }

        internal virtual int Max
        {
            get
            {
                // for CLOSURE
                return -1;
            }
            set
            {
                // for CLOSURE
            }
        }

        internal virtual int ReferenceNumber
        {
            get
            {
                // for STRING
                return 0;
            }
        }

        internal virtual string String
        {
            get
            {
                // for STRING
                return null;
            }
        }

        internal virtual int ParenNumber
        {
            get
            {
                return 0;
            }
        }

        internal virtual int Char
        {
            get
            {
                return -1;
            }
        }

        public override string ToString()
        {
            return this.ToString(0);
        }

        public virtual string ToString(int options)
        {
            return this.type == Token.DOT ? "." : "";
        }

        private Token SkipParentheses()
        {
            Token token = this;
            while (token.type == PAREN) {
                token = token.GetChild(0);
            }
            return token;
        }

        /// <summary>How many characters are needed?</summary>
        internal int MinLength
        {
            get
            {
                switch (this.type) {
                  case CONCAT:
                    int sum = 0;
                    for (int i = 0;  i < this.Size();  i ++)
                        sum += this.GetChild(i).MinLength;
                    return sum;

                  case CONDITION:
                  case UNION:
                    if (this.Size() == 0)
                        return 0;
                    int ret = this.GetChild(0).MinLength;
                    for (int i = 1;  i < this.Size();  i ++) {
                        int min = this.GetChild(i).MinLength;
                        if (min < ret)  ret = min;
                    }
                    return ret;

                  case CLOSURE:
                  case NONGREEDYCLOSURE:
                    if (this.Min >= 0)
                        return this.Min * this.GetChild(0).MinLength;
                    return 0;

                  case EMPTY:
                  case ANCHOR:
                    return 0;

                  case DOT:
                  case CHAR:
                  case RANGE:
                  case NRANGE:
                    return 1;

                  case PAREN:
                    return SkipParentheses().MinLength;

                  case INDEPENDENT:
                  case MODIFIERGROUP:
                    return this.GetChild(0).MinLength;

                  case BACKREFERENCE:
                    return 0;                           // *******

                  case STRING:
                    return this.String.Length;

                  case LOOKAHEAD:
                  case NEGATIVELOOKAHEAD:
                  case LOOKBEHIND:
                  case NEGATIVELOOKBEHIND:
                    return 0;                           // ***** Really?

                  default:
                    throw new Exception("Token#getMinLength(): Invalid Type: "+this.type);
                }
            }
        }

        internal int MaxLength
        {
            get
            {
                switch (this.type) {
                  case CONCAT:
                    int sum = 0;
                    for (int i = 0;  i < this.Size();  i ++) {
                        int d = this.GetChild(i).MaxLength;
                        if (d < 0)  return -1;
                        sum += d;
                    }
                    return sum;

                  case CONDITION:
                  case UNION:
                    if (this.Size() == 0)
                        return 0;
                    int ret = this.GetChild(0).MaxLength;
                    for (int i = 1;  ret >= 0 && i < this.Size();  i ++) {
                        int max = this.GetChild(i).MaxLength;
                        if (max < 0) {                  // infinity
                            ret = -1;
                            break;
                        }
                        if (max > ret)  ret = max;
                    }
                    return ret;

                  case CLOSURE:
                  case NONGREEDYCLOSURE:
                    if (this.Max >= 0)
                                                        // When this.child.getMaxLength() < 0,
                                                        // this returns minus value
                        return this.Max * this.GetChild(0).MaxLength;
                    return -1;

                  case EMPTY:
                  case ANCHOR:
                    return 0;

                  case CHAR:
                    return 1;
                  case DOT:
                  case RANGE:
                  case NRANGE:
                    return 2;

                  case PAREN:
                    return SkipParentheses().MaxLength;

                  case INDEPENDENT:
                  case MODIFIERGROUP:
                    return this.GetChild(0).MaxLength;

                  case BACKREFERENCE:
                    return -1;                          // ******

                  case STRING:
                    return this.String.Length;

                  case LOOKAHEAD:
                  case NEGATIVELOOKAHEAD:
                  case LOOKBEHIND:
                  case NEGATIVELOOKBEHIND:
                    return 0;                           // ***** Really?

                  default:
                    throw new Exception("Token#getMaxLength(): Invalid Type: "+this.type);
                }
            }
        }

        internal const int FC_CONTINUE = 0;

        internal const int FC_TERMINAL = 1;

        internal const int FC_ANY = 2;

        private static bool IsSet(int options, int flag)
        {
            return (options & flag) == flag;
        }

        internal int AnalyzeFirstCharacter(RangeToken result, int options)
        {
            switch (this.type) {
              case CONCAT:
                int ret = FC_CONTINUE;
                for (int i = 0;  i < this.Size();  i ++)
                    if ((ret = this.GetChild(i).AnalyzeFirstCharacter(result, options)) != FC_CONTINUE)
                        break;
                return ret;

              case UNION:
                if (this.Size() == 0)
                    return FC_CONTINUE;
                /*
                 *  a|b|c -> FC_TERMINAL
                 *  a|.|c -> FC_ANY
                 *  a|b|  -> FC_CONTINUE
                 */
                int ret2 = FC_CONTINUE;
                bool hasEmpty = false;
                for (int i = 0;  i < this.Size();  i ++) {
                    ret2 = this.GetChild(i).AnalyzeFirstCharacter(result, options);
                    if (ret2 == FC_ANY)
                        break;
                    else if (ret2 == FC_CONTINUE)
                        hasEmpty = true;
                }
                return hasEmpty ? FC_CONTINUE : ret2;

              case CONDITION:
                int ret3 = this.GetChild(0).AnalyzeFirstCharacter(result, options);
                if (this.Size() == 1)  return FC_CONTINUE;
                if (ret3 == FC_ANY)  return ret3;
                int ret4 = this.GetChild(1).AnalyzeFirstCharacter(result, options);
                if (ret4 == FC_ANY)  return ret4;
                return ret3 == FC_CONTINUE || ret4 == FC_CONTINUE ? FC_CONTINUE : FC_TERMINAL;

              case CLOSURE:
              case NONGREEDYCLOSURE:
                this.GetChild(0).AnalyzeFirstCharacter(result, options);
                return FC_CONTINUE;

              case EMPTY:
              case ANCHOR:
                return FC_CONTINUE;

              case CHAR:
                int ch = this.Char;
                result.AddRange(ch, ch);
                if (ch < 0x10000 && IsSet(options, RegularExpression.IGNORE_CASE)) {
                    ch = char.ToUpperInvariant((char)ch);
                    result.AddRange(ch, ch);
                    ch = char.ToLowerInvariant((char)ch);
                    result.AddRange(ch, ch);
                }
                return FC_TERMINAL;

              case DOT:
                  return FC_ANY;

              case RANGE:
                result.MergeRanges(this);
                return FC_TERMINAL;

              case NRANGE:                          // ****
                result.MergeRanges(Token.ComplementRanges(this));
                return FC_TERMINAL;

              case PAREN:
                return SkipParentheses().AnalyzeFirstCharacter(result, options);

              case INDEPENDENT:
                return this.GetChild(0).AnalyzeFirstCharacter(result, options);

              case MODIFIERGROUP:
                options |= ((ModifierToken)this).Options;
                options &= ~((ModifierToken)this).OptionsMask;
                return this.GetChild(0).AnalyzeFirstCharacter(result, options);

              case BACKREFERENCE:
                result.AddRange(0, UTF16_MAX);  // **** We can not optimize.
                return FC_ANY;

              case STRING:
                int cha = this.String[0];
                int ch2;
                if (REUtil.IsHighSurrogate(cha)
                    && this.String.Length >= 2
                    && REUtil.IsLowSurrogate((ch2 = this.String[1])))
                    cha = REUtil.ComposeFromSurrogates(cha, ch2);
                result.AddRange(cha, cha);
                if (cha < 0x10000 && IsSet(options, RegularExpression.IGNORE_CASE)) {
                    cha = char.ToUpperInvariant((char)cha);
                    result.AddRange(cha, cha);
                    cha = char.ToLowerInvariant((char)cha);
                    result.AddRange(cha, cha);
                }
                return FC_TERMINAL;

              case LOOKAHEAD:
              case NEGATIVELOOKAHEAD:
              case LOOKBEHIND:
              case NEGATIVELOOKBEHIND:
                return FC_CONTINUE;

              default:
                throw new Exception("Token#analyzeHeadCharacter(): Invalid Type: "+this.type);
            }
        }

        private bool IsShorterThan(Token tok)
        {
            if (tok == null)  return false;
            /*
            int mylength;
            if (this.type == STRING)  mylength = this.getString().length();
            else if (this.type == CHAR)  mylength = this.getChar() >= 0x10000 ? 2 : 1;
            else throw new RuntimeException("Internal Error: Illegal type: "+this.type);
            int otherlength;
            if (tok.type == STRING)  otherlength = tok.getString().length();
            else if (tok.type == CHAR)  otherlength = tok.getChar() >= 0x10000 ? 2 : 1;
            else throw new RuntimeException("Internal Error: Illegal type: "+tok.type);
            */
            int mylength;
            if (this.type == STRING)  mylength = this.String.Length;
            else throw new Exception("Internal Error: Illegal type: "+this.type);
            int otherlength;
            if (tok.type == STRING)  otherlength = tok.String.Length;
            else throw new Exception("Internal Error: Illegal type: "+tok.type);
            return mylength < otherlength;
        }

        internal class FixedStringContainer
        {
            internal Token token = null;

            internal int options = 0;

            internal FixedStringContainer()
            {
            }
        }

        internal void FindFixedString(FixedStringContainer container, int options)
        {
            switch (this.type) {
              case CONCAT:
                Token prevToken = null;
                int prevOptions = 0;
                for (int i = 0;  i < this.Size();  i ++) {
                    this.GetChild(i).FindFixedString(container, options);
                    if (prevToken == null || prevToken.IsShorterThan(container.token)) {
                        prevToken = container.token;
                        prevOptions = container.options;
                    }
                }
                container.token = prevToken;
                container.options = prevOptions;
                return;

              case UNION:
              case CLOSURE:
              case NONGREEDYCLOSURE:
              case EMPTY:
              case ANCHOR:
              case RANGE:
              case DOT:
              case NRANGE:
              case BACKREFERENCE:
              case LOOKAHEAD:
              case NEGATIVELOOKAHEAD:
              case LOOKBEHIND:
              case NEGATIVELOOKBEHIND:
              case CONDITION:
                container.token = null;
                return;

              case CHAR:                            // Ignore CHAR tokens.
                container.token = null;             // **
                return;                             // **

              case STRING:
                container.token = this;
                container.options = options;
                return;

              case PAREN:
                SkipParentheses().FindFixedString(container, options);
                return;

              case INDEPENDENT:
                this.GetChild(0).FindFixedString(container, options);
                return;

              case MODIFIERGROUP:
                options |= ((ModifierToken)this).Options;
                options &= ~((ModifierToken)this).OptionsMask;
                this.GetChild(0).FindFixedString(container, options);
                return;

              default:
                throw new Exception("Token#findFixedString(): Invalid Type: "+this.type);
            }
        }

        internal virtual bool Match(int ch)
        {
            throw new Exception("NFAArrow#match(): Internal error: "+this.type);
        }

        // ------------------------------------------------------
        private static readonly Hashtable categories = new Hashtable();

        private static readonly Hashtable categories2 = new Hashtable();

        private static readonly string[] categoryNames = {
        "Cn", "Lu", "Ll", "Lt", "Lm", "Lo", "Mn", "Me", "Mc", "Nd",
        "Nl", "No", "Zs", "Zl", "Zp", "Cc", "Cf", null, "Co", "Cs",
        "Pd", "Ps", "Pe", "Pc", "Po", "Sm", "Sc", "Sk", "So", // 28
        "Pi", "Pf",  // 29, 30
        "L", "M", "N", "Z", "C", "P", "S",      // 31-37
    };

        // Schema Rec. {Datatypes} - Punctuation
        internal const int CHAR_INIT_QUOTE = 29;

        // Pi - initial quote
        internal const int CHAR_FINAL_QUOTE = 30;

        // Pf - final quote
        internal const int CHAR_LETTER = 31;

        internal const int CHAR_MARK = 32;

        internal const int CHAR_NUMBER = 33;

        internal const int CHAR_SEPARATOR = 34;

        internal const int CHAR_OTHER = 35;

        internal const int CHAR_PUNCTUATION = 36;

        internal const int CHAR_SYMBOL = 37;

        //blockNames in UNICODE 3.1 that supported by XML Schema REC
        private static readonly string[] blockNames = {
        /*0000..007F;*/ "Basic Latin",
        /*0080..00FF;*/ "Latin-1 Supplement",
        /*0100..017F;*/ "Latin Extended-A",
        /*0180..024F;*/ "Latin Extended-B",
        /*0250..02AF;*/ "IPA Extensions",
        /*02B0..02FF;*/ "Spacing Modifier Letters",
        /*0300..036F;*/ "Combining Diacritical Marks",
        /*0370..03FF;*/ "Greek",
        /*0400..04FF;*/ "Cyrillic",
        /*0530..058F;*/ "Armenian",
        /*0590..05FF;*/ "Hebrew",
        /*0600..06FF;*/ "Arabic",
        /*0700..074F;*/ "Syriac",  
        /*0780..07BF;*/ "Thaana",
        /*0900..097F;*/ "Devanagari",
        /*0980..09FF;*/ "Bengali",
        /*0A00..0A7F;*/ "Gurmukhi",
        /*0A80..0AFF;*/ "Gujarati",
        /*0B00..0B7F;*/ "Oriya",
        /*0B80..0BFF;*/ "Tamil",
        /*0C00..0C7F;*/ "Telugu",
        /*0C80..0CFF;*/ "Kannada",
        /*0D00..0D7F;*/ "Malayalam",
        /*0D80..0DFF;*/ "Sinhala",
        /*0E00..0E7F;*/ "Thai",
        /*0E80..0EFF;*/ "Lao",
        /*0F00..0FFF;*/ "Tibetan",
        /*1000..109F;*/ "Myanmar", 
        /*10A0..10FF;*/ "Georgian",
        /*1100..11FF;*/ "Hangul Jamo",
        /*1200..137F;*/ "Ethiopic",
        /*13A0..13FF;*/ "Cherokee",
        /*1400..167F;*/ "Unified Canadian Aboriginal Syllabics",
        /*1680..169F;*/ "Ogham",
        /*16A0..16FF;*/ "Runic",
        /*1780..17FF;*/ "Khmer",
        /*1800..18AF;*/ "Mongolian",
        /*1E00..1EFF;*/ "Latin Extended Additional",
        /*1F00..1FFF;*/ "Greek Extended",
        /*2000..206F;*/ "General Punctuation",
        /*2070..209F;*/ "Superscripts and Subscripts",
        /*20A0..20CF;*/ "Currency Symbols",
        /*20D0..20FF;*/ "Combining Marks for Symbols",
        /*2100..214F;*/ "Letterlike Symbols",
        /*2150..218F;*/ "Number Forms",
        /*2190..21FF;*/ "Arrows",
        /*2200..22FF;*/ "Mathematical Operators",
        /*2300..23FF;*/ "Miscellaneous Technical",
        /*2400..243F;*/ "Control Pictures",
        /*2440..245F;*/ "Optical Character Recognition",
        /*2460..24FF;*/ "Enclosed Alphanumerics",
        /*2500..257F;*/ "Box Drawing",
        /*2580..259F;*/ "Block Elements",
        /*25A0..25FF;*/ "Geometric Shapes",
        /*2600..26FF;*/ "Miscellaneous Symbols",
        /*2700..27BF;*/ "Dingbats",
        /*2800..28FF;*/ "Braille Patterns",
        /*2E80..2EFF;*/ "CJK Radicals Supplement",
        /*2F00..2FDF;*/ "Kangxi Radicals",
        /*2FF0..2FFF;*/ "Ideographic Description Characters",
        /*3000..303F;*/ "CJK Symbols and Punctuation",
        /*3040..309F;*/ "Hiragana",
        /*30A0..30FF;*/ "Katakana",
        /*3100..312F;*/ "Bopomofo",
        /*3130..318F;*/ "Hangul Compatibility Jamo",
        /*3190..319F;*/ "Kanbun",
        /*31A0..31BF;*/ "Bopomofo Extended",
        /*3200..32FF;*/ "Enclosed CJK Letters and Months",
        /*3300..33FF;*/ "CJK Compatibility",
        /*3400..4DB5;*/ "CJK Unified Ideographs Extension A",
        /*4E00..9FFF;*/ "CJK Unified Ideographs",
        /*A000..A48F;*/ "Yi Syllables",
        /*A490..A4CF;*/ "Yi Radicals",
        /*AC00..D7A3;*/ "Hangul Syllables",
        /*E000..F8FF;*/ "Private Use",
        /*F900..FAFF;*/ "CJK Compatibility Ideographs",
        /*FB00..FB4F;*/ "Alphabetic Presentation Forms",
        /*FB50..FDFF;*/ "Arabic Presentation Forms-A",
        /*FE20..FE2F;*/ "Combining Half Marks",
        /*FE30..FE4F;*/ "CJK Compatibility Forms",
        /*FE50..FE6F;*/ "Small Form Variants",
        /*FE70..FEFE;*/ "Arabic Presentation Forms-B",
        /*FEFF..FEFF;*/ "Specials",
        /*FF00..FFEF;*/ "Halfwidth and Fullwidth Forms",
         //missing Specials add manually
        /*10300..1032F;*/ "Old Italic",		// 84
        /*10330..1034F;*/ "Gothic",
        /*10400..1044F;*/ "Deseret",
        /*1D000..1D0FF;*/ "Byzantine Musical Symbols",
        /*1D100..1D1FF;*/ "Musical Symbols",
        /*1D400..1D7FF;*/ "Mathematical Alphanumeric Symbols",
        /*20000..2A6D6;*/ "CJK Unified Ideographs Extension B",
        /*2F800..2FA1F;*/ "CJK Compatibility Ideographs Supplement",
        /*E0000..E007F;*/ "Tags",
        //missing 2 private use add manually

    };

        //ADD THOSE MANUALLY
        //F0000..FFFFD; "Private Use",
        //100000..10FFFD; "Private Use"
        //FFF0..FFFD; "Specials",
        internal const string blockRanges = "\u0000\u007F\u0080\u00FF\u0100\u017F\u0180\u024F\u0250\u02AF\u02B0\u02FF\u0300\u036F"
        +"\u0370\u03FF\u0400\u04FF\u0530\u058F\u0590\u05FF\u0600\u06FF\u0700\u074F\u0780\u07BF"
        +"\u0900\u097F\u0980\u09FF\u0A00\u0A7F\u0A80\u0AFF\u0B00\u0B7F\u0B80\u0BFF\u0C00\u0C7F\u0C80\u0CFF"
        +"\u0D00\u0D7F\u0D80\u0DFF\u0E00\u0E7F\u0E80\u0EFF\u0F00\u0FFF\u1000\u109F\u10A0\u10FF\u1100\u11FF"
        +"\u1200\u137F\u13A0\u13FF\u1400\u167F\u1680\u169F\u16A0\u16FF\u1780\u17FF\u1800\u18AF\u1E00\u1EFF"
        +"\u1F00\u1FFF\u2000\u206F\u2070\u209F\u20A0\u20CF\u20D0\u20FF\u2100\u214F\u2150\u218F\u2190\u21FF\u2200\u22FF"
        +"\u2300\u23FF\u2400\u243F\u2440\u245F\u2460\u24FF\u2500\u257F\u2580\u259F\u25A0\u25FF\u2600\u26FF\u2700\u27BF"
        +"\u2800\u28FF\u2E80\u2EFF\u2F00\u2FDF\u2FF0\u2FFF\u3000\u303F\u3040\u309F\u30A0\u30FF\u3100\u312F\u3130\u318F"
        +"\u3190\u319F\u31A0\u31BF\u3200\u32FF\u3300\u33FF\u3400\u4DB5\u4E00\u9FFF\uA000\uA48F\uA490\uA4CF"
        +"\uAC00\uD7A3\uE000\uF8FF\uF900\uFAFF\uFB00\uFB4F\uFB50\uFDFF"
        +"\uFE20\uFE2F\uFE30\uFE4F\uFE50\uFE6F\uFE70\uFEFE\uFEFF\uFEFF\uFF00\uFFEF";

        internal static readonly int[] nonBMPBlockRanges = {
        0x10300, 0x1032F,       // 84
        0x10330, 0x1034F,
        0x10400, 0x1044F,
        0x1D000, 0x1D0FF,
        0x1D100, 0x1D1FF,
        0x1D400, 0x1D7FF,
        0x20000, 0x2A6D6,
        0x2F800, 0x2FA1F,
        0xE0000, 0xE007F
    };

        private const int NONBMP_BLOCK_START = 84;

        protected internal static RangeToken GetRange(string name, bool positive)
        {
            if (Token.categories.Count == 0) {
                lock (Token.categories) {
                    Token[] ranges = new Token[Token.categoryNames.Length];
                    for (int i = 0;  i < ranges.Length;  i ++) {
                        ranges[i] = Token.CreateRange();
                    }
                    int type;
                    for (int i = 0;  i < 0x10000;  i ++) {
                        type = JavaCharacter.GetType((char)i);
                        if (type == JavaCharacter.START_PUNCTUATION ||
                            type == JavaCharacter.END_PUNCTUATION) {
                            //build table of Pi values
                            if (i == 0x00AB || i == 0x2018 || i == 0x201B || i == 0x201C ||
                                i == 0x201F || i == 0x2039) {
                                type = CHAR_INIT_QUOTE;
                            }
                            //build table of Pf values
                            if (i == 0x00BB || i == 0x2019 || i == 0x201D || i == 0x203A ) {
                                type = CHAR_FINAL_QUOTE;
                            }
                        }
                        ranges[type].AddRange(i, i);
                        switch (type) {
                          case JavaCharacter.UPPERCASE_LETTER:
                          case JavaCharacter.LOWERCASE_LETTER:
                          case JavaCharacter.TITLECASE_LETTER:
                          case JavaCharacter.MODIFIER_LETTER:
                          case JavaCharacter.OTHER_LETTER:
                            type = CHAR_LETTER;
                            break;
                          case JavaCharacter.NON_SPACING_MARK:
                          case JavaCharacter.COMBINING_SPACING_MARK:
                          case JavaCharacter.ENCLOSING_MARK:
                            type = CHAR_MARK;
                            break;
                          case JavaCharacter.DECIMAL_DIGIT_NUMBER:
                          case JavaCharacter.LETTER_NUMBER:
                          case JavaCharacter.OTHER_NUMBER:
                            type = CHAR_NUMBER;
                            break;
                          case JavaCharacter.SPACE_SEPARATOR:
                          case JavaCharacter.LINE_SEPARATOR:
                          case JavaCharacter.PARAGRAPH_SEPARATOR:
                            type = CHAR_SEPARATOR;
                            break;
                          case JavaCharacter.CONTROL:
                          case JavaCharacter.FORMAT:
                          case JavaCharacter.SURROGATE:
                          case JavaCharacter.PRIVATE_USE:
                          case JavaCharacter.UNASSIGNED:
                            type = CHAR_OTHER;
                            break;
                          case JavaCharacter.CONNECTOR_PUNCTUATION:
                          case JavaCharacter.DASH_PUNCTUATION:
                          case JavaCharacter.START_PUNCTUATION:
                          case JavaCharacter.END_PUNCTUATION:
                          case CHAR_INIT_QUOTE:
                          case CHAR_FINAL_QUOTE:
                          case JavaCharacter.OTHER_PUNCTUATION:
                            type = CHAR_PUNCTUATION;
                            break;
                          case JavaCharacter.MATH_SYMBOL:
                          case JavaCharacter.CURRENCY_SYMBOL:
                          case JavaCharacter.MODIFIER_SYMBOL:
                          case JavaCharacter.OTHER_SYMBOL:
                            type = CHAR_SYMBOL;
                            break;
                          default:
                            throw new Exception("org.apache.xerces.utils.regex.Token#getRange(): Unknown Unicode category: "+type);
                        }
                        ranges[type].AddRange(i, i);
                    } // for all characters
                    ranges[JavaCharacter.UNASSIGNED].AddRange(0x10000, Token.UTF16_MAX);
                    ranges[CHAR_OTHER].AddRange(0x10000, Token.UTF16_MAX);

                    for (int i = 0;  i < ranges.Length;  i ++) {
                        if (Token.categoryNames[i] != null) {
                            if (i == JavaCharacter.UNASSIGNED) { // Unassigned
                                ranges[i].AddRange(0x10000, Token.UTF16_MAX);
                            }
                            Token.categories[Token.categoryNames[i]] = ranges[i];
                            Token.categories2[Token.categoryNames[i]] = Token.ComplementRanges(ranges[i]);
                        }
                    }
                    //REVISIT: do we really need to support block names as in Unicode 3.1
                    //         or we can just create all the names in IsBLOCKNAME format (XML Schema REC)?
                    //
                    StringBuilder buffer = new StringBuilder(50);
                    for (int i = 0;  i < Token.blockNames.Length;  i ++) {
                        Token r1 = Token.CreateRange();
                        int location;
                        if (i < NONBMP_BLOCK_START) {
                            location = i*2;
                            int rstart = Token.blockRanges[location];
                            int rend = Token.blockRanges[location+1];
                            //DEBUGING
                            //System.out.println(n+" " +Integer.toHexString(rstart)
                            //                     +"-"+ Integer.toHexString(rend));
                            r1.AddRange(rstart, rend);
                        } else {
                            location = (i - NONBMP_BLOCK_START) * 2;
                            r1.AddRange(Token.nonBMPBlockRanges[location],
                                        Token.nonBMPBlockRanges[location + 1]);
                        }
                        string n = Token.blockNames[i];
                        if (n.Equals("Specials", StringComparison.Ordinal))
                            r1.AddRange(0xfff0, 0xfffd);
                        if (n.Equals("Private Use", StringComparison.Ordinal)) {
                            r1.AddRange(0xF0000,0xFFFFD);
                            r1.AddRange(0x100000,0x10FFFD);
                        }
                        Token.categories[n] = r1;
                        Token.categories2[n] = Token.ComplementRanges(r1);
                        buffer.Length = 0;
                        buffer.Append("Is");
                        if (n.IndexOf(' ') >= 0) {
                            for (int ci = 0;  ci < n.Length;  ci ++)
                                if (n[ci] != ' ')  buffer.Append((char)n[ci]);
                        }
                        else {
                            buffer.Append(n);
                        }
                        Token.SetAlias(buffer.ToString(), n, true);
                    }

                    // TR#18 1.2
                    Token.SetAlias("ASSIGNED", "Cn", false);
                    Token.SetAlias("UNASSIGNED", "Cn", true);
                    Token all = Token.CreateRange();
                    all.AddRange(0, Token.UTF16_MAX);
                    Token.categories["ALL"] = all;
                    Token.categories2["ALL"] = Token.ComplementRanges(all);
                    Token.RegisterNonXS("ASSIGNED");
                    Token.RegisterNonXS("UNASSIGNED");
                    Token.RegisterNonXS("ALL");

                    Token isalpha = Token.CreateRange();
                    isalpha.MergeRanges(ranges[JavaCharacter.UPPERCASE_LETTER]); // Lu
                    isalpha.MergeRanges(ranges[JavaCharacter.LOWERCASE_LETTER]); // Ll
                    isalpha.MergeRanges(ranges[JavaCharacter.OTHER_LETTER]); // Lo
                    Token.categories["IsAlpha"] = isalpha;
                    Token.categories2["IsAlpha"] = Token.ComplementRanges(isalpha);
                    Token.RegisterNonXS("IsAlpha");

                    Token isalnum = Token.CreateRange();
                    isalnum.MergeRanges(isalpha);   // Lu Ll Lo
                    isalnum.MergeRanges(ranges[JavaCharacter.DECIMAL_DIGIT_NUMBER]); // Nd
                    Token.categories["IsAlnum"] = isalnum;
                    Token.categories2["IsAlnum"] = Token.ComplementRanges(isalnum);
                    Token.RegisterNonXS("IsAlnum");

                    Token isspace = Token.CreateRange();
                    isspace.MergeRanges(Token.token_spaces);
                    isspace.MergeRanges(ranges[CHAR_SEPARATOR]); // Z
                    Token.categories["IsSpace"] = isspace;
                    Token.categories2["IsSpace"] = Token.ComplementRanges(isspace);
                    Token.RegisterNonXS("IsSpace");

                    Token isword = Token.CreateRange();
                    isword.MergeRanges(isalnum);     // Lu Ll Lo Nd
                    isword.AddRange('_', '_');
                    Token.categories["IsWord"] = isword;
                    Token.categories2["IsWord"] = Token.ComplementRanges(isword);
                    Token.RegisterNonXS("IsWord");

                    Token isascii = Token.CreateRange();
                    isascii.AddRange(0, 127);
                    Token.categories["IsASCII"] = isascii;
                    Token.categories2["IsASCII"] = Token.ComplementRanges(isascii);
                    Token.RegisterNonXS("IsASCII");

                    Token isnotgraph = Token.CreateRange();
                    isnotgraph.MergeRanges(ranges[CHAR_OTHER]);
                    isnotgraph.AddRange(' ', ' ');
                    Token.categories["IsGraph"] = Token.ComplementRanges(isnotgraph);
                    Token.categories2["IsGraph"] = isnotgraph;
                    Token.RegisterNonXS("IsGraph");

                    Token isxdigit = Token.CreateRange();
                    isxdigit.AddRange('0', '9');
                    isxdigit.AddRange('A', 'F');
                    isxdigit.AddRange('a', 'f');
                    Token.categories["IsXDigit"] = Token.ComplementRanges(isxdigit);
                    Token.categories2["IsXDigit"] = isxdigit;
                    Token.RegisterNonXS("IsXDigit");

                    Token.SetAlias("IsDigit", "Nd", true);
                    Token.SetAlias("IsUpper", "Lu", true);
                    Token.SetAlias("IsLower", "Ll", true);
                    Token.SetAlias("IsCntrl", "C", true);
                    Token.SetAlias("IsPrint", "C", false);
                    Token.SetAlias("IsPunct", "P", true);
                    Token.RegisterNonXS("IsDigit");
                    Token.RegisterNonXS("IsUpper");
                    Token.RegisterNonXS("IsLower");
                    Token.RegisterNonXS("IsCntrl");
                    Token.RegisterNonXS("IsPrint");
                    Token.RegisterNonXS("IsPunct");

                    Token.SetAlias("alpha", "IsAlpha", true);
                    Token.SetAlias("alnum", "IsAlnum", true);
                    Token.SetAlias("ascii", "IsASCII", true);
                    Token.SetAlias("cntrl", "IsCntrl", true);
                    Token.SetAlias("digit", "IsDigit", true);
                    Token.SetAlias("graph", "IsGraph", true);
                    Token.SetAlias("lower", "IsLower", true);
                    Token.SetAlias("print", "IsPrint", true);
                    Token.SetAlias("punct", "IsPunct", true);
                    Token.SetAlias("space", "IsSpace", true);
                    Token.SetAlias("upper", "IsUpper", true);
                    Token.SetAlias("word", "IsWord", true); // Perl extension
                    Token.SetAlias("xdigit", "IsXDigit", true);
                    Token.RegisterNonXS("alpha");
                    Token.RegisterNonXS("alnum");
                    Token.RegisterNonXS("ascii");
                    Token.RegisterNonXS("cntrl");
                    Token.RegisterNonXS("digit");
                    Token.RegisterNonXS("graph");
                    Token.RegisterNonXS("lower");
                    Token.RegisterNonXS("print");
                    Token.RegisterNonXS("punct");
                    Token.RegisterNonXS("space");
                    Token.RegisterNonXS("upper");
                    Token.RegisterNonXS("word");
                    Token.RegisterNonXS("xdigit");
                } // synchronized
            } // if null
            RangeToken tok = positive ? (RangeToken)Token.categories[name]
                : (RangeToken)Token.categories2[name];
            //if (tok == null) System.out.println(name);
            return tok;
        }

        protected internal static RangeToken GetRange(string name, bool positive, bool xs)
        {
            RangeToken range = Token.GetRange(name, positive);
            if (xs && range != null && Token.IsRegisterNonXS(name))
                range = null;
            return range;
        }

        internal static readonly Hashtable nonxs = new Hashtable();

        protected internal static void RegisterNonXS(string name)
        {
            Token.nonxs[name] = name;
        }

        protected internal static bool IsRegisterNonXS(string name)
        {
            //DEBUG
            //System.err.println("isRegisterNonXS: "+name);
            return Token.nonxs.ContainsKey(name);
        }

        private static void SetAlias(string newName, string name, bool positive)
        {
            Token t1 = (Token)Token.categories[name];
            Token t2 = (Token)Token.categories2[name];
            if (positive) {
                Token.categories[newName] = t1;
                Token.categories2[newName] = t2;
            } else {
                Token.categories2[newName] = t1;
                Token.categories[newName] = t2;
            }
        }

        // ------------------------------------------------------
        internal const string viramaString = "\u094D"// ;DEVANAGARI SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u09CD"//;BENGALI SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0A4D"//;GURMUKHI SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0ACD"//;GUJARATI SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0B4D"//;ORIYA SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0BCD"//;TAMIL SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0C4D"//;TELUGU SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0CCD"//;KANNADA SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0D4D"//;MALAYALAM SIGN VIRAMA;Mn;9;ON;;;;;N;;;;;
    +"\u0E3A"//;THAI CHARACTER PHINTHU;Mn;9;ON;;;;;N;THAI VOWEL SIGN PHINTHU;;;;
    +"\u0F84";

        //;TIBETAN MARK HALANTA;Mn;9;ON;;;;;N;TIBETAN VIRAMA;;;;
        private static Token token_grapheme = null;

        [MethodImpl(MethodImplOptions.Synchronized)]
        internal static Token GetGraphemePattern()
        {
            if (Token.token_grapheme != null)
                return Token.token_grapheme;

            Token base_char = Token.CreateRange();  // [{ASSIGNED}]-[{M},{C}]
            base_char.MergeRanges(Token.GetRange("ASSIGNED", true));
            base_char.SubtractRanges(Token.GetRange("M", true));
            base_char.SubtractRanges(Token.GetRange("C", true));

            Token virama = Token.CreateRange();
            for (int i = 0;  i < Token.viramaString.Length; i++) {
                virama.AddRange(i, i);
            }

            Token combiner_wo_virama = Token.CreateRange();
            combiner_wo_virama.MergeRanges(Token.GetRange("M", true));
            combiner_wo_virama.AddRange(0x1160, 0x11ff); // hangul_medial and hangul_final
            combiner_wo_virama.AddRange(0xff9e, 0xff9f); // extras

            Token left = Token.CreateUnion();       // base_char?
            left.AddChild(base_char);
            left.AddChild(Token.token_empty);

            Token foo = Token.CreateUnion();
            foo.AddChild(Token.CreateConcat(virama, Token.GetRange("L", true)));
            foo.AddChild(combiner_wo_virama);

            foo = Token.CreateClosure(foo);

            foo = Token.CreateConcat(left, foo);

            Token.token_grapheme = foo;
            return Token.token_grapheme;
        }

        /// <summary>Combing Character Sequence in Perl 5.6.</summary>
        private static Token token_ccs = null;

        [MethodImpl(MethodImplOptions.Synchronized)]
        internal static Token GetCombiningCharacterSequence()
        {
            if (Token.token_ccs != null)
                return Token.token_ccs;

            Token foo = Token.CreateClosure(Token.GetRange("M", true)); // \pM*
            foo = Token.CreateConcat(Token.GetRange("M", false), foo); // \PM + \pM*
            Token.token_ccs = foo;
            return Token.token_ccs;
        }

        // ------------------------------------------------------
        
        // ------------------------------------------------------
        /// <summary>This class represents a node in parse tree.</summary>
        [Serializable]
        internal class StringToken : Token
        {
            internal string @string;

            internal readonly int refNumber;

            internal StringToken(int type, string str, int n) : base(type)
            {

                this.@string = str;
                this.refNumber = n;
            }

            internal override int ReferenceNumber
            {
                get
                {
                    // for STRING
                    return this.refNumber;
                }
            }

            internal override string String
            {
                get
                {
                    // for STRING
                    return this.@string;
                }
            }

            public override string ToString(int options)
            {
                if (this.type == BACKREFERENCE)
                    return "\\"+this.refNumber;
                else
                    return REUtil.QuoteMeta(this.@string);
            }
        }

        /// <summary>This class represents a node in parse tree.</summary>
        [Serializable]
        internal class ConcatToken : Token
        {
            internal readonly Token child;

            internal readonly Token child2;

            internal ConcatToken(Token t1, Token t2) : base(Token.CONCAT)
            {

                this.child = t1;
                this.child2 = t2;
            }

            internal override int Size()
            {
                return 2;
            }

            internal override Token GetChild(int index)
            {
                return index == 0 ? this.child : this.child2;
            }

            public override string ToString(int options)
            {
                string ret;
                if (this.child2.type == CLOSURE && this.child2.GetChild(0) == this.child) {
                    ret = this.child.ToString(options)+"+";
                } else if (this.child2.type == NONGREEDYCLOSURE && this.child2.GetChild(0) == this.child) {
                    ret = this.child.ToString(options)+"+?";
                } else
                    ret = this.child.ToString(options)+this.child2.ToString(options);
                return ret;
            }
        }

        /// <summary>This class represents a node in parse tree.</summary>
        [Serializable]
        internal class CharToken : Token
        {
            internal readonly int chardata;

            internal CharToken(int type, int ch) : base(type)
            {

                this.chardata = ch;
            }

            internal override int Char
            {
                get
                {
                    return this.chardata;
                }
            }

            public override string ToString(int options)
            {
                string ret;
                switch (this.type) {
                  case CHAR:
                    switch (this.chardata) {
                      case '|':  case '*':  case '+':  case '?':
                      case '(':  case ')':  case '.':  case '[':
                      case '{':  case '\\':
                        ret = "\\"+(char)this.chardata;
                        break;
                      case '\f':  ret = "\\f";  break;
                      case '\n':  ret = "\\n";  break;
                      case '\r':  ret = "\\r";  break;
                      case '\t':  ret = "\\t";  break;
                      case 0x1b:  ret = "\\e";  break;
                        //case 0x0b:  ret = "\\v";  break;
                      default:
                        if (this.chardata >= 0x10000) {
                            string pre = "0"+JavaInteger.ToHexString(this.chardata);
                            ret = "\\v"+pre.Substring(pre.Length-6, pre.Length - (pre.Length-6));
                        } else
                            ret = ""+(char)this.chardata;
                        break;
                    }
                    break;

                  case ANCHOR:
                    if (this == Token.token_linebeginning || this == Token.token_lineend)
                        ret = ""+(char)this.chardata;
                    else
                        ret = "\\"+(char)this.chardata;
                    break;

                  default:
                    ret = null;
                    break;
                }
                return ret;
            }

            internal override bool Match(int ch)
            {
                if (this.type == CHAR) {
                    return ch == this.chardata;
                } else
                    throw new Exception("NFAArrow#match(): Internal error: "+this.type);
            }
        }

        /// <summary>This class represents a node in parse tree.</summary>
        [Serializable]
        internal class ClosureToken : Token
        {
            internal int min;

            internal int max;

            internal readonly Token child;

            internal ClosureToken(int type, Token tok) : base(type)
            {

                this.child = tok;
                this.Min = -1;
                this.Max = -1;
            }

            internal override int Size()
            {
                return 1;
            }

            internal override Token GetChild(int index)
            {
                return this.child;
            }

            internal sealed override int Min
            {
                get
                {
                    return this.min;
                }
                set
                {
                    this.min = value;
                }
            }

            internal sealed override int Max
            {
                get
                {
                    return this.max;
                }
                set
                {
                    this.max = value;
                }
            }

            public override string ToString(int options)
            {
                string ret;
                if (this.type == CLOSURE) {
                    if (this.Min < 0 && this.Max < 0) {
                        ret = this.child.ToString(options)+"*";
                    } else if (this.Min == this.Max) {
                        ret = this.child.ToString(options)+"{"+this.Min+"}";
                    } else if (this.Min >= 0 && this.Max >= 0) {
                        ret = this.child.ToString(options)+"{"+this.Min+","+this.Max+"}";
                    } else if (this.Min >= 0 && this.Max < 0) {
                        ret = this.child.ToString(options)+"{"+this.Min+",}";
                    } else
                        throw new Exception("Token#toString(): CLOSURE "
                                                   +this.Min+", "+this.Max);
                } else {
                    if (this.Min < 0 && this.Max < 0) {
                        ret = this.child.ToString(options)+"*?";
                    } else if (this.Min == this.Max) {
                        ret = this.child.ToString(options)+"{"+this.Min+"}?";
                    } else if (this.Min >= 0 && this.Max >= 0) {
                        ret = this.child.ToString(options)+"{"+this.Min+","+this.Max+"}?";
                    } else if (this.Min >= 0 && this.Max < 0) {
                        ret = this.child.ToString(options)+"{"+this.Min+",}?";
                    } else
                        throw new Exception("Token#toString(): NONGREEDYCLOSURE "
                                                   +this.Min+", "+this.Max);
                }
                return ret;
            }
        }

        /// <summary>This class represents a node in parse tree.</summary>
        [Serializable]
        internal class ParenToken : Token
        {
            internal readonly Token child;

            internal readonly int parennumber;

            internal ParenToken(int type, Token tok, int paren) : base(type)
            {

                this.child = tok;
                this.parennumber = paren;
            }

            internal override int Size()
            {
                return 1;
            }

            internal override Token GetChild(int index)
            {
                return this.child;
            }

            internal override int ParenNumber
            {
                get
                {
                    return this.parennumber;
                }
            }

            public override string ToString(int options)
            {
                string ret = null;
                switch (this.type) {
                  case PAREN:
                    if (this.parennumber == 0) {
                        ret = "(?:"+this.child.ToString(options)+")";
                    } else {
                        ret = "("+this.child.ToString(options)+")";
                    }
                    break;

                  case LOOKAHEAD:
                    ret = "(?="+this.child.ToString(options)+")";
                    break;
                  case NEGATIVELOOKAHEAD:
                    ret = "(?!"+this.child.ToString(options)+")";
                    break;
                  case LOOKBEHIND:
                    ret = "(?<="+this.child.ToString(options)+")";
                    break;
                  case NEGATIVELOOKBEHIND:
                    ret = "(?<!"+this.child.ToString(options)+")";
                    break;
                  case INDEPENDENT:
                    ret = "(?>"+this.child.ToString(options)+")";
                    break;
                }
                return ret;
            }
        }

        /// <summary>(?(condition)yes-pattern|no-pattern)</summary>
        [Serializable]
        internal class ConditionToken : Token
        {
            internal readonly int refNumber;

            internal readonly Token condition;

            internal readonly Token yes;

            internal readonly Token no;

            internal ConditionToken(int refno, Token cond, Token yespat, Token nopat) : base(Token.CONDITION)
            {

                this.refNumber = refno;
                this.condition = cond;
                this.yes = yespat;
                this.no = nopat;
            }

            internal override int Size()
            {
                return this.no == null ? 1 : 2;
            }

            internal override Token GetChild(int index)
            {
                if (index == 0)  return this.yes;
                if (index == 1)  return this.no;
                throw new Exception("Internal Error: "+index);
            }

            public override string ToString(int options)
            {
                string ret;
                if (refNumber > 0) {
                    ret = "(?("+refNumber+")";
                } else if (this.condition.type == Token.ANCHOR) {
                    ret = "(?("+this.condition+")";
                } else {
                    ret = "(?"+this.condition;
                }

                if (this.no == null) {
                    ret += this.yes+")";
                } else {
                    ret += this.yes+"|"+this.no+")";
                }
                return ret;
            }
        }

        /// <summary>(ims-ims: .... )</summary>
        [Serializable]
        internal class ModifierToken : Token
        {
            internal readonly Token child;

            internal readonly int add;

            internal readonly int mask;

            internal ModifierToken(Token tok, int add, int mask) : base(Token.MODIFIERGROUP)
            {

                this.child = tok;
                this.add = add;
                this.mask = mask;
            }

            internal override int Size()
            {
                return 1;
            }

            internal override Token GetChild(int index)
            {
                return this.child;
            }

            internal virtual int Options
            {
                get
                {
                    return this.add;
                }
            }

            internal virtual int OptionsMask
            {
                get
                {
                    return this.mask;
                }
            }

            public override string ToString(int options)
            {
                return "(?"
                    +(this.add == 0 ? "" : REUtil.CreateOptionString(this.add))
                    +(this.mask == 0 ? "" : REUtil.CreateOptionString(this.mask))
                    +":"
                    +this.child.ToString(options)
                    +")";
            }
        }

        /// <summary>
        /// This class represents a node in parse tree.
        /// for UNION or CONCAT.
        /// </summary>
        [Serializable]
        internal class UnionToken : Token
        {
            internal ArrayList children;

            internal UnionToken(int type) : base(type)
            {
            }

            internal override void AddChild(Token tok)
            {
                if (tok == null)  return;
                if (this.children == null)  this.children = new ArrayList();
                if (this.type == UNION) {
                    this.children.Add(tok);
                    return;
                }
                                                    // This is CONCAT, and new child is CONCAT.
                if (tok.type == CONCAT) {
                    for (int i = 0;  i < tok.Size();  i ++)
                        this.AddChild(tok.GetChild(i)); // Recursion
                    return;
                }
                int size = this.children.Count;
                if (size == 0) {
                    this.children.Add(tok);
                    return;
                }
                Token previous = (Token)this.children[size-1];
                if (!((previous.type == CHAR || previous.type == STRING)
                      && (tok.type == CHAR || tok.type == STRING))) {
                    this.children.Add(tok);
                    return;
                }

                //System.err.println("Merge '"+previous+"' and '"+tok+"'.");

                StringBuilder buffer;
                int nextMaxLength = (tok.type == CHAR ? 2 : tok.String.Length);
                if (previous.type == CHAR) {        // Replace previous token by STRING
                    buffer = new StringBuilder(2 + nextMaxLength);
                    int ch = previous.Char;
                    if (ch >= 0x10000)
                        buffer.Append(REUtil.DecomposeToSurrogates(ch));
                    else
                        buffer.Append((char)ch);
                    previous = Token.CreateString(null);
                    this.children[size-1] = previous;
                } else {                            // STRING
                    buffer = new StringBuilder(previous.String.Length + nextMaxLength);
                    buffer.Append(previous.String);
                }

                if (tok.type == CHAR) {
                    int ch = tok.Char;
                    if (ch >= 0x10000)
                        buffer.Append(REUtil.DecomposeToSurrogates(ch));
                    else
                        buffer.Append((char)ch);
                } else {
                    buffer.Append(tok.String);
                }

                ((StringToken)previous).@string = buffer.ToString();
            }

            internal override int Size()
            {
                return this.children == null ? 0 : this.children.Count;
            }

            internal override Token GetChild(int index)
            {
                return (Token)this.children[index];
            }

            public override string ToString(int options)
            {
                string ret;
                if (this.type == CONCAT) {
                    if (this.children.Count == 2) {
                        Token ch = this.GetChild(0);
                        Token ch2 = this.GetChild(1);
                        if (ch2.type == CLOSURE && ch2.GetChild(0) == ch) {
                            ret = ch.ToString(options)+"+";
                        } else if (ch2.type == NONGREEDYCLOSURE && ch2.GetChild(0) == ch) {
                            ret = ch.ToString(options)+"+?";
                        } else
                            ret = ch.ToString(options)+ch2.ToString(options);
                    } else {
                        StringBuilder sb = new StringBuilder();
                        for (int i = 0;  i < this.children.Count;  i ++) {
                            sb.Append(((Token)this.children[i]).ToString(options));
                        }
                        ret = sb.ToString();
                    }
                    return ret;
                }
                if (this.children.Count == 2 && this.GetChild(1).type == EMPTY) {
                    ret = this.GetChild(0).ToString(options)+"?";
                } else if (this.children.Count == 2
                           && this.GetChild(0).type == EMPTY) {
                    ret = this.GetChild(1).ToString(options)+"??";
                } else {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(((Token)this.children[0]).ToString(options));
                    for (int i = 1;  i < this.children.Count;  i ++) {
                        sb.Append((char)'|');
                        sb.Append(((Token)this.children[i]).ToString(options));
                    }
                    ret = sb.ToString();
                }
                return ret;
            }
        }
    }
}
