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
// (org/apache/xerces/impl/xpath/XPath20ParserTokenManager.java, commit d1046958).

using System;
using System.IO;

namespace LiquidTechnologies.Xerces.Impl.Xpath
{
    /// <summary>(Parser generated using JavaCC)</summary>
    public class XPath20ParserTokenManager
    {
        /// <summary>Debug output.</summary>
        public TextWriter debugStream = Console.Out;

        /// <summary>Set debug output.</summary>
        public virtual void SetDebugStream(TextWriter ds)
        {
            debugStream = ds;
        }

        private int JjStopStringLiteralDfa_0(int pos, long active0)
        {
            switch (pos) {
            case 0:
                if ((active0 & 0x800000L) != 0L)
                    return 23;
                if ((active0 & 0x400000L) != 0L)
                    return 24;
                if ((active0 & 0x3cL) != 0L) {
                    jjmatchedKind = 19;
                    return 22;
                }
                return -1;
            case 1:
                if ((active0 & 0x28L) != 0L)
                    return 22;
                if ((active0 & 0x400000L) != 0L)
                    return 4;
                if ((active0 & 0x800000L) != 0L)
                    return 9;
                if ((active0 & 0x14L) != 0L) {
                    jjmatchedKind = 19;
                    jjmatchedPos = 1;
                    return 22;
                }
                return -1;
            case 2:
                if ((active0 & 0x4L) != 0L)
                    return 22;
                if ((active0 & 0x10L) != 0L) {
                    jjmatchedKind = 19;
                    jjmatchedPos = 2;
                    return 22;
                }
                return -1;
            default:
                return -1;
            }
        }

        private int JjStartNfa_0(int pos, long active0)
        {
            return JjMoveNfa_0(JjStopStringLiteralDfa_0(pos, active0), pos + 1);
        }

        private int JjStopAtPos(int pos, int kind)
        {
            jjmatchedKind = kind;
            jjmatchedPos = pos;
            return pos + 1;
        }

        private int JjMoveStringLiteralDfa0_0()
        {
            switch ((int) curChar) {
            case 10:
                return JjStopAtPos(0, 25);
            case 33:
                return JjMoveStringLiteralDfa1_0(0x1000L);
            case 34:
                return JjMoveStringLiteralDfa1_0(0x400000L);
            case 39:
                return JjMoveStringLiteralDfa1_0(0x800000L);
            case 40:
                return JjStopAtPos(0, 9);
            case 41:
                return JjStopAtPos(0, 10);
            case 58:
                return JjStopAtPos(0, 6);
            case 60:
                jjmatchedKind = 13;
                return JjMoveStringLiteralDfa1_0(0x8000L);
            case 61:
                return JjStopAtPos(0, 11);
            case 62:
                jjmatchedKind = 14;
                return JjMoveStringLiteralDfa1_0(0x10000L);
            case 63:
                return JjStopAtPos(0, 8);
            case 64:
                return JjStopAtPos(0, 7);
            case 97:
                return JjMoveStringLiteralDfa1_0(0x24L);
            case 99:
                return JjMoveStringLiteralDfa1_0(0x10L);
            case 111:
                return JjMoveStringLiteralDfa1_0(0x8L);
            default:
                return JjMoveNfa_0(0, 0);
            }
        }

