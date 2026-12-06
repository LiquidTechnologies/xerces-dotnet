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
// (org/apache/xerces/impl/dv/XSSimpleType.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xs.XSSimpleTypeDefinitionConstants;
using static LiquidTechnologies.Xerces.Xs.XSTypeDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>
    /// This interface <c>XSSimpleType</c> represents the simple type
    /// definition of schema component and defines methods to query the information
    /// contained.
    ///
    /// Any simple type (atomic, list or union) will implement this interface.
    /// It inherits from <c>XSTypeDecl</c>.
    ///
    /// </summary>
    public interface XSSimpleType : XSSimpleTypeDefinition
    {
        /// <summary>
        /// return an ID representing the built-in primitive base type.
        /// REVISIT: This method is (currently) for internal use only.
        ///          the constants returned from this method are not finalized yet.
        ///          the names and values might change in the further.
        /// </summary>
        /// <returns>an ID representing the built-in primitive base type</returns>
        short PrimitiveKind { get; }

        /// <summary>validate a given string against this simple type.</summary>
        /// <param name="content">the string value that needs to be validated</param>
        /// <param name="context">the validation context</param>
        /// <param name="validatedInfo">used to store validation result</param>
        /// <returns>the actual value (QName, Boolean) of the string value</returns>
        object Validate(string content, ValidationContext context, ValidatedInfo validatedInfo);

        /// <summary>
        /// validate a given string value, represented by content.toString().
        /// note that if content is a StringBuffer, for performance reasons,
        /// it's possible that the content of the string buffer is modified.
        /// </summary>
        /// <param name="content">the string value that needs to be validated</param>
        /// <param name="context">the validation context</param>
        /// <param name="validatedInfo">used to store validation result</param>
        /// <returns>the actual value (QName, Boolean) of the string value</returns>
        object Validate(object content, ValidationContext context, ValidatedInfo validatedInfo);

        /// <summary>Validate an actual value against this simple type.</summary>
        /// <param name="context">the validation context</param>
        /// <param name="validatedInfo">used to provide the actual value and member types</param>
        /// <exception cref="InvalidDatatypeValueException">exception for invalid values.</exception>
        void Validate(ValidationContext context, ValidatedInfo validatedInfo);

        /// <summary>
        /// If this type is created from restriction, then some facets can be applied
        /// to the simple type. <c>XSFacets</c> is used to pass the value of
        /// different facets.
        /// </summary>
        /// <param name="facets">the value of all the facets</param>
        /// <param name="presentFacet">
        /// bit-combination value of the constraining facet
        ///                      constants which are present
        /// </param>
        /// <param name="fixedFacet">
        /// bit-combination value of the constraining facet
        ///                      constants which are fixed
        /// </param>
        /// <param name="context">the validation context</param>
        /// <exception cref="InvalidDatatypeFacetException">exception for invalid facet values</exception>
        void ApplyFacets(XSFacets facets, int presentFacet, int fixedFacet, ValidationContext context);

        /// <summary>Check whether two actual values are equal.</summary>
        /// <param name="value1">the first value</param>
        /// <param name="value2">the second value</param>
        /// <returns>true if the two value are equal</returns>
        bool IsEqual(object value1, object value2);

        /*
        * Check the order of the two actual values. (May not be supported by all
        * simple types.
        * REVISIT: Andy believes that a compare() method is necessary.
        *          I don't see the necessity for schema (the only place where we
        *          need to compare two values is to check min/maxIn/Exclusive
        *          facets, but we only need a private method for this case.)
        *          But Andy thinks XPATH potentially needs this compare() method.
        *
        * @param value1  the first value
        * @prarm value2  the second value
        * @return        > 0 if value1 > value2
        *                = 0 if value1 == value2
        *                < = if value1 < value2
        */
        //public short compare(Object value1, Object value2);
        /// <summary>
        /// Check whether this type is or is derived from ID.
        /// REVISIT: this method makes ID special, which is not a good design.
        ///          but since ID is not a primitive, there doesn't seem to be a
        ///          clean way of doing it except to define special method like this.
        /// </summary>
        /// <returns>whether this simple type is or is derived from ID.</returns>
        bool IsIDType { get; }

        /// <summary>Return the whitespace corresponding to this datatype.</summary>
        /// <returns>either <see cref="WS_PRESERVE"/>, <see cref="WS_REPLACE"/>, or <see cref="WS_COLLAPSE"/>.</returns>
        /// <exception cref="DatatypeException">union datatypes don't have whitespace facet associated with them</exception>
        short Whitespace { get; }
    }

    /// <summary>Constants of <see cref="XSSimpleType"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSSimpleTypeConstants
    {
        /*
        * constants defined for the values of 'whitespace' facet.
        * see <a href='http://www.w3.org/TR/xmlschema-2/#dt-whiteSpace'> XML Schema
        * Part 2: Datatypes </a>
        */
        /// <summary>preserve the white spaces</summary>
        public const short WS_PRESERVE = 0;

        /// <summary>replace the white spaces</summary>
        public const short WS_REPLACE = 1;

        /// <summary>collapse the white spaces</summary>
        public const short WS_COLLAPSE = 2;

        // optional the explicit timezone
        /// <summary>
        /// constants defined for the value of 'explicitTimezone' facet.
        /// see <a href='http://www.w3.org/TR/xmlschema11-2/#rf-explicitTimezone'> XML Schema
        /// Part 2: Datatypes </a>
        /// </summary>
        public const short ET_OPTIONAL = 0;

        // required the explicit timezone
        public const short ET_REQUIRED = 1;

        // prohibited the explicit timezone
        public const short ET_PROHIBITED = 2;

        /*
        * Constant defined for the primitive built-in simple tpyes.
        * see <a href='http://www.w3.org/TR/xmlschema-2/#built-in-primitive-datatypes'>
        * XML Schema Part 2: Datatypes </a>
        */
        /// <summary>"string" type</summary>
        public const short PRIMITIVE_STRING = 1;

        /// <summary>"boolean" type</summary>
        public const short PRIMITIVE_BOOLEAN = 2;

        /// <summary>"decimal" type</summary>
        public const short PRIMITIVE_DECIMAL = 3;

        /// <summary>"float" type</summary>
        public const short PRIMITIVE_FLOAT = 4;

        /// <summary>"double" type</summary>
        public const short PRIMITIVE_DOUBLE = 5;

        /// <summary>"duration" type</summary>
        public const short PRIMITIVE_DURATION = 6;

        /// <summary>"dateTime" type</summary>
        public const short PRIMITIVE_DATETIME = 7;

        /// <summary>"time" type</summary>
        public const short PRIMITIVE_TIME = 8;

        /// <summary>"date" type</summary>
        public const short PRIMITIVE_DATE = 9;

        /// <summary>"gYearMonth" type</summary>
        public const short PRIMITIVE_GYEARMONTH = 10;

        /// <summary>"gYear" type</summary>
        public const short PRIMITIVE_GYEAR = 11;

        /// <summary>"gMonthDay" type</summary>
        public const short PRIMITIVE_GMONTHDAY = 12;

        /// <summary>"gDay" type</summary>
        public const short PRIMITIVE_GDAY = 13;

        /// <summary>"gMonth" type</summary>
        public const short PRIMITIVE_GMONTH = 14;

        /// <summary>"hexBinary" type</summary>
        public const short PRIMITIVE_HEXBINARY = 15;

        /// <summary>"base64Binary" type</summary>
        public const short PRIMITIVE_BASE64BINARY = 16;

        /// <summary>"anyURI" type</summary>
        public const short PRIMITIVE_ANYURI = 17;

        /// <summary>"QName" type</summary>
        public const short PRIMITIVE_QNAME = 18;

        /// <summary>"precisionDecimal" type</summary>
        public const short PRIMITIVE_PRECISIONDECIMAL = 19;

        /// <summary>"NOTATION" type</summary>
        public const short PRIMITIVE_NOTATION = 20;
    }
}
