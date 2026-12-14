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
// (org/w3c/dom/ls/LSParserFilter.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// <c>LSParserFilter</c>s provide applications the ability to examine
    /// nodes as they are being constructed while parsing. As each node is
    /// examined, it may be modified or removed, or the entire parse may be
    /// terminated early.
    ///  At the time any of the filter methods are called by the parser, the
    /// owner Document and DOMImplementation objects exist and are accessible.
    /// The document element is never passed to the <c>LSParserFilter</c>
    /// methods, i.e. it is not possible to filter out the document element.
    /// <c>Document</c>, <c>DocumentType</c>, <c>Notation</c>,
    /// <c>Entity</c>, and <c>Attr</c> nodes are never passed to the
    /// <c>acceptNode</c> method on the filter. The child nodes of an
    /// <c>EntityReference</c> node are passed to the filter if the
    /// parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-entities'>
    /// entities</a>" is set to <c>false</c>. Note that, as described by the parameter "<a href='http://www.w3.org/TR/DOM-Level-3-Core/core.html#parameter-entities'>
    /// entities</a>", unexpanded entity reference nodes are never discarded and are always
    /// passed to the filter.
    ///  All validity checking while parsing a document occurs on the source
    /// document as it appears on the input stream, not on the DOM document as it
    /// is built in memory. With filters, the document in memory may be a subset
    /// of the document on the stream, and its validity may have been affected by
    /// the filtering.
    ///  All default attributes must be present on elements when the elements
    /// are passed to the filter methods. All other default content must be
    /// passed to the filter methods.
    ///  DOM applications must not raise exceptions in a filter. The effect of
    /// throwing exceptions from a filter is DOM implementation dependent.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public interface LSParserFilter
    {
        /// <summary>
        /// The parser will call this method after each <c>Element</c> start
        /// tag has been scanned, but before the remainder of the
        /// <c>Element</c> is processed. The intent is to allow the
        /// element, including any children, to be efficiently skipped. Note that
        /// only element nodes are passed to the <c>startElement</c>
        /// function.
        /// <br>The element node passed to <c>startElement</c> for filtering
        /// will include all of the Element's attributes, but none of the
        /// children nodes. The Element may not yet be in place in the document
        /// being constructed (it may not have a parent node.)
        /// <br>A <c>startElement</c> filter function may access or change
        /// the attributes for the Element. Changing Namespace declarations will
        /// have no effect on namespace resolution by the parser.
        /// <br>For efficiency, the Element node passed to the filter may not be
        /// the same one as is actually placed in the tree if the node is
        /// accepted. And the actual node (node object identity) may be reused
        /// during the process of reading in and filtering a document.
        /// </summary>
        /// <param name="elementArg">
        /// The newly encountered element. At the time this
        ///   method is called, the element is incomplete - it will have its
        ///   attributes, but no children.
        /// </param>
        /// <returns>
        /// <ul>
        /// <li> <c>FILTER_ACCEPT</c> if the <c>Element</c> should
        ///   be included in the DOM document being built.
        /// </li>
        /// <li>
        ///   <c>FILTER_REJECT</c> if the <c>Element</c> and all of
        ///   its children should be rejected.
        /// </li>
        /// <li> <c>FILTER_SKIP</c> if the
        ///   <c>Element</c> should be skipped. All of its children are
        ///   inserted in place of the skipped <c>Element</c> node.
        /// </li>
        /// <li>
        ///   <c>FILTER_INTERRUPT</c> if the filter wants to stop the
        ///   processing of the document. Interrupting the processing of the
        ///   document does no longer guarantee that the resulting DOM tree is
        ///   XML well-formed. The <c>Element</c> is rejected.
        /// </li>
        /// </ul> Returning
        ///   any other values will result in unspecified behavior.
        /// </returns>
        short StartElement(Element elementArg);

        /// <summary>
        /// This method will be called by the parser at the completion of the
        /// parsing of each node. The node and all of its descendants will exist
        /// and be complete. The parent node will also exist, although it may be
        /// incomplete, i.e. it may have additional children that have not yet
        /// been parsed. Attribute nodes are never passed to this function.
        /// <br>From within this method, the new node may be freely modified -
        /// children may be added or removed, text nodes modified, etc. The state
        /// of the rest of the document outside this node is not defined, and the
        /// affect of any attempt to navigate to, or to modify any other part of
        /// the document is undefined.
        /// <br>For validating parsers, the checks are made on the original
        /// document, before any modification by the filter. No validity checks
        /// are made on any document modifications made by the filter.
        /// <br>If this new node is rejected, the parser might reuse the new node
        /// and any of its descendants.
        /// </summary>
        /// <param name="nodeArg">
        /// The newly constructed element. At the time this method
        ///   is called, the element is complete - it has all of its children
        ///   (and their children, recursively) and attributes, and is attached
        ///   as a child to its parent.
        /// </param>
        /// <returns>
        /// <ul>
        /// <li> <c>FILTER_ACCEPT</c> if this <c>Node</c> should
        ///   be included in the DOM document being built.
        /// </li>
        /// <li>
        ///   <c>FILTER_REJECT</c> if the <c>Node</c> and all of its
        ///   children should be rejected.
        /// </li>
        /// <li> <c>FILTER_SKIP</c> if the
        ///   <c>Node</c> should be skipped and the <c>Node</c>
        ///   should be replaced by all the children of the <c>Node</c>.
        /// </li>
        /// <li>
        ///   <c>FILTER_INTERRUPT</c> if the filter wants to stop the
        ///   processing of the document. Interrupting the processing of the
        ///   document does no longer guarantee that the resulting DOM tree is
        ///   XML well-formed. The <c>Node</c> is accepted and will be the
        ///   last completely parsed node.
        /// </li>
        /// </ul>
        /// </returns>
        short AcceptNode(Node nodeArg);

        /// <summary>
        /// Tells the <c>LSParser</c> what types of nodes to show to the
        /// method <c>LSParserFilter.acceptNode</c>. If a node is not shown
        /// to the filter using this attribute, it is automatically included in
        /// the DOM document being built. See <c>NodeFilter</c> for
        /// definition of the constants. The constants <c>SHOW_ATTRIBUTE</c>
        /// , <c>SHOW_DOCUMENT</c>, <c>SHOW_DOCUMENT_TYPE</c>,
        /// <c>SHOW_NOTATION</c>, <c>SHOW_ENTITY</c>, and
        /// <c>SHOW_DOCUMENT_FRAGMENT</c> are meaningless here. Those nodes
        /// will never be passed to <c>LSParserFilter.acceptNode</c>.
        /// <br> The constants used here are defined in [<a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>DOM Level 2 Traversal and      Range</a>]
        /// .
        /// </summary>
        int WhatToShow { get; }
    }

    /// <summary>Constants of <see cref="LSParserFilter"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class LSParserFilterConstants
    {
        // Constants returned by startElement and acceptNode
        /// <summary>Accept the node.</summary>
        public const short FILTER_ACCEPT = 1;

        /// <summary>Reject the node and its children.</summary>
        public const short FILTER_REJECT = 2;

        /// <summary>
        /// Skip this single node. The children of this node will still be
        /// considered.
        /// </summary>
        public const short FILTER_SKIP = 3;

        /// <summary>Interrupt the normal processing of the document.</summary>
        public const short FILTER_INTERRUPT = 4;
    }
}
