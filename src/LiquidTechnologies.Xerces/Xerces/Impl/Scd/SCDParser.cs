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
// (org/apache/xerces/impl/scd/SCDParser.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Scd
{
    /// <summary>This class handles the parsing of relative/incomplete SCDs/SCPs</summary>
    internal class SCDParser
    {
        private IList steps;

        private const int CHARTYPE_AT = 1;

        // @
        private const int CHARTYPE_TILDE = 2;

        // ~
        private const int CHARTYPE_PERIOD = 3;

        // .
        private const int CHARTYPE_STAR = 4;

        // *
        private const int CHARTYPE_ZERO = 5;

        // 0
        private const int CHARTYPE_1_THROUGH_9 = 6;

        // [1-9]
        private const int CHARTYPE_NC_NAMESTART = 7;

        // XML11Char.NCNameStart
        private const int CHARTYPE_NC_NAME = 8;

        // XML11Char.NCName
        private const int CHARTYPE_OPEN_BRACKET = 9;

        // [
        private const int CHARTYPE_CLOSE_BRACKET = 10;

        // ]
        private const int CHARTYPE_OPEN_PAREN = 11;

        // (
        private const int CHARTYPE_CLOSE_PAREN = 12;

        // )
        private const int CHARTYPE_COLON = 13;

        // :
        private const int CHARTYPE_SLASH = 14;

        // /
        private const int CHARTYPE_NOMORE = 0;

        private const short LIST_SIZE = 15;

        public SCDParser()
        {
            steps = new ArrayList(LIST_SIZE);
        }

        private static int GetCharType(int c)
        {
            switch (c) {
            case '@':
                return CHARTYPE_AT;
            case '~':
                return CHARTYPE_TILDE;
            case '.':
                return CHARTYPE_PERIOD;
            case '*':
                return CHARTYPE_STAR;
            case ':':
                return CHARTYPE_COLON;
            case '/':
                return CHARTYPE_SLASH;
            case '(':
                return CHARTYPE_OPEN_PAREN;
            case ')':
                return CHARTYPE_CLOSE_PAREN;
            case '[':
                return CHARTYPE_OPEN_BRACKET;
            case ']':
                return CHARTYPE_CLOSE_BRACKET;
            case '0':
                return CHARTYPE_ZERO;
            }
            if (c == CHARTYPE_NOMORE) {
                return CHARTYPE_NOMORE;
            }
            if (c >= '1' && c <= '9') {
                return CHARTYPE_1_THROUGH_9;
            }
            if (XML11Char.IsXML11NCNameStart(c)) {
                return CHARTYPE_NC_NAMESTART;
            }
            if (XML11Char.IsXML11NCName(c)) {
                return CHARTYPE_NC_NAME;
            }
            throw new SCDException("Error in SCP: Unsupported character "
                    + (char) c + " (" + c + ")");
        }

        public static char CharAt(string s, int position)
        {
            if (position >= s.Length) {
                return unchecked((char) -1); // TODO: throw and exception instead?
                //throw new SCDException("Error in SCP: No more characters in the SCP string");
            }
            return s[position];
        }

        private static QName ReadQName(string step, int[] finalPosition, int currentPosition, NamespaceContext nsContext)
        {
            return ReadNameTest(step, finalPosition, currentPosition, nsContext);
        }

        /// <summary>TODO: this is the wild card name test</summary>
        public static readonly QName WILDCARD = new QName(null, "*", "*", null);

        /// <summary>TODO: this is the name test zero</summary>
        public static readonly QName ZERO = new QName(null, "0", "0", null);

        /*
        * Similar to readQName() method. But this method additionally tests for another two types
        * of name tests. i.e the wildcard name test and the zero name test.
        */
        private static QName ReadNameTest(string step, int[] finalPosition, int currentPosition, NamespaceContext nsContext)
        {
            int initialPosition = currentPosition;
            int start = currentPosition;
            string prefix = ""; // for the default namespace
            string localPart = null;
            if (CharAt(step, currentPosition) == '*') {
                finalPosition[0] = currentPosition + 1;
                return WILDCARD;
            } else if (CharAt(step, currentPosition) == '0') {
                finalPosition[0] = currentPosition + 1;
                return ZERO;
                // prefix, localPart, rawname, uri;
            } else if (XML11Char.IsXML11NCNameStart(CharAt(step, currentPosition))) {
                while (XML11Char.IsXML11NCName(CharAt(step, ++currentPosition))) {}
                prefix = step.Substring(initialPosition, currentPosition - initialPosition);
                if (CharAt(step, currentPosition) == ':') {
                    if (XML11Char
                            .IsXML11NCNameStart(CharAt(step, ++currentPosition))) {
                        initialPosition = currentPosition;
                        while (XML11Char.IsXML11NCName(CharAt(step,
                                currentPosition++))) {
                        }
                        localPart = step.Substring(initialPosition, (currentPosition - 1) - initialPosition);
                    }
                    if (localPart == null) {
                        localPart = prefix;
                        prefix = "";
                    }
                    finalPosition[0] = currentPosition - 1;
                } else {
                    finalPosition[0] = currentPosition;
                    localPart = prefix;
                    prefix = "";
                }
                string rawname = step.Substring(start, (finalPosition[0]) - start);
                if (nsContext != null) {
                    // it a field
                    string uri = nsContext.GetURI(prefix.Intern());
                    if ("".Equals(prefix, StringComparison.Ordinal)) { // default namespace.
                        return new QName(prefix, localPart, rawname, uri);
                    } else if (uri != null) {
                        // just use uri != null test here!
                        return new QName(prefix, localPart, rawname, uri);
                    }
                    throw new SCDException("Error in SCP: The prefix \"" + prefix
                            + "\" is undeclared in this context");
                }
                throw new SCDException("Error in SCP: Namespace context is null");
            }
            throw new SCDException("Error in SCP: Invalid nametest starting character \'"
                    + CharAt(step, currentPosition) + "\'");
        }

        // readNameTest()
        private static int ScanNCName(string data, int currentPosition)
        {
            if (XML11Char.IsXML11NCNameStart(CharAt(data, currentPosition))) {
                while (XML11Char.IsXML11NCName(CharAt(data, ++currentPosition))) {
                }
            }
            return currentPosition;
        }

        /* scans a XML namespace Scheme Data section
        * [2] EscapedNamespaceName ::= EscapedData*
        * [6] SchemeData     ::=       EscapedData*
        * [7] EscapedData    ::=       NormalChar | '^(' | '^)' | '^^' | '(' SchemeData ')'
        * [8] NormalChar     ::=       UnicodeChar - [()^]
        * [9] UnicodeChar    ::=       [#x0-#x10FFFF]
        */
        private static int ScanXmlnsSchemeData(string data, int currentPosition)
        {
            int c = 0;
            int balanceParen = 0;
            do {
                c = CharAt(data, currentPosition);
                if (c >= 0x0 && c <= 0x10FFFF) { // unicode char
                    if (c != '^') { // normal char
                        ++currentPosition;
                        if (c == '(') {
                            ++balanceParen;
                        } else if (c == ')') { // can`t be empty '(' xmlnsSchemeData ')'
                            --balanceParen;
                            if (balanceParen == -1) {
                                // this is the end
                                return currentPosition - 1;
                            }
                            if (CharAt(data, currentPosition - 2) == '(') {
                                throw new SCDException(
                                "Error in SCD: empty xmlns scheme data between '(' and ')'");
                            }
                        }
                    } else { // check if '^' is used as an escape char
                        if (CharAt(data, currentPosition + 1) == '('
                            || CharAt(data, currentPosition + 1) == ')'
                                || CharAt(data, currentPosition + 1) == '^') {
                            currentPosition = currentPosition + 2;
                        } else {
                            throw new SCDException("Error in SCD: \'^\' character is used as a non escape character at position "
                                    + ++currentPosition);
                        }
                    }
                } else {
                    throw new SCDException("Error in SCD: the character \'" +  c + "\' at position "
                            + ++currentPosition + " is invalid for xmlns scheme data");
                }
            } while (currentPosition < data.Length);
            string s = "";
            if (balanceParen != -1) { // checks unbalanced l parens only.
                s = "Unbalanced parentheses exist within xmlns scheme data section";
            }
            throw new SCDException("Error in SCD: Attempt to read an invalid xmlns Scheme data. " + s);
        }

        private static int SkipWhiteSpaces(string data, int currentPosition)
        {
            while (XML11Char.IsXML11Space(CharAt(data, currentPosition))) {
                ++currentPosition; // this is important
            }
            return currentPosition;
        }

        // Scans a predicate from the input string step
        private static int ReadPredicate(string step, int[] finalPosition, int currentPosition)
        {
            // we've already seen a '['
            int end = step.JavaIndexOf(']', currentPosition);
            if (end >= 0) {
                try {
                    int i = JavaInteger.ParseInt(step.Substring(currentPosition, end - currentPosition)); // toString?
                    if (i > 0) {
                        finalPosition[0] = end + 1;
                        return i;
                    }
                    throw new SCDException("Error in SCP: Invalid predicate value "
                            + i);
                } catch (FormatException e) {
                    e.PrintStackTrace();
                    throw new SCDException(
                    "Error in SCP: A NumberFormatException occurred while reading the predicate");
                }
            }
            throw new SCDException(
                    "Error in SCP: Attempt to read an invalid predicate starting from position "
                    + ++currentPosition);
        }

        // readPredicate()
        /// <summary>Processes the scp input string and seperates it into Steps</summary>
        /// <param name="scp">the input string that contains an SCDParser</param>
        /// <returns>a list of Steps contained in the SCDParser</returns>
        public virtual IList ParseSCP(string scp, NamespaceContext nsContext, bool isRelative)
        {
            steps.Clear();
            Step step;

            if (scp.Length == 1 && scp[0] == '/') { // read a schema
                // schema step.
                //System.out.println("<SCHEMA STEP>");
                steps.Add(new Step(Axis.NO_AXIS, null, 0));
                return steps;
            }
            // check if this is an incomplete SCP
            if (isRelative) {
                if ("./".Equals(scp.Substring(0, 2), StringComparison.Ordinal)) {
                    scp = scp.Substring(1);
                } else if (scp[0] != '/') {
                    scp = '/' + scp;
                } else {
                    throw new SCDException("Error in incomplete SCP: Invalid starting character");
                }
            }
            int stepStart = 0;
            int[] currentPosition = new int[] { 0 };
            while (currentPosition[0] < scp.Length) {
                if (CharAt(scp, currentPosition[0]) == '/') {
                    if (CharAt(scp, currentPosition[0] + 1) == '/') {
                        if (currentPosition[0] + 1 != scp.Length - 1) {
                            steps.Add(new Step(Axis.SPECIAL_COMPONENT, WILDCARD, 0));
                            stepStart = currentPosition[0] + 2;
                        } else {
                            stepStart = currentPosition[0] + 1;
                        }
                    } else {
                        if (currentPosition[0] != scp.Length - 1) {
                            stepStart = currentPosition[0] + 1;
                        } else {
                            stepStart = currentPosition[0];
                        }
                    }
                    step = ProcessStep(scp, currentPosition, stepStart, nsContext);
                    steps.Add(step);
                } else { // error: invalid scp. should start with a slash
                    throw new SCDException("Error in SCP: Invalid character \'"
                            + CharAt(scp, currentPosition[0]) + " \' at position"
                            + currentPosition[0]);
                }
            }
            return steps;
        }

        private static Step ProcessStep(string step, int[] newPosition, int currentPosition, NamespaceContext nsContext)
        {
            short axis = -1;
            QName nameTest = null;
            int predicate = 0;

            switch (GetCharType(CharAt(step, currentPosition))) { // 0
            case CHARTYPE_AT: // '@'
                axis = Axis.SCHEMA_ATTRIBUTE;
                nameTest = ReadNameTest(step, newPosition, currentPosition + 1,
                        nsContext); // 1 handles *, 0, and QNames.
                break;
            case CHARTYPE_TILDE: // '~'
                axis = Axis.TYPE;
                nameTest = ReadNameTest(step, newPosition, currentPosition + 1,
                        nsContext); // 1
                break;
            case CHARTYPE_PERIOD: // '.'
                axis = Axis.CURRENT_COMPONENT;
                nameTest = WILDCARD;
                newPosition[0] = currentPosition + 1;
                break;
            case CHARTYPE_ZERO: // '0'
                axis = Axis.SCHEMA_ELEMENT; // Element without a name. This will
                // never match anything.
                nameTest = ZERO;
                newPosition[0] = currentPosition + 1;
                break;
            case CHARTYPE_STAR: // '*'
                axis = Axis.SCHEMA_ELEMENT;
                nameTest = WILDCARD;
                newPosition[0] = currentPosition + 1;
                break;
            case CHARTYPE_NC_NAMESTART: // isXML11NCNameStart()
                QName name = ReadQName(step, newPosition, currentPosition,
                        nsContext); // 0 handles a and a:b
                int newPos = newPosition[0];
                if (newPosition[0] == step.Length) {
                    axis = Axis.SCHEMA_ELEMENT;
                    nameTest = name;
                } else if (CharAt(step, newPos) == ':'
                    && CharAt(step, newPos + 1) == ':') {
                    // TODO: what to do with extension axes?
                    // Could be a hashtable look up; fail if extension axis
                    axis = Axis.QnameToAxis(name.rawname);
                    if (axis == Axis.EXTENSION_AXIS) {
                        throw new SCDException(
                                "Error in SCP: Extension axis {"+name.rawname+"} not supported!");
                    }
                    nameTest = ReadNameTest(step, newPosition, newPos + 2,
                            nsContext);
                } else if (CharAt(step, newPos) == '(') {
                    throw new SCDException(
                    "Error in SCP: Extension accessor not supported!");
                } else if (CharAt(step, newPos) == '/') { // /abc:def/...
                    axis = Axis.SCHEMA_ELEMENT;
                    nameTest = name;
                    return new Step(axis, nameTest, predicate);
                } else { // /abc:def[6]
                    axis = Axis.SCHEMA_ELEMENT;
                    nameTest = name;
                }
                break;
            default:
                throw new SCDException("Error in SCP: Invalid character \'"
                        + CharAt(step, currentPosition) + "\' at position "
                        + currentPosition);
            }
            if (newPosition[0] < step.Length) {
                if (CharAt(step, newPosition[0]) == '[') {
                    predicate = ReadPredicate(step, newPosition, newPosition[0] + 1); // Also consumes right-bracket
                } else if (CharAt(step, newPosition[0]) == '/') { // /a::a/a...
                    return new Step(axis, nameTest, predicate);
                } else {
                    throw new SCDException("Error in SCP: Unexpected character \'"
                            + CharAt(step, newPosition[0]) + "\' at position "
                            + newPosition[0]);
                }
                // TODO: handle what if not?
            }
            if (CharAt(step, newPosition[0]) == '/') {// /abc:def[6]/...
                return new Step(axis, nameTest, predicate);
            }
            if (newPosition[0] < step.Length) {
                throw new SCDException("Error in SCP: Unexpected character \'"
                        + step[newPosition[0]] + "\' at the end");
            }
            return new Step(axis, nameTest, predicate);
        }

        // processStep()
        /// <summary>
        /// Creates a list of Step objects from the input relative SCD string by
        /// parsing it
        /// </summary>
        /// <param name="relativeSCD"></param>
        /// <param name="isIncompleteSCD">if the relative SCD in the first parameter an incomplete SCD</param>
        /// <returns>the list of Step objects</returns>
        public virtual IList ParseRelativeSCD(string relativeSCD, bool isIncompleteSCD)
        {
            // xmlns(p=http://example.com/schema/po)xscd(/type::p:USAddress)
            int[] currentPosition = new int[] { 0 };
            NamespaceContext nsContext = new NamespaceSupport();
            //System.out.println("Relative SCD## " + relativeSCD);
            while (currentPosition[0] < relativeSCD.Length) {
                if ("xmlns".Equals(relativeSCD.Substring(currentPosition[0], (currentPosition[0] + 5) - (currentPosition[0])), StringComparison.Ordinal)) { // TODO catch string out of bound exception
                    currentPosition[0] = Readxmlns(relativeSCD, nsContext, currentPosition[0] + 5);
                } else if ("xscd".Equals(relativeSCD.Substring(currentPosition[0], (currentPosition[0] + 4) - (currentPosition[0])), StringComparison.Ordinal)) { // (/type::p:USAddress) part
                    // process xscd() part
                    string data = relativeSCD.Substring(currentPosition[0] + 4, relativeSCD.Length - (currentPosition[0] + 4));
                    if (CharAt(data, 0) == '('
                        && CharAt(data, data.Length - 1) == ')') {
                        return ParseSCP(data.Substring(1, (data.Length - 1) - 1), nsContext, isIncompleteSCD);
                    }
                    throw new SCDException("Error in SCD: xscd() part is invalid at position "
                            + ++currentPosition[0]);
                } else {
                    throw new SCDException("Error in SCD: Expected \'xmlns\' or \'xscd\' at position "
                            + ++currentPosition[0]);
                }
            }
            throw new SCDException("Error in SCD: Error at position "
                    + ++currentPosition[0]);
        }

        // createSteps()
        private static int Readxmlns(string data, NamespaceContext nsContext, int currentPosition)
        {
            if (CharAt(data, currentPosition++) == '(') {
                // readNCName
                int pos = currentPosition;
                currentPosition = ScanNCName(data, currentPosition);
                if (currentPosition == pos) {
                    throw new SCDException(
                            "Error in SCD: Missing namespace name at position "
                            + ++currentPosition);
                }
                string name = data.Substring(pos, currentPosition - pos);
                // skip S
                currentPosition = SkipWhiteSpaces(data, currentPosition);
                // read '='
                if (CharAt(data, currentPosition) != '=') {
                    throw new SCDException("Error in SCD: Expected a  \'=\' character at position "
                            + ++currentPosition);
                }
                // skip S
                currentPosition = SkipWhiteSpaces(data, ++currentPosition);
                // read uri
                pos = currentPosition;
                currentPosition = ScanXmlnsSchemeData(data, currentPosition);
                if (currentPosition == pos) {
                    throw new SCDException("Error in SCD: Missing namespace value at position "
                            + ++currentPosition);
                }
                string uri = data.Substring(pos, currentPosition - pos);
                if (CharAt(data, currentPosition) == ')') {
                    nsContext.DeclarePrefix(name.Intern(), uri.Intern());
                    return ++currentPosition;
                }
                throw new SCDException("Error in SCD: Invalid xmlns pointer part at position "
                        + ++currentPosition);
            }
            throw new SCDException("Error in SCD: Invalid xmlns pointer part at position "
                    + ++currentPosition);
        }

        // readxmlns()
    }
}
