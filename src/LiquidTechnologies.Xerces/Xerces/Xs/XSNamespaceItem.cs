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
// (org/apache/xerces/xs/XSNamespaceItem.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// The interface represents the namespace schema information information item.
    /// Each namespace schema information information item corresponds to an XML
    /// Schema with a unique namespace name.
    /// </summary>
    public interface XSNamespaceItem
    {
        /// <summary>[schema namespace]: A namespace name or <c>null</c> if absent.</summary>
        string SchemaNamespace { get; }

        /// <summary>
        /// [schema components]: a list of top-level components, i.e. element
        /// declarations, attribute declarations, etc. Identity-constraint
        /// definitions are also considered top-level.
        /// </summary>
        /// <param name="objectType">
        /// The type of the declaration, i.e.
        ///   <c>ELEMENT_DECLARATION</c>. Note that
        ///   <c>XSTypeDefinition.SIMPLE_TYPE</c> and
        ///   <c>XSTypeDefinition.COMPLEX_TYPE</c> can also be used as the
        ///   <c>objectType</c> to retrieve only complex types or simple
        ///   types, instead of all types.
        /// </param>
        /// <returns>
        /// A list of top-level definition of the specified type in
        ///   <c>objectType</c> or an empty <c>XSNamedMap</c> if no
        ///   such definitions exist.
        /// </returns>
        XSNamedMap GetComponents(short objectType);

        /// <summary>
        /// [annotations]: a set of annotations if it exists, otherwise an empty
        /// <c>XSObjectList</c>.
        /// </summary>
        XSObjectList Annotations { get; }

        /// <summary>Convenience method. Returns a top-level element declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <returns>
        /// A top-level element declaration or <c>null</c> if such a
        ///   declaration does not exist.
        /// </returns>
        XSElementDeclaration GetElementDeclaration(string name);

        /// <summary>Convenience method. Returns a top-level attribute declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <returns>
        /// A top-level attribute declaration or <c>null</c> if such
        ///   a declaration does not exist.
        /// </returns>
        XSAttributeDeclaration GetAttributeDeclaration(string name);

        /// <summary>
        /// Convenience method. Returns a top-level simple or complex type
        /// definition.
        /// </summary>
        /// <param name="name">The name of the definition.</param>
        /// <returns>
        /// An <c>XSTypeDefinition</c> or <c>null</c> if such
        ///   a definition does not exist.
        /// </returns>
        XSTypeDefinition GetTypeDefinition(string name);

        /// <summary>Convenience method. Returns a top-level attribute group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <returns>
        /// A top-level attribute group definition or <c>null</c> if
        ///   such a definition does not exist.
        /// </returns>
        XSAttributeGroupDefinition GetAttributeGroup(string name);

        /// <summary>Convenience method. Returns a top-level model group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <returns>
        /// A top-level model group definition definition or
        ///   <c>null</c> if such a definition does not exist.
        /// </returns>
        XSModelGroupDefinition GetModelGroupDefinition(string name);

        /// <summary>Convenience method. Returns a top-level notation declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <returns>
        /// A top-level notation declaration or <c>null</c> if such
        ///   a declaration does not exist.
        /// </returns>
        XSNotationDeclaration GetNotationDeclaration(string name);

        /// <summary>Convenience method. Returns an identity-constraint definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <returns>
        /// An identity-constraint definition or <c>null</c> if such
        ///   a declaration does not exist.
        /// </returns>
        XSIDCDefinition GetIDCDefinition(string name);

        /// <summary>
        /// [document location] - a list of location URIs for the documents that
        /// contributed to the <c>XSModel</c>.
        /// </summary>
        StringList DocumentLocations { get; }
    }
}
