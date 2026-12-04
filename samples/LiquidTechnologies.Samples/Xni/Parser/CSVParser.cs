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
// (xni/parser/CSVParser.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Parsers;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Samples.Xni.Parser
{
    /// <summary>
    /// This parser class implements a SAX parser that can parse simple
    /// comma-separated value (CSV) files.
    /// </summary>
    public class CSVParser : AbstractSAXParser
    {
        //
        // Constructors
        //
        /// <summary>Constructs a SAX like parser using the CSV configuration.</summary>
        public CSVParser() : base(new CSVConfiguration())
        {
        }

        // <init>()
    }
}
