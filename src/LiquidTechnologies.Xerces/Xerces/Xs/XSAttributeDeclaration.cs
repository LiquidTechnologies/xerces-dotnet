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
// (org/apache/xerces/xs/XSAttributeDeclaration.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>The interface represents the Attribute Declaration schema component.</summary>
    public interface XSAttributeDeclaration : XSObject
    {
        /// <summary>[type definition]: A simple type definition.</summary>
        /// <returns>a simple type definition</returns>
        XSSimpleTypeDefinition TypeDefinition { get; }

        /// <summary>
        /// [scope]. One of <c>SCOPE_GLOBAL</c>, <c>SCOPE_LOCAL</c>, or
        /// <c>SCOPE_ABSENT</c>. If the scope is local, then the
        /// <c>enclosingCTDefinition</c> is present.
        /// </summary>
        /// <returns>one of <c>SCOPE_GLOBAL</c>, <c>SCOPE_LOCAL</c>, or <c>SCOPE_ABSENT</c></returns>
        /// <seealso cref="XSConstants.SCOPE_GLOBAL"/>
        /// <seealso cref="XSConstants.SCOPE_LOCAL"/>
        /// <seealso cref="XSConstants.SCOPE_ABSENT"/>
        short Scope { get; }

        /// <summary>
        /// The complex type definition for locally scoped declarations (see <c>scope</c>),
        /// otherwise <c>null</c> if no such definition exists.
        /// </summary>
        /// <returns>the complex type definition for locally scoped declarations otherwise null</returns>
        XSComplexTypeDefinition EnclosingCTDefinition { get; }

        /// <summary>
        /// XML Schema 1.1
        ///
        /// The complex type definition or attribute group definition for
        /// locally scoped declarations (see  <c>scope</c>), otherwise
        /// <c>null</c> if no such definition exists.
        /// </summary>
        /// <returns>the enclosing complex type or attribute group definition, or null</returns>
        XSObject Parent { get; }

        /// <summary>Value constraint: one of <c>VC_NONE, VC_DEFAULT, VC_FIXED</c>.</summary>
        /// <returns>one of <c>VC_NONE, VC_DEFAULT, VC_FIXED</c></returns>
        /// <seealso cref="XSConstants.VC_NONE"/>
        /// <seealso cref="XSConstants.VC_DEFAULT"/>
        /// <seealso cref="XSConstants.VC_FIXED"/>
        short ConstraintType { get; }

        /// <summary>
        /// Value constraint: The constraint value with respect to the [type definition],
        /// otherwise <c>null</c>.
        /// </summary>
        /// <returns>the constraint value with respect to the type definition or null</returns>
        [Obsolete("Use getValueConstraintValue().getNormalizedValue() instead")]
        string ConstraintValue { get; }

        /// <summary>
        /// Value Constraint: Binding specific actual constraint value or <c>null</c>
        /// if the value is in error or there is no value constraint.
        /// </summary>
        /// <returns>the binding specific actual constraint value or null</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation
        /// does not support this method.
        /// </exception>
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
        /// <c>itemValueTypes</c>. If the <c>actualValue</c> is
        /// <c>null</c>, this method returns <c>UNAVAILABLE_DT</c>.
        /// </summary>
        /// <returns>the actual constraint value built-in datatype</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation
        /// does not support this method.
        /// </exception>
        [Obsolete("Use getValueConstraintValue().getActualValueType() instead")]
        short ActualVCType { get; }

        /// <summary>
        /// In the case the actual constraint value represents a list, i.e. the
        /// <c>actualValueType</c> is <c>LIST_DT</c>, the returned
        /// array consists of one type kind which represents the itemType. If the
        /// actual constraint value represents a list type definition whose item
        /// type is a union type definition, i.e. <c>LISTOFUNION_DT</c>,
        /// for each actual constraint value in the list the array contains the
        /// corresponding memberType kind. For examples, see
        /// <c>ItemPSVI.itemValueTypes</c>.
        /// </summary>
        /// <returns>
        /// the types that are used with the list if <c>actualValueType</c>
        /// is a <c>LIST_DT</c> or <c>LISTOFUNION_DT</c>
        /// </returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation
        /// does not support this method.
        /// </exception>
        [Obsolete("Use getValueConstraintValue().getListValueTypes() instead")]
        ShortList ItemValueTypes { get; }

        /// <summary>The actual value of the default or fixed value constraint.</summary>
        /// <returns>the actual value of the default or fixed value constraint</returns>
        XSValue ValueConstraintValue { get; }

        /// <summary>
        /// An annotation if it exists, otherwise <c>null</c>.
        /// If not null then the first [annotation] from the sequence of annotations.
        /// </summary>
        /// <returns>an annotation if it exists, otherwise null</returns>
        XSAnnotation Annotation { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        /// <returns>a sequence of annotations or an empty <c>XSObjectList</c></returns>
        XSObjectList Annotations { get; }

        /// <summary>Inheritable flag for the attribute.</summary>
        bool Inheritable { get; }
    }
}
