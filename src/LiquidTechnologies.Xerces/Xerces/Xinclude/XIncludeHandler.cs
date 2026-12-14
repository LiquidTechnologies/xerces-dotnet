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
// (org/apache/xerces/xinclude/XIncludeHandler.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xpointer;
using MalformedURIException = LiquidTechnologies.Xerces.Util.URI.MalformedURIException;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Xinclude
{
    /// <summary>
    ///
    /// This is a pipeline component which performs XInclude handling, according to the
    /// W3C specification for XML Inclusions.
    ///
    ///
    /// This component analyzes each event in the pipeline, looking for &lt;include&gt;
    /// elements. An &lt;include&gt; element is one which has a namespace of
    /// <c>http://www.w3.org/2001/XInclude</c> and a localname of <c>include</c>.
    /// When it finds an &lt;include&gt; element, it attempts to include the file specified
    /// in the <c>href</c> attribute of the element.  If inclusion succeeds, all
    /// children of the &lt;include&gt; element are ignored (with the exception of
    /// checking for invalid children as outlined in the specification).  If the inclusion
    /// fails, the &lt;fallback&gt; child of the &lt;include&gt; element is processed.
    ///
    ///
    /// See the <a href="http://www.w3.org/TR/xinclude/">XInclude specification</a> for
    /// more information on how XInclude is to be used.
    ///
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    ///
    /// <ul>
    ///  <li>http://xml.org/sax/features/allow-dtd-events-after-endDTD</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-resolver</li>
    /// </ul>
    /// Optional property:
    /// <ul>
    ///  <li>http://apache.org/xml/properties/input-buffer-size</li>
    /// </ul>
    ///
    /// Furthermore, the <c>NamespaceContext</c> used in the pipeline is required
    /// to be an instance of <c>XIncludeNamespaceSupport</c>.
    ///
    ///
    /// Currently, this implementation has only partial support for the XInclude specification.
    /// Specifically, it is missing support for XPointer document fragments.  Thus, only whole
    /// documents can be included using this component in the pipeline.
    ///
    /// </summary>
    /// <seealso cref="XIncludeNamespaceSupport"/>
    public class XIncludeHandler : XMLComponent, XMLDocumentFilter, XMLDTDFilter
    {
        public const string XINCLUDE_DEFAULT_CONFIGURATION = "org.apache.xerces.parsers.XIncludeParserConfiguration";

        public const string HTTP_ACCEPT = "Accept";

        public const string HTTP_ACCEPT_LANGUAGE = "Accept-Language";

        public const string XPOINTER = "xpointer";

        public static readonly string XINCLUDE_NS_URI = "http://www.w3.org/2001/XInclude";

        public const string XINCLUDE_INCLUDE = "include";

        public const string XINCLUDE_FALLBACK = "fallback";

        public const string XINCLUDE_PARSE_XML = "xml";

        public const string XINCLUDE_PARSE_TEXT = "text";

        public const string XINCLUDE_ATTR_HREF = "href";

        public const string XINCLUDE_ATTR_PARSE = "parse";

        public const string XINCLUDE_ATTR_ENCODING = "encoding";

        public const string XINCLUDE_ATTR_ACCEPT = "accept";

        public const string XINCLUDE_ATTR_ACCEPT_LANGUAGE = "accept-language";

        // Top Level Information Items have [included] property in infoset
        public const string XINCLUDE_INCLUDED = "[included]";

        /// <summary>The identifier for the Augmentation that contains the current base URI</summary>
        public const string CURRENT_BASE_URI = "currentBaseURI";

        // used for adding [base URI] attributes
        private const string XINCLUDE_BASE = "base";

        private static readonly QName XML_BASE_QNAME = new QName(
            XMLSymbols.PREFIX_XML,
            XINCLUDE_BASE,
            (XMLSymbols.PREFIX_XML + ":" + XINCLUDE_BASE),
            NamespaceContextConstants.XML_URI);

        // used for adding [language] attributes
        private const string XINCLUDE_LANG = "lang";

        private static readonly QName XML_LANG_QNAME = new QName(
            XMLSymbols.PREFIX_XML,
            XINCLUDE_LANG,
            (XMLSymbols.PREFIX_XML + ":" + XINCLUDE_LANG),
            NamespaceContextConstants.XML_URI);

        private static readonly QName NEW_NS_ATTR_QNAME = new QName(
            XMLSymbols.PREFIX_XMLNS,
            "",
            XMLSymbols.PREFIX_XMLNS + ":",
            NamespaceContextConstants.XMLNS_URI);

        // Processing States
        // The maximum number of nested XInclude operations that will be processed.
        // This prevents hostile or accidentally recursive documents from exhausting
        // the parser stack.
        private const int MAX_INCLUDE_DEPTH = 100;

        private const int STATE_NORMAL_PROCESSING = 1;

        // we go into this state after a successful include (thus we ignore the children
        // of the include) or after a fallback
        private const int STATE_IGNORE = 2;

        // we go into this state after a failed include.  If we don't encounter a fallback
        // before we reach the end include tag, it's a fatal error
        private const int STATE_EXPECT_FALLBACK = 3;

        // recognized features and properties
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: schema validation.</summary>
        protected internal static readonly string SCHEMA_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_VALIDATION_FEATURE;

        /// <summary>Feature identifier: dynamic validation.</summary>
        protected internal static readonly string DYNAMIC_VALIDATION = Constants.XERCES_FEATURE_PREFIX + Constants.DYNAMIC_VALIDATION_FEATURE;

        /// <summary>Feature identifier: allow notation and unparsed entity events to be sent out of order.</summary>
        protected internal static readonly string ALLOW_UE_AND_NOTATION_EVENTS = Constants.SAX_FEATURE_PREFIX
            + Constants.ALLOW_DTD_EVENTS_AFTER_ENDDTD_FEATURE;

        /// <summary>Feature identifier: fixup base URIs.</summary>
        protected internal static readonly string XINCLUDE_FIXUP_BASE_URIS = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FIXUP_BASE_URIS_FEATURE;

        /// <summary>Feature identifier: fixup language.</summary>
        protected internal static readonly string XINCLUDE_FIXUP_LANGUAGE = Constants.XERCES_FEATURE_PREFIX + Constants.XINCLUDE_FIXUP_LANGUAGE_FEATURE;

        /// <summary>Property identifier: JAXP schema language.</summary>
        protected internal static readonly string JAXP_SCHEMA_LANGUAGE = Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE;

        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>property identifier: security manager.</summary>
        protected internal static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>property identifier: buffer size.</summary>
        protected internal static readonly string BUFFER_SIZE = Constants.XERCES_PROPERTY_PREFIX + Constants.BUFFER_SIZE_PROPERTY;

        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = { ALLOW_UE_AND_NOTATION_EVENTS, XINCLUDE_FIXUP_BASE_URIS, XINCLUDE_FIXUP_LANGUAGE };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = { true, true, true };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = { ERROR_REPORTER, ENTITY_RESOLVER, SECURITY_MANAGER, BUFFER_SIZE };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = { null, null, null, JavaInteger.ValueOf(XMLEntityManager.DEFAULT_BUFFER_SIZE) };

        // instance variables
        
        // for XMLDocumentFilter
        protected internal XMLDocumentHandler fDocumentHandler;

        protected internal XMLDocumentSource fDocumentSource;

        // for XMLDTDFilter
        protected internal XMLDTDHandler fDTDHandler;

        protected internal XMLDTDSource fDTDSource;

        // for XIncludeHandler
        protected internal XIncludeHandler fParentXIncludeHandler;

        // The number of include levels above this handler.
        private int fIncludeDepth;

        // for buffer size in XIncludeTextReader
        protected internal int fBufferSize = XMLEntityManager.DEFAULT_BUFFER_SIZE;

        // It "feels wrong" to store this value here.  However,
        // calculating it can be time consuming, so we cache it.
        // It's never going to change in the lifetime of this XIncludeHandler
        protected internal string fParentRelativeURI;

        // we cache the child parser configuration, so we don't have to re-create
        // the objects when the parser is re-used
        protected internal XMLParserConfiguration fChildConfig;

        // The cached child parser configuration, may contain a
        // XInclude or XPointer Handler.  Cache both these
        protected internal XMLParserConfiguration fXIncludeChildConfig;

        protected internal XMLParserConfiguration fXPointerChildConfig;

        // The XPointerProcessor
        protected internal XPointerProcessor fXPtrProcessor = null;

        protected internal XMLLocator fDocLocation;

        protected internal XMLLocatorWrapper fXIncludeLocator = new XMLLocatorWrapper();

        protected internal XIncludeMessageFormatter fXIncludeMessageFormatter = new XIncludeMessageFormatter();

        protected internal XIncludeNamespaceSupport fNamespaceContext;

        protected internal SymbolTable fSymbolTable;

        protected internal XMLErrorReporter fErrorReporter;

        protected internal XMLEntityResolver fEntityResolver;

        protected internal SecurityManager fSecurityManager;

        // these are needed for text include processing
        protected internal XIncludeTextReader fXInclude10TextReader;

        protected internal XIncludeTextReader fXInclude11TextReader;

        // these are needed for XML Base processing
        protected internal readonly XMLResourceIdentifier fCurrentBaseURI;

        protected internal readonly IntStack fBaseURIScope;

        protected internal readonly JavaStack fBaseURI;

        protected internal readonly JavaStack fLiteralSystemID;

        protected internal readonly JavaStack fExpandedSystemID;

        // these are needed for Language Fixup
        protected internal readonly IntStack fLanguageScope;

        protected internal readonly JavaStack fLanguageStack;

        protected internal string fCurrentLanguage;

        protected internal string fHrefFromParent;

        // used for passing features on to child XIncludeHandler objects
        protected internal ParserConfigurationSettings fSettings;

        // The current element depth.  We start at depth 0 (before we've reached any elements).
        // The first element is at depth 1.
        private int fDepth;

        // The current element depth of the result infoset.
        private int fResultDepth;

        // this value must be at least 1
        private const int INITIAL_SIZE = 8;

        // Used to ensure that fallbacks are always children of include elements,
        // and that include elements are never children of other include elements.
        // An index contains true if the ancestor of the current element which resides
        // at that depth was an include element.
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private bool[] fSawInclude;

        // Ensures that only one fallback element can be at a single depth.
        // An index contains true if we have seen any fallback elements at that depth,
        // and it is only reset to false when the end tag of the parent is encountered.
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private bool[] fSawFallback;

        // The state of the processor at each given depth.
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fState;

        // buffering the necessary DTD events
        private readonly ArrayList fNotations;

        private readonly ArrayList fUnparsedEntities;

        // flags which control whether base URI or language fixup is performed.
        private bool fFixupBaseURIs = true;

        private bool fFixupLanguage = true;

        // for SAX compatibility.
        // Has the value of the ALLOW_UE_AND_NOTATION_EVENTS feature
        private bool fSendUEAndNotationEvents;

        // track the version of the document being parsed
        private bool fIsXML11;

        // track whether a DTD is being parsed
        private bool fInDTD;

        // tracks whether content has been reported on the child pipeline
        internal bool fHasIncludeReportedContent;

        // track whether the root element of the result infoset has been processed
        private bool fSeenRootElement;

        // track whether the child config needs its features refreshed
        private bool fNeedCopyFeatures = true;

        // Constructors
        public XIncludeHandler()
        {
            fSawInclude = new bool[INITIAL_SIZE];
            fSawFallback = new bool[INITIAL_SIZE];
            fState = new int[INITIAL_SIZE];
                    fDepth = 0;

                    fSawFallback[fDepth] = false;
                    fSawInclude[fDepth] = false;
                    fState[fDepth] = STATE_NORMAL_PROCESSING;
                    fNotations = new ArrayList();
                    fUnparsedEntities = new ArrayList();

                    fBaseURIScope = new IntStack();
                    fBaseURI = new JavaStack();
                    fLiteralSystemID = new JavaStack();
                    fExpandedSystemID = new JavaStack();
                    fCurrentBaseURI = new XMLResourceIdentifierImpl();

                    fLanguageScope = new IntStack();
                    fLanguageStack = new JavaStack();
                    fCurrentLanguage = null;
        }

        // XMLComponent methods
        public virtual void Reset(XMLComponentManager componentManager)
        {
            fNamespaceContext = null;
            fDepth = 0;
            fResultDepth = IsRootDocument ? 0 : fParentXIncludeHandler.GetResultDepth();
            fNotations.Clear();
            fUnparsedEntities.Clear();
            fParentRelativeURI = null;
            fIsXML11 = false;
            fInDTD = false;
            fSeenRootElement = false;

            fBaseURIScope.Clear();
            fBaseURI.Clear();
            fLiteralSystemID.Clear();
            fExpandedSystemID.Clear();
            fLanguageScope.Clear();
            fLanguageStack.Clear();

            // REVISIT: Find a better method for maintaining
            // the state of the XInclude processor. These arrays
            // can potentially grow quite large. Cleaning them
            // out on reset may be very time consuming. -- mrglavas
            //
            // clear the previous settings from the arrays
            for (int i = 0; i < fState.Length; ++i) {
                fState[i] = STATE_NORMAL_PROCESSING;
            }
            for (int i = 0; i < fSawFallback.Length; ++i) {
                fSawFallback[i] = false;
            }
            for (int i = 0; i < fSawInclude.Length; ++i) {
                fSawInclude[i] = false;
            }

            try {
                if (!componentManager.GetFeature(PARSER_SETTINGS)) {
                    // if parser settings have not changed return.
                    return;
                }
            }
            catch (XMLConfigurationException) {}

            // parser settings changed. Need to refresh features on child config.
            fNeedCopyFeatures = true;

            try {
                fSendUEAndNotationEvents =
                    componentManager.GetFeature(ALLOW_UE_AND_NOTATION_EVENTS);
                if (fChildConfig != null) {
                    fChildConfig.SetFeature(
                        ALLOW_UE_AND_NOTATION_EVENTS,
                        fSendUEAndNotationEvents);
                }
            }
            catch (XMLConfigurationException) {
            }

            try {
                fFixupBaseURIs =
                    componentManager.GetFeature(XINCLUDE_FIXUP_BASE_URIS);
                if (fChildConfig != null) {
                    fChildConfig.SetFeature(
                        XINCLUDE_FIXUP_BASE_URIS,
                        fFixupBaseURIs);
                }
            }
            catch (XMLConfigurationException) {
                fFixupBaseURIs = true;
            }

            try {
                fFixupLanguage =
                    componentManager.GetFeature(XINCLUDE_FIXUP_LANGUAGE);
                if (fChildConfig != null) {
                    fChildConfig.SetFeature(
                        XINCLUDE_FIXUP_LANGUAGE,
                        fFixupLanguage);
                }
            }
            catch (XMLConfigurationException) {
                fFixupLanguage = true;
            }

            // Get symbol table.
            try {
                SymbolTable value =
                    (SymbolTable)componentManager.GetProperty(SYMBOL_TABLE);
                if (value != null) {
                    fSymbolTable = value;
                    if (fChildConfig != null) {
                        fChildConfig.SetProperty(SYMBOL_TABLE, value);
                    }
                }
            }
            catch (XMLConfigurationException) {
                fSymbolTable = null;
            }

            // Get error reporter.
            try {
                XMLErrorReporter value =
                    (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);
                if (value != null) {
                    SetErrorReporter(value);
                    if (fChildConfig != null) {
                        fChildConfig.SetProperty(ERROR_REPORTER, value);
                    }
                }
            }
            catch (XMLConfigurationException) {
                fErrorReporter = null;
            }

            // Get entity resolver.
            try {
                XMLEntityResolver value =
                    (XMLEntityResolver)componentManager.GetProperty(
                        ENTITY_RESOLVER);

                if (value != null) {
                    fEntityResolver = value;
                    if (fChildConfig != null) {
                        fChildConfig.SetProperty(ENTITY_RESOLVER, value);
                    }
                }
            }
            catch (XMLConfigurationException) {
                fEntityResolver = null;
            }

            // Get security manager.
            try {
                SecurityManager value =
                    (SecurityManager)componentManager.GetProperty(
                        SECURITY_MANAGER);

                if (value != null) {
                    fSecurityManager = value;
                    if (fChildConfig != null) {
                        fChildConfig.SetProperty(SECURITY_MANAGER, value);
                    }
                }
            }
            catch (XMLConfigurationException) {
                fSecurityManager = null;
            }

            // Get buffer size.
            try {
                int? value =
                    (int?)componentManager.GetProperty(
                        BUFFER_SIZE);

                if (value != null && value.Value > 0) {
                    fBufferSize = value.Value;
                    if (fChildConfig != null) {
                        fChildConfig.SetProperty(BUFFER_SIZE, value);
                    }
                }
                else {
                    fBufferSize = ((int?)GetPropertyDefault(BUFFER_SIZE)).Value;
                }
            }
            catch (XMLConfigurationException) {
                fBufferSize = ((int?)GetPropertyDefault(BUFFER_SIZE)).Value;
            }

            // Reset XML 1.0 text reader.
            if (fXInclude10TextReader != null) {
                fXInclude10TextReader.SetBufferSize(fBufferSize);
            }
            // Reset XML 1.1 text reader.
            if (fXInclude11TextReader != null) {
                fXInclude11TextReader.SetBufferSize(fBufferSize);
            }

            fSettings = new ParserConfigurationSettings();
            CopyFeatures(componentManager, fSettings);

            // We don't want a schema validator on the new pipeline,
            // so if it was enabled, we set the feature to false.
            try {
                if (componentManager.GetFeature(SCHEMA_VALIDATION)) {
                    fSettings.SetFeature(SCHEMA_VALIDATION, false);
                    // If the value of the JAXP 1.2 schema language property
                    // is http://www.w3.org/2001/XMLSchema we're only validating
                    // against XML schema so we disable validation on the new pipeline.
                    if (Constants.NS_XMLSCHEMA.Equals(componentManager.GetProperty(JAXP_SCHEMA_LANGUAGE))) {
                        fSettings.SetFeature(VALIDATION, false);
                    }
                    // If the validation feature was also enabled we turn on
                    // dynamic validation, so that DTD validation is performed
                    // on the included documents only if they have a DOCTYPE.
                    // This is consistent with the behaviour on the main pipeline.
                    else if (componentManager.GetFeature(VALIDATION)) {
                        fSettings.SetFeature(DYNAMIC_VALIDATION, true);
                    }
                }
            }
            catch (XMLConfigurationException) {}

            // Don't reset fChildConfig -- we don't want it to share the same components.
            // It will be reset when it is actually used to parse something.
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
            if (featureId.Equals(ALLOW_UE_AND_NOTATION_EVENTS, StringComparison.Ordinal)) {
                fSendUEAndNotationEvents = state;
            }
            if (fSettings != null) {
                fNeedCopyFeatures = true;
                fSettings.SetFeature(featureId, state);
            }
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
        /// <param name="propertyId">the property identifier</param>
        /// <param name="value">the value of the property</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized or cannot be set</exception>
        public virtual void SetProperty(string propertyId, object value)
        {
            if (propertyId.Equals(SYMBOL_TABLE, StringComparison.Ordinal)) {
                fSymbolTable = (SymbolTable)value;
                if (fChildConfig != null) {
                    fChildConfig.SetProperty(propertyId, value);
                }
                return;
            }
            if (propertyId.Equals(ERROR_REPORTER, StringComparison.Ordinal)) {
                SetErrorReporter((XMLErrorReporter)value);
                if (fChildConfig != null) {
                    fChildConfig.SetProperty(propertyId, value);
                }
                return;
            }
            if (propertyId.Equals(ENTITY_RESOLVER, StringComparison.Ordinal)) {
                fEntityResolver = (XMLEntityResolver)value;
                if (fChildConfig != null) {
                    fChildConfig.SetProperty(propertyId, value);
                }
                return;
            }
            if (propertyId.Equals(SECURITY_MANAGER, StringComparison.Ordinal)) {
                fSecurityManager = (SecurityManager)value;
                if (fChildConfig != null) {
                    fChildConfig.SetProperty(propertyId, value);
                }
                return;
            }
            if (propertyId.Equals(BUFFER_SIZE, StringComparison.Ordinal)) {
                int? bufferSize = (int?) value;
                if (fChildConfig != null) {
                    fChildConfig.SetProperty(propertyId, value);
                }
                if (bufferSize != null && bufferSize.Value > 0) {
                    fBufferSize = bufferSize.Value;
                    // Reset XML 1.0 text reader.
                    if (fXInclude10TextReader != null) {
                        fXInclude10TextReader.SetBufferSize(fBufferSize);
                    }
                    // Reset XML 1.1 text reader.
                    if (fXInclude11TextReader != null) {
                        fXInclude11TextReader.SetBufferSize(fBufferSize);
                    }
                }
                return;
            }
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

        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return fDocumentHandler;
            }
            set
            {
                if (fDocumentHandler != value) {
                    fDocumentHandler = value;
                    if (fXIncludeChildConfig != null) {
                        fXIncludeChildConfig.DocumentHandler = value;
                    }
                    if (fXPointerChildConfig != null) {
                        fXPointerChildConfig.DocumentHandler = value;
                    }
                }
            }
        }

        // XMLDocumentHandler methods
        /// <summary>
        /// Event sent at the start of the document.
        ///
        /// A fatal error will occur here, if it is detected that this document has been processed
        /// before.
        ///
        /// This event is only passed on to the document handler if this is the root document.
        /// </summary>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {

            // we do this to ensure that the proper location is reported in errors
            // otherwise, the locator from the root document would always be used
            fErrorReporter.SetDocumentLocator(locator);

            if (!(namespaceContext is XIncludeNamespaceSupport)) {
                ReportFatalError("IncompatibleNamespaceContext");
            }
            fNamespaceContext = (XIncludeNamespaceSupport)namespaceContext;
            fDocLocation = locator;
            fXIncludeLocator.Locator = fDocLocation;

            // initialize the current base URI
            SetupCurrentBaseURI(locator);
            SaveBaseURI();
            if (augs == null) {
                augs = new AugmentationsImpl();
            }
            augs.PutItem(CURRENT_BASE_URI, fCurrentBaseURI);

            // abort here if we detect a recursive include
            if (!IsRootDocument) {
                fParentXIncludeHandler.fHasIncludeReportedContent = true;
                if (fParentXIncludeHandler.SearchForRecursiveIncludes(
                    fCurrentBaseURI.ExpandedSystemId)) {
                    ReportFatalError(
                            "RecursiveInclude",
                            new object[] { fCurrentBaseURI.ExpandedSystemId});
                }
            }

            // initialize the current language
            fCurrentLanguage = XMLSymbols.EMPTY_STRING;
            SaveLanguage(fCurrentLanguage);

            if (IsRootDocument && fDocumentHandler != null) {
                fDocumentHandler.StartDocument(
                    fXIncludeLocator,
                    encoding,
                    namespaceContext,
                    augs);
            }
        }

        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
            fIsXML11 = "1.1".Equals(version, StringComparison.Ordinal);
            if (IsRootDocument && fDocumentHandler != null) {
                fDocumentHandler.XmlDecl(version, encoding, standalone, augs);
            }
        }

        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
            if (IsRootDocument && fDocumentHandler != null) {
                fDocumentHandler.DoctypeDecl(rootElement, publicId, systemId, augs);
            }
        }

        public virtual void Comment(XMLString text, Augmentations augs)
        {
            if (!fInDTD) {
                if (fDocumentHandler != null
                    && State == STATE_NORMAL_PROCESSING) {
                    fDepth++;
                    augs = ModifyAugmentations(augs);
                    fDocumentHandler.Comment(text, augs);
                    fDepth--;
                }
            }
            else if (fDTDHandler != null) {
                fDTDHandler.Comment(text, augs);
            }
        }

        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
            if (!fInDTD) {
                if (fDocumentHandler != null
                    && State == STATE_NORMAL_PROCESSING) {
                    // we need to change the depth like this so that modifyAugmentations() works
                    fDepth++;
                    augs = ModifyAugmentations(augs);
                    fDocumentHandler.ProcessingInstruction(target, data, augs);
                    fDepth--;
                }
            }
            else if (fDTDHandler != null) {
                fDTDHandler.ProcessingInstruction(target, data, augs);
            }
        }

        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            fDepth++;
            int lastState = GetState(fDepth - 1);
            // If the last two states were fallback then this must be a descendant of an include
            // child which isn't a fallback. The specification says we should ignore such elements
            // and their children.
            if (lastState == STATE_EXPECT_FALLBACK && GetState(fDepth - 2) == STATE_EXPECT_FALLBACK) {
                State = STATE_IGNORE;
            }
            else {
                State = lastState;
            }

            // we process the xml:base and xml:lang attributes regardless
            // of what type of element it is.
            ProcessXMLBaseAttributes(attributes);
            if (fFixupLanguage) {
                ProcessXMLLangAttributes(attributes);
            }

            if (IsIncludeElement(element)) {
                bool success = this.HandleIncludeElement(attributes);
                if (success) {
                    State = STATE_IGNORE;
                }
                else {
                    State = STATE_EXPECT_FALLBACK;
                }
            }
            else if (IsFallbackElement(element)) {
                this.HandleFallbackElement();
            }
            else if (HasXIncludeNamespace(element)) {
                if (GetSawInclude(fDepth - 1)) {
                    ReportFatalError(
                        "IncludeChild",
                        new object[] { element.rawname });
                }
                if (GetSawFallback(fDepth - 1)) {
                    ReportFatalError(
                        "FallbackChild",
                        new object[] { element.rawname });
                }
                if (State == STATE_NORMAL_PROCESSING) {
                    if (fResultDepth++ == 0) {
                        CheckMultipleRootElements();
                    }
                    if (fDocumentHandler != null) {
                        augs = ModifyAugmentations(augs);
                        attributes = ProcessAttributes(attributes);
                        fDocumentHandler.StartElement(element, attributes, augs);
                    }
                }
            }
            else if (State == STATE_NORMAL_PROCESSING) {
                if (fResultDepth++ == 0) {
                    CheckMultipleRootElements();
                }
                if (fDocumentHandler != null) {
                    augs = ModifyAugmentations(augs);
                    attributes = ProcessAttributes(attributes);
                    fDocumentHandler.StartElement(element, attributes, augs);
                }
            }
        }

        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            fDepth++;
            int lastState = GetState(fDepth - 1);
            // If the last two states were fallback then this must be a descendant of an include
            // child which isn't a fallback. The specification says we should ignore such elements
            // and their children.
            if (lastState == STATE_EXPECT_FALLBACK && GetState(fDepth - 2) == STATE_EXPECT_FALLBACK) {
                State = STATE_IGNORE;
            }
            else {
                State = lastState;
            }

            // we process the xml:base and xml:lang attributes regardless
            // of what type of element it is.
            ProcessXMLBaseAttributes(attributes);
            if (fFixupLanguage) {
                ProcessXMLLangAttributes(attributes);
            }

            if (IsIncludeElement(element)) {
                bool success = this.HandleIncludeElement(attributes);
                if (success) {
                    State = STATE_IGNORE;
                }
                else {
                    ReportFatalError("NoFallback");
                }
            }
            else if (IsFallbackElement(element)) {
                this.HandleFallbackElement();
            }
            else if (HasXIncludeNamespace(element)) {
                if (GetSawInclude(fDepth - 1)) {
                    ReportFatalError(
                        "IncludeChild",
                        new object[] { element.rawname });
                }
                if (GetSawFallback(fDepth - 1)) {
                    ReportFatalError(
                        "FallbackChild",
                        new object[] { element.rawname });
                }
                if (State == STATE_NORMAL_PROCESSING) {
                    if (fResultDepth == 0) {
                        CheckMultipleRootElements();
                    }
                    if (fDocumentHandler != null) {
                        augs = ModifyAugmentations(augs);
                        attributes = ProcessAttributes(attributes);
                        fDocumentHandler.EmptyElement(element, attributes, augs);
                    }
                }
            }
            else if (State == STATE_NORMAL_PROCESSING) {
                if (fResultDepth == 0) {
                    CheckMultipleRootElements();
                }
                if (fDocumentHandler != null) {
                    augs = ModifyAugmentations(augs);
                    attributes = ProcessAttributes(attributes);
                    fDocumentHandler.EmptyElement(element, attributes, augs);
                }
            }
            // reset the out of scope stack elements
            SetSawFallback(fDepth + 1, false);
            SetSawInclude(fDepth, false);

            // check if an xml:base has gone out of scope
            if (fBaseURIScope.Size() > 0 && fDepth == fBaseURIScope.Peek()) {
                // pop the values from the stack
                RestoreBaseURI();
            }
            fDepth--;
        }

        public virtual void EndElement(QName element, Augmentations augs)
        {

            if (IsIncludeElement(element)) {
                // if we're ending an include element, and we were expecting a fallback
                // we check to see if the children of this include element contained a fallback
                if (State == STATE_EXPECT_FALLBACK
                    && !GetSawFallback(fDepth + 1)) {
                    ReportFatalError("NoFallback");
                }
            }
            if (IsFallbackElement(element)) {
                // the state would have been set to normal processing if we were expecting the fallback element
                // now that we're done processing it, we should ignore all the other children of the include element
                if (State == STATE_NORMAL_PROCESSING) {
                    State = STATE_IGNORE;
                }
            }
            else if (State == STATE_NORMAL_PROCESSING) {
                --fResultDepth;
                if (fDocumentHandler != null) {
                    fDocumentHandler.EndElement(element, augs);
                }
            }

            // reset the out of scope stack elements
            SetSawFallback(fDepth + 1, false);
            SetSawInclude(fDepth, false);

            // check if an xml:base has gone out of scope
            if (fBaseURIScope.Size() > 0 && fDepth == fBaseURIScope.Peek()) {
                // pop the values from the stack
                RestoreBaseURI();
            }

            // check if an xml:lang has gone out of scope
            if (fLanguageScope.Size() > 0 && fDepth == fLanguageScope.Peek()) {
                // pop the language from the stack
                fCurrentLanguage = RestoreLanguage();
            }

            fDepth--;
        }

        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier resId, string encoding, Augmentations augs)
        {
            if (State == STATE_NORMAL_PROCESSING) {
                if (fResultDepth == 0) {
                    if (augs != null && true.Equals(augs.GetItem(Constants.ENTITY_SKIPPED))) {
                        ReportFatalError("UnexpandedEntityReferenceIllegal");
                    }
                }
                else if (fDocumentHandler != null) {
                    fDocumentHandler.StartGeneralEntity(name, resId, encoding, augs);
                }
            }
        }

        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {
            if (fDocumentHandler != null
                && State == STATE_NORMAL_PROCESSING) {
                fDocumentHandler.TextDecl(version, encoding, augs);
            }
        }

        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
            if (fDocumentHandler != null
                && State == STATE_NORMAL_PROCESSING
                && fResultDepth != 0) {
                fDocumentHandler.EndGeneralEntity(name, augs);
            }
        }

        public virtual void Characters(XMLString text, Augmentations augs)
        {
            if (State == STATE_NORMAL_PROCESSING) {
                if (fResultDepth == 0) {
                    CheckWhitespace(text);
                }
                else if (fDocumentHandler != null) {
                    // we need to change the depth like this so that modifyAugmentations() works
                    fDepth++;
                    augs = ModifyAugmentations(augs);
                    fDocumentHandler.Characters(text, augs);
                    fDepth--;
                }
            }
        }

        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler != null
                && State == STATE_NORMAL_PROCESSING
                && fResultDepth != 0) {
                fDocumentHandler.IgnorableWhitespace(text, augs);
            }
        }

        public virtual void StartCDATA(Augmentations augs)
        {
            if (fDocumentHandler != null
                && State == STATE_NORMAL_PROCESSING
                && fResultDepth != 0) {
                fDocumentHandler.StartCDATA(augs);
            }
        }

        public virtual void EndCDATA(Augmentations augs)
        {
            if (fDocumentHandler != null
                && State == STATE_NORMAL_PROCESSING
                && fResultDepth != 0) {
                fDocumentHandler.EndCDATA(augs);
            }
        }

        public virtual void EndDocument(Augmentations augs)
        {
            if (IsRootDocument) {
                if (!fSeenRootElement) {
                    ReportFatalError("RootElementRequired");
                }
                if (fDocumentHandler != null) {
                    fDocumentHandler.EndDocument(augs);
                }
            }
        }

        public virtual XMLDocumentSource DocumentSource
        {
            get
            {
                return fDocumentSource;
            }
            set
            {
                fDocumentSource = value;
            }
        }

        // DTDHandler methods
        // We are only interested in the notation and unparsed entity declarations,
        // the rest we just pass on
        
        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#attributeDecl(java.lang.String, java.lang.String, java.lang.String, java.lang.String[], java.lang.String, org.apache.xerces.xni.XMLString, org.apache.xerces.xni.XMLString, org.apache.xerces.xni.Augmentations)
        */
        public virtual void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.AttributeDecl(
                    elementName,
                    attributeName,
                    type,
                    enumeration,
                    defaultType,
                    defaultValue,
                    nonNormalizedDefaultValue,
                    augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#elementDecl(java.lang.String, java.lang.String, org.apache.xerces.xni.Augmentations)
        */
        public virtual void ElementDecl(string name, string contentModel, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.ElementDecl(name, contentModel, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#endAttlist(org.apache.xerces.xni.Augmentations)
        */
        public virtual void EndAttlist(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndAttlist(augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#endConditional(org.apache.xerces.xni.Augmentations)
        */
        public virtual void EndConditional(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndConditional(augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#endDTD(org.apache.xerces.xni.Augmentations)
        */
        public virtual void EndDTD(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndDTD(augmentations);
            }
            fInDTD = false;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#endExternalSubset(org.apache.xerces.xni.Augmentations)
        */
        public virtual void EndExternalSubset(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndExternalSubset(augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#endParameterEntity(java.lang.String, org.apache.xerces.xni.Augmentations)
        */
        public virtual void EndParameterEntity(string name, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndParameterEntity(name, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#externalEntityDecl(java.lang.String, org.apache.xerces.xni.XMLResourceIdentifier, org.apache.xerces.xni.Augmentations)
        */
        public virtual void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.ExternalEntityDecl(name, identifier, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#getDTDSource()
        */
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

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#ignoredCharacters(org.apache.xerces.xni.XMLString, org.apache.xerces.xni.Augmentations)
        */
        public virtual void IgnoredCharacters(XMLString text, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.IgnoredCharacters(text, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#internalEntityDecl(java.lang.String, org.apache.xerces.xni.XMLString, org.apache.xerces.xni.XMLString, org.apache.xerces.xni.Augmentations)
        */
        public virtual void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.InternalEntityDecl(
                    name,
                    text,
                    nonNormalizedText,
                    augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#notationDecl(java.lang.String, org.apache.xerces.xni.XMLResourceIdentifier, org.apache.xerces.xni.Augmentations)
        */
        public virtual void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
        {
            this.AddNotation(name, identifier, augmentations);
            if (fDTDHandler != null) {
                fDTDHandler.NotationDecl(name, identifier, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#startAttlist(java.lang.String, org.apache.xerces.xni.Augmentations)
        */
        public virtual void StartAttlist(string elementName, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartAttlist(elementName, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#startConditional(short, org.apache.xerces.xni.Augmentations)
        */
        public virtual void StartConditional(short type, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartConditional(type, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#startDTD(org.apache.xerces.xni.XMLLocator, org.apache.xerces.xni.Augmentations)
        */
        public virtual void StartDTD(XMLLocator locator, Augmentations augmentations)
        {
            fInDTD = true;
            if (fDTDHandler != null) {
                fDTDHandler.StartDTD(locator, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#startExternalSubset(org.apache.xerces.xni.XMLResourceIdentifier, org.apache.xerces.xni.Augmentations)
        */
        public virtual void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartExternalSubset(identifier, augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#startParameterEntity(java.lang.String, org.apache.xerces.xni.XMLResourceIdentifier, java.lang.String, org.apache.xerces.xni.Augmentations)
        */
        public virtual void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartParameterEntity(
                    name,
                    identifier,
                    encoding,
                    augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.XMLDTDHandler#unparsedEntityDecl(java.lang.String, org.apache.xerces.xni.XMLResourceIdentifier, java.lang.String, org.apache.xerces.xni.Augmentations)
        */
        public virtual void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augmentations)
        {
            this.AddUnparsedEntity(name, identifier, notation, augmentations);
            if (fDTDHandler != null) {
                fDTDHandler.UnparsedEntityDecl(
                    name,
                    identifier,
                    notation,
                    augmentations);
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.parser.XMLDTDSource#getDTDHandler()
        */
        public virtual XMLDTDHandler DTDHandler
        {
            get
            {
                return fDTDHandler;
            }
            set
            {
                fDTDHandler = value;
            }
        }

        // XIncludeHandler methods
        private void SetErrorReporter(XMLErrorReporter reporter)
        {
            fErrorReporter = reporter;
            if (fErrorReporter != null) {
                fErrorReporter.PutMessageFormatter(
                    XIncludeMessageFormatter.XINCLUDE_DOMAIN, fXIncludeMessageFormatter);
                // this ensures the proper location is displayed in error messages
                if (fDocLocation != null) {
                    fErrorReporter.SetDocumentLocator(fDocLocation);
                }
            }
        }

        protected internal virtual void HandleFallbackElement()
        {
            if (!GetSawInclude(fDepth - 1)) {
                if (State == STATE_IGNORE) {
                    return;
                }
                ReportFatalError("FallbackParent");
            }

            SetSawInclude(fDepth, false);
            fNamespaceContext.SetContextInvalid();

            if (GetSawFallback(fDepth)) {
                ReportFatalError("MultipleFallbacks");
            }
            else {
                SetSawFallback(fDepth, true);
            }

            // Either the state is STATE_EXPECT_FALLBACK or it's STATE_IGNORE.
            // If we're ignoring, we want to stay ignoring. But if we're expecting this fallback element,
            // we want to signal that we should process the children.
            if (State == STATE_EXPECT_FALLBACK) {
                State = STATE_NORMAL_PROCESSING;
            }
        }

        protected internal virtual bool HandleIncludeElement(XMLAttributes attributes)
        {
            if (GetSawInclude(fDepth - 1)) {
                ReportFatalError("IncludeChild", new object[] { XINCLUDE_INCLUDE });
            }
            if (State == STATE_IGNORE) {
                return true;
            }
            SetSawInclude(fDepth, true);
            fNamespaceContext.SetContextInvalid();

            // TODO: does Java use IURIs by default?
            //       [Definition: An internationalized URI reference, or IURI, is a URI reference that directly uses [Unicode] characters.]
            // TODO: figure out what section 4.1.1 of the XInclude spec is talking about
            //       has to do with disallowed ASCII character escaping
            //       this ties in with the above IURI section, but I suspect Java already does it

            string href = attributes.GetValue(XINCLUDE_ATTR_HREF);
            string parse = attributes.GetValue(XINCLUDE_ATTR_PARSE);
            string xpointer =  attributes.GetValue(XPOINTER);
            string accept = attributes.GetValue(XINCLUDE_ATTR_ACCEPT);
            string acceptLanguage = attributes.GetValue(XINCLUDE_ATTR_ACCEPT_LANGUAGE);

            if (parse == null) {
                parse = XINCLUDE_PARSE_XML;
            }
            if (href == null) {
                href = XMLSymbols.EMPTY_STRING;
            }
            if (href.Length == 0 && XINCLUDE_PARSE_XML.Equals(parse, StringComparison.Ordinal)) {
                if (xpointer == null) {
                    ReportFatalError("XpointerMissing");
                }
                else {
                    // When parse="xml" and an xpointer is specified treat
                    // all absences of the href attribute as a resource error.
                    CultureInfo locale = (fErrorReporter != null) ? fErrorReporter.Locale : null;
                    string reason = fXIncludeMessageFormatter.FormatMessage(locale, "XPointerStreamability", null);
                    ReportResourceError("XMLResourceError", new object[] { href, reason });
                    return false;
                }
            }

            URI hrefURI = null;

            // Check whether href is correct and perform escaping as per section 4.1.1 of the XInclude spec.
            // Report fatal error if the href value contains a fragment identifier or if the value after
            // escaping is a syntactically invalid URI or IRI.
            try {
                hrefURI = new URI(href, true);
                if (hrefURI.Fragment != null) {
                    ReportFatalError("HrefFragmentIdentifierIllegal", new object[] {href});
                }
            }
            catch (URI.MalformedURIException) {
                string newHref = EscapeHref(href);
                if (href != newHref) {
                    href = newHref;
                    try {
                        hrefURI = new URI(href, true);
                        if (hrefURI.Fragment != null) {
                            ReportFatalError("HrefFragmentIdentifierIllegal", new object[] {href});
                        }
                    }
                    catch (URI.MalformedURIException) {
                        ReportFatalError("HrefSyntacticallyInvalid", new object[] {href});
                    }
                }
                else {
                    ReportFatalError("HrefSyntacticallyInvalid", new object[] {href});
                }
            }

            // Verify that if an accept and/or an accept-language attribute exist
            // that the value(s) don't contain disallowed characters.
            if (accept != null && !IsValidInHTTPHeader(accept)) {
                ReportFatalError("AcceptMalformed", null);
                accept = null;
            }
            if (acceptLanguage != null && !IsValidInHTTPHeader(acceptLanguage)) {
                ReportFatalError("AcceptLanguageMalformed", null);
                acceptLanguage = null;
            }

            if (XINCLUDE_PARSE_XML.Equals(parse, StringComparison.Ordinal)
                    && fIncludeDepth >= MAX_INCLUDE_DEPTH) {
                ReportFatalError("IncludeDepthExceeded",
                        new object[] { JavaInteger.ValueOf(MAX_INCLUDE_DEPTH) });
            }

            XMLInputSource includedSource = null;
            if (fEntityResolver != null) {
                try {
                    XMLResourceIdentifier resourceIdentifier =
                        new XMLResourceIdentifierImpl(
                            null,
                            href,
                            fCurrentBaseURI.ExpandedSystemId,
                            XMLEntityManager.ExpandSystemId(
                                href,
                                fCurrentBaseURI.ExpandedSystemId,
                                false));

                    includedSource =
                        fEntityResolver.ResolveEntity(resourceIdentifier);

                    if (includedSource != null &&
                        !(includedSource is HTTPInputSource) &&
                        (accept != null || acceptLanguage != null) &&
                        includedSource.CharacterStream == null &&
                        includedSource.ByteStream == null) {

                        includedSource = CreateInputSource(includedSource.PublicId, includedSource.SystemId,
                            includedSource.BaseSystemId, accept, acceptLanguage);
                    }
                }
                catch (IOException e) {
                    ReportResourceError(
                        "XMLResourceError",
                        new object[] { href, e.Message}, e);
                    return false;
                }
            }

            if (includedSource == null) {
                // setup an HTTPInputSource if either of the content negotation attributes were specified.
                if (accept != null || acceptLanguage != null) {
                    includedSource = CreateInputSource(null, href, fCurrentBaseURI.ExpandedSystemId, accept, acceptLanguage);
                }
                else {
                    includedSource = new XMLInputSource(null, href, fCurrentBaseURI.ExpandedSystemId);
                }
            }

            if (parse.Equals(XINCLUDE_PARSE_XML, StringComparison.Ordinal)) {
                // Instead of always creating a new configuration, the first one can be reused
                if ((xpointer != null && fXPointerChildConfig == null)
                        || (xpointer == null && fXIncludeChildConfig == null) ) {

                    string parserName = XINCLUDE_DEFAULT_CONFIGURATION;
                    if (xpointer != null)
                        parserName = "org.apache.xerces.parsers.XPointerParserConfiguration";

                    fChildConfig =
                        (XMLParserConfiguration)ObjectFactory.NewInstance(
                            parserName,
                            ObjectFactory.FindClassLoader(),
                            true);

                    // use the same symbol table, error reporter, entity resolver, security manager and buffer size.
                    if (fSymbolTable != null) fChildConfig.SetProperty(SYMBOL_TABLE, fSymbolTable);
                    if (fErrorReporter != null) fChildConfig.SetProperty(ERROR_REPORTER, fErrorReporter);
                    if (fEntityResolver != null) fChildConfig.SetProperty(ENTITY_RESOLVER, fEntityResolver);
                    fChildConfig.SetProperty(SECURITY_MANAGER, fSecurityManager);
                    fChildConfig.SetProperty(BUFFER_SIZE, JavaInteger.ValueOf(fBufferSize));

                    // features must be copied to child configuration
                    fNeedCopyFeatures = true;

                    // use the same namespace context
                    fChildConfig.SetProperty(
                        Constants.XERCES_PROPERTY_PREFIX
                            + Constants.NAMESPACE_CONTEXT_PROPERTY,
                        fNamespaceContext);

                    fChildConfig.SetFeature(
                                XINCLUDE_FIXUP_BASE_URIS,
                                fFixupBaseURIs);

                    fChildConfig.SetFeature(
                                XINCLUDE_FIXUP_LANGUAGE,
                                fFixupLanguage);


                    // If the xpointer attribute is present
                    if (xpointer != null ) {

                        XPointerHandler newHandler =
                            (XPointerHandler)fChildConfig.GetProperty(
                                Constants.XERCES_PROPERTY_PREFIX
                                    + Constants.XPOINTER_HANDLER_PROPERTY);

                        fXPtrProcessor = newHandler;

                        // ???
                        ((XPointerHandler)fXPtrProcessor).SetProperty(
                                Constants.XERCES_PROPERTY_PREFIX
                                + Constants.NAMESPACE_CONTEXT_PROPERTY,
                            fNamespaceContext);

                        ((XPointerHandler)fXPtrProcessor).SetProperty(XINCLUDE_FIXUP_BASE_URIS,
                                fFixupBaseURIs ? true : false);

                        ((XPointerHandler)fXPtrProcessor).SetProperty(
                                XINCLUDE_FIXUP_LANGUAGE,
                                fFixupLanguage ? true : false);

                        if (fErrorReporter != null)
                            ((XPointerHandler)fXPtrProcessor).SetProperty(ERROR_REPORTER, fErrorReporter);
                        // ???

                        newHandler.SetParent(this);
                        newHandler.SetHref(href);
                        newHandler.SetXIncludeLocator(fXIncludeLocator);
                        newHandler.DocumentHandler = this.DocumentHandler;
                        fXPointerChildConfig = fChildConfig;
                    } else {
                        XIncludeHandler newHandler =
                            (XIncludeHandler)fChildConfig.GetProperty(
                                Constants.XERCES_PROPERTY_PREFIX
                                    + Constants.XINCLUDE_HANDLER_PROPERTY);

                        newHandler.SetParent(this);
                        newHandler.SetHref(href);
                        newHandler.SetXIncludeLocator(fXIncludeLocator);
                        newHandler.DocumentHandler = this.DocumentHandler;
                        fXIncludeChildConfig = fChildConfig;
                    }
                }

                // If an xpointer attribute is present
                if (xpointer != null ) {
                    fChildConfig = fXPointerChildConfig;

                    // Parse the XPointer expression
                    try {
                        ((XPointerProcessor)fXPtrProcessor).ParseXPointer(xpointer);

                    } catch (XNIException ex) {
                        // report the XPointer error as a resource error
                        ReportResourceError(
                                "XMLResourceError",
                                new object[] { href, ex.Message});
                            return false;
                    }
                } else {
                    fChildConfig = fXIncludeChildConfig;
                }

                // set all features on parserConfig to match this parser configuration
                if (fNeedCopyFeatures) {
                    CopyFeatures(fSettings, fChildConfig);
                }
                fNeedCopyFeatures = false;

                bool childParseFailed = false; // PORT: reported after the try statement (see below)
                try {
                    fHasIncludeReportedContent = false;
                    fNamespaceContext.PushScope();

                    fChildConfig.Parse(includedSource);
                    // necessary to make sure proper location is reported to the application and in errors
                    fXIncludeLocator.Locator = fDocLocation;
                    if (fErrorReporter != null) {
                        fErrorReporter.SetDocumentLocator(fDocLocation);
                    }

                    // If the xpointer attribute is present
                    if (xpointer != null ) {
                        // and it was not resolved
                        if (!((XPointerProcessor)fXPtrProcessor).IsXPointerResolved) {
                            CultureInfo locale = (fErrorReporter != null) ? fErrorReporter.Locale : null;
                            string reason = fXIncludeMessageFormatter.FormatMessage(locale, "XPointerResolutionUnsuccessful", null);
                            ReportResourceError("XMLResourceError", new object[] {href, reason});
                            // use the fallback
                            return false;
                        }
                    }
                }
                catch (XNIException) {
                    // necessary to make sure proper location is reported to the application and in errors
                    fXIncludeLocator.Locator = fDocLocation;
                    if (fErrorReporter != null) {
                        fErrorReporter.SetDocumentLocator(fDocLocation);
                    }
                    // PORT: Java calls ReportFatalError here; .NET runs a catch block on top of the
                    // stack of the exception it handles, so throwing from it at each level of a deep
                    // include chain overflows the stack. The error is reported after the try statement.
                    childParseFailed = true;
                }
                catch (IOException e) {
                    // necessary to make sure proper location is reported to the application and in errors
                    fXIncludeLocator.Locator = fDocLocation;
                    if (fErrorReporter != null) {
                        fErrorReporter.SetDocumentLocator(fDocLocation);
                    }
                    // If the start document event has been seen on the child pipeline it
                    // means the resource was successfully opened and we started reporting
                    // document events. If an IOException is thrown after the start document
                    // event we had a failure midstream and cannot recover.
                    if (fHasIncludeReportedContent) {
                        throw new XNIException(e);
                    }
                    // In other circumstances an IOException indicates that we had trouble
                    // accessing or opening the file, not that it was an invalid XML file. So we
                    // send a resource error, not a fatal error.
                    ReportResourceError(
                        "XMLResourceError",
                        new object[] { href, e.Message}, e);
                    return false;
                }
                finally {
                    fNamespaceContext.PopScope();
                }
                if (childParseFailed) {
                    ReportFatalError("XMLParseError", new object[] { href });
                }
            }
            else if (parse.Equals(XINCLUDE_PARSE_TEXT, StringComparison.Ordinal)) {
                // we only care about encoding for parse="text"
                string encoding = attributes.GetValue(XINCLUDE_ATTR_ENCODING);
                includedSource.Encoding = encoding;
                XIncludeTextReader textReader = null;
                bool closeFailed = false; // PORT: Java returns false from the finally block

                try {
                    fHasIncludeReportedContent = false;

                    // Setup the appropriate text reader.
                    if (!fIsXML11) {
                        if (fXInclude10TextReader == null) {
                            fXInclude10TextReader = new XIncludeTextReader(includedSource, this, fBufferSize);
                        }
                        else {
                            fXInclude10TextReader.SetInputSource(includedSource);
                        }
                        textReader = fXInclude10TextReader;
                    }
                    else {
                        if (fXInclude11TextReader == null) {
                            fXInclude11TextReader = new XInclude11TextReader(includedSource, this, fBufferSize);
                        }
                        else {
                            fXInclude11TextReader.SetInputSource(includedSource);
                        }
                        textReader = fXInclude11TextReader;
                    }
                    textReader.SetErrorReporter(fErrorReporter);
                    textReader.Parse();
                }
                // encoding errors
                catch (MalformedByteSequenceException ex) {
                    fErrorReporter.ReportError(ex.Domain, ex.Key,
                        ex.Arguments, XMLErrorReporter.SEVERITY_FATAL_ERROR, ex);
                }
                catch (CharConversionException e) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                        "CharConversionFailure", null, XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                }
                catch (IOException e) {
                    // If a characters event has already been sent down the pipeline it
                    // means the resource was successfully opened and that this IOException
                    // is from a failure midstream from which we cannot recover.
                    if (fHasIncludeReportedContent) {
                        throw new XNIException(e);
                    }
                    ReportResourceError(
                        "TextResourceError",
                        new object[] { href, e.Message}, e);
                    return false;
                }
                finally {
                    if (textReader != null) {
                        try {
                            textReader.Close();
                        }
                        catch (IOException e) {
                            ReportResourceError(
                                "TextResourceError",
                                new object[] { href, e.Message}, e);
                            closeFailed = true;
                        }
                    }
                }
                if (closeFailed) {
                    return false;
                }
            }
            else {
                ReportFatalError("InvalidParseValue", new object[] { parse });
            }
            return true;
        }

        /// <summary>Returns true if the element has the namespace "http://www.w3.org/2001/XInclude"</summary>
        /// <param name="element">the element to check</param>
        /// <returns>true if the element has the namespace "http://www.w3.org/2001/XInclude"</returns>
        protected internal virtual bool HasXIncludeNamespace(QName element)
        {
            // REVISIT: The namespace of this element should be bound
            // already. Why are we looking it up from the namespace
            // context? -- mrglavas
            return element.uri == XINCLUDE_NS_URI
                || fNamespaceContext.GetURI(element.prefix) == XINCLUDE_NS_URI;
        }

        /// <summary>
        /// Checks if the element is an &lt;include&gt; element.  The element must have
        /// the XInclude namespace, and a local name of "include".
        /// </summary>
        /// <param name="element">the element to check</param>
        /// <returns>true if the element is an &lt;include&gt; element</returns>
        /// <seealso cref="HasXIncludeNamespace"/>
        protected internal virtual bool IsIncludeElement(QName element)
        {
            return element.localpart.Equals(XINCLUDE_INCLUDE, StringComparison.Ordinal) &&
                HasXIncludeNamespace(element);
        }

        /// <summary>
        /// Checks if the element is an &lt;fallback&gt; element.  The element must have
        /// the XInclude namespace, and a local name of "fallback".
        /// </summary>
        /// <param name="element">the element to check</param>
        /// <returns>true if the element is an &lt;fallback; element</returns>
        /// <seealso cref="HasXIncludeNamespace"/>
        protected internal virtual bool IsFallbackElement(QName element)
        {
            return element.localpart.Equals(XINCLUDE_FALLBACK, StringComparison.Ordinal) &&
                HasXIncludeNamespace(element);
        }

        /// <summary>
        /// Returns true if the current [base URI] is the same as the [base URI] that
        /// was in effect on the include parent.  This method should <em>only</em> be called
        /// when the current element is a top level included element, i.e. the direct child
        /// of a fallback element, or the root elements in an included document.
        /// The "include parent" is the element which, in the result infoset, will be the
        /// direct parent of the current element.
        /// </summary>
        /// <returns>true if the [base URIs] are the same string</returns>
        protected internal virtual bool SameBaseURIAsIncludeParent()
        {
            string parentBaseURI = GetIncludeParentBaseURI();
            string baseURI = fCurrentBaseURI.ExpandedSystemId;
            // REVISIT: should we use File#sameFile() ?
            //          I think the benefit of using it is that it resolves host names
            //          instead of just doing a string comparison.
            // TODO: [base URI] is still an open issue with the working group.
            //       They're deciding if xml:base should be added if the [base URI] is different in terms
            //       of resolving relative references, or if it should be added if they are different at all.
            //       Revisit this after a final decision has been made.
            //       The decision also affects whether we output the file name of the URI, or just the path.
            return parentBaseURI != null && parentBaseURI.Equals(baseURI, StringComparison.Ordinal);
        }

        /// <summary>
        /// Returns true if the current [language] is equivalent to the [language] that
        /// was in effect on the include parent, taking case-insensitivity into account
        /// as per [RFC 3066].  This method should <em>only</em> be called when the
        /// current element is a top level included element, i.e. the direct child
        /// of a fallback element, or the root elements in an included document.
        /// The "include parent" is the element which, in the result infoset, will be the
        /// direct parent of the current element.
        /// </summary>
        /// <returns>
        /// true if the [language] properties have the same value
        /// taking case-insensitivity into account as per [RFC 3066].
        /// </returns>
        protected internal virtual bool SameLanguageAsIncludeParent()
        {
            string parentLanguage = GetIncludeParentLanguage();
            return parentLanguage != null && parentLanguage.EqualsIgnoreCase(fCurrentLanguage);
        }

        protected internal virtual void SetupCurrentBaseURI(XMLLocator locator)
        {
            fCurrentBaseURI.BaseSystemId = locator.BaseSystemId;

            if (locator.LiteralSystemId != null) {
                fCurrentBaseURI.LiteralSystemId = locator.LiteralSystemId;
            }
            else {
                fCurrentBaseURI.LiteralSystemId = fHrefFromParent;
            }

            string expandedSystemId = locator.ExpandedSystemId;
            if (expandedSystemId == null) {
                // attempt to expand it ourselves
                try {
                    expandedSystemId =
                        XMLEntityManager.ExpandSystemId(
                            fCurrentBaseURI.LiteralSystemId,
                            fCurrentBaseURI.BaseSystemId,
                            false);
                    if (expandedSystemId == null) {
                        expandedSystemId = fCurrentBaseURI.LiteralSystemId;
                    }
                }
                catch (MalformedURIException) {
                    ReportFatalError("ExpandedSystemId");
                }
            }
            fCurrentBaseURI.ExpandedSystemId = expandedSystemId;
        }

        /// <summary>
        /// Checks if the file indicated by the given system id has already been
        /// included in the current stack.
        /// </summary>
        /// <param name="includedSysId">the system id to check for inclusion</param>
        /// <returns>true if the source has already been included</returns>
        protected internal virtual bool SearchForRecursiveIncludes(string includedSysId)
        {
            XIncludeHandler current = this;
            while (current != null) {
                if (object.Equals(includedSysId,
                        current.fCurrentBaseURI.ExpandedSystemId)) {
                    return true;
                }
                current = current.fParentXIncludeHandler;
            }
            return false;
        }

        /// <summary>
        /// Returns true if the current element is a top level included item.  This means
        /// it's either the child of a fallback element, or the top level item in an
        /// included document
        /// </summary>
        /// <returns>true if the current element is a top level included item</returns>
        protected internal virtual bool IsTopLevelIncludedItem
        {
            get
            {
                return IsTopLevelIncludedItemViaInclude
                    || IsTopLevelIncludedItemViaFallback;
            }
        }

        protected internal virtual bool IsTopLevelIncludedItemViaInclude
        {
            get
            {
                return fDepth == 1 && !IsRootDocument;
            }
        }

        protected internal virtual bool IsTopLevelIncludedItemViaFallback
        {
            get
            {
                // Technically, this doesn't check if the parent was a fallback, it also
                // would return true if any of the parent's sibling elements were fallbacks.
                // However, this doesn't matter, since we will always be ignoring elements
                // whose parent's siblings were fallbacks.
                return GetSawFallback(fDepth - 1);
            }
        }

        /// <summary>
        /// Processes the XMLAttributes object of startElement() calls.  Performs the following tasks:
        /// <ul>
        /// <li> If the element is a top level included item whose [base URI] is different from the
        /// [base URI] of the include parent, then an xml:base attribute is added to specify the
        /// true [base URI]
        /// <li> For all namespace prefixes which are in-scope in an included item, but not in scope
        /// in the include parent, a xmlns:prefix attribute is added
        /// <li> For all attributes with a type of ENTITY, ENTITIES or NOTATIONS, the notations and
        /// unparsed entities are processed as described in the spec, sections 4.5.1 and 4.5.2
        /// </ul>
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns>the processed XMLAttributes</returns>
        protected internal virtual XMLAttributes ProcessAttributes(XMLAttributes attributes)
        {
            if (IsTopLevelIncludedItem) {
                // Modify attributes to fix the base URI (spec 4.5.5).
                // We only do it to top level included elements, which have a different
                // base URI than their include parent.
                if (fFixupBaseURIs && !SameBaseURIAsIncludeParent()) {
                    if (attributes == null) {
                        attributes = new XMLAttributesImpl();
                    }

                    // This causes errors with schema validation, if the schema doesn't
                    // specify that these elements can have an xml:base attribute
                    string uri = null;
                    try {
                        uri = this.RelativeBaseURI;
                    }
                    catch (MalformedURIException) {
                        // this shouldn't ever happen, since by definition, we had to traverse
                        // the same URIs to even get to this place
                        uri = fCurrentBaseURI.ExpandedSystemId;
                    }
                    int index =
                        attributes.AddAttribute(
                            XML_BASE_QNAME,
                            XMLSymbols.fCDATASymbol,
                            uri);
                    attributes.SetSpecified(index, true);
                }

                // Modify attributes to perform language-fixup (spec 4.5.6).
                // We only do it to top level included elements, which have a different
                // [language] than their include parent.
                if (fFixupLanguage && !SameLanguageAsIncludeParent()) {
                    if (attributes == null) {
                        attributes = new XMLAttributesImpl();
                    }
                    int index =
                        attributes.AddAttribute(
                            XML_LANG_QNAME,
                            XMLSymbols.fCDATASymbol,
                            fCurrentLanguage);
                    attributes.SetSpecified(index, true);
                }

                // Modify attributes of included items to do namespace-fixup. (spec 4.5.4)
                Enumeration inscopeNS = fNamespaceContext.AllPrefixes;
                while (inscopeNS.HasMoreElements()) {
                    string prefix = (string)inscopeNS.NextElement();
                    string parentURI =
                        fNamespaceContext.GetURIFromIncludeParent(prefix);
                    string uri = fNamespaceContext.GetURI(prefix);
                    if (parentURI != uri && attributes != null) {
                        if (prefix == XMLSymbols.EMPTY_STRING) {
                            if (attributes
                                .GetValue(
                                    NamespaceContextConstants.XMLNS_URI,
                                    XMLSymbols.PREFIX_XMLNS)
                                == null) {
                                if (attributes == null) {
                                    attributes = new XMLAttributesImpl();
                                }

                                QName ns = (QName)NEW_NS_ATTR_QNAME.Clone();
                                ns.prefix = null;
                                ns.localpart = XMLSymbols.PREFIX_XMLNS;
                                ns.rawname = XMLSymbols.PREFIX_XMLNS;
                                int index =
                                    attributes.AddAttribute(
                                        ns,
                                        XMLSymbols.fCDATASymbol,
                                        uri != null ? uri : XMLSymbols.EMPTY_STRING);
                                attributes.SetSpecified(index, true);
                                // Need to re-declare this prefix in the current context
                                // in order for the SAX parser to report the appropriate
                                // start and end prefix mapping events. -- mrglavas
                                fNamespaceContext.DeclarePrefix(prefix, uri);
                            }
                        }
                        else if (
                            attributes.GetValue(NamespaceContextConstants.XMLNS_URI, prefix)
                                == null) {
                            if (attributes == null) {
                                attributes = new XMLAttributesImpl();
                            }

                            QName ns = (QName)NEW_NS_ATTR_QNAME.Clone();
                            ns.localpart = prefix;
                            ns.rawname += prefix;
                            ns.rawname = (fSymbolTable != null) ?
                                fSymbolTable.AddSymbol(ns.rawname) :
                                ns.rawname.Intern();
                            int index =
                                attributes.AddAttribute(
                                    ns,
                                    XMLSymbols.fCDATASymbol,
                                    uri != null ? uri : XMLSymbols.EMPTY_STRING);
                            attributes.SetSpecified(index, true);
                            // Need to re-declare this prefix in the current context
                            // in order for the SAX parser to report the appropriate
                            // start and end prefix mapping events. -- mrglavas
                            fNamespaceContext.DeclarePrefix(prefix, uri);
                        }
                    }
                }
            }

            if (attributes != null) {
                int length = attributes.Length;
                for (int i = 0; i < length; i++) {
                    string type = attributes.GetType(i);
                    string value = attributes.GetValue(i);
                    if (type == XMLSymbols.fENTITYSymbol) {
                        this.CheckUnparsedEntity(value);
                    }
                    if (type == XMLSymbols.fENTITIESSymbol) {
                        // 4.5.1 - Unparsed Entities
                        StringTokenizer st = new StringTokenizer(value);
                        while (st.HasMoreTokens()) {
                            string entName = st.NextToken();
                            this.CheckUnparsedEntity(entName);
                        }
                    }
                    else if (type == XMLSymbols.fNOTATIONSymbol) {
                        // 4.5.2 - Notations
                        this.CheckNotation(value);
                    }
                    /* We actually don't need to do anything for 4.5.3, because at this stage the
                     * value of the attribute is just a string. It will be taken care of later
                     * in the pipeline, when the IDREFs are actually resolved against IDs.
                     *
                     * if (type == XMLSymbols.fIDREFSymbol || type == XMLSymbols.fIDREFSSymbol) { }
                     */
                }
            }

            return attributes;
        }

        /// <summary>
        /// Returns a URI, relative to the include parent's base URI, of the current
        /// [base URI].  For instance, if the current [base URI] was "dir1/dir2/file.xml"
        /// and the include parent's [base URI] was "dir/", this would return "dir2/file.xml".
        /// </summary>
        /// <returns>the relative URI</returns>
        protected internal virtual string RelativeBaseURI
        {
            get
            {
                int includeParentDepth = GetIncludeParentDepth();
                string relativeURI = this.GetRelativeURI(includeParentDepth);
                if (IsRootDocument) {
                    return relativeURI;
                }
                else {
                    if (relativeURI.Length == 0) {
                        relativeURI = fCurrentBaseURI.LiteralSystemId;
                    }

                    if (includeParentDepth == 0) {
                        if (fParentRelativeURI == null) {
                            fParentRelativeURI =
                                fParentXIncludeHandler.RelativeBaseURI;
                        }
                        if (fParentRelativeURI.Length == 0) {
                            return relativeURI;
                        }

                        URI @base = new URI(fParentRelativeURI, true);
                        URI uri = new URI(@base, relativeURI);

                        /** Check whether the scheme components are equal. */
                        string baseScheme = @base.Scheme;
                        string literalScheme = uri.Scheme;
                        if (!IsEqual(baseScheme, literalScheme)) {
                            return relativeURI;
                        }

                        /** Check whether the authority components are equal. */
                        string baseAuthority = @base.Authority;
                        string literalAuthority = uri.Authority;
                        if (!IsEqual(baseAuthority, literalAuthority)) {
                            return uri.SchemeSpecificPart;
                        }

                        /**
                         * The scheme and authority components are equal,
                         * return the path and the possible query and/or
                         * fragment which follow.
                         */
                        string literalPath = uri.Path;
                        string literalQuery = uri.QueryString;
                        string literalFragment = uri.Fragment;
                        if (literalQuery != null || literalFragment != null) {
                            StringBuilder buffer = new StringBuilder();
                            if (literalPath != null) {
                                buffer.Append(literalPath);
                            }
                            if (literalQuery != null) {
                                buffer.Append('?');
                                buffer.Append(literalQuery);
                            }
                            if (literalFragment != null) {
                                buffer.Append('#');
                                buffer.Append(literalFragment);
                            }
                            return buffer.ToString();
                        }
                        return literalPath;
                    }
                    else {
                        return relativeURI;
                    }
                }
            }
        }

        /// <summary>Returns the [base URI] of the include parent.</summary>
        /// <returns>the base URI of the include parent.</returns>
        private string GetIncludeParentBaseURI()
        {
            int depth = GetIncludeParentDepth();
            if (!IsRootDocument && depth == 0) {
                return fParentXIncludeHandler.GetIncludeParentBaseURI();
            }
            else {
                return this.GetBaseURI(depth);
            }
        }

        /// <summary>Returns the [language] of the include parent.</summary>
        /// <returns>the language property of the include parent.</returns>
        private string GetIncludeParentLanguage()
        {
            int depth = GetIncludeParentDepth();
            if (!IsRootDocument && depth == 0) {
                return fParentXIncludeHandler.GetIncludeParentLanguage();
            }
            else {
                return GetLanguage(depth);
            }
        }

        /// <summary>
        /// Returns the depth of the include parent.  Here, the include parent is
        /// calculated as the last non-include or non-fallback element. It is assumed
        /// this method is called when the current element is a top level included item.
        /// Returning 0 indicates that the top level element in this document
        /// was an include element.
        /// </summary>
        /// <returns>the depth of the top level include element</returns>
        private int GetIncludeParentDepth()
        {
            // We don't start at fDepth, since it is either the top level included item,
            // or an include element, when this method is called.
            for (int i = fDepth - 1; i >= 0; i--) {
                // This technically might not always return the first non-include/fallback
                // element that it comes to, since sawFallback() returns true if a fallback
                // was ever encountered at that depth.  However, if a fallback was encountered
                // at that depth, and it wasn't the direct descendant of the current element
                // then we can't be in a situation where we're calling this method (because
                // we'll always be in STATE_IGNORE)
                if (!GetSawInclude(i) && !GetSawFallback(i)) {
                    return i;
                }
            }
            // shouldn't get here, since depth 0 should never have an include element or
            // a fallback element
            return 0;
        }

        /// <summary>Returns the current element depth of the result infoset.</summary>
        private int GetResultDepth()
        {
            return fResultDepth;
        }

        /// <summary>
        /// Modify the augmentations.  Add an [included] infoset item, if the current
        /// element is a top level included item.
        /// </summary>
        /// <param name="augs">the Augmentations to modify.</param>
        /// <returns>the modified Augmentations</returns>
        protected internal virtual Augmentations ModifyAugmentations(Augmentations augs)
        {
            return ModifyAugmentations(augs, false);
        }

        /// <summary>
        /// Modify the augmentations.  Add an [included] infoset item, if <c>force</c>
        /// is true, or if the current element is a top level included item.
        /// </summary>
        /// <param name="augs">the Augmentations to modify.</param>
        /// <param name="force">whether to force modification</param>
        /// <returns>the modified Augmentations</returns>
        protected internal virtual Augmentations ModifyAugmentations(Augmentations augs, bool force)
        {
            if (force || IsTopLevelIncludedItem) {
                if (augs == null) {
                    augs = new AugmentationsImpl();
                }
                augs.PutItem(XINCLUDE_INCLUDED, true);
            }
            return augs;
        }

        protected internal virtual int GetState(int depth)
        {
            return fState[depth];
        }

        protected internal virtual int State
        {
            get
            {
                return fState[fDepth];
            }
            set
            {
                if (fDepth >= fState.Length) {
                    int[] newarray = new int[fDepth * 2];
                    Array.Copy(fState, 0, newarray, 0, fState.Length);
                    fState = newarray;
                }
                fState[fDepth] = value;
            }
        }

        /// <summary>
        /// Records that an &lt;fallback&gt; was encountered at the specified depth,
        /// as an ancestor of the current element, or as a sibling of an ancestor of the
        /// current element.
        /// </summary>
        /// <param name="depth"></param>
        /// <param name="val"></param>
        protected internal virtual void SetSawFallback(int depth, bool val)
        {
            if (depth >= fSawFallback.Length) {
                bool[] newarray = new bool[depth * 2];
                Array.Copy(fSawFallback, 0, newarray, 0, fSawFallback.Length);
                fSawFallback = newarray;
            }
            fSawFallback[depth] = val;
        }

        /// <summary>
        /// Returns whether an &lt;fallback&gt; was encountered at the specified depth,
        /// as an ancestor of the current element, or as a sibling of an ancestor of the
        /// current element.
        /// </summary>
        /// <param name="depth"></param>
        protected internal virtual bool GetSawFallback(int depth)
        {
            if (depth >= fSawFallback.Length) {
                return false;
            }
            return fSawFallback[depth];
        }

        /// <summary>
        /// Records that an &lt;include&gt; was encountered at the specified depth,
        /// as an ancestor of the current item.
        /// </summary>
        /// <param name="depth"></param>
        /// <param name="val"></param>
        protected internal virtual void SetSawInclude(int depth, bool val)
        {
            if (depth >= fSawInclude.Length) {
                bool[] newarray = new bool[depth * 2];
                Array.Copy(fSawInclude, 0, newarray, 0, fSawInclude.Length);
                fSawInclude = newarray;
            }
            fSawInclude[depth] = val;
        }

        /// <summary>
        /// Return whether an &lt;include&gt; was encountered at the specified depth,
        /// as an ancestor of the current item.
        /// </summary>
        /// <param name="depth"></param>
        /// <returns>true if an include was seen at the given depth, false otherwise</returns>
        protected internal virtual bool GetSawInclude(int depth)
        {
            if (depth >= fSawInclude.Length) {
                return false;
            }
            return fSawInclude[depth];
        }

        protected internal virtual void ReportResourceError(string key)
        {
            this.ReportResourceError(key, null);
        }

        protected internal virtual void ReportResourceError(string key, object[] args)
        {
            this.ReportResourceError(key, args, null);
        }

        protected internal virtual void ReportResourceError(string key, object[] args, Exception exception)
        {
            this.ReportError(key, args, XMLErrorReporter.SEVERITY_WARNING, exception);
        }

        protected internal virtual void ReportFatalError(string key)
        {
            this.ReportFatalError(key, null);
        }

        protected internal virtual void ReportFatalError(string key, object[] args)
        {
            this.ReportFatalError(key, args, null);
        }

        protected internal virtual void ReportFatalError(string key, object[] args, Exception exception)
        {
            this.ReportError(key, args, XMLErrorReporter.SEVERITY_FATAL_ERROR, exception);
        }

        private void ReportError(string key, object[] args, short severity, Exception exception)
        {
            if (fErrorReporter != null) {
                fErrorReporter.ReportError(
                    XIncludeMessageFormatter.XINCLUDE_DOMAIN,
                    key,
                    args,
                    severity,
                    exception);
            }
            // we won't worry about when error reporter is null, since there should always be
            // at least the default error reporter
        }

        /// <summary>Set the parent of this XIncludeHandler in the tree</summary>
        /// <param name="parent"></param>
        protected internal virtual void SetParent(XIncludeHandler parent)
        {
            fParentXIncludeHandler = parent;
            fIncludeDepth = parent == null ? 0 : parent.fIncludeDepth + 1;
        }

        protected internal virtual void SetHref(string href)
        {
            fHrefFromParent = href;
        }

        protected internal virtual void SetXIncludeLocator(XMLLocatorWrapper locator)
        {
            fXIncludeLocator = locator;
        }

        // used to know whether to pass declarations to the document handler
        protected internal virtual bool IsRootDocument
        {
            get
            {
                return fParentXIncludeHandler == null;
            }
        }

        /// <summary>Caches an unparsed entity.</summary>
        /// <param name="name">the name of the unparsed entity</param>
        /// <param name="identifier">the location of the unparsed entity</param>
        /// <param name="augmentations">any Augmentations that were on the original unparsed entity declaration</param>
        protected internal virtual void AddUnparsedEntity(string name, XMLResourceIdentifier identifier, string notation, Augmentations augmentations)
        {
            UnparsedEntity ent = new UnparsedEntity();
            ent.name = name;
            ent.systemId = identifier.LiteralSystemId;
            ent.publicId = identifier.PublicId;
            ent.baseURI = identifier.BaseSystemId;
            ent.expandedSystemId = identifier.ExpandedSystemId;
            ent.notation = notation;
            ent.augmentations = augmentations;
            fUnparsedEntities.Add(ent);
        }

        /// <summary>Caches a notation.</summary>
        /// <param name="name">the name of the notation</param>
        /// <param name="identifier">the location of the notation</param>
        /// <param name="augmentations">any Augmentations that were on the original notation declaration</param>
        protected internal virtual void AddNotation(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
        {
            Notation not = new Notation();
            not.name = name;
            not.systemId = identifier.LiteralSystemId;
            not.publicId = identifier.PublicId;
            not.baseURI = identifier.BaseSystemId;
            not.expandedSystemId = identifier.ExpandedSystemId;
            not.augmentations = augmentations;
            fNotations.Add(not);
        }

        /// <summary>
        /// Checks if an UnparsedEntity with the given name was declared in the DTD of the document
        /// for the current pipeline.  If so, then the notation for the UnparsedEntity is checked.
        /// If that turns out okay, then the UnparsedEntity is passed to the root pipeline to
        /// be checked for conflicts, and sent to the root DTDHandler.
        /// </summary>
        /// <param name="entName">the name of the UnparsedEntity to check</param>
        protected internal virtual void CheckUnparsedEntity(string entName)
        {
            UnparsedEntity ent = new UnparsedEntity();
            ent.name = entName;
            int index = fUnparsedEntities.IndexOf(ent);
            if (index != -1) {
                ent = (UnparsedEntity)fUnparsedEntities[index];
                // first check the notation of the unparsed entity
                CheckNotation(ent.notation);
                CheckAndSendUnparsedEntity(ent);
            }
        }

        /// <summary>
        /// Checks if a Notation with the given name was declared in the DTD of the document
        /// for the current pipeline.  If so, that Notation is passed to the root pipeline to
        /// be checked for conflicts, and sent to the root DTDHandler
        /// </summary>
        /// <param name="notName">the name of the Notation to check</param>
        protected internal virtual void CheckNotation(string notName)
        {
            Notation not = new Notation();
            not.name = notName;
            int index = fNotations.IndexOf(not);
            if (index != -1) {
                not = (Notation)fNotations[index];
                CheckAndSendNotation(not);
            }
        }

        /// <summary>
        /// The purpose of this method is to check if an UnparsedEntity conflicts with a previously
        /// declared entity in the current pipeline stack.  If there is no conflict, the
        /// UnparsedEntity is sent by the root pipeline.
        /// </summary>
        /// <param name="ent">the UnparsedEntity to check for conflicts</param>
        protected internal virtual void CheckAndSendUnparsedEntity(UnparsedEntity ent)
        {
            if (IsRootDocument) {
                int index = fUnparsedEntities.IndexOf(ent);
                if (index == -1) {
                    // There is no unparsed entity with the same name that we have sent.
                    // Calling unparsedEntityDecl() will add the entity to our local store,
                    // and also send the unparsed entity to the DTDHandler
                    XMLResourceIdentifier id =
                        new XMLResourceIdentifierImpl(
                            ent.publicId,
                            ent.systemId,
                            ent.baseURI,
                            ent.expandedSystemId);
                    AddUnparsedEntity(
                        ent.name,
                        id,
                        ent.notation,
                        ent.augmentations);
                    if (fSendUEAndNotationEvents && fDTDHandler != null) {
                        fDTDHandler.UnparsedEntityDecl(
                            ent.name,
                            id,
                            ent.notation,
                            ent.augmentations);
                    }
                }
                else {
                    UnparsedEntity localEntity =
                        (UnparsedEntity)fUnparsedEntities[index];
                    if (!ent.IsDuplicate(localEntity)) {
                        ReportFatalError(
                            "NonDuplicateUnparsedEntity",
                            new object[] { ent.name });
                    }
                }
            }
            else {
                fParentXIncludeHandler.CheckAndSendUnparsedEntity(ent);
            }
        }

        /// <summary>
        /// The purpose of this method is to check if a Notation conflicts with a previously
        /// declared notation in the current pipeline stack.  If there is no conflict, the
        /// Notation is sent by the root pipeline.
        /// </summary>
        /// <param name="not">the Notation to check for conflicts</param>
        protected internal virtual void CheckAndSendNotation(Notation not)
        {
            if (IsRootDocument) {
                int index = fNotations.IndexOf(not);
                if (index == -1) {
                    // There is no notation with the same name that we have sent.
                    XMLResourceIdentifier id =
                        new XMLResourceIdentifierImpl(
                            not.publicId,
                            not.systemId,
                            not.baseURI,
                            not.expandedSystemId);
                    AddNotation(not.name, id, not.augmentations);
                    if (fSendUEAndNotationEvents && fDTDHandler != null) {
                        fDTDHandler.NotationDecl(not.name, id, not.augmentations);
                    }
                }
                else {
                    Notation localNotation = (Notation)fNotations[index];
                    if (!not.IsDuplicate(localNotation)) {
                        ReportFatalError(
                            "NonDuplicateNotation",
                            new object[] { not.name });
                    }
                }
            }
            else {
                fParentXIncludeHandler.CheckAndSendNotation(not);
            }
        }

        /// <summary>Checks whether the string only contains white space characters.</summary>
        /// <param name="value">the text to check</param>
        private void CheckWhitespace(XMLString value)
        {
            int end = value.offset + value.length;
            for (int i = value.offset; i < end; ++i) {
                if (!XMLChar.IsSpace(value.ch[i])) {
                    ReportFatalError("ContentIllegalAtTopLevel");
                    return;
                }
            }
        }

        /// <summary>Checks whether the root element has already been processed.</summary>
        private void CheckMultipleRootElements()
        {
            if (GetRootElementProcessed()) {
                ReportFatalError("MultipleRootElements");
            }
            SetRootElementProcessed(true);
        }

        /// <summary>Sets whether the root element has been processed.</summary>
        private void SetRootElementProcessed(bool seenRoot)
        {
            if (IsRootDocument) {
                fSeenRootElement = seenRoot;
                return;
            }
            fParentXIncludeHandler.SetRootElementProcessed(seenRoot);
        }

        /// <summary>Returns whether the root element has been processed.</summary>
        private bool GetRootElementProcessed()
        {
            return IsRootDocument ? fSeenRootElement : fParentXIncludeHandler.GetRootElementProcessed();
        }

        // It would be nice if we didn't have to repeat code like this, but there's no interface that has
        // setFeature() and addRecognizedFeatures() that the objects have in common.
        protected internal virtual void CopyFeatures(XMLComponentManager from, ParserConfigurationSettings to)
        {
            Enumeration features = Constants.GetXercesFeatures();
            CopyFeatures1(features, Constants.XERCES_FEATURE_PREFIX, from, to);
            features = Constants.GetSAXFeatures();
            CopyFeatures1(features, Constants.SAX_FEATURE_PREFIX, from, to);
        }

        protected internal virtual void CopyFeatures(XMLComponentManager from, XMLParserConfiguration to)
        {
            Enumeration features = Constants.GetXercesFeatures();
            CopyFeatures1(features, Constants.XERCES_FEATURE_PREFIX, from, to);
            features = Constants.GetSAXFeatures();
            CopyFeatures1(features, Constants.SAX_FEATURE_PREFIX, from, to);
        }

        private void CopyFeatures1(Enumeration features, string featurePrefix, XMLComponentManager from, ParserConfigurationSettings to)
        {
            while (features.HasMoreElements()) {
                string featureId = featurePrefix + (string)features.NextElement();

                to.AddRecognizedFeatures(new string[] { featureId });

                try {
                    to.SetFeature(featureId, from.GetFeature(featureId));
                }
                catch (XMLConfigurationException) {
                    // componentManager doesn't support this feature,
                    // so we won't worry about it
                }
            }
        }

        private void CopyFeatures1(Enumeration features, string featurePrefix, XMLComponentManager from, XMLParserConfiguration to)
        {
            while (features.HasMoreElements()) {
                string featureId = featurePrefix + (string)features.NextElement();
                bool value = from.GetFeature(featureId);

                try {
                    to.SetFeature(featureId, value);
                }
                catch (XMLConfigurationException) {
                    // componentManager doesn't support this feature,
                    // so we won't worry about it
                }
            }
        }

        // This is a storage class to hold information about the notations.
        // We're not using XMLNotationDecl because we don't want to lose the augmentations.
        protected internal class Notation
        {
            public string name;

            public string systemId;

            public string baseURI;

            public string publicId;

            public string expandedSystemId;

            public Augmentations augmentations;

            // equals() returns true if two Notations have the same name.
            // Useful for searching Vectors for notations with the same name
            public override bool Equals(object obj)
            {
                if (obj == null) {
                    return false;
                }
                if (obj is Notation) {
                    Notation other = (Notation)obj;
                    return name.Equals(other.name, StringComparison.Ordinal);
                }
                return false;
            }

            // from 4.5.2
            // Notation items with the same [name], [system identifier],
            // [public identifier], and [declaration base URI] are considered
            // to be duplicate. An application may also be able to detect that
            // notations are duplicate through other means. For instance, the URI
            // resulting from combining the system identifier and the declaration
            // base URI is the same.
            public virtual bool IsDuplicate(object obj)
            {
                if (obj != null && obj is Notation) {
                    Notation other = (Notation)obj;
                    return name.Equals(other.name, StringComparison.Ordinal)
                    && IsEqual(publicId, other.publicId)
                    && IsEqual(expandedSystemId, other.expandedSystemId);
                }
                return false;
            }

            private bool IsEqual(string one, string two)
            {
                return (one == two || (one != null && one.Equals(two, StringComparison.Ordinal)));
            }

            /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }

        // This is a storage class to hold information about the unparsed entities.
        // We're not using XMLEntityDecl because we don't want to lose the augmentations.
        protected internal class UnparsedEntity
        {
            public string name;

            public string systemId;

            public string baseURI;

            public string publicId;

            public string expandedSystemId;

            public string notation;

            public Augmentations augmentations;

            // equals() returns true if two UnparsedEntities have the same name.
            // Useful for searching Vectors for entities with the same name
            public override bool Equals(object obj)
            {
                if (obj == null) {
                    return false;
                }
                if (obj is UnparsedEntity) {
                    UnparsedEntity other = (UnparsedEntity)obj;
                    return name.Equals(other.name, StringComparison.Ordinal);
                }
                return false;
            }

            // from 4.5.1:
            // Unparsed entity items with the same [name], [system identifier],
            // [public identifier], [declaration base URI], [notation name], and
            // [notation] are considered to be duplicate. An application may also
            // be able to detect that unparsed entities are duplicate through other
            // means. For instance, the URI resulting from combining the system
            // identifier and the declaration base URI is the same.
            public virtual bool IsDuplicate(object obj)
            {
                if (obj != null && obj is UnparsedEntity) {
                    UnparsedEntity other = (UnparsedEntity)obj;
                    return name.Equals(other.name, StringComparison.Ordinal)
                    && IsEqual(publicId, other.publicId)
                    && IsEqual(expandedSystemId, other.expandedSystemId)
                    && IsEqual(notation, other.notation);
                }
                return false;
            }

            private bool IsEqual(string one, string two)
            {
                return (one == two || (one != null && one.Equals(two, StringComparison.Ordinal)));
            }

            /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }

        // The following methods are used for XML Base processing
        /// <summary>Saves the current base URI to the top of the stack.</summary>
        protected internal virtual void SaveBaseURI()
        {
            fBaseURIScope.Push(fDepth);
            fBaseURI.Push(fCurrentBaseURI.BaseSystemId);
            fLiteralSystemID.Push(fCurrentBaseURI.LiteralSystemId);
            fExpandedSystemID.Push(fCurrentBaseURI.ExpandedSystemId);
        }

        /// <summary>Discards the URIs at the top of the stack, and restores the ones beneath it.</summary>
        protected internal virtual void RestoreBaseURI()
        {
            fBaseURI.Pop();
            fLiteralSystemID.Pop();
            fExpandedSystemID.Pop();
            fBaseURIScope.Pop();
            fCurrentBaseURI.BaseSystemId = (string)fBaseURI.Peek();
            fCurrentBaseURI.LiteralSystemId = (string)fLiteralSystemID.Peek();
            fCurrentBaseURI.ExpandedSystemId = (string)fExpandedSystemID.Peek();
        }

        // The following methods are used for language processing
        /// <summary>Saves the given language on the top of the stack.</summary>
        /// <param name="language">the language to push onto the stack.</param>
        protected internal virtual void SaveLanguage(string language)
        {
            fLanguageScope.Push(fDepth);
            fLanguageStack.Push(language);
        }

        /// <summary>Discards the language at the top of the stack, and returns the one beneath it.</summary>
        public virtual string RestoreLanguage()
        {
            fLanguageStack.Pop();
            fLanguageScope.Pop();
            return (string) fLanguageStack.Peek();
        }

        /// <summary>Gets the base URI that was in use at that depth</summary>
        /// <param name="depth"></param>
        /// <returns>the base URI</returns>
        public virtual string GetBaseURI(int depth)
        {
            int scope = ScopeOfBaseURI(depth);
            return (string)fExpandedSystemID[scope];
        }

        /// <summary>Gets the language that was in use at that depth.</summary>
        /// <param name="depth"></param>
        /// <returns>the language</returns>
        public virtual string GetLanguage(int depth)
        {
            int scope = ScopeOfLanguage(depth);
            return (string)fLanguageStack[scope];
        }

        /// <summary>
        /// Returns a relative URI, which when resolved against the base URI at the
        /// specified depth, will create the current base URI.
        /// This is accomplished by merged the literal system IDs.
        /// </summary>
        /// <param name="depth">the depth at which to start creating the relative URI</param>
        /// <returns>
        /// a relative URI to convert the base URI at the given depth to the current
        ///         base URI
        /// </returns>
        public virtual string GetRelativeURI(int depth)
        {
            // The literal system id at the location given by "start" is *in focus* at
            // the given depth. So we need to adjust it to the next scope, so that we
            // only process out of focus literal system ids
            int start = ScopeOfBaseURI(depth) + 1;
            if (start == fBaseURIScope.Size()) {
                // If that is the last system id, then we don't need a relative URI
                return "";
            }
            URI uri = new URI("file", (string)fLiteralSystemID[start]);
            for (int i = start + 1; i < fBaseURIScope.Size(); i++) {
                uri = new URI(uri, (string)fLiteralSystemID[i]);
            }
            return uri.Path;
        }

        // We need to find two consecutive elements in the scope stack,
        // such that the first is lower than 'depth' (or equal), and the
        // second is higher.
        private int ScopeOfBaseURI(int depth)
        {
            for (int i = fBaseURIScope.Size() - 1; i >= 0; i--) {
                if (fBaseURIScope.ElementAt(i) <= depth)
                    return i;
            }
            // we should never get here, because 0 was put on the stack in startDocument()
            return -1;
        }

        private int ScopeOfLanguage(int depth)
        {
            for (int i = fLanguageScope.Size() - 1; i >= 0; i--) {
                if (fLanguageScope.ElementAt(i) <= depth)
                    return i;
            }
            // we should never get here, because 0 was put on the stack in startDocument()
            return -1;
        }

        /// <summary>
        /// Search for a xml:base attribute, and if one is found, put the new base URI into
        /// effect.
        /// </summary>
        protected internal virtual void ProcessXMLBaseAttributes(XMLAttributes attributes)
        {
            string baseURIValue =
                attributes.GetValue(NamespaceContextConstants.XML_URI, "base");
            if (baseURIValue != null) {
                try {
                    string expandedValue =
                        XMLEntityManager.ExpandSystemId(
                            baseURIValue,
                            fCurrentBaseURI.ExpandedSystemId,
                            false);
                    fCurrentBaseURI.LiteralSystemId = baseURIValue;
                    fCurrentBaseURI.BaseSystemId = fCurrentBaseURI.ExpandedSystemId;
                    fCurrentBaseURI.ExpandedSystemId = expandedValue;

                    // push the new values on the stack
                    SaveBaseURI();
                }
                catch (MalformedURIException) {
                    // REVISIT: throw error here
                }
            }
        }

        /// <summary>
        /// Search for a xml:lang attribute, and if one is found, put the new
        /// [language] into effect.
        /// </summary>
        protected internal virtual void ProcessXMLLangAttributes(XMLAttributes attributes)
        {
            string language = attributes.GetValue(NamespaceContextConstants.XML_URI, "lang");
            if (language != null) {
                fCurrentLanguage = language;
                SaveLanguage(fCurrentLanguage);
            }
        }

        /// <summary>
        /// Returns <c>true</c> if the given string
        /// would be valid in an HTTP header.
        /// </summary>
        /// <param name="value">string to check</param>
        /// <returns>
        /// <c>true</c> if the given string
        /// would be valid in an HTTP header
        /// </returns>
        private bool IsValidInHTTPHeader(string value)
        {
            char ch;
            for (int i = value.Length - 1; i >= 0; --i) {
                ch = value[i];
                if (ch < 0x20 || ch > 0x7E) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Returns a new <c>XMLInputSource</c> from the given parameters.</summary>
        private XMLInputSource CreateInputSource(string publicId, string systemId, string baseSystemId, string accept, string acceptLanguage)
        {

            HTTPInputSource httpSource = new HTTPInputSource(publicId, systemId, baseSystemId);
            if (accept != null && accept.Length > 0) {
                httpSource.SetHTTPRequestProperty(XIncludeHandler.HTTP_ACCEPT, accept);
            }
            if (acceptLanguage != null && acceptLanguage.Length > 0) {
                httpSource.SetHTTPRequestProperty(XIncludeHandler.HTTP_ACCEPT_LANGUAGE, acceptLanguage);
            }
            return httpSource;
        }

        private bool IsEqual(string one, string two)
        {
            return (one == two || (one != null && one.Equals(two, StringComparison.Ordinal)));
        }

        // which ASCII characters need to be escaped
        private static readonly bool[] gNeedEscaping = new bool[128];

        // the first hex character if a character needs to be escaped
        private static readonly char[] gAfterEscaping1 = new char[128];

        // the second hex character if a character needs to be escaped
        private static readonly char[] gAfterEscaping2 = new char[128];

        private static readonly char[] gHexChs = {'0', '1', '2', '3', '4', '5', '6', '7',
                                           '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};

        // initialize the above 3 arrays
        static XIncludeHandler()
        {
            char[] escChs = {' ', '<', '>', '"', '{', '}', '|', '\\', '^', '`'};
            int len = escChs.Length;
            char ch;
            for (int i = 0; i < len; i++) {
                ch = escChs[i];
                gNeedEscaping[ch] = true;
                gAfterEscaping1[ch] = gHexChs[ch >> 4];
                gAfterEscaping2[ch] = gHexChs[ch & 0xf];
            }
        }

        //
        // Escape an href value according to (4.1.1):
        //
        // To convert the value of the href attribute to an IRI reference, the following characters must be escaped:
        // space #x20
        // the delimiters < #x3C, > #x3E and " #x22
        // the unwise characters { #x7B, } #x7D, | #x7C, \ #x5C, ^ #x5E and ` #x60
        //
        // To convert an IRI reference to a URI reference, the following characters must also be escaped:
        // the Unicode plane 0 characters #xA0 - #xD7FF, #xF900-#xFDCF, #xFDF0-#xFFEF
        // the Unicode plane 1-14 characters #x10000-#x1FFFD ... #xE0000-#xEFFFD
        //
        private string EscapeHref(string href)
        {
            int len = href.Length;
            int ch;
            StringBuilder buffer = new StringBuilder(len*3);

            // for each character in the href
            int i = 0;
            for (; i < len; i++) {
                ch = href[i];
                // if it's not an ASCII character (excluding 0x7F), break here, and use UTF-8 encoding
                if (ch > 0x7E) {
                    break;
                }
                // abort: href does not allow this character
                if (ch < 0x20) {
                    return href;
                }
                if (gNeedEscaping[ch]) {
                    buffer.Append('%');
                    buffer.Append(gAfterEscaping1[ch]);
                    buffer.Append(gAfterEscaping2[ch]);
                }
                else {
                    buffer.Append((char)ch);
                }
            }

            // we saw some non-ascii character
            if (i < len) {
                // check if remainder of href contains any illegal characters before proceeding
                for (int j = i; j < len; ++j) {
                    ch = href[j];
                    if ((ch >= 0x20 && ch <= 0x7E) ||
                        (ch >= 0xA0 && ch <= 0xD7FF) ||
                        (ch >= 0xF900 && ch <= 0xFDCF) ||
                        (ch >= 0xFDF0 && ch <= 0xFFEF)) {
                        continue;
                    }
                    if (XMLChar.IsHighSurrogate(ch) && ++j < len) {
                        int ch2 = href[j];
                        if (XMLChar.IsLowSurrogate(ch2)) {
                            ch2 = XMLChar.Supplemental((char)ch, (char)ch2);
                            if (ch2 < 0xF0000 && (ch2 & 0xFFFF) <= 0xFFFD) {
                                continue;
                            }
                        }
                    }
                    // abort: href does not allow this character
                    return href;
                }

                // get UTF-8 bytes for the remaining sub-string
                sbyte[] bytes = null;
                sbyte b;
                try {
                    bytes = href.Substring(i).GetBytes("UTF-8");
                } catch (ArgumentException) {
                    // should never happen
                    return href;
                }
                len = bytes.Length;

                // for each byte
                for (i = 0; i < len; i++) {
                    b = bytes[i];
                    // for non-ASCII character: make it positive, then escape
                    if (b < 0) {
                        ch = b + 256;
                        buffer.Append('%');
                        buffer.Append(gHexChs[ch >> 4]);
                        buffer.Append(gHexChs[ch & 0xf]);
                    }
                    else if (gNeedEscaping[b]) {
                        buffer.Append('%');
                        buffer.Append(gAfterEscaping1[b]);
                        buffer.Append(gAfterEscaping2[b]);
                    }
                    else {
                        buffer.Append((char)b);
                    }
                }
            }

            // If escaping happened, create a new string;
            // otherwise, return the original one.
            if (buffer.Length != len) {
                return buffer.ToString();
            }
            else {
                return href;
            }
        }
    }
}