        private int JjMoveStringLiteralDfa1_0(long active0)
        {
            try {
                curChar = input_stream.ReadChar();
            } catch (IOException) {
                JjStopStringLiteralDfa_0(0, active0);
                return 1;
            }
            switch ((int) curChar) {
            case 34:
                if ((active0 & 0x400000L) != 0L)
                    return JjStartNfaWithStates_0(1, 22, 4);
                break;
            case 39:
                if ((active0 & 0x800000L) != 0L)
                    return JjStartNfaWithStates_0(1, 23, 9);
                break;
            case 61:
                if ((active0 & 0x1000L) != 0L)
                    return JjStopAtPos(1, 12);
                else if ((active0 & 0x8000L) != 0L)
                    return JjStopAtPos(1, 15);
                else if ((active0 & 0x10000L) != 0L)
                    return JjStopAtPos(1, 16);
                break;
            case 97:
                return JjMoveStringLiteralDfa2_0(active0, 0x10L);
            case 110:
                return JjMoveStringLiteralDfa2_0(active0, 0x4L);
            case 114:
                if ((active0 & 0x8L) != 0L)
                    return JjStartNfaWithStates_0(1, 3, 22);
                break;
            case 115:
                if ((active0 & 0x20L) != 0L)
                    return JjStartNfaWithStates_0(1, 5, 22);
                break;
            default:
                break;
            }
            return JjStartNfa_0(0, active0);
        }

        private int JjMoveStringLiteralDfa2_0(long old0, long active0)
        {
            if (((active0 &= old0)) == 0L)
                return JjStartNfa_0(0, old0);
            try {
                curChar = input_stream.ReadChar();
            } catch (IOException) {
                JjStopStringLiteralDfa_0(1, active0);
                return 2;
            }
            switch ((int) curChar) {
            case 100:
                if ((active0 & 0x4L) != 0L)
                    return JjStartNfaWithStates_0(2, 2, 22);
                break;
            case 115:
                return JjMoveStringLiteralDfa3_0(active0, 0x10L);
            default:
                break;
            }
            return JjStartNfa_0(1, active0);
        }

        private int JjMoveStringLiteralDfa3_0(long old0, long active0)
        {
            if (((active0 &= old0)) == 0L)
                return JjStartNfa_0(1, old0);
            try {
                curChar = input_stream.ReadChar();
            } catch (IOException) {
                JjStopStringLiteralDfa_0(2, active0);
                return 3;
            }
            switch ((int) curChar) {
            case 116:
                if ((active0 & 0x10L) != 0L)
                    return JjStartNfaWithStates_0(3, 4, 22);
                break;
            default:
                break;
            }
            return JjStartNfa_0(2, active0);
        }

        private int JjStartNfaWithStates_0(int pos, int kind, int state)
        {
            jjmatchedKind = kind;
            jjmatchedPos = pos;
            try {
                curChar = input_stream.ReadChar();
            } catch (IOException) {
                return pos + 1;
            }
            return JjMoveNfa_0(state, pos + 1);
        }

        internal static readonly long[] jjbitVec0 = { 0x0L, 0x0L, unchecked((long) 0xffffffffffffffffUL),
            unchecked((long) 0xffffffffffffffffUL) };

