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
// (org/apache/xerces/xpointer/XPointerHandler.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xinclude;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;
using static LiquidTechnologies.Xerces.Xpointer.XPointerProcessorConstants;

namespace LiquidTechnologies.Xerces.Xpointer
{
    /// <summary>
    ///
    /// This is a pipeline component which extends the XIncludeHandler to perform
    /// XPointer specific processing specified in the W3C XPointerFramework and
    /// element() Scheme Recommendations.
    ///
    ///
    ///
    /// This component analyzes each event in the pipeline, looking for an element
    /// that matches a PointerPart in the parent XInclude element's xpointer attribute
    /// value.  If the match succeeds, all children are passed by this component.
    ///
    ///
    ///
    /// See the <a href="http://www.w3.org/TR/xptr-framework//">XPointer Framework Recommendation</a> for
    /// more information on the XPointer Framework and ShortHand Pointers.
    /// See the <a href="http://www.w3.org/TR/xptr-element/">XPointer element() Scheme Recommendation</a> for
    /// more information on the XPointer element() Scheme.
    ///
    /// </summary>
    public sealed class XPointerHandler : XIncludeHandler, XPointerProcessor
    {
        // Fields
        // An ArrayList of XPointerParts
        internal ArrayList fXPointerParts = null;

        // The current XPointerPart
        internal XPointerPart fXPointerPart = null;

        // Has the fXPointerPart resolved successfully
        internal bool fFoundMatchingPtrPart = false;

        // The XPointer Error reporter
        internal XMLErrorReporter fXPointerErrorReporter;

        // The XPointer Error Handler
        internal XMLErrorHandler fErrorHandler;

        // XPointerFramework symbol table
        internal new SymbolTable fSymbolTable = null;

        // Supported schemes
        private const string ELEMENT_SCHEME_NAME = "element";

        // Has the XPointer resolved the subresource
        internal bool fIsXPointerResolved = false;

        // Fixup xml:base and xml:lang attributes
        internal bool fFixupBase = false;

        internal bool fFixupLang = false;

        // ************************************************************************
        // Constructors
        // ************************************************************************
        public XPointerHandler() : base()
        {


            fXPointerParts = new ArrayList();
            fSymbolTable = new SymbolTable();
        }

        public XPointerHandler(SymbolTable symbolTable, XMLErrorHandler errorHandler, XMLErrorReporter errorReporter) : base()
        {


            fXPointerParts = new ArrayList();
            fSymbolTable = symbolTable;
            fErrorHandler = errorHandler;
            fXPointerErrorReporter = errorReporter;
            //fErrorReporter = errorReporter; // The XInclude ErrorReporter
        }

        // PORT: overrides the setter of the base property DocumentHandler.
        public override XMLDocumentHandler DocumentHandler
        {
            set
            {
                fDocumentHandler = value;
            }
        }

