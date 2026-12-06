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
// (org/apache/xerces/xinclude/MultipleScopeNamespaceSupport.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.NamespaceContextConstants;

namespace LiquidTechnologies.Xerces.Xinclude
{
    /// <summary>
    /// This implementation of NamespaceContext has the ability to maintain multiple
    /// scopes of namespace/prefix bindings.  This is useful in situations when it is
    /// not always appropriate for elements to inherit the namespace bindings of their
    /// ancestors (such as included elements in XInclude).
    ///
    /// When searching for a URI to match a prefix, or a prefix to match a URI, it is
    /// searched for in the current context, then the ancestors of the current context,
    /// up to the beginning of the current scope.  Other scopes are not searched.
    /// </summary>
    public class MultipleScopeNamespaceSupport : NamespaceSupport
    {
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal int[] fScope;

        protected internal int fCurrentScope;

        public MultipleScopeNamespaceSupport() : base()
        {
            fScope = new int[8];

            fCurrentScope = 0;
            fScope[0] = 0;
        }

        /// <param name="context"></param>
        public MultipleScopeNamespaceSupport(NamespaceContext context) : base(context)
        {
            fScope = new int[8];

            fCurrentScope = 0;
            fScope[0] = 0;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.NamespaceContext#getAllPrefixes()
        */
        public override Enumeration AllPrefixes
        {
            get
            {
                int count = 0;
                if (fPrefixes.Length < (fNamespace.Length / 2)) {
                    // resize prefix array
                    string[] prefixes = new string[fNamespaceSize];
                    fPrefixes = prefixes;
                }
                string prefix = null;
                bool unique = true;
                for (int i = fContext[fScope[fCurrentScope]];
                    i <= (fNamespaceSize - 2);
                    i += 2) {
                    prefix = fNamespace[i];
                    for (int k = 0; k < count; k++) {
                        if (fPrefixes[k] == prefix) {
                            unique = false;
                            break;
                        }
                    }
                    if (unique) {
                        fPrefixes[count++] = prefix;
                    }
                    unique = true;
                }
                return new Prefixes(this, fPrefixes, count);
            }
        }

        public virtual int GetScopeForContext(int context)
        {
            int scope = fCurrentScope;
            while (context < fScope[scope]) {
                scope--;
            }
            return scope;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.NamespaceContext#getPrefix(java.lang.String)
        */
        public override string GetPrefix(string uri)
        {
            return GetPrefix(uri, fNamespaceSize, fContext[fScope[fCurrentScope]]);
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xni.NamespaceContext#getURI(java.lang.String)
        */
        public override string GetURI(string prefix)
        {
            return GetURI(prefix, fNamespaceSize, fContext[fScope[fCurrentScope]]);
        }

        public virtual string GetPrefix(string uri, int context)
        {
            return GetPrefix(uri, fContext[context+1], fContext[fScope[GetScopeForContext(context)]]);
        }

        public virtual string GetURI(string prefix, int context)
        {
            return GetURI(prefix, fContext[context+1], fContext[fScope[GetScopeForContext(context)]]);
        }

        public virtual string GetPrefix(string uri, int start, int end)
        {
            // this saves us from having a copy of each of these in fNamespace for each scope
            if (uri == NamespaceContextConstants.XML_URI) {
                return XMLSymbols.PREFIX_XML;
            }
            if (uri == NamespaceContextConstants.XMLNS_URI) {
                return XMLSymbols.PREFIX_XMLNS;
            }

            // find uri in current context
            for (int i = start; i > end; i -= 2) {
                if (fNamespace[i - 1] == uri) {
                    if (GetURI(fNamespace[i - 2]) == uri)
                        return fNamespace[i - 2];
                }
            }

            // uri not found
            return null;
        }

        public virtual string GetURI(string prefix, int start, int end)
        {
            // this saves us from having a copy of each of these in fNamespace for each scope
            if (prefix == XMLSymbols.PREFIX_XML) {
                return NamespaceContextConstants.XML_URI;
            }
            if (prefix == XMLSymbols.PREFIX_XMLNS) {
                return NamespaceContextConstants.XMLNS_URI;
            }

            // find prefix in current context
            for (int i = start; i > end; i -= 2) {
                if (fNamespace[i - 2] == prefix) {
                    return fNamespace[i - 1];
                }
            }

            // prefix not found
            return null;
        }

        /// <summary>
        /// Only resets the current scope -- all namespaces defined in lower scopes
        /// remain valid after a call to reset.
        /// </summary>
        public override void Reset()
        {
            fCurrentContext = fScope[fCurrentScope];
            fNamespaceSize = fContext[fCurrentContext];
        }

        /// <summary>
        /// Begins a new scope.  None of the previous namespace bindings will be used,
        /// until the new scope is popped with popScope()
        /// </summary>
        public virtual void PushScope()
        {
            if (fCurrentScope + 1 == fScope.Length) {
                int[] contextarray = new int[fScope.Length * 2];
                Array.Copy(fScope, 0, contextarray, 0, fScope.Length);
                fScope = contextarray;
            }
            PushContext();
            fScope[++fCurrentScope] = fCurrentContext;
        }

        /// <summary>
        /// Pops the current scope.  The namespace bindings from the new current scope
        /// are then used for searching for namespaces and prefixes.
        /// </summary>
        public virtual void PopScope()
        {
            fCurrentContext = fScope[fCurrentScope--];
            PopContext();
        }
    }
}