        private int JjMoveNfa_0(int startState, int curPos)
        {
            int startsAt = 0;
            jjnewStateCnt = 23;
            int i = 1;
            jjstateSet[0] = startState;
            int kind = 0x7fffffff;
            for (;;) {
                if (++jjround == 0x7fffffff)
                    ReInitRounds();
                if (curChar < 64) {
                    long l = 1L << curChar;
                    do {
                        switch (jjstateSet[--i]) {
                        case 23:
                            if ((unchecked((long) 0xffffff7fffffffffUL) & l) != 0L)
                                JjCheckNAddStates(0, 2);
                            else if (curChar == 39) {
                                if (kind > 24)
                                    kind = 24;
                            }
                            if (curChar == 39)
                                jjstateSet[jjnewStateCnt++] = 9;
                            break;
                        case 24:
                            if ((unchecked((long) 0xfffffffbffffffffUL) & l) != 0L)
                                JjCheckNAddStates(3, 5);
                            else if (curChar == 34) {
                                if (kind > 24)
                                    kind = 24;
                            }
                            if (curChar == 34)
                                jjstateSet[jjnewStateCnt++] = 4;
                            break;
                        case 0:
                            if ((0x3ff600000000000L & l) != 0L) {
                                if (kind > 21)
                                    kind = 21;
                            } else if (curChar == 39)
                                JjCheckNAddStates(0, 2);
                            else if (curChar == 34)
                                JjCheckNAddStates(3, 5);
                            if ((0x3ff000000000000L & l) != 0L) {
                                if (kind > 17)
                                    kind = 17;
                                JjCheckNAddStates(6, 9);
                            } else if (curChar == 46)
                                JjCheckNAdd(1);
                            break;
                        case 1:
                            if ((0x3ff000000000000L & l) == 0L)
                                break;
                            if (kind > 17)
                                kind = 17;
                            JjCheckNAdd(1);
                            break;
                        case 2:
                            if ((0x3ff600000000000L & l) != 0L && kind > 21)
                                kind = 21;
                            break;
                        case 3:
                        case 4:
                            if (curChar == 34)
                                JjCheckNAddStates(3, 5);
                            break;
                        case 5:
                            if (curChar == 34)
                                jjstateSet[jjnewStateCnt++] = 4;
                            break;
                        case 6:
                            if ((unchecked((long) 0xfffffffbffffffffUL) & l) != 0L)
                                JjCheckNAddStates(3, 5);
                            break;
                        case 7:
                            if (curChar == 34 && kind > 24)
                                kind = 24;
                            break;
                        case 8:
                        case 9:
                            if (curChar == 39)
                                JjCheckNAddStates(0, 2);
                            break;
                        case 10:
                            if (curChar == 39)
                                jjstateSet[jjnewStateCnt++] = 9;
                            break;
                        case 11:
                            if ((unchecked((long) 0xffffff7fffffffffUL) & l) != 0L)
                                JjCheckNAddStates(0, 2);
                            break;
                        case 12:
                            if (curChar == 39 && kind > 24)
                                kind = 24;
                            break;
                        case 13:
                            if ((0x3ff000000000000L & l) == 0L)
                                break;
                            if (kind > 17)
                                kind = 17;
                            JjCheckNAddStates(6, 9);
                            break;
                        case 14:
                            if ((0x3ff000000000000L & l) == 0L)
                                break;
                            if (kind > 17)
                                kind = 17;
                            JjCheckNAddStates(10, 12);
                            break;
                        case 15:
                            if (curChar != 46)
                                break;
                            if (kind > 17)
                                kind = 17;
                            JjCheckNAddTwoStates(16, 17);
                            break;
                        case 16:
                            if ((0x3ff000000000000L & l) == 0L)
                                break;
                            if (kind > 17)
                                kind = 17;
                            JjCheckNAddTwoStates(16, 17);
                            break;
                        case 18:
                            if ((0x280000000000L & l) != 0L)
                                JjCheckNAdd(19);
                            break;
                        case 19:
                            if ((0x3ff000000000000L & l) == 0L)
                                break;
                            if (kind > 17)
                                kind = 17;
                            JjCheckNAdd(19);
                            break;
                        case 20:
                            if ((0x3ff000000000000L & l) == 0L)
                                break;
                            if (kind > 18)
                                kind = 18;
                            JjCheckNAdd(20);
                            break;
                        case 22:
                            if ((0x3ff600000000000L & l) == 0L)
                                break;
                            if (kind > 19)
                                kind = 19;
                            jjstateSet[jjnewStateCnt++] = 22;
                            break;
                        default:
                            break;
                        }
                    } while (i != startsAt);
                } else if (curChar < 128) {
                    long l = 1L << (curChar & 077);
                    do {
                        switch (jjstateSet[--i]) {
                        case 23:
                        case 11:
                            JjCheckNAddStates(0, 2);
                            break;
                        case 24:
                        case 6:
                            JjCheckNAddStates(3, 5);
                            break;
                        case 0:
                            if ((0x7fffffe87fffffeL & l) != 0L) {
                                if (kind > 19)
                                    kind = 19;
                                JjCheckNAdd(22);
                            }
                            if ((0x7fffffe87fffffeL & l) != 0L) {
                                if (kind > 21)
                                    kind = 21;
                            }
                            break;
                        case 2:
                            if ((0x7fffffe87fffffeL & l) != 0L && kind > 21)
                                kind = 21;
                            break;
                        case 17:
                            if ((0x2000000020L & l) != 0L)
                                JjAddStates(13, 14);
                            break;
                        case 21:
                        case 22:
                            if ((0x7fffffe87fffffeL & l) == 0L)
                                break;
                            if (kind > 19)
                                kind = 19;
                            JjCheckNAdd(22);
                            break;
                        default:
                            break;
                        }
                    } while (i != startsAt);
                } else {
                    int i2 = (curChar & 0xff) >> 6;
                    long l2 = 1L << (curChar & 077);
                    do {
                        switch (jjstateSet[--i]) {
                        case 23:
                        case 11:
                            if ((jjbitVec0[i2] & l2) != 0L)
                                JjCheckNAddStates(0, 2);
                            break;
                        case 24:
                        case 6:
                            if ((jjbitVec0[i2] & l2) != 0L)
                                JjCheckNAddStates(3, 5);
                            break;
                        default:
                            break;
                        }
                    } while (i != startsAt);
                }
                if (kind != 0x7fffffff) {
                    jjmatchedKind = kind;
                    jjmatchedPos = curPos;
                    kind = 0x7fffffff;
                }
                ++curPos;
                if ((i = jjnewStateCnt) == (startsAt = 23 - (jjnewStateCnt = startsAt)))
                    return curPos;
                try {
                    curChar = input_stream.ReadChar();
                } catch (IOException) {
                    return curPos;
                }
            }
        }

