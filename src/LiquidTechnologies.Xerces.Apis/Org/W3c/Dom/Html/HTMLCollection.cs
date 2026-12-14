/*
 * Copyright (c) 1998 World Wide Web Consortium, (Massachusetts Institute of
 * Technology, Institut National de Recherche en Informatique et en
 * Automatique, Keio University).
 * All Rights Reserved. http://www.w3.org/Consortium/Legal/
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/html/HTMLCollection.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Html
{
    /// <summary>
    /// An <c>HTMLCollection</c> is a list of nodes. An individual nodemay be
    /// accessed by either ordinal index or the node's<c>name</c> or
    /// <c>id</c> attributes. Note:Collections in the HTML DOM are assumed
    /// to be live meaningthat they are automatically updated when the underlying
    /// document ischanged.
    /// </summary>
    public interface HTMLCollection
    {
        /// <summary>This attribute specifies the length or size of the list.</summary>
        int Length { get; }

        /// <summary>
        /// This method retrieves a node specified by ordinal index. Nodes are
        /// numbered in tree order (depth-first traversal order).
        /// </summary>
        /// <param name="index">The index of the node to be fetched. The index origin is 0.</param>
        /// <returns>
        /// The <c>Node</c> at the corresponding position upon success.
        ///   A value of <c>null</c> is returned if the index is out of range.
        /// </returns>
        Node? Item(int index);

        /// <summary>
        /// This method retrieves a <c>Node</c> using a name. It first searches
        /// for a <c>Node</c> with a matching <c>id</c> attribute. If it
        /// doesn't find one, it then searches for a <c>Node</c> with a
        /// matching <c>name</c> attribute, but only on those elements that
        /// are allowed a name attribute.
        /// </summary>
        /// <param name="name">The name of the <c>Node</c> to be fetched.</param>
        /// <returns>
        /// The <c>Node</c> with a <c>name</c> or <c>id</c>
        ///   attribute whose value corresponds to the specified string. Upon
        ///   failure (e.g., no node with this name exists), returns
        ///   <c>null</c>.
        /// </returns>
        Node? NamedItem(string name);
    }
}
