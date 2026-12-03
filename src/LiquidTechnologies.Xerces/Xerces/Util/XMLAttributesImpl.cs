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
// (org/apache/xerces/util/XMLAttributesImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// The XMLAttributesImpl class is an implementation of the XMLAttributes
    /// interface which defines a collection of attributes for an element.
    /// In the parser, the document source would scan the entire start element
    /// and collect the attributes. The attributes are communicated to the
    /// document handler in the startElement method.
    ///
    /// The attributes are read-write so that subsequent stages in the document
    /// pipeline can modify the values or change the attributes that are
    /// propogated to the next stage.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler.StartElement"/>
    public class XMLAttributesImpl : XMLAttributes
    {
        //
        // Constants
        //
        /// <summary>Default table size.</summary>
        protected internal const int TABLE_SIZE = 101;

        /// <summary>Maximum hash collisions per bucket.</summary>
        protected internal const int MAX_HASH_COLLISIONS = 40;

        protected internal const int MULTIPLIERS_SIZE = 1 << 5;

        protected internal const int MULTIPLIERS_MASK = MULTIPLIERS_SIZE - 1;

        /// <summary>
        /// Threshold at which an instance is treated
        /// as a large attribute list.
        /// </summary>
        protected internal const int SIZE_LIMIT = 20;

        //
        // Data
        //
        
        // features
        /// <summary>Namespaces.</summary>
        protected internal bool fNamespaces = true;

        // data
        /// <summary>
        /// Usage count for the attribute table view.
        /// Incremented each time all attributes are removed
        /// when the attribute table view is in use.
        /// </summary>
        protected internal int fLargeCount = 1;

        /// <summary>Attribute count.</summary>
        protected internal int fLength;

        /// <summary>Attribute information.</summary>
        protected internal Attribute[] fAttributes = new Attribute[4];

        /// <summary>
        /// Hashtable of attribute information.
        /// Provides an alternate view of the attribute specification.
        /// </summary>
        protected internal Attribute[] fAttributeTableView;

        /// <summary>
        /// Tracks whether each chain in the hash table is stale
        /// with respect to the current state of this object.
        /// A chain is stale if its state is not the same as the number
        /// of times the attribute table view has been used.
        /// </summary>
        protected internal int[] fAttributeTableViewChainState;

        /// <summary>Actual number of buckets in the table view.</summary>
        protected internal int fTableViewBuckets;

        /// <summary>Indicates whether the table view contains consistent data.</summary>
        protected internal bool fIsTableViewConsistent;

        /// <summary>
        /// Array of randomly selected hash function multipliers or <c>null</c>
        /// if the default String.hashCode() function should be used.
        /// </summary>
        protected internal int[] fHashMultipliers;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLAttributesImpl() : this(TABLE_SIZE)
        {
        }

        /// <param name="tableSize">initial size of table view</param>
        public XMLAttributesImpl(int tableSize)
        {
            fTableViewBuckets = tableSize;
            for (int i = 0; i < fAttributes.Length; i++) {
                fAttributes[i] = new Attribute();
            }
        }

        // <init>()
        
        //
        // Public methods
        //
        /// <summary>
        /// Sets whether namespace processing is being performed. This state
        /// is needed to return the correct value from the getLocalName method.
        /// </summary>
        /// <param name="namespaces">True if namespace processing is turned on.</param>
        /// <seealso cref="LocalName"/>
        public virtual void SetNamespaces(bool namespaces)
        {
            fNamespaces = namespaces;
        }

        // setNamespaces(boolean)
        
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
        /// <param name="name">The attribute name.</param>
        /// <param name="type">
        /// The attribute type. The type name is determined by
        ///                  the type specified for this attribute in the DTD.
        ///                  For example: "CDATA", "ID", "NMTOKEN", etc. However,
        ///                  attributes of type enumeration will have the type
        ///                  value specified as the pipe ('|') separated list of
        ///                  the enumeration values prefixed by an open
        ///                  parenthesis and suffixed by a close parenthesis.
        ///                  For example: "(true|false)".
        /// </param>
        /// <param name="value">The attribute value.</param>
        /// <returns>Returns the attribute index.</returns>
        /// <seealso cref="SetNonNormalizedValue"/>
        /// <seealso cref="SetSpecified"/>
        public virtual int AddAttribute(QName name, string type, string value)
        {

            int index;
            if (fLength < SIZE_LIMIT) {
                index = name.uri != null && name.uri.Length != 0
                    ? GetIndexFast(name.uri, name.localpart)
                    : GetIndexFast(name.rawname);

                if (index == -1) {
                    index = fLength;
                    if (fLength++ == fAttributes.Length) {
                        Attribute[] attributes = new Attribute[fAttributes.Length + 4];
                        Array.Copy(fAttributes, 0, attributes, 0, fAttributes.Length);
                        for (int i = fAttributes.Length; i < attributes.Length; i++) {
                            attributes[i] = new Attribute();
                        }
                        fAttributes = attributes;
                    }
                }
            }
            else if (name.uri == null ||
                name.uri.Length == 0 ||
                (index = GetIndexFast(name.uri, name.localpart)) == -1) {

                /**
                 * If attributes were removed from the list after the table
                 * becomes in use this isn't reflected in the table view. It's
                 * assumed that once a user starts removing attributes they're
                 * not likely to add more. We only make the view consistent if
                 * the user of this class adds attributes, removes them, and
                 * then adds more.
                 */
                if (!fIsTableViewConsistent || fLength == SIZE_LIMIT ||
                    (fLength > SIZE_LIMIT && fLength > fTableViewBuckets)) {
                    PrepareAndPopulateTableView();
                    fIsTableViewConsistent = true;
                }

                int bucket = GetTableViewBucket(name.rawname);

                // The chain is stale.
                // This must be a unique attribute.
                if (fAttributeTableViewChainState[bucket] != fLargeCount) {
                    index = fLength;
                    if (fLength++ == fAttributes.Length) {
                        Attribute[] attributes = new Attribute[fAttributes.Length << 1];
                        Array.Copy(fAttributes, 0, attributes, 0, fAttributes.Length);
                        for (int i = fAttributes.Length; i < attributes.Length; i++) {
                            attributes[i] = new Attribute();
                        }
                        fAttributes = attributes;
                    }

                    // Update table view.
                    fAttributeTableViewChainState[bucket] = fLargeCount;
                    fAttributes[index].next = null;
                    fAttributeTableView[bucket] = fAttributes[index];
                }
                // This chain is active.
                // We need to check if any of the attributes has the same rawname.
                else {
                    // Search the table.
                    int collisionCount = 0;
                    Attribute found = fAttributeTableView[bucket];
                    while (found != null) {
                        if (found.name.rawname == name.rawname) {
                            break;
                        }
                        found = found.next;
                        ++collisionCount;
                    }
                    // This attribute is unique.
                    if (found == null) {
                        index = fLength;
                        if (fLength++ == fAttributes.Length) {
                            Attribute[] attributes = new Attribute[fAttributes.Length << 1];
                            Array.Copy(fAttributes, 0, attributes, 0, fAttributes.Length);
                            for (int i = fAttributes.Length; i < attributes.Length; i++) {
                                attributes[i] = new Attribute();
                            }
                            fAttributes = attributes;
                        }
                        // Select a new hash function and rehash the table view
                        // if the collision threshold is exceeded.
                        if (collisionCount >= MAX_HASH_COLLISIONS) {
                            // The current attribute will be processed in the rehash.
                            // Need to set its name first.
                            fAttributes[index].name.SetValues(name);
                            RebalanceTableView(fLength);
                        }
                        else {
                            // Update table view
                            fAttributes[index].next = fAttributeTableView[bucket];
                            fAttributeTableView[bucket] = fAttributes[index];
                        }
                    }
                    // Duplicate. We still need to find the index.
                    else {
                        index = GetIndexFast(name.rawname);
                    }
                }
            }

            // set values
            Attribute attribute = fAttributes[index];
            attribute.name.SetValues(name);
            attribute.type = type;
            attribute.value = value;
            attribute.nonNormalizedValue = value;
            attribute.specified = false;

            // clear augmentations
            attribute.augs.RemoveAllItems();

            return index;
        }

        // addAttribute(QName,String,XMLString)
        /// <summary>Removes all of the attributes.</summary>
        public virtual void RemoveAllAttributes()
        {
            fLength = 0;
        }

        // removeAllAttributes()
        /// <summary>
        /// Removes the attribute at the specified index.
        ///
        /// <strong>Note:</strong> This operation changes the indexes of all
        /// attributes following the attribute at the specified index.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        public virtual void RemoveAttributeAt(int attrIndex)
        {
            fIsTableViewConsistent = false;
            if (attrIndex < fLength - 1) {
                Attribute removedAttr = fAttributes[attrIndex];
                Array.Copy(fAttributes, attrIndex + 1,
                    fAttributes, attrIndex, fLength - attrIndex - 1);
                // Make the discarded Attribute object available for re-use
                // by tucking it after the Attributes that are still in use
                fAttributes[fLength-1] = removedAttr;
            }
            fLength--;
        }

        // removeAttributeAt(int)
        /// <summary>Sets the name of the attribute at the specified index.</summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrName">The new attribute name.</param>
        public virtual void SetName(int attrIndex, QName attrName)
        {
            fAttributes[attrIndex].name.SetValues(attrName);
        }

        // setName(int,QName)
        /// <summary>
        /// Sets the fields in the given QName structure with the values
        /// of the attribute name at the specified index.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrName">The attribute name structure to fill in.</param>
        public virtual void GetName(int attrIndex, QName attrName)
        {
            attrName.SetValues(fAttributes[attrIndex].name);
        }

        // getName(int,QName)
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
        public virtual void SetType(int attrIndex, string attrType)
        {
            fAttributes[attrIndex].type = attrType;
        }

        // setType(int,String)
        /// <summary>
        /// Sets the value of the attribute at the specified index. This
        /// method will overwrite the non-normalized value of the attribute.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrValue">The new attribute value.</param>
        /// <seealso cref="SetNonNormalizedValue"/>
        public virtual void SetValue(int attrIndex, string attrValue)
        {
            Attribute attribute = fAttributes[attrIndex];
            attribute.value = attrValue;
            attribute.nonNormalizedValue = attrValue;
        }

        // setValue(int,String)
        /// <summary>
        /// Sets the non-normalized value of the attribute at the specified
        /// index.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="attrValue">The new non-normalized attribute value.</param>
        public virtual void SetNonNormalizedValue(int attrIndex, string attrValue)
        {
            if (attrValue == null) {
                attrValue = fAttributes[attrIndex].value;
            }
            fAttributes[attrIndex].nonNormalizedValue = attrValue;
        }

        // setNonNormalizedValue(int,String)
        /// <summary>
        /// Returns the non-normalized value of the attribute at the specified
        /// index. If no non-normalized value is set, this method will return
        /// the same value as the <c>getValue(int)</c> method.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        public virtual string GetNonNormalizedValue(int attrIndex)
        {
            string value = fAttributes[attrIndex].nonNormalizedValue;
            return value;
        }

        // getNonNormalizedValue(int):String
        /// <summary>
        /// Sets whether an attribute is specified in the instance document
        /// or not.
        /// </summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="specified">
        /// True if the attribute is specified in the instance
        ///                  document.
        /// </param>
        public virtual void SetSpecified(int attrIndex, bool specified)
        {
            fAttributes[attrIndex].specified = specified;
        }

        // setSpecified(int,boolean)
        /// <summary>Returns true if the attribute is specified in the instance document.</summary>
        /// <param name="attrIndex">The attribute index.</param>
        public virtual bool IsSpecified(int attrIndex)
        {
            return fAttributes[attrIndex].specified;
        }

        // isSpecified(int):boolean
        
        //
        // AttributeList and Attributes methods
        //
        /// <summary>
        /// Return the number of attributes in the list.
        ///
        /// Once you know the number of attributes, you can iterate
        /// through the list.
        /// </summary>
        /// <returns>The number of attributes in the list.</returns>
        public virtual int Length
        {
            get
            {
                return fLength;
            }
        }

        // getLength():int
        /// <summary>
        /// Look up an attribute's type by index.
        ///
        /// The attribute type is one of the strings "CDATA", "ID",
        /// "IDREF", "IDREFS", "NMTOKEN", "NMTOKENS", "ENTITY", "ENTITIES",
        /// or "NOTATION" (always in upper case).
        ///
        /// If the parser has not read a declaration for the attribute,
        /// or if the parser does not report attribute types, then it must
        /// return the value "CDATA" as stated in the XML 1.0 Recommentation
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
        public virtual string GetType(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            return GetReportableType(fAttributes[index].type);
        }

        // getType(int):String
        /// <summary>
        /// Look up an attribute's type by XML 1.0 qualified name.
        ///
        /// See <see cref="Type">getType(int)</see> for a description
        /// of the possible types.
        /// </summary>
        /// <param name="qname">the XML 1.0 qualified name</param>
        /// <returns>
        /// the attribute type as a string, or null if the
        ///         attribute is not in the list or if qualified names
        ///         are not available
        /// </returns>
        public virtual string GetType(string qname)
        {
            int index = GetIndex(qname);
            return index != -1 ? GetReportableType(fAttributes[index].type) : null;
        }

        // getType(String):String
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
        public virtual string GetValue(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fAttributes[index].value;
        }

        // getValue(int):String
        /// <summary>
        /// Look up an attribute's value by XML 1.0 qualified name.
        ///
        /// See <see cref="Value">getValue(int)</see> for a description
        /// of the possible values.
        /// </summary>
        /// <param name="qname">the XML 1.0 qualified name</param>
        /// <returns>
        /// The attribute value as a string, or null if the
        ///         attribute is not in the list or if qualified names
        ///         are not available
        /// </returns>
        public virtual string GetValue(string qname)
        {
            int index = GetIndex(qname);
            return index != -1 ? fAttributes[index].value : null;
        }

        // getValue(String):String
        
        //
        // AttributeList methods
        //
        /// <summary>
        /// Return the name of an attribute in this list (by position).
        ///
        /// The names must be unique: the SAX parser shall not include the
        /// same attribute twice.  Attributes without values (those declared
        /// #IMPLIED without a value specified in the start tag) will be
        /// omitted from the list.
        ///
        /// If the attribute name has a namespace prefix, the prefix
        /// will still be attached.
        /// </summary>
        /// <param name="index">The index of the attribute in the list (starting at 0).</param>
        /// <returns>
        /// The name of the indexed attribute, or null
        ///         if the index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        public virtual string GetName(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fAttributes[index].name.rawname;
        }

        // getName(int):String
        
        //
        // Attributes methods
        //
        /// <summary>Look up the index of an attribute by XML 1.0 qualified name.</summary>
        /// <param name="qName">the qualified (prefixed) name</param>
        /// <returns>
        /// The index of the attribute, or -1 if it does not
        ///         appear in the list
        /// </returns>
        public virtual int GetIndex(string qName)
        {
            for (int i = 0; i < fLength; i++) {
                Attribute attribute = fAttributes[i];
                if (attribute.name.rawname != null &&
                    attribute.name.rawname.Equals(qName, StringComparison.Ordinal)) {
                    return i;
                }
            }
            return -1;
        }

        // getIndex(String):int
        /// <summary>Look up the index of an attribute by Namespace name.</summary>
        /// <param name="uri">
        /// The Namespace URI, or null if
        ///        the name has no Namespace URI.
        /// </param>
        /// <param name="localPart">The attribute's local name.</param>
        /// <returns>
        /// The index of the attribute, or -1 if it does not
        ///         appear in the list.
        /// </returns>
        public virtual int GetIndex(string uri, string localPart)
        {
            for (int i = 0; i < fLength; i++) {
                Attribute attribute = fAttributes[i];
                if (attribute.name.localpart != null &&
                    attribute.name.localpart.Equals(localPart, StringComparison.Ordinal) &&
                    ((uri==attribute.name.uri) ||
                    (uri!=null && attribute.name.uri!=null && attribute.name.uri.Equals(uri, StringComparison.Ordinal))))
                {
                    return i;
                }
            }
            return -1;
        }

        // getIndex(String,String):int
        /// <summary>Look up an attribute's local name by index.</summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// The local name, or the empty string if Namespace
        ///         processing is not being performed, or null
        ///         if the index is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        public virtual string GetLocalName(int index)
        {
            if (!fNamespaces) {
                return "";
            }
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fAttributes[index].name.localpart;
        }

        // getLocalName(int):String
        /// <summary>Look up an attribute's XML 1.0 qualified name by index.</summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>
        /// The XML 1.0 qualified name, or the empty string
        ///         if none is available, or null if the index
        ///         is out of range.
        /// </returns>
        /// <seealso cref="Length"/>
        public virtual string GetQName(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            string rawname = fAttributes[index].name.rawname;
            return rawname != null ? rawname : "";
        }

        // getQName(int):String
        /// <summary>
        /// Look up an attribute's type by Namespace name.
        ///
        /// See <see cref="Type">getType(int)</see> for a description
        /// of the possible types.
        /// </summary>
        /// <param name="uri">
        /// The Namespace URI, or null if the
        ///        name has no Namespace URI.
        /// </param>
        /// <param name="localName">The local name of the attribute.</param>
        /// <returns>
        /// The attribute type as a string, or null if the
        ///         attribute is not in the list or if Namespace
        ///         processing is not being performed.
        /// </returns>
        public virtual string GetType(string uri, string localName)
        {
            if (!fNamespaces) {
                return null;
            }
            int index = GetIndex(uri, localName);
            return index != -1 ? GetReportableType(fAttributes[index].type) : null;
        }

        // getType(String,String):String
        /// <summary>Returns the prefix of the attribute at the specified index.</summary>
        /// <param name="index">The index of the attribute.</param>
        public virtual string GetPrefix(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            string prefix = fAttributes[index].name.prefix;
            // REVISIT: The empty string is not entered in the symbol table!
            return prefix != null ? prefix : "";
        }

        // getPrefix(int):String
        /// <summary>Look up an attribute's Namespace URI by index.</summary>
        /// <param name="index">The attribute index (zero-based).</param>
        /// <returns>The Namespace URI</returns>
        /// <seealso cref="Length"/>
        public virtual string GetURI(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            string uri = fAttributes[index].name.uri;
            return uri;
        }

        // getURI(int):String
        /// <summary>
        /// Look up an attribute's value by Namespace name.
        ///
        /// See <see cref="Value">getValue(int)</see> for a description
        /// of the possible values.
        /// </summary>
        /// <param name="uri">The Namespace URI, or null if the</param>
        /// <param name="localName">The local name of the attribute.</param>
        /// <returns>
        /// The attribute value as a string, or null if the
        ///         attribute is not in the list.
        /// </returns>
        public virtual string GetValue(string uri, string localName)
        {
            int index = GetIndex(uri, localName);
            return index != -1 ? GetValue(index) : null;
        }

        // getValue(String,String):String
        /// <summary>Look up an augmentations by Namespace name.</summary>
        /// <param name="uri">The Namespace URI, or null if the</param>
        /// <param name="localName">The local name of the attribute.</param>
        /// <returns>Augmentations</returns>
        public virtual Augmentations GetAugmentations(string uri, string localName)
        {
            int index = GetIndex(uri, localName);
            return index != -1 ? fAttributes[index].augs : null;
        }

        /// <summary>Look up an augmentation by XML 1.0 qualified name.</summary>
        /// <param name="qName">the XML 1.0 qualified name</param>
        /// <returns>Augmentations</returns>
        public virtual Augmentations GetAugmentations(string qName)
        {
            int index = GetIndex(qName);
            return index != -1 ? fAttributes[index].augs : null;
        }

        /// <summary>Look up an augmentations by attributes index.</summary>
        /// <param name="attributeIndex">The attribute index.</param>
        /// <returns>Augmentations</returns>
        public virtual Augmentations GetAugmentations(int attributeIndex)
        {
            if (attributeIndex < 0 || attributeIndex >= fLength) {
                return null;
            }
            return fAttributes[attributeIndex].augs;
        }

        /// <summary>Sets the augmentations of the attribute at the specified index.</summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="augs">The augmentations.</param>
        public virtual void SetAugmentations(int attrIndex, Augmentations augs)
        {
            fAttributes[attrIndex].augs = augs;
        }

        /// <summary>Sets the uri of the attribute at the specified index.</summary>
        /// <param name="attrIndex">The attribute index.</param>
        /// <param name="uri">Namespace uri</param>
        public virtual void SetURI(int attrIndex, string uri)
        {
            fAttributes[attrIndex].name.uri = uri;
        }

        // getURI(int,QName)
        
        // Implementation methods
        /// <summary>
        /// Look up the index of an attribute by XML 1.0 qualified name.
        ///
        /// <strong>Note:</strong>
        /// This method uses reference comparison, and thus should
        /// only be used internally. We cannot use this method in any
        /// code exposed to users as they may not pass in unique strings.
        ///
        /// </summary>
        /// <param name="qName">the qualified (prefixed) name</param>
        /// <returns>
        /// the index of the attribute, or -1 if it does not
        ///         appear in the list
        /// </returns>
        public virtual int GetIndexFast(string qName)
        {
            for (int i = 0; i < fLength; ++i) {
                Attribute attribute = fAttributes[i];
                if (attribute.name.rawname == qName) {
                    return i;
                }
            }
            return -1;
        }

        // getIndexFast(String):int
        /// <summary>
        /// Adds an attribute. The attribute's non-normalized value of the
        /// attribute will have the same value as the attribute value until
        /// set using the <c>setNonNormalizedValue</c> method. Also,
        /// the added attribute will be marked as specified in the XML instance
        /// document unless set otherwise using the <c>setSpecified</c>
        /// method.
        ///
        /// This method differs from <c>addAttribute</c> in that it
        /// does not check if an attribute of the same name already exists
        /// in the list before adding it. In order to improve performance
        /// of namespace processing, this method allows uniqueness checks
        /// to be deferred until all the namespace information is available
        /// after the entire attribute specification has been read.
        ///
        /// <strong>Caution:</strong> If this method is called it should
        /// not be mixed with calls to <c>addAttribute</c> unless
        /// it has been determined that all the attribute names are unique.
        /// </summary>
        /// <param name="name">the attribute name</param>
        /// <param name="type">the attribute type</param>
        /// <param name="value">the attribute value</param>
        /// <seealso cref="SetNonNormalizedValue"/>
        /// <seealso cref="SetSpecified"/>
        /// <seealso cref="CheckDuplicatesNS"/>
        public virtual void AddAttributeNS(QName name, string type, string value)
        {
            int index = fLength;
            if (fLength++ == fAttributes.Length) {
                Attribute[] attributes;
                if (fLength < SIZE_LIMIT) {
                    attributes = new Attribute[fAttributes.Length + 4];
                }
                else {
                    attributes = new Attribute[fAttributes.Length << 1];
                }
                Array.Copy(fAttributes, 0, attributes, 0, fAttributes.Length);
                for (int i = fAttributes.Length; i < attributes.Length; i++) {
                    attributes[i] = new Attribute();
                }
                fAttributes = attributes;
            }

            // set values
            Attribute attribute = fAttributes[index];
            attribute.name.SetValues(name);
            attribute.type = type;
            attribute.value = value;
            attribute.nonNormalizedValue = value;
            attribute.specified = false;

            // clear augmentations
            attribute.augs.RemoveAllItems();
        }

        /// <summary>
        /// Checks for duplicate expanded names (local part and namespace name
        /// pairs) in the attribute specification. If a duplicate is found its
        /// name is returned.
        ///
        /// This should be called once all the in-scope namespaces for the element
        /// enclosing these attributes is known, and after all the attributes
        /// have gone through namespace binding.
        /// </summary>
        /// <returns>
        /// the name of a duplicate attribute found in the search,
        /// otherwise null.
        /// </returns>
        public virtual QName CheckDuplicatesNS()
        {
            // If the list is small check for duplicates using pairwise comparison.
            int length = fLength;
            if (length <= SIZE_LIMIT) {
                Attribute[] attributes = fAttributes;
                for (int i = 0; i < length - 1; ++i) {
                    Attribute att1 = attributes[i];
                    for (int j = i + 1; j < length; ++j) {
                        Attribute att2 = attributes[j];
                        if (att1.name.localpart == att2.name.localpart &&
                            att1.name.uri == att2.name.uri) {
                            return att2.name;
                        }
                    }
                }
                return null;
            }
            // If the list is large check duplicates using a hash table.
            else {
                return CheckManyDuplicatesNS();
            }
        }

        private QName CheckManyDuplicatesNS()
        {
            // We don't want this table view to be read if someone calls
            // addAttribute so we invalidate it up front.
            fIsTableViewConsistent = false;

            PrepareTableView();

            Attribute attr;
            int bucket;

            int length = fLength;
            Attribute[] attributes = fAttributes;
            Attribute[] attributeTableView = fAttributeTableView;
            int[] attributeTableViewChainState = fAttributeTableViewChainState;
            int largeCount = fLargeCount;

            for (int i = 0; i < length; ++i) {
                attr = attributes[i];
                bucket = GetTableViewBucket(attr.name.localpart, attr.name.uri);

                // The chain is stale.
                // This must be a unique attribute.
                if (attributeTableViewChainState[bucket] != largeCount) {
                    attributeTableViewChainState[bucket] = largeCount;
                    attr.next = null;
                    attributeTableView[bucket] = attr;
                }
                // This chain is active.
                // We need to check if any of the attributes has the same name.
                else {
                    // Search the table.
                    int collisionCount = 0;
                    Attribute found = attributeTableView[bucket];
                    while (found != null) {
                        if (found.name.localpart == attr.name.localpart &&
                            found.name.uri == attr.name.uri) {
                            return attr.name;
                        }
                        found = found.next;
                        ++collisionCount;
                    }

                    // Select a new hash function and rehash the table view
                    // if the collision threshold is exceeded.
                    if (collisionCount >= MAX_HASH_COLLISIONS) {
                        // The current attribute will be processed in the rehash.
                        RebalanceTableViewNS(i+1);
                        largeCount = fLargeCount;
                    }
                    else {
                        // Update table view
                        attr.next = attributeTableView[bucket];
                        attributeTableView[bucket] = attr;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Look up the index of an attribute by Namespace name.
        ///
        /// <strong>Note:</strong>
        /// This method uses reference comparison, and thus should
        /// only be used internally. We cannot use this method in any
        /// code exposed to users as they may not pass in unique strings.
        /// </summary>
        /// <param name="uri">
        /// The Namespace URI, or null if
        ///        the name has no Namespace URI.
        /// </param>
        /// <param name="localPart">The attribute's local name.</param>
        /// <returns>
        /// The index of the attribute, or -1 if it does not
        ///         appear in the list.
        /// </returns>
        public virtual int GetIndexFast(string uri, string localPart)
        {
            for (int i = 0; i < fLength; ++i) {
                Attribute attribute = fAttributes[i];
                if (attribute.name.localpart == localPart &&
                    attribute.name.uri == uri) {
                    return i;
                }
            }
            return -1;
        }

        // getIndexFast(String,String):int
        /// <summary>Returns the value passed in or NMTOKEN if it's an enumerated type.</summary>
        /// <param name="type">attribute type</param>
        /// <returns>the value passed in or NMTOKEN if it's an enumerated type.</returns>
        private string GetReportableType(string type)
        {

            if (type[0] == '(') {
                return "NMTOKEN";
            }
            return type;
        }

        /// <summary>
        /// Returns the position in the table view
        /// where the given attribute name would be hashed.
        /// </summary>
        /// <param name="qname">the attribute name</param>
        /// <returns>
        /// the position in the table view where the given attribute
        /// would be hashed
        /// </returns>
        protected internal virtual int GetTableViewBucket(string qname)
        {
            return (Hash(qname) & 0x7FFFFFFF) % fTableViewBuckets;
        }

        /// <summary>
        /// Returns the position in the table view
        /// where the given attribute name would be hashed.
        /// </summary>
        /// <param name="localpart">the local part of the attribute</param>
        /// <param name="uri">the namespace name of the attribute</param>
        /// <returns>
        /// the position in the table view where the given attribute
        /// would be hashed
        /// </returns>
        protected internal virtual int GetTableViewBucket(string localpart, string uri)
        {
            if (uri == null) {
                return (Hash(localpart) & 0x7FFFFFFF) % fTableViewBuckets;
            }
            else {
                return (Hash(localpart, uri) & 0x7FFFFFFF) % fTableViewBuckets;
            }
        }

        private int Hash(string localpart)
        {
            if (fHashMultipliers == null) {
                return localpart.JavaHashCode();
            }
            return Hash0(localpart);
        }

        // hash(String):int
        private int Hash(string localpart, string uri)
        {
            if (fHashMultipliers == null) {
                return localpart.JavaHashCode() + uri.JavaHashCode() * 31;
            }
            return Hash0(localpart) + Hash0(uri) * fHashMultipliers[MULTIPLIERS_SIZE];
        }

        // hash(String,String):int
        private int Hash0(string symbol)
        {
            int code = 0;
            int length = symbol.Length;
            int[] multipliers = fHashMultipliers;
            for (int i = 0; i < length; ++i) {
                code = code * multipliers[i & MULTIPLIERS_MASK] + symbol[i];
            }
            return code;
        }

        // hash0(String):int
        /// <summary>Purges all elements from the table view.</summary>
        protected internal virtual void CleanTableView()
        {
            if (++fLargeCount < 0) {
                // Overflow. We actually need to visit the chain state array.
                if (fAttributeTableViewChainState != null) {
                    for (int i = fTableViewBuckets - 1; i >= 0; --i) {
                        fAttributeTableViewChainState[i] = 0;
                    }
                }
                fLargeCount = 1;
            }
        }

        /// <summary>Increases the capacity of the table view.</summary>
        private void GrowTableView()
        {
            int length = fLength;
            int tableViewBuckets = fTableViewBuckets;
            do {
                tableViewBuckets = (tableViewBuckets << 1) + 1;
                if (tableViewBuckets < 0) {
                    tableViewBuckets = int.MaxValue;
                    break;
                }
            }
            while (length > tableViewBuckets);
            fTableViewBuckets = tableViewBuckets;
            fAttributeTableView = null;
            fLargeCount = 1;
        }

        /// <summary>Prepares the table view of the attributes list for use.</summary>
        protected internal virtual void PrepareTableView()
        {
            if (fLength > fTableViewBuckets) {
                GrowTableView();
            }
            if (fAttributeTableView == null) {
                fAttributeTableView = new Attribute[fTableViewBuckets];
                fAttributeTableViewChainState = new int[fTableViewBuckets];
            }
            else {
                CleanTableView();
            }
        }

        /// <summary>
        /// Prepares the table view of the attributes list for use,
        /// and populates it with the attributes which have been
        /// previously read.
        /// </summary>
        protected internal virtual void PrepareAndPopulateTableView()
        {
            PrepareAndPopulateTableView(fLength);
        }

        private void PrepareAndPopulateTableView(int count)
        {
            PrepareTableView();
            // Need to populate the hash table with the attributes we've processed so far.
            Attribute attr;
            int bucket;
            for (int i = 0; i < count; ++i) {
                attr = fAttributes[i];
                bucket = GetTableViewBucket(attr.name.rawname);
                if (fAttributeTableViewChainState[bucket] != fLargeCount) {
                    fAttributeTableViewChainState[bucket] = fLargeCount;
                    attr.next = null;
                    fAttributeTableView[bucket] = attr;
                }
                else {
                    // Update table view
                    attr.next = fAttributeTableView[bucket];
                    fAttributeTableView[bucket] = attr;
                }
            }
        }

        private void PrepareAndPopulateTableViewNS(int count)
        {
            PrepareTableView();
            // Need to populate the hash table with the attributes we've processed so far.
            Attribute attr;
            int bucket;
            for (int i = 0; i < count; ++i) {
                attr = fAttributes[i];
                bucket = GetTableViewBucket(attr.name.localpart, attr.name.uri);
                if (fAttributeTableViewChainState[bucket] != fLargeCount) {
                    fAttributeTableViewChainState[bucket] = fLargeCount;
                    attr.next = null;
                    fAttributeTableView[bucket] = attr;
                }
                else {
                    // Update table view
                    attr.next = fAttributeTableView[bucket];
                    fAttributeTableView[bucket] = attr;
                }
            }
        }

        /// <summary>
        /// Randomly selects a new hash function and reorganizes the table view
        /// in order to more evenly distribute its entries. This method is called
        /// automatically when the number of attributes in one bucket exceeds
        /// MAX_HASH_COLLISIONS.
        /// </summary>
        private void RebalanceTableView(int count)
        {
            if (fHashMultipliers == null) {
                fHashMultipliers = new int[MULTIPLIERS_SIZE + 1];
            }
            PrimeNumberSequenceGenerator.GenerateSequence(fHashMultipliers);
            PrepareAndPopulateTableView(count);
        }

        /// <summary>
        /// Randomly selects a new hash function and reorganizes the table view
        /// in order to more evenly distribute its entries. This method is called
        /// automatically when the number of attributes in one bucket exceeds
        /// MAX_HASH_COLLISIONS.
        /// </summary>
        private void RebalanceTableViewNS(int count)
        {
            if (fHashMultipliers == null) {
                fHashMultipliers = new int[MULTIPLIERS_SIZE + 1];
            }
            PrimeNumberSequenceGenerator.GenerateSequence(fHashMultipliers);
            PrepareAndPopulateTableViewNS(count);
        }

        //
        // Classes
        //
        /// <summary>Attribute information.</summary>
        // PORT: Java uses this internal type in protected internal member signatures; C# needs the same access.
        protected internal class Attribute
        {
            //
            // Data
            //
            
            // basic info
            /// <summary>Name.</summary>
            public readonly QName name = new QName();

            /// <summary>Type.</summary>
            public string type;

            /// <summary>Value.</summary>
            public string value;

            /// <summary>Non-normalized value.</summary>
            public string nonNormalizedValue;

            /// <summary>Specified.</summary>
            public bool specified;

            /// <summary>
            /// Augmentations information for this attribute.
            /// XMLAttributes has no knowledge if any augmentations
            /// were attached to Augmentations.
            /// </summary>
            public Augmentations augs = new AugmentationsImpl();

            // Additional data for attribute table view
            /// <summary>Pointer to the next attribute in the chain. *</summary>
            public Attribute next;
        }

        // class Attribute
    }
}
