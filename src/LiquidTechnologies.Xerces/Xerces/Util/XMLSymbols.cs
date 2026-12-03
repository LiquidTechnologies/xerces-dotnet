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
// (org/apache/xerces/util/XMLSymbols.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>All internalized xml symbols. They can be compared using "==".</summary>
    public class XMLSymbols
    {
        // public constructor.
        public XMLSymbols()
        {
        }

        //==========================
        // Commonly used strings
        //==========================
        /// <summary>The empty string.</summary>
        public const string EMPTY_STRING = "";

        //==========================
        // Namespace prefixes/uris
        //==========================
        /// <summary>The internalized "xml" prefix.</summary>
        public const string PREFIX_XML = "xml";

        /// <summary>The internalized "xmlns" prefix.</summary>
        public const string PREFIX_XMLNS = "xmlns";

        //==========================
        // DTD symbols
        //==========================
        /// <summary>Symbol: "ANY".</summary>
        public const string fANYSymbol = "ANY";

        /// <summary>Symbol: "CDATA".</summary>
        public const string fCDATASymbol = "CDATA";

        /// <summary>Symbol: "ID".</summary>
        public const string fIDSymbol = "ID";

        /// <summary>Symbol: "IDREF".</summary>
        public const string fIDREFSymbol = "IDREF";

        /// <summary>Symbol: "IDREFS".</summary>
        public const string fIDREFSSymbol = "IDREFS";

        /// <summary>Symbol: "ENTITY".</summary>
        public const string fENTITYSymbol = "ENTITY";

        /// <summary>Symbol: "ENTITIES".</summary>
        public const string fENTITIESSymbol = "ENTITIES";

        /// <summary>Symbol: "NMTOKEN".</summary>
        public const string fNMTOKENSymbol = "NMTOKEN";

        /// <summary>Symbol: "NMTOKENS".</summary>
        public const string fNMTOKENSSymbol = "NMTOKENS";

        /// <summary>Symbol: "NOTATION".</summary>
        public const string fNOTATIONSymbol = "NOTATION";

        /// <summary>Symbol: "ENUMERATION".</summary>
        public const string fENUMERATIONSymbol = "ENUMERATION";

        /// <summary>Symbol: "#IMPLIED.</summary>
        public const string fIMPLIEDSymbol = "#IMPLIED";

        /// <summary>Symbol: "#REQUIRED".</summary>
        public const string fREQUIREDSymbol = "#REQUIRED";

        /// <summary>Symbol: "#FIXED".</summary>
        public const string fFIXEDSymbol = "#FIXED";
    }
}
