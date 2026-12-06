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
// (org/apache/xerces/xs/XSModel.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents an XML Schema.</summary>
    public interface XSModel
    {
        /// <summary>
        /// Convenience method. Returns a list of all namespaces that belong to
        /// this schema. The value <c>null</c> is not a valid namespace
        /// name, but if there are components that do not have a target namespace
        /// , <c>null</c> is included in this list.
        /// </summary>
        StringList Namespaces { get; }

        /// <summary>
        /// A set of namespace schema information information items (of type
        /// <c>XSNamespaceItem</c>), one for each namespace name which
        /// appears as the target namespace of any schema component in the schema
        /// used for that assessment, and one for absent if any schema component
        /// in the schema had no target namespace. For more information see
        /// schema information.
        /// </summary>
        XSNamespaceItemList NamespaceItems { get; }

        /// <summary>
        /// Returns a list of top-level components, i.e. element declarations,
        /// attribute declarations, etc. Identity-constraint definitions are also
        /// considered top-level.
        /// </summary>
        /// <param name="objectType">
        /// the type of the declaration, i.e.
        ///   <c>ELEMENT_DECLARATION</c>. Note that
        ///   <c>XSTypeDefinition.SIMPLE_TYPE</c> and
        ///   <c>XSTypeDefinition.COMPLEX_TYPE</c> can also be used as the
        ///   <c>objectType</c> to retrieve only complex types or simple
        ///   types, instead of all types
        /// </param>
        /// <returns>
        /// a list of top-level definitions of the specified type in
        ///   <c>objectType</c> or an empty <c>XSNamedMap</c> if no
        ///   such definitions exist
        /// </returns>
        XSNamedMap GetComponents(short objectType);

        /// <summary>
        /// Convenience method. Returns a list of top-level component declarations
        /// that are defined within the specified namespace, i.e. element
        /// declarations, attribute declarations, etc. Identity-constraint
        /// definitions are also considered top-level.
        /// </summary>
        /// <param name="objectType">the type of the declaration, i.e. <c>ELEMENT_DECLARATION</c></param>
        /// <param name="namespace">
        /// the namespace to which the declaration belongs or
        ///   <c>null</c> (for components with no target namespace)
        /// </param>
        /// <returns>
        /// a collection of top-level definitions of the specified type in
        ///   <c>objectType</c> and defined in the specified
        ///   <c>namespace</c> or an empty <c>XSNamedMap</c>
        /// </returns>
        XSNamedMap GetComponentsByNamespace(short objectType, string @namespace);

        /// <summary>
        /// [annotations]: a set of annotations if it exists, otherwise an empty
        /// <c>XSObjectList</c>.
        /// </summary>
        XSObjectList Annotations { get; }

        /// <summary>Convenience method. Returns a top-level element declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <param name="namespace">
        /// the namespace of the declaration, otherwise
        ///   <c>null</c>
        /// </param>
        /// <returns>
        /// a top-level element declaration or <c>null</c> if such a
        ///   declaration does not exist
        /// </returns>
        XSElementDeclaration GetElementDeclaration(string name, string @namespace);

        /// <summary>Convenience method. Returns a top-level attribute declaration.</summary>
        /// <param name="name">the name of the declaration</param>
        /// <param name="namespace">the namespace of the declaration, otherwise <c>null</c></param>
        /// <returns>
        /// a top-level attribute declaration or <c>null</c> if such
        ///   a declaration does not exist
        /// </returns>
        XSAttributeDeclaration GetAttributeDeclaration(string name, string @namespace);

        /// <summary>Convenience method. Returns a top-level simple or complex type definition.</summary>
        /// <param name="name">the name of the definition</param>
        /// <param name="namespace">the namespace of the declaration, otherwise <c>null</c></param>
        /// <returns>
        /// an <c>XSTypeDefinition</c> or <c>null</c> if such
        ///   a definition does not exist
        /// </returns>
        XSTypeDefinition GetTypeDefinition(string name, string @namespace);

        /// <summary>Convenience method. Returns a top-level attribute group definition.</summary>
        /// <param name="name">the name of the definition</param>
        /// <param name="namespace">the namespace of the definition, otherwise <c>null</c></param>
        /// <returns>
        /// a top-level attribute group definition or <c>null</c> if
        ///   such a definition does not exist
        /// </returns>
        XSAttributeGroupDefinition GetAttributeGroup(string name, string @namespace);

        /// <summary>Convenience method. Returns a top-level model group definition.</summary>
        /// <param name="name">the name of the definition</param>
        /// <param name="namespace">the namespace of the definition, otherwise <c>null</c></param>
        /// <returns>
        /// a top-level model group definition or <c>null</c> if
        ///   such a definition does not exist
        /// </returns>
        XSModelGroupDefinition GetModelGroupDefinition(string name, string @namespace);

        /// <summary>Convenience method. Returns a top-level notation declaration.</summary>
        /// <param name="name">the name of the declaration</param>
        /// <param name="namespace">the namespace of the declaration, otherwise <c>null</c></param>
        /// <returns>
        /// a top-level notation declaration or <c>null</c> if such
        ///   a declaration does not exist
        /// </returns>
        XSNotationDeclaration GetNotationDeclaration(string name, string @namespace);

        /// <summary>Convenience method. Returns an identity-constraint definition.</summary>
        /// <param name="name">the name of the definition</param>
        /// <param name="namespace">the namespace of the definition, otherwise <c>null</c></param>
        /// <returns>
        /// an identity-constraint definition or <c>null</c> if such
        ///   a declaration does not exist
        /// </returns>
        XSIDCDefinition GetIDCDefinition(string name, string @namespace);

        /// <summary>
        /// Convenience method. Returns a list containing the members of the
        /// substitution group for the given <c>XSElementDeclaration</c>
        /// or an empty <c>XSObjectList</c> if the substitution group
        /// contains no members.
        /// </summary>
        /// <param name="head">the substitution group head</param>
        /// <returns>
        /// a list containing the members of the substitution group
        ///  for the given <c>XSElementDeclaration</c> or an empty
        ///  <c>XSObjectList</c> if the substitution group contains
        ///  no members
        /// </returns>
        XSObjectList GetSubstitutionGroup(XSElementDeclaration head);
    }
}
