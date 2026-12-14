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
// (org/w3c/dom/traversal/DocumentTraversal.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal
{
    /// <summary>
    /// <c>DocumentTraversal</c> contains methods that create
    /// <c>NodeIterators</c> and <c>TreeWalkers</c> to traverse a
    /// node and its children in document order (depth first, pre-order
    /// traversal, which is equivalent to the order in which the start tags occur
    /// in the text representation of the document). In DOMs which support the
    /// Traversal feature, <c>DocumentTraversal</c> will be implemented by
    /// the same objects that implement the Document interface.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>Document Object Model (DOM) Level 2 Traversal and Range Specification</a>.
    /// </summary>
    public interface DocumentTraversal
    {
        /// <summary>
        /// Create a new <c>NodeIterator</c> over the subtree rooted at the
        /// specified node.
        /// </summary>
        /// <param name="root">
        /// The node which will be iterated together with its
        ///   children. The <c>NodeIterator</c> is initially positioned
        ///   just before this node. The <c>whatToShow</c> flags and the
        ///   filter, if any, are not considered when setting this position. The
        ///   root must not be <c>null</c>.
        /// </param>
        /// <param name="whatToShow">
        /// This flag specifies which node types may appear in
        ///   the logical view of the tree presented by the
        ///   <c>NodeIterator</c>. See the description of
        ///   <c>NodeFilter</c> for the set of possible <c>SHOW_</c>
        ///   values.These flags can be combined using <c>OR</c>.
        /// </param>
        /// <param name="filter">
        /// The <c>NodeFilter</c> to be used with this
        ///   <c>NodeIterator</c>, or <c>null</c> to indicate no
        ///   filter.
        /// </param>
        /// <param name="entityReferenceExpansion">
        /// The value of this flag determines
        ///   whether entity reference nodes are expanded.
        /// </param>
        /// <returns>The newly created <c>NodeIterator</c>.</returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: Raised if the specified <c>root</c> is
        ///   <c>null</c>.
        /// </exception>
        NodeIterator CreateNodeIterator(Node root, int whatToShow, NodeFilter? filter, bool entityReferenceExpansion);

        /// <summary>
        /// Create a new <c>TreeWalker</c> over the subtree rooted at the
        /// specified node.
        /// </summary>
        /// <param name="root">
        /// The node which will serve as the <c>root</c> for the
        ///   <c>TreeWalker</c>. The <c>whatToShow</c> flags and the
        ///   <c>NodeFilter</c> are not considered when setting this value;
        ///   any node type will be accepted as the <c>root</c>. The
        ///   <c>currentNode</c> of the <c>TreeWalker</c> is
        ///   initialized to this node, whether or not it is visible. The
        ///   <c>root</c> functions as a stopping point for traversal
        ///   methods that look upward in the document structure, such as
        ///   <c>parentNode</c> and nextNode. The <c>root</c> must
        ///   not be <c>null</c>.
        /// </param>
        /// <param name="whatToShow">
        /// This flag specifies which node types may appear in
        ///   the logical view of the tree presented by the
        ///   <c>TreeWalker</c>. See the description of
        ///   <c>NodeFilter</c> for the set of possible <c>SHOW_</c>
        ///   values.These flags can be combined using <c>OR</c>.
        /// </param>
        /// <param name="filter">
        /// The <c>NodeFilter</c> to be used with this
        ///   <c>TreeWalker</c>, or <c>null</c> to indicate no filter.
        /// </param>
        /// <param name="entityReferenceExpansion">
        /// If this flag is false, the contents of
        ///   <c>EntityReference</c> nodes are not presented in the logical
        ///   view.
        /// </param>
        /// <returns>The newly created <c>TreeWalker</c>.</returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: Raised if the specified <c>root</c> is
        ///   <c>null</c>.
        /// </exception>
        TreeWalker CreateTreeWalker(Node root, int whatToShow, NodeFilter? filter, bool entityReferenceExpansion);
    }
}
