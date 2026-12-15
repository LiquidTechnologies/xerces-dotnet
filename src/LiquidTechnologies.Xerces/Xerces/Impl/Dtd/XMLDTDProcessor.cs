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
// (org/apache/xerces/impl/dtd/XMLDTDProcessor.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// The DTD processor. The processor implements a DTD
    /// filter: receiving DTD events from the DTD scanner; validating
    /// the content and structure; building a grammar, if applicable;
    /// and notifying the DTDHandler of the information resulting from the
    /// process.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/grammar-pool</li>
    ///  <li>http://apache.org/xml/properties/internal/datatype-validator-factory</li>
    /// </ul>
    /// </summary>
    public class XMLDTDProcessor : XMLComponent, XMLDTDFilter, XMLDTDContentModelFilter
    {
        //
        // Constants
        //
        /// <summary>Top level scope (-1).</summary>
        private const int TOP_LEVEL_SCOPE = -1;

        // feature identifiers
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: notify character references.</summary>
        protected internal static readonly string NOTIFY_CHAR_REFS = Constants.XERCES_FEATURE_PREFIX + Constants.NOTIFY_CHAR_REFS_FEATURE;

        /// <summary>Feature identifier: warn on duplicate attdef</summary>
        protected internal static readonly string WARN_ON_DUPLICATE_ATTDEF = Constants.XERCES_FEATURE_PREFIX +Constants.WARN_ON_DUPLICATE_ATTDEF_FEATURE;

        /// <summary>Feature identifier: warn on undeclared element referenced in content model.</summary>
        protected internal static readonly string WARN_ON_UNDECLARED_ELEMDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_UNDECLARED_ELEMDEF_FEATURE;

        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        protected internal static readonly string GRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Property identifier: validator .</summary>
        protected internal static readonly string DTD_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.DTD_VALIDATOR_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        VALIDATION,
        WARN_ON_DUPLICATE_ATTDEF,
        WARN_ON_UNDECLARED_ELEMDEF,
        NOTIFY_CHAR_REFS,
    };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = {
        null,
        false,
        false,
        null,
    };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,       
        ERROR_REPORTER,
        GRAMMAR_POOL,       
        DTD_VALIDATOR,
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
        null,
        null,
        null,
    };

        // debugging
        
        //
        // Data
        //
        
        // features
        /// <summary>Validation.</summary>
        protected internal bool fValidation;

        /// <summary>Validation against only DTD</summary>
        protected internal bool fDTDValidation;

        /// <summary>warn on duplicate attribute definition, this feature works only when validation is true</summary>
        protected internal bool fWarnDuplicateAttdef;

        /// <summary>warn on undeclared element referenced in content model, this feature only works when valiation is true</summary>
        protected internal bool fWarnOnUndeclaredElemdef;

        // properties
        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>Error reporter.</summary>
        protected internal XMLErrorReporter fErrorReporter;

        /// <summary>Grammar bucket.</summary>
        protected internal DTDGrammarBucket fGrammarBucket;

        // the validator to which we look for our grammar bucket (the
        // validator needs to hold the bucket so that it can initialize
        // the grammar with details like whether it's for a standalone document...
        protected internal XMLDTDValidator fValidator;

        // the grammar pool we'll try to add the grammar to:
        protected internal XMLGrammarPool fGrammarPool;

        // what's our Locale?
        protected internal CultureInfo fLocale;

        // handlers
        /// <summary>DTD handler.</summary>
        protected internal XMLDTDHandler fDTDHandler;

        /// <summary>DTD source.</summary>
        protected internal XMLDTDSource fDTDSource;

        /// <summary>DTD content model handler.</summary>
        protected internal XMLDTDContentModelHandler fDTDContentModelHandler;

        /// <summary>DTD content model source.</summary>
        protected internal XMLDTDContentModelSource fDTDContentModelSource;

        // grammars
        /// <summary>DTD Grammar.</summary>
        protected internal DTDGrammar fDTDGrammar;

        // state
        /// <summary>Perform validation.</summary>
        #pragma warning disable CS0649 // PORT: never assigned, kept from Java
        private bool fPerformValidation;
        #pragma warning restore CS0649

        /// <summary>True if in an ignore conditional section of the DTD.</summary>
        protected internal bool fInDTDIgnore;

        // information regarding the current element
        
        // validation states
        /// <summary>Mixed.</summary>
        private bool fMixed;

        // temporary variables
        /// <summary>Temporary entity declaration.</summary>
        private readonly XMLEntityDecl fEntityDecl = new XMLEntityDecl();

        /// <summary>Notation declaration hash.</summary>
        private readonly Hashtable fNDataDeclNotations = new LiquidTechnologies.Xerces.Compat.JavaHashMap(); // PORT: Java HashMap order

        /// <summary>DTD element declaration name.</summary>
        private string fDTDElementDeclName = null;

        /// <summary>Mixed element type "hash".</summary>
        private readonly ArrayList fMixedElementTypes = new ArrayList();

        /// <summary>Element declarations in DTD.</summary>
        private readonly ArrayList fDTDElementDecls = new ArrayList();

        // to check for duplicate ID or ANNOTATION attribute declare in
        // ATTLIST, and misc VCs
        /// <summary>ID attribute names.</summary>
        private Hashtable fTableOfIDAttributeNames;

        /// <summary>NOTATION attribute names.</summary>
        private Hashtable fTableOfNOTATIONAttributeNames;

        /// <summary>NOTATION enumeration values.</summary>
        private Hashtable fNotationEnumVals;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLDTDProcessor()
        {

            // initialize data
        }

        // <init>()
        
        //
        // XMLComponent methods
        //
        public virtual void Reset(XMLComponentManager componentManager)
        {

            bool parser_settings;
            try {
                parser_settings = componentManager.GetFeature(PARSER_SETTINGS);
            } catch (XMLConfigurationException) {
                parser_settings = true;
            }

            if (!parser_settings) {
                // parser settings have not been changed
                Reset();
                return;
            }

            // sax features
            try {
                fValidation = componentManager.GetFeature(VALIDATION);
            } catch (XMLConfigurationException) {
                fValidation = false;
            }
            try {
                fDTDValidation =
                    !(componentManager
                        .GetFeature(
                            Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE));
            } catch (XMLConfigurationException) {
                // must be in a schema-less configuration!
                fDTDValidation = true;
            }

            // Xerces features

            try {
                fWarnDuplicateAttdef = componentManager.GetFeature(WARN_ON_DUPLICATE_ATTDEF);
            }
            catch (XMLConfigurationException) {
                fWarnDuplicateAttdef = false;
            }
            try {
                fWarnOnUndeclaredElemdef = componentManager.GetFeature(WARN_ON_UNDECLARED_ELEMDEF);
            }
            catch (XMLConfigurationException) {
                fWarnOnUndeclaredElemdef = false;
            }

            // get needed components
            fErrorReporter =
                (XMLErrorReporter) componentManager.GetProperty(
                    Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY);
            fSymbolTable =
                (SymbolTable) componentManager.GetProperty(
                    Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY);
            try {
                fGrammarPool = (XMLGrammarPool) componentManager.GetProperty(GRAMMAR_POOL);
            } catch (XMLConfigurationException) {
                fGrammarPool = null;
            }
            try {
                fValidator = (XMLDTDValidator) componentManager.GetProperty(DTD_VALIDATOR);
            } catch (XMLConfigurationException) {
                fValidator = null;
            } catch (InvalidCastException) {
                fValidator = null;
            }
            // we get our grammarBucket from the validator...
            if (fValidator != null) {
                fGrammarBucket = fValidator.GrammarBucket;
            } else {
                fGrammarBucket = null;
            }
            Reset();
        }

        // reset(XMLComponentManager)
        protected internal virtual void Reset()
        {
            // clear grammars
            fDTDGrammar = null;
            // initialize state
            fInDTDIgnore = false;

            fNDataDeclNotations.Clear();

            // datatype validators
            if (fValidation) {

                if (fNotationEnumVals == null) {
                    fNotationEnumVals = new LiquidTechnologies.Xerces.Compat.JavaHashMap(); // PORT: Java HashMap order
                }
                fNotationEnumVals.Clear();

                fTableOfIDAttributeNames = new Hashtable();
                fTableOfNOTATIONAttributeNames = new Hashtable();
            }
        }

        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedFeatures
        {
            get
            {
                return (string[])(RECOGNIZED_FEATURES.Clone());
            }
        }

        // getRecognizedFeatures():String[]
        /// <summary>
        /// Sets the state of a feature. This method is called by the component
        /// manager any time after reset when a feature changes state.
        ///
        /// <strong>Note:</strong> Components should silently ignore features
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="state">The state of the feature.</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized or cannot be set</exception>
        public virtual void SetFeature(string featureId, bool state)
        {
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this component. This method may return null if no properties
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedProperties
        {
            get
            {
                return (string[])(RECOGNIZED_PROPERTIES.Clone());
            }
        }

        // getRecognizedProperties():String[]
        /// <summary>
        /// Sets the value of a property. This method is called by the component
        /// manager any time after reset when a property changes value.
        ///
        /// <strong>Note:</strong> Components should silently ignore properties
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The value of the property.</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized or cannot be set</exception>
        public virtual void SetProperty(string propertyId, object value)
        {
        }

        // setProperty(String,Object)
        /// <summary>
        /// Returns the default state for a feature, or null if this
        /// component does not want to report a default value for this
        /// feature.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        public virtual bool? GetFeatureDefault(string featureId)
        {
            for (int i = 0; i < RECOGNIZED_FEATURES.Length; i++) {
                if (RECOGNIZED_FEATURES[i].Equals(featureId, StringComparison.Ordinal)) {
                    return FEATURE_DEFAULTS[i];
                }
            }
            return null;
        }

        // getFeatureDefault(String):Boolean
        /// <summary>
        /// Returns the default state for a property, or null if this
        /// component does not want to report a default value for this
        /// property.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        public virtual object GetPropertyDefault(string propertyId)
        {
            for (int i = 0; i < RECOGNIZED_PROPERTIES.Length; i++) {
                if (RECOGNIZED_PROPERTIES[i].Equals(propertyId, StringComparison.Ordinal)) {
                    return PROPERTY_DEFAULTS[i];
                }
            }
            return null;
        }

        // setDTDHandler(XMLDTDHandler)
        /// <summary>Returns the DTD handler.</summary>
        /// <returns>The DTD handler.</returns>
        public virtual XMLDTDHandler DTDHandler
        {
            get
            {
                return fDTDHandler;
            }
            // <summary>Sets the DTD handler.</summary>
            // <param name="dtdHandler">The DTD handler.</param>
            set
            {
                fDTDHandler = value;
            }
        }

        // setDTDContentModelHandler(XMLDTDContentModelHandler)
        /// <summary>Gets the DTD content model handler.</summary>
        /// <returns>dtdContentModelHandler The DTD content model handler.</returns>
        public virtual XMLDTDContentModelHandler DTDContentModelHandler
        {
            get
            {
                return fDTDContentModelHandler;
            }
            // <summary>Sets the DTD content model handler.</summary>
            // <param name="dtdContentModelHandler">The DTD content model handler.</param>
            set
            {
                fDTDContentModelHandler = value;
            }
        }

        // getDTDContentModelHandler():  XMLDTDContentModelHandler
        
        //
        // XMLDTDContentModelHandler and XMLDTDHandler methods
        //
        /// <summary>The start of the DTD external subset.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augs)
        {
            if(fDTDGrammar != null)
                fDTDGrammar.StartExternalSubset(identifier, augs);
            if(fDTDHandler != null){
                fDTDHandler.StartExternalSubset(identifier, augs);
            }
        }

        /// <summary>The end of the DTD external subset.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndExternalSubset(Augmentations augs)
        {
            if(fDTDGrammar != null)
                fDTDGrammar.EndExternalSubset(augs);
            if(fDTDHandler != null){
                fDTDHandler.EndExternalSubset(augs);
            }
        }

        /// <summary>
        /// Check standalone entity reference.
        /// Made static to make common between the validator and loader.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="grammar">grammar to which entity belongs</param>
        /// <param name="tempEntityDecl">empty entity declaration to put results in</param>
        /// <param name="errorReporter">error reporter to send errors to</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        protected internal static void CheckStandaloneEntityRef(string name, DTDGrammar grammar, XMLEntityDecl tempEntityDecl, XMLErrorReporter errorReporter)
        {
            // check VC: Standalone Document Declartion, entities references appear in the document.
            int entIndex = grammar.GetEntityDeclIndex(name);
            if (entIndex > -1) {
                grammar.GetEntityDecl(entIndex, tempEntityDecl);
                if (tempEntityDecl.inExternal) {
                    errorReporter.ReportError( XMLMessageFormatter.XML_DOMAIN,
                                                "MSG_REFERENCE_TO_EXTERNALLY_DECLARED_ENTITY_WHEN_STANDALONE",
                                                new object[]{name}, XMLErrorReporter.SEVERITY_ERROR);
                }
            }
        }

        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.Comment(text, augs);
            if (fDTDHandler != null) {
                fDTDHandler.Comment(text, augs);
            }
        }

        // comment(XMLString)
        /// <summary>
        /// A processing instruction. Processing instructions consist of a
        /// target name and, optionally, text data. The data is only meaningful
        /// to the application.
        ///
        /// Typically, a processing instruction's data will contain a series
        /// of pseudo-attributes. These pseudo-attributes follow the form of
        /// element attributes but are <strong>not</strong> parsed or presented
        /// to the application as anything other than text. The application is
        /// responsible for parsing the data.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="data">The data or null if none specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.ProcessingInstruction(target, data, augs);
            if (fDTDHandler != null) {
                fDTDHandler.ProcessingInstruction(target, data, augs);
            }
        }

        // processingInstruction(String,XMLString)
        
        //
        // XMLDTDHandler methods
        //
        /// <summary>The start of the DTD.</summary>
        /// <param name="locator">
        /// the document locator, or null if the document
        ///                 location cannot be reported during the parsing of
        ///                 the document DTD. However, it is <em>strongly</em>
        ///                 recommended that a locator be supplied that can
        ///                 at least report the base URI of the DTD.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartDTD(XMLLocator locator, Augmentations augs)
        {


             // initialize state
             fNDataDeclNotations.Clear();
             fDTDElementDecls.Clear();

             // the grammar bucket's DTDGrammar will now be the
             // one we want, whether we're constructing it or not.
             // if we're not constructing it, then we should not have a reference
             // to it!
            if( !fGrammarBucket.ActiveGrammar.IsImmutable) {
                 fDTDGrammar = fGrammarBucket.ActiveGrammar;
             }

             // call handlers
             if(fDTDGrammar != null )
                 fDTDGrammar.StartDTD(locator, augs);
             if (fDTDHandler != null) {
                 fDTDHandler.StartDTD(locator, augs);
             }
        }

        // startDTD(XMLLocator)
        /// <summary>Characters within an IGNORE conditional section.</summary>
        /// <param name="text">The ignored text.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void IgnoredCharacters(XMLString text, Augmentations augs)
        {

            // ignored characters in DTD
            if(fDTDGrammar != null )
                fDTDGrammar.IgnoredCharacters(text, augs);
            if (fDTDHandler != null) {
                fDTDHandler.IgnoredCharacters(text, augs);
            }
        }

        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startParameterEntity call.
        ///
        /// <strong>Note:</strong> This method is only called for external
        /// parameter entities referenced in the DTD.
        /// </summary>
        /// <param name="version">The XML version, or null if not specified.</param>
        /// <param name="encoding">The IANA encoding name of the entity.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null )
                fDTDGrammar.TextDecl(version, encoding, augs);
            if (fDTDHandler != null) {
                fDTDHandler.TextDecl(version, encoding, augs);
            }
        }

        /// <summary>
        /// This method notifies of the start of a parameter entity. The parameter
        /// entity name start with a '%' character.
        /// </summary>
        /// <param name="name">The name of the parameter entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal parameter entities).
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            if (fPerformValidation && fDTDGrammar != null &&
                    fGrammarBucket.Standalone) {
                CheckStandaloneEntityRef(name, fDTDGrammar, fEntityDecl, fErrorReporter);
            }
            // call handlers
            if(fDTDGrammar != null )
                fDTDGrammar.StartParameterEntity(name, identifier, encoding, augs);
            if (fDTDHandler != null) {
                fDTDHandler.StartParameterEntity(name, identifier, encoding, augs);
            }
        }

        /// <summary>
        /// This method notifies the end of a parameter entity. Parameter entity
        /// names begin with a '%' character.
        /// </summary>
        /// <param name="name">The name of the parameter entity.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndParameterEntity(string name, Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null )
                fDTDGrammar.EndParameterEntity(name, augs);
            if (fDTDHandler != null) {
                fDTDHandler.EndParameterEntity(name, augs);
            }
        }

        /// <summary>An element declaration.</summary>
        /// <param name="name">The name of the element.</param>
        /// <param name="contentModel">The element content model.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ElementDecl(string name, string contentModel, Augmentations augs)
        {

            //check VC: Unique Element Declaration
            if (fValidation) {
                if (fDTDElementDecls.Contains(name)) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "MSG_ELEMENT_ALREADY_DECLARED",
                                               new object[]{ name},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }
                else {
                    fDTDElementDecls.Add(name);
                }
            }

            // call handlers
            if(fDTDGrammar != null )
                fDTDGrammar.ElementDecl(name, contentModel, augs);
            if (fDTDHandler != null) {
                fDTDHandler.ElementDecl(name, contentModel, augs);
            }
        }

        // elementDecl(String,String)
        /// <summary>The start of an attribute list.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                    list is associated with.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartAttlist(string elementName, Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null )
                fDTDGrammar.StartAttlist(elementName, augs);
            if (fDTDHandler != null) {
                fDTDHandler.StartAttlist(elementName, augs);
            }
        }

        // startAttlist(String)
        /// <summary>An attribute declaration.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                      is associated with.
        /// </param>
        /// <param name="attributeName">The name of the attribute.</param>
        /// <param name="type">
        /// The attribute type. This value will be one of
        ///                      the following: "CDATA", "ENTITY", "ENTITIES",
        ///                      "ENUMERATION", "ID", "IDREF", "IDREFS",
        ///                      "NMTOKEN", "NMTOKENS", or "NOTATION".
        /// </param>
        /// <param name="enumeration">
        /// If the type has the value "ENUMERATION" or
        ///                      "NOTATION", this array holds the allowed attribute
        ///                      values; otherwise, this array is null.
        /// </param>
        /// <param name="defaultType">
        /// The attribute default type. This value will be
        ///                      one of the following: "#FIXED", "#IMPLIED",
        ///                      "#REQUIRED", or null.
        /// </param>
        /// <param name="defaultValue">
        /// The attribute default value, or null if no
        ///                      default value is specified.
        /// </param>
        /// <param name="nonNormalizedDefaultValue">
        /// The attribute default value with no normalization
        ///                      performed, or null if no default value is specified.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augs)
        {

            if (type != XMLSymbols.fCDATASymbol && defaultValue != null) {
                NormalizeDefaultAttrValue(defaultValue);
            }

            if (fValidation) {

                    bool    duplicateAttributeDef = false ;

                    //Get Grammar index to grammar array
                    DTDGrammar grammar = (fDTDGrammar != null? fDTDGrammar:fGrammarBucket.ActiveGrammar);
                    int elementIndex       = grammar.GetElementDeclIndex( elementName);
                    if (grammar.GetAttributeDeclIndex(elementIndex, attributeName) != -1) {
                        //more than one attribute definition is provided for the same attribute of a given element type.
                        duplicateAttributeDef = true ;

                        //this feature works only when validation is true.
                        if(fWarnDuplicateAttdef){
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                     "MSG_DUPLICATE_ATTRIBUTE_DEFINITION",
                                                     new object[]{ elementName, attributeName },
                                                     XMLErrorReporter.SEVERITY_WARNING );
                        }
                    }


                //
                // a) VC: One ID per Element Type, If duplicate ID attribute
                // b) VC: ID attribute Default. if there is a declareared attribute
                //        default for ID it should be of type #IMPLIED or #REQUIRED
                if (type == XMLSymbols.fIDSymbol) {
                    if (defaultValue != null && defaultValue.length != 0) {
                        if (defaultType == null ||
                            !(defaultType == XMLSymbols.fIMPLIEDSymbol ||
                              defaultType == XMLSymbols.fREQUIREDSymbol)) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       "IDDefaultTypeInvalid",
                                                       new object[]{ attributeName},
                                                       XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }

                    if (!fTableOfIDAttributeNames.ContainsKey(elementName)) {
                        fTableOfIDAttributeNames[elementName] = attributeName;
                    }
                    else {
                            //we should not report an error, when there is duplicate attribute definition for given element type
                            //according to XML 1.0 spec, When more than one definition is provided for the same attribute of a given
                            //element type, the first declaration is binding and later declaration are *ignored*. So processor should
                            //ignore the second declarations, however an application would be warned of the duplicate attribute defintion
                            // if http://apache.org/xml/features/validation/warn-on-duplicate-attdef feature is set to true,
                            // one typical case where this could be a  problem, when any XML file
                            // provide the ID type information through internal subset so that it is available to the parser which read
                            //only internal subset. Now that attribute declaration(ID Type) can again be part of external parsed entity
                            //referenced. At that time if parser doesn't make this distinction it will throw an error for VC One ID per
                            //Element Type, which (second defintion) actually should be ignored. Application behavior may differ on the
                            //basis of error or warning thrown. - nb.

                            if(!duplicateAttributeDef){
                                    string previousIDAttributeName = (string)fTableOfIDAttributeNames[elementName];//rule a)
                                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_MORE_THAN_ONE_ID_ATTRIBUTE",
                                                   new object[]{ elementName, previousIDAttributeName, attributeName},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                            }
                    }
                }

                //
                //  VC: One Notation Per Element Type, should check if there is a
                //      duplicate NOTATION attribute

                if (type == XMLSymbols.fNOTATIONSymbol) {
                    // VC: Notation Attributes: all notation names in the
                    //     (attribute) declaration must be declared.
                    for (int i=0; i<enumeration.Length; i++) {
                        fNotationEnumVals[enumeration[i]] = attributeName;
                    }

                    if (fTableOfNOTATIONAttributeNames.ContainsKey( elementName ) == false) {
                        fTableOfNOTATIONAttributeNames[elementName] = attributeName;
                    }
                    else {
                            //we should not report an error, when there is duplicate attribute definition for given element type
                            //according to XML 1.0 spec, When more than one definition is provided for the same attribute of a given
                            //element type, the first declaration is binding and later declaration are *ignored*. So processor should
                            //ignore the second declarations, however an application would be warned of the duplicate attribute definition
                            // if http://apache.org/xml/features/validation/warn-on-duplicate-attdef feature is set to true, Application behavior may differ on the basis of error or
                            //warning thrown. - nb.

                            if(!duplicateAttributeDef){

                                    string previousNOTATIONAttributeName = (string) fTableOfNOTATIONAttributeNames[elementName];
                                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_MORE_THAN_ONE_NOTATION_ATTRIBUTE",
                                                   new object[]{ elementName, previousNOTATIONAttributeName, attributeName},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                             }
                    }
                }

                // VC: No Duplicate Tokens
                // XML 1.0 SE Errata - E2
                if (type == XMLSymbols.fENUMERATIONSymbol || type == XMLSymbols.fNOTATIONSymbol) {
                    for (int i = 0; i < enumeration.Length; ++i) {
                            for (int j = i + 1; j < enumeration.Length; ++j) {
                                if (enumeration[i].Equals(enumeration[j], StringComparison.Ordinal)) {
                                    // Only report the first uniqueness violation. There could be others,
                                    // but additional overhead would be incurred tracking unique tokens
                                    // that have already been encountered. -- mrglavas
                                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   type == XMLSymbols.fENUMERATIONSymbol
                                                       ? "MSG_DISTINCT_TOKENS_IN_ENUMERATION"
                                                       : "MSG_DISTINCT_NOTATION_IN_ENUMERATION",
                                                   new object[]{ elementName, enumeration[i], attributeName },
                                                   XMLErrorReporter.SEVERITY_ERROR);
                                    goto outer_break;
                                }
                            }
                        }
                    outer_break: ;
                }

                // VC: Attribute Default Legal
                bool ok = true;
                if (defaultValue != null &&
                    (defaultType == null ||
                     (defaultType != null && defaultType == XMLSymbols.fFIXEDSymbol))) {

                    string value = defaultValue.ToString();
                    if (type == XMLSymbols.fNMTOKENSSymbol ||
                        type == XMLSymbols.fENTITIESSymbol ||
                        type == XMLSymbols.fIDREFSSymbol) {

                        StringTokenizer tokenizer = new StringTokenizer(value," ");
                        if (tokenizer.HasMoreTokens()) {
                            while (true) {
                                string nmtoken = tokenizer.NextToken();
                                if (type == XMLSymbols.fNMTOKENSSymbol) {
                                    if (!IsValidNmtoken(nmtoken)) {
                                        ok = false;
                                        break;
                                    }
                                }
                                else if (type == XMLSymbols.fENTITIESSymbol ||
                                         type == XMLSymbols.fIDREFSSymbol) {
                                    if (!IsValidName(nmtoken)) {
                                        ok = false;
                                        break;
                                    }
                                }
                                if (!tokenizer.HasMoreTokens()) {
                                    break;
                                }
                            }
                        }

                    }
                    else {
                        if (type == XMLSymbols.fENTITYSymbol ||
                            type == XMLSymbols.fIDSymbol ||
                            type == XMLSymbols.fIDREFSymbol ||
                            type == XMLSymbols.fNOTATIONSymbol) {

                            if (!IsValidName(value)) {
                                ok = false;
                            }

                        }
                        else if (type == XMLSymbols.fNMTOKENSymbol ||
                                 type == XMLSymbols.fENUMERATIONSymbol) {

                            if (!IsValidNmtoken(value)) {
                                ok = false;
                            }
                        }

                        if (type == XMLSymbols.fNOTATIONSymbol ||
                            type == XMLSymbols.fENUMERATIONSymbol) {
                            ok = false;
                            for (int i=0; i<enumeration.Length; i++) {
                                if (defaultValue.Equals(enumeration[i])) {
                                    ok = true;
                                }
                            }
                        }

                    }
                    if (!ok) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_ATT_DEFAULT_INVALID",
                                                   new object[]{attributeName, value},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                    }
                }
            }

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.AttributeDecl(elementName, attributeName,
                                      type, enumeration,
                                      defaultType, defaultValue, nonNormalizedDefaultValue, augs);
            if (fDTDHandler != null) {
                fDTDHandler.AttributeDecl(elementName, attributeName,
                                          type, enumeration,
                                          defaultType, defaultValue, nonNormalizedDefaultValue, augs);
            }
        }

        // attributeDecl(String,String,String,String[],String,XMLString, XMLString, Augmentations)
        /// <summary>The end of an attribute list.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndAttlist(Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.EndAttlist(augs);
            if (fDTDHandler != null) {
                fDTDHandler.EndAttlist(augs);
            }
        }

        // endAttlist()
        /// <summary>An internal entity declaration.</summary>
        /// <param name="name">
        /// The name of the entity. Parameter entity names start with
        ///             '%', whereas the name of a general entity is just the
        ///             entity name.
        /// </param>
        /// <param name="text">The value of the entity.</param>
        /// <param name="nonNormalizedText">
        /// The non-normalized value of the entity. This
        ///             value contains the same sequence of characters that was in
        ///             the internal entity declaration, without any entity
        ///             references expanded.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augs)
        {

            DTDGrammar grammar = (fDTDGrammar != null? fDTDGrammar: fGrammarBucket.ActiveGrammar);
            int index = grammar.GetEntityDeclIndex(name) ;

            //If the same entity is declared more than once, the first declaration
            //encountered is binding, SAX requires only effective(first) declaration
            //to be reported to the application

            //REVISIT: Does it make sense to pass duplicate Entity information across
            //the pipeline -- nb?

            //its a new entity and hasn't been declared.
            if(index == -1){
                //store internal entity declaration in grammar
                if(fDTDGrammar != null)
                    fDTDGrammar.InternalEntityDecl(name, text, nonNormalizedText, augs);
                // call handlers
                if (fDTDHandler != null) {
                    fDTDHandler.InternalEntityDecl(name, text, nonNormalizedText, augs);
                }
            }
        }

        // internalEntityDecl(String,XMLString,XMLString)
        /// <summary>An external entity declaration.</summary>
        /// <param name="name">
        /// The name of the entity. Parameter entity names start
        ///                 with '%', whereas the name of a general entity is just
        ///                 the entity name.
        /// </param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this external entity.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {

            DTDGrammar grammar = (fDTDGrammar != null? fDTDGrammar:  fGrammarBucket.ActiveGrammar);
            int index = grammar.GetEntityDeclIndex(name) ;

            //If the same entity is declared more than once, the first declaration
            //encountered is binding, SAX requires only effective(first) declaration
            //to be reported to the application

            //REVISIT: Does it make sense to pass duplicate entity information across
            //the pipeline -- nb?

            //its a new entity and hasn't been declared.
            if(index == -1){
                //store external entity declaration in grammar
                if(fDTDGrammar != null)
                    fDTDGrammar.ExternalEntityDecl(name, identifier, augs);
                // call handlers
                if (fDTDHandler != null) {
                    fDTDHandler.ExternalEntityDecl(name, identifier, augs);
                }
            }
        }

        // externalEntityDecl(String,XMLResourceIdentifier, Augmentations)
        /// <summary>An unparsed entity declaration.</summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this entity.
        /// </param>
        /// <param name="notation">The name of the notation.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augs)
        {

            // VC: Notation declared,  in the production of NDataDecl
            if (fValidation) {
                fNDataDeclNotations[name] = notation;
            }

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.UnparsedEntityDecl(name, identifier, notation, augs);
            if (fDTDHandler != null) {
                fDTDHandler.UnparsedEntityDecl(name, identifier, notation, augs);
            }
        }

        // unparsedEntityDecl(String,XMLResourceIdentifier,String,Augmentations)
        /// <summary>A notation declaration</summary>
        /// <param name="name">The name of the notation.</param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this notation.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {

            // VC: Unique Notation Name
            if (fValidation) {
                DTDGrammar grammar = (fDTDGrammar != null ? fDTDGrammar : fGrammarBucket.ActiveGrammar);
                if (grammar.GetNotationDeclIndex(name) != -1) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "UniqueNotationName",
                                               new object[]{name},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }
            }

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.NotationDecl(name, identifier, augs);
            if (fDTDHandler != null) {
                fDTDHandler.NotationDecl(name, identifier, augs);
            }
        }

        // notationDecl(String,XMLResourceIdentifier, Augmentations)
        /// <summary>The start of a conditional section.</summary>
        /// <param name="type">
        /// The type of the conditional section. This value will
        ///             either be CONDITIONAL_INCLUDE or CONDITIONAL_IGNORE.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="CONDITIONAL_INCLUDE"/>
        /// <seealso cref="CONDITIONAL_IGNORE"/>
        public virtual void StartConditional(short type, Augmentations augs)
        {

            // set state
            fInDTDIgnore = type == XMLDTDHandlerConstants.CONDITIONAL_IGNORE;

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.StartConditional(type, augs);
            if (fDTDHandler != null) {
                fDTDHandler.StartConditional(type, augs);
            }
        }

        // startConditional(short)
        /// <summary>The end of a conditional section.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndConditional(Augmentations augs)
        {

            // set state
            fInDTDIgnore = false;

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.EndConditional(augs);
            if (fDTDHandler != null) {
                fDTDHandler.EndConditional(augs);
            }
        }

        // endConditional()
        /// <summary>The end of the DTD.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDTD(Augmentations augs)
        {


            // save grammar
            if(fDTDGrammar != null) {
                fDTDGrammar.EndDTD(augs);
                if (fGrammarPool != null && !fDTDGrammar.HasInternalSubset()) {
                    fGrammarPool.CacheGrammars(XMLGrammarDescriptionConstants.XML_DTD, new Grammar[] {fDTDGrammar});
                }
            }
            if (fValidation) {
                DTDGrammar grammar = (fDTDGrammar != null? fDTDGrammar: fGrammarBucket.ActiveGrammar);

                // VC : Notation Declared. for external entity declaration [Production 76].
                Iterator entities = fNDataDeclNotations.ToIterator();
                while (entities.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) entities.Next();
                    string notation = (string) entry.Value;
                    if (grammar.GetNotationDeclIndex(notation) == -1) {
                        string entity = (string) entry.Key;
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_NOTATION_NOT_DECLARED_FOR_UNPARSED_ENTITYDECL",
                                                   new object[]{entity, notation},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                    }
                }

                // VC: Notation Attributes:
                //     all notation names in the (attribute) declaration must be declared.
                Iterator notationVals = fNotationEnumVals.ToIterator();
                while (notationVals.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) notationVals.Next();
                    string notation = (string) entry.Key;
                    if (grammar.GetNotationDeclIndex(notation) == -1) {
                        string attributeName = (string) entry.Value;
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_NOTATION_NOT_DECLARED_FOR_NOTATIONTYPE_ATTRIBUTE",
                                                   new object[]{attributeName, notation},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                    }
                }

                // VC: No Notation on Empty Element
                // An attribute of type NOTATION must not be declared on an element declared EMPTY.
                Iterator elementsWithNotations = fTableOfNOTATIONAttributeNames.ToIterator();
                while (elementsWithNotations.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) elementsWithNotations.Next();
                    string elementName = (string) entry.Key;
                    int elementIndex = grammar.GetElementDeclIndex(elementName);
                    if (grammar.GetContentSpecType(elementIndex) == XMLElementDecl.TYPE_EMPTY) {
                        string attributeName = (string) entry.Value;
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "NoNotationOnEmptyElement",
                                                   new object[]{elementName, attributeName},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                    }
                }

                // should be safe to release these references
                fTableOfIDAttributeNames = null;
                fTableOfNOTATIONAttributeNames = null;

                // check whether each element referenced in a content model is declared
                if (fWarnOnUndeclaredElemdef) {
                    CheckDeclaredElements(grammar);
                }
            }

            // call handlers
            if (fDTDHandler != null) {
                fDTDHandler.EndDTD(augs);
            }
        }

        // setDTDSource(XMLDTDSource)
        
        // returns the XMLDTDSource of this handler
        public virtual XMLDTDSource DTDSource
        {
            get
            {
                return fDTDSource;
            }
            set
            {
                fDTDSource = value;
            }
        }

        // setDTDContentModelSource(XMLDTDContentModelSource)
        
        // returns the XMLDTDSource of this handler
        public virtual XMLDTDContentModelSource DTDContentModelSource
        {
            get
            {
                return fDTDContentModelSource;
            }
            set
            {
                fDTDContentModelSource = value;
            }
        }

        // getDTDContentModelSource():  XMLDTDContentModelSource
        /// <summary>
        /// The start of a content model. Depending on the type of the content
        /// model, specific methods may be called between the call to the
        /// startContentModel method and the call to the endContentModel method.
        /// </summary>
        /// <param name="elementName">The name of the element.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartContentModel(string elementName, Augmentations augs)
        {

            if (fValidation) {
                fDTDElementDeclName = elementName;
                fMixedElementTypes.Clear();
            }

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.StartContentModel(elementName, augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.StartContentModel(elementName, augs);
            }
        }

        // startContentModel(String)
        /// <summary>A content model of ANY.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="Empty"/>
        /// <seealso cref="StartGroup"/>
        public virtual void Any(Augmentations augs)
        {
            if(fDTDGrammar != null)
                fDTDGrammar.Any(augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.Any(augs);
            }
        }

        // any()
        /// <summary>A content model of EMPTY.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="Any"/>
        /// <seealso cref="StartGroup"/>
        public virtual void Empty(Augmentations augs)
        {
            if(fDTDGrammar != null)
                fDTDGrammar.Empty(augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.Empty(augs);
            }
        }

        // empty()
        /// <summary>
        /// A start of either a mixed or children content model. A mixed
        /// content model will immediately be followed by a call to the
        /// <c>pcdata()</c> method. A children content model will
        /// contain additional groups and/or elements.
        /// </summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="Any"/>
        /// <seealso cref="Empty"/>
        public virtual void StartGroup(Augmentations augs)
        {

            fMixed = false;
            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.StartGroup(augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.StartGroup(augs);
            }
        }

        // startGroup()
        /// <summary>
        /// The appearance of "#PCDATA" within a group signifying a
        /// mixed content model. This method will be the first called
        /// following the content model's <c>startGroup()</c>.
        /// </summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="StartGroup"/>
        public virtual void Pcdata(Augmentations augs)
        {
            fMixed = true;
            if(fDTDGrammar != null)
                fDTDGrammar.Pcdata(augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.Pcdata(augs);
            }
        }

        // pcdata()
        /// <summary>A referenced element in a mixed or children content model.</summary>
        /// <param name="elementName">The name of the referenced element.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Element(string elementName, Augmentations augs)
        {

            // check VC: No duplicate Types, in a single mixed-content declaration
            if (fMixed && fValidation) {
                if (fMixedElementTypes.Contains(elementName)) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "DuplicateTypeInMixedContent",
                                               new object[]{fDTDElementDeclName, elementName},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }
                else {
                    fMixedElementTypes.Add(elementName);
                }
            }

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.Element(elementName, augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.Element(elementName, augs);
            }
        }

        // childrenElement(String)
        /// <summary>
        /// The separator between choices or sequences of a mixed or children
        /// content model.
        /// </summary>
        /// <param name="separator">The type of children separator.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="SEPARATOR_CHOICE"/>
        /// <seealso cref="SEPARATOR_SEQUENCE"/>
        public virtual void Separator(short separator, Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.Separator(separator, augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.Separator(separator, augs);
            }
        }

        // separator(short)
        /// <summary>
        /// The occurrence count for a child in a children content model or
        /// for the mixed content model group.
        /// </summary>
        /// <param name="occurrence">
        /// The occurrence count for the last element
        ///                   or group.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="OCCURS_ZERO_OR_MORE"/>
        /// <seealso cref="OCCURS_ONE_OR_MORE"/>
        public virtual void Occurrence(short occurrence, Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.Occurrence(occurrence, augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.Occurrence(occurrence, augs);
            }
        }

        // occurrence(short)
        /// <summary>The end of a group for mixed or children content models.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGroup(Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.EndGroup(augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.EndGroup(augs);
            }
        }

        // endGroup()
        /// <summary>The end of a content model.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndContentModel(Augmentations augs)
        {

            // call handlers
            if(fDTDGrammar != null)
                fDTDGrammar.EndContentModel(augs);
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.EndContentModel(augs);
            }
        }

        // endContentModel()
        
        //
        // Private methods
        //
        /// <summary>
        /// Normalize the attribute value of a non CDATA default attribute
        /// collapsing sequences of space characters (x20)
        /// </summary>
        /// <param name="value">The value to normalize</param>
        /// <returns>Whether the value was changed or not.</returns>
        private bool NormalizeDefaultAttrValue(XMLString value)
        {

            bool skipSpace = true; // skip leading spaces
            int current = value.offset;
            int end = value.offset + value.length;
            for (int i = value.offset; i < end; i++) {
                if (value.ch[i] == ' ') {
                    if (!skipSpace) {
                        // take the first whitespace as a space and skip the others
                        value.ch[current++] = ' ';
                        skipSpace = true;
                    }
                    else {
                        // just skip it.
                    }
                }
                else {
                    // simply shift non space chars if needed
                    if (current != i) {
                        value.ch[current] = value.ch[i];
                    }
                    current++;
                    skipSpace = false;
                }
            }
            if (current != end) {
                if (skipSpace) {
                    // if we finished on a space trim it
                    current--;
                }
                // set the new value length
                value.length = current - value.offset;
                return true;
            }
            return false;
        }

        protected internal virtual bool IsValidNmtoken(string nmtoken)
        {
            return XMLChar.IsValidNmtoken(nmtoken);
        }

        // isValidNmtoken(String):  boolean
        protected internal virtual bool IsValidName(string name)
        {
            return XMLChar.IsValidName(name);
        }

        // isValidName(String):  boolean
        /// <summary>
        /// Checks that all elements referenced in content models have
        /// been declared. This method calls out to the error handler
        /// to indicate warnings.
        /// </summary>
        private void CheckDeclaredElements(DTDGrammar grammar)
        {
            int elementIndex = grammar.FirstElementDeclIndex;
            XMLContentSpec contentSpec = new XMLContentSpec();
            while (elementIndex >= 0) {
                int type = grammar.GetContentSpecType(elementIndex);
                if (type == XMLElementDecl.TYPE_CHILDREN || type == XMLElementDecl.TYPE_MIXED) {
                    CheckDeclaredElements(grammar,
                            elementIndex,
                            grammar.GetContentSpecIndex(elementIndex),
                            contentSpec);
                }
                elementIndex = grammar.GetNextElementDeclIndex(elementIndex);
            }
        }

        /// <summary>
        /// Does a recursive (if necessary) check on the specified element's
        /// content spec to make sure that all children refer to declared
        /// elements.
        /// </summary>
        private void CheckDeclaredElements(DTDGrammar grammar, int elementIndex, int contentSpecIndex, XMLContentSpec contentSpec)
        {
            grammar.GetContentSpec(contentSpecIndex, contentSpec);
            if (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_LEAF) {
                string value = (string) contentSpec.value;
                if (value != null && grammar.GetElementDeclIndex(value) == -1) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                            "UndeclaredElementInContentSpec",
                            new object[]{grammar.GetElementDeclName(elementIndex).rawname, value},
                            XMLErrorReporter.SEVERITY_WARNING);
                }
            }
            // It's not a leaf, so we have to recurse its left and maybe right
            // nodes. Save both values before we recurse and trash the node.
            else if ((contentSpec.type == XMLContentSpec.CONTENTSPECNODE_CHOICE)
                    || (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_SEQ)) {
                int leftNode = ((int[])contentSpec.value)[0];
                int rightNode = ((int[])contentSpec.otherValue)[0];
                //  Recurse on both children.
                CheckDeclaredElements(grammar, elementIndex, leftNode, contentSpec);
                CheckDeclaredElements(grammar, elementIndex, rightNode, contentSpec);
            }
            else if (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE
                    || contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE
                    || contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE) {
                int leftNode = ((int[])contentSpec.value)[0];
                CheckDeclaredElements(grammar, elementIndex, leftNode, contentSpec);
            }
        }
    }
}
