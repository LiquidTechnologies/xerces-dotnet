/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: ParserConfigurationException.java 569981 2007-08-27 03:59:07Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/parsers/ParserConfigurationException.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers
{
    /// <summary>Indicates a serious configuration error.</summary>
    public class ParserConfigurationException : Exception
    {
        /// <summary>
        /// Create a new <c>ParserConfigurationException</c> with no
        /// detail message.
        /// </summary>
        public ParserConfigurationException() : base()
        {
        }

        /// <summary>
        /// Create a new <c>ParserConfigurationException</c> with
        /// the <c>String</c> specified as an error message.
        /// </summary>
        /// <param name="msg">The error message for the exception.</param>
        public ParserConfigurationException(string? msg) : base(msg)
        {
        }
    }
}
