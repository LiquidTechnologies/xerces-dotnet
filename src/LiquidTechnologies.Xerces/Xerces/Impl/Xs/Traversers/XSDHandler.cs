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
// (org/apache/xerces/impl/xs/traversers/XSDHandler.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Impl.Xs.Opti;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using MalformedURIException = LiquidTechnologies.Xerces.Util.URI.MalformedURIException;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The purpose of this class is to co-ordinate the construction of a grammar object
    /// corresponding to a schema.  To do this, it must be prepared to parse several
    /// schema documents (for instance if the schema document originally referred to
    /// contains <c>include</c> or <c>redefined</c> information items).
    /// If any of the schemas imports a schema, other grammars may be constructed as
    /// a side effect.
    /// </summary>
    public class XSDHandler
    {
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>feature identifier: XML Schema validation</summary>
        protected internal static readonly string XMLSCHEMA_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>Feature identifier:  allow java encodings</summary>
        protected internal static readonly string ALLOW_JAVA_ENCODINGS = Constants.XERCES_FEATURE_PREFIX + Constants.ALLOW_JAVA_ENCODINGS_FEATURE;

        /// <summary>Feature identifier:  continue after fatal error</summary>
        protected internal static readonly string CONTINUE_AFTER_FATAL_ERROR = Constants.XERCES_FEATURE_PREFIX + Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE;

        /// <summary>Feature identifier:  allow java encodings</summary>
        protected internal static readonly string STANDARD_URI_CONFORMANT_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.STANDARD_URI_CONFORMANT_FEATURE;

        /// <summary>Feature: disallow doctype</summary>
        protected internal static readonly string DISALLOW_DOCTYPE = Constants.XERCES_FEATURE_PREFIX + Constants.DISALLOW_DOCTYPE_DECL_FEATURE;

        /// <summary>Feature: generate synthetic annotations</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: validate annotations.</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.VALIDATE_ANNOTATIONS_FEATURE;

        /// <summary>Feature identifier: honour all schemaLocations</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMALOCATIONS = Constants.XERCES_FEATURE_PREFIX + Constants.HONOUR_ALL_SCHEMALOCATIONS_FEATURE;

        /// <summary>Feature identifier: namespace growth</summary>
        protected internal static readonly string NAMESPACE_GROWTH = Constants.XERCES_FEATURE_PREFIX + Constants.NAMESPACE_GROWTH_FEATURE;

        /// <summary>Feature identifier: tolerate duplicates</summary>
        protected internal static readonly string TOLERATE_DUPLICATES = Constants.XERCES_FEATURE_PREFIX + Constants.TOLERATE_DUPLICATES_FEATURE;

        /// <summary>Feature identifier: Full XPath 2.0 for CTA evaluations</summary>
        protected internal static readonly string CTA_FULL_XPATH = Constants.XERCES_FEATURE_PREFIX + Constants.CTA_FULL_XPATH_CHECKING_FEATURE;

        /// <summary>Feature identifier: comment and PI nodes for <assert></summary>
        protected internal static readonly string ASSERT_COMMENT_PI = Constants.XERCES_FEATURE_PREFIX + Constants.ASSERT_COMMENT_PI_CHECKING_FEATURE;

        /// <summary>Feature identifier: namespace prefixes.</summary>
        private static readonly string NAMESPACE_PREFIXES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACE_PREFIXES_FEATURE;

        /// <summary>Feature identifier: string interning.</summary>
        protected internal static readonly string STRING_INTERNING = Constants.SAX_FEATURE_PREFIX + Constants.STRING_INTERNING_FEATURE;

        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        /// <summary>Property identifier: JAXP schema source.</summary>
        protected internal static readonly string JAXP_SCHEMA_SOURCE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_SOURCE;

        /// <summary>Property identifier: entity resolver.</summary>
        public static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Property identifier: entity manager.</summary>
        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        public static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        public static readonly string XMLGRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        public static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: security manager.</summary>
        protected internal static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: locale.</summary>
        protected internal static readonly string LOCALE = Constants.XERCES_PROPERTY_PREFIX + Constants.LOCALE_PROPERTY;

        /// <summary>Property identifier: datatype xml version.</summary>
        protected internal static readonly string DATATYPE_XML_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.DATATYPE_XML_VERSION_PROPERTY;

        protected internal static readonly bool DEBUG_NODE_POOL = false;

        // Data
        
        // different sorts of declarations; should make lookup and
        // traverser calling more efficient/less bulky.
        internal const int ATTRIBUTE_TYPE = 1;

        internal const int ATTRIBUTEGROUP_TYPE = 2;

        internal const int ELEMENT_TYPE = 3;

        internal const int GROUP_TYPE = 4;

        internal const int IDENTITYCONSTRAINT_TYPE = 5;

        internal const int NOTATION_TYPE = 6;

        internal const int TYPEDECL_TYPE = 7;

        // this string gets appended to redefined names; it's purpose is to be
        // as unlikely as possible to cause collisions.
        public const string REDEF_IDENTIFIER = "_fn3dktizrknc9pi";

        //
        //protected data that can be accessable by any traverser
        // stores <notation> decl
        protected internal Hashtable fNotationRegistry = new Hashtable();

        protected internal XSDeclarationPool fDeclPool = null;

        // These tables correspond to the symbol spaces defined in the
        // spec.
        // They are keyed with a QName (that is, String("URI,localpart) and
        // their values are nodes corresponding to the given name's decl.
        // By asking the node for its ownerDocument and looking in
        // XSDocumentInfoRegistry we can easily get the corresponding
        // XSDocumentInfo object.
        private Hashtable fUnparsedAttributeRegistry = new Hashtable();

        private Hashtable fUnparsedAttributeGroupRegistry = new Hashtable();

        private Hashtable fUnparsedElementRegistry = new Hashtable();

        private Hashtable fUnparsedGroupRegistry = new Hashtable();

        private Hashtable fUnparsedIdentityConstraintRegistry = new Hashtable();

        private Hashtable fUnparsedNotationRegistry = new Hashtable();

        private Hashtable fUnparsedTypeRegistry = new Hashtable();

        // Compensation for the above hashtables to locate XSDocumentInfo,
        // Since we may take Schema Element directly, so can not get the
        // corresponding XSDocumentInfo object just using above hashtables.
        private Hashtable fUnparsedAttributeRegistrySub = new Hashtable();

        private Hashtable fUnparsedAttributeGroupRegistrySub = new Hashtable();

        private Hashtable fUnparsedElementRegistrySub = new Hashtable();

        private Hashtable fUnparsedGroupRegistrySub = new Hashtable();

        private Hashtable fUnparsedIdentityConstraintRegistrySub = new Hashtable();

        private Hashtable fUnparsedNotationRegistrySub = new Hashtable();

        private Hashtable fUnparsedTypeRegistrySub = new Hashtable();

        // Stores XSDocumentInfo (keyed by component name), to check for duplicate
        // components declared within the same xsd document
        private Hashtable[] fUnparsedRegistriesExt = new Hashtable[] {
        null,
        new Hashtable(), // ATTRIBUTE_TYPE
        new Hashtable(), // ATTRIBUTEGROUP_TYPE
        new Hashtable(), // ELEMENT_TYPE
        new Hashtable(), // GROUP_TYPE
        new Hashtable(), // IDENTITYCONSTRAINT_TYPE
        new Hashtable(), // NOTATION_TYPE
        new Hashtable(), // TYPEDECL_TYPE
    };

        // this is keyed with a documentNode (or the schemaRoot nodes
        // contained in the XSDocumentInfo objects) and its value is the
        // XSDocumentInfo object corresponding to that document.
        // Basically, the function of this registry is to be a link
        // between the nodes we fetch from calls to the fUnparsed*
        // arrays and the XSDocumentInfos they live in.
        private Hashtable fXSDocumentInfoRegistry = new Hashtable();

        // this hashtable is keyed on by XSDocumentInfo objects.  Its values
        // are Vectors containing the XSDocumentInfo objects <include>d,
        // <import>ed or <redefine>d by the key XSDocumentInfo.
        private Dictionary<XSDocumentInfo, List<XSDocumentInfo>> fDependencyMap = new();

        // this hashtable is keyed on by a target namespace.  Its values
        // are Vectors containing namespaces imported by schema documents
        // with the key target namespace.
        // if an imprted schema has absent namespace, the value "null" is stored.
        private Dictionary<string, ArrayList> fImportMap = new();

        // all namespaces that imports other namespaces
        // if the importing schema has absent namespace, empty string is stored.
        // (because the key of a hashtable can't be null.)
        private List<string> fAllTNSs = new List<string>();

        // stores instance document mappings between namespaces and schema hints
        private IDictionary fLocationPairs = null;

        // should be Hashtable<String, LocationArray> but LocationArray is a private class
        private static readonly IDictionary EMPTY_TABLE = new Hashtable();

        // should be Hashtable<String, LocationArray> but LocationArray is a private class
        
        // Records which nodes are hidden when the input is a DOMInputSource.
        internal Dictionary<Node, object> fHiddenNodes = null;

        // Conditional inclusion
        private const string XSD_VERSION_1_0 = "1.0";

        private const string XSD_VERSION_1_1 = "1.1";

        private static readonly TypeValidator DECIMAL_DV = new DecimalDV();

        private static readonly XSDecimal SUPPORTED_VERSION_1_0 = GetSupportedVersion(XSD_VERSION_1_0);

        private static readonly XSDecimal SUPPORTED_VERSION_1_1 = GetSupportedVersion(XSD_VERSION_1_1);

        private XSDecimal fSupportedVersion = SUPPORTED_VERSION_1_0;

        private static XSDecimal GetSupportedVersion(string version)
        {
            XSDecimal result = null;
            try {
                result = (XSDecimal) DECIMAL_DV.GetActualValue(version, null);
            }
            catch (InvalidDatatypeValueException) {
            }
            return result;
        }

        // convenience methods
        private string Null2EmptyString(string ns)
        {
            return ns == null ? XMLSymbols.EMPTY_STRING : ns;
        }

        private string EmptyString2Null(string ns)
        {
            return ns == XMLSymbols.EMPTY_STRING ? null : ns;
        }

        // use Schema Element to lookup the SystemId.
        private string Doc2SystemId(Element ele)
        {
            string documentURI = null;
            Document ownerDoc = ele.OwnerDocument;

            if (ownerDoc is LiquidTechnologies.Xerces.Impl.Xs.Opti.SchemaDOM) {
                documentURI = ((LiquidTechnologies.Xerces.Impl.Xs.Opti.SchemaDOM) ownerDoc).DocumentURI;
            }
            else if (ownerDoc.Implementation.HasFeature("Core", "3.0")) {
                documentURI = ownerDoc.DocumentURI;
            }
            return documentURI != null ? documentURI : (string) fDoc2SystemId[ele];
        }

        // This vector stores strings which are combinations of the
        // publicId and systemId of the inputSource corresponding to a
        // schema document.  This combination is used so that the user's
        // EntityResolver can provide a consistent way of identifying a
        // schema document that is included in multiple other schemas.
        private Hashtable fTraversed = new Hashtable();

        // this hashtable contains a mapping from Schema Element to its systemId
        // this is useful to resolve a uri relative to the referring document
        private Hashtable fDoc2SystemId = new Hashtable();

        //
        private Hashtable fDoc2DatatypeXMLVersion = null;

        // the primary XSDocumentInfo we were called to parse
        private XSDocumentInfo fRoot = null;

        // This hashtable's job is to act as a link between the Schema Element and its
        // XSDocumentInfo object.
        private Hashtable fDoc2XSDocumentMap = new Hashtable();

        // map between <redefine> elements and the XSDocumentInfo
        // objects that correspond to the documents being redefined.
        private Hashtable fRedefine2XSDMap = new Hashtable();

        // map between a schema document and the schema documents it is overriding.
        // schema documents are represented by XSDocumentInfo objects.
        private Hashtable fOverrideDependencyMap = new Hashtable();

        // map between a schema document, and DOM nodes corresponding to xs:override
        // that are present in the schema.
        private Hashtable fOverrideDependencyMapNsNormalization = new Hashtable();

        // map between <redefine> elements and the namespace support
        private Hashtable fRedefine2NSSupport = new Hashtable();

        // these objects store a mapping between the names of redefining
        // groups/attributeGroups and the groups/AttributeGroups which
        // they redefine by restriction (implicitly).  It is up to the
        // Group and AttributeGroup traversers to check these restrictions for
        // validity.
        private Hashtable fRedefinedRestrictedAttributeGroupRegistry = new Hashtable();

        private Hashtable fRedefinedRestrictedGroupRegistry = new Hashtable();

        // a variable storing whether the last schema document
        // processed (by getSchema) was a duplicate.
        private bool fLastSchemaWasDuplicate;

        // validate annotations feature
        private bool fValidateAnnotations = false;

        //handle multiple import feature
        private bool fHonourAllSchemaLocations = false;

        //handle namespace growth feature
        internal bool fNamespaceGrowth = false;

        // handle tolerate duplicates feature
        internal bool fTolerateDuplicates = false;

        // handle full XPath 2.0 feature
        internal bool fFullXPathForCTA = false;

        // handle comments and PIs with <assert>
        internal bool fCommentsAndPIsForAssert = false;

        // the XMLErrorReporter
        private XMLErrorReporter fErrorReporter;

        private XMLEntityResolver fEntityResolver;

        // the XSAttributeChecker
        private XSAttributeChecker fAttributeChecker;

        // the symbol table
        private SymbolTable fSymbolTable;

        // the GrammarResolver
        private XSGrammarBucket fGrammarBucket;

        // the Grammar description
        private XSDDescription fSchemaGrammarDescription;

        // the Grammar Pool
        private XMLGrammarPool fGrammarPool;

        //override Manager
        private OverrideTransformationManager fOverrideHandler;

        //************ Traversers **********
        internal XSDAttributeGroupTraverser fAttributeGroupTraverser;

        internal XSDAttributeTraverser fAttributeTraverser;

        internal XSDComplexTypeTraverser fComplexTypeTraverser;

        internal XSDElementTraverser fElementTraverser;

        internal XSDGroupTraverser fGroupTraverser;

        internal XSDKeyrefTraverser fKeyrefTraverser;

        internal XSDNotationTraverser fNotationTraverser;

        internal XSDSimpleTypeTraverser fSimpleTypeTraverser;

        internal XSDUniqueOrKeyTraverser fUniqueOrKeyTraverser;

        internal XSDWildcardTraverser fWildCardTraverser;

        internal XSDTypeAlternativeTraverser fTypeAlternativeTraverser;

        internal SchemaDVFactory fDVFactory;

        internal SchemaDOMParser fSchemaParser;

        internal SchemaContentHandler fXSContentHandler;

        internal StAXSchemaParser fStAXSchemaParser;

        internal XML11Configuration fAnnotationValidator;

        internal XSAnnotationGrammarPool fGrammarBucketAdapter;

        // flag to indicate schema 1.1 support
        internal short fSchemaVersion;

        // XML Schema constraint checker
        internal XSConstraints fXSConstraints;

        // TypeValidatorHelper
        internal TypeValidatorHelper fTypeValidatorHelper;

        // Datatype XML version
        internal string fDatatypeXMLVersion;

        // these data members are needed for the deferred traversal
        // of local elements.
        
        // the initial size of the array to store deferred local elements
        private const int INIT_STACK_SIZE = 30;

        // the incremental size of the array to store deferred local elements
        private const int INC_STACK_SIZE = 10;

        // current position of the array (# of deferred local elements)
        private int fLocalElemStackPos = 0;

        private XSParticleDecl[] fParticle = new XSParticleDecl[INIT_STACK_SIZE];

        private Element[] fLocalElementDecl = new Element[INIT_STACK_SIZE];

        private XSDocumentInfo[] fLocalElementDecl_schema = new XSDocumentInfo[INIT_STACK_SIZE];

        //JACK
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fAllContext;

        private XSObject[] fParent = new XSObject[INIT_STACK_SIZE];

        private string[][] fLocalElemNamespaceContext = JavaArrays.NewArray<string>(INIT_STACK_SIZE, 1);

        // these data members are needed for the deferred traversal
        // of keyrefs.
        
        // the initial size of the array to store deferred keyrefs
        private const int INIT_KEYREF_STACK = 2;

        // the incremental size of the array to store deferred keyrefs
        private const int INC_KEYREF_STACK_AMOUNT = 2;

        // current position of the array (# of deferred keyrefs)
        private int fKeyrefStackPos = 0;

        private Element[] fKeyrefs = new Element[INIT_KEYREF_STACK];

        private XSDocumentInfo[] fKeyrefsMapXSDocumentInfo = new XSDocumentInfo[INIT_KEYREF_STACK];

        private XSElementDecl[] fKeyrefElems = new XSElementDecl [INIT_KEYREF_STACK];

        private string[][] fKeyrefNamespaceContext = JavaArrays.NewArray<string>(INIT_KEYREF_STACK, 1);

        // global decls: map from decl name to decl object
        internal SymbolHash fGlobalAttrDecls = new SymbolHash(12);

        internal SymbolHash fGlobalAttrGrpDecls = new SymbolHash(5);

        internal SymbolHash fGlobalElemDecls = new SymbolHash(25);

        internal SymbolHash fGlobalGroupDecls = new SymbolHash(5);

        internal SymbolHash fGlobalNotationDecls = new SymbolHash(1);

        internal SymbolHash fGlobalIDConstraintDecls = new SymbolHash(3);

        internal SymbolHash fGlobalTypeDecls = new SymbolHash(25);

        // these data members are needed for the deferred traversal
        // of referral identity constraints.
        
        // the initial size of the array to store deferred referral identity constraints
        private const int INIT_IC_REFERRAL_STACK = 2;

        // the incremental size of the array to store deferred referral identity constraints
        private const int INC_IC_REFERRAL_STACK_AMOUNT = 2;

        // current position of the array (# of deferred referral identity constraints)
        private int fICReferralStackPos = 0;

        private Element[] fICReferrals = new Element[INIT_IC_REFERRAL_STACK];

        private XSDocumentInfo[] fICReferralsMapXSDocumentInfo = new XSDocumentInfo[INIT_IC_REFERRAL_STACK];

        private XSElementDecl[] fICReferralElems = new XSElementDecl [INIT_IC_REFERRAL_STACK];

        private string[][] fICReferralNamespaceContext = JavaArrays.NewArray<string>(INIT_IC_REFERRAL_STACK, 1);

        // Constructors
        public XSDHandler(short schemaVersion, XSConstraints xsConstraints)
        {
            fAllContext = new int[INIT_STACK_SIZE];
            fSchemaVersion = schemaVersion;
            fXSConstraints = xsConstraints;
            fHiddenNodes = new();
            fSchemaParser = new SchemaDOMParser(new SchemaParsingConfig());
            fSchemaParser.SetSupportedVersion(fSupportedVersion); //REVISIT: pass to constructor?
        }

        // it should be possible to use the same XSDHandler to parse
        // multiple schema documents; this will allow one to be
        // constructed.
        public XSDHandler(XSGrammarBucket gBucket, short schemaVersion, XSConstraints xsConstraints) : this(schemaVersion, xsConstraints)
        {

            fGrammarBucket = gBucket;

            // Note: don't use SchemaConfiguration internally
            //       we will get stack overflaw because
            //       XMLSchemaValidator will be instantiating XSDHandler...
            fSchemaGrammarDescription = new XSDDescription();
        }

        // end constructor
        /// <summary>
        /// This method initiates the parse of a schema.  It will likely be
        /// called from the Validator and it will make the
        /// resulting grammar available; it returns a reference to this object just
        /// in case.  A reset(XMLComponentManager) must be called before this methods is called.
        /// </summary>
        /// <param name="is">an input source</param>
        /// <param name="desc"></param>
        /// <param name="locationPairs">a Hashtable of String to LocationArray</param>
        /// <returns>the SchemaGrammar</returns>
        /// <exception cref="IOException"></exception>
        public virtual SchemaGrammar ParseSchema(XMLInputSource @is, XSDDescription desc, IDictionary locationPairs)
        {
            fLocationPairs = locationPairs;
            fSchemaParser.ResetNodePool();
            SchemaGrammar grammar = null;
            string schemaNamespace  = null;
            short referType = desc.ContextType;
            // if loading using JAXP schemaSource property, or using grammar caching loadGrammar
            // the desc.targetNamespace is always null.
            // Therefore we should not attempt to find out if
            // the schema is already in the bucket, since in the case we have
            // no namespace schema in the bucket, findGrammar will always return the
            // no namespace schema.
            if (referType != XSDDescription.CONTEXT_PREPARSE){
                // first try to find it in the bucket/pool, return if one is found
                if (fHonourAllSchemaLocations && referType == XSDDescription.CONTEXT_IMPORT && IsExistingGrammar(desc, fNamespaceGrowth)) {
                    grammar = fGrammarBucket.GetGrammar(desc.TargetNamespace);
                }
                else {
                    grammar = FindGrammar(desc, fNamespaceGrowth);
                }
                if (grammar != null) {
                    if (!fNamespaceGrowth) {
                        return grammar;
                    }
                    else {
                        try {
                            if (grammar.DocumentLocations.Contains(XMLEntityManager.ExpandSystemId(@is.SystemId, @is.BaseSystemId, false))) {
                                return grammar;
                            }
                        }
                        catch (MalformedURIException) {
                            //REVISIT: return the grammar?
                        }
                    }
                }

                schemaNamespace = desc.TargetNamespace;
                // handle empty string URI as null
                if (schemaNamespace != null) {
                    schemaNamespace = fSymbolTable.AddSymbol(schemaNamespace);
                }
            }

            // before parsing a schema, need to clear registries associated with
            // parsing schemas
            PrepareForParse();

            Element schemaRoot = null;
            // first phase:  construct trees.
            if (@is is DOMInputSource) {
                schemaRoot = GetSchemaDocument(schemaNamespace, (DOMInputSource) @is,
                        referType == XSDDescription.CONTEXT_PREPARSE,
                        referType, null);
            } // DOMInputSource
            else if (@is is SAXInputSource) {
                schemaRoot = GetSchemaDocument(schemaNamespace, (SAXInputSource) @is,
                        referType == XSDDescription.CONTEXT_PREPARSE,
                        referType, null);
            } // SAXInputSource
            else if (@is is StAXInputSource) {
                schemaRoot = GetSchemaDocument(schemaNamespace, (StAXInputSource) @is,
                        referType == XSDDescription.CONTEXT_PREPARSE,
                        referType, null);
            } // StAXInputSource
            else if (@is is XSInputSource) {
                schemaRoot = GetSchemaDocument((XSInputSource) @is, desc);
            } // XSInputSource
            else {
                schemaRoot = GetSchemaDocument(schemaNamespace, @is,
                      referType == XSDDescription.CONTEXT_PREPARSE,
                      referType, null);

            } //is instanceof XMLInputSource

            if (schemaRoot == null) {
                if (@is is XSInputSource) {
                    // Need to return a grammar. If the XSInputSource has a list
                    // of grammar objects, then get the first one and return it.
                    // If it has a list of components, then get the grammar that
                    // contains the first component and return it.
                    // If we return null, the XMLSchemaLoader will think nothing
                    // was loaded, and will not try to put the grammar objects
                    // into the grammar pool.
                    XSInputSource xsinput = (XSInputSource)@is;
                    SchemaGrammar[] grammars = xsinput.Grammars;
                    if (grammars != null && grammars.Length > 0) {
                        grammar = fGrammarBucket.GetGrammar(grammars[0].TargetNamespace);
                    }
                    else {
                        XSObject[] components = xsinput.Components;
                        if (components != null && components.Length > 0) {
                            grammar = fGrammarBucket.GetGrammar(components[0].Namespace);
                        }
                    }
                }
                // something went wrong right off the hop
                return grammar;
            }

            if (referType == XSDDescription.CONTEXT_PREPARSE) {
                Element schemaElem = schemaRoot;
                schemaNamespace = DOMUtil.GetAttrValue(schemaElem, SchemaSymbols.ATT_TARGETNAMESPACE);
                if(schemaNamespace != null && schemaNamespace.Length > 0) {
                    // Since now we've discovered a namespace, we need to update xsd key
                    // and store this schema in traversed schemas bucket
                    schemaNamespace = fSymbolTable.AddSymbol(schemaNamespace);
                    desc.TargetNamespace = schemaNamespace;
                }
                else {
                    schemaNamespace = null;
                }
                grammar = FindGrammar(desc, fNamespaceGrowth);
                string schemaId = XMLEntityManager.ExpandSystemId(@is.SystemId, @is.BaseSystemId, false);
                if (grammar != null) {
                    // When namespace growth is enabled and a null location is provided we cannot tell
                    // whether we've loaded this schema document before so we must assume that we haven't.
                    if (!fNamespaceGrowth || (schemaId != null && grammar.DocumentLocations.Contains(schemaId))) {
                        return grammar;
                    }
                }

                XSDKey key = new XSDKey(schemaId, referType, schemaNamespace);
                fTraversed[key] = schemaRoot;
                if (schemaId != null) {
                    fDoc2SystemId[schemaRoot] = schemaId;
                }
            }

            // before constructing trees and traversing a schema, need to reset
            // all traversers and clear all registries
            PrepareForTraverse();

            // Tell override handler about the original schema root
            // Need to know if that schema would be later overriden - possible collision
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fOverrideHandler.AddSchemaRoot((string)fDoc2SystemId[schemaRoot], schemaRoot);
            }

            fRoot = ConstructTrees(schemaRoot, @is.SystemId, desc, grammar != null);
            if (fRoot == null) {
                return null;
            }

            // second phase:  fill global registries.
            BuildGlobalNameRegistries();

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                BuildDefaultAttributes();
            }

            // third phase:  call traversers
            ArrayList annotationInfo = fValidateAnnotations ? new ArrayList() : null;
            TraverseSchemas(annotationInfo);

            // fourth phase: handle local element decls
            TraverseLocalElements();

            // fifth phase:  handle Keyrefs
            ResolveKeyRefs();

            // sixth phase:  handle identity constraint referral declarations
            ResolveIdentityConstraintReferrals();

            // seventh phase:  validate attribute of non-schema namespaces
            // REVISIT: skip this for now. we really don't want to do it.
            //fAttributeChecker.checkNonSchemaAttributes(fGrammarBucket);

            // eighth phase:  store imported grammars
            // for all grammars with <import>s
            for (int i = fAllTNSs.Count - 1; i >= 0; i--) {
                // get its target namespace
                string tns = (string)fAllTNSs[i];
                // get all namespaces it imports
                ArrayList ins = (ArrayList)fImportMap.Get(tns);
                // get the grammar
                SchemaGrammar sg = fGrammarBucket.GetGrammar(EmptyString2Null(tns));
                if (sg == null)
                    continue;
                SchemaGrammar isg;
                // for imported namespace
                int count = 0;
                for (int j = 0; j < ins.Count; j++) {
                    // get imported grammar
                    isg = fGrammarBucket.GetGrammar((string)ins[j]);
                    // reuse the same vector
                    if (isg != null)
                        ins[count++] = isg;
                }
                ins.SetSize(count);
                // set the imported grammars
                sg.ImportedGrammars = ins;
            }

            /** validate annotations **/
            if (fValidateAnnotations && annotationInfo.Count > 0) {
                ValidateAnnotations(annotationInfo);
            }

            // and return.
            return fGrammarBucket.GetGrammar(fRoot.fTargetNamespace);
        }

        // end parseSchema
        private void ValidateAnnotations(IList annotationInfo)
        {
            if (fAnnotationValidator == null) {
                CreateAnnotationValidator();
            }
            int size = annotationInfo.Count;
            XMLInputSource src = new XMLInputSource(null, null, null);
            fGrammarBucketAdapter.RefreshGrammars(fGrammarBucket);
            for (int i = 0; i < size; i += 2) {
                src.SystemId = (string) annotationInfo[i];
                XSAnnotationInfo annotation = (XSAnnotationInfo) annotationInfo[i+1];
                while (annotation != null) {
                    src.CharacterStream = new StringReader(annotation.fAnnotation);
                    try {
                        fAnnotationValidator.Parse(src);
                    }
                    catch (IOException) {}
                    annotation = annotation.next;
                }
            }
        }

        private void CreateAnnotationValidator()
        {
            fAnnotationValidator = new XML11Configuration();
            fGrammarBucketAdapter = new XSAnnotationGrammarPool(fSchemaVersion);
            fAnnotationValidator.SetFeature(VALIDATION, true);
            fAnnotationValidator.SetFeature(XMLSCHEMA_VALIDATION, true);
            fAnnotationValidator.SetProperty(XMLGRAMMAR_POOL, fGrammarBucketAdapter);
            /** Set error handler. **/
            XMLErrorHandler errorHandler = fErrorReporter.ErrorHandler;
            fAnnotationValidator.SetProperty(ERROR_HANDLER, (errorHandler != null) ? errorHandler : new DefaultErrorHandler());
            /** Set locale. **/
            CultureInfo locale = fErrorReporter.Locale;
            fAnnotationValidator.SetProperty(LOCALE, locale);
        }

        /// <summary>
        /// Pull the grammar out of the bucket simply using
        /// its TNS as a key
        /// </summary>
        internal virtual SchemaGrammar GetGrammar(string tns)
        {
            return fGrammarBucket.GetGrammar(tns);
        }

        /// <summary>
        /// First try to find a grammar in the bucket, if failed, consult the
        /// grammar pool. If a grammar is found in the pool, then add it (and all
        /// imported ones) into the bucket.
        /// </summary>
        protected internal virtual SchemaGrammar FindGrammar(XSDDescription desc, bool ignoreConflict)
        {
            SchemaGrammar sg = fGrammarBucket.GetGrammar(desc.TargetNamespace);
            if (sg == null) {
                if (fGrammarPool != null) {
                    sg = (SchemaGrammar)fGrammarPool.RetrieveGrammar(desc);
                    if (sg != null) {
                        // put this grammar into the bucket, along with grammars
                        // imported by it (directly or indirectly)
                        if (!fGrammarBucket.PutGrammar(sg, true, ignoreConflict)) {
                            // REVISIT: a conflict between new grammar(s) and grammars
                            // in the bucket. What to do? A warning? An exception?
                            ReportSchemaWarning("GrammarConflict", null, null);
                            sg = null;
                        }
                    }
                }
            }
            return sg;
        }

        // may wish to have setter methods for ErrorHandler,
        // EntityResolver...
        private static readonly string[][] NS_ERROR_CODES = {
            new string[] {"src-include.2.1", "src-include.2.1"},
            new string[] {"src-redefine.3.1", "src-redefine.3.1"},
            new string[] {"src-import.3.1", "src-import.3.2"},
            null,
            new string[] {"TargetNamespace.1", "TargetNamespace.2"},
            new string[] {"TargetNamespace.1", "TargetNamespace.2"},
            new string[] {"TargetNamespace.1", "TargetNamespace.2"},
            new string[] {"TargetNamespace.1", "TargetNamespace.2"},
            new string[] {"src-override.2.1", "src-override.2.1"},
    };

        private static readonly string[] ELE_ERROR_CODES = {
            "src-include.1", "src-redefine.2", "src-import.2", "schema_reference.4",
            "schema_reference.4", "schema_reference.4", "schema_reference.4", "schema_reference.4"
    };

        // This method does several things:
        // It constructs an instance of an XSDocumentInfo object using the
        // schemaRoot node.  Then, for each <include>, <override>,
        // <redefine>, and <import> children, it attempts to resolve the
        // requested schema document, initiates a DOM parse, and calls
        // itself recursively on that document's root.  It also records in
        // the DependencyMap object what XSDocumentInfo objects its XSDocumentInfo
        // depends on.
        // It also makes sure the targetNamespace of the schema it was
        // called to parse is correct.
        protected internal virtual XSDocumentInfo ConstructTrees(Element schemaRoot, string locationHint, XSDDescription desc, bool nsCollision)
        {
            if (schemaRoot == null) return null;
            string callerTNS = desc.TargetNamespace;
            short referType = desc.ContextType;

            XSDocumentInfo currSchemaInfo = null;
            try {
                // note that attributes are freed at end of traverseSchemas()
                short datatypeXMLVersion = Constants.XML_VERSION_1_0;
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    object xmlVer = (fDatatypeXMLVersion == null)
                        ? fDoc2DatatypeXMLVersion[schemaRoot] : fDatatypeXMLVersion;
                    datatypeXMLVersion = "1.1".Equals(xmlVer)
                        ? Constants.XML_VERSION_1_1 : Constants.XML_VERSION_1_0;
                }
                currSchemaInfo = new XSDocumentInfo(schemaRoot, fAttributeChecker,
                        fSymbolTable, fTypeValidatorHelper, datatypeXMLVersion);
            } catch (XMLSchemaException) {
                ReportSchemaError(ELE_ERROR_CODES[referType],
                        new object[]{locationHint},
                          schemaRoot);
                return null;
            }
            // targetNamespace="" is not valid, issue a warning, and ignore it
            if (currSchemaInfo.fTargetNamespace != null &&
                    currSchemaInfo.fTargetNamespace.Length == 0) {
                ReportSchemaWarning("EmptyTargetNamespace",
                        new object[]{locationHint},
                        schemaRoot);
                currSchemaInfo.fTargetNamespace = null;
            }

            if (callerTNS != null) {
                // the second index to the NS_ERROR_CODES array
                // if the caller/expected NS is not absent, we use the first column
                int secondIdx = 0;
                // for include and redefine
                if (referType == XSDDescription.CONTEXT_INCLUDE ||
                        referType == XSDDescription.CONTEXT_REDEFINE ||
                        referType == XSDDescription.CONTEXT_OVERRIDE ) {
                    // if the referred document has no targetNamespace,
                    // it's a chameleon schema
                    if (currSchemaInfo.fTargetNamespace == null) {
                        currSchemaInfo.fTargetNamespace = callerTNS;
                        currSchemaInfo.fIsChameleonSchema = true;
                    }
                    // if the referred document has a target namespace differing
                    // from the caller, it's an error
                    else if (callerTNS != currSchemaInfo.fTargetNamespace) {
                        ReportSchemaError(NS_ERROR_CODES[referType][secondIdx],
                                new object [] {callerTNS, currSchemaInfo.fTargetNamespace},
                                schemaRoot);
                        return null;
                    }
                }
                // for instance and import, the two NS's must be the same
                else if (referType != XSDDescription.CONTEXT_PREPARSE && callerTNS != currSchemaInfo.fTargetNamespace) {
                    ReportSchemaError(NS_ERROR_CODES[referType][secondIdx],
                            new object [] {callerTNS, currSchemaInfo.fTargetNamespace},
                            schemaRoot);
                    return null;
                }
            }
            // now there is no caller/expected NS, it's an error for the referred
            // document to have a target namespace, unless we are preparsing a schema
            else if (currSchemaInfo.fTargetNamespace != null) {
                // set the target namespace of the description
                if (referType == XSDDescription.CONTEXT_PREPARSE) {
                    desc.TargetNamespace = currSchemaInfo.fTargetNamespace;
                    callerTNS = currSchemaInfo.fTargetNamespace;
                }
                else {
                    // the second index to the NS_ERROR_CODES array
                    // if the caller/expected NS is absent, we use the second column
                    int secondIdx = 1;
                    ReportSchemaError(NS_ERROR_CODES[referType][secondIdx],
                            new object [] {callerTNS, currSchemaInfo.fTargetNamespace},
                            schemaRoot);
                    return null;
                }
            }
            // the other cases (callerTNS == currSchemaInfo.fTargetNamespce == null)
            // are valid

            // a schema document can always access it's own target namespace
            currSchemaInfo.AddAllowedNS(currSchemaInfo.fTargetNamespace);

            SchemaGrammar sg = null;

            // we have a namespace collision
            if (nsCollision) {
                SchemaGrammar sg2 = fGrammarBucket.GetGrammar(currSchemaInfo.fTargetNamespace);
                if (sg2.IsImmutable) {
                    sg = new SchemaGrammar(sg2);
                    fGrammarBucket.PutGrammar(sg);
                    // update all the grammars in the bucket to point to the new grammar.
                    UpdateImportListWith(sg);
                }
                else {
                    sg = sg2;
                }

                // update import list of the new grammar
                UpdateImportListFor(sg);
            }
            else if (referType == XSDDescription.CONTEXT_INCLUDE ||
                            referType == XSDDescription.CONTEXT_REDEFINE ||
                            referType == XSDDescription.CONTEXT_OVERRIDE) {
                sg = fGrammarBucket.GetGrammar(currSchemaInfo.fTargetNamespace);
            }
            else if(fHonourAllSchemaLocations && referType == XSDDescription.CONTEXT_IMPORT) {
                sg = FindGrammar(desc, false);
                if(sg == null) {
                    sg = new SchemaGrammar(currSchemaInfo.fTargetNamespace, desc.MakeClone(), fSymbolTable, fSchemaVersion);
                    fGrammarBucket.PutGrammar(sg);
                }
            }
            else {
                sg = new SchemaGrammar(currSchemaInfo.fTargetNamespace, desc.MakeClone(), fSymbolTable, fSchemaVersion);
                fGrammarBucket.PutGrammar(sg);
            }

            // store the document and its location
            // REVISIT: don't expose the DOM tree
            sg.AddDocument(null, (string)fDoc2SystemId[currSchemaInfo.fSchemaElement]);

            fDoc2XSDocumentMap[schemaRoot] = currSchemaInfo;
            List<XSDocumentInfo> dependencies = new();
            ArrayList overrideDependencies = new ArrayList();
            ArrayList overrideDependenciesNsNormalization = new ArrayList();
            Element rootNode = schemaRoot;

            Element newSchemaRoot = null;
            for (Element child = DOMUtil.GetFirstChildElement(rootNode);
                         child != null;
                         child = DOMUtil.GetNextSiblingElement(child)) {
                string schemaNamespace=null;
                string schemaHint=null;
                string localName = DOMUtil.GetLocalName(child);

                short refType = -1;
                bool importCollision = false;

                if (localName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal))
                    continue;
                else if (localName.Equals(SchemaSymbols.ELT_IMPORT, StringComparison.Ordinal)) {
                    refType = XSDDescription.CONTEXT_IMPORT;
                    // have to handle some validation here too!
                    // call XSAttributeChecker to fill in attrs
                    object[] importAttrs = fAttributeChecker.CheckAttributes(child, true, currSchemaInfo);
                    schemaHint = (string)importAttrs[XSAttributeChecker.ATTIDX_SCHEMALOCATION];
                    schemaNamespace = (string)importAttrs[XSAttributeChecker.ATTIDX_NAMESPACE];
                    if (schemaNamespace != null)
                        schemaNamespace = fSymbolTable.AddSymbol(schemaNamespace);

                    // check contents and process optional annotations
                    Element importChild = DOMUtil.GetFirstChildElement(child);
                    if(importChild != null ) {
                        string importComponentType = DOMUtil.GetLocalName(importChild);
                        if (importComponentType.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                            // promoting annotations to parent component
                            sg.AddAnnotation(
                                    fElementTraverser.TraverseAnnotationDecl(importChild, importAttrs, true, currSchemaInfo));
                        } else {
                            ReportSchemaError("s4s-elt-must-match.1", new object [] {localName, "annotation?", importComponentType}, child);
                        }
                        if(DOMUtil.GetNextSiblingElement(importChild) != null) {
                            ReportSchemaError("s4s-elt-must-match.1", new object [] {localName, "annotation?", DOMUtil.GetLocalName(DOMUtil.GetNextSiblingElement(importChild))}, child);
                        }
                    }
                    else {
                        string text = DOMUtil.GetSyntheticAnnotation(child);
                        if (text != null) {
                            sg.AddAnnotation(fElementTraverser.TraverseSyntheticAnnotation(child, text, importAttrs, true, currSchemaInfo));
                        }
                    }
                    fAttributeChecker.ReturnAttrArray(importAttrs, currSchemaInfo);

                    // a document can't import another document with the same namespace
                    if (schemaNamespace == currSchemaInfo.fTargetNamespace) {
                        ReportSchemaError(schemaNamespace != null ?
                                "src-import.1.1" : "src-import.1.2", new object [] {schemaNamespace}, child);
                        continue;
                    }

                    // if this namespace has not been imported by this document,
                    //  then import if multiple imports support is enabled.
                    if(currSchemaInfo.IsAllowedNS(schemaNamespace)) {
                        if(!fHonourAllSchemaLocations && !fNamespaceGrowth)
                            continue;
                    }
                    else  {
                        currSchemaInfo.AddAllowedNS(schemaNamespace);
                    }
                    // also record the fact that one namespace imports another one
                    // convert null to ""
                    string tns = Null2EmptyString(currSchemaInfo.fTargetNamespace);
                    // get all namespaces imported by this one
                    ArrayList ins = (ArrayList)fImportMap.Get(tns);
                    // if no namespace was imported, create new Vector
                    if (ins == null) {
                        // record that this one imports other(s)
                        fAllTNSs.Add(tns);
                        ins = new ArrayList();
                        fImportMap.Put(tns, ins);
                        ins.Add(schemaNamespace);
                    }
                    else if (!ins.Contains(schemaNamespace)){
                        ins.Add(schemaNamespace);
                    }

                    fSchemaGrammarDescription.Reset();
                    fSchemaGrammarDescription.ContextType = XSDDescription.CONTEXT_IMPORT;
                    fSchemaGrammarDescription.BaseSystemId = Doc2SystemId(schemaRoot);
                    fSchemaGrammarDescription.LiteralSystemId = schemaHint;
                    fSchemaGrammarDescription.LocationHints = new string[]{schemaHint};
                    fSchemaGrammarDescription.TargetNamespace = schemaNamespace;

                    // if a grammar with the same namespace and location exists (or being
                    // built), ignore this one (don't traverse it).
                    SchemaGrammar isg = FindGrammar(fSchemaGrammarDescription, fNamespaceGrowth);
                    if (isg != null) {
                        if (fNamespaceGrowth) {
                            try {
                                if (isg.DocumentLocations.Contains(XMLEntityManager.ExpandSystemId(schemaHint, fSchemaGrammarDescription.BaseSystemId, false))) {
                                    continue;
                                }
                                else {
                                    importCollision = true;
                                }
                            }
                            catch (MalformedURIException) {
                            }
                        }
                        else if (!fHonourAllSchemaLocations || IsExistingGrammar(fSchemaGrammarDescription, false)) {
                            continue;
                        }
                    }
                    //if ((!fHonourAllSchemaLocations && findGrammar(fSchemaGrammarDescription) != null) || isExistingGrammar(fSchemaGrammarDescription))
                    //    continue;

                    // If "findGrammar" returns a grammar, then this is not the
                    // the first time we see a location for a given namespace.
                    // Don't consult the location pair hashtable in this case,
                    // otherwise the location will be ignored because it'll get
                    // resolved to the same location as the first hint.
                    newSchemaRoot = ResolveSchema(fSchemaGrammarDescription, false, child, isg == null);
                }
                else if ((localName.Equals(SchemaSymbols.ELT_INCLUDE, StringComparison.Ordinal)) ||
                        (localName.Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) ||
                        (localName.Equals(SchemaSymbols.ELT_OVERRIDE, StringComparison.Ordinal) && fSchemaVersion == Constants.SCHEMA_VERSION_1_1)) {
                    // validation for redefine/include will be the same here; just
                    // make sure TNS is right (don't care about redef contents
                    // yet).
                    object[] includeAttrs = fAttributeChecker.CheckAttributes(child, true, currSchemaInfo);
                    schemaHint = (string)includeAttrs[XSAttributeChecker.ATTIDX_SCHEMALOCATION];
                    // store the namespace decls of the redefine element
                    if (localName.Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                        fRedefine2NSSupport[child] = new SchemaNamespaceSupport(currSchemaInfo.fNamespaceSupport);
                    }

                    // check annotations.  Must do this here to avoid having to
                    // re-parse attributes later
                    if(localName.Equals(SchemaSymbols.ELT_INCLUDE, StringComparison.Ordinal)) {
                        Element includeChild = DOMUtil.GetFirstChildElement(child);
                        if(includeChild != null ) {
                            string includeComponentType = DOMUtil.GetLocalName(includeChild);
                            if (includeComponentType.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                                // promoting annotations to parent component
                                sg.AddAnnotation(
                                        fElementTraverser.TraverseAnnotationDecl(includeChild, includeAttrs, true, currSchemaInfo));
                            } else {
                                ReportSchemaError("s4s-elt-must-match.1", new object [] {localName, "annotation?", includeComponentType}, child);
                            }
                            if(DOMUtil.GetNextSiblingElement(includeChild) != null) {
                                ReportSchemaError("s4s-elt-must-match.1", new object [] {localName, "annotation?", DOMUtil.GetLocalName(DOMUtil.GetNextSiblingElement(includeChild))}, child);
                            }
                        }
                        else {
                            string text = DOMUtil.GetSyntheticAnnotation(child);
                            if (text != null) {
                                sg.AddAnnotation(fElementTraverser.TraverseSyntheticAnnotation(child, text, includeAttrs, true, currSchemaInfo));
                            }
                        }
                    }
                    else {
                        for (Element redefinedChild = DOMUtil.GetFirstChildElement(child);
                        redefinedChild != null;
                        redefinedChild = DOMUtil.GetNextSiblingElement(redefinedChild)) {
                            string redefinedComponentType = DOMUtil.GetLocalName(redefinedChild);
                            if (redefinedComponentType.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                                // promoting annotations to parent component
                                sg.AddAnnotation(
                                        fElementTraverser.TraverseAnnotationDecl(redefinedChild, includeAttrs, true, currSchemaInfo));
                                DOMUtil.SetHidden(redefinedChild, fHiddenNodes);
                            }
                            else {
                                string text = DOMUtil.GetSyntheticAnnotation(child);
                                if (text != null) {
                                    sg.AddAnnotation(fElementTraverser.TraverseSyntheticAnnotation(child, text, includeAttrs, true, currSchemaInfo));
                                }
                            }
                            // catch all other content errors later
                        }
                    }
                    fAttributeChecker.ReturnAttrArray(includeAttrs, currSchemaInfo);
                    // schemaLocation is required on <include> and <redefine>
                    if (schemaHint == null) {
                        ReportSchemaError("s4s-att-must-appear", new object [] {
                                "<include> or <redefine>", "schemaLocation"},
                                child);
                    }
                    // pass the systemId of the current document as the base systemId
                    bool mustResolve = false;
                    refType = XSDDescription.CONTEXT_INCLUDE;
                    if (localName.Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                        mustResolve = NonAnnotationContent(child);
                        refType = XSDDescription.CONTEXT_REDEFINE;
                    }
                    else if (localName.Equals(SchemaSymbols.ELT_OVERRIDE, StringComparison.Ordinal)){
                        mustResolve = NonAnnotationContent(child);
                        refType = XSDDescription.CONTEXT_OVERRIDE;
                    }
                    fSchemaGrammarDescription.Reset();
                    fSchemaGrammarDescription.ContextType = refType;
                    fSchemaGrammarDescription.BaseSystemId = Doc2SystemId(schemaRoot);
                    fSchemaGrammarDescription.LocationHints = new string[]{schemaHint};
                    fSchemaGrammarDescription.TargetNamespace = callerTNS;

                    XMLInputSource schemaSource = ResolveSchemaSource(fSchemaGrammarDescription, mustResolve, child, true);
                    string schemaId = null;
                    try {
                        schemaId = XMLEntityManager.ExpandSystemId(schemaSource.SystemId, schemaSource.BaseSystemId, false);
                    }
                    catch (MalformedURIException) {
                    }

                    // If namespace growth is enabled, and we have already
                    // processed the same schema (ie. same system id), we
                    // treat the schema as duplicate, since we cannot replace
                    // the existing global components
                    bool alreadyTraversed = (fNamespaceGrowth) ? sg.DocumentLocations.Contains(schemaId) : false;
                    if (!alreadyTraversed) {
                        newSchemaRoot = ResolveSchema(schemaSource, fSchemaGrammarDescription, mustResolve, child);
                        schemaNamespace = currSchemaInfo.fTargetNamespace;
                        if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                            if (refType == XSDDescription.CONTEXT_OVERRIDE) {
                                if (newSchemaRoot != null && IsValidTargetUriForIncludeOrOverride(schemaId, locationHint)) {
                                    Element transformedSchemaRoot = (Element) fOverrideHandler.Transform(schemaId, child, newSchemaRoot);

                                    // Either we had a collision where the transformed
                                    // schema has global components or we hit a
                                    // transformation cycle
                                    if (transformedSchemaRoot == null) {
                                        fLastSchemaWasDuplicate = true;
                                    }
                                    // In case of a collision where the transformed
                                    // schema has no global components, the override
                                    // transformer will return the new transformed
                                    // schema. We need to process that new schema,
                                    // so we set the duplicate schema flag to false

                                    else if (fLastSchemaWasDuplicate && transformedSchemaRoot != newSchemaRoot) {
                                        fLastSchemaWasDuplicate = false;
                                    }

                                    newSchemaRoot = transformedSchemaRoot;
                                }
                                else {
                                    // check for override collision
                                    fOverrideHandler.CheckSchemaRoot(schemaId, child, newSchemaRoot);
                                }
                            }
                            else if (refType == XSDDescription.CONTEXT_INCLUDE && !IsValidTargetUriForIncludeOrOverride(schemaId, locationHint)) {
                                fLastSchemaWasDuplicate = true;
                            }
                        }
                    }
                    else {
                        fLastSchemaWasDuplicate = true;
                    }
                }
                else {
                    // no more possibility of schema references in well-formed
                    // schema...
                    break;
                }

                // If the schema is duplicate, we needn't call constructTrees() again.
                // To handle mutual <include>s
                XSDocumentInfo newSchemaInfo = null;
                if (fLastSchemaWasDuplicate) {
                    newSchemaInfo = newSchemaRoot == null ? null : (XSDocumentInfo)fDoc2XSDocumentMap[newSchemaRoot];
                }
                else {
                    newSchemaInfo = ConstructTrees(newSchemaRoot, schemaHint, fSchemaGrammarDescription, importCollision);
                }

                if (localName.Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal) &&
                        newSchemaInfo != null) {
                    // must record which schema we're redefining so that we can
                    // rename the right things later!
                    fRedefine2XSDMap[child] = newSchemaInfo;
                }
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1 && localName.Equals(SchemaSymbols.ELT_OVERRIDE, StringComparison.Ordinal) && newSchemaInfo != null) {
                    // record this override dependency
                    overrideDependencies.Add(newSchemaInfo);
                    overrideDependenciesNsNormalization.Add(child);
                }
                if (newSchemaRoot != null) {
                    if (newSchemaInfo != null)
                        dependencies.Add(newSchemaInfo);
                    newSchemaRoot = null;
                }
            }

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
               fOverrideDependencyMap[currSchemaInfo] = overrideDependencies;
               fOverrideDependencyMapNsNormalization[currSchemaInfo] = overrideDependenciesNsNormalization;
            }

            fDependencyMap.Put(currSchemaInfo, dependencies);

            return currSchemaInfo;
        }

        // end constructTrees
        
        /*
        * Check if the target URI for <include> or <override> is correct. It must not be absent, and it should not point
        * to the parent schema document.
        */
        private bool IsValidTargetUriForIncludeOrOverride(string schemaId, string locationHint)
        {
            bool isUriValid = true;
            try {
               string expandedLoctionHint = XMLEntityManager.ExpandSystemId(locationHint, fSchemaGrammarDescription.BaseSystemId, false);
               isUriValid = !("".Equals(schemaId, StringComparison.Ordinal) || ((expandedLoctionHint != null) ? expandedLoctionHint.Equals(schemaId, StringComparison.Ordinal) : true));
            }
            catch (MalformedURIException) {
               isUriValid = false;
            }
            return isUriValid;
        }

        // isValidTargetUriForIncludeOrOverride
        private bool IsExistingGrammar(XSDDescription desc, bool ignoreConflict)
        {
            SchemaGrammar sg = fGrammarBucket.GetGrammar(desc.TargetNamespace);
            if (sg == null) {
                return FindGrammar(desc, ignoreConflict) != null;
            }
            else if (sg.IsImmutable) {
                return true;
            }
            else {
                try {
                    return sg.DocumentLocations.Contains(XMLEntityManager.ExpandSystemId(desc.LiteralSystemId, desc.BaseSystemId, false));
                }
                catch (MalformedURIException) {
                    return false;
                }
            }
        }

        /// <summary>
        /// Namespace growth
        ///
        /// Go through the import list of a given grammar and for each imported
        /// grammar, check to see if the grammar bucket has a newer version.
        /// If a new instance is found, we update the import list with the
        /// newer version.
        /// </summary>
        private void UpdateImportListFor(SchemaGrammar grammar)
        {
            ArrayList importedGrammars = grammar.ImportedGrammars;
            if (importedGrammars != null) {
                for (int i=0; i<importedGrammars.Count; i++) {
                    SchemaGrammar isg1 = (SchemaGrammar) importedGrammars[i];
                    SchemaGrammar isg2 = fGrammarBucket.GetGrammar(isg1.TargetNamespace);
                    if (isg2 != null && isg1 != isg2) {
                        importedGrammars[i] = isg2;
                    }
                }
            }
        }

        /// <summary>
        /// Namespace growth
        ///
        /// Go throuth the grammar bucket, and for each grammar in the bucket
        /// check the import list. If there exists a grammar in import list
        /// that has the same namespace as newGrammar, but a different instance,
        /// then update the import list and replace the old grammar instance with
        /// the new one
        /// </summary>
        private void UpdateImportListWith(SchemaGrammar newGrammar)
        {
            SchemaGrammar[] schemaGrammars = fGrammarBucket.Grammars;
            for (int i = 0; i < schemaGrammars.Length; ++i) {
                SchemaGrammar sg = schemaGrammars[i];
                if (sg != newGrammar) {
                    ArrayList importedGrammars = sg.ImportedGrammars;
                    if (importedGrammars != null) {
                        for (int j=0; j<importedGrammars.Count; j++) {
                            SchemaGrammar isg = (SchemaGrammar) importedGrammars[j];
                            if (Null2EmptyString(isg.TargetNamespace).Equals(Null2EmptyString(newGrammar.TargetNamespace), StringComparison.Ordinal)) {
                                if (isg != newGrammar) {
                                    importedGrammars[j] = newGrammar;
                                }
                                break;
                            }
                        }
                    }
                }
            }
        }

        // This method builds registries for all globally-referenceable
        // names.  A registry will be built for each symbol space defined
        // by the spec.  It is also this method's job to rename redefined
        // components, and to record which components redefine others (so
        // that implicit redefinitions of groups and attributeGroups can be handled).
        protected internal virtual void BuildGlobalNameRegistries()
        {


            // Starting with fRoot, we examine each child of the schema
            // element.  Skipping all imports and includes, we record the names
            // of all other global components (and children of <redefine>).  We
            // also put <redefine> names in a registry that we look through in
            // case something needs renaming.  Once we're done with a schema we
            // set its Document node to hidden so that we don't try to traverse
            // it again; then we look to its Dependency map entry.  We keep a
            // stack of schemas that we haven't yet finished processing; this
            // is a depth-first traversal.

            JavaStack schemasToProcess = new JavaStack();
            schemasToProcess.Push(fRoot);

            while (!schemasToProcess.Empty()) {
                XSDocumentInfo currSchemaDoc =
                    (XSDocumentInfo)schemasToProcess.Pop();
                Element currDoc = currSchemaDoc.fSchemaElement;
                if(DOMUtil.IsHidden(currDoc, fHiddenNodes)){
                    // must have processed this already!
                    continue;
                }

                Element currRoot = currDoc;
                // process this schema's global decls
                bool dependenciesCanOccur = true;
                for (Element globalComp =
                    DOMUtil.GetFirstChildElement(currRoot);
                globalComp != null;
                globalComp = DOMUtil.GetNextSiblingElement(globalComp)) {
                    // this loop makes sure the <schema> element ordering is
                    // also valid.
                    if (DOMUtil.GetLocalName(globalComp).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        //skip it; traverse it later
                        continue;
                    }
                    else if (DOMUtil.GetLocalName(globalComp).Equals(SchemaSymbols.ELT_INCLUDE, StringComparison.Ordinal) ||
                            DOMUtil.GetLocalName(globalComp).Equals(SchemaSymbols.ELT_IMPORT, StringComparison.Ordinal) ||
                            (DOMUtil.GetLocalName(globalComp).Equals(SchemaSymbols.ELT_OVERRIDE, StringComparison.Ordinal) && fSchemaVersion == Constants.SCHEMA_VERSION_1_1)) {
                        if (!dependenciesCanOccur) {
                            ReportSchemaError("s4s-elt-invalid-content.3", new object [] {DOMUtil.GetLocalName(globalComp)}, globalComp);
                        }
                        DOMUtil.SetHidden(globalComp, fHiddenNodes);
                    }
                    else if (DOMUtil.GetLocalName(globalComp).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                        if (!dependenciesCanOccur) {
                            ReportSchemaError("s4s-elt-invalid-content.3", new object [] {DOMUtil.GetLocalName(globalComp)}, globalComp);
                        }
                        for (Element redefineComp = DOMUtil.GetFirstChildElement(globalComp);
                        redefineComp != null;
                        redefineComp = DOMUtil.GetNextSiblingElement(redefineComp)) {
                            string lName = DOMUtil.GetAttrValue(redefineComp, SchemaSymbols.ATT_NAME);
                            if (lName.Length == 0) // an error we'll catch later
                                continue;
                            string qName = currSchemaDoc.fTargetNamespace == null ?
                                    ","+lName:
                                        currSchemaDoc.fTargetNamespace +","+lName;
                            //qName = XMLChar.trim(qName);
                            string componentType = DOMUtil.GetLocalName(redefineComp);
                            if (componentType.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal)) {
                                CheckForDuplicateNames(qName, ATTRIBUTEGROUP_TYPE, fUnparsedAttributeGroupRegistry, fUnparsedAttributeGroupRegistrySub, redefineComp, currSchemaDoc);
                                // the check will have changed our name;
                                string targetLName = DOMUtil.GetAttrValue(redefineComp, SchemaSymbols.ATT_NAME)+REDEF_IDENTIFIER;
                                // and all we need to do is error-check+rename our kkids:
                                RenameRedefiningComponents(currSchemaDoc, redefineComp, SchemaSymbols.ELT_ATTRIBUTEGROUP,
                                        lName, targetLName);
                            }
                            else if ((componentType.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) ||
                                    (componentType.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal))) {
                                CheckForDuplicateNames(qName, TYPEDECL_TYPE, fUnparsedTypeRegistry, fUnparsedTypeRegistrySub, redefineComp, currSchemaDoc);
                                // the check will have changed our name;
                                string targetLName = DOMUtil.GetAttrValue(redefineComp, SchemaSymbols.ATT_NAME) + REDEF_IDENTIFIER;
                                // and all we need to do is error-check+rename our kkids:
                                if (componentType.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) {
                                    RenameRedefiningComponents(currSchemaDoc, redefineComp, SchemaSymbols.ELT_COMPLEXTYPE,
                                            lName, targetLName);
                                }
                                else { // must be simpleType
                                    RenameRedefiningComponents(currSchemaDoc, redefineComp, SchemaSymbols.ELT_SIMPLETYPE,
                                            lName, targetLName);
                                }
                            }
                            else if (componentType.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                                CheckForDuplicateNames(qName, GROUP_TYPE, fUnparsedGroupRegistry, fUnparsedGroupRegistrySub, redefineComp, currSchemaDoc);
                                // the check will have changed our name;
                                string targetLName = DOMUtil.GetAttrValue(redefineComp, SchemaSymbols.ATT_NAME)+REDEF_IDENTIFIER;
                                // and all we need to do is error-check+rename our kids:
                                RenameRedefiningComponents(currSchemaDoc, redefineComp, SchemaSymbols.ELT_GROUP,
                                        lName, targetLName);
                            }
                        } // end march through <redefine> children
                        // and now set as traversed
                        //DOMUtil.setHidden(globalComp);
                    }
                    else {
                        string lName = DOMUtil.GetAttrValue(globalComp, SchemaSymbols.ATT_NAME);
                        string componentType = DOMUtil.GetLocalName(globalComp);

                        // In XML Schema 1.1, a defaultOpenContent element may occur
                        if (fSchemaVersion >= Constants.SCHEMA_VERSION_1_1 && componentType.Equals(SchemaSymbols.ELT_DEFAULTOPENCONTENT, StringComparison.Ordinal)) {
                            if (!dependenciesCanOccur) {
                                ReportSchemaError("s4s-elt-invalid-content.3", new object [] {componentType}, globalComp);
                            }
                            SchemaGrammar currSG = fGrammarBucket.GetGrammar(currSchemaDoc.fTargetNamespace);
                            currSchemaDoc.fDefaultOpenContent = fComplexTypeTraverser.TraverseOpenContent(globalComp, currSchemaDoc, currSG, true);
                            DOMUtil.SetHidden(globalComp, fHiddenNodes);
                            dependenciesCanOccur = false;
                            continue;
                        }

                        dependenciesCanOccur = false;
                        if (lName.Length == 0) // an error we'll catch later
                            continue;
                        string qName = currSchemaDoc.fTargetNamespace == null?
                                ","+lName:
                                    currSchemaDoc.fTargetNamespace +","+lName;
                        //qName = XMLChar.trim(qName);
                        if (componentType.Equals(SchemaSymbols.ELT_ATTRIBUTE, StringComparison.Ordinal)) {
                            CheckForDuplicateNames(qName, ATTRIBUTE_TYPE, fUnparsedAttributeRegistry, fUnparsedAttributeRegistrySub, globalComp, currSchemaDoc);
                        }
                        else if (componentType.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal)) {
                            CheckForDuplicateNames(qName, ATTRIBUTEGROUP_TYPE, fUnparsedAttributeGroupRegistry, fUnparsedAttributeGroupRegistrySub, globalComp, currSchemaDoc);
                        }
                        else if ((componentType.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) ||
                                (componentType.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal))) {
                            CheckForDuplicateNames(qName, TYPEDECL_TYPE, fUnparsedTypeRegistry, fUnparsedTypeRegistrySub, globalComp, currSchemaDoc);
                        }
                        else if (componentType.Equals(SchemaSymbols.ELT_ELEMENT, StringComparison.Ordinal)) {
                            CheckForDuplicateNames(qName, ELEMENT_TYPE, fUnparsedElementRegistry, fUnparsedElementRegistrySub, globalComp, currSchemaDoc);
                        }
                        else if (componentType.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                            CheckForDuplicateNames(qName, GROUP_TYPE, fUnparsedGroupRegistry, fUnparsedGroupRegistrySub, globalComp, currSchemaDoc);
                        }
                        else if (componentType.Equals(SchemaSymbols.ELT_NOTATION, StringComparison.Ordinal)) {
                            CheckForDuplicateNames(qName, NOTATION_TYPE, fUnparsedNotationRegistry, fUnparsedNotationRegistrySub, globalComp, currSchemaDoc);
                        }
                    }
                } // end for

                // now we're done with this one!
                DOMUtil.SetHidden(currDoc, fHiddenNodes);
                // now add the schemas this guy depends on
                List<XSDocumentInfo> currSchemaDepends = fDependencyMap.Get(currSchemaDoc);
                for (int i = 0; i < currSchemaDepends.Count; i++) {
                    schemasToProcess.Push(currSchemaDepends[i]);
                }
            } // while
        }

        // end buildGlobalNameRegistries
        protected internal virtual void BuildDefaultAttributes()
        {
            JavaStack schemasToProcess = new JavaStack();

            SetSchemasVisible(fRoot);
            schemasToProcess.Push(fRoot);
            while (!schemasToProcess.Empty()) {
                XSDocumentInfo currSchemaDoc =
                    (XSDocumentInfo)schemasToProcess.Pop();
                Element currDoc = currSchemaDoc.fSchemaElement;

                if(DOMUtil.IsHidden(currDoc, fHiddenNodes)) {
                    // must have processed this already!
                    continue;
                }

                // Check that we have a 'defaultAttributes' and that we have not already processed it
                if (currSchemaDoc.fDefaultAttributes != null && currSchemaDoc.fDefaultAGroup == null) {
                    currSchemaDoc.fDefaultAGroup = (XSAttributeGroupDecl) GetGlobalDecl(
                            currSchemaDoc, XSDHandler.ATTRIBUTEGROUP_TYPE, currSchemaDoc.fDefaultAttributes, currDoc);
                }
                // now we're done with this one!
                // now we're done with this one!
                DOMUtil.SetHidden(currDoc, fHiddenNodes);
                // now add the schemas this guy depends on
                List<XSDocumentInfo> currSchemaDepends = fDependencyMap.Get(currSchemaDoc);
                for (int i = 0; i < currSchemaDepends.Count; i++) {
                    schemasToProcess.Push(currSchemaDepends[i]);
                }
            } // while
        }

        // end buildDefaultAttributes
        
        // Beginning at the first schema processing was requested for
        // (fRoot), this method
        // examines each child (global schema information item) of each
        // schema document (and of each <redefine> element)
        // corresponding to an XSDocumentInfo object.  If the
        // readOnly field on that node has not been set, it calls an
        // appropriate traverser to traverse it.  Once all global decls in
        // an XSDocumentInfo object have been traversed, it marks that object
        // as traversed (or hidden) in order to avoid infinite loops.  It completes
        // when it has visited all XSDocumentInfo objects in the
        // DependencyMap and marked them as traversed.
        protected internal virtual void TraverseSchemas(IList annotationInfo)
        {
            // the process here is very similar to that in
            // buildGlobalRegistries, except we can't set our schemas as
            // hidden for a second time; so make them all visible again
            // first!
            SetSchemasVisible(fRoot);
            JavaStack schemasToProcess = new JavaStack();
            schemasToProcess.Push(fRoot);
            while (!schemasToProcess.Empty()) {
                XSDocumentInfo currSchemaDoc =
                    (XSDocumentInfo)schemasToProcess.Pop();
                Element currDoc = currSchemaDoc.fSchemaElement;

                SchemaGrammar currSG = fGrammarBucket.GetGrammar(currSchemaDoc.fTargetNamespace);

                if(DOMUtil.IsHidden(currDoc, fHiddenNodes)) {
                    // must have processed this already!
                    continue;
                }
                Element currRoot = currDoc;
                bool sawAnnotation = false;

                // traverse this schema's global decls
                for (Element globalComp = DOMUtil.GetFirstVisibleChildElement(currRoot, fHiddenNodes);
                             globalComp != null;
                             globalComp = DOMUtil.GetNextVisibleSiblingElement(globalComp, fHiddenNodes)) {
                    sawAnnotation = TraverseXSDSchemaGlobalDecls(currSchemaDoc, currSG, sawAnnotation, globalComp);
                }

                if (!sawAnnotation) {
                    string text = DOMUtil.GetSyntheticAnnotation(currRoot);
                    if (text != null) {
                        currSG.AddAnnotation(fElementTraverser.TraverseSyntheticAnnotation(currRoot, text, currSchemaDoc.SchemaAttrs, true, currSchemaDoc));
                    }
                }

                /** Collect annotation information for validation. **/
                if (annotationInfo != null) {
                    XSAnnotationInfo info = currSchemaDoc.Annotations;
                    /** Only add annotations to the list if there were any in this document. **/
                    if (info != null) {
                        annotationInfo.Add(Doc2SystemId(currDoc));
                        annotationInfo.Add(info);
                    }
                }
                // now we're done with this one!
                currSchemaDoc.ReturnSchemaAttrs();
                DOMUtil.SetHidden(currDoc, fHiddenNodes);

                // now add the schemas this guy depends on
                List<XSDocumentInfo> currSchemaDepends = fDependencyMap.Get(currSchemaDoc);
                for (int i = 0; i < currSchemaDepends.Count; i++) {
                    schemasToProcess.Push(currSchemaDepends[i]);
                }
            } // while
        }

        // end traverseSchemas
        
        /*
        * Given a set of XSD schema documents to process, this method traverses global declarations of one of schema documents from this set.
        */
        private bool TraverseXSDSchemaGlobalDecls(XSDocumentInfo schemaDoc, SchemaGrammar schGrammar, bool sawAnnotation, Element globalComp)
        {

            DOMUtil.SetHidden(globalComp, fHiddenNodes);
            string componentType = DOMUtil.GetLocalName(globalComp);

            // includes and imports will not show up here!
            if (DOMUtil.GetLocalName(globalComp).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                // use the namespace decls for the redefine, instead of for the parent <schema>
                schemaDoc.BackupNSSupport((SchemaNamespaceSupport)fRedefine2NSSupport[globalComp]);
                for (Element redefinedComp = DOMUtil.GetFirstVisibleChildElement(globalComp, fHiddenNodes);
                        redefinedComp != null;
                        redefinedComp = DOMUtil.GetNextVisibleSiblingElement(redefinedComp, fHiddenNodes)) {
                    string redefinedComponentType = DOMUtil.GetLocalName(redefinedComp);
                    DOMUtil.SetHidden(redefinedComp, fHiddenNodes);
                    if (redefinedComponentType.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal)) {
                        fAttributeGroupTraverser.TraverseGlobal(redefinedComp, schemaDoc, schGrammar);
                    }
                    else if (redefinedComponentType.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) {
                        fComplexTypeTraverser.TraverseGlobal(redefinedComp, schemaDoc, schGrammar);
                    }
                    else if (redefinedComponentType.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                        fGroupTraverser.TraverseGlobal(redefinedComp, schemaDoc, schGrammar);
                    }
                    else if (redefinedComponentType.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)) {
                        fSimpleTypeTraverser.TraverseGlobal(redefinedComp, schemaDoc, schGrammar);
                    }
                    // annotations will have been processed already; this is now
                    // unnecessary
                    //else if (redefinedComponentType.equals(SchemaSymbols.ELT_ANNOTATION)) {
                    //    fElementTraverser.traverseAnnotationDecl(redefinedComp, null, true, currSchemaDoc);
                    //}
                    else {
                        ReportSchemaError("s4s-elt-must-match.1", new object [] {DOMUtil.GetLocalName(globalComp), "(annotation | (simpleType | complexType | group | attributeGroup))*", redefinedComponentType}, redefinedComp);
                    }
                } // end march through <redefine> children
                schemaDoc.RestoreNSSupport();
            }
            else if (componentType.Equals(SchemaSymbols.ELT_ATTRIBUTE, StringComparison.Ordinal)) {
                fAttributeTraverser.TraverseGlobal(globalComp, schemaDoc, schGrammar);
            }
            else if (componentType.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal)) {
                fAttributeGroupTraverser.TraverseGlobal(globalComp, schemaDoc, schGrammar);
            }
            else if (componentType.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) {
                fComplexTypeTraverser.TraverseGlobal(globalComp, schemaDoc, schGrammar);
            }
            else if (componentType.Equals(SchemaSymbols.ELT_ELEMENT, StringComparison.Ordinal)) {
                fElementTraverser.TraverseGlobal(globalComp, schemaDoc, schGrammar);
            }
            else if (componentType.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                fGroupTraverser.TraverseGlobal(globalComp, schemaDoc, schGrammar);
            }
            else if (componentType.Equals(SchemaSymbols.ELT_NOTATION, StringComparison.Ordinal)) {
                fNotationTraverser.Traverse(globalComp, schemaDoc, schGrammar);
            }
            else if (componentType.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)) {
                fSimpleTypeTraverser.TraverseGlobal(globalComp, schemaDoc, schGrammar);
            }
            else if (componentType.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                schGrammar.AddAnnotation(fElementTraverser.TraverseAnnotationDecl(globalComp, schemaDoc.SchemaAttrs, true, schemaDoc));
                sawAnnotation = true;
            }
            else {
                ReportSchemaError("s4s-elt-invalid-content.1", new object [] {SchemaSymbols.ELT_SCHEMA, DOMUtil.GetLocalName(globalComp)}, globalComp);
            }

            return sawAnnotation;
        }

        // traverseXSDSchemaGlobalDecls
        
        // store whether we have reported an error about that no grammar
        // is found for the given namespace uri
        private ArrayList fReportedTNS = null;

        // check whether we need to report an error against the given uri.
        // if we have reported an error, then we don't need to report again;
        // otherwise we reported the error, and remember this fact.
        private bool NeedReportTNSError(string uri)
        {
            if (fReportedTNS == null)
                fReportedTNS = new ArrayList();
            else if (fReportedTNS.Contains(uri))
                return false;
            fReportedTNS.Add(uri);
            return true;
        }

        private static readonly string[] COMP_TYPE = {
            null,               // index 0
            "attribute declaration",
            "attribute group",
            "element declaration",
            "group",
            "identity constraint",
            "notation",
            "type definition",
    };

        private static readonly string[] CIRCULAR_CODES = {
            "Internal-Error",
            "Internal-Error",
            "src-attribute_group.3",
            "e-props-correct.6",
            "mg-props-correct.2",
            "Internal-Error",
            "Internal-Error",
            "st-props-correct.2",       //or ct-props-correct.3
    };

        // add a global attribute decl from a current schema load (only if no existing decl is found)
        internal virtual void AddGlobalAttributeDecl(XSAttributeDecl decl)
        {
            string @namespace = decl.Namespace;
            string declKey = (@namespace == null || @namespace.Length == 0)
                ? "," + decl.Name : @namespace + "," + decl.Name;

            if (fGlobalAttrDecls.Get(declKey) == null) {
                fGlobalAttrDecls.Put(declKey, decl);
            }
        }

        // add a global attribute group decl from a current schema load (only if no existing decl is found)
        internal virtual void AddGlobalAttributeGroupDecl(XSAttributeGroupDecl decl)
        {
            string @namespace = decl.Namespace;
            string declKey = (@namespace == null || @namespace.Length == 0)
                ? "," + decl.Name : @namespace + "," + decl.Name;

            if (fGlobalAttrGrpDecls.Get(declKey) == null) {
                fGlobalAttrGrpDecls.Put(declKey, decl);
            }
        }

        // add a global element decl from a current schema load (only if no existing decl is found)
        internal virtual void AddGlobalElementDecl(XSElementDecl decl)
        {
            string @namespace = decl.Namespace;
            string declKey = (@namespace == null || @namespace.Length == 0)
                ? "," + decl.Name : @namespace + "," + decl.Name;

            if (fGlobalElemDecls.Get(declKey) == null) {
                fGlobalElemDecls.Put(declKey, decl);
            }
        }

        // add a global group decl from a current schema load (only if no existing decl is found)
        internal virtual void AddGlobalGroupDecl(XSGroupDecl decl)
        {
            string @namespace = decl.Namespace;
            string declKey = (@namespace == null || @namespace.Length == 0)
                ? "," + decl.Name : @namespace + "," + decl.Name;

            if (fGlobalGroupDecls.Get(declKey) == null) {
                fGlobalGroupDecls.Put(declKey, decl);
            }
        }

        // add a global notation decl from a current schema load (only if no existing decl is found)
        internal virtual void AddGlobalNotationDecl(XSNotationDecl decl)
        {
            string @namespace = decl.Namespace;
            string declKey = (@namespace == null || @namespace.Length == 0)
                ? "," + decl.Name : @namespace + "," + decl.Name;

            if (fGlobalNotationDecls.Get(declKey) == null) {
                fGlobalNotationDecls.Put(declKey, decl);
            }
        }

        // add a global type decl from a current schema load (only if no existing decl is found)
        internal virtual void AddGlobalTypeDecl(XSTypeDefinition decl)
        {
            string @namespace = decl.Namespace;
            string declKey = (@namespace == null || @namespace.Length == 0)
                ? "," + decl.Name : @namespace + "," + decl.Name;

            if (fGlobalTypeDecls.Get(declKey) == null) {
                fGlobalTypeDecls.Put(declKey, decl);
            }
        }

        // add a identity constraint decl from a current schema load (only if no existing decl is found)
        internal virtual void AddIDConstraintDecl(IdentityConstraint decl)
        {
            string @namespace = decl.Namespace;
            string declKey = (@namespace == null || @namespace.Length == 0)
                ? "," + decl.IdentityConstraintName : @namespace + "," + decl.IdentityConstraintName;

            if (fGlobalIDConstraintDecls.Get(declKey) == null) {
                fGlobalIDConstraintDecls.Put(declKey, decl);
            }
        }

        private XSAttributeDecl GetGlobalAttributeDecl(string declKey)
        {
            return (XSAttributeDecl)fGlobalAttrDecls.Get(declKey);
        }

        private XSAttributeGroupDecl GetGlobalAttributeGroupDecl(string declKey)
        {
            return (XSAttributeGroupDecl)fGlobalAttrGrpDecls.Get(declKey);
        }

        private XSElementDecl GetGlobalElementDecl(string declKey)
        {
            return (XSElementDecl)fGlobalElemDecls.Get(declKey);
        }

        private XSGroupDecl GetGlobalGroupDecl(string declKey)
        {
            return (XSGroupDecl)fGlobalGroupDecls.Get(declKey);
        }

        private XSNotationDecl GetGlobalNotationDecl(string declKey)
        {
            return (XSNotationDecl)fGlobalNotationDecls.Get(declKey);
        }

        private XSTypeDefinition GetGlobalTypeDecl(string declKey)
        {
            return (XSTypeDefinition)fGlobalTypeDecls.Get(declKey);
        }

        private IdentityConstraint GetIDConstraintDecl(string declKey)
        {
            return (IdentityConstraint)fGlobalIDConstraintDecls.Get(declKey);
        }

        // since it is forbidden for traversers to talk to each other
        // directly (except when a traverser encounters a local declaration),
        // this provides a generic means for a traverser to call
        // for the traversal of some declaration.  An XSDocumentInfo is
        // required because the XSDocumentInfo that the traverser is traversing
        // may bear no relation to the one the handler is operating on.
        // This method will:
        // 1. see if a global definition matching declToTraverse exists.
        // 2. if so, determine if there is a path from currSchema to the
        // schema document where declToTraverse lives (i.e., do a lookup
        // in DependencyMap).
        // 3. depending on declType (which will be relevant to step 1 as
        // well), call the appropriate traverser with the appropriate
        // XSDocumentInfo object.
        // This method returns whatever the traverser it called returned.
        // This will be an Object of some kind that lives in the Grammar.
        protected internal virtual object GetGlobalDecl(XSDocumentInfo currSchema, int declType, QName declToTraverse, Element elmNode)
        {

            if (DEBUG_NODE_POOL) {
                Console.Out.WriteLine("TRAVERSE_GL: "+declToTraverse.ToString());
            }
            // from the schema spec, all built-in types are present in all schemas,
            // so if the requested component is a type, and could be found in the
            // default schema grammar, we should return that type.
            // otherwise (since we would support user-defined schema grammar) we'll
            // use the normal way to get the decl
            if (declToTraverse.uri != null &&
                    declToTraverse.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA) {
                if (declType == TYPEDECL_TYPE) {
                    if (fSchemaVersion == Constants.SCHEMA_VERSION_1_0_EXTENDED) {
                        if (declToTraverse.localpart.Equals("duration", StringComparison.Ordinal) ||
                                declToTraverse.localpart.Equals("yearMonthDuration", StringComparison.Ordinal) ||
                                declToTraverse.localpart.Equals("dayTimeDuration", StringComparison.Ordinal)) {
                            return null;
                        }
                    }
                    SchemaGrammar s4s = SchemaGrammar.GetS4SGrammar(fSchemaVersion);
                    object retObj3 = s4s.GetGlobalTypeDecl(declToTraverse.localpart);
                    if (retObj3 != null)
                        return retObj3;
                }
            }

            // XML Schema 1.1 allows reference to xsi attributes
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1 &&
                    declType == ATTRIBUTE_TYPE &&
                    declToTraverse.uri == SchemaSymbols.URI_XSI) {
                SchemaGrammar xsiGrammar = SchemaGrammar.GetXSIGrammar(fSchemaVersion);
                object retObj1 = xsiGrammar.GetGlobalAttributeDecl(declToTraverse.localpart);
                if (retObj1 != null) {
                    return retObj1;
                }
            }

            // now check whether this document can access the requsted namespace
            if (!currSchema.IsAllowedNS(declToTraverse.uri)) {
                // cannot get to this schema from the one containing the requesting decl
                if (currSchema.NeedReportTNSError(declToTraverse.uri)) {
                    string code = declToTraverse.uri == null ? "src-resolve.4.1" : "src-resolve.4.2";
                    ReportSchemaError(code, new object[]{fDoc2SystemId[currSchema.fSchemaElement], declToTraverse.uri, declToTraverse.rawname}, elmNode);
                }
                // Recover and continue to look for the component.
                // return null;
            }

            // check whether there is grammar for the requested namespace
            SchemaGrammar sGrammar = fGrammarBucket.GetGrammar(declToTraverse.uri);
            if (sGrammar == null) {
                if (NeedReportTNSError(declToTraverse.uri))
                    ReportSchemaError("src-resolve", new object[]{declToTraverse.rawname, COMP_TYPE[declType]}, elmNode);
                return null;
            }

            // if there is such grammar, check whether the requested component is in the grammar
            object retObj = GetGlobalDeclFromGrammar(sGrammar, declType, declToTraverse.localpart);
            string declKey = declToTraverse.uri == null? ","+declToTraverse.localpart:
                declToTraverse.uri+","+declToTraverse.localpart;

            // if the component is parsed, return it
            if (!fTolerateDuplicates) {
                if (retObj != null) {
                    return retObj;
                }
            }
            else {
                object retObj2 = GetGlobalDecl(declKey, declType);
                if (retObj2 != null) {
                    return retObj2;
                }
            }

            XSDocumentInfo schemaWithDecl = null;
            Element decl = null;
            XSDocumentInfo declDoc = null;

            // the component is not parsed, try to find a DOM element for it
            switch (declType) {
            case ATTRIBUTE_TYPE :
                decl = (Element)fUnparsedAttributeRegistry[declKey];
                declDoc = (XSDocumentInfo)fUnparsedAttributeRegistrySub[declKey];
                break;
            case ATTRIBUTEGROUP_TYPE :
                decl = (Element)fUnparsedAttributeGroupRegistry[declKey];
                declDoc = (XSDocumentInfo)fUnparsedAttributeGroupRegistrySub[declKey];
                break;
            case ELEMENT_TYPE :
                decl = (Element)fUnparsedElementRegistry[declKey];
                declDoc = (XSDocumentInfo)fUnparsedElementRegistrySub[declKey];
                break;
            case GROUP_TYPE :
                decl = (Element)fUnparsedGroupRegistry[declKey];
                declDoc = (XSDocumentInfo)fUnparsedGroupRegistrySub[declKey];
                break;
            case IDENTITYCONSTRAINT_TYPE :
                decl = (Element)fUnparsedIdentityConstraintRegistry[declKey];
                declDoc = (XSDocumentInfo)fUnparsedIdentityConstraintRegistrySub[declKey];
                break;
            case NOTATION_TYPE :
                decl = (Element)fUnparsedNotationRegistry[declKey];
                declDoc = (XSDocumentInfo)fUnparsedNotationRegistrySub[declKey];
                break;
            case TYPEDECL_TYPE :
                decl = (Element)fUnparsedTypeRegistry[declKey];
                declDoc = (XSDocumentInfo)fUnparsedTypeRegistrySub[declKey];
                break;
            default:
                ReportSchemaError("Internal-Error", new object [] {"XSDHandler asked to locate component of type " + declType + "; it does not recognize this type!"}, elmNode);
                break; // PORT: Java falls out of the switch
            }

            // no DOM element found, so the component can't be located
            if (decl == null) {
                if (retObj == null) {
                    ReportSchemaError("src-resolve", new object[]{declToTraverse.rawname, COMP_TYPE[declType]}, elmNode);
                }
                return retObj;
            }

            // get the schema doc containing the component to be parsed
            // it should always return non-null value, but since null-checking
            // comes for free, let's be safe and check again
            schemaWithDecl = FindXSDocumentForDecl(currSchema, decl, declDoc);
            if (schemaWithDecl == null) {
                // cannot get to this schema from the one containing the requesting decl
                if (retObj == null) {
                    string code = declToTraverse.uri == null ? "src-resolve.4.1" : "src-resolve.4.2";
                    ReportSchemaError(code, new object[]{fDoc2SystemId[currSchema.fSchemaElement], declToTraverse.uri, declToTraverse.rawname}, elmNode);
                }
                return retObj;
            }

            // a component is hidden, meaning either it's traversed, or being traversed.
            // but we didn't find it in the grammar, so it's the latter case, and
            // a circular reference. error!
            if (DOMUtil.IsHidden(decl, fHiddenNodes)) {
                if (retObj == null) {
                    string code = CIRCULAR_CODES[declType];
                    if (declType == TYPEDECL_TYPE) {
                        if (SchemaSymbols.ELT_COMPLEXTYPE.Equals(DOMUtil.GetLocalName(decl), StringComparison.Ordinal)) {
                            code = "ct-props-correct.3";
                        }
                    }
                    // decl must not be null if we're here...
                    ReportSchemaError(code, new object [] {declToTraverse.prefix+":"+declToTraverse.localpart}, elmNode);
                }
                return retObj;
            }

            return TraverseGlobalDecl(declType, decl, schemaWithDecl, sGrammar);
        }

        // getGlobalDecl(XSDocumentInfo, int, QName):  Object
        
        // If we are tolerating duplicate declarations and allowing namespace growth
        // use the declaration from the current schema load (if it exists)
        protected internal virtual object GetGlobalDecl(string declKey, int declType)
        {
            object retObj = null;

            switch (declType) {
            case ATTRIBUTE_TYPE :
                retObj = GetGlobalAttributeDecl(declKey);
                break;
            case ATTRIBUTEGROUP_TYPE :
                retObj = GetGlobalAttributeGroupDecl(declKey);
                break;
            case ELEMENT_TYPE :
                retObj = GetGlobalElementDecl(declKey);
                break;
            case GROUP_TYPE :
                retObj = GetGlobalGroupDecl(declKey);
                break;
            case IDENTITYCONSTRAINT_TYPE :
                retObj = GetIDConstraintDecl(declKey);
                break;
            case NOTATION_TYPE :
                retObj = GetGlobalNotationDecl(declKey);
                break;
            case TYPEDECL_TYPE :
                retObj = GetGlobalTypeDecl(declKey);
                break;
            }

            return retObj;
        }

        protected internal virtual object GetGlobalDeclFromGrammar(SchemaGrammar sGrammar, int declType, string localpart)
        {
            object retObj = null;

            switch (declType) {
            case ATTRIBUTE_TYPE :
                retObj = sGrammar.GetGlobalAttributeDecl(localpart);
                break;
            case ATTRIBUTEGROUP_TYPE :
                retObj = sGrammar.GetGlobalAttributeGroupDecl(localpart);
                break;
            case ELEMENT_TYPE :
                retObj = sGrammar.GetGlobalElementDecl(localpart);
                break;
            case GROUP_TYPE :
                retObj = sGrammar.GetGlobalGroupDecl(localpart);
                break;
            case IDENTITYCONSTRAINT_TYPE :
                retObj = sGrammar.GetIDConstraintDecl(localpart);
                break;
            case NOTATION_TYPE :
                retObj = sGrammar.GetGlobalNotationDecl(localpart);
                break;
            case TYPEDECL_TYPE :
                retObj = sGrammar.GetGlobalTypeDecl(localpart);
                break;
            }

            return retObj;
        }

        protected internal virtual object GetGlobalDeclFromGrammar(SchemaGrammar sGrammar, int declType, string localpart, string schemaLoc)
        {
            object retObj = null;

            switch (declType) {
            case ATTRIBUTE_TYPE :
                retObj = sGrammar.GetGlobalAttributeDecl(localpart, schemaLoc);
                break;
            case ATTRIBUTEGROUP_TYPE :
                retObj = sGrammar.GetGlobalAttributeGroupDecl(localpart, schemaLoc);
                break;
            case ELEMENT_TYPE :
                retObj = sGrammar.GetGlobalElementDecl(localpart, schemaLoc);
                break;
            case GROUP_TYPE :
                retObj = sGrammar.GetGlobalGroupDecl(localpart, schemaLoc);
                break;
            case IDENTITYCONSTRAINT_TYPE :
                retObj = sGrammar.GetIDConstraintDecl(localpart, schemaLoc);
                break;
            case NOTATION_TYPE :
                retObj = sGrammar.GetGlobalNotationDecl(localpart, schemaLoc);
                break;
            case TYPEDECL_TYPE :
                retObj = sGrammar.GetGlobalTypeDecl(localpart, schemaLoc);
                break;
            }

            return retObj;
        }

        protected internal virtual object TraverseGlobalDecl(int declType, Element decl, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {
            object retObj = null;

            DOMUtil.SetHidden(decl, fHiddenNodes);
            SchemaNamespaceSupport nsSupport = null;
            // if the parent is <redefine> use the namespace delcs for it.
            Element parent = DOMUtil.GetParent(decl);
            if (DOMUtil.GetLocalName(parent).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal))
                nsSupport = (SchemaNamespaceSupport)fRedefine2NSSupport[parent];
            // back up the current SchemaNamespaceSupport, because we need to provide
            // a fresh one to the traverseGlobal methods.
            schemaDoc.BackupNSSupport(nsSupport);

            // traverse the referenced global component
            switch (declType) {
            case TYPEDECL_TYPE :
                if (DOMUtil.GetLocalName(decl).Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) {
                    retObj = fComplexTypeTraverser.TraverseGlobal(decl, schemaDoc, grammar);
                }
                else {
                    retObj = fSimpleTypeTraverser.TraverseGlobal(decl, schemaDoc, grammar);
                }
                break;
            case ATTRIBUTE_TYPE :
                retObj = fAttributeTraverser.TraverseGlobal(decl, schemaDoc, grammar);
                break;
            case ELEMENT_TYPE :
                retObj = fElementTraverser.TraverseGlobal(decl, schemaDoc, grammar);
                break;
            case ATTRIBUTEGROUP_TYPE :
                retObj = fAttributeGroupTraverser.TraverseGlobal(decl, schemaDoc, grammar);
                break;
            case GROUP_TYPE :
                retObj = fGroupTraverser.TraverseGlobal(decl, schemaDoc, grammar);
                break;
            case NOTATION_TYPE :
                retObj = fNotationTraverser.Traverse(decl, schemaDoc, grammar);
                break;
            case IDENTITYCONSTRAINT_TYPE :
                // identity constraints should have been parsed already...
                // we should never get here
                break;
            }

            // restore the previous SchemaNamespaceSupport, so that the caller can get
            // proper namespace binding.
            schemaDoc.RestoreNSSupport();

            return retObj;
        }

        public virtual string SchemaDocument2SystemId(XSDocumentInfo schemaDoc)
        {
            return (string)fDoc2SystemId[schemaDoc.fSchemaElement];
        }

        // This method determines whether there is a group
        // (attributeGroup) which the given one has redefined by
        // restriction.  If so, it returns it; else it returns null.
        // @param type:  whether what's been redefined is an
        // attributeGroup or a group;
        // @param name:  the QName of the component doing the redefining.
        // @param currSchema:  schema doc in which the redefining component lives.
        // @return:  Object representing decl redefined if present, null
        // otherwise.
        internal virtual object GetGrpOrAttrGrpRedefinedByRestriction(int type, QName name, XSDocumentInfo currSchema, Element elmNode)
        {
            string realName = name.uri != null?name.uri+","+name.localpart:
                ","+name.localpart;
            string nameToFind = null;
            switch (type) {
            case ATTRIBUTEGROUP_TYPE:
                nameToFind = (string)fRedefinedRestrictedAttributeGroupRegistry[realName];
                break;
            case GROUP_TYPE:
                nameToFind = (string)fRedefinedRestrictedGroupRegistry[realName];
                break;
            default:
                return null;
            }
            if (nameToFind == null) return null;
            int commaPos = nameToFind.IndexOf(",", StringComparison.Ordinal);
            QName qNameToFind = new QName(XMLSymbols.EMPTY_STRING, nameToFind.Substring(commaPos+1),
                    nameToFind.Substring(commaPos), (commaPos == 0)? null : nameToFind.Substring(0, commaPos));
            object retObj = GetGlobalDecl(currSchema, type, qNameToFind, elmNode);
            if(retObj == null) {
                switch (type) {
                case ATTRIBUTEGROUP_TYPE:
                    ReportSchemaError("src-redefine.7.2.1", new object []{name.localpart}, elmNode);
                    break;
                case GROUP_TYPE:
                    ReportSchemaError("src-redefine.6.2.1", new object []{name.localpart}, elmNode);
                    break;
                }
                return null;
            }
            return retObj;
        }

        // getGrpOrAttrGrpRedefinedByRestriction(int, QName, XSDocumentInfo):  Object
        
        // Since ID constraints can occur in local elements, unless we
        // wish to completely traverse all our DOM trees looking for ID
        // constraints while we're building our global name registries,
        // which seems terribly inefficient, we need to resolve keyrefs
        // after all parsing is complete.  This we can simply do by running through
        // fIdentityConstraintRegistry and calling traverseKeyRef on all
        // of the KeyRef nodes.  This unfortunately removes this knowledge
        // from the elementTraverser class (which must ignore keyrefs),
        // but there seems to be no efficient way around this...
        protected internal virtual void ResolveKeyRefs()
        {
            for (int i=0; i<fKeyrefStackPos; i++) {
                XSDocumentInfo keyrefSchemaDoc = fKeyrefsMapXSDocumentInfo[i];
                keyrefSchemaDoc.fNamespaceSupport.MakeGlobal();
                keyrefSchemaDoc.fNamespaceSupport.SetEffectiveContext( fKeyrefNamespaceContext[i] );
                SchemaGrammar keyrefGrammar = fGrammarBucket.GetGrammar(keyrefSchemaDoc.fTargetNamespace);
                // need to set <keyref> to hidden before traversing it,
                // because it has global scope
                DOMUtil.SetHidden(fKeyrefs[i], fHiddenNodes);
                fKeyrefTraverser.Traverse(fKeyrefs[i], fKeyrefElems[i], keyrefSchemaDoc, keyrefGrammar);
            }
        }

        // end resolveKeyRefs
        
        //  In xsd 1.1, identity constraint declarations can refer to other identity constraints.
        // Because we do not wish to traverse all our DOM trees looking for ID constraints while
        // we're building our global name registries, we need to resolve identity constraint
        // referrals after all named identity constraints parsing have been complete.
        protected internal virtual void ResolveIdentityConstraintReferrals()
        {
            for (int i=0; i<fICReferralStackPos; i++) {
                XSDocumentInfo icReferralSchemaDoc = fICReferralsMapXSDocumentInfo[i];
                icReferralSchemaDoc.fNamespaceSupport.MakeGlobal();
                icReferralSchemaDoc.fNamespaceSupport.SetEffectiveContext( fICReferralNamespaceContext[i] );
                SchemaGrammar icReferralGrammar = fGrammarBucket.GetGrammar(icReferralSchemaDoc.fTargetNamespace);
                // need to set the identity constraint to hidden before traversing it,
                // because it has global scope
                DOMUtil.SetHidden(fICReferrals[i], fHiddenNodes);
                // using the uniqueOrKey traverser to access the method located in abstractIDConstraintTraverser
                fUniqueOrKeyTraverser.TraverseIdentityConstraintReferral(fICReferrals[i], fICReferralElems[i], icReferralSchemaDoc, icReferralGrammar);
            }
        }

        // end resolveIdentityConstraintReferrals
        
        // an accessor method.  Just makes sure callers
        // who want the Identity constraint registry vaguely know what they're about.
        protected internal virtual Hashtable IDRegistry
        {
            get
            {
                return fUnparsedIdentityConstraintRegistry;
            }
        }

        // an accessor method.
        protected internal virtual Hashtable IDRegistry_sub
        {
            get
            {
                return fUnparsedIdentityConstraintRegistrySub;
            }
        }

        // This method squirrels away <keyref> declarations--along with the element
        // decls and namespace bindings they might find handy.
        protected internal virtual void StoreKeyRef(Element keyrefToStore, XSDocumentInfo schemaDoc, XSElementDecl currElemDecl)
        {
            string keyrefName = DOMUtil.GetAttrValue(keyrefToStore, SchemaSymbols.ATT_NAME);
            if (keyrefName.Length != 0) {
                string keyrefQName = schemaDoc.fTargetNamespace == null?
                        "," + keyrefName: schemaDoc.fTargetNamespace+","+keyrefName;
                CheckForDuplicateNames(keyrefQName, IDENTITYCONSTRAINT_TYPE, fUnparsedIdentityConstraintRegistry, fUnparsedIdentityConstraintRegistrySub, keyrefToStore, schemaDoc);
            }
            // now set up all the registries we'll need...

            // check array sizes
            if (fKeyrefStackPos == fKeyrefs.Length) {
                Element [] elemArray = new Element [fKeyrefStackPos + INC_KEYREF_STACK_AMOUNT];
                Array.Copy(fKeyrefs, 0, elemArray, 0, fKeyrefStackPos);
                fKeyrefs = elemArray;
                XSElementDecl [] declArray = new XSElementDecl [fKeyrefStackPos + INC_KEYREF_STACK_AMOUNT];
                Array.Copy(fKeyrefElems, 0, declArray, 0, fKeyrefStackPos);
                fKeyrefElems = declArray;
                string[][] stringArray = new string [fKeyrefStackPos + INC_KEYREF_STACK_AMOUNT][];
                Array.Copy(fKeyrefNamespaceContext, 0, stringArray, 0, fKeyrefStackPos);
                fKeyrefNamespaceContext = stringArray;

                XSDocumentInfo [] xsDocumentInfo = new XSDocumentInfo [fKeyrefStackPos + INC_KEYREF_STACK_AMOUNT];
                Array.Copy(fKeyrefsMapXSDocumentInfo, 0, xsDocumentInfo, 0, fKeyrefStackPos);
                fKeyrefsMapXSDocumentInfo = xsDocumentInfo;

            }
            fKeyrefs[fKeyrefStackPos] = keyrefToStore;
            fKeyrefElems[fKeyrefStackPos] = currElemDecl;
            fKeyrefNamespaceContext[fKeyrefStackPos] = schemaDoc.fNamespaceSupport.EffectiveLocalContext;

            fKeyrefsMapXSDocumentInfo[fKeyrefStackPos++] = schemaDoc;
        }

        // storeKeyref (Element, XSDocumentInfo, XSElementDecl): void
        
        //  This method squirrels away referral identity cosntraint declarations (for xsd 1.1) along with the element
        // decls and namespace bindings they might find handy.
        protected internal virtual void StoreIdentityConstraintReferral(Element icToStore, XSDocumentInfo schemaDoc, XSElementDecl currElemDecl)
        {
            // set up all the registries we'll need...
            if (fICReferralStackPos == fICReferrals.Length) {
                Element [] elemArray = new Element [fICReferralStackPos + INC_IC_REFERRAL_STACK_AMOUNT];
                Array.Copy(fICReferrals, 0, elemArray, 0, fICReferralStackPos);
                fICReferrals = elemArray;
                XSElementDecl [] declArray = new XSElementDecl [fICReferralStackPos + INC_IC_REFERRAL_STACK_AMOUNT];
                Array.Copy(fICReferralElems, 0, declArray, 0, fICReferralStackPos);
                fICReferralElems = declArray;
                string[][] stringArray = new string [fICReferralStackPos + INC_IC_REFERRAL_STACK_AMOUNT][];
                Array.Copy(fICReferralNamespaceContext, 0, stringArray, 0, fICReferralStackPos);
                fICReferralNamespaceContext = stringArray;

                XSDocumentInfo [] xsDocumentInfo = new XSDocumentInfo [fICReferralStackPos + INC_IC_REFERRAL_STACK_AMOUNT];
                Array.Copy(fICReferralsMapXSDocumentInfo, 0, xsDocumentInfo, 0, fICReferralStackPos);
                fICReferralsMapXSDocumentInfo = xsDocumentInfo;
            }
            fICReferrals[fICReferralStackPos] = icToStore;
            fICReferralElems[fICReferralStackPos] = currElemDecl;
            fICReferralNamespaceContext[fICReferralStackPos] = schemaDoc.fNamespaceSupport.EffectiveLocalContext;
            fICReferralsMapXSDocumentInfo[fICReferralStackPos++] = schemaDoc;
        }

        // storeIdentityConstraintReferral (Element, XSDocumentInfo, XSElementDecl): void
        /// <summary>
        /// resolveSchema method is responsible for resolving location of the schema (using XMLEntityResolver),
        /// and if it was succefully resolved getting the schema Document.
        /// </summary>
        /// <param name="desc"></param>
        /// <param name="mustResolve"></param>
        /// <param name="referElement"></param>
        /// <returns>A schema Element or null.</returns>
        private Element ResolveSchema(XSDDescription desc, bool mustResolve, Element referElement, bool usePairs)
        {
            XMLInputSource schemaSource = null;
            try {
                IDictionary pairs = usePairs ? fLocationPairs : EMPTY_TABLE;
                schemaSource = XMLSchemaLoader.ResolveDocument(desc, pairs, fEntityResolver);
            }
            catch (IOException) {
                if (mustResolve) {
                    ReportSchemaError("schema_reference.4",
                            new object[]{desc.LocationHints[0]},
                            referElement);
                }
                else {
                    ReportSchemaWarning("schema_reference.4",
                            new object[]{desc.LocationHints[0]},
                            referElement);
                }
            }
            if (schemaSource is DOMInputSource) {
                return GetSchemaDocument(desc.TargetNamespace, (DOMInputSource) schemaSource, mustResolve, desc.ContextType, referElement);
            } // DOMInputSource
            else if (schemaSource is SAXInputSource) {
                return GetSchemaDocument(desc.TargetNamespace, (SAXInputSource) schemaSource, mustResolve, desc.ContextType, referElement);
            } // SAXInputSource
            else if (schemaSource is StAXInputSource) {
                return GetSchemaDocument(desc.TargetNamespace, (StAXInputSource) schemaSource, mustResolve, desc.ContextType, referElement);
            } // StAXInputSource
            else if (schemaSource is XSInputSource) {
                return GetSchemaDocument((XSInputSource) schemaSource, desc);
            } // XSInputSource
            return GetSchemaDocument(desc.TargetNamespace, schemaSource, mustResolve, desc.ContextType, referElement);
        }

        // getSchema(String, String, String, boolean, short):  Document
        private Element ResolveSchema(XMLInputSource schemaSource, XSDDescription desc, bool mustResolve, Element referElement)
        {

            if (schemaSource is DOMInputSource) {
                return GetSchemaDocument(desc.TargetNamespace, (DOMInputSource) schemaSource, mustResolve, desc.ContextType, referElement);
            } // DOMInputSource
            else if (schemaSource is SAXInputSource) {
                return GetSchemaDocument(desc.TargetNamespace, (SAXInputSource) schemaSource, mustResolve, desc.ContextType, referElement);
            } // SAXInputSource
            else if (schemaSource is StAXInputSource) {
                return GetSchemaDocument(desc.TargetNamespace, (StAXInputSource) schemaSource, mustResolve, desc.ContextType, referElement);
            } // StAXInputSource
            else if (schemaSource is XSInputSource) {
                return GetSchemaDocument((XSInputSource) schemaSource, desc);
            } // XSInputSource
            return GetSchemaDocument(desc.TargetNamespace, schemaSource, mustResolve, desc.ContextType, referElement);
        }

        private XMLInputSource ResolveSchemaSource(XSDDescription desc, bool mustResolve, Element referElement, bool usePairs)
        {

            XMLInputSource schemaSource = null;
            try {
                IDictionary pairs = usePairs ? fLocationPairs : EMPTY_TABLE;
                schemaSource = XMLSchemaLoader.ResolveDocument(desc, pairs, fEntityResolver);
            }
            catch (IOException) {
                if (mustResolve) {
                    ReportSchemaError("schema_reference.4",
                            new object[]{desc.LocationHints[0]},
                            referElement);
                }
                else {
                    ReportSchemaWarning("schema_reference.4",
                            new object[]{desc.LocationHints[0]},
                            referElement);
                }
            }

            return schemaSource;
        }

        /// <summary>getSchemaDocument method uses XMLInputSource to parse a schema document.</summary>
        /// <param name="schemaNamespace"></param>
        /// <param name="schemaSource"></param>
        /// <param name="mustResolve"></param>
        /// <param name="referType"></param>
        /// <param name="referElement"></param>
        /// <returns>A schema Element.</returns>
        private Element GetSchemaDocument(string schemaNamespace, XMLInputSource schemaSource, bool mustResolve, short referType, Element referElement)
        {

            bool hasInput = true;
            IOException exception = null;
            // contents of this method will depend on the system we adopt for entity resolution--i.e., XMLEntityHandler, EntityHandler, etc.
            Element schemaElement = null;
            try {
                // when the system id and byte stream and character stream
                // of the input source are all null, it's
                // impossible to find the schema document. so we skip in
                // this case. otherwise we'll receive some NPE or
                // file not found errors. but schemaHint=="" is perfectly
                // legal for import.
                if (schemaSource != null &&
                        (schemaSource.SystemId != null ||
                                schemaSource.ByteStream != null ||
                                schemaSource.CharacterStream != null)) {

                    // When the system id of the input source is used, first try to
                    // expand it, and check whether the same document has been
                    // parsed before. If so, return the document corresponding to
                    // that system id.
                    XSDKey key = null;
                    string schemaId = null;
                    if (referType != XSDDescription.CONTEXT_PREPARSE){
                        schemaId = XMLEntityManager.ExpandSystemId(schemaSource.SystemId, schemaSource.BaseSystemId, false);
                        key = new XSDKey(schemaId, referType, schemaNamespace);
                        if((schemaElement = (Element)fTraversed[key]) != null) {
                            fLastSchemaWasDuplicate = true;
                            return schemaElement;
                        }
                    }

                    fSchemaParser.Parse(schemaSource);
                    Document schemaDocument = fSchemaParser.Document;
                    schemaElement = schemaDocument != null ? DOMUtil.GetRoot(schemaDocument) : null;
                    return GetSchemaDocument0(key, schemaId, schemaElement,
                            fSchemaVersion == Constants.SCHEMA_VERSION_1_1
                                ? fSchemaParser.GetProperty(DATATYPE_XML_VERSION) : null);
                }
                else {
                    hasInput = false;
                }
            }
            catch (IOException ex) {
                exception = ex;
            }
            return GetSchemaDocument1(mustResolve, hasInput, schemaSource, referElement, exception);
        }

        // getSchemaDocument(String, XMLInputSource, boolean, short, Element): Element
        /// <summary>getSchemaDocument method uses SAXInputSource to parse a schema document.</summary>
        /// <param name="schemaNamespace"></param>
        /// <param name="schemaSource"></param>
        /// <param name="mustResolve"></param>
        /// <param name="referType"></param>
        /// <param name="referElement"></param>
        /// <returns>A schema Element.</returns>
        private Element GetSchemaDocument(string schemaNamespace, SAXInputSource schemaSource, bool mustResolve, short referType, Element referElement)
        {
            XMLReader parser = schemaSource.XMLReader;
            InputSource inputSource = schemaSource.InputSource;
            bool hasInput = true;
            IOException exception = null;
            Element schemaElement = null;
            try {
                if (inputSource != null &&
                        (inputSource.SystemId != null ||
                         inputSource.ByteStream != null ||
                         inputSource.CharacterStream != null)) {

                    // check whether the same document has been parsed before.
                    // If so, return the document corresponding to that system id.
                    XSDKey key = null;
                    string schemaId = null;
                    if (referType != XSDDescription.CONTEXT_PREPARSE) {
                        schemaId = XMLEntityManager.ExpandSystemId(inputSource.SystemId, schemaSource.BaseSystemId, false);
                        key = new XSDKey(schemaId, referType, schemaNamespace);
                        if ((schemaElement = (Element) fTraversed[key]) != null) {
                            fLastSchemaWasDuplicate = true;
                            return schemaElement;
                        }
                    }

                    bool namespacePrefixes = false;
                    if (parser != null) {
                        try {
                            namespacePrefixes = parser.GetFeature(NAMESPACE_PREFIXES);
                        }
                        catch (SAXException) {}
                    }
                    else {
                        try {
                            parser = XMLReaderFactory.CreateXMLReader();
                        }
                        // If something went wrong with the factory
                        // just use our own SAX parser.
                        catch (SAXException) {
                            parser = new SAXParser();
                        }
                        try {
                            parser.SetFeature(NAMESPACE_PREFIXES, true);
                            namespacePrefixes = true;
                            // If this is a Xerces SAX parser set the security manager if there is one
                            if (parser is SAXParser) {
                                object securityManager = fSchemaParser.GetProperty(SECURITY_MANAGER);
                                if (securityManager != null) {
                                    parser.SetProperty(SECURITY_MANAGER, securityManager);
                                }
                            }
                        }
                        catch (SAXException) {}
                    }
                    // If XML names and Namespace URIs are already internalized we
                    // can avoid running them through the SymbolTable.
                    bool stringsInternalized = false;
                    try {
                        stringsInternalized = parser.GetFeature(STRING_INTERNING);
                    }
                    catch (SAXException) {
                        // The feature isn't recognized or getting it is not supported.
                        // In either case, assume that strings are not internalized.
                    }
                    if (fXSContentHandler == null) {
                        fXSContentHandler = new SchemaContentHandler();
                    }
                    fXSContentHandler.Reset(fSchemaParser, fSymbolTable,
                            namespacePrefixes, stringsInternalized);
                    parser.ContentHandler = fXSContentHandler;
                    parser.ErrorHandler = fErrorReporter.SAXErrorHandler;

                    parser.Parse(inputSource);
                    // Disconnect the schema loader and other objects from the XMLReader
                    try {
                        parser.ContentHandler = null;
                        parser.ErrorHandler = null;
                    }
                    // Ignore any exceptions thrown by the XMLReader. Old versions of SAX
                    // required an XMLReader to throw a NullPointerException if an attempt
                    // to set a handler to null was made.
                    catch (Exception) {}

                    Document schemaDocument = fXSContentHandler.Document;
                    schemaElement = schemaDocument != null ? DOMUtil.GetRoot(schemaDocument) : null;
                    return GetSchemaDocument0(key, schemaId, schemaElement,
                            fSchemaVersion == Constants.SCHEMA_VERSION_1_1
                                ? fSchemaParser.GetProperty(DATATYPE_XML_VERSION) : null);
                }
                else {
                    hasInput = false;
                }
            }
            catch (SAXParseException spe) {
                throw SAX2XNIUtil.CreateXMLParseException0(spe);
            }
            catch (SAXException se) {
                throw SAX2XNIUtil.CreateXNIException0(se);
            }
            catch (IOException ioe) {
                exception = ioe;
            }
            return GetSchemaDocument1(mustResolve, hasInput, schemaSource, referElement, exception);
        }

        // getSchemaDocument(String, SAXInputSource, boolean, short, Element): Element
        /// <summary>getSchemaDocument method uses DOMInputSource to parse a schema document.</summary>
        /// <param name="schemaNamespace"></param>
        /// <param name="schemaSource"></param>
        /// <param name="mustResolve"></param>
        /// <param name="referType"></param>
        /// <param name="referElement"></param>
        /// <returns>A schema Element.</returns>
        private Element GetSchemaDocument(string schemaNamespace, DOMInputSource schemaSource, bool mustResolve, short referType, Element referElement)
        {
            bool hasInput = true;
            IOException exception = null;
            Element schemaElement = null;
            Element schemaRootElement = null;

            Node node = schemaSource.Node;
            short nodeType = -1;
            if (node != null) {
                nodeType = node.NodeType;
                if (nodeType == NodeConstants.DOCUMENT_NODE) {
                    schemaRootElement = DOMUtil.GetRoot((Document) node);
                }
                else if (nodeType == NodeConstants.ELEMENT_NODE) {
                    schemaRootElement = (Element) node;
                }
            }

            try {
                if (schemaRootElement != null) {
                    // check whether the same document has been parsed before.
                    // If so, return the document corresponding to that system id.
                    XSDKey key = null;
                    string schemaId = null;
                    if (referType != XSDDescription.CONTEXT_PREPARSE) {
                        schemaId = XMLEntityManager.ExpandSystemId(schemaSource.SystemId, schemaSource.BaseSystemId, false);
                        bool isDocument = (nodeType == NodeConstants.DOCUMENT_NODE);
                        if (!isDocument) {
                            Node parent = schemaRootElement.ParentNode;
                            if (parent != null) {
                                isDocument = (parent.NodeType == NodeConstants.DOCUMENT_NODE);
                            }
                        }
                        if (isDocument) {
                            key = new XSDKey(schemaId, referType, schemaNamespace);
                            if ((schemaElement = (Element) fTraversed[key]) != null) {
                                fLastSchemaWasDuplicate = true;
                                return schemaElement;
                            }
                        }
                    }

                    schemaElement = schemaRootElement;
                    return GetSchemaDocument0(key, schemaId, schemaElement, null);
                }
                else {
                    hasInput = false;
                }
            }
            catch (IOException ioe) {
                exception = ioe;
            }
            return GetSchemaDocument1(mustResolve, hasInput, schemaSource, referElement, exception);
        }

        // getSchemaDocument(String, DOMInputSource, boolean, short, Element): Element
        /// <summary>getSchemaDocument method uses StAXInputSource to parse a schema document.</summary>
        /// <param name="schemaNamespace"></param>
        /// <param name="schemaSource"></param>
        /// <param name="mustResolve"></param>
        /// <param name="referType"></param>
        /// <param name="referElement"></param>
        /// <returns>A schema Element.</returns>
        private Element GetSchemaDocument(string schemaNamespace, StAXInputSource schemaSource, bool mustResolve, short referType, Element referElement)
        {
            IOException exception = null;
            Element schemaElement = null;
            try {
                bool consumeRemainingContent = schemaSource.ShouldConsumeRemainingContent();
                XMLStreamReader streamReader = schemaSource.XMLStreamReader;
                XMLEventReader eventReader = schemaSource.XMLEventReader;

                // check whether the same document has been parsed before.
                // If so, return the document corresponding to that system id.
                XSDKey key = null;
                string schemaId = null;
                if (referType != XSDDescription.CONTEXT_PREPARSE) {
                    schemaId = XMLEntityManager.ExpandSystemId(schemaSource.SystemId, schemaSource.BaseSystemId, false);
                    bool isDocument = consumeRemainingContent;
                    if (!isDocument) {
                        if (streamReader != null) {
                            isDocument = (streamReader.EventType == XMLStreamConstants.START_DOCUMENT);
                        }
                        else {
                            isDocument = eventReader.Peek().IsStartDocument;
                        }
                    }
                    if (isDocument) {
                        key = new XSDKey(schemaId, referType, schemaNamespace);
                        if ((schemaElement = (Element) fTraversed[key]) != null) {
                            fLastSchemaWasDuplicate = true;
                            return schemaElement;
                        }
                    }
                }

                if (fStAXSchemaParser == null) {
                    fStAXSchemaParser = new StAXSchemaParser();
                }
                fStAXSchemaParser.Reset(fSchemaParser, fSymbolTable);

                if (streamReader != null) {
                    fStAXSchemaParser.Parse(streamReader);
                    if (consumeRemainingContent) {
                        while (streamReader.HasNext()) {
                            streamReader.Next();
                        }
                    }
                }
                else {
                    fStAXSchemaParser.Parse(eventReader);
                    if (consumeRemainingContent) {
                        while (eventReader.HasNext()) {
                            eventReader.NextEvent();
                        }
                    }
                }
                Document schemaDocument = fStAXSchemaParser.Document;
                schemaElement = schemaDocument != null ? DOMUtil.GetRoot(schemaDocument) : null;
                return GetSchemaDocument0(key, schemaId, schemaElement,
                        fSchemaVersion == Constants.SCHEMA_VERSION_1_1
                            ? fSchemaParser.GetProperty(DATATYPE_XML_VERSION) : null);
            }
            catch (XMLStreamException e) {
                Exception t = e.NestedException;
                if (t is IOException) {
                    exception = (IOException) t;
                }
                else {
                    StAXLocationWrapper slw = new StAXLocationWrapper();
                    slw.Location = e.Location;
                    throw new XMLParseException(slw, e.Message, e);
                }
            }
            catch (IOException e) {
                exception = e;
            }
            return GetSchemaDocument1(mustResolve, true, schemaSource, referElement, exception);
        }

        // getSchemaDocument(String, StAXInputSource, boolean, short, Element): Element
        /// <summary>
        /// Code shared between the various getSchemaDocument() methods which
        /// stores mapping information for the document.
        /// </summary>
        private Element GetSchemaDocument0(XSDKey key, string schemaId, Element schemaElement, object datatypeXMLVersion)
        {
            // now we need to store the mapping information from system id
            // to the document. also from the document to the system id.
            if (schemaElement != null) {
                if (key != null) {
                    fTraversed[key] = schemaElement;
                }
                if (schemaId != null) {
                    fDoc2SystemId[schemaElement] = schemaId;
                }
                if (datatypeXMLVersion != null) {
                    fDoc2DatatypeXMLVersion[schemaElement] = datatypeXMLVersion;
                }
                fLastSchemaWasDuplicate = false;
            }
            else {
                fLastSchemaWasDuplicate = true;
            }
            return schemaElement;
        }

        // getSchemaDocument0(XSDKey, String, Element): Element
        /// <summary>Error handling code shared between the various getSchemaDocument() methods.</summary>
        private Element GetSchemaDocument1(bool mustResolve, bool hasInput, XMLInputSource schemaSource, Element referElement, IOException ioe)
        {
            // either an error occurred (exception), or empty input source was
            // returned, we need to report an error or a warning
            if (mustResolve) {
                if (hasInput) {
                    ReportSchemaError("schema_reference.4",
                            new object[]{schemaSource.SystemId},
                            referElement, ioe);
                }
                else {
                    ReportSchemaError("schema_reference.4",
                            new object[]{schemaSource == null ? "" : schemaSource.SystemId},
                            referElement, ioe);
                }
            }
            else if (hasInput) {
                ReportSchemaWarning("schema_reference.4",
                        new object[]{schemaSource.SystemId},
                        referElement, ioe);
            }

            fLastSchemaWasDuplicate = false;
            return null;
        }

        // getSchemaDocument1(boolean, boolean, XMLInputSource, Element): Element
        /// <summary>getSchemaDocument method uses XMLInputSource to parse a schema document.</summary>
        /// <param name="schemaNamespace"></param>
        /// <param name="schemaSource"></param>
        /// <param name="mustResolve"></param>
        /// <param name="referType"></param>
        /// <param name="referElement"></param>
        /// <returns>A schema Element.</returns>
        private Element GetSchemaDocument(XSInputSource schemaSource, XSDDescription desc)
        {

            SchemaGrammar[] grammars = schemaSource.Grammars;
            short referType = desc.ContextType;

            if (grammars != null && grammars.Length > 0) {
                ArrayList expandedGrammars = ExpandGrammars(grammars);
                // check for existing grammars in our bucket
                // and if there exist any, and namespace growth is
                // not enabled - we do nothing
                if (fNamespaceGrowth || !ExistingGrammars(expandedGrammars)) {
                    AddGrammars(expandedGrammars);
                    if (referType == XSDDescription.CONTEXT_PREPARSE) {
                        desc.TargetNamespace = grammars[0].TargetNamespace;
                    }
                }
            }
            else {
                XSObject[] components = schemaSource.Components;
                if (components != null && components.Length > 0) {
                    Hashtable importDependencies = new Hashtable();
                    ArrayList expandedComponents = ExpandComponents(components, importDependencies);
                    if (fNamespaceGrowth || CanAddComponents(expandedComponents)) {
                        AddGlobalComponents(expandedComponents, importDependencies);
                        if (referType == XSDDescription.CONTEXT_PREPARSE) {
                            desc.TargetNamespace = components[0].Namespace;
                        }
                    }
                }
            }
            return null;
        }

        // getSchemaDocument(String, XSInputSource, boolean, short, Element): Element
        private ArrayList ExpandGrammars(SchemaGrammar[] grammars)
        {
            ArrayList currGrammars = new ArrayList();

            for (int i=0; i<grammars.Length; i++) {
                if (!currGrammars.Contains(grammars[i])) {
                    currGrammars.Add(grammars[i]);
                }
            }

            // for all (recursively) imported grammars
            SchemaGrammar sg1, sg2;
            ArrayList gs;
            for (int i = 0; i < currGrammars.Count; i++) {
                // get the grammar
                sg1 = (SchemaGrammar)currGrammars[i];
                // we need to add grammars imported by sg1 too
                gs = sg1.ImportedGrammars;
                // for all grammars imported by sg2, but not in the vector
                // we add them to the vector
                if (gs == null) {
                    continue;
                }

                for (int j = gs.Count - 1; j >= 0; j--) {
                    sg2 = (SchemaGrammar)gs[j];
                    if (!currGrammars.Contains(sg2)) {
                        currGrammars.Add(sg2);
                    }
                }
            }

            return currGrammars;
        }

        private bool ExistingGrammars(IList grammars)
        {
            int length = grammars.Count;
            XSDDescription desc = new XSDDescription();

            for (int i=0; i < length; i++) {
                SchemaGrammar sg1 = (SchemaGrammar)grammars[i];
                desc.Namespace = sg1.TargetNamespace;

                SchemaGrammar sg2 = FindGrammar(desc, false);
                if (sg2 != null) {
                    return true;
                }
            }

            return false;
        }

        private bool CanAddComponents(IList components)
        {
            int size = components.Count;
            XSDDescription desc = new XSDDescription();
            for (int i=0; i<size; i++) {
                XSObject component = (XSObject) components[i];
                if (!CanAddComponent(component, desc)) {
                    return false;
                }
            }
            return true;
        }

        private bool CanAddComponent(XSObject component, XSDDescription desc)
        {
            desc.Namespace = component.Namespace;

            SchemaGrammar sg = FindGrammar(desc, false);
            if (sg == null) {
                return true;
            }
            else if (sg.IsImmutable) {
                return false;
            }

            short componentType = component.Type;
            string name = component.Name;

            switch (componentType) {
            case XSConstants.TYPE_DEFINITION :
                if (sg.GetGlobalTypeDecl(name) == component) {
                    return true;
                }
                break;
            case XSConstants.ATTRIBUTE_DECLARATION :
                if (sg.GetGlobalAttributeDecl(name) == component) {
                    return true;
                }
                break;
            case XSConstants.ATTRIBUTE_GROUP :
                if (sg.GetGlobalAttributeDecl(name) == component) {
                    return true;
                }
                break;
            case XSConstants.ELEMENT_DECLARATION :
                if (sg.GetGlobalElementDecl(name) == component) {
                    return true;
                }
                break;
            case XSConstants.MODEL_GROUP_DEFINITION :
                if (sg.GetGlobalGroupDecl(name) == component) {
                    return true;
                }
                break;
            case XSConstants.NOTATION_DECLARATION :
                if (sg.GetGlobalNotationDecl(name) == component) {
                    return true;
                }
                break;
            case XSConstants.IDENTITY_CONSTRAINT :
            case XSConstants.ATTRIBUTE_USE :
            default :
                return true;
            }
            return false;
        }

        private void AddGrammars(IList grammars)
        {
            int length = grammars.Count;
            XSDDescription desc = new XSDDescription();

            for (int i=0; i < length; i++) {
                SchemaGrammar sg1 = (SchemaGrammar)grammars[i];
                desc.Namespace = sg1.TargetNamespace;

                SchemaGrammar sg2 = FindGrammar(desc, fNamespaceGrowth);
                if (sg1 != sg2) {
                    AddGrammarComponents(sg1, sg2);
                }
            }
        }

        private void AddGrammarComponents(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            if (dstGrammar == null) {
                CreateGrammarFrom(srcGrammar);
                return;
            }

            SchemaGrammar tmpGrammar = dstGrammar;
            if (tmpGrammar.IsImmutable) {
                tmpGrammar = CreateGrammarFrom(dstGrammar);
            }

            // add any new locations
            AddNewGrammarLocations(srcGrammar, tmpGrammar);

            // add any new imported grammars
            AddNewImportedGrammars(srcGrammar, tmpGrammar);

            // add any new global components
            AddNewGrammarComponents(srcGrammar, tmpGrammar);
        }

        private SchemaGrammar CreateGrammarFrom(SchemaGrammar grammar)
        {
            SchemaGrammar newGrammar = new SchemaGrammar(grammar);
            fGrammarBucket.PutGrammar(newGrammar);
            // update all the grammars in the bucket to point to the new grammar.
            UpdateImportListWith(newGrammar);
            // update import list of the new grammar
            UpdateImportListFor(newGrammar);
            return newGrammar;
        }

        private void AddNewGrammarLocations(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            StringList locations = srcGrammar.DocumentLocations;
            int locSize = locations.Count;
            StringList locations2 = dstGrammar.DocumentLocations;

            for (int i=0; i<locSize; i++) {
                string loc = locations.Item(i);
                if (!locations2.Contains(loc)) {
                    dstGrammar.AddDocument(null, loc);
                }
            }
        }

        private void AddNewImportedGrammars(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            ArrayList src = srcGrammar.ImportedGrammars;
            if (src != null) {
                ArrayList dst = dstGrammar.ImportedGrammars;
                if (dst == null) {
                    dst = new();
                    dstGrammar.ImportedGrammars = dst;
                }
                int size = src.Count;
                for (int i=0; i<size; i++) {
                    SchemaGrammar sg = (SchemaGrammar) src[i];
                    // Can't use the object from the source import list directly.
                    // It's possible there is already a grammar with the same
                    // namespace in the bucket but a different object.
                    // This can happen if the bucket has grammar A1, and we try
                    // to add B and A2, where A2 imports B. When B is added, we
                    // create a new object B' and store it in the bucket. Then we
                    // try to merge A2 and A1. We can't use B. Need to get B' from
                    // the bucket and store it in A's import list.
                    SchemaGrammar sg1 = fGrammarBucket.GetGrammar(sg.TargetNamespace);
                    if (sg1 != null) {
                        sg = sg1;
                    }
                    if (!ContainedImportedGrammar(dst, sg)) {
                        dst.Add(sg);
                    }
                }
            }
        }

        private void UpdateImportList(IList importedSrc, IList importedDst)
        {
            int size = importedSrc.Count;

            for (int i=0; i<size; i++) {
                SchemaGrammar sg = (SchemaGrammar) importedSrc[i];
                if (!ContainedImportedGrammar(importedDst, sg)) {
                    importedDst.Add(sg);
                }
            }
        }

        private void AddNewGrammarComponents(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            dstGrammar.ResetComponents();
            AddGlobalElementDecls(srcGrammar, dstGrammar);
            AddGlobalAttributeDecls(srcGrammar, dstGrammar);
            AddGlobalAttributeGroupDecls(srcGrammar, dstGrammar);
            AddGlobalGroupDecls(srcGrammar, dstGrammar);
            AddGlobalTypeDecls(srcGrammar, dstGrammar);
            AddGlobalNotationDecls(srcGrammar, dstGrammar);
        }

        private void AddGlobalElementDecls(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            XSNamedMap components = srcGrammar.GetComponents(XSConstants.ELEMENT_DECLARATION);
            int len = components.Length;
            XSElementDecl srcDecl, dstDecl;

            // add global components
            for (int i=0; i<len; i++) {
                srcDecl = (XSElementDecl) components.Item(i);
                dstDecl = dstGrammar.GetGlobalElementDecl(srcDecl.Name);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalElementDecl(srcDecl);
                }
                else if (dstDecl != srcDecl){
                    // TODO: if not tolerating duplicate, generate an error message
                }
            }

            // add any extended (duplicate) global components
            ObjectList componentsExt = srcGrammar.GetComponentsExt(XSConstants.ELEMENT_DECLARATION);
            len = componentsExt.Length;

            for (int i=0; i<len; i+= 2) {
                string key = (string) componentsExt.Item(i);
                int index = key.IndexOf(',');
                string location = key.Substring(0, index);
                string name = key.Substring(index + 1, key.Length - (index + 1));

                srcDecl = (XSElementDecl)componentsExt.Item(i+1);
                dstDecl = dstGrammar.GetGlobalElementDecl(name, location);
                if ( dstDecl == null) {
                    dstGrammar.AddGlobalElementDecl(srcDecl, location);
                }
                else if (dstDecl != srcDecl){
                    // TODO: if not tolerating duplicate, generate an error message
                }
            }
        }

        private void AddGlobalAttributeDecls(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            XSNamedMap components = srcGrammar.GetComponents(XSConstants.ATTRIBUTE_DECLARATION);
            int len = components.Length;
            XSAttributeDecl srcDecl, dstDecl;

            // add global components
            for (int i=0; i<len; i++) {
                srcDecl = (XSAttributeDecl) components.Item(i);
                dstDecl = dstGrammar.GetGlobalAttributeDecl(srcDecl.Name);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalAttributeDecl(srcDecl);
                }
                else if (dstDecl != srcDecl && !fTolerateDuplicates) {
                    ReportSharingError(srcDecl.Namespace, srcDecl.Name);
                }
            }

            // add any extended (duplicate) global components
            ObjectList componentsExt = srcGrammar.GetComponentsExt(XSConstants.ATTRIBUTE_DECLARATION);
            len = componentsExt.Length;

            for (int i=0; i<len; i+= 2) {
                string key = (string) componentsExt.Item(i);
                int index = key.IndexOf(',');
                string location = key.Substring(0, index);
                string name = key.Substring(index + 1, key.Length - (index + 1));

                srcDecl = (XSAttributeDecl)componentsExt.Item(i+1);
                dstDecl = dstGrammar.GetGlobalAttributeDecl(name, location);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalAttributeDecl(srcDecl, location);
                }
                // REVISIT - do we report an error?
                else if (dstDecl != srcDecl) {
                }
            }
        }

        private void AddGlobalAttributeGroupDecls(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            XSNamedMap components = srcGrammar.GetComponents(XSConstants.ATTRIBUTE_GROUP);
            int len = components.Length;
            XSAttributeGroupDecl srcDecl, dstDecl;

            // add global components
            for (int i=0; i<len; i++) {
                srcDecl = (XSAttributeGroupDecl) components.Item(i);
                dstDecl = dstGrammar.GetGlobalAttributeGroupDecl(srcDecl.Name);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalAttributeGroupDecl(srcDecl);
                }
                else if (dstDecl != srcDecl && !fTolerateDuplicates) {
                    ReportSharingError(srcDecl.Namespace, srcDecl.Name);
                }
            }

            // add any extended (duplicate) global components
            ObjectList componentsExt = srcGrammar.GetComponentsExt(XSConstants.ATTRIBUTE_GROUP);
            len = componentsExt.Length;

            for (int i=0; i<len; i+= 2) {
                string key = (string) componentsExt.Item(i);
                int index = key.IndexOf(',');
                string location = key.Substring(0, index);
                string name = key.Substring(index + 1, key.Length - (index + 1));

                srcDecl = (XSAttributeGroupDecl)componentsExt.Item(i+1);
                dstDecl = dstGrammar.GetGlobalAttributeGroupDecl(name, location);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalAttributeGroupDecl(srcDecl, location);
                }
                // REVISIT - do we report an error?
                else if (dstDecl != srcDecl) {
                }
            }
        }

        private void AddGlobalNotationDecls(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            XSNamedMap components = srcGrammar.GetComponents(XSConstants.NOTATION_DECLARATION);
            int len = components.Length;
            XSNotationDecl srcDecl, dstDecl;

            // add global components
            for (int i=0; i<len; i++) {
                srcDecl = (XSNotationDecl) components.Item(i);
                dstDecl = dstGrammar.GetGlobalNotationDecl(srcDecl.Name);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalNotationDecl(srcDecl);
                }
                else if (dstDecl != srcDecl && !fTolerateDuplicates) {
                    ReportSharingError(srcDecl.Namespace, srcDecl.Name);
                }
            }

            // add any extended (duplicate) global components
            ObjectList componentsExt = srcGrammar.GetComponentsExt(XSConstants.NOTATION_DECLARATION);
            len = componentsExt.Length;

            for (int i=0; i<len; i+= 2) {
                string key = (string) componentsExt.Item(i);
                int index = key.IndexOf(',');
                string location = key.Substring(0, index);
                string name = key.Substring(index + 1, key.Length - (index + 1));

                srcDecl = (XSNotationDecl)componentsExt.Item(i+1);
                dstDecl = dstGrammar.GetGlobalNotationDecl(name, location);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalNotationDecl(srcDecl, location);
                }
                // REVISIT - do we report an error?
                else if (dstDecl != srcDecl) {
                }
            }
        }

        private void AddGlobalGroupDecls(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            XSNamedMap components = srcGrammar.GetComponents(XSConstants.MODEL_GROUP_DEFINITION);
            int len = components.Length;
            XSGroupDecl srcDecl, dstDecl;

            // add global components
            for (int i=0; i<len; i++) {
                srcDecl = (XSGroupDecl) components.Item(i);
                dstDecl = dstGrammar.GetGlobalGroupDecl(srcDecl.Name);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalGroupDecl(srcDecl);
                }
                else if (srcDecl != dstDecl && !fTolerateDuplicates) {
                    ReportSharingError(srcDecl.Namespace, srcDecl.Name);
                }
            }

            // add any extended (duplicate) global components
            ObjectList componentsExt = srcGrammar.GetComponentsExt(XSConstants.MODEL_GROUP_DEFINITION);
            len = componentsExt.Length;

            for (int i=0; i<len; i+= 2) {
                string key = (string) componentsExt.Item(i);
                int index = key.IndexOf(',');
                string location = key.Substring(0, index);
                string name = key.Substring(index + 1, key.Length - (index + 1));

                srcDecl = (XSGroupDecl)componentsExt.Item(i+1);
                dstDecl = dstGrammar.GetGlobalGroupDecl(name, location);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalGroupDecl(srcDecl, location);
                }
                // REVIST - do we report an error?
                else if (dstDecl != srcDecl) {
                }
            }
        }

        private void AddGlobalTypeDecls(SchemaGrammar srcGrammar, SchemaGrammar dstGrammar)
        {
            XSNamedMap components = srcGrammar.GetComponents(XSConstants.TYPE_DEFINITION);
            int len = components.Length;
            XSTypeDefinition srcDecl, dstDecl;

            // add global components
            for (int i=0; i<len; i++) {
                srcDecl = (XSTypeDefinition) components.Item(i);
                dstDecl = dstGrammar.GetGlobalTypeDecl(srcDecl.Name);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalTypeDecl(srcDecl);
                }
                else if (dstDecl != srcDecl && !fTolerateDuplicates) {
                    ReportSharingError(srcDecl.Namespace, srcDecl.Name);
                }
            }

            // add any extended (duplicate) global components
            ObjectList componentsExt = srcGrammar.GetComponentsExt(XSConstants.TYPE_DEFINITION);
            len = componentsExt.Length;

            for (int i=0; i<len; i+= 2) {
                string key = (string) componentsExt.Item(i);
                int index = key.IndexOf(',');
                string location = key.Substring(0, index);
                string name = key.Substring(index + 1, key.Length - (index + 1));

                srcDecl = (XSTypeDefinition)componentsExt.Item(i+1);
                dstDecl = dstGrammar.GetGlobalTypeDecl(name, location);
                if (dstDecl == null) {
                    dstGrammar.AddGlobalTypeDecl(srcDecl, location);
                }
                // REVISIT - do we report an error?
                else if (dstDecl != srcDecl) {
                }
            }
        }

        private ArrayList ExpandComponents(XSObject[] components, IDictionary dependencies)
        {
            ArrayList newComponents = new ArrayList();

            for (int i=0; i<components.Length; i++) {
                if (!newComponents.Contains(components[i])) {
                    newComponents.Add(components[i]);
                }
            }

            for (int i=0; i<newComponents.Count; i++) {
                XSObject component = (XSObject) newComponents[i];
                ExpandRelatedComponents(component, newComponents, dependencies);
            }

            return newComponents;
        }

        private void ExpandRelatedComponents(XSObject component, IList componentList, IDictionary dependencies)
        {
            short componentType = component.Type;
            switch (componentType) {
            case XSConstants.TYPE_DEFINITION :
                ExpandRelatedTypeComponents((XSTypeDefinition) component, componentList, component.Namespace, dependencies);
                break;
            case XSConstants.ATTRIBUTE_DECLARATION :
                ExpandRelatedAttributeComponents((XSAttributeDeclaration) component, componentList, component.Namespace, dependencies);
                break;
            case XSConstants.ATTRIBUTE_GROUP :
                ExpandRelatedAttributeGroupComponents((XSAttributeGroupDefinition) component, componentList, component.Namespace, dependencies);
                goto case XSConstants.ELEMENT_DECLARATION; // PORT: Java falls through
            case XSConstants.ELEMENT_DECLARATION :
                ExpandRelatedElementComponents((XSElementDeclaration) component, componentList, component.Namespace, dependencies);
                break;
            case XSConstants.MODEL_GROUP_DEFINITION :
                ExpandRelatedModelGroupDefinitionComponents((XSModelGroupDefinition) component, componentList, component.Namespace, dependencies);
                goto case XSConstants.ATTRIBUTE_USE; // PORT: Java falls through
            case XSConstants.ATTRIBUTE_USE :
                //expandRelatedAttributeUseComponents((XSAttributeUse)component, componentList, dependencies);
            case XSConstants.NOTATION_DECLARATION :
            case XSConstants.IDENTITY_CONSTRAINT :
            default :
                break;
            }
        }

        private void ExpandRelatedAttributeComponents(XSAttributeDeclaration decl, IList componentList, string @namespace, IDictionary dependencies)
        {
            AddRelatedType(decl.TypeDefinition, componentList, @namespace, dependencies);

            /*final XSComplexTypeDefinition enclosingType = decl.getEnclosingCTDefinition();
            if (enclosingType != null) {
                addRelatedType(enclosingType, componentList, namespace, dependencies);
            }*/
        }

        private void ExpandRelatedElementComponents(XSElementDeclaration decl, IList componentList, string @namespace, IDictionary dependencies)
        {
            AddRelatedType(decl.TypeDefinition, componentList, @namespace, dependencies);

            /*final XSTypeDefinition enclosingType = decl.getEnclosingCTDefinition();
            if (enclosingType != null) {
                addRelatedType(enclosingType, componentList, namespace, dependencies);
            }*/

            XSElementDeclaration[] subElemDecl = ((XSElementDecl)decl).fSubGroup;
            if (subElemDecl != null) {
                for (int i=0; i<subElemDecl.Length; i++) {
                    AddRelatedElement(subElemDecl[i], componentList, @namespace, dependencies);
                }
            }
        }

        private void ExpandRelatedTypeComponents(XSTypeDefinition type, IList componentList, string @namespace, IDictionary dependencies)
        {
            if (type is XSComplexTypeDecl) {
                ExpandRelatedComplexTypeComponents((XSComplexTypeDecl) type, componentList, @namespace, dependencies);
            }
            else if (type is XSSimpleTypeDecl) {
                ExpandRelatedSimpleTypeComponents((XSSimpleTypeDefinition) type, componentList, @namespace, dependencies);
            }
        }

        private void ExpandRelatedModelGroupDefinitionComponents(XSModelGroupDefinition modelGroupDef, IList componentList, string @namespace, IDictionary dependencies)
        {
            ExpandRelatedModelGroupComponents(modelGroupDef.ModelGroup, componentList, @namespace, dependencies);
        }

        private void ExpandRelatedAttributeGroupComponents(XSAttributeGroupDefinition attrGroup, IList componentList, string @namespace, IDictionary dependencies)
        {
            ExpandRelatedAttributeUsesComponents(attrGroup.AttributeUses, componentList, @namespace, dependencies);
        }

        private void ExpandRelatedComplexTypeComponents(XSComplexTypeDecl type, IList componentList, string @namespace, IDictionary dependencies)
        {
            AddRelatedType(type.BaseType, componentList, @namespace, dependencies);
            ExpandRelatedAttributeUsesComponents(type.AttributeUses, componentList, @namespace, dependencies);
            XSParticle particle = type.Particle;
            if (particle != null) {
                ExpandRelatedParticleComponents(particle, componentList, @namespace, dependencies);
            }
        }

        private void ExpandRelatedSimpleTypeComponents(XSSimpleTypeDefinition type, IList componentList, string @namespace, IDictionary dependencies)
        {
            XSTypeDefinition baseType = type.BaseType;
            if (baseType != null) {
                AddRelatedType(baseType, componentList, @namespace, dependencies);
            }

            XSTypeDefinition itemType = type.ItemType;
            if (itemType != null) {
                AddRelatedType(itemType, componentList, @namespace, dependencies);
            }

            XSTypeDefinition primitiveType = type.PrimitiveType;
            if (primitiveType != null) {
                AddRelatedType(primitiveType, componentList, @namespace, dependencies);
            }

            XSObjectList memberTypes = type.MemberTypes;
            if (memberTypes.Count > 0) {
                for (int i=0; i<memberTypes.Count; i++) {
                    AddRelatedType((XSTypeDefinition)memberTypes.Item(i), componentList, @namespace, dependencies);
                }
            }
        }

        private void ExpandRelatedAttributeUsesComponents(XSObjectList attrUses, IList componentList, string @namespace, IDictionary dependencies)
        {
            int attrUseSize = (attrUses == null) ? 0 : attrUses.Count;
            for (int i=0; i<attrUseSize; i++) {
                ExpandRelatedAttributeUseComponents((XSAttributeUse)attrUses.Item(i), componentList, @namespace, dependencies);
            }
        }

        private void ExpandRelatedAttributeUseComponents(XSAttributeUse component, IList componentList, string @namespace, IDictionary dependencies)
        {
            AddRelatedAttribute(component.AttrDeclaration, componentList, @namespace, dependencies);
        }

        private void ExpandRelatedParticleComponents(XSParticle component, IList componentList, string @namespace, IDictionary dependencies)
        {
            XSTerm term = component.Term;
            switch (term.Type) {
            case XSConstants.ELEMENT_DECLARATION :
                AddRelatedElement((XSElementDeclaration) term, componentList, @namespace, dependencies);
                break;
            case XSConstants.MODEL_GROUP :
                ExpandRelatedModelGroupComponents((XSModelGroup) term, componentList, @namespace, dependencies);
                break;
            default:
                break;
            }
        }

        private void ExpandRelatedModelGroupComponents(XSModelGroup modelGroup, IList componentList, string @namespace, IDictionary dependencies)
        {
            XSObjectList particles = modelGroup.Particles;
            int length = (particles == null) ? 0 : particles.Length;
            for (int i=0; i<length; i++) {
                ExpandRelatedParticleComponents((XSParticle)particles.Item(i), componentList, @namespace, dependencies);
            }
        }

        private void AddRelatedType(XSTypeDefinition type, IList componentList, string @namespace, IDictionary dependencies)
        {
            if (!type.Anonymous) {
                if (!SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(type.Namespace, StringComparison.Ordinal)) { //REVISIT - do we use == instead
                    if (!componentList.Contains(type)) {
                        ArrayList importedNamespaces = FindDependentNamespaces(@namespace, dependencies);
                        AddNamespaceDependency(@namespace, type.Namespace, importedNamespaces);
                        componentList.Add(type);
                    }
                }
            }
            else {
                ExpandRelatedTypeComponents(type, componentList, @namespace, dependencies);
            }
        }

        private void AddRelatedElement(XSElementDeclaration decl, IList componentList, string @namespace, IDictionary dependencies)
        {
            if (decl.Scope == XSConstants.SCOPE_GLOBAL) {
                if (!componentList.Contains(decl)) {
                    ArrayList importedNamespaces = FindDependentNamespaces(@namespace, dependencies);
                    AddNamespaceDependency(@namespace, decl.Namespace, importedNamespaces);
                    componentList.Add(decl);
                }
            }
            else {
                ExpandRelatedElementComponents(decl, componentList, @namespace, dependencies);
            }
        }

        private void AddRelatedAttribute(XSAttributeDeclaration decl, IList componentList, string @namespace, IDictionary dependencies)
        {
            if (decl.Scope == XSConstants.SCOPE_GLOBAL) {
                if (!componentList.Contains(decl)) {
                    ArrayList importedNamespaces = FindDependentNamespaces(@namespace, dependencies);
                    AddNamespaceDependency(@namespace, decl.Namespace, importedNamespaces);
                    componentList.Add(decl);
                }
            }
            else {
                ExpandRelatedAttributeComponents(decl, componentList, @namespace, dependencies);
            }
        }

        private void AddGlobalComponents(IList components, IDictionary importDependencies)
        {
            XSDDescription desc = new XSDDescription();
            int size = components.Count;

            for (int i=0; i<size; i++) {
                AddGlobalComponent((XSObject) components[i], desc);
            }
            UpdateImportDependencies(importDependencies);
        }

        private void AddGlobalComponent(XSObject component, XSDDescription desc)
        {
            string @namespace = component.Namespace;

            desc.Namespace = @namespace;
            SchemaGrammar sg = GetSchemaGrammar(desc);

            short componentType = component.Type;
            string name = component.Name;

            switch (componentType) {
            case XSConstants.TYPE_DEFINITION :
                if (!((XSTypeDefinition) component).Anonymous) {
                    if (sg.GetGlobalTypeDecl(name) == null) {
                        sg.AddGlobalTypeDecl((XSTypeDefinition) component);
                    }
                    // store the declaration in the extended map, using an empty location
                    if (sg.GetGlobalTypeDecl(name, "") == null) {
                        sg.AddGlobalTypeDecl((XSTypeDefinition) component, "");
                    }
                }
                break;
            case XSConstants.ATTRIBUTE_DECLARATION :
                if (((XSAttributeDecl) component).Scope == XSAttributeDecl.SCOPE_GLOBAL) {
                    if (sg.GetGlobalAttributeDecl(name) == null) {
                        sg.AddGlobalAttributeDecl((XSAttributeDecl) component);
                    }
                    // store the declaration in the extended map, using an empty location
                    if (sg.GetGlobalAttributeDecl(name, "") == null) {
                        sg.AddGlobalAttributeDecl((XSAttributeDecl) component, "");
                    }
                }
                break;
            case XSConstants.ATTRIBUTE_GROUP :
                if (sg.GetGlobalAttributeDecl(name) == null) {
                    sg.AddGlobalAttributeGroupDecl((XSAttributeGroupDecl) component);
                }
                // store the declaration in the extended map, using an empty location
                if (sg.GetGlobalAttributeDecl(name, "") == null) {
                    sg.AddGlobalAttributeGroupDecl((XSAttributeGroupDecl) component, "");
                }
                break;
            case XSConstants.ELEMENT_DECLARATION :
                if (((XSElementDecl) component).Scope == XSElementDecl.SCOPE_GLOBAL) {
                    sg.AddGlobalElementDeclAll((XSElementDecl) component);

                    if (sg.GetGlobalElementDecl(name) == null) {
                        sg.AddGlobalElementDecl((XSElementDecl) component);
                    }
                    // store the declaration in the extended map, using an empty location
                    if (sg.GetGlobalElementDecl(name, "") == null) {
                        sg.AddGlobalElementDecl((XSElementDecl) component, "");
                    }
                }
                break;
            case XSConstants.MODEL_GROUP_DEFINITION :
                if (sg.GetGlobalGroupDecl(name) == null) {
                    sg.AddGlobalGroupDecl((XSGroupDecl) component);
                }
                // store the declaration in the extended map, using an empty location
                if (sg.GetGlobalGroupDecl(name, "") == null) {
                    sg.AddGlobalGroupDecl((XSGroupDecl) component, "");
                }
                break;
            case XSConstants.NOTATION_DECLARATION :
                if (sg.GetGlobalNotationDecl(name) == null) {
                    sg.AddGlobalNotationDecl((XSNotationDecl) component);
                }
                // store the declaration in the extended map, using an empty location
                if (sg.GetGlobalNotationDecl(name, "") == null) {
                    sg.AddGlobalNotationDecl((XSNotationDecl) component, "");
                }
                break;
            case XSConstants.IDENTITY_CONSTRAINT :
            case XSConstants.ATTRIBUTE_USE :
            default :
                break;
            }
        }

        private void UpdateImportDependencies(IDictionary table)
        {
            Enumeration keys = table.Keys.ToEnumeration();
            string @namespace;
            ArrayList importList;
            while (keys.HasMoreElements()) {
                @namespace = (string) keys.NextElement();
                importList = (ArrayList) table[Null2EmptyString(@namespace)];
                if (importList.Count > 0) {
                    ExpandImportList(@namespace, importList);
                }
            }
        }

        private void ExpandImportList(string @namespace, IList namespaceList)
        {
            SchemaGrammar sg = fGrammarBucket.GetGrammar(@namespace);
            // shouldn't be null
            if (sg != null) {
                ArrayList isgs = sg.ImportedGrammars;
                if (isgs == null) {
                    isgs = new();
                    AddImportList(sg, isgs, namespaceList);
                    sg.ImportedGrammars = isgs;
                }
                else {
                    UpdateImportList(sg, isgs, namespaceList);
                }
            }
        }

        private void AddImportList(SchemaGrammar sg, IList importedGrammars, IList namespaceList)
        {
            int size = namespaceList.Count;
            SchemaGrammar isg;

            for (int i=0; i<size; i++) {
                isg = fGrammarBucket.GetGrammar((string)namespaceList[i]);
                if (isg != null) {
                    importedGrammars.Add(isg);
                }
                else {
                    //REVIST: report an error message
                }
            }
        }

        private void UpdateImportList(SchemaGrammar sg, IList importedGrammars, IList namespaceList)
        {
            int size = namespaceList.Count;
            SchemaGrammar isg;

            for (int i=0; i<size; i++) {
                isg = fGrammarBucket.GetGrammar((string)namespaceList[i]);
                if (isg != null) {
                    if (!ContainedImportedGrammar(importedGrammars, isg)) {
                        importedGrammars.Add(isg);
                    }
                }
                else {
                    //REVIST: report an error message
                }
            }
        }

        private bool ContainedImportedGrammar(IList importedGrammar, SchemaGrammar grammar)
        {
            int size = importedGrammar.Count;
            SchemaGrammar sg;

            for (int i=0; i<size; i++) {
                sg = (SchemaGrammar) importedGrammar[i];
                if (Null2EmptyString(sg.TargetNamespace).Equals(Null2EmptyString(grammar.TargetNamespace), StringComparison.Ordinal)) {
                    return true;
                }
            }
            return false;
        }

        // NOTE: always assuming that fNamespaceGrowth is enabled
        //       otherwise the grammar should have existed
        private SchemaGrammar GetSchemaGrammar(XSDDescription desc)
        {
            SchemaGrammar sg = FindGrammar(desc, fNamespaceGrowth);

            if (sg == null) {
                sg = new SchemaGrammar(desc.Namespace, desc.MakeClone(), fSymbolTable);
                fGrammarBucket.PutGrammar(sg);
            }
            else if (sg.IsImmutable){
                sg = CreateGrammarFrom(sg);
            }

            return sg;
        }

        private ArrayList FindDependentNamespaces(string @namespace, IDictionary table)
        {
            string ns = Null2EmptyString(@namespace);
            ArrayList namespaceList = (ArrayList) table[ns];

            if (namespaceList == null) {
                namespaceList = new ArrayList();
                table[ns] = namespaceList;
            }

            return namespaceList;
        }

        private void AddNamespaceDependency(string namespace1, string namespace2, IList list)
        {
            string ns1 = Null2EmptyString(namespace1);
            string ns2 = Null2EmptyString(namespace2);
            if (!ns1.Equals(ns2, StringComparison.Ordinal)) {
                if (!list.Contains(ns2)) {
                    list.Add(ns2);
                }
            }
        }

        private void ReportSharingError(string @namespace, string name)
        {
            string qName = (@namespace == null)
                ? "," + name : @namespace + "," + name;

            ReportSchemaError("sch-props-correct.2", new object [] {qName}, null);
        }

        // initialize all the traversers.
        // this should only need to be called once during the construction
        // of this object; it creates the traversers that will be used to
        
        // construct schemaGrammars.
        private void CreateTraversers()
        {
            fAttributeChecker = new XSAttributeChecker(this);
            fAttributeGroupTraverser = new XSDAttributeGroupTraverser(this, fAttributeChecker);
            fAttributeTraverser = new XSDAttributeTraverser(this, fAttributeChecker);
            fComplexTypeTraverser = new XSDComplexTypeTraverser(this, fAttributeChecker);
            fElementTraverser = new XSDElementTraverser(this, fAttributeChecker);
            fGroupTraverser = new XSDGroupTraverser(this, fAttributeChecker);
            fKeyrefTraverser = new XSDKeyrefTraverser(this, fAttributeChecker);
            fNotationTraverser = new XSDNotationTraverser(this, fAttributeChecker);
            fSimpleTypeTraverser = new XSDSimpleTypeTraverser(this, fAttributeChecker);
            fUniqueOrKeyTraverser = new XSDUniqueOrKeyTraverser(this, fAttributeChecker);
            fWildCardTraverser = new XSDWildcardTraverser(this, fAttributeChecker);
        }

        // createTraversers()
        private void CreateXSD11Traversers()
        {
            fTypeAlternativeTraverser = new XSDTypeAlternativeTraverser(this, fAttributeChecker);
        }

        // createXSD11Traversers()
        
        // before parsing a schema, need to clear registries associated with
        // parsing schemas
        internal virtual void PrepareForParse()
        {
            fTraversed.Clear();
            fDoc2SystemId.Clear();
            if (fDoc2DatatypeXMLVersion != null) {
                fDoc2DatatypeXMLVersion.Clear();
            }
            fHiddenNodes.Clear();
            fLastSchemaWasDuplicate = false;
        }

        // before traversing a schema's parse tree, need to reset all traversers and
        // clear all registries
        internal virtual void PrepareForTraverse()
        {
            fUnparsedAttributeRegistry.Clear();
            fUnparsedAttributeGroupRegistry.Clear();
            fUnparsedElementRegistry.Clear();
            fUnparsedGroupRegistry.Clear();
            fUnparsedIdentityConstraintRegistry.Clear();
            fUnparsedNotationRegistry.Clear();
            fUnparsedTypeRegistry.Clear();

            fUnparsedAttributeRegistrySub.Clear();
            fUnparsedAttributeGroupRegistrySub.Clear();
            fUnparsedElementRegistrySub.Clear();
            fUnparsedGroupRegistrySub.Clear();
            fUnparsedIdentityConstraintRegistrySub.Clear();
            fUnparsedNotationRegistrySub.Clear();
            fUnparsedTypeRegistrySub.Clear();

            for (int i=1; i<= TYPEDECL_TYPE; i++) {
                fUnparsedRegistriesExt[i].Clear();
            }

            fXSDocumentInfoRegistry.Clear();
            fDependencyMap.Clear();
            fDoc2XSDocumentMap.Clear();
            fRedefine2XSDMap.Clear();
            fRedefine2NSSupport.Clear();
            fAllTNSs.Clear();
            fImportMap.Clear();
            fRoot = null;

            // clear local element stack
            for (int i = 0; i < fLocalElemStackPos; i++) {
                fParticle[i] = null;
                fLocalElementDecl[i] = null;
                fLocalElementDecl_schema[i] = null;
                fLocalElemNamespaceContext[i] = null;
            }
            fLocalElemStackPos = 0;

            // and do same for keyrefs.
            for (int i = 0; i < fKeyrefStackPos; i++) {
                fKeyrefs[i] = null;
                fKeyrefElems[i] = null;
                fKeyrefNamespaceContext[i] = null;
                fKeyrefsMapXSDocumentInfo[i] = null;
            }
            fKeyrefStackPos = 0;

            // and do same for idc referrals
            for (int i = 0; i < fICReferralStackPos;  i++) {
                fICReferrals[i] = null;
                fICReferralsMapXSDocumentInfo[i] = null;
                fICReferralElems[i] = null;
                fICReferralNamespaceContext[i] = null;
            }
            fICReferralStackPos = 0;

            // create traversers if necessary
            if (fAttributeChecker == null) {
                CreateTraversers();
            }
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1 &&
                fTypeAlternativeTraverser == null) {
                CreateXSD11Traversers();
            }

            // reset traversers
            CultureInfo locale = fErrorReporter.Locale;
            fAttributeChecker.Reset(fSymbolTable);
            fAttributeGroupTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fAttributeTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fComplexTypeTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fElementTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fGroupTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fKeyrefTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fNotationTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fSimpleTypeTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fUniqueOrKeyTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            fWildCardTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            if (fTypeAlternativeTraverser != null) {
                fTypeAlternativeTraverser.Reset(fSymbolTable, fValidateAnnotations, locale);
            }

            fRedefinedRestrictedAttributeGroupRegistry.Clear();
            fRedefinedRestrictedGroupRegistry.Clear();

            fGlobalAttrDecls.Clear();
            fGlobalAttrGrpDecls.Clear();
            fGlobalElemDecls.Clear();
            fGlobalGroupDecls.Clear();
            fGlobalNotationDecls.Clear();
            fGlobalIDConstraintDecls.Clear();
            fGlobalTypeDecls.Clear();

            if (fOverrideHandler != null) {
                fOverrideHandler.Reset();
            }
        }

        public virtual void SetDeclPool(XSDeclarationPool declPool)
        {
            fDeclPool = declPool;
        }

        public virtual void SetDVFactory(SchemaDVFactory dvFactory)
        {
            fDVFactory = dvFactory;
        }

        public virtual void Reset(XMLComponentManager componentManager)
        {

            // set symbol table
            fSymbolTable = (SymbolTable) componentManager.GetProperty(SYMBOL_TABLE);

            //set entity resolver
            fEntityResolver = (XMLEntityResolver) componentManager.GetProperty(ENTITY_MANAGER);
            XMLEntityResolver er = (XMLEntityResolver)componentManager.GetProperty(ENTITY_RESOLVER);
            if (er != null)
                fSchemaParser.SetEntityResolver(er);

            // set error reporter
            fErrorReporter =
                (XMLErrorReporter) componentManager.GetProperty(ERROR_REPORTER);
            try {
                XMLErrorHandler currErrorHandler = fErrorReporter.ErrorHandler;
                // Setting a parser property can be much more expensive
                // than checking its value.  Don't set the ERROR_HANDLER
                // or LOCALE properties unless they've actually changed.
                if (currErrorHandler != fSchemaParser.GetProperty(ERROR_HANDLER)) {
                    fSchemaParser.SetProperty(ERROR_HANDLER, (currErrorHandler != null) ? currErrorHandler : new DefaultErrorHandler());
                    if (fAnnotationValidator != null) {
                        fAnnotationValidator.SetProperty(ERROR_HANDLER, (currErrorHandler != null) ? currErrorHandler : new DefaultErrorHandler());
                    }
                }
                CultureInfo currentLocale = fErrorReporter.Locale;
                if (currentLocale != fSchemaParser.GetProperty(LOCALE)) {
                    fSchemaParser.SetProperty(LOCALE, currentLocale);
                    if (fAnnotationValidator != null) {
                        fAnnotationValidator.SetProperty(LOCALE, currentLocale);
                    }
                }
            }
            catch (XMLConfigurationException) {}

            try {
                fValidateAnnotations = componentManager.GetFeature(VALIDATE_ANNOTATIONS);
            } catch (XMLConfigurationException) {
                fValidateAnnotations = false;
            }

            try {
                fHonourAllSchemaLocations = componentManager.GetFeature(HONOUR_ALL_SCHEMALOCATIONS);
            } catch (XMLConfigurationException) {
                fHonourAllSchemaLocations = false;
            }

            try {
                fNamespaceGrowth = componentManager.GetFeature(NAMESPACE_GROWTH);
            } catch (XMLConfigurationException) {
                fNamespaceGrowth = false;
            }

            try {
                fTolerateDuplicates = componentManager.GetFeature(TOLERATE_DUPLICATES);
            } catch (XMLConfigurationException) {
                fTolerateDuplicates = false;
            }

            try {
                fFullXPathForCTA = componentManager.GetFeature(CTA_FULL_XPATH);
            } catch (XMLConfigurationException) {
                fFullXPathForCTA = false;
            }

            try {
                fCommentsAndPIsForAssert = componentManager.GetFeature(ASSERT_COMMENT_PI);
            } catch (XMLConfigurationException) {
                fCommentsAndPIsForAssert = false;
            }

            try {
                fSchemaParser.SetFeature(
                        CONTINUE_AFTER_FATAL_ERROR,
                        fErrorReporter.GetFeature(CONTINUE_AFTER_FATAL_ERROR));
            } catch (XMLConfigurationException) {
            }

            try {
                fSchemaParser.SetFeature(
                        ALLOW_JAVA_ENCODINGS,
                        componentManager.GetFeature(ALLOW_JAVA_ENCODINGS));
            } catch (XMLConfigurationException) {
            }
            try {
                fSchemaParser.SetFeature(
                        STANDARD_URI_CONFORMANT_FEATURE,
                        componentManager.GetFeature(STANDARD_URI_CONFORMANT_FEATURE));
            } catch (XMLConfigurationException) {
            }

            try {
                fGrammarPool =
                    (XMLGrammarPool) componentManager.GetProperty(XMLGRAMMAR_POOL);
            } catch (XMLConfigurationException) {
                fGrammarPool = null;
            }
            // security features
            try {
                fSchemaParser.SetFeature( DISALLOW_DOCTYPE,
                        componentManager.GetFeature(DISALLOW_DOCTYPE));
            } catch (XMLConfigurationException) {
            }
            try {
                object security = componentManager.GetProperty(SECURITY_MANAGER);
                if (security != null){
                    fSchemaParser.SetProperty(SECURITY_MANAGER, security);
                }
            } catch (XMLConfigurationException) {
            }

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                try {
                    object xmlVer = componentManager.GetProperty(DATATYPE_XML_VERSION);
                    if (xmlVer is string) {
                        fDatatypeXMLVersion = (string) xmlVer;
                    }
                    else {
                        fDatatypeXMLVersion = null;
                    }
                }
                catch (XMLConfigurationException) {
                    fDatatypeXMLVersion = null;
                }
            }

            fTypeValidatorHelper = TypeValidatorHelper.GetInstance(fSchemaVersion);
        }

        // reset(XMLComponentManager)
        /// <summary>
        /// Traverse all the deferred local elements. This method should be called
        /// by traverseSchemas after we've done with all the global declarations.
        /// </summary>
        internal virtual void TraverseLocalElements()
        {
            fElementTraverser.fDeferTraversingLocalElements = false;

            for (int i = 0; i < fLocalElemStackPos; i++) {
                Element currElem = fLocalElementDecl[i];
                //XSDocumentInfo currSchema = (XSDocumentInfo)fDoc2XSDocumentMap.get(DOMUtil.getDocument(currElem));
                //XSDocumentInfo currSchema = (XSDocumentInfo)fDoc2XSDocumentMap.get(DOMUtil.getRoot(DOMUtil.getDocument(currElem)));
                XSDocumentInfo currSchema = fLocalElementDecl_schema[i];
                SchemaGrammar currGrammar = fGrammarBucket.GetGrammar(currSchema.fTargetNamespace);
                XSDocumentInfo overridingSchema = GetOverridingSchemaDocument(currSchema);
                if (overridingSchema != null) {
                    // if this schema was overriden, augment the namespace bindings of the current schema with
                    // namespace bindings from the overriding schema. REVISIT: doesn't prohibit namespace bindings of
                    // current schema being used.
                    SchemaNamespaceSupport namespaceSupport = overridingSchema.fNamespaceSupport;
                    Enumeration prefixes = namespaceSupport.AllPrefixes;
                    while (prefixes.HasMoreElements()) {
                        string prefix = (string)prefixes.NextElement();
                        if (!(currSchema.fNamespaceSupport.ContainsPrefix(prefix))) {
                            currSchema.fNamespaceSupport.DeclarePrefix(prefix, namespaceSupport.GetURI(prefix));
                        }
                    }
                }
                fElementTraverser.TraverseLocal(fParticle[i], currElem, currSchema, currGrammar, fAllContext[i], fParent[i], fLocalElemNamespaceContext[i]);
                // If it's an empty particle, remove it from the containing component.
                if (fParticle[i].fType == XSParticleDecl.PARTICLE_EMPTY) {
                    XSModelGroupImpl group = null;
                    if (fParent[i] is XSComplexTypeDecl) {
                        XSParticle p = ((XSComplexTypeDecl)fParent[i]).Particle;
                        if (p != null)
                            group = (XSModelGroupImpl)p.Term;
                    }
                    else {
                        group = ((XSGroupDecl)fParent[i]).fModelGroup;
                    }
                    if (group != null)
                        RemoveParticle(group, fParticle[i]);
                }
            }
        }

        /*
        * Find if the current schema document is overridden by another schema document. If yes, then
        * return the overriding schema document.
        */
        internal virtual XSDocumentInfo GetOverridingSchemaDocument(XSDocumentInfo currSchema)
        {

            XSDocumentInfo schemaDoc = null;

            Enumeration overridingSchemas = fOverrideDependencyMap.Keys.ToEnumeration();
            while (overridingSchemas.HasMoreElements()) {
                XSDocumentInfo overridingSchema = (XSDocumentInfo)overridingSchemas.NextElement();
                ArrayList overridenSchemas = (ArrayList)fOverrideDependencyMap[overridingSchema];
                if (overridenSchemas.Contains(currSchema)) {
                    schemaDoc = overridingSchema;
                    break;
                }
            }

            return schemaDoc;
        }

        // getOverridingSchemaDocument
        
        /*
        * For a given schema document object (the 'currSchema' argument), this method finds
        * the DOM reference element for xs:override, that has overriden the given schema.
        */
        internal virtual Element GetOverridingXSElement(XSDocumentInfo currSchema)
        {

            Enumeration overridingSchemas = fOverrideDependencyMap.Keys.ToEnumeration();
            while (overridingSchemas.HasMoreElements()) {
                XSDocumentInfo overridingSchema = (XSDocumentInfo)overridingSchemas.NextElement();
                ArrayList overridenSchemas = (ArrayList)fOverrideDependencyMap[overridingSchema];
                ArrayList overridingElems = (ArrayList)fOverrideDependencyMapNsNormalization[overridingSchema];
                for (int idx = 0; idx < overridenSchemas.Count; idx++) {
                    if (currSchema.Equals(overridenSchemas[idx])) {
                        return (Element)overridingElems[idx];
                    }
                }
            }

            return null;
        }

        // getOverridingXSElement
        private bool RemoveParticle(XSModelGroupImpl group, XSParticleDecl particle)
        {
            XSParticleDecl member;
            for (int i = 0; i < group.fParticleCount; i++) {
                member = group.fParticles[i];
                if (member == particle) {
                    for (int j = i; j < group.fParticleCount-1; j++)
                        group.fParticles[j] = group.fParticles[j+1];
                    group.fParticleCount--;
                    return true;
                }
                if (member.fType == XSParticleDecl.PARTICLE_MODELGROUP) {
                    if (RemoveParticle((XSModelGroupImpl)member.fValue, particle))
                        return true;
                }
            }
            return false;
        }

        // the purpose of this method is to keep up-to-date structures
        // we'll need for the feferred traversal of local elements.
        internal virtual void FillInLocalElemInfo(Element elmDecl, XSDocumentInfo schemaDoc, int allContextFlags, XSObject parent, XSParticleDecl particle)
        {

            // if the stack is full, increase the size
            if (fParticle.Length == fLocalElemStackPos) {
                // increase size
                XSParticleDecl[] newStackP = new XSParticleDecl[fLocalElemStackPos+INC_STACK_SIZE];
                Array.Copy(fParticle, 0, newStackP, 0, fLocalElemStackPos);
                fParticle = newStackP;
                Element[] newStackE = new Element[fLocalElemStackPos+INC_STACK_SIZE];
                Array.Copy(fLocalElementDecl, 0, newStackE, 0, fLocalElemStackPos);
                fLocalElementDecl = newStackE;
                XSDocumentInfo [] newStackE_schema = new XSDocumentInfo[fLocalElemStackPos+INC_STACK_SIZE];
                Array.Copy(fLocalElementDecl_schema, 0, newStackE_schema, 0, fLocalElemStackPos);
                fLocalElementDecl_schema = newStackE_schema;
                int[] newStackI = new int[fLocalElemStackPos+INC_STACK_SIZE];
                Array.Copy(fAllContext, 0, newStackI, 0, fLocalElemStackPos);
                fAllContext = newStackI;
                XSObject[] newStackC = new XSObject[fLocalElemStackPos+INC_STACK_SIZE];
                Array.Copy(fParent, 0, newStackC, 0, fLocalElemStackPos);
                fParent = newStackC;
                string [][] newStackN = new string [fLocalElemStackPos+INC_STACK_SIZE][];
                Array.Copy(fLocalElemNamespaceContext, 0, newStackN, 0, fLocalElemStackPos);
                fLocalElemNamespaceContext = newStackN;
            }

            fParticle[fLocalElemStackPos] = particle;
            fLocalElementDecl[fLocalElemStackPos] = elmDecl;
            fLocalElementDecl_schema[fLocalElemStackPos] = schemaDoc;
            fAllContext[fLocalElemStackPos] = allContextFlags;
            fParent[fLocalElemStackPos] = parent;
            fLocalElemNamespaceContext[fLocalElemStackPos++] = schemaDoc.fNamespaceSupport.EffectiveLocalContext;
        }

        // end fillInLocalElemInfo(...)
        /// <summary>
        /// This method makes sure that
        /// if this component is being redefined that it lives in the
        /// right schema.  It then renames the component correctly.  If it
        /// detects a collision--a duplicate definition--then it complains.
        /// Note that redefines must be handled carefully:  if there
        /// is a collision, it may be because we're redefining something we know about
        /// or because we've found the thing we're redefining.
        /// </summary>
        internal virtual void CheckForDuplicateNames(string qName, int declType, IDictionary registry, IDictionary registry_sub, Element currComp, XSDocumentInfo currSchema)
        {
            object objElem = null;
            // REVISIT:  when we add derivation checking, we'll have to make
            // sure that ID constraint collisions don't necessarily result in error messages.
            if ((objElem = registry[qName]) == null) {
                // need to check whether we have a global declaration in the corresponding
                // grammar
                if (fNamespaceGrowth && !fTolerateDuplicates) {
                    CheckForDuplicateNames(qName, declType, currComp);
                }
                // just add it in!
                registry[qName] = currComp;
                registry_sub[qName] = currSchema;
            }
            else {
                Element collidingElem = (Element)objElem;
                XSDocumentInfo collidingElemSchema = (XSDocumentInfo)registry_sub[qName];
                if (collidingElem == currComp) return;
                Element elemParent = null;
                XSDocumentInfo redefinedSchema = null;
                // case where we've collided with a redefining element
                // (the parent of the colliding element is a redefine)
                bool collidedWithRedefine = true;
                if ((DOMUtil.GetLocalName((elemParent = DOMUtil.GetParent(collidingElem))).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal))) {
                    redefinedSchema = (XSDocumentInfo)(fRedefine2XSDMap[elemParent]);
                    // case where we're a redefining element.
                }
                else if ((DOMUtil.GetLocalName(DOMUtil.GetParent(currComp)).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal))) {
                    redefinedSchema = collidingElemSchema;
                    collidedWithRedefine = false;
                }
                if (redefinedSchema != null) { //redefinition involved somehow
                    // If both components belong to the same document then
                    // report an error and return.
                    if(collidingElemSchema == currSchema){
                        ReportSchemaError("sch-props-correct.2", new object[]{qName}, currComp);
                        return;
                    }

                    string newName = qName.Substring(qName.LastIndexOf(',')+1)+REDEF_IDENTIFIER;
                    if (redefinedSchema == currSchema) { // object comp. okay here
                        // now have to do some renaming...
                        currComp.SetAttribute(SchemaSymbols.ATT_NAME, newName);
                        if (currSchema.fTargetNamespace == null){
                            registry[","+newName] = currComp;
                            registry_sub[","+newName] = currSchema;
                        }
                        else{
                            registry[currSchema.fTargetNamespace+","+newName] = currComp;
                            registry_sub[currSchema.fTargetNamespace+","+newName] = currSchema;
                        }
                        // and take care of nested redefines by calling recursively:
                        if (currSchema.fTargetNamespace == null)
                            CheckForDuplicateNames(","+newName, declType, registry, registry_sub, currComp, currSchema);
                        else
                            CheckForDuplicateNames(currSchema.fTargetNamespace+","+newName, declType, registry, registry_sub, currComp, currSchema);
                    }
                    else { // we may be redefining the wrong schema
                        if (collidedWithRedefine) {
                            if (currSchema.fTargetNamespace == null)
                                CheckForDuplicateNames(","+newName, declType, registry, registry_sub, currComp, currSchema);
                            else
                                CheckForDuplicateNames(currSchema.fTargetNamespace+","+newName, declType, registry, registry_sub, currComp, currSchema);
                        }
                        else {
                            // error that redefined element in wrong schema
                            ReportSchemaError("sch-props-correct.2", new object [] {qName}, currComp);
                        }
                    }
                }
                else {
                    // we've just got a flat-out collision (we tolerate duplicate
                    // declarations, only if they are defined in different schema
                    // documents)
                    if (!fTolerateDuplicates || fUnparsedRegistriesExt[declType][qName] == currSchema) {
                        ReportSchemaError("sch-props-correct.2", new object []{qName}, currComp);
                    }
                }
            }

            // store the lastest current document info
            if (fTolerateDuplicates) {
                fUnparsedRegistriesExt[declType][qName] = currSchema;
            }
        }

        // checkForDuplicateNames(String, Hashtable, Element, XSDocumentInfo):void
        internal virtual void CheckForDuplicateNames(string qName, int declType, Element currComp)
        {
            int namespaceEnd = qName.IndexOf(',');
            string @namespace = qName.Substring(0, namespaceEnd);
            SchemaGrammar grammar = fGrammarBucket.GetGrammar(EmptyString2Null(@namespace));

            if (grammar != null) {
                object obj = GetGlobalDeclFromGrammar(grammar, declType, qName.Substring(namespaceEnd + 1));
                if (obj != null) {
                    ReportSchemaError("sch-props-correct.2", new object []{qName}, currComp);
                }
            }
        }

        // the purpose of this method is to take the component of the
        // specified type and rename references to itself so that they
        // refer to the object being redefined.  It takes special care of
        // <group>s and <attributeGroup>s to ensure that information
        // relating to implicit restrictions is preserved for those
        // traversers.
        private void RenameRedefiningComponents(XSDocumentInfo currSchema, Element child, string componentType, string oldName, string newName)
        {
            if (componentType.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)) {
                Element grandKid = DOMUtil.GetFirstChildElement(child);
                if (grandKid == null) {
                    ReportSchemaError("src-redefine.5.a.a", null, child);
                }
                else {
                    string grandKidName = DOMUtil.GetLocalName(grandKid);
                    if (grandKidName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        grandKid = DOMUtil.GetNextSiblingElement(grandKid);
                    }
                    if (grandKid == null) {
                        ReportSchemaError("src-redefine.5.a.a", null, child);
                    }
                    else {
                        grandKidName = DOMUtil.GetLocalName(grandKid);
                        if (!grandKidName.Equals(SchemaSymbols.ELT_RESTRICTION, StringComparison.Ordinal)) {
                            ReportSchemaError("src-redefine.5.a.b", new object[]{grandKidName}, child);
                        }
                        else {
                            object[] attrs = fAttributeChecker.CheckAttributes(grandKid, false, currSchema);
                            QName derivedBase = (QName)attrs[XSAttributeChecker.ATTIDX_BASE];
                            if (derivedBase == null ||
                                    derivedBase.uri != currSchema.fTargetNamespace ||
                                    !derivedBase.localpart.Equals(oldName, StringComparison.Ordinal)) {
                                ReportSchemaError("src-redefine.5.a.c",
                                        new object[]{grandKidName,
                                        (currSchema.fTargetNamespace==null?"":currSchema.fTargetNamespace)
                                        + "," + oldName},
                                        child);
                            }
                            else {
                                // now we have to do the renaming...
                                if (derivedBase.prefix != null && derivedBase.prefix.Length > 0)
                                    grandKid.SetAttribute( SchemaSymbols.ATT_BASE,
                                            derivedBase.prefix + ":" + newName );
                                else
                                    grandKid.SetAttribute( SchemaSymbols.ATT_BASE, newName );
                                //                            return true;
                            }
                            fAttributeChecker.ReturnAttrArray(attrs, currSchema);
                        }
                    }
                }
            }
            else if (componentType.Equals(SchemaSymbols.ELT_COMPLEXTYPE, StringComparison.Ordinal)) {
                Element grandKid = DOMUtil.GetFirstChildElement(child);
                if (grandKid == null) {
                    ReportSchemaError("src-redefine.5.b.a", null, child);
                }
                else {
                    if (DOMUtil.GetLocalName(grandKid).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                        grandKid = DOMUtil.GetNextSiblingElement(grandKid);
                    }
                    if (grandKid == null) {
                        ReportSchemaError("src-redefine.5.b.a", null, child);
                    }
                    else {
                        // have to go one more level down; let another pass worry whether complexType is valid.
                        Element greatGrandKid = DOMUtil.GetFirstChildElement(grandKid);
                        if (greatGrandKid == null) {
                            ReportSchemaError("src-redefine.5.b.b", null, grandKid);
                        }
                        else {
                            string greatGrandKidName = DOMUtil.GetLocalName(greatGrandKid);
                            if (greatGrandKidName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                                greatGrandKid = DOMUtil.GetNextSiblingElement(greatGrandKid);
                            }
                            if (greatGrandKid == null) {
                                ReportSchemaError("src-redefine.5.b.b", null, grandKid);
                            }
                            else {
                                greatGrandKidName = DOMUtil.GetLocalName(greatGrandKid);
                                if (!greatGrandKidName.Equals(SchemaSymbols.ELT_RESTRICTION, StringComparison.Ordinal) &&
                                        !greatGrandKidName.Equals(SchemaSymbols.ELT_EXTENSION, StringComparison.Ordinal)) {
                                    ReportSchemaError("src-redefine.5.b.c", new object[]{greatGrandKidName}, greatGrandKid);
                                }
                                else {
                                    object[] attrs = fAttributeChecker.CheckAttributes(greatGrandKid, false, currSchema);
                                    QName derivedBase = (QName)attrs[XSAttributeChecker.ATTIDX_BASE];
                                    if (derivedBase == null ||
                                            derivedBase.uri != currSchema.fTargetNamespace ||
                                            !derivedBase.localpart.Equals(oldName, StringComparison.Ordinal)) {
                                        ReportSchemaError("src-redefine.5.b.d",
                                                new object[]{greatGrandKidName,
                                                (currSchema.fTargetNamespace==null?"":currSchema.fTargetNamespace)
                                                + "," + oldName},
                                                greatGrandKid);
                                    }
                                    else {
                                        // now we have to do the renaming...
                                        if (derivedBase.prefix != null && derivedBase.prefix.Length > 0)
                                            greatGrandKid.SetAttribute( SchemaSymbols.ATT_BASE,
                                                    derivedBase.prefix + ":" + newName );
                                        else
                                            greatGrandKid.SetAttribute( SchemaSymbols.ATT_BASE,
                                                    newName );
                                        //                                    return true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else if (componentType.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal)) {
                string processedBaseName = (currSchema.fTargetNamespace == null)?
                        ","+oldName:currSchema.fTargetNamespace+","+oldName;
                int attGroupRefsCount = ChangeRedefineGroup(processedBaseName, componentType, newName, child, currSchema);
                if (attGroupRefsCount > 1) {
                    ReportSchemaError("src-redefine.7.1", new object []{JavaInteger.ValueOf(attGroupRefsCount)}, child);
                }
                else if (attGroupRefsCount == 1) {
                    //                return true;
                }
                else
                    if (currSchema.fTargetNamespace == null)
                        fRedefinedRestrictedAttributeGroupRegistry[processedBaseName] = ","+newName;
                    else
                        fRedefinedRestrictedAttributeGroupRegistry[processedBaseName] = currSchema.fTargetNamespace+","+newName;
            }
            else if (componentType.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                string processedBaseName = (currSchema.fTargetNamespace == null)?
                        ","+oldName:currSchema.fTargetNamespace+","+oldName;
                int groupRefsCount = ChangeRedefineGroup(processedBaseName, componentType, newName, child, currSchema);
                if (groupRefsCount > 1) {
                    ReportSchemaError("src-redefine.6.1.1", new object []{JavaInteger.ValueOf(groupRefsCount)}, child);
                }
                else if (groupRefsCount == 1) {
                    //                return true;
                }
                else {
                    if (currSchema.fTargetNamespace == null)
                        fRedefinedRestrictedGroupRegistry[processedBaseName] = ","+newName;
                    else
                        fRedefinedRestrictedGroupRegistry[processedBaseName] = currSchema.fTargetNamespace+","+newName;
                }
            }
            else {
                ReportSchemaError("Internal-Error", new object [] {"could not handle this particular <redefine>; please submit your schemas and instance document in a bug report!"}, child);
            }
            // if we get here then we must have reported an error and failed somewhere...
            //        return false;
        }

        // renameRedefiningComponents(XSDocumentInfo, Element, String, String, String):void
        
        // this method takes a name of the form a:b, determines the URI mapped
        // to by a in the current SchemaNamespaceSupport object, and returns this
        // information in the form (nsURI,b) suitable for lookups in the global
        // decl Hashtables.
        // REVISIT: should have it return QName, instead of String. this would
        //          save lots of string concatenation time. we can use
        //          QName#equals() to compare two QNames, and use QName directly
        //          as a key to the SymbolHash.
        //          And when the DV's are ready to return compiled values from
        //          validate() method, we should just call QNameDV.validate()
        //          in this method.
        private string FindQName(string name, XSDocumentInfo schemaDoc)
        {
            SchemaNamespaceSupport currNSMap = schemaDoc.fNamespaceSupport;
            int colonPtr = name.IndexOf(':');
            string prefix = XMLSymbols.EMPTY_STRING;
            if (colonPtr > 0)
                prefix = name.Substring(0, colonPtr);
            string uri = currNSMap.GetURI(fSymbolTable.AddSymbol(prefix));
            string localpart = (colonPtr == 0)?name:name.Substring(colonPtr+1);
            if (prefix == XMLSymbols.EMPTY_STRING && uri == null && schemaDoc.fIsChameleonSchema)
                uri = schemaDoc.fTargetNamespace;
            if (uri == null)
                return ","+localpart;
            return uri+","+localpart;
        }

        // findQName(String, XSDocumentInfo):  String
        
        // This function looks among the children of curr for an element of type elementSought.
        // If it finds one, it evaluates whether its ref attribute contains a reference
        // to originalQName.  If it does, it returns 1 + the value returned by
        // calls to itself on all other children.  In all other cases it returns 0 plus
        // the sum of the values returned by calls to itself on curr's children.
        // It also resets the value of ref so that it will refer to the renamed type from the schema
        // being redefined.
        private int ChangeRedefineGroup(string originalQName, string elementSought, string newName, Element curr, XSDocumentInfo schemaDoc)
        {
            int result = 0;
            for (Element child = DOMUtil.GetFirstChildElement(curr);
            child != null; child = DOMUtil.GetNextSiblingElement(child)) {
                string name = DOMUtil.GetLocalName(child);
                if (!name.Equals(elementSought, StringComparison.Ordinal))
                    result += ChangeRedefineGroup(originalQName, elementSought, newName, child, schemaDoc);
                else {
                    string @ref = child.GetAttribute( SchemaSymbols.ATT_REF );
                    if (@ref.Length != 0) {
                        string processedRef = FindQName(@ref, schemaDoc);
                        if (originalQName.Equals(processedRef, StringComparison.Ordinal)) {
                            string prefix = XMLSymbols.EMPTY_STRING;
                            int colonptr = @ref.IndexOf(":", StringComparison.Ordinal);
                            if (colonptr > 0) {
                                prefix = @ref.Substring(0, colonptr);
                                child.SetAttribute(SchemaSymbols.ATT_REF, prefix + ":" + newName);
                            }
                            else
                                child.SetAttribute(SchemaSymbols.ATT_REF, newName);
                            result++;
                            if (elementSought.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                                string minOccurs = child.GetAttribute( SchemaSymbols.ATT_MINOCCURS );
                                string maxOccurs = child.GetAttribute( SchemaSymbols.ATT_MAXOCCURS );
                                if (!((maxOccurs.Length == 0 || maxOccurs.Equals("1", StringComparison.Ordinal))
                                        && (minOccurs.Length == 0 || minOccurs.Equals("1", StringComparison.Ordinal)))) {
                                    ReportSchemaError("src-redefine.6.1.2", new object [] {@ref}, child);
                                }
                            }
                        }
                    } // if ref was null some other stage of processing will flag the error
                }
            }
            return result;
        }

        // changeRedefineGroup
        
        // this method returns the XSDocumentInfo object that contains the
        // component corresponding to decl.  If components from this
        // document cannot be referred to from those of currSchema, this
        // method returns null; it's up to the caller to throw an error.
        // @param:  currSchema:  the XSDocumentInfo object containing the
        // decl ref'ing us.
        // @param:  decl:  the declaration being ref'd.
        // this method is superficial now. ---Jack
        private XSDocumentInfo FindXSDocumentForDecl(XSDocumentInfo currSchema, Element decl, XSDocumentInfo decl_Doc)
        {

            if (DEBUG_NODE_POOL) {
                Console.Out.WriteLine("DOCUMENT NS:"+ currSchema.fTargetNamespace+" hashcode:"+ ((object)currSchema.fSchemaElement).JavaHashCode());
            }
            object temp = decl_Doc;
            if (temp == null) {
                // something went badly wrong; we don't know this doc?
                return null;
            }
            XSDocumentInfo declDocInfo = (XSDocumentInfo)temp;
            return declDocInfo;
            /*********
             Logic here is unnecessary after schema WG's recent decision to allow
             schema components from one document to refer to components of any other,
             so long as there's some include/import/redefine path amongst them.
             If they rver reverse this decision the code's right here though...  - neilg
             // now look in fDependencyMap to see if this is reachable
              if(((Vector)fDependencyMap.get(currSchema)).contains(declDocInfo)) {
              return declDocInfo;
              }
              // obviously the requesting doc didn't include, redefine or
               // import the one containing decl...
                return null;
                **********/
        }

        // findXSDocumentForDecl(XSDocumentInfo, Element):  XSDocumentInfo
        
        // returns whether more than <annotation>s occur in children of elem
        private bool NonAnnotationContent(Element elem)
        {
            for(Element child = DOMUtil.GetFirstChildElement(elem); child != null; child = DOMUtil.GetNextSiblingElement(child)) {
                if(!(DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal))) return true;
            }
            return false;
        }

        // nonAnnotationContent(Element):  boolean
        private void SetSchemasVisible(XSDocumentInfo startSchema)
        {
            if (DOMUtil.IsHidden(startSchema.fSchemaElement, fHiddenNodes)) {
                // make it visible
                DOMUtil.SetVisible(startSchema.fSchemaElement, fHiddenNodes);
                List<XSDocumentInfo> dependingSchemas = fDependencyMap.Get(startSchema);
                for (int i = 0; i < dependingSchemas.Count; i++) {
                    SetSchemasVisible((XSDocumentInfo)dependingSchemas[i]);
                }
            }
            // if it's visible already than so must be its children
        }

        // setSchemasVisible(XSDocumentInfo): void
        private SimpleLocator xl = new SimpleLocator();

        /// <summary>
        /// Extract location information from an Element node, and create a
        /// new SimpleLocator object from such information. Returning null means
        /// no information can be retrieved from the element.
        /// </summary>
        public virtual SimpleLocator Element2Locator(Element e)
        {
            if (!( e is ElementImpl))
                return null;

            SimpleLocator l = new SimpleLocator();
            return Element2Locator(e, l) ? l : null;
        }

        /// <summary>
        /// Extract location information from an Element node, store such
        /// information in the passed-in SimpleLocator object, then return
        /// true. Returning false means can't extract or store such information.
        /// </summary>
        public virtual bool Element2Locator(Element e, SimpleLocator l)
        {
            if (l == null)
                return false;
            if (e is ElementImpl) {
                ElementImpl ele = (ElementImpl)e;
                // get system id from document object
                Document doc = ele.OwnerDocument;
                string sid = (string)fDoc2SystemId[DOMUtil.GetRoot(doc)];
                // line/column numbers are stored in the element node
                int line = ele.LineNumber;
                int column = ele.ColumnNumber;
                l.SetValues(sid, sid, line, column, ele.CharacterOffset);
                return true;
            }
            return false;
        }

        public virtual void ReportSchemaError(string key, object[] args, Element ele)
        {
            ReportSchemaError(key, args, ele, null);
        }

        internal virtual void ReportSchemaError(string key, object[] args, Element ele, Exception exception)
        {
            if (Element2Locator(ele, xl)) {
                fErrorReporter.ReportError(xl, XSMessageFormatter.SCHEMA_DOMAIN,
                        key, args, XMLErrorReporter.SEVERITY_ERROR, exception);
            }
            else {
                fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                        key, args, XMLErrorReporter.SEVERITY_ERROR, exception);
            }
        }

        public virtual void ReportSchemaWarning(string key, object[] args, Element ele)
        {
            ReportSchemaWarning(key, args, ele, null);
        }

        internal virtual void ReportSchemaWarning(string key, object[] args, Element ele, Exception exception)
        {
            if (Element2Locator(ele, xl)) {
                fErrorReporter.ReportError(xl, XSMessageFormatter.SCHEMA_DOMAIN,
                        key, args, XMLErrorReporter.SEVERITY_WARNING, exception);
            }
            else {
                fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN,
                        key, args, XMLErrorReporter.SEVERITY_WARNING, exception);
            }
        }

        /// <summary>
        /// Grammar pool used for validating annotations. This will return all of the
        /// grammars from the grammar bucket. It will also return an object for the
        /// schema for schemas which will contain at least the relevant declarations
        /// for annotations.
        /// </summary>
        // PORT: Java uses this private type in internal member signatures; C# needs the same access.
        internal class XSAnnotationGrammarPool : XMLGrammarPool
        {
            private XSGrammarBucket fGrammarBucket;

            private Grammar[] fInitialGrammarSet;

            private short fSchemaVersion;

            internal XSAnnotationGrammarPool(short schemaVersion)
            {
                fSchemaVersion = schemaVersion;
            }

            public virtual Grammar[] RetrieveInitialGrammarSet(string grammarType)
            {
                if (grammarType == XMLGrammarDescriptionConstants.XML_SCHEMA) {
                    if (fInitialGrammarSet == null) {
                        if (fGrammarBucket == null) {
                            fInitialGrammarSet = new Grammar [] {SchemaGrammar.Schema4Annotations.GetSchema4Annotations(fSchemaVersion)};
                        }
                        else {
                            SchemaGrammar [] schemaGrammars = fGrammarBucket.Grammars;
                            /**
                             * If the grammar bucket already contains the schema for schemas
                             * then we already have the definitions for the parts relevant
                             * to annotations.
                             */
                            for (int i = 0; i < schemaGrammars.Length; ++i) {
                                if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(schemaGrammars[i].TargetNamespace, StringComparison.Ordinal)) {
                                    fInitialGrammarSet = schemaGrammars;
                                    return fInitialGrammarSet;
                                }
                            }
                            Grammar [] grammars = new Grammar[schemaGrammars.Length + 1];
                            Array.Copy(schemaGrammars, 0, grammars, 0, schemaGrammars.Length);
                            grammars[grammars.Length - 1] = SchemaGrammar.Schema4Annotations.GetSchema4Annotations(fSchemaVersion);
                            fInitialGrammarSet = grammars;
                        }
                    }
                    return fInitialGrammarSet;
                }
                return new Grammar[0];
            }

            public virtual void CacheGrammars(string grammarType, Grammar[] grammars)
            {
            }

            public virtual Grammar RetrieveGrammar(XMLGrammarDescription desc)
            {
                if (desc.GrammarType == XMLGrammarDescriptionConstants.XML_SCHEMA) {
                    string tns = ((XMLSchemaDescription) desc).TargetNamespace;
                    if (fGrammarBucket != null) {
                        Grammar grammar = fGrammarBucket.GetGrammar(tns);
                        if (grammar != null) {
                            return grammar;
                        }
                    }
                    if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(tns, StringComparison.Ordinal)) {
                        return SchemaGrammar.Schema4Annotations.GetSchema4Annotations(fSchemaVersion);
                    }
                }
                return null;
            }

            public virtual void RefreshGrammars(XSGrammarBucket gBucket)
            {
                fGrammarBucket = gBucket;
                fInitialGrammarSet = null;
            }

            public virtual void LockPool()
            {
            }

            public virtual void UnlockPool()
            {
            }

            public virtual void Clear()
            {
            }
        }

        /// <summary>
        /// used to identify a reference to a schema document
        /// if the same document is referenced twice with the same key, then
        /// we only need to parse it once.
        ///
        /// When 2 XSDKey's are compared, the following table can be used to
        /// determine whether they are equal:
        ///      inc     red     imp     pre     ins
        /// inc  N/L      ?      N/L     N/L     N/L
        /// red   ?      N/L      ?       ?       ?
        /// imp  N/L      ?      N/P     N/P     N/P
        /// pre  N/L      ?      N/P     N/P     N/P
        /// ins  N/L      ?      N/P     N/P     N/P
        ///
        /// Where: N/L: duplicate when they have the same namespace and location.
        ///         ? : not clear from the spec.
        ///             REVISIT: to simplify the process, also considering
        ///             it's very rare, we treat them as not duplicate.
        ///        N/P: not possible. imp/pre/ins are referenced by namespace.
        ///             when the first time we encounter a schema document for a
        ///             namespace, we create a grammar and store it in the grammar
        ///             bucket. when we see another reference to the same namespace,
        ///             we first check whether a grammar with the same namespace is
        ///             already in the bucket, which is true in this case, so we
        ///             won't create another XSDKey.
        ///
        /// Conclusion from the table: two XSDKey's are duplicate only when all of
        /// the following are true:
        /// 1. They are both "redefine", or neither is "redefine";
        /// 2. They have the same namespace;
        /// 3. They have the same non-null location.
        ///
        /// About 3: if neither has a non-null location, then it's the case where
        /// 2 input streams are provided, but no system ID is provided. We can't tell
        /// whether the 2 streams have the same content, so we treat them as not
        /// duplicate.
        /// </summary>
        private class XSDKey
        {
            internal string systemId;

            internal short referType;

            // for inclue/redefine, this is the enclosing namespace
            // for import/preparse/instance, this is the target namespace
            internal string referNS;

            internal XSDKey(string systemId, short referType, string referNS)
            {
                this.systemId = systemId;
                this.referType = referType;
                this.referNS = referNS;
            }

            public override int GetHashCode()
            {
                // according to the description at the beginning of this class,
                // we use the hashcode of the namespace as the hashcoe of this key.
                return referNS == null ? 0 : referNS.JavaHashCode();
            }

            public override bool Equals(object obj)
            {
                if (!(obj is XSDKey)) {
                    return false;
                }
                XSDKey key = (XSDKey)obj;

                // condition 1: both are redefine
                /** if (referType == XSDDescription.CONTEXT_REDEFINE ||
                        key.referType == XSDDescription.CONTEXT_REDEFINE) {
                    if (referType != key.referType)
                        return false;
                }**/

                // condition 2: same namespace
                if (referNS != key.referNS)
                    return false;

                // condition 3: same non-null location
                if (systemId == null || !systemId.Equals(key.systemId, StringComparison.Ordinal)) {
                    return false;
                }

                return true;
            }
        }

        private sealed class SAX2XNIUtil : ErrorHandlerWrapper
        {
            public static XMLParseException CreateXMLParseException0(SAXParseException exception)
            {
                return CreateXMLParseException(exception);
            }

            public static XNIException CreateXNIException0(SAXException exception)
            {
                return CreateXNIException(exception);
            }
        }

        /// <param name="state"></param>
        public virtual void SetGenerateSyntheticAnnotations(bool state)
        {
            fSchemaParser.SetFeature(GENERATE_SYNTHETIC_ANNOTATIONS, state);
        }

        /// <summary>Set schema 1.1 support</summary>
        /// <param name="state"></param>
        public virtual void SetSchemaVersionInfo(short version, XSConstraints xsConstraints)
        {
            fSchemaVersion = version;
            fXSConstraints = xsConstraints;
            if (version < Constants.SCHEMA_VERSION_1_1) {
                fSupportedVersion = SUPPORTED_VERSION_1_0;
            }
            else {
                fSupportedVersion = SUPPORTED_VERSION_1_1;
                if (fOverrideHandler == null) {
                    fOverrideHandler = new OverrideTransformationManager(this, new DOMOverrideImpl(this));
                }
                if (fDoc2DatatypeXMLVersion == null) {
                    fDoc2DatatypeXMLVersion = new Hashtable();
                }
            }
            fSchemaParser.SetSupportedVersion(fSupportedVersion);
        }

        public virtual string DocumentURI
        {
            get
            {
                return fSchemaParser.Document.DocumentURI;
            }
        }

        public virtual string GetDocumentURI(Element ele)
        {
            return Doc2SystemId(ele);
        }

        public virtual short SchemaVersion
        {
            get
            {
                return fSchemaVersion;
            }
        }
    }
}
