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
// (org/w3c/dom/DocumentType.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// Each <c>Document</c> has a <c>doctype</c> attribute whose value
    /// is either <c>null</c> or a <c>DocumentType</c> object. The
    /// <c>DocumentType</c> interface in the DOM Core provides an interface
    /// to the list of entities that are defined for the document, and little
    /// else because the effect of namespaces and the various XML schema efforts
    /// on DTD representation are not clearly understood as of this writing.
    /// DOM Level 3 doesn't support editing <c>DocumentType</c> nodes.
    /// <c>DocumentType</c> nodes are read-only.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DocumentType : Node
    {
        /// <summary>
        /// The name of DTD; i.e., the name immediately following the
        /// <c>DOCTYPE</c> keyword.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// A <c>NamedNodeMap</c> containing the general entities, both
        /// external and internal, declared in the DTD. Parameter entities are
        /// not contained. Duplicates are discarded. For example in:
        /// <pre>&lt;!DOCTYPE
        /// ex SYSTEM "ex.dtd" [ &lt;!ENTITY foo "foo"&gt; &lt;!ENTITY bar
        /// "bar"&gt; &lt;!ENTITY bar "bar2"&gt; &lt;!ENTITY % baz "baz"&gt;
        /// ]&gt; &lt;ex/&gt;</pre>
        ///  the interface provides access to <c>foo</c>
        /// and the first declaration of <c>bar</c> but not the second
        /// declaration of <c>bar</c> or <c>baz</c>. Every node in
        /// this map also implements the <c>Entity</c> interface.
        /// <br>The DOM Level 2 does not support editing entities, therefore
        /// <c>entities</c> cannot be altered in any way.
        /// </summary>
        NamedNodeMap Entities { get; }

        /// <summary>
        /// A <c>NamedNodeMap</c> containing the notations declared in the
        /// DTD. Duplicates are discarded. Every node in this map also implements
        /// the <c>Notation</c> interface.
        /// <br>The DOM Level 2 does not support editing notations, therefore
        /// <c>notations</c> cannot be altered in any way.
        /// </summary>
        NamedNodeMap Notations { get; }

        /// <summary>The public identifier of the external subset.</summary>
        string? PublicId { get; }

        /// <summary>
        /// The system identifier of the external subset. This may be an absolute
        /// URI or not.
        /// </summary>
        string? SystemId { get; }

        /// <summary>
        /// The internal subset as a string, or <c>null</c> if there is none.
        /// This is does not contain the delimiting square brackets.
        /// <p ><b>Note:</b> The actual content returned depends on how much
        /// information is available to the implementation. This may vary
        /// depending on various parameters, including the XML processor used to
        /// build the document.
        /// </summary>
        string? InternalSubset { get; }
    }
}
