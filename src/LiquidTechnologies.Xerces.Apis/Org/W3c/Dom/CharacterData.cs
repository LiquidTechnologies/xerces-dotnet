/*
 * Copyright (c) 2004 World Wide Web Consortium,
 *
 * (Massachusetts Institute of Technology, European Research Consortium for
 * Informatics and Mathematics, Keio University). All Rights Reserved. This
 * work is distributed under the W3C(r) Software License [1] in the hope that
 * it will be useful, but WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
 *
 * [1] http://www.w3.org/Consortium/Legal/2002/copyright-software-20021231
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/CharacterData.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>CharacterData</c> interface extends Node with a set of
    /// attributes and methods for accessing character data in the DOM. For
    /// clarity this set is defined here rather than on each object that uses
    /// these attributes and methods. No DOM objects correspond directly to
    /// <c>CharacterData</c>, though <c>Text</c> and others do
    /// inherit the interface from it. All <c>offsets</c> in this interface
    /// start from <c>0</c>.
    /// As explained in the <c>DOMString</c> interface, text strings in
    /// the DOM are represented in UTF-16, i.e. as a sequence of 16-bit units. In
    /// the following, the term 16-bit units is used whenever necessary to
    /// indicate that indexing on CharacterData is done in 16-bit units.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface CharacterData : Node
    {
        /// <summary>
        /// The character data of the node that implements this interface. The DOM
        /// implementation may not put arbitrary limits on the amount of data
        /// that may be stored in a <c>CharacterData</c> node. However,
        /// implementation limits may mean that the entirety of a node's data may
        /// not fit into a single <c>DOMString</c>. In such cases, the user
        /// may call <c>substringData</c> to retrieve the data in
        /// appropriately sized pieces.
        /// </summary>
        /// <exception cref="DOMException">
        /// DOMSTRING_SIZE_ERR: Raised when it would return more characters than
        ///   fit in a <c>DOMString</c> variable on the implementation
        ///   platform.
        /// </exception>
        string Data { get; set; }

        /// <summary>
        /// The number of 16-bit units that are available through <c>data</c>
        /// and the <c>substringData</c> method below. This may have the
        /// value zero, i.e., <c>CharacterData</c> nodes may be empty.
        /// </summary>
        int Length { get; }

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
        string SubstringData(int offset, int count);

        /// <summary>
        /// Append the string to the end of the character data of the node. Upon
        /// success, <c>data</c> provides access to the concatenation of
        /// <c>data</c> and the <c>DOMString</c> specified.
        /// </summary>
        /// <param name="arg">The <c>DOMString</c> to append.</param>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.</exception>
        void AppendData(string arg);

        /// <summary>Insert a string at the specified 16-bit unit offset.</summary>
        /// <param name="offset">The character offset at which to insert.</param>
        /// <param name="arg">The <c>DOMString</c> to insert.</param>
        /// <exception cref="DOMException">
        /// INDEX_SIZE_ERR: Raised if the specified <c>offset</c> is
        ///   negative or greater than the number of 16-bit units in
        ///   <c>data</c>.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        /// </exception>
        void InsertData(int offset, string arg);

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
        void DeleteData(int offset, int count);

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
        void ReplaceData(int offset, int count, string arg);
    }
}
