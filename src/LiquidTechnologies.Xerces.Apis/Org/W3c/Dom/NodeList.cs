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
// (org/w3c/dom/NodeList.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>NodeList</c> interface provides the abstraction of an ordered
    /// collection of nodes, without defining or constraining how this collection
    /// is implemented. <c>NodeList</c> objects in the DOM are live.
    /// The items in the <c>NodeList</c> are accessible via an integral
    /// index, starting from 0.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface NodeList
    {
        /// <summary>
        /// Returns the <c>index</c>th item in the collection. If
        /// <c>index</c> is greater than or equal to the number of nodes in
        /// the list, this returns <c>null</c>.
        /// </summary>
        /// <param name="index">Index into the collection.</param>
        /// <returns>
        /// The node at the <c>index</c>th position in the
        ///   <c>NodeList</c>, or <c>null</c> if that is not a valid
        ///   index.
        /// </returns>
        Node? Item(int index);

        /// <summary>
        /// The number of nodes in the list. The range of valid child node indices
        /// is 0 to <c>length-1</c> inclusive.
        /// </summary>
        int Length { get; }
    }
}
