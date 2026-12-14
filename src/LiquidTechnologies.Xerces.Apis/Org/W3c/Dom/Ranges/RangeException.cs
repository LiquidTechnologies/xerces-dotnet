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
// (org/w3c/dom/ranges/RangeException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges
{
    /// <summary>
    /// Range operations may throw a <c>RangeException</c> as specified in
    /// their method descriptions.
    /// See also the <a href='http://www.w3.org/TR/2000/REC-DOM-Level-2-Traversal-Range-20001113'>Document Object Model (DOM) Level 2 Traversal and Range Specification</a>.
    /// </summary>
    public class RangeException : Exception
    {
        public RangeException(short code, string? message) : base(message)
        {
            this.code = code;
        }

        public short code;

        // RangeExceptionCode
        /// <summary>If the boundary-points of a Range do not meet specific requirements.</summary>
        public const short BAD_BOUNDARYPOINTS_ERR = 1;

        /// <summary>
        /// If the container of an boundary-point of a Range is being set to either
        /// a node of an invalid type or a node with an ancestor of an invalid
        /// type.
        /// </summary>
        public const short INVALID_NODE_TYPE_ERR = 2;
    }
}
