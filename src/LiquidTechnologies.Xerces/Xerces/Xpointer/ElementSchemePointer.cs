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
// (org/apache/xerces/xpointer/ElementSchemePointer.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xpointer.XPointerPartConstants;

namespace LiquidTechnologies.Xerces.Xpointer
{
    /// <summary>
    ///
    /// Implements the XPointerPart interface for element() scheme specific processing.
    ///
    /// </summary>
    internal sealed class ElementSchemePointer : XPointerPart
    {
        // Fields
        
        // The Scheme Name i.e element
        private string fSchemeName;

        // The scheme Data
        private string fSchemeData;

        // The scheme Data & child sequence
        private string fShortHandPointerName;

        // Should we attempt to resolve the ChildSequence from the
        // current element position. If a ShortHand Pointer is present
        // attempt to resolve relative to the short hand pointer.
        private bool fIsResolveElement = false;

        // Has the element been found
        private bool fIsElementFound = false;

        // Was only an empty element found
        private bool fWasOnlyEmptyElementFound = false;

        // If a shorthand pointer is present and resolved
        internal bool fIsShortHand = false;

        // The depth at which the element was found
        internal int fFoundDepth = 0;

        // The XPointer element child sequence
        private int[] fChildSequence;

        // The current child position
        private int fCurrentChildPosition = 1;

        // The current child depth
        private int fCurrentChildDepth = 0;

        // The current element's child sequence
        private int[] fCurrentChildSequence;

        // Stores if the Fragment was resolved by the pointer
        private bool fIsFragmentResolved = false;

        // Stores if the Fragment was resolved by the pointer
        private ShortHandPointer fShortHandPointer;

        // The XPointer Error reporter
        internal XMLErrorReporter fErrorReporter;

        // The XPointer Error Handler
        internal XMLErrorHandler fErrorHandler;

        //
        private SymbolTable fSymbolTable;

        // ************************************************************************
        // Constructors
        // ************************************************************************
        public ElementSchemePointer()
        {
        }

        public ElementSchemePointer(SymbolTable symbolTable)
        {
            fSymbolTable = symbolTable;
        }

        public ElementSchemePointer(SymbolTable symbolTable, XMLErrorReporter errorReporter)
        {
            fSymbolTable = symbolTable;
            fErrorReporter = errorReporter;
        }

        // ************************************************************************
        // XPointerPart implementation
        // ************************************************************************
        /// <summary>
        /// Parses the XPointer expression and tokenizes it into Strings
        /// delimited by whitespace.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerProcessor.ParseXPointer"/>
        public void ParseXPointer(string xpointer)
        {

            //
            Init();

            // tokens
            Tokens tokens = new Tokens(this, fSymbolTable);

            // scanner
            Scanner scanner = new ElementSchemeScanner(this, fSymbolTable); // PORT: Java anonymous Scanner subclass

            // scan the element() XPointer expression
            int length = xpointer.Length;
            bool success = scanner.ScanExpr(fSymbolTable, tokens, xpointer, 0,
                    length);

            if (!success) {
                ReportError("InvalidElementSchemeXPointer",
                        new object[] { xpointer });
            }

            // Initialize a temp arrays to the size of token count which should
            // be atleast twice the size of child sequence, to hold the ChildSequence.
            int[] tmpChildSequence= new int[tokens.GetTokenCount() / 2 + 1];

            // the element depth
            int i = 0;

            // Traverse the scanned tokens
            while (tokens.HasMore()) {
                int token = tokens.NextToken();

                switch (token) {
                case Tokens.XPTRTOKEN_ELEM_NCNAME: {
                    // Note:  Only a single ShortHand pointer can be present

                    // The shortHand name
                    token = tokens.NextToken();
                    fShortHandPointerName = tokens.GetTokenString(token);

                    // Create a new ShortHandPointer
                    fShortHandPointer = new ShortHandPointer(fSymbolTable);
                    fShortHandPointer.SchemeName = fShortHandPointerName;

                    break;
                }
                case Tokens.XPTRTOKEN_ELEM_CHILD: {
                    tmpChildSequence[i] = tokens.NextToken();
                    i++;

                    break;
                }
                default:
                    ReportError("InvalidElementSchemeXPointer",
                            new object[] { xpointer });
                    break; // PORT: Java falls out of the switch
                }
            }

            // Initialize the arrays to the number of elements in the ChildSequence.
            fChildSequence = new int[i];
            fCurrentChildSequence = new int[i];
            Array.Copy(tmpChildSequence, 0, fChildSequence, 0, i);
        }

