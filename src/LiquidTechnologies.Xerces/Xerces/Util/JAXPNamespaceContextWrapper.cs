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
// (org/apache/xerces/util/JAXPNamespaceContextWrapper.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.NamespaceContextConstants;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>A read-only XNI wrapper around a JAXP NamespaceContext.</summary>
    public sealed class JAXPNamespaceContextWrapper : NamespaceContext
    {
        private LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.NamespaceContext fNamespaceContext;

        private SymbolTable fSymbolTable;

        // PORT: Java declares List<String> but the setter takes a raw List.
        private IList fPrefixes;

        private readonly List<string> fAllPrefixes = new();

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fContext;

        private int fCurrentContext;

        public JAXPNamespaceContextWrapper(SymbolTable symbolTable)
        {
            fContext = new int[8];
            SymbolTable = symbolTable;
        }

        public LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.NamespaceContext NamespaceContext
        {
            get
            {
                return fNamespaceContext;
            }
            set
            {
                fNamespaceContext = value;
            }
        }

        public SymbolTable SymbolTable
        {
            get
            {
                return fSymbolTable;
            }
            set
            {
                fSymbolTable = value;
            }
        }

        /// <summary>Get a list of declared prefixes as strings.</summary>
        /// <returns>a list of declared prefixes as strings</returns>
        public IList DeclaredPrefixes
        {
            get
            {
                return fPrefixes;
            }
            // <summary>Set the declared prefixes as a list of strings.</summary>
            // <param name="prefixes">a list of prefixes as strings</param>
            set
            {
                fPrefixes = value;
            }
        }

        /*
        * NamespaceContext methods
        */
        public string GetURI(string prefix)
        {
            if (fNamespaceContext != null) {
                string uri = fNamespaceContext.GetNamespaceURI(prefix);
                if (uri != null && !XMLConstants.NULL_NS_URI.Equals(uri, StringComparison.Ordinal)) {
                    return (fSymbolTable != null) ? fSymbolTable.AddSymbol(uri) : uri.Intern();
                }
            }
            return null;
        }

        public string GetPrefix(string uri)
        {
            if (fNamespaceContext != null) {
                if (uri == null) {
                    uri = XMLConstants.NULL_NS_URI;
                }
                string prefix = fNamespaceContext.GetPrefix(uri);
                if (prefix == null) {
                    prefix = XMLConstants.DEFAULT_NS_PREFIX;
                }
                return (fSymbolTable != null) ? fSymbolTable.AddSymbol(prefix) : prefix.Intern();
            }
            return null;
        }

        /// <summary>Get all the prefix values as an enumeration of strings.</summary>
        /// <returns>an enumeration of string values of all the prefixes</returns>
        public Enumeration AllPrefixes
        {
            get
            {
                // There may be duplicate prefixes in the list so we
                // first transfer them to a set to ensure uniqueness.
                return new SortedSet<string>(fAllPrefixes, StringComparer.Ordinal).ToEnumeration();
            }
        }

        public void PushContext()
        {
            // extend the array, if necessary
            if (fCurrentContext + 1 == fContext.Length) {
                int[] contextarray = new int[fContext.Length * 2];
                Array.Copy(fContext, 0, contextarray, 0, fContext.Length);
                fContext = contextarray;
            }
            // push context
            fContext[++fCurrentContext] = fAllPrefixes.Count;
            if (fPrefixes != null) {
                foreach (string prefix in fPrefixes) {
                    fAllPrefixes.Add(prefix);
                }
            }
        }

        public void PopContext()
        {
            fAllPrefixes.SetSize(fContext[fCurrentContext--]);
        }

        public bool DeclarePrefix(string prefix, string uri)
        {
            return true;
        }

        public bool DeletePrefix(string prefix)
        {
            return true;
        }

        public int DeclaredPrefixCount
        {
            get
            {
                return (fPrefixes != null) ? fPrefixes.Count : 0;
            }
        }

        public string GetDeclaredPrefixAt(int index)
        {
            return (string) fPrefixes[index];
        }

        public void Reset()
        {
            fCurrentContext = 0;
            fContext[fCurrentContext] = 0;
            fAllPrefixes.Clear();
        }
    }
}
