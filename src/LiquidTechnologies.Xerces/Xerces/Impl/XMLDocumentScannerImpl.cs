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
// (org/apache/xerces/impl/XMLDocumentScannerImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class is responsible for scanning XML document structure
    /// and content. The scanner acts as the source for the document
    /// information which is communicated to the document handler.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces</li>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://apache.org/xml/features/nonvalidating/load-external-dtd</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-char-refs</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-builtin-refs</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-manager</li>
    ///  <li>http://apache.org/xml/properties/internal/dtd-scanner</li>
    /// </ul>
    /// </summary>
    public class XMLDocumentScannerImpl : XMLDocumentFragmentScannerImpl
    {
        //
        // Constants
        //
        
        // scanner states
        /// <summary>Scanner state: XML declaration.</summary>
        protected internal const int SCANNER_STATE_XML_DECL = 0;

        /// <summary>Scanner state: prolog.</summary>
        protected internal const int SCANNER_STATE_PROLOG = 5;

        /// <summary>Scanner state: trailing misc.</summary>
        protected internal const int SCANNER_STATE_TRAILING_MISC = 12;

        /// <summary>Scanner state: DTD internal declarations.</summary>
        protected internal const int SCANNER_STATE_DTD_INTERNAL_DECLS = 17;

        /// <summary>Scanner state: open DTD external subset.</summary>
        protected internal const int SCANNER_STATE_DTD_EXTERNAL = 18;

        /// <summary>Scanner state: DTD external declarations.</summary>
        protected internal const int SCANNER_STATE_DTD_EXTERNAL_DECLS = 19;

        // feature identifiers
        /// <summary>Feature identifier: load external DTD.</summary>
        protected internal static readonly string LOAD_EXTERNAL_DTD = Constants.XERCES_FEATURE_PREFIX + Constants.LOAD_EXTERNAL_DTD_FEATURE;

        /// <summary>Feature identifier: load external DTD.</summary>
        protected internal static readonly string DISALLOW_DOCTYPE_DECL_FEATURE = Constants.XERCES_FEATURE_PREFIX + Constants.DISALLOW_DOCTYPE_DECL_FEATURE;

        // property identifiers
        /// <summary>Property identifier: DTD scanner.</summary>
        protected internal static readonly string DTD_SCANNER = Constants.XERCES_PROPERTY_PREFIX + Constants.DTD_SCANNER_PROPERTY;

        /// <summary>property identifier:  ValidationManager</summary>
        protected internal static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>property identifier:  NamespaceContext</summary>
        protected internal static readonly string NAMESPACE_CONTEXT = Constants.XERCES_PROPERTY_PREFIX + Constants.NAMESPACE_CONTEXT_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        LOAD_EXTERNAL_DTD,
        DISALLOW_DOCTYPE_DECL_FEATURE,
    };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = {
        true,
        false,
    };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        DTD_SCANNER,
        VALIDATION_MANAGER,
        NAMESPACE_CONTEXT,
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
        null,
        null,
    };

        //
        // Data
        //
        
        // properties
        /// <summary>DTD scanner.</summary>
        protected internal XMLDTDScanner fDTDScanner;

        /// <summary>Validation manager .</summary>
        protected internal ValidationManager fValidationManager;

        // protected data
        /// <summary>Scanning DTD.</summary>
        protected internal bool fScanningDTD;

        // other info
        /// <summary>Doctype name.</summary>
        protected internal string fDoctypeName;

        /// <summary>Doctype declaration public identifier.</summary>
        protected internal string fDoctypePublicId;

        /// <summary>Doctype declaration system identifier.</summary>
        protected internal string fDoctypeSystemId;

        /// <summary>Namespace support.</summary>
        protected internal NamespaceContext fNamespaceContext = new NamespaceSupport();

        // features
        /// <summary>Load external DTD.</summary>
        protected internal bool fLoadExternalDTD = true;

        /// <summary>Disallow doctype declaration.</summary>
        protected internal bool fDisallowDoctype = false;

        // state
        /// <summary>Seen doctype declaration.</summary>
        protected internal bool fSeenDoctypeDecl;

        // dispatchers
        /// <summary>XML declaration dispatcher.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly Dispatcher fXMLDeclDispatcher;

        /// <summary>Prolog dispatcher.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly Dispatcher fPrologDispatcher;

        /// <summary>DTD dispatcher.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly Dispatcher fDTDDispatcher;

        /// <summary>Trailing miscellaneous section dispatcher.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly Dispatcher fTrailingMiscDispatcher;

        // temporary variables
        /// <summary>Array of 3 strings.</summary>
        private readonly string[] fStrings = new string[3];

        /// <summary>String.</summary>
        private readonly XMLString fString = new XMLString();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        /// <summary>External subset source.</summary>
        private XMLInputSource fExternalSubsetSource = null;

        /// <summary>A DTD Description.</summary>
        private readonly XMLDTDDescription fDTDDescription = new XMLDTDDescription(null, null, null, null, null);

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLDocumentScannerImpl()
        {
            fXMLDeclDispatcher = new XMLDeclDispatcher(this);
            fPrologDispatcher = new PrologDispatcher(this);
            fDTDDispatcher = new DTDDispatcher(this);
            fTrailingMiscDispatcher = new TrailingMiscDispatcher(this);
        }

        // <init>()
        
        //
        // XMLDocumentScanner methods
        //
        /// <summary>Sets the input source.</summary>
        /// <param name="inputSource">The input source.</param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        public override void SetInputSource(XMLInputSource inputSource)
        {
            fEntityManager.SetEntityHandler(this);
            fEntityManager.StartDocumentEntity(inputSource);
            //fDocumentSystemId = fEntityManager.expandSystemId(inputSource.getSystemId());
        }

        // setInputSource(XMLInputSource)
        
        //
        // XMLComponent methods
        //
        public override void Reset(XMLComponentManager componentManager)
        {

            base.Reset(componentManager);

            // other settings
            fDoctypeName = null;
            fDoctypePublicId = null;
            fDoctypeSystemId = null;
            fSeenDoctypeDecl = false;
            fScanningDTD = false;
            fExternalSubsetSource = null;

            if (!fParserSettings) {
                // parser settings have not been changed
                fNamespaceContext.Reset();
                // setup dispatcher
                SetScannerState(SCANNER_STATE_XML_DECL);
                SetDispatcher(fXMLDeclDispatcher);
                return;
            }

            // xerces features
            try {
                fLoadExternalDTD = componentManager.GetFeature(LOAD_EXTERNAL_DTD);
            }
            catch (XMLConfigurationException) {
                fLoadExternalDTD = true;
            }
            try {
                fDisallowDoctype = componentManager.GetFeature(DISALLOW_DOCTYPE_DECL_FEATURE);
            }
            catch (XMLConfigurationException) {
                fDisallowDoctype = false;
            }

            // xerces properties
            fDTDScanner = (XMLDTDScanner)componentManager.GetProperty(DTD_SCANNER);
            try {
                fValidationManager = (ValidationManager)componentManager.GetProperty(VALIDATION_MANAGER);
            }
            catch (XMLConfigurationException) {
                fValidationManager = null;
            }

            try {
                fNamespaceContext = (NamespaceContext)componentManager.GetProperty(NAMESPACE_CONTEXT);
            }
            catch (XMLConfigurationException) { }
            if (fNamespaceContext == null) {
                fNamespaceContext = new NamespaceSupport();
            }
            fNamespaceContext.Reset();

            // setup dispatcher
            SetScannerState(SCANNER_STATE_XML_DECL);
            SetDispatcher(fXMLDeclDispatcher);
        }

        // reset(XMLComponentManager)
        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public override string[] RecognizedFeatures
        {
            get
            {
                string[] featureIds = base.RecognizedFeatures;
                int length = featureIds != null ? featureIds.Length : 0;
                string[] combinedFeatureIds = new string[length + RECOGNIZED_FEATURES.Length];
                if (featureIds != null) {
                    Array.Copy(featureIds, 0, combinedFeatureIds, 0, featureIds.Length);
                }
                Array.Copy(RECOGNIZED_FEATURES, 0, combinedFeatureIds, length, RECOGNIZED_FEATURES.Length);
                return combinedFeatureIds;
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
        public override void SetFeature(string featureId, bool state)
        {

            base.SetFeature(featureId, state);

            // Xerces properties
            if (featureId.StartsWith(Constants.XERCES_FEATURE_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = featureId.Length - Constants.XERCES_FEATURE_PREFIX.Length;

                if (suffixLength == Constants.LOAD_EXTERNAL_DTD_FEATURE.Length &&
                    featureId.EndsWith(Constants.LOAD_EXTERNAL_DTD_FEATURE, StringComparison.Ordinal)) {
                    fLoadExternalDTD = state;
                    return;
                }
                else if (suffixLength == Constants.DISALLOW_DOCTYPE_DECL_FEATURE.Length &&
                    featureId.EndsWith(Constants.DISALLOW_DOCTYPE_DECL_FEATURE, StringComparison.Ordinal)) {
                    fDisallowDoctype = state;
                    return;
                }
            }
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this component. This method may return null if no properties
        /// are recognized by this component.
        /// </summary>
        public override string[] RecognizedProperties
        {
            get
            {
                string[] propertyIds = base.RecognizedProperties;
                int length = propertyIds != null ? propertyIds.Length : 0;
                string[] combinedPropertyIds = new string[length + RECOGNIZED_PROPERTIES.Length];
                if (propertyIds != null) {
                    Array.Copy(propertyIds, 0, combinedPropertyIds, 0, propertyIds.Length);
                }
                Array.Copy(RECOGNIZED_PROPERTIES, 0, combinedPropertyIds, length, RECOGNIZED_PROPERTIES.Length);
                return combinedPropertyIds;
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
        public override void SetProperty(string propertyId, object value)
        {

            base.SetProperty(propertyId, value);

            // Xerces properties
            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.DTD_SCANNER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.DTD_SCANNER_PROPERTY, StringComparison.Ordinal)) {
                    fDTDScanner = (XMLDTDScanner)value;
                }
                if (suffixLength == Constants.NAMESPACE_CONTEXT_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.NAMESPACE_CONTEXT_PROPERTY, StringComparison.Ordinal)) {
                    if (value != null) {
                        fNamespaceContext = (NamespaceContext)value;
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
        public override bool? GetFeatureDefault(string featureId)
        {

            for (int i = 0; i < RECOGNIZED_FEATURES.Length; i++) {
                if (RECOGNIZED_FEATURES[i].Equals(featureId, StringComparison.Ordinal)) {
                    return FEATURE_DEFAULTS[i];
                }
            }
            return base.GetFeatureDefault(featureId);
        }

        // getFeatureDefault(String):Boolean
        /// <summary>
        /// Returns the default state for a property, or null if this
        /// component does not want to report a default value for this
        /// property.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        public override object GetPropertyDefault(string propertyId)
        {
            for (int i = 0; i < RECOGNIZED_PROPERTIES.Length; i++) {
                if (RECOGNIZED_PROPERTIES[i].Equals(propertyId, StringComparison.Ordinal)) {
                    return PROPERTY_DEFAULTS[i];
                }
            }
            return base.GetPropertyDefault(propertyId);
        }

        // getPropertyDefault(String):Object
        
        //
        // XMLEntityHandler methods
        //
        /// <summary>
        /// This method notifies of the start of an entity. The DTD has the
        /// pseudo-name of "[dtd]" parameter entity names start with '%'; and
        /// general entities are just specified by their name.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            base.StartEntity(name, identifier, encoding, augs);

            // prepare to look for a TextDecl if external general entity
            if (!name.Equals("[xml]", StringComparison.Ordinal) && fEntityScanner.IsExternal) {
                SetScannerState(SCANNER_STATE_TEXT_DECL);
            }

            // call handler
            if (fDocumentHandler != null && name.Equals("[xml]", StringComparison.Ordinal)) {
                fDocumentHandler.StartDocument(fEntityScanner, encoding, fNamespaceContext, null);
            }
        }

        // startEntity(String,identifier,String)
        /// <summary>
        /// This method notifies the end of an entity. The DTD has the pseudo-name
        /// of "[dtd]" parameter entity names start with '%'; and general entities
        /// are just specified by their name.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EndEntity(string name, Augmentations augs)
        {

            base.EndEntity(name, augs);

            // call handler
            if (fDocumentHandler != null && name.Equals("[xml]", StringComparison.Ordinal)) {
                fDocumentHandler.EndDocument(null);
            }
        }

        // endEntity(String)
        
        //
        // Protected methods
        //
        
        // dispatcher factory methods
        /// <summary>Creates a content dispatcher.</summary>
        protected internal override Dispatcher CreateContentDispatcher()
        {
            return new ContentDispatcher(this);
        }

        // createContentDispatcher():Dispatcher
        
        // scanning methods
        /// <summary>Scans a doctype declaration.</summary>
        protected internal virtual bool ScanDoctypeDecl()
        {

            // spaces
            if (!fEntityScanner.SkipSpaces()) {
                ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_ROOT_ELEMENT_TYPE_IN_DOCTYPEDECL",
                                 null);
            }

            // root element name
            fDoctypeName = fEntityScanner.ScanName();
            if (fDoctypeName == null) {
                ReportFatalError("MSG_ROOT_ELEMENT_TYPE_REQUIRED", null);
            }

            // external id
            if (fEntityScanner.SkipSpaces()) {
                ScanExternalID(fStrings, false);
                fDoctypeSystemId = fStrings[0];
                fDoctypePublicId = fStrings[1];
                fEntityScanner.SkipSpaces();
            }

            fHasExternalDTD = fDoctypeSystemId != null;

            // Attempt to locate an external subset with an external subset resolver.
            if (!fHasExternalDTD && fExternalSubsetResolver != null) {
                fDTDDescription.SetValues(null, null, fEntityManager.CurrentResourceIdentifier.ExpandedSystemId, null);
                fDTDDescription.RootName = fDoctypeName;
                fExternalSubsetSource = fExternalSubsetResolver.GetExternalSubset(fDTDDescription);
                fHasExternalDTD = fExternalSubsetSource != null;
            }

            // call handler
            if (fDocumentHandler != null) {
                // NOTE: I don't like calling the doctypeDecl callback until
                //       end of the *full* doctype line (including internal
                //       subset) is parsed correctly but SAX2 requires that
                //       it knows the root element name and public and system
                //       identifier for the startDTD call. -Ac
                Augmentations augs = null;
                if (fEntityScanner.PeekChar() == '[') {
                    augs = new AugmentationsImpl();
                    augs.PutItem(Constants.DTD_INTERNAL_SUBSET, true);
                }
                if (fExternalSubsetSource == null) {
                    fDocumentHandler.DoctypeDecl(fDoctypeName, fDoctypePublicId, fDoctypeSystemId, augs);
                }
                else {
                    fDocumentHandler.DoctypeDecl(fDoctypeName, fExternalSubsetSource.PublicId, fExternalSubsetSource.SystemId, augs);
                }
            }

            // is there an internal subset?
            bool internalSubset = true;
            if (!fEntityScanner.SkipChar('[')) {
                internalSubset = false;
                fEntityScanner.SkipSpaces();
                if (!fEntityScanner.SkipChar('>')) {
                    ReportFatalError("DoctypedeclUnterminated", new object[]{fDoctypeName});
                }
                fMarkupDepth--;
            }

            return internalSubset;
        }

        // scanDoctypeDecl():boolean
        
        //
        // Private methods
        //
        /// <summary>Returns the scanner state name.</summary>
        protected internal override string GetScannerStateName(int state)
        {

            switch (state) {
                case SCANNER_STATE_XML_DECL: return "SCANNER_STATE_XML_DECL";
                case SCANNER_STATE_PROLOG: return "SCANNER_STATE_PROLOG";
                case SCANNER_STATE_TRAILING_MISC: return "SCANNER_STATE_TRAILING_MISC";
                case SCANNER_STATE_DTD_INTERNAL_DECLS: return "SCANNER_STATE_DTD_INTERNAL_DECLS";
                case SCANNER_STATE_DTD_EXTERNAL: return "SCANNER_STATE_DTD_EXTERNAL";
                case SCANNER_STATE_DTD_EXTERNAL_DECLS: return "SCANNER_STATE_DTD_EXTERNAL_DECLS";
            }
            return base.GetScannerStateName(state);
        }

        // getScannerStateName(int):String
        
        //
        // Classes
        //
        /// <summary>Dispatcher to handle XMLDecl scanning.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class XMLDeclDispatcher : Dispatcher
        {
            private readonly XMLDocumentScannerImpl outer;

            internal XMLDeclDispatcher(XMLDocumentScannerImpl outer)
            {
                this.outer = outer;
            }

            //
            // Dispatcher methods
            //
            /// <summary>Dispatch an XML "event".</summary>
            /// <param name="complete">
            /// True if this dispatcher is intended to scan
            ///                 and dispatch as much as possible.
            /// </param>
            /// <returns>
            /// True if there is more to dispatch either from this
            ///          or a another dispatcher.
            /// </returns>
            /// <exception cref="IOException">Thrown on i/o error.</exception>
            /// <exception cref="XNIException">Thrown on parse error.</exception>
            public bool Dispatch(bool complete)
            {

                // next dispatcher is prolog regardless of whether there
                // is an XMLDecl in this document
                outer.SetScannerState(SCANNER_STATE_PROLOG);
                outer.SetDispatcher(outer.fPrologDispatcher);

                // scan XMLDecl
                try {
                    if (outer.fEntityScanner.SkipString("<?xml")) {
                        outer.fMarkupDepth++;
                        // NOTE: special case where document starts with a PI
                        //       whose name starts with "xml" (e.g. "xmlfoo")
                        if (XMLChar.IsName(outer.fEntityScanner.PeekChar())) {
                            outer.fStringBuffer.Clear();
                            outer.fStringBuffer.Append("xml");
                            if (outer.fNamespaces) {
                                while (XMLChar.IsNCName(outer.fEntityScanner.PeekChar())) {
                                    outer.fStringBuffer.Append((char)outer.fEntityScanner.ScanChar());
                                }
                            }
                            else {
                                while (XMLChar.IsName(outer.fEntityScanner.PeekChar())) {
                                    outer.fStringBuffer.Append((char)outer.fEntityScanner.ScanChar());
                                }
                            }
                            string target = outer.fSymbolTable.AddSymbol(outer.fStringBuffer.ch, outer.fStringBuffer.offset, outer.fStringBuffer.length);
                            outer.ScanPIData(target, outer.fString);
                        }

                        // standard XML declaration
                        else {
                            outer.ScanXMLDeclOrTextDecl(false);
                        }
                    }
                    outer.fEntityManager.fCurrentEntity.mayReadChunks = true;

                    // if no XMLDecl, then scan piece of prolog
                    return true;
                }
                // encoding errors
                catch (MalformedByteSequenceException e) {
                    outer.fErrorReporter.ReportError(e.Domain, e.Key,
                        e.Arguments, XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                catch (CharConversionException e) {
                    outer.fErrorReporter.ReportError(
                            XMLMessageFormatter.XML_DOMAIN,
                            "CharConversionFailure",
                            null,
                            XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                // premature end of file
                catch (EndOfStreamException) {
                    outer.ReportFatalError("PrematureEOF", null);
                    return false;
                    //throw e;
                }
            }

            // dispatch(boolean):boolean
        }

        // class XMLDeclDispatcher
        /// <summary>Dispatcher to handle prolog scanning.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class PrologDispatcher : Dispatcher
        {
            private readonly XMLDocumentScannerImpl outer;

            internal PrologDispatcher(XMLDocumentScannerImpl outer)
            {
                this.outer = outer;
            }

            //
            // Dispatcher methods
            //
            /// <summary>Dispatch an XML "event".</summary>
            /// <param name="complete">
            /// True if this dispatcher is intended to scan
            ///                 and dispatch as much as possible.
            /// </param>
            /// <returns>
            /// True if there is more to dispatch either from this
            ///          or a another dispatcher.
            /// </returns>
            /// <exception cref="IOException">Thrown on i/o error.</exception>
            /// <exception cref="XNIException">Thrown on parse error.</exception>
            public bool Dispatch(bool complete)
            {

                try {
                    bool again;
                    do {
                        again = false;
                        switch (outer.fScannerState) {
                            case SCANNER_STATE_PROLOG: {
                                outer.fEntityScanner.SkipSpaces();
                                if (outer.fEntityScanner.SkipChar('<')) {
                                    outer.SetScannerState(SCANNER_STATE_START_OF_MARKUP);
                                    again = true;
                                }
                                else if (outer.fEntityScanner.SkipChar('&')) {
                                    outer.SetScannerState(SCANNER_STATE_REFERENCE);
                                    again = true;
                                }
                                else {
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                    again = true;
                                }
                                break;
                            }
                            case SCANNER_STATE_START_OF_MARKUP: {
                                outer.fMarkupDepth++;
                                if (outer.fEntityScanner.SkipChar('!')) {
                                    if (outer.fEntityScanner.SkipChar('-')) {
                                        if (!outer.fEntityScanner.SkipChar('-')) {
                                            outer.ReportFatalError("InvalidCommentStart",
                                                             null);
                                        }
                                        outer.SetScannerState(SCANNER_STATE_COMMENT);
                                        again = true;
                                    }
                                    else if (outer.fEntityScanner.SkipString("DOCTYPE")) {
                                        outer.SetScannerState(SCANNER_STATE_DOCTYPE);
                                        again = true;
                                    }
                                    else {
                                        outer.ReportFatalError("MarkupNotRecognizedInProlog",
                                                         null);
                                    }
                                }
                                else if (outer.IsValidNameStartChar(outer.fEntityScanner.PeekChar())) {
                                    outer.SetScannerState(SCANNER_STATE_ROOT_ELEMENT);
                                    outer.SetDispatcher(outer.fContentDispatcher);
                                    return true;
                                }
                                else if (outer.fEntityScanner.SkipChar('?')) {
                                    outer.SetScannerState(SCANNER_STATE_PI);
                                    again = true;
                                }
                                else if (outer.IsValidNameStartHighSurrogate(outer.fEntityScanner.PeekChar())) {
                                    outer.SetScannerState(SCANNER_STATE_ROOT_ELEMENT);
                                    outer.SetDispatcher(outer.fContentDispatcher);
                                    return true;
                                }
                                else {
                                    outer.ReportFatalError("MarkupNotRecognizedInProlog",
                                                     null);
                                }
                                break;
                            }
                            case SCANNER_STATE_COMMENT: {
                                outer.ScanComment();
                                outer.SetScannerState(SCANNER_STATE_PROLOG);
                                break;
                            }
                            case SCANNER_STATE_PI: {
                                outer.ScanPI();
                                outer.SetScannerState(SCANNER_STATE_PROLOG);
                                break;
                            }
                            case SCANNER_STATE_DOCTYPE: {
                                if (outer.fDisallowDoctype) {
                                    outer.ReportFatalError("DoctypeNotAllowed", null);
                                }
                                if (outer.fSeenDoctypeDecl) {
                                    outer.ReportFatalError("AlreadySeenDoctype", null);
                                }
                                outer.fSeenDoctypeDecl = true;

                                // scanDoctypeDecl() sends XNI doctypeDecl event that
                                // in SAX is converted to startDTD() event.
                                if (outer.ScanDoctypeDecl()) {
                                    outer.SetScannerState(SCANNER_STATE_DTD_INTERNAL_DECLS);
                                    outer.SetDispatcher(outer.fDTDDispatcher);
                                    return true;
                                }

                                // handle external subset
                                if (outer.fDoctypeSystemId != null) {
                                    outer.fIsEntityDeclaredVC = !outer.fStandalone;
                                    if (((outer.fValidation || outer.fLoadExternalDTD)
                                        && (outer.fValidationManager == null || !outer.fValidationManager.IsCachedDTD))) {
                                        outer.SetScannerState(SCANNER_STATE_DTD_EXTERNAL);
                                        outer.SetDispatcher(outer.fDTDDispatcher);
                                        return true;
                                    }
                                }
                                else if (outer.fExternalSubsetSource != null) {
                                    outer.fIsEntityDeclaredVC = !outer.fStandalone;
                                    if (((outer.fValidation || outer.fLoadExternalDTD)
                                        && (outer.fValidationManager == null || !outer.fValidationManager.IsCachedDTD))) {
                                        // This handles the case of a DOCTYPE that had neither an internal subset or an external subset.
                                        outer.fDTDScanner.SetInputSource(outer.fExternalSubsetSource);
                                        outer.fExternalSubsetSource = null;
                                        outer.SetScannerState(SCANNER_STATE_DTD_EXTERNAL_DECLS);
                                        outer.SetDispatcher(outer.fDTDDispatcher);
                                        return true;
                                    }
                                }

                                // Send endDTD() call if:
                                // a) systemId is null or if an external subset resolver could not locate an external subset.
                                // b) "load-external-dtd" and validation are false
                                // c) DTD grammar is cached

                                // in XNI this results in 3 events:  doctypeDecl, startDTD, endDTD
                                // in SAX this results in 2 events: startDTD, endDTD
                                outer.fDTDScanner.SetInputSource(null);
                                outer.SetScannerState(SCANNER_STATE_PROLOG);
                                break;
                            }
                            case SCANNER_STATE_CONTENT: {
                                outer.ReportFatalError("ContentIllegalInProlog", null);
                                outer.fEntityScanner.ScanChar();
                            }
                                goto case SCANNER_STATE_REFERENCE; // PORT: Java falls through
                            case SCANNER_STATE_REFERENCE: {
                                outer.ReportFatalError("ReferenceIllegalInProlog", null);
                            }
                                break; // PORT: Java falls out of the switch
                        }
                    } while (complete || again);

                    if (complete) {
                        if (outer.fEntityScanner.ScanChar() != '<') {
                            outer.ReportFatalError("RootElementRequired", null);
                        }
                        outer.SetScannerState(SCANNER_STATE_ROOT_ELEMENT);
                        outer.SetDispatcher(outer.fContentDispatcher);
                    }
                }
                // encoding errors
                catch (MalformedByteSequenceException e) {
                    outer.fErrorReporter.ReportError(e.Domain, e.Key,
                        e.Arguments, XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                catch (CharConversionException e) {
                    outer.fErrorReporter.ReportError(
                            XMLMessageFormatter.XML_DOMAIN,
                            "CharConversionFailure",
                            null,
                            XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                // premature end of file
                catch (EndOfStreamException) {
                    outer.ReportFatalError("PrematureEOF", null);
                    return false;
                    //throw e;
                }

                return true;
            }

            // dispatch(boolean):boolean
        }

        // class PrologDispatcher
        /// <summary>Dispatcher to handle the internal and external DTD subsets.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class DTDDispatcher : Dispatcher
        {
            private readonly XMLDocumentScannerImpl outer;

            internal DTDDispatcher(XMLDocumentScannerImpl outer)
            {
                this.outer = outer;
            }

            //
            // Dispatcher methods
            //
            /// <summary>Dispatch an XML "event".</summary>
            /// <param name="complete">
            /// True if this dispatcher is intended to scan
            ///                 and dispatch as much as possible.
            /// </param>
            /// <returns>
            /// True if there is more to dispatch either from this
            ///          or a another dispatcher.
            /// </returns>
            /// <exception cref="IOException">Thrown on i/o error.</exception>
            /// <exception cref="XNIException">Thrown on parse error.</exception>
            public bool Dispatch(bool complete)
            {
                outer.fEntityManager.SetEntityHandler(null);
                try {
                    bool again;
                    do {
                        again = false;
                        switch (outer.fScannerState) {
                            case SCANNER_STATE_DTD_INTERNAL_DECLS: {
                                // REVISIT: Should there be a feature for
                                //          the "complete" parameter?
                                bool completeDTD = true;
                                bool readExternalSubset = (outer.fValidation || outer.fLoadExternalDTD) && (outer.fValidationManager == null || !outer.fValidationManager.IsCachedDTD);
                                bool moreToScan = outer.fDTDScanner.ScanDTDInternalSubset(completeDTD, outer.fStandalone, outer.fHasExternalDTD && readExternalSubset);
                                if (!moreToScan) {
                                    // end doctype declaration
                                    if (!outer.fEntityScanner.SkipChar(']')) {
                                        outer.ReportFatalError("EXPECTED_SQUARE_BRACKET_TO_CLOSE_INTERNAL_SUBSET",
                                                         null);
                                    }
                                    outer.fEntityScanner.SkipSpaces();
                                    if (!outer.fEntityScanner.SkipChar('>')) {
                                        outer.ReportFatalError("DoctypedeclUnterminated", new object[]{outer.fDoctypeName});
                                    }
                                    outer.fMarkupDepth--;

                                    // scan external subset next
                                    if (outer.fDoctypeSystemId != null) {
                                        outer.fIsEntityDeclaredVC = !outer.fStandalone;
                                        if (readExternalSubset) {
                                            outer.SetScannerState(SCANNER_STATE_DTD_EXTERNAL);
                                            break;
                                        }
                                    }
                                    else if (outer.fExternalSubsetSource != null) {
                                        outer.fIsEntityDeclaredVC = !outer.fStandalone;
                                        if (readExternalSubset) {
                                            // This handles the case of a DOCTYPE that only had an internal subset.
                                            outer.fDTDScanner.SetInputSource(outer.fExternalSubsetSource);
                                            outer.fExternalSubsetSource = null;
                                            outer.SetScannerState(SCANNER_STATE_DTD_EXTERNAL_DECLS);
                                            break;
                                        }
                                    }
                                    // This document only has an internal subset. If it contains parameter entity
                                    // references and standalone="no" then [Entity Declared] is a validity constraint.
                                    else {
                                        outer.fIsEntityDeclaredVC = outer.fEntityManager.HasPEReferences() && !outer.fStandalone;
                                    }

                                    // break out of this dispatcher.
                                    outer.SetScannerState(SCANNER_STATE_PROLOG);
                                    outer.SetDispatcher(outer.fPrologDispatcher);
                                    outer.fEntityManager.SetEntityHandler(outer);
                                    return true;
                                }
                                break;
                            }
                            case SCANNER_STATE_DTD_EXTERNAL: {
                                outer.fDTDDescription.SetValues(outer.fDoctypePublicId, outer.fDoctypeSystemId, null, null);
                                outer.fDTDDescription.RootName = outer.fDoctypeName;
                                XMLInputSource xmlInputSource =
                                    outer.fEntityManager.ResolveEntity(outer.fDTDDescription);
                                outer.fDTDScanner.SetInputSource(xmlInputSource);
                                outer.SetScannerState(SCANNER_STATE_DTD_EXTERNAL_DECLS);
                                again = true;
                                break;
                            }
                            case SCANNER_STATE_DTD_EXTERNAL_DECLS: {
                                // REVISIT: Should there be a feature for
                                //          the "complete" parameter?
                                bool completeDTD = true;
                                bool moreToScan = outer.fDTDScanner.ScanDTDExternalSubset(completeDTD);
                                if (!moreToScan) {
                                    outer.SetScannerState(SCANNER_STATE_PROLOG);
                                    outer.SetDispatcher(outer.fPrologDispatcher);
                                    outer.fEntityManager.SetEntityHandler(outer);
                                    return true;
                                }
                                break;
                            }
                            default: {
                                throw new XNIException("DTDDispatcher#dispatch: scanner state="+outer.fScannerState+" ("+outer.GetScannerStateName(outer.fScannerState)+')');
                            }
                        }
                    } while (complete || again);
                }
                // encoding errors
                catch (MalformedByteSequenceException e) {
                    outer.fErrorReporter.ReportError(e.Domain, e.Key,
                        e.Arguments, XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                catch (CharConversionException e) {
                    outer.fErrorReporter.ReportError(
                            XMLMessageFormatter.XML_DOMAIN,
                            "CharConversionFailure",
                            null,
                            XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                // premature end of file
                catch (EndOfStreamException) {
                    outer.ReportFatalError("PrematureEOF", null);
                    return false;
                    //throw e;
                }

                // cleanup
                finally {
                    outer.fEntityManager.SetEntityHandler(outer);
                }

                return true;
            }

            // dispatch(boolean):boolean
        }

        // class DTDDispatcher
        /// <summary>Dispatcher to handle content scanning.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class ContentDispatcher : FragmentContentDispatcher
        {
            private readonly XMLDocumentScannerImpl outer;

            protected internal ContentDispatcher(XMLDocumentScannerImpl outer) : base(outer)
            {
                this.outer = outer;
            }

            //
            // Protected methods
            //
            
            // hooks
            
            // NOTE: These hook methods are added so that the full document
            //       scanner can share the majority of code with this class.
            /// <summary>
            /// Scan for DOCTYPE hook. This method is a hook for subclasses
            /// to add code to handle scanning for the "DOCTYPE" string
            /// after the string "&lt;!" has been scanned.
            /// </summary>
            /// <returns>true if the "DOCTYPE" was scanned; false if "DOCTYPE" was not scanned</returns>
            protected internal override bool ScanForDoctypeHook()
            {

                if (outer.fEntityScanner.SkipString("DOCTYPE")) {
                    outer.SetScannerState(SCANNER_STATE_DOCTYPE);
                    return true;
                }
                return false;
            }

            // scanForDoctypeHook():boolean
            /// <summary>
            /// Element depth iz zero. This methos is a hook for subclasses
            /// to add code to handle when the element depth hits zero. When
            /// scanning a document fragment, an element depth of zero is
            /// normal. However, when scanning a full XML document, the
            /// scanner must handle the trailing miscellanous section of
            /// the document after the end of the document's root element.
            /// </summary>
            /// <returns>
            /// True if the caller should stop and return true which
            ///          allows the scanner to switch to a new scanning
            ///          dispatcher. A return value of false indicates that
            ///          the content dispatcher should continue as normal.
            /// </returns>
            protected internal override bool ElementDepthIsZeroHook()
            {

                outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                outer.SetDispatcher(outer.fTrailingMiscDispatcher);
                return true;
            }

            // elementDepthIsZeroHook():boolean
            /// <summary>
            /// Scan for root element hook. This method is a hook for
            /// subclasses to add code that handles scanning for the root
            /// element. When scanning a document fragment, there is no
            /// "root" element. However, when scanning a full XML document,
            /// the scanner must handle the root element specially.
            /// </summary>
            /// <returns>
            /// True if the caller should stop and return true which
            ///          allows the scanner to switch to a new scanning
            ///          dispatcher. A return value of false indicates that
            ///          the content dispatcher should continue as normal.
            /// </returns>
            protected internal override bool ScanRootElementHook()
            {

                if (outer.fExternalSubsetResolver != null && !outer.fSeenDoctypeDecl
                    && !outer.fDisallowDoctype && (outer.fValidation || outer.fLoadExternalDTD)) {
                    outer.ScanStartElementName();
                    ResolveExternalSubsetAndRead();
                    if (outer.ScanStartElementAfterName()) {
                        outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                        outer.SetDispatcher(outer.fTrailingMiscDispatcher);
                        return true;
                    }
                }
                else if (outer.ScanStartElement()) {
                    outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                    outer.SetDispatcher(outer.fTrailingMiscDispatcher);
                    return true;
                }
                return false;
            }

            // scanRootElementHook():boolean
            /// <summary>
            /// End of file hook. This method is a hook for subclasses to
            /// add code that handles the end of file. The end of file in
            /// a document fragment is OK if the markup depth is zero.
            /// However, when scanning a full XML document, an end of file
            /// is always premature.
            /// </summary>
            protected internal override void EndOfFileHook(EndOfStreamException e)
            {

                outer.ReportFatalError("PrematureEOF", null);
                // in case continue-after-fatal-error set, should not do this...
                //throw e;
            }

            // endOfFileHook()
            /// <summary>
            /// Attempt to locate an external subset for a document that does not otherwise
            /// have one. If an external subset is located, then it is scanned.
            /// </summary>
            protected internal virtual void ResolveExternalSubsetAndRead()
            {

                outer.fDTDDescription.SetValues(null, null, outer.fEntityManager.CurrentResourceIdentifier.ExpandedSystemId, null);
                outer.fDTDDescription.RootName = outer.fElementQName.rawname;
                XMLInputSource src = outer.fExternalSubsetResolver.GetExternalSubset(outer.fDTDDescription);

                if (src != null) {
                    outer.fDoctypeName = outer.fElementQName.rawname;
                    outer.fDoctypePublicId = src.PublicId;
                    outer.fDoctypeSystemId = src.SystemId;
                    // call document handler
                    if (outer.fDocumentHandler != null) {
                        // This inserts a doctypeDecl event into the stream though no
                        // DOCTYPE existed in the instance document.
                        outer.fDocumentHandler.DoctypeDecl(outer.fDoctypeName, outer.fDoctypePublicId, outer.fDoctypeSystemId, null);
                    }
                    try {
                        if (outer.fValidationManager == null || !outer.fValidationManager.IsCachedDTD) {
                            outer.fDTDScanner.SetInputSource(src);
                            while (outer.fDTDScanner.ScanDTDExternalSubset(true));
                        }
                        else {
                            // This sends startDTD and endDTD calls down the pipeline.
                            outer.fDTDScanner.SetInputSource(null);
                        }
                    }
                    finally {
                        outer.fEntityManager.SetEntityHandler(outer);
                    }
                }
            }

            // resolveExternalSubsetAndRead()
        }

        // class ContentDispatcher
        /// <summary>Dispatcher to handle trailing miscellaneous section scanning.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class TrailingMiscDispatcher : Dispatcher
        {
            private readonly XMLDocumentScannerImpl outer;

            internal TrailingMiscDispatcher(XMLDocumentScannerImpl outer)
            {
                this.outer = outer;
            }

            //
            // Dispatcher methods
            //
            /// <summary>Dispatch an XML "event".</summary>
            /// <param name="complete">
            /// True if this dispatcher is intended to scan
            ///                 and dispatch as much as possible.
            /// </param>
            /// <returns>
            /// True if there is more to dispatch either from this
            ///          or a another dispatcher.
            /// </returns>
            /// <exception cref="IOException">Thrown on i/o error.</exception>
            /// <exception cref="XNIException">Thrown on parse error.</exception>
            public bool Dispatch(bool complete)
            {

                try {
                    bool again;
                    do {
                        again = false;
                        switch (outer.fScannerState) {
                            case SCANNER_STATE_TRAILING_MISC: {
                                outer.fEntityScanner.SkipSpaces();
                                if (outer.fEntityScanner.SkipChar('<')) {
                                    outer.SetScannerState(SCANNER_STATE_START_OF_MARKUP);
                                    again = true;
                                }
                                else {
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                    again = true;
                                }
                                break;
                            }
                            case SCANNER_STATE_START_OF_MARKUP: {
                                outer.fMarkupDepth++;
                                if (outer.fEntityScanner.SkipChar('?')) {
                                    outer.SetScannerState(SCANNER_STATE_PI);
                                    again = true;
                                }
                                else if (outer.fEntityScanner.SkipChar('!')) {
                                    outer.SetScannerState(SCANNER_STATE_COMMENT);
                                    again = true;
                                }
                                else if (outer.fEntityScanner.SkipChar('/')) {
                                    outer.ReportFatalError("MarkupNotRecognizedInMisc",
                                                     null);
                                    again = true;
                                }
                                else if (outer.IsValidNameStartChar(outer.fEntityScanner.PeekChar())) {
                                    outer.ReportFatalError("MarkupNotRecognizedInMisc",
                                                     null);
                                    outer.ScanStartElement();
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                }
                                else if (outer.IsValidNameStartHighSurrogate(outer.fEntityScanner.PeekChar())) {
                                    outer.ReportFatalError("MarkupNotRecognizedInMisc",
                                                     null);
                                    outer.ScanStartElement();
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                }
                                else {
                                    outer.ReportFatalError("MarkupNotRecognizedInMisc",
                                                     null);
                                }
                                break;
                            }
                            case SCANNER_STATE_PI: {
                                outer.ScanPI();
                                outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                                break;
                            }
                            case SCANNER_STATE_COMMENT: {
                                if (!outer.fEntityScanner.SkipString("--")) {
                                    outer.ReportFatalError("InvalidCommentStart", null);
                                }
                                outer.ScanComment();
                                outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                                break;
                            }
                            case SCANNER_STATE_CONTENT: {
                                int ch = outer.fEntityScanner.PeekChar();
                                if (ch == -1) {
                                    outer.SetScannerState(SCANNER_STATE_TERMINATED);
                                    return false;
                                }
                                outer.ReportFatalError("ContentIllegalInTrailingMisc",
                                                 null);
                                outer.fEntityScanner.ScanChar();
                                outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                                break;
                            }
                            case SCANNER_STATE_REFERENCE: {
                                outer.ReportFatalError("ReferenceIllegalInTrailingMisc",
                                                 null);
                                outer.SetScannerState(SCANNER_STATE_TRAILING_MISC);
                                break;
                            }
                            case SCANNER_STATE_TERMINATED: {
                                return false;
                            }
                        }
                    } while (complete || again);
                }
                // encoding errors
                catch (MalformedByteSequenceException e) {
                    outer.fErrorReporter.ReportError(e.Domain, e.Key,
                        e.Arguments, XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                catch (CharConversionException e) {
                    outer.fErrorReporter.ReportError(
                            XMLMessageFormatter.XML_DOMAIN,
                            "CharConversionFailure",
                            null,
                            XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                    return false;
                }
                catch (EndOfStreamException) {
                    // NOTE: This is the only place we're allowed to reach
                    //       the real end of the document stream. Unless the
                    //       end of file was reached prematurely.
                    if (outer.fMarkupDepth != 0) {
                        outer.ReportFatalError("PrematureEOF", null);
                        return false;
                        //throw e;
                    }

                    outer.SetScannerState(SCANNER_STATE_TERMINATED);
                    return false;
                }

                return true;
            }

            // dispatch(boolean):boolean
        }

        // class TrailingMiscDispatcher
    }
}