        // ************************************************************************
        //  Implementation of the XPointerProcessor interface.
        // ************************************************************************
        /// <summary>Parses the XPointer framework expression and delegates scheme specific parsing.</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerProcessor.ParseXPointer"/>
        public void ParseXPointer(string xpointer)
        {

            // Initialize
            Init();

            // tokens
            Tokens tokens = new Tokens(this, fSymbolTable);

            // scanner
            Scanner scanner = new XPointerScanner(this, fSymbolTable); // PORT: Java anonymous Scanner subclass

            // scan the XPointer expression
            int length = xpointer.Length;
            bool success = scanner.ScanExpr(fSymbolTable, tokens, xpointer, 0,
                    length);

            if (!success)
                ReportError("InvalidXPointerExpression", new object[] { xpointer });

            while (tokens.HasMore()) {
                int token = tokens.NextToken();

                switch (token) {
                case Tokens.XPTRTOKEN_SHORTHAND: {

                    // The shortHand name
                    token = tokens.NextToken();
                    string shortHandPointerName = tokens.GetTokenString(token);

                    if (shortHandPointerName == null) {
                        ReportError("InvalidXPointerExpression",
                                new object[] { xpointer });
                    }

                    XPointerPart shortHandPointer = new ShortHandPointer(
                            fSymbolTable);
                    shortHandPointer.SchemeName = shortHandPointerName;
                    fXPointerParts.Add(shortHandPointer);
                    break;
                }
                case Tokens.XPTRTOKEN_SCHEMENAME: {

                    // Retrieve the local name and prefix to form the scheme name
                    token = tokens.NextToken();
                    string prefix = tokens.GetTokenString(token);
                    token = tokens.NextToken();
                    string localName = tokens.GetTokenString(token);

                    string schemeName = prefix + localName;

                    // The next character should be an open parenthesis
                    int openParenCount = 0;
                    int closeParenCount = 0;

                    token = tokens.NextToken();
                    string openParen = tokens.GetTokenString(token);
                    if (openParen != "XPTRTOKEN_OPEN_PAREN") {

                        // cannot have more than one ShortHand Pointer
                        if (token == Tokens.XPTRTOKEN_SHORTHAND) {
                            ReportError("MultipleShortHandPointers",
                                    new object[] { xpointer });
                        } else {
                            ReportError("InvalidXPointerExpression",
                                    new object[] { xpointer });
                        }
                    }
                    openParenCount++;

                    // followed by zero or more ( and  the schemeData
                    string schemeData = null;
                    while (tokens.HasMore()) {
                        token = tokens.NextToken();
                        schemeData = tokens.GetTokenString(token);
                        if (schemeData != "XPTRTOKEN_OPEN_PAREN") {
                            break;
                        }
                        openParenCount++;
                    }
                    token = tokens.NextToken();
                    schemeData = tokens.GetTokenString(token);

                    // followed by the same number of )
                    token = tokens.NextToken();
                    string closeParen = tokens.GetTokenString(token);
                    if (closeParen != "XPTRTOKEN_CLOSE_PAREN") {
                        ReportError("SchemeDataNotFollowedByCloseParenthesis",
                                new object[] { xpointer });
                    }
                    closeParenCount++;

                    while (tokens.HasMore()) {
                        if (tokens.PeekToken() != Tokens.XPTRTOKEN_CLOSE_PAREN) {
                            break;
                        }
                        closeParenCount++;
                        tokens.NextToken();
                    }

                    // check if the number of open parentheses are equal to the number of close parentheses
                    if (openParenCount != closeParenCount) {
                        ReportError("UnbalancedParenthesisInXPointerExpression",
                                new object[] { xpointer,
                                        JavaInteger.ValueOf(openParenCount),
                                        JavaInteger.ValueOf(closeParenCount) });
                    }

                    if (openParenCount > 1 && schemeName.Equals(ELEMENT_SCHEME_NAME, StringComparison.Ordinal)) {
                        ReportError("MultipleParenthesesInElementExpression",
                                new object[] { xpointer });
                    }

                    // Perform scheme specific parsing of the pointer part
                    if (schemeName.Equals(ELEMENT_SCHEME_NAME, StringComparison.Ordinal)) {
                        XPointerPart elementSchemePointer = new ElementSchemePointer(
                                fSymbolTable, fErrorReporter);
                        elementSchemePointer.SchemeName = schemeName;
                        elementSchemePointer.SchemeData = schemeData;

                        // If an exception occurs while parsing the element() scheme expression
                        // ignore it and move on to the next pointer part
                        try {
                            elementSchemePointer.ParseXPointer(schemeData);
                            fXPointerParts.Add(elementSchemePointer);
                        } catch (XNIException e) {
                            // Re-throw the XPointer element() scheme syntax error.
                            throw new XNIException (e);
                        }

                    } else {
                        // ????
                        ReportWarning("SchemeUnsupported",
                                new object[] { schemeName });
                    }

                    break;
                }
                default:
                    ReportError("InvalidXPointerExpression",
                            new object[] { xpointer });
                    break; // PORT: Java falls out of the switch
                }
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerProcessor.ResolveXPointer"/>
        public bool ResolveXPointer(QName element, XMLAttributes attributes, Augmentations augs, int @event)
        {
            bool resolved = false;

            // The result of the first pointer part whose evaluation identifies
            // one or more subresources is reported by the XPointer processor as the
            // result of the pointer as a whole, and evaluation stops.
            // In our implementation, typically the first xpointer scheme that
            // matches an element is the document is considered.
            // If the pointer part resolved then use it, else search for the fragment
            // using next pointer part from lef-right.
            if (!fFoundMatchingPtrPart) {

                // for each element, attempt to resolve it against each pointer part
                // in the XPointer expression until a matching element is found.
                for (int i = 0; i < fXPointerParts.Count; i++) {

                    fXPointerPart = (XPointerPart) fXPointerParts[i];

                    if (fXPointerPart.ResolveXPointer(element, attributes, augs,
                            @event)) {
                        fFoundMatchingPtrPart = true;
                        resolved = true;
                    }
                }
            } else {
                if (fXPointerPart.ResolveXPointer(element, attributes, augs, @event)) {
                    resolved = true;
                }
            }

            if (!fIsXPointerResolved) {
                fIsXPointerResolved = resolved;
            }

            return resolved;
        }

        /// <summary>Returns true if the Node fragment is resolved.</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerProcessor.IsFragmentResolved"/>
        public bool IsFragmentResolved
        {
            get
            {
                bool resolved = (fXPointerPart != null) ? fXPointerPart.IsFragmentResolved
                        : false;

                if (!fIsXPointerResolved) {
                    fIsXPointerResolved = resolved;
                }

                return resolved;
            }
        }

        /// <summary>
        /// Returns true if the XPointer expression resolves to a non-element child
        /// of the current resource fragment.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.IsChildFragmentResolved"/>
        public bool IsChildFragmentResolved
        {
            get
            {
                bool resolved = (fXPointerPart != null) ? fXPointerPart
                        .IsChildFragmentResolved : false;
                return resolved;
            }
        }

        /// <summary>Returns true if the XPointer successfully found a sub-resource .</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerProcessor.IsFragmentResolved"/>
        public bool IsXPointerResolved
        {
            get
            {
                return fIsXPointerResolved;
            }
        }

        /// <summary>Returns the pointer part used to resolve the document fragment.</summary>
        /// <returns>String the pointer part used to resolve the document fragment.</returns>
        public XPointerPart XPointerPart
        {
            get
            {
                return fXPointerPart;
            }
        }

        /// <summary>Reports XPointer Errors.</summary>
        private void ReportError(string key, object[] arguments)
        {
            throw new XNIException((fErrorReporter
                    .GetMessageFormatter(XPointerMessageFormatter.XPOINTER_DOMAIN))
                    .FormatMessage(fErrorReporter.Locale, key, arguments));
        }

        /// <summary>Reports XPointer Warnings.</summary>
        private void ReportWarning(string key, object[] arguments)
        {
            fXPointerErrorReporter.ReportError(
                    XPointerMessageFormatter.XPOINTER_DOMAIN, key, arguments,
                    XMLErrorReporter.SEVERITY_WARNING);
        }

        /// <summary>Initializes error handling objects.</summary>
        internal void InitErrorReporter()
        {
            if (fXPointerErrorReporter == null) {
                fXPointerErrorReporter = new XMLErrorReporter();
            }
            if (fErrorHandler == null) {
                fErrorHandler = new XPointerErrorHandler();
            }
            fXPointerErrorReporter.PutMessageFormatter(
                    XPointerMessageFormatter.XPOINTER_DOMAIN,
                    new XPointerMessageFormatter());
        }

        /// <summary>Initializes the XPointer Processor.</summary>
        internal void Init()
        {
            fXPointerParts.Clear();
            fXPointerPart = null;
            fFoundMatchingPtrPart = false;
            fIsXPointerResolved = false;

            InitErrorReporter();
        }

        /// <summary>Returns an ArrayList of XPointerPart objects</summary>
        /// <returns>An ArrayList of XPointerPart objects.</returns>
        public ArrayList PointerParts
        {
            get
            {
                return fXPointerParts;
            }
        }

        /// <summary>List of XPointer Framework tokens.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private sealed class Tokens
        {
            private readonly XPointerHandler outer;

            /// <summary>
            /// XPointer Framework tokens
            /// [1] Pointer     ::= Shorthand | SchemeBased
            /// [2] Shorthand   ::= NCName
            /// [3] SchemeBased ::= PointerPart (S? PointerPart)*
            /// [4] PointerPart ::= SchemeName '(' SchemeData ')'
            /// [5] SchemeName  ::= QName
            /// [6] SchemeData  ::= EscapedData*
            /// [7] EscapedData ::= NormalChar | '^(' | '^)' | '^^' | '(' SchemeData ')'
            /// [8] NormalChar  ::= UnicodeChar - [()^]
            /// [9] UnicodeChar ::= [#x0-#x10FFFF]
            /// </summary>
            internal const int XPTRTOKEN_OPEN_PAREN = 0,
                XPTRTOKEN_CLOSE_PAREN = 1, XPTRTOKEN_SHORTHAND = 2,
                XPTRTOKEN_SCHEMENAME = 3, XPTRTOKEN_SCHEMEDATA = 4;

            // Token names
            private readonly string[] fgTokenNames = { "XPTRTOKEN_OPEN_PAREN",
                "XPTRTOKEN_CLOSE_PAREN", "XPTRTOKEN_SHORTHAND",
                "XPTRTOKEN_SCHEMENAME", "XPTRTOKEN_SCHEMEDATA" };

            // Token count
            private const int INITIAL_TOKEN_COUNT = 1 << 8;

            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private int[] fTokens;

            private int fTokenCount = 0;

            // Current token position
            private int fCurrentTokenIndex;

            private SymbolTable fSymbolTable;

            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private Hashtable fTokenNames;

            /// <summary>Constructor</summary>
            /// <param name="symbolTable">SymbolTable</param>
            internal Tokens(XPointerHandler outer, SymbolTable symbolTable)
            {
                this.outer = outer;
                fTokens = new int[INITIAL_TOKEN_COUNT];
                fTokenNames = new Hashtable();
                            fSymbolTable = symbolTable;

                            fTokenNames[JavaInteger.ValueOf(XPTRTOKEN_OPEN_PAREN)] = "XPTRTOKEN_OPEN_PAREN";
                            fTokenNames[JavaInteger.ValueOf(XPTRTOKEN_CLOSE_PAREN)] = "XPTRTOKEN_CLOSE_PAREN";
                            fTokenNames[JavaInteger.ValueOf(XPTRTOKEN_SHORTHAND)] = "XPTRTOKEN_SHORTHAND";
                            fTokenNames[JavaInteger.ValueOf(XPTRTOKEN_SCHEMENAME)] = "XPTRTOKEN_SCHEMENAME";
                            fTokenNames[JavaInteger.ValueOf(XPTRTOKEN_SCHEMEDATA)] = "XPTRTOKEN_SCHEMEDATA";
            }

            /// <summary>Returns the token String.</summary>
            /// <param name="token">The index of the token</param>
            /// <returns>String The token string</returns>
            internal string GetTokenString(int token)
            {
                return (string) fTokenNames[JavaInteger.ValueOf(token)];
            }

            /// <summary>Add the specified string as a token</summary>
            /// <param name="tokenStr">The token string</param>
            internal void AddToken(string tokenStr)
            {
                int? tokenInt = (int?) fTokenNames[tokenStr];
                if (tokenInt == null) {
                    tokenInt = JavaInteger.ValueOf(fTokenNames.Count);
                    fTokenNames[tokenInt] = tokenStr;
                }
                AddToken(tokenInt.Value);
            }

            /// <summary>Add the specified int token</summary>
            /// <param name="token">The int specifying the token</param>
            internal void AddToken(int token)
            {
                try {
                    fTokens[fTokenCount] = token;
                } catch (IndexOutOfRangeException) {
                    int[] oldList = fTokens;
                    fTokens = new int[fTokenCount << 1];
                    Array.Copy(oldList, 0, fTokens, 0, fTokenCount);
                    fTokens[fTokenCount] = token;
                }
                fTokenCount++;
            }

            /// <summary>Resets the current position to the head of the token list.</summary>
            private void Rewind()
            {
                fCurrentTokenIndex = 0;
            }

            /// <summary>
            /// Returns true if the <see cref="NextToken"/> method
            /// returns a valid token.
            /// </summary>
            internal bool HasMore()
            {
                return fCurrentTokenIndex < fTokenCount;
            }

            /// <summary>
            /// Obtains the token at the current position, then advance
            /// the current position by one.
            /// </summary>
            /// <exception cref="if">
            /// there's no such next token, this method throws
            /// <c>new XNIException("XPointerProcessingError");</c>.
            /// </exception>
            internal int NextToken()
            {
                if (fCurrentTokenIndex == fTokenCount) {
                    outer.ReportError("XPointerProcessingError", null);
                }
                return fTokens[fCurrentTokenIndex++];
            }

            /// <summary>
            /// Obtains the token at the current position, without advancing
            /// the current position.
            ///
            /// If there's no such next token, this method throws
            /// <c>new XNIException("XPointerProcessingError");</c>.
            ///
            /// </summary>
            internal int PeekToken()
            {
                if (fCurrentTokenIndex == fTokenCount) {
                    outer.ReportError("XPointerProcessingError", null);
                }
                return fTokens[fCurrentTokenIndex];
            }
        }

        /// <summary>The XPointer expression scanner.  Scans the XPointer framework expression.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        /// <summary>PORT: Java anonymous Scanner subclass: accepts only XPointer framework tokens.</summary>
        private sealed class XPointerScanner : Scanner
        {
            private readonly XPointerHandler outer;

            internal XPointerScanner(XPointerHandler outer, SymbolTable symbolTable) : base(outer, symbolTable)
            {
                this.outer = outer;
            }

            protected internal override void AddToken(Tokens tokens, int token)
            {
                if (token == Tokens.XPTRTOKEN_OPEN_PAREN
                        || token == Tokens.XPTRTOKEN_CLOSE_PAREN
                        || token == Tokens.XPTRTOKEN_SCHEMENAME
                        || token == Tokens.XPTRTOKEN_SCHEMEDATA
                        || token == Tokens.XPTRTOKEN_SHORTHAND)
                {
                    base.AddToken(tokens, token);
                    return;
                }
                outer.ReportError("InvalidXPointerToken", new object[] { tokens.GetTokenString(token) });
            }
        }

        private class Scanner
        {
            private readonly XPointerHandler outer;

            /// <summary>
            /// 7-bit ASCII subset
            ///
            ///  0   1   2   3   4   5   6   7   8   9   A   B   C   D   E   F
            ///  0,  0,  0,  0,  0,  0,  0,  0,  0, HT, LF,  0,  0, CR,  0,  0,  // 0
            ///  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  // 1
            /// SP,  !,  ",  #,  $,  %,  &,  ',  (,  ),  *,  +,  ,,  -,  .,  /,  // 2
            ///  0,  1,  2,  3,  4,  5,  6,  7,  8,  9,  :,  ;,  <,  =,  >,  ?,  // 3
            ///  @,  A,  B,  C,  D,  E,  F,  G,  H,  I,  J,  K,  L,  M,  N,  O,  // 4
            ///  P,  Q,  R,  S,  T,  U,  V,  W,  X,  Y,  Z,  [,  \,  ],  ^,  _,  // 5
            ///  `,  a,  b,  c,  d,  e,  f,  g,  h,  i,  j,  k,  l,  m,  n,  o,  // 6
            ///  p,  q,  r,  s,  t,  u,  v,  w,  x,  y,  z,  {,  |,  },  ~, DEL  // 7
            /// </summary>
            private const sbyte CHARTYPE_INVALID = 0, // invalid XML character
                CHARTYPE_OTHER = 1, // not special - one of "#%&;?\`{}~" or DEL
                CHARTYPE_WHITESPACE = 2, // one of "\t\n\r " (0x09, 0x0A, 0x0D, 0x20)
                CHARTYPE_CARRET = 3, // ^
                CHARTYPE_OPEN_PAREN = 4, // '(' (0x28)
                CHARTYPE_CLOSE_PAREN = 5, // ')' (0x29)
                CHARTYPE_MINUS = 6, // '-' (0x2D)
                CHARTYPE_PERIOD = 7, // '.' (0x2E)
                CHARTYPE_SLASH = 8, // '/' (0x2F)
                CHARTYPE_DIGIT = 9, // '0'-'9' (0x30 to 0x39)
                CHARTYPE_COLON = 10, // ':' (0x3A)
                CHARTYPE_EQUAL = 11, // '=' (0x3D)
                CHARTYPE_LETTER = 12, // 'A'-'Z' or 'a'-'z' (0x41 to 0x5A and 0x61 to 0x7A)
                CHARTYPE_UNDERSCORE = 13, // '_' (0x5F)
                CHARTYPE_NONASCII = 14;

            // Non-ASCII Unicode codepoint (>= 0x80)
            private readonly sbyte[] fASCIICharMap = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 2,
                0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                2, 1, 1, 1, 1, 1, 1, 1, 4, 5, 1, 1, 1, 6, 7, 8, 9, 9, 9, 9, 9,
                9, 9, 9, 9, 9, 10, 1, 1, 11, 1, 1, 1, 12, 12, 12, 12, 12, 12,
                12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
                12, 12, 12, 12, 1, 1, 1, 3, 13, 1, 12, 12, 12, 12, 12, 12, 12,
                12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
                12, 12, 12, 1, 1, 1, 1, 1 };

            //
            // Data
            //
            /// <summary>Symbol table.</summary>
            private SymbolTable fSymbolTable;

            /// <summary>Constructs an XPointer Framework expression scanner.</summary>
            /// <param name="symbolTable">SymbolTable</param>
            internal Scanner(XPointerHandler outer, SymbolTable symbolTable)
            {
                this.outer = outer;
                // save pool and tokens
                fSymbolTable = symbolTable;
            }

            // <init>(SymbolTable)
            /// <summary>Scans the XPointer Expression.</summary>
            internal bool ScanExpr(SymbolTable symbolTable, Tokens tokens, string data, int currentOffset, int endOffset)
            {

                int ch;
                int openParen = 0;
                int closeParen = 0;
                int nameOffset, dataOffset;
                #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
                bool isQName = false;
                #pragma warning restore CS0219
                string name = null;
                string prefix = null;
                string schemeData = null;
                StringBuilder schemeDataBuff = new StringBuilder();

                while (true) {

                    if (currentOffset == endOffset) {
                        break;
                    }
                    ch = data[currentOffset];

                    //
                    while (ch == ' ' || ch == 0x0A || ch == 0x09 || ch == 0x0D) {
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        ch = data[currentOffset];
                    }
                    if (currentOffset == endOffset) {
                        break;
                    }

                    //
                    // [1]    Pointer      ::=    Shorthand | SchemeBased
                    // [2]    Shorthand    ::=    NCName
                    // [3]    SchemeBased  ::=    PointerPart (S? PointerPart)*
                    // [4]    PointerPart  ::=    SchemeName '(' SchemeData ')'
                    // [5]    SchemeName   ::=    QName
                    // [6]    SchemeData   ::=    EscapedData*
                    // [7]    EscapedData  ::=    NormalChar | '^(' | '^)' | '^^' | '(' SchemeData ')'
                    // [8]    NormalChar   ::=    UnicodeChar - [()^]
                    // [9]    UnicodeChar  ::=    [#x0-#x10FFFF]
                    // [?]    QName        ::=    (NCName ':')? NCName
                    // [?]    NCName       ::=    (Letter | '_') (NCNameChar)*
                    // [?]    NCNameChar   ::=    Letter | Digit | '.' | '-' | '_'  (ascii subset of 'NCNameChar')
                    // [?]    Letter       ::=    [A-Za-z]                              (ascii subset of 'Letter')
                    // [?]    Digit        ::=    [0-9]                                  (ascii subset of 'Digit')
                    //
                    sbyte chartype = (ch >= 0x80) ? CHARTYPE_NONASCII
                            : fASCIICharMap[ch];

                    switch (chartype) {

                    case CHARTYPE_INVALID:
                        outer.ReportError("InvalidXPointerExpression",
                                new object[] { data });
                        return false;

                    case CHARTYPE_OPEN_PAREN: // '('
                        AddToken(tokens, Tokens.XPTRTOKEN_OPEN_PAREN);
                        openParen++;
                        ++currentOffset;
                        break;

                    case CHARTYPE_CLOSE_PAREN: // ')'
                        AddToken(tokens, Tokens.XPTRTOKEN_CLOSE_PAREN);
                        closeParen++;
                        ++currentOffset;
                        break;

                    case CHARTYPE_CARRET:
                    case CHARTYPE_COLON:
                    case CHARTYPE_DIGIT:
                    case CHARTYPE_EQUAL:
                    case CHARTYPE_LETTER:
                    case CHARTYPE_MINUS:
                    case CHARTYPE_NONASCII:
                    case CHARTYPE_OTHER:
                    case CHARTYPE_PERIOD:
                    case CHARTYPE_SLASH:
                    case CHARTYPE_UNDERSCORE:
                    case CHARTYPE_WHITESPACE:
                        // Scanning SchemeName | Shorthand
                        if (openParen == 0) {
                            nameOffset = currentOffset;
                            currentOffset = ScanNCName(data, endOffset,
                                    currentOffset);

                            if (currentOffset == nameOffset) {
                                outer.ReportError("InvalidShortHandPointer",
                                        new object[] { data });
                                return false;
                            }

                            if (currentOffset < endOffset) {
                                ch = data[currentOffset];
                            } else {
                                ch = -1;
                            }

                            name = symbolTable.AddSymbol(data.Substring(nameOffset, currentOffset - nameOffset));
                            prefix = XMLSymbols.EMPTY_STRING;

                            // The name is a QName => a SchemeName
                            if (ch == ':') {
                                if (++currentOffset == endOffset) {
                                    return false;
                                }

                                ch = data[currentOffset];
                                prefix = name;
                                nameOffset = currentOffset;
                                currentOffset = ScanNCName(data, endOffset,
                                        currentOffset);

                                if (currentOffset == nameOffset) {
                                    return false;
                                }

                                if (currentOffset < endOffset) {
                                    ch = data[currentOffset];
                                } else {
                                    ch = -1;
                                }

                                isQName = true;
                                name = symbolTable.AddSymbol(data.Substring(nameOffset, currentOffset - nameOffset));
                            }

                            // REVISIT:
                            if (currentOffset != endOffset) {
                                AddToken(tokens, Tokens.XPTRTOKEN_SCHEMENAME);
                                tokens.AddToken(prefix);
                                tokens.AddToken(name);
                                isQName = false;
                            } else if (currentOffset == endOffset) {
                                // NCName => Shorthand
                                AddToken(tokens, Tokens.XPTRTOKEN_SHORTHAND);
                                tokens.AddToken(name);
                                isQName = false;
                            }

                            // reset open/close paren for the next pointer part
                            closeParen = 0;

                            break;

                        } else if (openParen > 0 && closeParen == 0 && name != null) {
                            // Scanning SchemeData
                            dataOffset = currentOffset;
                            currentOffset = ScanData(data, schemeDataBuff,
                                    endOffset, currentOffset);

                            if (currentOffset == dataOffset) {
                                outer.ReportError("InvalidSchemeDataInXPointer",
                                        new object[] { data });
                                return false;
                            }

                            if (currentOffset < endOffset) {
                                ch = data[currentOffset];
                            } else {
                                ch = -1;
                            }

                            schemeData = symbolTable.AddSymbol(schemeDataBuff
                                    .ToString());
                            AddToken(tokens, Tokens.XPTRTOKEN_SCHEMEDATA);
                            tokens.AddToken(schemeData);

                            // reset open/close paren for the next pointer part
                            openParen = 0;
                            schemeDataBuff.Delete(0, schemeDataBuff.Length);

                        } else {
                            // ex. schemeName()
                            // Should we throw an exception with a more suitable message instead??
                            return false;
                        }
                        break; // PORT: Java falls out of the switch
                    }
                } // end while
                return true;
            }

            /// <summary>
            /// Scans a NCName.
            /// From Namespaces in XML
            /// [5] NCName ::= (Letter | '_') (NCNameChar)*
            /// [6] NCNameChar ::= Letter | Digit | '.' | '-' | '_' | CombiningChar | Extender
            /// </summary>
            /// <param name="data">A String containing the XPointer expression</param>
            /// <param name="endOffset">The int XPointer expression length</param>
            /// <param name="currentOffset">An int representing the current position of the XPointer expression pointer</param>
            private int ScanNCName(string data, int endOffset, int currentOffset)
            {
                int ch = data[currentOffset];
                if (ch >= 0x80) {
                    if (!XMLChar.IsNameStart(ch)) {
                        return currentOffset;
                    }
                } else {
                    sbyte chartype = fASCIICharMap[ch];
                    if (chartype != CHARTYPE_LETTER
                            && chartype != CHARTYPE_UNDERSCORE) {
                        return currentOffset;
                    }
                }

                while (++currentOffset < endOffset) {
                    ch = data[currentOffset];
                    if (ch >= 0x80) {
                        if (!XMLChar.IsName(ch)) {
                            break;
                        }
                    } else {
                        sbyte chartype = fASCIICharMap[ch];
                        if (chartype != CHARTYPE_LETTER
                                && chartype != CHARTYPE_DIGIT
                                && chartype != CHARTYPE_PERIOD
                                && chartype != CHARTYPE_MINUS
                                && chartype != CHARTYPE_UNDERSCORE) {
                            break;
                        }
                    }
                }
                return currentOffset;
            }

            /// <summary>
            /// Scans the SchemeData.
            /// [6]    SchemeData   ::=    EscapedData*
            /// [7]    EscapedData  ::=    NormalChar | '^(' | '^)' | '^^' | '(' SchemeData ')'
            /// [8]    NormalChar   ::=    UnicodeChar - [()^]
            /// [9]    UnicodeChar  ::=    [#x0-#x10FFFF]
            /// </summary>
            private int ScanData(string data, StringBuilder schemeData, int endOffset, int currentOffset)
            {
                while (true) {

                    if (currentOffset == endOffset) {
                        break;
                    }

                    int ch = data[currentOffset];
                    sbyte chartype = (ch >= 0x80) ? CHARTYPE_NONASCII
                            : fASCIICharMap[ch];

                    if (chartype == CHARTYPE_OPEN_PAREN) {
                        schemeData.Append(ch);
                        currentOffset = ScanData(data, schemeData, endOffset,
                                ++currentOffset);
                        if (currentOffset == endOffset) {
                            return currentOffset;
                        }

                        ch = data[currentOffset];
                        chartype = (ch >= 0x80) ? CHARTYPE_NONASCII
                                : fASCIICharMap[ch];

                        if (chartype != CHARTYPE_CLOSE_PAREN) {
                            return endOffset;
                        }
                        schemeData.Append((char) ch);
                        ++currentOffset;//

                    } else if (chartype == CHARTYPE_CLOSE_PAREN) {
                        return currentOffset;

                    } else  if (chartype == CHARTYPE_CARRET) {
                        ch = data[++currentOffset];
                        chartype = (ch >= 0x80) ? CHARTYPE_NONASCII
                                : fASCIICharMap[ch];

                        if (chartype != CHARTYPE_CARRET
                                && chartype != CHARTYPE_OPEN_PAREN
                                && chartype != CHARTYPE_CLOSE_PAREN) {
                            break;
                        }
                        schemeData.Append((char) ch);
                        ++currentOffset;

                    } else {
                        schemeData.Append((char) ch);
                        ++currentOffset;//
                    }
                }

                return currentOffset;
            }

            //
            // Protected methods
            //
            /// <summary>
            /// This method adds the specified token to the token list. By
            /// default, this method allows all tokens. However, subclasses
            /// of the XPathExprScanner can override this method in order
            /// to disallow certain tokens from being used in the scanned
            /// XPath expression. This is a convenient way of allowing only
            /// a subset of XPath.
            /// </summary>
            protected internal virtual void AddToken(Tokens tokens, int token)
            {
                tokens.AddToken(token);
            }

            // addToken(int)
        }

        // class Scanner
        
        // ************************************************************************
        //  Overridden XMLDocumentHandler methods
        // ************************************************************************
        /// <summary>If the comment is a child of a matched element, then pass else return.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by application to signal an error.</exception>
        public override void Comment(XMLString text, Augmentations augs)
        {
            if (!IsChildFragmentResolved) {
                return;
            }
            base.Comment(text, augs);
        }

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
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
            if (!IsChildFragmentResolved) {
                return;
            }
            base.ProcessingInstruction(target, data, augs);
        }

