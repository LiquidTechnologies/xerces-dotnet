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
// (org/apache/xerces/impl/dv/xs/AnyURIDV.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Represent the schema type "anyURI"</summary>
    public class AnyURIDV : TypeValidator
    {
        private static readonly URI BASE_URI;

        static AnyURIDV()
        {
            // PORT: Java static initializer 1 of 2 (C# allows one static constructor).
            {
                    URI uri = null;
                    try {
                        uri = new URI("abc://def.ghi.jkl");
                    } catch (URI.MalformedURIException) {
                    }
                    BASE_URI = uri;
                }

            // initialize the above 3 arrays
            // PORT: Java static initializer 2 of 2 (C# allows one static constructor).
            {
                    for (int i = 0; i <= 0x1f; i++) {
                        gNeedEscaping[i] = true;
                        gAfterEscaping1[i] = gHexChs[i >> 4];
                        gAfterEscaping2[i] = gHexChs[i & 0xf];
                    }
                    gNeedEscaping[0x7f] = true;
                    gAfterEscaping1[0x7f] = '7';
                    gAfterEscaping2[0x7f] = 'F';
                    char[] escChs = {' ', '<', '>', '"', '{', '}',
                                     '|', '\\', '^', '~', '`'};
                    int len = escChs.Length;
                    char ch;
                    for (int i = 0; i < len; i++) {
                        ch = escChs[i];
                        gNeedEscaping[ch] = true;
                        gAfterEscaping1[ch] = gHexChs[ch >> 4];
                        gAfterEscaping2[ch] = gHexChs[ch & 0xf];
                    }
                }
        }

        // before we return string we have to make sure it is correct URI as per spec.
        // for some types (string and derived), they just return the string itself
        public override object GetActualValue(string content, ValidationContext context)
        {
            // According to XML Schema 1.1
            //
            // 3.3.17.1 Value Space
            //
            // The value space of anyURI is the set of finite-length sequences of
            // zero or more characters (as defined in [XML]) that match the Char
            // production from [XML].
            //
            // 3.3.17.2 Lexical Mapping
            //
            // The lexical space of anyURI is the set of finite-length sequences
            // of zero or more characters (as defined in [XML]) that match the
            // Char production from [XML].

            // Only for XML Schema 1.0
            if (!context.TypeValidatorHelper.IsXMLSchema11) {
                // check 3.2.17.c0 must: URI (rfc 2396/2723)
                try {
                    if( content.Length != 0 ) {
                        // encode special characters using XLink 5.4 algorithm
                        string encoded = Encode(content);
                        // Support for relative URLs
                        // According to Java 1.1: URLs may also be specified with a
                        // String and the URL object that it is related to.
                        new URI(BASE_URI, encoded );
                    }
                } catch (URI.MalformedURIException) {
                    throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "anyURI"});
                }
            }

            // REVISIT - XML Schema 1.0: do we need to return the new URI object?
            return content;
        }

        // which ASCII characters need to be escaped
        private static bool[] gNeedEscaping = new bool[128];

        // the first hex character if a character needs to be escaped
        private static char[] gAfterEscaping1 = new char[128];

        // the second hex character if a character needs to be escaped
        private static char[] gAfterEscaping2 = new char[128];

        private static char[] gHexChs = {'0', '1', '2', '3', '4', '5', '6', '7',
                                     '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};

        // To encode special characters in anyURI, by using %HH to represent
        // special ASCII characters: 0x00~0x1F, 0x7F, ' ', '<', '>', etc.
        // and non-ASCII characters (whose value >= 128).
        private static string Encode(string anyURI)
        {
            int len = anyURI.Length, ch;
            StringBuilder buffer = new StringBuilder(len*3);

            // for each character in the anyURI
            int i = 0;
            for (; i < len; i++) {
                ch = anyURI[i];
                // if it's not an ASCII character, break here, and use UTF-8 encoding
                if (ch >= 128)
                    break;
                if (gNeedEscaping[ch]) {
                    buffer.Append('%');
                    buffer.Append(gAfterEscaping1[ch]);
                    buffer.Append(gAfterEscaping2[ch]);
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
                    bytes = anyURI.Substring(i).GetBytes("UTF-8");
                } catch (ArgumentException) {
                    // should never happen
                    return anyURI;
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

            // If encoding happened, create a new string;
            // otherwise, return the orginal one.
            if (buffer.Length != len) {
                return buffer.ToString();
            }
            else {
                return anyURI;
            }
        }
    }
}
