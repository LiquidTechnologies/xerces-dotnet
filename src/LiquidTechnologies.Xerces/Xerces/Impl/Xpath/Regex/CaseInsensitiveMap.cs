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
// (org/apache/xerces/impl/xpath/regex/CaseInsensitiveMap.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    internal sealed class CaseInsensitiveMap
    {
        private static int CHUNK_SHIFT = 10;

        /* 2^10 = 1k */
        private static int CHUNK_SIZE = (1<<CHUNK_SHIFT);

        private static int CHUNK_MASK = (CHUNK_SIZE-1);

        private static int INITIAL_CHUNK_COUNT = 64;

        /* up to 0xFFFF */
        private static int[][][] caseInsensitiveMap;

        private static int LOWER_CASE_MATCH = 1;

        private static int UPPER_CASE_MATCH = 2;

        static CaseInsensitiveMap()
        {
            BuildCaseInsensitiveMap();
        }

        /// <summary>
        /// Return a list of code point characters (not including the input value)
        ///  that can be substituted in a case insensitive match
        /// </summary>
        public static int[] Get(int codePoint)
        {
            return (codePoint < 0x10000) ? GetMapping(codePoint) : null;
        }

        private static int[] GetMapping(int codePoint)
        {
            int chunk = codePoint >>> CHUNK_SHIFT;
            int offset = codePoint & CHUNK_MASK;

            return caseInsensitiveMap[chunk][offset];
        }

        private static void BuildCaseInsensitiveMap()
        {
            caseInsensitiveMap = JavaArrays.NewArray<int[]>(INITIAL_CHUNK_COUNT, CHUNK_SIZE);
            int lc, uc;
            for (int i=0; i<0x10000; i++) {
                lc = char.ToLowerInvariant((char) i);
                uc = char.ToUpperInvariant((char) i);

                // lower/upper case value is not the same as code point
                if (lc != uc || lc != i) {
                    int[] map = new int[2];
                    int index = 0;

                    if (lc != i) {
                        map[index++] = lc;
                        map[index++] = LOWER_CASE_MATCH;
                        int[] lcMap = GetMapping(lc);
                        if (lcMap != null) {
                            map = UpdateMap(i, map, lc, lcMap, LOWER_CASE_MATCH);
                        }
                    }

                    if (uc != i) {
                        if (index == map.Length) {
                            map = ExpandMap(map, 2);
                        }
                        map[index++] = uc;
                        map[index++] = UPPER_CASE_MATCH;
                        int[] ucMap = GetMapping(uc);
                        if (ucMap != null) {
                            map = UpdateMap(i, map, uc, ucMap, UPPER_CASE_MATCH);
                        }
                    }

                    Set(i, map);
                }
            }
        }

        private static int[] ExpandMap(int[] srcMap, int expandBy)
        {
            int oldLen = srcMap.Length;
            int[] newMap = new int[oldLen + expandBy];

            Array.Copy(srcMap, 0, newMap, 0, oldLen);
            return newMap;
        }

        private static void Set(int codePoint, int[] map)
        {
            int chunk = codePoint >>> CHUNK_SHIFT;
            int offset = codePoint & CHUNK_MASK;

            caseInsensitiveMap[chunk][offset] = map;
        }

        private static int[] UpdateMap(int codePoint, int[] codePointMap, int ciCodePoint, int[] ciCodePointMap, int matchType)
        {
            for (int i=0; i<ciCodePointMap.Length; i+=2) {
                int c = ciCodePointMap[i];
                int[] cMap = GetMapping(c);
                if (cMap != null) {
                    if (Contains(cMap, ciCodePoint, matchType)) {
                        if (!Contains(cMap, codePoint)) {
                            cMap = ExpandAndAdd(cMap, codePoint, matchType);
                            Set(c, cMap);
                        }
                        if (!Contains(codePointMap, c)) {
                            codePointMap = ExpandAndAdd(codePointMap, c,matchType);
                        }
                    }
                }
            }

            if (!Contains(ciCodePointMap, codePoint)) {
                ciCodePointMap = ExpandAndAdd(ciCodePointMap, codePoint, matchType);
                Set(ciCodePoint, ciCodePointMap);
            }

            return codePointMap;
        }

        private static bool Contains(int[] map, int codePoint)
        {
            for (int i=0; i<map.Length; i += 2) {
                if (map[i] == codePoint) {
                    return true;
                }
            }
            return false;
        }

        private static bool Contains(int[] map, int codePoint, int matchType)
        {
            for (int i=0; i<map.Length; i += 2) {
                if (map[i] == codePoint && map[i+1] == matchType) {
                    return true;
                }
            }
            return false;
        }

        private static int[] ExpandAndAdd(int[] srcMap, int codePoint, int matchType)
        {
            int oldLen = srcMap.Length;
            int[] newMap = new int[oldLen + 2];

            Array.Copy(srcMap, 0, newMap, 0, oldLen);
            newMap[oldLen] = codePoint;
            newMap[oldLen+1] = matchType;
            return newMap;
        }
    }
}
