/*
 * Copyright (c) 2000 World Wide Web Consortium,
 * (Massachusetts Institute of Technology, Institut National de
 * Recherche en Informatique et en Automatique, Keio University). All
 * Rights Reserved. This program is distributed under the W3C's Software
 * Intellectual Property License. This program is distributed in the
 * hope that it will be useful, but WITHOUT ANY WARRANTY; without even
 * the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR
 * PURPOSE.
 * See W3C License http://www.w3.org/Consortium/Legal/ for more details.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/traversal/NodeFilter.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal
{
    /// <summary>
    /// Filters are objects that know how to "filter out" nodes. If a
    /// <c>NodeIterator</c> or <c>TreeWalker</c> is given a
    /// <c>NodeFilter</c>, it applies the filter before it returns the next
    /// node. If the filter says to accept the node, the traversal logic returns
    /// it; otherwise, traversal looks for the next node and pretends that the
    /// node that was rejected was not there.
    /// The DOM does not provide any filters. <c>NodeFilter</c> is just an
    /// interface that users can implement to provide their own filters.
    /// <c>NodeFilters</c> do not need to know how to traverse from node
    /// to node, nor do they need to know anything about the data structure that
    /// is being traversed. This makes it very easy to write filters, since the
    /// only thing they have to know how to do is evaluate a single node. One
    /// filter may be used with a number of different kinds of traversals,
    /// encouraging code reuse.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>Document Object Model (DOM) Level 2 Traversal and Range Specification</a>.
    /// </summary>
    public interface NodeFilter
    {
        /// <summary>
        /// Test whether a specified node is visible in the logical view of a
        /// <c>TreeWalker</c> or <c>NodeIterator</c>. This function
        /// will be called by the implementation of <c>TreeWalker</c> and
        /// <c>NodeIterator</c>; it is not normally called directly from
        /// user code. (Though you could do so if you wanted to use the same
        /// filter to guide your own application logic.)
        /// </summary>
        /// <param name="n">The node to check to see if it passes the filter or not.</param>
        /// <returns>
        /// A constant to determine whether the node is accepted,
        ///   rejected, or skipped, as defined above.
        /// </returns>
        short AcceptNode(Node n);
    }

    /// <summary>Constants of <see cref="NodeFilter"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class NodeFilterConstants
    {
        // Constants returned by acceptNode
        /// <summary>
        /// Accept the node. Navigation methods defined for
        /// <c>NodeIterator</c> or <c>TreeWalker</c> will return this
        /// node.
        /// </summary>
        public const short FILTER_ACCEPT = 1;

        /// <summary>
        /// Reject the node. Navigation methods defined for
        /// <c>NodeIterator</c> or <c>TreeWalker</c> will not return
        /// this node. For <c>TreeWalker</c>, the children of this node
        /// will also be rejected. <c>NodeIterators</c> treat this as a
        /// synonym for <c>FILTER_SKIP</c>.
        /// </summary>
        public const short FILTER_REJECT = 2;

        /// <summary>
        /// Skip this single node. Navigation methods defined for
        /// <c>NodeIterator</c> or <c>TreeWalker</c> will not return
        /// this node. For both <c>NodeIterator</c> and
        /// <c>TreeWalker</c>, the children of this node will still be
        /// considered.
        /// </summary>
        public const short FILTER_SKIP = 3;

        // Constants for whatToShow
        /// <summary>Show all <c>Nodes</c>.</summary>
        public const int SHOW_ALL = unchecked((int)0xFFFFFFFF);

        /// <summary>Show <c>Element</c> nodes.</summary>
        public const int SHOW_ELEMENT = 0x00000001;

        /// <summary>
        /// Show <c>Attr</c> nodes. This is meaningful only when creating an
        /// <c>NodeIterator</c> or <c>TreeWalker</c> with an
        /// attribute node as its <c>root</c>; in this case, it means that
        /// the attribute node will appear in the first position of the iteration
        /// or traversal. Since attributes are never children of other nodes,
        /// they do not appear when traversing over the document tree.
        /// </summary>
        public const int SHOW_ATTRIBUTE = 0x00000002;

        /// <summary>Show <c>Text</c> nodes.</summary>
        public const int SHOW_TEXT = 0x00000004;

        /// <summary>Show <c>CDATASection</c> nodes.</summary>
        public const int SHOW_CDATA_SECTION = 0x00000008;

        /// <summary>Show <c>EntityReference</c> nodes.</summary>
        public const int SHOW_ENTITY_REFERENCE = 0x00000010;

        /// <summary>
        /// Show <c>Entity</c> nodes. This is meaningful only when creating
        /// an <c>NodeIterator</c> or <c>TreeWalker</c> with an
        /// <c>Entity</c> node as its <c>root</c>; in this case, it
        /// means that the <c>Entity</c> node will appear in the first
        /// position of the traversal. Since entities are not part of the
        /// document tree, they do not appear when traversing over the document
        /// tree.
        /// </summary>
        public const int SHOW_ENTITY = 0x00000020;

        /// <summary>Show <c>ProcessingInstruction</c> nodes.</summary>
        public const int SHOW_PROCESSING_INSTRUCTION = 0x00000040;

        /// <summary>Show <c>Comment</c> nodes.</summary>
        public const int SHOW_COMMENT = 0x00000080;

        /// <summary>Show <c>Document</c> nodes.</summary>
        public const int SHOW_DOCUMENT = 0x00000100;

        /// <summary>Show <c>DocumentType</c> nodes.</summary>
        public const int SHOW_DOCUMENT_TYPE = 0x00000200;

        /// <summary>Show <c>DocumentFragment</c> nodes.</summary>
        public const int SHOW_DOCUMENT_FRAGMENT = 0x00000400;

        /// <summary>
        /// Show <c>Notation</c> nodes. This is meaningful only when creating
        /// an <c>NodeIterator</c> or <c>TreeWalker</c> with a
        /// <c>Notation</c> node as its <c>root</c>; in this case, it
        /// means that the <c>Notation</c> node will appear in the first
        /// position of the traversal. Since notations are not part of the
        /// document tree, they do not appear when traversing over the document
        /// tree.
        /// </summary>
        public const int SHOW_NOTATION = 0x00000800;
    }
}
