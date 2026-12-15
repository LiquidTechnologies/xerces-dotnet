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
// (org/w3c/dom/Entity.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// This interface represents a known entity, either parsed or unparsed, in an
    /// XML document. Note that this models the entity itself <em>not</em> the entity declaration.
    /// The <c>nodeName</c> attribute that is inherited from
    /// <c>Node</c> contains the name of the entity.
    /// An XML processor may choose to completely expand entities before the
    /// structure model is passed to the DOM; in this case there will be no
    /// <c>EntityReference</c> nodes in the document tree.
    /// XML does not mandate that a non-validating XML processor read and
    /// process entity declarations made in the external subset or declared in
    /// parameter entities. This means that parsed entities declared in the
    /// external subset need not be expanded by some classes of applications, and
    /// that the replacement text of the entity may not be available. When the <a href='http://www.w3.org/TR/2004/REC-xml-20040204#intern-replacement'>
    /// replacement text</a> is available, the corresponding <c>Entity</c> node's child list
    /// represents the structure of that replacement value. Otherwise, the child
    /// list is empty.
    /// DOM Level 3 does not support editing <c>Entity</c> nodes; if a
    /// user wants to make changes to the contents of an <c>Entity</c>,
    /// every related <c>EntityReference</c> node has to be replaced in the
    /// structure model by a clone of the <c>Entity</c>'s contents, and
    /// then the desired changes must be made to each of those clones instead.
    /// <c>Entity</c> nodes and all their descendants are readonly.
    /// An <c>Entity</c> node does not have any parent.
    /// <p ><b>Note:</b> If the entity contains an unbound namespace prefix, the
    /// <c>namespaceURI</c> of the corresponding node in the
    /// <c>Entity</c> node subtree is <c>null</c>. The same is true
    /// for <c>EntityReference</c> nodes that refer to this entity, when
    /// they are created using the <c>createEntityReference</c> method of
    /// the <c>Document</c> interface.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface Entity : Node
    {
        /// <summary>
        /// The public identifier associated with the entity if specified, and
        /// <c>null</c> otherwise.
        /// </summary>
        string? PublicId { get; }

        /// <summary>
        /// The system identifier associated with the entity if specified, and
        /// <c>null</c> otherwise. This may be an absolute URI or not.
        /// </summary>
        string? SystemId { get; }

        /// <summary>
        /// For unparsed entities, the name of the notation for the entity. For
        /// parsed entities, this is <c>null</c>.
        /// </summary>
        string? NotationName { get; }

        /// <summary>
        /// An attribute specifying the encoding used for this entity at the time
        /// of parsing, when it is an external parsed entity. This is
        /// <c>null</c> if it an entity from the internal subset or if it
        /// is not known.
        /// </summary>
        string? InputEncoding { get; }

        /// <summary>
        /// An attribute specifying, as part of the text declaration, the encoding
        /// of this entity, when it is an external parsed entity. This is
        /// <c>null</c> otherwise.
        /// </summary>
        string? XmlEncoding { get; }

        /// <summary>
        /// An attribute specifying, as part of the text declaration, the version
        /// number of this entity, when it is an external parsed entity. This is
        /// <c>null</c> otherwise.
        /// </summary>
        string? XmlVersion { get; }
    }
}
