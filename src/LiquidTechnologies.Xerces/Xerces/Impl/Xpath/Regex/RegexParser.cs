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
// (org/apache/xerces/impl/xpath/regex/RegexParser.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    /// <summary>A Regular Expression Parser.</summary>
    internal class RegexParser
    {
        internal const int T_CHAR = 0;

        internal const int T_EOF = 1;

        internal const int T_OR = 2;

        // '|'
        internal const int T_STAR = 3;

        // '*'
        internal const int T_PLUS = 4;

        // '+'
        internal const int T_QUESTION = 5;

        // '?'
        internal const int T_LPAREN = 6;

        // '('
        internal const int T_RPAREN = 7;

        // ')'
        internal const int T_DOT = 8;

        // '.'
        internal const int T_LBRACKET = 9;

        // '['
        internal const int T_BACKSOLIDUS = 10;

        // '\'
        internal const int T_CARET = 11;

        // '^'
        internal const int T_DOLLAR = 12;

        // '$'
        internal const int T_LPAREN2 = 13;

        // '(?:'
        internal const int T_LOOKAHEAD = 14;

        // '(?='
        internal const int T_NEGATIVELOOKAHEAD = 15;

        // '(?!'
        internal const int T_LOOKBEHIND = 16;

        // '(?<='
        internal const int T_NEGATIVELOOKBEHIND = 17;

        // '(?<!'
        internal const int T_INDEPENDENT = 18;

        // '(?>'
        internal const int T_SET_OPERATIONS = 19;

        // '(?['
        internal const int T_POSIX_CHARCLASS_START = 20;

        // '[:' in a character class
        internal const int T_COMMENT = 21;

        // '(?#'
        internal const int T_MODIFIERS = 22;

        // '(?' [\-,a-z,A-Z]
        internal const int T_CONDITION = 23;

        // '(?('
        internal const int T_XMLSCHEMA_CC_SUBTRACTION = 24;

        // '-[' in a character class
        internal class ReferencePosition
        {
            internal int refNumber;

            internal int position;

            internal ReferencePosition(int n, int pos)
            {
                this.refNumber = n;
                this.position = pos;
            }
        }

        internal int offset;

        internal string regex;

        internal int regexlen;

        internal int options;

        internal ResourceBundle resources;

        internal int chardata;

        internal int nexttoken;

        protected internal const int S_NORMAL = 0;

        protected internal const int S_INBRACKETS = 1;

        protected internal const int S_INXBRACKETS = 2;

        internal int context = S_NORMAL;

        internal int parenOpened = 1;

        internal int parennumber = 1;

        internal bool hasBackReferences;

        internal ArrayList references = null;

        public RegexParser()
        {
            this.SetLocale(CultureInfo.CurrentCulture);
        }

        /// <summary>Create a new RegexParser with the desired locale.</summary>
        /// <param name="locale">the desired locale or null</param>
        public RegexParser(CultureInfo locale)
        {
            this.SetLocale(locale);
        }

        /// <summary>Set the locale for the regex parser.</summary>
        /// <param name="locale">the desired locale or null</param>
        public virtual void SetLocale(CultureInfo locale)
        {
            try {
                if (locale != null) {
                    this.resources = ResourceBundle.GetBundle("org.apache.xerces.impl.xpath.regex.message", locale);
                }
                else {
                    this.resources = ResourceBundle.GetBundle("org.apache.xerces.impl.xpath.regex.message", CultureInfo.CurrentCulture);
                }
            }
            catch (MissingResourceException mre) {
                throw new Exception("Installation Problem???  Couldn't load messages: "
                                           + mre.Message);
            }
        }

        internal ParseException Ex(string key, int loc)
        {
            return new ParseException(this.resources.GetString(key), loc);
        }

        protected internal bool IsSet(int flag)
        {
            return (this.options & flag) == flag;
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        internal virtual Token Parse(string regex, int options)
        {
            this.options = options;
            this.offset = 0;
            this.SetContext(S_NORMAL);
            this.parennumber = 1;
            this.parenOpened = 1;
            this.hasBackReferences = false;
            this.regex = regex;
            if (this.IsSet(RegularExpression.EXTENDED_COMMENT))
                this.regex = REUtil.StripExtendedComment(this.regex);
            this.regexlen = this.regex.Length;


            this.Next();
            Token ret = this.ParseRegex();
            if (this.offset != this.regexlen)
                throw Ex("parser.parse.1", this.offset);
            if (this.Read() != T_EOF) {
                throw Ex("parser.parse.1", this.offset-1);
            }
            if (this.references != null) {
                for (int i = 0;  i < this.references.Count;  i ++) {
                    ReferencePosition position = (ReferencePosition)this.references[i];
                    if (this.parennumber <= position.refNumber)
                        throw Ex("parser.parse.2", position.position);
                }
                this.references.Clear();
            }
            return ret;
        }

        /*
        public RegularExpression createRegex(String regex, int options) throws ParseException {
        Token tok = this.parse(regex, options);
        return new RegularExpression(regex, tok, this.parennumber, this.hasBackReferences, options);
        }
        */
        protected internal void SetContext(int con)
        {
            this.context = con;
        }

        internal int Read()
        {
            return this.nexttoken;
        }

        internal void Next()
        {
            if (this.offset >= this.regexlen) {
                this.chardata = -1;
                this.nexttoken = T_EOF;
                return;
            }

            int ret;
            int ch = this.regex[this.offset++];
            this.chardata = ch;

            if (this.context == S_INBRACKETS) {
                // In a character class, this.chardata has one character, that is to say,
                // a pair of surrogates is composed and stored to this.chardata.
                switch (ch) {
                  case '\\':
                    ret = T_BACKSOLIDUS;
                    if (this.offset >= this.regexlen)
                        throw Ex("parser.next.1", this.offset-1);
                    this.chardata = this.regex[this.offset++];
                    break;

                  case '-':
                    // Allow character class subtraction (regardless of whether we are in
                    // XML Schema mode or not)
                    if (this.offset < this.regexlen && this.regex[this.offset] == '[') {
                        this.offset++;
                        ret = T_XMLSCHEMA_CC_SUBTRACTION;
                    } else
                        ret = T_CHAR;
                    break;

                  case '[':
                    if (!this.IsSet(RegularExpression.XMLSCHEMA_MODE)
                        && this.offset < this.regexlen && this.regex[this.offset] == ':') {
                        this.offset++;
                        ret = T_POSIX_CHARCLASS_START;
                        break;
                    } // Through down
                      goto default; // PORT: Java falls through
                  default:
                    if (REUtil.IsHighSurrogate(ch) && this.offset < this.regexlen) {
                        int low = this.regex[this.offset];
                        if (REUtil.IsLowSurrogate(low)) {
                            this.chardata = REUtil.ComposeFromSurrogates(ch, low);
                            this.offset ++;
                        }
                    }
                    ret = T_CHAR;
                      break; // PORT: Java falls out of the switch
                }
                this.nexttoken = ret;
                return;
            }

            switch (ch) {
              case '|': ret = T_OR;             break;
              case '*': ret = T_STAR;           break;
              case '+': ret = T_PLUS;           break;
              case '?': ret = T_QUESTION;       break;
              case ')': ret = T_RPAREN;         break;
              case '.': ret = T_DOT;            break;
              case '[': ret = T_LBRACKET;       break;
              case '^':
                  if (this.IsSet(RegularExpression.XMLSCHEMA_MODE)) {
                      ret = T_CHAR;
                  }
                  else {
                      ret = T_CARET;
                  }
                  break;
              case '$':
                  if (this.IsSet(RegularExpression.XMLSCHEMA_MODE)) {
                      ret = T_CHAR;
                  }
                  else {
                      ret = T_DOLLAR;
                  }
                  break;
              case '(':
                ret = T_LPAREN;
                if (this.offset >= this.regexlen)
                    break;
                if (this.regex[this.offset] != '?')
                    break;
                if (++this.offset >= this.regexlen)
                    throw Ex("parser.next.2", this.offset-1);
                ch = this.regex[this.offset++];
                switch (ch) {
                  case ':':  ret = T_LPAREN2;            break;
                  case '=':  ret = T_LOOKAHEAD;          break;
                  case '!':  ret = T_NEGATIVELOOKAHEAD;  break;
                  case '[':  ret = T_SET_OPERATIONS;     break;
                  case '>':  ret = T_INDEPENDENT;        break;
                  case '<':
                    if (this.offset >= this.regexlen)
                        throw Ex("parser.next.2", this.offset-3);
                    ch = this.regex[this.offset++];
                    if (ch == '=') {
                        ret = T_LOOKBEHIND;
                    } else if (ch == '!') {
                        ret = T_NEGATIVELOOKBEHIND;
                    } else
                        throw Ex("parser.next.3", this.offset-3);
                    break;
                  case '#':
                    while (this.offset < this.regexlen) {
                        ch = this.regex[this.offset++];
                        if (ch == ')')  break;
                    }
                    if (ch != ')')
                        throw Ex("parser.next.4", this.offset-1);
                    ret = T_COMMENT;
                    break;
                  default:
                    if (ch == '-' || 'a' <= ch && ch <= 'z' || 'A' <= ch && ch <= 'Z') {// Options
                        this.offset --;
                        ret = T_MODIFIERS;
                        break;
                    } else if (ch == '(') {         // conditional
                        ret = T_CONDITION;          // this.offsets points the next of '('.
                        break;
                    }
                    throw Ex("parser.next.2", this.offset-2);
                }
                break;

              case '\\':
                ret = T_BACKSOLIDUS;
                if (this.offset >= this.regexlen)
                    throw Ex("parser.next.1", this.offset-1);
                this.chardata = this.regex[this.offset++];
                break;

              default:
                ret = T_CHAR;
                  break; // PORT: Java falls out of the switch
            }
            this.nexttoken = ret;
        }

        /// <summary>
        /// regex ::= term (`|` term)*
        /// term ::= factor+
        /// factor ::= ('^' | '$' | '\A' | '\Z' | '\z' | '\b' | '\B' | '\<' | '\>'
        ///            | atom (('*' | '+' | '?' | minmax ) '?'? )?)
        ///            | '(?=' regex ')'  | '(?!' regex ')'  | '(?&lt;=' regex ')'  | '(?&lt;!' regex ')'
        /// atom ::= char | '.' | range | '(' regex ')' | '(?:' regex ')' | '\' [0-9]
        ///          | '\w' | '\W' | '\d' | '\D' | '\s' | '\S' | category-block
        /// </summary>
        internal virtual Token ParseRegex()
        {
            //  Parse groups with an explicit stack rather than by recursing, so
            //  that deeply nested parentheses cannot exhaust the Java stack.
            List<RegexFrame> frames = new List<RegexFrame>();
            frames.Add(new RegexFrame());

            while (true) {
                int last = frames.Count - 1;
                RegexFrame frame = frames[last];
                int ch = this.Read();

                if (ch == T_OR) {
                    frame.AddTerm();
                    this.Next();                    // '|'
                }
                else if (ch == T_RPAREN || ch == T_EOF) {
                    Token result = frame.Finish();
                    if (last == 0) {
                        return result;
                    }
                    if (ch == T_EOF) {
                        throw Ex("parser.factor.1", this.offset-1);
                    }

                    frames.RemoveAt(last);
                    RegexFrame parent = frames[last - 1];
                    Token tok = this.CloseParen(result, frame.fParenNumber);
                    parent.AddFactor(this.ProcessQuantifier(tok));
                }
                else if (ch == T_LPAREN) {
                    this.Next();
                    RegexFrame child = new RegexFrame();
                    child.fParenNumber = this.OpenParen();
                    frames.Add(child);
                }
                else {
                    frame.AddFactor(this.ParseFactor());
                }
            }
        }

        /// <summary>Holds the in-progress state for one level of a regular expression.</summary>
        private sealed class RegexFrame
        {
            internal int fParenNumber;

            internal Token fTerm;

            internal Token fConcat;

            internal Token fUnion;

            internal void AddFactor(Token token)
            {
                if (fTerm == null) {
                    fTerm = token;
                }
                else {
                    if (fConcat == null) {
                        fConcat = Token.CreateConcat();
                        fConcat.AddChild(fTerm);
                        fTerm = fConcat;
                    }
                    fConcat.AddChild(token);
                }
            }

            internal void AddTerm()
            {
                Token term = fTerm == null ? Token.CreateEmpty() : fTerm;
                if (fUnion == null) {
                    fUnion = Token.CreateUnion();
                }
                fUnion.AddChild(term);
                fTerm = null;
                fConcat = null;
            }

            internal Token Finish()
            {
                Token term = fTerm == null ? Token.CreateEmpty() : fTerm;
                if (fUnion == null) {
                    return term;
                }
                fUnion.AddChild(term);
                return fUnion;
            }
        }

        /// <summary>term ::= factor+</summary>
        internal virtual Token ParseTerm()
        {
            int ch = this.Read();
            if (ch == T_OR || ch == T_RPAREN || ch == T_EOF) {
                return Token.CreateEmpty();
            } else {
                Token tok = this.ParseFactor();
                Token concat = null;
                while ((ch = this.Read()) != T_OR && ch != T_RPAREN && ch != T_EOF) {
                    if (concat == null) {
                        concat = Token.CreateConcat();
                        concat.AddChild(tok);
                        tok = concat;
                    }
                    concat.AddChild(this.ParseFactor());
                    //tok = Token.createConcat(tok, this.parseFactor());
                }
                return tok;
            }
        }

        // ----------------------------------------------------------------
        internal virtual Token ProcessCaret()
        {
            this.Next();
            return Token.token_linebeginning;
        }

        internal virtual Token ProcessDollar()
        {
            this.Next();
            return Token.token_lineend;
        }

        internal virtual Token ProcessLookahead()
        {
            this.Next();
            Token tok = Token.CreateLook(Token.LOOKAHEAD, this.ParseRegex());
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();                            // ')'
            return tok;
        }

        internal virtual Token ProcessNegativelookahead()
        {
            this.Next();
            Token tok = Token.CreateLook(Token.NEGATIVELOOKAHEAD, this.ParseRegex());
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();                            // ')'
            return tok;
        }

        internal virtual Token ProcessLookbehind()
        {
            this.Next();
            Token tok = Token.CreateLook(Token.LOOKBEHIND, this.ParseRegex());
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();                            // ')'
            return tok;
        }

        internal virtual Token ProcessNegativelookbehind()
        {
            this.Next();
            Token tok = Token.CreateLook(Token.NEGATIVELOOKBEHIND, this.ParseRegex());
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();                    // ')'
            return tok;
        }

        internal virtual Token ProcessBacksolidus_A()
        {
            this.Next();
            return Token.token_stringbeginning;
        }

        internal virtual Token ProcessBacksolidus_Z()
        {
            this.Next();
            return Token.token_stringend2;
        }

        internal virtual Token ProcessBacksolidus_z()
        {
            this.Next();
            return Token.token_stringend;
        }

        internal virtual Token ProcessBacksolidus_b()
        {
            this.Next();
            return Token.token_wordedge;
        }

        internal virtual Token ProcessBacksolidus_B()
        {
            this.Next();
            return Token.token_not_wordedge;
        }

        internal virtual Token ProcessBacksolidus_lt()
        {
            this.Next();
            return Token.token_wordbeginning;
        }

        internal virtual Token ProcessBacksolidus_gt()
        {
            this.Next();
            return Token.token_wordend;
        }

        internal virtual Token ProcessStar(Token tok)
        {
            this.Next();
            if (this.Read() == T_QUESTION) {
                this.Next();
                return Token.CreateNGClosure(tok);
            } else
                return Token.CreateClosure(tok);
        }

        internal virtual Token ProcessPlus(Token tok)
        {
            // X+ -> XX*
            this.Next();
            if (this.Read() == T_QUESTION) {
                this.Next();
                return Token.CreateConcat(tok, Token.CreateNGClosure(tok));
            } else
                return Token.CreateConcat(tok, Token.CreateClosure(tok));
        }

        internal virtual Token ProcessQuestion(Token tok)
        {
            // X? -> X|
            this.Next();
            Token par = Token.CreateUnion();
            if (this.Read() == T_QUESTION) {
                this.Next();
                par.AddChild(Token.CreateEmpty());
                par.AddChild(tok);
            } else {
                par.AddChild(tok);
                par.AddChild(Token.CreateEmpty());
            }
            return par;
        }

        internal virtual bool CheckQuestion(int off)
        {
            return off < this.regexlen && this.regex[off] == '?';
        }

        internal virtual Token ProcessParen()
        {
            this.Next();
            int p = this.OpenParen();
            return this.CloseParen(this.ParseRegex(), p);
        }

        protected internal virtual int OpenParen()
        {
            return this.parenOpened++;
        }

        protected internal virtual Token CloseParen(Token tok, int p)
        {
            Token result = Token.CreateParen(tok, p);
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.parennumber++;
            this.Next();                            // Skips ')'
            return result;
        }

        internal virtual Token ProcessParen2()
        {
            this.Next();
            Token tok = Token.CreateParen(this.ParseRegex(), 0);
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();                            // Skips ')'
            return tok;
        }

        internal virtual Token ProcessCondition()
        {
                                                    // this.offset points the next of '('
            if (this.offset+1 >= this.regexlen)  throw Ex("parser.factor.4", this.offset);
                                                    // Parses a condition.
            int refno = -1;
            Token condition = null;
            int ch = this.regex[this.offset];
            if ('1' <= ch && ch <= '9') {
                refno = ch-'0';
                int finalRefno = refno;

                if (this.parennumber <= refno)
                    throw Ex("parser.parse.2", this.offset);

                while (this.offset + 1 < this.regexlen) {
                    ch = this.regex[this.offset + 1];
                    if ('0' <= ch && ch <= '9') {
                        refno = (refno * 10) + (ch - '0');
                        if (refno < this.parennumber) {
                            finalRefno= refno;
                            ++this.offset;
                        }
                        else {
                            break;
                        }
                    }
                    else {
                        break;
                    }
                }

                this.hasBackReferences = true;
                if (this.references == null)  this.references = new ArrayList();
                this.references.Add(new ReferencePosition(finalRefno, this.offset));
                this.offset ++;
                if (this.regex[this.offset] != ')')  throw Ex("parser.factor.1", this.offset);
                this.offset ++;
            } else {
                if (ch == '?')  this.offset --; // Points '('.
                this.Next();
                condition = this.ParseFactor();
                switch (condition.type) {
                  case Token.LOOKAHEAD:
                  case Token.NEGATIVELOOKAHEAD:
                  case Token.LOOKBEHIND:
                  case Token.NEGATIVELOOKBEHIND:
                    break;
                  case Token.ANCHOR:
                    if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
                    break;
                  default:
                    throw Ex("parser.factor.5", this.offset);
                }
            }
                                                    // Parses yes/no-patterns.
            this.Next();
            Token yesPattern = this.ParseRegex();
            Token noPattern = null;
            if (yesPattern.type == Token.UNION) {
                if (yesPattern.Size() != 2)  throw Ex("parser.factor.6", this.offset);
                noPattern = yesPattern.GetChild(1);
                yesPattern = yesPattern.GetChild(0);
            }
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();
            return Token.CreateCondition(refno, condition, yesPattern, noPattern);
        }

        internal virtual Token ProcessModifiers()
        {
                                                    // this.offset points the next of '?'.
                                                    // modifiers ::= [imsw]* ('-' [imsw]*)? ':'
            int add = 0, mask = 0, ch = -1;
            while (this.offset < this.regexlen) {
                ch = this.regex[this.offset];
                int v = REUtil.GetOptionValue(ch);
                if (v == 0)  break;                 // '-' or ':'?
                add |= v;
                this.offset ++;
            }
            if (this.offset >= this.regexlen)  throw Ex("parser.factor.2", this.offset-1);
            if (ch == '-') {
                this.offset ++;
                while (this.offset < this.regexlen) {
                    ch = this.regex[this.offset];
                    int v = REUtil.GetOptionValue(ch);
                    if (v == 0)  break;             // ':'?
                    mask |= v;
                    this.offset ++;
                }
                if (this.offset >= this.regexlen)  throw Ex("parser.factor.2", this.offset-1);
            }
            Token tok;
            if (ch == ':') {
                this.offset ++;
                this.Next();
                tok = Token.CreateModifierGroup(this.ParseRegex(), add, mask);
                if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
                this.Next();
            } else if (ch == ')') {                 // such as (?-i)
                this.offset ++;
                this.Next();
                tok = Token.CreateModifierGroup(this.ParseRegex(), add, mask);
            } else
                throw Ex("parser.factor.3", this.offset);

            return tok;
        }

        internal virtual Token ProcessIndependent()
        {
            this.Next();
            Token tok = Token.CreateLook(Token.INDEPENDENT, this.ParseRegex());
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();                            // Skips ')'
            return tok;
        }

        internal virtual Token ProcessBacksolidus_c()
        {
            int ch2;                                // Must be in 0x0040-0x005f
            if (this.offset >= this.regexlen
                || ((ch2 = this.regex[this.offset++]) & 0xffe0) != 0x0040)
                throw Ex("parser.atom.1", this.offset-1);
            this.Next();
            return Token.CreateChar(ch2-0x40);
        }

        internal virtual Token ProcessBacksolidus_C()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal virtual Token ProcessBacksolidus_i()
        {
            Token tok = Token.CreateChar('i');
            this.Next();
            return tok;
        }

        internal virtual Token ProcessBacksolidus_I()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal virtual Token ProcessBacksolidus_g()
        {
            this.Next();
            return Token.GetGraphemePattern();
        }

        internal virtual Token ProcessBacksolidus_X()
        {
            this.Next();
            return Token.GetCombiningCharacterSequence();
        }

        internal virtual Token ProcessBackreference()
        {
            int refnum = this.chardata-'0';
            int finalRefnum = refnum;

            if (this.parennumber <= refnum)
                throw Ex("parser.parse.2", this.offset-2);

            while  (this.offset < this.regexlen) {
                int ch = this.regex[this.offset];
                if ('0' <= ch && ch <= '9') {
                    refnum = (refnum * 10) + (ch - '0');
                    if (refnum < this.parennumber) {
                        ++this.offset;
                        finalRefnum = refnum;
                        this.chardata = ch;
                    }
                    else {
                        break;
                    }
                }
                else {
                    break;
                }
            }

            Token tok = Token.CreateBackReference(finalRefnum);
            this.hasBackReferences = true;
            if (this.references == null)  this.references = new ArrayList();
            this.references.Add(new ReferencePosition(finalRefnum, this.offset-2));
            this.Next();
            return tok;
        }

        // ----------------------------------------------------------------
        /// <summary>
        /// factor ::= ('^' | '$' | '\A' | '\Z' | '\z' | '\b' | '\B' | '\<' | '\>'
        ///            | atom (('*' | '+' | '?' | minmax ) '?'? )?)
        ///            | '(?=' regex ')'  | '(?!' regex ')'  | '(?&lt;=' regex ')'  | '(?&lt;!' regex ')'
        ///            | '(?#' [^)]* ')'
        /// minmax ::= '{' min (',' max?)? '}'
        /// min ::= [0-9]+
        /// max ::= [0-9]+
        /// </summary>
        internal virtual Token ParseFactor()
        {
            int ch = this.Read();
            Token tok;
            switch (ch) {
              case T_CARET:         return this.ProcessCaret();
              case T_DOLLAR:        return this.ProcessDollar();
              case T_LOOKAHEAD:     return this.ProcessLookahead();
              case T_NEGATIVELOOKAHEAD: return this.ProcessNegativelookahead();
              case T_LOOKBEHIND:    return this.ProcessLookbehind();
              case T_NEGATIVELOOKBEHIND: return this.ProcessNegativelookbehind();

              case T_COMMENT:
                this.Next();
                return Token.CreateEmpty();

              case T_BACKSOLIDUS:
                switch (this.chardata) {
                  case 'A': return this.ProcessBacksolidus_A();
                  case 'Z': return this.ProcessBacksolidus_Z();
                  case 'z': return this.ProcessBacksolidus_z();
                  case 'b': return this.ProcessBacksolidus_b();
                  case 'B': return this.ProcessBacksolidus_B();
                  case '<': return this.ProcessBacksolidus_lt();
                  case '>': return this.ProcessBacksolidus_gt();
                }
                                                    // through down
                  break; // PORT: Java falls out of the switch
            }
            tok = this.ParseAtom();
            return this.ProcessQuantifier(tok);
        }

        internal virtual Token ProcessQuantifier(Token tok)
        {
            int ch = this.Read();
            switch (ch) {
              case T_STAR:  return this.ProcessStar(tok);
              case T_PLUS:  return this.ProcessPlus(tok);
              case T_QUESTION: return this.ProcessQuestion(tok);
              case T_CHAR:
                if (this.chardata == '{' && this.offset < this.regexlen) {

                    int off = this.offset;          // this.offset -> next of '{'
                    int min = 0, max = -1;

                    if ((ch = this.regex[off++]) >= '0' && ch <= '9') {

                        min = ch -'0';
                        while (off < this.regexlen
                               && (ch = this.regex[off++]) >= '0' && ch <= '9') {
                            min = min*10 +ch-'0';
                            if (min < 0)
                                throw Ex("parser.quantifier.5", this.offset);
                        }
                    }
                    else {
                        throw Ex("parser.quantifier.1", this.offset);
                    }

                    max = min;
                    if (ch == ',') {

                       if (off >= this.regexlen) {
                           throw Ex("parser.quantifier.3", this.offset);
                       }
                       else if ((ch = this.regex[off++]) >= '0' && ch <= '9') {

                            max = ch -'0';       // {min,max}
                            while (off < this.regexlen
                                   && (ch = this.regex[off++]) >= '0'
                                   && ch <= '9') {
                                max = max*10 +ch-'0';
                                if (max < 0)
                                    throw Ex("parser.quantifier.5", this.offset);
                            }

                            if (min > max)
                                throw Ex("parser.quantifier.4", this.offset);
                       }
                       else { // assume {min,}
                            max = -1;
                        }
                    }

                   if (ch != '}')
                       throw Ex("parser.quantifier.2", this.offset);

                   if (this.CheckQuestion(off)) {  // off -> next of '}'
                        tok = Token.CreateNGClosure(tok);
                        this.offset = off+1;
                    } else {
                        tok = Token.CreateClosure(tok);
                        this.offset = off;
                    }

                    tok.Min = min;
                    tok.Max = max;
                    //System.err.println("CLOSURE: "+min+", "+max);
                    this.Next();
                }
                  break; // PORT: Java falls out of the switch
            }
            return tok;
        }

        /// <summary>
        /// atom ::= char | '.' | char-class | '(' regex ')' | '(?:' regex ')' | '\' [0-9]
        ///          | '\w' | '\W' | '\d' | '\D' | '\s' | '\S' | category-block
        ///          | '(?>' regex ')'
        /// char ::= '\\' | '\' [efnrt] | bmp-code | character-1
        /// </summary>
        internal virtual Token ParseAtom()
        {
            int ch = this.Read();
            Token tok = null;
            switch (ch) {
              case T_LPAREN:        return this.ProcessParen();
              case T_LPAREN2:       return this.ProcessParen2(); // '(?:'
              case T_CONDITION:     return this.ProcessCondition(); // '(?('
              case T_MODIFIERS:     return this.ProcessModifiers(); // (?modifiers ... )
              case T_INDEPENDENT:   return this.ProcessIndependent();
              case T_DOT:
                this.Next();                    // Skips '.'
                tok = Token.token_dot;
                break;

                /**
                 * char-class ::= '[' ( '^'? range ','?)+ ']'
                 * range ::= '\d' | '\w' | '\s' | category-block | range-char
                 *           | range-char '-' range-char
                 * range-char ::= '\[' | '\]' | '\\' | '\' [,-efnrtv] | bmp-code | character-2
                 * bmp-char ::= '\' 'u' [0-9a-fA-F] [0-9a-fA-F] [0-9a-fA-F] [0-9a-fA-F]
                 */
              case T_LBRACKET:      return this.ParseCharacterClass(true);
              case T_SET_OPERATIONS: return this.ParseSetOperations();

              case T_BACKSOLIDUS:
                switch (this.chardata) {
                  case 'd':  case 'D':
                  case 'w':  case 'W':
                  case 's':  case 'S':
                    tok = this.GetTokenForShorthand(this.chardata);
                    this.Next();
                    return tok;

                  case 'e':  case 'f':  case 'n':  case 'r':
                  case 't':  case 'u':  case 'v':  case 'x':
                    {
                        int ch2 = this.DecodeEscaped();
                        if (ch2 < 0x10000) {
                            tok = Token.CreateChar(ch2);
                        } else {
                            tok = Token.CreateString(REUtil.DecomposeToSurrogates(ch2));
                        }
                    }
                    break;

                  case 'c': return this.ProcessBacksolidus_c();
                  case 'C': return this.ProcessBacksolidus_C();
                  case 'i': return this.ProcessBacksolidus_i();
                  case 'I': return this.ProcessBacksolidus_I();
                  case 'g': return this.ProcessBacksolidus_g();
                  case 'X': return this.ProcessBacksolidus_X();
                  case '1':  case '2':  case '3':  case '4':
                  case '5':  case '6':  case '7':  case '8':  case '9':
                    return this.ProcessBackreference();

                  case 'P':
                  case 'p':
                    int pstart = this.offset;
                    tok = ProcessBacksolidus_pP(this.chardata);
                    if (tok == null) {
                        if (this.IsSet(RegularExpression.ALLOW_UNRECOGNIZED_BLOCK_NAME)) {
                            tok = Token.token_all;
                        }
                        else {
                            throw this.Ex("parser.atom.5", pstart);
                        }
                    }
                    break;

                  default:
                    tok = Token.CreateChar(this.chardata);
                      break; // PORT: Java falls out of the switch
                }
                this.Next();
                break;

              case T_CHAR:
                if (this.chardata == ']' || this.chardata == '{' || this.chardata == '}')
                    throw this.Ex("parser.atom.4", this.offset-1);
                tok = Token.CreateChar(this.chardata);
                int high = this.chardata;
                this.Next();
                if (REUtil.IsHighSurrogate(high)
                    && this.Read() == T_CHAR && REUtil.IsLowSurrogate(this.chardata)) {
                    char[] sur = new char[2];
                    sur[0] = (char)high;
                    sur[1] = (char)this.chardata;
                    tok = Token.CreateParen(Token.CreateString(new string(sur)), 0);
                    this.Next();
                }
                break;

              default:
                throw this.Ex("parser.atom.4", this.offset-1);
            }
            return tok;
        }

        /// <param name="c">char data</param>
        /// <returns>a <see cref="RangeToken"/></returns>
        /// <exception cref="ParseException">if regex does not conform to the syntax</exception>
        protected internal virtual RangeToken ProcessBacksolidus_pP(int c)
        {

            this.Next();
            if (this.Read() != T_CHAR || this.chardata != '{')
                throw this.Ex("parser.atom.2", this.offset-1);

            // handle category escape
            bool positive = c == 'p';
            int namestart = this.offset;
            int nameend = this.regex.JavaIndexOf('}', namestart);

            if (nameend < 0)
                throw this.Ex("parser.atom.3", this.offset);

            string pname = this.regex.Substring(namestart, nameend - namestart);
            this.offset = nameend+1;

            return Token.GetRange(pname, positive, this.IsSet(RegularExpression.XMLSCHEMA_MODE));
        }

        internal virtual int ProcessCIinCharacterClass(RangeToken tok, int c)
        {
            return this.DecodeEscaped();
        }

        /// <summary>
        /// char-class ::= '[' ( '^'? range ','?)+ ']'
        /// range ::= '\d' | '\w' | '\s' | category-block | range-char
        ///           | range-char '-' range-char
        /// range-char ::= '\[' | '\]' | '\\' | '\' [,-efnrtv] | bmp-code | character-2
        /// bmp-code ::= '\' 'u' [0-9a-fA-F] [0-9a-fA-F] [0-9a-fA-F] [0-9a-fA-F]
        /// </summary>
        protected internal virtual RangeToken ParseCharacterClass(bool useNrange)
        {
            this.SetContext(S_INBRACKETS);
            this.Next();                            // '['
            bool nrange = false;
            RangeToken @base = null;
            RangeToken tok;
            if (this.Read() == T_CHAR && this.chardata == '^') {
                nrange = true;
                this.Next();                        // '^'
                if (useNrange) {
                    tok = Token.CreateNRange();
                } else {
                    @base = Token.CreateRange();
                    @base.AddRange(0, Token.UTF16_MAX);
                    tok = Token.CreateRange();
                }
            } else {
                tok = Token.CreateRange();
            }
            int type;
            bool firstloop = true;
            while ((type = this.Read()) != T_EOF) {
                if (type == T_CHAR && this.chardata == ']' && !firstloop)
                    break;
                int c = this.chardata;
                bool end = false;
                if (type == T_BACKSOLIDUS) {
                    switch (c) {
                      case 'd':  case 'D':
                      case 'w':  case 'W':
                      case 's':  case 'S':
                        tok.MergeRanges(this.GetTokenForShorthand(c));
                        end = true;
                        break;

                      case 'i':  case 'I':
                      case 'c':  case 'C':
                        c = this.ProcessCIinCharacterClass(tok, c);
                        if (c < 0)  end = true;
                        break;

                      case 'p':
                      case 'P':
                        int pstart = this.offset;
                        RangeToken tok2 = this.ProcessBacksolidus_pP(c);
                        if (tok2 == null) {
                            if (this.IsSet(RegularExpression.ALLOW_UNRECOGNIZED_BLOCK_NAME)) {
                                tok2 = Token.token_all;
                            }
                            else {
                                throw this.Ex("parser.atom.5", pstart);
                            }
                        }
                        tok.MergeRanges(tok2);
                        end = true;
                        break;

                      default:
                        c = this.DecodeEscaped();
                          break; // PORT: Java falls out of the switch
                    } // \ + c
                } // backsolidus
                                                    // POSIX Character class such as [:alnum:]
                else if (type == T_POSIX_CHARCLASS_START) {
                    int nameend = this.regex.JavaIndexOf(':', this.offset);
                    if (nameend < 0) throw this.Ex("parser.cc.1", this.offset);
                    bool positive = true;
                    if (this.regex[this.offset] == '^') {
                        this.offset ++;
                        positive = false;
                    }
                    string name = this.regex.Substring(this.offset, nameend - this.offset);
                    RangeToken range = Token.GetRange(name, positive,
                                                      this.IsSet(RegularExpression.XMLSCHEMA_MODE));
                    if (range == null)  throw this.Ex("parser.cc.3", this.offset);
                    tok.MergeRanges(range);
                    end = true;
                    if (nameend+1 >= this.regexlen || this.regex[nameend+1] != ']')
                        throw this.Ex("parser.cc.1", nameend);
                    this.offset = nameend+2;
                }
                else if (type == T_XMLSCHEMA_CC_SUBTRACTION && !firstloop) {
                    if (nrange) {
                        nrange = false;
                        if (useNrange) {
                            tok = (RangeToken) Token.ComplementRanges(tok);
                        }
                        else {
                            @base.SubtractRanges(tok);
                            tok = @base;
                        }
                    }
                    RangeToken range2 = this.ParseCharacterClass(false);
                    tok.SubtractRanges(range2);
                    if (this.Read() != T_CHAR || this.chardata != ']') {
                        throw this.Ex("parser.cc.5", this.offset);
                    }
                    break;                          // Exit this loop
                }
                this.Next();
                if (!end) {                         // if not shorthands...
                    if (this.Read() != T_CHAR || this.chardata != '-') { // Here is no '-'.
                        if (!this.IsSet(RegularExpression.IGNORE_CASE) || c > 0xffff) {
                            tok.AddRange(c, c);
                        }
                        else {
                            AddCaseInsensitiveChar(tok, c);
                        }
                    }
                    else if (type == T_XMLSCHEMA_CC_SUBTRACTION) {
                        throw this.Ex("parser.cc.8", this.offset-1);
                    }
                    else {
                        this.Next(); // Skips '-'
                        if ((type = this.Read()) == T_EOF)  throw this.Ex("parser.cc.2", this.offset);
                        if (type == T_CHAR && this.chardata == ']') {
                            if (!this.IsSet(RegularExpression.IGNORE_CASE) || c > 0xffff) {
                                tok.AddRange(c, c);
                            }
                            else {
                                AddCaseInsensitiveChar(tok, c);
                            }
                            tok.AddRange('-', '-');
                        } else {
                            int rangeend = this.chardata;
                            if (type == T_BACKSOLIDUS) {
                                rangeend = this.DecodeEscaped();
                            }
                            this.Next();
                            if (c > rangeend) {
                                throw this.Ex("parser.ope.3", this.offset-1);
                            }
                            if (!this.IsSet(RegularExpression.IGNORE_CASE) ||
                                    (c > 0xffff && rangeend > 0xffff)) {
                                tok.AddRange(c, rangeend);
                            }
                            else {
                                AddCaseInsensitiveCharRange(tok, c, rangeend);
                            }
                        }
                    }
                }
                if (this.IsSet(RegularExpression.SPECIAL_COMMA)
                    && this.Read() == T_CHAR && this.chardata == ',') {
                    this.Next();
                }
                firstloop = false;
            }
            if (this.Read() == T_EOF) {
                throw this.Ex("parser.cc.2", this.offset);
            }

            if (!useNrange && nrange) {
                @base.SubtractRanges(tok);
                tok = @base;
            }
            tok.SortRanges();
            tok.CompactRanges();
            this.SetContext(S_NORMAL);
            this.Next();                    // Skips ']'

            return tok;
        }

        /// <summary>'(?[' ... ']' (('-' | '+' | '&') '[' ... ']')? ')'</summary>
        protected internal virtual RangeToken ParseSetOperations()
        {
            RangeToken tok = this.ParseCharacterClass(false);
            int type;
            while ((type = this.Read()) != T_RPAREN) {
                int ch = this.chardata;
                if (type == T_CHAR && (ch == '-' || ch == '&')
                    || type == T_PLUS) {
                    this.Next();
                    if (this.Read() != T_LBRACKET) throw Ex("parser.ope.1", this.offset-1);
                    RangeToken t2 = this.ParseCharacterClass(false);
                    if (type == T_PLUS)
                        tok.MergeRanges(t2);
                    else if (ch == '-')
                        tok.SubtractRanges(t2);
                    else if (ch == '&')
                        tok.IntersectRanges(t2);
                    else
                        throw new Exception("ASSERT");
                } else {
                    throw Ex("parser.ope.2", this.offset-1);
                }
            }
            this.Next();
            return tok;
        }

        internal virtual Token GetTokenForShorthand(int ch)
        {
            Token tok;
            switch (ch) {
              case 'd':
                tok = this.IsSet(RegularExpression.USE_UNICODE_CATEGORY)
                    ? Token.GetRange("Nd", true) : Token.token_0to9;
                break;
              case 'D':
                tok = this.IsSet(RegularExpression.USE_UNICODE_CATEGORY)
                    ? Token.GetRange("Nd", false) : Token.token_not_0to9;
                break;
              case 'w':
                tok = this.IsSet(RegularExpression.USE_UNICODE_CATEGORY)
                    ? Token.GetRange("IsWord", true) : Token.token_wordchars;
                break;
              case 'W':
                tok = this.IsSet(RegularExpression.USE_UNICODE_CATEGORY)
                    ? Token.GetRange("IsWord", false) : Token.token_not_wordchars;
                break;
              case 's':
                tok = this.IsSet(RegularExpression.USE_UNICODE_CATEGORY)
                    ? Token.GetRange("IsSpace", true) : Token.token_spaces;
                break;
              case 'S':
                tok = this.IsSet(RegularExpression.USE_UNICODE_CATEGORY)
                    ? Token.GetRange("IsSpace", false) : Token.token_not_spaces;
                break;

              default:
                throw new Exception("Internal Error: shorthands: \\u"+JavaInteger.ToString(ch, 16));
            }
            return tok;
        }

        internal virtual int DecodeEscaped()
        {
            if (this.Read() != T_BACKSOLIDUS)  throw Ex("parser.next.1", this.offset-1);
            int c = this.chardata;
            switch (c) {
              case 'e':  c = 0x1b;  break; // ESCAPE U+001B
              case 'f':  c = '\f';  break; // FORM FEED U+000C
              case 'n':  c = '\n';  break; // LINE FEED U+000A
              case 'r':  c = '\r';  break; // CRRIAGE RETURN U+000D
              case 't':  c = '\t';  break; // HORIZONTAL TABULATION U+0009
              //case 'v':  c = 0x0b;  break; // VERTICAL TABULATION U+000B
              case 'x':
                this.Next();
                if (this.Read() != T_CHAR)  throw Ex("parser.descape.1", this.offset-1);
                if (this.chardata == '{') {
                    int v12 = 0;
                    int uv2 = 0;
                    do {
                        this.Next();
                        if (this.Read() != T_CHAR)  throw Ex("parser.descape.1", this.offset-1);
                        if ((v12 = HexChar(this.chardata)) < 0)
                            break;
                        if (uv2 > uv2*16) throw Ex("parser.descape.2", this.offset-1);
                        uv2 = uv2*16+v12;
                    } while (true);
                    if (this.chardata != '}')  throw Ex("parser.descape.3", this.offset-1);
                    if (uv2 > Token.UTF16_MAX)  throw Ex("parser.descape.4", this.offset-1);
                    c = uv2;
                } else {
                    int v11 = 0;
                    if (this.Read() != T_CHAR || (v11 = HexChar(this.chardata)) < 0)
                        throw Ex("parser.descape.1", this.offset-1);
                    int uv1 = v11;
                    this.Next();
                    if (this.Read() != T_CHAR || (v11 = HexChar(this.chardata)) < 0)
                        throw Ex("parser.descape.1", this.offset-1);
                    uv1 = uv1*16+v11;
                    c = uv1;
                }
                break;

              case 'u':
                int v1 = 0;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                int uv = v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                c = uv;
                break;

              case 'v':
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                this.Next();
                if (this.Read() != T_CHAR || (v1 = HexChar(this.chardata)) < 0)
                    throw Ex("parser.descape.1", this.offset-1);
                uv = uv*16+v1;
                if (uv > Token.UTF16_MAX)  throw Ex("parser.descappe.4", this.offset-1);
                c = uv;
                break;
              case 'A':
              case 'Z':
              case 'z':
                throw Ex("parser.descape.5", this.offset-2);
              default:
                  break; // PORT: Java falls out of the switch
            }
            return c;
        }

        private static int HexChar(int ch)
        {
            if (ch < '0')  return -1;
            if (ch > 'f')  return -1;
            if (ch <= '9')  return ch-'0';
            if (ch < 'A')  return -1;
            if (ch <= 'F')  return ch-'A'+10;
            if (ch < 'a')  return -1;
            return ch-'a'+10;
        }

        protected internal static void AddCaseInsensitiveChar(RangeToken tok, int c)
        {
            int[] caseMap = CaseInsensitiveMap.Get(c);
            tok.AddRange(c, c);

            if (caseMap != null) {
                for (int i=0; i<caseMap.Length; i+=2) {
                    tok.AddRange(caseMap[i], caseMap[i]);
                }
            }
        }

        protected internal static void AddCaseInsensitiveCharRange(RangeToken tok, int start, int end)
        {
            int[] caseMap;
            int r1, r2;
            if (start <= end) {
                r1 = start;
                r2 = end;
            } else {
                r1 = end;
                r2 = start;
            }

            tok.AddRange(r1, r2);
            for (int ch = r1;  ch <= r2;  ch++) {
                caseMap = CaseInsensitiveMap.Get(ch);
                if (caseMap != null) {
                    for (int i=0; i<caseMap.Length; i+=2) {
                        tok.AddRange(caseMap[i], caseMap[i]);
                    }
                }
            }
        }
    }
}
