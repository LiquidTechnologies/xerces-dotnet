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
// (org/apache/xerces/impl/XMLDocumentFragmentScannerImpl.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class is responsible for scanning the structure and content
    /// of document fragments. The scanner acts as the source for the
    /// document information which is communicated to the document handler.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-char-refs</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-builtin-refs</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-manager</li>
    /// </ul>
    /// </summary>
    public class XMLDocumentFragmentScannerImpl : XMLScanner, XMLDocumentScanner, XMLComponent, XMLEntityHandler
    {
        //
        // Constants
        //
        
        // scanner states
        /// <summary>Scanner state: start of markup.</summary>
        protected internal const int SCANNER_STATE_START_OF_MARKUP = 1;

        /// <summary>Scanner state: comment.</summary>
        protected internal const int SCANNER_STATE_COMMENT = 2;

        /// <summary>Scanner state: processing instruction.</summary>
        protected internal const int SCANNER_STATE_PI = 3;

        /// <summary>Scanner state: DOCTYPE.</summary>
        protected internal const int SCANNER_STATE_DOCTYPE = 4;

        /// <summary>Scanner state: root element.</summary>
        protected internal const int SCANNER_STATE_ROOT_ELEMENT = 6;

        /// <summary>Scanner state: content.</summary>
        protected internal const int SCANNER_STATE_CONTENT = 7;

        /// <summary>Scanner state: reference.</summary>
        protected internal const int SCANNER_STATE_REFERENCE = 8;

        /// <summary>Scanner state: end of input.</summary>
        protected internal const int SCANNER_STATE_END_OF_INPUT = 13;

        /// <summary>Scanner state: terminated.</summary>
        protected internal const int SCANNER_STATE_TERMINATED = 14;

        /// <summary>Scanner state: CDATA section.</summary>
        protected internal const int SCANNER_STATE_CDATA = 15;

        /// <summary>Scanner state: Text declaration.</summary>
        protected internal const int SCANNER_STATE_TEXT_DECL = 16;

        // feature identifiers
        /// <summary>Feature identifier: namespaces.</summary>
        protected internal new static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: notify built-in refereces.</summary>
        protected internal static readonly string NOTIFY_BUILTIN_REFS = Constants.XERCES_FEATURE_PREFIX + Constants.NOTIFY_BUILTIN_REFS_FEATURE;

        // property identifiers
        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        NAMESPACES, 
        VALIDATION, 
        NOTIFY_BUILTIN_REFS,
        NOTIFY_CHAR_REFS, 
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
        ENTITY_MANAGER,
        ENTITY_RESOLVER,
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
        null,
        null,
        null,
    };

        // debugging
        /// <summary>Debug scanner state.</summary>
        private static readonly bool DEBUG_SCANNER_STATE = false;

        /// <summary>Debug dispatcher.</summary>
        private static readonly bool DEBUG_DISPATCHER = false;

        /// <summary>Debug content dispatcher scanning.</summary>
        protected internal static readonly bool DEBUG_CONTENT_SCANNING = false;

        //
        // Data
        //
        
        // protected data
        /// <summary>Document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        /// <summary>Entity stack.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal int[] fEntityStack;

        /// <summary>Markup depth.</summary>
        protected internal int fMarkupDepth;

        /// <summary>Scanner state.</summary>
        protected internal int fScannerState;

        /// <summary>SubScanner state: inside scanContent method.</summary>
        protected internal bool fInScanContent = false;

        /// <summary>has external dtd</summary>
        protected internal bool fHasExternalDTD;

        /// <summary>Standalone.</summary>
        protected internal bool fStandalone;

        /// <summary>True if [Entity Declared] is a VC; false if it is a WFC.</summary>
        protected internal bool fIsEntityDeclaredVC;

        /// <summary>External subset resolver. *</summary>
        protected internal ExternalSubsetResolver fExternalSubsetResolver;

        // element information
        /// <summary>Current element.</summary>
        protected internal QName fCurrentElement;

        /// <summary>Element stack.</summary>
        protected internal readonly ElementStack fElementStack = new ElementStack();

        // other info
        
        // features
        /// <summary>Notify built-in references.</summary>
        protected internal bool fNotifyBuiltInRefs = false;

        // dispatchers
        /// <summary>Active dispatcher.</summary>
        protected internal Dispatcher fDispatcher;

        /// <summary>Content dispatcher.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly Dispatcher fContentDispatcher;

        // temporary variables
        /// <summary>Element QName.</summary>
        protected internal readonly QName fElementQName = new QName();

        /// <summary>Attribute QName.</summary>
        protected internal readonly QName fAttributeQName = new QName();

        /// <summary>Element attributes.</summary>
        protected internal readonly XMLAttributesImpl fAttributes = new XMLAttributesImpl();

        /// <summary>String.</summary>
        protected internal readonly XMLString fTempString = new XMLString();

        /// <summary>String.</summary>
        protected internal readonly XMLString fTempString2 = new XMLString();

        /// <summary>Array of 3 strings.</summary>
        private readonly string[] fStrings = new string[3];

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer2 = new XMLStringBuffer();

        /// <summary>Another QName.</summary>
        private readonly QName fQName = new QName();

        /// <summary>Single character array.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly char[] fSingleChar;

        /// <summary>
        /// Saw spaces after element name or between attributes.
        ///
        /// This is reserved for the case where scanning of a start element spans
        /// several methods, as is the case when scanning the start of a root element
        /// where a DTD external subset may be read after scanning the element name.
        /// </summary>
        private bool fSawSpace;

        /// <summary>Reusable Augmentations.</summary>
        private Augmentations fTempAugmentations = null;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLDocumentFragmentScannerImpl()
        {
            fEntityStack = new int[4];
            fContentDispatcher = CreateContentDispatcher();
            fSingleChar = new char[1];
        }

        // <init>()
        
        //
        // XMLDocumentScanner methods
        //
        /// <summary>Sets the input source.</summary>
        /// <param name="inputSource">The input source.</param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        public virtual void SetInputSource(XMLInputSource inputSource)
        {
            fEntityManager.SetEntityHandler(this);
            fEntityManager.StartEntity("$fragment$", inputSource, false, true);
        }

        // setInputSource(XMLInputSource)
        /// <summary>Scans a document.</summary>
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
        public virtual bool ScanDocument(bool complete)
        {

            // reset entity scanner
            fEntityScanner = fEntityManager.EntityScanner;

            // keep dispatching "events"
            fEntityManager.SetEntityHandler(this);
            do {
                if (!fDispatcher.Dispatch(complete)) {
                    return false;
                }
            } while (complete);

            // return success
            return true;
        }

        // scanDocument(boolean):boolean
        
        //
        // XMLComponent methods
        //
        public override void Reset(XMLComponentManager componentManager)
        {

            base.Reset(componentManager);

            // other settings

            // sax features
            fAttributes.SetNamespaces(fNamespaces);

            // initialize vars
            fMarkupDepth = 0;
            fCurrentElement = null;
            fElementStack.Clear();
            fHasExternalDTD = false;
            fStandalone = false;
            fIsEntityDeclaredVC = false;
            fInScanContent = false;

            // setup dispatcher
            SetScannerState(SCANNER_STATE_CONTENT);
            SetDispatcher(fContentDispatcher);


            if (fParserSettings) {
                // parser settings have changed. reset them.

                // xerces features
                try {
                    fNotifyBuiltInRefs = componentManager.GetFeature(NOTIFY_BUILTIN_REFS);
                } catch (XMLConfigurationException) {
                    fNotifyBuiltInRefs = false;
                }

                // xerces properties
                try {
                    object resolver = componentManager.GetProperty(ENTITY_RESOLVER);
                    fExternalSubsetResolver = (resolver is ExternalSubsetResolver) ?
                        (ExternalSubsetResolver) resolver : null;
                }
                catch (XMLConfigurationException) {
                    fExternalSubsetResolver = null;
                }
            }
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
        public override void SetFeature(string featureId, bool state)
        {

            base.SetFeature(featureId, state);

            // Xerces properties
            if (featureId.StartsWith(Constants.XERCES_FEATURE_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = featureId.Length - Constants.XERCES_FEATURE_PREFIX.Length;
                if (suffixLength == Constants.NOTIFY_BUILTIN_REFS_FEATURE.Length &&
                    featureId.EndsWith(Constants.NOTIFY_BUILTIN_REFS_FEATURE, StringComparison.Ordinal)) {
                    fNotifyBuiltInRefs = state;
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
        public override void SetProperty(string propertyId, object value)
        {

            base.SetProperty(propertyId, value);

            // Xerces properties
            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;
                if (suffixLength == Constants.ENTITY_MANAGER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ENTITY_MANAGER_PROPERTY, StringComparison.Ordinal)) {
                    fEntityManager = (XMLEntityManager)value;
                    return;
                }
                if (suffixLength == Constants.ENTITY_RESOLVER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ENTITY_RESOLVER_PROPERTY, StringComparison.Ordinal)) {
                    fExternalSubsetResolver = (value is ExternalSubsetResolver) ?
                        (ExternalSubsetResolver) value : null;
                    return;
                }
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
            return null;
        }

        // getFeatureDefault(String):Boolean
        /// <summary>
        /// Returns the default state for a property, or null if this
        /// component does not want to report a default value for this
        /// property.
        /// </summary>
        /// <param name="propertyId">the property identifier</param>
        public override object GetPropertyDefault(string propertyId)
        {
            for (int i = 0; i < RECOGNIZED_PROPERTIES.Length; i++) {
                if (RECOGNIZED_PROPERTIES[i].Equals(propertyId, StringComparison.Ordinal)) {
                    return PROPERTY_DEFAULTS[i];
                }
            }
            return null;
        }

        // setDocumentHandler(XMLDocumentHandler)
        /// <summary>Returns the document handler.</summary>
        /// <returns>the document handler</returns>
        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return fDocumentHandler;
            }
            // <summary>Sets the document handler</summary>
            // <param name="documentHandler">the document handler</param>
            // <seealso cref="XMLDocumentHandler"/>
            set
            {
                fDocumentHandler = value;
            }
        }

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

            // keep track of this entity before fEntityDepth is increased
            if (fEntityDepth == fEntityStack.Length) {
                int[] entityarray = new int[fEntityStack.Length * 2];
                Array.Copy(fEntityStack, 0, entityarray, 0, fEntityStack.Length);
                fEntityStack = entityarray;
            }
            fEntityStack[fEntityDepth] = fMarkupDepth;

            base.StartEntity(name, identifier, encoding, augs);

            // WFC:  entity declared in external subset in standalone doc
            if(fStandalone && fEntityManager.IsEntityDeclInExternalSubset(name)) {
                ReportFatalError("MSG_REFERENCE_TO_EXTERNALLY_DECLARED_ENTITY_WHEN_STANDALONE",
                    new object[]{name});
            }

            // call handler
            if (fDocumentHandler != null && !fScanningAttribute) {
                if (!name.Equals("[xml]", StringComparison.Ordinal)) {
                    fDocumentHandler.StartGeneralEntity(name, identifier, encoding, augs);
                }
            }
        }

        // startEntity(String,XMLResourceIdentifier,String)
        /// <summary>
        /// This method notifies the end of an entity. The DTD has the pseudo-name
        /// of "[dtd]" parameter entity names start with '%'; and general entities
        /// are just specified by their name.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public override void EndEntity(string name, Augmentations augs)
        {

            // flush possible pending output buffer - see scanContent
            if (fInScanContent && fStringBuffer.length != 0
                && fDocumentHandler != null) {
                fDocumentHandler.Characters(fStringBuffer, null);
                fStringBuffer.length = 0; // make sure we know it's been flushed
            }

            base.EndEntity(name, augs);

            // make sure markup is properly balanced
            if (fMarkupDepth != fEntityStack[fEntityDepth]) {
                ReportFatalError("MarkupEntityMismatch", null);
            }

            // call handler
            if (fDocumentHandler != null && !fScanningAttribute) {
                if (!name.Equals("[xml]", StringComparison.Ordinal)) {
                    fDocumentHandler.EndGeneralEntity(name, augs);
                }
            }
        }

        // endEntity(String)
        
        //
        // Protected methods
        //
        
        // dispatcher factory methods
        /// <summary>Creates a content dispatcher.</summary>
        protected internal virtual Dispatcher CreateContentDispatcher()
        {
            return new FragmentContentDispatcher(this);
        }

        // createContentDispatcher():Dispatcher
        
        // scanning methods
        /// <summary>
        /// Scans an XML or text declaration.
        /// <pre>
        /// [23] XMLDecl ::= '&lt;?xml' VersionInfo EncodingDecl? SDDecl? S? '?>'
        /// [24] VersionInfo ::= S 'version' Eq (' VersionNum ' | " VersionNum ")
        /// [80] EncodingDecl ::= S 'encoding' Eq ('"' EncName '"' |  "'" EncName "'" )
        /// [81] EncName ::= [A-Za-z] ([A-Za-z0-9._] | '-')*
        /// [32] SDDecl ::= S 'standalone' Eq (("'" ('yes' | 'no') "'")
        ///                 | ('"' ('yes' | 'no') '"'))
        ///
        /// [77] TextDecl ::= '&lt;?xml' VersionInfo? EncodingDecl S? '?>'
        /// </pre>
        /// </summary>
        /// <param name="scanningTextDecl">true if a text declaration is to be scanned instead of an XML declaration.</param>
        protected internal virtual void ScanXMLDeclOrTextDecl(bool scanningTextDecl)
        {

            // scan decl
            base.ScanXMLDeclOrTextDecl(scanningTextDecl, fStrings);
            fMarkupDepth--;

            // pseudo-attribute values
            string version = fStrings[0];
            string encoding = fStrings[1];
            string standalone = fStrings[2];

            // set standalone
            fStandalone = standalone != null && standalone.Equals("yes", StringComparison.Ordinal);
            fEntityManager.IsStandalone = fStandalone;

            // set version on reader
            fEntityScanner.XMLVersion = version;

            // call handler
            if (fDocumentHandler != null) {
                if (scanningTextDecl) {
                    fDocumentHandler.TextDecl(version, encoding, null);
                }
                else {
                    fDocumentHandler.XmlDecl(version, encoding, standalone, null);
                }
            }

            // set encoding on reader
            if (encoding != null && !fEntityScanner.fCurrentEntity.IsEncodingExternallySpecified) {
                fEntityScanner.Encoding = encoding;
            }
        }

        // scanXMLDeclOrTextDecl(boolean)
        /// <summary>
        /// Scans a processing data. This is needed to handle the situation
        /// where a document starts with a processing instruction whose
        /// target name <em>starts with</em> "xml". (e.g. xmlfoo)
        /// </summary>
        /// <param name="target">The PI target</param>
        /// <param name="data">The string to fill in with the data</param>
        protected internal override void ScanPIData(string target, XMLString data)
        {

            base.ScanPIData(target, data);
            fMarkupDepth--;

            // call handler
            if (fDocumentHandler != null) {
                fDocumentHandler.ProcessingInstruction(target, data, null);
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
        protected internal virtual void ScanComment()
        {

            ScanComment(fStringBuffer);
            fMarkupDepth--;

            // call handler
            if (fDocumentHandler != null) {
                fDocumentHandler.Comment(fStringBuffer, null);
            }
        }

        // scanComment()
        /// <summary>
        /// Scans a start element. This method will handle the binding of
        /// namespace information and notifying the handler of the start
        /// of the element.
        /// <pre>
        /// [44] EmptyElemTag ::= '&lt;' Name (S Attribute)* S? '/>'
        /// [40] STag ::= '&lt;' Name (S Attribute)* S? '>'
        /// </pre>
        /// <strong>Note:</strong> This method assumes that the leading
        /// '&lt;' character has been consumed.
        ///
        /// <strong>Note:</strong> This method uses the fElementQName and
        /// fAttributes variables. The contents of these variables will be
        /// destroyed. The caller should copy important information out of
        /// these variables before calling this method.
        ///
        /// </summary>
        /// <returns>True if element is empty. (i.e. It matches production [44])</returns>
        protected internal virtual bool ScanStartElement()
        {
            if (DEBUG_CONTENT_SCANNING) Console.Out.WriteLine(">>> scanStartElement()");

            // name
            if (fNamespaces) {
                fEntityScanner.ScanQName(fElementQName);
            }
            else {
                string name = fEntityScanner.ScanName();
                fElementQName.SetValues(null, name, name, null);
            }
            string rawname = fElementQName.rawname;

            // push element stack
            fCurrentElement = fElementStack.PushElement(fElementQName);

            // attributes
            bool empty = false;
            fAttributes.RemoveAllAttributes();
            do {
                // spaces
                bool sawSpace = fEntityScanner.SkipSpaces();

                // end tag?
                int c = fEntityScanner.PeekChar();
                if (c == '>') {
                    fEntityScanner.ScanChar();
                    break;
                }
                else if (c == '/') {
                    fEntityScanner.ScanChar();
                    if (!fEntityScanner.SkipChar('>')) {
                        ReportFatalError("ElementUnterminated",
                                         new object[]{rawname});
                    }
                    empty = true;
                    break;
                }
                else if (!IsValidNameStartChar(c) || !sawSpace) {
                    // Second chance. Check if this character is a high
                    // surrogate of a valid name start character.
                    if (!IsValidNameStartHighSurrogate(c) || !sawSpace) {
                        ReportFatalError("ElementUnterminated",
                                         new object[] { rawname });
                    }
                }

                // attributes
                ScanAttribute(fAttributes);

            } while (true);

            // call handler
            if (fDocumentHandler != null) {
                if (empty) {

                    //decrease the markup depth..
                    fMarkupDepth--;
                    // check that this element was opened in the same entity
                    if (fMarkupDepth < fEntityStack[fEntityDepth - 1]) {
                        ReportFatalError("ElementEntityMismatch",
                                         new object[]{fCurrentElement.rawname});
                    }

                    fDocumentHandler.EmptyElement(fElementQName, fAttributes, null);

                    //pop the element off the stack..
                    fElementStack.PopElement(fElementQName);
                }
                else {
                    fDocumentHandler.StartElement(fElementQName, fAttributes, null);
                }
            }

            if (DEBUG_CONTENT_SCANNING) Console.Out.WriteLine("<<< scanStartElement(): "+empty);
            return empty;
        }

        // scanStartElement():boolean
        /// <summary>Scans the name of an element in a start or empty tag.</summary>
        /// <seealso cref="ScanStartElement"/>
        protected internal virtual void ScanStartElementName()
        {
            // name
            if (fNamespaces) {
                fEntityScanner.ScanQName(fElementQName);
            }
            else {
                string name = fEntityScanner.ScanName();
                fElementQName.SetValues(null, name, name, null);
            }
            // Must skip spaces here because the DTD scanner
            // would consume them at the end of the external subset.
            fSawSpace = fEntityScanner.SkipSpaces();
        }

        // scanStartElementName()
        /// <summary>Scans the remainder of a start or empty tag after the element name.</summary>
        /// <seealso cref="ScanStartElement"/>
        /// <returns>True if element is empty.</returns>
        protected internal virtual bool ScanStartElementAfterName()
        {
            string rawname = fElementQName.rawname;

            // push element stack
            fCurrentElement = fElementStack.PushElement(fElementQName);

            // attributes
            bool empty = false;
            fAttributes.RemoveAllAttributes();
            do {

                // end tag?
                int c = fEntityScanner.PeekChar();
                if (c == '>') {
                    fEntityScanner.ScanChar();
                    break;
                }
                else if (c == '/') {
                    fEntityScanner.ScanChar();
                    if (!fEntityScanner.SkipChar('>')) {
                        ReportFatalError("ElementUnterminated",
                                         new object[]{rawname});
                    }
                    empty = true;
                    break;
                }
                else if (!IsValidNameStartChar(c) || !fSawSpace) {
                    // Second chance. Check if this character is a high
                    // surrogate of a valid name start character.
                    if (!IsValidNameStartHighSurrogate(c) || !fSawSpace) {
                        ReportFatalError("ElementUnterminated",
                                         new object[] { rawname });
                    }
                }

                // attributes
                ScanAttribute(fAttributes);

                // spaces
                fSawSpace = fEntityScanner.SkipSpaces();

            } while (true);

            // call handler
            if (fDocumentHandler != null) {
                if (empty) {

                    //decrease the markup depth..
                    fMarkupDepth--;
                    // check that this element was opened in the same entity
                    if (fMarkupDepth < fEntityStack[fEntityDepth - 1]) {
                        ReportFatalError("ElementEntityMismatch",
                                         new object[]{fCurrentElement.rawname});
                    }

                    fDocumentHandler.EmptyElement(fElementQName, fAttributes, null);

                    //pop the element off the stack..
                    fElementStack.PopElement(fElementQName);
                }
                else {
                    fDocumentHandler.StartElement(fElementQName, fAttributes, null);
                }
            }

            if (DEBUG_CONTENT_SCANNING) Console.Out.WriteLine("<<< scanStartElementAfterName(): "+empty);
            return empty;
        }

        // scanStartElementAfterName()
        /// <summary>
        /// Scans an attribute.
        /// <pre>
        /// [41] Attribute ::= Name Eq AttValue
        /// </pre>
        /// <strong>Note:</strong> This method assumes that the next
        /// character on the stream is the first character of the attribute
        /// name.
        ///
        /// <strong>Note:</strong> This method uses the fAttributeQName and
        /// fQName variables. The contents of these variables will be
        /// destroyed.
        ///
        /// </summary>
        /// <param name="attributes">The attributes list for the scanned attribute.</param>
        protected internal virtual void ScanAttribute(XMLAttributes attributes)
        {
            if (DEBUG_CONTENT_SCANNING) Console.Out.WriteLine(">>> scanAttribute()");

            // name
            if (fNamespaces) {
                fEntityScanner.ScanQName(fAttributeQName);
            }
            else {
                string name = fEntityScanner.ScanName();
                fAttributeQName.SetValues(null, name, name, null);
            }

            // equals
            fEntityScanner.SkipSpaces();
            if (!fEntityScanner.SkipChar('=')) {
                ReportFatalError("EqRequiredInAttribute",
                                 new object[]{fCurrentElement.rawname,fAttributeQName.rawname});
            }
            fEntityScanner.SkipSpaces();

            // content
            int oldLen = attributes.Length;
            int attrIndex = attributes.AddAttribute(fAttributeQName, XMLSymbols.fCDATASymbol, null);

            // WFC: Unique Att Spec
            if (oldLen == attributes.Length) {
                ReportFatalError("AttributeNotUnique",
                                 new object[]{fCurrentElement.rawname,
                                              fAttributeQName.rawname});
            }

            // Scan attribute value and return true if the un-normalized and normalized value are the same
            bool isSameNormalizedAttr =  ScanAttributeValue(fTempString, fTempString2,
                    fAttributeQName.rawname, fIsEntityDeclaredVC, fCurrentElement.rawname);

            attributes.SetValue(attrIndex, fTempString.ToString());
            // If the non-normalized and normalized value are the same, avoid creating a new string.
            if (!isSameNormalizedAttr) {
                attributes.SetNonNormalizedValue(attrIndex, fTempString2.ToString());
            }
            attributes.SetSpecified(attrIndex, true);

            if (DEBUG_CONTENT_SCANNING) Console.Out.WriteLine("<<< scanAttribute()");
        }

        // scanAttribute(XMLAttributes)
        /// <summary>Scans element content.</summary>
        /// <returns>Returns the next character on the stream.</returns>
        protected internal virtual int ScanContent()
        {

            XMLString content = fTempString;
            int c = fEntityScanner.ScanContent(content);
            if (c == '\r') {
                // happens when there is the character reference &#13;
                fEntityScanner.ScanChar();
                fStringBuffer.Clear();
                fStringBuffer.Append(fTempString);
                fStringBuffer.Append((char)c);
                content = fStringBuffer;
                c = -1;
            }
            if (fDocumentHandler != null && content.length > 0) {
                fDocumentHandler.Characters(content, null);
            }

            if (c == ']' && fTempString.length == 0) {
                fStringBuffer.Clear();
                fStringBuffer.Append((char)fEntityScanner.ScanChar());
                // remember where we are in case we get an endEntity before we
                // could flush the buffer out - this happens when we're parsing an
                // entity which ends with a ]
                fInScanContent = true;
                //
                // We work on a single character basis to handle cases such as:
                // ']]]>' which we might otherwise miss.
                //
                if (fEntityScanner.SkipChar(']')) {
                    fStringBuffer.Append(']');
                    while (fEntityScanner.SkipChar(']')) {
                        fStringBuffer.Append(']');
                    }
                    if (fEntityScanner.SkipChar('>')) {
                        ReportFatalError("CDEndInContent", null);
                    }
                }
                if (fDocumentHandler != null && fStringBuffer.length != 0) {
                    fDocumentHandler.Characters(fStringBuffer, null);
                }
                fInScanContent = false;
                c = -1;
            }
            return c;
        }

        // scanContent():int
        /// <summary>
        /// Scans a CDATA section.
        ///
        /// <strong>Note:</strong> This method uses the fTempString and
        /// fStringBuffer variables.
        /// </summary>
        /// <param name="complete">
        /// True if the CDATA section is to be scanned
        ///                 completely.
        /// </param>
        /// <returns>True if CDATA is completely scanned.</returns>
        protected internal virtual bool ScanCDATASection(bool complete)
        {

            // call handler
            if (fDocumentHandler != null) {
                fDocumentHandler.StartCDATA(null);
            }

            while (true) {
                fStringBuffer.Clear();
                if (!fEntityScanner.ScanData("]]", fStringBuffer)) {
                    if (fDocumentHandler != null && fStringBuffer.length > 0) {
                        fDocumentHandler.Characters(fStringBuffer, null);
                    }
                    int brackets = 0;
                    while (fEntityScanner.SkipChar(']')) {
                        brackets++;
                    }
                    if (fDocumentHandler != null && brackets > 0) {
                        fStringBuffer.Clear();
                        if (brackets > XMLEntityManager.DEFAULT_BUFFER_SIZE) {
                            // Handle large sequences of ']'
                            int chunks = brackets / XMLEntityManager.DEFAULT_BUFFER_SIZE;
                            int remainder = brackets % XMLEntityManager.DEFAULT_BUFFER_SIZE;
                            for (int i = 0; i < XMLEntityManager.DEFAULT_BUFFER_SIZE; i++) {
                                fStringBuffer.Append(']');
                            }
                            for (int i = 0; i < chunks; i++) {
                                fDocumentHandler.Characters(fStringBuffer, null);
                            }
                            if (remainder != 0) {
                                fStringBuffer.length = remainder;
                                fDocumentHandler.Characters(fStringBuffer, null);
                            }
                        }
                        else {
                            for (int i = 0; i < brackets; i++) {
                                fStringBuffer.Append(']');
                            }
                           fDocumentHandler.Characters(fStringBuffer, null);
                        }
                    }
                    if (fEntityScanner.SkipChar('>')) {
                        break;
                    }
                    if (fDocumentHandler != null) {
                        fStringBuffer.Clear();
                        fStringBuffer.Append("]]");
                        fDocumentHandler.Characters(fStringBuffer, null);
                    }
                }
                else {
                    if (fDocumentHandler != null) {
                        fDocumentHandler.Characters(fStringBuffer, null);
                    }
                    int c = fEntityScanner.PeekChar();
                    if (c != -1 && IsInvalidLiteral(c)) {
                        if (XMLChar.IsHighSurrogate(c)) {
                            fStringBuffer.Clear();
                            ScanSurrogates(fStringBuffer);
                            if (fDocumentHandler != null) {
                                fDocumentHandler.Characters(fStringBuffer, null);
                            }
                        }
                        else {
                            ReportFatalError("InvalidCharInCDSect",
                                            new object[]{JavaInteger.ToString(c,16)});
                            fEntityScanner.ScanChar();
                        }
                    }
                }
            }
            fMarkupDepth--;

            // call handler
            if (fDocumentHandler != null) {
                fDocumentHandler.EndCDATA(null);
            }

            return true;
        }

        // scanCDATASection(boolean):boolean
        /// <summary>
        /// Scans an end element.
        /// <pre>
        /// [42] ETag ::= '&lt;/' Name S? '>'
        /// </pre>
        ///
        /// <strong>Note:</strong> This method uses the fElementQName variable.
        /// The contents of this variable will be destroyed. The caller should
        /// copy the needed information out of this variable before calling
        /// this method.
        /// </summary>
        /// <returns>The element depth.</returns>
        protected internal virtual int ScanEndElement()
        {
            if (DEBUG_CONTENT_SCANNING) Console.Out.WriteLine(">>> scanEndElement()");

            fElementStack.PopElement(fElementQName) ;

            // Take advantage of the fact that next string _should_ be "fElementQName.rawName",
            //In scanners most of the time is consumed on checks done for XML characters, we can
            // optimize on it and avoid the checks done for endElement,
            //we will also avoid symbol table lookup - neeraj.bajaj@sun.com

            // this should work both for namespace processing true or false...

            //REVISIT: if the string is not the same as expected.. we need to do better error handling..
            //We can skip this for now... In any case if the string doesn't match -- document is not well formed.
            if (!fEntityScanner.SkipString(fElementQName.rawname)) {
                ReportFatalError("ETagRequired", new object[]{fElementQName.rawname});
            }

            // end
            fEntityScanner.SkipSpaces();
            if (!fEntityScanner.SkipChar('>')) {
                ReportFatalError("ETagUnterminated",
                                 new object[]{fElementQName.rawname});
            }
            fMarkupDepth--;

            //we have increased the depth for two markup "<" characters
            fMarkupDepth--;

            // check that this element was opened in the same entity
            if (fMarkupDepth < fEntityStack[fEntityDepth - 1]) {
                ReportFatalError("ElementEntityMismatch",
                                 new object[]{fCurrentElement.rawname});
            }

            // call handler
            if (fDocumentHandler != null ) {
                fDocumentHandler.EndElement(fElementQName, null);
            }

            return fMarkupDepth;
        }

        // scanEndElement():int
        /// <summary>
        /// Scans a character reference.
        /// <pre>
        /// <c>[66] CharRef ::= '&amp;#' [0-9]+ ';' | '&amp;#x' [0-9a-fA-F]+ ';'</c>
        /// </pre>
        /// </summary>
        protected internal virtual void ScanCharReference()
        {

            fStringBuffer2.Clear();
            int ch = ScanCharReferenceValue(fStringBuffer2, null);
            fMarkupDepth--;
            if (ch != -1) {
                // call handler
                if (fDocumentHandler != null) {
                    if (fNotifyCharRefs) {
                        fDocumentHandler.StartGeneralEntity(fCharRefLiteral, null, null, null);
                    }
                    Augmentations augs = null;
                    if (fValidation && ch <= 0x20) {
                        if (fTempAugmentations != null) {
                            fTempAugmentations.RemoveAllItems();
                        }
                        else {
                            fTempAugmentations = new AugmentationsImpl();
                        }
                        augs = fTempAugmentations;
                        augs.PutItem(Constants.CHAR_REF_PROBABLE_WS, true);
                    }
                    fDocumentHandler.Characters(fStringBuffer2, augs);
                    if (fNotifyCharRefs) {
                        fDocumentHandler.EndGeneralEntity(fCharRefLiteral, null);
                    }
                }
            }
        }

        // scanCharReference()
        /// <summary>Scans an entity reference.</summary>
        /// <exception cref="IOException">Thrown if i/o error occurs.</exception>
        /// <exception cref="XNIException">
        /// Thrown if handler throws exception upon
        ///                      notification.
        /// </exception>
        protected internal virtual void ScanEntityReference()
        {

            // name
            string name = fEntityScanner.ScanName();
            if (name == null) {
                ReportFatalError("NameRequiredInReference", null);
                return;
            }

            // end
            if (!fEntityScanner.SkipChar(';')) {
                ReportFatalError("SemicolonRequiredInReference", new object []{name});
            }
            fMarkupDepth--;

            // handle built-in entities
            if (name == fAmpSymbol) {
                HandleCharacter('&', fAmpSymbol);
            }
            else if (name == fLtSymbol) {
                HandleCharacter('<', fLtSymbol);
            }
            else if (name == fGtSymbol) {
                HandleCharacter('>', fGtSymbol);
            }
            else if (name == fQuotSymbol) {
                HandleCharacter('"', fQuotSymbol);
            }
            else if (name == fAposSymbol) {
                HandleCharacter('\'', fAposSymbol);
            }
            // start general entity
            else if (fEntityManager.IsUnparsedEntity(name)) {
                ReportFatalError("ReferenceToUnparsedEntity", new object[]{name});
            }
            else {
                if (!fEntityManager.IsDeclaredEntity(name)) {
                    if (fIsEntityDeclaredVC) {
                        if (fValidation)
                            fErrorReporter.ReportError( XMLMessageFormatter.XML_DOMAIN,"EntityNotDeclared",
                                                        new object[]{name}, XMLErrorReporter.SEVERITY_ERROR);
                    }
                    else {
                        ReportFatalError("EntityNotDeclared", new object[]{name});
                    }
                }
                fEntityManager.StartEntity(name, false);
            }
        }

        // scanEntityReference()
        
        // utility methods
        /// <summary>
        /// Calls document handler with a single character resulting from
        /// built-in entity resolution.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="entity">built-in name</param>
        private void HandleCharacter(char c, string entity)
        {
            if (fDocumentHandler != null) {
                if (fNotifyBuiltInRefs) {
                    fDocumentHandler.StartGeneralEntity(entity, null, null, null);
                }

                fSingleChar[0] = c;
                fTempString.SetValues(fSingleChar, 0, 1);
                fDocumentHandler.Characters(fTempString, null);

                if (fNotifyBuiltInRefs) {
                    fDocumentHandler.EndGeneralEntity(entity, null);
                }
            }
        }

        // handleCharacter(char)
        
        
        // REVISIT: need to remove this method. It's not called anymore, because
        // the handling is done when the end tag is scanned. - SG
        /// <summary>
        /// Handles the end element. This method will make sure that
        /// the end element name matches the current element and notify
        /// the handler about the end of the element and the end of any
        /// relevent prefix mappings.
        ///
        /// <strong>Note:</strong> This method uses the fQName variable.
        /// The contents of this variable will be destroyed.
        /// </summary>
        /// <param name="element">The element.</param>
        /// <returns>The element depth.</returns>
        /// <exception cref="XNIException">
        /// Thrown if the handler throws a SAX exception
        ///                      upon notification.
        /// </exception>
        protected internal virtual int HandleEndElement(QName element, bool isEmpty)
        {

            fMarkupDepth--;
            // check that this element was opened in the same entity
            if (fMarkupDepth < fEntityStack[fEntityDepth - 1]) {
                ReportFatalError("ElementEntityMismatch",
                                 new object[]{fCurrentElement.rawname});
            }
            // make sure the elements match
            QName startElement = fQName;
            fElementStack.PopElement(startElement);
            if (element.rawname != startElement.rawname) {
                ReportFatalError("ETagRequired",
                                 new object[]{startElement.rawname});
            }

            // bind namespaces
            if (fNamespaces) {
                element.uri = startElement.uri;
            }

            // call handler
            if (fDocumentHandler != null && !isEmpty) {
                fDocumentHandler.EndElement(element, null);
            }

            return fMarkupDepth;
        }

        // callEndElement(QName,boolean):int
        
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
        /// <summary>Sets the dispatcher.</summary>
        /// <param name="dispatcher">The new dispatcher.</param>
        protected internal void SetDispatcher(Dispatcher dispatcher)
        {
            fDispatcher = dispatcher;
            if (DEBUG_DISPATCHER) {
                Console.Out.Write("%%% setDispatcher: ");
                Console.Out.Write(GetDispatcherName(dispatcher));
                Console.Out.WriteLine();
            }
        }

        //
        // Private methods
        //
        /// <summary>Returns the scanner state name.</summary>
        protected internal virtual string GetScannerStateName(int state)
        {

            switch (state) {
                case SCANNER_STATE_DOCTYPE: return "SCANNER_STATE_DOCTYPE";
                case SCANNER_STATE_ROOT_ELEMENT: return "SCANNER_STATE_ROOT_ELEMENT";
                case SCANNER_STATE_START_OF_MARKUP: return "SCANNER_STATE_START_OF_MARKUP";
                case SCANNER_STATE_COMMENT: return "SCANNER_STATE_COMMENT";
                case SCANNER_STATE_PI: return "SCANNER_STATE_PI";
                case SCANNER_STATE_CONTENT: return "SCANNER_STATE_CONTENT";
                case SCANNER_STATE_REFERENCE: return "SCANNER_STATE_REFERENCE";
                case SCANNER_STATE_END_OF_INPUT: return "SCANNER_STATE_END_OF_INPUT";
                case SCANNER_STATE_TERMINATED: return "SCANNER_STATE_TERMINATED";
                case SCANNER_STATE_CDATA: return "SCANNER_STATE_CDATA";
                case SCANNER_STATE_TEXT_DECL: return "SCANNER_STATE_TEXT_DECL";
            }

            return "??? ("+state+')';
        }

        // getScannerStateName(int):String
        /// <summary>Returns the dispatcher name.</summary>
        public virtual string GetDispatcherName(Dispatcher dispatcher)
        {

            if (DEBUG_DISPATCHER) {
                if (dispatcher != null) {
                    string name = dispatcher.GetType().Name;
                    int index = name.LastIndexOf('.');
                    if (index != -1) {
                        name = name.Substring(index + 1);
                        index = name.LastIndexOf('$');
                        if (index != -1) {
                            name = name.Substring(index + 1);
                        }
                    }
                    return name;
                }
            }
            return "null";
        }

        // getDispatcherName():String
        
        //
        // Classes
        //
        /// <summary>
        /// Element stack. This stack operates without synchronization, error
        /// checking, and it re-uses objects instead of throwing popped items
        /// away.
        /// </summary>
        protected internal class ElementStack
        {
            //
            // Data
            //
            /// <summary>The stack data.</summary>
            protected internal QName[] fElements;

            /// <summary>The size of the stack.</summary>
            protected internal int fSize;

            //
            // Constructors
            //
            /// <summary>Default constructor.</summary>
            public ElementStack()
            {
                fElements = new QName[10];
                for (int i = 0; i < fElements.Length; i++) {
                    fElements[i] = new QName();
                }
            }

            // <init>()
            
            //
            // Public methods
            //
            /// <summary>
            /// Pushes an element on the stack.
            ///
            /// <strong>Note:</strong> The QName values are copied into the
            /// stack. In other words, the caller does <em>not</em> orphan
            /// the element to the stack. Also, the QName object returned
            /// is <em>not</em> orphaned to the caller. It should be
            /// considered read-only.
            /// </summary>
            /// <param name="element">The element to push onto the stack.</param>
            /// <returns>Returns the actual QName object that stores the</returns>
            public virtual QName PushElement(QName element)
            {
                if (fSize == fElements.Length) {
                    QName[] array = new QName[fElements.Length * 2];
                    Array.Copy(fElements, 0, array, 0, fSize);
                    fElements = array;
                    for (int i = fSize; i < fElements.Length; i++) {
                        fElements[i] = new QName();
                    }
                }
                fElements[fSize].SetValues(element);
                return fElements[fSize++];
            }

            // pushElement(QName):QName
            /// <summary>
            /// Pops an element off of the stack by setting the values of
            /// the specified QName.
            ///
            /// <strong>Note:</strong> The object returned is <em>not</em>
            /// orphaned to the caller. Therefore, the caller should consider
            /// the object to be read-only.
            /// </summary>
            public virtual void PopElement(QName element)
            {
                element.SetValues(fElements[--fSize]);
            }

            // popElement(QName)
            /// <summary>Clears the stack without throwing away existing QName objects.</summary>
            public virtual void Clear()
            {
                fSize = 0;
            }

            // clear()
        }

        // class ElementStack
        /// <summary>
        /// This interface defines an XML "event" dispatching model. Classes
        /// that implement this interface are responsible for scanning parts
        /// of the XML document and dispatching callbacks.
        /// </summary>
        // PORT: Java uses this protected internal type in public member signatures; C# needs the same access.
        public interface Dispatcher
        {
            //
            // Dispatcher methods
            //
            /// <summary>Dispatch an XML "event".</summary>
            /// <param name="complete">true if this dispatcher is intended to scan and dispatch as much as possible</param>
            /// <returns>true if there is more to dispatch either from this or another dispatcher.</returns>
            /// <exception cref="IOException">on i/o error</exception>
            /// <exception cref="XNIException">on parse error</exception>
            bool Dispatch(bool complete);
        }

        // interface Dispatcher
        /// <summary>Dispatcher to handle content scanning.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class FragmentContentDispatcher : Dispatcher
        {
            private readonly XMLDocumentFragmentScannerImpl outer;

            protected internal FragmentContentDispatcher(XMLDocumentFragmentScannerImpl outer)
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
            public virtual bool Dispatch(bool complete)
            {
                try {
                    bool again;
                    do {
                        again = false;
                        switch (outer.fScannerState) {
                            case SCANNER_STATE_CONTENT: {
                                if (outer.fEntityScanner.SkipChar('<')) {
                                    outer.SetScannerState(SCANNER_STATE_START_OF_MARKUP);
                                    again = true;
                                }
                                else if (outer.fEntityScanner.SkipChar('&')) {
                                    outer.SetScannerState(SCANNER_STATE_REFERENCE);
                                    again = true;
                                }
                                else {
                                    do {
                                        int c = outer.ScanContent();
                                        if (c == '<') {
                                            outer.fEntityScanner.ScanChar();
                                            outer.SetScannerState(SCANNER_STATE_START_OF_MARKUP);
                                            break;
                                        }
                                        else if (c == '&') {
                                            outer.fEntityScanner.ScanChar();
                                            outer.SetScannerState(SCANNER_STATE_REFERENCE);
                                            break;
                                        }
                                        else if (c != -1 && outer.IsInvalidLiteral(c)) {
                                            if (XMLChar.IsHighSurrogate(c)) {
                                                // special case: surrogates
                                                outer.fStringBuffer.Clear();
                                                if (outer.ScanSurrogates(outer.fStringBuffer)) {
                                                    // call handler
                                                    if (outer.fDocumentHandler != null) {
                                                        outer.fDocumentHandler.Characters(outer.fStringBuffer, null);
                                                    }
                                                }
                                            }
                                            else {
                                                outer.ReportFatalError("InvalidCharInContent",
                                                                 new object[] {
                                                    JavaInteger.ToString(c, 16)});
                                                outer.fEntityScanner.ScanChar();
                                            }
                                        }
                                    } while (complete);
                                }
                                break;
                            }
                            case SCANNER_STATE_START_OF_MARKUP: {
                                outer.fMarkupDepth++;
                                if (outer.fEntityScanner.SkipChar('/')) {
                                    if (outer.ScanEndElement() == 0) {
                                        if (ElementDepthIsZeroHook()) {
                                            return true;
                                        }
                                    }
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                }
                                else if (outer.IsValidNameStartChar(outer.fEntityScanner.PeekChar())) {
                                    outer.ScanStartElement();
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                }
                                else if (outer.fEntityScanner.SkipChar('!')) {
                                    if (outer.fEntityScanner.SkipChar('-')) {
                                        if (!outer.fEntityScanner.SkipChar('-')) {
                                            outer.ReportFatalError("InvalidCommentStart",
                                                             null);
                                        }
                                        outer.SetScannerState(SCANNER_STATE_COMMENT);
                                        again = true;
                                    }
                                    else if (outer.fEntityScanner.SkipString("[CDATA[")) {
                                        outer.SetScannerState(SCANNER_STATE_CDATA);
                                        again = true;
                                    }
                                    else if (!ScanForDoctypeHook()) {
                                        outer.ReportFatalError("MarkupNotRecognizedInContent",
                                                         null);
                                    }
                                }
                                else if (outer.fEntityScanner.SkipChar('?')) {
                                    outer.SetScannerState(SCANNER_STATE_PI);
                                    again = true;
                                }
                                else if (outer.IsValidNameStartHighSurrogate(outer.fEntityScanner.PeekChar())) {
                                    outer.ScanStartElement();
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                }
                                else {
                                    outer.ReportFatalError("MarkupNotRecognizedInContent",
                                                     null);
                                    outer.SetScannerState(SCANNER_STATE_CONTENT);
                                }
                                break;
                            }
                            case SCANNER_STATE_COMMENT: {
                                outer.ScanComment();
                                outer.SetScannerState(SCANNER_STATE_CONTENT);
                                break;
                            }
                            case SCANNER_STATE_PI: {
                                outer.ScanPI();
                                outer.SetScannerState(SCANNER_STATE_CONTENT);
                                break;
                            }
                            case SCANNER_STATE_CDATA: {
                                outer.ScanCDATASection(complete);
                                outer.SetScannerState(SCANNER_STATE_CONTENT);
                                break;
                            }
                            case SCANNER_STATE_REFERENCE: {
                                outer.fMarkupDepth++;
                                // NOTE: We need to set the state beforehand
                                //       because the XMLEntityHandler#startEntity
                                //       callback could set the state to
                                //       SCANNER_STATE_TEXT_DECL and we don't want
                                //       to override that scanner state.
                                outer.SetScannerState(SCANNER_STATE_CONTENT);
                                if (outer.fEntityScanner.SkipChar('#')) {
                                    outer.ScanCharReference();
                                }
                                else {
                                    outer.ScanEntityReference();
                                }
                                break;
                            }
                            case SCANNER_STATE_TEXT_DECL: {
                                // scan text decl
                                if (outer.fEntityScanner.SkipString("<?xml")) {
                                    outer.fMarkupDepth++;
                                    // NOTE: special case where entity starts with a PI
                                    //       whose name starts with "xml" (e.g. "xmlfoo")
                                    if (outer.IsValidNameChar(outer.fEntityScanner.PeekChar())) {
                                        outer.fStringBuffer.Clear();
                                        outer.fStringBuffer.Append("xml");
                                        if (outer.fNamespaces) {
                                            while (outer.IsValidNCName(outer.fEntityScanner.PeekChar())) {
                                                outer.fStringBuffer.Append((char)outer.fEntityScanner.ScanChar());
                                            }
                                        }
                                        else {
                                            while (outer.IsValidNameChar(outer.fEntityScanner.PeekChar())) {
                                                outer.fStringBuffer.Append((char)outer.fEntityScanner.ScanChar());
                                            }
                                        }
                                        string target = outer.fSymbolTable.AddSymbol(outer.fStringBuffer.ch, outer.fStringBuffer.offset, outer.fStringBuffer.length);
                                        outer.ScanPIData(target, outer.fTempString);
                                    }

                                    // standard text declaration
                                    else {
                                        outer.ScanXMLDeclOrTextDecl(true);
                                    }
                                }
                                // now that we've straightened out the readers, we can read in chunks:
                                outer.fEntityManager.fCurrentEntity.mayReadChunks = true;
                                outer.SetScannerState(SCANNER_STATE_CONTENT);
                                break;
                            }
                            case SCANNER_STATE_ROOT_ELEMENT: {
                                if (ScanRootElementHook()) {
                                    return true;
                                }
                                outer.SetScannerState(SCANNER_STATE_CONTENT);
                                break;
                            }
                            case SCANNER_STATE_DOCTYPE: {
                                outer.ReportFatalError("DoctypeIllegalInContent",
                                                 null);
                                outer.SetScannerState(SCANNER_STATE_CONTENT);
                            }
                                break; // PORT: Java falls out of the switch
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
                catch (EndOfStreamException e) {
                    EndOfFileHook(e);
                    return false;
                }

                return true;
            }

            // dispatch(boolean):boolean
            
            //
            // Protected methods
            //
            
            // hooks
            
            // NOTE: These hook methods are added so that the full document
            //       scanner can share the majority of code with this class.
            /// <summary>
            /// Scan for DOCTYPE hook. This method is a hook for subclasses
            /// to add code to handle scanning for the "DOCTYPE" string
            /// after the string <c>&lt;!</c> has been scanned.
            /// </summary>
            /// <returns>true if the "DOCTYPE" was scanned; false if "DOCTYPE" was not scanned</returns>
            protected internal virtual bool ScanForDoctypeHook()
            {
                return false;
            }

            // scanForDoctypeHook():boolean
            /// <summary>
            /// Element depth iz zero. This method is a hook for subclasses
            /// to add code to handle when the element depth hits zero. When
            /// scanning a document fragment, an element depth of zero is
            /// normal. However, when scanning a full XML document, the
            /// scanner must handle the trailing miscellaneous section of
            /// the document after the end of the document's root element.
            /// </summary>
            /// <returns>
            /// True if the caller should stop and return true which
            ///          allows the scanner to switch to a new scanning
            ///          dispatcher. A return value of false indicates that
            ///          the content dispatcher should continue as normal.
            /// </returns>
            protected internal virtual bool ElementDepthIsZeroHook()
            {
                return false;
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
            protected internal virtual bool ScanRootElementHook()
            {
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
            protected internal virtual void EndOfFileHook(EndOfStreamException e)
            {

                // NOTE: An end of file is only only an error if we were
                //       in the middle of scanning some markup. -Ac
                if (outer.fMarkupDepth != 0) {
                    outer.ReportFatalError("PrematureEOF", null);
                }
            }

            // endOfFileHook()
        }

        // class FragmentContentDispatcher
    }
}
