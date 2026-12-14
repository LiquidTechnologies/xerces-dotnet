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
// (org/w3c/dom/NameList.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>NameList</c> interface provides the abstraction of an ordered
    /// collection of parallel pairs of name and namespace values (which could be
    /// null values), without defining or constraining how this collection is
    /// implemented. The items in the <c>NameList</c> are accessible via an
    /// integral index, starting from 0.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface NameList
    {
        /// <summary>Returns the <c>index</c>th name item in the collection.</summary>
        /// <param name="index">Index into the collection.</param>
        /// <returns>
        /// The name at the <c>index</c>th position in the
        ///   <c>NameList</c>, or <c>null</c> if there is no name for
        ///   the specified index or if the index is out of range.
        /// </returns>
        string? GetName(int index);

        /// <summary>Returns the <c>index</c>th namespaceURI item in the collection.</summary>
        /// <param name="index">Index into the collection.</param>
        /// <returns>
        /// The namespace URI at the <c>index</c>th position in the
        ///   <c>NameList</c>, or <c>null</c> if there is no name for
        ///   the specified index or if the index is out of range.
        /// </returns>
        string? GetNamespaceURI(int index);

        /// <summary>
        /// The number of pairs (name and namespaceURI) in the list. The range of
        /// valid child node indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        int Length { get; }

        /// <summary>Test if a name is part of this <c>NameList</c>.</summary>
        /// <param name="str">The name to look for.</param>
        /// <returns>
        /// <c>true</c> if the name has been found,
        ///   <c>false</c> otherwise.
        /// </returns>
        bool Contains(string? str);

        /// <summary>
        /// Test if the pair namespaceURI/name is part of this
        /// <c>NameList</c>.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI to look for.</param>
        /// <param name="name">The name to look for.</param>
        /// <returns>
        /// <c>true</c> if the pair namespaceURI/name has been
        ///   found, <c>false</c> otherwise.
        /// </returns>
        bool ContainsNS(string? namespaceURI, string? name);
    }
}
