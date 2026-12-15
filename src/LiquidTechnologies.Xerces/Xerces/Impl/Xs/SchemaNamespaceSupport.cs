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
// (org/apache/xerces/impl/xs/SchemaNamespaceSupport.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs.Opti;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.NamespaceContextConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// This class customizes the behaviour of the util.NamespaceSupport
    /// class in order to easily implement some features that we need for
    /// efficient schema handling.  It will not be generally useful.
    /// </summary>
    public class SchemaNamespaceSupport : NamespaceSupport
    {
        private SchemaRootContext fSchemaRootContext = null;

        public SchemaNamespaceSupport(Element schemaRoot, SymbolTable symbolTable) : base()
        {

            if (schemaRoot != null && !(schemaRoot is ElementImpl)) {
                Document ownerDocument = schemaRoot.OwnerDocument;
                if (ownerDocument != null && schemaRoot != ownerDocument.DocumentElement) {
                    fSchemaRootContext = new SchemaRootContext(schemaRoot, symbolTable);
                }
            }
        }

        // constructor
        
        // more effecient than NamespaceSupport(NamespaceContext)
        public SchemaNamespaceSupport(SchemaNamespaceSupport nSupport)
        {
            fSchemaRootContext = nSupport.fSchemaRootContext;
            fNamespaceSize = nSupport.fNamespaceSize;
            if (fNamespace.Length < fNamespaceSize)
                fNamespace = new string[fNamespaceSize];
            Array.Copy(nSupport.fNamespace, 0, fNamespace, 0, fNamespaceSize);
            fCurrentContext = nSupport.fCurrentContext;
            if (fContext.Length <= fCurrentContext)
                fContext = new int[fCurrentContext+1];
            Array.Copy(nSupport.fContext, 0, fContext, 0, fCurrentContext+1);
        }

        // end constructor
        /// <summary>
        /// This method takes a set of Strings, as stored in a
        /// NamespaceSupport object, and "fools" the object into thinking
        /// that this is one unified context.
        /// This is meant to be used in conjunction with things like local
        /// elements, whose declarations may be deeply nested but which for
        /// all practical purposes may be regarded as being one level below
        /// the global <c>schema</c> element--at least with regard to
        /// namespace declarations.
        ///
        /// It's worth noting that the context from which the strings are
        /// being imported had better be using the same SymbolTable.
        /// </summary>
        /// <param name="namespaceDecls">an array of namespace declarations</param>
        public virtual void SetEffectiveContext(string[] namespaceDecls)
        {
            if(namespaceDecls == null || namespaceDecls.Length == 0) return;
            PushContext();
            int newSize = fNamespaceSize + namespaceDecls.Length;
            if (fNamespace.Length < newSize) {
                // expand namespace's size...
                string[] tempNSArray = new string[newSize];
                Array.Copy(fNamespace, 0, tempNSArray, 0, fNamespace.Length);
                fNamespace = tempNSArray;
            }
            Array.Copy(namespaceDecls, 0, fNamespace, fNamespaceSize,
                             namespaceDecls.Length);
            fNamespaceSize = newSize;
        }

        // setEffectiveContext(String):void
        /// <summary>
        /// This method returns an array of Strings, as would be stored in
        /// a NamespaceSupport object.  This array contains all
        /// declarations except those at the global level.
        /// </summary>
        public virtual string[] EffectiveLocalContext
        {
            get
            {
                // the trick here is to recognize that all local contexts
                // happen to start at fContext[3].
                // context 1: empty
                // context 2: decls for xml and xmlns;
                // context 3: decls on <xs:schema>: the global ones
                string[] returnVal = null;
                if (fCurrentContext >= 3) {
                    int bottomLocalContext = fContext[3];
                    int copyCount = fNamespaceSize - bottomLocalContext;
                    if (copyCount > 0) {
                        returnVal = new string[copyCount];
                        Array.Copy(fNamespace, bottomLocalContext, returnVal, 0,
                                         copyCount);
                    }
                }
                return returnVal;
            }
        }

        // getEffectiveLocalContext():String
        
        // This method removes from this object all the namespaces
        // returned by getEffectiveLocalContext.
        public virtual void MakeGlobal()
        {
            if (fCurrentContext >= 3) {
                fCurrentContext = 3;
                fNamespaceSize = fContext[3];
            }
        }

        // makeGlobal
        public override string GetURI(string prefix)
        {
            string uri = base.GetURI(prefix);
            if (uri == null && fSchemaRootContext != null) {
                if (!fSchemaRootContext.fDOMContextBuilt) {
                    fSchemaRootContext.FillNamespaceContext();
                    fSchemaRootContext.fDOMContextBuilt = true;
                }
                if (fSchemaRootContext.fNamespaceSize > 0 &&
                    !ContainsPrefix(prefix)) {
                    uri = fSchemaRootContext.GetURI(prefix);
                }
            }
            return uri;
        }

        /// <summary>
        /// This class keeps track of the namespace bindings
        /// declared on ancestors of the schema root.
        /// </summary>
        internal sealed class SchemaRootContext
        {
            //
            // Data
            //
            /// <summary>
            /// Namespace binding information. This array is composed of a
            /// series of tuples containing the namespace binding information:
            /// &lt;prefix, uri&gt;.
            /// </summary>
            internal string[] fNamespace = new string[16 * 2];

            /// <summary>The size of the namespace information array.</summary>
            internal int fNamespaceSize = 0;

            /// <summary>
            /// Flag indicating whether the namespace context
            /// has been from the root node's ancestors.
            /// </summary>
            internal bool fDOMContextBuilt = false;

            /// <summary>Schema root. *</summary>
            private readonly Element fSchemaRoot;

            /// <summary>Symbol table. *</summary>
            private readonly SymbolTable fSymbolTable;

            /// <summary>Temporary storage for attribute QNames. *</summary>
            private readonly QName fAttributeQName = new QName();

            internal SchemaRootContext(Element schemaRoot, SymbolTable symbolTable)
            {
                fSchemaRoot = schemaRoot;
                fSymbolTable = symbolTable;
            }

            internal void FillNamespaceContext()
            {
                if (fSchemaRoot != null) {
                    Node currentNode = fSchemaRoot.ParentNode;
                    while (currentNode != null) {
                        if (NodeConstants.ELEMENT_NODE == currentNode.NodeType) {
                            NamedNodeMap attributes = currentNode.Attributes;
                            int attrCount = attributes.Length;
                            for (int i = 0; i < attrCount; ++i) {
                                Attr attr = (Attr) attributes.Item(i);
                                string value = attr.Value;
                                if (value == null) {
                                    value = XMLSymbols.EMPTY_STRING;
                                }
                                FillQName(fAttributeQName, attr);
                                // REVISIT: Should we be looking at non-namespace attributes
                                // for additional mappings? Should we detect illegal namespace
                                // declarations and exclude them from the context? -- mrglavas
                                if (fAttributeQName.uri == NamespaceContextConstants.XMLNS_URI) {
                                    // process namespace attribute
                                    if (fAttributeQName.prefix == XMLSymbols.PREFIX_XMLNS) {
                                        DeclarePrefix(fAttributeQName.localpart, value.Length != 0 ? fSymbolTable.AddSymbol(value) : null);
                                    }
                                    else {
                                        DeclarePrefix(XMLSymbols.EMPTY_STRING, value.Length != 0 ? fSymbolTable.AddSymbol(value) : null);
                                    }
                                }
                            }

                        }
                        currentNode = currentNode.ParentNode;
                    }
                }
            }

            internal string GetURI(string prefix)
            {
                // find prefix in the DOM context
                for (int i = 0; i < fNamespaceSize; i += 2) {
                    if (fNamespace[i] == prefix) {
                        return fNamespace[i + 1];
                    }
                }
                // prefix not found
                return null;
            }

            private void DeclarePrefix(string prefix, string uri)
            {
                // resize array, if needed
                if (fNamespaceSize == fNamespace.Length) {
                    string[] namespacearray = new string[fNamespaceSize * 2];
                    Array.Copy(fNamespace, 0, namespacearray, 0, fNamespaceSize);
                    fNamespace = namespacearray;
                }

                // bind prefix to uri in current context
                fNamespace[fNamespaceSize++] = prefix;
                fNamespace[fNamespaceSize++] = uri;
            }

            private void FillQName(QName toFill, Node node)
            {
                string prefix = node.Prefix;
                string localName = node.LocalName;
                string rawName = node.NodeName;
                string @namespace = node.NamespaceURI;
                toFill.prefix = (prefix != null) ? fSymbolTable.AddSymbol(prefix) : XMLSymbols.EMPTY_STRING;
                toFill.localpart = (localName != null) ? fSymbolTable.AddSymbol(localName) : XMLSymbols.EMPTY_STRING;
                toFill.rawname = (rawName != null) ? fSymbolTable.AddSymbol(rawName) : XMLSymbols.EMPTY_STRING;
                toFill.uri = (@namespace != null && @namespace.Length > 0) ? fSymbolTable.AddSymbol(@namespace) : null;
            }
        }
    }
}
