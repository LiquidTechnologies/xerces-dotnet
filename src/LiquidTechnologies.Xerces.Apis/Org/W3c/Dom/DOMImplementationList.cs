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
// (org/w3c/dom/DOMImplementationList.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>DOMImplementationList</c> interface provides the abstraction
    /// of an ordered collection of DOM implementations, without defining or
    /// constraining how this collection is implemented. The items in the
    /// <c>DOMImplementationList</c> are accessible via an integral index,
    /// starting from 0.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DOMImplementationList
    {
        /// <summary>
        /// Returns the <c>index</c>th item in the collection. If
        /// <c>index</c> is greater than or equal to the number of
        /// <c>DOMImplementation</c>s in the list, this returns
        /// <c>null</c>.
        /// </summary>
        /// <param name="index">Index into the collection.</param>
        /// <returns>
        /// The <c>DOMImplementation</c> at the <c>index</c>
        ///   th position in the <c>DOMImplementationList</c>, or
        ///   <c>null</c> if that is not a valid index.
        /// </returns>
        DOMImplementation? Item(int index);

        /// <summary>
        /// The number of <c>DOMImplementation</c>s in the list. The range
        /// of valid child node indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        int Length { get; }
    }
}
