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
// (org/w3c/dom/Node.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom
{
    /// <summary>
    /// The <c>Node</c> interface is the primary datatype for the entire
    /// Document Object Model. It represents a single node in the document tree.
    /// While all objects implementing the <c>Node</c> interface expose
    /// methods for dealing with children, not all objects implementing the
    /// <c>Node</c> interface may have children. For example,
    /// <c>Text</c> nodes may not have children, and adding children to
    /// such nodes results in a <c>DOMException</c> being raised.
    /// The attributes <c>nodeName</c>, <c>nodeValue</c> and
    /// <c>attributes</c> are included as a mechanism to get at node
    /// information without casting down to the specific derived interface. In
    /// cases where there is no obvious mapping of these attributes for a
    /// specific <c>nodeType</c> (e.g., <c>nodeValue</c> for an
    /// <c>Element</c> or <c>attributes</c> for a <c>Comment</c>
    /// ), this returns <c>null</c>. Note that the specialized interfaces
    /// may contain additional and more convenient mechanisms to get and set the
    /// relevant information.
    /// The values of <c>nodeName</c>,
    /// <c>nodeValue</c>, and <c>attributes</c> vary according to the
    /// node type as follows:
    /// <table border='1' cellpadding='3'>
    /// <tr>
    /// <th>Interface</th>
    /// <th>nodeName</th>
    /// <th>nodeValue</th>
    /// <th>attributes</th>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>Attr</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as <c>Attr.name</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as
    /// <c>Attr.value</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>CDATASection</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>"#cdata-section"</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as <c>CharacterData.data</c>, the
    /// content of the CDATA Section</td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>Comment</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>"#comment"</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as <c>CharacterData.data</c>, the
    /// content of the comment</td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>Document</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>"#document"</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>DocumentFragment</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>"#document-fragment"</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>null</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>DocumentType</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as
    /// <c>DocumentType.name</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>Element</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as <c>Element.tagName</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>NamedNodeMap</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>Entity</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>entity name</td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>EntityReference</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>name of entity referenced</td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>null</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>Notation</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>notation name</td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>null</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>ProcessingInstruction</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same
    /// as <c>ProcessingInstruction.target</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as
    /// <c>ProcessingInstruction.data</c></td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// <tr>
    /// <td valign='top' rowspan='1' colspan='1'><c>Text</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>
    /// <c>"#text"</c></td>
    /// <td valign='top' rowspan='1' colspan='1'>same as <c>CharacterData.data</c>, the content
    /// of the text node</td>
    /// <td valign='top' rowspan='1' colspan='1'><c>null</c></td>
    /// </tr>
    /// </table>
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public interface Node
    {
        /// <summary>The name of this node, depending on its type; see the table above.</summary>
        string NodeName { get; }

        /// <summary>
        /// The value of this node, depending on its type; see the table above.
        /// When it is defined to be <c>null</c>, setting it has no effect,
        /// including if the node is read-only.
        /// </summary>
        /// <exception cref="DOMException">
        /// DOMSTRING_SIZE_ERR: Raised when it would return more characters than
        ///   fit in a <c>DOMString</c> variable on the implementation
        ///   platform.
        /// </exception>
        string? NodeValue { get; set; }

        /// <summary>A code representing the type of the underlying object, as defined above.</summary>
        short NodeType { get; }

        /// <summary>
        /// The parent of this node. All nodes, except <c>Attr</c>,
        /// <c>Document</c>, <c>DocumentFragment</c>,
        /// <c>Entity</c>, and <c>Notation</c> may have a parent.
        /// However, if a node has just been created and not yet added to the
        /// tree, or if it has been removed from the tree, this is
        /// <c>null</c>.
        /// </summary>
        Node? ParentNode { get; }

        /// <summary>
        /// A <c>NodeList</c> that contains all children of this node. If
        /// there are no children, this is a <c>NodeList</c> containing no
        /// nodes.
        /// </summary>
        NodeList ChildNodes { get; }

        /// <summary>
        /// The first child of this node. If there is no such node, this returns
        /// <c>null</c>.
        /// </summary>
        Node? FirstChild { get; }

        /// <summary>
        /// The last child of this node. If there is no such node, this returns
        /// <c>null</c>.
        /// </summary>
        Node? LastChild { get; }

        /// <summary>
        /// The node immediately preceding this node. If there is no such node,
        /// this returns <c>null</c>.
        /// </summary>
        Node? PreviousSibling { get; }

        /// <summary>
        /// The node immediately following this node. If there is no such node,
        /// this returns <c>null</c>.
        /// </summary>
        Node? NextSibling { get; }

        /// <summary>
        /// A <c>NamedNodeMap</c> containing the attributes of this node (if
        /// it is an <c>Element</c>) or <c>null</c> otherwise.
        /// </summary>
        NamedNodeMap? Attributes { get; }

        /// <summary>
        /// The <c>Document</c> object associated with this node. This is
        /// also the <c>Document</c> object used to create new nodes. When
        /// this node is a <c>Document</c> or a <c>DocumentType</c>
        /// which is not used with any <c>Document</c> yet, this is
        /// <c>null</c>.
        /// </summary>
        Document? OwnerDocument { get; }

        /// <summary>
        /// Inserts the node <c>newChild</c> before the existing child node
        /// <c>refChild</c>. If <c>refChild</c> is <c>null</c>,
        /// insert <c>newChild</c> at the end of the list of children.
        /// <br>If <c>newChild</c> is a <c>DocumentFragment</c> object,
        /// all of its children are inserted, in the same order, before
        /// <c>refChild</c>. If the <c>newChild</c> is already in the
        /// tree, it is first removed.
        /// <p ><b>Note:</b>  Inserting a node before itself is implementation
        /// dependent.
        /// </summary>
        /// <param name="newChild">The node to insert.</param>
        /// <param name="refChild">
        /// The reference node, i.e., the node before which the
        ///   new node must be inserted.
        /// </param>
        /// <returns>The node being inserted.</returns>
        /// <exception cref="DOMException">
        /// HIERARCHY_REQUEST_ERR: Raised if this node is of a type that does not
        ///   allow children of the type of the <c>newChild</c> node, or if
        ///   the node to insert is one of this node's ancestors or this node
        ///   itself, or if this node is of type <c>Document</c> and the
        ///   DOM application attempts to insert a second
        ///   <c>DocumentType</c> or <c>Element</c> node.
        ///   <br>WRONG_DOCUMENT_ERR: Raised if <c>newChild</c> was created
        ///   from a different document than the one that created this node.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly or
        ///   if the parent of the node being inserted is readonly.
        ///   <br>NOT_FOUND_ERR: Raised if <c>refChild</c> is not a child of
        ///   this node.
        ///   <br>NOT_SUPPORTED_ERR: if this node is of type <c>Document</c>,
        ///   this exception might be raised if the DOM implementation doesn't
        ///   support the insertion of a <c>DocumentType</c> or
        ///   <c>Element</c> node.
        /// </exception>
        Node InsertBefore(Node newChild, Node? refChild);

        /// <summary>
        /// Replaces the child node <c>oldChild</c> with <c>newChild</c>
        ///  in the list of children, and returns the <c>oldChild</c> node.
        /// <br>If <c>newChild</c> is a <c>DocumentFragment</c> object,
        /// <c>oldChild</c> is replaced by all of the
        /// <c>DocumentFragment</c> children, which are inserted in the
        /// same order. If the <c>newChild</c> is already in the tree, it
        /// is first removed.
        /// <p ><b>Note:</b>  Replacing a node with itself is implementation
        /// dependent.
        /// </summary>
        /// <param name="newChild">The new node to put in the child list.</param>
        /// <param name="oldChild">The node being replaced in the list.</param>
        /// <returns>The node replaced.</returns>
        /// <exception cref="DOMException">
        /// HIERARCHY_REQUEST_ERR: Raised if this node is of a type that does not
        ///   allow children of the type of the <c>newChild</c> node, or if
        ///   the node to put in is one of this node's ancestors or this node
        ///   itself, or if this node is of type <c>Document</c> and the
        ///   result of the replacement operation would add a second
        ///   <c>DocumentType</c> or <c>Element</c> on the
        ///   <c>Document</c> node.
        ///   <br>WRONG_DOCUMENT_ERR: Raised if <c>newChild</c> was created
        ///   from a different document than the one that created this node.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node or the parent of
        ///   the new node is readonly.
        ///   <br>NOT_FOUND_ERR: Raised if <c>oldChild</c> is not a child of
        ///   this node.
        ///   <br>NOT_SUPPORTED_ERR: if this node is of type <c>Document</c>,
        ///   this exception might be raised if the DOM implementation doesn't
        ///   support the replacement of the <c>DocumentType</c> child or
        ///   <c>Element</c> child.
        /// </exception>
        Node ReplaceChild(Node newChild, Node oldChild);

        /// <summary>
        /// Removes the child node indicated by <c>oldChild</c> from the list
        /// of children, and returns it.
        /// </summary>
        /// <param name="oldChild">The node being removed.</param>
        /// <returns>The node removed.</returns>
        /// <exception cref="DOMException">
        /// NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly.
        ///   <br>NOT_FOUND_ERR: Raised if <c>oldChild</c> is not a child of
        ///   this node.
        ///   <br>NOT_SUPPORTED_ERR: if this node is of type <c>Document</c>,
        ///   this exception might be raised if the DOM implementation doesn't
        ///   support the removal of the <c>DocumentType</c> child or the
        ///   <c>Element</c> child.
        /// </exception>
        Node RemoveChild(Node oldChild);

        /// <summary>
        /// Adds the node <c>newChild</c> to the end of the list of children
        /// of this node. If the <c>newChild</c> is already in the tree, it
        /// is first removed.
        /// </summary>
        /// <param name="newChild">
        /// The node to add.If it is a
        ///   <c>DocumentFragment</c> object, the entire contents of the
        ///   document fragment are moved into the child list of this node
        /// </param>
        /// <returns>The node added.</returns>
        /// <exception cref="DOMException">
        /// HIERARCHY_REQUEST_ERR: Raised if this node is of a type that does not
        ///   allow children of the type of the <c>newChild</c> node, or if
        ///   the node to append is one of this node's ancestors or this node
        ///   itself, or if this node is of type <c>Document</c> and the
        ///   DOM application attempts to append a second
        ///   <c>DocumentType</c> or <c>Element</c> node.
        ///   <br>WRONG_DOCUMENT_ERR: Raised if <c>newChild</c> was created
        ///   from a different document than the one that created this node.
        ///   <br>NO_MODIFICATION_ALLOWED_ERR: Raised if this node is readonly or
        ///   if the previous parent of the node being inserted is readonly.
        ///   <br>NOT_SUPPORTED_ERR: if the <c>newChild</c> node is a child
        ///   of the <c>Document</c> node, this exception might be raised
        ///   if the DOM implementation doesn't support the removal of the
        ///   <c>DocumentType</c> child or <c>Element</c> child.
        /// </exception>
        Node AppendChild(Node newChild);

        /// <summary>Returns whether this node has any children.</summary>
        /// <returns>
        /// Returns <c>true</c> if this node has any children,
        ///   <c>false</c> otherwise.
        /// </returns>
        bool HasChildNodes();

        /// <summary>
        /// Returns a duplicate of this node, i.e., serves as a generic copy
        /// constructor for nodes. The duplicate node has no parent (
        /// <c>parentNode</c> is <c>null</c>) and no user data. User
        /// data associated to the imported node is not carried over. However, if
        /// any <c>UserDataHandlers</c> has been specified along with the
        /// associated data these handlers will be called with the appropriate
        /// parameters before this method returns.
        /// <br>Cloning an <c>Element</c> copies all attributes and their
        /// values, including those generated by the XML processor to represent
        /// defaulted attributes, but this method does not copy any children it
        /// contains unless it is a deep clone. This includes text contained in
        /// an the <c>Element</c> since the text is contained in a child
        /// <c>Text</c> node. Cloning an <c>Attr</c> directly, as
        /// opposed to be cloned as part of an <c>Element</c> cloning
        /// operation, returns a specified attribute (<c>specified</c> is
        /// <c>true</c>). Cloning an <c>Attr</c> always clones its
        /// children, since they represent its value, no matter whether this is a
        /// deep clone or not. Cloning an <c>EntityReference</c>
        /// automatically constructs its subtree if a corresponding
        /// <c>Entity</c> is available, no matter whether this is a deep
        /// clone or not. Cloning any other type of node simply returns a copy of
        /// this node.
        /// <br>Note that cloning an immutable subtree results in a mutable copy,
        /// but the children of an <c>EntityReference</c> clone are readonly
        /// . In addition, clones of unspecified <c>Attr</c> nodes are
        /// specified. And, cloning <c>Document</c>,
        /// <c>DocumentType</c>, <c>Entity</c>, and
        /// <c>Notation</c> nodes is implementation dependent.
        /// </summary>
        /// <param name="deep">
        /// If <c>true</c>, recursively clone the subtree under
        ///   the specified node; if <c>false</c>, clone only the node
        ///   itself (and its attributes, if it is an <c>Element</c>).
        /// </param>
        /// <returns>The duplicate node.</returns>
        Node CloneNode(bool deep);

        /// <summary>
        /// Puts all <c>Text</c> nodes in the full depth of the sub-tree
        /// underneath this <c>Node</c>, including attribute nodes, into a
        /// "normal" form where only structure (e.g., elements, comments,
        /// processing instructions, CDATA sections, and entity references)
        /// separates <c>Text</c> nodes, i.e., there are neither adjacent
        /// <c>Text</c> nodes nor empty <c>Text</c> nodes. This can
        /// be used to ensure that the DOM view of a document is the same as if
        /// it were saved and re-loaded, and is useful when operations (such as
        /// XPointer [<a href='http://www.w3.org/TR/2003/REC-xptr-framework-20030325/'>XPointer</a>]
        ///  lookups) that depend on a particular document tree structure are to
        /// be used. If the parameter "normalize-characters" of the
        /// <c>DOMConfiguration</c> object attached to the
        /// <c>Node.ownerDocument</c> is <c>true</c>, this method
        /// will also fully normalize the characters of the <c>Text</c>
        /// nodes.
        /// <p ><b>Note:</b> In cases where the document contains
        /// <c>CDATASections</c>, the normalize operation alone may not be
        /// sufficient, since XPointers do not differentiate between
        /// <c>Text</c> nodes and <c>CDATASection</c> nodes.
        /// </summary>
        void Normalize();

        /// <summary>
        /// Tests whether the DOM implementation implements a specific feature and
        /// that feature is supported by this node, as specified in .
        /// </summary>
        /// <param name="feature">The name of the feature to test.</param>
        /// <param name="version">This is the version number of the feature to test.</param>
        /// <returns>
        /// Returns <c>true</c> if the specified feature is
        ///   supported on this node, <c>false</c> otherwise.
        /// </returns>
        bool IsSupported(string feature, string? version);

        /// <summary>
        /// The namespace URI of this node, or <c>null</c> if it is
        /// unspecified (see ).
        /// <br>This is not a computed value that is the result of a namespace
        /// lookup based on an examination of the namespace declarations in
        /// scope. It is merely the namespace URI given at creation time.
        /// <br>For nodes of any type other than <c>ELEMENT_NODE</c> and
        /// <c>ATTRIBUTE_NODE</c> and nodes created with a DOM Level 1
        /// method, such as <c>Document.createElement()</c>, this is always
        /// <c>null</c>.
        /// <p ><b>Note:</b> Per the <em>Namespaces in XML</em> Specification [<a href='http://www.w3.org/TR/1999/REC-xml-names-19990114/'>XML Namespaces</a>]
        ///  an attribute does not inherit its namespace from the element it is
        /// attached to. If an attribute is not explicitly given a namespace, it
        /// simply has no namespace.
        /// </summary>
        string? NamespaceURI { get; }

        /// <summary>
        /// The namespace prefix of this node, or <c>null</c> if it is
        /// unspecified. When it is defined to be <c>null</c>, setting it
        /// has no effect, including if the node is read-only.
        /// <br>Note that setting this attribute, when permitted, changes the
        /// <c>nodeName</c> attribute, which holds the qualified name, as
        /// well as the <c>tagName</c> and <c>name</c> attributes of
        /// the <c>Element</c> and <c>Attr</c> interfaces, when
        /// applicable.
        /// <br>Setting the prefix to <c>null</c> makes it unspecified,
        /// setting it to an empty string is implementation dependent.
        /// <br>Note also that changing the prefix of an attribute that is known to
        /// have a default value, does not make a new attribute with the default
        /// value and the original prefix appear, since the
        /// <c>namespaceURI</c> and <c>localName</c> do not change.
        /// <br>For nodes of any type other than <c>ELEMENT_NODE</c> and
        /// <c>ATTRIBUTE_NODE</c> and nodes created with a DOM Level 1
        /// method, such as <c>createElement</c> from the
        /// <c>Document</c> interface, this is always <c>null</c>.
        /// </summary>
        string? Prefix { get; set; }

        /// <summary>
        /// Returns the local part of the qualified name of this node.
        /// <br>For nodes of any type other than <c>ELEMENT_NODE</c> and
        /// <c>ATTRIBUTE_NODE</c> and nodes created with a DOM Level 1
        /// method, such as <c>Document.createElement()</c>, this is always
        /// <c>null</c>.
        /// </summary>
        string? LocalName { get; }

        /// <summary>Returns whether this node (if it is an element) has any attributes.</summary>
        /// <returns>
        /// Returns <c>true</c> if this node has any attributes,
        ///   <c>false</c> otherwise.
        /// </returns>
        bool HasAttributes();

        /// <summary>
        /// The absolute base URI of this node or <c>null</c> if the
        /// implementation wasn't able to obtain an absolute URI. This value is
        /// computed as described in . However, when the <c>Document</c>
        /// supports the feature "HTML" [<a href='http://www.w3.org/TR/2003/REC-DOM-Level-2-HTML-20030109'>DOM Level 2 HTML</a>]
        /// , the base URI is computed using first the value of the href
        /// attribute of the HTML BASE element if any, and the value of the
        /// <c>documentURI</c> attribute from the <c>Document</c>
        /// interface otherwise.
        /// </summary>
        string? BaseURI { get; }

        /// <summary>
        /// Compares the reference node, i.e. the node on which this method is
        /// being called, with a node, i.e. the one passed as a parameter, with
        /// regard to their position in the document and according to the
        /// document order.
        /// </summary>
        /// <param name="other">The node to compare against the reference node.</param>
        /// <returns>
        /// Returns how the node is positioned relatively to the reference
        ///   node.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: when the compared nodes are from different DOM
        ///   implementations that do not coordinate to return consistent
        ///   implementation-specific results.
        /// </exception>
        short CompareDocumentPosition(Node other);

        /// <summary>
        /// This attribute returns the text content of this node and its
        /// descendants. When it is defined to be <c>null</c>, setting it
        /// has no effect. On setting, any possible children this node may have
        /// are removed and, if it the new string is not empty or
        /// <c>null</c>, replaced by a single <c>Text</c> node
        /// containing the string this attribute is set to.
        /// <br> On getting, no serialization is performed, the returned string
        /// does not contain any markup. No whitespace normalization is performed
        /// and the returned string does not contain the white spaces in element
        /// content (see the attribute
        /// <c>Text.isElementContentWhitespace</c>). Similarly, on setting,
        /// no parsing is performed either, the input string is taken as pure
        /// textual content.
        /// <br>The string returned is made of the text content of this node
        /// depending on its type, as defined below:
        /// <table border='1' cellpadding='3'>
        /// <tr>
        /// <th>Node type</th>
        /// <th>Content</th>
        /// </tr>
        /// <tr>
        /// <td valign='top' rowspan='1' colspan='1'>
        /// ELEMENT_NODE, ATTRIBUTE_NODE, ENTITY_NODE, ENTITY_REFERENCE_NODE,
        /// DOCUMENT_FRAGMENT_NODE</td>
        /// <td valign='top' rowspan='1' colspan='1'>concatenation of the <c>textContent</c>
        /// attribute value of every child node, excluding COMMENT_NODE and
        /// PROCESSING_INSTRUCTION_NODE nodes. This is the empty string if the
        /// node has no children.</td>
        /// </tr>
        /// <tr>
        /// <td valign='top' rowspan='1' colspan='1'>TEXT_NODE, CDATA_SECTION_NODE, COMMENT_NODE,
        /// PROCESSING_INSTRUCTION_NODE</td>
        /// <td valign='top' rowspan='1' colspan='1'><c>nodeValue</c></td>
        /// </tr>
        /// <tr>
        /// <td valign='top' rowspan='1' colspan='1'>DOCUMENT_NODE,
        /// DOCUMENT_TYPE_NODE, NOTATION_NODE</td>
        /// <td valign='top' rowspan='1' colspan='1'><em>null</em></td>
        /// </tr>
        /// </table>
        /// </summary>
        /// <exception cref="DOMException">
        /// DOMSTRING_SIZE_ERR: Raised when it would return more characters than
        ///   fit in a <c>DOMString</c> variable on the implementation
        ///   platform.
        /// </exception>
        string? TextContent { get; set; }

        /// <summary>
        /// Returns whether this node is the same node as the given one.
        /// <br>This method provides a way to determine whether two
        /// <c>Node</c> references returned by the implementation reference
        /// the same object. When two <c>Node</c> references are references
        /// to the same object, even if through a proxy, the references may be
        /// used completely interchangeably, such that all attributes have the
        /// same values and calling the same DOM method on either reference
        /// always has exactly the same effect.
        /// </summary>
        /// <param name="other">The node to test against.</param>
        /// <returns>
        /// Returns <c>true</c> if the nodes are the same,
        ///   <c>false</c> otherwise.
        /// </returns>
        bool IsSameNode(Node? other);

        /// <summary>
        /// Look up the prefix associated to the given namespace URI, starting from
        /// this node. The default namespace declarations are ignored by this
        /// method.
        /// <br>See  for details on the algorithm used by this method.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI to look for.</param>
        /// <returns>
        /// Returns an associated namespace prefix if found or
        ///   <c>null</c> if none is found. If more than one prefix are
        ///   associated to the namespace prefix, the returned namespace prefix
        ///   is implementation dependent.
        /// </returns>
        string? LookupPrefix(string? namespaceURI);

        /// <summary>
        /// This method checks if the specified <c>namespaceURI</c> is the
        /// default namespace or not.
        /// </summary>
        /// <param name="namespaceURI">The namespace URI to look for.</param>
        /// <returns>
        /// Returns <c>true</c> if the specified
        ///   <c>namespaceURI</c> is the default namespace,
        ///   <c>false</c> otherwise.
        /// </returns>
        bool IsDefaultNamespace(string? namespaceURI);

        /// <summary>
        /// Look up the namespace URI associated to the given prefix, starting from
        /// this node.
        /// <br>See  for details on the algorithm used by this method.
        /// </summary>
        /// <param name="prefix">
        /// The prefix to look for. If this parameter is
        ///   <c>null</c>, the method will return the default namespace URI
        ///   if any.
        /// </param>
        /// <returns>
        /// Returns the associated namespace URI or <c>null</c> if
        ///   none is found.
        /// </returns>
        string? LookupNamespaceURI(string? prefix);

        /// <summary>
        /// Tests whether two nodes are equal.
        /// <br>This method tests for equality of nodes, not sameness (i.e.,
        /// whether the two nodes are references to the same object) which can be
        /// tested with <c>Node.isSameNode()</c>. All nodes that are the
        /// same will also be equal, though the reverse may not be true.
        /// <br>Two nodes are equal if and only if the following conditions are
        /// satisfied:
        /// <ul>
        /// <li>The two nodes are of the same type.
        /// </li>
        /// <li>The following string
        /// attributes are equal: <c>nodeName</c>, <c>localName</c>,
        /// <c>namespaceURI</c>, <c>prefix</c>, <c>nodeValue</c>
        /// . This is: they are both <c>null</c>, or they have the same
        /// length and are character for character identical.
        /// </li>
        /// <li>The
        /// <c>attributes</c> <c>NamedNodeMaps</c> are equal. This
        /// is: they are both <c>null</c>, or they have the same length and
        /// for each node that exists in one map there is a node that exists in
        /// the other map and is equal, although not necessarily at the same
        /// index.
        /// </li>
        /// <li>The <c>childNodes</c> <c>NodeLists</c> are equal.
        /// This is: they are both <c>null</c>, or they have the same
        /// length and contain equal nodes at the same index. Note that
        /// normalization can affect equality; to avoid this, nodes should be
        /// normalized before being compared.
        /// </li>
        /// </ul>
        /// <br>For two <c>DocumentType</c> nodes to be equal, the following
        /// conditions must also be satisfied:
        /// <ul>
        /// <li>The following string attributes
        /// are equal: <c>publicId</c>, <c>systemId</c>,
        /// <c>internalSubset</c>.
        /// </li>
        /// <li>The <c>entities</c>
        /// <c>NamedNodeMaps</c> are equal.
        /// </li>
        /// <li>The <c>notations</c>
        /// <c>NamedNodeMaps</c> are equal.
        /// </li>
        /// </ul>
        /// <br>On the other hand, the following do not affect equality: the
        /// <c>ownerDocument</c>, <c>baseURI</c>, and
        /// <c>parentNode</c> attributes, the <c>specified</c>
        /// attribute for <c>Attr</c> nodes, the <c>schemaTypeInfo</c>
        ///  attribute for <c>Attr</c> and <c>Element</c> nodes, the
        /// <c>Text.isElementContentWhitespace</c> attribute for
        /// <c>Text</c> nodes, as well as any user data or event listeners
        /// registered on the nodes.
        /// <p ><b>Note:</b>  As a general rule, anything not mentioned in the
        /// description above is not significant in consideration of equality
        /// checking. Note that future versions of this specification may take
        /// into account more attributes and implementations conform to this
        /// specification are expected to be updated accordingly.
        /// </summary>
        /// <param name="arg">The node to compare equality with.</param>
        /// <returns>
        /// Returns <c>true</c> if the nodes are equal,
        ///   <c>false</c> otherwise.
        /// </returns>
        bool IsEqualNode(Node? arg);

        /// <summary>
        /// This method returns a specialized object which implements the
        /// specialized APIs of the specified feature and version, as specified
        /// in . The specialized object may also be obtained by using
        /// binding-specific casting methods but is not necessarily expected to,
        /// as discussed in . This method also allow the implementation to
        /// provide specialized objects which do not support the <c>Node</c>
        ///  interface.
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
        ///   implements the <c>Node</c> interface, it must delegate to the
        ///   primary core <c>Node</c> and not return results inconsistent
        ///   with the primary core <c>Node</c> such as attributes,
        ///   childNodes, etc.
        /// </returns>
        object? GetFeature(string feature, string? version);

        /// <summary>
        /// Associate an object to a key on this node. The object can later be
        /// retrieved from this node by calling <c>getUserData</c> with the
        /// same key.
        /// </summary>
        /// <param name="key">The key to associate the object to.</param>
        /// <param name="data">
        /// The object to associate to the given key, or
        ///   <c>null</c> to remove any existing association to that key.
        /// </param>
        /// <param name="handler">
        /// The handler to associate to that key, or
        ///   <c>null</c>.
        /// </param>
        /// <returns>
        /// Returns the <c>DOMUserData</c> previously associated to
        ///   the given key on this node, or <c>null</c> if there was none.
        /// </returns>
        object? SetUserData(string key, object? data, UserDataHandler? handler);

        /// <summary>
        /// Retrieves the object associated to a key on a this node. The object
        /// must first have been set to this node by calling
        /// <c>setUserData</c> with the same key.
        /// </summary>
        /// <param name="key">The key the object is associated to.</param>
        /// <returns>
        /// Returns the <c>DOMUserData</c> associated to the given
        ///   key on this node, or <c>null</c> if there was none.
        /// </returns>
        object? GetUserData(string key);
    }

    /// <summary>Constants of <see cref="Node"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class NodeConstants
    {
        // NodeType
        /// <summary>The node is an <c>Element</c>.</summary>
        public const short ELEMENT_NODE = 1;

        /// <summary>The node is an <c>Attr</c>.</summary>
        public const short ATTRIBUTE_NODE = 2;

        /// <summary>The node is a <c>Text</c> node.</summary>
        public const short TEXT_NODE = 3;

        /// <summary>The node is a <c>CDATASection</c>.</summary>
        public const short CDATA_SECTION_NODE = 4;

        /// <summary>The node is an <c>EntityReference</c>.</summary>
        public const short ENTITY_REFERENCE_NODE = 5;

        /// <summary>The node is an <c>Entity</c>.</summary>
        public const short ENTITY_NODE = 6;

        /// <summary>The node is a <c>ProcessingInstruction</c>.</summary>
        public const short PROCESSING_INSTRUCTION_NODE = 7;

        /// <summary>The node is a <c>Comment</c>.</summary>
        public const short COMMENT_NODE = 8;

        /// <summary>The node is a <c>Document</c>.</summary>
        public const short DOCUMENT_NODE = 9;

        /// <summary>The node is a <c>DocumentType</c>.</summary>
        public const short DOCUMENT_TYPE_NODE = 10;

        /// <summary>The node is a <c>DocumentFragment</c>.</summary>
        public const short DOCUMENT_FRAGMENT_NODE = 11;

        /// <summary>The node is a <c>Notation</c>.</summary>
        public const short NOTATION_NODE = 12;

        // DocumentPosition
        /// <summary>
        /// The two nodes are disconnected. Order between disconnected nodes is
        /// always implementation-specific.
        /// </summary>
        public const short DOCUMENT_POSITION_DISCONNECTED = 0x01;

        /// <summary>The second node precedes the reference node.</summary>
        public const short DOCUMENT_POSITION_PRECEDING = 0x02;

        /// <summary>The node follows the reference node.</summary>
        public const short DOCUMENT_POSITION_FOLLOWING = 0x04;

        /// <summary>
        /// The node contains the reference node. A node which contains is always
        /// preceding, too.
        /// </summary>
        public const short DOCUMENT_POSITION_CONTAINS = 0x08;

        /// <summary>
        /// The node is contained by the reference node. A node which is contained
        /// is always following, too.
        /// </summary>
        public const short DOCUMENT_POSITION_CONTAINED_BY = 0x10;

        /// <summary>
        /// The determination of preceding versus following is
        /// implementation-specific.
        /// </summary>
        public const short DOCUMENT_POSITION_IMPLEMENTATION_SPECIFIC = 0x20;
    }
}
