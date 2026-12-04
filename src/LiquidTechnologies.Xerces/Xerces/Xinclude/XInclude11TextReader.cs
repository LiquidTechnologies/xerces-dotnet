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
// (org/apache/xerces/xinclude/XInclude11TextReader.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Xinclude
{
    /// <summary>
    /// This class is used for reading resources requested in &lt;include&gt; elements in
    /// XML 1.1 entities, when the parse attribute of the &lt;include&gt; element is "text".
    /// Using this class will open the location, detect the encoding, and discard the
    /// byte order mark, if applicable.
    /// </summary>
    /// <seealso cref="XIncludeHandler"/>
    public class XInclude11TextReader : XIncludeTextReader
    {
        /// <summary>Construct the XIncludeReader using the XMLInputSource and XIncludeHandler.</summary>
        /// <param name="source">The XMLInputSource to use.</param>
        /// <param name="handler">The XIncludeHandler to use.</param>
        /// <param name="bufferSize">The size of this text reader's buffer.</param>
        public XInclude11TextReader(XMLInputSource source, XIncludeHandler handler, int bufferSize) : base(source, handler, bufferSize)
        {
        }

        /// <summary>
        /// Returns true if the specified character is a valid XML character
        /// as per the rules of XML 1.1.
        /// </summary>
        /// <param name="ch">The character to check.</param>
        protected internal override bool IsValid(int ch)
        {
            return XML11Char.IsXML11Valid(ch);
        }
    }
}
