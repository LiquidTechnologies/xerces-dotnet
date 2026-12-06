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
// (org/apache/xerces/xs/XSAttributeUse.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents the Attribute Use schema component.</summary>
    public interface XSAttributeUse : XSObject
    {
        /// <summary>
        /// [required]: determines whether this use of an attribute declaration
        /// requires an appropriate attribute information item to be present, or
        /// merely allows it.
        /// </summary>
        /// <returns>true if an attribute information item should be present</returns>
        bool Required { get; }

        /// <summary>
        /// [attribute declaration]: provides the attribute declaration itself,
        /// which will in turn determine the simple type definition used.
        /// </summary>
        /// <returns>the attribute declaration itself</returns>
        XSAttributeDeclaration AttrDeclaration { get; }

        /// <summary>Value Constraint: one of default, fixed, or none.</summary>
        /// <returns>one of default, fixed, or none</returns>
        short ConstraintType { get; }

        /// <summary>Value Constraint: The constraint value, otherwise <c>null</c>.</summary>
        /// <returns>the constraint value, otherwise null</returns>
        [Obsolete("Use getValueConstraintValue().getNormalizedValue() instead")]
        string ConstraintValue { get; }

        /// <summary>
        /// Value Constraint: Binding specific actual constraint value or
        /// <c>null</c> if the value is in error or there is no value
        /// constraint.
        /// </summary>
        /// <returns>the actual constraint value or null</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does not support this
        ///   method.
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
        /// <c>itemValueTypes</c>. If the <c>actualNormalizedValue</c>
        ///  is <c>null</c>, this method returns <c>UNAVAILABLE_DT</c>.
        /// </summary>
        /// <returns>the datatype of the actual constraint value</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation
        /// does not support this method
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
        /// corresponding memberType kind. For examples, see <see cref="ItemPSVI.ItemValueTypes"/>.
        /// </summary>
        /// <returns>the types for items within the list if the actual constraint value represents a list</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation
        /// does not support this method
        /// </exception>
        [Obsolete("Use getValueConstraintValue().getListValueTypes() instead")]
        ShortList ItemValueTypes { get; }

        /// <summary>The actual value of the default or fixed value constraint.</summary>
        /// <returns>the actual value of the default or fixed value constraint</returns>
        XSValue ValueConstraintValue { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        /// <returns>a sequence of annotations or an empty <c>XSObjectList</c></returns>
        XSObjectList Annotations { get; }

        /// <summary>Tells whether this attribute is declared inheritable.</summary>
        bool Inheritable { get; }
    }
}
