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
// (org/w3c/dom/Text.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>Text</c> interface inherits from <c>CharacterData</c>
    /// and represents the textual content (termed <a href='http://www.w3.org/TR/2004/REC-xml-20040204#syntax'>character data</a> in XML) of an <c>Element</c> or <c>Attr</c>. If there is no
    /// markup inside an element's content, the text is contained in a single
    /// object implementing the <c>Text</c> interface that is the only
    /// child of the element. If there is markup, it is parsed into the
    /// information items (elements, comments, etc.) and <c>Text</c> nodes
    /// that form the list of children of the element.
    /// When a document is first made available via the DOM, there is only one
    /// <c>Text</c> node for each block of text. Users may create adjacent
    /// <c>Text</c> nodes that represent the contents of a given element
    /// without any intervening markup, but should be aware that there is no way
    /// to represent the separations between these nodes in XML or HTML, so they
    /// will not (in general) persist between DOM editing sessions. The
    /// <c>Node.normalize()</c> method merges any such adjacent
    /// <c>Text</c> objects into a single node for each block of text.
    ///  No lexical check is done on the content of a <c>Text</c> node
    /// and, depending on its position in the document, some characters must be
    /// escaped during serialization using character references; e.g. the
    /// characters "&lt;&amp;" if the textual content is part of an element or of
    /// an attribute, the character sequence "]]&gt;" when part of an element,
    /// the quotation mark character " or the apostrophe character ' when part of
    /// an attribute.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface Text : CharacterData
    {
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
        Text SplitText(int offset);

        /// <summary>
        /// Returns whether this text node contains <a href='http://www.w3.org/TR/2004/REC-xml-infoset-20040204#infoitem.character'>
        /// element content whitespace</a>, often abusively called "ignorable whitespace". The text node is
        /// determined to contain whitespace in element content during the load
        /// of the document or if validation occurs while using
        /// <c>Document.normalizeDocument()</c>.
        /// </summary>
        bool IsElementContentWhitespace { get; }

        /// <summary>
        /// Returns all text of <c>Text</c> nodes logically-adjacent text
        /// nodes to this node, concatenated in document order.
        /// <br>For instance, in the example below <c>wholeText</c> on the
        /// <c>Text</c> node that contains "bar" returns "barfoo", while on
        /// the <c>Text</c> node that contains "foo" it returns "barfoo".
        /// </summary>
        string WholeText { get; }

        /// <summary>
        /// Replaces the text of the current node and all logically-adjacent text
        /// nodes with the specified text. All logically-adjacent text nodes are
        /// removed including the current node unless it was the recipient of the
        /// replacement text.
        /// <br>This method returns the node which received the replacement text.
        /// The returned node is:
        /// <ul>
        /// <li><c>null</c>, when the replacement text is
        /// the empty string;
        /// </li>
        /// <li>the current node, except when the current node is
        /// read-only;
        /// </li>
        /// <li> a new <c>Text</c> node of the same type (
        /// <c>Text</c> or <c>CDATASection</c>) as the current node
        /// inserted at the location of the replacement.
        /// </li>
        /// </ul>
        /// <br>For instance, in the above example calling
        /// <c>replaceWholeText</c> on the <c>Text</c> node that
        /// contains "bar" with "yo" in argument results in the following:
        /// <br>Where the nodes to be removed are read-only descendants of an
        /// <c>EntityReference</c>, the <c>EntityReference</c> must
        /// be removed instead of the read-only nodes. If any
        /// <c>EntityReference</c> to be removed has descendants that are
        /// not <c>EntityReference</c>, <c>Text</c>, or
        /// <c>CDATASection</c> nodes, the <c>replaceWholeText</c>
        /// method must fail before performing any modification of the document,
        /// raising a <c>DOMException</c> with the code
        /// <c>NO_MODIFICATION_ALLOWED_ERR</c>.
        /// <br>For instance, in the example below calling
        /// <c>replaceWholeText</c> on the <c>Text</c> node that
        /// contains "bar" fails, because the <c>EntityReference</c> node
        /// "ent" contains an <c>Element</c> node which cannot be removed.
        /// </summary>
        /// <param name="content">The content of the replacing <c>Text</c> node.</param>
        /// <returns>The <c>Text</c> node created with the specified content.</returns>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if one of the <c>Text</c>
        ///   nodes being replaced is readonly.
        /// </exception>
        Text? ReplaceWholeText(string content);
    }
}
