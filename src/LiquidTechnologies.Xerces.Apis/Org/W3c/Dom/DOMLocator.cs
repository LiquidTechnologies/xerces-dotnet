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
// (org/w3c/dom/DOMLocator.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// <c>DOMLocator</c> is an interface that describes a location (e.g.
    /// where an error occurred).
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DOMLocator
    {
        /// <summary>
        /// The line number this locator is pointing to, or <c>-1</c> if
        /// there is no column number available.
        /// </summary>
        int LineNumber { get; }

        /// <summary>
        /// The column number this locator is pointing to, or <c>-1</c> if
        /// there is no column number available.
        /// </summary>
        int ColumnNumber { get; }

        /// <summary>
        /// The byte offset into the input source this locator is pointing to or
        /// <c>-1</c> if there is no byte offset available.
        /// </summary>
        int ByteOffset { get; }

        /// <summary>
        /// The UTF-16, as defined in [Unicode] and Amendment 1 of [ISO/IEC 10646], offset into the input source this locator is pointing to or
        /// <c>-1</c> if there is no UTF-16 offset available.
        /// </summary>
        int Utf16Offset { get; }

        /// <summary>
        /// The node this locator is pointing to, or <c>null</c> if no node
        /// is available.
        /// </summary>
        Node? RelatedNode { get; }

        /// <summary>
        /// The URI this locator is pointing to, or <c>null</c> if no URI is
        /// available.
        /// </summary>
        string? Uri { get; }
    }
}
