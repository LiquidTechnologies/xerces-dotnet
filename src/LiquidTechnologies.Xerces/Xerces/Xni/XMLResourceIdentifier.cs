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
// (org/apache/xerces/xni/XMLResourceIdentifier.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    ///  This represents the basic physical description of the location of any
    /// XML resource (a Schema grammar, a DTD, a general entity etc.)
    /// </summary>
    public interface XMLResourceIdentifier
    {
        /// <summary>Returns the public identifier.</summary>
        /// <returns>The public identifier</returns>
        string PublicId { get; set; }

        /// <summary>Returns the expanded system identifier.</summary>
        /// <returns>The expanded system identifier</returns>
        string ExpandedSystemId { get; set; }

        /// <summary>Returns the literal system identifier.</summary>
        /// <returns>the literal system identifier</returns>
        string LiteralSystemId { get; set; }

        /// <summary>Returns the base URI against which the literal SystemId is to be resolved.</summary>
        /// <returns>the base URI against which the literal SystemId is to be resolved</returns>
        string BaseSystemId { get; set; }

        /// <summary>Returns the namespace of the resource.</summary>
        /// <returns>the namespace of the resource</returns>
        string Namespace { get; set; }
    }
}
