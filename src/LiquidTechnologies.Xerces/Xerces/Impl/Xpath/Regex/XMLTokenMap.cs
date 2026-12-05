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
// (org/apache/xerces/impl/xpath/regex/XMLTokenMap.java, commit d1046958).

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    internal sealed class XMLTokenMap : RangeTokenMap
    {
        private Hashtable ranges;

        private Hashtable ranges2;

        private XMLTokenMap()
        {
            CreateRanges();
        }

        internal static RangeTokenMap Instance()
        {
            return new XMLTokenMap();
        }

        private void CreateRanges()
        {
            ranges = new Hashtable();
            ranges2 = new Hashtable();

            Token tok = Token.CreateRange();
            REUtil.SetupRange(tok, REConstants.SPACES);
            ranges["xml:isSpace"] = tok;
            ranges2["xml:isSpace"] = Token.ComplementRanges(tok);

            tok = Token.CreateRange();
            REUtil.SetupRange(tok, REConstants.DIGITS_INTS);
            ranges["xml:isDigit"] = tok;
            ranges2["xml:isDigit"] = Token.ComplementRanges(tok);

            /*
             * \w is defined by the XML Schema specification to be:
             * [#x0000-#x10FFFF]-[\p{P}\p{Z}\p{C}] (all characters except the set of "punctuation", "separator" and "other" characters)
             */
            tok = Token.CreateRange();
            tok.MergeRanges(Token.GetRange("P", true));
            tok.MergeRanges(Token.GetRange("Z", true));
            tok.MergeRanges(Token.GetRange("C", true));
            ranges2["xml:isWord"] = tok;
            ranges["xml:isWord"] = Token.ComplementRanges(tok);

            tok = Token.CreateRange();
            REUtil.SetupRange(tok, REConstants.NAMECHARS);
            ranges["xml:isNameChar"] = tok;
            ranges2["xml:isNameChar"] = Token.ComplementRanges(tok);

            tok = Token.CreateRange();
            REUtil.SetupRange(tok, REConstants.LETTERS);
            tok.AddRange('_', '_');
            tok.AddRange(':', ':');
            ranges["xml:isInitialNameChar"] = tok;
            ranges2["xml:isInitialNameChar"] = Token.ComplementRanges(tok);
        }

        public RangeToken Get(string name, bool positive)
        {
            return (positive ? (RangeToken)ranges[name]
                             : (RangeToken)ranges2[name]);
        }
    }
}
