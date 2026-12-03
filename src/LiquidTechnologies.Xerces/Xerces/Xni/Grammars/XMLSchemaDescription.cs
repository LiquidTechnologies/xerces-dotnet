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
// (org/apache/xerces/xni/grammars/XMLSchemaDescription.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Xni.Grammars.XMLGrammarDescriptionConstants;

namespace LiquidTechnologies.Xerces.Xni.Grammars
{
    /// <summary>All information specific to XML Schema grammars.</summary>
    public interface XMLSchemaDescription : XMLGrammarDescription
    {
        /// <summary>
        /// Get the context. The returned value is one of the pre-defined
        /// CONTEXT_xxx constants.
        /// </summary>
        /// <returns>the value indicating the context</returns>
        short ContextType { get; }

        /// <summary>
        /// If the context is "include" or "redefine", then return the target
        /// namespace of the enclosing schema document; otherwise, the expected
        /// target namespace of this document.
        /// </summary>
        /// <returns>the expected/enclosing target namespace</returns>
        string TargetNamespace { get; }

        /// <summary>
        /// For import and references from the instance document, it's possible to
        /// have multiple hints for one namespace. So this method returns an array,
        /// which contains all location hints.
        /// </summary>
        /// <returns>
        /// an array of all location hints associated to the expected
        ///          target namespace
        /// </returns>
        string[] LocationHints { get; }

        /// <summary>
        /// If a call is triggered by an element/attribute/xsi:type in the instance,
        /// this call returns the name of such triggering component: the name of
        /// the element/attribute, or the value of the xsi:type.
        /// </summary>
        /// <returns>the name of the triggering component</returns>
        QName TriggeringComponent { get; }

        /// <summary>
        /// If a call is triggered by an attribute or xsi:type, then this method
        /// returns the enclosing element of such element.
        /// </summary>
        /// <returns>the name of the enclosing element</returns>
        QName EnclosingElementName { get; }

        /// <summary>
        /// If a call is triggered by an element/attribute/xsi:type in the instance,
        /// this call returns all attributes of such an element (or enclosing element).
        /// </summary>
        /// <returns>all attributes of the triggering/enclosing element</returns>
        XMLAttributes Attributes { get; }
    }

    /// <summary>Constants of <see cref="XMLSchemaDescription"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XMLSchemaDescriptionConstants
    {
        // used to indicate what triggered the call
        /// <summary>
        /// Indicate that the current schema document is &lt;include&gt;d by another
        /// schema document.
        /// </summary>
        public const short CONTEXT_INCLUDE = 0;

        /// <summary>
        /// Indicate that the current schema document is &lt;redefine&gt;d by another
        /// schema document.
        /// </summary>
        public const short CONTEXT_REDEFINE = 1;

        /// <summary>
        /// Indicate that the current schema document is &lt;import&gt;ed by another
        /// schema document.
        /// </summary>
        public const short CONTEXT_IMPORT = 2;

        /// <summary>Indicate that the current schema document is being preparsed.</summary>
        public const short CONTEXT_PREPARSE = 3;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered
        /// by xsi:schemaLocation/noNamespaceSchemaLocation attribute(s) in the
        /// instance document. This value is only used if we don't defer the loading
        /// of schema documents.
        /// </summary>
        public const short CONTEXT_INSTANCE = 4;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered by
        /// the occurrence of an element whose namespace is the target namespace
        /// of this schema document. This value is only used if we do defer the
        /// loading of schema documents until a component from that namespace is
        /// referenced from the instance.
        /// </summary>
        public const short CONTEXT_ELEMENT = 5;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered by
        /// the occurrence of an attribute whose namespace is the target namespace
        /// of this schema document. This value is only used if we do defer the
        /// loading of schema documents until a component from that namespace is
        /// referenced from the instance.
        /// </summary>
        public const short CONTEXT_ATTRIBUTE = 6;

        /// <summary>
        /// Indicate that the parse of the current schema document is triggered by
        /// the occurrence of an "xsi:type" attribute, whose value (a QName) has
        /// the target namespace of this schema document as its namespace.
        /// This value is only used if we do defer the loading of schema documents
        /// until a component from that namespace is referenced from the instance.
        /// </summary>
        public const short CONTEXT_XSITYPE = 7;
    }
}
