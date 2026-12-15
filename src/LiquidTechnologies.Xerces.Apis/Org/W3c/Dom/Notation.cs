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
// (org/w3c/dom/Notation.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// This interface represents a notation declared in the DTD. A notation either
    /// declares, by name, the format of an unparsed entity (see <a href='http://www.w3.org/TR/2004/REC-xml-20040204#Notations'>section 4.7</a> of the XML 1.0 specification [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>]), or is
    /// used for formal declaration of processing instruction targets (see <a href='http://www.w3.org/TR/2004/REC-xml-20040204#sec-pi'>section 2.6</a> of the XML 1.0 specification [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>]). The
    /// <c>nodeName</c> attribute inherited from <c>Node</c> is set
    /// to the declared name of the notation.
    /// The DOM Core does not support editing <c>Notation</c> nodes; they
    /// are therefore readonly.
    /// A <c>Notation</c> node does not have any parent.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface Notation : Node
    {
        /// <summary>
        /// The public identifier of this notation. If the public identifier was
        /// not specified, this is <c>null</c>.
        /// </summary>
        string? PublicId { get; }

        /// <summary>
        /// The system identifier of this notation. If the system identifier was
        /// not specified, this is <c>null</c>. This may be an absolute URI
        /// or not.
        /// </summary>
        string? SystemId { get; }
    }
}
