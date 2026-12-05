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
// (org/apache/xerces/xs/XSFacet.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// Describes a constraining facet. Enumeration and pattern facets are exposed
    /// via <c>XSMultiValueFacet</c> interface.
    /// </summary>
    public interface XSFacet : XSObject
    {
        /// <summary>
        /// The name of the facet, e.g. <c>FACET_LENGTH, FACET_TOTALDIGITS</c>
        ///  (see <c>XSSimpleTypeDefinition</c>).
        /// </summary>
        short FacetKind { get; }

        /// <summary>A value of this facet.</summary>
        string LexicalFacetValue { get; }

        /// <summary>
        /// If this facet is length, minLength, maxLength, totalDigits,
        /// fractionDigits, minScale, or maxScale, and if the value can fit in "int",
        /// then return the value of the facet as an int. If the value can't fit,
        /// return -1. Use getActualFacetValue() to get the BigInteger
        /// representation. For all other facets, return 0.
        /// </summary>
        int IntFacetValue { get; }

        /// <summary>
        /// If this facet is minInclusive, maxInclusive, minExclusive, or
        /// maxExclusive, then return the actual value of the facet. If this facet
        /// is length, minLength, maxLength, totalDigits, fractionDigits, minScale,
        /// or maxScale, then return a BigInteger representation of the value. If
        /// this facet is whiteSpace or explicitTimezone, then return the String
        /// representation of the facet.
        /// </summary>
        object ActualFacetValue { get; }

        /// <summary>[Facets]: check whether a facet is fixed.</summary>
        bool Fixed { get; }

        /// <summary>
        /// An annotation if it exists, otherwise <c>null</c>. If not null
        /// then the first [annotation] from the sequence of annotations.
        /// </summary>
        XSAnnotation Annotation { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }
    }
}