        /// <summary>Returns the scheme name i.e element</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SchemeName"/>
        public string SchemeName
        {
            get
            {
                return fSchemeName;
            }
            // <summary>Sets the scheme name</summary>
            // <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SetSchemeName"/>
            set
            {
                fSchemeName = value;
            }
        }

        /// <summary>Returns the scheme data</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SchemeData"/>
        public string SchemeData
        {
            get
            {
                return fSchemeData;
            }
            // <summary>Sets the scheme data</summary>
            // <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SetSchemeData"/>
            set
            {
                fSchemeData = value;
            }
        }

        /// <summary>
        /// Responsible for resolving the element() scheme XPointer.  If a ShortHand
        /// Pointer is present and it is successfully resolved and if a child
        /// sequence is present, the child sequence is resolved relative to it.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerProcessor.ResolveXPointer"/>
        public bool ResolveXPointer(QName element, XMLAttributes attributes, Augmentations augs, int @event)
        {

            bool isShortHandPointerResolved = false;

            // if a ChildSequence exisits, resolve child elements

            // if an element name exists
            if (fShortHandPointerName != null) {
                // resolve ShortHand Pointer
                isShortHandPointerResolved = fShortHandPointer.ResolveXPointer(
                        element, attributes, augs, @event);
                if (isShortHandPointerResolved) {
                    fIsResolveElement = true;
                    fIsShortHand = true;
                } else {
                    fIsResolveElement = false;
                }
            } else {
                fIsResolveElement = true;
            }

            // Added here to skip the ShortHand pointer corresponding to
            // an element if one exisits and start searching from its child
            if (fChildSequence.Length > 0) {
                fIsFragmentResolved = MatchChildSequence(element, @event);
            } else if (isShortHandPointerResolved && fChildSequence.Length <= 0) {
                // if only a resolved shorthand pointer exists
                fIsFragmentResolved = isShortHandPointerResolved;
            } else {
                fIsFragmentResolved = false;
            }

            return fIsFragmentResolved;
        }

        /// <summary>
        /// Matches the current element position in the document tree with the
        /// element position specified in the element XPointer scheme.
        /// </summary>
        /// <param name="event"></param>
        /// <returns>
        /// boolean - true if the current element position in the document
        /// tree matches theelement position specified in the element XPointer
        /// scheme.
        /// </returns>
        internal bool MatchChildSequence(QName element, int @event)
        {

            // need to resize fCurrentChildSequence
            if (fCurrentChildDepth >= fCurrentChildSequence.Length) {
                int[] tmpCurrentChildSequence= new int[fCurrentChildSequence.Length];
                Array.Copy(fCurrentChildSequence, 0, tmpCurrentChildSequence,
                        0, fCurrentChildSequence.Length);

                // Increase the size by a factor of 2 (?)
                fCurrentChildSequence = new int[fCurrentChildDepth * 2];
                Array.Copy(tmpCurrentChildSequence, 0, fCurrentChildSequence,
                        0, tmpCurrentChildSequence.Length);
            }

            //
            if (fIsResolveElement) {
                // start
                if (@event == XPointerPartConstants.EVENT_ELEMENT_START) {
                    fCurrentChildSequence[fCurrentChildDepth] = fCurrentChildPosition;
                    fCurrentChildDepth++;

                    // reset the current child position
                    fCurrentChildPosition = 1;

                    //if (!fSchemeNameFound) {
                    if ((fCurrentChildDepth <= fFoundDepth) || (fFoundDepth == 0)) {
                        if (CheckMatch()) {
                            fIsElementFound = true;
                            fFoundDepth = fCurrentChildDepth;
                        } else {
                            fIsElementFound = false;
                            fFoundDepth = 0;
                        }
                    }

                } else if (@event == XPointerPartConstants.EVENT_ELEMENT_END) {
                    if (fCurrentChildDepth == fFoundDepth) {
                        fIsElementFound = true;
                    } else if (((fCurrentChildDepth < fFoundDepth) && (fFoundDepth != 0))
                            || ((fCurrentChildDepth > fFoundDepth) // or empty element found
                            && (fFoundDepth == 0))) {
                        fIsElementFound = false;
                    }

                    // reset array position of last child
                    fCurrentChildSequence[fCurrentChildDepth] = 0;

                    fCurrentChildDepth--;
                    fCurrentChildPosition = fCurrentChildSequence[fCurrentChildDepth] + 1;

                } else if (@event == XPointerPartConstants.EVENT_ELEMENT_EMPTY) {

                    fCurrentChildSequence[fCurrentChildDepth] = fCurrentChildPosition;
                    fCurrentChildPosition++;

                    // Donot check for empty elements if the empty element is
                    // a child of a found parent element
                    if (CheckMatch()) {
                        if (!fIsElementFound) {
                            fWasOnlyEmptyElementFound = true;
                        } else {
                            fWasOnlyEmptyElementFound = false;
                        }
                        fIsElementFound = true;
                    } else {
                        fIsElementFound = false;
                        fWasOnlyEmptyElementFound = false;
                    }
                }
            }

            return fIsElementFound;
        }

