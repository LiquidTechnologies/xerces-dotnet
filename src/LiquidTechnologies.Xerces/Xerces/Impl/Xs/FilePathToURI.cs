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
// (org/apache/xerces/impl/xs/FilePathToURI.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    internal sealed class FilePathToURI
    {
        // which ASCII characters need to be escaped
        private static bool[] gNeedEscaping = new bool[128];

        // the first hex character if a character needs to be escaped
        private static char[] gAfterEscaping1 = new char[128];

        // the second hex character if a character needs to be escaped
        private static char[] gAfterEscaping2 = new char[128];

        private static char[] gHexChs = {'0', '1', '2', '3', '4', '5', '6', '7',
                                     '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};

        // initialize the above 3 arrays
        static FilePathToURI()
        {
            for (int i = 0; i <= 0x1f; i++) {
                gNeedEscaping[i] = true;
                gAfterEscaping1[i] = gHexChs[i >> 4];
                gAfterEscaping2[i] = gHexChs[i & 0xf];
            }
            gNeedEscaping[0x7f] = true;
            gAfterEscaping1[0x7f] = '7';
            gAfterEscaping2[0x7f] = 'F';
            char[] escChs = {' ', '<', '>', '#', '%', '"', '{', '}',
                             '|', '\\', '^', '~', '[', ']', '`'};
            int len = escChs.Length;
            char ch;
            for (int i = 0; i < len; i++) {
                ch = escChs[i];
                gNeedEscaping[ch] = true;
                gAfterEscaping1[ch] = gHexChs[ch >> 4];
                gAfterEscaping2[ch] = gHexChs[ch & 0xf];
            }
        }

        private FilePathToURI()
        {
        }

        // To escape a file path to a URI, by using %HH to represent
        // special ASCII characters: 0x00~0x1F, 0x7F, ' ', '<', '>', '#', '%'
        // and '"' and non-ASCII characters (whose value >= 128).
        public static string Filepath2URI(string path)
        {
            // return null if path is null.
            if (path == null)
                return null;

            char separator = System.IO.Path.DirectorySeparatorChar;
            path = path.Replace(separator, '/');

            int len = path.Length, ch;
            StringBuilder buffer = new StringBuilder(len*3);
            buffer.Append("file://");
            // change C:/blah to /C:/blah
            if (len >= 2 && path[1] == ':') {
                ch = char.ToUpperInvariant(path[0]);
                if (ch >= 'A' && ch <= 'Z') {
                    buffer.Append('/');
                }
            }

            // for each character in the path
            int i = 0;
            for (; i < len; i++) {
                ch = path[i];
                // if it's not an ASCII character, break here, and use UTF-8 encoding
                if (ch >= 128)
                    break;
                if (gNeedEscaping[ch]) {
                    buffer.Append('%');
                    buffer.Append(gAfterEscaping1[ch]);
                    buffer.Append(gAfterEscaping2[ch]);
                    // record the fact that it's escaped
                }
                else {
                    buffer.Append((char)ch);
                }
            }

            // we saw some non-ascii character
            if (i < len) {
                // get UTF-8 bytes for the remaining sub-string
                sbyte[] bytes = null;
                sbyte b;
                try {
                    bytes = path.Substring(i).GetBytes("UTF-8");
                } catch (ArgumentException) {
                    // should never happen
                    return path;
                }
                len = bytes.Length;

                // for each byte
                for (i = 0; i < len; i++) {
                    b = bytes[i];
                    // for non-ascii character: make it positive, then escape
                    if (b < 0) {
                        ch = b + 256;
                        buffer.Append('%');
                        buffer.Append(gHexChs[ch >> 4]);
                        buffer.Append(gHexChs[ch & 0xf]);
                    }
                    else if (gNeedEscaping[b]) {
                        buffer.Append('%');
                        buffer.Append(gAfterEscaping1[b]);
                        buffer.Append(gAfterEscaping2[b]);
                    }
                    else {
                        buffer.Append((char)b);
                    }
                }
            }

            return buffer.ToString();
        }
    }
}
