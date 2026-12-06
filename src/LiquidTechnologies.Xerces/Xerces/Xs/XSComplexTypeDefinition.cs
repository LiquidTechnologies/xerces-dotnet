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
// (org/apache/xerces/xs/XSComplexTypeDefinition.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Xs.XSTypeDefinitionConstants;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents the Complex Type Definition schema component.</summary>
    public interface XSComplexTypeDefinition : XSTypeDefinition
    {
        /// <summary>
        /// [derivation method]: either <c>DERIVATION_EXTENSION</c>,
        /// <c>DERIVATION_RESTRICTION</c>, or <c>DERIVATION_NONE</c>
        /// (see <c>XSConstants</c>).
        /// </summary>
        /// <returns>the derivation method as a short</returns>
        /// <seealso cref="XSConstants.DERIVATION_EXTENSION"/>
        /// <seealso cref="XSConstants.DERIVATION_RESTRICTION"/>
        /// <seealso cref="XSConstants.DERIVATION_NONE"/>
        short DerivationMethod { get; }

        /// <summary>
        /// [abstract]: a boolean. Complex types for which <c>abstract</c> is
        /// true must not be used as the type definition for the validation of
        /// element information items.
        /// </summary>
        /// <returns>true if the element is abstract</returns>
        bool Abstract { get; }

        /// <summary>A set of attribute uses if it exists, otherwise an empty <c>XSObjectList</c>.</summary>
        /// <returns>a list of attribute uses if it exists, otherwise an empty <c>XSObjectList</c></returns>
        XSObjectList AttributeUses { get; }

        /// <summary>An attribute wildcard if it exists, otherwise <c>null</c>.</summary>
        /// <returns>an attribute wildcard if it exists, otherwise null</returns>
        XSWildcard AttributeWildcard { get; }

        /// <summary>
        /// [content type]: one of empty (<see cref="CONTENTTYPE_EMPTY"/>),
        /// a simple type definition (<see cref="CONTENTTYPE_SIMPLE"/>),
        /// mixed (<see cref="CONTENTTYPE_MIXED"/>),
        /// or element-only (<see cref="CONTENTTYPE_ELEMENT"/>).
        /// </summary>
        /// <returns>the content type as a short</returns>
        /// <seealso cref="CONTENTTYPE_EMPTY"/>
        /// <seealso cref="CONTENTTYPE_SIMPLE"/>
        /// <seealso cref="CONTENTTYPE_ELEMENT"/>
        /// <seealso cref="CONTENTTYPE_MIXED"/>
        short ContentType { get; }

        /// <summary>A simple type definition corresponding to a simple content model, otherwise <c>null</c>.</summary>
        /// <returns>a simple type definition corresponding to a simple content model, otherwise null</returns>
        XSSimpleTypeDefinition SimpleType { get; }

        /// <summary>A particle for a mixed or element-only content model, otherwise <c>null</c>.</summary>
        /// <returns>a particle for a mixed or element-only content model, otherwise null</returns>
        XSParticle Particle { get; }

        /// <summary>[prohibited substitutions]: a subset of {extension, restriction}</summary>
        /// <param name="restriction">extension or restriction constants (see <c>XSConstants</c>)</param>
        /// <returns>true if <c>restriction</c> is a prohibited substitution, otherwise false</returns>
        bool IsProhibitedSubstitution(short restriction);

        /// <summary>
        /// [prohibited substitutions]: A subset of {extension, restriction} or
        /// <c>DERIVATION_NONE</c> represented as a bit flag (see <c>XSConstants</c>).
        /// </summary>
        /// <returns>a bit flag of {extension, restriction} or <see cref="XSConstants.DERIVATION_NONE"/></returns>
        short ProhibitedSubstitutions { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        /// <returns>a sequence of annotations or an empty <c>XSObjectList</c></returns>
        XSObjectList Annotations { get; }

        /// <summary>An open content</summary>
        XSOpenContent OpenContent { get; }

        /// <summary>A sequence of [assertions] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Assertions { get; }
    }

    /// <summary>Constants of <see cref="XSComplexTypeDefinition"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSComplexTypeDefinitionConstants
    {
        // Content Model Types
        /// <summary>
        /// Represents an empty content type. A content type with the distinguished
        /// value empty validates elements with no character or element
        /// information item children.
        /// </summary>
        public const short CONTENTTYPE_EMPTY = 0;

        /// <summary>
        /// Represents a simple content type. A content type which is simple
        /// validates elements with character-only children.
        /// </summary>
        public const short CONTENTTYPE_SIMPLE = 1;

        /// <summary>
        /// Represents an element-only content type. An element-only content type
        /// validates elements with children that conform to the supplied content
        /// model.
        /// </summary>
        public const short CONTENTTYPE_ELEMENT = 2;

        /// <summary>Represents a mixed content type.</summary>
        public const short CONTENTTYPE_MIXED = 3;
    }
}
