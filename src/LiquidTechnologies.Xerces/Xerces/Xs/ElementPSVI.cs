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
// (org/apache/xerces/xs/ElementPSVI.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using static LiquidTechnologies.Xerces.Xs.ItemPSVIConstants;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>Represents a PSVI item for one element information item.</summary>
    public interface ElementPSVI : ItemPSVI
    {
        /// <summary>
        /// [element declaration]: an item isomorphic to the element declaration
        /// used to validate this element.
        /// </summary>
        /// <returns>the element declaration</returns>
        XSElementDeclaration ElementDeclaration { get; }

        /// <summary>[notation]: the notation declaration.</summary>
        /// <returns>the notation declaration</returns>
        XSNotationDeclaration Notation { get; }

        /// <summary>
        /// [nil]: true if clause 3.2 of Element Locally Valid (Element) (3.3.4) is
        /// satisfied, otherwise false.
        /// </summary>
        /// <returns>true if nil</returns>
        bool Nil { get; }

        /// <summary>
        /// schema information: the schema information property if it is the
        /// validation root, <c>null</c> otherwise.
        /// </summary>
        /// <returns>the schema information or null</returns>
        XSModel SchemaInformation { get; }

        /// <summary>[inherited attributes]: inherited attributes.</summary>
        ObjectList InheritedAttributes { get; }

        /// <summary>[failed assertions]: failed assertions.</summary>
        ObjectList FailedAssertions { get; }

        /// <summary>[type alternative]: type alternative.</summary>
        XSTypeAlternative TypeAlternative { get; }
    }
}
