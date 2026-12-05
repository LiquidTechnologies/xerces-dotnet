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
// (org/apache/xerces/xs/XSMultiValueFacet.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Xs.Datatypes;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>Describes a multi-value constraining facets: pattern and enumeration.</summary>
    public interface XSMultiValueFacet : XSObject
    {
        /// <summary>
        /// The name of the facet, i.e. <c>FACET_ENUMERATION</c> and
        /// <c>FACET_PATTERN</c> (see <c>XSSimpleTypeDefinition</c>).
        /// </summary>
        short FacetKind { get; }

        /// <summary>Values of this facet.</summary>
        StringList LexicalFacetValues { get; }

        /// <summary>A list of XSValue objects. The actual enumeration values.</summary>
        ObjectList EnumerationValues { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }

        /*
        * Added for XML Schema 1.1, assertions
        */
        ArrayList Asserts { get; }
    }
}
