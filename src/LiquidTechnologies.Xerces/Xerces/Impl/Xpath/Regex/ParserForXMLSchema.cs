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
// (org/apache/xerces/impl/xpath/regex/ParserForXMLSchema.java, commit 12a1d295).

using System;
using System.Globalization;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    /// <summary>A regular expression parser for the XML Schema.</summary>
    internal class ParserForXMLSchema : RegexParser
    {
        private RangeTokenMap xmlMap = null;

        private short xmlVersion = Constants.XML_VERSION_1_0;

        public ParserForXMLSchema()
        {
            //this.setLocale(Locale.getDefault());
        }

        public ParserForXMLSchema(CultureInfo locale) : base(locale)
        {
        }

        public ParserForXMLSchema(CultureInfo locale, short datatypeXMLVersion) : base(locale)
        {

            xmlVersion = datatypeXMLVersion;
        }

        internal override Token ProcessCaret()
        {
            this.Next();
            return Token.CreateChar('^');
        }

        internal override Token ProcessDollar()
        {
            this.Next();
            return Token.CreateChar('$');
        }

        internal override Token ProcessLookahead()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessNegativelookahead()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessLookbehind()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessNegativelookbehind()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_A()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_Z()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_z()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_b()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_B()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_lt()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_gt()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessStar(Token tok)
        {
            this.Next();
            return Token.CreateClosure(tok);
        }

        internal override Token ProcessPlus(Token tok)
        {
            // X+ -> XX*
            this.Next();
            return Token.CreateConcat(tok, Token.CreateClosure(tok));
        }

        internal override Token ProcessQuestion(Token tok)
        {
            // X? -> X|
            this.Next();
            Token par = Token.CreateUnion();
            par.AddChild(tok);
            par.AddChild(Token.CreateEmpty());
            return par;
        }

        internal override bool CheckQuestion(int off)
        {
            return false;
        }

        internal override Token ProcessParen()
        {
            this.Next();
            int p = this.OpenParen();
            return this.CloseParen(this.ParseRegex(), p);
        }

        protected internal override int OpenParen()
        {
            return 0;
        }

        protected internal override Token CloseParen(Token tok, int p)
        {
            Token result = Token.CreateParen(tok, 0);
            if (this.Read() != T_RPAREN)  throw Ex("parser.factor.1", this.offset-1);
            this.Next();                            // Skips ')'
            return result;
        }

        internal override Token ProcessParen2()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessCondition()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessModifiers()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessIndependent()
        {
            throw Ex("parser.process.1", this.offset);
        }

        internal override Token ProcessBacksolidus_c()
        {
            this.Next();
            return this.GetTokenForShorthand('c');
        }

        internal override Token ProcessBacksolidus_C()
        {
            this.Next();
            return this.GetTokenForShorthand('C');
        }

        internal override Token ProcessBacksolidus_i()
        {
            this.Next();
            return this.GetTokenForShorthand('i');
        }

        internal override Token ProcessBacksolidus_I()
        {
            this.Next();
            return this.GetTokenForShorthand('I');
        }

        internal override Token ProcessBacksolidus_g()
        {
            throw this.Ex("parser.process.1", this.offset-2);
        }

        internal override Token ProcessBacksolidus_X()
        {
            throw Ex("parser.process.1", this.offset-2);
        }

        internal override Token ProcessBackreference()
        {
            throw Ex("parser.process.1", this.offset-4);
        }

        internal override int ProcessCIinCharacterClass(RangeToken tok, int c)
        {
            tok.MergeRanges(this.GetTokenForShorthand(c));
            return -1;
        }

        /// <summary>
        /// Parses a character-class-expression, not a character-class-escape.
        ///
        /// <pre>
        /// c-c-expression   ::= '[' c-group ']'
        /// c-group          ::= positive-c-group | negative-c-group | c-c-subtraction
        /// positive-c-group ::= (c-range | c-c-escape)+
        /// negative-c-group ::= '^' positive-c-group
        /// c-c-subtraction  ::= (positive-c-group | negative-c-group) subtraction
        /// subtraction      ::= '-' c-c-expression
        /// c-range          ::= single-range | from-to-range
        /// single-range     ::= multi-c-escape | category-c-escape | block-c-escape | &lt;any XML char&gt;
        /// cc-normal-c      ::= &lt;any character except [, ], \&gt;
        /// from-to-range    ::= cc-normal-c '-' cc-normal-c
        /// </pre>
        /// </summary>
        /// <param name="useNrange">ignored</param>
        /// <returns>returns no NRANGE token</returns>
        /// <exception cref="ParseException">if regex does not conform to the syntax</exception>
        /// <seealso cref="Token.NRANGE"/>
        protected internal override RangeToken ParseCharacterClass(bool useNrange)
        {
            bool hyphen11 = IsSet(RegularExpression.HYPHEN_IN_SCHEMA_11);
            this.SetContext(S_INBRACKETS);
            this.Next();                            // '['
            bool nrange = false;
            bool wasDecoded = false;            // used to detect if the last - was escaped.
            RangeToken @base = null;
            RangeToken tok;
            if (this.Read() == T_CHAR && this.chardata == '^') {
                nrange = true;
                this.Next();                        // '^'
                @base = Token.CreateRange();
                @base.AddRange(0, Token.UTF16_MAX);
                tok = Token.CreateRange();
            } else {
                tok = Token.CreateRange();
            }
            int type;
            bool firstloop = true;
            while ((type = this.Read()) != T_EOF) { // Don't use 'continue' for this loop.

                wasDecoded = false;
                // single-range | from-to-range | subtraction
                if (type == T_CHAR && this.chardata == ']' && !firstloop) {
                    if (nrange) {
                        @base.SubtractRanges(tok);
                        tok = @base;
                    }
                    break;
                }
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

                     case '-':
                        c = this.DecodeEscaped();
                        wasDecoded = true;
                        break;

                      default:
                        c = this.DecodeEscaped();
                          break; // PORT: Java falls out of the switch
                    } // \ + c
                } // backsolidus
                else if (type == T_XMLSCHEMA_CC_SUBTRACTION && !firstloop) {
                                                    // Subraction
                    if (nrange) {
                        @base.SubtractRanges(tok);
                        tok = @base;
                    }
                    RangeToken range2 = this.ParseCharacterClass(false);
                    tok.SubtractRanges(range2);
                    if (this.Read() != T_CHAR || this.chardata != ']')
                        throw this.Ex("parser.cc.5", this.offset);
                    break;                          // Exit this loop
                }
                this.Next();
                if (!end) {                         // if not shorthands...
                    if (type == T_CHAR) {
                        if (c == '[')  throw this.Ex("parser.cc.6", this.offset-2);
                        if (c == ']')  throw this.Ex("parser.cc.7", this.offset-2);
                        if (!hyphen11 && c == '-' && this.chardata != ']' && !firstloop)  throw this.Ex("parser.cc.8", this.offset-2);  // if regex = '[-]' then invalid
                    }
                    if (this.Read() != T_CHAR || this.chardata != '-' || !hyphen11 && c == '-' && !wasDecoded && firstloop) { // Here is no '-'.
                        if (!this.IsSet(RegularExpression.IGNORE_CASE) || c > 0xffff) {
                            tok.AddRange(c, c);
                        }
                        else {
                            AddCaseInsensitiveChar(tok, c);
                        }
                    } else {                        // Found '-'
                                                    // Is this '-' is a from-to token??
                        this.Next(); // Skips '-'
                        if ((type = this.Read()) == T_EOF)  throw this.Ex("parser.cc.2", this.offset);
                                                    // c '-' ']' -> '-' is a single-range.
                        if(type == T_CHAR && this.chardata == ']' ||
                           hyphen11 && type == T_XMLSCHEMA_CC_SUBTRACTION) {                // if - is at the last position of the group
                            if (!this.IsSet(RegularExpression.IGNORE_CASE) || c > 0xffff) {
                                tok.AddRange(c, c);
                            }
                            else {
                                AddCaseInsensitiveChar(tok, c);
                            }
                            tok.AddRange('-', '-');
                        }
                        else if (type == T_XMLSCHEMA_CC_SUBTRACTION) {
                            throw this.Ex("parser.cc.8", this.offset-1);
                        } else {
                            if (hyphen11 && c == '-' && !wasDecoded) {
                                throw this.Ex("parser.cc.4", this.offset-2);
                            }

                            int rangeend = this.chardata;
                            if (type == T_CHAR) {
                                if (rangeend == '[')  throw this.Ex("parser.cc.6", this.offset-1);
                                if (rangeend == ']')  throw this.Ex("parser.cc.7", this.offset-1);
                                if (rangeend == '-')  throw this.Ex("parser.cc.8", this.offset-2);
                            }
                            else if (type == T_BACKSOLIDUS)
                                rangeend = this.DecodeEscaped();
                            this.Next();

                            if (c > rangeend)  throw this.Ex("parser.ope.3", this.offset-1);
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
                firstloop = false;
            }
            if (this.Read() == T_EOF)
                throw this.Ex("parser.cc.2", this.offset);
            tok.SortRanges();
            tok.CompactRanges();
            //tok.dumpRanges();
            this.SetContext(S_NORMAL);
            this.Next();                    // Skips ']'

            return tok;
        }

        protected internal override RangeToken ParseSetOperations()
        {
            throw this.Ex("parser.process.1", this.offset);
        }

        internal override Token GetTokenForShorthand(int ch)
        {
            if (xmlMap == null) {
                xmlMap = RangeTokenMapFactory.GetXMLTokenMap(xmlVersion);
            }
            switch (ch) {
              case 'd':
                return xmlMap.Get("xml:isDigit", true);
              case 'D':
                return xmlMap.Get("xml:isDigit", false);
              case 'w':
                return xmlMap.Get("xml:isWord", true);
              case 'W':
                return xmlMap.Get("xml:isWord", false);
              case 's':
                return xmlMap.Get("xml:isSpace", true);
              case 'S':
                return xmlMap.Get("xml:isSpace", false);
              case 'c':
                return xmlMap.Get("xml:isNameChar", true);
              case 'C':
                return xmlMap.Get("xml:isNameChar", false);
              case 'i':
                return xmlMap.Get("xml:isInitialNameChar", true);
              case 'I':
                return xmlMap.Get("xml:isInitialNameChar", false);
              default:
                throw new Exception("Internal Error: shorthands: \\u"+JavaInteger.ToString(ch, 16));
            }
        }

        internal override int DecodeEscaped()
        {
            if (this.Read() != T_BACKSOLIDUS)  throw Ex("parser.next.1", this.offset-1);
            int c = this.chardata;
            switch (c) {
              case 'n':  c = '\n';  break; // LINE FEED U+000A
              case 'r':  c = '\r';  break; // CRRIAGE RETURN U+000D
              case 't':  c = '\t';  break; // HORIZONTAL TABULATION U+0009
              case '\\':
              case '|':
              case '.':
              case '^':
              case '-':
              case '?':
              case '*':
              case '+':
              case '{':
              case '}':
              case '(':
              case ')':
              case '[':
              case ']':
                break; // return actucal char
              default:
                throw Ex("parser.process.1", this.offset-2);
            }
            return c;
        }
    }
}
