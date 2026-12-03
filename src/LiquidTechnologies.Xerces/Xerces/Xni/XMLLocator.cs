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
// (org/apache/xerces/xni/XMLLocator.java, commit d1046958).

using System;
using System.Text;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>Location information.</summary>
    public interface XMLLocator
    {
        //
        // XMLLocator methods
        //
        /// <summary>Returns the public identifier.</summary>
        /// <returns>the public identifier or null</returns>
        string PublicId { get; }

        /// <summary>Returns the literal system identifier.</summary>
        /// <returns>the literal system identifier or null</returns>
        string LiteralSystemId { get; }

        /// <summary>Returns the URI against which the system identifier should be resolved.</summary>
        string BaseSystemId { get; }

        /// <summary>Returns the expanded system identifier.</summary>
        /// <returns>the expanded system identifier or null</returns>
        string ExpandedSystemId { get; }

        /// <summary>Returns the line number, or <c>-1</c> if no line number is available.</summary>
        /// <returns>the line number, or <c>-1</c></returns>
        int LineNumber { get; }

        /// <summary>Returns the column number, or <c>-1</c> if no column number is available.</summary>
        /// <returns>the column number, or <c>-1</c></returns>
        int ColumnNumber { get; }

        /// <summary>Returns the character offset, or <c>-1</c> if no character offset is available.</summary>
        /// <returns>the character offset, or <c>-1</c></returns>
        int CharacterOffset { get; }

        /// <summary>
        /// Returns the encoding of the current entity.
        /// Note that, for a given entity, this value can only be considered final once
        /// the encoding declaration has been read (or once it has been determined that there
        /// is no such declaration) since, no encoding having been specified on the XMLInputSource,
        /// the parser will make an initial "guess" which could be in error.
        /// </summary>
        /// <returns>the encoding of the current entity or null</returns>
        string Encoding { get; }

        /// <summary>
        /// Returns the XML version of the current entity. This will normally be the
        /// value from the XML or text declaration or defaulted by the parser. Note
        /// that this value may be different than the version of the processing rules
        /// applied to the current entity. For instance, an XML 1.1 document may refer to
        /// XML 1.0 entities. In such a case, the rules of XML 1.1 are applied to the entire
        /// document. Also note that, for a given entity, this value can only be considered
        /// final once the XML or text declaration has been read or once it has been
        /// determined that there is no such declaration.
        /// </summary>
        /// <returns>the XML version of the current entity or null</returns>
        string XMLVersion { get; }
    }
}
