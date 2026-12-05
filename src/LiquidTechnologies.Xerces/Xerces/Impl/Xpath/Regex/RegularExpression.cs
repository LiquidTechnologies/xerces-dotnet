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
// (org/apache/xerces/impl/xpath/regex/RegularExpression.java, commit d1046958).

using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    /// <summary>
    /// A regular expression matching engine using Non-deterministic Finite Automaton (NFA).
    /// This engine does not conform to the POSIX regular expression.
    ///
    /// <h2>How to use</h2>
    ///
    /// <dl>
    ///   <dt>A. Standard way
    ///   <dd>
    /// <pre>
    /// {@code
    /// RegularExpression re = new RegularExpression(regex);
    /// if (re.matches(text)) { ... }
    /// }
    /// </pre>
    ///
    ///   <dt>B. Capturing groups
    ///   <dd>
    /// <pre>
    /// {@code
    /// RegularExpression re = new RegularExpression(regex);
    /// Match match = new Match();
    /// if (re.matches(text, match)) {
    ///     ... // You can refer captured texts with methods of the <c>Match</c> class.
    /// }
    /// }
    /// </pre>
    ///
    /// </dl>
    ///
    /// <h3>Case-insensitive matching</h3>
    /// <pre>
    /// {@code
    /// RegularExpression re = new RegularExpression(<var>regex</var>, "i");
    /// if (re.matches(text) >= 0) { ...}
    /// }
    /// </pre>
    ///
    /// <h3>Options</h3>
    /// You can specify options to <see cref="RegularExpression(String,">String)</see> or <see cref="SetPattern(String,">String)</see>.
    /// This <c>options</c> parameter consists of the following characters:
    /// <ul>
    ///   <li><c>i</c> : This option indicates case-insensitive matching.</li>
    ///   <li><c>m</c> : <c>^</c> and <c>$</c> consider the EOL characters within the text.</li>
    ///   <li><c>s</c> : <c>.</c> matches any one character.</li>
    ///   <li><c>u</c> : Redefines <c>\d \D \w \W \s \S \b \B \&lt; \></c> as being Unicode.</li>
    ///   <li><c>w</c> : With this option, <c>\b \B \&lt; \></c> are processed with the method of 'Unicode Regular Expression Guidelines' Revision 4. When "w" and "u" are specified at the same time, <c>\b \B \&lt; \></c> are processed for the "w" option.</li>
    ///   <li><c>,</c> : The parser treats a comma in a character class as a range separator.
    ///   <ul>
    ///       <li><c>[a,b]</c> matches <c>a</c> or <c>,</c> or <c>b</c> without this option.</li>
    ///       <li><c>[a,b]</c> matches <c>a</c> or <c>b</c> with this option.</li>
    ///   </ul>
    ///   </li>
    ///   <li><c>X</c> : With this option, the engine conforms to <a href="https://www.w3.org/TR/2000/WD-xmlschema-2-20000407/#regexs">XML Schema: Regular Expression</a>. The <c>match()</c> method does not do substring matching but entire string matching.</li>
    /// </ul>
    ///
    /// <h2>Syntax</h2>
    ///
    /// <h3>Differences from Perl 5 regular expression</h3>
    /// <ul>
    ///  <li>There is 6-digit hexadecimal character representation (<c>\vHHHHHH</c>).
    ///  <li>Supports subtraction, union, and intersection operations for character classes.
    ///  <li>Not supported:
    ///  <ul>
    ///    <li><c>\ooo</c> (Octal character representations)</li>
    ///    <li><c>\G</c>, <c>\C</c>, <c>\lc</c></li>
    ///    <li><c>\u005cuc</c>, <c>\L</c>, <c>\U</c></li>
    ///    <li><c>\E</c>, <c>\Q</c>, <c>\N{name}</c></li>
    ///    <li><c>(?{code})</c>, <c>(??{code})</c></li>
    ///  </ul>
    /// </ul>
    ///
    /// Meta characters are <c>. * + ? { [ ( ) | \ ^ $</c>.
    /// <ul>
    ///   <li>Character
    ///     <dl>
    ///       <dt class="REGEX"><c>.</c> (A period)
    ///       <dd>Matches any one character except the following characters.
    ///       <dd>LINE FEED (U+000A), CARRIAGE RETURN (U+000D), PARAGRAPH SEPARATOR (U+2029), LINE SEPARATOR (U+2028)
    ///       <dd>This expression matches one code point in Unicode. It can match a pair of surrogates.
    ///       <dd>When <a href="#S_OPTION">the "s" option</a> is specified,
    ///           it matches any character including the above four characters.
    ///
    ///       <dt class="REGEX"><c>\e \f \n \r \t</c>
    ///       <dd>Matches ESCAPE (U+001B), FORM FEED (U+000C), LINE FEED (U+000A),
    ///           CARRIAGE RETURN (U+000D), HORIZONTAL TABULATION (U+0009)
    ///
    ///       <dt class="REGEX"><c>\cC</c>
    ///       <dd>Matches a control character.
    ///           The <var>C</var> must be one of '<c>@</c>', '<c>A</c>'-'<c>Z</c>',
    ///           '<c>[</c>', '<c>\</c>', '<c>]</c>', '<c>^</c>', '<c>_</c>'.
    ///           It matches a control character of which the character code is less than the character code of
    ///           the <var>C</var> by 0x0040.
    ///       <dd class="REGEX">For example, a <c>\cJ</c> matches a LINE FEED (U+000A),
    ///           and a <c>\c[</c> matches an ESCAPE (U+001B).
    ///
    ///       <dt class="REGEX">a non-meta character
    ///       <dd>Matches the character.
    ///
    ///       <dt class="REGEX"><c>\</c> + a meta character
    ///       <dd>Matches the meta character.
    ///
    ///       <dt class="REGEX"><c>\xHH</c> <c>\x{HHHH}</c>
    ///       <dd>Matches a character of which code point is <var>HH</var> (Hexadecimal) in Unicode. You can write
    ///           just 2 digits for <c>\xHH</c>, and variable length digits for <c>\x{HHHH}</c>.
    ///
    ///       <dt><c>\vHHHHHH</c>
    ///       <dd>Matches a character of which code point is <var>HHHHHH</var> (Hexadecimal) in Unicode.
    ///
    ///       <dt class="REGEX"><c>\g</c>
    ///       <dd>Matches a grapheme.
    ///       <dd class="REGEX">It is equivalent to <c>(?[\p{ASSIGNED}]-[\p{M}\p{C}])?(?:\p{M}|[\x{094D}\x{09CD}\x{0A4D}\x{0ACD}\x{0B3D}\x{0BCD}\x{0C4D}\x{0CCD}\x{0D4D}\x{0E3A}\x{0F84}]\p{L}|[\x{1160}-\x{11A7}]|[\x{11A8}-\x{11FF}]|[\x{FF9E}\x{FF9F}])*</c>
    ///
    ///       <dt class="REGEX"><c>\X</c>
    ///       <dd class="REGEX">Matches a combining character sequence. It is equivalent to <c>(?:\PM\pM*)</c>
    ///     </dl>
    ///   </li>
    ///
    ///   <li>Character class
    ///     <dl>
    /// + *      <dt class="REGEX">[<var>R<sub>1</sub></var><var>R<sub>2</sub></var><var>...</var><var>R<sub>n</sub></var>] (without a <see cref="SPECIAL_COMMA"/> option)</dt>
    /// + *      <dt class="REGEX">[<var>R<sub>1</sub></var>,<var>R<sub>2</sub></var>,<var>...</var>,<var>R<sub>n</sub></var>] (with a <see cref="SPECIAL_COMMA"/> option)</dt>
    ///       <dd>Positive character class.  It matches a character in ranges.
    ///       <dd><var>R<sub>n</sub></var>:
    ///       <ul>
    ///         <li class="REGEX">A character (including <c>\e \f \n \r \t \xHH \x{HHHH} \vHHHHHH</c>)
    ///             This range matches the character.
    ///         </li>
    ///         <li class="REGEX"><var>C<sub>1</sub></var>-<var>C<sub>2</sub></var>
    ///             This range matches a character which has a code point that is >= <var>C1</var>'s code point and &lt;= <var>C2</var>'s code point.
    ///         </li>
    /// + *        <li class="REGEX">A POSIX character class: <c>[:alpha:] [:alnum:] [:ascii:] [:cntrl:] [:digit:] [:graph:] [:lower:] [:print:] [:punct:] [:space:] [:upper:] [:xdigit:]</c>,
    /// + *             and negative POSIX character classes in Perl like <c>[:^alpha:]</c></li>
    ///         <li class="REGEX"><c>\d \D \s \S \w \W \p{name} \P{name}</c>
    ///             These expressions specify the same ranges as the following expressions.
    ///         </li>
    ///       </ul>
    ///       Enumerated ranges are merged (union operation). <c>[a-ec-z]</c> is equivalent to <c>[a-z]</c>
    ///       </dd>
    ///
    ///       <dt class="REGEX">[^<var>R<sub>1</sub></var><var>R<sub>2</sub></var><var>...</var><var>R<sub>n</sub></var>] (without a <see cref="SPECIAL_COMMA"/> option)</dt>
    ///       <dt class="REGEX">[^<var>R<sub>1</sub></var>,<var>R<sub>2</sub></var>,<var>...</var>,<var>R<sub>n</sub></var>] (with a <see cref="SPECIAL_COMMA"/> option)</dt>
    ///       <dd>Negative character class. It matches a character not in ranges.</dd>
    ///
    ///       <dt class="REGEX"><c>(?[ranges]op[ranges]op[ranges] ... )</c>
    ///       (where <var>op</var> is <c>-</c>, <c>+</c> or <c>&amp;</c>.)
    ///       </dt>
    ///       <dd>Subtraction or union or intersection for character classes.
    ///       For example, <c>(?[A-Z]-[CF])</c> is equivalent to <c>[A-BD-EG-Z]</c>, and <c>(?[0x00-0x7f]-[K]&amp;[\p{Lu}])</c> is equivalent to <c>[A-JL-Z]</c>.
    ///       The result of this operation is a <u>positive character class</u>
    ///           even if an expression includes any negative character classes.
    ///           You have to take care of this in case-insensitive matching.
    ///           For instance, <c>(?[^b])</c> is equivalent to <c>[\x00-ac-\x{10ffff}]</c>,
    ///           which is equivalent to <c>[^b]</c> in case-sensitive matching.
    ///           But, in case-insensitive matching, <c>(?[^b])</c> matches any character because
    ///           it includes '<c>B</c>' and '<c>B</c>' matches '<c>b</c>'
    ///           though <c>[^b]</c> is processed as <c>[^Bb]</c>.
    ///       </dd>
    ///
    ///       <dt class="REGEX">[<var>R<sub>1</sub></var><var>R<sub>2</sub></var><var>...</var>-[<var>R<sub>n</sub></var><var>R<sub>n+1</sub>...</var>]] (with an <c>X</c> option; <see cref="XMLSCHEMA_MODE"/>)</dt>
    ///       <dd>Character class subtraction for the XML Schema.
    ///           You can use this syntax when you specify an <c>X</c> option (<see cref="XMLSCHEMA_MODE"/>).
    ///       </dd>
    ///
    ///       <dt class="REGEX"><c>\d</c></dt>
    ///       <dd class="REGEX">Equivalent to <c>[0-9]</c>.
    ///       When a <c>u</c> (<see cref="USE_UNICODE_CATEGORY"/>) option is set, it is equivalent to
    ///           <c>\p{Nd}</c>.
    ///       </dd>
    ///
    ///       <dt class="REGEX"><c>\D</c></dt>
    ///       <dd class="REGEX">Equivalent to <c>[^0-9]</c>
    ///       When a <c>u</c> (<see cref="USE_UNICODE_CATEGORY"/>) option is set, it is equivalent to
    ///           <c>\P{Nd}</c>.
    ///       </dd>
    ///
    ///       <dt class="REGEX"><c>\s</c></dt>
    ///       <dd class="REGEX">Equivalent to <c>[ \f\n\r\t]</c>
    ///       <dd>When a <c>u</c> (<see cref="USE_UNICODE_CATEGORY"/>) option is set, it is equivalent to
    ///           <c>[ \f\n\r\t\p{Z}]</c>.
    ///
    ///       <dt class="REGEX"><c>\S</c></dt>
    ///       <dd class="REGEX">Equivalent to <c>[^ \f\n\r\t]</c>
    ///       When a <c>u</c> (<see cref="USE_UNICODE_CATEGORY"/>) option is set, it is equivalent to
    ///           <c>[^ \f\n\r\t\p{Z}]</c>.
    ///       </dd>
    ///
    ///       <dt class="REGEX"><c>\w</c></dt>
    ///       <dd class="REGEX">Equivalent to <c>[a-zA-Z0-9_]</c>
    ///       When a <c>u</c> (<see cref="USE_UNICODE_CATEGORY"/>) option is set, it is equivalent to
    ///           <c>[\p{Lu}\p{Ll}\p{Lo}\p{Nd}_]</c>.
    ///       </dd>
    ///
    ///       <dt class="REGEX"><c>\W</c></dt>
    ///       <dd class="REGEX">Equivalent to <c>[^a-zA-Z0-9_]</c>
    ///       When a <c>u</c> (<see cref="USE_UNICODE_CATEGORY"/>) option is set, it is equivalent to
    ///           <c>[^\p{Lu}\p{Ll}\p{Lo}\p{Nd}_]</c>.
    ///       </dd>
    ///
    ///       <dt class="REGEX"><c>\p{name}</c></dt>
    ///       <dd>Matches one character in the specified General Category (the second field in <a href="ftp://ftp.unicode.org/Public/UNIDATA/UnicodeData.txt">UnicodeData.txt</a>) or the specified <a href="ftp://ftp.unicode.org/Public/UNIDATA/Blocks.txt">Block</a>.</dd>
    ///       <dd>The following names are available:
    ///       <dl>
    ///         <dt>Unicode General Categories:</dt>
    ///         <dd><c>L, M, N, Z, C, P, S, Lu, Ll, Lt, Lm, Lo, Mn, Me, Mc, Nd, Nl, No, Zs, Zl, Zp, Cc, Cf, Cn,
    ///         Co, Cs, Pd, Ps, Pe, Pc, Po, Sm, Sc, Sk, So</c>
    ///         </dd>
    ///         <dd>(Currently the Cn category includes U+10000-U+10FFFF characters)</dd>
    ///         <dt>Unicode Blocks:</dt>
    ///         <dd>
    ///       Basic Latin, Latin-1 Supplement, Latin Extended-A, Latin Extended-B,
    ///       IPA Extensions, Spacing Modifier Letters, Combining Diacritical Marks, Greek,
    ///       Cyrillic, Armenian, Hebrew, Arabic, Devanagari, Bengali, Gurmukhi, Gujarati,
    ///       Oriya, Tamil, Telugu, Kannada, Malayalam, Thai, Lao, Tibetan, Georgian,
    ///       Hangul Jamo, Latin Extended Additional, Greek Extended, General Punctuation,
    ///       Superscripts and Subscripts, Currency Symbols, Combining Marks for Symbols,
    ///       Letterlike Symbols, Number Forms, Arrows, Mathematical Operators,
    ///       Miscellaneous Technical, Control Pictures, Optical Character Recognition,
    ///       Enclosed Alphanumerics, Box Drawing, Block Elements, Geometric Shapes,
    ///       Miscellaneous Symbols, Dingbats, CJK Symbols and Punctuation, Hiragana,
    ///       Katakana, Bopomofo, Hangul Compatibility Jamo, Kanbun,
    ///       Enclosed CJK Letters and Months, CJK Compatibility, CJK Unified Ideographs,
    ///       Hangul Syllables, High Surrogates, High Private Use Surrogates, Low Surrogates,
    ///       Private Use, CJK Compatibility Ideographs, Alphabetic Presentation Forms,
    ///       Arabic Presentation Forms-A, Combining Half Marks, CJK Compatibility Forms,
    ///       Small Form Variants, Arabic Presentation Forms-B, Specials,
    ///       Halfwidth and Fullwidth Forms
    ///         </dd>
    ///         <dt>Others:</dt>
    ///         <dd><c>ALL</c> (Equivalent to <c>[\u0000-\v10FFFF]</c>)</dd>
    ///         <dd><c>ASSIGNED</c> (<c>\p{ASSIGNED}</c> is equivalent to <c>\P{Cn}</c>)</dd>
    ///         <dd><c>UNASSIGNED</c> (<c>\p{UNASSIGNED}</c> is equivalent to <c>\p{Cn}</c>)</dd>
    ///       </dl>
    ///
    ///       <dt class="REGEX"><c>\P{name}</c></dt>
    ///       <dd>Matches one character not in the specified General Category or the specified Block.</dd>
    ///     </dl>
    ///   </li>
    ///
    ///   <li>Selection and Quantifier
    ///     <ul>
    ///       <li><c>X | Y</c> matches either X or Y</li>
    ///       <li><c>X*</c> matches 0 or more of X</li>
    ///       <li><c>X+</c> matches 0 or more of X</li>
    ///       <li><c>X?</c> matches 0 or one of X</li>
    ///       <li><c>X{number}</c> matches <i>number</i> or more of X</li>
    ///       <li><c>X{min,}</c> matches <i>min</i> or more of X</li>
    ///       <li><c>X{min,max}</c> matches between <i>min</i> and <i>max</i> of X</li>
    ///       <li>Non-greedy equivalent of above
    ///         <ul>
    ///           <li><c>X*?</c> non-greedy</li>
    ///           <li><c>X+?</c> non-greedy</li>
    ///           <li><c>X??</c> non-greedy</li>
    ///           <li><c>X{min,}?</c></li>
    ///           <li><c>X{min,max}?</c></li>
    ///         </ul>
    ///       </li>
    ///     </ul>
    ///   </li>
    ///
    ///   <li>Grouping, Capturing, and Back-reference
    ///     <ul>
    ///       <li><c>(?:X)</c> Grouping. <c>foo+</c> matches <c>foo</c> or <c>foooo</c>.
    ///       If you want it matches <c>foofoo</c> or <c>foofoofoo</c>, you have to write <c>(?:foo)+</c>.
    ///       </li>
    ///       <li><c>(X)</c> Grouping with capturing.
    ///       It makes a capturing group know where in target text a group matched with methods of a <c>Match</c> instance after <see cref="Matches(String,">Match)</see>.
    ///       The 0th group means whole of this regular expression.
    ///       The <i>N</i>th group is the inside of the <i>N</i>th left parenthesis.
    ///       For instance, with a regular expression of <c> *([^&lt;:]*) +&lt;([^&gt;]*)&gt; *</c> and target text of
    ///       <pre>From: TAMURA Kent &lt;kent@trl.ibm.co.jp&gt;</pre>
    ///       The result should be as followed:
    ///       <ul>
    ///         <li><c>Match.getCapturedText(0)</c> : "<c> TAMURA Kent &lt;kent@trl.ibm.co.jp&gt;</c>"</li>
    ///         <li><c>Match.getCapturedText(1)</c> : "<c>TAMURA Kent</c>"</li>
    ///         <li><c>Match.getCapturedText(2)</c> : "<c>kent@trl.ibm.co.jp</c>"</li>
    ///       </ul>
    ///       </li>
    ///       <li><c>\1 \2 \3 \4 \5 \6 \7 \8 \9</c></li>
    ///       <li><c>(?>X)</c> Independent expression group. ................</li>
    ///       <li><c>(?options:X)</c> or <c>(?options-options2:X)</c> The <i>options</i> or the <i>options2</i>
    ///       consists of 'i' 'm' 's' 'w'. Note that it can not contain 'u'.</li>
    ///       <li><c>(?options)</c> or <c>(?options-options2)</c> These expressions must be at the beginning of a group.</li>
    ///     </ul>
    ///   </li>
    ///
    ///   <li>Anchor
    ///     <dl>
    ///       <dt class="REGEX"><c>\A</c>
    ///       <dd>Matches the beginning of the text.
    ///
    ///       <dt class="REGEX"><c>\Z</c>
    ///       <dd>Matches the end of the text, or before an EOL character at the end of the text,
    ///           or CARRIAGE RETURN + LINE FEED at the end of the text.
    ///
    ///       <dt class="REGEX"><c>\z</c>
    ///       <dd>Matches the end of the text.
    ///
    ///       <dt class="REGEX"><c>^</c>
    ///       <dd>Matches the beginning of the text.  It is equivalent to <c>\A</c>.
    ///       <dd>When the <c>m</c> (<see cref="MULTIPLE_LINES"/>) option is set,
    ///           it matches the beginning of the text, or after one of EOL characters (
    ///           LINE FEED (U+000A), CARRIAGE RETURN (U+000D), LINE SEPARATOR (U+2028),
    ///           PARAGRAPH SEPARATOR (U+2029).)
    ///
    ///       <dt class="REGEX"><c>$</c>
    ///       <dd>Matches the end of the text, or before an EOL character at the end of the text,
    ///           or CARRIAGE RETURN + LINE FEED at the end of the text.
    ///       <dd>When the <c>m</c> (<see cref="MULTIPLE_LINES"/>) option is set,
    ///           it matches the end of the text, or before an EOL character.
    ///
    ///       <dt class="REGEX"><c>\b</c>
    ///       <dd>Matches word boundary. (See <see cref="UNICODE_WORD_BOUNDARY"/>)
    ///
    ///       <dt class="REGEX"><c>\B</c>
    ///       <dd>Matches non word boundary. (See <see cref="UNICODE_WORD_BOUNDARY"/>)
    ///
    ///       <dt class="REGEX"><c>\&lt;</c>
    ///       <dd>Matches the beginning of a word. (See <see cref="UNICODE_WORD_BOUNDARY"/>)
    ///
    ///       <dt class="REGEX"><c>\&gt;</c>
    ///       <dd>Matches the end of a word. (See <see cref="UNICODE_WORD_BOUNDARY"/>)
    ///     </dl>
    ///   </li>
    ///   <li>Lookahead and lookbehind
    ///     <dl>
    ///       <dt class="REGEX"><c>(?=X)</c>
    ///       <dd>Lookahead.
    ///
    ///       <dt class="REGEX"><c>(?!X)</c>
    ///       <dd>Negative lookahead.
    ///
    ///       <dt class="REGEX"><c>(?&lt;=X)</c>
    ///       <dd>Lookbehind.
    ///       <dd>(Note for text capturing......)
    ///
    ///       <dt class="REGEX"><c>(?&lt;!X)</c>
    ///       <dd>Negative lookbehind.
    ///     </dl>
    ///   </li>
    ///
    ///   <li>Misc.
    ///     <dl>
    ///       <dt class="REGEX"><c>(?(condition)yes-pattern|no-pattern)</c>,
    ///       <dt class="REGEX"><c>(?(condition)yes-pattern)</c>
    ///       <dd>......
    ///       <dt class="REGEX"><c>(?#comment)</c> Comment
    ///       <dd>A comment string consists of characters except '<c>)</c>'.
    ///           You can not write comments in character classes and before quantifiers.
    ///     </dl>
    ///   </li>
    /// </ul>
    ///
    /// <h2>BNF grammar for the regular expression</h2>
    /// <pre>
    /// regex ::= ('(?' options ')')? term ('|' term)*
    /// term ::= factor+
    /// factor ::= anchors | atom (('*' | '+' | '?' | minmax ) '?'? )? | '(?#' [^)]* ')'
    /// minmax ::= '{' ([0-9]+ | [0-9]+ ',' | ',' [0-9]+ | [0-9]+ ',' [0-9]+) '}'
    /// atom ::= char | '.' | char-class | '(' regex ')' | '(?:' regex ')' | '\' [0-9]
    ///          | '\w' | '\W' | '\d' | '\D' | '\s' | '\S' | category-block | '\X'
    ///          | '(?>' regex ')' | '(?' options ':' regex ')'
    ///          | '(?' ('(' [0-9] ')' | '(' anchors ')' | looks) term ('|' term)? ')'
    /// options ::= [imsw]* ('-' [imsw]+)?
    /// anchors ::= '^' | '$' | '\A' | '\Z' | '\z' | '\b' | '\B' | '\&lt;' | '\>'
    /// looks ::= '(?=' regex ')'  | '(?!' regex ')' | '(?&lt;=' regex ')' | '(?&lt;!' regex ')'
    /// char ::= '\\' | '\' [efnrtv] | '\c' [@-_] | code-point | character-1
    /// category-block ::= '\' [pP] category-symbol-1
    ///                    | ('\p{' | '\P{') (category-symbol | block-name | other-properties) '}'
    /// category-symbol-1 ::= 'L' | 'M' | 'N' | 'Z' | 'C' | 'P' | 'S'
    /// category-symbol ::= category-symbol-1 | 'Lu' | 'Ll' | 'Lt' | 'Lm' | Lo'
    ///                     | 'Mn' | 'Me' | 'Mc' | 'Nd' | 'Nl' | 'No'
    ///                     | 'Zs' | 'Zl' | 'Zp' | 'Cc' | 'Cf' | 'Cn' | 'Co' | 'Cs'
    ///                     | 'Pd' | 'Ps' | 'Pe' | 'Pc' | 'Po'
    ///                     | 'Sm' | 'Sc' | 'Sk' | 'So'
    /// block-name ::= (See above)
    /// other-properties ::= 'ALL' | 'ASSIGNED' | 'UNASSIGNED'
    /// character-1 ::= (any character except meta-characters)
    ///
    /// char-class ::= '[' ranges ']' | '(?[' ranges ']' ([-+&amp;] '[' ranges ']')? ')'
    /// ranges ::= '^'? (range <a href="#COMMA_OPTION">','?</a>)+
    /// range ::= '\d' | '\w' | '\s' | '\D' | '\W' | '\S' | category-block
    ///           | range-char | range-char '-' range-char
    /// range-char ::= '\[' | '\]' | '\\' | '\' [,-efnrtv] | code-point | character-2
    /// code-point ::= '\x' hex-char hex-char
    ///                | '\x{' hex-char+ '}'
    ///                | '\v' hex-char hex-char hex-char hex-char hex-char hex-char
    /// hex-char ::= [0-9a-fA-F]
    /// character-2 ::= (any character except \[]-,)
    /// </pre>
    ///
    /// <h2>Reference</h2>
    /// <a href="http://www.unicode.org/unicode/reports/tr18/">Unicode Regular Expression Guidelines</a>
    /// </summary>
    [Serializable]
    public class RegularExpression
    {
        internal static readonly bool DEBUG = false;

        /// <summary>Compiles a token tree into an operation flow.</summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private void Compile(Token tok)
        {
            if (this.operations != null)
                return;
            this.numberOfClosures = 0;
            this.operations = this.Compile(tok, null, false);
        }

        /// <summary>Converts a token to an operation.</summary>
        private Op Compile(Token tok, Op next, bool reverse)
        {
            Op ret;
            switch (tok.type) {
            case Token.DOT:
                ret = Op.CreateDot();
                ret.next = next;
                break;

            case Token.CHAR:
                ret = Op.CreateChar(tok.Char);
                ret.next = next;
                break;

            case Token.ANCHOR:
                ret = Op.CreateAnchor(tok.Char);
                ret.next = next;
                break;

            case Token.RANGE:
            case Token.NRANGE:
                ret = Op.CreateRange(tok);
                ret.next = next;
                break;

            case Token.CONCAT:
                ret = next;
                if (!reverse) {
                    for (int i = tok.Size()-1;  i >= 0;  i --) {
                        ret = Compile(tok.GetChild(i), ret, false);
                    }
                } else {
                    for (int i = 0;  i < tok.Size();  i ++) {
                        ret = Compile(tok.GetChild(i), ret, true);
                    }
                }
                break;

            case Token.UNION:
                Op.UnionOp uni = Op.CreateUnion(tok.Size());
                for (int i = 0;  i < tok.Size();  i ++) {
                    uni.AddElement(Compile(tok.GetChild(i), next, reverse));
                }
                ret = uni;                          // ret.next is null.
                break;

            case Token.CLOSURE:
            case Token.NONGREEDYCLOSURE:
                Token child = tok.GetChild(0);
                int min = tok.Min;
                int max = tok.Max;
                if (min >= 0 && min == max) { // {n}
                    ret = next;
                    for (int i = 0; i < min;  i ++) {
                        ret = Compile(child, ret, reverse);
                    }
                    break;
                }
                if (min > 0 && max > 0)
                    max -= min;
                if (max > 0) {
                    // X{2,6} -> XX(X(X(XX?)?)?)?
                    ret = next;
                    for (int i = 0;  i < max;  i ++) {
                        Op.ChildOp q = Op.CreateQuestion(tok.type == Token.NONGREEDYCLOSURE);
                        q.next = next;
                        q.SetChild(Compile(child, ret, reverse));
                        ret = q;
                    }
                } else {
                    Op.ChildOp op;
                    if (tok.type == Token.NONGREEDYCLOSURE) {
                        op = Op.CreateNonGreedyClosure();
                    } else {                        // Token.CLOSURE
                        op = Op.CreateClosure(this.numberOfClosures++);
                    }
                    op.next = next;
                    op.SetChild(Compile(child, op, reverse));
                    ret = op;
                }
                if (min > 0) {
                    for (int i = 0;  i < min;  i ++) {
                        ret = Compile(child, ret, reverse);
                    }
                }
                break;

            case Token.EMPTY:
                ret = next;
                break;

            case Token.STRING:
                ret = Op.CreateString(tok.String);
                ret.next = next;
                break;

            case Token.BACKREFERENCE:
                ret = Op.CreateBackReference(tok.ReferenceNumber);
                ret.next = next;
                break;

            case Token.PAREN: {
                // Build the closing captures on descent and the opening captures in reverse order.
                IntStack captures = null;
                do {
                    int group = tok.ParenNumber;
                    if (group != 0) {
                        if (captures == null) {
                            captures = new IntStack();
                        }
                        captures.Push(group);
                        next = Op.CreateCapture(reverse ? group : -group, next);
                    }
                    tok = tok.GetChild(0);
                } while (tok.type == Token.PAREN);
                ret = Compile(tok, next, reverse);
                if (captures != null) {
                    while (captures.Size() != 0) {
                        int group = captures.Pop();
                        ret = Op.CreateCapture(reverse ? -group : group, ret);
                    }
                }
                break;
            }

            case Token.LOOKAHEAD:
                ret = Op.CreateLook(Op.LOOKAHEAD, next, Compile(tok.GetChild(0), null, false));
                break;
            case Token.NEGATIVELOOKAHEAD:
                ret = Op.CreateLook(Op.NEGATIVELOOKAHEAD, next, Compile(tok.GetChild(0), null, false));
                break;
            case Token.LOOKBEHIND:
                ret = Op.CreateLook(Op.LOOKBEHIND, next, Compile(tok.GetChild(0), null, true));
                break;
            case Token.NEGATIVELOOKBEHIND:
                ret = Op.CreateLook(Op.NEGATIVELOOKBEHIND, next, Compile(tok.GetChild(0), null, true));
                break;

            case Token.INDEPENDENT:
                ret = Op.CreateIndependent(next, Compile(tok.GetChild(0), null, reverse));
                break;

            case Token.MODIFIERGROUP:
                ret = Op.CreateModifier(next, Compile(tok.GetChild(0), null, reverse),
                                        ((Token.ModifierToken)tok).Options,
                                        ((Token.ModifierToken)tok).OptionsMask);
                break;

            case Token.CONDITION:
                Token.ConditionToken ctok = (Token.ConditionToken)tok;
                int @ref = ctok.refNumber;
                Op condition = ctok.condition == null ? null : Compile(ctok.condition, null, reverse);
                Op yes = Compile(ctok.yes, next, reverse);
                Op no = ctok.no == null ? null : Compile(ctok.no, next, reverse);
                ret = Op.CreateCondition(next, @ref, condition, yes, no);
                break;

            default:
                throw new Exception("Unknown token type: "+tok.type);
            } // switch (tok.type)
            return ret;
        }

        //Public
        /// <summary>Checks whether the <var>target</var> text <strong>contains</strong> this pattern or not.</summary>
        /// <returns>true if the target is matched to this regular expression.</returns>
        public virtual bool Matches(char[] target)
        {
            return this.Matches(target, 0,  target .Length , (Match)null);
        }

        /// <summary>
        /// Checks whether the <var>target</var> text <strong>contains</strong> this pattern
        /// in specified range or not.
        /// </summary>
        /// <param name="start">Start offset of the range.</param>
        /// <param name="end">End offset +1 of the range.</param>
        /// <returns>true if the target is matched to this regular expression.</returns>
        public virtual bool Matches(char[] target, int start, int end)
        {
            return this.Matches(target, start, end, (Match)null);
        }

        /// <summary>Checks whether the <var>target</var> text <strong>contains</strong> this pattern or not.</summary>
        /// <param name="match">A Match instance for storing matching result</param>
        /// <returns>Offset of the start position in <var>target</var>; or -1 if not match</returns>
        public virtual bool Matches(char[] target, Match match)
        {
            return this.Matches(target, 0,  target .Length , match);
        }

        /// <summary>
        /// Checks whether the <var>target</var> text <strong>contains</strong> this pattern
        /// in specified range or not.
        /// </summary>
        /// <param name="start">Start offset of the range</param>
        /// <param name="end">End offset +1 of the range</param>
        /// <param name="match">A Match instance for storing matching result</param>
        /// <returns>Offset of the start position in <var>target</var>; or -1 if not match</returns>
        public virtual bool Matches(char[] target, int start, int end, Match match)
        {

            lock (this) {
                if (this.operations == null)
                    this.Prepare();
                if (this.context == null)
                    this.context = new Context();
            }
            Context con = null;
            lock (this.context) {
                con = this.context.inuse ? new Context() : this.context;
                con.Reset(target, start, end, this.numberOfClosures);
            }
            if (match != null) {
                match.NumberOfGroups = this.nofparen;
                match.SetSource(target);
            } else if (this.hasBackReferences) {
                match = new Match();
                match.NumberOfGroups = this.nofparen;
                // Need not to call setSource() because
                // a caller can not access this match instance.
            }
            con.match = match;

            if (RegularExpression.IsSet(this.options, XMLSCHEMA_MODE)) {
                try {
                    int matchEnd3 = this. Match(con, this.operations, con.start, 1, this.options);
                    if (matchEnd3 == con.limit) {
                        if (con.match != null) {
                            con.match.SetBeginning(0, con.start);
                            con.match.SetEnd(0, matchEnd3);
                        }
                        return true;
                    }
                    return false;
                } finally {
                    con.SetInUse(false);
                }
            }

            /*
             * The pattern has only fixed string.
             * The engine uses Boyer-Moore.
             */
            if (this.fixedStringOnly) {
                //System.err.println("DEBUG: fixed-only: "+this.fixedString);
                int o = this.fixedStringTable.Matches(target, con.start, con.limit);
                if (o >= 0) {
                    if (con.match != null) {
                        con.match.SetBeginning(0, o);
                        con.match.SetEnd(0, o+this.fixedString.Length);
                    }
                    con.SetInUse(false);
                    return true;
                }
                con.SetInUse(false);
                return false;
            }

            /*
             * The pattern contains a fixed string.
             * The engine checks with Boyer-Moore whether the text contains the fixed string or not.
             * If not, it return with false.
             */
            if (this.fixedString != null) {
                int o = this.fixedStringTable.Matches(target, con.start, con.limit);
                if (o < 0) {
                    //System.err.println("Non-match in fixed-string search.");
                    con.SetInUse(false);
                    return false;
                }
            }

            int limit = con.limit-this.minlength;
            int matchStart;
            int matchEnd = -1;

            /*
             * Checks whether the expression starts with ".*".
             */
            if (this.operations != null
                && this.operations.type == Op.CLOSURE && this.operations.Child.type == Op.DOT) {
                if (IsSet(this.options, SINGLE_LINE)) {
                    matchStart = con.start;
                    matchEnd = this. Match(con, this.operations, con.start, 1, this.options);
                } else {
                    bool previousIsEOL = true;
                    for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                        int ch =  target [  matchStart ] ;
                        if (IsEOLChar(ch)) {
                            previousIsEOL = true;
                        } else {
                            if (previousIsEOL) {
                                if (0 <= (matchEnd = this. Match(con, this.operations,
                                                                 matchStart, 1, this.options)))
                                    break;
                            }
                            previousIsEOL = false;
                        }
                    }
                }
            }

            /*
             * Optimization against the first character.
             */
            else if (this.firstChar != null) {
                //System.err.println("DEBUG: with firstchar-matching: "+this.firstChar);
                RangeToken range = this.firstChar;
                for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                    int ch =  target [matchStart] ;
                    if (REUtil.IsHighSurrogate(ch) && matchStart+1 < con.limit) {
                        ch = REUtil.ComposeFromSurrogates(ch, target[matchStart+1]);
                    }
                    if (!range.Match(ch))  {
                        continue;
                    }
                    if (0 <= (matchEnd = this. Match(con, this.operations,
                                                     matchStart, 1, this.options))) {
                            break;
                    }
                }
            }

            /*
             * Straightforward matching.
             */
            else {
                for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                    if (0 <= (matchEnd = this. Match(con, this.operations, matchStart, 1, this.options)))
                        break;
                }
            }

            if (matchEnd >= 0) {
                if (con.match != null) {
                    con.match.SetBeginning(0, matchStart);
                    con.match.SetEnd(0, matchEnd);
                }
                con.SetInUse(false);
                return true;
            } else {
                con.SetInUse(false);
                return false;
            }
        }

        /// <summary>Checks whether the <var>target</var> text <strong>contains</strong> this pattern or not.</summary>
        /// <returns>true if the target is matched to this regular expression.</returns>
        public virtual bool Matches(string target)
        {
            return this.Matches(target, 0,  target .Length , (Match)null);
        }

        /// <summary>
        /// Checks whether the <var>target</var> text <strong>contains</strong> this pattern
        /// in specified range or not.
        /// </summary>
        /// <param name="start">Start offset of the range.</param>
        /// <param name="end">End offset +1 of the range.</param>
        /// <returns>true if the target is matched to this regular expression.</returns>
        public virtual bool Matches(string target, int start, int end)
        {
            return this.Matches(target, start, end, (Match)null);
        }

        /// <summary>Checks whether the <var>target</var> text <strong>contains</strong> this pattern or not.</summary>
        /// <param name="match">A Match instance for storing matching result</param>
        /// <returns>Offset of the start position in <var>target</var>; or -1 if not match</returns>
        public virtual bool Matches(string target, Match match)
        {
            return this.Matches(target, 0,  target .Length , match);
        }

        /// <summary>
        /// Checks whether the <var>target</var> text <strong>contains</strong> this pattern
        /// in specified range or not.
        /// </summary>
        /// <param name="start">Start offset of the range</param>
        /// <param name="end">End offset +1 of the range</param>
        /// <param name="match">A Match instance for storing matching result</param>
        /// <returns>Offset of the start position in <var>target</var>; or -1 if not match</returns>
        public virtual bool Matches(string target, int start, int end, Match match)
        {

            lock (this) {
                if (this.operations == null)
                    this.Prepare();
                if (this.context == null)
                    this.context = new Context();
            }
            Context con = null;
            lock (this.context) {
                con = this.context.inuse ? new Context() : this.context;
                con.Reset(target, start, end, this.numberOfClosures);
            }
            if (match != null) {
                match.NumberOfGroups = this.nofparen;
                match.SetSource(target);
            } else if (this.hasBackReferences) {
                match = new Match();
                match.NumberOfGroups = this.nofparen;
                // Need not to call setSource() because
                // a caller can not access this match instance.
            }
            con.match = match;

            if (RegularExpression.IsSet(this.options, XMLSCHEMA_MODE)) {
                try {
                    int matchEnd2 = this. Match(con, this.operations, con.start, 1, this.options);
                    if (matchEnd2 == con.limit) {
                        if (con.match != null) {
                            con.match.SetBeginning(0, con.start);
                            con.match.SetEnd(0, matchEnd2);
                        }
                        return true;
                    }
                    return false;
                } finally {
                    con.SetInUse(false);
                }
            }

            /*
             * The pattern has only fixed string.
             * The engine uses Boyer-Moore.
             */
            if (this.fixedStringOnly) {
                int o = this.fixedStringTable.Matches(target, con.start, con.limit);
                if (o >= 0) {
                    if (con.match != null) {
                        con.match.SetBeginning(0, o);
                        con.match.SetEnd(0, o+this.fixedString.Length);
                    }
                    con.SetInUse(false);
                    return true;
                }
                con.SetInUse(false);
                return false;
            }

            /*
             * The pattern contains a fixed string.
             * The engine checks with Boyer-Moore whether the text contains the fixed string or not.
             * If not, it return with false.
             */
            if (this.fixedString != null) {
                int o = this.fixedStringTable.Matches(target, con.start, con.limit);
                if (o < 0) {
                    //System.err.println("Non-match in fixed-string search.");
                    con.SetInUse(false);
                    return false;
                }
            }

            int limit = con.limit-this.minlength;
            int matchStart;
            int matchEnd = -1;

            /*
             * Checks whether the expression starts with ".*".
             */
            if (this.operations != null
                && this.operations.type == Op.CLOSURE && this.operations.Child.type == Op.DOT) {
                if (IsSet(this.options, SINGLE_LINE)) {
                    matchStart = con.start;
                    matchEnd = this.Match(con, this.operations, con.start, 1, this.options);
                } else {
                    bool previousIsEOL = true;
                    for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                        int ch =  target [matchStart] ;
                        if (IsEOLChar(ch)) {
                            previousIsEOL = true;
                        } else {
                            if (previousIsEOL) {
                                if (0 <= (matchEnd = this.Match(con, this.operations,
                                                                matchStart, 1, this.options)))
                                    break;
                            }
                            previousIsEOL = false;
                        }
                    }
                }
            }

            /*
             * Optimization against the first character.
             */
            else if (this.firstChar != null) {
                //System.err.println("DEBUG: with firstchar-matching: "+this.firstChar);
                RangeToken range = this.firstChar;
                for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                    int ch =  target [matchStart] ;
                    if (REUtil.IsHighSurrogate(ch) && matchStart+1 < con.limit) {
                        ch = REUtil.ComposeFromSurrogates(ch, target[matchStart+1]);
                    }
                    if (!range.Match(ch)) {
                        continue;
                    }
                    if (0 <= (matchEnd = this.Match(con, this.operations,
                                                    matchStart, 1, this.options))) {
                            break;
                    }
                }
            }

            /*
             * Straightforward matching.
             */
            else {
                for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                    if (0 <= (matchEnd = this.Match(con, this.operations, matchStart, 1, this.options)))
                        break;
                }
            }

            if (matchEnd >= 0) {
                if (con.match != null) {
                    con.match.SetBeginning(0, matchStart);
                    con.match.SetEnd(0, matchEnd);
                }
                con.SetInUse(false);
                return true;
            } else {
                con.SetInUse(false);
                return false;
            }
        }

        /// <returns>-1 when not match; offset of the end of matched string when match.</returns>
        private int Match(Context con, Op op, int offset, int dx, int opts)
        {
            ExpressionTarget target = con.target;
            JavaStack opStack = new JavaStack();
            IntStack dataStack = new IntStack();
            bool isSetIgnoreCase = IsSet(opts, IGNORE_CASE);
            int retValue = -1;
            bool returned = false;

            for (;;) {
                if (op == null || offset > con.limit || offset < con.start) {
                    if (op == null) {
                        retValue = IsSet(opts, XMLSCHEMA_MODE) && offset != con.limit ? -1 : offset;
                    }
                    else {
                       retValue = -1;
                    }
                    returned = true;
                }
                else  {
                    retValue = -1;
                    // dx value is either 1 or -1
                    switch (op.type) {
                    case Op.CHAR:
                        {
                            int o1 = (dx > 0) ? offset : offset -1;
                            if (o1 >= con.limit || o1 < 0 || !MatchChar(op.Data, target.CharAt(o1), isSetIgnoreCase)) {
                                returned = true;
                                break;
                            }
                            offset += dx;
                            op = op.next;
                        }
                        break;

                    case Op.DOT:
                        {
                            int o1 = (dx > 0) ? offset : offset - 1;
                            if (o1 >= con.limit || o1 < 0) {
                                returned = true;
                                break;
                            }
                            if (IsSet(opts, SINGLE_LINE)) {
                                if (REUtil.IsHighSurrogate(target.CharAt(o1)) && o1+dx >= 0 && o1+dx < con.limit) {
                                    o1 += dx;
                                }
                            }
                            else {
                                int ch = target.CharAt(o1);
                                if (REUtil.IsHighSurrogate(ch) && o1+dx >= 0 && o1+dx < con.limit) {
                                    o1 += dx;
                                    ch = REUtil.ComposeFromSurrogates(ch, target.CharAt(o1));
                                }
                                if (IsEOLChar(ch)) {
                                    returned = true;
                                    break;
                                }
                            }
                            offset = (dx > 0) ? o1 + 1 : o1;
                            op = op.next;
                        }
                        break;

                    case Op.RANGE:
                    case Op.NRANGE:
                        {
                            int o1 = (dx > 0) ? offset : offset -1;
                            if (o1 >= con.limit || o1 < 0) {
                                returned = true;
                                break;
                            }
                            int ch = target.CharAt(offset);
                            if (REUtil.IsHighSurrogate(ch) && o1+dx < con.limit && o1+dx >=0) {
                                o1 += dx;
                                ch = REUtil.ComposeFromSurrogates(ch, target.CharAt(o1));
                            }
                            RangeToken tok = op.Token;
                            if (!tok.Match(ch)) {
                                returned = true;
                                break;
                            }
                            offset = (dx > 0) ? o1+1 : o1;
                            op = op.next;
                        }
                        break;

                    case Op.ANCHOR:
                        {
                            if (!MatchAnchor(target, op, con, offset, opts)) {
                                returned = true;
                                break;
                            }
                            op = op.next;
                        }
                        break;

                    case Op.BACKREFERENCE:
                        {
                            int refno = op.Data;
                            if (refno <= 0 || refno >= this.nofparen) {
                                throw new Exception("Internal Error: Reference number must be more than zero: "+refno);
                            }
                            if (con.match.GetBeginning(refno) < 0 || con.match.GetEnd(refno) < 0) {
                                returned = true;
                                break;
                            }
                            int o2 = con.match.GetBeginning(refno);
                            int literallen = con.match.GetEnd(refno)-o2;
                            if (dx > 0) {
                                if (!target.RegionMatches(isSetIgnoreCase, offset, con.limit, o2, literallen)) {
                                    returned = true;
                                    break;
                                }
                                offset += literallen;
                            }
                            else {
                                if (!target.RegionMatches(isSetIgnoreCase, offset-literallen, con.limit, o2, literallen)) {
                                    returned = true;
                                    break;
                                }
                                offset -= literallen;
                            }
                            op = op.next;
                        }
                        break;

                    case Op.STRING:
                        {
                            string literal = op.String;
                            int literallen = literal.Length;
                            if (dx > 0) {
                                if (!target.RegionMatches(isSetIgnoreCase, offset, con.limit, literal, literallen)) {
                                    returned = true;
                                    break;
                                }
                                offset += literallen;
                            }
                            else {
                                if (!target.RegionMatches(isSetIgnoreCase, offset-literallen, con.limit, literal, literallen)) {
                                    returned = true;
                                    break;
                                }
                                offset -= literallen;
                            }
                            op = op.next;
                        }
                        break;

                    case Op.CLOSURE:
                        {
                            // Saves current position to avoid zero-width repeats.
                            int id = op.Data;
                            if (con.closureContexts[id].Contains(offset)) {
                                returned = true;
                                break;
                            }

                            con.closureContexts[id].AddOffset(offset);
                        }
                        // fall through

                        goto case Op.QUESTION; // PORT: Java falls through
                    case Op.QUESTION:
                        {
                            opStack.Push(op);
                            dataStack.Push(offset);
                            op = op.Child;
                        }
                        break;

                    case Op.NONGREEDYCLOSURE:
                    case Op.NONGREEDYQUESTION:
                        {
                            opStack.Push(op);
                            dataStack.Push(offset);
                            op = op.next;
                        }
                        break;

                    case Op.UNION:
                        if (op.Size() == 0) {
                            returned = true;
                        }
                        else {
                            opStack.Push(op);
                            dataStack.Push(0);
                            dataStack.Push(offset);
                            op = op.ElementAt(0);
                        }
                        break;

                    case Op.CAPTURE:
                        {
                            int refno = op.Data;
                            if (con.match != null) {
                                if (refno > 0) {
                                    dataStack.Push(con.match.GetBeginning(refno));
                                    con.match.SetBeginning(refno, offset);
                                }
                                else {
                                    int index = -refno;
                                    dataStack.Push(con.match.GetEnd(index));
                                    con.match.SetEnd(index, offset);
                                }
                                opStack.Push(op);
                                dataStack.Push(offset);
                            }
                            op = op.next;
                        }
                        break;

                    case Op.LOOKAHEAD:
                    case Op.NEGATIVELOOKAHEAD:
                    case Op.LOOKBEHIND:
                    case Op.NEGATIVELOOKBEHIND:
                        {
                            opStack.Push(op);
                            dataStack.Push(dx);
                            dataStack.Push(offset);
                            dx = (op.type == Op.LOOKAHEAD || op.type == Op.NEGATIVELOOKAHEAD) ? 1 : -1;
                            op = op.Child;
                        }
                        break;

                    case Op.INDEPENDENT:
                        {
                            opStack.Push(op);
                            dataStack.Push(offset);
                            op = op.Child;
                        }
                        break;

                    case Op.MODIFIER:
                        {
                            int localopts = opts;
                            localopts |= op.Data;
                            localopts &= ~op.Data2;
                            opStack.Push(op);
                            dataStack.Push(opts);
                            dataStack.Push(offset);
                            opts = localopts;
                            op = op.Child;
                        }
                        break;

                    case Op.CONDITION:
                        {
                            Op.ConditionOp cop = (Op.ConditionOp)op;
                            if (cop.refNumber > 0) {
                                if (cop.refNumber >= this.nofparen) {
                                    throw new Exception("Internal Error: Reference number must be more than zero: "+cop.refNumber);
                                }
                                if (con.match.GetBeginning(cop.refNumber) >= 0
                                        && con.match.GetEnd(cop.refNumber) >= 0) {
                                    op = cop.yes;
                                }
                                else if (cop.no != null) {
                                    op = cop.no;
                                }
                                else {
                                    op = cop.next;
                                }
                            }
                            else {
                                opStack.Push(op);
                                dataStack.Push(offset);
                                op = cop.condition;
                            }
                        }
                        break;

                    default:
                        throw new Exception("Unknown operation type: " + op.type);
                    }
                }

                // handle recursive operations
                while (returned) {
                    // exhausted all the operations
                    if (opStack.JavaIsEmpty()) {
                        return retValue;
                    }

                    op = (Op) opStack.Pop();
                    offset = dataStack.Pop();

                    switch (op.type) {
                    case Op.CLOSURE:
                    case Op.QUESTION:
                        if (retValue < 0) {
                            op = op.next;
                            returned = false;
                        }
                        break;

                    case Op.NONGREEDYCLOSURE:
                    case Op.NONGREEDYQUESTION:
                        if (retValue < 0) {
                            op = op.Child;
                            returned = false;
                        }
                        break;

                    case Op.UNION:
                        {
                            int unionIndex = dataStack.Pop();
                            if (DEBUG) {
                                Console.Error.WriteLine("UNION: "+unionIndex+", ret="+retValue);
                            }

                            if (retValue < 0) {
                                if (++unionIndex < op.Size()) {
                                    opStack.Push(op);
                                    dataStack.Push(unionIndex);
                                    dataStack.Push(offset);
                                    op = op.ElementAt(unionIndex);
                                    returned = false;
                                }
                                else {
                                    retValue = -1;
                                }
                            }
                        }
                        break;

                    case Op.CAPTURE:
                        int refno = op.Data;
                        int saved = dataStack.Pop();
                        if (retValue < 0) {
                            if (refno > 0) {
                                con.match.SetBeginning(refno, saved);
                            }
                            else {
                                con.match.SetEnd(-refno, saved);
                            }
                        }
                        break;

                    case Op.LOOKAHEAD:
                    case Op.LOOKBEHIND:
                        {
                            dx = dataStack.Pop();
                            if (0 <= retValue) {
                                op = op.next;
                                returned = false;
                            }
                            retValue = -1;
                        }
                        break;

                    case Op.NEGATIVELOOKAHEAD:
                    case Op.NEGATIVELOOKBEHIND:
                        {
                            dx = dataStack.Pop();
                            if (0 > retValue)  {
                                op = op.next;
                                returned = false;
                            }
                            retValue = -1;
                        }
                        break;

                    case Op.MODIFIER:
                        opts = dataStack.Pop();
                        // fall through

                        goto case Op.INDEPENDENT; // PORT: Java falls through
                    case Op.INDEPENDENT:
                        if (retValue >= 0)  {
                            offset = retValue;
                            op = op.next;
                            returned = false;
                        }
                        break;

                    case Op.CONDITION:
                        {
                            Op.ConditionOp cop = (Op.ConditionOp)op;
                            if (0 <= retValue) {
                                op = cop.yes;
                            }
                            else if (cop.no != null) {
                                op = cop.no;
                            }
                            else {
                                op = cop.next;
                            }
                        }
                        returned = false;
                        break;

                    default:
                        break;
                    }
                }
            }
        }

        private bool MatchChar(int ch, int other, bool ignoreCase)
        {
            return (ignoreCase) ? MatchIgnoreCase(ch, other) : ch == other;
        }

        internal virtual bool MatchAnchor(ExpressionTarget target, Op op, Context con, int offset, int opts)
        {
            bool go = false;
            switch (op.Data) {
            case '^':
                if (IsSet(opts, MULTIPLE_LINES)) {
                    if (!(offset == con.start
                          || offset > con.start && offset < con.limit && IsEOLChar(target.CharAt(offset-1))))
                        return false;
                } else {
                    if (offset != con.start)
                        return false;
                }
                break;

            case '@':                         // Internal use only.
                // The @ always matches line beginnings.
                if (!(offset == con.start
                      || offset > con.start && IsEOLChar(target.CharAt(offset-1))))
                    return false;
                break;

            case '$':
                if (IsSet(opts, MULTIPLE_LINES)) {
                    if (!(offset == con.limit
                          || offset < con.limit && IsEOLChar(target.CharAt(offset))))
                        return false;
                } else {
                    if (!(offset == con.limit
                          || offset+1 == con.limit && IsEOLChar(target.CharAt(offset))
                          || offset+2 == con.limit &&  target.CharAt(offset) == CARRIAGE_RETURN
                          &&  target.CharAt(offset+1) == LINE_FEED))
                        return false;
                }
                break;

            case 'A':
                if (offset != con.start)  return false;
                break;

            case 'Z':
                if (!(offset == con.limit
                      || offset+1 == con.limit && IsEOLChar(target.CharAt(offset))
                      || offset+2 == con.limit &&  target.CharAt(offset) == CARRIAGE_RETURN
                      &&  target.CharAt(offset+1) == LINE_FEED))
                    return false;
                break;

            case 'z':
                if (offset != con.limit)  return false;
                break;

            case 'b':
                if (con.length == 0)
                    return false;
                {
                    int after = GetWordType(target, con.start, con.limit, offset, opts);
                    if (after == WT_IGNORE)  return false;
                    int before = GetPreviousWordType(target, con.start, con.limit, offset, opts);
                    if (after == before)  return false;
                }
                break;

            case 'B':
                if (con.length == 0)
                    go = true;
                else {
                    int after = GetWordType(target, con.start, con.limit, offset, opts);
                    go = after == WT_IGNORE
                         || after == GetPreviousWordType(target, con.start, con.limit, offset, opts);
                }
                if (!go)  return false;
                break;

            case '<':
                if (con.length == 0 || offset == con.limit)  return false;
                if (GetWordType(target, con.start, con.limit, offset, opts) != WT_LETTER
                    || GetPreviousWordType(target, con.start, con.limit, offset, opts) != WT_OTHER)
                    return false;
                break;

            case '>':
                if (con.length == 0 || offset == con.start)  return false;
                if (GetWordType(target, con.start, con.limit, offset, opts) != WT_OTHER
                    || GetPreviousWordType(target, con.start, con.limit, offset, opts) != WT_LETTER)
                    return false;
                break;
            } // switch anchor type

            return true;
        }

        private static int GetPreviousWordType(ExpressionTarget target, int begin, int end, int offset, int opts)
        {
            int ret = GetWordType(target, begin, end, --offset, opts);
            while (ret == WT_IGNORE)
                ret = GetWordType(target, begin, end, --offset, opts);
            return ret;
        }

        private static int GetWordType(ExpressionTarget target, int begin, int end, int offset, int opts)
        {
            if (offset < begin || offset >= end)  return WT_OTHER;
            return GetWordType0(target.CharAt(offset) , opts);
        }

        /// <summary>Checks whether the <var>target</var> text <strong>contains</strong> this pattern or not.</summary>
        /// <returns>true if the target is matched to this regular expression.</returns>
        public virtual bool Matches(CharacterIterator target)
        {
            return this.Matches(target, (Match)null);
        }

        /// <summary>Checks whether the <var>target</var> text <strong>contains</strong> this pattern or not.</summary>
        /// <param name="match">A Match instance for storing matching result</param>
        /// <returns>Offset of the start position in <var>target</var>; or -1 if not match</returns>
        public virtual bool Matches(CharacterIterator target, Match match)
        {
            int start = target.GetBeginIndex();
            int end = target.GetEndIndex();



            lock (this) {
                if (this.operations == null)
                    this.Prepare();
                if (this.context == null)
                    this.context = new Context();
            }
            Context con = null;
            lock (this.context) {
                con = this.context.inuse ? new Context() : this.context;
                con.Reset(target, start, end, this.numberOfClosures);
            }
            if (match != null) {
                match.NumberOfGroups = this.nofparen;
                match.SetSource(target);
            } else if (this.hasBackReferences) {
                match = new Match();
                match.NumberOfGroups = this.nofparen;
                // Need not to call setSource() because
                // a caller can not access this match instance.
            }
            con.match = match;

            if (RegularExpression.IsSet(this.options, XMLSCHEMA_MODE)) {
                try {
                    int matchEnd1 = this.Match(con, this.operations, con.start, 1, this.options);
                    if (matchEnd1 == con.limit) {
                        if (con.match != null) {
                            con.match.SetBeginning(0, con.start);
                            con.match.SetEnd(0, matchEnd1);
                        }
                        return true;
                    }
                    return false;
                } finally {
                    con.SetInUse(false);
                }
            }

            /*
             * The pattern has only fixed string.
             * The engine uses Boyer-Moore.
             */
            if (this.fixedStringOnly) {
                //System.err.println("DEBUG: fixed-only: "+this.fixedString);
                int o = this.fixedStringTable.Matches(target, con.start, con.limit);
                if (o >= 0) {
                    if (con.match != null) {
                        con.match.SetBeginning(0, o);
                        con.match.SetEnd(0, o+this.fixedString.Length);
                    }
                    con.SetInUse(false);
                    return true;
                }
                con.SetInUse(false);
                return false;
            }

            /*
             * The pattern contains a fixed string.
             * The engine checks with Boyer-Moore whether the text contains the fixed string or not.
             * If not, it return with false.
             */
            if (this.fixedString != null) {
                int o = this.fixedStringTable.Matches(target, con.start, con.limit);
                if (o < 0) {
                    //System.err.println("Non-match in fixed-string search.");
                    con.SetInUse(false);
                    return false;
                }
            }

            int limit = con.limit-this.minlength;
            int matchStart;
            int matchEnd = -1;

            /*
             * Checks whether the expression starts with ".*".
             */
            if (this.operations != null
                && this.operations.type == Op.CLOSURE && this.operations.Child.type == Op.DOT) {
                if (IsSet(this.options, SINGLE_LINE)) {
                    matchStart = con.start;
                    matchEnd = this.Match(con, this.operations, con.start, 1, this.options);
                } else {
                    bool previousIsEOL = true;
                    for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                        int ch =  target .SetIndex(  matchStart ) ;
                        if (IsEOLChar(ch)) {
                            previousIsEOL = true;
                        } else {
                            if (previousIsEOL) {
                                if (0 <= (matchEnd = this.Match(con, this.operations,
                                                                matchStart, 1, this.options)))
                                    break;
                            }
                            previousIsEOL = false;
                        }
                    }
                }
            }

            /*
             * Optimization against the first character.
             */
            else if (this.firstChar != null) {
                //System.err.println("DEBUG: with firstchar-matching: "+this.firstChar);
                RangeToken range = this.firstChar;
                for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                    int ch =  target .SetIndex(  matchStart ) ;
                    if (REUtil.IsHighSurrogate(ch) && matchStart+1 < con.limit) {
                        ch = REUtil.ComposeFromSurrogates(ch, target.SetIndex(matchStart+1));
                    }
                    if (!range.Match(ch)) {
                        continue;
                    }
                    if (0 <= (matchEnd = this.Match(con, this.operations,
                                                    matchStart, 1, this.options))) {
                        break;
                    }
                }
            }

            /*
             * Straightforward matching.
             */
            else {
                for (matchStart = con.start;  matchStart <= limit;  matchStart ++) {
                    if (0 <= (matchEnd = this. Match(con, this.operations, matchStart, 1, this.options)))
                        break;
                }
            }

            if (matchEnd >= 0) {
                if (con.match != null) {
                    con.match.SetBeginning(0, matchStart);
                    con.match.SetEnd(0, matchEnd);
                }
                con.SetInUse(false);
                return true;
            } else {
                con.SetInUse(false);
                return false;
            }
        }

        // ================================================================
        /// <summary>A regular expression.</summary>
        internal string regex;

        internal int options;

        /// <summary>The number of parenthesis in the regular expression.</summary>
        internal int nofparen;

        /// <summary>Internal representation of the regular expression.</summary>
        internal Token tokentree;

        internal bool hasBackReferences = false;

        internal int minlength;

        internal Op operations = null;

        internal int numberOfClosures;

        internal Context context = null;

        internal RangeToken firstChar = null;

        internal string fixedString = null;

        internal int fixedStringOptions;

        internal BMPattern fixedStringTable = null;

        internal bool fixedStringOnly = false;

        internal abstract class ExpressionTarget
        {
            internal abstract char CharAt(int index);

            internal abstract bool RegionMatches(bool ignoreCase, int offset, int limit, string part, int partlen);

            internal abstract bool RegionMatches(bool ignoreCase, int offset, int limit, int offset2, int partlen);
        }

        internal sealed class StringTarget : ExpressionTarget
        {
            private string target;

            internal StringTarget(string target)
            {
                this.target = target;
            }

            internal void ResetTarget(string target)
            {
                this.target = target;
            }

            internal sealed override char CharAt(int index)
            {
                return target[index];
            }

            internal sealed override bool RegionMatches(bool ignoreCase, int offset, int limit, string part, int partlen)
            {
                if (limit-offset < partlen) {
                    return false;
                }
                return (ignoreCase) ? target.RegionMatches(true, offset, part, 0, partlen) : target.RegionMatches(offset, part, 0, partlen);
            }

            internal sealed override bool RegionMatches(bool ignoreCase, int offset, int limit, int offset2, int partlen)
            {
                if (limit-offset < partlen) {
                    return false;
                }
                return (ignoreCase) ? target.RegionMatches(true, offset, target, offset2, partlen)
                                    : target.RegionMatches(offset, target, offset2, partlen);
            }
        }

        internal sealed class CharArrayTarget : ExpressionTarget
        {
            internal char[] target;

            internal CharArrayTarget(char[] target)
            {
                this.target = target;
            }

            internal void ResetTarget(char[] target)
            {
                this.target = target;
            }

            internal override char CharAt(int index)
            {
                return target[index];
            }

            internal sealed override bool RegionMatches(bool ignoreCase, int offset, int limit, string part, int partlen)
            {
                if (offset < 0 || limit-offset < partlen)  {
                    return false;
                }
                return (ignoreCase) ? RegionMatchesIgnoreCase(offset, limit, part, partlen)
                                    : RegionMatches(offset, limit, part, partlen);
            }

            private bool RegionMatches(int offset, int limit, string part, int partlen)
            {
                int i = 0;
                while (partlen-- > 0) {
                    if (target[offset++] != part[i++]) {
                        return false;
                    }
                }
                return true;
            }

            private bool RegionMatchesIgnoreCase(int offset, int limit, string part, int partlen)
            {
                int i = 0;
                while (partlen-- > 0) {
                    char ch1 = target[offset++] ;
                    char ch2 = part[i++];
                    if (ch1 == ch2) {
                        continue;
                    }
                    char uch1 = char.ToUpperInvariant(ch1);
                    char uch2 = char.ToUpperInvariant(ch2);
                    if (uch1 == uch2) {
                        continue;
                    }
                    if (char.ToLowerInvariant(uch1) != char.ToLowerInvariant(uch2)) {
                        return false;
                    }
                }
                return true;
            }

            internal sealed override bool RegionMatches(bool ignoreCase, int offset, int limit, int offset2, int partlen)
            {
                if (offset < 0 || limit-offset < partlen) {
                    return false;
                }
                return (ignoreCase) ? RegionMatchesIgnoreCase(offset, limit, offset2, partlen)
                                    : RegionMatches(offset, limit, offset2, partlen);
            }

            private bool RegionMatches(int offset, int limit, int offset2, int partlen)
            {
                int i = offset2;
                while (partlen-- > 0) {
                    if ( target [  offset++ ]  !=  target [  i++ ] )
                        return false;
                }
                return true;
            }

            private bool RegionMatchesIgnoreCase(int offset, int limit, int offset2, int partlen)
            {
                int i = offset2;
                while (partlen-- > 0) {
                    char ch1 =  target[offset++] ;
                    char ch2 =  target[i++] ;
                    if (ch1 == ch2) {
                        continue;
                    }
                    char uch1 = char.ToUpperInvariant(ch1);
                    char uch2 = char.ToUpperInvariant(ch2);
                    if (uch1 == uch2) {
                        continue;
                    }
                    if (char.ToLowerInvariant(uch1) != char.ToLowerInvariant(uch2)) {
                        return false;
                    }
                }
                return true;
            }
        }

        internal sealed class CharacterIteratorTarget : ExpressionTarget
        {
            internal CharacterIterator target;

            internal CharacterIteratorTarget(CharacterIterator target)
            {
                this.target = target;
            }

            internal void ResetTarget(CharacterIterator target)
            {
                this.target = target;
            }

            internal sealed override char CharAt(int index)
            {
                return target.SetIndex(index);
            }

            internal sealed override bool RegionMatches(bool ignoreCase, int offset, int limit, string part, int partlen)
            {
                if (offset < 0 || limit-offset < partlen)  {
                    return false;
                }
                return (ignoreCase) ? RegionMatchesIgnoreCase(offset, limit, part, partlen)
                                    : RegionMatches(offset, limit, part, partlen);
            }

            private bool RegionMatches(int offset, int limit, string part, int partlen)
            {
                int i = 0;
                while (partlen-- > 0) {
                    if (target.SetIndex(offset++) != part[i++]) {
                        return false;
                    }
                }
                return true;
            }

            private bool RegionMatchesIgnoreCase(int offset, int limit, string part, int partlen)
            {
                int i = 0;
                while (partlen-- > 0) {
                    char ch1 = target.SetIndex(offset++) ;
                    char ch2 = part[i++];
                    if (ch1 == ch2) {
                        continue;
                    }
                    char uch1 = char.ToUpperInvariant(ch1);
                    char uch2 = char.ToUpperInvariant(ch2);
                    if (uch1 == uch2) {
                        continue;
                    }
                    if (char.ToLowerInvariant(uch1) != char.ToLowerInvariant(uch2)) {
                        return false;
                    }
                }
                return true;
            }

            internal sealed override bool RegionMatches(bool ignoreCase, int offset, int limit, int offset2, int partlen)
            {
                if (offset < 0 || limit-offset < partlen) {
                    return false;
                }
                return (ignoreCase) ? RegionMatchesIgnoreCase(offset, limit, offset2, partlen)
                                    : RegionMatches(offset, limit, offset2, partlen);
            }

            private bool RegionMatches(int offset, int limit, int offset2, int partlen)
            {
                int i = offset2;
                while (partlen-- > 0) {
                    if (target.SetIndex(offset++) != target.SetIndex(i++)) {
                        return false;
                    }
                }
                return true;
            }

            private bool RegionMatchesIgnoreCase(int offset, int limit, int offset2, int partlen)
            {
                int i = offset2;
                while (partlen-- > 0) {
                    char ch1 = target.SetIndex(offset++) ;
                    char ch2 = target.SetIndex(i++) ;
                    if (ch1 == ch2) {
                        continue;
                    }
                    char uch1 = char.ToUpperInvariant(ch1);
                    char uch2 = char.ToUpperInvariant(ch2);
                    if (uch1 == uch2) {
                        continue;
                    }
                    if (char.ToLowerInvariant(uch1) != char.ToLowerInvariant(uch2)) {
                        return false;
                    }
                }
                return true;
            }
        }

        internal sealed class ClosureContext
        {
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal int[] offsets;

            internal int currentIndex = 0;

            internal ClosureContext()
            {
                offsets = new int[4];
            }

            internal bool Contains(int offset)
            {
                for (int i=0; i<currentIndex;++i) {
                    if (offsets[i] == offset) {
                        return true;
                    }
                }
                return false;
            }

            internal void Reset()
            {
                currentIndex = 0;
            }

            internal void AddOffset(int offset)
            {
                // We do not check for duplicates, caller is responsible for that
                if (currentIndex == offsets.Length) {
                    offsets = ExpandOffsets();
                }
                offsets[currentIndex++] = offset;
            }

            private int[] ExpandOffsets()
            {
                int len = offsets.Length;
                int newLen = len << 1;
                int[] newOffsets = new int[newLen];

                Array.Copy(offsets, 0, newOffsets, 0, currentIndex);
                return newOffsets;
            }
        }

        internal sealed class Context
        {
            internal int start;

            internal int limit;

            internal int length;

            internal Match match;

            internal bool inuse = false;

            internal ClosureContext[] closureContexts;

            private StringTarget stringTarget;

            private CharArrayTarget charArrayTarget;

            private CharacterIteratorTarget characterIteratorTarget;

            internal ExpressionTarget target;

            internal Context()
            {
            }

            private void ResetCommon(int nofclosures)
            {
                this.length = this.limit-this.start;
                SetInUse(true);
                this.match = null;
                if (this.closureContexts == null || this.closureContexts.Length != nofclosures) {
                    this.closureContexts = new ClosureContext[nofclosures];
                }
                for (int i = 0;  i < nofclosures;  i ++)  {
                    if (this.closureContexts[i] == null) {
                        this.closureContexts[i] = new ClosureContext();
                    }
                    else {
                        this.closureContexts[i].Reset();
                    }
                }
            }

            internal void Reset(CharacterIterator target, int start, int limit, int nofclosures)
            {
                if (characterIteratorTarget == null) {
                    characterIteratorTarget = new CharacterIteratorTarget(target);
                }
                else {
                    characterIteratorTarget.ResetTarget(target);
                }
                this.target = characterIteratorTarget;
                this.start = start;
                this.limit = limit;
                this.ResetCommon(nofclosures);
            }

            internal void Reset(string target, int start, int limit, int nofclosures)
            {
                if (stringTarget == null) {
                    stringTarget = new StringTarget(target);
                }
                else {
                    stringTarget.ResetTarget(target);
                }
                this.target = stringTarget;
                this.start = start;
                this.limit = limit;
                this.ResetCommon(nofclosures);
            }

            internal void Reset(char[] target, int start, int limit, int nofclosures)
            {
                if (charArrayTarget == null) {
                    charArrayTarget = new CharArrayTarget(target);
                }
                else {
                    charArrayTarget.ResetTarget(target);
                }
                this.target = charArrayTarget;
                this.start = start;
                this.limit = limit;
                this.ResetCommon(nofclosures);
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            internal void SetInUse(bool inUse)
            {
                this.inuse = inUse;
            }
        }

        /// <summary>Prepares for matching.  This method is called just before starting matching.</summary>
        internal virtual void Prepare()
        {
            if (Op.COUNT)  Op.nofinstances = 0;
            this.Compile(this.tokentree);
            /*
            if  (this.operations.type == Op.CLOSURE && this.operations.getChild().type == Op.DOT) { // .*
                Op anchor = Op.createAnchor(isSet(this.options, SINGLE_LINE) ? 'A' : '@');
                anchor.next = this.operations;
                this.operations = anchor;
            }
            */
            if (Op.COUNT)  Console.Error.WriteLine("DEBUG: The number of operations: "+Op.nofinstances);

            this.minlength = this.tokentree.MinLength;

            this.firstChar = null;
            if (!IsSet(this.options, PROHIBIT_HEAD_CHARACTER_OPTIMIZATION)
                && !IsSet(this.options, XMLSCHEMA_MODE)) {
                RangeToken firstChar = Token.CreateRange();
                int fresult = this.tokentree.AnalyzeFirstCharacter(firstChar, this.options);
                if (fresult == Token.FC_TERMINAL) {
                    firstChar.CompactRanges();
                    this.firstChar = firstChar;
                    if (DEBUG)
                        Console.Error.WriteLine("DEBUG: Use the first character optimization: "+firstChar);
                }
            }

            if (this.operations != null
                && (this.operations.type == Op.STRING || this.operations.type == Op.CHAR)
                && this.operations.next == null) {
                if (DEBUG)
                    Console.Error.Write(" *** Only fixed string! *** ");
                this.fixedStringOnly = true;
                if (this.operations.type == Op.STRING)
                    this.fixedString = this.operations.String;
                else if (this.operations.Data >= 0x10000) { // Op.CHAR
                    this.fixedString = REUtil.DecomposeToSurrogates(this.operations.Data);
                } else {
                    char[] ac = new char[1];
                    ac[0] = (char)this.operations.Data;
                    this.fixedString = new string(ac);
                }
                this.fixedStringOptions = this.options;
                this.fixedStringTable = new BMPattern(this.fixedString, 256,
                                                      IsSet(this.fixedStringOptions, IGNORE_CASE));
            } else if (!IsSet(this.options, PROHIBIT_FIXED_STRING_OPTIMIZATION)
                       && !IsSet(this.options, XMLSCHEMA_MODE)) {
                Token.FixedStringContainer container = new Token.FixedStringContainer();
                this.tokentree.FindFixedString(container, this.options);
                this.fixedString = container.token == null ? null : container.token.String;
                this.fixedStringOptions = container.options;
                if (this.fixedString != null && this.fixedString.Length < 2)
                    this.fixedString = null;
                // This pattern has a fixed string of which length is more than one.
                if (this.fixedString != null) {
                    this.fixedStringTable = new BMPattern(this.fixedString, 256,
                                                          IsSet(this.fixedStringOptions, IGNORE_CASE));
                    if (DEBUG) {
                        Console.Error.WriteLine("DEBUG: The longest fixed string: "+this.fixedString.Length
                                           +"/" //+this.fixedString
                                           +"/"+REUtil.CreateOptionString(this.fixedStringOptions));
                        Console.Error.Write("String: ");
                        REUtil.DumpString(this.fixedString);
                    }
                }
            }
        }

        /*
        * An option.
        * If you specify this option, <span><code>(X)</code></span>
        * captures matched text, and <span><code>(:?X)</code></span>
        * does not capture.
        *
        * @see #RegularExpression(java.lang.String,int)
        * @see #setPattern(java.lang.String,int)
        static final int MARK_PARENS = 1<<0;
        */
        /// <summary>"i"</summary>
        internal const int IGNORE_CASE = 1<<1;

        /// <summary>"s"</summary>
        internal const int SINGLE_LINE = 1<<2;

        /// <summary>"m"</summary>
        internal const int MULTIPLE_LINES = 1<<3;

        /// <summary>"x"</summary>
        internal const int EXTENDED_COMMENT = 1<<4;

        /// <summary>This option redefines <span><c>\d \D \w \W \s \S</c></span>.</summary>
        /// <seealso cref="RegularExpression"/>
        /// <seealso cref="SetPattern"/>
        /// <seealso cref="UNICODE_WORD_BOUNDARY"/>
        internal const int USE_UNICODE_CATEGORY = 1<<5;

        // "u"
        /// <summary>
        /// An option.
        /// This enables to process locale-independent word boundary for <span><c>\b \B \&lt; \></c></span>.
        /// By default, the engine considers a position between a word character
        /// (<span><c>\w</c></span>) and a non word character
        /// is a word boundary.
        /// By this option, the engine checks word boundaries with the method of
        /// 'Unicode Regular Expression Guidelines' Revision 4.
        /// </summary>
        /// <seealso cref="RegularExpression"/>
        /// <seealso cref="SetPattern"/>
        internal const int UNICODE_WORD_BOUNDARY = 1<<6;

        // "w"
        /// <summary>"H"</summary>
        internal const int PROHIBIT_HEAD_CHARACTER_OPTIMIZATION = 1<<7;

        /// <summary>"F"</summary>
        internal const int PROHIBIT_FIXED_STRING_OPTIMIZATION = 1<<8;

        /// <summary>"X". XML Schema mode.</summary>
        internal const int XMLSCHEMA_MODE = 1<<9;

        /// <summary>",".</summary>
        internal const int SPECIAL_COMMA = 1<<10;

        /// <summary>"b". Allow unrecognized block names; treat as '.'.</summary>
        internal const int ALLOW_UNRECOGNIZED_BLOCK_NAME = 1<<11;

        /// <summary>"h". New rule about '-' in schema 1.1.</summary>
        internal const int HYPHEN_IN_SCHEMA_11 = 1<<12;

        private static bool IsSet(int options, int flag)
        {
            return (options & flag) == flag;
        }

        /// <summary>Creates a new RegularExpression instance.</summary>
        /// <param name="regex">a regular expression</param>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        public RegularExpression(string regex) : this(regex, null, CultureInfo.CurrentCulture) // PORT: Java default locale
        {
        }

        /// <summary>Creates a new RegularExpression instance with options.</summary>
        /// <param name="regex">a regular expression</param>
        /// <param name="options">a string of options consisted of "i" "m" "s" "u" "w" "," "X" or null</param>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        public RegularExpression(string regex, string options)
        {
            this.SetPattern(regex, options, CultureInfo.CurrentCulture); // PORT: Java default locale
        }

        /// <summary>Creates a new RegularExpression instance with options.</summary>
        /// <param name="regex">a regular expression pattern</param>
        /// <param name="options">a string of options consisted of "i" "m" "s" "u" "w" "," "X" or null</param>
        /// <param name="locale">value of the desired locale or null</param>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        /// <seealso cref="CultureInfo"/>
        public RegularExpression(string regex, string options, CultureInfo locale)
        {
            this.SetPattern(regex, options, locale);
        }

        public RegularExpression(string regex, string options, CultureInfo locale, short datatypeXMLVersion)
        {
            this.SetPattern(regex, options, locale, datatypeXMLVersion);
        }

        internal RegularExpression(string regex, Token tok, int parens, bool hasBackReferences, int options)
        {
            this.regex = regex;
            this.tokentree = tok;
            this.nofparen = parens;
            this.options = options;
            this.hasBackReferences = hasBackReferences;
        }

        /// <summary>Set a new regular expression pattern with the provided Locale.</summary>
        /// <param name="newPattern">a new regular expression pattern</param>
        /// <param name="locale">value of the desired locale or null</param>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        /// <seealso cref="CultureInfo"/>
        public virtual void SetPattern(string newPattern, CultureInfo locale)
        {
            this.SetPattern(newPattern, this.options, locale, Constants.XML_VERSION_1_0);
        }

        /// <summary>Set a new regular expression pattern with the provided options and Locale.</summary>
        /// <param name="newPattern">a new regular expression pattern</param>
        /// <param name="options">an int value representation of regular expression options</param>
        /// <param name="locale">value of the desired locale or null</param>
        /// <param name="datatypeXMLVersion">the XML version whose rules the datatypes use</param>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        /// <seealso cref="CultureInfo"/>
        private void SetPattern(string newPattern, int options, CultureInfo locale, short datatypeXMLVersion)
        {
            this.regex = newPattern;
            this.options = options;
            RegexParser rp = RegularExpression.IsSet(this.options, RegularExpression.XMLSCHEMA_MODE)
                             ? new ParserForXMLSchema(locale, datatypeXMLVersion) : new RegexParser(locale);
            this.tokentree = rp.Parse(this.regex, this.options);
            this.nofparen = rp.parennumber;
            this.hasBackReferences = rp.hasBackReferences;

            this.operations = null;
            this.context = null;
        }

        /// <summary>Set a new regular expression pattern with the provided options and the default locale.</summary>
        /// <param name="newPattern">a new regular expression pattern</param>
        /// <param name="options">a string of options consisted of "i" "m" "s" "u" "w" "," "X" or null</param>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        /// <seealso cref="CultureInfo.GetDefault"/>
        public virtual void SetPattern(string newPattern, string options)
        {
            this.SetPattern(newPattern, options, CultureInfo.CurrentCulture);
        }

        /// <summary>Set a new regular expression pattern with the provided options and Locale.</summary>
        /// <param name="newPattern">a new regular expression pattern</param>
        /// <param name="options">a string of options consisted of "i" "m" "s" "u" "w" "," "X" or null</param>
        /// <param name="locale">value of the desired locale or null</param>
        /// <exception cref="ParseException">if regex is not conforming to the syntax</exception>
        /// <seealso cref="CultureInfo"/>
        public virtual void SetPattern(string newPattern, string options, CultureInfo locale)
        {
            this.SetPattern(newPattern, REUtil.ParseOptions(options), locale, Constants.XML_VERSION_1_0);
        }

        public virtual void SetPattern(string newPattern, string options, CultureInfo locale, short datatypeXMLVersion)
        {
            this.SetPattern(newPattern, REUtil.ParseOptions(options), locale, datatypeXMLVersion);
        }

        /// <summary>Returns the regular expression pattern.</summary>
        /// <returns>the regular expression pattern</returns>
        public virtual string Pattern
        {
            get
            {
                return this.regex;
            }
            // <summary>Set a new regular expression pattern with the default Locale.</summary>
            // <param name="newPattern">a new regular expression pattern</param>
            // <exception cref="ParseException">if regex is not conforming to the syntax</exception>
            set
            {
                this.SetPattern(value, CultureInfo.CurrentCulture);
            }
        }

        /// <summary>Represents this instance in String.</summary>
        public override string ToString()
        {
            return this.tokentree.ToString(this.options);
        }

        /// <summary>
        /// Returns a string representation of the regular expression's options.
        ///
        /// The order of letters in it may be different from a string specified
        /// in a constructor or <c>setPattern()</c>.
        /// </summary>
        /// <returns>a string representation of the regular expression's options</returns>
        /// <seealso cref="RegularExpression"/>
        /// <seealso cref="SetPattern"/>
        public virtual string Options
        {
            get
            {
                return REUtil.CreateOptionString(this.options);
            }
        }

        /// <summary>Return true if patterns are the same and the options are equivalent.</summary>
        /// <returns>true if patterns are the same and the options are equivalent</returns>
        public override bool Equals(object obj)
        {
            if (obj == null)  return false;
            if (!(obj is RegularExpression))
                return false;
            RegularExpression r = (RegularExpression)obj;
            return this.regex.Equals(r.regex, StringComparison.Ordinal) && this.options == r.options;
        }

        internal virtual bool Equals(string pattern, int options)
        {
            return this.regex.Equals(pattern, StringComparison.Ordinal) && this.options == options;
        }

        public override int GetHashCode()
        {
            return (this.regex+"/"+this.Options).JavaHashCode();
        }

        /// <summary>
        /// Return the number of regular expression groups.
        /// This method returns 1 when the regular expression has no capturing-parenthesis.
        /// </summary>
        public virtual int NumberOfGroups
        {
            get
            {
                return this.nofparen;
            }
        }

        // ================================================================
        private const int WT_IGNORE = 0;

        private const int WT_LETTER = 1;

        private const int WT_OTHER = 2;

        private static int GetWordType0(char ch, int opts)
        {
            if (!IsSet(opts, UNICODE_WORD_BOUNDARY)) {
                if (IsSet(opts, USE_UNICODE_CATEGORY)) {
                    return (Token.GetRange("IsWord", true).Match(ch)) ? WT_LETTER : WT_OTHER;
                }
                return IsWordChar(ch) ? WT_LETTER : WT_OTHER;
            }

            switch (JavaCharacter.GetType(ch)) {
            case JavaCharacter.UPPERCASE_LETTER:      // L
            case JavaCharacter.LOWERCASE_LETTER:      // L
            case JavaCharacter.TITLECASE_LETTER:      // L
            case JavaCharacter.MODIFIER_LETTER:       // L
            case JavaCharacter.OTHER_LETTER:          // L
            case JavaCharacter.LETTER_NUMBER:         // N
            case JavaCharacter.DECIMAL_DIGIT_NUMBER:  // N
            case JavaCharacter.OTHER_NUMBER:          // N
            case JavaCharacter.COMBINING_SPACING_MARK: // Mc
                return WT_LETTER;

            case JavaCharacter.FORMAT:                // Cf
            case JavaCharacter.NON_SPACING_MARK:      // Mn
            case JavaCharacter.ENCLOSING_MARK:        // Mc
                return WT_IGNORE;

            case JavaCharacter.CONTROL:               // Cc
                switch (ch) {
                case '\t':
                case '\n':
                case '\u000B':
                case '\f':
                case '\r':
                    return WT_OTHER;
                default:
                    return WT_IGNORE;
                }

            default:
                return WT_OTHER;
            }
        }

        // ================================================================
        internal const int LINE_FEED = 0x000A;

        internal const int CARRIAGE_RETURN = 0x000D;

        internal const int LINE_SEPARATOR = 0x2028;

        internal const int PARAGRAPH_SEPARATOR = 0x2029;

        private static bool IsEOLChar(int ch)
        {
            return ch == LINE_FEED || ch == CARRIAGE_RETURN || ch == LINE_SEPARATOR
            || ch == PARAGRAPH_SEPARATOR;
        }

        private static bool IsWordChar(int ch)
        {
            // Legacy word characters
            if (ch == '_')  return true;
            if (ch < '0')  return false;
            if (ch > 'z')  return false;
            if (ch <= '9')  return true;
            if (ch < 'A')  return false;
            if (ch <= 'Z')  return true;
            if (ch < 'a')  return false;
            return true;
        }

        private static bool MatchIgnoreCase(int chardata, int ch)
        {
            if (chardata == ch)  return true;
            if (chardata > 0xffff || ch > 0xffff)  return false;
            char uch1 = char.ToUpperInvariant((char)chardata);
            char uch2 = char.ToUpperInvariant((char)ch);
            if (uch1 == uch2)  return true;
            return char.ToLowerInvariant(uch1) == char.ToLowerInvariant(uch2);
        }
    }
}