        /// <summary>
        /// Matches the current position of the element being visited by checking
        /// its position and previous elements against the element XPointer expression.
        /// If a match is found it return true else false.
        /// </summary>
        /// <returns>boolean</returns>
        internal bool CheckMatch()
        {
            // If the number of elements in the ChildSequence is greater than the
            // current child depth, there is not point in checking further
            if (!fIsShortHand) {
                // If a shorthand pointer is not present traverse the children
                // and compare
                if (fChildSequence.Length <= fCurrentChildDepth + 1) {

                    for (int i = 0; i < fChildSequence.Length; i++) {
                        if (fChildSequence[i] != fCurrentChildSequence[i]) {
                            return false;
                        }
                    }
                } else {
                    return false;
                }
            } else {
                // If a shorthand pointer is present traverse the children
                // ignoring the first element of the CurrenChildSequence which
                // contains the ShortHand pointer element and compare
                if (fChildSequence.Length <= fCurrentChildDepth + 1) {

                    for (int i = 0; i < fChildSequence.Length; i++) {
                        // ensure fCurrentChildSequence is large enough
                        if (fCurrentChildSequence.Length < i + 2) {
                            return false;
                        }

                        // ignore the first element of fCurrentChildSequence
                        if (fChildSequence[i] != fCurrentChildSequence[i + 1]) {
                            return false;
                        }
                    }
                } else {
                    return false;
                }

            }

            return true;
        }

        /// <summary>
        /// Returns true if the node matches or is a child of a matching element()
        /// scheme XPointer.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerProcessor.IsFragmentResolved"/>
        public bool IsFragmentResolved
        {
            get
            {
                // Return true if the Fragment was resolved and the current Node depth
                // is greater than or equal to the depth at which the element was found
                return fIsFragmentResolved ;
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
                // if only a shorthand pointer was present
                if (fIsShortHand && fShortHandPointer != null && fChildSequence.Length <= 0) {
                    return fShortHandPointer.IsChildFragmentResolved;
                } else {
                    return fWasOnlyEmptyElementFound ? !fWasOnlyEmptyElementFound
                            : (fIsFragmentResolved && (fCurrentChildDepth >= fFoundDepth));
                }
            }
        }

        /// <summary>Reports an XPointer error</summary>
        internal void ReportError(string key, object[] arguments)
        {
            /*fErrorReporter.reportError(XPointerMessageFormatter.XPOINTER_DOMAIN,
             key, arguments, XMLErrorReporter.SEVERITY_ERROR);
             */
            throw new XNIException((fErrorReporter
                    .GetMessageFormatter(XPointerMessageFormatter.XPOINTER_DOMAIN))
                    .FormatMessage(fErrorReporter.Locale, key, arguments));
        }

        /// <summary>Initializes error handling objects</summary>
        internal void InitErrorReporter()
        {
            if (fErrorReporter == null) {
                fErrorReporter = new XMLErrorReporter();
            }
            if (fErrorHandler == null) {
                fErrorHandler = new XPointerErrorHandler();
            }
            fErrorReporter.PutMessageFormatter(
                    XPointerMessageFormatter.XPOINTER_DOMAIN,
                    new XPointerMessageFormatter());
        }

        /// <summary>Initializes the element scheme processor</summary>
        internal void Init()
        {
            fSchemeName = null;
            fSchemeData = null;
            fShortHandPointerName = null;
            fIsResolveElement = false;
            fIsElementFound = false;
            fWasOnlyEmptyElementFound = false;
            fFoundDepth = 0;
            fCurrentChildPosition = 1;
            fCurrentChildDepth = 0;
            fIsFragmentResolved = false;
            fShortHandPointer = null;

            InitErrorReporter();
        }

