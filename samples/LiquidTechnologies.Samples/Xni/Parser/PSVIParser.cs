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
// (xni/parser/PSVIParser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Parsers;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Samples.Xni.Parser
{
    /// <summary>
    /// This parser class implements a SAX parser that includes DTDValidator, NamespaceBinder
    /// XMLSchemaValidator and PSVI writer in the pipeline. The parser generates output in
    /// psvi_output.xml file.
    /// <strong>Note:</strong> PSVI follow as a consequence of validation and/or assessment, thus
    /// the following features must be turned on:
    /// <ul>
    /// <li>http://xml.org/sax/features/namespaces</li>
    /// <li>http://xml.org/sax/features/validation</li>
    /// <li>http://apache.org/xml/features/validation/schema</li>
    /// </ul>
    /// </summary>
    public class PSVIParser : AbstractSAXParser
    {
        //
        // Constructors
        //
        /// <summary>Constructs a SAX like parser using the PSVI configuration.</summary>
        public PSVIParser() : base(new PSVIConfiguration())
        {
        }

        // <init>()
    }
}
