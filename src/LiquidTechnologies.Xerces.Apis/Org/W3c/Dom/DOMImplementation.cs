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
// (org/w3c/dom/DOMImplementation.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>DOMImplementation</c> interface provides a number of methods
    /// for performing operations that are independent of any particular instance
    /// of the document object model.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface DOMImplementation
    {
        /// <summary>
        /// Test if the DOM implementation implements a specific feature and
        /// version, as specified in .
        /// </summary>
        /// <param name="feature">The name of the feature to test.</param>
        /// <param name="version">This is the version number of the feature to test.</param>
        /// <returns>
        /// <c>true</c> if the feature is implemented in the
        ///   specified version, <c>false</c> otherwise.
        /// </returns>
        bool HasFeature(string feature, string? version);

        /// <summary>
        /// Creates an empty <c>DocumentType</c> node. Entity declarations
        /// and notations are not made available. Entity reference expansions and
        /// default attribute additions do not occur..
        /// </summary>
        /// <param name="qualifiedName">
        /// The qualified name of the document type to be
        ///   created.
        /// </param>
        /// <param name="publicId">The external subset public identifier.</param>
        /// <param name="systemId">The external subset system identifier.</param>
        /// <returns>
        /// A new <c>DocumentType</c> node with
        ///   <c>Node.ownerDocument</c> set to <c>null</c>.
        /// </returns>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified qualified name is not
        ///   an XML name according to [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>].
        ///   <br>NAMESPACE_ERR: Raised if the <c>qualifiedName</c> is
        ///   malformed.
        ///   <br>NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature "XML" and the language exposed through the
        ///   Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        DocumentType CreateDocumentType(string qualifiedName, string? publicId, string? systemId);

        /// <summary>
        /// Creates a DOM Document object of the specified type with its document
        /// element.
        /// <br>Note that based on the <c>DocumentType</c> given to create
        /// the document, the implementation may instantiate specialized
        /// <c>Document</c> objects that support additional features than
        /// the "Core", such as "HTML" [<a href='http://www.w3.org/TR/2003/REC-DOM-Level-2-HTML-20030109'>DOM Level 2 HTML</a>]
        /// . On the other hand, setting the <c>DocumentType</c> after the
        /// document was created makes this very unlikely to happen.
        /// Alternatively, specialized <c>Document</c> creation methods,
        /// such as <c>createHTMLDocument</c> [<a href='http://www.w3.org/TR/2003/REC-DOM-Level-2-HTML-20030109'>DOM Level 2 HTML</a>]
        /// , can be used to obtain specific types of <c>Document</c>
        /// objects.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the document element to
        ///   create or <c>null</c>.
        /// </param>
        /// <param name="qualifiedName">
        /// The qualified name of the document element to be
        ///   created or <c>null</c>.
        /// </param>
        /// <param name="doctype">
        /// The type of document to be created or <c>null</c>.
        ///   When <c>doctype</c> is not <c>null</c>, its
        ///   <c>Node.ownerDocument</c> attribute is set to the document
        ///   being created.
        /// </param>
        /// <returns>
        /// A new <c>Document</c> object with its document element.
        ///   If the <c>NamespaceURI</c>, <c>qualifiedName</c>, and
        ///   <c>doctype</c> are <c>null</c>, the returned
        ///   <c>Document</c> is empty with no document element.
        /// </returns>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified qualified name is not
        ///   an XML name according to [<a href='http://www.w3.org/TR/2004/REC-xml-20040204'>XML 1.0</a>].
        ///   <br>NAMESPACE_ERR: Raised if the <c>qualifiedName</c> is
        ///   malformed, if the <c>qualifiedName</c> has a prefix and the
        ///   <c>namespaceURI</c> is <c>null</c>, or if the
        ///   <c>qualifiedName</c> is <c>null</c> and the
        ///   <c>namespaceURI</c> is different from <c>null</c>, or
        ///   if the <c>qualifiedName</c> has a prefix that is "xml" and
        ///   the <c>namespaceURI</c> is different from "<a href='http://www.w3.org/XML/1998/namespace'>
        ///   http://www.w3.org/XML/1998/namespace</a>" [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        ///   , or if the DOM implementation does not support the
        ///   <c>"XML"</c> feature but a non-null namespace URI was
        ///   provided, since namespaces were defined by XML.
        ///   <br>WRONG_DOCUMENT_ERR: Raised if <c>doctype</c> has already
        ///   been used with a different document or was created from a different
        ///   implementation.
        ///   <br>NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature "XML" and the language exposed through the
        ///   Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        Document CreateDocument(string? namespaceURI, string? qualifiedName, DocumentType? doctype);

        /// <summary>
        /// This method returns a specialized object which implements the
        /// specialized APIs of the specified feature and version, as specified
        /// in . The specialized object may also be obtained by using
        /// binding-specific casting methods but is not necessarily expected to,
        /// as discussed in . This method also allow the implementation to
        /// provide specialized objects which do not support the
        /// <c>DOMImplementation</c> interface.
        /// </summary>
        /// <param name="feature">
        /// The name of the feature requested. Note that any plus
        ///   sign "+" prepended to the name of the feature will be ignored since
        ///   it is not significant in the context of this method.
        /// </param>
        /// <param name="version">This is the version number of the feature to test.</param>
        /// <returns>
        /// Returns an object which implements the specialized APIs of
        ///   the specified feature and version, if any, or <c>null</c> if
        ///   there is no object which implements interfaces associated with that
        ///   feature. If the <c>DOMObject</c> returned by this method
        ///   implements the <c>DOMImplementation</c> interface, it must
        ///   delegate to the primary core <c>DOMImplementation</c> and not
        ///   return results inconsistent with the primary core
        ///   <c>DOMImplementation</c> such as <c>hasFeature</c>,
        ///   <c>getFeature</c>, etc.
        /// </returns>
        object? GetFeature(string feature, string? version);
    }
}
