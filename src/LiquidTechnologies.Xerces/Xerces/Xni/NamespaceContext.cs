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
// (org/apache/xerces/xni/NamespaceContext.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// Represents an interface to query namespace information.
    ///
    /// The prefix and namespace must be identical references for equal strings, thus
    /// each string should be internalized (@see String.intern())
    /// or added to the <c>SymbolTable</c>
    /// </summary>
    public interface NamespaceContext
    {
        //
        // NamespaceContext methods
        //
        /// <summary>
        /// Start a new Namespace context.
        ///
        /// A new context should be pushed at the beginning
        /// of each XML element: the new context will automatically inherit
        /// the declarations of its parent context, but it will also keep
        /// track of which declarations were made within this context.
        ///
        /// </summary>
        /// <seealso cref="PopContext"/>
        void PushContext();

        /// <summary>
        /// Revert to the previous Namespace context.
        ///
        /// The context should be popped at the end of each
        /// XML element.  After popping the context, all Namespace prefix
        /// mappings that were previously in force are restored.
        ///
        ///
        /// Users must not attempt to declare additional Namespace
        /// prefixes after popping a context, unless you push another
        /// context first.
        ///
        /// </summary>
        /// <seealso cref="PushContext"/>
        void PopContext();

        /// <summary>
        /// Declare a Namespace prefix.
        ///
        /// This method declares a prefix in the current Namespace
        /// context; the prefix will remain in force until this context
        /// is popped, unless it is shadowed in a descendant context.
        ///
        ///
        /// Note that to declare a default Namespace, use the empty string.
        /// The prefixes "xml" and "xmlns" can't be rebound.
        ///
        ///
        /// Note that you must <em>not</em> declare a prefix after
        /// you've pushed and popped another Namespace.
        ///
        /// </summary>
        /// <param name="prefix">
        /// The prefix to declare, or null for the empty
        ///        string.
        /// </param>
        /// <param name="uri">The Namespace URI to associate with the prefix.</param>
        /// <returns>true if the prefix was legal, false otherwise</returns>
        /// <seealso cref="URI"/>
        /// <seealso cref="GetDeclaredPrefixAt"/>
        bool DeclarePrefix(string prefix, string uri);

        /// <summary>Delete a namespace binding, corresponding to a namespace prefix.</summary>
        /// <param name="prefix">
        /// The prefix corresponding to which, namespace binding
        ///        is to be deleted.
        /// </param>
        /// <returns>
        /// true if namespace binding is successfully deleted, false
        ///         otherwise.
        /// </returns>
        bool DeletePrefix(string prefix);

        /// <summary>
        /// Look up a prefix and get the currently-mapped Namespace URI.
        ///
        /// This method looks up the prefix in the current context. If no mapping
        /// is found, this methods will continue lookup in the parent context(s).
        /// Use the empty string ("") for the default Namespace.
        ///
        /// </summary>
        /// <param name="prefix">The prefix to look up.</param>
        /// <returns>
        /// The associated Namespace URI, or null if the prefix
        ///         is undeclared in this context.
        /// </returns>
        string GetURI(string prefix);

        /// <summary>
        /// Look up a namespace URI and get one of the mapped prefix.
        ///
        /// This method looks up the namespace URI in the current context.
        /// If more than one prefix is currently mapped to the same URI,
        /// this method will make an arbitrary selection
        /// If no mapping is found, this methods will continue lookup in the
        /// parent context(s).
        ///
        /// </summary>
        /// <param name="uri">The namespace URI to look up.</param>
        /// <returns>
        /// One of the associated prefixes, or null if the uri
        ///         does not map to any prefix.
        /// </returns>
        /// <seealso cref="Prefix"/>
        string GetPrefix(string uri);

        /// <summary>
        /// Return a count of locally declared prefixes, including
        /// the default prefix if bound.
        /// </summary>
        /// <returns>a count of locally declared prefixes</returns>
        int DeclaredPrefixCount { get; }

        /// <summary>Returns the prefix at the specified index in the current context.</summary>
        /// <param name="index">the location of the declared prefix in the current context</param>
        /// <returns>the prefix at the specified index in the current context</returns>
        string GetDeclaredPrefixAt(int index);

        /// <summary>
        /// Return an enumeration of all prefixes whose declarations are active
        /// in the current context. This includes declarations from parent contexts
        /// that have not been overridden.
        /// </summary>
        /// <returns>
        /// an <see cref="Enumeration"/> of all prefixes whose declarations are active
        /// in the current context
        /// </returns>
        Enumeration AllPrefixes { get; }

        /// <summary>
        /// Reset this Namespace support object for reuse.
        ///
        /// It is necessary to invoke this method before reusing the
        /// Namespace support object for a new session.
        ///
        /// Note that implementations of this method need to ensure that
        /// the declaration of the prefixes "xmlns" and "xml" are available.
        /// </summary>
        void Reset();
    }

    /// <summary>Constants of <see cref="NamespaceContext"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class NamespaceContextConstants
    {
        //
        // Constants
        //
        /// <summary>
        /// The XML Namespace ("http://www.w3.org/XML/1998/namespace"). This is
        /// the Namespace URI that is automatically mapped to the "xml" prefix.
        /// </summary>
        public static readonly string XML_URI = "http://www.w3.org/XML/1998/namespace";

        /// <summary>
        /// XML Information Set REC
        /// all namespace attributes (including those named xmlns,
        /// whose [prefix] property has no value) have a namespace URI of http://www.w3.org/2000/xmlns/
        /// </summary>
        public static readonly string XMLNS_URI = "http://www.w3.org/2000/xmlns/";
    }
}
