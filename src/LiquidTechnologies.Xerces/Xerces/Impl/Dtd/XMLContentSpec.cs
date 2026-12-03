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
// (org/apache/xerces/impl/dtd/XMLContentSpec.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// ContentSpec really exists to aid the parser classes in implementing
    /// access to the grammar.
    ///
    /// This class is used by the DTD scanner and the validator classes,
    /// allowing them to be used separately or together.  This "struct"
    /// class is used to build content models for validation, where it
    /// is more efficient to fetch all of the information for each of
    /// these content model "fragments" than to fetch each field one at
    /// a time.  Since configurations are allowed to have validators
    /// without a DTD scanner (i.e. a schema validator) and a DTD scanner
    /// without a validator (non-validating processor), this class can be
    /// used by each without requiring the presence of the other.
    ///
    /// When processing element declarations, the DTD scanner will build
    /// up a representation of the content model using the node types that
    /// are defined here.  Since a non-validating processor only needs to
    /// remember the type of content model declared (i.e. ANY, EMPTY, MIXED,
    /// or CHILDREN), it is free to discard the specific details of the
    /// MIXED and CHILDREN content models described using this class.
    ///
    /// In the typical case of a validating processor reading the grammar
    /// of the document from a DTD, the information about the content model
    /// declared will be preserved and later "compiled" into an efficient
    /// form for use during element validation.  Each content spec node
    /// that is saved is assigned a unique index that is used as a handle
    /// for the "value" or "otherValue" fields of other content spec nodes.
    /// A leaf node has a "value" that is either an index in the string
    /// pool of the element type of that leaf, or a value of -1 to indicate
    /// the special "#PCDATA" leaf type used in a mixed content model.
    ///
    /// For a mixed content model, the content spec will be made up of
    /// leaf and choice content spec nodes, with an optional "zero or more"
    /// node.  For example, the mixed content declaration "(#PCDATA)" would
    /// contain a single leaf node with a node value of -1.  A mixed content
    /// declaration of "(#PCDATA|foo)*" would have a content spec consisting
    /// of two leaf nodes, for the "#PCDATA" and "foo" choices, a choice node
    /// with the "value" set to the index of the "#PCDATA" leaf node and the
    /// "otherValue" set to the index of the "foo" leaf node, and a "zero or
    /// more" node with the "value" set to the index of the choice node.  If
    /// the content model has more choices, for example "(#PCDATA|a|b)*", then
    /// there will be more corresponding choice and leaf nodes, the choice
    /// nodes will be chained together through the "value" field with each
    /// leaf node referenced by the "otherValue" field.
    ///
    /// For element content models, there are sequence nodes and also "zero or
    /// one" and "one or more" nodes.  The leaf nodes would always have a valid
    /// string pool index, as the "#PCDATA" leaf is not used in the declarations
    /// for element content models.
    /// </summary>
    public class XMLContentSpec
    {
        //
        // Constants
        //
        /// <summary>
        /// Name or #PCDATA. Leaf nodes that represent parsed character
        /// data (#PCDATA) have values of -1.
        /// </summary>
        public const short CONTENTSPECNODE_LEAF = 0;

        /// <summary>Represents a zero or one occurence count, '?'.</summary>
        public const short CONTENTSPECNODE_ZERO_OR_ONE = 1;

        /// <summary>Represents a zero or more occurence count, '*'.</summary>
        public const short CONTENTSPECNODE_ZERO_OR_MORE = 2;

        /// <summary>Represents a one or more occurence count, '+'.</summary>
        public const short CONTENTSPECNODE_ONE_OR_MORE = 3;

        /// <summary>Represents choice, '|'.</summary>
        public const short CONTENTSPECNODE_CHOICE = 4;

        /// <summary>Represents sequence, ','.</summary>
        public const short CONTENTSPECNODE_SEQ = 5;

        /// <summary>
        /// Represents any namespace specified namespace. When the element
        /// found in the document must belong to a specific namespace,
        /// <c>otherValue</c> will contain the name of the namespace.
        /// If <c>otherValue</c> is <c>-1</c> then the element
        /// can be from any namespace.
        ///
        /// Lists of valid namespaces are created from choice content spec
        /// nodes that have any content spec nodes as children.
        /// </summary>
        public const short CONTENTSPECNODE_ANY = 6;

        /// <summary>
        /// Represents any other namespace (XML Schema: ##other).
        ///
        /// When the content spec node type is set to CONTENTSPECNODE_ANY_OTHER,
        /// <c>value</c> will contain the namespace that <em>cannot</em>
        /// occur.
        /// </summary>
        public const short CONTENTSPECNODE_ANY_OTHER = 7;

        /// <summary>Represents any local element (XML Schema: ##local).</summary>
        public const short CONTENTSPECNODE_ANY_LOCAL = 8;

        /// <summary>prcessContent is 'lax' *</summary>
        public const short CONTENTSPECNODE_ANY_LAX = 22;

        public const short CONTENTSPECNODE_ANY_OTHER_LAX = 23;

        public const short CONTENTSPECNODE_ANY_LOCAL_LAX = 24;

        /// <summary>processContent is 'skip' *</summary>
        public const short CONTENTSPECNODE_ANY_SKIP = 38;

        public const short CONTENTSPECNODE_ANY_OTHER_SKIP = 39;

        public const short CONTENTSPECNODE_ANY_LOCAL_SKIP = 40;

        //
        // Data
        //
        /// <summary>The content spec node type.</summary>
        /// <seealso cref="CONTENTSPECNODE_LEAF"/>
        /// <seealso cref="CONTENTSPECNODE_ZERO_OR_ONE"/>
        /// <seealso cref="CONTENTSPECNODE_ZERO_OR_MORE"/>
        /// <seealso cref="CONTENTSPECNODE_ONE_OR_MORE"/>
        /// <seealso cref="CONTENTSPECNODE_CHOICE"/>
        /// <seealso cref="CONTENTSPECNODE_SEQ"/>
        public short type;

        /// <summary>
        /// The "left hand" value object of the content spec node.
        /// leaf name.localpart, single child for unary ops, left child for binary ops.
        /// </summary>
        public object value;

        /// <summary>
        /// The "right hand" value of the content spec node.
        ///  leaf name.uri, right child for binary ops
        /// </summary>
        public object otherValue;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLContentSpec()
        {
            Clear();
        }

        /// <summary>Constructs a content spec with the specified values.</summary>
        public XMLContentSpec(short type, object value, object otherValue)
        {
            SetValues(type, value, otherValue);
        }

        /// <summary>Constructs a content spec from the values in the specified content spec.</summary>
        public XMLContentSpec(XMLContentSpec contentSpec)
        {
            SetValues(contentSpec);
        }

        /// <summary>
        /// Constructs a content spec from the values specified by the given
        /// content spec provider and identifier.
        /// </summary>
        public XMLContentSpec(XMLContentSpec.Provider provider, int contentSpecIndex)
        {
            SetValues(provider, contentSpecIndex);
        }

        //
        // Public methods
        //
        /// <summary>Clears the values.</summary>
        public virtual void Clear()
        {
            type = -1;
            value = null;
            otherValue = null;
        }

        /// <summary>Sets the values.</summary>
        public virtual void SetValues(short type, object value, object otherValue)
        {
            this.type = type;
            this.value = value;
            this.otherValue = otherValue;
        }

        /// <summary>Sets the values of the specified content spec.</summary>
        public virtual void SetValues(XMLContentSpec contentSpec)
        {
            type = contentSpec.type;
            value = contentSpec.value;
            otherValue = contentSpec.otherValue;
        }

        /// <summary>
        /// Sets the values from the values specified by the given content spec
        /// provider and identifier. If the specified content spec cannot be
        /// provided, the values of this content spec are cleared.
        /// </summary>
        public virtual void SetValues(XMLContentSpec.Provider provider, int contentSpecIndex)
        {
            if (!provider.GetContentSpec(contentSpecIndex, this)) {
                Clear();
            }
        }

        //
        // Object methods
        //
        /// <summary>Returns a hash code for this node.</summary>
        public override int GetHashCode()
        {
            return type << 16 |
                   value.JavaHashCode() << 8 |
                   otherValue.JavaHashCode();
        }

        /// <summary>Returns true if the two objects are equal.</summary>
        public override bool Equals(object @object)
        {
            if (@object != null && @object is XMLContentSpec) {
                XMLContentSpec contentSpec = (XMLContentSpec)@object;
                return type == contentSpec.type &&
                       value == contentSpec.value &&
                       otherValue == contentSpec.otherValue;
            }
            return false;
        }

        //
        // Interfaces
        //
        /// <summary>
        /// Provides a means for walking the structure built out of
        /// content spec "nodes". The user of this provider interface is
        /// responsible for knowing what the content spec node values
        /// "mean". If those values refer to content spec identifiers,
        /// then the user can call back into the provider to get the
        /// next content spec node in the structure.
        /// </summary>
        public interface Provider
        {
            //
            // XMLContentSpec.Provider methods
            //
            /// <summary>
            /// Fills in the provided content spec structure with content spec
            /// information for a unique identifier.
            /// </summary>
            /// <param name="contentSpecIndex">
            /// The content spec identifier. All content
            ///                         spec "nodes" have a unique identifier.
            /// </param>
            /// <param name="contentSpec">
            /// The content spec struct to fill in with
            ///                         the information.
            /// </param>
            /// <returns>Returns true if the contentSpecIndex was found.</returns>
            bool GetContentSpec(int contentSpecIndex, XMLContentSpec contentSpec);
        }

        // interface Provider
    }
}
