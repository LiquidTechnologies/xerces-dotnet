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
// (org/apache/xerces/impl/xs/identity/Field.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Impl.Xpath;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Identity
{
    /// <summary>Schema identity constraint field.</summary>
    public class Field
    {
        //
        // Data
        //
        /// <summary>Field XPath.</summary>
        protected internal readonly Field.XPath fXPath;

        /// <summary>Identity constraint.</summary>
        protected internal readonly IdentityConstraint fIdentityConstraint;

        /// <summary>XPath default namespace.</summary>
        protected internal string fXpathDefaultNamespace;

        //
        // Constructors
        //
        /// <summary>Constructs a field.</summary>
        public Field(Field.XPath xpath, IdentityConstraint identityConstraint, string xpathDefaultNamespace)
        {
            fXPath = xpath;
            fIdentityConstraint = identityConstraint;
            fXpathDefaultNamespace = xpathDefaultNamespace;
        }

        // <init>(Field.XPath,IdentityConstraint)
        
        //
        // Public methods
        //
        /// <summary>Returns the field XPath.</summary>
        public virtual LiquidTechnologies.Xerces.Impl.Xpath.XPath GetXPath()
        {
            return fXPath;
        }

        // getXPath():org.apache.xerces.impl.v1.schema.identity.XPath
        /// <summary>Returns the identity constraint.</summary>
        public virtual IdentityConstraint IdentityConstraint
        {
            get
            {
                return fIdentityConstraint;
            }
        }

        // getIdentityConstraint():IdentityConstraint
        
        // factory method
        /// <summary>Creates a field matcher.</summary>
        public virtual XPathMatcher CreateMatcher(ValueStore store)
        {
            return new Field.Matcher(this, fXPath, store);
        }

        // createMatcher(ValueStore):XPathMatcher
        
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
        /// <summary>Field XPath.</summary>
        public class XPath : LiquidTechnologies.Xerces.Impl.Xpath.XPath
        {
            //
            // Constructors
            //
            /// <summary>Constructs a field XPath expression.</summary>
            public XPath(string xpath, SymbolTable symbolTable, NamespaceContext context) : base(FixupXPath(xpath), symbolTable, context)
            {


                // verify that only one attribute is selected per branch
                for (int i=0;i<fLocationPaths.Length;i++) {
                    for(int j=0; j<fLocationPaths[i].steps.Length; j++) {
                        LiquidTechnologies.Xerces.Impl.Xpath.XPath.Axis axis =
                            fLocationPaths[i].steps[j].axis;
                        if (axis.type == XPath.Axis.ATTRIBUTE &&
                                (j < fLocationPaths[i].steps.Length-1)) {
                            throw new XPathException("c-fields-xpaths");
                        }
                    }
                }
            }

            // <init>(String,SymbolTable,NamespacesContext)
            /// <summary>Fixup XPath expression. Avoid creating a new String if possible.</summary>
            private static string FixupXPath(string xpath)
            {

                int end = xpath.Length;
                int offset = 0;
                bool whitespace = true;
                char c;

                // NOTE: We have to prefix the field XPath with "./" in
                //       order to handle selectors such as "@attr" that
                //       select the attribute because the fields could be
                //       relative to the selector element. -Ac
                //       Unless xpath starts with a descendant node -Achille Fokoue
                //      ... or a / or a . - NG
                for (; offset < end; ++offset) {
                    c = xpath[offset];
                    if (whitespace) {
                        if (!XMLChar.IsSpace(c)) {
                            if (c == '.' || c == '/') {
                                whitespace = false;
                            }
                            else if (c != '|') {
                                return FixupXPath2(xpath, offset, end);
                            }
                        }
                    }
                    else if (c == '|') {
                        whitespace = true;
                    }
                }
                return xpath;
            }

            // fixupXPath(String):String
            private static string FixupXPath2(string xpath, int offset, int end)
            {

                StringBuilder buffer = new StringBuilder(end + 2);
                for (int i = 0; i < offset; ++i) {
                    buffer.Append(xpath[i]);
                }
                buffer.Append("./");

                bool whitespace = false;
                char c;

                for (; offset < end; ++offset) {
                    c = xpath[offset];
                    if (whitespace) {
                        if (!XMLChar.IsSpace(c)) {
                            if (c == '.' || c == '/') {
                                whitespace = false;
                            }
                            else if (c != '|') {
                                buffer.Append("./");
                                whitespace = false;
                            }
                        }
                    }
                    else if (c == '|') {
                        whitespace = true;
                    }
                    buffer.Append(c);
                }
                return buffer.ToString();
            }

            // fixupXPath2(String, int, int):String
        }

        // class XPath
        /// <summary>Field matcher.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal class Matcher : XPathMatcher
        {
            private readonly Field outer;

            //
            // Data
            //
            /// <summary>Value store for data values.</summary>
            protected internal readonly ValueStore fStore;

            /// <summary>A flag indicating whether the field is allowed to match a value.</summary>
            protected internal bool fMayMatch = true;

            //
            // Constructors
            //
            /// <summary>Constructs a field matcher.</summary>
            public Matcher(Field outer, Field.XPath xpath, ValueStore store) : base(xpath)
            {
                this.outer = outer;

                fStore = store;
            }

            // <init>(Field.XPath,ValueStore)
            
            //
            // XPathHandler methods
            //
            /// <summary>
            /// This method is called when the XPath handler matches the
            /// XPath expression.
            /// </summary>
            protected internal override void Matched(object actualValue, short valueType, ShortList itemValueType, bool isNil)
            {
                base.Matched(actualValue, valueType, itemValueType, isNil);
                if(isNil && (outer.fIdentityConstraint.Category == LiquidTechnologies.Xerces.Xs.XSIDCDefinitionConstants.IC_KEY)) {
                    string code = "KeyMatchesNillable";
                    fStore.ReportError(code,
                        new object[]{fStore.ElementName, outer.fIdentityConstraint.IdentityConstraintName});
                }
                fStore.AddValue(outer, fMayMatch, actualValue, ConvertToPrimitiveKind(valueType), ConvertToPrimitiveKind(itemValueType));
                // once we've stored the value for this field, we set the mayMatch
                // member to false so that in the same scope, we don't match any more
                // values (and throw an error instead).
                fMayMatch = false;
            }

            // matched(String)
            private short ConvertToPrimitiveKind(short valueType)
            {
                /** Primitive datatypes. */
                if (valueType <= XSConstants.NOTATION_DT) {
                    return valueType;
                }
                /** Types derived from string. */
                if (valueType <= XSConstants.ENTITY_DT) {
                    return XSConstants.STRING_DT;
                }
                /** Types derived from decimal. */
                if (valueType <= XSConstants.POSITIVEINTEGER_DT) {
                    return XSConstants.DECIMAL_DT;
                }
                /** Other types. */
                return valueType;
            }

            private ShortList ConvertToPrimitiveKind(ShortList itemValueType)
            {
                if (itemValueType != null) {
                    int i;
                    int length = itemValueType.Length;
                    for (i = 0; i < length; ++i) {
                        short type = itemValueType.Item(i);
                        if (type != ConvertToPrimitiveKind(type)) {
                            break;
                        }
                    }
                    if (i != length) {
                        short [] arr = new short[length];
                        for (int j = 0; j < i; ++j) {
                            arr[j] = itemValueType.Item(j);
                        }
                        for(; i < length; ++i) {
                            arr[i] = ConvertToPrimitiveKind(itemValueType.Item(i));
                        }
                        return new ShortListImpl(arr, arr.Length);
                    }
                }
                return itemValueType;
            }

            protected internal override void HandleContent(XSTypeDefinition type, bool nillable, object actualValue, short valueType, ShortList itemValueType)
            {
                if (type == null ||
                   type.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE &&
                   ((XSComplexTypeDefinition) type).ContentType
                    != XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {

                        // the content must be simpleType content
                        fStore.ReportError( "cvc-id.3", new object[] {
                                outer.fIdentityConstraint.Name,
                                fStore.ElementName});

                }
                fMatchedString = actualValue;
                Matched(fMatchedString, valueType, itemValueType, nillable);
            }

            // handleContent(XSElementDecl, String)
        }

        // class Matcher
    }
}
