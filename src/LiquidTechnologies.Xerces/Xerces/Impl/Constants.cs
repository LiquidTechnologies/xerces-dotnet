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
// (org/apache/xerces/impl/Constants.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>Commonly used constants.</summary>
    public sealed class Constants
    {
        //
        // Constants
        //
        // Schema Types:
        public static readonly string NS_XMLSCHEMA = "http://www.w3.org/2001/XMLSchema";

        public static readonly string NS_DTD = "http://www.w3.org/TR/REC-xml";

        // Schema Versions:
        public static readonly string W3C_XML_SCHEMA10_NS_URI = "http://www.w3.org/XML/XMLSchema/v1.0";

        public static readonly string W3C_XML_SCHEMA11_NS_URI = "http://www.w3.org/XML/XMLSchema/v1.1";

        public static readonly string W3C_XML_SCHEMA10EX_NS_URI = "http://www.w3.org/XML/XMLSchema/v1.0EX";

        // sax features
        /// <summary>SAX feature prefix ("http://xml.org/sax/features/").</summary>
        public static readonly string SAX_FEATURE_PREFIX = "http://xml.org/sax/features/";

        /// <summary>Namespaces feature ("namespaces").</summary>
        public const string NAMESPACES_FEATURE = "namespaces";

        /// <summary>Namespace prefixes feature ("namespace-prefixes").</summary>
        public const string NAMESPACE_PREFIXES_FEATURE = "namespace-prefixes";

        /// <summary>String interning feature ("string-interning").</summary>
        public const string STRING_INTERNING_FEATURE = "string-interning";

        /// <summary>Validation feature ("validation").</summary>
        public const string VALIDATION_FEATURE = "validation";

        /// <summary>External general entities feature ("external-general-entities ").</summary>
        public const string EXTERNAL_GENERAL_ENTITIES_FEATURE = "external-general-entities";

        /// <summary>External parameter entities feature ("external-parameter-entities ").</summary>
        public const string EXTERNAL_PARAMETER_ENTITIES_FEATURE = "external-parameter-entities";

        /// <summary>Lexical handler parameter entities feature ("lexical-handler/parameter-entities").</summary>
        public const string LEXICAL_HANDLER_PARAMETER_ENTITIES_FEATURE = "lexical-handler/parameter-entities";

        /// <summary>Is standalone feature ("is-standalone").</summary>
        public const string IS_STANDALONE_FEATURE = "is-standalone";

        /// <summary>Resolve DTD URIs feature ("resolve-dtd-uris").</summary>
        public const string RESOLVE_DTD_URIS_FEATURE = "resolve-dtd-uris";

        /// <summary>Use Attributes2 feature ("use-attributes2").</summary>
        public const string USE_ATTRIBUTES2_FEATURE = "use-attributes2";

        /// <summary>Use Locator2 feature ("use-locator2").</summary>
        public const string USE_LOCATOR2_FEATURE = "use-locator2";

        /// <summary>Use EntityResolver2 feature ("use-entity-resolver2").</summary>
        public const string USE_ENTITY_RESOLVER2_FEATURE = "use-entity-resolver2";

        /// <summary>Unicode normalization checking feature ("unicode-normalization-checking").</summary>
        public const string UNICODE_NORMALIZATION_CHECKING_FEATURE = "unicode-normalization-checking";

        /// <summary>xmlns URIs feature ("xmlns-uris").</summary>
        public const string XMLNS_URIS_FEATURE = "xmlns-uris";

        /// <summary>XML 1.1 feature ("xml-1.1").</summary>
        public const string XML_11_FEATURE = "xml-1.1";

        /// <summary>Allow unparsed entity and notation declaration events to be sent after the end DTD event ("allow-dtd-events-after-endDTD")</summary>
        public const string ALLOW_DTD_EVENTS_AFTER_ENDDTD_FEATURE = "allow-dtd-events-after-endDTD";

        // sax properties
        /// <summary>SAX property prefix ("http://xml.org/sax/properties/").</summary>
        public static readonly string SAX_PROPERTY_PREFIX = "http://xml.org/sax/properties/";

        /// <summary>Declaration handler property ("declaration-handler").</summary>
        public const string DECLARATION_HANDLER_PROPERTY = "declaration-handler";

        /// <summary>Lexical handler property ("lexical-handler").</summary>
        public const string LEXICAL_HANDLER_PROPERTY = "lexical-handler";

        /// <summary>DOM node property ("dom-node").</summary>
        public const string DOM_NODE_PROPERTY = "dom-node";

        /// <summary>XML string property ("xml-string").</summary>
        public const string XML_STRING_PROPERTY = "xml-string";

        /// <summary>Document XML version property ("document-xml-version").</summary>
        public const string DOCUMENT_XML_VERSION_PROPERTY = "document-xml-version";

        //
        // JAXP properties
        //
        /// <summary>JAXP property prefix ("http://java.sun.com/xml/jaxp/properties/").</summary>
        public static readonly string JAXP_PROPERTY_PREFIX = "http://java.sun.com/xml/jaxp/properties/";

        /// <summary>JAXP schemaSource property: when used internally may include DTD sources (DOM)</summary>
        public const string SCHEMA_SOURCE = "schemaSource";

        /// <summary>JAXP schemaSource language: when used internally may include DTD namespace (DOM)</summary>
        public const string SCHEMA_LANGUAGE = "schemaLanguage";

        //
        // DOM features
        //
        /// <summary>Comments feature ("include-comments").</summary>
        public const string INCLUDE_COMMENTS_FEATURE = "include-comments";

        /// <summary>Create cdata nodes feature ("create-cdata-nodes").</summary>
        public const string CREATE_CDATA_NODES_FEATURE = "create-cdata-nodes";

        /// <summary>Feature id: load as infoset.</summary>
        public const string LOAD_AS_INFOSET = "load-as-infoset";

        //
        // Constants: DOM Level 3 feature ids
        //
        public const string DOM_CANONICAL_FORM = "canonical-form";

        public const string DOM_CDATA_SECTIONS = "cdata-sections";

        public const string DOM_COMMENTS = "comments";

        // REVISIT: this feature seems to have no effect for Xerces
        public const string DOM_CHARSET_OVERRIDES_XML_ENCODING = "charset-overrides-xml-encoding";

        public const string DOM_DATATYPE_NORMALIZATION = "datatype-normalization";

        public const string DOM_ENTITIES = "entities";

        public const string DOM_INFOSET = "infoset";

        public const string DOM_NAMESPACES = "namespaces";

        public const string DOM_NAMESPACE_DECLARATIONS = "namespace-declarations";

        public const string DOM_SUPPORTED_MEDIATYPES_ONLY = "supported-media-types-only";

        public const string DOM_VALIDATE_IF_SCHEMA = "validate-if-schema";

        public const string DOM_VALIDATE = "validate";

        public const string DOM_ELEMENT_CONTENT_WHITESPACE = "element-content-whitespace";

        // DOM Level 3 features defined in Core:
        public const string DOM_DISCARD_DEFAULT_CONTENT = "discard-default-content";

        public const string DOM_NORMALIZE_CHARACTERS = "normalize-characters";

        public const string DOM_CHECK_CHAR_NORMALIZATION = "check-character-normalization";

        public const string DOM_WELLFORMED = "well-formed";

        public const string DOM_SPLIT_CDATA = "split-cdata-sections";

        // Load and Save
        public const string DOM_FORMAT_PRETTY_PRINT = "format-pretty-print";

        public const string DOM_XMLDECL = "xml-declaration";

        public const string DOM_UNKNOWNCHARS = "unknown-characters";

        public const string DOM_CERTIFIED = "certified";

        public const string DOM_DISALLOW_DOCTYPE = "disallow-doctype";

        public const string DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS = "ignore-unknown-character-denormalizations";

        // DOM Properties
        public const string DOM_RESOURCE_RESOLVER = "resource-resolver";

        public const string DOM_ERROR_HANDLER = "error-handler";

        public const string DOM_SCHEMA_TYPE = "schema-type";

        public const string DOM_SCHEMA_LOCATION = "schema-location";

        // XSModel
        public const string DOM_PSVI = "psvi";

        // xerces features
        /// <summary>Xerces features prefix ("http://apache.org/xml/features/").</summary>
        public static readonly string XERCES_FEATURE_PREFIX = "http://apache.org/xml/features/";

        /// <summary>Schema validation feature ("validation/schema").</summary>
        public const string SCHEMA_VALIDATION_FEATURE = "validation/schema";

        /// <summary>Expose schema normalized values</summary>
        public const string SCHEMA_NORMALIZED_VALUE = "validation/schema/normalized-value";

        /// <summary>Send schema default value via characters()</summary>
        public const string SCHEMA_ELEMENT_DEFAULT = "validation/schema/element-default";

        /// <summary>Schema full constraint checking ("validation/schema-full-checking").</summary>
        public const string SCHEMA_FULL_CHECKING = "validation/schema-full-checking";

        /// <summary>Augment Post-Schema-Validation-Infoset</summary>
        public const string SCHEMA_AUGMENT_PSVI = "validation/schema/augment-psvi";

        /// <summary>Dynamic validation feature ("validation/dynamic").</summary>
        public const string DYNAMIC_VALIDATION_FEATURE = "validation/dynamic";

        /// <summary>Warn on duplicate attribute declaration feature ("validation/warn-on-duplicate-attdef").</summary>
        public const string WARN_ON_DUPLICATE_ATTDEF_FEATURE = "validation/warn-on-duplicate-attdef";

        /// <summary>Warn on undeclared element feature ("validation/warn-on-undeclared-elemdef").</summary>
        public const string WARN_ON_UNDECLARED_ELEMDEF_FEATURE = "validation/warn-on-undeclared-elemdef";

        /// <summary>Warn on duplicate entity declaration feature ("warn-on-duplicate-entitydef").</summary>
        public const string WARN_ON_DUPLICATE_ENTITYDEF_FEATURE = "warn-on-duplicate-entitydef";

        /// <summary>Allow Java encoding names feature ("allow-java-encodings").</summary>
        public const string ALLOW_JAVA_ENCODINGS_FEATURE = "allow-java-encodings";

        /// <summary>Disallow DOCTYPE declaration feature ("disallow-doctype-decl").</summary>
        public const string DISALLOW_DOCTYPE_DECL_FEATURE = "disallow-doctype-decl";

        /// <summary>Continue after fatal error feature ("continue-after-fatal-error").</summary>
        public const string CONTINUE_AFTER_FATAL_ERROR_FEATURE = "continue-after-fatal-error";

        /// <summary>Load dtd grammar when nonvalidating feature ("nonvalidating/load-dtd-grammar").</summary>
        public const string LOAD_DTD_GRAMMAR_FEATURE = "nonvalidating/load-dtd-grammar";

        /// <summary>Load external dtd when nonvalidating feature ("nonvalidating/load-external-dtd").</summary>
        public const string LOAD_EXTERNAL_DTD_FEATURE = "nonvalidating/load-external-dtd";

        /// <summary>Defer node expansion feature ("dom/defer-node-expansion").</summary>
        public const string DEFER_NODE_EXPANSION_FEATURE = "dom/defer-node-expansion";

        /// <summary>Create entity reference nodes feature ("dom/create-entity-ref-nodes").</summary>
        public const string CREATE_ENTITY_REF_NODES_FEATURE = "dom/create-entity-ref-nodes";

        /// <summary>Include ignorable whitespace feature ("dom/include-ignorable-whitespace").</summary>
        public const string INCLUDE_IGNORABLE_WHITESPACE = "dom/include-ignorable-whitespace";

        /// <summary>Default attribute values feature ("validation/default-attribute-values").</summary>
        public const string DEFAULT_ATTRIBUTE_VALUES_FEATURE = "validation/default-attribute-values";

        /// <summary>Validate content models feature ("validation/validate-content-models").</summary>
        public const string VALIDATE_CONTENT_MODELS_FEATURE = "validation/validate-content-models";

        /// <summary>Validate datatypes feature ("validation/validate-datatypes").</summary>
        public const string VALIDATE_DATATYPES_FEATURE = "validation/validate-datatypes";

        /// <summary>Balance syntax trees feature ("validation/balance-syntax-trees").</summary>
        public const string BALANCE_SYNTAX_TREES = "validation/balance-syntax-trees";

        /// <summary>Notify character references feature (scanner/notify-char-refs").</summary>
        public const string NOTIFY_CHAR_REFS_FEATURE = "scanner/notify-char-refs";

        /// <summary>Notify built-in (&amp;amp;, etc.) references feature (scanner/notify-builtin-refs").</summary>
        public const string NOTIFY_BUILTIN_REFS_FEATURE = "scanner/notify-builtin-refs";

        /// <summary>Standard URI conformant feature ("standard-uri-conformant").</summary>
        public const string STANDARD_URI_CONFORMANT_FEATURE = "standard-uri-conformant";

        /// <summary>Generate synthetic annotations feature ("generate-synthetic-annotations").</summary>
        public const string GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE = "generate-synthetic-annotations";

        /// <summary>Validate annotations feature ("validate-annotations").</summary>
        public const string VALIDATE_ANNOTATIONS_FEATURE = "validate-annotations";

        /// <summary>Honour all schemaLocations feature ("honour-all-schemaLocations").</summary>
        public const string HONOUR_ALL_SCHEMALOCATIONS_FEATURE = "honour-all-schemaLocations";

        /// <summary>Namespace growth feature ("namespace-growth").</summary>
        public const string NAMESPACE_GROWTH_FEATURE = "namespace-growth";

        /// <summary>Tolerate duplicates feature ("internal/tolerate-duplicates").</summary>
        public const string TOLERATE_DUPLICATES_FEATURE = "internal/tolerate-duplicates";

        /// <summary>String interned feature ("internal/strings-interned").</summary>
        public const string STRINGS_INTERNED_FEATURE = "internal/strings-interned";

        /// <summary>XInclude processing feature ("xinclude").</summary>
        public const string XINCLUDE_FEATURE = "xinclude";

        /// <summary>XInclude fixup base URIs feature ("xinclude/fixup-base-uris").</summary>
        public const string XINCLUDE_FIXUP_BASE_URIS_FEATURE = "xinclude/fixup-base-uris";

        /// <summary>XInclude fixup language feature ("xinclude/fixup-language").</summary>
        public const string XINCLUDE_FIXUP_LANGUAGE_FEATURE = "xinclude/fixup-language";

        /// <summary>
        /// Feature to ignore xsi:type attributes on elements during validation,
        /// until a global element declaration is found. ("validation/schema/ignore-xsi-type-until-elemdecl")
        /// If this feature is on when validating a document, then beginning at the validation root
        /// element, xsi:type attributes are ignored until a global element declaration is
        /// found for an element.  Once a global element declaration has been found, xsi:type
        /// attributes will start being processed for the sub-tree beginning at the element for
        /// which the declaration was found.
        ///
        /// Suppose an element A has two element children, B and C.
        ///
        /// If a global element declaration is found for A, xsi:type attributes on A, B and C,
        /// and all of B and C's descendents, will be processed.
        ///
        /// If no global element declaration is found for A or B, but one is found for C,
        /// then xsi:type attributes will be ignored on A and B (and any descendents of B,
        /// until a global element declaration is found), but xsi:type attributes will be
        /// processed for C and all of C's descendents.
        ///
        /// Once xsi:type attributes stop being ignored for a subtree, they do not start
        /// being ignored again, even if more elements are encountered for which no global
        /// element declaration can be found.
        /// </summary>
        public const string IGNORE_XSI_TYPE_FEATURE = "validation/schema/ignore-xsi-type-until-elemdecl";

        /// <summary>Perform checking of ID/IDREFs ("validation/id-idref-checking")</summary>
        public const string ID_IDREF_CHECKING_FEATURE = "validation/id-idref-checking";

        /// <summary>Feature to ignore errors caused by identity constraints ("validation/identity-constraint-checking")</summary>
        public const string IDC_CHECKING_FEATURE = "validation/identity-constraint-checking";

        /// <summary>Feature to ignore errors caused by type alternatives</summary>
        public const string TYPE_ALTERNATIVES_CHEKING_FEATURE = "validation/type-alternative-checking";

        /// <summary>Feature to allow full XPath 2.0 checking for CTA processing</summary>
        public const string CTA_FULL_XPATH_CHECKING_FEATURE = "validation/cta-full-xpath-checking";

        /// <summary>Feature to allow if comments and PIs should be available in <assert> XDM trees</summary>
        public const string ASSERT_COMMENT_PI_CHECKING_FEATURE = "validation/assert-comments-and-pi-checking";

        /// <summary>Feature to ignore errors caused by unparsed entities ("validation/unparsed-entity-checking")</summary>
        public const string UNPARSED_ENTITY_CHECKING_FEATURE = "validation/unparsed-entity-checking";

        /// <summary>
        /// Internal feature. When set to true the schema validator will only use
        /// schema components from the grammar pool provided.
        /// </summary>
        public const string USE_GRAMMAR_POOL_ONLY_FEATURE = "internal/validation/schema/use-grammar-pool-only";

        /// <summary>
        /// Internal performance related feature:
        /// false - the parser settings (features/properties) have not changed between 2 parses
        /// true - the parser settings have changed between 2 parses
        /// NOTE: this feature should only be set by the parser configuration.
        /// </summary>
        public const string PARSER_SETTINGS = "internal/parser-settings";

        // xerces properties
        /// <summary>Xerces properties prefix ("http://apache.org/xml/properties/").</summary>
        public static readonly string XERCES_PROPERTY_PREFIX = "http://apache.org/xml/properties/";

        /// <summary>Current element node property ("dom/current-element-node").</summary>
        public const string CURRENT_ELEMENT_NODE_PROPERTY = "dom/current-element-node";

        /// <summary>Document class name property ("dom/document-class-name").</summary>
        public const string DOCUMENT_CLASS_NAME_PROPERTY = "dom/document-class-name";

        /// <summary>Symbol table property ("internal/symbol-table").</summary>
        public const string SYMBOL_TABLE_PROPERTY = "internal/symbol-table";

        /// <summary>Error reporter property ("internal/error-reporter").</summary>
        public const string ERROR_REPORTER_PROPERTY = "internal/error-reporter";

        /// <summary>Error handler property ("internal/error-handler").</summary>
        public const string ERROR_HANDLER_PROPERTY = "internal/error-handler";

        /// <summary>XInclude handler property ("internal/xinclude-handler").</summary>
        public const string XINCLUDE_HANDLER_PROPERTY = "internal/xinclude-handler";

        /// <summary>XPointer handler property ("internal/xpointer-handler").</summary>
        public const string XPOINTER_HANDLER_PROPERTY = "internal/xpointer-handler";

        /// <summary>Entity manager property ("internal/entity-manager").</summary>
        public const string ENTITY_MANAGER_PROPERTY = "internal/entity-manager";

        /// <summary>Input buffer size property ("input-buffer-size").</summary>
        public const string BUFFER_SIZE_PROPERTY = "input-buffer-size";

        /// <summary>Security manager property ("security-manager").</summary>
        public const string SECURITY_MANAGER_PROPERTY = "security-manager";

        /// <summary>Locale property ("locale").</summary>
        public const string LOCALE_PROPERTY = "locale";

        /// <summary>Entity resolver property ("internal/entity-resolver").</summary>
        public const string ENTITY_RESOLVER_PROPERTY = "internal/entity-resolver";

        /// <summary>Grammar pool property ("internal/grammar-pool").</summary>
        public const string XMLGRAMMAR_POOL_PROPERTY = "internal/grammar-pool";

        /// <summary>Datatype validator factory ("internal/datatype-validator-factory").</summary>
        public const string DATATYPE_VALIDATOR_FACTORY_PROPERTY = "internal/datatype-validator-factory";

        /// <summary>Document scanner property ("internal/document-scanner").</summary>
        public const string DOCUMENT_SCANNER_PROPERTY = "internal/document-scanner";

        /// <summary>DTD scanner property ("internal/dtd-scanner").</summary>
        public const string DTD_SCANNER_PROPERTY = "internal/dtd-scanner";

        /// <summary>DTD processor property ("internal/dtd-processor").</summary>
        public const string DTD_PROCESSOR_PROPERTY = "internal/dtd-processor";

        /// <summary>Validator property ("internal/validator").</summary>
        public const string VALIDATOR_PROPERTY = "internal/validator";

        /// <summary>Validator property ("internal/validator/dtd").</summary>
        public const string DTD_VALIDATOR_PROPERTY = "internal/validator/dtd";

        /// <summary>Validator property ("internal/validator/schema").</summary>
        public const string SCHEMA_VALIDATOR_PROPERTY = "internal/validator/schema";

        /// <summary>No namespace schema location property ("schema/external-schemaLocation").</summary>
        public const string SCHEMA_LOCATION = "schema/external-schemaLocation";

        /// <summary>Schema location property ("schema/external-noNamespaceSchemaLocation").</summary>
        public const string SCHEMA_NONS_LOCATION = "schema/external-noNamespaceSchemaLocation";

        /// <summary>Namespace binder property ("internal/namespace-binder").</summary>
        public const string NAMESPACE_BINDER_PROPERTY = "internal/namespace-binder";

        /// <summary>Namespace context property ("internal/namespace-context").</summary>
        public const string NAMESPACE_CONTEXT_PROPERTY = "internal/namespace-context";

        /// <summary>Validation manager property ("internal/validation-manager").</summary>
        public const string VALIDATION_MANAGER_PROPERTY = "internal/validation-manager";

        /// <summary>Schema type for the root element in a document ("validation/schema/root-type-definition").</summary>
        public const string ROOT_TYPE_DEFINITION_PROPERTY = "validation/schema/root-type-definition";

        /// <summary>Schema element declaration for the root element in a document ("validation/schema/root-element-declaration").</summary>
        public const string ROOT_ELEMENT_DECLARATION_PROPERTY = "validation/schema/root-element-declaration";

        /// <summary>Schema element declaration for the root element in a document ("internal/validation/schema/dv-factory").</summary>
        public const string SCHEMA_DV_FACTORY_PROPERTY = "internal/validation/schema/dv-factory";

        /// <summary>XML Schema version property ("validation/schema/version").</summary>
        public const string XML_SCHEMA_VERSION_PROPERTY = "validation/schema/version";

        /// <summary>Datatype XML version property ("validation/schema/datatype-xml-version").</summary>
        public const string DATATYPE_XML_VERSION_PROPERTY = "validation/schema/datatype-xml-version";

        // general constants
        /// <summary>Element PSVI is stored in augmentations using string "ELEMENT_PSVI"</summary>
        public const string ELEMENT_PSVI = "ELEMENT_PSVI";

        /// <summary>Attribute PSVI is stored in augmentations using string "ATTRIBUTE_PSVI"</summary>
        public const string ATTRIBUTE_PSVI = "ATTRIBUTE_PSVI";

        /// <summary>
        /// Boolean indicating whether an attribute is declared in the DTD is stored
        /// in augmentations using the string "ATTRIBUTE_DECLARED". The absence of this
        /// augmentation indicates that the attribute was not declared in the DTD.
        /// </summary>
        public const string ATTRIBUTE_DECLARED = "ATTRIBUTE_DECLARED";

        /// <summary>
        /// Boolean indicating whether an entity referenced in the document has
        /// not been read is stored in augmentations using the string "ENTITY_SKIPPED".
        /// The absence of this augmentation indicates that the entity had a
        /// declaration and was expanded.
        /// </summary>
        public const string ENTITY_SKIPPED = "ENTITY_SKIPPED";

        public const string DTD_INTERNAL_SUBSET = "DTD_INTERNAL_SUBSET";

        public const string PARAMETER_ENTITY_REFERENCE_COUNT = "PARAMETER_ENTITY_REFERENCE_COUNT";

        /// <summary>
        /// Boolean indicating whether a character is a probable white space
        /// character (ch &lt;= 0x20) that was the replacement text of a character
        /// reference is stored in augmentations using the string "CHAR_REF_PROBABLE_WS".
        /// The absence of this augmentation indicates that the character is not
        /// probable white space and/or was not included from a character reference.
        /// </summary>
        public const string CHAR_REF_PROBABLE_WS = "CHAR_REF_PROBABLE_WS";

        // XML version constants
        public const short XML_VERSION_ERROR = -1;

        public const short XML_VERSION_1_0 = 1;

        public const short XML_VERSION_1_1 = 2;

        // Constant to enable Schema 1.1 support
        public static readonly bool SCHEMA_1_1_SUPPORT = true;

        public const short SCHEMA_VERSION_1_0 = 1;

        public const short SCHEMA_VERSION_1_0_EXTENDED = 2;

        public const short SCHEMA_VERSION_1_1 = 4;

        // Constants to support XML Schema 1.1 conditional inclusion functionality
        public const short IS_TYPE = 0;

        public const short IS_FACET = 1;

        public const short TYPE_AND_FACET_AVAILABILITY = 2;

        public const short TYPE_AND_FACET_UNAVAILABILITY = 3;

        // Constants to support XPath 2.0 processor uses
        public const string XPATH2_NAMESPACE_CONTEXT = "XPATH2_NS_CONTEXT";

        public const string XML_BASE_URI = "XML_BASE_URI";

        public const string IS_CTA_EVALUATOR = "CTA-EVALUATOR";

        // private
        /// <summary>SAX features.</summary>
        private static readonly string[] fgSAXFeatures = {
            NAMESPACES_FEATURE,
            NAMESPACE_PREFIXES_FEATURE,
            STRING_INTERNING_FEATURE,
            VALIDATION_FEATURE,
            EXTERNAL_GENERAL_ENTITIES_FEATURE,
            EXTERNAL_PARAMETER_ENTITIES_FEATURE,
    };

        /// <summary>SAX properties.</summary>
        private static readonly string[] fgSAXProperties = {
            DECLARATION_HANDLER_PROPERTY,
            LEXICAL_HANDLER_PROPERTY,
            DOM_NODE_PROPERTY,
            XML_STRING_PROPERTY,
    };

        /// <summary>Xerces features.</summary>
        private static readonly string[] fgXercesFeatures = {
            SCHEMA_VALIDATION_FEATURE,
            SCHEMA_FULL_CHECKING,
            DYNAMIC_VALIDATION_FEATURE,
            WARN_ON_DUPLICATE_ATTDEF_FEATURE,
            WARN_ON_UNDECLARED_ELEMDEF_FEATURE,
            ALLOW_JAVA_ENCODINGS_FEATURE,
            CONTINUE_AFTER_FATAL_ERROR_FEATURE,
            LOAD_DTD_GRAMMAR_FEATURE,
            LOAD_EXTERNAL_DTD_FEATURE,
            //DEFER_NODE_EXPANSION_FEATURE,
            CREATE_ENTITY_REF_NODES_FEATURE,
            INCLUDE_IGNORABLE_WHITESPACE,
            //GRAMMAR_ACCESS_FEATURE,
            DEFAULT_ATTRIBUTE_VALUES_FEATURE,
            VALIDATE_CONTENT_MODELS_FEATURE,
            VALIDATE_DATATYPES_FEATURE,
            BALANCE_SYNTAX_TREES,
            NOTIFY_CHAR_REFS_FEATURE,
            NOTIFY_BUILTIN_REFS_FEATURE,
            DISALLOW_DOCTYPE_DECL_FEATURE,
            STANDARD_URI_CONFORMANT_FEATURE,
            GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE,
            VALIDATE_ANNOTATIONS_FEATURE,
            HONOUR_ALL_SCHEMALOCATIONS_FEATURE,
            XINCLUDE_FEATURE,
            XINCLUDE_FIXUP_BASE_URIS_FEATURE,
            XINCLUDE_FIXUP_LANGUAGE_FEATURE,
            IGNORE_XSI_TYPE_FEATURE,
            ID_IDREF_CHECKING_FEATURE,
            IDC_CHECKING_FEATURE,
            UNPARSED_ENTITY_CHECKING_FEATURE,
            NAMESPACE_GROWTH_FEATURE,
            TOLERATE_DUPLICATES_FEATURE,
            STRINGS_INTERNED_FEATURE,
            TYPE_ALTERNATIVES_CHEKING_FEATURE,
            CTA_FULL_XPATH_CHECKING_FEATURE,
            ASSERT_COMMENT_PI_CHECKING_FEATURE,
    };

        /// <summary>Xerces properties.</summary>
        private static readonly string[] fgXercesProperties = {
            CURRENT_ELEMENT_NODE_PROPERTY,
            DOCUMENT_CLASS_NAME_PROPERTY,
            SYMBOL_TABLE_PROPERTY,
            ERROR_HANDLER_PROPERTY,
            ERROR_REPORTER_PROPERTY,
            ENTITY_MANAGER_PROPERTY,
            ENTITY_RESOLVER_PROPERTY,
            XMLGRAMMAR_POOL_PROPERTY,
            DATATYPE_VALIDATOR_FACTORY_PROPERTY,
            DOCUMENT_SCANNER_PROPERTY,
            DTD_SCANNER_PROPERTY,
            VALIDATOR_PROPERTY,
            SCHEMA_LOCATION,
            SCHEMA_NONS_LOCATION,
            VALIDATION_MANAGER_PROPERTY,
            BUFFER_SIZE_PROPERTY,
            SECURITY_MANAGER_PROPERTY,
            LOCALE_PROPERTY,
            ROOT_TYPE_DEFINITION_PROPERTY,
            ROOT_ELEMENT_DECLARATION_PROPERTY,
            SCHEMA_DV_FACTORY_PROPERTY,
            XML_SCHEMA_VERSION_PROPERTY,
            DATATYPE_XML_VERSION_PROPERTY
    };

        /// <summary>Empty enumeration.</summary>
        private static readonly Enumeration fgEmptyEnumeration = new ArrayEnumeration(new object[] {});

        //
        // Constructors
        //
        /// <summary>This class cannot be instantiated.</summary>
        private Constants()
        {
        }

        //
        // Public methods
        //
        
        // sax
        /// <summary>Returns an enumeration of the SAX features.</summary>
        public static Enumeration GetSAXFeatures()
        {
            return fgSAXFeatures.Length > 0
            ? new ArrayEnumeration(fgSAXFeatures) : fgEmptyEnumeration;
        }

        // getSAXFeatures():Enumeration
        /// <summary>Returns an enumeration of the SAX properties.</summary>
        public static Enumeration GetSAXProperties()
        {
            return fgSAXProperties.Length > 0
            ? new ArrayEnumeration(fgSAXProperties) : fgEmptyEnumeration;
        }

        // getSAXProperties():Enumeration
        
        // xerces
        /// <summary>Returns an enumeration of the Xerces features.</summary>
        public static Enumeration GetXercesFeatures()
        {
            return fgXercesFeatures.Length > 0
            ? new ArrayEnumeration(fgXercesFeatures) : fgEmptyEnumeration;
        }

        // getXercesFeatures():Enumeration
        /// <summary>Returns an enumeration of the Xerces properties.</summary>
        public static Enumeration GetXercesProperties()
        {
            return fgXercesProperties.Length > 0
            ? new ArrayEnumeration(fgXercesProperties) : fgEmptyEnumeration;
        }

        // getXercesProperties():Enumeration
        
        //
        // Classes
        //
        /// <summary>An array enumeration.</summary>
        internal class ArrayEnumeration : Enumeration
        {
            //
            // Data
            //
            /// <summary>Array.</summary>
            private object[] array;

            /// <summary>Index.</summary>
            private int index;

            //
            // Constructors
            //
            /// <summary>Constructs an array enumeration.</summary>
            public ArrayEnumeration(object[] array)
            {
                this.array = array;
            }

            // <init>(Object[])
            
            //
            // Enumeration methods
            //
            /// <summary>Tests if this enumeration contains more elements.</summary>
            /// <returns>
            /// <c>true</c> if this enumeration contains more elements;
            ///          <c>false</c> otherwise.
            /// </returns>
            public virtual bool HasMoreElements()
            {
                return index < array.Length;
            }

            // hasMoreElement():boolean
            /// <summary>Returns the next element of this enumeration.</summary>
            /// <returns>the next element of this enumeration.</returns>
            /// <exception cref="InvalidOperationException">if no more elements exist.</exception>
            public virtual object NextElement()
            {
                if (index < array.Length) {
                    return array[index++];
                }
                throw new InvalidOperationException();
            }

            // nextElement():Object
        }

        // class ArrayEnumeration
        
        //
        // MAIN
        //
        /// <summary>Prints all of the constants to standard output.</summary>
        public static void Main(string[] argv)
        {

            Print("SAX features:", SAX_FEATURE_PREFIX, fgSAXFeatures);
            Print("SAX properties:", SAX_PROPERTY_PREFIX, fgSAXProperties);
            Print("Xerces features:", XERCES_FEATURE_PREFIX, fgXercesFeatures);
            Print("Xerces properties:", XERCES_PROPERTY_PREFIX, fgXercesProperties);
        }

        // main(String[])
        /// <summary>Prints a list of features/properties.</summary>
        private static void Print(string header, string prefix, object[] array)
        {
            Console.Out.Write(header);
            if (array.Length > 0) {
                Console.Out.WriteLine();
                for (int i = 0; i < array.Length; i++) {
                    Console.Out.Write("  ");
                    Console.Out.Write(prefix);
                    Console.Out.WriteLine(array[i]);
                }
            }
            else {
                Console.Out.WriteLine(" none.");
            }
        }

        // print(String,String,Object[])
    }
}