        // ************************************************************************
        // element() Scheme expression scanner
        // ************************************************************************
        /// <summary>List of XPointer Framework tokens.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private sealed class Tokens
        {
            private readonly ElementSchemePointer outer;

            /// <summary>
            /// XPointer element() scheme
            /// [1]    ElementSchemeData    ::=    (NCName ChildSequence?) | ChildSequence
            /// [2]    ChildSequence    ::=    ('/' [1-9] [0-9]*)+
            /// </summary>
            internal const int XPTRTOKEN_ELEM_NCNAME = 0;

            internal const int XPTRTOKEN_ELEM_CHILD = 1;

            // Token names
            private readonly string[] fgTokenNames = { "XPTRTOKEN_ELEM_NCNAME",
                "XPTRTOKEN_ELEM_CHILD" };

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
            internal Tokens(ElementSchemePointer outer, SymbolTable symbolTable)
            {
                this.outer = outer;
                fTokens = new int[INITIAL_TOKEN_COUNT];
                fTokenNames = new Hashtable();
                            fSymbolTable = symbolTable;

                            fTokenNames[JavaInteger.ValueOf(XPTRTOKEN_ELEM_NCNAME)] = "XPTRTOKEN_ELEM_NCNAME";
                            fTokenNames[JavaInteger.ValueOf(XPTRTOKEN_ELEM_CHILD)] = "XPTRTOKEN_ELEM_CHILD";
            }

            /*
            * Returns the token String
            * @param token The index of the token
            * @return String The token string
            */
            internal string GetTokenString(int token)
            {
                return (string) fTokenNames[JavaInteger.ValueOf(token)];
            }

            /// <summary>Returns the token String</summary>
            /// <param name="token">The index of the token</param>
            /// <returns>String The token string</returns>
            private int? GetToken(int token)
            {
                return (int?) fTokenNames[JavaInteger.ValueOf(token)];
            }

            /// <summary>Add the specified string as a token.</summary>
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

            /// <summary>Add the specified int token.</summary>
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
            /// Returns true if the <see cref="GetNextToken"/> method
            /// returns a valid token.
            /// </summary>
            internal bool HasMore()
            {
                return fCurrentTokenIndex < fTokenCount;
            }

            /// <summary>
            /// Obtains the token at the current position, then advance
            /// the current position by one.
            ///
            /// If there's no such next token, this method throws
            /// <c>new XNIException("InvalidXPointerExpression");</c>.
            /// </summary>
            internal int NextToken()
            {
                if (fCurrentTokenIndex == fTokenCount)
                    outer.ReportError("XPointerElementSchemeProcessingError", null);
                return fTokens[fCurrentTokenIndex++];
            }

            /// <summary>
            /// Obtains the token at the current position, without advancing
            /// the current position.
            ///
            /// If there's no such next token, this method throws
            /// <c>new XNIException("InvalidXPointerExpression");</c>.
            /// </summary>
            private int PeekToken()
            {
                if (fCurrentTokenIndex == fTokenCount)
                    outer.ReportError("XPointerElementSchemeProcessingError", null);
                return fTokens[fCurrentTokenIndex];
            }

            /// <summary>
            /// Obtains the token at the current position as a String.
            ///
            /// If there's no current token or if the current token
            /// is not a string token, this method throws
            /// If there's no such next token, this method throws
            /// <c>new XNIException("InvalidXPointerExpression");</c>.
            /// </summary>
            private string NextTokenAsString()
            {
                string s = GetTokenString(NextToken());
                if (s == null)
                    outer.ReportError("XPointerElementSchemeProcessingError", null);
                return s;
            }

            /// <summary>Returns the number of tokens.</summary>
            internal int GetTokenCount()
            {
                return fTokenCount;
            }
        }

        /// <summary>The XPointer expression scanner.  Scans the XPointer framework expression.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        /// <summary>PORT: Java anonymous Scanner subclass: accepts only element() scheme tokens.</summary>
        private sealed class ElementSchemeScanner : Scanner
        {
            private readonly ElementSchemePointer outer;

            internal ElementSchemeScanner(ElementSchemePointer outer, SymbolTable symbolTable) : base(outer, symbolTable)
            {
                this.outer = outer;
            }

            protected internal override void AddToken(Tokens tokens, int token)
            {
                if (token == Tokens.XPTRTOKEN_ELEM_CHILD
                        || token == Tokens.XPTRTOKEN_ELEM_NCNAME)
                {
                    base.AddToken(tokens, token);
                    return;
                }
                outer.ReportError("InvalidElementSchemeToken", new object[] { tokens.GetTokenString(token) });
            }
        }

