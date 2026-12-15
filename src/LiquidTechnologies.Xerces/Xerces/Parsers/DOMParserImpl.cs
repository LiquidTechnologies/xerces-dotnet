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
// (org/apache/xerces/parsers/DOMParserImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParserConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParserFilterConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is Xerces DOM Builder class. It uses the abstract DOM
    /// parser with a document scanner, a dtd scanner, and a validator, as
    /// well as a grammar pool.
    /// </summary>
    public class DOMParserImpl : AbstractDOMParser, LSParser, DOMConfiguration
    {
        // SAX & Xerces feature ids
        /// <summary>Feature identifier: namespaces.</summary>
        protected internal new static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature id: validation.</summary>
        protected internal static readonly string VALIDATION_FEATURE = Constants.SAX_FEATURE_PREFIX+Constants.VALIDATION_FEATURE;

        /// <summary>XML Schema validation</summary>
        protected internal static readonly string XMLSCHEMA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>XML Schema full checking</summary>
        protected internal static readonly string XMLSCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_FULL_CHECKING;

        /// <summary>Dynamic validation</summary>
        protected internal static readonly string DYNAMIC_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.DYNAMIC_VALIDATION_FEATURE;

        /// <summary>Feature identifier: expose schema normalized value</summary>
        protected internal static readonly string NORMALIZE_DATA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_NORMALIZED_VALUE;

        /// <summary>Feature identifier: disallow docType Decls.</summary>
        protected internal static readonly string DISALLOW_DOCTYPE_DECL_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.DISALLOW_DOCTYPE_DECL_FEATURE;

        /// <summary>Feature identifier: honour all schemaLocations</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMALOCATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.HONOUR_ALL_SCHEMALOCATIONS_FEATURE;

        /// <summary>Feature identifier: namespace growth</summary>
        protected internal static readonly string NAMESPACE_GROWTH = Constants.XERCES_FEATURE_PREFIX + Constants.NAMESPACE_GROWTH_FEATURE;

        /// <summary>Feature identifier: tolerate duplicates</summary>
        protected internal static readonly string TOLERATE_DUPLICATES = Constants.XERCES_FEATURE_PREFIX + Constants.TOLERATE_DUPLICATES_FEATURE;

        // internal properties
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        protected internal static readonly string PSVI_AUGMENT = Constants.XERCES_FEATURE_PREFIX +Constants.SCHEMA_AUGMENT_PSVI;

        //
        // Data
        //
        /// <summary>Include namespace declaration attributes in the document. *</summary>
        protected internal bool fNamespaceDeclarations = true;

        // REVISIT: this value should be null by default and should be set during creation of
        //          LSParser
        protected internal string fSchemaType = null;

        protected internal bool fBusy = false;

        private bool abortNow = false;

        private JavaThread currentThread;

        protected internal static readonly bool DEBUG = false;

        private string fSchemaLocation = null;

        private DOMStringList fRecognizedParameters;

        private bool fNullFilterInUse = false;

        private AbortHandler abortHandler = null;

        //
        // Constructors
        //
        /// <summary>Constructs a DOM Builder using the standard parser configuration.</summary>
        public DOMParserImpl(string configuration, string schemaType) : this((XMLParserConfiguration) ObjectFactory.CreateObject(
        "org.apache.xerces.xni.parser.XMLParserConfiguration",
        configuration))
        {

            if (schemaType != null) {
                if (schemaType.Equals(Constants.NS_DTD, StringComparison.Ordinal)) {
                    //Schema validation is false by default and hence there is no
                    //need to set it to false here.  Also, schema validation is
                    //not a recognized feature for DTDConfiguration's and so
                    //setting this feature here would result in a Configuration
                    //Exception.
                    fConfiguration.SetProperty(
                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE,
                    Constants.NS_DTD);
                    fSchemaType = Constants.NS_DTD;
                }
                else if (schemaType.Equals(Constants.NS_XMLSCHEMA, StringComparison.Ordinal)) {
                    // XML Schem validation
                    fConfiguration.SetProperty(
                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE,
                    Constants.NS_XMLSCHEMA);
                }
            }
        }

        /// <summary>Constructs a DOM Builder using the specified parser configuration.</summary>
        public DOMParserImpl(XMLParserConfiguration config) : base(config)
        {


            // add recognized features
            string[] domRecognizedFeatures = {
                Constants.DOM_CANONICAL_FORM,
                Constants.DOM_CDATA_SECTIONS,
                Constants.DOM_CHARSET_OVERRIDES_XML_ENCODING,
                Constants.DOM_INFOSET,
                Constants.DOM_NAMESPACE_DECLARATIONS,
                Constants.DOM_SPLIT_CDATA,
                Constants.DOM_SUPPORTED_MEDIATYPES_ONLY,
                Constants.DOM_CERTIFIED,
                Constants.DOM_WELLFORMED,
                Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS,
            };

            fConfiguration.AddRecognizedFeatures(domRecognizedFeatures);

            // turn off deferred DOM
            fConfiguration.SetFeature(DEFER_NODE_EXPANSION, false);

            // Set values so that the value of the
            // infoset parameter is true (its default value).
            //
            // true: namespace-declarations, well-formed,
            // element-content-whitespace, comments, namespaces
            //
            // false: validate-if-schema, entities,
            // datatype-normalization, cdata-sections

            fConfiguration.SetFeature(Constants.DOM_NAMESPACE_DECLARATIONS, true);
            fConfiguration.SetFeature(Constants.DOM_WELLFORMED, true);
            fConfiguration.SetFeature(INCLUDE_COMMENTS_FEATURE, true);
            fConfiguration.SetFeature(INCLUDE_IGNORABLE_WHITESPACE, true);
            fConfiguration.SetFeature(NAMESPACES, true);

            fConfiguration.SetFeature(DYNAMIC_VALIDATION, false);
            fConfiguration.SetFeature(CREATE_ENTITY_REF_NODES, false);
            fConfiguration.SetFeature(CREATE_CDATA_NODES_FEATURE, false);

            // set other default values
            fConfiguration.SetFeature(Constants.DOM_CANONICAL_FORM, false);
            fConfiguration.SetFeature(Constants.DOM_CHARSET_OVERRIDES_XML_ENCODING, true);
            fConfiguration.SetFeature(Constants.DOM_SPLIT_CDATA, true);
            fConfiguration.SetFeature(Constants.DOM_SUPPORTED_MEDIATYPES_ONLY, false);
            fConfiguration.SetFeature(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS, true);

            // REVISIT: by default Xerces assumes that input is certified.
            //          default is different from the one specified in the DOM spec
            fConfiguration.SetFeature(Constants.DOM_CERTIFIED, true);

            // Xerces datatype-normalization feature is on by default
            // This is a recognized feature only for XML Schemas. If the
            // configuration doesn't support this feature, ignore it.
            try {
                fConfiguration.SetFeature( NORMALIZE_DATA, false );
            }
            catch (XMLConfigurationException) {}
        }

        // <init>(XMLParserConfiguration)
        /// <summary>Constructs a DOM Builder using the specified symbol table.</summary>
        public DOMParserImpl(SymbolTable symbolTable) : this((XMLParserConfiguration) ObjectFactory.CreateObject(
        "org.apache.xerces.xni.parser.XMLParserConfiguration",
        "org.apache.xerces.parsers.XIncludeAwareParserConfiguration"))
        {

            fConfiguration.SetProperty(
            Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY,
            symbolTable);
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a DOM Builder using the specified symbol table and
        /// grammar pool.
        /// </summary>
        public DOMParserImpl(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this((XMLParserConfiguration) ObjectFactory.CreateObject(
        "org.apache.xerces.xni.parser.XMLParserConfiguration",
        "org.apache.xerces.parsers.XIncludeAwareParserConfiguration"))
        {

            fConfiguration.SetProperty(
            Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY,
            symbolTable);
            fConfiguration.SetProperty(
            Constants.XERCES_PROPERTY_PREFIX
            + Constants.XMLGRAMMAR_POOL_PROPERTY,
            grammarPool);
        }

        // PORT: Java widens the overridden member to public; C# keeps the base access.
        protected internal override void Reset()
        {
            base.Reset();

            // get state of namespace-declarations parameter.
            fNamespaceDeclarations =
                fConfiguration.GetFeature(Constants.DOM_NAMESPACE_DECLARATIONS);

            // DOM Filter
            if (fNullFilterInUse) {
                fDOMFilter = null;
                fNullFilterInUse = false;
            }
            if (fSkippedElemStack != null) {
                fSkippedElemStack.Clear();
            }
            fRejectedElementDepth = 0;
            fFilterReject = false;
            fSchemaType = null;
        }

        // reset()
        
        //
        // DOMParser methods
        //
        public virtual DOMConfiguration DomConfig
        {
            get
            {
                return this;
            }
        }

        /// <summary>
        /// When a filter is provided, the implementation will call out to the
        /// filter as it is constructing the DOM tree structure. The filter can
        /// choose to remove elements from the document being constructed, or to
        /// terminate the parsing early.
        /// <br> The filter is invoked after the operations requested by the
        /// <c>DOMConfiguration</c> parameters have been applied. For
        /// example, if "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-validate'>
        /// validate</a>" is set to <c>true</c>, the validation is done before invoking the
        /// filter.
        /// </summary>
        public virtual LSParserFilter Filter
        {
            get
            {
                return !fNullFilterInUse ? fDOMFilter : null;
            }
            // <summary>
            // When a filter is provided, the implementation will call out to the
            // filter as it is constructing the DOM tree structure. The filter can
            // choose to remove elements from the document being constructed, or to
            // terminate the parsing early.
            // <br> The filter is invoked after the operations requested by the
            // <c>DOMConfiguration</c> parameters have been applied. For
            // example, if "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-validate'>
            // validate</a>" is set to <c>true</c>, the validation is done before invoking the
            // filter.
            // </summary>
            set
            {
                if (fBusy && value == null && fDOMFilter != null) {
                    fNullFilterInUse = true;
                    fDOMFilter = NullLSParserFilter.INSTANCE;
                }
                else {
                    fDOMFilter = value;
                }
                if (fSkippedElemStack == null) {
                    fSkippedElemStack = new JavaStack();
                }
            }
        }

        /// <summary>Set parameters and properties</summary>
        public virtual void SetParameter(string name, object value)
        {
            // set features

            if (value is bool) {
                bool state = ((bool?)value).Value;
                try {
                    if (name.EqualsIgnoreCase(Constants.DOM_COMMENTS)) {
                        fConfiguration.SetFeature(INCLUDE_COMMENTS_FEATURE, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)) {
                        fConfiguration.SetFeature(NORMALIZE_DATA, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_ENTITIES)) {
                        fConfiguration.SetFeature(CREATE_ENTITY_REF_NODES, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_DISALLOW_DOCTYPE)) {
                        fConfiguration.SetFeature(DISALLOW_DOCTYPE_DECL_FEATURE, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_SUPPORTED_MEDIATYPES_ONLY)
                    || name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)
                    || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION)
                    || name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)) {
                        if (state) { // true is not supported
                            throw NewFeatureNotSupportedError(name);
                        }
                        // setting those features to false is no-op
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)) {
                        fConfiguration.SetFeature(NAMESPACES, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_INFOSET)) {
                        // Setting false has no effect.
                        if (state) {
                            // true: namespaces, namespace-declarations,
                            // comments, element-content-whitespace
                            fConfiguration.SetFeature(NAMESPACES, true);
                            fConfiguration.SetFeature(Constants.DOM_NAMESPACE_DECLARATIONS, true);
                            fConfiguration.SetFeature(INCLUDE_COMMENTS_FEATURE, true);
                            fConfiguration.SetFeature(INCLUDE_IGNORABLE_WHITESPACE, true);

                            // false: validate-if-schema, entities,
                            // datatype-normalization, cdata-sections
                            fConfiguration.SetFeature(DYNAMIC_VALIDATION, false);
                            fConfiguration.SetFeature(CREATE_ENTITY_REF_NODES, false);
                            fConfiguration.SetFeature(NORMALIZE_DATA, false);
                            fConfiguration.SetFeature(CREATE_CDATA_NODES_FEATURE, false);
                        }
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)) {
                        fConfiguration.SetFeature(CREATE_CDATA_NODES_FEATURE, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)) {
                        fConfiguration.SetFeature(Constants.DOM_NAMESPACE_DECLARATIONS, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)
                    || name.EqualsIgnoreCase(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS)) {
                        if (!state) { // false is not supported
                            throw NewFeatureNotSupportedError(name);
                        }
                        // setting these features to true is no-op
                        // REVISIT: implement "namespace-declaration" feature
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_VALIDATE)) {
                        fConfiguration.SetFeature(VALIDATION_FEATURE, state);
                        if (fSchemaType != Constants.NS_DTD) {
                            fConfiguration.SetFeature(XMLSCHEMA, state);
                            fConfiguration.SetFeature(XMLSCHEMA_FULL_CHECKING, state);
                        }
                        if (state){
                            fConfiguration.SetFeature(DYNAMIC_VALIDATION, false);
                        }
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)) {
                        fConfiguration.SetFeature(DYNAMIC_VALIDATION, state);
                        // Note: validation and dynamic validation are mutually exclusive
                        if (state){
                            fConfiguration.SetFeature(VALIDATION_FEATURE, false);
                        }
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)) {
                        fConfiguration.SetFeature(INCLUDE_IGNORABLE_WHITESPACE, state);
                    }
                    else if (name.EqualsIgnoreCase(Constants.DOM_PSVI)){
                        //XSModel - turn on PSVI augmentation
                        fConfiguration.SetFeature(PSVI_AUGMENT, true);
                        fConfiguration.SetProperty(DOCUMENT_CLASS_NAME,
                        "org.apache.xerces.dom.PSVIDocumentImpl");
                    }
                    else {
                        // Constants.DOM_CHARSET_OVERRIDES_XML_ENCODING feature,
                        // Constants.DOM_SPLIT_CDATA feature,
                        // or any Xerces feature
                        string normalizedName;
                        // The honour-all-schemaLocations feature is
                        // mixed case so requires special treatment.
                        if (name.EqualsIgnoreCase(HONOUR_ALL_SCHEMALOCATIONS)) {
                            normalizedName = HONOUR_ALL_SCHEMALOCATIONS;
                        }
                        else if (name.Equals(NAMESPACE_GROWTH, StringComparison.Ordinal)) {
                            normalizedName = NAMESPACE_GROWTH;
                        }
                        else if (name.Equals(TOLERATE_DUPLICATES, StringComparison.Ordinal)) {
                            normalizedName = TOLERATE_DUPLICATES;
                        }
                        else {
                            normalizedName = name.ToLowerInvariant();
                        }
                        fConfiguration.SetFeature(normalizedName, state);
                    }

                }
                catch (XMLConfigurationException) {
                    throw NewFeatureNotFoundError(name);
                }
            }
            else { // set properties
                if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                    if (value is DOMErrorHandler || value == null) {
                        try {
                            fErrorHandler = new DOMErrorHandlerWrapper ((DOMErrorHandler) value);
                            fConfiguration.SetProperty(ERROR_HANDLER, fErrorHandler);
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }

                }
                else if (name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)) {
                    if (value is LSResourceResolver || value == null) {
                        try {
                            fConfiguration.SetProperty(ENTITY_RESOLVER, new DOMEntityResolverWrapper ((LSResourceResolver) value));
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }

                }
                else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)) {
                    if (value is string || value == null) {
                        try {
                            if (value == null) {
                                fSchemaLocation = null;
                                fConfiguration.SetProperty(
                                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE,
                                    null);
                            }
                            else {
                                fSchemaLocation = (string)value;
                                // map DOM schema-location to JAXP schemaSource property
                                // tokenize location string
                                StringTokenizer t = new StringTokenizer (fSchemaLocation, " \n\t\r");
                                if (t.HasMoreTokens()) {
                                    ArrayList locations = new ArrayList();
                                    locations.Add(t.NextToken());
                                    while (t.HasMoreTokens()) {
                                        locations.Add(t.NextToken());
                                    }
                                    fConfiguration.SetProperty(
                                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE,
                                    locations.ToArray());
                                }
                                else {
                                    fConfiguration.SetProperty(
                                    Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE,
                                    value);
                                }
                            }
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }

                }
                else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)) {
                    if (value is string || value == null) {
                        try {
                            if (value == null) {
                                // turn off schema features
                                fConfiguration.SetFeature(XMLSCHEMA, false);
                                fConfiguration.SetFeature(XMLSCHEMA_FULL_CHECKING, false);
                                // map to JAXP schemaLanguage
                                fConfiguration.SetProperty( Constants.JAXP_PROPERTY_PREFIX
                                + Constants.SCHEMA_LANGUAGE,
                                null);
                                fSchemaType = null;
                            }
                            else if (value.Equals(Constants.NS_XMLSCHEMA)) {
                                // turn on schema features
                                fConfiguration.SetFeature(XMLSCHEMA, true);
                                fConfiguration.SetFeature(XMLSCHEMA_FULL_CHECKING, true);
                                // map to JAXP schemaLanguage
                                fConfiguration.SetProperty( Constants.JAXP_PROPERTY_PREFIX
                                + Constants.SCHEMA_LANGUAGE,
                                Constants.NS_XMLSCHEMA);
                                fSchemaType = Constants.NS_XMLSCHEMA;
                            }
                            else if (value.Equals(Constants.NS_DTD)) {
                                // turn off schema features
                                fConfiguration.SetFeature(XMLSCHEMA, false);
                                fConfiguration.SetFeature(XMLSCHEMA_FULL_CHECKING, false);
                                // map to JAXP schemaLanguage
                                fConfiguration.SetProperty( Constants.JAXP_PROPERTY_PREFIX
                                + Constants.SCHEMA_LANGUAGE,
                                Constants.NS_DTD);
                                fSchemaType = Constants.NS_DTD;
                            }
                        }
                        catch (XMLConfigurationException) {}
                    }
                    else {
                        throw NewTypeMismatchError(name);
                    }

                }
                else if (name.EqualsIgnoreCase(DOCUMENT_CLASS_NAME)) {
                    fConfiguration.SetProperty(DOCUMENT_CLASS_NAME, value);
                }
                else {
                    // Try to set the property.
                    string normalizedName = name.ToLowerInvariant();
                    try {
                        fConfiguration.SetProperty(normalizedName, value);
                        return;
                    }
                    catch (XMLConfigurationException) {}

                    // If this is a boolean parameter a type mismatch should be thrown.
                    try {
                        // The honour-all-schemaLocations feature is
                        // mixed case so requires special treatment.
                        if (name.EqualsIgnoreCase(HONOUR_ALL_SCHEMALOCATIONS)) {
                            normalizedName = HONOUR_ALL_SCHEMALOCATIONS;
                        }
                        else if (name.Equals(NAMESPACE_GROWTH, StringComparison.Ordinal)) {
                            normalizedName = NAMESPACE_GROWTH;
                        }
                        else if (name.Equals(TOLERATE_DUPLICATES, StringComparison.Ordinal)) {
                            normalizedName = TOLERATE_DUPLICATES;
                        }
                        fConfiguration.GetFeature(normalizedName);
                        throw NewTypeMismatchError(name);

                    }
                    catch (XMLConfigurationException) {}

                    // Parameter is not recognized
                    throw NewFeatureNotFoundError(name);
                }
            }
        }

        /// <summary>Look up the value of a feature or a property.</summary>
        public virtual object GetParameter(string name)
        {
            if (name.EqualsIgnoreCase(Constants.DOM_COMMENTS)) {
                return (fConfiguration.GetFeature(INCLUDE_COMMENTS_FEATURE))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)) {
                return (fConfiguration.GetFeature(NORMALIZE_DATA))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ENTITIES)) {
                return (fConfiguration.GetFeature(CREATE_ENTITY_REF_NODES))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)) {
                return (fConfiguration.GetFeature(NAMESPACES))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_VALIDATE)) {
                return (fConfiguration.GetFeature(VALIDATION_FEATURE))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)) {
                return (fConfiguration.GetFeature(DYNAMIC_VALIDATION))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)) {
                return (fConfiguration.GetFeature(INCLUDE_IGNORABLE_WHITESPACE))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_DISALLOW_DOCTYPE)) {
                return (fConfiguration.GetFeature(DISALLOW_DOCTYPE_DECL_FEATURE))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_INFOSET)) {
                // REVISIT: This is somewhat expensive to compute
                // but it's possible that the user has a reference
                // to the configuration and is changing the values
                // of these features directly on it.
                bool infoset = fConfiguration.GetFeature(NAMESPACES) &&
                    fConfiguration.GetFeature(Constants.DOM_NAMESPACE_DECLARATIONS) &&
                    fConfiguration.GetFeature(INCLUDE_COMMENTS_FEATURE) &&
                    fConfiguration.GetFeature(INCLUDE_IGNORABLE_WHITESPACE) &&
                    !fConfiguration.GetFeature(DYNAMIC_VALIDATION) &&
                    !fConfiguration.GetFeature(CREATE_ENTITY_REF_NODES) &&
                    !fConfiguration.GetFeature(NORMALIZE_DATA) &&
                    !fConfiguration.GetFeature(CREATE_CDATA_NODES_FEATURE);
                return (infoset) ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)) {
                return (fConfiguration.GetFeature(CREATE_CDATA_NODES_FEATURE))
                    ? true : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION ) ||
                     name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)) {
                return false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)
            || name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)
            || name.EqualsIgnoreCase(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS)
            || name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)
            || name.EqualsIgnoreCase(Constants.DOM_SUPPORTED_MEDIATYPES_ONLY)
            || name.EqualsIgnoreCase(Constants.DOM_SPLIT_CDATA)
            || name.EqualsIgnoreCase(Constants.DOM_CHARSET_OVERRIDES_XML_ENCODING)) {
                return (fConfiguration.GetFeature(name.ToLowerInvariant()))
                ? true
                : false;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                if (fErrorHandler != null) {
                    return fErrorHandler.ErrorHandler;
                }
                return null;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)) {
                try {
                    XMLEntityResolver entityResolver =
                    (XMLEntityResolver) fConfiguration.GetProperty(ENTITY_RESOLVER);
                    if (entityResolver != null
                            && entityResolver is DOMEntityResolverWrapper) {
                        return ((DOMEntityResolverWrapper) entityResolver).EntityResolver;
                    }
                }
                catch (XMLConfigurationException) {}
                return null;
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)) {
                return fConfiguration.GetProperty(
                Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE);
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)) {
                return fSchemaLocation;
            }
            else if (name.EqualsIgnoreCase(SYMBOL_TABLE)) {
                return fConfiguration.GetProperty(SYMBOL_TABLE);
            }
            else if (name.EqualsIgnoreCase(DOCUMENT_CLASS_NAME)) {
                return fConfiguration.GetProperty(DOCUMENT_CLASS_NAME);
            }
            else {
                // This could be a recognized feature or property.
                string normalizedName;

                // The honour-all-schemaLocations feature is
                // mixed case so requires special treatment.
                if (name.EqualsIgnoreCase(HONOUR_ALL_SCHEMALOCATIONS)) {
                    normalizedName = HONOUR_ALL_SCHEMALOCATIONS;
                }
                else if (name.Equals(NAMESPACE_GROWTH, StringComparison.Ordinal)) {
                    normalizedName = NAMESPACE_GROWTH;
                }
                else if (name.Equals(TOLERATE_DUPLICATES, StringComparison.Ordinal)) {
                    normalizedName = TOLERATE_DUPLICATES;
                }
                else {
                    normalizedName = name.ToLowerInvariant();
                }
                try {
                    return fConfiguration.GetFeature(normalizedName)
                        ? true : false;
                }
                catch (XMLConfigurationException) {}

                // This isn't a feature; perhaps it's a property
                try {
                    return fConfiguration.GetProperty(normalizedName);
                }
                catch (XMLConfigurationException) {}

                throw NewFeatureNotFoundError(name);
            }
        }

        public virtual bool CanSetParameter(string name, object value)
        {
            if (value == null) {
                return true;
            }

            if (value is bool) {
                bool state = ((bool?)value).Value;
                if ( name.EqualsIgnoreCase(Constants.DOM_SUPPORTED_MEDIATYPES_ONLY)
                || name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)
                || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION )
                || name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM) ) {
                    // true is not supported
                    return (state) ? false : true;
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)
                || name.EqualsIgnoreCase(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS)) {
                    // false is not supported
                    return (state) ? true : false;
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)
                || name.EqualsIgnoreCase(Constants.DOM_CHARSET_OVERRIDES_XML_ENCODING)
                || name.EqualsIgnoreCase(Constants.DOM_COMMENTS)
                || name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)
                || name.EqualsIgnoreCase(Constants.DOM_DISALLOW_DOCTYPE)
                || name.EqualsIgnoreCase(Constants.DOM_ENTITIES)
                || name.EqualsIgnoreCase(Constants.DOM_INFOSET)
                || name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)
                || name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)
                || name.EqualsIgnoreCase(Constants.DOM_VALIDATE)
                || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                || name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)
                || name.EqualsIgnoreCase(Constants.DOM_XMLDECL)) {
                    return true;
                }

                // Recognize Xerces features.
                try {
                    string normalizedName;
                    // The honour-all-schemaLocations feature is
                    // mixed case so requires special treatment.
                    if (name.EqualsIgnoreCase(HONOUR_ALL_SCHEMALOCATIONS)) {
                        normalizedName = HONOUR_ALL_SCHEMALOCATIONS;
                    }
                    else if (name.EqualsIgnoreCase(NAMESPACE_GROWTH)) {
                        normalizedName = NAMESPACE_GROWTH;
                    }
                    else if (name.EqualsIgnoreCase(TOLERATE_DUPLICATES)) {
                        normalizedName = TOLERATE_DUPLICATES;
                    }
                    else {
                        normalizedName = name.ToLowerInvariant();
                    }
                    fConfiguration.GetFeature(normalizedName);
                    return true;
                }
                catch (XMLConfigurationException) {
                    return false;
                }
            }
            else { // check properties
                if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                    if (value is DOMErrorHandler || value == null) {
                        return true;
                    }
                    return false;
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)) {
                    if (value is LSResourceResolver || value == null) {
                        return true;
                    }
                    return false;
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)) {
                    if ((value is string
                    && (value.Equals(Constants.NS_XMLSCHEMA)
                    || value.Equals(Constants.NS_DTD))) || value == null) {
                        return true;
                    }
                    return false;
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)) {
                    if (value is string || value == null)
                        return true;
                    return false;
                }
                else if (name.EqualsIgnoreCase(DOCUMENT_CLASS_NAME)) {
                    return true;
                }

                // Recognize Xerces properties.
                try {
                    fConfiguration.GetProperty(name.ToLowerInvariant());
                    return true;
                }
                catch (XMLConfigurationException) {
                    return false;
                }
            }
        }

        /// <summary>
        /// DOM Level 3 CR - Experimental.
        ///
        ///  The list of the parameters supported by this
        /// <c>DOMConfiguration</c> object and for which at least one value
        /// can be set by the application. Note that this list can also contain
        /// parameter names defined outside this specification.
        /// </summary>
        public virtual DOMStringList ParameterNames
        {
            get
            {
                if (fRecognizedParameters == null){
                    ArrayList parameters = new ArrayList();

                    // REVISIT: add Xerces recognized properties/features
                    parameters.Add(Constants.DOM_NAMESPACES);
                    parameters.Add(Constants.DOM_CDATA_SECTIONS);
                    parameters.Add(Constants.DOM_CANONICAL_FORM);
                    parameters.Add(Constants.DOM_NAMESPACE_DECLARATIONS);
                    parameters.Add(Constants.DOM_SPLIT_CDATA);

                    parameters.Add(Constants.DOM_ENTITIES);
                    parameters.Add(Constants.DOM_VALIDATE_IF_SCHEMA);
                    parameters.Add(Constants.DOM_VALIDATE);
                    parameters.Add(Constants.DOM_DATATYPE_NORMALIZATION);

                    parameters.Add(Constants.DOM_CHARSET_OVERRIDES_XML_ENCODING);
                    parameters.Add(Constants.DOM_CHECK_CHAR_NORMALIZATION);
                    parameters.Add(Constants.DOM_SUPPORTED_MEDIATYPES_ONLY);
                    parameters.Add(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS);

                    parameters.Add(Constants.DOM_NORMALIZE_CHARACTERS);
                    parameters.Add(Constants.DOM_WELLFORMED);
                    parameters.Add(Constants.DOM_INFOSET);
                    parameters.Add(Constants.DOM_DISALLOW_DOCTYPE);
                    parameters.Add(Constants.DOM_ELEMENT_CONTENT_WHITESPACE);
                    parameters.Add(Constants.DOM_COMMENTS);

                    parameters.Add(Constants.DOM_ERROR_HANDLER);
                    parameters.Add(Constants.DOM_RESOURCE_RESOLVER);
                    parameters.Add(Constants.DOM_SCHEMA_LOCATION);
                    parameters.Add(Constants.DOM_SCHEMA_TYPE);

                    fRecognizedParameters = new DOMStringListImpl(parameters);

                }

                return fRecognizedParameters;
            }
        }

        /// <summary>
        /// Parse an XML document from a location identified by an URI reference.
        /// If the URI contains a fragment identifier (see section 4.1 in ), the
        /// behavior is not defined by this specification.
        /// </summary>
        public virtual Document ParseURI(string uri)
        {

            //If DOMParser insstance is already busy parsing another document when this
            // method is called, then raise INVALID_STATE_ERR according to DOM L3 LS spec
            if ( fBusy ) {
                throw NewInvalidStateError();
            }

            XMLInputSource source = new XMLInputSource (null, uri, null);
            try {
                currentThread = JavaThread.CurrentThread();
                fBusy = true;
                Parse(source);
                fBusy = false;
                if (abortNow && currentThread.IsInterrupted()) {
                    //reset interrupt state
                    abortNow = false;
                    JavaThread.Interrupted();
                }
            } catch (Exception e){
                fBusy = false;
                if (abortNow && currentThread.IsInterrupted()) {
                    JavaThread.Interrupted();
                }
                if (abortNow) {
                    abortNow = false;
                    RestoreHandlers();
                    return null;
                }
                // Consume this exception if the user
                // issued an interrupt or an abort.
                if (e != AbortException.INSTANCE) {
                    if (!(e is XMLParseException) && fErrorHandler != null) {
                        DOMErrorImpl error = new DOMErrorImpl ();
                        error.fException = e;
                        error.fMessage = e.Message;
                        error.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
                        fErrorHandler.ErrorHandler.HandleError(error);
                    }
                    if (DEBUG) {
                        e.PrintStackTrace();
                    }
                    throw (LSException) DOMUtil.CreateLSException(LSException.PARSE_ERR, e);
                }
            }
            Document doc = Document;
            DropDocumentReferences();
            return doc;
        }

        /// <summary>
        /// Parse an XML document from a resource identified by an
        /// <c>LSInput</c>.
        /// </summary>
        public virtual Document Parse(LSInput @is)
        {

            // need to wrap the LSInput with an XMLInputSource
            XMLInputSource xmlInputSource = Dom2xmlInputSource(@is);
            if ( fBusy ) {
                throw NewInvalidStateError();
            }

            try {
                currentThread = JavaThread.CurrentThread();
                fBusy = true;
                Parse(xmlInputSource);
                fBusy = false;
                if (abortNow && currentThread.IsInterrupted()) {
                    //reset interrupt state
                    abortNow = false;
                    JavaThread.Interrupted();
                }
            } catch (Exception e) {
                fBusy = false;
                if (abortNow && currentThread.IsInterrupted()) {
                    JavaThread.Interrupted();
                }
                if (abortNow) {
                    abortNow = false;
                    RestoreHandlers();
                    return null;
                }
                // Consume this exception if the user
                // issued an interrupt or an abort.
                if (e != AbortException.INSTANCE) {
                    if (!(e is XMLParseException) && fErrorHandler != null) {
                       DOMErrorImpl error = new DOMErrorImpl ();
                       error.fException = e;
                       error.fMessage = e.Message;
                       error.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
                       fErrorHandler.ErrorHandler.HandleError(error);
                    }
                    if (DEBUG) {
                       e.PrintStackTrace();
                    }
                    throw (LSException) DOMUtil.CreateLSException(LSException.PARSE_ERR, e);
                }
            }
            Document doc = Document;
            DropDocumentReferences();
            return doc;
        }

        private void RestoreHandlers()
        {
            fConfiguration.DocumentHandler = this;
            fConfiguration.DTDHandler = this;
            fConfiguration.DTDContentModelHandler = this;
        }

        /// <summary>
        /// Parse an XML document or fragment from a resource identified by an
        /// <c>LSInput</c> and insert the content into an existing
        /// document at the position epcified with the <c>contextNode</c>
        /// and <c>action</c> arguments. When parsing the input stream the
        /// context node is used for resolving unbound namespace prefixes.
        /// </summary>
        /// <param name="is">
        /// The <c>LSInput</c> from which the source
        ///   document is to be read.
        /// </param>
        /// <param name="cnode">
        /// The <c>Node</c> that is used as the context for
        ///   the data that is being parsed.
        /// </param>
        /// <param name="action">
        /// This parameter describes which action should be taken
        ///   between the new set of node being inserted and the existing
        ///   children of the context node. The set of possible actions is
        ///   defined above.
        /// </param>
        /// <exception cref="DOMException">
        /// HIERARCHY_REQUEST_ERR: Thrown if this action results in an invalid
        ///   hierarchy (i.e. a Document with more than one document element).
        /// </exception>
        public virtual Node ParseWithContext(LSInput @is, Node cnode, short action)
        {
            // REVISIT: need to implement.
            throw new DOMException (DOMException.NOT_SUPPORTED_ERR, "Not supported");
        }

        /// <summary>NON-DOM: convert LSInput to XNIInputSource</summary>
        /// <param name="is"></param>
        /// <returns></returns>
        internal virtual XMLInputSource Dom2xmlInputSource(LSInput @is)
        {
            // need to wrap the LSInput with an XMLInputSource
            XMLInputSource xis = null;
            // check whether there is a Reader
            // according to DOM, we need to treat such reader as "UTF-16".
            if (@is.CharacterStream != null) {
                xis = new XMLInputSource (@is.PublicId, @is.SystemId,
                @is.BaseURI, @is.CharacterStream,
                "UTF-16");
            }
            // check whether there is an InputStream
            else if (@is.ByteStream != null) {
                xis = new XMLInputSource (@is.PublicId, @is.SystemId,
                @is.BaseURI, @is.ByteStream,
                @is.Encoding);
            }
            // if there is a string data, use a StringReader
            // according to DOM, we need to treat such data as "UTF-16".
            else if (@is.StringData != null && @is.StringData.Length > 0) {
                xis = new XMLInputSource (@is.PublicId, @is.SystemId,
                @is.BaseURI, new StringReader (@is.StringData),
                "UTF-16");
            }
            // otherwise, just use the public/system/base Ids
            else if ((@is.SystemId != null && @is.SystemId.Length > 0) ||
                (@is.PublicId != null && @is.PublicId.Length > 0)) {
                xis = new XMLInputSource (@is.PublicId, @is.SystemId,
                @is.BaseURI);
            }
            else {
                // all inputs are null
                if (fErrorHandler != null) {
                    DOMErrorImpl error = new DOMErrorImpl();
                    error.fType = "no-input-specified";
                    error.fMessage = "no-input-specified";
                    error.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
                    fErrorHandler.ErrorHandler.HandleError(error);
                }
                throw new LSException(LSException.PARSE_ERR, "no-input-specified");
            }
            return xis;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParser.Async"/>
        public virtual bool Async
        {
            get
            {
                return false;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParser.Busy"/>
        public virtual bool Busy
        {
            get
            {
                return fBusy;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParser.Abort"/>
        public override void Abort()
        {
            // If parse operation is in progress then reset it
            if (fBusy) {
                fBusy = false;
                if (currentThread != null) {
                    abortNow = true;
                    if (abortHandler == null) {
                        abortHandler = new AbortHandler();
                    }
                    fConfiguration.DocumentHandler = abortHandler;
                    fConfiguration.DTDHandler = abortHandler;
                    fConfiguration.DTDContentModelHandler = abortHandler;
                    if (currentThread == JavaThread.CurrentThread()) {
                        throw AbortException.INSTANCE;
                    }
                    currentThread.Interrupt();
                }
            }
            return; // If not busy then this is noop
        }

        /// <summary>
        /// The start of an element. If the document specifies the start element
        /// by using an empty tag, then the startElement method will immediately
        /// be followed by the endElement method, with no intervening methods.
        /// Overriding the parent to handle DOM_NAMESPACE_DECLARATIONS=false.
        /// </summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            // namespace declarations parameter has no effect if namespaces is false.
            if (!fNamespaceDeclarations && fNamespaceAware) {
                int len = attributes.Length;
                for (int i = len - 1; i >= 0; --i) {
                    if (XMLSymbols.PREFIX_XMLNS == attributes.GetPrefix(i) ||
                        XMLSymbols.PREFIX_XMLNS == attributes.GetQName(i)) {
                        attributes.RemoveAttributeAt(i);
                    }
                }
            }
            base.StartElement(element, attributes, augs);
        }

        internal sealed class NullLSParserFilter : LSParserFilter
        {
            internal static readonly NullLSParserFilter INSTANCE = new NullLSParserFilter();

            private NullLSParserFilter()
            {
            }

            public short AcceptNode(Node nodeArg)
            {
                return LSParserFilterConstants.FILTER_ACCEPT;
            }

            public int WhatToShow
            {
                get
                {
                    return NodeFilterConstants.SHOW_ALL;
                }
            }

            public short StartElement(Element elementArg)
            {
                return LSParserFilterConstants.FILTER_ACCEPT;
            }
        }

        private sealed class AbortHandler : XMLDocumentHandler, XMLDTDHandler, XMLDTDContentModelHandler
        {
            private XMLDocumentSource documentSource;

            private XMLDTDContentModelSource dtdContentSource;

            private XMLDTDSource dtdSource;

            public void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void Comment(XMLString text, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void ProcessingInstruction(string target, XMLString data, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void TextDecl(string version, string encoding, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void EndGeneralEntity(string name, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void Characters(XMLString text, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void IgnorableWhitespace(XMLString text, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void EndElement(QName element, Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void StartCDATA(Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void EndCDATA(Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public void EndDocument(Augmentations augs)
            {
                throw AbortException.INSTANCE;
            }

            public XMLDocumentSource DocumentSource
            {
                get
                {
                    return documentSource;
                }
                set
                {
                    documentSource = value;
                }
            }

            public void StartDTD(XMLLocator locator, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void EndParameterEntity(string name, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void EndExternalSubset(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void ElementDecl(string name, string contentModel, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void StartAttlist(string elementName, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void EndAttlist(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void StartConditional(short type, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void IgnoredCharacters(XMLString text, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void EndConditional(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void EndDTD(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public XMLDTDSource DTDSource
            {
                get
                {
                    return dtdSource;
                }
                set
                {
                    dtdSource = value;
                }
            }

            public void StartContentModel(string elementName, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void Any(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void Empty(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void StartGroup(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void Pcdata(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void Element(string elementName, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void Separator(short separator, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void Occurrence(short occurrence, Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void EndGroup(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public void EndContentModel(Augmentations augmentations)
            {
                throw AbortException.INSTANCE;
            }

            public XMLDTDContentModelSource DTDContentModelSource
            {
                get
                {
                    return dtdContentSource;
                }
                set
                {
                    dtdContentSource = value;
                }
            }
        }

        private static DOMException NewInvalidStateError()
        {
            string msg =
                DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "INVALID_STATE_ERR", null);
            throw new DOMException ( DOMException.INVALID_STATE_ERR, msg);
        }

        private static DOMException NewFeatureNotSupportedError(string name)
        {
            string msg =
                DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "FEATURE_NOT_SUPPORTED",
                        new object[] { name });
            return new DOMException (DOMException.NOT_SUPPORTED_ERR, msg);
        }

        private static DOMException NewFeatureNotFoundError(string name)
        {
            string msg =
                DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "FEATURE_NOT_FOUND",
                        new object[] { name });
            return new DOMException (DOMException.NOT_FOUND_ERR, msg);
        }

        private static DOMException NewTypeMismatchError(string name)
        {
            string msg =
                DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "TYPE_MISMATCH_ERR",
                        new object[] { name });
            return new DOMException (DOMException.TYPE_MISMATCH_ERR, msg);
        }
    }
}
