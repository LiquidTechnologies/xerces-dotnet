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
// (org/apache/xml/serialize/EncodingInfo.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>This class represents an encoding.</summary>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public class EncodingInfo
    {
        // name of encoding as registered with IANA;
        // preferably a MIME name, but aliases are fine too.
        internal string ianaName;

        internal string javaName;

        internal int lastPrintable;

        // The CharsetEncoder with which we test unusual characters.
        // PORT: Java finds java.nio.charset.CharsetEncoder (or sun.io.CharToByteConverter) by
        // reflection; the port uses Compat JavaCharsetEncoder.
        internal JavaCharsetEncoder fCharsetEncoder = null;

        // Is the charset encoder usable or available.
        internal bool fHaveTriedCharsetEncoder = false;

        /// <summary>Creates new <c>EncodingInfo</c> instance.</summary>
        /// <param name="ianaName">name of encoding as registered with IANA (preferably a MIME name, but aliases are fine too)</param>
        /// <param name="javaName">not actually used</param>
        /// <param name="lastPrintable">the integer value of the last printable char in the character encoding</param>
        public EncodingInfo(string ianaName, string javaName, int lastPrintable)
        {
            this.ianaName = ianaName;
            this.javaName = EncodingMap.GetIANA2JavaMapping(ianaName);
            this.lastPrintable = lastPrintable;
        }

        /// <summary>Returns a MIME charset name of this encoding.</summary>
        /// <returns>a string value of the MIME charset name for this encoding</returns>
        public virtual string IANAName
        {
            get
            {
                return this.ianaName;
            }
        }

        /// <summary>
        /// Returns a writer for this encoding based on
        /// an output stream.
        /// </summary>
        /// <param name="output">the output stream to use</param>
        /// <returns>a suitable writer</returns>
        /// <exception cref="ArgumentException">if there is no convertor to support this encoding</exception>
        public virtual TextWriter GetWriter(Stream output)
        {
            // this should always be true!
            if (javaName != null)
                return JavaWriters.OutputStreamWriter(output, javaName);
            javaName = EncodingMap.GetIANA2JavaMapping(ianaName);
            if(javaName == null)
                // use UTF-8 as preferred encoding
                return JavaWriters.OutputStreamWriter(output, "UTF8");
            return JavaWriters.OutputStreamWriter(output, javaName);
        }

        /// <summary>Checks whether the specified character is printable or not in this encoding.</summary>
        /// <param name="ch">a code point (0-0x10ffff)</param>
        /// <returns>true if the char is printable with this encoding</returns>
        public virtual bool IsPrintable(char ch)
        {
            if (ch <= this.lastPrintable) {
                return true;
            }
            return IsPrintable0(ch);
        }

        /// <summary>
        /// Checks whether the specified character is printable or not in this encoding.
        /// This method accomplishes this using a java.nio.CharsetEncoder. If NIO isn't
        /// available it will attempt use a sun.io.CharToByteConverter.
        /// </summary>
        /// <param name="ch">a code point (0-0x10ffff)</param>
        /// <returns>true if the char is printable with this encoding</returns>
        private bool IsPrintable0(char ch)
        {
            // Attempt to get a CharsetEncoder for this encoding.
            if (fCharsetEncoder == null && !fHaveTriedCharsetEncoder) {
                try {
                    fCharsetEncoder = JavaCharsetEncoder.ForName(javaName);
                }
                catch (Exception) {
                    // don't try it again...
                    fHaveTriedCharsetEncoder = true;
                }
            }
            // Attempt to use the CharsetEncoder to determine whether the character is printable.
            if (fCharsetEncoder != null) {
                return fCharsetEncoder.CanEncode(ch);
            }
            return false;
        }

        /// <summary>Checks that a charset is recognized by this JDK.</summary>
        /// <param name="name">the charset name</param>
        /// <exception cref="ArgumentException">if the charset name is not recognized by the JDK</exception>
        public static void TestJavaEncodingName(string name)
        {
            // PORT: Java decodes a test string with the charset; looking the charset up performs the same check.
            JavaCharset.ForName(name);
        }
    }
}
