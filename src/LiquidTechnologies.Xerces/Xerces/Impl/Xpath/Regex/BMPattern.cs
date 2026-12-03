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
// (org/apache/xerces/impl/xpath/regex/BMPattern.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    /// <summary>Boyer-Moore searcher.</summary>
    public class BMPattern
    {
        internal readonly char[] pattern;

        internal readonly int[] shiftTable;

        internal readonly bool ignoreCase;

        public BMPattern(string pat, bool ignoreCase) : this(pat, 256, ignoreCase)
        {
        }

        public BMPattern(string pat, int tableSize, bool ignoreCase)
        {
            this.pattern = pat.ToCharArray();
            this.shiftTable = new int[tableSize];
            this.ignoreCase = ignoreCase;

            int length = pattern.Length;
            for (int i = 0;  i < this.shiftTable.Length;  i ++)
                this.shiftTable[i] = length;

            for (int i = 0;  i < length;  i ++) {
                char ch = this.pattern[i];
                int diff = length-i-1;
                int index = ch % this.shiftTable.Length;
                if (diff < this.shiftTable[index])
                    this.shiftTable[index] = diff;
                if (this.ignoreCase) {
                    ch = char.ToUpperInvariant(ch);
                    index = ch % this.shiftTable.Length;
                    if (diff < this.shiftTable[index])
                        this.shiftTable[index] = diff;
                    ch = char.ToLowerInvariant(ch);
                    index = ch % this.shiftTable.Length;
                    if (diff < this.shiftTable[index])
                        this.shiftTable[index] = diff;
                }
            }
        }

        /// <returns>-1 if <var>iterator</var> does not contain this pattern.</returns>
        public virtual int Matches(CharacterIterator iterator, int start, int limit)
        {
            if (this.ignoreCase)  return this.MatchesIgnoreCase(iterator, start, limit);
            int plength = this.pattern.Length;
            if (plength == 0)  return start;
            int index = start+plength;
            while (index <= limit) {
                int pindex = plength;
                int nindex = index+1;
                char ch;
                do {
                    if ((ch = iterator.SetIndex(--index)) != this.pattern[--pindex])
                        break;
                    if (pindex == 0)
                        return index;
                } while (pindex > 0);
                index += this.shiftTable[ch % this.shiftTable.Length]+1;
                if (index < nindex)  index = nindex;
            }
            return -1;
        }

        /// <returns>-1 if <var>str</var> does not contain this pattern.</returns>
        public virtual int Matches(string str, int start, int limit)
        {
            if (this.ignoreCase)  return this.MatchesIgnoreCase(str, start, limit);
            int plength = this.pattern.Length;
            if (plength == 0)  return start;
            int index = start+plength;
            while (index <= limit) {
                //System.err.println("Starts at "+index);
                int pindex = plength;
                int nindex = index+1;
                char ch;
                do {
                    if ((ch = str[--index]) != this.pattern[--pindex])
                        break;
                    if (pindex == 0)
                        return index;
                } while (pindex > 0);
                index += this.shiftTable[ch % this.shiftTable.Length]+1;
                if (index < nindex)  index = nindex;
            }
            return -1;
        }

        /// <param name="chars">the chars to check</param>
        /// <param name="start">the start position</param>
        /// <param name="limit">the limit of the chars to check</param>
        /// <returns>-1 if <var>chars</var> does not contain this pattern.</returns>
        public virtual int Matches(char[] chars, int start, int limit)
        {
            if (this.ignoreCase)  return this.MatchesIgnoreCase(chars, start, limit);
            int plength = this.pattern.Length;
            if (plength == 0)  return start;
            int index = start+plength;
            while (index <= limit) {
                //System.err.println("Starts at "+index);
                int pindex = plength;
                int nindex = index+1;
                char ch;
                do {
                    if ((ch = chars[--index]) != this.pattern[--pindex])
                        break;
                    if (pindex == 0)
                        return index;
                } while (pindex > 0);
                index += this.shiftTable[ch % this.shiftTable.Length]+1;
                if (index < nindex)  index = nindex;
            }
            return -1;
        }

        internal virtual int MatchesIgnoreCase(CharacterIterator iterator, int start, int limit)
        {
            int plength = this.pattern.Length;
            if (plength == 0)  return start;
            int index = start+plength;
            while (index <= limit) {
                int pindex = plength;
                int nindex = index+1;
                char ch;
                do {
                    char ch1 = ch = iterator.SetIndex(--index);
                    char ch2 = this.pattern[--pindex];
                    if (ch1 != ch2) {
                        ch1 = char.ToUpperInvariant(ch1);
                        ch2 = char.ToUpperInvariant(ch2);
                        if (ch1 != ch2 && char.ToLowerInvariant(ch1) != char.ToLowerInvariant(ch2))
                            break;
                    }
                    if (pindex == 0)
                        return index;
                } while (pindex > 0);
                index += this.shiftTable[ch % this.shiftTable.Length]+1;
                if (index < nindex)  index = nindex;
            }
            return -1;
        }

        internal virtual int MatchesIgnoreCase(string text, int start, int limit)
        {
            int plength = this.pattern.Length;
            if (plength == 0)  return start;
            int index = start+plength;
            while (index <= limit) {
                int pindex = plength;
                int nindex = index+1;
                char ch;
                do {
                    char ch1 = ch = text[--index];
                    char ch2 = this.pattern[--pindex];
                    if (ch1 != ch2) {
                        ch1 = char.ToUpperInvariant(ch1);
                        ch2 = char.ToUpperInvariant(ch2);
                        if (ch1 != ch2 && char.ToLowerInvariant(ch1) != char.ToLowerInvariant(ch2))
                            break;
                    }
                    if (pindex == 0)
                        return index;
                } while (pindex > 0);
                index += this.shiftTable[ch % this.shiftTable.Length]+1;
                if (index < nindex)  index = nindex;
            }
            return -1;
        }

        internal virtual int MatchesIgnoreCase(char[] chars, int start, int limit)
        {
            int plength = this.pattern.Length;
            if (plength == 0)  return start;
            int index = start+plength;
            while (index <= limit) {
                int pindex = plength;
                int nindex = index+1;
                char ch;
                do {
                    char ch1 = ch = chars[--index];
                    char ch2 = this.pattern[--pindex];
                    if (ch1 != ch2) {
                        ch1 = char.ToUpperInvariant(ch1);
                        ch2 = char.ToUpperInvariant(ch2);
                        if (ch1 != ch2 && char.ToLowerInvariant(ch1) != char.ToLowerInvariant(ch2))
                            break;
                    }
                    if (pindex == 0)
                        return index;
                } while (pindex > 0);
                index += this.shiftTable[ch % this.shiftTable.Length]+1;
                if (index < nindex)  index = nindex;
            }
            return -1;
        }

        /*
        public static void main(String[] argv) {
        try {
        int[] shiftTable = new int[256];
        initializeBoyerMoore(argv[0], shiftTable, true);
        int o = -1;
        CharacterIterator ite = new java.text.StringCharacterIterator(argv[1]);
        long start = System.currentTimeMillis();
        //for (int i = 0;  i < 10000;  i ++)
        o = searchIgnoreCasesWithBoyerMoore(ite, 0, argv[0], shiftTable);
        start = System.currentTimeMillis()-start;
        System.out.println("Result: "+o+", Elapsed: "+start);
        } catch (Exception ex) {
        ex.printStackTrace();
        }
        }*/
    }
}
