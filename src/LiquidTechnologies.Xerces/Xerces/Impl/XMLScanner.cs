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
// (org/apache/xerces/impl/XMLScanner.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class is responsible for holding scanning methods common to
    /// scanning the XML document structure and content as well as the DTD
    /// structure and content. Both XMLDocumentScanner and XMLDTDScanner inherit
    /// from this base class.
    ///
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://xml.org/sax/features/namespaces</li>
    ///  <li>http://apache.org/xml/features/scanner/notify-char-refs</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-manager</li>
    /// </ul>
    /// </summary>
    public abstract class XMLScanner : XMLComponent
    {
        //
        // Constants
        //
        
        // feature identifiers
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: namespaces.</summary>
        protected internal static readonly string NAMESPACES = Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE;

        /// <summary>Feature identifier: notify character references.</summary>
        protected internal static readonly string NOTIFY_CHAR_REFS = Constants.XERCES_FEATURE_PREFIX + Constants.NOTIFY_CHAR_REFS_FEATURE;

        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: entity manager.</summary>
        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        // debugging
        /// <summary>Debug attribute normalization.</summary>
        protected internal static readonly bool DEBUG_ATTR_NORMALIZATION = false;

        //
        // Data
        //
        
        
        // features
        /// <summary>
        /// Validation. This feature identifier is:
        /// http://xml.org/sax/features/validation
        /// </summary>
        protected internal bool fValidation = false;

        /// <summary>Namespaces.</summary>
        protected internal bool fNamespaces;

        /// <summary>Character references notification.</summary>
        protected internal bool fNotifyCharRefs = false;

        /// <summary>Internal parser-settings feature</summary>
        protected internal bool fParserSettings = true;

        // properties
        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>Error reporter.</summary>
        protected internal XMLErrorReporter fErrorReporter;

        /// <summary>Entity manager.</summary>
        protected internal XMLEntityManager fEntityManager;

        // protected data
        /// <summary>Entity scanner.</summary>
        protected internal XMLEntityScanner fEntityScanner;

        /// <summary>Entity depth.</summary>
        protected internal int fEntityDepth;

        /// <summary>Literal value of the last character refence scanned.</summary>
        protected internal string fCharRefLiteral = null;

        /// <summary>Scanning attribute.</summary>
        protected internal bool fScanningAttribute;

        /// <summary>Report entity boundary.</summary>
        protected internal bool fReportEntity;

        // symbols
        /// <summary>Symbol: "version".</summary>
        protected internal const string fVersionSymbol = "version";

        /// <summary>Symbol: "encoding".</summary>
        protected internal const string fEncodingSymbol = "encoding";

        /// <summary>Symbol: "standalone".</summary>
        protected internal const string fStandaloneSymbol = "standalone";

        /// <summary>Symbol: "amp".</summary>
        protected internal const string fAmpSymbol = "amp";

        /// <summary>Symbol: "lt".</summary>
        protected internal const string fLtSymbol = "lt";

        /// <summary>Symbol: "gt".</summary>
        protected internal const string fGtSymbol = "gt";

        /// <summary>Symbol: "quot".</summary>
        protected internal const string fQuotSymbol = "quot";

        /// <summary>Symbol: "apos".</summary>
        protected internal const string fAposSymbol = "apos";

        // temporary variables
        
        // NOTE: These objects are private to help prevent accidental modification
        //       of values by a subclass. If there were protected *and* the sub-
        //       modified the values, it would be difficult to track down the real
        //       cause of the bug. By making these private, we avoid this
        //       possibility.
        /// <summary>String.</summary>
        private readonly XMLString fString = new XMLString();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer2 = new XMLStringBuffer();

        /// <summary>String buffer.</summary>
        private readonly XMLStringBuffer fStringBuffer3 = new XMLStringBuffer();

        // temporary location for Resource identification information.
        protected internal readonly XMLResourceIdentifierImpl fResourceIdentifier = new XMLResourceIdentifierImpl();

        //
        // XMLComponent methods
        //
        public virtual void Reset(XMLComponentManager componentManager)
        {

            try {
                fParserSettings = componentManager.GetFeature(PARSER_SETTINGS);
            } catch (XMLConfigurationException) {
                fParserSettings = true;
            }

            if (!fParserSettings) {
                // parser settings have not been changed
                Init();
                return;
            }

            // Xerces properties
            fSymbolTable = (SymbolTable)componentManager.GetProperty(SYMBOL_TABLE);
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);
            fEntityManager = (XMLEntityManager)componentManager.GetProperty(ENTITY_MANAGER);

            // sax features
            try {
                fValidation = componentManager.GetFeature(VALIDATION);
            }
            catch (XMLConfigurationException) {
                fValidation = false;
            }
            try {
                fNamespaces = componentManager.GetFeature(NAMESPACES);
            }
            catch (XMLConfigurationException) {
                fNamespaces = true;
            }
            try {
                fNotifyCharRefs = componentManager.GetFeature(NOTIFY_CHAR_REFS);
            }
            catch (XMLConfigurationException) {
                fNotifyCharRefs = false;
            }

            Init();
        }

        // reset(XMLComponentManager)
        /// <summary>Sets the value of a property during parsing.</summary>
        /// <param name="propertyId"></param>
        /// <param name="value"></param>
        public virtual void SetProperty(string propertyId, object value)
        {

            // Xerces properties
            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.SYMBOL_TABLE_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.SYMBOL_TABLE_PROPERTY, StringComparison.Ordinal)) {
                    fSymbolTable = (SymbolTable)value;
                }
                else if (suffixLength == Constants.ERROR_REPORTER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ERROR_REPORTER_PROPERTY, StringComparison.Ordinal)) {
                    fErrorReporter = (XMLErrorReporter)value;
                }
                else if (suffixLength == Constants.ENTITY_MANAGER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ENTITY_MANAGER_PROPERTY, StringComparison.Ordinal)) {
                    fEntityManager = (XMLEntityManager)value;
                }
            }
        }

        // setProperty(String,Object)
        
        /*
        * Sets the feature of the scanner.
        */
        public virtual void SetFeature(string featureId, bool value)
        {

            if (VALIDATION.Equals(featureId, StringComparison.Ordinal)) {
                fValidation = value;
            } else if (NOTIFY_CHAR_REFS.Equals(featureId, StringComparison.Ordinal)) {
                fNotifyCharRefs = value;
            }
        }

        /*
        * Gets the state of the feature of the scanner.
        */
        public virtual bool GetFeature(string featureId)
        {

            if (VALIDATION.Equals(featureId, StringComparison.Ordinal)) {
                return fValidation;
            } else if (NOTIFY_CHAR_REFS.Equals(featureId, StringComparison.Ordinal)) {
                return fNotifyCharRefs;
            }
            throw new XMLConfigurationException(XMLConfigurationException.NOT_RECOGNIZED, featureId);
        }

        //
        // Protected methods
        //
        
        // anybody calling this had better have set Symtoltable!
        protected internal virtual void Reset()
        {
            Init();

            // DTD preparsing defaults:
            fValidation = true;
            fNotifyCharRefs = false;
        }

        // common scanning methods
        /// <summary>
        /// Scans an XML or text declaration.
        /// <pre>
        /// <c>[23] XMLDecl ::= '&lt;?xml' VersionInfo EncodingDecl? SDDecl? S? '?&gt;'
        /// [24] VersionInfo ::= S 'version' Eq (' VersionNum ' | " VersionNum ")
        /// [80] EncodingDecl ::= S 'encoding' Eq ('"' EncName '"' |  "'" EncName "'" )
        /// [81] EncName ::= [A-Za-z] ([A-Za-z0-9._] | '-')*
        /// [32] SDDecl ::= S 'standalone' Eq (("'" ('yes' | 'no') "'")
        ///                 | ('"' ('yes' | 'no') '"'))
        ///
        /// [77] TextDecl ::= '&lt;?xml' VersionInfo? EncodingDecl S? '?&gt;'</c>
        /// </pre>
        /// <strong>Note:</strong> This method uses fString, anything in it at
        /// the time of calling is lost.
        /// </summary>
        /// <param name="scanningTextDecl">
        /// True if a text declaration is to
        ///                         be scanned instead of an XML
        ///                         declaration.
        /// </param>
        /// <param name="pseudoAttributeValues">
        /// An array of size 3 to return the version,
        ///                         encoding and standalone pseudo attribute values
        ///                         (in that order).
        /// </param>
        protected internal virtual void ScanXMLDeclOrTextDecl(bool scanningTextDecl, string[] pseudoAttributeValues)
        {

            // pseudo-attribute values
            string version = null;
            string encoding = null;
            string standalone = null;

            // scan pseudo-attributes
            const int STATE_VERSION = 0;
            const int STATE_ENCODING = 1;
            const int STATE_STANDALONE = 2;
            const int STATE_DONE = 3;
            int state = STATE_VERSION;

            bool dataFoundForTarget = false;
            bool sawSpace = fEntityScanner.SkipDeclSpaces();
            // since pseudoattributes are *not* attributes,
            // their quotes don't need to be preserved in external parameter entities.
            // the XMLEntityScanner#scanLiteral method will continue to
            // emit -1 in such cases when it finds a quote; this is
            // fine for other methods that parse scanned entities,
            // but not for the scanning of pseudoattributes.  So,
            // temporarily, we must mark the current entity as not being "literal"
            XMLEntityManager.ScannedEntity currEnt = fEntityManager.CurrentEntity;
            bool currLiteral = currEnt.literal;
            currEnt.literal = false;
            while (fEntityScanner.PeekChar() != '?') {
                dataFoundForTarget = true;
                string name = ScanPseudoAttribute(scanningTextDecl, fString);
                switch (state) {
                    case STATE_VERSION: {
                        if (name == fVersionSymbol) {
                            if (!sawSpace) {
                                ReportFatalError(scanningTextDecl
                                           ? "SpaceRequiredBeforeVersionInTextDecl"
                                           : "SpaceRequiredBeforeVersionInXMLDecl",
                                                 null);
                            }
                            version = fString.ToString();
                            state = STATE_ENCODING;
                            if (!VersionSupported(version)) {
                                ReportFatalError(VersionNotSupportedKey,
                                                 new object[]{version});
                            }
                        }
                        else if (name == fEncodingSymbol) {
                            if (!scanningTextDecl) {
                                ReportFatalError("VersionInfoRequired", null);
                            }
                            if (!sawSpace) {
                                ReportFatalError(scanningTextDecl
                                          ? "SpaceRequiredBeforeEncodingInTextDecl"
                                          : "SpaceRequiredBeforeEncodingInXMLDecl",
                                                 null);
                            }
                            encoding = fString.ToString();
                            state = scanningTextDecl ? STATE_DONE : STATE_STANDALONE;
                        }
                        else {
                            if (scanningTextDecl) {
                                ReportFatalError("EncodingDeclRequired", null);
                            }
                            else {
                                ReportFatalError("VersionInfoRequired", null);
                            }
                        }
                        break;
                    }
                    case STATE_ENCODING: {
                        if (name == fEncodingSymbol) {
                            if (!sawSpace) {
                                ReportFatalError(scanningTextDecl
                                          ? "SpaceRequiredBeforeEncodingInTextDecl"
                                          : "SpaceRequiredBeforeEncodingInXMLDecl",
                                                 null);
                            }
                            encoding = fString.ToString();
                            state = scanningTextDecl ? STATE_DONE : STATE_STANDALONE;
                            // TODO: check encoding name; set encoding on
                            //       entity scanner
                        }
                        else if (!scanningTextDecl && name == fStandaloneSymbol) {
                            if (!sawSpace) {
                                ReportFatalError("SpaceRequiredBeforeStandalone",
                                                 null);
                            }
                            standalone = fString.ToString();
                            state = STATE_DONE;
                            if (!standalone.Equals("yes", StringComparison.Ordinal) && !standalone.Equals("no", StringComparison.Ordinal)) {
                                ReportFatalError("SDDeclInvalid", new object[] {standalone});
                            }
                        }
                        else {
                            ReportFatalError("EncodingDeclRequired", null);
                        }
                        break;
                    }
                    case STATE_STANDALONE: {
                        if (name == fStandaloneSymbol) {
                            if (!sawSpace) {
                                ReportFatalError("SpaceRequiredBeforeStandalone",
                                                 null);
                            }
                            standalone = fString.ToString();
                            state = STATE_DONE;
                            if (!standalone.Equals("yes", StringComparison.Ordinal) && !standalone.Equals("no", StringComparison.Ordinal)) {
                                ReportFatalError("SDDeclInvalid", new object[] {standalone});
                            }
                        }
                        else {
                            ReportFatalError("EncodingDeclRequired", null);
                        }
                        break;
                    }
                    default: {
                        ReportFatalError("NoMorePseudoAttributes", null);
                    }
                        break; // PORT: Java falls out of the switch
                }
                sawSpace = fEntityScanner.SkipDeclSpaces();
            }
            // restore original literal value
            if(currLiteral)
                currEnt.literal = true;
            // REVISIT: should we remove this error reporting?
            if (scanningTextDecl && state != STATE_DONE) {
                ReportFatalError("MorePseudoAttributes", null);
            }

            // If there is no data in the xml or text decl then we fail to report error
            // for version or encoding info above.
            if (scanningTextDecl) {
                if (!dataFoundForTarget && encoding == null) {
                    ReportFatalError("EncodingDeclRequired", null);
                }
            }
            else {
                if (!dataFoundForTarget && version == null) {
                    ReportFatalError("VersionInfoRequired", null);
                }
            }

            // end
            if (!fEntityScanner.SkipChar('?')) {
                ReportFatalError("XMLDeclUnterminated", null);
            }
            if (!fEntityScanner.SkipChar('>')) {
                ReportFatalError("XMLDeclUnterminated", null);

            }

            // fill in return array
            pseudoAttributeValues[0] = version;
            pseudoAttributeValues[1] = encoding;
            pseudoAttributeValues[2] = standalone;
        }

        // scanXMLDeclOrTextDecl(boolean)
        /// <summary>Scans a pseudo attribute.</summary>
        /// <param name="scanningTextDecl">
        /// True if scanning this pseudo-attribute for a
        ///                         TextDecl; false if scanning XMLDecl. This
        ///                         flag is needed to report the correct type of
        ///                         error.
        /// </param>
        /// <param name="value">
        /// The string to fill in with the attribute
        ///                         value.
        /// </param>
        /// <returns>
        /// The name of the attribute
        ///
        /// <strong>Note:</strong> This method uses fStringBuffer2, anything in it
        /// at the time of calling is lost.
        /// </returns>
        public virtual string ScanPseudoAttribute(bool scanningTextDecl, XMLString value)
        {

            // REVISIT: This method is used for generic scanning of
            // pseudo attributes, but since there are only three such
            // attributes: version, encoding, and standalone there are
            // for performant ways of scanning them. Every decl must
            // have a version, and in TextDecls this version must
            // be followed by an encoding declaration. Also the
            // methods we invoke on the scanners allow non-ASCII
            // characters to be parsed in the decls, but since
            // we don't even know what the actual encoding of the
            // document is until we scan the encoding declaration
            // you cannot reliably read any characters outside
            // of the ASCII range here. -- mrglavas
            string name = ScanPseudoAttributeName();
            XMLEntityManager.Print(fEntityManager.CurrentEntity);
            if (name == null) {
                ReportFatalError("PseudoAttrNameExpected", null);
            }
            fEntityScanner.SkipDeclSpaces();
            if (!fEntityScanner.SkipChar('=')) {
                ReportFatalError(scanningTextDecl ? "EqRequiredInTextDecl"
                                 : "EqRequiredInXMLDecl", new object[]{name});
            }
            fEntityScanner.SkipDeclSpaces();
            int quote = fEntityScanner.PeekChar();
            if (quote != '\'' && quote != '"') {
                ReportFatalError(scanningTextDecl ? "QuoteRequiredInTextDecl"
                                 : "QuoteRequiredInXMLDecl" , new object[]{name});
            }
            fEntityScanner.ScanChar();
            int c = fEntityScanner.ScanLiteral(quote, value);
            if (c != quote) {
                fStringBuffer2.Clear();
                do {
                    fStringBuffer2.Append(value);
                    if (c != -1) {
                        if (c == '&' || c == '%' || c == '<' || c == ']') {
                            fStringBuffer2.Append((char)fEntityScanner.ScanChar());
                        }
                        // REVISIT: Even if you could reliably read non-ASCII chars
                        // why bother scanning for surrogates here? Only ASCII chars
                        // match the productions in XMLDecls and TextDecls. -- mrglavas
                        else if (XMLChar.IsHighSurrogate(c)) {
                            ScanSurrogates(fStringBuffer2);
                        }
                        else if (IsInvalidLiteral(c)) {
                            string key = scanningTextDecl
                                ? "InvalidCharInTextDecl" : "InvalidCharInXMLDecl";
                            ReportFatalError(key,
                                           new object[] {JavaInteger.ToString(c, 16)});
                            fEntityScanner.ScanChar();
                        }
                    }
                    c = fEntityScanner.ScanLiteral(quote, value);
                } while (c != quote);
                fStringBuffer2.Append(value);
                value.SetValues(fStringBuffer2);
            }
            if (!fEntityScanner.SkipChar(quote)) {
                ReportFatalError(scanningTextDecl ? "CloseQuoteMissingInTextDecl"
                                 : "CloseQuoteMissingInXMLDecl",
                                 new object[]{name});
            }

            // return
            return name;
        }

        // scanPseudoAttribute(XMLString):String
        /// <summary>
        /// Scans the name of a pseudo attribute. The only legal names
        /// in XML 1.0/1.1 documents are 'version', 'encoding' and 'standalone'.
        /// </summary>
        /// <returns>
        /// the name of the pseudo attribute or <c>null</c>
        /// if a legal pseudo attribute name could not be scanned.
        /// </returns>
        private string ScanPseudoAttributeName()
        {
            int ch = fEntityScanner.PeekChar();
            switch (ch) {
                case 'v':
                    if (fEntityScanner.SkipString(fVersionSymbol)) {
                        return fVersionSymbol;
                    }
                    break;
                case 'e':
                    if (fEntityScanner.SkipString(fEncodingSymbol)) {
                        return fEncodingSymbol;
                    }
                    break;
                case 's':
                    if (fEntityScanner.SkipString(fStandaloneSymbol)) {
                        return fStandaloneSymbol;
                    }
                    break;
            }
            return null;
        }

        // scanPseudoAttributeName()
        /// <summary>
        /// Scans a processing instruction.
        /// <pre>
        /// [16] PI ::= '&lt;?' PITarget (S (Char* - (Char* '?>' Char*)))? '?>'
        /// [17] PITarget ::= Name - (('X' | 'x') ('M' | 'm') ('L' | 'l'))
        /// </pre>
        ///
        /// <strong>Note:</strong> This method uses fString, anything in it
        /// at the time of calling is lost.
        ///
        /// </summary>
        protected internal virtual void ScanPI()
        {

            // target
            fReportEntity = false;
            string target = null;
            if(fNamespaces) {
                target = fEntityScanner.ScanNCName();
            } else {
                target = fEntityScanner.ScanName();
            }
            if (target == null) {
                ReportFatalError("PITargetRequired", null);
            }

            // scan data
            ScanPIData(target, fString);
            fReportEntity = true;
        }

        // scanPI()
        /// <summary>
        /// Scans a processing data. This is needed to handle the situation
        /// where a document starts with a processing instruction whose
        /// target name <em>starts with</em> "xml". (e.g. xmlfoo)
        ///
        ///
        /// <strong>Note:</strong> This method uses fStringBuffer, anything in it
        /// at the time of calling is lost.
        ///
        /// </summary>
        /// <param name="target">the PI target</param>
        /// <param name="data">the string to fill in with the data</param>
        protected internal virtual void ScanPIData(string target, XMLString data)
        {

            // check target
            if (target.Length == 3) {
                char c0 = char.ToLowerInvariant(target[0]);
                char c1 = char.ToLowerInvariant(target[1]);
                char c2 = char.ToLowerInvariant(target[2]);
                if (c0 == 'x' && c1 == 'm' && c2 == 'l') {
                    ReportFatalError("ReservedPITarget", null);
                }
            }

            // spaces
            if (!fEntityScanner.SkipSpaces()) {
                if (fEntityScanner.SkipString("?>")) {
                    // we found the end, there is no data
                    data.Clear();
                    return;
                }
                else {
                    if(fNamespaces && fEntityScanner.PeekChar() == ':') {
                        fEntityScanner.ScanChar();
                        XMLStringBuffer colonName = new XMLStringBuffer(target);
                        colonName.Append(':');
                        string str = fEntityScanner.ScanName();
                        if (str != null)
                            colonName.Append(str);
                        ReportFatalError("ColonNotLegalWithNS", new object[] {colonName.ToString()});
                        fEntityScanner.SkipSpaces();
                    } else {
                        // if there is data there should be some space
                        ReportFatalError("SpaceRequiredInPI", null);
                    }
                }
            }

            fStringBuffer.Clear();
            // data
            if (fEntityScanner.ScanData("?>", fStringBuffer)) {
                do {
                    int c = fEntityScanner.PeekChar();
                    if (c != -1) {
                        if (XMLChar.IsHighSurrogate(c)) {
                            ScanSurrogates(fStringBuffer);
                        }
                        else if (IsInvalidLiteral(c)) {
                            ReportFatalError("InvalidCharInPI",
                                             new object[]{JavaInteger.ToHexString(c)});
                            fEntityScanner.ScanChar();
                        }
                    }
                } while (fEntityScanner.ScanData("?>", fStringBuffer));
            }
            data.SetValues(fStringBuffer);
        }

        // scanPIData(String,XMLString)
        /// <summary>
        /// Scans a comment.
        /// <pre>
        /// [15] Comment ::= '&lt;!--' ((Char - '-') | ('-' (Char - '-')))* '-->'
        /// </pre>
        ///
        /// <strong>Note:</strong> Called after scanning past '&lt;!--'
        /// <strong>Note:</strong> This method uses fString, anything in it
        /// at the time of calling is lost.
        ///
        /// </summary>
        /// <param name="text">the buffer to fill in with the text</param>
        protected internal virtual void ScanComment(XMLStringBuffer text)
        {

            // text
            // REVISIT: handle invalid character, eof
            text.Clear();
            while (fEntityScanner.ScanData("--", text)) {
                int c = fEntityScanner.PeekChar();
                if (c != -1) {
                    if (XMLChar.IsHighSurrogate(c)) {
                        ScanSurrogates(text);
                    }
                    else if (IsInvalidLiteral(c)) {
                        ReportFatalError("InvalidCharInComment",
                                         new object[] { JavaInteger.ToHexString(c) });
                        fEntityScanner.ScanChar();
                    }
                }
            }
            if (!fEntityScanner.SkipChar('>')) {
                ReportFatalError("DashDashInComment", null);
            }
        }

        // scanComment()
        /// <summary>
        /// Scans an attribute value and normalizes whitespace converting all
        /// whitespace characters to space characters.
        ///
        /// <c>[10] AttValue ::= '"' ([^&lt;&amp;"] | Reference)* '"' | "'" ([^&lt;&amp;'] | Reference)* "'"</c>
        /// </summary>
        /// <param name="value">the XMLString to fill in with the value</param>
        /// <param name="nonNormalizedValue">the XMLString to fill in with the non-normalized value</param>
        /// <param name="atName">the name of the attribute being parsed (for error msgs)</param>
        /// <param name="checkEntities">
        /// true if undeclared entities should be reported as VC violation,
        ///                      false if undeclared entities should be reported as WFC violation.
        /// </param>
        /// <param name="eleName">the name of element to which this attribute belongs</param>
        /// <returns>true if the non-normalized and normalized value are the same</returns>
        protected internal virtual bool ScanAttributeValue(XMLString value, XMLString nonNormalizedValue, string atName, bool checkEntities, string eleName)
        {
            // quote
            int quote = fEntityScanner.PeekChar();
            if (quote != '\'' && quote != '"') {
                ReportFatalError("OpenQuoteExpected", new object[]{eleName,atName});
            }

            fEntityScanner.ScanChar();
            int entityDepth = fEntityDepth;

            int c = fEntityScanner.ScanLiteral(quote, value);
            if (DEBUG_ATTR_NORMALIZATION) {
                Console.Out.WriteLine("** scanLiteral -> \""
                                   + value.ToString() + "\"");
            }

            int fromIndex = 0;
            if (c == quote && (fromIndex = IsUnchangedByNormalization(value)) == -1) {
                /** Both the non-normalized and normalized attribute values are equal. **/
                nonNormalizedValue.SetValues(value);
                int cquote1 = fEntityScanner.ScanChar();
                if (cquote1 != quote) {
                    ReportFatalError("CloseQuoteExpected", new object[]{eleName,atName});
                }
                return true;
            }
            fStringBuffer2.Clear();
            fStringBuffer2.Append(value);
            NormalizeWhitespace(value, fromIndex);
            if (DEBUG_ATTR_NORMALIZATION) {
                Console.Out.WriteLine("** normalizeWhitespace -> \""
                                   + value.ToString() + "\"");
            }
            if (c != quote) {
                fScanningAttribute = true;
                fStringBuffer.Clear();
                do {
                    fStringBuffer.Append(value);
                    if (DEBUG_ATTR_NORMALIZATION) {
                        Console.Out.WriteLine("** value2: \""
                                           + fStringBuffer.ToString() + "\"");
                    }
                    if (c == '&') {
                        fEntityScanner.SkipChar('&');
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append('&');
                        }
                        if (fEntityScanner.SkipChar('#')) {
                            if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append('#');
                            }
                            int ch = ScanCharReferenceValue(fStringBuffer, fStringBuffer2);
                            if (ch != -1) {
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value3: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                        }
                        else {
                            string entityName = fEntityScanner.ScanName();
                            if (entityName == null) {
                                ReportFatalError("NameRequiredInReference", null);
                            }
                            else if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append(entityName);
                            }
                            if (!fEntityScanner.SkipChar(';')) {
                                ReportFatalError("SemicolonRequiredInReference",
                                                 new object []{entityName});
                            }
                            else if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append(';');
                            }
                            if (entityName == fAmpSymbol) {
                                fStringBuffer.Append('&');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value5: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fAposSymbol) {
                                fStringBuffer.Append('\'');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value7: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fLtSymbol) {
                                fStringBuffer.Append('<');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** value9: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fGtSymbol) {
                                fStringBuffer.Append('>');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** valueB: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else if (entityName == fQuotSymbol) {
                                fStringBuffer.Append('"');
                                if (DEBUG_ATTR_NORMALIZATION) {
                                    Console.Out.WriteLine("** valueD: \""
                                                       + fStringBuffer.ToString()
                                                       + "\"");
                                }
                            }
                            else {
                                if (fEntityManager.IsExternalEntity(entityName)) {
                                    ReportFatalError("ReferenceToExternalEntity",
                                                     new object[] { entityName });
                                }
                                else {
                                    if (!fEntityManager.IsDeclaredEntity(entityName)) {
                                        //WFC & VC: Entity Declared
                                        if (checkEntities) {
                                            if (fValidation) {
                                                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                                           "EntityNotDeclared",
                                                                           new object[]{entityName},
                                                                           XMLErrorReporter.SEVERITY_ERROR);
                                            }
                                        }
                                        else {
                                            ReportFatalError("EntityNotDeclared",
                                                             new object[]{entityName});
                                        }
                                    }
                                    fEntityManager.StartEntity(entityName, true);
                                }
                            }
                        }
                    }
                    else if (c == '<') {
                        ReportFatalError("LessthanInAttValue",
                                         new object[] { eleName, atName });
                        fEntityScanner.ScanChar();
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append((char)c);
                        }
                    }
                    else if (c == '%' || c == ']') {
                        fEntityScanner.ScanChar();
                        fStringBuffer.Append((char)c);
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append((char)c);
                        }
                        if (DEBUG_ATTR_NORMALIZATION) {
                            Console.Out.WriteLine("** valueF: \""
                                               + fStringBuffer.ToString() + "\"");
                        }
                    }
                    else if (c == '\n' || c == '\r') {
                        fEntityScanner.ScanChar();
                        fStringBuffer.Append(' ');
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append('\n');
                        }
                    }
                    else if (c != -1 && XMLChar.IsHighSurrogate(c)) {
                        fStringBuffer3.Clear();
                        if (ScanSurrogates(fStringBuffer3)) {
                            fStringBuffer.Append(fStringBuffer3);
                            if (entityDepth == fEntityDepth) {
                                fStringBuffer2.Append(fStringBuffer3);
                            }
                            if (DEBUG_ATTR_NORMALIZATION) {
                                Console.Out.WriteLine("** valueI: \""
                                                   + fStringBuffer.ToString()
                                                   + "\"");
                            }
                        }
                    }
                    else if (c != -1 && IsInvalidLiteral(c)) {
                        ReportFatalError("InvalidCharInAttValue",
                        new object[] {eleName, atName, JavaInteger.ToString(c, 16)});
                        fEntityScanner.ScanChar();
                        if (entityDepth == fEntityDepth) {
                            fStringBuffer2.Append((char)c);
                        }
                    }
                    c = fEntityScanner.ScanLiteral(quote, value);
                    if (entityDepth == fEntityDepth) {
                        fStringBuffer2.Append(value);
                    }
                    NormalizeWhitespace(value);
                } while (c != quote || entityDepth != fEntityDepth);
                fStringBuffer.Append(value);
                if (DEBUG_ATTR_NORMALIZATION) {
                    Console.Out.WriteLine("** valueN: \""
                                       + fStringBuffer.ToString() + "\"");
                }
                value.SetValues(fStringBuffer);
                fScanningAttribute = false;
            }
            nonNormalizedValue.SetValues(fStringBuffer2);

            // quote
            int cquote = fEntityScanner.ScanChar();
            if (cquote != quote) {
                ReportFatalError("CloseQuoteExpected", new object[]{eleName,atName});
            }
            return nonNormalizedValue.Equals(value.ch, value.offset, value.length);
        }

        // scanAttributeValue()
        /// <summary>Scans External ID and return the public and system IDs.</summary>
        /// <param name="identifiers">
        /// An array of size 2 to return the system id,
        ///                    and public id (in that order).
        /// </param>
        /// <param name="optionalSystemId">
        /// Specifies whether the system id is optional.
        ///
        /// <strong>Note:</strong> This method uses fString and fStringBuffer,
        /// anything in them at the time of calling is lost.
        /// </param>
        protected internal virtual void ScanExternalID(string[] identifiers, bool optionalSystemId)
        {

            string systemId = null;
            string publicId = null;
            if (fEntityScanner.SkipString("PUBLIC")) {
                if (!fEntityScanner.SkipSpaces()) {
                    ReportFatalError("SpaceRequiredAfterPUBLIC", null);
                }
                ScanPubidLiteral(fString);
                publicId = fString.ToString();

                if (!fEntityScanner.SkipSpaces() && !optionalSystemId) {
                    ReportFatalError("SpaceRequiredBetweenPublicAndSystem", null);
                }
            }

            if (publicId != null || fEntityScanner.SkipString("SYSTEM")) {
                if (publicId == null && !fEntityScanner.SkipSpaces()) {
                    ReportFatalError("SpaceRequiredAfterSYSTEM", null);
                }
                int quote = fEntityScanner.PeekChar();
                if (quote != '\'' && quote != '"') {
                    if (publicId != null && optionalSystemId) {
                        // looks like we don't have any system id
                        // simply return the public id
                        identifiers[0] = null;
                        identifiers[1] = publicId;
                        return;
                    }
                    ReportFatalError("QuoteRequiredInSystemID", null);
                }
                fEntityScanner.ScanChar();
                XMLString ident = fString;
                if (fEntityScanner.ScanLiteral(quote, ident) != quote) {
                    fStringBuffer.Clear();
                    do {
                        fStringBuffer.Append(ident);
                        int c = fEntityScanner.PeekChar();
                        if (XMLChar.IsMarkup(c) || c == ']') {
                            fStringBuffer.Append((char)fEntityScanner.ScanChar());
                        }
                        else if (XMLChar.IsHighSurrogate(c)) {
                            ScanSurrogates(fStringBuffer);
                        }
                        else if (IsInvalidLiteral(c)) {
                            ReportFatalError("InvalidCharInSystemID",
                                    new object[] { JavaInteger.ToHexString(c) });
                            fEntityScanner.ScanChar();
                        }
                    } while (fEntityScanner.ScanLiteral(quote, ident) != quote);
                    fStringBuffer.Append(ident);
                    ident = fStringBuffer;
                }
                systemId = ident.ToString();
                if (!fEntityScanner.SkipChar(quote)) {
                    ReportFatalError("SystemIDUnterminated", null);
                }
            }

            // store result in array
            identifiers[0] = systemId;
            identifiers[1] = publicId;
        }

        /// <summary>
        /// Scans public ID literal.
        ///
        /// [12] PubidLiteral ::= '"' PubidChar* '"' | "'" (PubidChar - "'")* "'"
        /// [13] PubidChar::= #x20 | #xD | #xA | [a-zA-Z0-9] | [-'()+,./:=?;!*#@$_%]
        ///
        /// The returned string is normalized according to the following rule,
        /// from http://www.w3.org/TR/REC-xml#dt-pubid:
        ///
        /// Before a match is attempted, all strings of white space in the public
        /// identifier must be normalized to single space characters (#x20), and
        /// leading and trailing white space must be removed.
        /// </summary>
        /// <param name="literal">The string to fill in with the public ID literal.</param>
        /// <returns>
        /// True on success.
        ///
        /// <strong>Note:</strong> This method uses fStringBuffer, anything in it at
        /// the time of calling is lost.
        /// </returns>
        protected internal virtual bool ScanPubidLiteral(XMLString literal)
        {
            int quote = fEntityScanner.ScanChar();
            if (quote != '\'' && quote != '"') {
                ReportFatalError("QuoteRequiredInPublicID", null);
                return false;
            }

            fStringBuffer.Clear();
            // skip leading whitespace
            bool skipSpace = true;
            bool dataok = true;
            while (true) {
                int c = fEntityScanner.ScanChar();
                if (c == ' ' || c == '\n' || c == '\r') {
                    if (!skipSpace) {
                        // take the first whitespace as a space and skip the others
                        fStringBuffer.Append(' ');
                        skipSpace = true;
                    }
                }
                else if (c == quote) {
                    if (skipSpace) {
                        // if we finished on a space let's trim it
                        fStringBuffer.length--;
                    }
                    literal.SetValues(fStringBuffer);
                    break;
                }
                else if (XMLChar.IsPubid(c)) {
                    fStringBuffer.Append((char)c);
                    skipSpace = false;
                }
                else if (c == -1) {
                    ReportFatalError("PublicIDUnterminated", null);
                    return false;
                }
                else {
                    dataok = false;
                    ReportFatalError("InvalidCharInPublicID",
                                     new object[]{JavaInteger.ToHexString(c)});
                }
            }
            return dataok;
        }

        /// <summary>
        /// Normalize whitespace in an XMLString converting all whitespace
        /// characters to space characters.
        /// </summary>
        protected internal virtual void NormalizeWhitespace(XMLString value)
        {
            int end = value.offset + value.length;
            for (int i = value.offset; i < end; ++i) {
                int c = value.ch[i];
                // Performance: For XML 1.0 documents take advantage of
                // the fact that the only legal characters below 0x20
                // are 0x09 (TAB), 0x0A (LF) and 0x0D (CR). Since we've
                // already determined the well-formedness of these
                // characters it is sufficient (and safe) to check
                // against 0x20. -- mrglavas
                if (c < 0x20) {
                    value.ch[i] = ' ';
                }
            }
        }

        /// <summary>
        /// Normalize whitespace in an XMLString converting all whitespace
        /// characters to space characters.
        /// </summary>
        protected internal virtual void NormalizeWhitespace(XMLString value, int fromIndex)
        {
            int end = value.offset + value.length;
            for (int i = value.offset + fromIndex; i < end; ++i) {
                int c = value.ch[i];
                // Performance: For XML 1.0 documents take advantage of
                // the fact that the only legal characters below 0x20
                // are 0x09 (TAB), 0x0A (LF) and 0x0D (CR). Since we've
                // already determined the well-formedness of these
                // characters it is sufficient (and safe) to check
                // against 0x20. -- mrglavas
                if (c < 0x20) {
                    value.ch[i] = ' ';
                }
            }
        }

        /// <summary>Checks whether this string would be unchanged by normalization.</summary>
        /// <returns>
        /// -1 if the value would be unchanged by normalization,
        /// otherwise the index of the first whitespace character which
        /// would be transformed.
        /// </returns>
        protected internal virtual int IsUnchangedByNormalization(XMLString value)
        {
            int end = value.offset + value.length;
            for (int i = value.offset; i < end; ++i) {
                int c = value.ch[i];
                // Performance: For XML 1.0 documents take advantage of
                // the fact that the only legal characters below 0x20
                // are 0x09 (TAB), 0x0A (LF) and 0x0D (CR). Since we've
                // already determined the well-formedness of these
                // characters it is sufficient (and safe) to check
                // against 0x20. -- mrglavas
                if (c < 0x20) {
                    return i - value.offset;
                }
            }
            return -1;
        }

        //
        // XMLEntityHandler methods
        //
        /// <summary>
        /// This method notifies of the start of an entity. The document entity
        /// has the pseudo-name of "[xml]" the DTD has the pseudo-name of "[dtd]"
        /// parameter entity names start with '%'; and general entities are just
        /// specified by their name.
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
        public virtual void StartEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            // keep track of the entity depth
            fEntityDepth++;
            // must reset entity scanner
            fEntityScanner = fEntityManager.EntityScanner;
        }

        // startEntity(String,XMLResourceIdentifier,String)
        /// <summary>
        /// This method notifies the end of an entity. The document entity has
        /// the pseudo-name of "[xml]" the DTD has the pseudo-name of "[dtd]"
        /// parameter entity names start with '%'; and general entities are just
        /// specified by their name.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndEntity(string name, Augmentations augs)
        {

            // keep track of the entity depth
            fEntityDepth--;
        }

        // endEntity(String)
        /// <summary>
        /// Scans a character reference and append the corresponding chars to the
        /// specified buffer.
        /// <pre>
        /// <c>[66] CharRef ::= '&amp;#' [0-9]+ ';' | '&amp;#x' [0-9a-fA-F]+ ';'</c>
        /// </pre>
        ///
        ///
        /// <strong>Note:</strong> This method uses fStringBuffer, anything in it
        /// at the time of calling is lost.
        ///
        /// </summary>
        /// <param name="buf">the character buffer to append chars to</param>
        /// <param name="buf2">the character buffer to append non-normalized chars to</param>
        /// <returns>the character value or (-1) on conversion failure</returns>
        protected internal virtual int ScanCharReferenceValue(XMLStringBuffer buf, XMLStringBuffer buf2)
        {

            // scan hexadecimal value
            bool hex = false;
            if (fEntityScanner.SkipChar('x')) {
                if (buf2 != null) { buf2.Append('x'); }
                hex = true;
                fStringBuffer3.Clear();
                bool digit = true;

                int c = fEntityScanner.PeekChar();
                digit = (c >= '0' && c <= '9') ||
                        (c >= 'a' && c <= 'f') ||
                        (c >= 'A' && c <= 'F');
                if (digit) {
                    if (buf2 != null) { buf2.Append((char)c); }
                    fEntityScanner.ScanChar();
                    fStringBuffer3.Append((char)c);

                    do {
                        c = fEntityScanner.PeekChar();
                        digit = (c >= '0' && c <= '9') ||
                                (c >= 'a' && c <= 'f') ||
                                (c >= 'A' && c <= 'F');
                        if (digit) {
                            if (buf2 != null) { buf2.Append((char)c); }
                            fEntityScanner.ScanChar();
                            fStringBuffer3.Append((char)c);
                        }
                    } while (digit);
                }
                else {
                    ReportFatalError("HexdigitRequiredInCharRef", null);
                }
            }

            // scan decimal value
            else {
                fStringBuffer3.Clear();
                bool digit = true;

                int c = fEntityScanner.PeekChar();
                digit = c >= '0' && c <= '9';
                if (digit) {
                    if (buf2 != null) { buf2.Append((char)c); }
                    fEntityScanner.ScanChar();
                    fStringBuffer3.Append((char)c);

                    do {
                        c = fEntityScanner.PeekChar();
                        digit = c >= '0' && c <= '9';
                        if (digit) {
                            if (buf2 != null) { buf2.Append((char)c); }
                            fEntityScanner.ScanChar();
                            fStringBuffer3.Append((char)c);
                        }
                    } while (digit);
                }
                else {
                    ReportFatalError("DigitRequiredInCharRef", null);
                }
            }

            // end
            if (!fEntityScanner.SkipChar(';')) {
                ReportFatalError("SemicolonRequiredInCharRef", null);
            }
            if (buf2 != null) { buf2.Append(';'); }

            // convert string to number
            int value = -1;
            try {
                value = JavaInteger.ParseInt(fStringBuffer3.ToString(),
                                         hex ? 16 : 10);

                // character reference must be a valid XML character
                if (IsInvalid(value)) {
                    StringBuilder errorBuf = new StringBuilder(fStringBuffer3.length + 1);
                    if (hex) errorBuf.Append('x');
                    errorBuf.Append(fStringBuffer3.ch, fStringBuffer3.offset, fStringBuffer3.length);
                    ReportFatalError("InvalidCharRef",
                                     new object[]{errorBuf.ToString()});
                }
            }
            catch (FormatException) {
                // Conversion failed, let -1 value drop through.
                // If we end up here, the character reference was invalid.
                StringBuilder errorBuf = new StringBuilder(fStringBuffer3.length + 1);
                if (hex) errorBuf.Append('x');
                errorBuf.Append(fStringBuffer3.ch, fStringBuffer3.offset, fStringBuffer3.length);
                ReportFatalError("InvalidCharRef",
                                 new object[]{errorBuf.ToString()});
            }

            // append corresponding chars to the given buffer
            if (!XMLChar.IsSupplemental(value)) {
                buf.Append((char) value);
            }
            else {
                // character is supplemental, split it into surrogate chars
                buf.Append(XMLChar.HighSurrogate(value));
                buf.Append(XMLChar.LowSurrogate(value));
            }

            // char refs notification code
            if (fNotifyCharRefs && value != -1) {
                string literal = "#" + (hex ? "x" : "") + fStringBuffer3.ToString();
                if (!fScanningAttribute) {
                    fCharRefLiteral = literal;
                }
            }

            return value;
        }

        // returns true if the given character is not
        // valid with respect to the version of
        // XML understood by this scanner.
        protected internal virtual bool IsInvalid(int value)
        {
            return (XMLChar.IsInvalid(value));
        }

        // isInvalid(int):  boolean
        
        // returns true if the given character is not
        // valid or may not be used outside a character reference
        // with respect to the version of XML understood by this scanner.
        protected internal virtual bool IsInvalidLiteral(int value)
        {
            return (XMLChar.IsInvalid(value));
        }

        // isInvalidLiteral(int):  boolean
        
        // returns true if the given character is
        // a valid nameChar with respect to the version of
        // XML understood by this scanner.
        protected internal virtual bool IsValidNameChar(int value)
        {
            return (XMLChar.IsName(value));
        }

        // isValidNameChar(int):  boolean
        
        // returns true if the given character is
        // a valid nameStartChar with respect to the version of
        // XML understood by this scanner.
        protected internal virtual bool IsValidNameStartChar(int value)
        {
            return (XMLChar.IsNameStart(value));
        }

        // isValidNameStartChar(int):  boolean
        
        // returns true if the given character is
        // a valid NCName character with respect to the version of
        // XML understood by this scanner.
        protected internal virtual bool IsValidNCName(int value)
        {
            return (XMLChar.IsNCName(value));
        }

        // isValidNCName(int):  boolean
        
        // returns true if the given character is
        // a valid high surrogate for a nameStartChar
        // with respect to the version of XML understood
        // by this scanner.
        protected internal virtual bool IsValidNameStartHighSurrogate(int value)
        {
            return false;
        }

        // isValidNameStartHighSurrogate(int):  boolean
        protected internal virtual bool VersionSupported(string version)
        {
            return version.Equals("1.0", StringComparison.Ordinal);
        }

        // version Supported
        
        // returns the error message key for unsupported
        // versions of XML with respect to the version of
        // XML understood by this scanner.
        protected internal virtual string VersionNotSupportedKey
        {
            get
            {
                return "VersionNotSupported";
            }
        }

        // getVersionNotSupportedKey: String
        /// <summary>
        /// Scans surrogates and append them to the specified buffer.
        ///
        /// <strong>Note:</strong> This assumes the current char has already been
        /// identified as a high surrogate.
        /// </summary>
        /// <param name="buf">The StringBuffer to append the read surrogates to.</param>
        /// <returns>True if it succeeded.</returns>
        protected internal virtual bool ScanSurrogates(XMLStringBuffer buf)
        {

            int high = fEntityScanner.ScanChar();
            int low = fEntityScanner.PeekChar();
            if (!XMLChar.IsLowSurrogate(low)) {
                ReportFatalError("InvalidCharInContent",
                                 new object[] {JavaInteger.ToString(high, 16)});
                return false;
            }
            fEntityScanner.ScanChar();

            // convert surrogates to supplemental character
            int c = XMLChar.Supplemental((char)high, (char)low);

            // supplemental character must be a valid XML character
            if (IsInvalid(c)) {
                ReportFatalError("InvalidCharInContent",
                                 new object[]{JavaInteger.ToString(c, 16)});
                return false;
            }

            // fill in the buffer
            buf.Append((char)high);
            buf.Append((char)low);

            return true;
        }

        // scanSurrogates():boolean
        /// <summary>Convenience function used in all XML scanners.</summary>
        protected internal virtual void ReportFatalError(string msgId, object[] args)
        {
            fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                       msgId, args,
                                       XMLErrorReporter.SEVERITY_FATAL_ERROR);
        }

        // private methods
        private void Init()
        {
            fEntityScanner = null;
            // initialize vars
            fEntityDepth = 0;
            fReportEntity = true;
            fResourceIdentifier.Clear();
        }

        // PORT: XMLComponent member implemented by subclasses (Java leaves it undeclared).
        public abstract bool? GetFeatureDefault(string featureId);

        // PORT: XMLComponent member implemented by subclasses (Java leaves it undeclared).
        public abstract object GetPropertyDefault(string propertyId);

        // PORT: XMLComponent member implemented by subclasses (Java leaves it undeclared).
        public abstract string[] RecognizedFeatures { get; }

        // PORT: XMLComponent member implemented by subclasses (Java leaves it undeclared).
        public abstract string[] RecognizedProperties { get; }
    }
}
