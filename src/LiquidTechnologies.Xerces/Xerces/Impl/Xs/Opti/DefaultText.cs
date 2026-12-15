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
// (org/apache/xerces/impl/xs/opti/DefaultText.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    /// <summary>
    /// The <c>Text</c> interface inherits from <c>CharacterData</c>
    /// and represents the textual content (termed character data in XML) of an
    /// <c>Element</c> or <c>Attr</c>. If there is no markup inside
    /// an element's content, the text is contained in a single object
    /// implementing the <c>Text</c> interface that is the only child of
    /// the element. If there is markup, it is parsed into the information items
    /// (elements, comments, etc.) and <c>Text</c> nodes that form the list
    /// of children of the element.
    /// When a document is first made available via the DOM, there is only one
    /// <c>Text</c> node for each block of text. Users may create adjacent
    /// <c>Text</c> nodes that represent the contents of a given element
    /// without any intervening markup, but should be aware that there is no way
    /// to represent the separations between these nodes in XML or HTML, so they
    /// will not (in general) persist between DOM editing sessions. The
    /// <c>normalize()</c> method on <c>Node</c> merges any such
    /// adjacent <c>Text</c> objects into a single node for each block of
    /// text.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Core-20001113'>Document Object Model (DOM) Level 2 Core Specification</a>.
    ///
    /// This is an empty implementation.
    /// </summary>
    public class DefaultText : NodeImpl, Text
    {
        // CharacterData methods
        /// <summary>
        /// The character data of the node that implements this interface. The DOM
        /// implementation may not put arbitrary limits on the amount of data
        /// that may be stored in a <c>CharacterData</c> node. However,
        /// implementation limits may mean that the entirety of a node's data may
        /// not fit into a single <c>DOMString</c>. In such cases, the user
        /// may call <c>substringData</c> to retrieve the data in
        /// appropriately sized pieces.
        /// </summary>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised when the node is readonly.</exception>
        /// <exception cref="DOMException">
        /// DOMSTRING_SIZE_ERR: Raised when it would return more characters than
        ///   fit in a <c>DOMString</c> variable on the implementation
        ///   platform.
        /// </exception>
        public virtual string Data
        {
            get
            {
                return null;
            }
            // <summary>
            // The character data of the node that implements this interface. The DOM
            // implementation may not put arbitrary limits on the amount of data
            // that may be stored in a <c>CharacterData</c> node. However,
            // implementation limits may mean that the entirety of a node's data may
            // not fit into a single <c>DOMString</c>. In such cases, the user
            // may call <c>substringData</c> to retrieve the data in
            // appropriately sized pieces.
            // </summary>
            // <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised when the node is readonly.</exception>
            // <exception cref="DOMException">
            // DOMSTRING_SIZE_ERR: Raised when it would return more characters than
            //   fit in a <c>DOMString</c> variable on the implementation
            //   platform.
            // </exception>
            set
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        /// <summary>
        /// The number of 16-bit units that are available through <c>data</c>
        /// and the <c>substringData</c> method below. This may have the
        /// value zero, i.e., <c>CharacterData</c> nodes may be empty.
        /// </summary>
        public virtual int Length
        {
            get
            {
                return 0;
            }
        }

        /// <summary>Extracts a range of data from the node.</summary>
        /// <param name="offset">Start offset of substring to extract.</param>
        /// <param name="count">The number of 16-bit units to extract.</param>
        /// <returns>
        /// The specified substring. If the sum of <c>offset</c> and
        ///   <c>count</c> exceeds the <c>length</c>, then all 16-bit
        ///   units to the end of the data are returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR: Raised if the specified <c>offset</c> is
        ///   negative or greater than the number of 16-bit units in
        ///   <c>data</c>, or if the specified <c>count</c> is
        ///   negative.
        ///   <br>DOMSTRING_SIZE_ERR: Raised if the specified range of text does
        ///   not fit into a <c>DOMString</c>.
        /// </exception>
        public virtual string SubstringData(int offset, int count)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        /// <summary>
        /// Append the string to the end of the character data of the node. Upon
        /// success, <c>data</c> provides access to the concatenation of
        /// <c>data</c> and the <c>DOMString</c> specified.
        /// </summary>
        /// <param name="arg">The <c>DOMString</c> to append.</param>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.</exception>
        public virtual void AppendData(string arg)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        /// <summary>Insert a string at the specified 16-bit unit offset.</summary>
        /// <param name="offset">The character offset at which to insert.</param>
        /// <param name="arg">The <c>DOMString</c> to insert.</param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR: Raised if the specified <c>offset</c> is
        ///   negative or greater than the number of 16-bit units in
        ///   <c>data</c>.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        /// </exception>
        public virtual void InsertData(int offset, string arg)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        /// <summary>
        /// Remove a range of 16-bit units from the node. Upon success,
        /// <c>data</c> and <c>length</c> reflect the change.
        /// </summary>
        /// <param name="offset">The offset from which to start removing.</param>
        /// <param name="count">
        /// The number of 16-bit units to delete. If the sum of
        ///   <c>offset</c> and <c>count</c> exceeds
        ///   <c>length</c> then all 16-bit units from <c>offset</c>
        ///   to the end of the data are deleted.
        /// </param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR: Raised if the specified <c>offset</c> is
        ///   negative or greater than the number of 16-bit units in
        ///   <c>data</c>, or if the specified <c>count</c> is
        ///   negative.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        /// </exception>
        public virtual void DeleteData(int offset, int count)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        /// <summary>
        /// Replace the characters starting at the specified 16-bit unit offset
        /// with the specified string.
        /// </summary>
        /// <param name="offset">The offset from which to start replacing.</param>
        /// <param name="count">
        /// The number of 16-bit units to replace. If the sum of
        ///   <c>offset</c> and <c>count</c> exceeds
        ///   <c>length</c>, then all 16-bit units to the end of the data
        ///   are replaced; (i.e., the effect is the same as a <c>remove</c>
        ///    method call with the same range, followed by an <c>append</c>
        ///    method invocation).
        /// </param>
        /// <param name="arg">
        /// The <c>DOMString</c> with which the range must be
        ///   replaced.
        /// </param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR: Raised if the specified <c>offset</c> is
        ///   negative or greater than the number of 16-bit units in
        ///   <c>data</c>, or if the specified <c>count</c> is
        ///   negative.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        /// </exception>
        public virtual void ReplaceData(int offset, int count, string arg)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        // Text node methods
        /// <summary>
        /// Breaks this node into two nodes at the specified <c>offset</c>,
        /// keeping both in the tree as siblings. After being split, this node
        /// will contain all the content up to the <c>offset</c> point. A
        /// new node of the same type, which contains all the content at and
        /// after the <c>offset</c> point, is returned. If the original
        /// node had a parent node, the new node is inserted as the next sibling
        /// of the original node. When the <c>offset</c> is equal to the
        /// length of this node, the new node has no data.
        /// </summary>
        /// <param name="offset">
        /// The 16-bit unit offset at which to split, starting from
        ///   <c>0</c>.
        /// </param>
        /// <returns>The new node, of the same type as this node.</returns>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR: Raised if the specified offset is negative or greater
        ///   than the number of 16-bit units in <c>data</c>.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        /// </exception>
        public virtual Text SplitText(int offset)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        /// <summary>DOM Level 3 CR</summary>
        public virtual bool IsElementContentWhitespace
        {
            get
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        public virtual string WholeText
        {
            get
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        public virtual Text ReplaceWholeText(string content)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }
    }
}
