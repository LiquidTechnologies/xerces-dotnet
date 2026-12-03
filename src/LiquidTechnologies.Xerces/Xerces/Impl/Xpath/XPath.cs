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
// (org/apache/xerces/impl/xpath/XPath.java, commit d1046958).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Xpath
{
    /// <summary>Bare minimum XPath parser.</summary>
    public class XPath
    {
        //
        // Constants
        //
        private static readonly bool DEBUG_ALL = false;

        private static readonly bool DEBUG_XPATH_PARSE = DEBUG_ALL || false;

        private static readonly bool DEBUG_ANY = DEBUG_XPATH_PARSE;

        //
        // Data
        //
        /// <summary>Expression.</summary>
        protected internal readonly string fExpression;

        /// <summary>Symbol table.</summary>
        protected internal readonly SymbolTable fSymbolTable;

        /// <summary>Location paths.</summary>
        protected internal readonly LocationPath[] fLocationPaths;

        //
        // Constructors
        //
        /// <summary>Constructs an XPath object from the specified expression.</summary>
        public XPath(string xpath, SymbolTable symbolTable, NamespaceContext context)
        {
            fExpression = xpath;
            fSymbolTable = symbolTable;
            fLocationPaths = ParseExpression(context);
            if (DEBUG_XPATH_PARSE) {
                Console.Out.WriteLine(">>> "+fLocationPaths);
            }
        }

        // <init>(String,SymbolTable,NamespaceContext)
        
        //
        // Public methods
        //
        /// <summary>
        /// Returns a representation of all location paths for this XPath.
        /// XPath = locationPath ( '|' locationPath)
        /// </summary>
        public virtual LocationPath[] LocationPaths
        {
            get
            {
                LocationPath[] ret=new LocationPath[fLocationPaths.Length];
                for (int i=0;i<fLocationPaths.Length;i++){
                    ret[i]=(LocationPath)fLocationPaths[i].Clone();
                }
                return ret;
            }
        }

        // getLocationPath(LocationPath)
        /// <summary>Returns a representation of the first location path for this XPath.</summary>
        public virtual LocationPath GetLocationPath()
        {
            return (LocationPath)fLocationPaths[0].Clone();
        }

        // getLocationPath(LocationPath)
        
        //
        // Object methods
        //
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {
            StringBuilder buf=new StringBuilder();
            for (int  i=0;i<fLocationPaths.Length;i++){
                if (i>0){
                    buf.Append('|');
                }
                buf.Append(fLocationPaths[i].ToString());
            }
            return buf.ToString();
        }

        // toString():String
        
        //
        // Private methods
        //
        /// <summary>
        /// Used by the <see cref="ParseExpression"/> method
        /// to verify the assumption.
        /// </summary>
        /// <param name="b">
        /// if set to false, this method throws XPathException
        /// to report the error
        /// </param>
        private static void Check(bool b)
        {
            if(!b)      throw new XPathException("c-general-xpath");
        }

        /// <summary>
        /// Used by the <see cref="ParseExpression"/> method
        /// to build a <see cref="LocationPath"/> object from the accumulated
        /// <see cref="Step"/>s.
        /// </summary>
        private LocationPath BuildLocationPath(IList stepsVector)
        {
            int size = stepsVector.Count;
            Check(size!=0);
            Step[] steps = new Step[size];
            stepsVector.CopyTo(steps, 0);
            stepsVector.Clear();

            return new LocationPath(steps);
        }

        /// <summary>
        /// This method is implemented by using the XPathExprScanner and
        /// examining the list of tokens that it returns.
        /// </summary>
        /// <summary>
        /// PORT: Java anonymous XPath.Scanner of parseExpression(): only the tokens of the XML Schema
        /// XPath subset are accepted.
        /// </summary>
        private sealed class SchemaScanner : XPath.Scanner
        {
            internal SchemaScanner(SymbolTable symbolTable) : base(symbolTable)
            {
            }

            protected internal override void AddToken(XPath.Tokens tokens, int token)
            {
                if (
                    token == XPath.Tokens.EXPRTOKEN_ATSIGN ||
                    token == XPath.Tokens.EXPRTOKEN_NAMETEST_QNAME ||
                    token == XPath.Tokens.EXPRTOKEN_OPERATOR_SLASH ||
                    token == XPath.Tokens.EXPRTOKEN_PERIOD ||
                    token == XPath.Tokens.EXPRTOKEN_NAMETEST_ANY ||
                    token == XPath.Tokens.EXPRTOKEN_NAMETEST_NAMESPACE ||
                    token == XPath.Tokens.EXPRTOKEN_OPERATOR_DOUBLE_SLASH ||
                    token == XPath.Tokens.EXPRTOKEN_OPERATOR_UNION ||
                    token == XPath.Tokens.EXPRTOKEN_AXISNAME_CHILD ||
                    token == XPath.Tokens.EXPRTOKEN_AXISNAME_ATTRIBUTE ||
                    token == XPath.Tokens.EXPRTOKEN_DOUBLE_COLON
                    //
                    ) {
                    base.AddToken(tokens, token);
                    return;
                }
                throw new XPathException("c-general-xpath");
            }

        }

        private LocationPath[] ParseExpression(NamespaceContext context)
        {

            // tokens
            XPath.Tokens xtokens = new XPath.Tokens(fSymbolTable);

            // scanner
            XPath.Scanner scanner = new SchemaScanner(fSymbolTable);

            int length = fExpression.Length;

            bool success = scanner.ScanExpr(fSymbolTable,
                                               xtokens, fExpression, 0, length);
            if(!success)
                throw new XPathException("c-general-xpath");

            //fTokens.dumpTokens();
            ArrayList stepsVector = new ArrayList();
            ArrayList locationPathsVector= new ArrayList();

            // true when the next token should be 'Step' (as defined in
            // the production rule [3] of XML Schema P1 section 3.11.6
            // if false, we are expecting either '|' or '/'.
            //
            // this is to make sure we can detect a token list like
            // 'abc' '/' '/' 'def' 'ghi'
            bool expectingStep = true;

            while (xtokens.HasMore()) {
                int token = xtokens.NextToken();

                switch (token) {
                    case  XPath.Tokens.EXPRTOKEN_OPERATOR_UNION :{
                        Check(!expectingStep);
                        locationPathsVector.Add(BuildLocationPath(stepsVector));
                        expectingStep=true;
                        break;
                    }
                    case XPath.Tokens.EXPRTOKEN_ATSIGN: {
                        Check(expectingStep);
                        Step step = new Step(
                                new Axis(Axis.ATTRIBUTE),
                                ParseNodeTest(xtokens.NextToken(),xtokens,context));
                        stepsVector.Add(step);
                        expectingStep=false;
                        break;
                    }
                    case XPath.Tokens.EXPRTOKEN_AXISNAME_ATTRIBUTE: {
                        Check(expectingStep);
                        // If we got here we're expecting attribute::
                        if (xtokens.NextToken() != XPath.Tokens.EXPRTOKEN_DOUBLE_COLON) {
                            throw new XPathException("c-general-xpath");
                        }
                        Step step = new Step(
                                new Axis(Axis.ATTRIBUTE),
                                ParseNodeTest(xtokens.NextToken(),xtokens,context));
                        stepsVector.Add(step);
                        expectingStep = false;
                        break;
                    }
                    case XPath.Tokens.EXPRTOKEN_NAMETEST_ANY:
                    case XPath.Tokens.EXPRTOKEN_NAMETEST_NAMESPACE:
                    case XPath.Tokens.EXPRTOKEN_NAMETEST_QNAME: {
                        Check(expectingStep);
                        Step step = new Step(
                                new Axis(Axis.CHILD),
                                ParseNodeTest(token,xtokens,context));
                        stepsVector.Add(step);
                        expectingStep=false;
                        break;
                    }
                    case XPath.Tokens.EXPRTOKEN_AXISNAME_CHILD: {
                        Check(expectingStep);
                        // If we got here we're expecting child::
                        if (xtokens.NextToken() != XPath.Tokens.EXPRTOKEN_DOUBLE_COLON) {
                            throw new XPathException("c-general-xpath");
                        }
                        Step step = new Step(
                                new Axis(Axis.CHILD),
                                ParseNodeTest(xtokens.NextToken(),xtokens,context));
                        stepsVector.Add(step);
                        expectingStep = false;
                        break;
                    }
                    case XPath.Tokens.EXPRTOKEN_PERIOD: {
                        Check(expectingStep);
                        expectingStep=false;

                        // unless this is the first step in this location path,
                        // there's really no reason to keep them in LocationPath.
                        // This amounts to shorten "a/././b/./c" to "a/b/c".
                        // Also, the matcher fails to work correctly if XPath
                        // has those redundant dots.
                        if (stepsVector.Count==0) {
                            // build step
                            Axis axis = new Axis(Axis.SELF);
                            NodeTest nodeTest = new NodeTest(NodeTest.NODE);
                            Step step = new Step(axis, nodeTest);
                            stepsVector.Add(step);

                            if( xtokens.HasMore()
                             && xtokens.PeekToken() == XPath.Tokens.EXPRTOKEN_OPERATOR_DOUBLE_SLASH){
                                // consume '//'
                                xtokens.NextToken();

                                // build step
                                axis = new Axis(Axis.DESCENDANT);
                                nodeTest = new NodeTest(NodeTest.NODE);
                                step = new Step(axis, nodeTest);
                                stepsVector.Add(step);
                                expectingStep=true;
                            }
                        }
                        break;
                    }
                    case XPath.Tokens.EXPRTOKEN_OPERATOR_DOUBLE_SLASH:{
                        // this cannot appear in an arbitrary position.
                        // it is only allowed right after '.' when
                        // '.' is the first token of a location path.
                        throw new XPathException("c-general-xpath");
                    }
                    case XPath.Tokens.EXPRTOKEN_DOUBLE_COLON: {
                        // :: cannot appear in an arbitrary position.
                        // We only expect this token if the xpath
                        // contains child:: or attribute::
                        throw new XPathException("c-general-xpath");
                    }
                    case XPath.Tokens.EXPRTOKEN_OPERATOR_SLASH: {
                        Check(!expectingStep);
                        expectingStep=true;
                        break;
                    }
                    default:
                        // we should have covered all the tokens that we can possibly see.
                        throw new InvalidOperationException();
                }
            }

            Check(!expectingStep);

            locationPathsVector.Add(BuildLocationPath(stepsVector));

            // return location path
            return (LocationPath[])locationPathsVector.ToArray(typeof(LocationPath));
        }

        // parseExpression(SymbolTable,NamespaceContext)
        /// <summary>
        /// Used by <see cref="ParseExpression"/> to parse a node test
        /// from the token list.
        /// </summary>
        private NodeTest ParseNodeTest(int typeToken, Tokens xtokens, NamespaceContext context)
        {
            switch(typeToken) {
            case XPath.Tokens.EXPRTOKEN_NAMETEST_ANY:
                return new NodeTest(NodeTest.WILDCARD);

            case XPath.Tokens.EXPRTOKEN_NAMETEST_NAMESPACE:
            case XPath.Tokens.EXPRTOKEN_NAMETEST_QNAME:
                // consume QName token
                string prefix = xtokens.NextTokenAsString();
                string uri = null;
                if (context != null && prefix != XMLSymbols.EMPTY_STRING) {
                    uri = context.GetURI(prefix);
                }
                if (prefix != XMLSymbols.EMPTY_STRING && context != null && uri == null) {
                    throw new XPathException("c-general-xpath-ns");
                }

                if (typeToken==XPath.Tokens.EXPRTOKEN_NAMETEST_NAMESPACE)
                    return new NodeTest(prefix,uri);

                string localpart = xtokens.NextTokenAsString();
                string rawname = prefix != XMLSymbols.EMPTY_STRING
                ? fSymbolTable.AddSymbol(prefix+':'+localpart)
                : localpart;

                return new NodeTest(new QName(prefix, localpart, rawname, uri));

            default:
                throw new XPathException("c-general-xpath");
            }
        }

        //
        // Classes
        //
        
        // location path information
        /// <summary>A location path representation for an XPath expression.</summary>
        public class LocationPath
        {
            //
            // Data
            //
            /// <summary>List of steps.</summary>
            public readonly Step[] steps;

            //
            // Constructors
            //
            /// <summary>Creates a location path from a series of steps.</summary>
            public LocationPath(Step[] steps)
            {
                this.steps = steps;
            }

            // <init>(Step[])
            /// <summary>Copy constructor.</summary>
            protected internal LocationPath(LocationPath path)
            {
                steps = new Step[path.steps.Length];
                for (int i = 0; i < steps.Length; i++) {
                    steps[i] = (Step)path.steps[i].Clone();
                }
            }

            // <init>(LocationPath)
            
            //
            // Object methods
            //
            /// <summary>Returns a string representation of this object.</summary>
            public override string ToString()
            {
                StringBuilder str = new StringBuilder();
                for (int i = 0; i < steps.Length; i++) {
                    if (i > 0   && (steps[i-1].axis.type!=Axis.DESCENDANT
                        && steps[i].axis.type!=Axis.DESCENDANT) ){
                        str.Append('/');
                    }
                    str.Append(steps[i].ToString());
                }
                // DEBUG: This code is just for debugging and should *not*
                //        be left in because it will mess up hashcodes of
                //        serialized versions of this object. -Ac
                if (false) {
                    #pragma warning disable CS0162 // PORT: unreachable in the Java source too
                    str.Append('[');
                    #pragma warning restore CS0162
                    string s = base.ToString();
                    str.Append(s.Substring(s.IndexOf('@')));
                    str.Append(']');
                }
                return str.ToString();
            }

            // toString():String
            /// <summary>Returns a clone of this object.</summary>
            public virtual object Clone()
            {
                return new LocationPath(this);
            }

            // clone():Object
        }

        // class locationPath
        /// <summary>A location path step comprised of an axis and node test.</summary>
        public class Step
        {
            //
            // Data
            //
            /// <summary>Axis.</summary>
            public readonly Axis axis;

            /// <summary>Node test.</summary>
            public readonly NodeTest nodeTest;

            //
            // Constructors
            //
            /// <summary>Constructs a step from an axis and node test.</summary>
            public Step(Axis axis, NodeTest nodeTest)
            {
                this.axis = axis;
                this.nodeTest = nodeTest;
            }

            // <init>(Axis,NodeTest)
            /// <summary>Copy constructor.</summary>
            protected internal Step(Step step)
            {
                axis = (Axis)step.axis.Clone();
                nodeTest = (NodeTest)step.nodeTest.Clone();
            }

            // <init>(Step)
            
            //
            // Object methods
            //
            /// <summary>Returns a string representation of this object.</summary>
            public override string ToString()
            {
                if (axis.type == Axis.SELF) {
                    return ".";
                }
                if (axis.type == Axis.ATTRIBUTE) {
                    return "@" + nodeTest.ToString();
                }
                if (axis.type == Axis.CHILD) {
                    return nodeTest.ToString();
                }
                if (axis.type == Axis.DESCENDANT) {
                    return "//";
                }
                return "??? ("+axis.type+')';
            }

            // toString():String
            /// <summary>Returns a clone of this object.</summary>
            public virtual object Clone()
            {
                return new Step(this);
            }

            // clone():Object
        }

        // class Step
        /// <summary>Axis.</summary>
        public class Axis
        {
            //
            // Constants
            //
            /// <summary>Type: child.</summary>
            public const short CHILD = 1;

            /// <summary>Type: attribute.</summary>
            public const short ATTRIBUTE = 2;

            /// <summary>Type: self.</summary>
            public const short SELF = 3;

            /// <summary>Type: descendant.</summary>
            public const short DESCENDANT = 4;

            //
            // Data
            //
            /// <summary>Axis type.</summary>
            public readonly short type;

            //
            // Constructors
            //
            /// <summary>Constructs an axis with the specified type.</summary>
            public Axis(short type)
            {
                this.type = type;
            }

            // <init>(short)
            /// <summary>Copy constructor.</summary>
            protected internal Axis(Axis axis)
            {
                type = axis.type;
            }

            // <init>(Axis)
            
            //
            // Object methods
            //
            /// <summary>Returns a string representation of this object.</summary>
            public override string ToString()
            {
                switch (type) {
                    case CHILD: return "child";
                    case ATTRIBUTE: return "attribute";
                    case SELF: return "self";
                    case DESCENDANT: return "descendant";
                }
                return "???";
            }

            // toString():String
            /// <summary>Returns a clone of this object.</summary>
            public virtual object Clone()
            {
                return new Axis(this);
            }

            // clone():Object
        }

        // class Axis
        /// <summary>Node test.</summary>
        public class NodeTest
        {
            //
            // Constants
            //
            /// <summary>Type: qualified name.</summary>
            public const short QNAME = 1;

            /// <summary>Type: wildcard.</summary>
            public const short WILDCARD = 2;

            /// <summary>Type: node.</summary>
            public const short NODE = 3;

            /// <summary>Type: namespace</summary>
            public const short NAMESPACE = 4;

            //
            // Data
            //
            /// <summary>Node test type.</summary>
            public readonly short type;

            /// <summary>Node qualified name.</summary>
            public readonly QName name = new QName();

            //
            // Constructors
            //
            /// <summary>Constructs a node test of type WILDCARD or NODE.</summary>
            public NodeTest(short type)
            {
                this.type = type;
            }

            // <init>(int)
            /// <summary>Constructs a node test of type QName.</summary>
            public NodeTest(QName name)
            {
                this.type = QNAME;
                this.name.SetValues(name);
            }

            // <init>(QName)
            /// <summary>Constructs a node test of type Namespace.</summary>
            public NodeTest(string prefix, string uri)
            {
                this.type = NAMESPACE;
                this.name.SetValues(prefix, null, null, uri);
            }

            // <init>(String,String)
            /// <summary>Copy constructor.</summary>
            public NodeTest(NodeTest nodeTest)
            {
                type = nodeTest.type;
                name.SetValues(nodeTest.name);
            }

            // <init>(NodeTest)
            
            //
            // Object methods
            //
            /// <summary>Returns a string representation of this object.</summary>
            public override string ToString()
            {

                switch (type) {
                    case QNAME: {
                        if (name.prefix.Length !=0) {
                            if (name.uri != null) {
                                return name.prefix+':'+name.localpart;
                            }
                            return "{"+name.uri+'}'+name.prefix+':'+name.localpart;
                        }
                        return name.localpart;
                    }
                    case NAMESPACE: {
                        if (name.prefix.Length !=0) {
                            if (name.uri != null) {
                                return name.prefix+":*";
                            }
                            return "{"+name.uri+'}'+name.prefix+":*";
                        }
                        return "???:*";
                    }
                    case WILDCARD: {
                        return "*";
                    }
                    case NODE: {
                        return "node()";
                    }
                }
                return "???";
            }

            // toString():String
            /// <summary>Returns a clone of this object.</summary>
            public virtual object Clone()
            {
                return new NodeTest(this);
            }

            // clone():Object
        }

        // class NodeTest
        
        // xpath implementation
        
        // NOTE: The XPath implementation classes are kept internal because
        //       this implementation is just a temporary hack until a better
        //       and/or more appropriate implementation can be written.
        //       keeping the code in separate source files would "muddy" the
        //       CVS directory when it's not needed. -Ac
        /// <summary>List of tokens.</summary>
        private sealed class Tokens
        {
            internal static readonly bool DUMP_TOKENS = false;

            /// <summary>
            /// [28] ExprToken ::= '(' | ')' | '[' | ']' | '.' | '..' | '@' | ',' | '::'
            ///                  | NameTest | NodeType | Operator | FunctionName
            ///                  | AxisName | Literal | Number | VariableReference
            /// </summary>
            public const int EXPRTOKEN_OPEN_PAREN = 0,
            EXPRTOKEN_CLOSE_PAREN                   =   1,
            EXPRTOKEN_OPEN_BRACKET                  =   2,
            EXPRTOKEN_CLOSE_BRACKET                 =   3,
            EXPRTOKEN_PERIOD                        =   4,
            EXPRTOKEN_DOUBLE_PERIOD                 =   5,
            EXPRTOKEN_ATSIGN                        =   6,
            EXPRTOKEN_COMMA                         =   7,
            EXPRTOKEN_DOUBLE_COLON                  =   8,
            //
            // [37] NameTest ::= '*' | NCName ':' '*' | QName
            //
            // followed by symbol handle of NCName or QName
            //
            EXPRTOKEN_NAMETEST_ANY                  =   9,
            EXPRTOKEN_NAMETEST_NAMESPACE            =  10,
            EXPRTOKEN_NAMETEST_QNAME                =  11,
            //
            // [38] NodeType ::= 'comment' | 'text' | 'processing-instruction' | 'node'
            //
            EXPRTOKEN_NODETYPE_COMMENT              =  12,
            EXPRTOKEN_NODETYPE_TEXT                 =  13,
            EXPRTOKEN_NODETYPE_PI                   =  14,
            EXPRTOKEN_NODETYPE_NODE                 =  15,
            //
            // [32] Operator ::= OperatorName
            //                 | MultiplyOperator
            //                 | '/' | '//' | '|' | '+' | '-' | '=' | '!=' | '<' | '<=' | '>' | '>='
            // [33] OperatorName ::= 'and' | 'or' | 'mod' | 'div'
            // [34] MultiplyOperator ::= '*'
            //
            EXPRTOKEN_OPERATOR_AND                  =  16,
            EXPRTOKEN_OPERATOR_OR                   =  17,
            EXPRTOKEN_OPERATOR_MOD                  =  18,
            EXPRTOKEN_OPERATOR_DIV                  =  19,
            EXPRTOKEN_OPERATOR_MULT                 =  20,
            EXPRTOKEN_OPERATOR_SLASH                =  21,
            EXPRTOKEN_OPERATOR_DOUBLE_SLASH         =  22,
            EXPRTOKEN_OPERATOR_UNION                =  23,
            EXPRTOKEN_OPERATOR_PLUS                 =  24,
            EXPRTOKEN_OPERATOR_MINUS                =  25,
            EXPRTOKEN_OPERATOR_EQUAL                =  26,
            EXPRTOKEN_OPERATOR_NOT_EQUAL            =  27,
            EXPRTOKEN_OPERATOR_LESS                 =  28,
            EXPRTOKEN_OPERATOR_LESS_EQUAL           =  29,
            EXPRTOKEN_OPERATOR_GREATER              =  30,
            EXPRTOKEN_OPERATOR_GREATER_EQUAL        =  31,

            //EXPRTOKEN_FIRST_OPERATOR                = EXPRTOKEN_OPERATOR_AND,
            //EXPRTOKEN_LAST_OPERATOR                 = EXPRTOKEN_OPERATOR_GREATER_EQUAL,

            //
            // [35] FunctionName ::= QName - NodeType
            //
            // followed by symbol handle
            //
            EXPRTOKEN_FUNCTION_NAME                 =  32,
            //
            // [6] AxisName ::= 'ancestor' | 'ancestor-or-self'
            //                | 'attribute'
            //                | 'child'
            //                | 'descendant' | 'descendant-or-self'
            //                | 'following' | 'following-sibling'
            //                | 'namespace'
            //                | 'parent'
            //                | 'preceding' | 'preceding-sibling'
            //                | 'self'
            //
            EXPRTOKEN_AXISNAME_ANCESTOR             =  33,
            EXPRTOKEN_AXISNAME_ANCESTOR_OR_SELF     =  34,
            EXPRTOKEN_AXISNAME_ATTRIBUTE            =  35,
            EXPRTOKEN_AXISNAME_CHILD                =  36,
            EXPRTOKEN_AXISNAME_DESCENDANT           =  37,
            EXPRTOKEN_AXISNAME_DESCENDANT_OR_SELF   =  38,
            EXPRTOKEN_AXISNAME_FOLLOWING            =  39,
            EXPRTOKEN_AXISNAME_FOLLOWING_SIBLING    =  40,
            EXPRTOKEN_AXISNAME_NAMESPACE            =  41,
            EXPRTOKEN_AXISNAME_PARENT               =  42,
            EXPRTOKEN_AXISNAME_PRECEDING            =  43,
            EXPRTOKEN_AXISNAME_PRECEDING_SIBLING    =  44,
            EXPRTOKEN_AXISNAME_SELF                 =  45,
            //
            // [29] Literal ::= '"' [^"]* '"' | "'" [^']* "'"
            //
            // followed by symbol handle for literal
            //
            EXPRTOKEN_LITERAL                       =  46,
            //
            // [30] Number ::= Digits ('.' Digits?)? | '.' Digits
            // [31] Digits ::= [0-9]+
            //
            // followed by number handle
            //
            EXPRTOKEN_NUMBER                        =  47,
            //
            // [36] VariableReference ::= '$' QName
            //
            // followed by symbol handle for QName
            //
            EXPRTOKEN_VARIABLE_REFERENCE            =  48;

            private static readonly string[] fgTokenNames = {
            "EXPRTOKEN_OPEN_PAREN",
            "EXPRTOKEN_CLOSE_PAREN",
            "EXPRTOKEN_OPEN_BRACKET",
            "EXPRTOKEN_CLOSE_BRACKET",
            "EXPRTOKEN_PERIOD",
            "EXPRTOKEN_DOUBLE_PERIOD",
            "EXPRTOKEN_ATSIGN",
            "EXPRTOKEN_COMMA",
            "EXPRTOKEN_DOUBLE_COLON",
            "EXPRTOKEN_NAMETEST_ANY",
            "EXPRTOKEN_NAMETEST_NAMESPACE",
            "EXPRTOKEN_NAMETEST_QNAME",
            "EXPRTOKEN_NODETYPE_COMMENT",
            "EXPRTOKEN_NODETYPE_TEXT",
            "EXPRTOKEN_NODETYPE_PI",
            "EXPRTOKEN_NODETYPE_NODE",
            "EXPRTOKEN_OPERATOR_AND",
            "EXPRTOKEN_OPERATOR_OR",
            "EXPRTOKEN_OPERATOR_MOD",
            "EXPRTOKEN_OPERATOR_DIV",
            "EXPRTOKEN_OPERATOR_MULT",
            "EXPRTOKEN_OPERATOR_SLASH",
            "EXPRTOKEN_OPERATOR_DOUBLE_SLASH",
            "EXPRTOKEN_OPERATOR_UNION",
            "EXPRTOKEN_OPERATOR_PLUS",
            "EXPRTOKEN_OPERATOR_MINUS",
            "EXPRTOKEN_OPERATOR_EQUAL",
            "EXPRTOKEN_OPERATOR_NOT_EQUAL",
            "EXPRTOKEN_OPERATOR_LESS",
            "EXPRTOKEN_OPERATOR_LESS_EQUAL",
            "EXPRTOKEN_OPERATOR_GREATER",
            "EXPRTOKEN_OPERATOR_GREATER_EQUAL",
            "EXPRTOKEN_FUNCTION_NAME",
            "EXPRTOKEN_AXISNAME_ANCESTOR",
            "EXPRTOKEN_AXISNAME_ANCESTOR_OR_SELF",
            "EXPRTOKEN_AXISNAME_ATTRIBUTE",
            "EXPRTOKEN_AXISNAME_CHILD",
            "EXPRTOKEN_AXISNAME_DESCENDANT",
            "EXPRTOKEN_AXISNAME_DESCENDANT_OR_SELF",
            "EXPRTOKEN_AXISNAME_FOLLOWING",
            "EXPRTOKEN_AXISNAME_FOLLOWING_SIBLING",
            "EXPRTOKEN_AXISNAME_NAMESPACE",
            "EXPRTOKEN_AXISNAME_PARENT",
            "EXPRTOKEN_AXISNAME_PRECEDING",
            "EXPRTOKEN_AXISNAME_PRECEDING_SIBLING",
            "EXPRTOKEN_AXISNAME_SELF",
            "EXPRTOKEN_LITERAL",
            "EXPRTOKEN_NUMBER",
            "EXPRTOKEN_VARIABLE_REFERENCE"
        };

            private const int INITIAL_TOKEN_COUNT = 1 << 8;

            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private int[] fTokens;

            private int fTokenCount = 0;

            // for writing
            private SymbolTable fSymbolTable;

            // REVISIT: Code something better here. -Ac
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private Hashtable fSymbolMapping;

            // REVISIT: Code something better here. -Ac
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            private Hashtable fTokenNames;

            /// <summary>Current position in the token list.</summary>
            private int fCurrentTokenIndex;

            //
            // Constructors
            //
            public Tokens(SymbolTable symbolTable)
            {
                fTokens = new int[INITIAL_TOKEN_COUNT];
                fSymbolMapping = new Hashtable();
                fTokenNames = new Hashtable();
                            fSymbolTable = symbolTable;
                            string[] symbols = {
                                "ancestor",     "ancestor-or-self",     "attribute",
                                "child",        "descendant",           "descendant-or-self",
                                "following",    "following-sibling",    "namespace",
                                "parent",       "preceding",            "preceding-sibling",
                                "self",
                            };
                            for (int i = 0; i < symbols.Length; i++) {
                                fSymbolMapping[fSymbolTable.AddSymbol(symbols[i])] = JavaInteger.ValueOf(i);
                            }
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPEN_PAREN)] = "EXPRTOKEN_OPEN_PAREN";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_CLOSE_PAREN)] = "EXPRTOKEN_CLOSE_PAREN";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPEN_BRACKET)] = "EXPRTOKEN_OPEN_BRACKET";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_CLOSE_BRACKET)] = "EXPRTOKEN_CLOSE_BRACKET";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_PERIOD)] = "EXPRTOKEN_PERIOD";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_DOUBLE_PERIOD)] = "EXPRTOKEN_DOUBLE_PERIOD";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_ATSIGN)] = "EXPRTOKEN_ATSIGN";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_COMMA)] = "EXPRTOKEN_COMMA";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_DOUBLE_COLON)] = "EXPRTOKEN_DOUBLE_COLON";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NAMETEST_ANY)] = "EXPRTOKEN_NAMETEST_ANY";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NAMETEST_NAMESPACE)] = "EXPRTOKEN_NAMETEST_NAMESPACE";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NAMETEST_QNAME)] = "EXPRTOKEN_NAMETEST_QNAME";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NODETYPE_COMMENT)] = "EXPRTOKEN_NODETYPE_COMMENT";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NODETYPE_TEXT)] = "EXPRTOKEN_NODETYPE_TEXT";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NODETYPE_PI)] = "EXPRTOKEN_NODETYPE_PI";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NODETYPE_NODE)] = "EXPRTOKEN_NODETYPE_NODE";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_AND)] = "EXPRTOKEN_OPERATOR_AND";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_OR)] = "EXPRTOKEN_OPERATOR_OR";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_MOD)] = "EXPRTOKEN_OPERATOR_MOD";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_DIV)] = "EXPRTOKEN_OPERATOR_DIV";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_MULT)] = "EXPRTOKEN_OPERATOR_MULT";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_SLASH)] = "EXPRTOKEN_OPERATOR_SLASH";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_DOUBLE_SLASH)] = "EXPRTOKEN_OPERATOR_DOUBLE_SLASH";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_UNION)] = "EXPRTOKEN_OPERATOR_UNION";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_PLUS)] = "EXPRTOKEN_OPERATOR_PLUS";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_MINUS)] = "EXPRTOKEN_OPERATOR_MINUS";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_EQUAL)] = "EXPRTOKEN_OPERATOR_EQUAL";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_NOT_EQUAL)] = "EXPRTOKEN_OPERATOR_NOT_EQUAL";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_LESS)] = "EXPRTOKEN_OPERATOR_LESS";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_LESS_EQUAL)] = "EXPRTOKEN_OPERATOR_LESS_EQUAL";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_GREATER)] = "EXPRTOKEN_OPERATOR_GREATER";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_OPERATOR_GREATER_EQUAL)] = "EXPRTOKEN_OPERATOR_GREATER_EQUAL";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_FUNCTION_NAME)] = "EXPRTOKEN_FUNCTION_NAME";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_ANCESTOR)] = "EXPRTOKEN_AXISNAME_ANCESTOR";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_ANCESTOR_OR_SELF)] = "EXPRTOKEN_AXISNAME_ANCESTOR_OR_SELF";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_ATTRIBUTE)] = "EXPRTOKEN_AXISNAME_ATTRIBUTE";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_CHILD)] = "EXPRTOKEN_AXISNAME_CHILD";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_DESCENDANT)] = "EXPRTOKEN_AXISNAME_DESCENDANT";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_DESCENDANT_OR_SELF)] = "EXPRTOKEN_AXISNAME_DESCENDANT_OR_SELF";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_FOLLOWING)] = "EXPRTOKEN_AXISNAME_FOLLOWING";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_FOLLOWING_SIBLING)] = "EXPRTOKEN_AXISNAME_FOLLOWING_SIBLING";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_NAMESPACE)] = "EXPRTOKEN_AXISNAME_NAMESPACE";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_PARENT)] = "EXPRTOKEN_AXISNAME_PARENT";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_PRECEDING)] = "EXPRTOKEN_AXISNAME_PRECEDING";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_PRECEDING_SIBLING)] = "EXPRTOKEN_AXISNAME_PRECEDING_SIBLING";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_AXISNAME_SELF)] = "EXPRTOKEN_AXISNAME_SELF";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_LITERAL)] = "EXPRTOKEN_LITERAL";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_NUMBER)] = "EXPRTOKEN_NUMBER";
                            fTokenNames[JavaInteger.ValueOf(EXPRTOKEN_VARIABLE_REFERENCE)] = "EXPRTOKEN_VARIABLE_REFERENCE";
            }

            //
            // Public methods
            //
            
            //        public String getTokenName(int token) {
            //            if (token < 0 || token >= fgTokenNames.length)
            //                return null;
            //            return fgTokenNames[token];
            //        }
            //
            public string GetTokenString(int token)
            {
                return (string)fTokenNames[JavaInteger.ValueOf(token)];
            }

            public void AddToken(string tokenStr)
            {
                int? tokenInt = (int?)fTokenNames[tokenStr];
                if (tokenInt == null) {
                    tokenInt = JavaInteger.ValueOf(fTokenNames.Count);
                    fTokenNames[tokenInt] = tokenStr;
                }
                AddToken(tokenInt.Value);
            }

            public void AddToken(int token)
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

            //        public int getTokenCount() {
            //            return fTokenCount;
            //        }
            //        public int getToken(int tokenIndex) {
            //            return fTokens[tokenIndex];
            //        }
            /// <summary>Resets the current position to the head of the token list.</summary>
            public void Rewind()
            {
                fCurrentTokenIndex=0;
            }

            /// <summary>
            /// Returns true if the <see cref="GetNextToken"/> method
            /// returns a valid token.
            /// </summary>
            public bool HasMore()
            {
                return fCurrentTokenIndex<fTokenCount;
            }

            /// <summary>
            /// Obtains the token at the current position, then advance
            /// the current position by one.
            ///
            /// If there's no such next token, this method throws
            /// <c>new XPathException("c-general-xpath");</c>.
            /// </summary>
            public int NextToken()
            {
                if( fCurrentTokenIndex==fTokenCount )
                    throw new XPathException("c-general-xpath");
                return fTokens[fCurrentTokenIndex++];
            }

            /// <summary>
            /// Obtains the token at the current position, without advancing
            /// the current position.
            ///
            /// If there's no such next token, this method throws
            /// <c>new XPathException("c-general-xpath");</c>.
            /// </summary>
            public int PeekToken()
            {
                if( fCurrentTokenIndex==fTokenCount )
                    throw new XPathException("c-general-xpath");
                return fTokens[fCurrentTokenIndex];
            }

            /// <summary>
            /// Obtains the token at the current position as a String.
            ///
            /// If there's no current token or if the current token
            /// is not a string token, this method throws
            /// <c>new XPathException("c-general-xpath");</c>.
            /// </summary>
            public string NextTokenAsString()
            {
                string s = GetTokenString(NextToken());
                if(s==null)     throw new XPathException("c-general-xpath");
                return s;
            }

            public void DumpTokens()
            {
                //if (DUMP_TOKENS) {
                    for (int i = 0; i < fTokenCount; i++) {
                        switch (fTokens[i]) {
                        case EXPRTOKEN_OPEN_PAREN:
                            Console.Out.Write("<OPEN_PAREN/>");
                            break;
                        case EXPRTOKEN_CLOSE_PAREN:
                            Console.Out.Write("<CLOSE_PAREN/>");
                            break;
                        case EXPRTOKEN_OPEN_BRACKET:
                            Console.Out.Write("<OPEN_BRACKET/>");
                            break;
                        case EXPRTOKEN_CLOSE_BRACKET:
                            Console.Out.Write("<CLOSE_BRACKET/>");
                            break;
                        case EXPRTOKEN_PERIOD:
                            Console.Out.Write("<PERIOD/>");
                            break;
                        case EXPRTOKEN_DOUBLE_PERIOD:
                            Console.Out.Write("<DOUBLE_PERIOD/>");
                            break;
                        case EXPRTOKEN_ATSIGN:
                            Console.Out.Write("<ATSIGN/>");
                            break;
                        case EXPRTOKEN_COMMA:
                            Console.Out.Write("<COMMA/>");
                            break;
                        case EXPRTOKEN_DOUBLE_COLON:
                            Console.Out.Write("<DOUBLE_COLON/>");
                            break;
                        case EXPRTOKEN_NAMETEST_ANY:
                            Console.Out.Write("<NAMETEST_ANY/>");
                            break;
                        case EXPRTOKEN_NAMETEST_NAMESPACE:
                            Console.Out.Write("<NAMETEST_NAMESPACE");
                            Console.Out.Write(" prefix=\"" + GetTokenString(fTokens[++i]) + "\"");
                            Console.Out.Write("/>");
                            break;
                        case EXPRTOKEN_NAMETEST_QNAME:
                            Console.Out.Write("<NAMETEST_QNAME");
                            if (fTokens[++i] != -1)
                                Console.Out.Write(" prefix=\"" + GetTokenString(fTokens[i]) + "\"");
                            Console.Out.Write(" localpart=\"" + GetTokenString(fTokens[++i]) + "\"");
                            Console.Out.Write("/>");
                            break;
                        case EXPRTOKEN_NODETYPE_COMMENT:
                            Console.Out.Write("<NODETYPE_COMMENT/>");
                            break;
                        case EXPRTOKEN_NODETYPE_TEXT:
                            Console.Out.Write("<NODETYPE_TEXT/>");
                            break;
                        case EXPRTOKEN_NODETYPE_PI:
                            Console.Out.Write("<NODETYPE_PI/>");
                            break;
                        case EXPRTOKEN_NODETYPE_NODE:
                            Console.Out.Write("<NODETYPE_NODE/>");
                            break;
                        case EXPRTOKEN_OPERATOR_AND:
                            Console.Out.Write("<OPERATOR_AND/>");
                            break;
                        case EXPRTOKEN_OPERATOR_OR:
                            Console.Out.Write("<OPERATOR_OR/>");
                            break;
                        case EXPRTOKEN_OPERATOR_MOD:
                            Console.Out.Write("<OPERATOR_MOD/>");
                            break;
                        case EXPRTOKEN_OPERATOR_DIV:
                            Console.Out.Write("<OPERATOR_DIV/>");
                            break;
                        case EXPRTOKEN_OPERATOR_MULT:
                            Console.Out.Write("<OPERATOR_MULT/>");
                            break;
                        case EXPRTOKEN_OPERATOR_SLASH:
                            Console.Out.Write("<OPERATOR_SLASH/>");
                            if (i + 1 < fTokenCount) {
                                Console.Out.WriteLine();
                                Console.Out.Write("  ");
                            }
                            break;
                        case EXPRTOKEN_OPERATOR_DOUBLE_SLASH:
                            Console.Out.Write("<OPERATOR_DOUBLE_SLASH/>");
                            break;
                        case EXPRTOKEN_OPERATOR_UNION:
                            Console.Out.Write("<OPERATOR_UNION/>");
                            break;
                        case EXPRTOKEN_OPERATOR_PLUS:
                            Console.Out.Write("<OPERATOR_PLUS/>");
                            break;
                        case EXPRTOKEN_OPERATOR_MINUS:
                            Console.Out.Write("<OPERATOR_MINUS/>");
                            break;
                        case EXPRTOKEN_OPERATOR_EQUAL:
                            Console.Out.Write("<OPERATOR_EQUAL/>");
                            break;
                        case EXPRTOKEN_OPERATOR_NOT_EQUAL:
                            Console.Out.Write("<OPERATOR_NOT_EQUAL/>");
                            break;
                        case EXPRTOKEN_OPERATOR_LESS:
                            Console.Out.Write("<OPERATOR_LESS/>");
                            break;
                        case EXPRTOKEN_OPERATOR_LESS_EQUAL:
                            Console.Out.Write("<OPERATOR_LESS_EQUAL/>");
                            break;
                        case EXPRTOKEN_OPERATOR_GREATER:
                            Console.Out.Write("<OPERATOR_GREATER/>");
                            break;
                        case EXPRTOKEN_OPERATOR_GREATER_EQUAL:
                            Console.Out.Write("<OPERATOR_GREATER_EQUAL/>");
                            break;
                        case EXPRTOKEN_FUNCTION_NAME:
                            Console.Out.Write("<FUNCTION_NAME");
                            if (fTokens[++i] != -1)
                                Console.Out.Write(" prefix=\"" + GetTokenString(fTokens[i]) + "\"");
                            Console.Out.Write(" localpart=\"" + GetTokenString(fTokens[++i]) + "\"");
                            Console.Out.Write("/>");
                            break;
                        case EXPRTOKEN_AXISNAME_ANCESTOR:
                            Console.Out.Write("<AXISNAME_ANCESTOR/>");
                            break;
                        case EXPRTOKEN_AXISNAME_ANCESTOR_OR_SELF:
                            Console.Out.Write("<AXISNAME_ANCESTOR_OR_SELF/>");
                            break;
                        case EXPRTOKEN_AXISNAME_ATTRIBUTE:
                            Console.Out.Write("<AXISNAME_ATTRIBUTE/>");
                            break;
                        case EXPRTOKEN_AXISNAME_CHILD:
                            Console.Out.Write("<AXISNAME_CHILD/>");
                            break;
                        case EXPRTOKEN_AXISNAME_DESCENDANT:
                            Console.Out.Write("<AXISNAME_DESCENDANT/>");
                            break;
                        case EXPRTOKEN_AXISNAME_DESCENDANT_OR_SELF:
                            Console.Out.Write("<AXISNAME_DESCENDANT_OR_SELF/>");
                            break;
                        case EXPRTOKEN_AXISNAME_FOLLOWING:
                            Console.Out.Write("<AXISNAME_FOLLOWING/>");
                            break;
                        case EXPRTOKEN_AXISNAME_FOLLOWING_SIBLING:
                            Console.Out.Write("<AXISNAME_FOLLOWING_SIBLING/>");
                            break;
                        case EXPRTOKEN_AXISNAME_NAMESPACE:
                            Console.Out.Write("<AXISNAME_NAMESPACE/>");
                            break;
                        case EXPRTOKEN_AXISNAME_PARENT:
                            Console.Out.Write("<AXISNAME_PARENT/>");
                            break;
                        case EXPRTOKEN_AXISNAME_PRECEDING:
                            Console.Out.Write("<AXISNAME_PRECEDING/>");
                            break;
                        case EXPRTOKEN_AXISNAME_PRECEDING_SIBLING:
                            Console.Out.Write("<AXISNAME_PRECEDING_SIBLING/>");
                            break;
                        case EXPRTOKEN_AXISNAME_SELF:
                            Console.Out.Write("<AXISNAME_SELF/>");
                            break;
                        case EXPRTOKEN_LITERAL:
                            Console.Out.Write("<LITERAL");
                            Console.Out.Write(" value=\"" + GetTokenString(fTokens[++i]) + "\"");
                            Console.Out.Write("/>");
                            break;
                        case EXPRTOKEN_NUMBER:
                            Console.Out.Write("<NUMBER");
                            Console.Out.Write(" whole=\"" + GetTokenString(fTokens[++i]) + "\"");
                            Console.Out.Write(" part=\"" + GetTokenString(fTokens[++i]) + "\"");
                            Console.Out.Write("/>");
                            break;
                        case EXPRTOKEN_VARIABLE_REFERENCE:
                            Console.Out.Write("<VARIABLE_REFERENCE");
                            if (fTokens[++i] != -1)
                                Console.Out.Write(" prefix=\"" + GetTokenString(fTokens[i]) + "\"");
                            Console.Out.Write(" localpart=\"" + GetTokenString(fTokens[++i]) + "\"");
                            Console.Out.Write("/>");
                            break;
                        default:
                            Console.Out.WriteLine("<???/>");
                            break; // PORT: Java falls out of the switch
                        }
                    }
                    Console.Out.WriteLine();
                //}
            }
        }

        // class Tokens
        private class Scanner
        {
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
            private const sbyte CHARTYPE_INVALID = 0,   // invalid XML character
            CHARTYPE_OTHER              =  1,   // not special - one of "#%&;?\^`{}~" or DEL
            CHARTYPE_WHITESPACE         =  2,   // one of "\t\n\r " (0x09, 0x0A, 0x0D, 0x20)
            CHARTYPE_EXCLAMATION        =  3,   // '!' (0x21)
            CHARTYPE_QUOTE              =  4,   // '\"' or '\'' (0x22 and 0x27)
            CHARTYPE_DOLLAR             =  5,   // '$' (0x24)
            CHARTYPE_OPEN_PAREN         =  6,   // '(' (0x28)
            CHARTYPE_CLOSE_PAREN        =  7,   // ')' (0x29)
            CHARTYPE_STAR               =  8,   // '*' (0x2A)
            CHARTYPE_PLUS               =  9,   // '+' (0x2B)
            CHARTYPE_COMMA              = 10,   // ',' (0x2C)
            CHARTYPE_MINUS              = 11,   // '-' (0x2D)
            CHARTYPE_PERIOD             = 12,   // '.' (0x2E)
            CHARTYPE_SLASH              = 13,   // '/' (0x2F)
            CHARTYPE_DIGIT              = 14,   // '0'-'9' (0x30 to 0x39)
            CHARTYPE_COLON              = 15,   // ':' (0x3A)
            CHARTYPE_LESS               = 16,   // '<' (0x3C)
            CHARTYPE_EQUAL              = 17,   // '=' (0x3D)
            CHARTYPE_GREATER            = 18,   // '>' (0x3E)
            CHARTYPE_ATSIGN             = 19,   // '@' (0x40)
            CHARTYPE_LETTER             = 20,   // 'A'-'Z' or 'a'-'z' (0x41 to 0x5A and 0x61 to 0x7A)
            CHARTYPE_OPEN_BRACKET       = 21,   // '[' (0x5B)
            CHARTYPE_CLOSE_BRACKET      = 22,   // ']' (0x5D)
            CHARTYPE_UNDERSCORE         = 23,   // '_' (0x5F)
            CHARTYPE_UNION              = 24,   // '|' (0x7C)
            CHARTYPE_NONASCII           = 25;

            // Non-ASCII Unicode codepoint (>= 0x80)
            private static readonly sbyte[] fASCIICharMap = {
            0,  0,  0,  0,  0,  0,  0,  0,  0,  2,  2,  0,  0,  2,  0,  0,
            0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,
            2,  3,  4,  1,  5,  1,  1,  4,  6,  7,  8,  9, 10, 11, 12, 13,
           14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 15,  1, 16, 17, 18,  1,
           19, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20,
           20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 21,  1, 22,  1, 23,
            1, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20,
           20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20,  1, 24,  1,  1,  1
        };

            /**
            * Symbol literals
            */
            
            //
            // Data
            //
            /// <summary>Symbol table.</summary>
            private SymbolTable fSymbolTable;

            // symbols
            private const string fAndSymbol = "and";

            private const string fOrSymbol = "or";

            private const string fModSymbol = "mod";

            private const string fDivSymbol = "div";

            private const string fCommentSymbol = "comment";

            private const string fTextSymbol = "text";

            private const string fPISymbol = "processing-instruction";

            private const string fNodeSymbol = "node";

            private const string fAncestorSymbol = "ancestor";

            private const string fAncestorOrSelfSymbol = "ancestor-or-self";

            private const string fAttributeSymbol = "attribute";

            private const string fChildSymbol = "child";

            private const string fDescendantSymbol = "descendant";

            private const string fDescendantOrSelfSymbol = "descendant-or-self";

            private const string fFollowingSymbol = "following";

            private const string fFollowingSiblingSymbol = "following-sibling";

            private const string fNamespaceSymbol = "namespace";

            private const string fParentSymbol = "parent";

            private const string fPrecedingSymbol = "preceding";

            private const string fPrecedingSiblingSymbol = "preceding-sibling";

            private const string fSelfSymbol = "self";

            //
            // Constructors
            //
            /// <summary>Constructs an XPath expression scanner.</summary>
            public Scanner(SymbolTable symbolTable)
            {

                // save pool and tokens
                fSymbolTable = symbolTable;
            }

            // <init>(SymbolTable)
            public virtual bool ScanExpr(SymbolTable symbolTable, XPath.Tokens tokens, string data, int currentOffset, int endOffset)
            {

                int nameOffset;
                string nameHandle, prefixHandle;
                bool starIsMultiplyOperator = false;
                int ch;

                while (true) {
                    if (currentOffset == endOffset) {
                        break;
                    }
                    ch = data[currentOffset];
                    //
                    // [39] ExprWhitespace ::= S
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
                    // [28] ExprToken ::= '(' | ')' | '[' | ']' | '.' | '..' | '@' | ',' | '::'
                    //                  | NameTest | NodeType | Operator | FunctionName
                    //                  | AxisName | Literal | Number | VariableReference
                    //
                    sbyte chartype = (ch >= 0x80) ? CHARTYPE_NONASCII : fASCIICharMap[ch];
                    switch (chartype) {
                    case CHARTYPE_OPEN_PAREN:       // '('
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPEN_PAREN);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_CLOSE_PAREN:      // ')'
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_CLOSE_PAREN);
                        starIsMultiplyOperator = true;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_OPEN_BRACKET:     // '['
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPEN_BRACKET);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_CLOSE_BRACKET:    // ']'
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_CLOSE_BRACKET);
                        starIsMultiplyOperator = true;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    //
                    // [30] Number ::= Digits ('.' Digits?)? | '.' Digits
                    //                                         ^^^^^^^^^^
                    //
                    case CHARTYPE_PERIOD:           // '.', '..' or '.' Digits
                        if (currentOffset + 1 == endOffset) {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_PERIOD);
                            starIsMultiplyOperator = true;
                            currentOffset++;
                            break;
                        }
                        ch = data[currentOffset + 1];
                        if (ch == '.') {            // '..'
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_DOUBLE_PERIOD);
                            starIsMultiplyOperator = true;
                            currentOffset += 2;
                        } else if (ch >= '0' && ch <= '9') {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_NUMBER);
                            starIsMultiplyOperator = true;
                            currentOffset = ScanNumber(tokens, data, endOffset, currentOffset/*, encoding*/);
                        } else if (ch == '/') {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_PERIOD);
                            starIsMultiplyOperator = true;
                            currentOffset++;
                        } else if (ch == '|') {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_PERIOD);
                            starIsMultiplyOperator = true;
                            currentOffset++;
                            break;
                        } else if (ch == ' ' || ch == 0x0A || ch == 0x09 || ch == 0x0D) {
                            // this is legal if the next token is non-existent or |
                            do {
                                if (++currentOffset == endOffset) {
                                    break;
                                }
                                ch = data[currentOffset];
                            } while (ch == ' ' || ch == 0x0A || ch == 0x09 || ch == 0x0D);
                            if (currentOffset == endOffset || ch == '|') {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_PERIOD);
                                starIsMultiplyOperator = true;
                                break;
                            }
                            throw new XPathException ("c-general-xpath");
                        } else {                    // '.'
                            throw new XPathException ("c-general-xpath");
                        }
                        if (currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_ATSIGN:           // '@'
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_ATSIGN);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_COMMA:            // ','
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_COMMA);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_COLON:            // '::'
                        if (++currentOffset == endOffset) {
                    // System.out.println("abort 1a");
                            return false; // REVISIT
                        }
                        ch = data[currentOffset];
                        if (ch != ':') {
                    // System.out.println("abort 1b");
                            return false; // REVISIT
                        }
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_DOUBLE_COLON);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_SLASH:            // '/' and '//'
                        if (++currentOffset == endOffset) {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_SLASH);
                            starIsMultiplyOperator = false;
                            break;
                        }
                        ch = data[currentOffset];
                        if (ch == '/') { // '//'
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_DOUBLE_SLASH);
                            starIsMultiplyOperator = false;
                            if (++currentOffset == endOffset) {
                                break;
                            }
                        } else {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_SLASH);
                            starIsMultiplyOperator = false;
                        }
                        break;
                    case CHARTYPE_UNION:            // '|'
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_UNION);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_PLUS:             // '+'
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_PLUS);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_MINUS:            // '-'
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_MINUS);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_EQUAL:            // '='
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_EQUAL);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_EXCLAMATION:      // '!='
                        if (++currentOffset == endOffset) {
                    // System.out.println("abort 2a");
                            return false; // REVISIT
                        }
                        ch = data[currentOffset];
                        if (ch != '=') {
                    // System.out.println("abort 2b");
                            return false; // REVISIT
                        }
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_NOT_EQUAL);
                        starIsMultiplyOperator = false;
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    case CHARTYPE_LESS: // '<' and '<='
                        if (++currentOffset == endOffset) {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_LESS);
                            starIsMultiplyOperator = false;
                            break;
                        }
                        ch = data[currentOffset];
                        if (ch == '=') { // '<='
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_LESS_EQUAL);
                            starIsMultiplyOperator = false;
                            if (++currentOffset == endOffset) {
                                break;
                            }
                        } else {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_LESS);
                            starIsMultiplyOperator = false;
                        }
                        break;
                    case CHARTYPE_GREATER: // '>' and '>='
                        if (++currentOffset == endOffset) {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_GREATER);
                            starIsMultiplyOperator = false;
                            break;
                        }
                        ch = data[currentOffset];
                        if (ch == '=') { // '>='
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_GREATER_EQUAL);
                            starIsMultiplyOperator = false;
                            if (++currentOffset == endOffset) {
                                break;
                            }
                        } else {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_GREATER);
                            starIsMultiplyOperator = false;
                        }
                        break;
                    //
                    // [29] Literal ::= '"' [^"]* '"' | "'" [^']* "'"
                    //
                    case CHARTYPE_QUOTE:            // '\"' or '\''
                        int qchar = ch;
                        if (++currentOffset == endOffset) {
                    // System.out.println("abort 2c");
                            return false; // REVISIT
                        }
                        ch = data[currentOffset];
                        int litOffset = currentOffset;
                        while (ch != qchar) {
                            if (++currentOffset == endOffset) {
                    // System.out.println("abort 2d");
                                return false; // REVISIT
                            }
                            ch = data[currentOffset];
                        }
                        int litLength = currentOffset - litOffset;
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_LITERAL);
                        starIsMultiplyOperator = true;
                        tokens.AddToken(symbolTable.AddSymbol(data.Substring(litOffset, (litOffset + litLength) - litOffset)));
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    //
                    // [30] Number ::= Digits ('.' Digits?)? | '.' Digits
                    // [31] Digits ::= [0-9]+
                    //
                    case CHARTYPE_DIGIT:
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_NUMBER);
                        starIsMultiplyOperator = true;
                        currentOffset = ScanNumber(tokens, data, endOffset, currentOffset/*, encoding*/);
                        break;
                    //
                    // [36] VariableReference ::= '$' QName
                    //
                    case CHARTYPE_DOLLAR:
                        if (++currentOffset == endOffset) {
                    // System.out.println("abort 3a");
                            return false; // REVISIT
                        }
                        nameOffset = currentOffset;
                        currentOffset = ScanNCName(data, endOffset, currentOffset);
                        if (currentOffset == nameOffset) {
                    // System.out.println("abort 3b");
                            return false; // REVISIT
                        }
                        if (currentOffset < endOffset) {
                            ch = data[currentOffset];
                        }
                        else {
                            ch = -1;
                        }
                        nameHandle = symbolTable.AddSymbol(data.Substring(nameOffset, currentOffset - nameOffset));
                        if (ch != ':') {
                            prefixHandle = XMLSymbols.EMPTY_STRING;
                        } else {
                            prefixHandle = nameHandle;
                            if (++currentOffset == endOffset) {
                    // System.out.println("abort 4a");
                                return false; // REVISIT
                            }
                            nameOffset = currentOffset;
                            currentOffset = ScanNCName(data, endOffset, currentOffset);
                            if (currentOffset == nameOffset) {
                    // System.out.println("abort 4b");
                                return false; // REVISIT
                            }
                            if (currentOffset < endOffset) {
                                ch = data[currentOffset];
                            }
                            else {
                                ch = -1;
                            }
                            nameHandle = symbolTable.AddSymbol(data.Substring(nameOffset, currentOffset - nameOffset));
                        }
                        AddToken(tokens, XPath.Tokens.EXPRTOKEN_VARIABLE_REFERENCE);
                        starIsMultiplyOperator = true;
                        tokens.AddToken(prefixHandle);
                        tokens.AddToken(nameHandle);
                        break;
                    //
                    // [37] NameTest ::= '*' | NCName ':' '*' | QName
                    // [34] MultiplyOperator ::= '*'
                    //
                    case CHARTYPE_STAR:             // '*'
                        //
                        // 3.7 Lexical Structure
                        //
                        //  If there is a preceding token and the preceding token is not one of @, ::, (, [, , or
                        //  an Operator, then a * must be recognized as a MultiplyOperator.
                        //
                        // Otherwise, the token must not be recognized as a MultiplyOperator.
                        //
                        if (starIsMultiplyOperator) {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_MULT);
                            starIsMultiplyOperator = false;
                        } else {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_NAMETEST_ANY);
                            starIsMultiplyOperator = true;
                        }
                        if (++currentOffset == endOffset) {
                            break;
                        }
                        break;
                    //
                    // NCName, QName and non-terminals
                    //
                    case CHARTYPE_NONASCII: // possibly a valid non-ascii 'Letter' (BaseChar | Ideographic)
                    case CHARTYPE_LETTER:
                    case CHARTYPE_UNDERSCORE:
                        //
                        // 3.7 Lexical Structure
                        //
                        //  If there is a preceding token and the preceding token is not one of @, ::, (, [, , or
                        //  an Operator, then an NCName must be recognized as an OperatorName.
                        //
                        //  If the character following an NCName (possibly after intervening ExprWhitespace) is (,
                        //  then the token must be recognized as a NodeType or a FunctionName.
                        //
                        //  If the two characters following an NCName (possibly after intervening ExprWhitespace)
                        //  are ::, then the token must be recognized as an AxisName.
                        //
                        //  Otherwise, the token must not be recognized as an OperatorName, a NodeType, a
                        //  FunctionName, or an AxisName.
                        //
                        // [33] OperatorName ::= 'and' | 'or' | 'mod' | 'div'
                        // [38] NodeType ::= 'comment' | 'text' | 'processing-instruction' | 'node'
                        // [35] FunctionName ::= QName - NodeType
                        // [6] AxisName ::= (see above)
                        //
                        // [37] NameTest ::= '*' | NCName ':' '*' | QName
                        // [5] NCName ::= (Letter | '_') (NCNameChar)*
                        // [?] NCNameChar ::= Letter | Digit | '.' | '-' | '_'  (ascii subset of 'NCNameChar')
                        // [?] QName ::= (NCName ':')? NCName
                        // [?] Letter ::= [A-Za-z]                              (ascii subset of 'Letter')
                        // [?] Digit ::= [0-9]                                  (ascii subset of 'Digit')
                        //
                        nameOffset = currentOffset;
                        currentOffset = ScanNCName(data, endOffset, currentOffset);
                        if (currentOffset == nameOffset) {
                    // System.out.println("abort 4c");
                            return false; // REVISIT
                        }
                        if (currentOffset < endOffset) {
                            ch = data[currentOffset];
                        }
                        else {
                            ch = -1;
                        }
                        nameHandle = symbolTable.AddSymbol(data.Substring(nameOffset, currentOffset - nameOffset));
                        bool isNameTestNCName = false;
                        bool isAxisName = false;
                        prefixHandle = XMLSymbols.EMPTY_STRING;
                        if (ch == ':') {
                            if (++currentOffset == endOffset) {
                    // System.out.println("abort 5");
                                return false; // REVISIT
                            }
                            ch = data[currentOffset];
                            if (ch == '*') {
                                if (++currentOffset < endOffset) {
                                    ch = data[currentOffset];
                                }
                                isNameTestNCName = true;
                            } else if (ch == ':') {
                                if (++currentOffset < endOffset) {
                                    ch = data[currentOffset];
                                }
                                isAxisName = true;
                            } else {
                                prefixHandle = nameHandle;
                                nameOffset = currentOffset;
                                currentOffset = ScanNCName(data, endOffset, currentOffset);
                                if (currentOffset == nameOffset) {
                    // System.out.println("abort 5b");
                                    return false; // REVISIT
                                }
                                if (currentOffset < endOffset) {
                                    ch = data[currentOffset];
                                }
                                else {
                                    ch = -1;
                                }
                                nameHandle = symbolTable.AddSymbol(data.Substring(nameOffset, currentOffset - nameOffset));
                            }
                        }
                        //
                        // [39] ExprWhitespace ::= S
                        //
                        while (ch == ' ' || ch == 0x0A || ch == 0x09 || ch == 0x0D) {
                            if (++currentOffset == endOffset) {
                                break;
                            }
                            ch = data[currentOffset];
                        }
                        //
                        //  If there is a preceding token and the preceding token is not one of @, ::, (, [, , or
                        //  an Operator, then an NCName must be recognized as an OperatorName.
                        //
                        if (starIsMultiplyOperator) {
                            if (nameHandle == fAndSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_AND);
                                starIsMultiplyOperator = false;
                            } else if (nameHandle == fOrSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_OR);
                                starIsMultiplyOperator = false;
                            } else if (nameHandle == fModSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_MOD);
                                starIsMultiplyOperator = false;
                            } else if (nameHandle == fDivSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPERATOR_DIV);
                                starIsMultiplyOperator = false;
                            } else {
                    // System.out.println("abort 6");
                                return false; // REVISIT
                            }
                            if (isNameTestNCName) {
                    // System.out.println("abort 7");
                                return false; // REVISIT - NCName:* where an OperatorName is required
                            } else if (isAxisName) {
                    // System.out.println("abort 8");
                                return false; // REVISIT - AxisName:: where an OperatorName is required
                            }
                            break;
                        }
                        //
                        //  If the character following an NCName (possibly after intervening ExprWhitespace) is (,
                        //  then the token must be recognized as a NodeType or a FunctionName.
                        //
                        if (ch == '(' && !isNameTestNCName && !isAxisName) {
                            if (nameHandle == fCommentSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_NODETYPE_COMMENT);
                            } else if (nameHandle == fTextSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_NODETYPE_TEXT);
                            } else if (nameHandle == fPISymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_NODETYPE_PI);
                            } else if (nameHandle == fNodeSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_NODETYPE_NODE);
                            } else {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_FUNCTION_NAME);
                                tokens.AddToken(prefixHandle);
                                tokens.AddToken(nameHandle);
                            }
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_OPEN_PAREN);
                            starIsMultiplyOperator = false;
                            if (++currentOffset == endOffset) {
                                break;
                            }
                            break;
                        }
                        //
                        //  If the two characters following an NCName (possibly after intervening ExprWhitespace)
                        //  are ::, then the token must be recognized as an AxisName.
                        //
                        if (isAxisName ||
                            (ch == ':' && currentOffset + 1 < endOffset &&
                             data[currentOffset + 1] == ':')) {
                            if (nameHandle == fAncestorSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_ANCESTOR);
                            } else if (nameHandle == fAncestorOrSelfSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_ANCESTOR_OR_SELF);
                            } else if (nameHandle == fAttributeSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_ATTRIBUTE);
                            } else if (nameHandle == fChildSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_CHILD);
                            } else if (nameHandle == fDescendantSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_DESCENDANT);
                            } else if (nameHandle == fDescendantOrSelfSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_DESCENDANT_OR_SELF);
                            } else if (nameHandle == fFollowingSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_FOLLOWING);
                            } else if (nameHandle == fFollowingSiblingSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_FOLLOWING_SIBLING);
                            } else if (nameHandle == fNamespaceSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_NAMESPACE);
                            } else if (nameHandle == fParentSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_PARENT);
                            } else if (nameHandle == fPrecedingSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_PRECEDING);
                            } else if (nameHandle == fPrecedingSiblingSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_PRECEDING_SIBLING);
                            } else if (nameHandle == fSelfSymbol) {
                                AddToken(tokens, XPath.Tokens.EXPRTOKEN_AXISNAME_SELF);
                            } else {
                    // System.out.println("abort 9");
                                return false; // REVISIT
                            }
                            if (isNameTestNCName) {
                    // System.out.println("abort 10");
                                return false; // REVISIT - "NCName:* ::" where "AxisName ::" is required
                            }
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_DOUBLE_COLON);
                            starIsMultiplyOperator = false;
                            if (!isAxisName) {
                                currentOffset++;
                                if (++currentOffset == endOffset) {
                                    break;
                                }
                            }
                            break;
                        }
                        //
                        //  Otherwise, the token must not be recognized as an OperatorName, a NodeType, a
                        //  FunctionName, or an AxisName.
                        //
                        if (isNameTestNCName) {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_NAMETEST_NAMESPACE);
                            starIsMultiplyOperator = true;
                            tokens.AddToken(nameHandle);
                        } else {
                            AddToken(tokens, XPath.Tokens.EXPRTOKEN_NAMETEST_QNAME);
                            starIsMultiplyOperator = true;
                            tokens.AddToken(prefixHandle);
                            tokens.AddToken(nameHandle);
                        }
                        break;
                    default:
                        // CHARTYPE_INVALID or CHARTYPE_OTHER
                        // We're not expecting to find either of these in a valid expression.
                        return false;
                    }
                }
                if (XPath.Tokens.DUMP_TOKENS) {
                    tokens.DumpTokens();
                }
                return true;
            }

            //
            // [5] NCName ::= (Letter | '_') (NCNameChar)*
            // [6] NCNameChar ::= Letter | Digit | '.' | '-' | '_' | CombiningChar | Extender
            //
            internal virtual int ScanNCName(string data, int endOffset, int currentOffset)
            {
                int ch = data[currentOffset];
                if (ch >= 0x80) {
                    if (!XMLChar.IsNameStart(ch))
                    /*** // REVISIT: Make sure this is a negation. ***
                    if ((XMLCharacterProperties.fgCharFlags[ch] &
                         XMLCharacterProperties.E_InitialNameCharFlag) == 0)
                    /***/
                    {
                        return currentOffset;
                    }
                }
                else {
                    sbyte chartype = fASCIICharMap[ch];
                    if (chartype != CHARTYPE_LETTER && chartype != CHARTYPE_UNDERSCORE) {
                        return currentOffset;
                    }
                }
                while (++currentOffset < endOffset) {
                    ch = data[currentOffset];
                    if (ch >= 0x80) {
                        if (!XMLChar.IsName(ch))
                        /*** // REVISIT: Make sure this is a negation. ***
                        if ((XMLCharacterProperties.fgCharFlags[ch] &
                             XMLCharacterProperties.E_NameCharFlag) == 0)
                        /***/
                        {
                            break;
                        }
                    }
                    else {
                        sbyte chartype = fASCIICharMap[ch];
                        if (chartype != CHARTYPE_LETTER && chartype != CHARTYPE_DIGIT &&
                            chartype != CHARTYPE_PERIOD && chartype != CHARTYPE_MINUS &&
                            chartype != CHARTYPE_UNDERSCORE)
                        {
                            break;
                        }
                    }
                }
                return currentOffset;
            }

            //
            // [30] Number ::= Digits ('.' Digits?)? | '.' Digits
            // [31] Digits ::= [0-9]+
            //
            private int ScanNumber(XPath.Tokens tokens, string data, int endOffset, int currentOffset)
            {
                int ch = data[currentOffset];
                int whole = 0;
                int part = 0;
                while (ch >= '0' && ch <= '9') {
                    whole = (whole * 10) + (ch - '0');
                    if (++currentOffset == endOffset) {
                        break;
                    }
                    ch = data[currentOffset];
                }
                if (ch == '.') {
                    if (++currentOffset < endOffset) {
                        /** int start = currentOffset; **/
                        ch = data[currentOffset];
                        while (ch >= '0' && ch <= '9') {
                            part = (part * 10) + (ch - '0');
                            if (++currentOffset == endOffset) {
                                break;
                            }
                            ch = data[currentOffset];
                        }
                        if (part != 0) {
                            /***
                            part = tokens.addSymbol(data, start, currentOffset - start, encoding);
                            /***/
                            throw new Exception("find a solution!");
                            //part = fStringPool.addSymbol(data.substring(start, currentOffset));
                            /***/
                        }
                    }
                }
                tokens.AddToken(whole);
                tokens.AddToken(part);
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
            protected internal virtual void AddToken(XPath.Tokens tokens, int token)
            {
                tokens.AddToken(token);
            }

            // addToken(int)
        }

        // class Scanner
        
        //
        // MAIN
        //
        /// <summary>Main program entry.</summary>
        public static void Main(string[] argv)
        {

            for (int i = 0; i < argv.Length; i++) {
                string expression = argv[i];
                Console.Out.WriteLine("# XPath expression: \""+expression+'"');
                try {
                    SymbolTable symbolTable = new SymbolTable();
                    XPath xpath = new XPath(expression, symbolTable, null);
                    Console.Out.WriteLine("expanded xpath: \""+xpath.ToString()+'"');
                }
                catch (XPathException e) {
                    Console.Out.WriteLine("error: "+e.Message);
                }
            }
        }

        // main(String[])
    }
}