        private class Scanner
        {
            private readonly ElementSchemePointer outer;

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
            private const sbyte CHARTYPE_INVALID = 0, // invalid XML characters, control characters and 7F
                CHARTYPE_OTHER = 1, // A valid XML character (possibly invalid NCNameChar) that does not fall in one of the other categories
                CHARTYPE_MINUS = 2, // '-' (0x2D)
                CHARTYPE_PERIOD = 3, // '.' (0x2E)
                CHARTYPE_SLASH = 4, // '/' (0x2F)
                CHARTYPE_DIGIT = 5, // '0'-'9' (0x30 to 0x39)
                CHARTYPE_LETTER = 6, // 'A'-'Z' or 'a'-'z' (0x41 to 0x5A and 0x61 to 0x7A)
                CHARTYPE_UNDERSCORE = 7, // '_' (0x5F)
                CHARTYPE_NONASCII = 8;

            // Non-ASCII Unicode codepoint (>= 0x80)
            private readonly sbyte[] fASCIICharMap = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
                0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 2, 2, 4, 5, 5, 5, 5, 5,
                5, 5, 5, 5, 5, 1, 1, 1, 1, 1, 1, 1, 6, 6, 6, 6, 6, 6, 6, 6, 6,
                6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 1, 1, 1, 1,
                7, 1, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
                6, 6, 6, 6, 6, 6, 6, 1, 1, 1, 1, 1 };

            /**
            * Symbol literals
            */
            
            //
            // Data
            //
            /// <summary>Symbol table.</summary>
            private SymbolTable fSymbolTable;

            //
            // Constructors
            //
            /// <summary>Constructs an XPath expression scanner.</summary>
            /// <param name="symbolTable">SymbolTable</param>
            internal Scanner(ElementSchemePointer outer, SymbolTable symbolTable)
            {
                this.outer = outer;
                // save pool and tokens
                fSymbolTable = symbolTable;
            }

            // <init>(SymbolTable)
            /// <summary>Scans the XPointer Expression</summary>
            internal bool ScanExpr(SymbolTable symbolTable, Tokens tokens, string data, int currentOffset, int endOffset)
            {

                int ch;
                int nameOffset;
                string nameHandle = null;

                while (true) {
                    if (currentOffset == endOffset) {
                        break;
                    }

                    ch = data[currentOffset];
                    sbyte chartype = (ch >= 0x80) ? CHARTYPE_NONASCII
                            : fASCIICharMap[ch];

                    //
                    // [1]    ElementSchemeData    ::=    (NCName ChildSequence?) | ChildSequence
                    // [2]    ChildSequence    ::=    ('/' [1-9] [0-9]*)+
                    //

                    switch (chartype) {

                    case CHARTYPE_INVALID:
                        outer.ReportError("InvalidElementSchemeXPointer",
                                new object[] { data });
                        return false;

                    case CHARTYPE_SLASH:
                        // if last character is '/', break and report an error
                        if (++currentOffset == endOffset) {
                            return false;
                        }

                        AddToken(tokens, Tokens.XPTRTOKEN_ELEM_CHILD);
                        ch = data[currentOffset];

                        // ChildSequence    ::=    ('/' [1-9] [0-9]*)+
                        int child = 0;
                        while (ch >= '0' && ch <= '9') {
                            child = (child * 10) + (ch - '0');
                            if (++currentOffset == endOffset) {
                                break;
                            }
                            ch = data[currentOffset];
                        }

                        // An invalid child sequence character
                        if (child == 0) {
                            outer.ReportError("InvalidChildSequenceCharacter",
                                    new object[] { JavaCharacter.ValueOf((char) ch) });
                            return false;
                        }

                        tokens.AddToken(child);

                        break;

                    case CHARTYPE_DIGIT:
                    case CHARTYPE_LETTER:
                    case CHARTYPE_MINUS:
                    case CHARTYPE_NONASCII:
                    case CHARTYPE_OTHER:
                    case CHARTYPE_PERIOD:
                    case CHARTYPE_UNDERSCORE:
                        // Scan the ShortHand Pointer NCName
                        nameOffset = currentOffset;
                        currentOffset = ScanNCName(data, endOffset, currentOffset);

                        if (currentOffset == nameOffset) {
                            //return false;
                            outer.ReportError("InvalidNCNameInElementSchemeData",
                                    new object[] { data });
                            return false;
                        }

                        if (currentOffset < endOffset) {
                            ch = data[currentOffset];
                        } else {
                            ch = -1;
                        }

                        nameHandle = symbolTable.AddSymbol(data.Substring(nameOffset, currentOffset - nameOffset));
                        AddToken(tokens, Tokens.XPTRTOKEN_ELEM_NCNAME);
                        tokens.AddToken(nameHandle);

                        break;
                    }
                }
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
    }
}
