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
// (org/w3c/dom/traversal/NodeIterator.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal
{
    /// <summary>
    /// <c>NodeIterators</c> are used to step through a set of nodes, e.g.
    /// the set of nodes in a <c>NodeList</c>, the document subtree
    /// governed by a particular <c>Node</c>, the results of a query, or
    /// any other set of nodes. The set of nodes to be iterated is determined by
    /// the implementation of the <c>NodeIterator</c>. DOM Level 2
    /// specifies a single <c>NodeIterator</c> implementation for
    /// document-order traversal of a document subtree. Instances of these
    /// <c>NodeIterators</c> are created by calling
    /// <c>DocumentTraversal</c><c>.createNodeIterator()</c>.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>Document Object Model (DOM) Level 2 Traversal and Range Specification</a>.
    /// </summary>
    public interface NodeIterator
    {
        /// <summary>
        /// The root node of the <c>NodeIterator</c>, as specified when it
        /// was created.
        /// </summary>
        Node Root { get; }

        /// <summary>
        /// This attribute determines which node types are presented via the
        /// <c>NodeIterator</c>. The available set of constants is defined
        /// in the <c>NodeFilter</c> interface.  Nodes not accepted by
        /// <c>whatToShow</c> will be skipped, but their children may still
        /// be considered. Note that this skip takes precedence over the filter,
        /// if any.
        /// </summary>
        int WhatToShow { get; }

        /// <summary>The <c>NodeFilter</c> used to screen nodes.</summary>
        NodeFilter? Filter { get; }

        /// <summary>
        /// The value of this flag determines whether the children of entity
        /// reference nodes are visible to the <c>NodeIterator</c>. If
        /// false, these children  and their descendants will be rejected. Note
        /// that this rejection takes precedence over <c>whatToShow</c> and
        /// the filter. Also note that this is currently the only situation where
        /// <c>NodeIterators</c> may reject a complete subtree rather than
        /// skipping individual nodes.
        /// <br>
        /// <br> To produce a view of the document that has entity references
        /// expanded and does not expose the entity reference node itself, use
        /// the <c>whatToShow</c> flags to hide the entity reference node
        /// and set <c>expandEntityReferences</c> to true when creating the
        /// <c>NodeIterator</c>. To produce a view of the document that has
        /// entity reference nodes but no entity expansion, use the
        /// <c>whatToShow</c> flags to show the entity reference node and
        /// set <c>expandEntityReferences</c> to false.
        /// </summary>
        bool ExpandEntityReferences { get; }

        /// <summary>
        /// Returns the next node in the set and advances the position of the
        /// <c>NodeIterator</c> in the set. After a
        /// <c>NodeIterator</c> is created, the first call to
        /// <c>nextNode()</c> returns the first node in the set.
        /// </summary>
        /// <returns>
        /// The next <c>Node</c> in the set being iterated over, or
        ///   <c>null</c> if there are no more members in that set.
        /// </returns>
        /// <exception cref="DOMException">
        /// INVALID_STATE_ERR: Raised if this method is called after the
        ///   <c>detach</c> method was invoked.
        /// </exception>
        Node? NextNode();

        /// <summary>
        /// Returns the previous node in the set and moves the position of the
        /// <c>NodeIterator</c> backwards in the set.
        /// </summary>
        /// <returns>
        /// The previous <c>Node</c> in the set being iterated over,
        ///   or <c>null</c> if there are no more members in that set.
        /// </returns>
        /// <exception cref="DOMException">
        /// INVALID_STATE_ERR: Raised if this method is called after the
        ///   <c>detach</c> method was invoked.
        /// </exception>
        Node? PreviousNode();

        /// <summary>
        /// Detaches the <c>NodeIterator</c> from the set which it iterated
        /// over, releasing any computational resources and placing the
        /// <c>NodeIterator</c> in the INVALID state. After
        /// <c>detach</c> has been invoked, calls to <c>nextNode</c>
        /// or <c>previousNode</c> will raise the exception
        /// INVALID_STATE_ERR.
        /// </summary>
        void Detach();
    }
}
