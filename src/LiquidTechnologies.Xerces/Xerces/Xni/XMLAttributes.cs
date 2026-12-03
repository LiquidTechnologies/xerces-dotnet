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
// (org/apache/xerces/xni/XMLAttributes.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// The XMLAttributes interface defines a collection of attributes for
    /// an element. In the parser, the document source would scan the entire
    /// start element and collect the attributes. The attributes are
    /// communicated to the document handler in the startElement method.
    ///
    /// The attributes are read-write so that subsequent stages in the document
    /// pipeline can modify the values or change the attributes that are
    /// propagated to the next stage.
    /// </summary>
    /// <seealso cref="XMLDocumentHandler.StartElement"/>
    public interface XMLAttributes
    {
        //
        // XMLAttributes methods
        //
        /// <summary>
        /// Adds an attribute. The attribute's non-normalized value of the
        /// attribute will have the same value as the attribute value until
        /// set using the <c>setNonNormalizedValue</c> method. Also,
        /// the added attribute will be marked as specified in the XML instance
        /// document unless set otherwise using the <c>setSpecified</c>
        /// method.
        ///
        /// <strong>Note:</strong> If an attribute of the same name already
        /// exists, the old values for the attribute are replaced by the new
        /// values.
        /// </summary>
        /// <param name="attrName">The attribute name.</param>
        /// <param name="attrType">
        /// The attribute type. The type name is determined by
        ///                  the type specified for this attribute in the DTD.
        ///                  For example: "CDATA", "ID", "NMTOKEN", etc. However,
        ///                  attributes of type enumeration will have the type
        ///                  value specified as the pipe ('|') separated list of
        ///                  the enumeration values prefixed by an open
        ///                  parenthesis and suffixed by a close parenthesis.
        ///                  For example: "(true|false)".
        /// </param>
        /// <param name="attrValue">The attribute value.</param>
        /// <returns>Returns the attribute index.</returns>
        /// <seealso cref="SetNonNormalizedValue"/>
        /// <seealso cref="SetSpecified"/>
        int AddAttribute(QName attrName, string attrType, string attrValue);

        /// <summary>Removes all of the attributes.</summary>
        void RemoveAllAttributes();

        /// <summary>
        /// Removes the attribute at the specified index.
        ///
        /// <strong>Note:</strong> This operation changes the indexes of all
        /// attributes following the attribute at the specified index.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        void RemoveAttributeAt(int attrIndex);

        /// <summary>
        /// Returns the number of attributes in the list.
        ///
        /// Once you know the number of attributes, you can iterate
        /// through the list.
        ///
        /// </summary>
        /// <returns>the number of attributes in the list</returns>
        /// <seealso cref="URI"/>
        /// <seealso cref="LocalName"/>
        /// <seealso cref="GetQName"/>
        /// <seealso cref="Type"/>
        /// <seealso cref="Value"/>
        int Length { get; }

        /// <summary>Look up the index of an attribute by XML 1.0 qualified name.</summary>
        /// <param name="qName">the qualified (prefixed) name</param>
        /// <returns>
        /// the index of the attribute, or -1 if it does not
        ///         appear in the list
        /// </returns>
        int GetIndex(string qName);

        /// <summary>Look up the index of an attribute by Namespace name.</summary>
        /// <param name="uri">
        /// The Namespace URI, or the empty string if
        ///                  the name has no Namespace URI.
        /// </param>
        /// <param name="localPart">The attribute's local name.</param>
        /// <returns>
        /// The index of the attribute, or -1 if it does not
        ///         appear in the list.
        /// </returns>
        int GetIndex(string uri, string localPart);

        /// <summary>Sets the name of the attribute at the specified index.</summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrName">The new attribute name.</param>
        void SetName(int attrIndex, QName attrName);

        /// <summary>
        /// Sets the fields in the given QName structure with the values
        /// of the attribute name at the specified index.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrName">The attribute name structure to fill in.</param>
        void GetName(int attrIndex, QName attrName);

        /// <summary>Returns the prefix of the attribute at the specified index.</summary>
        /// <param name="index">the index of the attribute</param>
        /// <returns>the prefix of the attribute at the specified index</returns>
        string GetPrefix(int index);

        /// <summary>Look up an attribute's Namespace URI by index.</summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// The Namespace URI, or the empty string if none
        ///         is available, or null if the index is out of
        ///         range.
        /// </returns>
        /// <seealso cref="Length"/>
        string GetURI(int index);

        /// <summary>Look up an attribute's local name by index.</summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// The local name, or the empty string if Namespace
        ///         processing is not being performed, or null
        ///         if the index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        string GetLocalName(int index);

        /// <summary>Look up an attribute's XML 1.0 qualified name by index.</summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// The XML 1.0 qualified name, or the empty string
        ///         if none is available, or null if the index
        ///         is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        string GetQName(int index);

        /// <summary>Sets the type of the attribute at the specified index.</summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrType">
        /// The attribute type. The type name is determined by
        ///                  the type specified for this attribute in the DTD.
        ///                  For example: "CDATA", "ID", "NMTOKEN", etc. However,
        ///                  attributes of type enumeration will have the type
        ///                  value specified as the pipe ('|') separated list of
        ///                  the enumeration values prefixed by an open
        ///                  parenthesis and suffixed by a close parenthesis.
        ///                  For example: "(true|false)".
        /// </param>
        void SetType(int attrIndex, string attrType);

        /// <summary>
        /// Look up an attribute's type by index.
        ///
        /// The attribute type is one of the strings "CDATA", "ID",
        /// "IDREF", "IDREFS", "NMTOKEN", "NMTOKENS", "ENTITY", "ENTITIES",
        /// or "NOTATION" (always in upper case).
        ///
        /// If the parser has not read a declaration for the attribute,
        /// or if the parser does not report attribute types, then it must
        /// return the value "CDATA" as stated in the XML 1.0 Recommendation
        /// (clause 3.3.3, "Attribute-Value Normalization").
        ///
        /// For an enumerated attribute that is not a notation, the
        /// parser will report the type as "NMTOKEN".
        /// </summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// The attribute's type as a string, or null if the
        ///         index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        string GetType(int index);

        /// <summary>
        /// Look up an attribute's type by XML 1.0 qualified name.
        ///
        /// See <see cref="Type">getType(int)</see> for a description
        /// of the possible types.
        /// </summary>
        /// <param name="qName">the XML 1.0 qualified name</param>
        /// <returns>
        /// the attribute type as a string, or null if the
        ///         attribute is not in the list or if qualified names
        ///         are not available
        /// </returns>
        string GetType(string qName);

        /// <summary>
        /// Look up an attribute's type by Namespace name.
        ///
        /// See <see cref="Type">getType(int)</see> for a description
        /// of the possible types.
        /// </summary>
        /// <param name="uri">
        /// The Namespace URI, or the empty String if the
        ///                  name has no Namespace URI.
        /// </param>
        /// <param name="localName">The local name of the attribute.</param>
        /// <returns>
        /// The attribute type as a string, or null if the
        ///         attribute is not in the list or if Namespace
        ///         processing is not being performed.
        /// </returns>
        string GetType(string uri, string localName);

        /// <summary>
        /// Sets the value of the attribute at the specified index. This
        /// method will overwrite the non-normalized value of the attribute.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrValue">The new attribute value.</param>
        /// <seealso cref="SetNonNormalizedValue"/>
        void SetValue(int attrIndex, string attrValue);

        /// <summary>
        /// Look up an attribute's value by index.
        ///
        /// If the attribute value is a list of tokens (IDREFS,
        /// ENTITIES, or NMTOKENS), the tokens will be concatenated
        /// into a single string with each token separated by a
        /// single space.
        /// </summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// The attribute's value as a string, or null if the
        ///         index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        string GetValue(int index);

        /// <summary>
        /// Look up an attribute's value by XML 1.0 qualified name.
        ///
        /// See <see cref="Value">getValue(int)</see> for a description
        /// of the possible values.
        /// </summary>
        /// <param name="qName">the XML 1.0 qualified name</param>
        /// <returns>
        /// the attribute value as a string, or null if the
        ///         attribute is not in the list or if qualified names
        ///         are not available
        /// </returns>
        string GetValue(string qName);

        /// <summary>
        /// Look up an attribute's value by Namespace name.
        ///
        /// See <see cref="Value">getValue(int)</see> for a description
        /// of the possible values.
        /// </summary>
        /// <param name="uri">
        /// The Namespace URI, or the empty String if the
        ///                  name has no Namespace URI.
        /// </param>
        /// <param name="localName">The local name of the attribute.</param>
        /// <returns>
        /// The attribute value as a string, or null if the
        ///         attribute is not in the list.
        /// </returns>
        string GetValue(string uri, string localName);

        /// <summary>
        /// Sets the non-normalized value of the attribute at the specified
        /// index.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrValue">The new non-normalized attribute value.</param>
        void SetNonNormalizedValue(int attrIndex, string attrValue);

        /// <summary>
        /// Returns the non-normalized value of the attribute at the specified
        /// index. If no non-normalized value is set, this method will return
        /// the same value as the <c>getValue(int)</c> method.
        /// </summary>
        /// <param name="attrIndex">the attribute index</param>
        /// <returns>the non-normalized value of the attribute at the specified index</returns>
        string GetNonNormalizedValue(int attrIndex);

        /// <summary>
        /// Sets whether an attribute is specified in the instance document
        /// or not.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="specified">
        /// True if the attribute is specified in the instance
        ///                  document.
        /// </param>
        void SetSpecified(int attrIndex, bool specified);

        /// <summary>Returns true if the attribute is specified in the instance document.</summary>
        /// <param name="attrIndex">The attribute index</param>
        /// <returns>true if the attribute is specified in the instance document</returns>
        bool IsSpecified(int attrIndex);

        /// <summary>Look up an augmentation by attribute's index.</summary>
        /// <param name="attributeIndex">The attribute index.</param>
        /// <returns>Augmentations</returns>
        Augmentations GetAugmentations(int attributeIndex);

        /// <summary>Look up an augmentation by namespace name.</summary>
        /// <param name="uri">
        /// The Namespace URI, or the empty string if
        ///                  the name has no Namespace URI.
        /// </param>
        /// <param name="localPart">The attribute's local name</param>
        /// <returns>Augmentations</returns>
        Augmentations GetAugmentations(string uri, string localPart);

        /// <summary>Look up an augmentation by XML 1.0 qualified name.</summary>
        /// <param name="qName">the XML 1.0 qualified name</param>
        /// <returns>Augmentations</returns>
        Augmentations GetAugmentations(string qName);

        /// <summary>Sets the augmentations of the attribute at the specified index.</summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="augs">The augmentations.</param>
        void SetAugmentations(int attrIndex, Augmentations augs);
    }
}
