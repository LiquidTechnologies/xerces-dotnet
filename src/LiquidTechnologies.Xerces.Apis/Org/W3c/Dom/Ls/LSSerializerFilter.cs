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
// (org/w3c/dom/ls/LSSerializerFilter.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal.NodeFilterConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// <c>LSSerializerFilter</c>s provide applications the ability to
    /// examine nodes as they are being serialized and decide what nodes should
    /// be serialized or not. The <c>LSSerializerFilter</c> interface is
    /// based on the <c>NodeFilter</c> interface defined in [<a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>DOM Level 2 Traversal and      Range</a>]
    /// .
    ///  <c>Document</c>, <c>DocumentType</c>,
    /// <c>DocumentFragment</c>, <c>Notation</c>, <c>Entity</c>
    /// , and children of <c>Attr</c> nodes are not passed to the filter.
    /// The child nodes of an <c>EntityReference</c> node are only passed
    /// to the filter if the <c>EntityReference</c> node is skipped by the
    /// method <c>LSParserFilter.acceptNode()</c>.
    ///  When serializing an <c>Element</c>, the element is passed to the
    /// filter before any of its attributes are passed to the filter. Namespace
    /// declaration attributes, and default attributes (except in the case when "
    /// discard-default-content" is set to <c>false</c>), are never passed
    /// to the filter.
    ///  The result of any attempt to modify a node passed to a
    /// <c>LSSerializerFilter</c> is implementation dependent.
    ///  DOM applications must not raise exceptions in a filter. The effect of
    /// throwing exceptions from a filter is DOM implementation dependent.
    ///  For efficiency, a node passed to the filter may not be the same as the
    /// one that is actually in the tree. And the actual node (node object
    /// identity) may be reused during the process of filtering and serializing a
    /// document.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public interface LSSerializerFilter : NodeFilter
    {
        /// <summary>
        /// Tells the <c>LSSerializer</c> what types of nodes to show to the
        /// filter. If a node is not shown to the filter using this attribute, it
        /// is automatically serialized. See <c>NodeFilter</c> for
        /// definition of the constants. The constants <c>SHOW_DOCUMENT</c>
        /// , <c>SHOW_DOCUMENT_TYPE</c>, <c>SHOW_DOCUMENT_FRAGMENT</c>
        /// , <c>SHOW_NOTATION</c>, and <c>SHOW_ENTITY</c> are
        /// meaningless here, such nodes will never be passed to a
        /// <c>LSSerializerFilter</c>.
        /// <br> Unlike [<a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>DOM Level 2 Traversal and      Range</a>]
        /// , the <c>SHOW_ATTRIBUTE</c> constant indicates that the
        /// <c>Attr</c> nodes are shown and passed to the filter.
        /// <br> The constants used here are defined in [<a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>DOM Level 2 Traversal and      Range</a>]
        /// .
        /// </summary>
        int WhatToShow { get; }
    }
}
