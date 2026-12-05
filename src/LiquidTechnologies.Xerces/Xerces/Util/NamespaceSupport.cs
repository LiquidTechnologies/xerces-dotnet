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
// (org/apache/xerces/util/NamespaceSupport.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.NamespaceContextConstants;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// Namespace support for XML document handlers. This class doesn't
    /// perform any error checking and assumes that all strings passed
    /// as arguments to methods are unique symbols. The SymbolTable class
    /// can be used for this purpose.
    /// </summary>
    public class NamespaceSupport : NamespaceContext
    {
        //
        // Data
        //
        /// <summary>
        /// Namespace binding information. This array is composed of a
        /// series of tuples containing the namespace binding information:
        /// &lt;prefix, uri&gt;. The default size can be set to anything
        /// as long as it is a power of 2 greater than 1.
        /// </summary>
        /// <seealso cref="FNamespaceSize"/>
        /// <seealso cref="FContext"/>
        protected internal string[] fNamespace = new string[16 * 2];

        /// <summary>The top of the namespace information array.</summary>
        protected internal int fNamespaceSize;

        // NOTE: The constructor depends on the initial context size
        //       being at least 1. -Ac
        /// <summary>
        /// Context indexes. This array contains indexes into the namespace
        /// information array. The index at the current context is the start
        /// index of declared namespace bindings and runs to the size of the
        /// namespace information array.
        /// </summary>
        /// <seealso cref="FNamespaceSize"/>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal int[] fContext;

        /// <summary>The current context.</summary>
        protected internal int fCurrentContext;

        protected internal string[] fPrefixes = new string[16];

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public NamespaceSupport()
        {
            fContext = new int[8];
        }

        // <init>()
        /// <summary>
        /// Constructs a namespace context object and initializes it with
        /// the prefixes declared in the specified context.
        /// </summary>
        public NamespaceSupport(NamespaceContext context)
        {
            fContext = new int[8];
            PushContext();
            // copy declaration in the context
            Enumeration prefixes = context.AllPrefixes;
            while (prefixes.HasMoreElements()){
                string prefix = (string)prefixes.NextElement();
                string uri = context.GetURI(prefix);
                DeclarePrefix(prefix, uri);
            }
        }

        // <init>(NamespaceContext)
        
        
        //
        // Public methods
        //
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.Reset"/>
        public virtual void Reset()
        {

            // reset namespace and context info
            fNamespaceSize = 0;
            fCurrentContext = 0;
            fContext[fCurrentContext] = fNamespaceSize;

            // bind "xml" prefix to the XML uri
            fNamespace[fNamespaceSize++] = XMLSymbols.PREFIX_XML;
            fNamespace[fNamespaceSize++] = NamespaceContextConstants.XML_URI;
            // bind "xmlns" prefix to the XMLNS uri
            fNamespace[fNamespaceSize++] = XMLSymbols.PREFIX_XMLNS;
            fNamespace[fNamespaceSize++] = NamespaceContextConstants.XMLNS_URI;
            ++fCurrentContext;
        }

        // reset(SymbolTable)
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.PushContext"/>
        public virtual void PushContext()
        {

            // extend the array, if necessary
            if (fCurrentContext + 1 == fContext.Length) {
                int[] contextarray = new int[fContext.Length * 2];
                Array.Copy(fContext, 0, contextarray, 0, fContext.Length);
                fContext = contextarray;
            }

            // push context
            fContext[++fCurrentContext] = fNamespaceSize;
        }

        // pushContext()
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.PopContext"/>
        public virtual void PopContext()
        {
            fNamespaceSize = fContext[fCurrentContext--];
        }

        // popContext()
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.DeclarePrefix"/>
        public virtual bool DeclarePrefix(string prefix, string uri)
        {
            // ignore "xml" and "xmlns" prefixes
            if (prefix == XMLSymbols.PREFIX_XML || prefix == XMLSymbols.PREFIX_XMLNS) {
                return false;
            }

            // see if prefix already exists in current context
            for (int i = fNamespaceSize; i > fContext[fCurrentContext]; i -= 2) {
                if (fNamespace[i - 2] == prefix) {
                    // REVISIT: [Q] Should the new binding override the
                    //          previously declared binding or should it
                    //          it be ignored? -Ac
                    // NOTE:    The SAX2 "NamespaceSupport" helper allows
                    //          re-bindings with the new binding overwriting
                    //          the previous binding. -Ac
                    fNamespace[i - 1] = uri;
                    return true;
                }
            }

            // resize array, if needed
            if (fNamespaceSize == fNamespace.Length) {
                string[] namespacearray = new string[fNamespaceSize * 2];
                Array.Copy(fNamespace, 0, namespacearray, 0, fNamespaceSize);
                fNamespace = namespacearray;
            }

            // bind prefix to uri in current context
            fNamespace[fNamespaceSize++] = prefix;
            fNamespace[fNamespaceSize++] = uri;

            return true;
        }

        // declarePrefix(String,String):boolean
        public virtual bool DeletePrefix(string prefix)
        {
            // ignore "xml" and "xmlns" prefixes
            if (prefix == XMLSymbols.PREFIX_XML || prefix == XMLSymbols.PREFIX_XMLNS) {
                return false;
            }

            bool prefixFound = false;
            string[] nsCopy = new string[fNamespaceSize];
            int nsCopyIdx = 0;
            // search for prefix in current context
            for (int i = 0; i < fNamespaceSize; i += 2) {
                if (fNamespace[i] == prefix) {
                    prefixFound = true;
                }
                else {
                    nsCopy[nsCopyIdx++] = fNamespace[i];
                    nsCopy[nsCopyIdx++] = fNamespace[i + 1];
                }
            }

            if (prefixFound) {
                fNamespaceSize -= 2;
                fNamespace = nsCopy;
                return true;
            }

            return false;
        }

        // deletePrefix(String):boolean
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.URI"/>
        public virtual string GetURI(string prefix)
        {

            // find prefix in current context
            for (int i = fNamespaceSize; i > 0; i -= 2) {
                if (fNamespace[i - 2] == prefix) {
                    return fNamespace[i - 1];
                }
            }

            // prefix not found
            return null;
        }

        // getURI(String):String
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.Prefix"/>
        public virtual string GetPrefix(string uri)
        {

            // find uri in current context
            for (int i = fNamespaceSize; i > 0; i -= 2) {
                if (fNamespace[i - 1] == uri) {
                    if (GetURI(fNamespace[i - 2]) == uri)
                        return fNamespace[i - 2];
                }
            }

            // uri not found
            return null;
        }

        // getPrefix(String):String
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.DeclaredPrefixCount"/>
        public virtual int DeclaredPrefixCount
        {
            get
            {
                return (fNamespaceSize - fContext[fCurrentContext]) / 2;
            }
        }

        // getDeclaredPrefixCount():int
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.GetDeclaredPrefixAt"/>
        public virtual string GetDeclaredPrefixAt(int index)
        {
            return fNamespace[fContext[fCurrentContext] + index * 2];
        }

        // getDeclaredPrefixAt(int):String
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.NamespaceContext.AllPrefixes"/>
        public virtual Enumeration AllPrefixes
        {
            get
            {
                int count = 0;
                if (fPrefixes.Length < (fNamespace.Length/2)) {
                    // resize prefix array
                    string[] prefixes = new string[fNamespaceSize];
                    fPrefixes = prefixes;
                }
                string prefix = null;
                bool unique = true;
                for (int i = 2; i < (fNamespaceSize-2); i += 2) {
                    prefix = fNamespace[i + 2];
                    for (int k=0;k<count;k++){
                        if (fPrefixes[k]==prefix){
                            unique = false;
                            break;
                        }
                    }
                    if (unique){
                        fPrefixes[count++] = prefix;
                    }
                    unique = true;
                }
                return new Prefixes(this, fPrefixes, count);
            }
        }

        /*
        * non-NamespaceContext methods
        */
        /// <summary>
        /// Checks whether a binding or unbinding for
        /// the given prefix exists in the context.
        /// </summary>
        /// <param name="prefix">The prefix to look up.</param>
        /// <returns>true if the given prefix exists in the context</returns>
        public virtual bool ContainsPrefix(string prefix)
        {

            // find prefix in current context
            for (int i = fNamespaceSize; i > 0; i -= 2) {
                if (fNamespace[i - 2] == prefix) {
                    return true;
                }
            }

            // prefix not found
            return false;
        }

        public virtual string[] NamespaceBindingInfo
        {
            get
            {
                return fNamespace;
            }
        }

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class Prefixes : Enumeration
        {
            private readonly NamespaceSupport outer;

            private string[] prefixes;

            private int counter = 0;

            private int size = 0;

            /// <summary>Constructor for Prefixes.</summary>
            public Prefixes(NamespaceSupport outer, string[] prefixes, int size)
            {
                this.outer = outer;
                this.prefixes = prefixes;
                this.size = size;
            }

            /// <seealso cref="Enumeration.HasMoreElements"/>
            public bool HasMoreElements()
            {
                return (counter< size);
            }

            /// <seealso cref="Enumeration.NextElement"/>
            public object NextElement()
            {
                if (counter< size){
                    return outer.fPrefixes[counter++];
                }
                throw new InvalidOperationException("Illegal access to Namespace prefixes enumeration.");
            }

            public override string ToString()
            {
                StringBuilder buf = new StringBuilder();
                for (int i=0;i<size;i++){
                    buf.Append(prefixes[i]);
                    buf.Append(' ');
                }

                return buf.ToString();
            }
        }
    }
}
