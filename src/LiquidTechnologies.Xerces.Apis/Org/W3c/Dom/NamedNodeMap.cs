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
// (org/w3c/dom/NamedNodeMap.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// Objects implementing the <c>NamedNodeMap</c> interface are used to
    /// represent collections of nodes that can be accessed by name. Note that
    /// <c>NamedNodeMap</c> does not inherit from <c>NodeList</c>;
    /// <c>NamedNodeMaps</c> are not maintained in any particular order.
    /// Objects contained in an object implementing <c>NamedNodeMap</c> may
    /// also be accessed by an ordinal index, but this is simply to allow
    /// convenient enumeration of the contents of a <c>NamedNodeMap</c>,
    /// and does not imply that the DOM specifies an order to these Nodes.
    /// <c>NamedNodeMap</c> objects in the DOM are live.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface NamedNodeMap
    {
        /// <summary>Retrieves a node specified by name.</summary>
        /// <param name="name">The <c>nodeName</c> of a node to retrieve.</param>
        /// <returns>
        /// A <c>Node</c> (of any type) with the specified
        ///   <c>nodeName</c>, or <c>null</c> if it does not identify
        ///   any node in this map.
        /// </returns>
        Node? GetNamedItem(string name);

        /// <summary>
        /// Adds a node using its <c>nodeName</c> attribute. If a node with
        /// that name is already present in this map, it is replaced by the new
        /// one. Replacing a node by itself has no effect.
        /// <br>As the <c>nodeName</c> attribute is used to derive the name
        /// which the node must be stored under, multiple nodes of certain types
        /// (those that have a "special" string value) cannot be stored as the
        /// names would clash. This is seen as preferable to allowing nodes to be
        /// aliased.
        /// </summary>
        /// <param name="arg">
        /// A node to store in this map. The node will later be
        ///   accessible using the value of its <c>nodeName</c> attribute.
        /// </param>
        /// <returns>
        /// If the new <c>Node</c> replaces an existing node the
        ///   replaced <c>Node</c> is returned, otherwise <c>null</c>
        ///   is returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR: Raised if <c>arg</c> was created from a
        ///   different document than the one that created this map.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this map is readonly.
        ///   <br>INUSE_ATTRIBUTE_ERR: Raised if <c>arg</c> is an
        ///   <c>Attr</c> that is already an attribute of another
        ///   <c>Element</c> object. The DOM user must explicitly clone
        ///   <c>Attr</c> nodes to re-use them in other elements.
        ///   <br>HIERARCHY_REQUEST_ERR: Raised if an attempt is made to add a node
        ///   doesn't belong in this NamedNodeMap. Examples would include trying
        ///   to insert something other than an Attr node into an Element's map
        ///   of attributes, or a non-Entity node into the DocumentType's map of
        ///   Entities.
        /// </exception>
        Node? SetNamedItem(Node arg);

        /// <summary>
        /// Removes a node specified by name. When this map contains the attributes
        /// attached to an element, if the removed attribute is known to have a
        /// default value, an attribute immediately appears containing the
        /// default value as well as the corresponding namespace URI, local name,
        /// and prefix when applicable.
        /// </summary>
        /// <param name="name">The <c>nodeName</c> of the node to remove.</param>
        /// <returns>
        /// The node removed from this map if a node with such a name
        ///   exists.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_FOUND_ERR: Raised if there is no node named <c>name</c> in
        ///   this map.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this map is readonly.
        /// </exception>
        Node RemoveNamedItem(string name);

        /// <summary>
        /// Returns the <c>index</c>th item in the map. If <c>index</c>
        /// is greater than or equal to the number of nodes in this map, this
        /// returns <c>null</c>.
        /// </summary>
        /// <param name="index">Index into this map.</param>
        /// <returns>
        /// The node at the <c>index</c>th position in the map, or
        ///   <c>null</c> if that is not a valid index.
        /// </returns>
        Node? Item(int index);

        /// <summary>
        /// The number of nodes in this map. The range of valid child node indices
        /// is <c>0</c> to <c>length-1</c> inclusive.
        /// </summary>
        int Length { get; }

        /// <summary>
        /// Retrieves a node specified by local name and namespace URI.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value null as the namespaceURI parameter
        /// for methods if they wish to have no namespace.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI of the node to retrieve.</param>
        /// <param name="localName">The local name of the node to retrieve.</param>
        /// <returns>
        /// A <c>Node</c> (of any type) with the specified local
        ///   name and namespace URI, or <c>null</c> if they do not
        ///   identify any node in this map.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature "XML" and the language exposed through the
        ///   Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        Node? GetNamedItemNS(string? namespaceURI, string localName);

        /// <summary>
        /// Adds a node using its <c>namespaceURI</c> and
        /// <c>localName</c>. If a node with that namespace URI and that
        /// local name is already present in this map, it is replaced by the new
        /// one. Replacing a node by itself has no effect.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value null as the namespaceURI parameter
        /// for methods if they wish to have no namespace.
        /// </summary>
        /// <param name="arg">
        /// A node to store in this map. The node will later be
        ///   accessible using the value of its <c>namespaceURI</c> and
        ///   <c>localName</c> attributes.
        /// </param>
        /// <returns>
        /// If the new <c>Node</c> replaces an existing node the
        ///   replaced <c>Node</c> is returned, otherwise <c>null</c>
        ///   is returned.
        /// </returns>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR: Raised if <c>arg</c> was created from a
        ///   different document than the one that created this map.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this map is readonly.
        ///   <br>INUSE_ATTRIBUTE_ERR: Raised if <c>arg</c> is an
        ///   <c>Attr</c> that is already an attribute of another
        ///   <c>Element</c> object. The DOM user must explicitly clone
        ///   <c>Attr</c> nodes to re-use them in other elements.
        ///   <br>HIERARCHY_REQUEST_ERR: Raised if an attempt is made to add a node
        ///   doesn't belong in this NamedNodeMap. Examples would include trying
        ///   to insert something other than an Attr node into an Element's map
        ///   of attributes, or a non-Entity node into the DocumentType's map of
        ///   Entities.
        ///   <br>NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature "XML" and the language exposed through the
        ///   Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        Node? SetNamedItemNS(Node arg);

        /// <summary>
        /// Removes a node specified by local name and namespace URI. A removed
        /// attribute may be known to have a default value when this map contains
        /// the attributes attached to an element, as returned by the attributes
        /// attribute of the <c>Node</c> interface. If so, an attribute
        /// immediately appears containing the default value as well as the
        /// corresponding namespace URI, local name, and prefix when applicable.
        /// <br>Per [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        /// , applications must use the value null as the namespaceURI parameter
        /// for methods if they wish to have no namespace.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI of the node to remove.</param>
        /// <param name="localName">The local name of the node to remove.</param>
        /// <returns>
        /// The node removed from this map if a node with such a local
        ///   name and namespace URI exists.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_FOUND_ERR: Raised if there is no node with the specified
        ///   <c>namespaceURI</c> and <c>localName</c> in this map.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this map is readonly.
        ///   <br>NOT_SUPPORTED_ERR: May be raised if the implementation does not
        ///   support the feature "XML" and the language exposed through the
        ///   Document does not support XML Namespaces (such as [<a href='http://www.w3.org/TR/1999/REC-html401-19991224/'>HTML 4.01</a>]).
        /// </exception>
        Node RemoveNamedItemNS(string? namespaceURI, string localName);
    }
}
