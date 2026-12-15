/*
 * Copyright (c) 2009 World Wide Web Consortium,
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
// (org/w3c/dom/ElementTraversal.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>ElementTraversal</c> interface is a set of read-only attributes
    /// which allow an author to easily navigate between elements in a document.
    /// In conforming implementations of Element Traversal, all objects that
    /// implement <see cref="Element"/> must also implement the
    /// <c>ElementTraversal</c> interface. Four of the methods,
    /// <see cref="FirstElementChild"/>, <see cref="LastElementChild"/>,
    /// <see cref="PreviousElementSibling"/>, and <see cref="NextElementSibling"/>,
    /// each return a live reference to another element with the defined
    /// relationship to the current element, if the related element exists. The
    /// fifth method, <see cref="ChildElementCount"/>, exposes the number of child
    /// elements of an element, for preprocessing before navigation.
    /// See also the
    /// <a href='http://www.w3.org/TR/ElementTraversal/'><cite>Element Traversal Specification</cite></a>.
    /// </summary>
    public interface ElementTraversal
    {
        /// <summary>
        /// Returns the first child element node of this element. <c>null</c>
        /// if this element has no child elements.
        /// </summary>
        Element? FirstElementChild { get; }

        /// <summary>
        /// Returns the last child element node of this element. <c>null</c>
        /// if this element has no child elements.
        /// </summary>
        Element? LastElementChild { get; }

        /// <summary>
        /// Returns the previous sibling element node of this element.
        /// <c>null</c> if this element has no element sibling nodes that
        /// come before this one in the document tree.
        /// </summary>
        Element? PreviousElementSibling { get; }

        /// <summary>
        /// Returns the next sibling element node of this element.
        /// <c>null</c> if this element has no element sibling nodes that
        /// come after this one in the document tree.
        /// </summary>
        Element? NextElementSibling { get; }

        /// <summary>
        /// Returns the current number of element nodes that are children of this
        /// element. <c>0</c> if this element has no child nodes that are of
        /// <c>nodeType</c> <c>1</c>.
        /// </summary>
        int ChildElementCount { get; }
    }
}
