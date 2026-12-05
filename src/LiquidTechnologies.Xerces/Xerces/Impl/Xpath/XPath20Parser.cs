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
// (org/apache/xerces/impl/xpath/XPath20Parser.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Xpath
{
    /// <summary>
    /// Lexical analyzer and parser for test XPath expressions. This parser
    /// implementation constructs a syntax tree for valid test XPath expressions
    /// which can be later evaluated.
    ///
    /// (Parser generated using JavaCC)
    /// </summary>
    public class XPath20Parser
    {
        public const int EOF = 0;

        public const int KEYWORD_AND = 2;

        public const int KEYWORD_OR = 3;

        public const int KEYWORD_CAST = 4;

        public const int KEYWORD_AS = 5;

        public const int SYMBOL_COLON = 6;

        public const int SYMBOL_AT = 7;

        public const int SYMBOL_QUESTION = 8;

        public const int OPEN_PARAN = 9;

        public const int CLOSE_PARAN = 10;

        public const int SYMBOL_EQ = 11;

        public const int SYMBOL_NE = 12;

        public const int SYMBOL_LT = 13;

        public const int SYMBOL_GT = 14;

        public const int SYMBOL_LE = 15;

        public const int SYMBOL_GE = 16;

        public const int NUMERIC_LITERAL = 17;

        public const int DIGITS = 18;

        public const int NCNAME = 19;

        public const int NCNAME_START_CHAR = 20;

        public const int NCNAME_CHAR = 21;

        public const int ESCAPE_QUOTE = 22;

        public const int ESCAPE_APOS = 23;

        public const int STRING_LITERAL = 24;

        /// <summary>Lexical state.</summary>
        public const int DEFAULT = 0;

        /// <summary>Literal token values.</summary>
        internal string[] tokenImage = {
      "<EOF>",
      "\" \"",
      "\"and\"",
      "\"or\"",
      "\"cast\"",
      "\"as\"",
      "\":\"",
      "\"@\"",
      "\"?\"",
      "\"(\"",
      "\")\"",
      "\"=\"",
      "\"!=\"",
      "\"<\"",
      "\">\"",
      "\"<=\"",
      "\">=\"",
      "<NUMERIC_LITERAL>",
      "<DIGITS>",
      "<NCNAME>",
      "<NCNAME_START_CHAR>",
      "<NCNAME_CHAR>",
      "\"\\\"\\\"\"",
      "\"\\\'\\\'\"",
      "<STRING_LITERAL>",
      "\"\\n\"",
    };

        protected internal readonly NamespaceContext fNsContext;

        public virtual XPathSyntaxTreeNode ParseExpression()
        {
            return Test();
        }

        private XPathSyntaxTreeNode Test()
        {
            XPathSyntaxTreeNode n;
            n = OrExpr();
            ConsumeToken(25);
            return n;
        }

        private XPathSyntaxTreeNode OrExpr()
        {
            XPathSyntaxTreeNode n1, n2;
            n1 = AndExpr();
            while (true) {
                switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
                case KEYWORD_OR:
                    break;

                default:
                    array1[0] = gen;
                    goto label_1_break;
                }
                ConsumeToken(KEYWORD_OR);
                n2 = AndExpr();
                return new ConjunctionNode(ConjunctionNode.OR, n1, n2);
            }
            label_1_break: ;
            return n1;
        }

        private XPathSyntaxTreeNode AndExpr()
        {
            XPathSyntaxTreeNode n1, n2;
            n1 = BooleanExpr();
            while (true) {
                switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
                case KEYWORD_AND:
                    break;

                default:
                    array1[1] = gen;
                    goto label_2_break;
                }

                ConsumeToken(KEYWORD_AND);
                n2 = BooleanExpr();
                return new ConjunctionNode(ConjunctionNode.AND, n1, n2);
            }
            label_2_break: ;
            return n1;
        }

        private XPathSyntaxTreeNode BooleanExpr()
        {
            XPathSyntaxTreeNode n1, n2;
            QName name;
            int comp;
            switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
            case OPEN_PARAN:
                ConsumeToken(OPEN_PARAN);
                n1 = OrExpr();
                ConsumeToken(CLOSE_PARAN);
                return n1;

            case NCNAME:
                name = QName();
                ConsumeToken(OPEN_PARAN);
                if ("not".Equals(name.localpart, StringComparison.Ordinal) && "http://www.w3.org/2005/xpath-functions".Equals(name.uri, StringComparison.Ordinal)) {
                    n1 = OrExpr();
                    ConsumeToken(CLOSE_PARAN);
                    return new FunctionNode(name, n1);
                }
                n1 = SimpleValue();
                ConsumeToken(CLOSE_PARAN);
                n1 = new CastNode(n1, name);
                switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
                case SYMBOL_EQ:
                case SYMBOL_NE:
                case SYMBOL_LT:
                case SYMBOL_GT:
                case SYMBOL_LE:
                case SYMBOL_GE:
                    comp = Comparator();
                    n2 = ValueExpr();
                    return new CompNode(comp, n1, n2);

                default:
                    array1[2] = gen;
                    break; // PORT: Java falls out of the switch
                }
                return n1;
            case SYMBOL_AT:
            case NUMERIC_LITERAL:
            case STRING_LITERAL:
                n1 = CastExpr();
                switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
                case SYMBOL_EQ:
                case SYMBOL_NE:
                case SYMBOL_LT:
                case SYMBOL_GT:
                case SYMBOL_LE:
                case SYMBOL_GE:
                    comp = Comparator();
                    n2 = CastExpr();
                    return new CompNode(comp, n1, n2);

                default:
                    array1[2] = gen;
                    break; // PORT: Java falls out of the switch
                }
                return n1;

            default:
                array1[3] = gen;
                ConsumeToken(-1);
                throw new XPathException("c-general-xpath");
            }
        }

        private QName QName()
        {
            Token t1, t2;
            QName name;
            t1 = ConsumeToken(NCNAME);
            switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
            case SYMBOL_COLON:
                ConsumeToken(SYMBOL_COLON);
                t2 = ConsumeToken(NCNAME);
                // TODO: better way to intern the strings
                string prefix = t1.image.Intern();
                string local = t2.image.Intern();
                name = new QName(prefix, local, prefix + ':' + local, fNsContext.GetURI(prefix));
                break;
            default:
                // TODO: better way to intern the strings
                local = t1.image.Intern();
                name = new QName(null, local, local, null);
                array1[4] = gen;
                break; // PORT: Java falls out of the switch
            }
            return name;
        }

        private int Comparator()
        {
            switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
            case SYMBOL_EQ:
                ConsumeToken(SYMBOL_EQ);
                return CompNode.EQ;

            case SYMBOL_NE:
                ConsumeToken(SYMBOL_NE);
                return CompNode.NE;

            case SYMBOL_GT:
                ConsumeToken(SYMBOL_GT);
                return CompNode.GT;

            case SYMBOL_LT:
                ConsumeToken(SYMBOL_LT);
                return CompNode.LT;

            case SYMBOL_GE:
                ConsumeToken(SYMBOL_GE);
                return CompNode.GE;

            case SYMBOL_LE:
                ConsumeToken(SYMBOL_LE);
                return CompNode.LE;

            default:
                array1[5] = gen;
                ConsumeToken(-1);
                throw new XPathException("c-general-xpath");
            }
        }

        private XPathSyntaxTreeNode ValueExpr()
        {
            switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
            case NCNAME:
                QName name = QName();
                ConsumeToken(OPEN_PARAN);
                XPathSyntaxTreeNode n1 = SimpleValue();
                ConsumeToken(CLOSE_PARAN);
                return new CastNode(n1, name);
            case SYMBOL_AT:
            case NUMERIC_LITERAL:
            case STRING_LITERAL:
                return CastExpr();
            default:
                array1[3] = gen;
                ConsumeToken(-1);
                throw new XPathException("c-general-xpath");
            }
        }

        private XPathSyntaxTreeNode CastExpr()
        {
            XPathSyntaxTreeNode n;
            QName name;
            n = SimpleValue();
            switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
            case KEYWORD_CAST:
                ConsumeToken(KEYWORD_CAST);
                ConsumeToken(KEYWORD_AS);
                name = QName();
                switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
                case SYMBOL_QUESTION:
                    ConsumeToken(SYMBOL_QUESTION);
                    break;
                default:
                    array1[6] = gen;
                    break; // PORT: Java falls out of the switch
                }
                return new CastNode(n, name);

            default:
                array1[7] = gen;
                break; // PORT: Java falls out of the switch
            }
            return n;
        }

        private XPathSyntaxTreeNode SimpleValue()
        {
            XPathSyntaxTreeNode n;
            switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
            case SYMBOL_AT:
                n = AttrName();
                return n;

            case NUMERIC_LITERAL:
            case STRING_LITERAL:
                n = Literal();
                return n;

            default:
                array1[8] = gen;
                ConsumeToken(-1);
                throw new XPathException("c-general-xpath");
            }
        }

        private XPathSyntaxTreeNode AttrName()
        {
            ConsumeToken(SYMBOL_AT);
            return new AttrNode(NameTest());
        }

        private XPathSyntaxTreeNode Literal()
        {
            Token t;
            switch ((nextTokenIndex == -1) ? NextToken() : nextTokenIndex) {
            case NUMERIC_LITERAL:
                t = ConsumeToken(NUMERIC_LITERAL);
                return new LiteralNode(t.image, true);

            case STRING_LITERAL:
                t = ConsumeToken(STRING_LITERAL);
                return new LiteralNode(t.image.Substring(1, (t.image
                        .Length - 1) - 1), false);

            default:
                array1[9] = gen;
                ConsumeToken(-1);
                throw new XPathException("c-general-xpath");
            }
        }

        private QName NameTest()
        {
            QName t;
            t = QName();
            return t;
        }

        /// <summary>Generated Token Manager.</summary>
        public XPath20ParserTokenManager tokenSource;

        internal SimpleCharStream inputStream;

        /// <summary>Current token.</summary>
        public Token token;

        /// <summary>Next token.</summary>
        public Token nextToken;

        private int nextTokenIndex;

        private int gen;

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly int[] array1;

        /// <summary>Constructor.</summary>
        public XPath20Parser(TextReader stream, NamespaceContext nsContext)
        {
            array1 = new int[10];
            fNsContext = nsContext;
            inputStream = new SimpleCharStream(stream, 1, 1);
            tokenSource = new XPath20ParserTokenManager(inputStream);
            token = new Token();
            nextTokenIndex = -1;
            gen = 0;
            for (int i = 0; i < 10; i++)
                array1[i] = -1;
        }

        private Token ConsumeToken(int kind)
        {
            Token oldToken;
            if ((oldToken = token).next != null) {
                token = token.next;
            }
            else {
                token = token.next = tokenSource.NextToken;
            }
            nextTokenIndex = -1;
            if (token.kind == kind) {
                gen++;
                return token;
            }
            token = oldToken;
            throw new XPathException("c-general-xpath");
        }

        private int NextToken()
        {
            if ((nextToken = token.next) == null) {
                return (nextTokenIndex = (token.next = tokenSource.NextToken).kind);
            }
            else {
                return (nextTokenIndex = nextToken.kind);
            }
        }
    }
}
