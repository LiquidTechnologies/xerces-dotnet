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
// (org/apache/xerces/impl/XMLDTDScannerImpl.java, commit d1046958).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class is responsible for scanning the declarations found
    /// in the internal and external subsets of a DTD in an XML document.
    /// The scanner acts as the sources for the DTD information which is
    /// communicated to the DTD handlers.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li><c>http://xml.org/sax/features/validation</c></li>
    ///  <li><c>http://apache.org/xml/features/scanner/notify-char-refs</c></li>
    ///  <li><c>http://apache.org/xml/properties/internal/symbol-table</c></li>
    ///  <li><c>http://apache.org/xml/properties/internal/error-reporter</c></li>
    ///  <li><c>http://apache.org/xml/properties/internal/entity-manager</c></li>
    /// </ul>
    /// </summary>
    public class XMLDTDScannerImpl : XMLScanner, XMLDTDScanner, XMLComponent, XMLEntityHandler
    {
        //
        // Constants
        //
        
        // scanner states
        /// <summary>Scanner state: end of input.</summary>
        protected internal const int SCANNER_STATE_END_OF_INPUT = 0;

        /// <summary>Scanner state: text declaration.</summary>
        protected internal const int SCANNER_STATE_TEXT_DECL = 1;

        /// <summary>Scanner state: markup declaration.</summary>
        protected internal const int SCANNER_STATE_MARKUP_DECL = 2;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        VALIDATION,
        NOTIFY_CHAR_REFS,
    };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = {
        null,
        false,
    };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,
        ERROR_REPORTER,
        ENTITY_MANAGER,
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
        null,
        null,
    };

        // debugging
        /// <summary>Debug scanner state.</summary>
        private static readonly bool DEBUG_SCANNER_STATE = false;

        //
        // Data
        //
        
        // handlers
        /// <summary>DTD handler.</summary>
        protected internal XMLDTDHandler fDTDHandler;

        /// <summary>DTD content model handler.</summary>
        protected internal XMLDTDContentModelHandler fDTDContentModelHandler;

        // state
        /// <summary>Scanner state.</summary>
        protected internal int fScannerState;

        /// <summary>Standalone.</summary>
        protected internal bool fStandalone;

        /// <summary>Seen external DTD.</summary>
        protected internal bool fSeenExternalDTD;

        /// <summary>Seen a parameter entity reference.</summary>
        protected internal bool fSeenPEReferences;

        // private data
        /// <summary>Start DTD called.</summary>
        private bool fStartDTDCalled;

        /// <summary>
        /// Stack of content operators (either '|' or ',') in children
        /// content.
        /// </summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fContentStack;

        /// <summary>Size of content stack.</summary>
        private int fContentDepth;

        /// <summary>Parameter entity stack to check well-formedness.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fPEStack;

        /// <summary>Parameter entity stack to report start/end entity calls.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private bool[] fPEReport;

        /// <summary>Number of opened parameter entities.</summary>
        private int fPEDepth;

        /// <summary>Markup depth.</summary>
        private int fMarkUpDepth;

        /// <summary>Number of opened external entities.</summary>
        private int fExtEntityDepth;

        /// <summary>Number of opened include sections.</summary>
        private int fIncludeSectDepth;

        // temporary variables
        /// <summary>Array of 3 strings.</summary>
        private readonly string[] fStrings = new string[3];

        /// <summary>String.</summary>
        private readonly XMLString fString = new XMLString();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer2 = new XMLStringBuffer();

        /// <summary>Literal text.</summary>
        private readonly XMLString fLiteral = new XMLString();

        /// <summary>Literal text.</summary>
        private readonly XMLString fLiteral2 = new XMLString();

        /// <summary>Enumeration values.</summary>
        private string[] fEnumeration = new string[5];

        /// <summary>Enumeration values count.</summary>
        private int fEnumerationCount;

        /// <summary>Ignore conditional section buffer.</summary>
        private readonly XMLStringBuffer fIgnoreConditionalBuffer = new XMLStringBuffer(128);

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLDTDScannerImpl()
        {
            fContentStack = new int[5];
            fPEStack = new int[5];
            fPEReport = new bool[5];
        }

        // <init>()
        /// <summary>Constructor for he use of non-XMLComponentManagers.</summary>
        public XMLDTDScannerImpl(SymbolTable symbolTable, XMLErrorReporter errorReporter, XMLEntityManager entityManager)
        {
            fContentStack = new int[5];
            fPEStack = new int[5];
            fPEReport = new bool[5];
                    fSymbolTable = symbolTable;
                    fErrorReporter = errorReporter;
                    fEntityManager = entityManager;
                    entityManager.SetProperty(SYMBOL_TABLE, fSymbolTable);
        }

        //
        // XMLDTDScanner methods
        //
        /// <summary>Sets the input source.</summary>
        /// <param name="inputSource">The input source or null.</param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        public virtual void SetInputSource(XMLInputSource inputSource)
        {
            if (inputSource == null) {
                // no system id was available
                if (fDTDHandler != null) {
                    fDTDHandler.StartDTD(null, null);
                    fDTDHandler.EndDTD(null);
                }
                return;
            }
            fEntityManager.SetEntityHandler(this);
            fEntityManager.StartDTDEntity(inputSource);
        }

        // setInputSource(XMLInputSource)
        /// <summary>Scans the external subset of the document.</summary>
        /// <param name="complete">
        /// True if the scanner should scan the document
        ///                 completely, pushing all events to the registered
        ///                 document handler. A value of false indicates that
        ///                 that the scanner should only scan the next portion
        ///                 of the document and return. A scanner instance is
        ///                 permitted to completely scan a document if it does
        ///                 not support this "pull" scanning model.
        /// </param>
        /// <returns>True if there is more to scan, false otherwise.</returns>
        public virtual bool ScanDTDExternalSubset(bool complete)
        {

            fEntityManager.SetEntityHandler(this);
            if (fScannerState == SCANNER_STATE_TEXT_DECL) {
                fSeenExternalDTD = true;
                bool textDecl = ScanTextDecl();
                if (fScannerState == SCANNER_STATE_END_OF_INPUT) {
                    return false;
                }
                else {
                    // next state is markup decls regardless of whether there
                    // is a TextDecl or not
                    SetScannerState(SCANNER_STATE_MARKUP_DECL);
                    if (textDecl && !complete) {
                        return true;
                    }
                }
            }
            // keep dispatching "events"
            do {
                if (!ScanDecls(complete)) {
                    return false;
                }
            } while (complete);

            // return that there is more to scan
            return true;
        }

        // scanDTDExternalSubset(boolean):boolean
        /// <summary>Scans the internal subset of the document.</summary>
        /// <param name="complete">
        /// True if the scanner should scan the document
        ///                 completely, pushing all events to the registered
        ///                 document handler. A value of false indicates that
        ///                 that the scanner should only scan the next portion
        ///                 of the document and return. A scanner instance is
        ///                 permitted to completely scan a document if it does
        ///                 not support this "pull" scanning model.
        /// </param>
        /// <param name="standalone">
        /// True if the document was specified as standalone.
        ///                   This value is important for verifying certain
        ///                   well-formedness constraints.
        /// </param>
        /// <param name="hasExternalSubset">
        /// True if the document has an external DTD.
        ///                          This allows the scanner to properly notify
        ///                          the handler of the end of the DTD in the
        ///                          absence of an external subset.
        /// </param>
        /// <returns>True if there is more to scan, false otherwise.</returns>
        public virtual bool ScanDTDInternalSubset(bool complete, bool standalone, bool hasExternalSubset)
        {
            // reset entity scanner
            fEntityScanner = fEntityManager.EntityScanner;
            fEntityManager.SetEntityHandler(this);
            fStandalone = standalone;
            if (fScannerState == SCANNER_STATE_TEXT_DECL) {
                // call handler
                if (fDTDHandler != null) {
                    fDTDHandler.StartDTD(fEntityScanner, null);
                    fStartDTDCalled = true;
                }
                // set starting state for internal subset
                SetScannerState(SCANNER_STATE_MARKUP_DECL);
            }
            // keep dispatching "events"
            do {
                if (!ScanDecls(complete)) {
                    // call handler
                    if (fDTDHandler != null && hasExternalSubset == false) {
                        fDTDHandler.EndDTD(null);
                    }
                    // we're done, set starting state for external subset
                    SetScannerState(SCANNER_STATE_TEXT_DECL);
                    return false;
                }
            } while (complete);

            // return that there is more to scan
            return true;
        }

        // scanDTDInternalSubset(boolean,boolean,boolean):boolean
        
        //
        // XMLComponent methods
        //
        /// <summary>reset</summary>
        /// <param name="componentManager"></param>
        public override void Reset(XMLComponentManager componentManager)
        {

            base.Reset(componentManager);
            Init();
        }

        // reset(XMLComponentManager)
        
        // this is made for something like XMLDTDLoader--XMLComponentManager-free operation...
        // PORT: Java widens the overridden member to public; C# keeps the base access.
        protected internal override void Reset()
        {
            base.Reset();
            Init();
        }

        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public override string[] RecognizedFeatures
        {
            get
            {
                return (string[])(RECOGNIZED_FEATURES.Clone());
            }
        }

        // getRecognizedFeatures():String[]
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this component. This method may return null if no properties
        /// are recognized by this component.
        /// </summary>
        public override string[] RecognizedProperties
        {
            get
            {
                return (string[])(RECOGNIZED_PROPERTIES.Clone());
            }
        }

        // getRecognizedProperties():String[]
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
            return null;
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
            return null;
        }

        // setDTDHandler(XMLDTDHandler)
        /// <summary>getDTDHandler</summary>
        /// <returns>the XMLDTDHandler</returns>
        public virtual XMLDTDHandler DTDHandler
        {
            get
            {
                return fDTDHandler;
            }
            // <summary>setDTDHandler</summary>
            // <param name="dtdHandler"></param>
            set
            {
                fDTDHandler = value;
            }
        }

        // setDTDContentModelHandler
        /// <summary>getDTDContentModelHandler</summary>
        /// <returns>XMLDTDContentModelHandler</returns>
        public virtual XMLDTDContentModelHandler DTDContentModelHandler
        {
            get
            {
                return fDTDContentModelHandler ;
            }
            // <summary>setDTDContentModelHandler</summary>
            // <param name="dtdContentModelHandler"></param>
            set
            {
                fDTDContentModelHandler = value;
            }
        }

        // setDTDContentModelHandler
        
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
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            base.StartEntity(name, identifier, encoding, augs);

            bool dtdEntity = name.Equals("[dtd]", StringComparison.Ordinal);
            if (dtdEntity) {
                // call handler
                if (fDTDHandler != null && !fStartDTDCalled ) {
                    fDTDHandler.StartDTD(fEntityScanner, null);
                }
                if (fDTDHandler != null) {
                    fDTDHandler.StartExternalSubset(identifier,null);
                }
                fEntityManager.StartExternalSubset();
                fExtEntityDepth++;
            }
            else if (name[0] == '%') {
                PushPEStack(fMarkUpDepth, fReportEntity);
                if (fEntityScanner.IsExternal) {
                    fExtEntityDepth++;
                }
            }

            // call handler
            if (fDTDHandler != null && !dtdEntity && fReportEntity) {
                fDTDHandler.StartParameterEntity(name, identifier, encoding, augs);
            }
        }

        // startEntity(String,XMLResourceIdentifier,String)
        /// <summary>
        /// This method notifies the end of an entity. The DTD has the pseudo-name
        /// of "[dtd]" parameter entity names start with '%'; and general entities
        /// are just specified by their name.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EndEntity(string name, Augmentations augs)
        {

            base.EndEntity(name, augs);

            // if there is no data after the doctype
            //
            if (fScannerState == SCANNER_STATE_END_OF_INPUT)
                return;

            // Handle end of PE
            bool reportEntity = fReportEntity;
            if (name.StartsWith("%", StringComparison.Ordinal)) {
                reportEntity = PeekReportEntity();
                // check well-formedness of the enity
                int startMarkUpDepth = PopPEStack();
                // throw fatalError if this entity was incomplete and
                // was a freestanding decl
                if(startMarkUpDepth == 0 &&
                        startMarkUpDepth < fMarkUpDepth) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                       "ILL_FORMED_PARAMETER_ENTITY_WHEN_USED_IN_DECL",
                                       new object[]{ fEntityManager.fCurrentEntity.name},
                                       XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }
                if (startMarkUpDepth != fMarkUpDepth) {
                    reportEntity = false;
                    if (fValidation) {
                    // Proper nesting of parameter entities is a Validity Constraint
                    // and must not be enforced when validation is off
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "ImproperDeclarationNesting",
                                               new object[]{ name },
                                               XMLErrorReporter.SEVERITY_ERROR);
                    }
                }
                if (fEntityScanner.IsExternal) {
                    fExtEntityDepth--;
                }
                // call handler
                if (fDTDHandler != null && reportEntity) {
                    fDTDHandler.EndParameterEntity(name, augs);
                }
            }
            // end DTD
            else if (name.Equals("[dtd]", StringComparison.Ordinal)) {
                if (fIncludeSectDepth != 0) {
                    ReportFatalError("IncludeSectUnterminated", null);
                }
                fScannerState = SCANNER_STATE_END_OF_INPUT;
                // call handler
                fEntityManager.EndExternalSubset();
                if (fDTDHandler != null) {
                    fDTDHandler.EndExternalSubset(null);
                    fDTDHandler.EndDTD(null);
                }
                fExtEntityDepth--;
            }
        }

        // endEntity(String)
        
        // helper methods
        /// <summary>Sets the scanner state.</summary>
        /// <param name="state">The new scanner state.</param>
        protected internal void SetScannerState(int state)
        {

            fScannerState = state;
            if (DEBUG_SCANNER_STATE) {
                Console.Out.Write("### setScannerState: ");
                Console.Out.Write(GetScannerStateName(state));
                Console.Out.WriteLine();
            }
        }

        // setScannerState(int)
        
        //
        // Private methods
        //
        /// <summary>Returns the scanner state name.</summary>
        private static string GetScannerStateName(int state)
        {

            if (DEBUG_SCANNER_STATE) {
                switch (state) {
                    case SCANNER_STATE_END_OF_INPUT: return "SCANNER_STATE_END_OF_INPUT";
                    case SCANNER_STATE_TEXT_DECL: return "SCANNER_STATE_TEXT_DECL";
                    case SCANNER_STATE_MARKUP_DECL: return "SCANNER_STATE_MARKUP_DECL";
                }
            }

            return "??? ("+state+')';
        }

        // getScannerStateName(int):String
        protected internal bool ScanningInternalSubset()
        {
            return fExtEntityDepth == 0;
        }

        /// <summary>start a parameter entity dealing with the textdecl if there is any</summary>
        /// <param name="name">The name of the parameter entity to start (without the '%')</param>
        /// <param name="literal">Whether this is happening within a literal</param>
        /// <returns>The name of the parameter entity (with the '%')</returns>
        protected internal virtual string StartPE(string name, bool literal)
        {
            int depth = fPEDepth;
            string pName = "%"+name;
            if (!fSeenPEReferences) {
                fSeenPEReferences = true;
                fEntityManager.NotifyHasPEReferences();
            }
            if (fValidation && !fEntityManager.IsDeclaredEntity(pName)) {
                fErrorReporter.ReportError( XMLMessageFormatter.XML_DOMAIN,"EntityNotDeclared",
                                            new object[]{name}, XMLErrorReporter.SEVERITY_ERROR);
            }
            fEntityManager.StartEntity(fSymbolTable.AddSymbol(pName),
                                       literal);
            // if we actually got a new entity and it's external
            // parse text decl if there is any
            if (depth != fPEDepth && fEntityScanner.IsExternal) {
                ScanTextDecl();
            }
            return pName;
        }

        /// <summary>Dispatch an XML "event".</summary>
        /// <returns>true if a TextDecl was scanned.</returns>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        /// <exception cref="XNIException">Thrown on parse error.</exception>
        protected internal bool ScanTextDecl()
        {

            // scan XMLDecl
            bool textDecl = false;
            if (fEntityScanner.SkipString("<?xml")) {
                fMarkUpDepth++;
                // NOTE: special case where document starts with a PI
                //       whose name starts with "xml" (e.g. "xmlfoo")
                if (IsValidNameChar(fEntityScanner.PeekChar())) {
                    fStringBuffer.Clear();
                    fStringBuffer.Append("xml");
                    if (fNamespaces) {
                        while (IsValidNCName(fEntityScanner.PeekChar())) {
                            fStringBuffer.Append((char)fEntityScanner.ScanChar());
                        }
                    }
                    else {
                        while (IsValidNameChar(fEntityScanner.PeekChar())) {
                            fStringBuffer.Append((char)fEntityScanner.ScanChar());
                        }
                    }
                    string target =
                        fSymbolTable.AddSymbol(fStringBuffer.ch,
                                               fStringBuffer.offset,
                                               fStringBuffer.length);
                    ScanPIData(target, fString);
                }

                // standard Text declaration
                else {
                    // pseudo-attribute values
                    string version = null;
                    string encoding = null;

                    ScanXMLDeclOrTextDecl(true, fStrings);
                    textDecl = true;
                    fMarkUpDepth--;

                    version = fStrings[0];
                    encoding = fStrings[1];

                    fEntityScanner.XMLVersion = version;
                    if (!fEntityScanner.fCurrentEntity.IsEncodingExternallySpecified) {
                        fEntityScanner.Encoding = encoding;
                    }

                    // call handler
                    if (fDTDHandler != null) {
                        fDTDHandler.TextDecl(version, encoding, null);
                    }
                }
            }
            fEntityManager.fCurrentEntity.mayReadChunks = true;

            return textDecl;
        }

        // scanTextDecl(boolean):boolean
        /// <summary>
        /// Scans a processing data. This is needed to handle the situation
        /// where a document starts with a processing instruction whose
        /// target name <em>starts with</em> "xml". (e.g. xmlfoo)
        /// </summary>
        /// <param name="target">The PI target</param>
        /// <param name="data">The string to fill in with the data</param>
        protected internal sealed override void ScanPIData(string target, XMLString data)
        {

            base.ScanPIData(target, data);
            fMarkUpDepth--;

            // call handler
            if (fDTDHandler != null) {
                fDTDHandler.ProcessingInstruction(target, data, null);
            }
        }

        // scanPIData(String)
        /// <summary>
        /// Scans a comment.
        /// <pre>
        /// [15] Comment ::= '&lt;!--' ((Char - '-') | ('-' (Char - '-')))* '-->'
        /// </pre>
        /// <strong>Note:</strong> Called after scanning past '&lt;!--'
        /// </summary>
        protected internal void ScanComment()
        {

            fReportEntity = false;
            ScanComment(fStringBuffer);
            fMarkUpDepth--;

            // call handler
            if (fDTDHandler != null) {
                fDTDHandler.Comment(fStringBuffer, null);
            }
            fReportEntity = true;
        }

        // scanComment()
        /// <summary>
        /// Scans an element declaration.
        /// <pre>
        /// [45]    elementdecl    ::=    '&lt;!ELEMENT' S Name S contentspec S? '>'
        /// [46]    contentspec    ::=    'EMPTY' | 'ANY' | Mixed | children
        /// </pre>
        /// <strong>Note:</strong> Called after scanning past '&lt;!ELEMENT'
        /// </summary>
        protected internal void ScanElementDecl()
        {

            // spaces
            fReportEntity = false;
            if (!SkipSeparator(true, !ScanningInternalSubset())) {
                ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_ELEMENT_TYPE_IN_ELEMENTDECL",
                                 null);
            }

            // element name
            string name = fEntityScanner.ScanName();
            if (name == null) {
                ReportFatalError("MSG_ELEMENT_TYPE_REQUIRED_IN_ELEMENTDECL",
                                 null);
            }

            // spaces
            if (!SkipSeparator(true, !ScanningInternalSubset())) {
                ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_CONTENTSPEC_IN_ELEMENTDECL",
                                 new object[]{name});
            }

            // content model
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.StartContentModel(name, null);
            }
            string contentModel = null;
            fReportEntity = true;
            if (fEntityScanner.SkipString("EMPTY")) {
                contentModel = "EMPTY";
                // call handler
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.Empty(null);
                }
            }
            else if (fEntityScanner.SkipString("ANY")) {
                contentModel = "ANY";
                // call handler
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.Any(null);
                }
            }
            else {
                if (!fEntityScanner.SkipChar('(')) {
                    ReportFatalError("MSG_OPEN_PAREN_OR_ELEMENT_TYPE_REQUIRED_IN_CHILDREN",
                                     new object[]{name});
                }
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.StartGroup(null);
                }
                fStringBuffer.Clear();
                fStringBuffer.Append('(');
                fMarkUpDepth++;
                SkipSeparator(false, !ScanningInternalSubset());

                // Mixed content model
                if (fEntityScanner.SkipString("#PCDATA")) {
                    ScanMixed(name);
                }
                else {              // children content
                    ScanChildren(name);
                }
                contentModel = fStringBuffer.ToString();
            }

            // call handler
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.EndContentModel(null);
            }

            fReportEntity = false;
            SkipSeparator(false, !ScanningInternalSubset());
            // end
            if (!fEntityScanner.SkipChar('>')) {
                ReportFatalError("ElementDeclUnterminated", new object[]{name});
            }
            fReportEntity = true;
            fMarkUpDepth--;

            // call handler
            if (fDTDHandler != null) {
                fDTDHandler.ElementDecl(name, contentModel, null);
            }
        }

        // scanElementDecl()
        /// <summary>
        /// scan Mixed content model
        /// This assumes the content model has been parsed up to #PCDATA and
        /// can simply append to fStringBuffer.
        /// <pre>
        /// [51]    Mixed    ::=    '(' S? '#PCDATA' (S? '|' S? Name)* S? ')*'
        ///                       | '(' S? '#PCDATA' S? ')'
        /// </pre>
        /// </summary>
        /// <param name="elName">
        /// The element type name this declaration is about.
        ///
        /// <strong>Note:</strong> Called after scanning past '(#PCDATA'.
        /// </param>
        private void ScanMixed(string elName)
        {

            string childName = null;

            fStringBuffer.Append("#PCDATA");
            // call handler
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.Pcdata(null);
            }
            SkipSeparator(false, !ScanningInternalSubset());
            while (fEntityScanner.SkipChar('|')) {
                fStringBuffer.Append('|');
                // call handler
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.Separator(XMLDTDContentModelHandlerConstants.SEPARATOR_CHOICE,
                                                      null);
                }
                SkipSeparator(false, !ScanningInternalSubset());

                childName = fEntityScanner.ScanName();
                if (childName == null) {
                    ReportFatalError("MSG_ELEMENT_TYPE_REQUIRED_IN_MIXED_CONTENT",
                                     new object[]{elName});
                }
                fStringBuffer.Append(childName);
                // call handler
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.Element(childName, null);
                }
                SkipSeparator(false, !ScanningInternalSubset());
            }
            // The following check must be done in a single call (as opposed to one
            // for ')' and then one for '*') to guarantee that callbacks are
            // properly nested. We do not want to trigger endEntity too early in
            // case we cross the boundary of an entity between the two characters.
            if (fEntityScanner.SkipString(")*")) {
                fStringBuffer.Append(")*");
                // call handler
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.EndGroup(null);
                    fDTDContentModelHandler.Occurrence(XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE,
                                                       null);
                }
            }
            else if (childName != null) {
                ReportFatalError("MixedContentUnterminated",
                                 new object[]{elName});
            }
            else if (fEntityScanner.SkipChar(')')){
                fStringBuffer.Append(')');
                // call handler
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.EndGroup(null);
                }
            }
            else {
                ReportFatalError("MSG_CLOSE_PAREN_REQUIRED_IN_CHILDREN",
                                 new object[]{elName});
            }
            fMarkUpDepth--;
            // we are done
        }

        /// <summary>
        /// scan children content model
        /// This assumes it can simply append to fStringBuffer.
        /// <pre>
        /// [47]    children  ::=    (choice | seq) ('?' | '*' | '+')?
        /// [48]    cp        ::=    (Name | choice | seq) ('?' | '*' | '+')?
        /// [49]    choice    ::=    '(' S? cp ( S? '|' S? cp )+ S? ')'
        /// [50]    seq       ::=    '(' S? cp ( S? ',' S? cp )* S? ')'
        /// </pre>
        /// </summary>
        /// <param name="elName">
        /// The element type name this declaration is about.
        ///
        /// <strong>Note:</strong> Called after scanning past the first open
        /// paranthesis.
        /// </param>
        private void ScanChildren(string elName)
        {

            fContentDepth = 0;
            PushContentStack(0);
            int currentOp = 0;
            int c;
            while (true) {
                if (fEntityScanner.SkipChar('(')) {
                    fMarkUpDepth++;
                    fStringBuffer.Append('(');
                    // call handler
                    if (fDTDContentModelHandler != null) {
                        fDTDContentModelHandler.StartGroup(null);
                    }
                    // push current op on stack and reset it
                    PushContentStack(currentOp);
                    currentOp = 0;
                    SkipSeparator(false, !ScanningInternalSubset());
                    continue;
                }
                SkipSeparator(false, !ScanningInternalSubset());
                string childName = fEntityScanner.ScanName();
                if (childName == null) {
                    ReportFatalError("MSG_OPEN_PAREN_OR_ELEMENT_TYPE_REQUIRED_IN_CHILDREN",
                                     new object[]{elName});
                    return;
                }
                // call handler
                if (fDTDContentModelHandler != null) {
                    fDTDContentModelHandler.Element(childName, null);
                }
                fStringBuffer.Append(childName);
                c = fEntityScanner.PeekChar();
                if (c == '?' || c == '*' || c == '+') {
                    // call handler
                    if (fDTDContentModelHandler != null) {
                        short oc;
                        if (c == '?') {
                            oc = XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_ONE;
                        }
                        else if (c == '*') {
                            oc = XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE;
                        }
                        else {
                            oc = XMLDTDContentModelHandlerConstants.OCCURS_ONE_OR_MORE;
                        }
                        fDTDContentModelHandler.Occurrence(oc, null);
                    }
                    fEntityScanner.ScanChar();
                    fStringBuffer.Append((char)c);
                }
                while (true) {
                    SkipSeparator(false, !ScanningInternalSubset());
                    c = fEntityScanner.PeekChar();
                    if (c == ',' && currentOp != '|') {
                        currentOp = c;
                        // call handler
                        if (fDTDContentModelHandler != null) {
                            fDTDContentModelHandler.Separator(XMLDTDContentModelHandlerConstants.SEPARATOR_SEQUENCE,
                                                              null);
                        }
                        fEntityScanner.ScanChar();
                        fStringBuffer.Append(',');
                        break;
                    }
                    else if (c == '|' && currentOp != ',') {
                        currentOp = c;
                        // call handler
                        if (fDTDContentModelHandler != null) {
                            fDTDContentModelHandler.Separator(XMLDTDContentModelHandlerConstants.SEPARATOR_CHOICE,
                                                              null);
                        }
                        fEntityScanner.ScanChar();
                        fStringBuffer.Append('|');
                        break;
                    }
                    else if (c != ')') {
                        ReportFatalError("MSG_CLOSE_PAREN_REQUIRED_IN_CHILDREN",
                                         new object[]{elName});
                    }
                    // call handler
                    if (fDTDContentModelHandler != null) {
                        fDTDContentModelHandler.EndGroup(null);
                    }
                    // restore previous op
                    currentOp = PopContentStack();
                    short oc;
                    // The following checks must be done in a single call (as
                    // opposed to one for ')' and then one for '?', '*', and '+')
                    // to guarantee that callbacks are properly nested. We do not
                    // want to trigger endEntity too early in case we cross the
                    // boundary of an entity between the two characters.
                    if (fEntityScanner.SkipString(")?")) {
                        fStringBuffer.Append(")?");
                        // call handler
                        if (fDTDContentModelHandler != null) {
                            oc = XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_ONE;
                            fDTDContentModelHandler.Occurrence(oc, null);
                        }
                    }
                    else if (fEntityScanner.SkipString(")+")) {
                        fStringBuffer.Append(")+");
                        // call handler
                        if (fDTDContentModelHandler != null) {
                            oc = XMLDTDContentModelHandlerConstants.OCCURS_ONE_OR_MORE;
                            fDTDContentModelHandler.Occurrence(oc, null);
                        }
                    }
                    else if (fEntityScanner.SkipString(")*")) {
                        fStringBuffer.Append(")*");
                        // call handler
                        if (fDTDContentModelHandler != null) {
                            oc = XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE;
                            fDTDContentModelHandler.Occurrence(oc, null);
                        }
                    }
                    else {
                        // no occurrence specified
                        fEntityScanner.ScanChar();
                        fStringBuffer.Append(')');
                    }
                    fMarkUpDepth--;
                    if (fContentDepth == 0) {
                        return;
                    }
                }
                SkipSeparator(false, !ScanningInternalSubset());
            }
        }

        /// <summary>
        /// Scans an attlist declaration.
        /// <pre>
        /// [52]  AttlistDecl    ::=   '&lt;!ATTLIST' S Name AttDef* S? '>'
        /// [53]  AttDef         ::=   S Name S AttType S DefaultDecl
        /// </pre>
        /// <strong>Note:</strong> Called after scanning past '&lt;!ATTLIST'
        /// </summary>
        protected internal void ScanAttlistDecl()
        {

            // spaces
            fReportEntity = false;
            if (!SkipSeparator(true, !ScanningInternalSubset())) {
                ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_ELEMENT_TYPE_IN_ATTLISTDECL",
                                 null);
            }

            // element name
            string elName = fEntityScanner.ScanName();
            if (elName == null) {
                ReportFatalError("MSG_ELEMENT_TYPE_REQUIRED_IN_ATTLISTDECL",
                                 null);
            }

            // call handler
            if (fDTDHandler != null) {
                fDTDHandler.StartAttlist(elName, null);
            }

            // spaces
            if (!SkipSeparator(true, !ScanningInternalSubset())) {
                // no space, is it the end yet?
                if (fEntityScanner.SkipChar('>')) {
                    // yes, stop here
                    // call handler
                    if (fDTDHandler != null) {
                        fDTDHandler.EndAttlist(null);
                    }
                    fMarkUpDepth--;
                    return;
                }
                else {
                    ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_ATTRIBUTE_NAME_IN_ATTDEF",
                                     new object[]{elName});
                }
            }

            // definitions
            while (!fEntityScanner.SkipChar('>')) {
                string name = fEntityScanner.ScanName();
                if (name == null) {
                    ReportFatalError("AttNameRequiredInAttDef",
                                     new object[]{elName});
                }
                // spaces
                if (!SkipSeparator(true, !ScanningInternalSubset())) {
                    ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_ATTTYPE_IN_ATTDEF",
                                     new object[]{elName, name});
                }
                // type
                string type = ScanAttType(elName, name);

                // spaces
                if (!SkipSeparator(true, !ScanningInternalSubset())) {
                    ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_DEFAULTDECL_IN_ATTDEF",
                                     new object[]{elName, name});
                }

                // default decl
                string defaultType = ScanAttDefaultDecl(elName, name,
                                                        type,
                                                        fLiteral, fLiteral2);
                // REVISIT: Should we do anything with the non-normalized
                //          default attribute value? -Ac
            // yes--according to bug 5073.  - neilg

                // call handler
                if (fDTDHandler != null) {
                    string[] enumeration = null;
                    if (fEnumerationCount != 0) {
                        enumeration = new string[fEnumerationCount];
                        Array.Copy(fEnumeration, 0, enumeration,
                                         0, fEnumerationCount);
                    }
                    // Determine whether the default value to be passed should be null.
                    // REVISIT: should probably check whether fLiteral.ch is null instead. LM.
                    if (defaultType!=null && (defaultType.Equals("#REQUIRED", StringComparison.Ordinal) ||
                                              defaultType.Equals("#IMPLIED", StringComparison.Ordinal))) {
                        fDTDHandler.AttributeDecl(elName, name, type, enumeration,
                                                  defaultType, null, null, null);
                    }
                    else {
                        fDTDHandler.AttributeDecl(elName, name, type, enumeration,
                                                  defaultType, fLiteral, fLiteral2, null);
                    }
                }
                SkipSeparator(false, !ScanningInternalSubset());
            }

            // call handler
            if (fDTDHandler != null) {
                fDTDHandler.EndAttlist(null);
            }
            fMarkUpDepth--;
            fReportEntity = true;
        }

        // scanAttlistDecl()
        /// <summary>
        /// Scans an attribute type definition.
        /// <pre>
        /// [54]  AttType        ::=   StringType | TokenizedType | EnumeratedType
        /// [55]  StringType     ::=   'CDATA'
        /// [56]  TokenizedType  ::=   'ID'
        ///                          | 'IDREF'
        ///                          | 'IDREFS'
        ///                          | 'ENTITY'
        ///                          | 'ENTITIES'
        ///                          | 'NMTOKEN'
        ///                          | 'NMTOKENS'
        /// [57]  EnumeratedType ::=    NotationType | Enumeration
        /// [58]  NotationType ::= 'NOTATION' S '(' S? Name (S? '|' S? Name)* S? ')'
        /// [59]  Enumeration    ::=    '(' S? Nmtoken (S? '|' S? Nmtoken)* S? ')'
        /// </pre>
        /// <strong>Note:</strong> Called after scanning past '&lt;!ATTLIST'
        /// </summary>
        /// <param name="elName">The element type name this declaration is about.</param>
        /// <param name="atName">The attribute name this declaration is about.</param>
        private string ScanAttType(string elName, string atName)
        {

                    string type = null;
                    fEnumerationCount = 0;
                    /*
                     * Watchout: the order here is important: when a string happens to
                     * be a substring of another string, the longer one needs to be
                     * looked for first!!
                     */
                    if (fEntityScanner.SkipString("CDATA")) {
                        type = "CDATA";
                    }
                    else if (fEntityScanner.SkipString("IDREFS")) {
                        type = "IDREFS";
                    }
                    else if (fEntityScanner.SkipString("IDREF")) {
                        type = "IDREF";
                    }
                    else if (fEntityScanner.SkipString("ID")) {
                        type = "ID";
                    }
                    else if (fEntityScanner.SkipString("ENTITY")) {
                        type = "ENTITY";
                    }
                    else if (fEntityScanner.SkipString("ENTITIES")) {
                        type = "ENTITIES";
                    }
                    else if (fEntityScanner.SkipString("NMTOKENS")) {
                        type = "NMTOKENS";
                    }
                    else if (fEntityScanner.SkipString("NMTOKEN")) {
                        type = "NMTOKEN";
                    }
                    else if (fEntityScanner.SkipString("NOTATION")) {
                        type = "NOTATION";
                        // spaces
                        if (!SkipSeparator(true, !ScanningInternalSubset())) {
                            ReportFatalError("MSG_SPACE_REQUIRED_AFTER_NOTATION_IN_NOTATIONTYPE",
                                             new object[]{elName, atName});
                        }
                        // open paren
                        int c = fEntityScanner.ScanChar();
                        if (c != '(') {
                            ReportFatalError("MSG_OPEN_PAREN_REQUIRED_IN_NOTATIONTYPE",
                                             new object[]{elName, atName});
                        }
                        fMarkUpDepth++;
                        do {
                            SkipSeparator(false, !ScanningInternalSubset());
                            string aName = fEntityScanner.ScanName();
                            if (aName == null) {
                                ReportFatalError("MSG_NAME_REQUIRED_IN_NOTATIONTYPE",
                                                 new object[]{elName, atName});
                                c = SkipInvalidEnumerationValue();
                                if (c == '|') {
                                    continue;
                                }
                                break;
                            }
                            EnsureEnumerationSize(fEnumerationCount + 1);
                            fEnumeration[fEnumerationCount++] = aName;
                            SkipSeparator(false, !ScanningInternalSubset());
                            c = fEntityScanner.ScanChar();
                        } while (c == '|');
                        if (c != ')') {
                            ReportFatalError("NotationTypeUnterminated",
                                             new object[]{elName, atName});
                        }
                        fMarkUpDepth--;
                    }
                    else {              // Enumeration
                        type = "ENUMERATION";
                        // open paren
                        int c = fEntityScanner.ScanChar();
                        if (c != '(') {
            //                       "OPEN_PAREN_REQUIRED_BEFORE_ENUMERATION_IN_ATTRDECL",
                            ReportFatalError("AttTypeRequiredInAttDef",
                                             new object[]{elName, atName});
                        }
                        fMarkUpDepth++;
                        do {
                            SkipSeparator(false, !ScanningInternalSubset());
                            string token = fEntityScanner.ScanNmtoken();
                            if (token == null) {
                                ReportFatalError("MSG_NMTOKEN_REQUIRED_IN_ENUMERATION",
                                                 new object[]{elName, atName});
                                c = SkipInvalidEnumerationValue();
                                if (c == '|') {
                                    continue;
                                }
                                break;
                            }
                            EnsureEnumerationSize(fEnumerationCount + 1);
                            fEnumeration[fEnumerationCount++] = token;
                            SkipSeparator(false, !ScanningInternalSubset());
                            c = fEntityScanner.ScanChar();
                        } while (c == '|');
                        if (c != ')') {
                            ReportFatalError("EnumerationUnterminated",
                                             new object[]{elName, atName});
                        }
                        fMarkUpDepth--;
                    }
                    return type;
        }

        // scanAttType():String
        /// <summary>
        /// Scans an attribute default declaration.
        /// <pre>
        /// [60] DefaultDecl ::= '#REQUIRED' | '#IMPLIED' | (('#FIXED' S)? AttValue)
        /// </pre>
        /// </summary>
        /// <param name="elName"></param>
        /// <param name="atName">The name of the attribute being scanned.</param>
        /// <param name="type"></param>
        /// <param name="defaultVal">The string to fill in with the default value.</param>
        /// <param name="nonNormalizedDefaultVal"></param>
        protected internal string ScanAttDefaultDecl(string elName, string atName, string type, XMLString defaultVal, XMLString nonNormalizedDefaultVal)
        {

            string defaultType = null;
            fString.Clear();
            defaultVal.Clear();
            if (fEntityScanner.SkipString("#REQUIRED")) {
                defaultType = "#REQUIRED";
            }
            else if (fEntityScanner.SkipString("#IMPLIED")) {
                defaultType = "#IMPLIED";
            }
            else {
                if (fEntityScanner.SkipString("#FIXED")) {
                    defaultType = "#FIXED";
                    // spaces
                    if (!SkipSeparator(true, !ScanningInternalSubset())) {
                        ReportFatalError("MSG_SPACE_REQUIRED_AFTER_FIXED_IN_DEFAULTDECL",
                                         new object[]{elName, atName});
                    }
                }
                // AttValue
                bool isVC = !fStandalone  &&  (fSeenExternalDTD || fSeenPEReferences);
                ScanAttributeValue(defaultVal, nonNormalizedDefaultVal, atName, isVC, elName);
            }
            return defaultType;
        }

        // ScanAttDefaultDecl
        /// <summary>
        /// Scans an entity declaration.
        /// <pre>
        /// [70]    EntityDecl  ::=    GEDecl | PEDecl
        /// [71]    GEDecl      ::=    '&lt;!ENTITY' S Name S EntityDef S? '>'
        /// [72]    PEDecl      ::=    '&lt;!ENTITY' S '%' S Name S PEDef S? '>'
        /// [73]    EntityDef   ::=    EntityValue | (ExternalID NDataDecl?)
        /// [74]    PEDef       ::=    EntityValue | ExternalID
        /// [75]    ExternalID  ::=    'SYSTEM' S SystemLiteral
        ///                          | 'PUBLIC' S PubidLiteral S SystemLiteral
        /// [76]    NDataDecl   ::=    S 'NDATA' S Name
        /// </pre>
        /// <strong>Note:</strong> Called after scanning past '&lt;!ENTITY'
        /// </summary>
        private void ScanEntityDecl()
        {

            bool isPEDecl = false;
            bool sawPERef = false;
            fReportEntity = false;
            if (fEntityScanner.SkipSpaces()) {
                if (!fEntityScanner.SkipChar('%')) {
                    isPEDecl = false; // <!ENTITY x "x">
                }
                else if (SkipSeparator(true, !ScanningInternalSubset())) {
                    // <!ENTITY % x "x">
                    isPEDecl = true;
                }
                else if (ScanningInternalSubset()) {
                    ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_ENTITY_NAME_IN_PEDECL",
                                     null);
                    isPEDecl = true;
                }
                else if (fEntityScanner.PeekChar() == '%') {
                    // <!ENTITY %%x; "x"> is legal
                    SkipSeparator(false, !ScanningInternalSubset());
                    isPEDecl = true;
                }
                else {
                    sawPERef = true;
                }
            }
            else if (ScanningInternalSubset() || !fEntityScanner.SkipChar('%')) {
                // <!ENTITY[^ ]...> or <!ENTITY[^ %]...>
                ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_ENTITY_NAME_IN_ENTITYDECL",
                                 null);
                isPEDecl = false;
            }
            else if (fEntityScanner.SkipSpaces()) {
                // <!ENTITY% ...>
                ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_PERCENT_IN_PEDECL",
                                 null);
                isPEDecl = false;
            }
            else {
                sawPERef = true;
            }
            if (sawPERef) {
                while (true) {
                    string peName = fEntityScanner.ScanName();
                    if (peName == null) {
                        ReportFatalError("NameRequiredInPEReference", null);
                    }
                    else if (!fEntityScanner.SkipChar(';')) {
                        ReportFatalError("SemicolonRequiredInPEReference",
                                         new object[]{peName});
                    }
                    else {
                        StartPE(peName, false);
                    }
                    fEntityScanner.SkipSpaces();
                    if (!fEntityScanner.SkipChar('%'))
                        break;
                    if (!isPEDecl) {
                        if (SkipSeparator(true, !ScanningInternalSubset())) {
                            isPEDecl = true;
                            break;
                        }
                        isPEDecl = fEntityScanner.SkipChar('%');
                    }
                }
            }

            // name
            string name = null;
            if(fNamespaces) {
                name = fEntityScanner.ScanNCName();
            } else {
                name = fEntityScanner.ScanName();
            }
            if (name == null) {
                ReportFatalError("MSG_ENTITY_NAME_REQUIRED_IN_ENTITYDECL", null);
            }
            // spaces
            if (!SkipSeparator(true, !ScanningInternalSubset())) {
                if(fNamespaces && fEntityScanner.PeekChar() == ':') {
                    fEntityScanner.ScanChar();
                    XMLStringBuffer colonName = new XMLStringBuffer(name);
                    colonName.Append(':');
                    string str = fEntityScanner.ScanName();
                    if (str != null)
                        colonName.Append(str);
                    ReportFatalError("ColonNotLegalWithNS", new object[] {colonName.ToString()});
                    if (!SkipSeparator(true, !ScanningInternalSubset())) {
                        ReportFatalError("MSG_SPACE_REQUIRED_AFTER_ENTITY_NAME_IN_ENTITYDECL",
                                 new object[]{name});
                    }
                } else {
                    ReportFatalError("MSG_SPACE_REQUIRED_AFTER_ENTITY_NAME_IN_ENTITYDECL",
                                 new object[]{name});
                }
            }

            // external id
            ScanExternalID(fStrings, false);
            string systemId = fStrings[0];
            string publicId = fStrings[1];

            string notation = null;
            // NDATA
            bool sawSpace = SkipSeparator(true, !ScanningInternalSubset());
            if (!isPEDecl && fEntityScanner.SkipString("NDATA")) {
                // check whether there was space before NDATA
                if (!sawSpace) {
                    ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_NDATA_IN_UNPARSED_ENTITYDECL",
                                     new object[]{name});
                }

                // spaces
                if (!SkipSeparator(true, !ScanningInternalSubset())) {
                    ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_NOTATION_NAME_IN_UNPARSED_ENTITYDECL",
                                     new object[]{name});
                }
                notation = fEntityScanner.ScanName();
                if (notation == null) {
                    ReportFatalError("MSG_NOTATION_NAME_REQUIRED_FOR_UNPARSED_ENTITYDECL",
                                     new object[]{name});
                }
            }

            // count of direct and indirect references to parameter entities in the value of the entity.
            int paramEntityRefs = 0;
            // internal entity
            if (systemId == null) {
                paramEntityRefs = ScanEntityValue(fLiteral, fLiteral2);
                // since we need it's value anyway, let's snag it so it doesn't get corrupted
                // if a new load takes place before we store the entity values
                fStringBuffer.Clear();
                fStringBuffer2.Clear();
                fStringBuffer.Append(fLiteral.ch, fLiteral.offset, fLiteral.length);
                fStringBuffer2.Append(fLiteral2.ch, fLiteral2.offset, fLiteral2.length);
            }

            // skip possible trailing space
            SkipSeparator(false, !ScanningInternalSubset());

            // end
            if (!fEntityScanner.SkipChar('>')) {
                ReportFatalError("EntityDeclUnterminated", new object[]{name});
            }
            fMarkUpDepth--;

            // register entity and make callback
            if (isPEDecl) {
                name = "%" + name;
            }
            if (systemId != null) {
                string baseSystemId = fEntityScanner.BaseSystemId;
                if (notation != null) {
                    fEntityManager.AddUnparsedEntity(name, publicId, systemId, baseSystemId, notation);
                }
                else {
                    fEntityManager.AddExternalEntity(name, publicId, systemId,
                                                     baseSystemId);
                }
                if (fDTDHandler != null) {
                    fResourceIdentifier.SetValues(publicId, systemId, baseSystemId, XMLEntityManager.ExpandSystemId(systemId, baseSystemId, false));
                    if (notation != null) {
                        fDTDHandler.UnparsedEntityDecl(name, fResourceIdentifier,
                                                       notation, null);
                    }
                    else {
                        fDTDHandler.ExternalEntityDecl(name, fResourceIdentifier, null);
                    }
                }
            }
            else {
                fEntityManager.AddInternalEntity(name, fStringBuffer.ToString(), paramEntityRefs);
                if (fDTDHandler != null) {
                    Augmentations augs = null;
                    if (paramEntityRefs != 0) {
                        augs = new AugmentationsImpl();
                        augs.PutItem(Constants.PARAMETER_ENTITY_REFERENCE_COUNT, JavaInteger.ValueOf(paramEntityRefs));
                    }
                    fDTDHandler.InternalEntityDecl(name, fStringBuffer, fStringBuffer2, augs);
                }
            }
            fReportEntity = true;
        }

        // scanEntityDecl()
        /// <summary>
        /// Scans an entity value.
        ///
        /// <strong>Note:</strong> This method uses fString, fStringBuffer (through
        /// the use of scanCharReferenceValue), and fStringBuffer2, anything in them
        /// at the time of calling is lost.
        /// </summary>
        /// <param name="value">The string to fill in with the value.</param>
        /// <param name="nonNormalizedValue">
        /// The string to fill in with the
        ///                           non-normalized value.
        /// </param>
        /// <returns>Count of direct and indirect references to parameter entities in the value of the entity.</returns>
        protected internal int ScanEntityValue(XMLString value, XMLString nonNormalizedValue)
        {
            int quote = fEntityScanner.ScanChar();
            if (quote != '\'' && quote != '"') {
                ReportFatalError("OpenQuoteMissingInDecl", null);
            }
            // store at which depth of entities we start
            int entityDepth = fEntityDepth;
            // count of direct and indirect references to parameter entities in the value of the entity.
            int paramEntityRefs = 0;

            XMLString literal = fString;
            XMLString literal2 = fString;
            if (fEntityScanner.ScanLiteral(quote, fString) != quote) {
                fStringBuffer.Clear();
                fStringBuffer2.Clear();
                do {
                    fStringBuffer.Append(fString);
                    fStringBuffer2.Append(fString);
                    if (fEntityScanner.SkipChar('&')) {
                        if (fEntityScanner.SkipChar('#')) {
                            fStringBuffer2.Append("&#");
                            ScanCharReferenceValue(fStringBuffer, fStringBuffer2);
                        }
                        else {
                            fStringBuffer.Append('&');
                            fStringBuffer2.Append('&');
                            string eName = fEntityScanner.ScanName();
                            if (eName == null) {
                                ReportFatalError("NameRequiredInReference",
                                                 null);
                            }
                            else {
                                fStringBuffer.Append(eName);
                                fStringBuffer2.Append(eName);
                            }
                            if (!fEntityScanner.SkipChar(';')) {
                                ReportFatalError("SemicolonRequiredInReference",
                                                 new object[]{eName});
                            }
                            else {
                                fStringBuffer.Append(';');
                                fStringBuffer2.Append(';');
                            }
                        }
                    }
                    else if (fEntityScanner.SkipChar('%')) {
                        while (true) {
                            fStringBuffer2.Append('%');
                            string peName = fEntityScanner.ScanName();
                            if (peName == null) {
                                ReportFatalError("NameRequiredInPEReference",
                                                 null);
                            }
                            else if (!fEntityScanner.SkipChar(';')) {
                                ReportFatalError("SemicolonRequiredInPEReference",
                                                 new object[]{peName});
                            }
                            else {
                                if (ScanningInternalSubset()) {
                                    ReportFatalError("PEReferenceWithinMarkup",
                                                     new object[]{peName});
                                }
                                fStringBuffer2.Append(peName);
                                fStringBuffer2.Append(';');
                            }
                            string pNameWithPct = StartPE(peName, true);
                            paramEntityRefs += (fEntityManager.GetParamEntityRefCount(pNameWithPct) + 1);
                            // REVISIT: [Q] Why do we skip spaces here? -Ac
                            // REVISIT: This will make returning the non-
                            //          normalized value harder. -Ac
                            fEntityScanner.SkipSpaces();
                            if (!fEntityScanner.SkipChar('%'))
                                break;
                        }
                    }
                    else {
                        int c = fEntityScanner.PeekChar();
                        if (XMLChar.IsHighSurrogate(c)) {
                            ScanSurrogates(fStringBuffer2);
                        }
                        else if (IsInvalidLiteral(c)) {
                            ReportFatalError("InvalidCharInLiteral",
                                             new object[]{JavaInteger.ToHexString(c)});
                            fEntityScanner.ScanChar();
                        }
                        // if it's not the delimiting quote or if it is but from a
                        // different entity than the one this literal started from,
                        // simply append the character to our buffer
                        else if (c != quote || entityDepth != fEntityDepth) {
                            fStringBuffer.Append((char)c);
                            fStringBuffer2.Append((char)c);
                            fEntityScanner.ScanChar();
                        }
                    }
                } while (fEntityScanner.ScanLiteral(quote, fString) != quote);
                fStringBuffer.Append(fString);
                fStringBuffer2.Append(fString);
                literal = fStringBuffer;
                literal2 = fStringBuffer2;
            }
            value.SetValues(literal);
            nonNormalizedValue.SetValues(literal2);
            if (!fEntityScanner.SkipChar(quote)) {
                ReportFatalError("CloseQuoteMissingInDecl", null);
            }
            return paramEntityRefs;
        }

        // scanEntityValue(XMLString,XMLString):int
        /// <summary>
        /// Scans a notation declaration
        /// <pre>
        /// [82] NotationDecl ::= '&lt;!NOTATION' S Name S (ExternalID|PublicID) S? '>'
        /// [83]  PublicID    ::= 'PUBLIC' S PubidLiteral
        /// </pre>
        /// <strong>Note:</strong> Called after scanning past '&lt;!NOTATION'
        /// </summary>
        private void ScanNotationDecl()
        {

             // spaces
             fReportEntity = false;
             if (!SkipSeparator(true, !ScanningInternalSubset())) {
                 ReportFatalError("MSG_SPACE_REQUIRED_BEFORE_NOTATION_NAME_IN_NOTATIONDECL",
                                  null);
             }

             // notation name
             string name = null;
             if(fNamespaces) {
                 name = fEntityScanner.ScanNCName();
             } else {
                 name = fEntityScanner.ScanName();
             }
             if (name == null) {
                 ReportFatalError("MSG_NOTATION_NAME_REQUIRED_IN_NOTATIONDECL",
                                  null);
             }

             // spaces
             if (!SkipSeparator(true, !ScanningInternalSubset())) {
                 // check for invalid ":"
                 if(fNamespaces && fEntityScanner.PeekChar() == ':') {
                     fEntityScanner.ScanChar();
                     XMLStringBuffer colonName = new XMLStringBuffer(name);
                     colonName.Append(':');
                     colonName.Append(fEntityScanner.ScanName());
                     ReportFatalError("ColonNotLegalWithNS", new object[] {colonName.ToString()});
                     SkipSeparator(true, !ScanningInternalSubset());
                 } else {
                     ReportFatalError("MSG_SPACE_REQUIRED_AFTER_NOTATION_NAME_IN_NOTATIONDECL",
                                     new object[]{name});
                 }
             }

             // external id
             ScanExternalID(fStrings, true);
             string systemId = fStrings[0];
             string publicId = fStrings[1];
             string baseSystemId = fEntityScanner.BaseSystemId;

             if (systemId == null && publicId == null) {
                 ReportFatalError("ExternalIDorPublicIDRequired",
                                  new object[]{name});
            }

             // skip possible trailing space
             SkipSeparator(false, !ScanningInternalSubset());

             // end
             if (!fEntityScanner.SkipChar('>')) {
                 ReportFatalError("NotationDeclUnterminated", new object[]{name});
             }
             fMarkUpDepth--;

             // call handler
             if (fDTDHandler != null) {
                 fResourceIdentifier.SetValues(publicId, systemId, baseSystemId, XMLEntityManager.ExpandSystemId(systemId, baseSystemId, false));
                 fDTDHandler.NotationDecl(name, fResourceIdentifier, null);
             }
             fReportEntity = true;
        }

        // scanNotationDecl()
        /// <summary>
        /// Scans a conditional section. If it's a section to ignore the whole
        /// section gets scanned through and this method only returns after the
        /// closing bracket has been found. When it's an include section though, it
        /// returns to let the main loop take care of scanning it. In that case the
        /// end of the section if handled by the main loop (scanDecls).
        /// <pre>
        /// [61] conditionalSect   ::= includeSect | ignoreSect
        /// [62] includeSect       ::= '&lt;![' S? 'INCLUDE' S? '[' extSubsetDecl ']]>'
        /// [63] ignoreSect   ::= '&lt;![' S? 'IGNORE' S? '[' ignoreSectContents* ']]>'
        /// [64] ignoreSectContents ::= Ignore ('&lt;![' ignoreSectContents ']]>' Ignore)*
        /// [65] Ignore            ::=    Char* - (Char* ('&lt;![' | ']]>') Char*)
        /// </pre>
        /// <strong>Note:</strong> Called after scanning past '&lt;!['
        /// </summary>
        private void ScanConditionalSect(int currPEDepth)
        {

            fReportEntity = false;
            SkipSeparator(false, !ScanningInternalSubset());

            if (fEntityScanner.SkipString("INCLUDE")) {
                SkipSeparator(false, !ScanningInternalSubset());
                if(currPEDepth != fPEDepth && fValidation) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "INVALID_PE_IN_CONDITIONAL",
                                               new object[]{ fEntityManager.fCurrentEntity.name},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }
                // call handler
                if (!fEntityScanner.SkipChar('[')) {
                    ReportFatalError("MSG_MARKUP_NOT_RECOGNIZED_IN_DTD", null);
                }

                if (fDTDHandler != null) {
                    fDTDHandler.StartConditional(XMLDTDHandlerConstants.CONDITIONAL_INCLUDE,
                                                 null);
                }
                fIncludeSectDepth++;
                // just stop there and go back to the main loop
                fReportEntity = true;
            }
            else if (fEntityScanner.SkipString("IGNORE")) {
                SkipSeparator(false, !ScanningInternalSubset());
                if(currPEDepth != fPEDepth && fValidation) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "INVALID_PE_IN_CONDITIONAL",
                                               new object[]{ fEntityManager.fCurrentEntity.name},
                                               XMLErrorReporter.SEVERITY_ERROR);
                }
                // call handler
                if (fDTDHandler != null) {
                    fDTDHandler.StartConditional(XMLDTDHandlerConstants.CONDITIONAL_IGNORE,
                                                 null);
                }
                if (!fEntityScanner.SkipChar('[')) {
                    ReportFatalError("MSG_MARKUP_NOT_RECOGNIZED_IN_DTD", null);
                }
                fReportEntity = true;
                int initialDepth = ++fIncludeSectDepth;
                if (fDTDHandler != null) {
                    fIgnoreConditionalBuffer.Clear();
                }
                while (true) {
                    if (fEntityScanner.SkipChar('<')) {
                        if (fDTDHandler != null) {
                            fIgnoreConditionalBuffer.Append('<');
                        }
                        //
                        // These tests are split so that we handle cases like
                        // '<<![' and '<!<![' which we might otherwise miss.
                        //
                        if (fEntityScanner.SkipChar('!')) {
                            if(fEntityScanner.SkipChar('[')) {
                                if (fDTDHandler != null) {
                                    fIgnoreConditionalBuffer.Append("![");
                                }
                                fIncludeSectDepth++;
                            } else {
                                if (fDTDHandler != null) {
                                    fIgnoreConditionalBuffer.Append("!");
                                }
                            }
                        }
                    }
                    else if (fEntityScanner.SkipChar(']')) {
                        if (fDTDHandler != null) {
                            fIgnoreConditionalBuffer.Append(']');
                        }
                        //
                        // The same thing goes for ']<![' and '<]]>', etc.
                        //
                        if (fEntityScanner.SkipChar(']')) {
                            if (fDTDHandler != null) {
                                fIgnoreConditionalBuffer.Append(']');
                            }
                            while (fEntityScanner.SkipChar(']')) {
                                /* empty loop body */
                                if (fDTDHandler != null) {
                                    fIgnoreConditionalBuffer.Append(']');
                                }
                            }
                            if (fEntityScanner.SkipChar('>')) {
                                if (fIncludeSectDepth-- == initialDepth) {
                                    fMarkUpDepth--;
                                    // call handler
                                    if (fDTDHandler != null) {
                                        fLiteral.SetValues(fIgnoreConditionalBuffer.ch, 0,
                                                           fIgnoreConditionalBuffer.length - 2);
                                        fDTDHandler.IgnoredCharacters(fLiteral, null);
                                        fDTDHandler.EndConditional(null);
                                    }
                                    return;
                                } else if(fDTDHandler != null) {
                                    fIgnoreConditionalBuffer.Append('>');
                                }
                            }
                        }
                    }
                    else {
                        int c = fEntityScanner.ScanChar();
                        if (fScannerState == SCANNER_STATE_END_OF_INPUT) {
                            ReportFatalError("IgnoreSectUnterminated", null);
                            return;
                        }
                        if (fDTDHandler != null) {
                            fIgnoreConditionalBuffer.Append((char)c);
                        }
                    }
                }
            }
            else {
                ReportFatalError("MSG_MARKUP_NOT_RECOGNIZED_IN_DTD", null);
            }
        }

        // scanConditionalSect()
        /// <summary>Dispatch an XML "event".</summary>
        /// <param name="complete">
        /// True if this method is intended to scan
        ///                 and dispatch as much as possible.
        /// </param>
        /// <returns>True if there is more to scan.</returns>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        /// <exception cref="XNIException">Thrown on parse error.</exception>
        protected internal bool ScanDecls(bool complete)
        {

            SkipSeparator(false, true);
            bool again = true;
            while (again && fScannerState == SCANNER_STATE_MARKUP_DECL) {
                again = complete;
                if (fEntityScanner.SkipChar('<')) {
                    fMarkUpDepth++;
                    if (fEntityScanner.SkipChar('?')) {
                        ScanPI();
                    }
                    else if (fEntityScanner.SkipChar('!')) {
                        if (fEntityScanner.SkipChar('-')) {
                            if (!fEntityScanner.SkipChar('-')) {
                                ReportFatalError("MSG_MARKUP_NOT_RECOGNIZED_IN_DTD",
                                                 null);
                            } else {
                                ScanComment();
                            }
                        }
                        else if (fEntityScanner.SkipString("ELEMENT")) {
                            ScanElementDecl();
                        }
                        else if (fEntityScanner.SkipString("ATTLIST")) {
                            ScanAttlistDecl();
                        }
                        else if (fEntityScanner.SkipString("ENTITY")) {
                            ScanEntityDecl();
                        }
                        else if (fEntityScanner.SkipString("NOTATION")) {
                            ScanNotationDecl();
                        }
                        else if (fEntityScanner.SkipChar('[') &&
                                 !ScanningInternalSubset()) {
                            ScanConditionalSect(fPEDepth);
                        }
                        else {
                            fMarkUpDepth--;
                            ReportFatalError("MSG_MARKUP_NOT_RECOGNIZED_IN_DTD",
                                             null);
                        }
                    }
                    else {
                        fMarkUpDepth--;
                        ReportFatalError("MSG_MARKUP_NOT_RECOGNIZED_IN_DTD", null);
                    }
                }
                else if (fIncludeSectDepth > 0 && fEntityScanner.SkipChar(']')) {
                    // end of conditional section?
                    if (!fEntityScanner.SkipChar(']')
                        || !fEntityScanner.SkipChar('>')) {
                        ReportFatalError("IncludeSectUnterminated", null);
                    }
                    // call handler
                    if (fDTDHandler != null) {
                        fDTDHandler.EndConditional(null);
                    }
                    // decreaseMarkupDepth();
                    fIncludeSectDepth--;
                    fMarkUpDepth--;
                }
                else if (ScanningInternalSubset() &&
                         fEntityScanner.PeekChar() == ']') {
                    // this is the end of the internal subset, let's stop here
                    return false;
                }
                else if (fEntityScanner.SkipSpaces()) {
                    // simply skip
                }
                else {
                    ReportFatalError("MSG_MARKUP_NOT_RECOGNIZED_IN_DTD", null);
                    // Skip the part in error
                    int ch;
                    do {
                        // Ignore the current character
                        fEntityScanner.ScanChar();
                        // Skip any separators
                        SkipSeparator(false, true);
                        // Keeping getting the next character,
                        // until it's one of the expected ones
                        ch = fEntityScanner.PeekChar();
                    } while (ch != '<' && ch != ']' && !XMLChar.IsSpace(ch));
                }
                SkipSeparator(false, true);
            }
            return fScannerState != SCANNER_STATE_END_OF_INPUT;
        }

        /// <summary>
        /// Skip separator. This is typically just whitespace but it can also be one
        /// or more parameter entity references.
        ///
        /// If there are some it "expands them" by calling the corresponding entity
        /// from the entity manager.
        ///
        /// This is recursive and will process has many refs as possible.
        /// </summary>
        /// <param name="spaceRequired">
        /// Specify whether some leading whitespace should be
        ///                      found
        /// </param>
        /// <param name="lookForPERefs">
        /// Specify whether parameter entity references should
        ///                      be looked for
        /// </param>
        /// <returns>
        /// True if any leading whitespace was found or the end of a
        ///         parameter entity was crossed.
        /// </returns>
        private bool SkipSeparator(bool spaceRequired, bool lookForPERefs)
        {
            int depth = fPEDepth;
            bool sawSpace = fEntityScanner.SkipSpaces();
            if (!lookForPERefs || !fEntityScanner.SkipChar('%')) {
                return !spaceRequired || sawSpace || (depth != fPEDepth);
            }
            while (true) {
                string name = fEntityScanner.ScanName();
                if (name == null) {
                    ReportFatalError("NameRequiredInPEReference", null);
                }
                else if (!fEntityScanner.SkipChar(';')) {
                    ReportFatalError("SemicolonRequiredInPEReference",
                                     new object[]{name});
                }
                StartPE(name, false);
                fEntityScanner.SkipSpaces();
                if (!fEntityScanner.SkipChar('%'))
                    return true;
            }
        }

        /*
        * Element Children Content Stack
        */
        private void PushContentStack(int c)
        {
            if (fContentStack.Length == fContentDepth) {
                int[] newStack = new int[fContentDepth * 2];
                Array.Copy(fContentStack, 0, newStack, 0, fContentDepth);
                fContentStack = newStack;
            }
            fContentStack[fContentDepth++] = c;
        }

        private int PopContentStack()
        {
            return fContentStack[--fContentDepth];
        }

        /*
        * Parameter Entity Stack
        */
        private void PushPEStack(int depth, bool report)
        {
            if (fPEStack.Length == fPEDepth) {
                int[] newIntStack = new int[fPEDepth * 2];
                Array.Copy(fPEStack, 0, newIntStack, 0, fPEDepth);
                fPEStack = newIntStack;
                // report end/start calls
                bool[] newBooleanStack = new bool[fPEDepth * 2];
                Array.Copy(fPEReport, 0, newBooleanStack, 0, fPEDepth);
                fPEReport = newBooleanStack;

            }
            fPEReport[fPEDepth] = report;
            fPEStack[fPEDepth++] = depth;
        }

        /// <summary>pop the stack</summary>
        private int PopPEStack()
        {
            return fPEStack[--fPEDepth];
        }

        /// <summary>look at the top of the stack</summary>
        private bool PeekReportEntity()
        {
            return fPEReport[fPEDepth-1];
        }

        /*
        * Utility method
        */
        private void EnsureEnumerationSize(int size)
        {
            if (fEnumeration.Length == size) {
                string[] newEnum = new string[size * 2];
                Array.Copy(fEnumeration, 0, newEnum, 0, size);
                fEnumeration = newEnum;
            }
        }

        // private methods
        private void Init()
        {
            // reset state related data
            fStartDTDCalled = false;
            fExtEntityDepth = 0;
            fIncludeSectDepth = 0;
            fMarkUpDepth = 0;
            fPEDepth = 0;

            fStandalone = false;
            fSeenExternalDTD = false;
            fSeenPEReferences = false;

            // set starting state
            SetScannerState(SCANNER_STATE_TEXT_DECL);
        }

        private int SkipInvalidEnumerationValue()
        {
            int c;
            do {
                c = fEntityScanner.ScanChar();
            }
            while (c != '|' && c != ')');
            EnsureEnumerationSize(fEnumerationCount + 1);
            fEnumeration[fEnumerationCount++] = XMLSymbols.EMPTY_STRING;
            return c;
        }
    }
}