        internal static readonly int[] jjnextStates = { 10, 11, 12, 5, 6, 7, 14, 15, 17, 20,
            14, 15, 17, 18, 19, };

        /// <summary>Token literal values.</summary>
        public static readonly string[] jjstrLiteralImages = { "", null,
            "\u0061\u006e\u0064", "\u006f\u0072", "\u0063\u0061\u0073\u0074", "\u0061\u0073", "\u003a",
            "\u0040", "\u003f", "\u0028", "\u0029", "\u003d", "\u0021\u003d", "\u003c", "\u003e",
            "\u003c\u003d", "\u003e\u003d", null, null, null, null, null, "\u0022\u0022",
            "\u0027\u0027", null, "\u000a", };

        /// <summary>Lexer state names.</summary>
        public static readonly string[] lexStateNames = { "DEFAULT", };

        internal static readonly long[] jjtoToken = { 0x3fffffdL, };

        internal static readonly long[] jjtoSkip = { 0x2L, };

        protected internal SimpleCharStream input_stream;

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly int[] jjrounds;

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly int[] jjstateSet;

        protected internal char curChar;

        /// <summary>Constructor.</summary>
        public XPath20ParserTokenManager(SimpleCharStream stream)
        {
            jjrounds = new int[23];
            jjstateSet = new int[46];
                    if (SimpleCharStream.staticFlag)
                        throw new Exception(
                                "ERROR: Cannot use a static CharStream class with a non-static lexical analyzer.");
                    input_stream = stream;
        }

        /// <summary>Constructor.</summary>
        public XPath20ParserTokenManager(SimpleCharStream stream, int lexState) : this(stream)
        {

            SwitchTo(lexState);
        }

        /// <summary>Reinitialise parser.</summary>
        public virtual void ReInit(SimpleCharStream stream)
        {
            jjmatchedPos = jjnewStateCnt = 0;
            curLexState = defaultLexState;
            input_stream = stream;
            ReInitRounds();
        }

        private void ReInitRounds()
        {
            int i;
            jjround = unchecked((int) 0x80000001);
            for (i = 23; i-- > 0;)
                jjrounds[i] = unchecked((int) 0x80000000);
        }

