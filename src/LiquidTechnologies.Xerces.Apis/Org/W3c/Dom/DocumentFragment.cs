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
// (org/w3c/dom/DocumentFragment.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// <c>DocumentFragment</c> is a "lightweight" or "minimal"
    /// <c>Document</c> object. It is very common to want to be able to
    /// extract a portion of a document's tree or to create a new fragment of a
    /// document. Imagine implementing a user command like cut or rearranging a
    /// document by moving fragments around. It is desirable to have an object
    /// which can hold such fragments and it is quite natural to use a Node for
    /// this purpose. While it is true that a <c>Document</c> object could
    /// fulfill this role, a <c>Document</c> object can potentially be a
    /// heavyweight object, depending on the underlying implementation. What is
    /// really needed for this is a very lightweight object.
    /// <c>DocumentFragment</c> is such an object.
    /// Furthermore, various operations -- such as inserting nodes as children
    /// of another <c>Node</c> -- may take <c>DocumentFragment</c>
    /// objects as arguments; this results in all the child nodes of the
    /// <c>DocumentFragment</c> being moved to the child list of this node.
    /// The children of a <c>DocumentFragment</c> node are zero or more
    /// nodes representing the tops of any sub-trees defining the structure of
    /// the document. <c>DocumentFragment</c> nodes do not need to be
    /// well-formed XML documents (although they do need to follow the rules
    /// imposed upon well-formed XML parsed entities, which can have multiple top
    /// nodes). For example, a <c>DocumentFragment</c> might have only one
    /// child and that child node could be a <c>Text</c> node. Such a
    /// structure model represents neither an HTML document nor a well-formed XML
    /// document.
    /// When a <c>DocumentFragment</c> is inserted into a
    /// <c>Document</c> (or indeed any other <c>Node</c> that may
    /// take children) the children of the <c>DocumentFragment</c> and not
    /// the <c>DocumentFragment</c> itself are inserted into the
    /// <c>Node</c>. This makes the <c>DocumentFragment</c> very
    /// useful when the user wishes to create nodes that are siblings; the
    /// <c>DocumentFragment</c> acts as the parent of these nodes so that
    /// the user can use the standard methods from the <c>Node</c>
    /// interface, such as <c>Node.insertBefore</c> and
    /// <c>Node.appendChild</c>.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DocumentFragment : Node
    {
    }
}
