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
// (org/apache/xerces/xs/XSSimpleTypeDefinition.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Xs.XSTypeDefinitionConstants;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// This interface represents the Simple Type Definition schema component. This
    /// interface provides several query operations for facet components. Users
    /// can either retrieve the defined facets as XML Schema components, using
    /// the <c>facets</c> and the <c>multiValueFacets</c> attributes;
    /// or users can separately query a facet's properties using methods such as
    /// <c>getLexicalFacetValue</c>, <c>isFixedFacet</c>, etc.
    /// </summary>
    public interface XSSimpleTypeDefinition : XSTypeDefinition
    {
        /// <summary>[variety]: one of {atomic, list, union} or absent.</summary>
        short Variety { get; }

        /// <summary>
        /// If variety is <c>atomic</c> the primitive type definition (a
        /// built-in primitive datatype definition or the simple ur-type
        /// definition) is available, otherwise <c>null</c>.
        /// </summary>
        XSSimpleTypeDefinition PrimitiveType { get; }

        /// <summary>
        /// Returns the closest built-in type category this type represents or
        /// derived from. For example, if this simple type is a built-in derived
        /// type integer the <c>INTEGER_DV</c> is returned.
        /// </summary>
        short BuiltInKind { get; }

        /// <summary>
        /// If variety is <c>list</c> the item type definition (an atomic or
        /// union simple type definition) is available, otherwise
        /// <c>null</c>.
        /// </summary>
        XSSimpleTypeDefinition ItemType { get; }

        /// <summary>
        /// If variety is <c>union</c> the list of member type definitions (a
        /// non-empty sequence of simple type definitions) is available,
        /// otherwise an empty <c>XSObjectList</c>.
        /// </summary>
        XSObjectList MemberTypes { get; }

        /// <summary>
        /// [facets]: all facets defined on this type. The value is a bit
        /// combination of FACET_XXX constants of all defined facets.
        /// </summary>
        short DefinedFacets { get; }

        /// <summary>
        /// Convenience method. [Facets]: check whether a facet is defined on this
        /// type.
        /// </summary>
        /// <param name="facetName">The name of the facet.</param>
        /// <returns>True if the facet is defined, false otherwise.</returns>
        bool IsDefinedFacet(short facetName);

        /// <summary>[facets]: all defined facets for this type which are fixed.</summary>
        short FixedFacets { get; }

        /// <summary>
        /// Convenience method. [Facets]: check whether a facet is defined and
        /// fixed on this type.
        /// </summary>
        /// <param name="facetName">The name of the facet.</param>
        /// <returns>True if the facet is fixed, false otherwise.</returns>
        bool IsFixedFacet(short facetName);

        /// <summary>
        /// Convenience method. Returns a value of a single constraining facet for
        /// this simple type definition. This method must not be used to retrieve
        /// values for <c>enumeration</c> and <c>pattern</c> facets.
        /// </summary>
        /// <param name="facetName">
        /// The name of the facet, i.e.
        ///   <c>FACET_LENGTH, FACET_TOTALDIGITS</c>.
        ///   To retrieve the value for a pattern or
        ///   an enumeration, see <c>enumeration</c> and
        ///   <c>pattern</c>.
        /// </param>
        /// <returns>
        /// A value of the facet specified in <c>facetName</c> for
        ///   this simple type definition or <c>null</c>.
        /// </returns>
        string GetLexicalFacetValue(short facetName);

        /// <summary>
        /// A list of enumeration values if it exists, otherwise an empty
        /// <c>StringList</c>.
        /// </summary>
        StringList LexicalEnumeration { get; }

        /// <summary>
        /// A list of pattern values if it exists, otherwise an empty
        /// <c>StringList</c>.
        /// </summary>
        StringList LexicalPattern { get; }

        /// <summary>Fundamental Facet: ordered.</summary>
        short Ordered { get; }

        /// <summary>Fundamental Facet: cardinality.</summary>
        bool Finite { get; }

        /// <summary>Fundamental Facet: bounded.</summary>
        bool Bounded { get; }

        /// <summary>Fundamental Facet: numeric.</summary>
        bool Numeric { get; }

        /// <summary>
        /// A list of constraining facets if it exists, otherwise an empty
        /// <c>XSObjectList</c>. Note: This method must not be used to
        /// retrieve values for <c>enumeration</c> and <c>pattern</c>
        /// facets.
        /// </summary>
        XSObjectList Facets { get; }

        /// <summary>
        /// A list of enumeration and pattern constraining facets if it exists,
        /// otherwise an empty <c>XSObjectList</c>.
        /// </summary>
        XSObjectList MultiValueFacets { get; }

        /// <summary>A constraining facet object. An instance of XSFacet or XSMultiValueFacet.</summary>
        XSObject GetFacet(int facetType);

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }
    }

    /// <summary>Constants of <see cref="XSSimpleTypeDefinition"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSSimpleTypeDefinitionConstants
    {
        // Variety definitions
        /// <summary>The variety is absent for the anySimpleType definition.</summary>
        public const short VARIETY_ABSENT = 0;

        /// <summary><c>Atomic</c> type.</summary>
        public const short VARIETY_ATOMIC = 1;

        /// <summary><c>List</c> type.</summary>
        public const short VARIETY_LIST = 2;

        /// <summary><c>Union</c> type.</summary>
        public const short VARIETY_UNION = 3;

        // Facets
        /// <summary>No facets defined.</summary>
        public const short FACET_NONE = 0;

        /// <summary>4.3.1 Length</summary>
        public const short FACET_LENGTH = 1;

        /// <summary>4.3.2 minLength.</summary>
        public const short FACET_MINLENGTH = 2;

        /// <summary>4.3.3 maxLength.</summary>
        public const short FACET_MAXLENGTH = 4;

        /// <summary>4.3.4 pattern.</summary>
        public const short FACET_PATTERN = 8;

        /// <summary>4.3.6 whitespace.</summary>
        public const short FACET_WHITESPACE = 16;

        /// <summary>4.3.7 maxInclusive.</summary>
        public const short FACET_MAXINCLUSIVE = 32;

        /// <summary>4.3.9 maxExclusive.</summary>
        public const short FACET_MAXEXCLUSIVE = 64;

        /// <summary>4.3.9 minExclusive.</summary>
        public const short FACET_MINEXCLUSIVE = 128;

        /// <summary>4.3.10 minInclusive.</summary>
        public const short FACET_MININCLUSIVE = 256;

        /// <summary>4.3.11 totalDigits .</summary>
        public const short FACET_TOTALDIGITS = 512;

        /// <summary>4.3.12 fractionDigits.</summary>
        public const short FACET_FRACTIONDIGITS = 1024;

        /// <summary>4.3.5 enumeration.</summary>
        public const short FACET_ENUMERATION = 2048;

        /// <summary>4.3.13 maxScale (XML Schema 1.1)</summary>
        public const short FACET_MAXSCALE = 4096;

        /// <summary>4.3.14 minScale (XML Schema 1.1)</summary>
        public const short FACET_MINSCALE = 8192;

        /// <summary>4.3.15 assert (XML Schema 1.1)</summary>
        public const short FACET_ASSERT = 16384;

        /// <summary>4.3.16 explicitTimeZone (XML Schema 1.1)</summary>
        public const short FACET_EXPLICITTIMEZONE = -32768;

        /// <summary>A constant defined for the 'ordered' fundamental facet: not ordered.</summary>
        public const short ORDERED_FALSE = 0;

        /// <summary>
        /// A constant defined for the 'ordered' fundamental facet: partially
        /// ordered.
        /// </summary>
        public const short ORDERED_PARTIAL = 1;

        /// <summary>A constant defined for the 'ordered' fundamental facet: total ordered.</summary>
        public const short ORDERED_TOTAL = 2;
    }
}
