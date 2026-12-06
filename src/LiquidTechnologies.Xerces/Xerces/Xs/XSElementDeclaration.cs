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
// (org/apache/xerces/xs/XSElementDeclaration.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>The interface represents the Element Declaration schema component.</summary>
    public interface XSElementDeclaration : XSTerm
    {
        /// <summary>[type definition]: either a simple type definition or a complex type definition.</summary>
        /// <returns>the type definition, either simple or complex</returns>
        XSTypeDefinition TypeDefinition { get; }

        /// <summary>
        /// [scope]. One of <c>SCOPE_GLOBAL</c>, <c>SCOPE_LOCAL</c>, or
        /// <c>SCOPE_ABSENT</c>. If the scope is local, then the
        /// <c>enclosingCTDefinition</c> is present.
        /// </summary>
        /// <returns>a short value as defined by <c>SCOPE_GLOBAL</c>, <c>SCOPE_LOCAL</c>, or <c>SCOPE_ABSENT</c></returns>
        /// <seealso cref="XSConstants.SCOPE_ABSENT"/>
        /// <seealso cref="XSConstants.SCOPE_GLOBAL"/>
        /// <seealso cref="XSConstants.SCOPE_LOCAL"/>
        short Scope { get; }

        /// <summary>
        /// The complex type definition for locally scoped declarations (see <see cref="Scope"/>),
        /// otherwise <c>null</c> if no such definition exists.
        /// </summary>
        /// <returns>the enclosing complex type definition or null if no such definition exists</returns>
        XSComplexTypeDefinition EnclosingCTDefinition { get; }

        /// <summary>
        /// XML Schema 1.1
        ///
        /// The complex type definition or model group definition for
        /// locally scoped declarations (see  <c>scope</c>), otherwise
        /// <c>null</c> if no such definition exists.
        /// </summary>
        XSObject Parent { get; }

        /// <summary>[Value constraint]: one of <c>VC_NONE, VC_DEFAULT, VC_FIXED</c>.</summary>
        /// <returns>the constraint type</returns>
        /// <seealso cref="XSConstants.VC_NONE"/>
        /// <seealso cref="XSConstants.VC_DEFAULT"/>
        /// <seealso cref="XSConstants.VC_FIXED"/>
        short ConstraintType { get; }

        /// <summary>
        /// [Value constraint]: the constraint value with respect to the [type
        /// definition], otherwise null.
        /// </summary>
        /// <returns>the constraint value or null</returns>
        [Obsolete("Use getValueConstraintValue().getNormalizedValue() instead")]
        string ConstraintValue { get; }

        /// <summary>
        /// Value Constraint: Binding specific actual constraint value or null
        /// if the value is in error or there is no value constraint.
        /// </summary>
        /// <returns>constraint value or null</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation
        /// does not support this method
        /// </exception>
        /// <seealso cref="ValueConstraintValue"/>
        [Obsolete("Use getValueConstraintValue().getActualValue() instead")]
        object ActualVC { get; }

        /// <summary>
        /// The actual constraint value built-in datatype, e.g.
        /// <c>STRING_DT, SHORT_DT</c>. If the type definition of this
        /// value is a list type definition, this method returns
        /// <c>LIST_DT</c>. If the type definition of this value is a list
        /// type definition whose item type is a union type definition, this
        /// method returns <c>LISTOFUNION_DT</c>. To query the actual
        /// constraint value of the list or list of union type definitions use
        /// <c>itemValueTypes</c>. If the <c>actualNormalizedValue</c>
        ///  is <c>null</c>, this method returns <c>UNAVAILABLE_DT</c>.
        /// </summary>
        /// <returns>one of the specified <see cref="XSConstants"/></returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does
        /// not support this method.
        /// </exception>
        /// <seealso cref="XSConstants.STRING_DT"/>
        /// <seealso cref="XSConstants.SHORT_DT"/>
        /// <seealso cref="XSConstants.LIST_DT"/>
        /// <seealso cref="XSConstants.LISTOFUNION_DT"/>
        /// <seealso cref="XSConstants.UNAVAILABLE_DT"/>
        /// <seealso cref="ValueConstraintValue"/>
        [Obsolete("Use getValueConstraintValue().getActualValueType() instead")]
        short ActualVCType { get; }

        /// <summary>
        /// In the case the actual constraint value represents a list, i.e. the
        /// <c>actualValueType</c> is <c>LIST_DT</c>, the returned
        /// array consists of one type kind which represents the itemType. If the
        /// actual constraint value represents a list type definition whose item
        /// type is a union type definition, i.e. <c>LISTOFUNION_DT</c>,
        /// for each actual constraint value in the list the array contains the
        /// corresponding memberType kind. For examples, see <see cref="ItemPSVI.ItemValueTypes"/>.
        /// </summary>
        /// <returns>
        /// the types that are used with the list if <c>actualValueType</c>
        /// is a <c>LIST_DT</c> or <c>LISTOFUNION_DT</c>
        /// </returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does
        /// not support this method
        /// </exception>
        [Obsolete("Use getValueConstraintValue().getListValueTypes() instead")]
        ShortList ItemValueTypes { get; }

        /// <summary>The actual value of the default or fixed value constraint.</summary>
        /// <returns>the actual value of the default or fixed value constraint</returns>
        XSValue ValueConstraintValue { get; }

        /// <summary>
        /// If nillable is true, then an element may also be valid if it carries
        /// the namespace qualified attribute with local name <c>nil</c>
        /// from namespace <c>http://www.w3.org/2001/XMLSchema-instance</c>
        /// and value <c>true</c> (xsi:nil) even if it has no text or
        /// element content despite a <c>content type</c> which would
        /// otherwise require content.
        /// </summary>
        /// <returns>true if the element could be <c>nil</c></returns>
        bool Nillable { get; }

        /// <summary>
        /// identity-constraint definitions: a set of constraint definitions if it
        /// exists, otherwise an empty <c>XSNamedMap</c>.
        /// </summary>
        /// <returns>
        /// a collection of constraint definitions if it exists, otherwise an
        /// empty <c>XSNamedMap</c>
        /// </returns>
        XSNamedMap IdentityConstraints { get; }

        /// <summary>
        /// [substitution group affiliation]: a top-level element definition if it
        /// exists, otherwise <c>null</c>.
        /// </summary>
        /// <returns>a top-level element definition if it exists, otherwise null</returns>
        XSElementDeclaration SubstitutionGroupAffiliation { get; }

        /// <summary>
        /// Convenience method that checks if <c>exclusion</c> is a
        /// substitution group exclusion for this element declaration.
        /// </summary>
        /// <param name="exclusion">
        /// <c>DERIVATION_EXTENSION, DERIVATION_RESTRICTION</c> or
        ///   <c>DERIVATION_NONE</c>. Represents final set for the element
        /// </param>
        /// <returns>true if <c>exclusion</c> is a part of the substitution group exclusion subset</returns>
        /// <seealso cref="XSConstants.DERIVATION_EXTENSION"/>
        /// <seealso cref="XSConstants.DERIVATION_RESTRICTION"/>
        /// <seealso cref="XSConstants.DERIVATION_NONE"/>
        bool IsSubstitutionGroupExclusion(short exclusion);

        /// <summary>
        /// [substitution group exclusions]: the returned value is a bit
        /// combination of the subset of {
        /// <c>DERIVATION_EXTENSION, DERIVATION_RESTRICTION</c>} or
        /// <c>DERIVATION_NONE</c>.
        /// </summary>
        /// <returns>the substitution group exclusions</returns>
        /// <seealso cref="XSConstants.DERIVATION_EXTENSION"/>
        /// <seealso cref="XSConstants.DERIVATION_RESTRICTION"/>
        /// <seealso cref="XSConstants.DERIVATION_NONE"/>
        short SubstitutionGroupExclusions { get; }

        /// <summary>
        /// Convenience method that checks if <c>disallowed</c> is a
        /// disallowed substitution for this element declaration.
        /// </summary>
        /// <param name="disallowed">
        /// {
        ///   <c>DERIVATION_SUBSTITUTION, DERIVATION_EXTENSION, DERIVATION_RESTRICTION</c>
        ///   } or <c>DERIVATION_NONE</c>. Represents a block set for the element
        /// </param>
        /// <returns>true if <c>disallowed</c> is a part of the substitution group exclusion subset</returns>
        bool IsDisallowedSubstitution(short disallowed);

        /// <summary>
        /// [disallowed substitutions]: the returned value is a bit-combination of
        /// the subset of {
        /// <c>DERIVATION_SUBSTITUTION, DERIVATION_EXTENSION, DERIVATION_RESTRICTION</c>
        /// } corresponding to substitutions disallowed by this
        /// <c>XSElementDeclaration</c> or <c>DERIVATION_NONE</c>.
        /// </summary>
        /// <returns>the disallowed substitutions</returns>
        short DisallowedSubstitutions { get; }

        /// <summary>{abstract} A boolean.</summary>
        /// <returns>true if the element is abstract</returns>
        bool Abstract { get; }

        /// <summary>
        /// An annotation if it exists, otherwise <c>null</c>. If not null
        /// then the first [annotation] from the sequence of annotations.
        /// </summary>
        /// <returns>an annotation if it exists, otherwise null</returns>
        XSAnnotation Annotation { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        /// <returns>a sequence of annotations or an empty <c>XSObjectList</c></returns>
        XSObjectList Annotations { get; }
    }
}
