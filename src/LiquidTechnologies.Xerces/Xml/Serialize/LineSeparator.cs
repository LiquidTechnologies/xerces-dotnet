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
// (org/apache/xml/serialize/LineSeparator.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <seealso cref="OutputFormat"/>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML. See the Xerces documentation for more information.")]
    public sealed class LineSeparator
    {
        /// <summary>Line separator for Unix systems (<c>\n</c>).</summary>
        public const string Unix = "\n";

        /// <summary>Line separator for Windows systems (<c>\r\n</c>).</summary>
        public const string Windows = "\r\n";

        /// <summary>Line separator for Macintosh systems (<c>\r</c>).</summary>
        public const string Macintosh = "\r";

        /// <summary>Line separator for the Web (<c>\n</c>).</summary>
        public const string Web = "\n";
    }
}
