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
// (org/apache/xerces/impl/xs/XMLSchemaValidator.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using LocationArray = LiquidTechnologies.Xerces.Impl.Xs.XMLSchemaLoader.LocationArray;
using MalformedURIException = LiquidTechnologies.Xerces.Util.URI.MalformedURIException;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// A class providing certain functionalities and has validation session data for the
    /// XML Schema validator. Important functionalities provided by this class are IDC constraint
    /// implementation, schema error handling routines and CTA/assertion interfaces with the
    /// XML Schema validator.
    /// </summary>
    public abstract class XMLSchemaValidator : XSElementDeclHelper, FieldActivator
    {
        protected internal XMLSchemaValidator()
        {
            fXSIErrorReporter = new XSIErrorReporter(this);
            fSubGroupHandler = new SubstitutionGroupHandler(this);
            fCMBuilder = new CMBuilder(nodeFactory);
            fSchemaLoader = new XMLSchemaLoader(
                            fXSIErrorReporter.fErrorReporter,
                            fGrammarBucket,
                            fSubGroupHandler,
                            fCMBuilder);
            fSubElementStack = new bool[INITIAL_STACK_SIZE];
            fNilStack = new bool[INITIAL_STACK_SIZE];
            fCMStateStack = new int[INITIAL_STACK_SIZE][];
            fStrictAssessStack = new bool[INITIAL_STACK_SIZE];
            fSawTextStack = new bool[INITIAL_STACK_SIZE];
            fStringContent = new bool[INITIAL_STACK_SIZE];
            fValueStoreCache = new ValueStoreCache(this);
                   // NO OP
        }

        //
        // Constants
        //
        protected internal static readonly bool DEBUG = false;

        // feature identifiers
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string SCHEMA_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>Feature identifier: schema full checking</summary>
        protected internal static readonly string SCHEMA_FULL_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_FULL_CHECKING;

        /// <summary>Feature identifier: dynamic validation.</summary>
        protected internal static readonly string DYNAMIC_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.DYNAMIC_VALIDATION_FEATURE;

        /// <summary>Feature identifier: expose schema normalized value</summary>
        protected internal static readonly string NORMALIZE_DATA = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_NORMALIZED_VALUE;

        /// <summary>Feature identifier: send element default value via characters()</summary>
        protected internal static readonly string SCHEMA_ELEMENT_DEFAULT = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_ELEMENT_DEFAULT;

        /// <summary>Feature identifier: augment PSVI</summary>
        protected internal static readonly string SCHEMA_AUGMENT_PSVI = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_AUGMENT_PSVI;

        /// <summary>Feature identifier: whether to recognize java encoding names</summary>
        protected internal static readonly string ALLOW_JAVA_ENCODINGS = Constants.XERCES_FEATURE_PREFIX + Constants.ALLOW_JAVA_ENCODINGS_FEATURE;

        /// <summary>Feature identifier: standard uri conformant feature.</summary>
        protected internal static readonly string STANDARD_URI_CONFORMANT_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.STANDARD_URI_CONFORMANT_FEATURE;

        /// <summary>Feature: generate synthetic annotations</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: validate annotations.</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.VALIDATE_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: honour all schemaLocations</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMALOCATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.HONOUR_ALL_SCHEMALOCATIONS_FEATURE;

        /// <summary>Feature identifier: use grammar pool only</summary>
        protected internal static readonly string USE_GRAMMAR_POOL_ONLY = Constants.XERCES_FEATURE_PREFIX + Constants.USE_GRAMMAR_POOL_ONLY_FEATURE;

        /// <summary>Feature identifier: whether to continue parsing a schema after a fatal error is encountered</summary>
        protected internal static readonly string CONTINUE_AFTER_FATAL_ERROR = Constants.XERCES_FEATURE_PREFIX + Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE;

        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        /// <summary>Feature identifier: namespace growth</summary>
        protected internal static readonly string NAMESPACE_GROWTH = Constants.XERCES_FEATURE_PREFIX + Constants.NAMESPACE_GROWTH_FEATURE;

        /// <summary>Feature identifier: tolerate duplicates</summary>
        protected internal static readonly string TOLERATE_DUPLICATES = Constants.XERCES_FEATURE_PREFIX + Constants.TOLERATE_DUPLICATES_FEATURE;

        /// <summary>Feature identifier: whether to ignore xsi:type attributes until a global element declaration is encountered</summary>
        protected internal static readonly string IGNORE_XSI_TYPE = Constants.XERCES_FEATURE_PREFIX + Constants.IGNORE_XSI_TYPE_FEATURE;

        /// <summary>Feature identifier: whether to ignore ID/IDREF errors</summary>
        protected internal static readonly string ID_IDREF_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ID_IDREF_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore unparsed entity errors</summary>
        protected internal static readonly string UNPARSED_ENTITY_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.UNPARSED_ENTITY_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore identity constraint errors</summary>
        protected internal static readonly string IDENTITY_CONSTRAINT_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.IDC_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to ignore type alternatives</summary>
        protected internal static readonly string TYPE_ALTERNATIVES_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.TYPE_ALTERNATIVES_CHEKING_FEATURE;

        /// <summary>Feature identifier: whether to allow full XPath 2.0 checking for CTA processing</summary>
        protected internal static readonly string CTA_FULL_XPATH_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.CTA_FULL_XPATH_CHECKING_FEATURE;

        /// <summary>Feature identifier: whether to allow comment and PI nodes to be visible during <assert> processing</summary>
        protected internal static readonly string ASSERT_COMMENT_PI_CHECKING = Constants.XERCES_FEATURE_PREFIX + Constants.ASSERT_COMMENT_PI_CHECKING_FEATURE;

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        public static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        public static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        public static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        public static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        protected internal static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: schema location.</summary>
        protected internal static readonly string SCHEMA_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_LOCATION;

        /// <summary>Property identifier: no namespace schema location.</summary>
        protected internal static readonly string SCHEMA_NONS_LOCATION = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_NONS_LOCATION;

        /// <summary>Property identifier: JAXP schema source.</summary>
        protected internal static readonly string JAXP_SCHEMA_SOURCE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE;

        /// <summary>Property identifier: JAXP schema language.</summary>
        protected internal static readonly string JAXP_SCHEMA_LANGUAGE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE;

        /// <summary>Property identifier: root type definition.</summary>
        protected internal static readonly string ROOT_TYPE_DEF = Constants.XERCES_PROPERTY_PREFIX + Constants.ROOT_TYPE_DEFINITION_PROPERTY;

        /// <summary>Property identifier: root element declaration.</summary>
        protected internal static readonly string ROOT_ELEMENT_DECL = Constants.XERCES_PROPERTY_PREFIX + Constants.ROOT_ELEMENT_DECLARATION_PROPERTY;

        /// <summary>Property identifier: Schema DV Factory</summary>
        protected internal static readonly string SCHEMA_DV_FACTORY = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_DV_FACTORY_PROPERTY;

        /// <summary>Property identifier: xml schema version.</summary>
        protected internal static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        /// <summary>Property identifier: datatype xml version.</summary>
        protected internal static readonly string DATATYPE_XML_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_XML_VERSION_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        protected internal static readonly string[] RECOGNIZED_FEATURES = {
            VALIDATION,
            SCHEMA_VALIDATION,
            DYNAMIC_VALIDATION,
            SCHEMA_FULL_CHECKING,
            ALLOW_JAVA_ENCODINGS,
            CONTINUE_AFTER_FATAL_ERROR,
            STANDARD_URI_CONFORMANT_FEATURE,
            GENERATE_SYNTHETIC_ANNOTATIONS,
            VALIDATE_ANNOTATIONS,
            HONOUR_ALL_SCHEMALOCATIONS,
            USE_GRAMMAR_POOL_ONLY,
            IGNORE_XSI_TYPE,
            ID_IDREF_CHECKING,
            IDENTITY_CONSTRAINT_CHECKING,
            UNPARSED_ENTITY_CHECKING,
            NAMESPACE_GROWTH,
            TOLERATE_DUPLICATES,
            TYPE_ALTERNATIVES_CHECKING,
            CTA_FULL_XPATH_CHECKING,
            ASSERT_COMMENT_PI_CHECKING
        };

        /// <summary>Feature defaults.</summary>
        protected internal static readonly bool?[] FEATURE_DEFAULTS = { null,
        // NOTE: The following defaults are nulled out on purpose.
        //       If they are set, then when the XML Schema validator
        //       is constructed dynamically, these values may override
        //       those set by the application. This goes against the
        //       whole purpose of XMLComponent#getFeatureDefault but
        //       it can't be helped in this case. -Ac
        // NOTE: Instead of adding default values here, add them (and
        //       the corresponding recognized features) to the objects
        //       that have an XMLSchemaValidator instance as a member,
        //       such as the parser configurations. -PM
        null, //Boolean.FALSE,
        null, //Boolean.FALSE,
        null, //Boolean.FALSE,
        null, //Boolean.FALSE,
        null, //Boolean.FALSE,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null
    };

        /// <summary>Recognized properties.</summary>
        protected internal static readonly string[] RECOGNIZED_PROPERTIES = {
            SYMBOL_TABLE,
            ERROR_REPORTER,
            ENTITY_RESOLVER,
            VALIDATION_MANAGER,
            SCHEMA_LOCATION,
            SCHEMA_NONS_LOCATION,
            JAXP_SCHEMA_SOURCE,
            JAXP_SCHEMA_LANGUAGE,
            ROOT_TYPE_DEF,
            ROOT_ELEMENT_DECL,
            SCHEMA_DV_FACTORY,
            XML_SCHEMA_VERSION,
            DATATYPE_XML_VERSION
        };

        /// <summary>Property defaults.</summary>
        protected internal static readonly object[] PROPERTY_DEFAULTS = { null, null, null, null, null, null, null, null, null, null, null, null, null};

        // this is the number of valuestores of each kind
        // we expect an element to have.  It's almost
        // never > 1; so leave it at that.
        protected internal const int ID_CONSTRAINT_NUM = 1;

        // xsi:* attribute declarations
        internal static readonly XSAttributeDecl XSI_TYPE = SchemaGrammar.SG_XSI.GetGlobalAttributeDecl(SchemaSymbols.XSI_TYPE);

        internal static readonly XSAttributeDecl XSI_NIL = SchemaGrammar.SG_XSI.GetGlobalAttributeDecl(SchemaSymbols.XSI_NIL);

        internal static readonly XSAttributeDecl XSI_SCHEMALOCATION = SchemaGrammar.SG_XSI.GetGlobalAttributeDecl(SchemaSymbols.XSI_SCHEMALOCATION);

        internal static readonly XSAttributeDecl XSI_NONAMESPACESCHEMALOCATION = SchemaGrammar.SG_XSI.GetGlobalAttributeDecl(SchemaSymbols.XSI_NONAMESPACESCHEMALOCATION);

        //
        protected internal static readonly Dictionary<string, LocationArray> EMPTY_TABLE = new();

        //
        // Data
        //
        /// <summary>current PSVI element info</summary>
        protected internal ElementPSVImpl fCurrentPSVI = new ElementPSVImpl();

        // since it is the responsibility of each component to an
        // Augmentations parameter if one is null, to save ourselves from
        // having to create this object continually, it is created here.
        // If it is not present in calls that we're passing on, we *must*
        // clear this before we introduce it into the pipeline.
        protected internal readonly AugmentationsImpl fAugmentations = new AugmentationsImpl();

        // this is included for the convenience of handleEndElement
        protected internal XMLString fDefaultValue;

        // Validation features
        protected internal bool fDynamicValidation = false;

        protected internal bool fSchemaDynamicValidation = false;

        protected internal bool fDoValidation = false;

        protected internal bool fFullChecking = false;

        protected internal bool fNormalizeData = true;

        protected internal bool fSchemaElementDefault = true;

        protected internal bool fAugPSVI = true;

        protected internal bool fIdConstraint = false;

        protected internal bool fUseGrammarPoolOnly = false;

        // Namespace growth feature
        protected internal bool fNamespaceGrowth = false;

        /// <summary>Schema type: None, DTD, Schema</summary>
        protected internal string fSchemaType = null;

        // to indicate whether we are in the scope of entity reference or CData
        protected internal bool fEntityRef = false;

        protected internal bool fInCDATA = false;

        // properties
        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>While parsing a document, keep the location of the document.</summary>
        protected internal XMLLocator fLocator;

        protected internal ArrayList fXSITypeErrors = new ArrayList(4);

        protected internal IDContext fIDContext = null;

        protected internal string fDatatypeXMLVersion = null;

        protected internal NamespaceContext fNamespaceContext = null;

        /// <summary>Error reporter.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly XSIErrorReporter fXSIErrorReporter;

        /// <summary>Entity resolver</summary>
        protected internal XMLEntityResolver fEntityResolver;

        // updated during reset
        protected internal ValidationManager fValidationManager = null;

        protected internal XSValidationState fValidationState = new XSValidationState();

        protected internal XMLGrammarPool fGrammarPool;

        // schema location property values
        protected internal string fExternalSchemas = null;

        protected internal string fExternalNoNamespaceSchema = null;

        //JAXP Schema Source property
        protected internal object fJaxpSchemaSource = null;

        /// <summary>Schema Grammar Description passed,  to give a chance to application to supply the Grammar</summary>
        protected internal readonly XSDDescription fXSDDescription = new XSDDescription();

        protected internal readonly Dictionary<string, LocationArray> fLocationPairs = new();

        protected internal readonly Hashtable fExpandedLocationPairs = new Hashtable();

        protected internal readonly ArrayList fUnparsedLocations = new ArrayList();

        /// <summary>XML Schema 1.1 Support</summary>
        internal short fSchemaVersion;

        /// <summary>XML Schema Constraints</summary>
        internal XSConstraints fXSConstraints;

        // handlers
        /// <summary>Document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        protected internal XMLDocumentSource fDocumentSource;

        // constants
        internal const int INITIAL_STACK_SIZE = 8;

        internal const int INC_STACK_SIZE = 8;

        //
        // Data
        //
        
        // Schema Normalization
        protected internal static readonly bool DEBUG_NORMALIZATION = false;

        // temporary empty string buffer.
        protected internal readonly XMLString fEmptyXMLStr = new XMLString(null, 0, -1);

        // temporary character buffer, and empty string buffer.
        protected internal const int BUFFER_SIZE = 20;

        protected internal readonly XMLString fNormalizedStr = new XMLString();

        protected internal bool fFirstChunk = true;

        // got first chunk in characters() (SAX)
        protected internal bool fTrailing = false;

        // Previous chunk had a trailing space
        protected internal short fWhiteSpace = -1;

        //whiteSpace: preserve/replace/collapse
        protected internal bool fUnionType = false;

        /// <summary>Schema grammar resolver.</summary>
        protected internal readonly XSGrammarBucket fGrammarBucket = new XSGrammarBucket();

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly SubstitutionGroupHandler fSubGroupHandler;

        // REVISIT: in new simple type design, make things in DVs static,
        //          so that we can QNameDV.getCompiledForm()
        //          using 1.0 xs:QName
        /// <summary>the DV usd to convert xsi:type to a QName</summary>
        protected internal readonly XSSimpleType fQNameDV = (XSSimpleType) SchemaGrammar.GetS4SGrammar(Constants.SCHEMA_VERSION_1_0).GetGlobalTypeDecl(SchemaSymbols.ATTVAL_QNAME);

        protected internal readonly CMNodeFactory nodeFactory = new CMNodeFactory();

        // REVISIT: create decl pool, and pass it to each traversers
        /// <summary>used to build content models</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly CMBuilder fCMBuilder;

        // Schema grammar loader
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly XMLSchemaLoader fSchemaLoader;

        // state
        
        
        // REVISIT: what do we store here? QName, XPATH, some ID? use rawname now.
        /// <summary>String representation of the validation root.</summary>
        protected internal string fValidationRoot;

        /// <summary>Skip validation: anything below this level should be skipped</summary>
        protected internal int fSkipValidationDepth;

        /// <summary>anything above this level has validation_attempted != full</summary>
        protected internal int fNFullValidationDepth;

        /// <summary>anything above this level has validation_attempted != none</summary>
        protected internal int fNNoneValidationDepth;

        /// <summary>Element depth: -2: validator not in pipeline; >= -1 current depth.</summary>
        protected internal int fElementDepth;

        /// <summary>Seen sub elements.</summary>
        protected internal bool fSubElement;

        /// <summary>Seen sub elements stack.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal bool[] fSubElementStack;

        /// <summary>Current element declaration.</summary>
        protected internal XSElementDecl fCurrentElemDecl;

        /// <summary>Element decl stack.</summary>
        protected internal XSElementDecl[] fElemDeclStack = new XSElementDecl[INITIAL_STACK_SIZE];

        /// <summary>nil value of the current element</summary>
        protected internal bool fNil;

        /// <summary>nil value stack</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal bool[] fNilStack;

        /// <summary>notation value of the current element</summary>
        protected internal XSNotationDecl fNotation;

        /// <summary>notation stack</summary>
        protected internal XSNotationDecl[] fNotationStack = new XSNotationDecl[INITIAL_STACK_SIZE];

        /// <summary>Current type.</summary>
        protected internal XSTypeDefinition fCurrentType;

        /// <summary>Failed assertions.</summary>
        protected internal ObjectList fFailedAssertions;

        /// <summary>Type Alternative augmentation information.</summary>
        protected internal XSTypeAlternative fTypeAlternative;

        /// <summary>type stack.</summary>
        protected internal XSTypeDefinition[] fTypeStack = new XSTypeDefinition[INITIAL_STACK_SIZE];

        /// <summary>Current content model.</summary>
        protected internal XSCMValidator fCurrentCM;

        /// <summary>Content model stack.</summary>
        protected internal XSCMValidator[] fCMStack = new XSCMValidator[INITIAL_STACK_SIZE];

        /// <summary>the current state of the current content model</summary>
        protected internal int[] fCurrCMState;

        /// <summary>stack to hold content model states</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal int[][] fCMStateStack;

        /// <summary>whether the curret element is strictly assessed</summary>
        protected internal bool fStrictAssess = true;

        /// <summary>strict assess stack</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal bool[] fStrictAssessStack;

        /// <summary>Temporary string buffers.</summary>
        protected internal readonly StringBuilder fBuffer = new StringBuilder();

        /// <summary>Whether need to append characters to fBuffer</summary>
        protected internal bool fAppendBuffer = true;

        /// <summary>Did we see any character data?</summary>
        protected internal bool fSawText = false;

        /// <summary>stack to record if we saw character data</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal bool[] fSawTextStack;

        /// <summary>Did we see non-whitespace character data?</summary>
        protected internal bool fSawCharacters = false;

        /// <summary>Stack to record if we saw character data outside of element content</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal bool[] fStringContent;

        /// <summary>temporary qname</summary>
        protected internal readonly QName fTempQName = new QName();

        /// <summary>value of the "root-type-definition" property.</summary>
        protected internal LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName fRootTypeQName = null;

        protected internal XSTypeDefinition fRootTypeDefinition = null;

        /// <summary>value of the "root-element-declaration" property.</summary>
        protected internal LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName fRootElementDeclQName = null;

        protected internal XSElementDecl fRootElementDeclaration = null;

        protected internal int fIgnoreXSITypeDepth;

        protected internal bool fIDCChecking;

        protected internal bool fTypeAlternativesChecking;

        protected internal bool fCommentsAndPIsForAssert;

        /// <summary>temporary validated info</summary>
        protected internal ValidatedInfo fValidatedInfo = new ValidatedInfo();

        // used to validate default/fixed values against xsi:type
        // only need to check facets, so we set extraChecking to false (in reset)
        protected internal ValidationState fState4XsiType = new ValidationState();

        // used to apply default/fixed values
        // only need to check id/idref/entity, so we set checkFacets to false
        protected internal ValidationState fState4ApplyDefault = new ValidationState();

        // identity constraint information
        /// <summary>
        /// Stack of active XPath matchers for identity constraints. All
        /// active XPath matchers are notified of startElement
        /// and endElement callbacks in order to perform their matches.
        ///
        /// For each element with identity constraints, the selector of
        /// each identity constraint is activated. When the selector matches
        /// its XPath, then all the fields of the identity constraint are
        /// activated.
        ///
        /// <strong>Note:</strong> Once the activation scope is left, the
        /// XPath matchers are automatically removed from the stack of
        /// active matchers and no longer receive callbacks.
        /// </summary>
        protected internal XPathMatcherStack fMatcherStack = new XPathMatcherStack();

        /// <summary>Cache of value stores for identity constraint fields.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal ValueStoreCache fValueStoreCache;

        // assertion validator subcomponent
        protected internal XSDAssertionValidator fAssertionValidator = null;

        // variable to track validity of element content for simpleType->union. if a member type of union in XSD namespace can
        // successfully validate an element instance value, we don't process assertions for such union types in downstream checks. i.e.,
        // an element instance known to be valid doesn't require assertion evaluations.
        internal bool fIsAssertProcessingNeededForSTUnionElem = true;

        // variable with similar semantics as fIsAssertProcessingNeededForSTUnionElem, but for attributes of an element instance (i.e.,
        // all attributes of one element instance).
        internal IList fIsAssertProcessingNeededForSTUnionAttrs = new ArrayList();

        // 'type alternative' validator subcomponent
        protected internal XSDTypeAlternativeValidator fTypeAlternativeValidator = null;

        // a Vector list storing inheritable attributes
        internal ArrayList fInheritableAttrList = new ArrayList();

        // a Stack storing inheritable attribute count for the elements
        protected internal IntStack fInhrAttrCountStack = new IntStack();

        // Implements XSElementDeclHelper interface
        public virtual XSElementDecl GetGlobalElementDecl(QName element)
        {
            SchemaGrammar sGrammar =
                FindSchemaGrammar(
                    XSDDescription.CONTEXT_ELEMENT,
                    element.uri,
                    null,
                    element,
                    null);
            if (sGrammar != null) {
                return sGrammar.GetGlobalElementDecl(element.localpart);
            }
            return null;
        }

        /// <summary>
        /// A wrapper of the standard error reporter. We'll store all schema errors
        /// in this wrapper object, so that we can get all errors (error codes) of
        /// a specific element. This is useful for PSVI.
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class XSIErrorReporter
        {
            private readonly XMLSchemaValidator outer;

            // the error reporter property
            internal XMLErrorReporter fErrorReporter;

            // store error codes; starting position of the errors for each element;
            // number of element (depth); and whether to record error
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal List<string> fErrors;

            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal int[] fContext;

            internal int fContextCount;

            internal XSIErrorReporter(XMLSchemaValidator outer)
            {
                this.outer = outer;
                fErrors = new();
                fContext = new int[INITIAL_STACK_SIZE];
            }

            // set the external error reporter, clear errors
            public void Reset(XMLErrorReporter errorReporter)
            {
                fErrorReporter = errorReporter;
                fErrors.Clear();
                fContextCount = 0;
            }

            // should be called when starting process an element or an attribute.
            // store the starting position for the current context
            public void PushContext()
            {
                if (!outer.fAugPSVI) {
                    return;
                }
                // resize array if necessary
                if (fContextCount == fContext.Length) {
                    int newSize = fContextCount + INC_STACK_SIZE;
                    int[] newArray = new int[newSize];
                    Array.Copy(fContext, 0, newArray, 0, fContextCount);
                    fContext = newArray;
                }

                fContext[fContextCount++] = fErrors.Count;
            }

            // should be called on endElement: get all errors of the current element
            public string[] PopContext()
            {
                if (!outer.fAugPSVI) {
                    return null;
                }
                // get starting position of the current element
                int contextPos = fContext[--fContextCount];
                // number of errors of the current element
                int size = fErrors.Count - contextPos;
                // if no errors, return null
                if (size == 0)
                    return null;
                // copy errors from the list to an string array
                string[] errors = new string[size];
                for (int i = 0; i < size; i++) {
                    errors[i] = (string) fErrors[contextPos + i];
                }
                // remove errors of the current element
                fErrors.SetSize(contextPos);
                return errors;
            }

            // should be called when an attribute is done: get all errors of
            // this attribute, but leave the errors to the containing element
            // also called after an element was strictly assessed.
            public string[] MergeContext()
            {
                if (!outer.fAugPSVI) {
                    return null;
                }
                // get starting position of the current element
                int contextPos = fContext[--fContextCount];
                // number of errors of the current element
                int size = fErrors.Count - contextPos;
                // if no errors, return null
                if (size == 0)
                    return null;
                // copy errors from the list to an string array
                string[] errors = new string[size];
                for (int i = 0; i < size; i++) {
                    errors[i] = (string) fErrors[contextPos + i];
                }
                // don't resize the vector: leave the errors for this attribute
                // to the containing element
                return errors;
            }

            public void ReportError(string domain, string key, object[] arguments, short severity)
            {
                string message = fErrorReporter.ReportError(domain, key, arguments, severity);
                if (outer.fAugPSVI) {
                    fErrors.Add(key);
                    fErrors.Add(message);
                }
            }

            // reportError(String,String,Object[],short)
            public void ReportError(XMLLocator location, string domain, string key, object[] arguments, short severity)
            {
                string message = fErrorReporter.ReportError(location, domain, key, arguments, severity);
                if (outer.fAugPSVI) {
                    fErrors.Add(key);
                    fErrors.Add(message);
                }
            }

            // reportError(XMLLocator,String,String,Object[],short)
        }

        //this is the function where logic of retrieving grammar is written , parser first tries to get the grammar from
        //the local pool, if not in local pool, it gives chance to application to be able to retrieve the grammar, then it
        //tries to parse the grammar using location hints from the give namespace.
        internal virtual SchemaGrammar FindSchemaGrammar(short contextType, string @namespace, QName enclosingElement, QName triggeringComponent, XMLAttributes attributes)
        {
            SchemaGrammar grammar = null;
            //get the grammar from local pool...
            grammar = fGrammarBucket.GetGrammar(@namespace);
            if (grammar == null) {
                fXSDDescription.Namespace = @namespace;
                if (fGrammarPool != null) {
                    grammar = (SchemaGrammar) fGrammarPool.RetrieveGrammar(fXSDDescription);
                    if (grammar != null) {
                        // put this grammar into the bucket, along with grammars
                        // imported by it (directly or indirectly)
                        if (!fGrammarBucket.PutGrammar(grammar, true, fNamespaceGrowth)) {
                            // REVISIT: a conflict between new grammar(s) and grammars
                            // in the bucket. What to do? A warning? An exception?
                            fXSIErrorReporter.fErrorReporter.ReportError(
                                XSMessageFormatter.SCHEMA_DOMAIN,
                                "GrammarConflict",
                                null,
                                XMLErrorReporter.SEVERITY_WARNING);
                            grammar = null;
                        }
                    }
                }
            }

            if (!fUseGrammarPoolOnly && (grammar == null ||
                (fNamespaceGrowth && !HasSchemaComponent(grammar, contextType, triggeringComponent)))) {
                fXSDDescription.Reset();
                fXSDDescription.fContextType = contextType;
                fXSDDescription.Namespace = @namespace;
                fXSDDescription.fEnclosedElementName = enclosingElement;
                fXSDDescription.fTriggeringComponent = triggeringComponent;
                fXSDDescription.fAttributes = attributes;
                if (fLocator != null) {
                    fXSDDescription.BaseSystemId = fLocator.ExpandedSystemId;
                }

                Dictionary<string, LocationArray> locationPairs = fLocationPairs;
                LocationArray locationArray = locationPairs.Get(@namespace == null ? XMLSymbols.EMPTY_STRING : @namespace);

                if (locationArray != null) {
                    string[] temp = locationArray.GetLocationArray();
                    if (temp.Length != 0) {
                        SetLocationHints(fXSDDescription, temp, grammar);
                    }
                }

                if (grammar == null || fXSDDescription.fLocationHints != null) {
                    bool toParseSchema = true;
                    if (grammar != null) {
                         // use location hints instead
                        locationPairs = EMPTY_TABLE;
                    }

                    // try to parse the grammar using location hints from that namespace..
                    try {
                        XMLInputSource xis =
                            XMLSchemaLoader.ResolveDocument(
                                fXSDDescription,
                                locationPairs,
                                fEntityResolver);
                        if (grammar != null && fNamespaceGrowth) {
                            try {
                                // if we are dealing with a different schema location, then include the new schema
                                // into the existing grammar
                                if (grammar.DocumentLocations.Contains(XMLEntityManager.ExpandSystemId(xis.SystemId, xis.BaseSystemId, false))) {
                                    toParseSchema = false;
                                }
                            }
                            catch (MalformedURIException) {
                            }
                        }
                        if (toParseSchema) {
                            grammar = fSchemaLoader.LoadSchema(fXSDDescription, xis, fLocationPairs);
                        }
                    }
                    catch (IOException ex) {
                        string [] locationHints = fXSDDescription.LocationHints;
                        fXSIErrorReporter.fErrorReporter.ReportError(
                            XSMessageFormatter.SCHEMA_DOMAIN,
                            "schema_reference.4",
                            new object[] { locationHints != null ? locationHints[0] : XMLSymbols.EMPTY_STRING },
                            XMLErrorReporter.SEVERITY_WARNING, ex);
                    }
                }
            }

            return grammar;
        }

        // findSchemaGrammar
        private bool HasSchemaComponent(SchemaGrammar grammar, short contextType, QName triggeringComponent)
        {
            if (grammar != null && triggeringComponent != null) {
                string localName = triggeringComponent.localpart;
                if (localName != null && localName.Length > 0) {
                    switch (contextType) {
                        case XSDDescription.CONTEXT_ELEMENT:
                            return grammar.GetElementDeclaration(localName) != null;
                        case XSDDescription.CONTEXT_ATTRIBUTE:
                            return grammar.GetAttributeDeclaration(localName) != null;
                        case XSDDescription.CONTEXT_XSITYPE:
                            return grammar.GetTypeDefinition(localName) != null;
                    }
                }
            }
            return false;
        }

        private void SetLocationHints(XSDDescription desc, string[] locations, SchemaGrammar grammar)
        {
            int length = locations.Length;
            if (grammar == null) {
                fXSDDescription.fLocationHints = new string[length];
                Array.Copy(locations, 0, fXSDDescription.fLocationHints, 0, length);
            }
            else {
                SetLocationHints(desc, locations, grammar.DocumentLocations);
            }
        }

        private void SetLocationHints(XSDDescription desc, string[] locations, StringList docLocations)
        {
            int length = locations.Length;
            string[] hints = new string[length];
            int counter = 0;

            for (int i=0; i<length; i++) {
                if (!docLocations.Contains(locations[i])) {
                    hints[counter++] = locations[i];
                }
            }

            if (counter > 0) {
                if (counter == length) {
                    fXSDDescription.fLocationHints = hints;
                }
                else {
                    fXSDDescription.fLocationHints = new string[counter];
                    Array.Copy(hints, 0, fXSDDescription.fLocationHints, 0, counter);
                }
            }
        }

        internal virtual void ReportSchemaError(string key, object[] arguments)
        {
            if (fDoValidation)
                fXSIErrorReporter.ReportError(
                    XSMessageFormatter.SCHEMA_DOMAIN,
                    key,
                    arguments,
                    XMLErrorReporter.SEVERITY_ERROR);
        }

        // xpath matcher information
        /// <summary>Stack of XPath matchers for identity constraints.</summary>
        protected internal class XPathMatcherStack
        {
            //
            // Data
            //
            /// <summary>Active matchers.</summary>
            protected internal XPathMatcher[] fMatchers = new XPathMatcher[4];

            /// <summary>Count of active matchers.</summary>
            protected internal int fMatchersCount;

            /// <summary>Offset stack for contexts.</summary>
            protected internal IntStack fContextStack = new IntStack();

            //
            // Constructors
            //
            public XPathMatcherStack()
            {
            }

            // <init>()
            
            //
            // Public methods
            //
            /// <summary>Resets the XPath matcher stack.</summary>
            public virtual void Clear()
            {
                for (int i = 0; i < fMatchersCount; i++) {
                    fMatchers[i] = null;
                }
                fMatchersCount = 0;
                fContextStack.Clear();
            }

            // clear()
            /// <summary>Returns the size of the stack.</summary>
            public virtual int Size()
            {
                return fContextStack.Size();
            }

            // size():int
            /// <summary>Returns the count of XPath matchers.</summary>
            public virtual int MatcherCount
            {
                get
                {
                    return fMatchersCount;
                }
            }

            // getMatcherCount():int
            /// <summary>Adds a matcher.</summary>
            public virtual void AddMatcher(XPathMatcher matcher)
            {
                EnsureMatcherCapacity();
                fMatchers[fMatchersCount++] = matcher;
            }

            // addMatcher(XPathMatcher)
            /// <summary>Returns the XPath matcher at the specified index.</summary>
            public virtual XPathMatcher GetMatcherAt(int index)
            {
                return fMatchers[index];
            }

            // getMatcherAt(index):XPathMatcher
            /// <summary>Pushes a new context onto the stack.</summary>
            public virtual void PushContext()
            {
                fContextStack.Push(fMatchersCount);
            }

            // pushContext()
            /// <summary>Pops a context off of the stack.</summary>
            public virtual void PopContext()
            {
                fMatchersCount = fContextStack.Pop();
            }

            // popContext()
            
            //
            // Private methods
            //
            /// <summary>Ensures the size of the matchers array.</summary>
            private void EnsureMatcherCapacity()
            {
                if (fMatchersCount == fMatchers.Length) {
                    XPathMatcher[] array = new XPathMatcher[fMatchers.Length * 2];
                    Array.Copy(fMatchers, 0, array, 0, fMatchers.Length);
                    fMatchers = array;
                }
            }

            // ensureMatcherCapacity()
        }

        // class XPathMatcherStack
        
        
        // the purpose of this class is to enable IdentityConstraint,int
        // pairs to be used easily as keys in Hashtables.
        protected internal sealed class LocalIDKey
        {
            public IdentityConstraint fId;

            public int fDepth;

            public LocalIDKey()
            {
            }

            public LocalIDKey(IdentityConstraint id, int depth)
            {
                fId = id;
                fDepth = depth;
            }

            // init(IdentityConstraint, int)
            
            // object method
            public override int GetHashCode()
            {
                return fId.JavaHashCode() + fDepth;
            }

            public override bool Equals(object localIDKey)
            {
                if (localIDKey is LocalIDKey) {
                    LocalIDKey lIDKey = (LocalIDKey) localIDKey;
                    return (lIDKey.fId == fId && lIDKey.fDepth == fDepth);
                }
                return false;
            }
        }

        // class LocalIDKey
        
        // value store implementations
        /// <summary>
        /// Value store implementation base class. There are specific subclasses
        /// for handling unique, key, and keyref.
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal abstract class ValueStoreBase : ValueStore
        {
            private readonly XMLSchemaValidator outer;

            //
            // Data
            //
            /// <summary>Identity constraint.</summary>
            protected internal IdentityConstraint fIdentityConstraint;

            protected internal int fFieldCount = 0;

            protected internal Field[] fFields = null;

            protected internal string fElementName;

            /// <summary>current data</summary>
            protected internal object[] fLocalValues = null;

            protected internal short[] fLocalValueTypes = null;

            protected internal ShortList[] fLocalItemValueTypes = null;

            /// <summary>Current data value count.</summary>
            protected internal int fValuesCount;

            protected internal bool fHasValue = false;

            /// <summary>global data</summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            public readonly ArrayList fValues;

            public ShortVector fValueTypes = null;

            public ArrayList fItemValueTypes = null;

            private bool fUseValueTypeVector = false;

            private int fValueTypesLength = 0;

            private short fValueType = 0;

            private bool fUseItemValueTypeVector = false;

            private int fItemValueTypesLength = 0;

            private ShortList fItemValueType = null;

            /// <summary>buffer for error messages</summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal readonly StringBuilder fTempBuffer;

            //
            // Constructors
            //
            /// <summary>Constructs a value store for the specified identity constraint.</summary>
            protected internal ValueStoreBase(XMLSchemaValidator outer, IdentityConstraint identityConstraint, string elementName)
            {
                this.outer = outer;
                fValues = new ArrayList();
                fTempBuffer = new StringBuilder();
                            fElementName = elementName;
                            fIdentityConstraint = identityConstraint;
                            fFieldCount = fIdentityConstraint.FieldCount;
                            fFields = new Field[fFieldCount];
                            fLocalValues = new object[fFieldCount];
                            fLocalValueTypes = new short[fFieldCount];
                            fLocalItemValueTypes = new ShortList[fFieldCount];
                            for (int i = 0; i < fFieldCount; i++) {
                                fFields[i] = fIdentityConstraint.GetFieldAt(i);
                            }
            }

            // <init>(IdentityConstraint)
            
            //
            // Public methods
            //
            
            // destroys this ValueStore; useful when, for instance, a
            // locally-scoped ID constraint is involved.
            public virtual void Clear()
            {
                fValuesCount = 0;
                fUseValueTypeVector = false;
                fValueTypesLength = 0;
                fValueType = 0;
                fUseItemValueTypeVector = false;
                fItemValueTypesLength = 0;
                fItemValueType = null;
                fValues.SetSize(0);
                if (fValueTypes != null) {
                    fValueTypes.Clear();
                }
                if (fItemValueTypes != null) {
                    fItemValueTypes.SetSize(0);
                }
            }

            // end clear():void
            
            // appends the contents of one ValueStore to those of us.
            public virtual void Append(ValueStoreBase newVal)
            {
                for (int i = 0; i < newVal.fValues.Count; i++) {
                    fValues.Add(newVal.fValues[i]);

                    // REVISIT:
                    AddValueType(newVal.GetValueTypeAt(i));
                    AddItemValueType(newVal.GetItemValueTypeAt(i));
                }
            }

            // append(ValueStoreBase)
            /// <summary>Start scope for value store.</summary>
            public virtual void StartValueScope()
            {
                fValuesCount = 0;
                for (int i = 0; i < fFieldCount; i++) {
                    fLocalValues[i] = null;
                    fLocalValueTypes[i] = 0;
                    fLocalItemValueTypes[i] = null;
                }
            }

            // startValueScope()
            /// <summary>Ends scope for value store.</summary>
            public virtual void EndValueScope()
            {

                if (fValuesCount == 0) {
                    if (fIdentityConstraint.Category == XSIDCDefinitionConstants.IC_KEY) {
                        string code = "AbsentKeyValue";
                        string cName = fIdentityConstraint.IdentityConstraintName;
                        outer.ReportSchemaError(code, new object[] { fElementName, cName });
                    }
                    return;
                }

                // Validation Rule: Identity-constraint Satisfied
                // 4.2 If the {identity-constraint category} is key, then all of the following must be true:
                // 4.2.1 The target node set and the qualified node set are equal, that is, every member of the
                // target node set is also a member of the qualified node set and vice versa.
                //
                // If the IDC is a key check whether we have all the fields.
                if (fValuesCount != fFieldCount) {
                    if (fIdentityConstraint.Category == XSIDCDefinitionConstants.IC_KEY) {
                        string code = "KeyNotEnoughValues";
                        UniqueOrKey key = (UniqueOrKey) fIdentityConstraint;
                        string cName = key.IdentityConstraintName;
                        outer.ReportSchemaError(code, new object[] { fElementName, cName });
                    }
                    return;
                }
            }

            // endValueScope()
            
            // This is needed to allow keyref's to look for matched keys
            // in the correct scope.  Unique and Key may also need to
            // override this method for purposes of their own.
            // This method is called whenever the DocumentFragment
            // of an ID Constraint goes out of scope.
            public virtual void EndDocumentFragment()
            {
            }

            // endDocumentFragment():void
            /// <summary>
            /// Signals the end of the document. This is where the specific
            /// instances of value stores can verify the integrity of the
            /// identity constraints.
            /// </summary>
            public virtual void EndDocument()
            {
            }

            // endDocument()
            
            //
            // ValueStore methods
            //
            
            /* reports an error if an element is matched
            * has nillable true and is matched by a key.
            */
            public virtual void ReportError(string key, object[] args)
            {
                outer.ReportSchemaError(key, args);
            }

            // reportError(String,Object[])
            /// <summary>Adds the specified value to the value store.</summary>
            /// <param name="field">
            /// The field associated to the value. This reference
            ///              is used to ensure that each field only adds a value
            ///              once within a selection scope.
            /// </param>
            /// <param name="mayMatch">a flag indiciating whether the field may be matched.</param>
            /// <param name="actualValue">The value to add.</param>
            /// <param name="valueType">Type of the value to add.</param>
            /// <param name="itemValueType">If the value is a list, a list of types for each of the values in the list.</param>
            public virtual void AddValue(Field field, bool mayMatch, object actualValue, short valueType, ShortList itemValueType)
            {
                int i;
                for (i = fFieldCount - 1; i > -1; i--) {
                    if (fFields[i] == field) {
                        break;
                    }
                }
                // do we even know this field?
                if (i == -1) {
                    string code = "UnknownField";
                    string cName = fIdentityConstraint.IdentityConstraintName;
                    outer.ReportSchemaError(code, new object[] { field.ToString(), fElementName, cName });
                    return;
                }
                if (!mayMatch) {
                    string code = "FieldMultipleMatch";
                    string cName = fIdentityConstraint.IdentityConstraintName;
                    outer.ReportSchemaError(code, new object[] { field.ToString(), cName });
                }
                else {
                    fValuesCount++;
                    fHasValue = true;
                }
                fLocalValues[i] = actualValue;
                fLocalValueTypes[i] = valueType;
                fLocalItemValueTypes[i] = itemValueType;
                if (fValuesCount == fFieldCount) {
                    CheckDuplicateValues();
                    // store values
                    for (i = 0; i < fFieldCount; i++) {
                        fValues.Add(fLocalValues[i]);
                        AddValueType(fLocalValueTypes[i]);
                        AddItemValueType(fLocalItemValueTypes[i]);
                    }
                }
            }

            /// <summary>
            /// Returns the name of the element which holds the identity constraint
            /// that is stored in this value store
            /// </summary>
            public virtual string ElementName
            {
                get
                {
                    return fElementName;
                }
                // <summary>
                // Sets the name of the element which holds the identity constraint
                // that is stored in this value store
                // </summary>
                set
                {
                    fElementName = value;
                }
            }

            // getElementName():String
            /// <summary>Returns true if this value store contains the locally scoped value stores</summary>
            public virtual bool Contains()
            {
                // REVISIT: we can improve performance by using hash codes, instead of
                // traversing global vector that could be quite large.
                int next = 0;
                int size = fValues.Count;
                for (int i = 0; i < size; i = next) {
                    next = i + fFieldCount;
                    for (int j = 0; j < fFieldCount; j++) {
                        object value1 = fLocalValues[j];
                        object value2 = fValues[i];
                        short valueType1 = fLocalValueTypes[j];
                        short valueType2 = GetValueTypeAt(i);
                        ShortList typeList1 = IsListType(valueType1) ? fLocalItemValueTypes[j] : null;
                        ShortList typeList2 = IsListType(valueType2) ? GetItemValueTypeAt(i) : null;

                        if (!EqualityHelper.IsEqual(value1, value2, valueType1, valueType2, typeList1, typeList2, outer.fSchemaVersion)) {
                            goto LOOP_continue;
                        }
                        i++;
                    }
                    // found it
                    return true;
                    LOOP_continue: ;
                }
                // didn't find it
                return false;
            }

            // contains():boolean
            /// <summary>
            /// Returns -1 if this value store contains the specified
            /// values, otherwise the index of the first field in the
            /// key sequence.
            /// </summary>
            public virtual int Contains(ValueStoreBase vsb)
            {

                ArrayList values = vsb.fValues;
                int size1 = values.Count;
                if (fFieldCount <= 1) {
                    for (int i = 0; i < size1; ++i) {
                        object value1 = values[i];
                        short valueType1 = vsb.GetValueTypeAt(i);
                        ShortList typeList1 = IsListType(valueType1) ? vsb.GetItemValueTypeAt(i) : null;
                        for (int j=0; j < fValues.Count; ++j) {
                            object value2 = fValues[j];
                            short valueType2 = GetValueTypeAt(j);
                            ShortList typeList2 = IsListType(valueType2) ? GetItemValueTypeAt(j) : null;
                            if (EqualityHelper.IsEqual(value1, value2, valueType1, valueType2, typeList1, typeList2, outer.fSchemaVersion)) {
                                goto LOOP_continue;
                            }
                        }
                        return i;
                        LOOP_continue: ;
                    }
                }
                /** Handle n-tuples. **/
                else {
                    int size2 = fValues.Count;
                    /** Iterate over each set of fields. **/
                    for (int i = 0; i < size1; i += fFieldCount) {
                        /** Check whether this set is contained in the value store. **/
                        for (int j = 0; j < size2; j += fFieldCount) {
                            for (int k = 0; k < fFieldCount; ++k) {
                                object value1 = values[i+k];
                                object value2 = fValues[j+k];
                                short valueType1 = vsb.GetValueTypeAt(i+k);
                                short valueType2 = GetValueTypeAt(j+k);
                                ShortList typeList1 = IsListType(valueType1) ? vsb.GetItemValueTypeAt(i+k) : null;
                                ShortList typeList2 = IsListType(valueType2) ? GetItemValueTypeAt(j+k) : null;

                                if (!EqualityHelper.IsEqual(value1, value2, valueType1, valueType2, typeList1, typeList2, outer.fSchemaVersion)) {
                                    goto INNER_continue;
                                }
                            }
                            goto OUTER_continue;
                            INNER_continue: ;
                        }
                        return i;
                        OUTER_continue: ;
                    }
                }
                return -1;
            }

            // contains(Vector):Object
            
            //
            // Protected methods
            //
            protected internal virtual void CheckDuplicateValues()
            {
                // no-op
            }

            // duplicateValue(Hashtable)
            /// <summary>Returns a string of the specified values.</summary>
            protected internal virtual string ToString(object[] values)
            {

                // no values
                int size = values.Length;
                if (size == 0) {
                    return "";
                }

                fTempBuffer.Length = 0;

                // construct value string
                for (int i = 0; i < size; i++) {
                    if (i > 0) {
                        fTempBuffer.Append(',');
                    }
                    fTempBuffer.Append(JavaString.ValueOf(values[i]));
                }
                return fTempBuffer.ToString();
            }

            // toString(Object[]):String
            /// <summary>Returns a string of the specified values.</summary>
            protected internal virtual string ToString(IList values, int start, int length)
            {

                // no values
                if (length == 0) {
                    return "";
                }

                // one value
                if (length == 1) {
                    return JavaString.ValueOf(values[start]);
                }

                // construct value string
                StringBuilder str = new StringBuilder();
                for (int i = 0; i < length; i++) {
                    if (i > 0) {
                        str.Append(',');
                    }
                    str.Append(JavaString.ValueOf(values[start + i]));
                }
                return str.ToString();
            }

            // toString(Vector,int,int):String
            
            //
            // Object methods
            //
            /// <summary>Returns a string representation of this object.</summary>
            public override string ToString()
            {
                string s = base.ToString();
                int index1 = s.LastIndexOf('$');
                if (index1 != -1) {
                    s = s.Substring(index1 + 1);
                }
                int index2 = s.LastIndexOf('.');
                if (index2 != -1) {
                    s = s.Substring(index2 + 1);
                }
                return s + '[' + fIdentityConstraint + ']';
            }

            // toString():String
            
            //
            // Private methods
            //
            private bool IsListType(short type)
            {
                return type == XSConstants.LIST_DT || type == XSConstants.LISTOFUNION_DT;
            }

            private void AddValueType(short type)
            {
                if (fUseValueTypeVector) {
                    fValueTypes.Add(type);
                }
                else if (fValueTypesLength++ == 0) {
                    fValueType = type;
                }
                else if (fValueType != type) {
                    fUseValueTypeVector = true;
                    if (fValueTypes == null) {
                        fValueTypes = new ShortVector(fValueTypesLength * 2);
                    }
                    for (int i = 1; i < fValueTypesLength; ++i) {
                        fValueTypes.Add(fValueType);
                    }
                    fValueTypes.Add(type);
                }
            }

            private short GetValueTypeAt(int index)
            {
                if (fUseValueTypeVector) {
                    return fValueTypes.ValueAt(index);
                }
                return fValueType;
            }

            private void AddItemValueType(ShortList itemValueType)
            {
                if (fUseItemValueTypeVector) {
                    fItemValueTypes.Add(itemValueType);
                }
                else if (fItemValueTypesLength++ == 0) {
                    fItemValueType = itemValueType;
                }
                else if (!(fItemValueType == itemValueType ||
                        (fItemValueType != null && fItemValueType.Equals(itemValueType)))) {
                    fUseItemValueTypeVector = true;
                    if (fItemValueTypes == null) {
                        fItemValueTypes = new ArrayList(fItemValueTypesLength * 2);
                    }
                    for (int i = 1; i < fItemValueTypesLength; ++i) {
                        fItemValueTypes.Add(fItemValueType);
                    }
                    fItemValueTypes.Add(itemValueType);
                }
            }

            private ShortList GetItemValueTypeAt(int index)
            {
                if (fUseItemValueTypeVector) {
                    return (ShortList) fItemValueTypes[index];
                }
                return fItemValueType;
            }
        }

        // class ValueStoreBase
        /// <summary>Key value store.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class KeyValueStore : ValueStoreBase
        {
            private readonly XMLSchemaValidator outer;

            // REVISIT: Implement a more efficient storage mechanism. -Ac
            
            //
            // Constructors
            //
            /// <summary>Constructs a key value store.</summary>
            public KeyValueStore(XMLSchemaValidator outer, UniqueOrKey key, string elementName) : base(outer, key, elementName)
            {
                this.outer = outer;
            }

            // <init>(Key)
            
            //
            // ValueStoreBase protected methods
            //
            /// <summary>Called when a duplicate value is added.</summary>
            protected internal override void CheckDuplicateValues()
            {
                if (Contains()) {
                    string code = "DuplicateKey";
                    string value = ToString(fLocalValues);
                    string cName = fIdentityConstraint.IdentityConstraintName;
                    outer.ReportSchemaError(code, new object[] { value, fElementName, cName });
                }
            }

            // duplicateValue(Hashtable)
        }

        // class KeyValueStore
        /// <summary>Key reference value store.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class KeyRefValueStore : ValueStoreBase
        {
            private readonly XMLSchemaValidator outer;

            //
            // Data
            //
            /// <summary>Key value store.</summary>
            protected internal ValueStoreBase fKeyValueStore;

            //
            // Constructors
            //
            /// <summary>Constructs a key value store.</summary>
            public KeyRefValueStore(XMLSchemaValidator outer, KeyRef keyRef, KeyValueStore keyValueStore, string elementName) : base(outer, keyRef, elementName)
            {
                this.outer = outer;

                fKeyValueStore = keyValueStore;
            }

            // <init>(KeyRef)
            
            //
            // ValueStoreBase methods
            //
            
            // end the value Scope; here's where we have to tie
            // up keyRef loose ends.
            public override void EndDocumentFragment()
            {

                // do all the necessary management...
                base.EndDocumentFragment();

                // verify references
                // get the key store corresponding (if it exists):
                fKeyValueStore =
                    (ValueStoreBase) outer.fValueStoreCache.fGlobalIDConstraintMap[((KeyRef) fIdentityConstraint).Key];

                if (fKeyValueStore == null) {
                    // report error
                    string code = "KeyRefOutOfScope";
                    string value = fIdentityConstraint.Name;
                    outer.ReportSchemaError(code, new object[] { value });
                    return;
                }
                int errorIndex = fKeyValueStore.Contains(this);
                if (errorIndex != -1) {
                    string code = "KeyNotFound";
                    string values = ToString(fValues, errorIndex, fFieldCount);
                    string name = fIdentityConstraint.Name;
                    outer.ReportSchemaError(code, new object[] { name, values, fElementName });
                }
            }

            // endDocumentFragment()
            /// <summary>End document.</summary>
            public override void EndDocument()
            {
                base.EndDocument();
            }

            // endDocument()
        }

        // class KeyRefValueStore
        
        // a utility method for Identity constraints
        private void ActivateSelectorFor(IdentityConstraint ic)
        {
            Selector selector = ic.Selector;
            FieldActivator activator = this;
            if (selector == null)
                return;
            XPathMatcher matcher = selector.CreateMatcher(activator, fElementDepth);
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                matcher.SetXPathDefaultNamespace(selector.XPathDefaultNamespace);
            }
            fMatcherStack.AddMatcher(matcher);
            matcher.StartDocumentFragment();
        }

        //
        // FieldActivator methods
        //
        /// <summary>
        /// Request to activate the specified field. This method returns the
        /// matcher for the field.
        /// </summary>
        /// <param name="field">The field to activate.</param>
        public virtual XPathMatcher ActivateField(Field field, int initialDepth)
        {
            ValueStore valueStore =
                fValueStoreCache.GetValueStoreFor(field.IdentityConstraint, initialDepth);
            XPathMatcher matcher = field.CreateMatcher(valueStore);
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                matcher.SetXPathDefaultNamespace(field.XPathDefaultNamespace);
            }
            fMatcherStack.AddMatcher(matcher);
            matcher.StartDocumentFragment();
            return matcher;
        }

        // activateField(Field):XPathMatcher
        /// <summary>
        /// Start the value scope for the specified identity constraint. This
        /// method is called when the selector matches in order to initialize
        /// the value store.
        /// </summary>
        /// <param name="identityConstraint">The identity constraint.</param>
        public virtual void StartValueScopeFor(IdentityConstraint identityConstraint, int initialDepth)
        {

            ValueStoreBase valueStore =
                fValueStoreCache.GetValueStoreFor(identityConstraint, initialDepth);
            valueStore.StartValueScope();
        }

        // startValueScopeFor(IdentityConstraint identityConstraint)
        /// <summary>Ends the value scope for the specified identity constraint.</summary>
        /// <param name="identityConstraint">The identity constraint.</param>
        public virtual void EndValueScopeFor(IdentityConstraint identityConstraint, int initialDepth)
        {

            ValueStoreBase valueStore =
                fValueStoreCache.GetValueStoreFor(identityConstraint, initialDepth);
            valueStore.EndValueScope();
        }

        // endValueScopeFor(IdentityConstraint)
        /// <summary>Unique value store.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class UniqueValueStore : ValueStoreBase
        {
            private readonly XMLSchemaValidator outer;

            //
            // Constructors
            //
            /// <summary>Constructs a unique value store.</summary>
            public UniqueValueStore(XMLSchemaValidator outer, UniqueOrKey unique, string elementName) : base(outer, unique, elementName)
            {
                this.outer = outer;
            }

            // <init>(Unique)
            
            //
            // ValueStoreBase protected methods
            //
            /// <summary>Called when a duplicate value is added.</summary>
            protected internal override void CheckDuplicateValues()
            {
                // is this value as a group duplicated?
                if (Contains()) {
                    string code = "DuplicateUnique";
                    string value = ToString(fLocalValues);
                    string cName = fIdentityConstraint.IdentityConstraintName;
                    outer.ReportSchemaError(code, new object[] { value, fElementName, cName });
                }
            }

            // duplicateValue(Hashtable)
        }

        // class UniqueValueStore
        
        // value store management
        /// <summary>
        /// Value store cache. This class is used to store the values for
        /// identity constraints.
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class ValueStoreCache
        {
            private readonly XMLSchemaValidator outer;

            //
            // Data
            //
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal readonly LocalIDKey fLocalId;

            // values stores
            /// <summary>stores all global Values stores.</summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            protected internal readonly ArrayList fValueStores;

            /// <summary>
            /// Values stores associated to specific identity constraints.
            /// This hashtable maps IdentityConstraints and
            /// the 0-based element on which their selectors first matched to
            /// a corresponding ValueStore.  This should take care
            /// of all cases, including where ID constraints with
            /// descendant-or-self axes occur on recursively-defined
            /// elements.
            /// </summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            protected internal readonly Hashtable fIdentityConstraint2ValueStoreMap;

            // sketch of algorithm:
            // - when a constraint is first encountered, its
            //   values are stored in the (local) fIdentityConstraint2ValueStoreMap;
            // - Once it is validated (i.e., when it goes out of scope),
            //   its values are merged into the fGlobalIDConstraintMap;
            // - as we encounter keyref's, we look at the global table to
            //    validate them.
            //
            // The fGlobalIDMapStack has the following structure:
            // - validation always occurs against the fGlobalIDConstraintMap
            // (which comprises all the "eligible" id constraints);
            // When an endElement is found, this Hashtable is merged with the one
            // below in the stack.
            // When a start tag is encountered, we create a new
            // fGlobalIDConstraintMap.
            // i.e., the top of the fGlobalIDMapStack always contains
            // the preceding siblings' eligible id constraints;
            // the fGlobalIDConstraintMap contains descendants+self.
            // keyrefs can only match descendants+self.
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            protected internal readonly JavaStack fGlobalMapStack;

            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            protected internal readonly Hashtable fGlobalIDConstraintMap;

            //
            // Constructors
            //
            /// <summary>Default constructor.</summary>
            public ValueStoreCache(XMLSchemaValidator outer)
            {
                this.outer = outer;
                fLocalId = new LocalIDKey();
                fValueStores = new ArrayList();
                fIdentityConstraint2ValueStoreMap = new Hashtable();
                fGlobalMapStack = new JavaStack();
                fGlobalIDConstraintMap = new Hashtable();
            }

            // <init>()
            
            //
            // Public methods
            //
            /// <summary>Resets the identity constraint cache.</summary>
            public virtual void StartDocument()
            {
                fValueStores.Clear();
                fIdentityConstraint2ValueStoreMap.Clear();
                fGlobalIDConstraintMap.Clear();
                fGlobalMapStack.Clear();
            }

            // startDocument()
            
            // startElement:  pushes the current fGlobalIDConstraintMap
            // onto fGlobalMapStack and clears fGlobalIDConstraint map.
            public virtual void StartElement()
            {
                // only clone the map when there are elements
                if (fGlobalIDConstraintMap.Count > 0)
                    fGlobalMapStack.Push(fGlobalIDConstraintMap.Clone());
                else
                    fGlobalMapStack.Push(null);
                fGlobalIDConstraintMap.Clear();
            }

            // startElement(void)
            /// <summary>
            /// endElement():  merges contents of fGlobalIDConstraintMap with the
            /// top of fGlobalMapStack into fGlobalIDConstraintMap.
            /// </summary>
            public virtual void EndElement()
            {
                if (fGlobalMapStack.JavaIsEmpty()) {
                    return; // must be an invalid doc!
                }
                Hashtable oldMap = (Hashtable) fGlobalMapStack.Pop();
                // return if there is no element
                if (oldMap == null) {
                    return;
                }

                Iterator entries = oldMap.ToIterator();
                while (entries.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) entries.Next();
                    IdentityConstraint id = (IdentityConstraint) entry.Key;
                    ValueStoreBase oldVal = (ValueStoreBase) entry.Value;
                    if (oldVal != null) {
                        ValueStoreBase currVal = (ValueStoreBase) fGlobalIDConstraintMap[id];
                        if (currVal == null) {
                            fGlobalIDConstraintMap[id] = oldVal;
                        }
                        else if (currVal != oldVal) {
                            currVal.Append(oldVal);
                        }
                    }
                }
            }

            // endElement()
            /// <summary>
            /// Initializes the value stores for the specified element
            /// declaration.
            /// </summary>
            public virtual void InitValueStoresFor(XSElementDecl eDecl, FieldActivator activator)
            {
                // initialize value stores for unique fields
                IdentityConstraint[] icArray = eDecl.fIDConstraints;
                int icCount = eDecl.fIDCPos;
                for (int i = 0; i < icCount; i++) {
                    switch (icArray[i].Category) {
                        case (XSIDCDefinitionConstants.IC_UNIQUE) :
                            // initialize value stores for unique fields
                            UniqueOrKey unique = (UniqueOrKey) icArray[i];
                            LocalIDKey toHash = new LocalIDKey(unique, outer.fElementDepth);
                            UniqueValueStore uniqueValueStore =
                                (UniqueValueStore) fIdentityConstraint2ValueStoreMap[toHash];
                            if (uniqueValueStore == null) {
                                uniqueValueStore = new UniqueValueStore(outer, unique, eDecl.Name);
                                fIdentityConstraint2ValueStoreMap[toHash] = uniqueValueStore;
                            } else {
                                uniqueValueStore.Clear();
                                uniqueValueStore.ElementName = eDecl.Name;
                            }
                            fValueStores.Add(uniqueValueStore);
                            outer.ActivateSelectorFor(icArray[i]);
                            break;
                        case (XSIDCDefinitionConstants.IC_KEY) :
                            // initialize value stores for key fields
                            UniqueOrKey key = (UniqueOrKey) icArray[i];
                            toHash = new LocalIDKey(key, outer.fElementDepth);
                            KeyValueStore keyValueStore =
                                (KeyValueStore) fIdentityConstraint2ValueStoreMap[toHash];
                            if (keyValueStore == null) {
                                keyValueStore = new KeyValueStore(outer, key, eDecl.Name);
                                fIdentityConstraint2ValueStoreMap[toHash] = keyValueStore;
                            } else {
                                keyValueStore.Clear();
                                keyValueStore.ElementName = eDecl.Name;
                            }
                            fValueStores.Add(keyValueStore);
                            outer.ActivateSelectorFor(icArray[i]);
                            break;
                        case (XSIDCDefinitionConstants.IC_KEYREF) :
                            // initialize value stores for keyRef fields
                            KeyRef keyRef = (KeyRef) icArray[i];
                            toHash = new LocalIDKey(keyRef, outer.fElementDepth);
                            KeyRefValueStore keyRefValueStore =
                                (KeyRefValueStore) fIdentityConstraint2ValueStoreMap[toHash];
                            if (keyRefValueStore == null) {
                                keyRefValueStore = new KeyRefValueStore(outer, keyRef, null, eDecl.Name);
                                fIdentityConstraint2ValueStoreMap[toHash] = keyRefValueStore;
                            } else {
                                keyRefValueStore.Clear();
                                keyRefValueStore.ElementName = eDecl.Name;
                            }
                            fValueStores.Add(keyRefValueStore);
                            outer.ActivateSelectorFor(icArray[i]);
                            break;
                    }
                }
            }

            // initValueStoresFor(XSElementDecl)
            /// <summary>Returns the value store associated to the specified IdentityConstraint.</summary>
            public virtual ValueStoreBase GetValueStoreFor(IdentityConstraint id, int initialDepth)
            {
                fLocalId.fDepth = initialDepth;
                fLocalId.fId = id;
                return (ValueStoreBase) fIdentityConstraint2ValueStoreMap[fLocalId];
            }

            // getValueStoreFor(IdentityConstraint, int):ValueStoreBase
            /// <summary>Returns the global value store associated to the specified IdentityConstraint.</summary>
            public virtual ValueStoreBase GetGlobalValueStoreFor(IdentityConstraint id)
            {
                return (ValueStoreBase) fGlobalIDConstraintMap[id];
            }

            // getValueStoreFor(IdentityConstraint):ValueStoreBase
            
            // This method takes the contents of the (local) ValueStore
            // associated with id and moves them into the global
            // hashtable, if id is a <unique> or a <key>.
            // If it's a <keyRef>, then we leave it for later.
            public virtual void Transplant(IdentityConstraint id, int initialDepth)
            {
                fLocalId.fDepth = initialDepth;
                fLocalId.fId = id;
                ValueStoreBase newVals =
                    (ValueStoreBase) fIdentityConstraint2ValueStoreMap[fLocalId];
                if (id.Category == XSIDCDefinitionConstants.IC_KEYREF)
                    return;
                ValueStoreBase currVals = (ValueStoreBase) fGlobalIDConstraintMap[id];
                if (currVals != null) {
                    currVals.Append(newVals);
                    fGlobalIDConstraintMap[id] = currVals;
                } else
                    fGlobalIDConstraintMap[id] = newVals;
            }

            // transplant(id)
            /// <summary>Check identity constraints.</summary>
            public virtual void EndDocument()
            {

                int count = fValueStores.Count;
                for (int i = 0; i < count; i++) {
                    ValueStoreBase valueStore = (ValueStoreBase) fValueStores[i];
                    valueStore.EndDocument();
                }
            }

            // endDocument()
            
            //
            // Object methods
            //
            /// <summary>Returns a string representation of this object.</summary>
            public override string ToString()
            {
                string s = base.ToString();
                int index1 = s.LastIndexOf('$');
                if (index1 != -1) {
                    return s.Substring(index1 + 1);
                }
                int index2 = s.LastIndexOf('.');
                if (index2 != -1) {
                    return s.Substring(index2 + 1);
                }
                return s;
            }

            // toString():String
        }

        // class ValueStoreCache
        /// <summary>A simple vector for <c>short</c>s.</summary>
        protected internal sealed class ShortVector
        {
            //
            // Data
            //
            /// <summary>Current length.</summary>
            private int fLength;

            /// <summary>Data.</summary>
            private short[] fData;

            //
            // Constructors
            //
            public ShortVector()
            {
            }

            public ShortVector(int initialCapacity)
            {
                fData = new short[initialCapacity];
            }

            //
            // Public methods
            //
            /// <summary>Returns the length of the vector.</summary>
            public int Length()
            {
                return fLength;
            }

            /// <summary>Adds the value to the vector.</summary>
            public void Add(short value)
            {
                EnsureCapacity(fLength + 1);
                fData[fLength++] = value;
            }

            /// <summary>Returns the short value at the specified position in the vector.</summary>
            public short ValueAt(int position)
            {
                return fData[position];
            }

            /// <summary>Clears the vector.</summary>
            public void Clear()
            {
                fLength = 0;
            }

            /// <summary>Returns whether the short is contained in the vector.</summary>
            public bool Contains(short value)
            {
                for (int i = 0; i < fLength; ++i) {
                    if (fData[i] == value) {
                        return true;
                    }
                }
                return false;
            }

            //
            // Private methods
            //
            /// <summary>Ensures capacity.</summary>
            private void EnsureCapacity(int size)
            {
                if (fData == null) {
                    fData = new short[8];
                }
                else if (fData.Length <= size) {
                    short[] newdata = new short[fData.Length * 2];
                    Array.Copy(fData, 0, newdata, 0, fData.Length);
                    fData = newdata;
                }
            }
        }

        // class ShortVector
        internal virtual XSDAssertionValidator AssertionValidator
        {
            get
            {
                return fAssertionValidator;
            }
        }

        internal virtual void SetIsAssertProcessingNeededForSTUnionElem(bool isAssertProcessingNeededForSTUnionElem)
        {
            this.fIsAssertProcessingNeededForSTUnionElem = isAssertProcessingNeededForSTUnionElem;
        }

        internal virtual IList IsAssertProcessingNeededForSTUnionAttrs
        {
            get
            {
                return fIsAssertProcessingNeededForSTUnionAttrs;
            }
        }

        internal virtual ArrayList InheritableAttrList
        {
            get
            {
                return fInheritableAttrList;
            }
        }
    }
}
