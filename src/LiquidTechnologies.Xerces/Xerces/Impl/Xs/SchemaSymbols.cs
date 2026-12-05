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
// (org/apache/xerces/impl/xs/SchemaSymbols.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>Collection of symbols used to parse a Schema Grammar.</summary>
    public sealed class SchemaSymbols
    {
        // strings that's not added to the schema symbol table, because they
        // are not symbols in the schema document.
        // the validator can choose to add them by itself.
        
        // the following strings (xsi:, xsd) will be added into the
        // symbol table that comes with the parser
        
        // xsi attributes: in validator
        public static readonly string URI_XSI = "http://www.w3.org/2001/XMLSchema-instance";

        public const string XSI_SCHEMALOCATION = "schemaLocation";

        public const string XSI_NONAMESPACESCHEMALOCATION = "noNamespaceSchemaLocation";

        public const string XSI_TYPE = "type";

        public const string XSI_NIL = "nil";

        public const string EMPTY_STRING = "";

        // schema namespace
        public static readonly string URI_SCHEMAFORSCHEMA = "http://www.w3.org/2001/XMLSchema";

        // schema version namespace
        public static readonly string URI_SCHEMAVERSION = "http://www.w3.org/2007/XMLSchema-versioning";

        // xerces extensions namespace
        public static readonly string URI_XERCES_EXTENSIONS = "http://xerces.apache.org";

        // all possible schema element names
        public const string ELT_ALL = "all";

        public const string ELT_ASSERT = "assert";

        public const string ELT_ASSERTION = "assertion";

        public const string ELT_ALTERNATIVE = "alternative";

        public const string ELT_ANNOTATION = "annotation";

        public const string ELT_ANY = "any";

        public const string ELT_ANYATTRIBUTE = "anyAttribute";

        public const string ELT_APPINFO = "appinfo";

        public const string ELT_ATTRIBUTE = "attribute";

        public const string ELT_ATTRIBUTEGROUP = "attributeGroup";

        public const string ELT_CHOICE = "choice";

        public const string ELT_COMPLEXCONTENT = "complexContent";

        public const string ELT_COMPLEXTYPE = "complexType";

        public const string ELT_DEFAULTOPENCONTENT = "defaultOpenContent";

        public const string ELT_DOCUMENTATION = "documentation";

        public const string ELT_ELEMENT = "element";

        public const string ELT_ENUMERATION = "enumeration";

        public const string ELT_EXPLICITTIMEZONE = "explicitTimezone";

        public const string ELT_EXTENSION = "extension";

        public const string ELT_FIELD = "field";

        public const string ELT_FRACTIONDIGITS = "fractionDigits";

        public const string ELT_GROUP = "group";

        public const string ELT_IMPORT = "import";

        public const string ELT_INCLUDE = "include";

        public const string ELT_KEY = "key";

        public const string ELT_KEYREF = "keyref";

        public const string ELT_LENGTH = "length";

        public const string ELT_LIST = "list";

        public const string ELT_MAXEXCLUSIVE = "maxExclusive";

        public const string ELT_MAXINCLUSIVE = "maxInclusive";

        public const string ELT_MAXLENGTH = "maxLength";

        public const string ELT_MAXSCALE = "maxScale";

        public const string ELT_MINEXCLUSIVE = "minExclusive";

        public const string ELT_MININCLUSIVE = "minInclusive";

        public const string ELT_MINLENGTH = "minLength";

        public const string ELT_MINSCALE = "minScale";

        public const string ELT_NOTATION = "notation";

        public const string ELT_OPENCONTENT = "openContent";

        public const string ELT_OVERRIDE = "override";

        public const string ELT_PATTERN = "pattern";

        public const string ELT_REDEFINE = "redefine";

        public const string ELT_RESTRICTION = "restriction";

        public const string ELT_SCHEMA = "schema";

        public const string ELT_SELECTOR = "selector";

        public const string ELT_SEQUENCE = "sequence";

        public const string ELT_SIMPLECONTENT = "simpleContent";

        public const string ELT_SIMPLETYPE = "simpleType";

        public const string ELT_TOTALDIGITS = "totalDigits";

        public const string ELT_UNION = "union";

        public const string ELT_UNIQUE = "unique";

        public const string ELT_WHITESPACE = "whiteSpace";

        // all possible schema attribute names (and xml:lang defined on <schema> and <documentation>)
        public const string ATT_ABSTRACT = "abstract";

        public const string ATT_APPLIESTOEMPTY = "appliesToEmpty";

        public const string ATT_ATTRIBUTEFORMDEFAULT = "attributeFormDefault";

        public const string ATT_BASE = "base";

        public const string ATT_BLOCK = "block";

        public const string ATT_BLOCKDEFAULT = "blockDefault";

        public const string ATT_DEFAULT = "default";

        public const string ATT_DEFAULTATTRIBUTESAPPLY = "defaultAttributesApply";

        public const string ATT_DEFAULTATTRIBUTES = "defaultAttributes";

        public const string ATT_ELEMENTFORMDEFAULT = "elementFormDefault";

        public const string ATT_FINAL = "final";

        public const string ATT_FINALDEFAULT = "finalDefault";

        public const string ATT_FIXED = "fixed";

        public const string ATT_FORM = "form";

        public const string ATT_ID = "id";

        public const string ATT_ITEMTYPE = "itemType";

        public const string ATT_MAXOCCURS = "maxOccurs";

        public const string ATT_MEMBERTYPES = "memberTypes";

        public const string ATT_MINOCCURS = "minOccurs";

        public const string ATT_MIXED = "mixed";

        public const string ATT_MODE = "mode";

        public const string ATT_NAME = "name";

        public const string ATT_NAMESPACE = "namespace";

        public const string ATT_NILLABLE = "nillable";

        public const string ATT_NOTNAMESPACE = "notNamespace";

        public const string ATT_NOTQNAME = "notQName";

        public const string ATT_PROCESSCONTENTS = "processContents";

        public const string ATT_REF = "ref";

        public const string ATT_REFER = "refer";

        public const string ATT_SCHEMALOCATION = "schemaLocation";

        public const string ATT_SOURCE = "source";

        public const string ATT_SUBSTITUTIONGROUP = "substitutionGroup";

        public const string ATT_SYSTEM = "system";

        public const string ATT_PUBLIC = "public";

        public const string ATT_TARGETNAMESPACE = "targetNamespace";

        public const string ATT_TEST = "test";

        public const string ATT_TYPE = "type";

        public const string ATT_USE = "use";

        public const string ATT_VALUE = "value";

        public const string ATT_VERSION = "version";

        public const string ATT_XML_LANG = "xml:lang";

        public const string ATT_XPATH = "xpath";

        public const string ATT_XPATH_DEFAULT_NS = "xpathDefaultNamespace";

        public const string ATT_MINVERSION = "minVersion";

        public const string ATT_MAXVERSION = "maxVersion";

        public const string ATT_TYPEAVAILABLE = "typeAvailable";

        public const string ATT_TYPEUNAVAILABLE = "typeUnavailable";

        public const string ATT_FACETAVAILABLE = "facetAvailable";

        public const string ATT_FACETUNAVAILABLE = "facetUnavailable";

        public const string ATT_INHERITABLE = "inheritable";

        public const string ATT_ASSERT_MESSAGE = "message";

        // all possible schema attribute values
        public const string ATTVAL_TWOPOUNDANY = "##any";

        public const string ATTVAL_TWOPOUNDDEFAULTNS = "##defaultNamespace";

        public const string ATTVAL_TWOPOUNDDEFINED = "##defined";

        public const string ATTVAL_TWOPOUNDDEFINEDSIBLING = "##definedSibling";

        public const string ATTVAL_TWOPOUNDLOCAL = "##local";

        public const string ATTVAL_TWOPOUNDOTHER = "##other";

        public const string ATTVAL_TWOPOUNDTARGETNS = "##targetNamespace";

        public const string ATTVAL_POUNDALL = "#all";

        public const string ATTVAL_FALSE_0 = "0";

        public const string ATTVAL_TRUE_1 = "1";

        public const string ATTVAL_ANYATOMICTYPE = "anyAtomicType";

        public const string ATTVAL_ANYSIMPLETYPE = "anySimpleType";

        public const string ATTVAL_ANYTYPE = "anyType";

        public const string ATTVAL_ANYURI = "anyURI";

        public const string ATTVAL_BASE64BINARY = "base64Binary";

        public const string ATTVAL_BOOLEAN = "boolean";

        public const string ATTVAL_BYTE = "byte";

        public const string ATTVAL_COLLAPSE = "collapse";

        public const string ATTVAL_DATE = "date";

        public const string ATTVAL_DATETIME = "dateTime";

        public const string ATTVAL_DAY = "gDay";

        public const string ATTVAL_DECIMAL = "decimal";

        public const string ATTVAL_DOUBLE = "double";

        public const string ATTVAL_DURATION = "duration";

        public const string ATTVAL_ENTITY = "ENTITY";

        public const string ATTVAL_ENTITIES = "ENTITIES";

        public const string ATTVAL_EXTENSION = "extension";

        public const string ATTVAL_FALSE = "false";

        public const string ATTVAL_FLOAT = "float";

        public const string ATTVAL_HEXBINARY = "hexBinary";

        public const string ATTVAL_ID = "ID";

        public const string ATTVAL_IDREF = "IDREF";

        public const string ATTVAL_IDREFS = "IDREFS";

        public const string ATTVAL_INT = "int";

        public const string ATTVAL_INTEGER = "integer";

        public const string ATTVAL_INTERLEAVE = "interleave";

        public const string ATTVAL_LANGUAGE = "language";

        public const string ATTVAL_LAX = "lax";

        public const string ATTVAL_LIST = "list";

        public const string ATTVAL_LONG = "long";

        public const string ATTVAL_NAME = "Name";

        public const string ATTVAL_NEGATIVEINTEGER = "negativeInteger";

        public const string ATTVAL_MONTH = "gMonth";

        public const string ATTVAL_MONTHDAY = "gMonthDay";

        public const string ATTVAL_NCNAME = "NCName";

        public const string ATTVAL_NMTOKEN = "NMTOKEN";

        public const string ATTVAL_NMTOKENS = "NMTOKENS";

        public const string ATTVAL_NONE = "none";

        public const string ATTVAL_NONNEGATIVEINTEGER = "nonNegativeInteger";

        public const string ATTVAL_NONPOSITIVEINTEGER = "nonPositiveInteger";

        public const string ATTVAL_NORMALIZEDSTRING = "normalizedString";

        public const string ATTVAL_NOTATION = "NOTATION";

        public const string ATTVAL_OPTIONAL = "optional";

        public const string ATTVAL_POSITIVEINTEGER = "positiveInteger";

        public const string ATTVAL_PRESERVE = "preserve";

        public const string ATTVAL_PROHIBITED = "prohibited";

        public const string ATTVAL_QNAME = "QName";

        public const string ATTVAL_QUALIFIED = "qualified";

        public const string ATTVAL_REPLACE = "replace";

        public const string ATTVAL_REQUIRED = "required";

        public const string ATTVAL_RESTRICTION = "restriction";

        public const string ATTVAL_SHORT = "short";

        public const string ATTVAL_SKIP = "skip";

        public const string ATTVAL_STRICT = "strict";

        public const string ATTVAL_STRING = "string";

        public const string ATTVAL_SUBSTITUTION = "substitution";

        public const string ATTVAL_SUFFIX = "suffix";

        public const string ATTVAL_TIME = "time";

        public const string ATTVAL_TOKEN = "token";

        public const string ATTVAL_TRUE = "true";

        public const string ATTVAL_UNBOUNDED = "unbounded";

        public const string ATTVAL_UNION = "union";

        public const string ATTVAL_UNQUALIFIED = "unqualified";

        public const string ATTVAL_UNSIGNEDBYTE = "unsignedByte";

        public const string ATTVAL_UNSIGNEDINT = "unsignedInt";

        public const string ATTVAL_UNSIGNEDLONG = "unsignedLong";

        public const string ATTVAL_UNSIGNEDSHORT = "unsignedShort";

        public const string ATTVAL_YEAR = "gYear";

        public const string ATTVAL_YEARMONTH = "gYearMonth";

        public const string ATTVAL_PRECISIONDECIMAL = "precisionDecimal";

        public const string ATTVAL_YEARMONTHDURATION = "yearMonthDuration";

        public const string ATTVAL_DAYTIMEDURATION = "dayTimeDuration";

        public const string ATTVAL_DATETIMESTAMP = "dateTimeStamp";

        // form qualified/unqualified
        public const short FORM_UNQUALIFIED = 0;

        public const short FORM_QUALIFIED = 1;

        // attribute use
        public const short USE_OPTIONAL = 0;

        public const short USE_REQUIRED = 1;

        public const short USE_PROHIBITED = 2;

        // maxOccurs = "unbounded"
        public const int OCCURRENCE_UNBOUNDED = -1;

        // a placeholder definition used for assertions error messages
        public const string ASSERT_ERRORMSG_PLACEHOLDER_REGEX = "\\{\\$value\\}";

        // warning message string when an assert or, a CTA XPath expression (in full mode) contains tokens '/' or '//'
        public static readonly string XS11_XPATHEXPR_COMPILE_WRN_MESG_1 = "Expression starts with / or //";
    }
}
