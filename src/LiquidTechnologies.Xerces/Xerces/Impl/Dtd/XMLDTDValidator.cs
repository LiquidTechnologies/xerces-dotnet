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
// (org/apache/xerces/impl/dtd/XMLDTDValidator.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd.Models;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// The DTD validator. The validator implements a document
    /// filter: receiving document events from the scanner; validating
    /// the content and structure; augmenting the InfoSet, if applicable;
    /// and notifying the parser of the information resulting from the
    /// validation process.
    ///  Formerly, this component also handled DTD events and grammar construction.
    /// To facilitate the development of a meaningful DTD grammar caching/preparsing
    /// framework, this functionality has been moved into the XMLDTDLoader
    /// class.  Therefore, this class no longer implements the DTDFilter
    /// or DTDContentModelFilter interfaces.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces</li>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://apache.org/xml/features/validation/dynamic</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/grammar-pool</li>
    ///  <li>http://apache.org/xml/properties/internal/datatype-validator-factory</li>
    /// </ul>
    /// </summary>
    public class XMLDTDValidator : XMLComponent, XMLDocumentFilter, XMLDTDValidatorFilter, RevalidationHandler
    {
        //
        // Constants
        //
        
        /** Symbol: "&lt;&lt;datatypes>>". */
        /// <summary>Top level scope (-1).</summary>
        private const int TOP_LEVEL_SCOPE = -1;

        // feature identifiers
        /// <summary>Feature identifier: namespaces.</summary>
        protected internal static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: dynamic validation.</summary>
        protected internal static readonly string DYNAMIC_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.DYNAMIC_VALIDATION_FEATURE;

        /// <summary>Feature identifier: balance syntax trees.</summary>
        protected internal static readonly string BALANCE_SYNTAX_TREES = Constants.XERCES_FEATURE_PREFIX + Constants.BALANCE_SYNTAX_TREES;

        /// <summary>Feature identifier: warn on duplicate attdef</summary>
        protected internal static readonly string WARN_ON_DUPLICATE_ATTDEF = Constants.XERCES_FEATURE_PREFIX + Constants.WARN_ON_DUPLICATE_ATTDEF_FEATURE;

        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        protected internal static readonly string GRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Property identifier: datatype validator factory.</summary>
        protected internal static readonly string DATATYPE_VALIDATOR_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_VALIDATOR_FACTORY_PROPERTY;

        // property identifier:  ValidationManager
        protected internal static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: entity manager.</summary>
        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        NAMESPACES,
        VALIDATION,
        DYNAMIC_VALIDATION,
        BALANCE_SYNTAX_TREES
    };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = {
        null,
        null,
        false,
        false,
    };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,       
        ERROR_REPORTER,
        GRAMMAR_POOL,
        DATATYPE_VALIDATOR_FACTORY,
        VALIDATION_MANAGER,
        ENTITY_MANAGER
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
        null,
        null,
        null,
        null,
        null,
    };

        // debugging
        /// <summary>Compile to true to debug attributes.</summary>
        private static readonly bool DEBUG_ATTRIBUTES = false;

        /// <summary>Compile to true to debug element children.</summary>
        private static readonly bool DEBUG_ELEMENT_CHILDREN = false;

        //
        // Data
        //
        
        // updated during reset
        protected internal ValidationManager fValidationManager = null;

        /// <summary>Entity manager.</summary>
        protected internal XMLEntityManager fEntityManager = null;

        // validation state
        protected internal readonly ValidationState fValidationState = new ValidationState();

        // features
        /// <summary>Namespaces.</summary>
        protected internal bool fNamespaces;

        /// <summary>Validation.</summary>
        protected internal bool fValidation;

        /// <summary>Validation against only DTD</summary>
        protected internal bool fDTDValidation;

        /// <summary>
        /// Dynamic validation. This state of this feature is only useful when
        /// the validation feature is set to <c>true</c>.
        /// </summary>
        protected internal bool fDynamicValidation;

        /// <summary>Controls whether the DTD grammar produces balanced syntax trees.</summary>
        protected internal bool fBalanceSyntaxTrees;

        /// <summary>warn on duplicate attribute definition, this feature works only when validation is true</summary>
        protected internal bool fWarnDuplicateAttdef;

        // properties
        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>Error reporter.</summary>
        protected internal XMLErrorReporter fErrorReporter;

        // the grammar pool
        protected internal XMLGrammarPool fGrammarPool;

        /// <summary>Grammar bucket.</summary>
        protected internal DTDGrammarBucket fGrammarBucket;

        /* location of the document as passed in from startDocument call */
        protected internal XMLLocator fDocLocation;

        /// <summary>Namespace support.</summary>
        protected internal NamespaceContext fNamespaceContext = null;

        /// <summary>Datatype validator factory.</summary>
        protected internal DTDDVFactory fDatatypeValidatorFactory;

        // handlers
        /// <summary>Document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        protected internal XMLDocumentSource fDocumentSource;

        // grammars
        /// <summary>DTD Grammar.</summary>
        protected internal DTDGrammar fDTDGrammar;

        // state
        /// <summary>True if seen DOCTYPE declaration.</summary>
        protected internal bool fSeenDoctypeDecl = false;

        /// <summary>Perform validation.</summary>
        private bool fPerformValidation;

        /// <summary>Schema type: None, DTD, Schema</summary>
        private string fSchemaType;

        // information regarding the current element
        /// <summary>Current element name.</summary>
        private readonly QName fCurrentElement = new QName();

        /// <summary>Current element index.</summary>
        private int fCurrentElementIndex = -1;

        /// <summary>Current content spec type.</summary>
        private int fCurrentContentSpecType = -1;

        /// <summary>The root element name.</summary>
        private readonly QName fRootElement = new QName();

        private bool fInCDATASection = false;

        // element stack
        /// <summary>Element index stack.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fElementIndexStack;

        /// <summary>Content spec type stack.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fContentSpecTypeStack;

        /// <summary>Element name stack.</summary>
        private QName[] fElementQNamePartsStack = new QName[8];

        // children list and offset stack
        /// <summary>
        /// Element children. This data structure is a growing stack that
        /// holds the children of elements from the root to the current
        /// element depth. This structure never gets "deeper" than the
        /// deepest element. Space is re-used once each element is closed.
        ///
        /// <strong>Note:</strong> This is much more efficient use of memory
        /// than creating new arrays for each element depth.
        ///
        /// <strong>Note:</strong> The use of this data structure is for
        /// validation "on the way out". If the validation model changes to
        /// "on the way in", then this data structure is not needed.
        /// </summary>
        private QName[] fElementChildren = new QName[32];

        /// <summary>Element children count.</summary>
        private int fElementChildrenLength = 0;

        /// <summary>
        /// Element children offset stack. This stack refers to offsets
        /// into the <c>fElementChildren</c> array.
        /// </summary>
        /// <seealso cref="FElementChildren"/>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fElementChildrenOffsetStack;

        /// <summary>Element depth.</summary>
        private int fElementDepth = -1;

        // validation states
        /// <summary>True if seen the root element.</summary>
        private bool fSeenRootElement = false;

        /// <summary>True if inside of element content.</summary>
        private bool fInElementContent = false;

        // temporary variables
        /// <summary>Temporary element declaration.</summary>
        private readonly XMLElementDecl fTempElementDecl = new XMLElementDecl();

        /// <summary>Temporary atribute declaration.</summary>
        private readonly XMLAttributeDecl fTempAttDecl = new XMLAttributeDecl();

        /// <summary>Temporary entity declaration.</summary>
        private readonly XMLEntityDecl fEntityDecl = new XMLEntityDecl();

        /// <summary>Temporary qualified name.</summary>
        private readonly QName fTempQName = new QName();

        /// <summary>Temporary string buffers.</summary>
        private readonly StringBuilder fBuffer = new StringBuilder();

        // symbols: general
        
        // attribute validators
        /// <summary>Datatype validator: ID.</summary>
        protected internal DatatypeValidator fValID;

        /// <summary>Datatype validator: IDREF.</summary>
        protected internal DatatypeValidator fValIDRef;

        /// <summary>Datatype validator: IDREFS.</summary>
        protected internal DatatypeValidator fValIDRefs;

        /// <summary>Datatype validator: ENTITY.</summary>
        protected internal DatatypeValidator fValENTITY;

        /// <summary>Datatype validator: ENTITIES.</summary>
        protected internal DatatypeValidator fValENTITIES;

        /// <summary>Datatype validator: NMTOKEN.</summary>
        protected internal DatatypeValidator fValNMTOKEN;

        /// <summary>Datatype validator: NMTOKENS.</summary>
        protected internal DatatypeValidator fValNMTOKENS;

        /// <summary>Datatype validator: NOTATION.</summary>
        protected internal DatatypeValidator fValNOTATION;

        // to check for duplicate ID or ANNOTATION attribute declare in
        // ATTLIST, and misc VCs
        
        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLDTDValidator()
        {
            fElementIndexStack = new int[8];
            fContentSpecTypeStack = new int[8];
            fElementChildrenOffsetStack = new int[32];

                    // initialize data
                    for (int i = 0; i < fElementQNamePartsStack.Length; i++) {
                        fElementQNamePartsStack[i] = new QName();
                    }
                    fGrammarBucket = new DTDGrammarBucket();
        }

        // <init>()
        internal virtual DTDGrammarBucket GrammarBucket
        {
            get
            {
                return fGrammarBucket;
            }
        }

        // getGrammarBucket():  DTDGrammarBucket
        
        //
        // XMLComponent methods
        //
        public virtual void Reset(XMLComponentManager componentManager)
        {

            // clear grammars
            fDTDGrammar = null;
            fSeenDoctypeDecl = false;
            fInCDATASection = false;
            // initialize state
            fSeenRootElement = false;
            fInElementContent = false;
            fCurrentElementIndex = -1;
            fCurrentContentSpecType = -1;

            fRootElement.Clear();

            fValidationState.ResetIDTables();

            fGrammarBucket.Clear();
            fElementDepth = -1;
            fElementChildrenLength = 0;

            bool parser_settings;
            try {
                parser_settings = componentManager.GetFeature(PARSER_SETTINGS);
            }
            catch (XMLConfigurationException){
                parser_settings = true;
            }

            if (!parser_settings){
                // parser settings have not been changed
                fValidationManager.AddValidationState(fValidationState);
                return;
            }

            // sax features
            try {
                fNamespaces = componentManager.GetFeature(NAMESPACES);
            }
            catch (XMLConfigurationException) {
                fNamespaces = true;
            }
            try {
                fValidation = componentManager.GetFeature(VALIDATION);
            }
            catch (XMLConfigurationException) {
                fValidation = false;
            }
            try {
                fDTDValidation = !(componentManager.GetFeature(Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE));
            }
            catch (XMLConfigurationException) {
                // must be in a schema-less configuration!
                fDTDValidation = true;
            }

            // Xerces features
            try {
                fDynamicValidation = componentManager.GetFeature(DYNAMIC_VALIDATION);
            }
            catch (XMLConfigurationException) {
                fDynamicValidation = false;
            }

            try {
                fBalanceSyntaxTrees = componentManager.GetFeature(BALANCE_SYNTAX_TREES);
            }
            catch (XMLConfigurationException) {
                fBalanceSyntaxTrees = false;
            }

            try {
                fWarnDuplicateAttdef = componentManager.GetFeature(WARN_ON_DUPLICATE_ATTDEF);
            }
            catch (XMLConfigurationException) {
                fWarnDuplicateAttdef = false;
            }

            try {
                fSchemaType = (string)componentManager.GetProperty(Constants.JAXP_PROPERTY_PREFIX
                + Constants.SCHEMA_LANGUAGE);
            }
            catch (XMLConfigurationException){
                fSchemaType = null;
            }

            fValidationManager= (ValidationManager)componentManager.GetProperty(VALIDATION_MANAGER);
            fValidationManager.AddValidationState(fValidationState);
            fValidationState.SetUsingNamespaces(fNamespaces);
            try {
                fEntityManager = (XMLEntityManager)componentManager.GetProperty(ENTITY_MANAGER);
            }
            catch (XMLConfigurationException) {
                fEntityManager = null;
            }

            // get needed components
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(Constants.XERCES_PROPERTY_PREFIX+Constants.ERROR_REPORTER_PROPERTY);
            fSymbolTable = (SymbolTable)componentManager.GetProperty(Constants.XERCES_PROPERTY_PREFIX+Constants.SYMBOL_TABLE_PROPERTY);
            try {
                fGrammarPool= (XMLGrammarPool)componentManager.GetProperty(GRAMMAR_POOL);
            } catch (XMLConfigurationException) {
                fGrammarPool = null;
            }

            fDatatypeValidatorFactory = (DTDDVFactory)componentManager.GetProperty(Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_VALIDATOR_FACTORY_PROPERTY);
            Init();
        }

        // reset(XMLComponentManager)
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

        // setDocumentHandler(XMLDocumentHandler)
        /// <summary>Returns the document handler</summary>
        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return fDocumentHandler;
            }
            // <summary>Sets the document handler to receive information about the document.</summary>
            set
            {
                fDocumentHandler = value;
            }
        }

        // setDocumentSource
        /// <summary>Returns the document source</summary>
        public virtual XMLDocumentSource DocumentSource
        {
            get
            {
                return fDocumentSource;
            }
            // <summary>Sets the document source</summary>
            set
            {
                fDocumentSource = value;
            }
        }

        // getDocumentSource
        /// <summary>The start of the document.</summary>
        /// <param name="locator">
        /// The system identifier of the entity if the entity
        ///                 is external, null otherwise.
        /// </param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="namespaceContext">
        /// The namespace context in effect at the
        ///                 start of this document.
        ///                 This object represents the current context.
        ///                 Implementors of this class are responsible
        ///                 for copying the namespace bindings from the
        ///                 the current context (and its parent contexts)
        ///                 if that information is important.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {

            // call handlers
            // get initial grammars
            if (fGrammarPool != null) {
                Grammar [] grammars = fGrammarPool.RetrieveInitialGrammarSet(XMLGrammarDescriptionConstants.XML_DTD);
                int length = (grammars != null) ? grammars.Length : 0;
                for (int i = 0; i < length; ++i) {
                    fGrammarBucket.PutGrammar((DTDGrammar)grammars[i]);
                }
            }
            fDocLocation = locator;
            fNamespaceContext = namespaceContext;

            if (fDocumentHandler != null) {
                fDocumentHandler.StartDocument(locator, encoding, namespaceContext, augs);
            }
        }

        // startDocument(XMLLocator,String)
        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">The XML version.</param>
        /// <param name="encoding">
        /// The IANA encoding name of the document, or null if
        ///                   not specified.
        /// </param>
        /// <param name="standalone">The standalone value, or null if not specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {

            // save standalone state
            fGrammarBucket.Standalone = standalone != null && standalone.Equals("yes", StringComparison.Ordinal);

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.XmlDecl(version, encoding, standalone, augs);
            }
        }

        // xmlDecl(String,String,String)
        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">The name of the root element.</param>
        /// <param name="publicId">
        /// The public identifier if an external DTD or null
        ///                    if the external DTD is specified using SYSTEM.
        /// </param>
        /// <param name="systemId">
        /// The system identifier if an external DTD, null
        ///                    otherwise.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {

            // save root element state
            fSeenDoctypeDecl = true;
            fRootElement.SetValues(null, rootElement, rootElement, null);
            // find or create grammar:
            string eid = null;
            try {
                eid = XMLEntityManager.ExpandSystemId(systemId, fDocLocation.ExpandedSystemId, false);
            } catch (IOException) {
            }
            XMLDTDDescription grammarDesc = new XMLDTDDescription(publicId, systemId, fDocLocation.ExpandedSystemId, eid, rootElement);
            // The internal subset belongs to this document and takes precedence over
            // external declarations. A grammar keyed by external ID cannot represent it.
            bool hasInternalSubset = augs != null
                    && true.Equals(augs.GetItem(Constants.DTD_INTERNAL_SUBSET));
            fDTDGrammar = hasInternalSubset ? null : fGrammarBucket.GetGrammar(grammarDesc);
            if (!hasInternalSubset && fDTDGrammar == null) {
                // give grammar pool a chance...
                //
                // Do not bother checking the pool if no public or system identifier was provided.
                // Since so many different DTDs have roots in common, using only a root name as the
                // key may cause an unexpected grammar to be retrieved from the grammar pool. This scenario
                // would occur when an ExternalSubsetResolver has been queried and the
                // XMLInputSource returned contains an input stream but no external identifier.
                // This can never happen when the instance document specified a DOCTYPE. -- mrglavas
                if (fGrammarPool != null && (systemId != null || publicId != null)) {
                    fDTDGrammar = (DTDGrammar)fGrammarPool.RetrieveGrammar(grammarDesc);
                }
            }
            if(fDTDGrammar == null) {
                // we'll have to create it...
                if (!fBalanceSyntaxTrees) {
                    fDTDGrammar = new DTDGrammar(fSymbolTable, grammarDesc);
                }
                else {
                    fDTDGrammar = new BalancedDTDGrammar(fSymbolTable, grammarDesc);
                }
                fDTDGrammar.SetHasInternalSubset(hasInternalSubset);
            } else {
                // we've found a cached one;so let's make sure not to read
                // any external subset!
                fValidationManager.IsCachedDTD = true;
                if (fEntityManager != null) {
                    fEntityManager.SetEntityDecls(fDTDGrammar);
                }
            }
            fGrammarBucket.ActiveGrammar = fDTDGrammar;

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.DoctypeDecl(rootElement, publicId, systemId, augs);
            }
        }

        // doctypeDecl(String,String,String, Augmentations)
        /// <summary>The start of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            HandleStartElement(element, attributes, augs);
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.StartElement(element, attributes, augs);

            }
        }

        // startElement(QName,XMLAttributes)
        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            bool removed = HandleStartElement(element, attributes, augs);

            if (fDocumentHandler !=null) {
                fDocumentHandler.EmptyElement(element, attributes, augs);
            }
            if (!removed) {
                HandleEndElement(element, augs, true);
            }
        }

        // emptyElement(QName,XMLAttributes)
        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Characters(XMLString text, Augmentations augs)
        {

            bool callNextCharacters = true;

            // REVISIT: [Q] Is there a more efficient way of doing this?
            //          Perhaps if the scanner told us so we don't have to
            //          look at the characters again. -Ac
            bool allWhiteSpace = true;
            for (int i=text.offset; i< text.offset+text.length; i++) {
                if (!IsSpace(text.ch[i])) {
                    allWhiteSpace = false;
                    break;
                }
            }
            // call the ignoreableWhiteSpace callback
            // never call ignorableWhitespace if we are in cdata section
            if (fInElementContent && allWhiteSpace && !fInCDATASection) {
                if (fDocumentHandler != null) {
                    fDocumentHandler.IgnorableWhitespace(text, augs);
                    callNextCharacters = false;
                }
            }

            // validate
            if (fPerformValidation) {
                if (fInElementContent) {
                    if (fGrammarBucket.Standalone &&
                        fDTDGrammar.GetElementDeclIsExternal(fCurrentElementIndex)) {
                        if (allWhiteSpace) {
                            fErrorReporter.ReportError( XMLMessageFormatter.XML_DOMAIN,
                                                        "MSG_WHITE_SPACE_IN_ELEMENT_CONTENT_WHEN_STANDALONE",
                                                        null, XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                    if (!allWhiteSpace) {
                        CharDataInContent();
                    }

                    // For E15.2
                    if (augs != null && true.Equals(augs.GetItem(Constants.CHAR_REF_PROBABLE_WS))) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_CONTENT_INVALID_SPECIFIED",
                                                   new object[]{ fCurrentElement.rawname,
                                                       fDTDGrammar.GetContentSpecAsString(fElementDepth),
                                                       "character reference"},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                    }
                }

                if (fCurrentContentSpecType == XMLElementDecl.TYPE_EMPTY) {
                    CharDataInContent();
                }
            }

            // call handlers
            if (callNextCharacters && fDocumentHandler != null) {
                fDocumentHandler.Characters(text, augs);
            }
        }

        // characters(XMLString)
        /// <summary>
        /// Ignorable whitespace. For this method to be called, the document
        /// source must have some way of determining that the text containing
        /// only whitespace characters should be considered ignorable. For
        /// example, the validator can determine if a length of whitespace
        /// characters in the document are ignorable based on the element
        /// content model.
        /// </summary>
        /// <param name="text">The ignorable whitespace.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.IgnorableWhitespace(text, augs);
            }
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndElement(QName element, Augmentations augs)
        {

            HandleEndElement(element,  augs, false);
        }

        // endElement(QName)
        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartCDATA(Augmentations augs)
        {

            if (fPerformValidation && fInElementContent) {
                CharDataInContent();
            }
            fInCDATASection = true;
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.StartCDATA(augs);
            }
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndCDATA(Augmentations augs)
        {

            fInCDATASection = false;
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.EndCDATA(augs);
            }
        }

        // endCDATA()
        /// <summary>The end of the document.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDocument(Augmentations augs)
        {

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.EndDocument(augs);
            }
        }

        // endDocument()
        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {
            // fixes E15.1
            if (fPerformValidation && fElementDepth >= 0 && fDTDGrammar != null) {
                fDTDGrammar.GetElementDecl(fCurrentElementIndex, fTempElementDecl);
                if (fTempElementDecl.type == XMLElementDecl.TYPE_EMPTY) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_CONTENT_INVALID_SPECIFIED",
                                                   new object[]{ fCurrentElement.rawname,
                                                                 "EMPTY",
                                                                 "comment"},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                }
            }
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.Comment(text, augs);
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

            // fixes E15.1
            if (fPerformValidation && fElementDepth >= 0 && fDTDGrammar != null) {
                fDTDGrammar.GetElementDecl(fCurrentElementIndex, fTempElementDecl);
                if (fTempElementDecl.type == XMLElementDecl.TYPE_EMPTY) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_CONTENT_INVALID_SPECIFIED",
                                                   new object[]{ fCurrentElement.rawname,
                                                                 "EMPTY",
                                                                 "processing instruction"},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                }
            }
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.ProcessingInstruction(target, data, augs);
            }
        }

        // processingInstruction(String,XMLString)
        /// <summary>
        /// This method notifies the start of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the general entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/>.</exception>
        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
            if (fPerformValidation && fElementDepth >= 0 && fDTDGrammar != null) {
                fDTDGrammar.GetElementDecl(fCurrentElementIndex, fTempElementDecl);
                // fixes E15.1
                if (fTempElementDecl.type == XMLElementDecl.TYPE_EMPTY) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "MSG_CONTENT_INVALID_SPECIFIED",
                                               new object[]{ fCurrentElement.rawname,
                                                             "EMPTY", "ENTITY"},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }
                if (fGrammarBucket.Standalone) {
                    XMLDTDLoader.CheckStandaloneEntityRef(name, fDTDGrammar, fEntityDecl, fErrorReporter);
                }
            }
            if (fDocumentHandler != null) {
                fDocumentHandler.StartGeneralEntity(name, identifier, encoding, augs);
            }
        }

        /// <summary>
        /// This method notifies the end of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.EndGeneralEntity(name, augs);
            }
        }

        // endEntity(String)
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
            if (fDocumentHandler != null) {
                fDocumentHandler.TextDecl(version, encoding, augs);
            }
        }

        public bool HasGrammar()
        {

            return (fDTDGrammar != null);
        }

        public bool Validate()
        {
            // Do validation if all of the following are true:
            // 1. The JAXP Schema Language property is not XML Schema
            //    REVISIT: since only DTD and Schema are supported at this time,
            //             such checking is sufficient. but if more schema types
            //             are introduced in the future, we'll need to change it
            //             to something like
            //             (fSchemaType == null || fSchemaType == NS_XML_DTD)
            // 2. One of the following is true (validation features)
            // 2.1 Dynamic validation is off, and validation is on
            // 2.2 Dynamic validation is on, and DOCTYPE was seen
            // 3 Xerces schema validation feature is off, or DOCTYPE was seen.
            return (fSchemaType != Constants.NS_XMLSCHEMA) &&
                   (!fDynamicValidation && fValidation ||
                    fDynamicValidation && fSeenDoctypeDecl) &&
                   (fDTDValidation || fSeenDoctypeDecl);
        }

        //REVISIT:we can convert into functions.. adding default attribute values.. and one validating.
        /// <summary>Add default attributes and validate.</summary>
        protected internal virtual void AddDTDDefaultAttrsAndValidate(QName elementName, int elementIndex, XMLAttributes attributes)
        {

            // is there anything to do?
            if (elementIndex == -1 || fDTDGrammar == null) {
                return;
            }

            //
            // Check after all specified attrs are scanned
            // (1) report error for REQUIRED attrs that are missing (V_TAGc)
            // (2) add default attrs (FIXED and NOT_FIXED)
            //
            int attlistIndex = fDTDGrammar.GetFirstAttributeDeclIndex(elementIndex);

            while (attlistIndex != -1) {

                fDTDGrammar.GetAttributeDecl(attlistIndex, fTempAttDecl);

                if (DEBUG_ATTRIBUTES) {
                    if (fTempAttDecl != null) {
                        XMLElementDecl elementDecl = new XMLElementDecl();
                        fDTDGrammar.GetElementDecl(elementIndex, elementDecl);
                        Console.Out.WriteLine("element: "+(elementDecl.name.localpart));
                        Console.Out.WriteLine("attlistIndex " + attlistIndex + "\n"+
                                           "attName : '"+(fTempAttDecl.name.localpart) + "'\n"
                                           + "attType : "+fTempAttDecl.simpleType.type + "\n"
                                           + "attDefaultType : "+fTempAttDecl.simpleType.defaultType + "\n"
                                           + "attDefaultValue : '"+fTempAttDecl.simpleType.defaultValue + "'\n"
                                           + attributes.Length +"\n"
                                          );
                    }
                }
                string attPrefix = fTempAttDecl.name.prefix;
                string attLocalpart = fTempAttDecl.name.localpart;
                string attRawName = fTempAttDecl.name.rawname;
                string attType = GetAttributeTypeName(fTempAttDecl);
                int attDefaultType =fTempAttDecl.simpleType.defaultType;
                string attValue = null;

                if (fTempAttDecl.simpleType.defaultValue != null) {
                    attValue = fTempAttDecl.simpleType.defaultValue;
                }

                bool specified = false;
                bool required = attDefaultType == XMLSimpleType.DEFAULT_TYPE_REQUIRED;
                bool cdata = attType == XMLSymbols.fCDATASymbol;

                if (!cdata || required || attValue != null) {
                    int attrCount1 = attributes.Length;
                    for (int i = 0; i < attrCount1; i++) {
                        if (attributes.GetQName(i) == attRawName) {
                            specified = true;
                            break;
                        }
                    }
                }

                if (!specified) {
                    if (required) {
                        if (fPerformValidation) {
                            object[] args = {elementName.localpart, attRawName};
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       "MSG_REQUIRED_ATTRIBUTE_NOT_SPECIFIED", args,
                                                       XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                    else if (attValue != null) {
                        if (fPerformValidation && fGrammarBucket.Standalone) {
                            if (fDTDGrammar.GetAttributeDeclIsExternal(attlistIndex)) {

                                object[] args = { elementName.localpart, attRawName};
                                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                           "MSG_DEFAULTED_ATTRIBUTE_NOT_SPECIFIED", args,
                                                           XMLErrorReporter.SEVERITY_ERROR);
                            }
                        }

                        // add namespace information
                        if (fNamespaces) {
                            int index = attRawName.IndexOf(':');
                            if (index != -1) {
                                attPrefix = attRawName.Substring(0, index);
                                attPrefix = fSymbolTable.AddSymbol(attPrefix);
                                attLocalpart = attRawName.Substring(index + 1);
                                attLocalpart = fSymbolTable.AddSymbol(attLocalpart);
                            }
                        }

                        // add attribute
                        fTempQName.SetValues(attPrefix, attLocalpart, attRawName, fTempAttDecl.name.uri);
                        int newAttr = attributes.AddAttribute(fTempQName, attType, attValue);
                    }
                }
                // get next att decl in the Grammar for this element
                attlistIndex = fDTDGrammar.GetNextAttributeDeclIndex(attlistIndex);
            }

            // now iterate through the expanded attributes for
            // 1. if every attribute seen is declared in the DTD
            // 2. check if the VC: default_fixed holds
            // 3. validate every attribute.
            int attrCount = attributes.Length;
            for (int i = 0; i < attrCount; i++) {
                string attrRawName = attributes.GetQName(i);
                bool declared = false;
                if (fPerformValidation) {
                    if (fGrammarBucket.Standalone) {
                        // check VC: Standalone Document Declaration, entities
                        // references appear in the document.
                        // REVISIT: this can be combined to a single check in
                        // startEntity if we add one more argument in
                        // startEnity, inAttrValue
                        string nonNormalizedValue = attributes.GetNonNormalizedValue(i);
                        if (nonNormalizedValue != null) {
                            string entityName = GetExternalEntityRefInAttrValue(nonNormalizedValue);
                            if (entityName != null) {
                                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                           "MSG_REFERENCE_TO_EXTERNALLY_DECLARED_ENTITY_WHEN_STANDALONE",
                                                           new object[]{entityName},
                                                           XMLErrorReporter.SEVERITY_ERROR);
                            }
                        }
                    }
                }
                int attDefIndex = -1;
                int position =
                fDTDGrammar.GetFirstAttributeDeclIndex(elementIndex);
                while (position != -1) {
                    fDTDGrammar.GetAttributeDecl(position, fTempAttDecl);
                    if (fTempAttDecl.name.rawname == attrRawName) {
                        // found the match att decl,
                        attDefIndex = position;
                        declared = true;
                        break;
                    }
                    position = fDTDGrammar.GetNextAttributeDeclIndex(position);
                }
                if (!declared) {
                    if (fPerformValidation) {
                        // REVISIT - cache the elem/attr tuple so that we only
                        // give this error once for each unique occurrence
                        object[] args = { elementName.rawname, attrRawName};

                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_ATTRIBUTE_NOT_DECLARED",
                                                   args,XMLErrorReporter.SEVERITY_ERROR);
                    }
                    continue;
                }
                // attribute is declared

                // fTempAttDecl should have the right value set now, so
                // the following is not needed
                // fGrammar.getAttributeDecl(attDefIndex,fTempAttDecl);

                string type = GetAttributeTypeName(fTempAttDecl);
                attributes.SetType(i, type);
                attributes.GetAugmentations(i).PutItem(Constants.ATTRIBUTE_DECLARED, true);

                bool changedByNormalization = false;
                string oldValue = attributes.GetValue(i);
                string attrValue = oldValue;
                if (attributes.IsSpecified(i) && type != XMLSymbols.fCDATASymbol) {
                    changedByNormalization = NormalizeAttrValue(attributes, i);
                    attrValue = attributes.GetValue(i);
                    if (fPerformValidation && fGrammarBucket.Standalone
                        && changedByNormalization
                        && fDTDGrammar.GetAttributeDeclIsExternal(position)
                       ) {
                        // check VC: Standalone Document Declaration
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_ATTVALUE_CHANGED_DURING_NORMALIZATION_WHEN_STANDALONE",
                                                   new object[]{attrRawName, oldValue, attrValue},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                    }
                }
                if (!fPerformValidation) {
                    continue;
                }
                if (fTempAttDecl.simpleType.defaultType ==
                    XMLSimpleType.DEFAULT_TYPE_FIXED) {
                    string defaultValue = fTempAttDecl.simpleType.defaultValue;

                    if (!attrValue.Equals(defaultValue, StringComparison.Ordinal)) {
                        object[] args = {elementName.localpart,
                            attrRawName,
                            attrValue,
                            defaultValue};
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_FIXED_ATTVALUE_INVALID",
                                                   args, XMLErrorReporter.SEVERITY_ERROR);
                    }
                }

                if (fTempAttDecl.simpleType.type == XMLSimpleType.TYPE_ENTITY ||
                    fTempAttDecl.simpleType.type == XMLSimpleType.TYPE_ENUMERATION ||
                    fTempAttDecl.simpleType.type == XMLSimpleType.TYPE_ID ||
                    fTempAttDecl.simpleType.type == XMLSimpleType.TYPE_IDREF ||
                    fTempAttDecl.simpleType.type == XMLSimpleType.TYPE_NMTOKEN ||
                    fTempAttDecl.simpleType.type == XMLSimpleType.TYPE_NOTATION
                   ) {
                    ValidateDTDattribute(elementName, attrValue, fTempAttDecl);
                }
            } // for all attributes
        }

        // addDTDDefaultAttrsAndValidate(int,XMLAttrList)
        /// <summary>Checks entities in attribute values for standalone VC.</summary>
        protected internal virtual string GetExternalEntityRefInAttrValue(string nonNormalizedValue)
        {
            int valLength = nonNormalizedValue.Length;
            int ampIndex = nonNormalizedValue.IndexOf('&');
            while (ampIndex != -1) {
                if (ampIndex + 1 < valLength &&
                    nonNormalizedValue[ampIndex+1] != '#') {
                    int semicolonIndex = nonNormalizedValue.JavaIndexOf(';', ampIndex+1);
                    string entityName = nonNormalizedValue.Substring(ampIndex+1, semicolonIndex - (ampIndex+1));
                    entityName = fSymbolTable.AddSymbol(entityName);
                    int entIndex = fDTDGrammar.GetEntityDeclIndex(entityName);
                    if (entIndex > -1) {
                        fDTDGrammar.GetEntityDecl(entIndex, fEntityDecl);
                        if (fEntityDecl.inExternal ||
                            (entityName = GetExternalEntityRefInAttrValue(fEntityDecl.value)) != null) {
                            return entityName;
                        }
                    }
                }
                ampIndex = nonNormalizedValue.JavaIndexOf('&', ampIndex+1);
            }
            return null;
        }

        // isExternalEntityRefInAttrValue(String):String
        /// <summary>Validate attributes in DTD fashion.</summary>
        protected internal virtual void ValidateDTDattribute(QName element, string attValue, XMLAttributeDecl attributeDecl)
        {

            switch (attributeDecl.simpleType.type) {
            case XMLSimpleType.TYPE_ENTITY: {
                    // NOTE: Save this information because invalidStandaloneAttDef
                    bool isAlistAttribute = attributeDecl.simpleType.list;

                    try {
                        if (isAlistAttribute) {
                            fValENTITIES.Validate(attValue, fValidationState);
                        }
                        else {
                            fValENTITY.Validate(attValue, fValidationState);
                        }
                    }
                    catch (InvalidDatatypeValueException ex) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   ex.Key,
                                                   ex.Args,
                                                   XMLErrorReporter.SEVERITY_ERROR );

                    }
                    break;
                }

            case XMLSimpleType.TYPE_NOTATION:
            case XMLSimpleType.TYPE_ENUMERATION: {
                    bool found = false;
                    string [] enumVals = attributeDecl.simpleType.enumeration;
                    if (enumVals == null) {
                        found = false;
                    }
                    else
                        for (int i = 0; i < enumVals.Length; i++) {
                            if (attValue == enumVals[i] || attValue.Equals(enumVals[i], StringComparison.Ordinal)) {
                                found = true;
                                break;
                            }
                        }

                    if (!found) {
                        StringBuilder enumValueString = new StringBuilder();
                        if (enumVals != null)
                            for (int i = 0; i < enumVals.Length; i++) {
                                enumValueString.Append(enumVals[i]+" ");
                            }
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   "MSG_ATTRIBUTE_VALUE_NOT_IN_LIST",
                                                   new object[]{attributeDecl.name.rawname, attValue, enumValueString},
                                                   XMLErrorReporter.SEVERITY_ERROR);
                    }
                    break;
                }

            case XMLSimpleType.TYPE_ID: {
                    try {
                        fValID.Validate(attValue, fValidationState);
                    }
                    catch (InvalidDatatypeValueException ex) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                   ex.Key,
                                                   ex.Args,
                                                   XMLErrorReporter.SEVERITY_ERROR );
                    }
                    break;
                }

            case XMLSimpleType.TYPE_IDREF: {
                    bool isAlistAttribute = attributeDecl.simpleType.list;//Caveat - Save this information because invalidStandaloneAttDef

                    try {
                        if (isAlistAttribute) {
                            fValIDRefs.Validate(attValue, fValidationState);
                        }
                        else {
                            fValIDRef.Validate(attValue, fValidationState);
                        }
                    }
                    catch (InvalidDatatypeValueException ex) {
                        if (isAlistAttribute) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       "IDREFSInvalid",
                                                       new object[]{attValue},
                                                       XMLErrorReporter.SEVERITY_ERROR );
                        }
                        else {
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       ex.Key,
                                                       ex.Args,
                                                       XMLErrorReporter.SEVERITY_ERROR );
                        }

                    }
                    break;
                }

            case XMLSimpleType.TYPE_NMTOKEN: {
                    bool isAlistAttribute = attributeDecl.simpleType.list;//Caveat - Save this information because invalidStandaloneAttDef
                    //changes fTempAttDef
                    try {
                        if (isAlistAttribute) {
                            fValNMTOKENS.Validate(attValue, fValidationState);
                        }
                        else {
                            fValNMTOKEN.Validate(attValue, fValidationState);
                        }
                    }
                    catch (InvalidDatatypeValueException) {
                        if (isAlistAttribute) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       "NMTOKENSInvalid",
                                                       new object[] { attValue},
                                                       XMLErrorReporter.SEVERITY_ERROR);
                        }
                        else {
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       "NMTOKENInvalid",
                                                       new object[] { attValue},
                                                       XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                    break;
                }

            } // switch
        }

        // validateDTDattribute(QName,String,XMLAttributeDecl)
        /// <summary>Returns true if invalid standalone attribute definition.</summary>
        protected internal virtual bool InvalidStandaloneAttDef(QName element, QName attribute)
        {
             // REVISIT: This obviously needs to be fixed! -Ac
             bool state = true;
             /*
            if (fStandaloneReader == -1) {
               return false;
            }
            // we are normalizing a default att value...  this ok?
            if (element.rawname == -1) {
               return false;
            }
            return getAttDefIsExternal(element, attribute);
            */
             return state;
        }

        //
        // Private methods
        //
        /// <summary>
        /// Normalize the attribute value of a non CDATA attributes collapsing
        /// sequences of space characters (x20)
        /// </summary>
        /// <param name="attributes">The list of attributes</param>
        /// <param name="index">The index of the attribute to normalize</param>
        private bool NormalizeAttrValue(XMLAttributes attributes, int index)
        {
            // vars
            bool leadingSpace = true;
            bool spaceStart = false;
            bool readingNonSpace = false;
            int count = 0;
            string attrValue = attributes.GetValue(index);
            char[] attValue = new char[attrValue.Length];

            fBuffer.Length = 0;
            attrValue.GetChars(0, attrValue.Length, attValue, 0);
            for (int i = 0; i < attValue.Length; i++) {

                if (attValue[i] == ' ') {

                    // now the tricky part
                    if (readingNonSpace) {
                        spaceStart = true;
                        readingNonSpace = false;
                    }

                    if (spaceStart && !leadingSpace) {
                        spaceStart = false;
                        fBuffer.Append(attValue[i]);
                        count++;
                    }

                }
                else {
                    readingNonSpace = true;
                    spaceStart = false;
                    leadingSpace = false;
                    fBuffer.Append(attValue[i]);
                    count++;
                }
            }

            // check if the last appended character is a space.
            if (count > 0 && fBuffer[count-1] == ' ') {
                fBuffer.Length = count-1;
            }
            string newValue = fBuffer.ToString();
            attributes.SetValue(index, newValue);
            return ! attrValue.Equals(newValue, StringComparison.Ordinal);
        }

        /// <summary>Root element specified.</summary>
        private void RootElementSpecified(QName rootElement)
        {
            if (fPerformValidation) {
                string root1 = fRootElement.rawname;
                string root2 = rootElement.rawname;
                if (root1 == null || !root1.Equals(root2, StringComparison.Ordinal)) {
                    fErrorReporter.ReportError( XMLMessageFormatter.XML_DOMAIN,
                                                "RootElementTypeMustMatchDoctypedecl",
                                                new object[]{root1, root2},
                                                XMLErrorReporter.SEVERITY_ERROR);
                }
            }
        }

        // rootElementSpecified(QName)
        /// <summary>
        /// Check that the content of an element is valid.
        ///
        /// This is the method of primary concern to the validator. This method is called
        /// upon the scanner reaching the end tag of an element. At that time, the
        /// element's children must be structurally validated, so it calls this method.
        /// The index of the element being checked (in the decl pool), is provided as
        /// well as an array of element name indexes of the children. The validator must
        /// confirm that this element can have these children in this order.
        ///
        /// This can also be called to do 'what if' testing of content models just to see
        /// if they would be valid.
        ///
        /// Note that the element index is an index into the element decl pool, whereas
        /// the children indexes are name indexes, i.e. into the string pool.
        ///
        /// A value of -1 in the children array indicates a PCDATA node. All other
        /// indexes will be positive and represent child elements. The count can be
        /// zero, since some elements have the EMPTY content model and that must be
        /// confirmed.
        /// </summary>
        /// <param name="elementIndex">
        /// The index within the <c>ElementDeclPool</c> of this
        ///                     element.
        /// </param>
        /// <param name="childCount">The number of entries in the <c>children</c> array.</param>
        /// <param name="children">The children of this element.</param>
        /// <returns>
        /// The value -1 if fully valid, else the 0 based index of the child
        ///         that first failed. If the value returned is equal to the number
        ///         of children, then additional content is required to reach a valid
        ///         ending state.
        /// </returns>
        /// <exception cref="Exception">Thrown on error.</exception>
        private int CheckContent(int elementIndex, QName[] children, int childOffset, int childCount)
        {

            fDTDGrammar.GetElementDecl(elementIndex, fTempElementDecl);

            // Get the element name index from the element
            string elementType = fCurrentElement.rawname;

            // Get out the content spec for this element
            int contentType = fCurrentContentSpecType;


            //
            //  Deal with the possible types of content. We try to optimized here
            //  by dealing specially with content models that don't require the
            //  full DFA treatment.
            //
            if (contentType == XMLElementDecl.TYPE_EMPTY) {
                //
                //  If the child count is greater than zero, then this is
                //  an error right off the bat at index 0.
                //
                if (childCount != 0) {
                    return 0;
                }
            }
            else if (contentType == XMLElementDecl.TYPE_ANY) {
                //
                //  This one is open game so we don't pass any judgement on it
                //  at all. Its assumed to fine since it can hold anything.
                //
            }
            else if (contentType == XMLElementDecl.TYPE_MIXED ||
                     contentType == XMLElementDecl.TYPE_CHILDREN) {
                // Get the content model for this element, faulting it in if needed
                ContentModelValidator cmElem = null;
                cmElem = fTempElementDecl.contentModelValidator;
                int result = cmElem.Validate(children, childOffset, childCount);
                return result;
            }
            else if (contentType == -1) {
                //REVISIT
                /****
                reportRecoverableXMLError(XMLMessages.MSG_ELEMENT_NOT_DECLARED,
                                          XMLMessages.VC_ELEMENT_VALID,
                                          elementType);
                /****/
            }
            else if (contentType == XMLElementDecl.TYPE_SIMPLE) {

                //REVISIT
                // this should never be reached in the case of DTD validation.

            }
            else {
                //REVISIT
                /****
                fErrorReporter.reportError(fErrorReporter.getLocator(),
                                           ImplementationMessages.XERCES_IMPLEMENTATION_DOMAIN,
                                           ImplementationMessages.VAL_CST,
                                           0,
                                           null,
                                           XMLErrorReporter.ERRORTYPE_FATAL_ERROR);
                /****/
            }

            // We succeeded
            return -1;
        }

        // checkContent(int,int,QName[]):int
        /// <summary>Returns the content spec type for an element index.</summary>
        private int GetContentSpecType(int elementIndex)
        {

            int contentSpecType = -1;
            if (elementIndex > -1) {
                if (fDTDGrammar.GetElementDecl(elementIndex,fTempElementDecl)) {
                    contentSpecType = fTempElementDecl.type;
                }
            }
            return contentSpecType;
        }

        /// <summary>Character data in content.</summary>
        private void CharDataInContent()
        {

            if (DEBUG_ELEMENT_CHILDREN) {
                Console.Out.WriteLine("charDataInContent()");
            }
            if (fElementChildren.Length <= fElementChildrenLength) {
                QName[] newarray = new QName[fElementChildren.Length * 2];
                Array.Copy(fElementChildren, 0, newarray, 0, fElementChildren.Length);
                fElementChildren = newarray;
            }
            QName qname = fElementChildren[fElementChildrenLength];
            if (qname == null) {
                for (int i = fElementChildrenLength; i < fElementChildren.Length; i++) {
                    fElementChildren[i] = new QName();
                }
                qname = fElementChildren[fElementChildrenLength];
            }
            qname.Clear();
            fElementChildrenLength++;
        }

        // charDataInCount()
        /// <summary>convert attribute type from ints to strings</summary>
        private string GetAttributeTypeName(XMLAttributeDecl attrDecl)
        {

            switch (attrDecl.simpleType.type) {
            case XMLSimpleType.TYPE_ENTITY: {
                    return attrDecl.simpleType.list ? XMLSymbols.fENTITIESSymbol : XMLSymbols.fENTITYSymbol;
                }
            case XMLSimpleType.TYPE_ENUMERATION: {
                    StringBuilder buffer = new StringBuilder();
                    buffer.Append('(');
                    for (int i=0; i<attrDecl.simpleType.enumeration.Length ; i++) {
                        if (i > 0) {
                            buffer.Append('|');
                        }
                        buffer.Append(attrDecl.simpleType.enumeration[i]);
                    }
                    buffer.Append(')');
                    return fSymbolTable.AddSymbol(buffer.ToString());
                }
            case XMLSimpleType.TYPE_ID: {
                    return XMLSymbols.fIDSymbol;
                }
            case XMLSimpleType.TYPE_IDREF: {
                    return attrDecl.simpleType.list ? XMLSymbols.fIDREFSSymbol : XMLSymbols.fIDREFSymbol;
                }
            case XMLSimpleType.TYPE_NMTOKEN: {
                    return attrDecl.simpleType.list ? XMLSymbols.fNMTOKENSSymbol : XMLSymbols.fNMTOKENSymbol;
                }
            case XMLSimpleType.TYPE_NOTATION: {
                    return XMLSymbols.fNOTATIONSymbol;
                }
            }
            return XMLSymbols.fCDATASymbol;
        }

        // getAttributeTypeName(XMLAttributeDecl):String
        /// <summary>initialization</summary>
        protected internal virtual void Init()
        {

            // datatype validators
            if (fValidation || fDynamicValidation) {
                try {
                    //REVISIT: datatypeRegistry + initialization of datatype
                    //         why do we cast to ListDatatypeValidator?
                    fValID       = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fIDSymbol);
                    fValIDRef    = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fIDREFSymbol);
                    fValIDRefs   = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fIDREFSSymbol);
                    fValENTITY   = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fENTITYSymbol);
                    fValENTITIES = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fENTITIESSymbol);
                    fValNMTOKEN  = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fNMTOKENSymbol);
                    fValNMTOKENS = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fNMTOKENSSymbol);
                    fValNOTATION = fDatatypeValidatorFactory.GetBuiltInDV(XMLSymbols.fNOTATIONSymbol);

                }
                catch (Exception e) {
                    // should never happen
                    e.PrintStackTrace(Console.Error);
                }

            }
        }

        // init()
        /// <summary>ensure element stack capacity</summary>
        private void EnsureStackCapacity(int newElementDepth)
        {
            if (newElementDepth == fElementQNamePartsStack.Length) {

                QName[] newStackOfQueue = new QName[newElementDepth * 2];
                Array.Copy(this.fElementQNamePartsStack, 0, newStackOfQueue, 0, newElementDepth );
                fElementQNamePartsStack = newStackOfQueue;

                QName qname = fElementQNamePartsStack[newElementDepth];
                if (qname == null) {
                    for (int i = newElementDepth; i < fElementQNamePartsStack.Length; i++) {
                        fElementQNamePartsStack[i] = new QName();
                    }
                }

                int[] newStack = new int[newElementDepth * 2];
                Array.Copy(fElementIndexStack, 0, newStack, 0, newElementDepth);
                fElementIndexStack = newStack;

                newStack = new int[newElementDepth * 2];
                Array.Copy(fContentSpecTypeStack, 0, newStack, 0, newElementDepth);
                fContentSpecTypeStack = newStack;

            }
        }

        // ensureStackCapacity
        
        
        //
        // Protected methods
        //
        /// <summary>Handle element</summary>
        /// <returns>true if validator is removed from the pipeline</returns>
        protected internal virtual bool HandleStartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {


            // VC: Root Element Type
            // see if the root element's name matches the one in DoctypeDecl
            if (!fSeenRootElement) {
                // REVISIT: Here are current assumptions about validation features
                //          given that XMLSchema validator is in the pipeline
                //
                // http://xml.org/sax/features/validation = true
                // http://apache.org/xml/features/validation/schema = true
                //
                // [1] XML instance document only has reference to a DTD
                //  Outcome: report validation errors only against dtd.
                //
                // [2] XML instance document has only XML Schema grammars:
                //  Outcome: report validation errors only against schemas (no errors produced from DTD validator)
                //
                // [3] XML instance document has DTD and XML schemas:
                // [a] if schema language is not set outcome - validation errors reported against both grammars: DTD and schemas.
                // [b] if schema language is set to XML Schema - do not report validation errors
                //
                // if dynamic validation is on
                //            validate only against grammar we've found (depending on settings
                //            for schema feature)
                //
                //
                fPerformValidation = Validate();
                fSeenRootElement = true;
                fValidationManager.SetEntityState(fDTDGrammar);
                fValidationManager.IsGrammarFound = fSeenDoctypeDecl;
                RootElementSpecified(element);
            }
            if (fDTDGrammar == null) {

                if (!fPerformValidation) {
                    fCurrentElementIndex = -1;
                    fCurrentContentSpecType = -1;
                    fInElementContent = false;
                }
                if (fPerformValidation) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "MSG_GRAMMAR_NOT_FOUND",
                                               new object[]{ element.rawname},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }
                // modify pipeline
                if (fDocumentSource !=null ) {
                    fDocumentSource.DocumentHandler = fDocumentHandler;
                    if (fDocumentHandler != null)
                        fDocumentHandler.DocumentSource = fDocumentSource;
                    return true;
                }
            }
            else {
                //  resolve the element
                fCurrentElementIndex = fDTDGrammar.GetElementDeclIndex(element);
                //changed here.. new function for getContentSpecType
                fCurrentContentSpecType = fDTDGrammar.GetContentSpecType(fCurrentElementIndex);
                if (fCurrentContentSpecType == -1 && fPerformValidation) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "MSG_ELEMENT_NOT_DECLARED",
                                               new object[]{ element.rawname},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }

                //  0. insert default attributes
                //  1. normalize the attributes
                //  2. validate the attrivute list.
                // TO DO:
                //changed here.. also pass element name,
                AddDTDDefaultAttrsAndValidate(element, fCurrentElementIndex, attributes);
            }

            // set element content state
            fInElementContent = fCurrentContentSpecType == XMLElementDecl.TYPE_CHILDREN;

            // increment the element depth, add this element's
            // QName to its enclosing element 's children list
            fElementDepth++;
            if (fPerformValidation) {
                // push current length onto stack
                if (fElementChildrenOffsetStack.Length <= fElementDepth) {
                    int[] newarray= new int[fElementChildrenOffsetStack.Length * 2];
                    Array.Copy(fElementChildrenOffsetStack, 0, newarray, 0, fElementChildrenOffsetStack.Length);
                    fElementChildrenOffsetStack = newarray;
                }
                fElementChildrenOffsetStack[fElementDepth] = fElementChildrenLength;

                // add this element to children
                if (fElementChildren.Length <= fElementChildrenLength) {
                    QName[] newarray = new QName[fElementChildrenLength * 2];
                    Array.Copy(fElementChildren, 0, newarray, 0, fElementChildren.Length);
                    fElementChildren = newarray;
                }
                QName qname = fElementChildren[fElementChildrenLength];
                if (qname == null) {
                    for (int i = fElementChildrenLength; i < fElementChildren.Length; i++) {
                        fElementChildren[i] = new QName();
                    }
                    qname = fElementChildren[fElementChildrenLength];
                }
                qname.SetValues(element);
                fElementChildrenLength++;
            }

            // save current element information
            fCurrentElement.SetValues(element);
            EnsureStackCapacity(fElementDepth);
            fElementQNamePartsStack[fElementDepth].SetValues(fCurrentElement);
            fElementIndexStack[fElementDepth] = fCurrentElementIndex;
            fContentSpecTypeStack[fElementDepth] = fCurrentContentSpecType;
            StartNamespaceScope(element, attributes, augs);
            return false;
        }

        // handleStartElement(QName,XMLAttributes)
        protected internal virtual void StartNamespaceScope(QName element, XMLAttributes attributes, Augmentations augs)
        {
        }

        /// <summary>Handle end element.</summary>
        protected internal virtual void HandleEndElement(QName element, Augmentations augs, bool isEmpty)
        {

            // decrease element depth
            fElementDepth--;

            // validate
            if (fPerformValidation) {
                int elementIndex = fCurrentElementIndex;
                if (elementIndex != -1 && fCurrentContentSpecType != -1) {
                    QName[] children= fElementChildren;
                    int childrenOffset = fElementChildrenOffsetStack[fElementDepth + 1] + 1;
                    int childrenLength = fElementChildrenLength - childrenOffset;
                    int result = CheckContent(elementIndex,
                                              children, childrenOffset, childrenLength);

                    if (result != -1) {
                        fDTDGrammar.GetElementDecl(elementIndex, fTempElementDecl);
                        if (fTempElementDecl.type == XMLElementDecl.TYPE_EMPTY) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       "MSG_CONTENT_INVALID",
                                                       new object[]{ element.rawname, "EMPTY"},
                                                       XMLErrorReporter.SEVERITY_ERROR);
                        }
                        else {
                            string messageKey = result != childrenLength ?
                                                "MSG_CONTENT_INVALID" : "MSG_CONTENT_INCOMPLETE";
                            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                       messageKey,
                                                       new object[]{ element.rawname,
                                                           fDTDGrammar.GetContentSpecAsString(elementIndex)},
                                                       XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                }
                fElementChildrenLength = fElementChildrenOffsetStack[fElementDepth + 1] + 1;
            }

            EndNamespaceScope(fCurrentElement, augs, isEmpty);

            // now pop this element off the top of the element stack
            if (fElementDepth < -1) {
                throw new Exception("FWK008 Element stack underflow");
            }
            if (fElementDepth < 0) {
                fCurrentElement.Clear();
                fCurrentElementIndex = -1;
                fCurrentContentSpecType = -1;
                fInElementContent = false;

                // TO DO : fix this
                //
                // Check after document is fully parsed
                // (1) check that there was an element with a matching id for every
                //   IDREF and IDREFS attr (V_IDREF0)
                //
                if (fPerformValidation) {
                    Iterator invIdRefs = fValidationState.CheckIDRefID();
                    if (invIdRefs != null) {
                        while (invIdRefs.HasNext()) {
                            fErrorReporter.ReportError( XMLMessageFormatter.XML_DOMAIN,
                                    "MSG_ELEMENT_WITH_ID_REQUIRED",
                                    new object[]{invIdRefs.Next()},
                                    XMLErrorReporter.SEVERITY_ERROR );
                        }
                    }
                }
                return;
            }

            // If Namespace enable then localName != rawName
            fCurrentElement.SetValues(fElementQNamePartsStack[fElementDepth]);

            fCurrentElementIndex = fElementIndexStack[fElementDepth];
            fCurrentContentSpecType = fContentSpecTypeStack[fElementDepth];
            fInElementContent = (fCurrentContentSpecType == XMLElementDecl.TYPE_CHILDREN);
        }

        // handleEndElement(QName,boolean)
        protected internal virtual void EndNamespaceScope(QName element, Augmentations augs, bool isEmpty)
        {

            // call handlers
            if (fDocumentHandler != null && !isEmpty) {
                // NOTE: The binding of the element doesn't actually happen
                //       yet because the namespace binder does that. However,
                //       if it does it before this point, then the endPrefix-
                //       Mapping calls get made too soon! As long as the
                //       rawnames match, we know it'll have a good binding,
                //       so we can just use the current element. -Ac
                fDocumentHandler.EndElement(fCurrentElement, augs);
            }
        }

        // returns whether a character is space according to the
        // version of XML this validator supports.
        protected internal virtual bool IsSpace(int c)
        {
            return XMLChar.IsSpace(c);
        }

        // isSpace(int):  boolean
        public virtual bool CharacterData(string data, Augmentations augs)
        {
            Characters(new XMLString(data.ToCharArray(), 0, data.Length), augs);
            return true;
        }
    }
}
