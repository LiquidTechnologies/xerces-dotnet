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
// (org/w3c/dom/traversal/TreeWalker.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal
{
    /// <summary>
    /// <c>TreeWalker</c> objects are used to navigate a document tree or
    /// subtree using the view of the document defined by their
    /// <c>whatToShow</c> flags and filter (if any). Any function which
    /// performs navigation using a <c>TreeWalker</c> will automatically
    /// support any view defined by a <c>TreeWalker</c>.
    /// Omitting nodes from the logical view of a subtree can result in a
    /// structure that is substantially different from the same subtree in the
    /// complete, unfiltered document. Nodes that are siblings in the
    /// <c>TreeWalker</c> view may be children of different, widely
    /// separated nodes in the original view. For instance, consider a
    /// <c>NodeFilter</c> that skips all nodes except for Text nodes and
    /// the root node of a document. In the logical view that results, all text
    /// nodes will be siblings and appear as direct children of the root node, no
    /// matter how deeply nested the structure of the original document.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>Document Object Model (DOM) Level 2 Traversal and Range Specification</a>.
    /// </summary>
    public interface TreeWalker
    {
        /// <summary>
        /// The <c>root</c> node of the <c>TreeWalker</c>, as specified
        /// when it was created.
        /// </summary>
        Node Root { get; }

        /// <summary>
        /// This attribute determines which node types are presented via the
        /// <c>TreeWalker</c>. The available set of constants is defined in
        /// the <c>NodeFilter</c> interface.  Nodes not accepted by
        /// <c>whatToShow</c> will be skipped, but their children may still
        /// be considered. Note that this skip takes precedence over the filter,
        /// if any.
        /// </summary>
        int WhatToShow { get; }

        /// <summary>The filter used to screen nodes.</summary>
        NodeFilter? Filter { get; }

        /// <summary>
        /// The value of this flag determines whether the children of entity
        /// reference nodes are visible to the <c>TreeWalker</c>. If false,
        /// these children  and their descendants will be rejected. Note that
        /// this rejection takes precedence over <c>whatToShow</c> and the
        /// filter, if any.
        /// <br> To produce a view of the document that has entity references
        /// expanded and does not expose the entity reference node itself, use
        /// the <c>whatToShow</c> flags to hide the entity reference node
        /// and set <c>expandEntityReferences</c> to true when creating the
        /// <c>TreeWalker</c>. To produce a view of the document that has
        /// entity reference nodes but no entity expansion, use the
        /// <c>whatToShow</c> flags to show the entity reference node and
        /// set <c>expandEntityReferences</c> to false.
        /// </summary>
        bool ExpandEntityReferences { get; }

        /// <summary>
        /// The node at which the <c>TreeWalker</c> is currently positioned.
        /// <br>Alterations to the DOM tree may cause the current node to no longer
        /// be accepted by the <c>TreeWalker</c>'s associated filter.
        /// <c>currentNode</c> may also be explicitly set to any node,
        /// whether or not it is within the subtree specified by the
        /// <c>root</c> node or would be accepted by the filter and
        /// <c>whatToShow</c> flags. Further traversal occurs relative to
        /// <c>currentNode</c> even if it is not part of the current view,
        /// by applying the filters in the requested direction; if no traversal
        /// is possible, <c>currentNode</c> is not changed.
        /// </summary>
        Node CurrentNode { get; set; }

        /// <summary>
        /// Moves to and returns the closest visible ancestor node of the current
        /// node. If the search for <c>parentNode</c> attempts to step
        /// upward from the <c>TreeWalker</c>'s <c>root</c> node, or
        /// if it fails to find a visible ancestor node, this method retains the
        /// current position and returns <c>null</c>.
        /// </summary>
        /// <returns>
        /// The new parent node, or <c>null</c> if the current node
        ///   has no parent  in the <c>TreeWalker</c>'s logical view.
        /// </returns>
        Node? ParentNode();

        /// <summary>
        /// Moves the <c>TreeWalker</c> to the first visible child of the
        /// current node, and returns the new node. If the current node has no
        /// visible children, returns <c>null</c>, and retains the current
        /// node.
        /// </summary>
        /// <returns>
        /// The new node, or <c>null</c> if the current node has no
        ///   visible children  in the <c>TreeWalker</c>'s logical view.
        /// </returns>
        Node? FirstChild();

        /// <summary>
        /// Moves the <c>TreeWalker</c> to the last visible child of the
        /// current node, and returns the new node. If the current node has no
        /// visible children, returns <c>null</c>, and retains the current
        /// node.
        /// </summary>
        /// <returns>
        /// The new node, or <c>null</c> if the current node has no
        ///   children  in the <c>TreeWalker</c>'s logical view.
        /// </returns>
        Node? LastChild();

        /// <summary>
        /// Moves the <c>TreeWalker</c> to the previous sibling of the
        /// current node, and returns the new node. If the current node has no
        /// visible previous sibling, returns <c>null</c>, and retains the
        /// current node.
        /// </summary>
        /// <returns>
        /// The new node, or <c>null</c> if the current node has no
        ///   previous sibling.  in the <c>TreeWalker</c>'s logical view.
        /// </returns>
        Node? PreviousSibling();

        /// <summary>
        /// Moves the <c>TreeWalker</c> to the next sibling of the current
        /// node, and returns the new node. If the current node has no visible
        /// next sibling, returns <c>null</c>, and retains the current node.
        /// </summary>
        /// <returns>
        /// The new node, or <c>null</c> if the current node has no
        ///   next sibling.  in the <c>TreeWalker</c>'s logical view.
        /// </returns>
        Node? NextSibling();

        /// <summary>
        /// Moves the <c>TreeWalker</c> to the previous visible node in
        /// document order relative to the current node, and returns the new
        /// node. If the current node has no previous node,  or if the search for
        /// <c>previousNode</c> attempts to step upward from the
        /// <c>TreeWalker</c>'s <c>root</c> node,  returns
        /// <c>null</c>, and retains the current node.
        /// </summary>
        /// <returns>
        /// The new node, or <c>null</c> if the current node has no
        ///   previous node  in the <c>TreeWalker</c>'s logical view.
        /// </returns>
        Node? PreviousNode();

        /// <summary>
        /// Moves the <c>TreeWalker</c> to the next visible node in document
        /// order relative to the current node, and returns the new node. If the
        /// current node has no next node, or if the search for nextNode attempts
        /// to step upward from the <c>TreeWalker</c>'s <c>root</c>
        /// node, returns <c>null</c>, and retains the current node.
        /// </summary>
        /// <returns>
        /// The new node, or <c>null</c> if the current node has no
        ///   next node  in the <c>TreeWalker</c>'s logical view.
        /// </returns>
        Node? NextNode();
    }
}
