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
// (org/apache/xml/serialize/Encodings.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Provides information about encodings. Depends on the Java runtime
    /// to provides writers for the different encodings, but can be used
    /// to override encoding names and provide the last printable character
    /// for each encoding.
    /// </summary>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public class Encodings
    {
        /// <summary>The last printable character for unknown encodings.</summary>
        internal const int DEFAULT_LAST_PRINTABLE = 0x7F;

        // last printable character for Unicode-compatible encodings
        internal const int LAST_PRINTABLE_UNICODE = 0xffff;

        // unicode-compliant encodings; can express plane 0
        internal static readonly string[] UNICODE_ENCODINGS = {
        "Unicode", "UnicodeBig", "UnicodeLittle", "GB2312", "UTF8", "UTF-16",
    };

        // default (Java) encoding if none supplied:
        internal const string DEFAULT_ENCODING = "UTF8";

        // note that the size of this Hashtable
        // is bounded by the number of encodings recognized by EncodingMap;
        // therefore it poses no static mutability risk.
        internal static Hashtable _encodings = new Hashtable();

        /// <param name="encoding">a MIME charset name, or null</param>
        internal static EncodingInfo GetEncodingInfo(string encoding, bool allowJavaNames)
        {
            EncodingInfo eInfo = null;
            if (encoding == null) {
                if((eInfo = (EncodingInfo)_encodings[DEFAULT_ENCODING]) != null)
                    return eInfo;
                eInfo = new EncodingInfo(EncodingMap.GetJava2IANAMapping(DEFAULT_ENCODING), DEFAULT_ENCODING, LAST_PRINTABLE_UNICODE);
                _encodings[DEFAULT_ENCODING] = eInfo;
                return eInfo;
            }
            // need to convert it to upper case:
            encoding = encoding.ToUpperInvariant();
            string jName = EncodingMap.GetIANA2JavaMapping(encoding);
            if (jName == null) {
                // see if the encoding passed in is a Java encoding name.
                if (allowJavaNames) {
                    EncodingInfo.TestJavaEncodingName(encoding);
                    if ((eInfo = (EncodingInfo)_encodings[encoding]) != null)
                        return eInfo;
                    // is it known to be unicode-compliant?
                    int i1 = 0;
                    for(; i1<UNICODE_ENCODINGS.Length; i1++) {
                        if(UNICODE_ENCODINGS[i1].EqualsIgnoreCase(encoding)) {
                            eInfo = new EncodingInfo(EncodingMap.GetJava2IANAMapping(encoding), encoding, LAST_PRINTABLE_UNICODE);
                            break;
                        }
                    }
                    if(i1 == UNICODE_ENCODINGS.Length) {
                        eInfo = new EncodingInfo(EncodingMap.GetJava2IANAMapping(encoding), encoding, DEFAULT_LAST_PRINTABLE);
                    }
                    _encodings[encoding] = eInfo;
                    return eInfo;
                }
                throw new ArgumentException(encoding);
            }
            if ((eInfo = (EncodingInfo)_encodings[jName]) != null)
                return eInfo;
            // have to create one...
            // is it known to be unicode-compliant?
            int i=0;
            for(; i<UNICODE_ENCODINGS.Length; i++) {
                if(UNICODE_ENCODINGS[i].EqualsIgnoreCase(jName)) {
                    eInfo = new EncodingInfo(encoding, jName, LAST_PRINTABLE_UNICODE);
                    break;
                }
            }
            if(i == UNICODE_ENCODINGS.Length) {
                eInfo = new EncodingInfo(encoding, jName, DEFAULT_LAST_PRINTABLE);
            }
            _encodings[jName] = eInfo;
            return eInfo;
        }

        internal const string JIS_DANGER_CHARS = "\\\u007e\u007f\u00a2\u00a3\u00a5\u00ac"
    +"\u2014\u2015\u2016\u2026\u203e\u203e\u2225\u222f\u301c"
    +"\uff3c\uff5e\uffe0\uffe1\uffe2\uffe3";
    }
}