        /// <summary>Reinitialise parser.</summary>
        public virtual void ReInit(SimpleCharStream stream, int lexState)
        {
            ReInit(stream);
            SwitchTo(lexState);
        }

        /// <summary>Switch to specified lex state.</summary>
        public virtual void SwitchTo(int lexState)
        {
            if (lexState >= 1 || lexState < 0)
                throw new XPathException("c-general-xpath");
            else
                curLexState = lexState;
        }

        protected internal virtual Token JjFillToken()
        {
            Token t;
            string curTokenImage;
            int beginLine;
            int endLine;
            int beginColumn;
            int endColumn;
            string im = jjstrLiteralImages[jjmatchedKind];
            curTokenImage = (im == null) ? input_stream.GetImage() : im;
            beginLine = input_stream.BeginLine;
            beginColumn = input_stream.BeginColumn;
            endLine = input_stream.EndLine;
            endColumn = input_stream.EndColumn;
            t = Token.NewToken(jjmatchedKind, curTokenImage);

            t.beginLine = beginLine;
            t.endLine = endLine;
            t.beginColumn = beginColumn;
            t.endColumn = endColumn;

            return t;
        }

        internal int curLexState = 0;

        internal int defaultLexState = 0;

        internal int jjnewStateCnt;

        internal int jjround;

        internal int jjmatchedPos;

        internal int jjmatchedKind;

        /// <summary>Get the next Token.</summary>
        public virtual Token NextToken
        {
            get
            {
                Token matchedToken;
                int curPos = 0;

                for (;;) {
                    try {
                        curChar = input_stream.BeginToken();
                    } catch (IOException) {
                        jjmatchedKind = 0;
                        matchedToken = JjFillToken();
                        return matchedToken;
                    }

                    try {
                        input_stream.Backup(0);
                        while (curChar <= 32 && (0x100000000L & (1L << curChar)) != 0L)
                            curChar = input_stream.BeginToken();
                    } catch (IOException) {
                        goto EOFLoop_continue;
                    }
                    jjmatchedKind = 0x7fffffff;
                    jjmatchedPos = 0;
                    curPos = JjMoveStringLiteralDfa0_0();
                    if (jjmatchedKind != 0x7fffffff) {
                        if (jjmatchedPos + 1 < curPos)
                            input_stream.Backup(curPos - jjmatchedPos - 1);
                        if ((jjtoToken[jjmatchedKind >> 6] & (1L << (jjmatchedKind & 077))) != 0L) {
                            matchedToken = JjFillToken();
                            return matchedToken;
                        } else {
                            goto EOFLoop_continue;
                        }
                    }
                    int error_line = input_stream.EndLine;
                    int error_column = input_stream.EndColumn;
                    bool EOFSeen = false;
                    try {
                        input_stream.ReadChar();
                        input_stream.Backup(1);
                    } catch (IOException) {
                        EOFSeen = true;
                        if (curChar == '\n' || curChar == '\r') {
                            error_line++;
                            error_column = 0;
                        } else
                            error_column++;
                    }
                    if (!EOFSeen) {
                        input_stream.Backup(1);
                    }
                    throw new XPathException("c-general-xpath");
                    EOFLoop_continue: ;
                }
            }
        }

        private void JjCheckNAdd(int state)
        {
            if (jjrounds[state] != jjround) {
                jjstateSet[jjnewStateCnt++] = state;
                jjrounds[state] = jjround;
            }
        }

        private void JjAddStates(int start, int end)
        {
            do {
                jjstateSet[jjnewStateCnt++] = jjnextStates[start];
            } while (start++ != end);
        }

        private void JjCheckNAddTwoStates(int state1, int state2)
        {
            JjCheckNAdd(state1);
            JjCheckNAdd(state2);
        }

        private void JjCheckNAddStates(int start, int end)
        {
            do {
                JjCheckNAdd(jjnextStates[start]);
            } while (start++ != end);
        }
    }
}
