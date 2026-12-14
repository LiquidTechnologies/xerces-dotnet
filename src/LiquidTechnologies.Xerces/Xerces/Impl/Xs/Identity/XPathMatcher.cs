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
// (org/apache/xerces/impl/xs/identity/XPathMatcher.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xpath;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Identity
{
    /// <summary>XPath matcher.</summary>
    public class XPathMatcher
    {
        //
        // Constants
        //
        
        // debugging
        /// <summary>Compile to true to debug everything.</summary>
        protected internal static readonly bool DEBUG_ALL = false;

        /// <summary>Compile to true to debug method callbacks.</summary>
        protected internal static readonly bool DEBUG_METHODS = false || DEBUG_ALL;

        /// <summary>Compile to true to debug important method callbacks.</summary>
        protected internal static readonly bool DEBUG_METHODS2 = false || DEBUG_METHODS || DEBUG_ALL;

        /// <summary>Compile to true to debug the <em>really</em> important methods.</summary>
        protected internal static readonly bool DEBUG_METHODS3 = false || DEBUG_METHODS || DEBUG_ALL;

        /// <summary>Compile to true to debug match.</summary>
        protected internal static readonly bool DEBUG_MATCH = false || DEBUG_ALL;

        /// <summary>Compile to true to debug step index stack.</summary>
        protected internal static readonly bool DEBUG_STACK = false || DEBUG_ALL;

        /// <summary>Don't touch this value unless you add more debug constants.</summary>
        protected internal static readonly bool DEBUG_ANY = DEBUG_METHODS ||
                                               DEBUG_METHODS2 ||
                                               DEBUG_METHODS3 ||
                                               DEBUG_MATCH ||
                                               DEBUG_STACK;

        // constants describing whether a match was made,
        // and if so how.
        // matched any way
        protected internal const int MATCHED = 1;

        // matched on the attribute axis
        protected internal const int MATCHED_ATTRIBUTE = 3;

        // matched on the descendant-or-self axixs
        protected internal const int MATCHED_DESCENDANT = 5;

        // matched some previous (ancestor) node on the descendant-or-self-axis, but not this node
        protected internal const int MATCHED_DESCENDANT_PREVIOUS = 13;

        //
        // Data
        //
        /// <summary>XPath location path.</summary>
        private readonly XPath.LocationPath[] fLocationPaths;

        /// <summary>True if XPath has been matched.</summary>
        private readonly int[] fMatched;

        /// <summary>The matching string.</summary>
        protected internal object fMatchedString;

        /// <summary>XPath default namespace.</summary>
        protected internal string fXpathDefaultNamespace;

        /// <summary>Integer stack of step indexes.</summary>
        private readonly IntStack[] fStepIndexes;

        /// <summary>Current step.</summary>
        private readonly int[] fCurrentStep;

        /// <summary>
        /// No match depth. The value of this field will be zero while
        /// matching is successful for the given xpath expression.
        /// </summary>
        private readonly int[] fNoMatchDepth;

        internal readonly QName fQName = new QName();

        //
        // Constructors
        //
        /// <summary>
        /// Constructs an XPath matcher that implements a document fragment
        /// handler.
        /// </summary>
        /// <param name="xpath">The xpath.</param>
        public XPathMatcher(XPath xpath)
        {
            fLocationPaths = xpath.LocationPaths;
            fStepIndexes = new IntStack[fLocationPaths.Length];
            for(int i=0; i<fStepIndexes.Length; i++) fStepIndexes[i] = new IntStack();
            fCurrentStep = new int[fLocationPaths.Length];
            fNoMatchDepth = new int[fLocationPaths.Length];
            fMatched = new int[fLocationPaths.Length];
        }

        // <init>(XPath)
        
        //
        // Public methods
        //
        /// <summary>
        /// Returns value of first member of fMatched that
        /// is nonzero.
        /// </summary>
        public virtual bool IsMatched
        {
            get
            {
                // xpath has been matched if any one of the members of the union have matched.
                for (int i=0; i < fLocationPaths.Length; i++)
                    if (((fMatched[i] & MATCHED) == MATCHED)
                            && ((fMatched[i] & MATCHED_DESCENDANT_PREVIOUS) != MATCHED_DESCENDANT_PREVIOUS)
                            && ((fNoMatchDepth[i] == 0)
                            || ((fMatched[i] & MATCHED_DESCENDANT) == MATCHED_DESCENDANT)))
                        return true;

                return false;
            }
        }

        // isMatched():int
        
        //
        // Protected methods
        //
        
        // a place-holder method; to be overridden by subclasses
        // that care about matching element content.
        protected internal virtual void HandleContent(XSTypeDefinition type, bool nillable, object value, short valueType, ShortList itemValueType)
        {
        }

        /// <summary>
        /// This method is called when the XPath handler matches the
        /// XPath expression. Subclasses can override this method to
        /// provide default handling upon a match.
        /// </summary>
        protected internal virtual void Matched(object actualValue, short valueType, ShortList itemValueType, bool isNil)
        {
            if (DEBUG_METHODS3) {
                Console.Out.WriteLine(ToString()+"#matched(\""+actualValue+"\")");
            }
        }

        // matched(String content, XSSimpleType val)
        
        //
        // ~XMLDocumentFragmentHandler methods
        //
        /// <summary>The start of the document fragment.</summary>
        public virtual void StartDocumentFragment()
        {
            if (DEBUG_METHODS) {
                Console.Out.WriteLine(ToString()+"#startDocumentFragment("+
                                   ")");
            }

            // reset state
            fMatchedString = null;
            for(int i = 0; i < fLocationPaths.Length; i++) {
                fStepIndexes[i].Clear();
                fCurrentStep[i] = 0;
                fNoMatchDepth[i] = 0;
                fMatched[i] = 0;
            }
        }

        // startDocumentFragment()
        /// <summary>
        /// The start of an element. If the document specifies the start element
        /// by using an empty tag, then the startElement method will immediately
        /// be followed by the endElement method, with no intervening methods.
        /// </summary>
        /// <param name="element">the name of the element</param>
        /// <param name="attributes">the element attributes</param>
        public virtual void StartElement(QName element, XMLAttributes attributes)
        {
            if (DEBUG_METHODS2) {
                Console.Out.WriteLine(ToString()+"#startElement("+
                                   "element={"+element+"},"+
                                   "attributes=..."+attributes+
                                   ")");
            }

            for (int i = 0; i < fLocationPaths.Length; i++) {
                // push context
                int startStep = fCurrentStep[i];
                fStepIndexes[i].Push(startStep);

                // try next xpath, if not matching
                if ((fMatched[i] & MATCHED_DESCENDANT) == MATCHED || fNoMatchDepth[i] > 0) {
                    fNoMatchDepth[i]++;
                    continue;
                }
                if((fMatched[i] & MATCHED_DESCENDANT) == MATCHED_DESCENDANT) {
                    fMatched[i] = MATCHED_DESCENDANT_PREVIOUS;
                }

                if (DEBUG_STACK) {
                    Console.Out.WriteLine(ToString()+": "+fStepIndexes[i]);
                }

                // consume self::node() steps
                XPath.Step[] steps = fLocationPaths[i].steps;
                while (fCurrentStep[i] < steps.Length &&
                        steps[fCurrentStep[i]].axis.type == XPath.Axis.SELF) {
                    if (DEBUG_MATCH) {
                        XPath.Step step = steps[fCurrentStep[i]];
                        Console.Out.WriteLine(ToString()+" [SELF] MATCHED!");
                    }
                    fCurrentStep[i]++;
                }
                if (fCurrentStep[i] == steps.Length) {
                    if (DEBUG_MATCH) {
                        Console.Out.WriteLine(ToString()+" XPath MATCHED!");
                    }
                    fMatched[i] = MATCHED;
                    continue;
                }

                // now if the current step is a descendant step, we let the next
                // step do its thing; if it fails, we reset ourselves
                // to look at this step for next time we're called.
                // so first consume all descendants:
                int descendantStep = fCurrentStep[i];
                while(fCurrentStep[i] < steps.Length && steps[fCurrentStep[i]].axis.type == XPath.Axis.DESCENDANT) {
                    if (DEBUG_MATCH) {
                        XPath.Step step = steps[fCurrentStep[i]];
                        Console.Out.WriteLine(ToString()+" [DESCENDANT] MATCHED!");
                    }
                    fCurrentStep[i]++;
                }
                bool sawDescendant = fCurrentStep[i] > descendantStep;
                if (fCurrentStep[i] == steps.Length) {
                    if (DEBUG_MATCH) {
                        Console.Out.WriteLine(ToString()+" XPath DIDN'T MATCH!");
                    }
                    fNoMatchDepth[i]++;
                    if (DEBUG_MATCH) {
                        Console.Out.WriteLine(ToString()+" [CHILD] after NO MATCH");
                    }
                    continue;
                }

                // match child::... step, if haven't consumed any self::node()
                if ((fCurrentStep[i] == startStep || fCurrentStep[i] > descendantStep) &&
                    steps[fCurrentStep[i]].axis.type == XPath.Axis.CHILD) {
                    XPath.Step step = steps[fCurrentStep[i]];
                    XPath.NodeTest nodeTest = step.nodeTest;
                    // set xpathDefaultNamespace if applicable. for XML Schema 1.1
                    if (nodeTest.name.uri == null) {
                        nodeTest.name.uri = fXpathDefaultNamespace;
                    }
                    if (DEBUG_MATCH) {
                        Console.Out.WriteLine(ToString()+" [CHILD] before");
                    }
                    if (!Matches(nodeTest, element)) {
                        if (fCurrentStep[i] > descendantStep) {
                            fCurrentStep[i] = descendantStep;
                            continue;
                        }
                        fNoMatchDepth[i]++;
                        if (DEBUG_MATCH) {
                            Console.Out.WriteLine(ToString()+" [CHILD] after NO MATCH");
                        }
                        continue;
                    }
                    fCurrentStep[i]++;
                    if (DEBUG_MATCH) {
                        Console.Out.WriteLine(ToString()+" [CHILD] after MATCHED!");
                    }
                }
                if (fCurrentStep[i] == steps.Length) {
                    if (sawDescendant) {
                        fCurrentStep[i] = descendantStep;
                        fMatched[i] = MATCHED_DESCENDANT;
                    }
                    else {
                        fMatched[i] = MATCHED;
                    }
                    continue;
                }

                // match attribute::... step
                if (fCurrentStep[i] < steps.Length &&
                    steps[fCurrentStep[i]].axis.type == XPath.Axis.ATTRIBUTE) {
                    if (DEBUG_MATCH) {
                        Console.Out.WriteLine(ToString()+" [ATTRIBUTE] before");
                    }
                    int attrCount = attributes.Length;
                    if (attrCount > 0) {
                        XPath.NodeTest nodeTest = steps[fCurrentStep[i]].nodeTest;
                        // set xpathDefaultNamespace if applicable. for XML Schema 1.1
                        if (nodeTest.name.uri == null) {
                            nodeTest.name.uri = fXpathDefaultNamespace;
                        }
                        for (int aIndex = 0; aIndex < attrCount; aIndex++) {
                            attributes.GetName(aIndex, fQName);
                            if (Matches(nodeTest, fQName)) {
                                fCurrentStep[i]++;
                                if (fCurrentStep[i] == steps.Length) {
                                    fMatched[i] = MATCHED_ATTRIBUTE;
                                    int j = 0;
                                    for(; j < i && ((fMatched[j] & MATCHED) != MATCHED); j++);
                                    if (j == i) {
                                        AttributePSVI attrPSVI = (AttributePSVI)attributes.GetAugmentations(aIndex).GetItem(Constants.ATTRIBUTE_PSVI);
                                        fMatchedString = attrPSVI.ActualNormalizedValue;
                                        Matched(fMatchedString, attrPSVI.ActualNormalizedValueType, attrPSVI.ItemValueTypes, false);
                                    }
                                }
                                break;
                            }
                        }
                    }
                    if ((fMatched[i] & MATCHED) != MATCHED) {
                        if(fCurrentStep[i] > descendantStep) {
                            fCurrentStep[i] = descendantStep;
                            continue;
                        }
                        fNoMatchDepth[i]++;
                        if (DEBUG_MATCH) {
                            Console.Out.WriteLine(ToString()+" [ATTRIBUTE] after");
                        }
                        continue;
                    }
                    if (DEBUG_MATCH) {
                        Console.Out.WriteLine(ToString()+" [ATTRIBUTE] after MATCHED!");
                    }
                }
            }
        }

        // startElement(QName,XMLAttrList,int)
        /// <param name="element">name of the element.</param>
        /// <param name="type">
        /// content type of this element. IOW, the XML schema type
        ///        of the <c>value</c>. Note that this may not be the type declared
        ///        in the element declaration, but it is "the actual type". For example,
        ///        if the XML is &lt;foo xsi:type="xs:string">aaa&lt;/foo>, this
        ///        parameter will be "xs:string".
        /// </param>
        /// <param name="nillable">
        /// - nillable
        ///        true if the element declaration is nillable.
        /// </param>
        /// <param name="value">
        /// - actual value
        ///        the typed value of the content of this element.
        /// </param>
        public virtual void EndElement(QName element, XSTypeDefinition type, bool nillable, object value, short valueType, ShortList itemValueType)
        {
            if (DEBUG_METHODS2) {
                Console.Out.WriteLine(ToString()+"#endElement("+
                                   "element={"+element+"},"+
                                   ")");
            }
            for (int i = 0; i < fLocationPaths.Length; i++) {
                // go back a step
                fCurrentStep[i] = fStepIndexes[i].Pop();

                // don't do anything, if not matching
                if (fNoMatchDepth[i] > 0) {
                    fNoMatchDepth[i]--;
                }

                // signal match, if appropriate
                else {
                    int j = 0;
                    for(; j < i && ((fMatched[j] & MATCHED) != MATCHED); j++);
                    if ((j < i) || (fMatched[j] == 0)) {
                        continue;
                    }
                    if ((fMatched[j] & MATCHED_ATTRIBUTE) == MATCHED_ATTRIBUTE) {
                        fMatched[i] = 0;
                        continue;
                    }
                    // only certain kinds of matchers actually
                    // match element content.  This permits
                    // them a way to override this to do nothing
                    // and hopefully save a few operations.
                    HandleContent(type, nillable, value, valueType, itemValueType);
                    fMatched[i] = 0;
                }

                if (DEBUG_STACK) {
                    Console.Out.WriteLine(ToString()+": "+fStepIndexes[i]);
                }
            }
        }

        // endElement(QName)
        
        //
        // Object methods
        //
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {
            /***
            return fLocationPath.toString();
            /***/
            StringBuilder str = new StringBuilder();
            string s = base.ToString();
            int index2 = s.LastIndexOf('.');
            if (index2 != -1) {
                s = s.Substring(index2 + 1);
            }
            str.Append(s);
            for(int i =0;i<fLocationPaths.Length; i++) {
                str.Append('[');
                XPath.Step[] steps = fLocationPaths[i].steps;
                for (int j = 0; j < steps.Length; j++) {
                    if (j == fCurrentStep[i]) {
                        str.Append('^');
                    }
                    str.Append(steps[j].ToString());
                    if (j < steps.Length - 1) {
                        str.Append('/');
                    }
                }
                if (fCurrentStep[i] == steps.Length) {
                    str.Append('^');
                }
                str.Append(']');
                str.Append(',');
            }
            return str.ToString();
        }

        // toString():String
        
        /*
        * Sets the value of XPath default namespace.
        */
        public virtual void SetXPathDefaultNamespace(string xpathDefaultNamespace)
        {
            fXpathDefaultNamespace = xpathDefaultNamespace;
        }

        //
        // Private methods
        //
        /// <summary>Normalizes text.</summary>
        private string Normalize(string s)
        {
            StringBuilder str = new StringBuilder();
            int length = s.Length;
            for (int i = 0; i < length; i++) {
                char c = s[i];
                switch (c) {
                    case '\n': {
                        str.Append("\\n");
                        break;
                    }
                    default: {
                        str.Append(c);
                    }
                        break; // PORT: Java falls out of the switch
                }
            }
            return str.ToString();
        }

        // normalize(String):String
        /// <summary>Returns true if the given QName matches the node test. *</summary>
        private static bool Matches(XPath.NodeTest nodeTest, QName value)
        {
            if (nodeTest.type == XPath.NodeTest.QNAME) {
                return nodeTest.name.Equals(value);
            }
            if (nodeTest.type == XPath.NodeTest.NAMESPACE) {
                return nodeTest.name.uri == value.uri;
            }
            // XPath.NodeTest.WILDCARD
            return true;
        }

        // matches(XPath.NodeTest,QName):boolean
        
        //
        // MAIN
        //
        
        // NOTE: The main of this class is here for debugging purposes.
        //       However, javac (JDK 1.1.8) has an internal compiler
        //       error when compiling. Jikes has no problem, though.
        //
        //       If you want to use this main, use Jikes to compile but
        //       *never* check in this code to CVS without commenting it
        //       out. -Ac
        
        /** Main program. */
        /***
        public static void main(String[] argv) throws XNIException {
        
        if (DEBUG_ANY) {
        for (int i = 0; i < argv.length; i++) {
        final String expr = argv[i];
        final XPath xpath = new XPath(expr, symbols, null);
        final XPathMatcher matcher = new XPathMatcher(xpath, true);
        org.apache.xerces.parsers.SAXParser parser =
        new org.apache.xerces.parsers.SAXParser(symbols) {
        public void startDocument() throws XNIException {
        matcher.startDocumentFragment(symbols, null);
        }
        public void startElement(QName element, XMLAttrList attributes, int handle) throws XNIException {
        matcher.startElement(element, attributes, handle);
        }
        public void characters(char[] ch, int offset, int length) throws XNIException {
        matcher.characters(ch, offset, length);
        }
        public void endElement(QName element) throws XNIException {
        matcher.endElement(element);
        }
        public void endDocument() throws XNIException {
        matcher.endDocumentFragment();
        }
        };
        System.out.println("#### argv["+i+"]: \""+expr+"\" -> \""+xpath.toString()+'"');
        final String uri = argv[++i];
        System.out.println("#### argv["+i+"]: "+uri);
        parser.parse(uri);
        }
        }
        
        } // main(String[])
        /***/
    }
}
