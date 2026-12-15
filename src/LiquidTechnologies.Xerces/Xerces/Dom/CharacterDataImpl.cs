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
// (org/apache/xerces/dom/CharacterDataImpl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// CharacterData is an abstract Node that can carry character data as its
    /// Value.  It provides shared behavior for Text, CData, and
    /// possibly other node types. All offsets are 0-based.
    ///
    /// Since ProcessingInstructionImpl inherits from this class to reuse the
    /// setNodeValue method, this class isn't declared as implementing the interface
    /// CharacterData. This is done by relevant subclasses (TexImpl, CommentImpl).
    ///
    ///
    /// This class doesn't directly support mutation events, however, it notifies
    /// the document when mutations are performed so that the document class do so.
    ///
    /// </summary>
    public abstract class CharacterDataImpl : ChildNode
    {
        //
        // Data
        //
        protected internal string data;

        /// <summary>Empty child nodes.</summary>
        private static readonly NodeList singletonNodeList = new EmptyNodeList();

        /// <summary>PORT: Java anonymous NodeList (no items).</summary>
        private sealed class EmptyNodeList : NodeList
        {
            public Node Item(int index) { return null; }

            public int Length
            {
                get { return 0; }
            }
        }

        //
        // Constructors
        //
        public CharacterDataImpl()
        {
        }

        /// <summary>Factory constructor.</summary>
        protected internal CharacterDataImpl(CoreDocumentImpl ownerDocument, string data) : base(ownerDocument)
        {

            this.data = data;
        }

        //
        // Node methods
        //
        /// <summary>Returns an empty node list.</summary>
        public override NodeList ChildNodes
        {
            get
            {
                return singletonNodeList;
            }
        }

        /*
        * returns the content of this node
        */
        public override string NodeValue
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return data;
            }
            // <summary>
            // Sets the content, possibly firing related events,
            // and updating ranges (via notification to the document)
            // </summary>
            set
            {

                SetNodeValueInternal(value);

                // notify document
                OwnerDocumentImpl().ReplacedText(this);
            }
        }

        /// <summary>
        /// Convenience wrapper for calling setNodeValueInternal when
        /// we are not performing a replacement operation
        /// </summary>
        protected internal virtual void SetNodeValueInternal(string value)
        {
            SetNodeValueInternal(value, false);
        }

        /// <summary>
        /// This function added so that we can distinguish whether
        ///  setNodeValue has been called from some other DOM functions.
        ///  or by the client.
        ///  This is important, because we do one type of Range fix-up,
        ///  from the high-level functions in CharacterData, and another
        ///  type if the client simply calls setNodeValue(value).
        /// </summary>
        protected internal virtual void SetNodeValueInternal(string value, bool replace)
        {

            CoreDocumentImpl ownerDocument = OwnerDocumentImpl();

            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }

            // revisit: may want to set the value in ownerDocument.
            // Default behavior, overridden in some subclasses
            if (NeedsSyncData()) {
                SynchronizeData();
            }

            // keep old value for document notification
            string oldvalue = this.data;

            // notify document
            ownerDocument.ModifyingCharacterData(this, replace);

            this.data = value;

            // notify document
            ownerDocument.ModifiedCharacterData(this, oldvalue, value, replace);
        }

        //
        // CharacterData methods
        //
        /// <summary>Retrieve character data currently stored in this node.</summary>
        /// <exception cref="DOMExcpetion">
        /// In some implementations,
        /// the stored data may exceed the permitted length of strings. If so,
        /// getData() will throw this DOMException advising the user to
        /// instead retrieve the data in chunks via the substring() operation.
        /// </exception>
        public virtual string Data
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return data;
            }
            // <summary>Store character data into this node.</summary>
            // <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if node is readonly</exception>
            set
            {
                NodeValue = value;
            }
        }

        /// <summary>
        /// Report number of characters currently stored in this node's
        /// data. It may be 0, meaning that the value is an empty string.
        /// </summary>
        public override int Length
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return data.Length;
            }
        }

        /// <summary>
        /// Concatenate additional characters onto the end of the data
        /// stored in this node. Note that this, and insert(), are the paths
        /// by which a DOM could wind up accumulating more data than the
        /// language's strings can easily handle. (See above discussion.)
        /// </summary>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if node is readonly.</exception>
        public virtual void AppendData(string data)
        {

            if (IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }
            if (data == null) {
                return;
            }
            if (NeedsSyncData()) {
                SynchronizeData();
            }

            NodeValue = this.data + data;
        }

        // appendData(String)
        /// <summary>
        /// Remove a range of characters from the node's value. Throws a
        /// DOMException if the offset is beyond the end of the
        /// string. However, a deletion _count_ that exceeds the available
        /// data is accepted as a delete-to-end request.
        /// </summary>
        /// <param name="offset">the character offset at which to insert</param>
        /// <param name="count">
        /// the number of characters to delete. If the sum of
        ///    offset and count exceeds length, then all characters from offset
        ///    to the end of the data are deleted
        /// </param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR if offset is negative or
        /// greater than length, or if count is negative.
        /// </exception>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR if node is
        /// readonly.
        /// </exception>
        public virtual void DeleteData(int offset, int count)
        {

            InternalDeleteData(offset, count, false);
        }

        // deleteData(int,int)
        /// <summary>
        /// NON-DOM INTERNAL: Within DOM actions, we sometimes need to be able
        /// to control which mutation events are spawned. This version of the
        /// deleteData operation allows us to do so. It is not intended
        /// for use by application programs.
        /// </summary>
        internal virtual void InternalDeleteData(int offset, int count, bool replace)
        {

            CoreDocumentImpl ownerDocument = OwnerDocumentImpl();
            if (ownerDocument.errorChecking) {
                if (IsReadOnly) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                    throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
                }

                if (count < 0) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null);
                    throw new DOMException(DOMException.INDEX_SIZE_ERR, msg);
                }
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            int tailLength = Math.Max(data.Length - count - offset, 0);
            try {
                string value = data.Substring(0, offset) +
                (tailLength > 0 ? data.Substring(offset + count, (offset + count + tailLength) - (offset + count)) : "");

                SetNodeValueInternal(value, replace);

                // notify document
                ownerDocument.DeletedText(this, offset, count);
            }
            catch (ArgumentOutOfRangeException) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null);
                throw new DOMException(DOMException.INDEX_SIZE_ERR, msg);
            }
        }

        // internalDeleteData(int,int,boolean)
        /// <summary>
        /// Insert additional characters into the data stored in this node,
        /// at the offset specified.
        /// </summary>
        /// <param name="offset">the character offset at which to insert</param>
        /// <param name="data">the DOMString to insert</param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR if offset is negative or
        /// greater than length
        /// </exception>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if node is readonly</exception>
        public virtual void InsertData(int offset, string data)
        {

            InternalInsertData(offset, data, false);
        }

        // insertData(int,int)
        /// <summary>
        /// NON-DOM INTERNAL: Within DOM actions, we sometimes need to be able
        /// to control which mutation events are spawned. This version of the
        /// insertData operation allows us to do so. It is not intended
        /// for use by application programs.
        /// </summary>
        internal virtual void InternalInsertData(int offset, string data, bool replace)
        {

            CoreDocumentImpl ownerDocument = OwnerDocumentImpl();

            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            try {
                string value =
                    new StringBuilder(this.data).Insert(offset, data).ToString();


                SetNodeValueInternal(value, replace);

                // notify document
                ownerDocument.InsertedText(this, offset, data.Length);
            }
            catch (ArgumentOutOfRangeException) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null);
                throw new DOMException(DOMException.INDEX_SIZE_ERR, msg);
            }
        }

        // internalInsertData(int,String,boolean)
        /// <summary>
        /// Replace a series of characters at the specified (zero-based)
        /// offset with a new string, NOT necessarily of the same
        /// length. Convenience method, equivalent to a delete followed by an
        /// insert. Throws a DOMException if the specified offset is beyond
        /// the end of the existing data.
        /// </summary>
        /// <param name="offset">The offset at which to begin replacing.</param>
        /// <param name="count">
        /// The number of characters to remove,
        /// interpreted as in the delete() method.
        /// </param>
        /// <param name="data">
        /// The new string to be inserted at offset in place of
        /// the removed data. Note that the entire string will
        /// be inserted -- the count parameter does not affect
        /// insertion, and the new data may be longer or shorter
        /// than the substring it replaces.
        /// </param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR if offset is negative or
        /// greater than length, or if count is negative
        /// </exception>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR if node is readonly</exception>
        public virtual void ReplaceData(int offset, int count, string data)
        {

            CoreDocumentImpl ownerDocument = OwnerDocumentImpl();

            // The read-only check is done by deleteData()
            // ***** This could be more efficient w/r/t Mutation Events,
            // specifically by aggregating DOMAttrModified and
            // DOMSubtreeModified. But mutation events are
            // underspecified; I don't feel compelled
            // to deal with it right now.
            if (ownerDocument.errorChecking && IsReadOnly) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                throw new DOMException(DOMException.NO_MODIFICATION_ALLOWED_ERR, msg);
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            //notify document
            ownerDocument.ReplacingData(this);

            // keep old value for document notification
            string oldvalue = this.data;

            InternalDeleteData(offset, count, true);
            InternalInsertData(offset, data, true);

            ownerDocument.ReplacedCharacterData(this, oldvalue, this.data);
        }

        /// <summary>
        /// Substring is more than a convenience function. In some
        /// implementations of the DOM, where the stored data may exceed the
        /// length that can be returned in a single string, the only way to
        /// read it all is to extract it in chunks via this method.
        /// </summary>
        /// <param name="offset">zero-based offset of first character to retrieve</param>
        /// <param name="count">
        /// number of characters to retrieve.
        ///   If the sum of offset and count exceeds the length, all characters
        ///   to end of data are returned.
        /// </param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR if offset is negative or
        /// greater than length, or if count is negative.
        /// </exception>
        /// <exception cref="DOMException">
        /// WSTRING_SIZE_ERR In some implementations,
        /// count may exceed the permitted length of strings. If so,
        /// substring() will throw this DOMException advising the user to
        /// instead retrieve the data in smaller chunks.
        /// </exception>
        public virtual string SubstringData(int offset, int count)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }

            int length = data.Length;
            if (count < 0 || offset < 0 || offset > length - 1) {
                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INDEX_SIZE_ERR", null);
                throw new DOMException(DOMException.INDEX_SIZE_ERR, msg);
            }

            int tailIndex = Math.Min(offset + count, length);

            return data.Substring(offset, tailIndex - offset);
        }

        // substringData(int,int):String
    }
}
