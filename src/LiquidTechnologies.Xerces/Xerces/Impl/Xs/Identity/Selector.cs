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
// (org/apache/xerces/impl/xs/identity/Selector.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Impl.Xpath;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Identity
{
    /// <summary>Schema identity constraint selector.</summary>
    public class Selector
    {
        //
        // Data
        //
        /// <summary>XPath.</summary>
        protected internal readonly Selector.XPath fXPath;

        /// <summary>Identity constraint.</summary>
        protected internal readonly IdentityConstraint fIdentityConstraint;

        // the Identity constraint we're the matcher for.  Only
        // used for selectors!
        protected internal IdentityConstraint fIDConstraint;

        /// <summary>XPath default namespace.</summary>
        protected internal string fXpathDefaultNamespace;

        //
        // Constructors
        //
        /// <summary>Constructs a selector.</summary>
        public Selector(Selector.XPath xpath, IdentityConstraint identityConstraint, string xpathDefaultNamespace)
        {
            fXPath = xpath;
            fIdentityConstraint = identityConstraint;
            fXpathDefaultNamespace = xpathDefaultNamespace;
        }

        // <init>(Selector.XPath,IdentityConstraint)
        
        //
        // Public methods
        //
        /// <summary>Returns the selector XPath.</summary>
        public virtual LiquidTechnologies.Xerces.Impl.Xpath.XPath GetXPath()
        {
            return fXPath;
        }

        // getXPath():org.apache.xerces.v1.schema.identity.XPath
        /// <summary>Returns the identity constraint.</summary>
        public virtual IdentityConstraint IDConstraint
        {
            get
            {
                return fIdentityConstraint;
            }
        }

        // getIDConstraint():IdentityConstraint
        
        // factory method
        /// <summary>Creates a selector matcher.</summary>
        /// <param name="activator">The activator for this selector's fields.</param>
        /// <param name="initialDepth">
        /// The depth in the document at which this matcher began its life;
        ///                          used in correctly handling recursive elements.
        /// </param>
        public virtual XPathMatcher CreateMatcher(FieldActivator activator, int initialDepth)
        {
            return new Selector.Matcher(this, fXPath, activator, initialDepth);
        }

        // createMatcher(FieldActivator):XPathMatcher
        
        //
        // Object methods
        //
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {
            return fXPath.ToString();
        }

        // toString():String
        /// <summary>Return value of xpathDefaultNamespace.</summary>
        public virtual string XPathDefaultNamespace
        {
            get
            {
                return fXpathDefaultNamespace;
            }
        }

        //
        // Classes
        //
        /// <summary>Schema identity constraint selector XPath expression.</summary>
        public class XPath : LiquidTechnologies.Xerces.Impl.Xpath.XPath
        {
            //
            // Constructors
            //
            /// <summary>Constructs a selector XPath expression.</summary>
            public XPath(string xpath, SymbolTable symbolTable, NamespaceContext context) : base(Normalize(xpath), symbolTable, context)
            {

                // verify that an attribute is not selected
                for (int i=0;i<fLocationPaths.Length;i++) {
                    LiquidTechnologies.Xerces.Impl.Xpath.XPath.Axis axis =
                    fLocationPaths[i].steps[fLocationPaths[i].steps.Length-1].axis;
                    if (axis.type == XPath.Axis.ATTRIBUTE) {
                        throw new XPathException("c-selector-xpath");
                    }
                }
            }

            // <init>(String,SymbolTable,NamespacesScope)
            private static string Normalize(string xpath)
            {
                // NOTE: We have to prefix the selector XPath with "./" in
                //       order to handle selectors such as "." that select
                //       the element container because the fields could be
                //       relative to that element. -Ac
                //       Unless xpath starts with a descendant node -Achille Fokoue
                //      ... or a '.' or a '/' - NG
                //  And we also need to prefix exprs to the right of | with ./ - NG
                StringBuilder modifiedXPath = new StringBuilder(xpath.Length+5);
                int unionIndex = -1;
                do {
                    if(!(XMLChar.Trim(xpath).StartsWith("/", StringComparison.Ordinal) || XMLChar.Trim(xpath).StartsWith(".", StringComparison.Ordinal))) {
                        modifiedXPath.Append("./");
                    }
                    unionIndex = xpath.IndexOf('|');
                    if(unionIndex == -1) {
                        modifiedXPath.Append(xpath);
                        break;
                    }
                    modifiedXPath.Append(xpath.Substring(0, unionIndex+1));
                    xpath = xpath.Substring(unionIndex+1, xpath.Length - (unionIndex+1));
                } while(true);
                return modifiedXPath.ToString();
            }
        }

        // class Selector.XPath
        /// <summary>Selector matcher.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        public class Matcher : XPathMatcher
        {
            private readonly Selector outer;

            //
            // Data
            //
            /// <summary>Field activator.</summary>
            protected internal readonly FieldActivator fFieldActivator;

            /// <summary>Initial depth in the document at which this matcher was created.</summary>
            protected internal readonly int fInitialDepth;

            /// <summary>Element depth.</summary>
            protected internal int fElementDepth;

            /// <summary>Depth at match.</summary>
            protected internal int fMatchedDepth;

            //
            // Constructors
            //
            /// <summary>Constructs a selector matcher.</summary>
            public Matcher(Selector outer, Selector.XPath xpath, FieldActivator activator, int initialDepth) : base(xpath)
            {
                this.outer = outer;

                fFieldActivator = activator;
                fInitialDepth = initialDepth;
            }

            // <init>(Selector.XPath,FieldActivator)
            
            //
            // XMLDocumentFragmentHandler methods
            //
            public override void StartDocumentFragment()
            {
                base.StartDocumentFragment();
                fElementDepth = 0;
                fMatchedDepth = -1;
            }

            // startDocumentFragment()
            /// <summary>
            /// The start of an element. If the document specifies the start element
            /// by using an empty tag, then the startElement method will immediately
            /// be followed by the endElement method, with no intervening methods.
            /// </summary>
            /// <param name="element">The name of the element.</param>
            /// <param name="attributes">The element attributes.</param>
            public override void StartElement(QName element, XMLAttributes attributes)
            {
                            base.StartElement(element, attributes);
                            fElementDepth++;
                            // activate the fields, if selector is matched
                            //int matched = isMatched();

                            if (IsMatched) {
                /*            (fMatchedDepth == -1 && ((matched & MATCHED) == MATCHED)) ||
                                    ((matched & MATCHED_DESCENDANT) == MATCHED_DESCENDANT)) { */
                                fMatchedDepth = fElementDepth;
                                fFieldActivator.StartValueScopeFor(outer.fIdentityConstraint, fInitialDepth);
                                int count = outer.fIdentityConstraint.FieldCount;
                                for (int i = 0; i < count; i++) {
                                    Field field = outer.fIdentityConstraint.GetFieldAt(i);
                                    XPathMatcher matcher = fFieldActivator.ActivateField(field, fInitialDepth);
                                    matcher.StartElement(element, attributes);
                                }
                            }
            }

            // startElement(QName,XMLAttrList,int)
            public override void EndElement(QName element, XSTypeDefinition type, bool nillable, object actualValue, short valueType, ShortList itemValueType)
            {
                base.EndElement(element, type, nillable, actualValue, valueType, itemValueType);
                if (fElementDepth-- == fMatchedDepth) {
                    fMatchedDepth = -1;
                    fFieldActivator.EndValueScopeFor(outer.fIdentityConstraint, fInitialDepth);
                }
            }

            /// <summary>Returns the identity constraint.</summary>
            public virtual IdentityConstraint IdentityConstraint
            {
                get
                {
                    return outer.fIdentityConstraint;
                }
            }

            // getIdentityConstraint():IdentityConstraint
            /// <summary>get the initial depth at which this selector matched.</summary>
            public virtual int InitialDepth
            {
                get
                {
                    return fInitialDepth;
                }
            }

            // getInitialDepth():  int
        }

        // class Matcher
    }
}
