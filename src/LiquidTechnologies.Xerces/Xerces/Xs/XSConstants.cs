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
// (org/apache/xerces/xs/XSConstants.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface defines constants used by this specification.</summary>
    public static class XSConstants
    {
        // XML Schema Components
        /// <summary>The object describes an attribute declaration.</summary>
        public const short ATTRIBUTE_DECLARATION = 1;

        /// <summary>The object describes an element declaration.</summary>
        public const short ELEMENT_DECLARATION = 2;

        /// <summary>The object describes a complex type or simple type definition.</summary>
        public const short TYPE_DEFINITION = 3;

        /// <summary>The object describes an attribute use definition.</summary>
        public const short ATTRIBUTE_USE = 4;

        /// <summary>The object describes an attribute group definition.</summary>
        public const short ATTRIBUTE_GROUP = 5;

        /// <summary>The object describes a model group definition.</summary>
        public const short MODEL_GROUP_DEFINITION = 6;

        /// <summary>A model group.</summary>
        public const short MODEL_GROUP = 7;

        /// <summary>The object describes a particle.</summary>
        public const short PARTICLE = 8;

        /// <summary>The object describes a wildcard.</summary>
        public const short WILDCARD = 9;

        /// <summary>The object describes an identity constraint definition.</summary>
        public const short IDENTITY_CONSTRAINT = 10;

        /// <summary>The object describes a notation declaration.</summary>
        public const short NOTATION_DECLARATION = 11;

        /// <summary>The object describes an annotation.</summary>
        public const short ANNOTATION = 12;

        /// <summary>
        /// The object describes a constraining facet. Note: this object does not
        /// describe pattern and enumeration facets.
        /// </summary>
        public const short FACET = 13;

        /// <summary>The object describes enumeration and pattern facets.</summary>
        public const short MULTIVALUE_FACET = 14;

        /// <summary>The object describes a XML schema type alternative</summary>
        public const short TYPE_ALTERNATIVE = 15;

        /// <summary>The object describes a XML Schema assertion</summary>
        public const short ASSERTION = 16;

        /// <summary>The object describes a XML Schema assertion, facet</summary>
        public const short ASSERTION_FACET = 17;

        /// <summary>The object describes an openContent</summary>
        public const short OPEN_CONTENT = 18;

        // Derivation constants
        /// <summary>No constraint is available.</summary>
        public const short DERIVATION_NONE = 0;

        /// <summary>
        /// <c>XSTypeDefinition</c> final set or
        /// <c>XSElementDeclaration</c> disallowed substitution group.
        /// </summary>
        public const short DERIVATION_EXTENSION = 1;

        /// <summary>
        /// <c>XSTypeDefinition</c> final set or
        /// <c>XSElementDeclaration</c> disallowed substitution group.
        /// </summary>
        public const short DERIVATION_RESTRICTION = 2;

        /// <summary><c>XSTypeDefinition</c> final set.</summary>
        public const short DERIVATION_SUBSTITUTION = 4;

        /// <summary><c>XSTypeDefinition</c> final set.</summary>
        public const short DERIVATION_UNION = 8;

        /// <summary><c>XSTypeDefinition</c> final set.</summary>
        public const short DERIVATION_LIST = 16;

        // Scope
        /// <summary>
        /// The scope of a declaration within named model groups or attribute
        /// groups is <c>absent</c>. The scope of such a declaration is
        /// determined when it is used in the construction of complex type
        /// definitions.
        /// </summary>
        public const short SCOPE_ABSENT = 0;

        /// <summary>A scope of <c>global</c> identifies top-level declarations.</summary>
        public const short SCOPE_GLOBAL = 1;

        /// <summary>
        /// <c>Locally scoped</c> declarations are available for use only
        /// within the complex type.
        /// </summary>
        public const short SCOPE_LOCAL = 2;

        // Value Constraint
        /// <summary>Indicates that the component does not have any value constraint.</summary>
        public const short VC_NONE = 0;

        /// <summary>Indicates that there is a default value constraint.</summary>
        public const short VC_DEFAULT = 1;

        /// <summary>Indicates that there is a fixed value constraint for this attribute.</summary>
        public const short VC_FIXED = 2;

        // Built-in types: primitive and derived
        /// <summary>anySimpleType</summary>
        public const short ANYSIMPLETYPE_DT = 1;

        /// <summary>string</summary>
        public const short STRING_DT = 2;

        /// <summary>boolean</summary>
        public const short BOOLEAN_DT = 3;

        /// <summary>decimal</summary>
        public const short DECIMAL_DT = 4;

        /// <summary>float</summary>
        public const short FLOAT_DT = 5;

        /// <summary>double</summary>
        public const short DOUBLE_DT = 6;

        /// <summary>duration</summary>
        public const short DURATION_DT = 7;

        /// <summary>dateTime</summary>
        public const short DATETIME_DT = 8;

        /// <summary>time</summary>
        public const short TIME_DT = 9;

        /// <summary>date</summary>
        public const short DATE_DT = 10;

        /// <summary>gYearMonth</summary>
        public const short GYEARMONTH_DT = 11;

        /// <summary>gYear</summary>
        public const short GYEAR_DT = 12;

        /// <summary>gMonthDay</summary>
        public const short GMONTHDAY_DT = 13;

        /// <summary>gDay</summary>
        public const short GDAY_DT = 14;

        /// <summary>gMonth</summary>
        public const short GMONTH_DT = 15;

        /// <summary>hexBinary</summary>
        public const short HEXBINARY_DT = 16;

        /// <summary>base64Binary</summary>
        public const short BASE64BINARY_DT = 17;

        /// <summary>anyURI</summary>
        public const short ANYURI_DT = 18;

        /// <summary>QName</summary>
        public const short QNAME_DT = 19;

        /// <summary>NOTATION</summary>
        public const short NOTATION_DT = 20;

        /// <summary>normalizedString</summary>
        public const short NORMALIZEDSTRING_DT = 21;

        /// <summary>token</summary>
        public const short TOKEN_DT = 22;

        /// <summary>language</summary>
        public const short LANGUAGE_DT = 23;

        /// <summary>NMTOKEN</summary>
        public const short NMTOKEN_DT = 24;

        /// <summary>Name</summary>
        public const short NAME_DT = 25;

        /// <summary>NCName</summary>
        public const short NCNAME_DT = 26;

        /// <summary>ID</summary>
        public const short ID_DT = 27;

        /// <summary>IDREF</summary>
        public const short IDREF_DT = 28;

        /// <summary>ENTITY</summary>
        public const short ENTITY_DT = 29;

        /// <summary>integer</summary>
        public const short INTEGER_DT = 30;

        /// <summary>nonPositiveInteger</summary>
        public const short NONPOSITIVEINTEGER_DT = 31;

        /// <summary>negativeInteger</summary>
        public const short NEGATIVEINTEGER_DT = 32;

        /// <summary>long</summary>
        public const short LONG_DT = 33;

        /// <summary>int</summary>
        public const short INT_DT = 34;

        /// <summary>short</summary>
        public const short SHORT_DT = 35;

        /// <summary>byte</summary>
        public const short BYTE_DT = 36;

        /// <summary>nonNegativeInteger</summary>
        public const short NONNEGATIVEINTEGER_DT = 37;

        /// <summary>unsignedLong</summary>
        public const short UNSIGNEDLONG_DT = 38;

        /// <summary>unsignedInt</summary>
        public const short UNSIGNEDINT_DT = 39;

        /// <summary>unsignedShort</summary>
        public const short UNSIGNEDSHORT_DT = 40;

        /// <summary>unsignedByte</summary>
        public const short UNSIGNEDBYTE_DT = 41;

        /// <summary>positiveInteger</summary>
        public const short POSITIVEINTEGER_DT = 42;

        /// <summary>
        /// The type represents a list type definition whose item type (itemType)
        /// is a union type definition
        /// </summary>
        public const short LISTOFUNION_DT = 43;

        /// <summary>The type represents a list type definition.</summary>
        public const short LIST_DT = 44;

        /// <summary>The built-in type category is not available.</summary>
        public const short UNAVAILABLE_DT = 45;

        public const short YEARMONTHDURATION_DT = 46;

        public const short DAYTIMEDURATION_DT = 47;

        public const short PRECISIONDECIMAL_DT = 48;

        public const short ANYATOMICTYPE_DT = 49;
    }
}
