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
// (org/w3c/dom/Element.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>Element</c> interface represents an element in an HTML or XML
    /// document. Elements may have attributes associated with them; since the
    /// <c>Element</c> interface inherits from <c>Node</c>, the
    /// generic <c>Node</c> interface attribute <c>attributes</c> may
    /// be used to retrieve the set of all attributes for an element. There are
    /// methods on the <c>Element</c> interface to retrieve either an
    /// <c>Attr</c> object by name or an attribute value by name. In XML,
    /// where an attribute value may contain entity references, an
    /// <c>Attr</c> object should be retrieved to examine the possibly
    /// fairly complex sub-tree representing the attribute value. On the other
    /// hand, in HTML, where all attributes have simple string values, methods to
    /// directly access an attribute value can safely be used as a convenience.
    /// <p ><b>Note:</b> In DOM Level 2, the method <c>normalize</c> is
    /// inherited from the <c>Node</c> interface where it was moved.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface Element : Node
    {
        /// <summary>
        /// The name of the element. If <c>Node.localName</c> is different
        /// from <c>null</c>, this attribute is a qualified name. For
        /// example, in:
        /// <pre> &lt;elementExample id="demo"&gt; ...
        /// &lt;/elementExample&gt; , </pre>
        ///  <c>tagName</c> has the value
        /// <c>"elementExample"</c>. Note that this is case-preserving in
        /// XML, as are all of the operations of the DOM. The HTML DOM returns
        /// the <c>tagName</c> of an HTML element in the canonical
        /// uppercase form, regardless of the case in the source HTML document.
        /// </summary>
        string TagName { get; }

        /// <summary>Retrieves an attribute value by name.</summary>
        /// <param name="name">The name of the attribute to retrieve.</param>
        /// <returns>
        /// The <c>Attr</c> value as a string, or the empty string
        ///   if that attribute does not have a specified or default value.
        /// </returns>
        string GetAttribute(string name);

        /// <summary>
        /// Adds a new attribute. If an attribute with that name is already present
        /// in the element, its value is changed to be that of the value
        /// parameter. This value is a simple string; it is not parsed as it is
        /// being set. So any markup (such as syntax to be recognized as an
        /// entity reference) is treated as literal text, and needs to be
        /// appropriately escaped by the implementation when it is written out.
        /// In order to assign an attribute value that contains entity
        /// references, the user must create an <c>Attr</c> node plus any
        /// <c>Text</c> and <c>EntityReference</c> nodes, build the
        /// appropriate subtree, and use <c>setAttributeNode</c> to assign
        /// it as the value of an attribute.
        /// <br>To set an attribute with a qualified name and namespace URI, use
        /// the <c>setAttributeNS</c> method.
        /// </summary>
        /// <param name="name">The name of the attribute to create or alter.</param>
        /// <param name="value">Value to set in string form.</param>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified name is not an XML
        ///   name according to the XML version in use specified in the
        ///   <c>Document.xmlVersion</c> attribute.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        /// </exception>
        void SetAttribute(string name, string value);

        /// <summary>
        /// Removes an attribute by name. If a default value for the removed
        /// attribute is defined in the DTD, a new attribute immediately appears
        /// with the default value as well as the corresponding namespace URI,
        /// local name, and prefix when applicable. The implementation may handle
        /// default values from other schemas similarly but applications should
        /// use <c>Document.normalizeDocument()</c> to guarantee this
        /// information is up-to-date.
        /// <br>If no attribute with this name is found, this method has no effect.
        /// <br>To remove an attribute by local name and namespace URI, use the
        /// <c>removeAttributeNS</c> method.
        /// </summary>
        /// <param name="name">The name of the attribute to remove.</param>
        /// <exception cref="DOMException">NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.</exception>
        void RemoveAttribute(string name);

        /// <summary>
        /// Retrieves an attribute node by name.
        /// <br>To retrieve an attribute node by qualified name and namespace URI,
        /// use the <c>getAttributeNodeNS</c> method.
        /// </summary>
        /// <param name="name">
        /// The name (<c>nodeName</c>) of the attribute to
        ///   retrieve.
        /// </param>
        /// <returns>
        /// The <c>Attr</c> node with the specified name (
        ///   <c>nodeName</c>) or <c>null</c> if there is no such
        ///   attribute.
        /// </returns>
        Attr? GetAttributeNode(string name);

        /// <summary>
        /// Adds a new attribute node. If an attribute with that name (
        /// <c>nodeName</c>) is already present in the element, it is
        /// replaced by the new one. Replacing an attribute node by itself has no
        /// effect.
        /// <br>To add a new attribute node with a qualified name and namespace
        /// URI, use the <c>setAttributeNodeNS</c> method.
        /// </summary>
        /// <param name="newAttr">The <c>Attr</c> node to add to the attribute list.</param>
        /// <returns>
        /// If the <c>newAttr</c> attribute replaces an existing
        ///   attribute, the replaced <c>Attr</c> node is returned,
        ///   otherwise <c>null</c> is returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR: Raised if <c>newAttr</c> was created from a
        ///   different document than the one that created the element.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>INUSE_ATTRIBUTE_ERR: Raised if <c>newAttr</c> is already an
        ///   attribute of another <c>Element</c> object. The DOM user must
        ///   explicitly clone <c>Attr</c> nodes to re-use them in other
        ///   elements.
        /// </exception>
        Attr? SetAttributeNode(Attr newAttr);

        /// <summary>
        /// Removes the specified attribute node. If a default value for the
        /// removed <c>Attr</c> node is defined in the DTD, a new node
        /// immediately appears with the default value as well as the
        /// corresponding namespace URI, local name, and prefix when applicable.
        /// The implementation may handle default values from other schemas
        /// similarly but applications should use
        /// <c>Document.normalizeDocument()</c> to guarantee this
        /// information is up-to-date.
        /// </summary>
        /// <param name="oldAttr">
        /// The <c>Attr</c> node to remove from the attribute
        ///   list.
        /// </param>
        /// <returns>The <c>Attr</c> node that was removed.</returns>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>NOT_FOUND_ERR: Raised if <c>oldAttr</c> is not an attribute
        ///   of the element.
        /// </exception>
        Attr RemoveAttributeNode(Attr oldAttr);

        /// <summary>
        /// Returns a <c>NodeList</c> of all descendant <c>Elements</c>
        /// with a given tag name, in document order.
        /// </summary>
        /// <param name="name">
        /// The name of the tag to match on. The special value "*"
        ///   matches all tags.
        /// </param>
        /// <returns>A list of matching <c>Element</c> nodes.</returns>
        NodeList GetElementsByTagName(string name);

        /// <summary>
        /// Retrieves an attribute value by local name and namespace URI.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value <c>null</c> as the
        /// <c>namespaceURI</c> parameter for methods if they wish to have
        /// no namespace.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI of the attribute to retrieve.</param>
        /// <param name="localName">The local name of the attribute to retrieve.</param>
        /// <returns>
        /// The <c>Attr</c> value as a string, or the empty string
        ///   if that attribute does not have a specified or default value.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature <c>"XML"</c> and the language exposed
        ///   through the Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        string GetAttributeNS(string? namespaceURI, string localName);

        /// <summary>
        /// Adds a new attribute. If an attribute with the same local name and
        /// namespace URI is already present on the element, its prefix is
        /// changed to be the prefix part of the <c>qualifiedName</c>, and
        /// its value is changed to be the <c>value</c> parameter. This
        /// value is a simple string; it is not parsed as it is being set. So any
        /// markup (such as syntax to be recognized as an entity reference) is
        /// treated as literal text, and needs to be appropriately escaped by the
        /// implementation when it is written out. In order to assign an
        /// attribute value that contains entity references, the user must create
        /// an <c>Attr</c> node plus any <c>Text</c> and
        /// <c>EntityReference</c> nodes, build the appropriate subtree,
        /// and use <c>setAttributeNodeNS</c> or
        /// <c>setAttributeNode</c> to assign it as the value of an
        /// attribute.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value <c>null</c> as the
        /// <c>namespaceURI</c> parameter for methods if they wish to have
        /// no namespace.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the attribute to create or
        ///   alter.
        /// </param>
        /// <param name="qualifiedName">
        /// The qualified name of the attribute to create or
        ///   alter.
        /// </param>
        /// <param name="value">The value to set in string form.</param>
        /// <exception cref="DOMException">
        /// INVALID_CHARACTER_ERR: Raised if the specified qualified name is not
        ///   an XML name according to the XML version in use specified in the
        ///   <c>Document.xmlVersion</c> attribute.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>NAMESPACE_ERR: Raised if the <c>qualifiedName</c> is
        ///   malformed per the Namespaces in XML specification, if the
        ///   <c>qualifiedName</c> has a prefix and the
        ///   <c>namespaceURI</c> is <c>null</c>, if the
        ///   <c>qualifiedName</c> has a prefix that is "xml" and the
        ///   <c>namespaceURI</c> is different from "<a href='http://www.w3.org/XML/1998/namespace'>
        ///   http://www.w3.org/XML/1998/namespace</a>", if the <c>qualifiedName</c> or its prefix is "xmlns" and the
        ///   <c>namespaceURI</c> is different from "<a href='http://www.w3.org/2000/xmlns/'>http://www.w3.org/2000/xmlns/</a>", or if the <c>namespaceURI</c> is "<a href='http://www.w3.org/2000/xmlns/'>http://www.w3.org/2000/xmlns/</a>" and neither the <c>qualifiedName</c> nor its prefix is "xmlns".
        ///   <br>NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature <c>"XML"</c> and the language exposed
        ///   through the Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        void SetAttributeNS(string? namespaceURI, string qualifiedName, string value);

        /// <summary>
        /// Removes an attribute by local name and namespace URI. If a default
        /// value for the removed attribute is defined in the DTD, a new
        /// attribute immediately appears with the default value as well as the
        /// corresponding namespace URI, local name, and prefix when applicable.
        /// The implementation may handle default values from other schemas
        /// similarly but applications should use
        /// <c>Document.normalizeDocument()</c> to guarantee this
        /// information is up-to-date.
        /// <br>If no attribute with this local name and namespace URI is found,
        /// this method has no effect.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value <c>null</c> as the
        /// <c>namespaceURI</c> parameter for methods if they wish to have
        /// no namespace.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI of the attribute to remove.</param>
        /// <param name="localName">The local name of the attribute to remove.</param>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature <c>"XML"</c> and the language exposed
        ///   through the Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        void RemoveAttributeNS(string? namespaceURI, string localName);

        /// <summary>
        /// Retrieves an <c>Attr</c> node by local name and namespace URI.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value <c>null</c> as the
        /// <c>namespaceURI</c> parameter for methods if they wish to have
        /// no namespace.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI of the attribute to retrieve.</param>
        /// <param name="localName">The local name of the attribute to retrieve.</param>
        /// <returns>
        /// The <c>Attr</c> node with the specified attribute local
        ///   name and namespace URI or <c>null</c> if there is no such
        ///   attribute.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature <c>"XML"</c> and the language exposed
        ///   through the Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        Attr? GetAttributeNodeNS(string? namespaceURI, string localName);

        /// <summary>
        /// Adds a new attribute. If an attribute with that local name and that
        /// namespace URI is already present in the element, it is replaced by
        /// the new one. Replacing an attribute node by itself has no effect.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value <c>null</c> as the
        /// <c>namespaceURI</c> parameter for methods if they wish to have
        /// no namespace.
        /// </summary>
        /// <param name="newAttr">The <c>Attr</c> node to add to the attribute list.</param>
        /// <returns>
        /// If the <c>newAttr</c> attribute replaces an existing
        ///   attribute with the same local name and namespace URI, the replaced
        ///   <c>Attr</c> node is returned, otherwise <c>null</c> is
        ///   returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR: Raised if <c>newAttr</c> was created from a
        ///   different document than the one that created the element.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>INUSE_ATTRIBUTE_ERR: Raised if <c>newAttr</c> is already an
        ///   attribute of another <c>Element</c> object. The DOM user must
        ///   explicitly clone <c>Attr</c> nodes to re-use them in other
        ///   elements.
        ///   <br>NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature <c>"XML"</c> and the language exposed
        ///   through the Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        Attr? SetAttributeNodeNS(Attr newAttr);

        /// <summary>
        /// Returns a <c>NodeList</c> of all the descendant
        /// <c>Elements</c> with a given local name and namespace URI in
        /// document order.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the elements to match on. The
        ///   special value "*" matches all namespaces.
        /// </param>
        /// <param name="localName">
        /// The local name of the elements to match on. The
        ///   special value "*" matches all local names.
        /// </param>
        /// <returns>
        /// A new <c>NodeList</c> object containing all the matched
        ///   <c>Elements</c>.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature <c>"XML"</c> and the language exposed
        ///   through the Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        NodeList GetElementsByTagNameNS(string? namespaceURI, string localName);

        /// <summary>
        /// Returns <c>true</c> when an attribute with a given name is
        /// specified on this element or has a default value, <c>false</c>
        /// otherwise.
        /// </summary>
        /// <param name="name">The name of the attribute to look for.</param>
        /// <returns>
        /// <c>true</c> if an attribute with the given name is
        ///   specified on this element or has a default value, <c>false</c>
        ///    otherwise.
        /// </returns>
        bool HasAttribute(string name);

        /// <summary>
        /// Returns <c>true</c> when an attribute with a given local name and
        /// namespace URI is specified on this element or has a default value,
        /// <c>false</c> otherwise.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value <c>null</c> as the
        /// <c>namespaceURI</c> parameter for methods if they wish to have
        /// no namespace.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI of the attribute to look for.</param>
        /// <param name="localName">The local name of the attribute to look for.</param>
        /// <returns>
        /// <c>true</c> if an attribute with the given local name
        ///   and namespace URI is specified or has a default value on this
        ///   element, <c>false</c> otherwise.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature <c>"XML"</c> and the language exposed
        ///   through the Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        bool HasAttributeNS(string? namespaceURI, string localName);

        /// <summary>The type information associated with this element.</summary>
        TypeInfo SchemaTypeInfo { get; }

        /// <summary>
        /// If the parameter <c>isId</c> is <c>true</c>, this method
        /// declares the specified attribute to be a user-determined ID attribute
        /// . This affects the value of <c>Attr.isId</c> and the behavior
        /// of <c>Document.getElementById</c>, but does not change any
        /// schema that may be in use, in particular this does not affect the
        /// <c>Attr.schemaTypeInfo</c> of the specified <c>Attr</c>
        /// node. Use the value <c>false</c> for the parameter
        /// <c>isId</c> to undeclare an attribute for being a
        /// user-determined ID attribute.
        /// <br> To specify an attribute by local name and namespace URI, use the
        /// <c>setIdAttributeNS</c> method.
        /// </summary>
        /// <param name="name">The name of the attribute.</param>
        /// <param name="isId">Whether the attribute is a of type ID.</param>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>NOT_FOUND_ERR: Raised if the specified node is not an attribute
        ///   of this element.
        /// </exception>
        void SetIdAttribute(string name, bool isId);

        /// <summary>
        /// If the parameter <c>isId</c> is <c>true</c>, this method
        /// declares the specified attribute to be a user-determined ID attribute
        /// . This affects the value of <c>Attr.isId</c> and the behavior
        /// of <c>Document.getElementById</c>, but does not change any
        /// schema that may be in use, in particular this does not affect the
        /// <c>Attr.schemaTypeInfo</c> of the specified <c>Attr</c>
        /// node. Use the value <c>false</c> for the parameter
        /// <c>isId</c> to undeclare an attribute for being a
        /// user-determined ID attribute.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI of the attribute.</param>
        /// <param name="localName">The local name of the attribute.</param>
        /// <param name="isId">Whether the attribute is a of type ID.</param>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>NOT_FOUND_ERR: Raised if the specified node is not an attribute
        ///   of this element.
        /// </exception>
        void SetIdAttributeNS(string? namespaceURI, string localName, bool isId);

        /// <summary>
        /// If the parameter <c>isId</c> is <c>true</c>, this method
        /// declares the specified attribute to be a user-determined ID attribute
        /// . This affects the value of <c>Attr.isId</c> and the behavior
        /// of <c>Document.getElementById</c>, but does not change any
        /// schema that may be in use, in particular this does not affect the
        /// <c>Attr.schemaTypeInfo</c> of the specified <c>Attr</c>
        /// node. Use the value <c>false</c> for the parameter
        /// <c>isId</c> to undeclare an attribute for being a
        /// user-determined ID attribute.
        /// </summary>
        /// <param name="idAttr">The attribute node.</param>
        /// <param name="isId">Whether the attribute is a of type ID.</param>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>NOT_FOUND_ERR: Raised if the specified node is not an attribute
        ///   of this element.
        /// </exception>
        void SetIdAttributeNode(Attr idAttr, bool isId);
    }
}
