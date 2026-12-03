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
// (org/apache/xerces/xs/ItemPSVI.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>Represents an abstract PSVI item for an element or an attribute information item.</summary>
    public interface ItemPSVI
    {
        /// <summary>
        /// Returns a reference to an immutable instance with the same data
        /// that this instance of <c>ItemPSVI</c> currently has.
        /// </summary>
        /// <returns>a reference to an immutable instance with the same data that this instance has</returns>
        ItemPSVI Constant();

        /// <summary>
        /// Returns <c>true</c> if this specific instance of
        /// <c>ItemPSVI</c> is immutable, otherwise <c>false</c>.
        /// </summary>
        /// <returns>true if this specific instance of <c>ItemPSVI</c> is immutable</returns>
        bool IsConstant { get; }

        /// <summary>
        /// The nearest ancestor element information item with a
        /// <c>[schema information]</c> property (or this element item
        /// itself if it has such a property). For more information refer to
        /// element validation context and attribute validation context.
        /// </summary>
        /// <returns>
        /// the nearest ancestor element information item with a schema
        /// information property or this element item itself if it has such a property
        /// </returns>
        string ValidationContext { get; }

        /// <summary>
        /// <c>[validity]</c>: determines the validity of the schema item
        /// with respect to the validation being attempted. The value will be one
        /// of the constants: <c>VALIDITY_NOTKNOWN</c>,
        /// <c>VALIDITY_INVALID</c> or <c>VALIDITY_VALID</c>.
        /// </summary>
        /// <returns>either <see cref="VALIDITY_NOTKNOWN"/>, <see cref="VALIDITY_INVALID"/>, or <see cref="VALIDITY_VALID"/></returns>
        short Validity { get; }

        /// <summary>
        /// <c>[validation attempted]</c>: determines the extent to which
        /// the schema item has been validated. The value will be one of the
        /// constants: <c>VALIDATION_NONE</c>,
        /// <c>VALIDATION_PARTIAL</c> or <c>VALIDATION_FULL</c>.
        /// </summary>
        /// <returns>either <see cref="VALIDATION_NONE"/>, <see cref="VALIDATION_PARTIAL"/>, or <see cref="VALIDATION_FULL"/></returns>
        short ValidationAttempted { get; }

        /// <summary>
        /// <c>[schema error code]</c>: a list of error codes generated from
        /// the validation attempt or an empty <c>StringList</c> if no
        /// errors occurred during the validation attempt.
        /// </summary>
        /// <returns>
        /// a list of error codes generated from the validation attempt
        /// or an empty <c>StringList</c>
        /// </returns>
        StringList ErrorCodes { get; }

        /// <summary>
        /// A list of error messages generated from the validation attempt or
        /// an empty <c>StringList</c> if no errors occurred during the
        /// validation attempt. The indices of error messages in this list are
        /// aligned with those in the <c>[schema error code]</c> list.
        /// </summary>
        /// <returns>
        /// a list of error messages generated from the validation attempt
        /// or an empty <c>StringList</c>
        /// </returns>
        StringList ErrorMessages { get; }

        /// <summary>
        /// <c>[schema normalized value]</c>: the normalized value of this
        /// item after validation.
        /// </summary>
        /// <returns>the schema normalized value</returns>
        [Obsolete("Use getSchemaValue().getNormalizedValue() instead")]
        string SchemaNormalizedValue { get; }

        /// <summary>
        /// <c>[schema normalized value]</c>: Binding specific actual value
        /// or <c>null</c> if the value is in error.
        /// </summary>
        /// <returns>the binding specific actual value or null</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does not
        /// support this method
        /// </exception>
        [Obsolete("Use getSchemaValue().getActualValue() instead")]
        object ActualNormalizedValue { get; }

        /// <summary>
        /// The actual value built-in datatype, e.g. <see cref="XSConstants.STRING_DT"/>,
        /// <see cref="XSConstants.SHORT_DT"/>. If the type definition of this
        /// value is a list type definition, this method returns
        /// <see cref="XSConstants.LIST_DT"/>. If the type definition of this value is a list
        /// type definition whose item type is a union type definition, this
        /// method returns <see cref="XSConstants.LISTOFUNION_DT"/>.
        ///
        /// To query the actual value of the list or list of union type definitions
        /// use <c>itemValueTypes</c>. If the <c>actualNormalizedValue</c>
        /// is <c>null</c>, this method returns <see cref="XSConstants.UNAVAILABLE_DT"/>.
        ///
        /// </summary>
        /// <returns>the actual value of the built-in datatype</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does not
        /// support this method
        /// </exception>
        [Obsolete("Use getSchemaValue().getActualValueType() instead")]
        short ActualNormalizedValueType { get; }

        /// <summary>
        /// In the case the actual value represents a list, i.e. the
        /// <c>actualNormalizedValueType</c> is <c>LIST_DT</c>, the
        /// returned array consists of one type kind which represents the itemType
        /// . For example:
        /// <pre> &lt;simpleType name="listtype"&gt; &lt;list
        /// itemType="positiveInteger"/&gt; &lt;/simpleType&gt; &lt;element
        /// name="list" type="listtype"/&gt; ... &lt;list&gt;1 2 3&lt;/list&gt; </pre>
        ///
        /// The <c>schemaNormalizedValue</c> value is "1 2 3", the
        /// <c>actualNormalizedValueType</c> value is <c>LIST_DT</c>,
        /// and the <c>itemValueTypes</c> is an array of size 1 with the
        /// value <c>POSITIVEINTEGER_DT</c>.
        /// <br> If the actual value represents a list type definition whose item
        /// type is a union type definition, i.e. <c>LISTOFUNION_DT</c>,
        /// for each actual value in the list the array contains the
        /// corresponding memberType kind. For example:
        /// <pre> &lt;simpleType
        /// name='union_type' memberTypes="integer string"/&gt; &lt;simpleType
        /// name='listOfUnion'&gt; &lt;list itemType='union_type'/&gt;
        /// &lt;/simpleType&gt; &lt;element name="list" type="listOfUnion"/&gt;
        /// ... &lt;list&gt;1 2 foo&lt;/list&gt; </pre>
        ///  The
        /// <c>schemaNormalizedValue</c> value is "1 2 foo", the
        /// <c>actualNormalizedValueType</c> is <c>LISTOFUNION_DT</c>
        /// , and the <c>itemValueTypes</c> is an array of size 3 with the
        /// following values: <c>INTEGER_DT, INTEGER_DT, STRING_DT</c>.
        /// </summary>
        /// <returns>the item value types</returns>
        /// <exception cref="XSException">
        /// NOT_SUPPORTED_ERR: Raised if the implementation does not support this
        ///   method.
        /// </exception>
        [Obsolete("Use getSchemaValue().getListValueTypes() instead")]
        ShortList ItemValueTypes { get; }

        /// <summary>
        /// If this item has a simple type definition or a complex type with simple
        /// content, then return the value with respect to the simple type. If
        /// this item doesn't have a simple-typed value, the behavior of this method
        /// is not specified.
        /// </summary>
        /// <returns>the value with respect to the simple type</returns>
        XSValue SchemaValue { get; }

        /// <summary>
        /// <c>[type definition]</c>: an item isomorphic to the type
        /// definition used to validate the schema item.
        /// </summary>
        /// <returns>the type definition</returns>
        XSTypeDefinition TypeDefinition { get; }

        /// <summary>
        /// <c>[member type definition]</c>: if and only if that type
        /// definition is a simple type definition with {variety} union, or a
        /// complex type definition whose {content type} is a simple type
        /// definition with {variety} union, then an item isomorphic to that
        /// member of the union's {member type definitions} which actually
        /// validated the schema item's normalized value.
        /// </summary>
        /// <returns>the member type definition</returns>
        XSSimpleTypeDefinition MemberTypeDefinition { get; }

        /// <summary>
        /// <c>[schema default]</c>: the canonical lexical representation of
        /// the declaration's {value constraint} value. For more information
        /// refer to element schema default and attribute schema default.
        /// </summary>
        /// <returns>the canonical lexical representation of the declaration's {value constraint} value</returns>
        string SchemaDefault { get; }

        /// <summary>
        /// <c>[schema specified]</c>: if true, the value was specified in
        /// the schema. If false, the value comes from the infoset. For more
        /// information refer to element specified and attribute specified.
        /// </summary>
        /// <returns>true if the value was specified in the schema</returns>
        bool IsSchemaSpecified { get; }
    }

    /// <summary>Constants of <see cref="ItemPSVI"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class ItemPSVIConstants
    {
        /// <summary>
        /// Validity value indicating that validation has either not been performed
        /// or that a strict assessment of validity could not be performed.
        /// </summary>
        public const short VALIDITY_NOTKNOWN = 0;

        /// <summary>
        /// Validity value indicating that validation has been strictly assessed
        /// and the item in question is invalid according to the rules of schema
        /// validation.
        /// </summary>
        public const short VALIDITY_INVALID = 1;

        /// <summary>
        /// Validation status indicating that schema validation has been performed
        /// and the item in question is valid according to the rules of schema
        /// validation.
        /// </summary>
        public const short VALIDITY_VALID = 2;

        /// <summary>
        /// Validation status indicating that schema validation has been performed
        /// and the item in question has specifically been skipped.
        /// </summary>
        public const short VALIDATION_NONE = 0;

        /// <summary>
        /// Validation status indicating that schema validation has been performed
        /// on the item in question under the rules of lax validation.
        /// </summary>
        public const short VALIDATION_PARTIAL = 1;

        /// <summary>
        /// Validation status indicating that full schema validation has been
        /// performed on the item.
        /// </summary>
        public const short VALIDATION_FULL = 2;
    }
}
