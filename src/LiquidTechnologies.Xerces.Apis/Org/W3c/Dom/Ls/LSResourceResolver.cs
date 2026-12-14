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
// (org/w3c/dom/ls/LSResourceResolver.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls
{
    /// <summary>
    /// <c>LSResourceResolver</c> provides a way for applications to
    /// redirect references to external resources.
    ///  Applications needing to implement custom handling for external
    /// resources can implement this interface and register their implementation
    /// by setting the "resource-resolver" parameter of
    /// <c>DOMConfiguration</c> objects attached to <c>LSParser</c>
    /// and <c>LSSerializer</c>. It can also be register on
    /// <c>DOMConfiguration</c> objects attached to <c>Document</c>
    /// if the "LS" feature is supported.
    ///  The <c>LSParser</c> will then allow the application to intercept
    /// any external entities, including the external DTD subset and external
    /// parameter entities, before including them. The top-level document entity
    /// is never passed to the <c>resolveResource</c> method.
    ///  Many DOM applications will not need to implement this interface, but it
    /// will be especially useful for applications that build XML documents from
    /// databases or other specialized input sources, or for applications that
    /// use URNs.
    /// <p ><b>Note:</b>  <c>LSResourceResolver</c> is based on the SAX2 [<a href='http://www.saxproject.org/'>SAX</a>] <c>EntityResolver</c>
    /// interface.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-LS-20040407'>Document Object Model (DOM) Level 3 Load
    /// and Save Specification</a>.
    /// </summary>
    public interface LSResourceResolver
    {
        /// <summary>
        /// Allow the application to resolve external resources.
        /// <br> The <c>LSParser</c> will call this method before opening any
        /// external resource, including the external DTD subset, external
        /// entities referenced within the DTD, and external entities referenced
        /// within the document element (however, the top-level document entity
        /// is not passed to this method). The application may then request that
        /// the <c>LSParser</c> resolve the external resource itself, that
        /// it use an alternative URI, or that it use an entirely different input
        /// source.
        /// <br> Application writers can use this method to redirect external
        /// system identifiers to secure and/or local URI, to look up public
        /// identifiers in a catalogue, or to read an entity from a database or
        /// other input source (including, for example, a dialog box).
        /// </summary>
        /// <param name="type">
        /// The type of the resource being resolved. For XML [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>] resources
        ///   (i.e. entities), applications must use the value
        ///   <c>"http://www.w3.org/TR/REC-xml"</c>. For XML Schema [<a href='http://www.w3.org/TR/2001/REC-xmlschema-1-20010502/'>XML Schema Part 1</a>]
        ///   , applications must use the value
        ///   <c>"http://www.w3.org/2001/XMLSchema"</c>. Other types of
        ///   resources are outside the scope of this specification and therefore
        ///   should recommend an absolute URI in order to use this method.
        /// </param>
        /// <param name="namespaceURI">
        /// The namespace of the resource being resolved,
        ///   e.g. the target namespace of the XML Schema [<a href='http://www.w3.org/TR/2001/REC-xmlschema-1-20010502/'>XML Schema Part 1</a>]
        ///    when resolving XML Schema resources.
        /// </param>
        /// <param name="publicId">
        /// The public identifier of the external entity being
        ///   referenced, or <c>null</c> if no public identifier was
        ///   supplied or if the resource is not an entity.
        /// </param>
        /// <param name="systemId">
        /// The system identifier, a URI reference [<a href='http://www.ietf.org/rfc/rfc2396.txt'>IETF RFC 2396</a>], of the
        ///   external resource being referenced, or <c>null</c> if no
        ///   system identifier was supplied.
        /// </param>
        /// <param name="baseURI">
        /// The absolute base URI of the resource being parsed, or
        ///   <c>null</c> if there is no base URI.
        /// </param>
        /// <returns>
        /// A <c>LSInput</c> object describing the new input
        ///   source, or <c>null</c> to request that the parser open a
        ///   regular URI connection to the resource.
        /// </returns>
        LSInput? ResolveResource(string? type, string? namespaceURI, string? publicId, string? systemId, string? baseURI);
    }
}