        /// <summary>The start of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (!ResolveXPointer(element, attributes, augs,
                    XPointerPartConstants.EVENT_ELEMENT_START)) {

                // xml:base and xml:lang processing
                if (fFixupBase) {
                    ProcessXMLBaseAttributes(attributes);
                }
                if (fFixupLang) {
                    ProcessXMLLangAttributes(attributes);
                }

                // set the context invalid if the element till an element from the result infoset is included
                fNamespaceContext.SetContextInvalid();

                return;
            }
            base.StartElement(element, attributes, augs);
        }

        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (!ResolveXPointer(element, attributes, augs,
                    XPointerPartConstants.EVENT_ELEMENT_EMPTY)) {
                // xml:base and xml:lang processing
                if (fFixupBase) {
                    ProcessXMLBaseAttributes(attributes);
                }
                if (fFixupLang) {
                    ProcessXMLLangAttributes(attributes);
                }
                // no need to restore restoreBaseURI() for xml:base and xml:lang processing

                // set the context invalid if the element till an element from the result infoset is included
                fNamespaceContext.SetContextInvalid();
                return;
            }
            base.EmptyElement(element, attributes, augs);
        }

        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void Characters(XMLString text, Augmentations augs)
        {
            if (!IsChildFragmentResolved) {
                return;
            }
            base.Characters(text, augs);
        }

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
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            if (!IsChildFragmentResolved) {
                return;
            }
            base.IgnorableWhitespace(text, augs);
        }

        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void EndElement(QName element, Augmentations augs)
        {
            if (!ResolveXPointer(element, null, augs,
                    XPointerPartConstants.EVENT_ELEMENT_END)) {

                // no need to restore restoreBaseURI() for xml:base and xml:lang processing
                return;
            }
            base.EndElement(element, augs);
        }

        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void StartCDATA(Augmentations augs)
        {
            if (!IsChildFragmentResolved) {
                return;
            }
            base.StartCDATA(augs);
        }

        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error.</exception>
        public override void EndCDATA(Augmentations augs)
        {
            if (!IsChildFragmentResolved) {
                return;
            }
            base.EndCDATA(augs);
        }

        // ************************************************************************
        // Overridden XMLComponent methods
        // ************************************************************************
        /// <summary>
        ///
        /// Sets the value of a property. This method is called by the component
        /// manager any time after reset when a property changes value.
        ///
        /// <strong>Note:</strong> Components should silently ignore properties
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The value of the property.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                  In general, components should
        ///                                  only throw this exception if
        ///                                  it is <strong>really</strong>
        ///                                  a critical error.
        /// </exception>
        public override void SetProperty(string propertyId, object value)
        {

            // Error reporter
            if (propertyId == Constants.XERCES_PROPERTY_PREFIX
                    + Constants.ERROR_REPORTER_PROPERTY) {
                if (value != null) {
                    fXPointerErrorReporter = (XMLErrorReporter) value;
                } else {
                    fXPointerErrorReporter = null;
                }
            }

            // Error handler
            if (propertyId == Constants.XERCES_PROPERTY_PREFIX
                    + Constants.ERROR_HANDLER_PROPERTY) {
                if (value != null) {
                    fErrorHandler = (XMLErrorHandler) value;
                } else {
                    fErrorHandler = null;
                }
            }

            // xml:lang
            if (propertyId == Constants.XERCES_FEATURE_PREFIX
                    + Constants.XINCLUDE_FIXUP_LANGUAGE_FEATURE) {
                if (value != null) {
                    fFixupLang = ((bool?)value).Value;
                } else {
                    fFixupLang = false;
                }
            }

            // xml:base
            if (propertyId == Constants.XERCES_FEATURE_PREFIX
                    + Constants.XINCLUDE_FIXUP_BASE_URIS_FEATURE) {
                if (value != null) {
                    fFixupBase = ((bool?)value).Value;
                } else {
                    fFixupBase = false;
                }
            }

            //
            if (propertyId == Constants.XERCES_PROPERTY_PREFIX
                    + Constants.NAMESPACE_CONTEXT_PROPERTY) {
                fNamespaceContext = (XIncludeNamespaceSupport) value;
            }

            base.SetProperty(propertyId, value);
        }
    }
}
